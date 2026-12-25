using System;
using System.Numerics;
using Vlbs.Server.Map;
using Vlbs.Server.Sim;

namespace Vlbs.Server.Match
{
    public enum LifecycleError : byte
    {
        None = 0,
        Closed = 1,
        InvalidStage = 2,
        RoomFull = 3,
        DuplicateAccount = 4,
        ActorNotFound = 5,
        NotOffline = 6,
        NoPlayers = 7,
        SpawnFailed = 8
    }

    public struct LifecycleResult
    {
        public bool Success;
        public LifecycleError Error;
        public int ActorId;
        public int Slot;
        public SpawnIssue SpawnIssues;

        public static LifecycleResult Ok(int actorId, int slot)
        {
            LifecycleResult result = new LifecycleResult();
            result.Success = true;
            result.ActorId = actorId;
            result.Slot = slot;
            return result;
        }

        public static LifecycleResult Fail(LifecycleError error)
        {
            LifecycleResult result = new LifecycleResult();
            result.Error = error;
            result.ActorId = 0;
            result.Slot = -1;
            return result;
        }

        public static LifecycleResult SpawnFail(SpawnIssue issues)
        {
            LifecycleResult result = Fail(LifecycleError.SpawnFailed);
            result.SpawnIssues = issues;
            return result;
        }
    }

    // Прямой API жизни комнаты без сети/БД: lobby -> match -> freeze/reconnect -> close.
    public static partial class MatchLifecycle
    {
        public const int DefaultHealth = 100;

        public static MatchRoom Create(MatchConfig config, MapDocument map)
        {
            if (config == null)
            {
                throw new ArgumentNullException(nameof(config));
            }
            if (map == null)
            {
                throw new ArgumentNullException(nameof(map));
            }
            config.Validate();
            MatchRoom room = new MatchRoom(config);
            CollisionWorld world = CollisionWorld.FromGeometry(MapGeometryBuilder.Build(map));
            room.Sim = new MovementSim(world, MatchConfig.MaxActors);
            room.Spawns = new SpawnResolver(map, config.MapId);
            room.State.Stage = MatchStage.Lobby;
            room.State.Phase = MatchPhase.None;
            return room;
        }

        public static LifecycleResult Join(MatchRoom room, long accountId, Team team)
        {
            if (room.IsClosed)
            {
                return LifecycleResult.Fail(LifecycleError.Closed);
            }
            if (room.State.Stage != MatchStage.Lobby)
            {
                return LifecycleResult.Fail(LifecycleError.InvalidStage);
            }
            if (room.FindSlotByAccountId(accountId) >= 0)
            {
                return LifecycleResult.Fail(LifecycleError.DuplicateAccount);
            }
            if (room.ActiveCount >= room.Config.MaxPlayers)
            {
                return LifecycleResult.Fail(LifecycleError.RoomFull);
            }
            int slot = FindFreeSlot(room.State.ActiveMask);
            if (slot < 0)
            {
                return LifecycleResult.Fail(LifecycleError.RoomFull);
            }
            if (team == Team.None)
            {
                team = CountTeam(room, Team.Blue) <= CountTeam(room, Team.Red) ? Team.Blue : Team.Red;
            }
            ActorState actor = new ActorState();
            actor.ActorId = slot + 1;
            actor.AccountId = accountId;
            actor.Status = ActorStatus.Online;
            actor.Team = team;
            actor.Health = DefaultHealth;
            actor.MaxHealth = DefaultHealth;
            actor.Flags = ActorFlags.CanMove;
            room.State.Actors[slot] = actor;
            room.State.Inputs[slot] = default;
            room.InputRings[slot].Clear();
            room.State.ActiveMask |= 1u << slot;
            EmitEvent(room, MatchEventType.ActorJoined, actor.ActorId, (uint)team);
            return LifecycleResult.Ok(actor.ActorId, slot);
        }

        public static LifecycleResult SetReady(MatchRoom room, int actorId, bool ready)
        {
            if (room.IsClosed)
            {
                return LifecycleResult.Fail(LifecycleError.Closed);
            }
            int slot;
            if (!room.TryGetSlotByActorId(actorId, out slot))
            {
                return LifecycleResult.Fail(LifecycleError.ActorNotFound);
            }
            if (ready)
            {
                room.State.Actors[slot].Flags |= ActorFlags.Ready;
            }
            else
            {
                room.State.Actors[slot].Flags &= ~ActorFlags.Ready;
            }
            return LifecycleResult.Ok(actorId, slot);
        }

        public static LifecycleResult Start(MatchRoom room)
        {
            if (room.IsClosed)
            {
                return LifecycleResult.Fail(LifecycleError.Closed);
            }
            if (room.State.Stage != MatchStage.Lobby)
            {
                return LifecycleResult.Fail(LifecycleError.InvalidStage);
            }
            if (room.State.ActiveCount == 0)
            {
                return LifecycleResult.Fail(LifecycleError.NoPlayers);
            }
            if (room.Spawns == null || !room.Spawns.HasManager)
            {
                return LifecycleResult.SpawnFail(SpawnIssue.MissingManager);
            }
            return StartWithSpawns(room);
        }

        public static LifecycleResult SetOffline(MatchRoom room, int actorId)
        {
            if (room.IsClosed)
            {
                return LifecycleResult.Fail(LifecycleError.Closed);
            }
            int slot;
            if (!room.TryGetSlotByActorId(actorId, out slot))
            {
                return LifecycleResult.Fail(LifecycleError.ActorNotFound);
            }
            ref ActorState actor = ref room.State.Actors[slot];
            if (actor.Status != ActorStatus.Online)
            {
                return LifecycleResult.Fail(LifecycleError.NotOffline);
            }
            actor.Status = ActorStatus.Offline;
            actor.OfflineTicksLeft = room.Config.OfflineGraceTicks;
            room.State.Inputs[slot] = default;
            room.InputRings[slot].Clear();
            room.Outbox.MarkNeedsSnapshot(actor.ActorId);
            EmitEvent(room, MatchEventType.ActorOffline, actor.ActorId, 0);
            if (room.State.Stage == MatchStage.Match && !room.State.HasOnlineActor())
            {
                room.State.Frozen = true;
            }
            return LifecycleResult.Ok(actorId, slot);
        }

        public static LifecycleResult Reconnect(MatchRoom room, long accountId)
        {
            if (room.IsClosed)
            {
                return LifecycleResult.Fail(LifecycleError.Closed);
            }
            int slot = room.FindSlotByAccountId(accountId);
            if (slot < 0)
            {
                return LifecycleResult.Fail(LifecycleError.ActorNotFound);
            }
            ref ActorState actor = ref room.State.Actors[slot];
            if (actor.Status != ActorStatus.Offline)
            {
                return LifecycleResult.Fail(LifecycleError.NotOffline);
            }
            actor.Status = ActorStatus.Online;
            actor.OfflineTicksLeft = 0;
            room.State.Inputs[slot] = default;
            room.InputRings[slot].Clear();
            if (room.State.Stage == MatchStage.Match)
            {
                room.State.Frozen = false;
            }
            room.Outbox.MarkNeedsSnapshot(actor.ActorId);
            EmitEvent(room, MatchEventType.ActorReconnect, actor.ActorId, 0);
            return LifecycleResult.Ok(actor.ActorId, slot);
        }

        public static LifecycleResult Leave(MatchRoom room, long accountId)
        {
            if (room.IsClosed)
            {
                return LifecycleResult.Fail(LifecycleError.Closed);
            }
            int slot = room.FindSlotByAccountId(accountId);
            if (slot < 0)
            {
                return LifecycleResult.Fail(LifecycleError.ActorNotFound);
            }
            return RemoveActor(room, slot);
        }

        public static LifecycleResult Freeze(MatchRoom room)
        {
            if (room.IsClosed)
            {
                return LifecycleResult.Fail(LifecycleError.Closed);
            }
            if (room.State.Stage != MatchStage.Match)
            {
                return LifecycleResult.Fail(LifecycleError.InvalidStage);
            }
            room.State.Frozen = true;
            return LifecycleResult.Ok(0, -1);
        }

        public static LifecycleResult Unfreeze(MatchRoom room)
        {
            if (room.IsClosed)
            {
                return LifecycleResult.Fail(LifecycleError.Closed);
            }
            if (room.State.Stage != MatchStage.Match)
            {
                return LifecycleResult.Fail(LifecycleError.InvalidStage);
            }
            room.State.Frozen = false;
            return LifecycleResult.Ok(0, -1);
        }

        public static LifecycleResult Close(MatchRoom room)
        {
            if (room.IsClosed)
            {
                return LifecycleResult.Ok(0, -1);
            }
            room.State.Stage = MatchStage.Closed;
            room.State.Phase = MatchPhase.None;
            room.State.Frozen = false;
            room.State.ActiveMask = 0;
            for (int slot = 0; slot < MatchConfig.MaxActors; slot++)
            {
                room.State.Actors[slot] = default;
                room.State.Inputs[slot] = default;
                room.InputRings[slot].Clear();
            }
            return LifecycleResult.Ok(0, -1);
        }

        // Идёт и в замороженном матче: grace офлайна считается по тикам комнаты.
        public static void TickOfflineGrace(MatchRoom room)
        {
            if (room.State.Stage != MatchStage.Match)
            {
                return;
            }
            uint mask = room.State.ActiveMask;
            while (mask != 0)
            {
                int slot = FirstSlot(mask);
                mask &= mask - 1;
                ref ActorState actor = ref room.State.Actors[slot];
                if (actor.Status != ActorStatus.Offline)
                {
                    continue;
                }
                actor.OfflineTicksLeft--;
                if (actor.OfflineTicksLeft <= 0)
                {
                    RemoveActor(room, slot);
                }
            }
            if (room.State.ActiveMask == 0)
            {
                Close(room);
            }
        }

        public static LifecycleResult RemoveActor(MatchRoom room, int slot)
        {
            if (slot < 0 || slot >= MatchConfig.MaxActors || (room.State.ActiveMask & (1u << slot)) == 0)
            {
                return LifecycleResult.Fail(LifecycleError.ActorNotFound);
            }
            int actorId = room.State.Actors[slot].ActorId;
            room.State.ActiveMask &= ~(1u << slot);
            room.State.Actors[slot] = default;
            room.State.Inputs[slot] = default;
            room.SimActors[slot] = default;
            room.InputRings[slot].Clear();
            EmitEvent(room, MatchEventType.ActorLeft, actorId, 0);
            if (room.State.Stage == MatchStage.Match)
            {
                if (!room.State.HasOnlineActor() && room.State.ActiveCount > 0)
                {
                    room.State.Frozen = true;
                }
                if (room.State.ActiveCount == 0)
                {
                    Close(room);
                }
            }
            return LifecycleResult.Ok(actorId, slot);
        }

        private static int FindFreeSlot(uint activeMask)
        {
            for (int slot = 0; slot < MatchConfig.MaxActors; slot++)
            {
                if ((activeMask & (1u << slot)) == 0)
                {
                    return slot;
                }
            }
            return -1;
        }

        private static int CountTeam(MatchRoom room, Team team)
        {
            int count = 0;
            uint mask = room.State.ActiveMask;
            while (mask != 0)
            {
                int slot = FirstSlot(mask);
                mask &= mask - 1;
                if (room.State.Actors[slot].Team == team)
                {
                    count++;
                }
            }
            return count;
        }

        private static int FirstSlot(uint mask)
        {
            int slot = 0;
            while ((mask & 1u) == 0)
            {
                mask >>= 1;
                slot++;
            }
            return slot;
        }
    }
}
