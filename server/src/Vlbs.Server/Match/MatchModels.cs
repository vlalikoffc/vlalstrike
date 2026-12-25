using System.Numerics;
using Vlbs.Server.Sim;

namespace Vlbs.Server.Match
{
    public enum Team : byte
    {
        None = 0,
        Blue = 1,
        Red = 2
    }

    public enum ActorStatus : byte
    {
        Offline = 0,
        Online = 1,
        Dead = 2,
        Spectator = 3
    }

    [System.Flags]
    public enum ActorFlags : uint
    {
        None = 0,
        Grounded = 1,
        CanMove = 2,
        Crouching = 4,
        OnLadder = 8,
        Surfing = 16,
        OnPlatform = 32,
        Frozen = 64,
        Ready = 128,
        InputOverrun = 256
    }

    public enum MatchStage : byte
    {
        Lobby = 0,
        Match = 1,
        Closed = 2
    }

    public enum MatchPhase : byte
    {
        None = 0,
        Running = 1,
        Ended = 2
    }

    public enum MatchEventType : ushort
    {
        None = 0,
        Spawn = 1,
        Respawn = 2,
        PlayerDied = 3,
        WeaponSwitch = 4,
        RoundPhase = 5,
        MatchEnd = 6,
        ActorOffline = 7,
        ActorReconnect = 8,
        SnapshotRequired = 9,
        ActorJoined = 10,
        ActorLeft = 11
    }

    public struct ActorState
    {
        public int ActorId;
        public long AccountId;
        public ActorStatus Status;
        public Team Team;
        public Vector3 Position;
        public float Yaw;
        public float Pitch;
        public Vector3 Velocity;
        public Vector3 Impulses;
        public ActorFlags Flags;
        public int Health;
        public int MaxHealth;
        public int EquipmentSlot;
        public int WeaponId;
        public int AmmoClip;
        public int AmmoReserve;
        public int Kills;
        public int Deaths;
        public int OfflineTicksLeft;
        public uint LastInputSeq;

        public bool IsOnline => Status == ActorStatus.Online;
        public bool IsAlive => Status == ActorStatus.Online && Health > 0;
    }

    public struct ActorInputState
    {
        public MatchInput LastInput;
        public int TicksSinceInput;
        public bool HasInput;
        public long SeenOverrunCount;
    }

    public sealed class RoomState
    {
        public readonly ActorState[] Actors = new ActorState[MatchConfig.MaxActors];
        public readonly ActorInputState[] Inputs = new ActorInputState[MatchConfig.MaxActors];
        public uint ActiveMask;
        public MatchStage Stage = MatchStage.Lobby;
        public MatchPhase Phase = MatchPhase.None;
        public bool Frozen;
        public uint Tick;
        public int TickRate;
        public int RoundNumber;
        public int ScoreBlue;
        public int ScoreRed;
        public int PhaseTicksLeft;
        public int StateAccumulator;
        public MatchRng Rng;
        public uint InputOverrunMask;
        public int TotalInputOverruns;

        public int ActiveCount
        {
            get { return CountBits(ActiveMask); }
        }

        public int OnlineCount
        {
            get
            {
                int count = 0;
                uint mask = ActiveMask;
                while (mask != 0)
                {
                    int slot = TrailingZeroCount(mask);
                    mask &= mask - 1;
                    if (Actors[slot].Status == ActorStatus.Online)
                    {
                        count++;
                    }
                }
                return count;
            }
        }

        public bool HasOnlineActor()
        {
            uint mask = ActiveMask;
            while (mask != 0)
            {
                int slot = TrailingZeroCount(mask);
                mask &= mask - 1;
                if (Actors[slot].Status == ActorStatus.Online)
                {
                    return true;
                }
            }
            return false;
        }

        public static int CountBits(uint value)
        {
            int count = 0;
            while (value != 0)
            {
                value &= value - 1;
                count++;
            }
            return count;
        }

        private static int TrailingZeroCount(uint value)
        {
            int index = 0;
            while ((value & 1u) == 0)
            {
                value >>= 1;
                index++;
            }
            return index;
        }
    }

    // Комната после передачи воркеру принадлежит только его тику; снаружи — кольца и очередь команд.
    public sealed class MatchRoom
    {
        public readonly MatchConfig Config;
        public readonly RoomState State;
        public readonly MatchInputRing[] InputRings;
        public readonly MatchCommandQueue Commands;
        public readonly MatchOutbox Outbox;
        public readonly SimActor[] SimActors;
        public MovementSim Sim;
        public SpawnResolver Spawns;
        public long NextDeadlineStopwatch;
        public uint EventSeq;
        public uint StateSeq;

        public MatchRoom(MatchConfig config)
        {
            Config = config;
            State = new RoomState();
            State.TickRate = config.TickRate;
            State.Rng = MatchRng.Create(config.Seed);
            InputRings = new MatchInputRing[MatchConfig.MaxActors];
            for (int slot = 0; slot < InputRings.Length; slot++)
            {
                InputRings[slot] = new MatchInputRing();
            }
            Commands = new MatchCommandQueue();
            Outbox = new MatchOutbox();
            SimActors = new SimActor[MatchConfig.MaxActors];
        }

        public bool IsClosed => State.Stage == MatchStage.Closed;

        public int ActiveCount => State.ActiveCount;

        public int OnlineCount => State.OnlineCount;

        public int FindSlotByAccountId(long accountId)
        {
            uint mask = State.ActiveMask;
            while (mask != 0)
            {
                int slot = FirstSlot(mask);
                mask &= mask - 1;
                if (State.Actors[slot].AccountId == accountId)
                {
                    return slot;
                }
            }
            return -1;
        }

        public bool TryGetSlotByActorId(int actorId, out int slot)
        {
            slot = actorId - 1;
            if (slot < 0 || slot >= MatchConfig.MaxActors)
            {
                return false;
            }
            return (State.ActiveMask & (1u << slot)) != 0;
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
