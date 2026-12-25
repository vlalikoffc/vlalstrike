using System.Numerics;
using Vlbs.Server.Sim;

namespace Vlbs.Server.Match
{
    public static partial class MatchLifecycle
    {
        private static LifecycleResult StartWithSpawns(MatchRoom room)
        {
            SpawnPlacement[] placements = new SpawnPlacement[MatchConfig.MaxActors];
            MatchRng preview = room.State.Rng;
            LifecycleResult failure = ResolveStartSpawns(room, placements, ref preview);
            if (!failure.Success && failure.Error == LifecycleError.SpawnFailed)
            {
                return failure;
            }
            room.State.Rng = preview;
            room.State.Stage = MatchStage.Match;
            room.State.Phase = MatchPhase.Running;
            room.State.RoundNumber = 1;
            room.State.PhaseTicksLeft = room.Config.RoundSeconds * room.Config.TickRate;
            room.State.ScoreBlue = 0;
            room.State.ScoreRed = 0;
            room.State.Frozen = false;
            for (int slot = 0; slot < MatchConfig.MaxActors; slot++)
            {
                if ((room.State.ActiveMask & (1u << slot)) == 0)
                {
                    continue;
                }
                ApplySpawn(room, slot, in placements[slot]);
                EmitEvent(room, MatchEventType.Spawn, slot + 1, (uint)placements[slot].Source);
            }
            return LifecycleResult.Ok(0, -1);
        }

        private static LifecycleResult ResolveStartSpawns(MatchRoom room, SpawnPlacement[] placements, ref MatchRng rng)
        {
            for (int slot = 0; slot < MatchConfig.MaxActors; slot++)
            {
                if ((room.State.ActiveMask & (1u << slot)) == 0)
                {
                    continue;
                }
                ref ActorState actor = ref room.State.Actors[slot];
                if (actor.Status == ActorStatus.Offline)
                {
                    continue;
                }
                SpawnPlacement placement = room.Spawns.ResolveTeam(actor.Team, ref rng, true);
                if (!placement.Success)
                {
                    return LifecycleResult.SpawnFail(placement.Issues);
                }
                placements[slot] = placement;
            }
            return LifecycleResult.Ok(0, -1);
        }

        public static void ApplySpawn(MatchRoom room, int slot, in SpawnPlacement placement)
        {
            ref ActorState actor = ref room.State.Actors[slot];
            actor.Position = new Vector3(placement.Position.X, placement.Position.Y, placement.Position.Z);
            actor.Yaw = placement.EulerAngles.Y;
            actor.Pitch = 0f;
            actor.Velocity = Vector3.Zero;
            actor.Impulses = Vector3.Zero;
            actor.Status = ActorStatus.Online;
            actor.Health = actor.MaxHealth > 0 ? actor.MaxHealth : DefaultHealth;
            actor.OfflineTicksLeft = 0;
            actor.Flags &= ~ActorFlags.InputOverrun;
            actor.Flags |= ActorFlags.CanMove;
            SimActor sim = SimActor.Create(actor.Position, actor.Yaw);
            sim.Slot = slot;
            room.SimActors[slot] = sim;
            if ((room.State.ActiveMask & (1u << slot)) != 0)
            {
                room.State.Inputs[slot] = default;
                room.InputRings[slot].Clear();
            }
        }

        public static void EmitEvent(MatchRoom room, MatchEventType type, int actorId, uint param)
        {
            OutboxItem item = new OutboxItem();
            item.Kind = OutboxKind.Event;
            item.Type = (byte)type;
            item.Channel = OutboxChannel.Reliable;
            item.Delivery = OutboxDelivery.ReliableOrdered;
            item.RoomId = room.Config.RoomId;
            item.ActorId = actorId;
            item.Sequence = ++room.EventSeq;
            item.Param = param;
            room.Outbox.TryWriteReliable(item);
        }
    }
}
