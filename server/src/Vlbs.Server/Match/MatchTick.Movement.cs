using Vlbs.Server.Sim;

namespace Vlbs.Server.Match
{
    public static partial class MatchTick
    {
        private static void StepMovement(MatchRoom room, int slot, ref ActorState actor, in MatchInput input)
        {
            SimActor sim = room.SimActors[slot];
            sim.Slot = slot;
            ApplyMatchFlagsToSim(ref sim, actor.Flags, in input);
            SimInput simInput = BuildSimInput(actor, in input);
            room.Sim.Step(ref sim, in simInput, 1f / room.State.TickRate);
            room.SimActors[slot] = sim;
            actor.Position = sim.Position;
            actor.Yaw = sim.Yaw;
            actor.Pitch = sim.Pitch;
            actor.Velocity = sim.ActualVelocity;
            actor.Impulses = sim.Impulse;
            actor.Flags = MergeSimFlags(actor.Flags, in sim);
        }

        // Кнопки этапа 3 — движение, прыжок, Shift (медленная ходьба); bhop/surf/лестница только через явные флаги актёра.
        private static void ApplyMatchFlagsToSim(ref SimActor sim, ActorFlags matchFlags, in MatchInput input)
        {
            SimActorFlags flags = sim.Flags & ~(SimActorFlags.Flag61 | SimActorFlags.Flag62
                | SimActorFlags.Flag63 | SimActorFlags.Flag71);
            if ((input.Buttons & (uint)MatchButtons.SlowWalk) != 0)
            {
                flags |= SimActorFlags.Flag61;
            }
            if ((matchFlags & ActorFlags.OnLadder) != 0)
            {
                flags |= SimActorFlags.Flag62;
            }
            if ((matchFlags & ActorFlags.Frozen) != 0)
            {
                flags |= SimActorFlags.Flag63;
            }
            if ((matchFlags & ActorFlags.Surfing) != 0)
            {
                flags |= SimActorFlags.Flag71;
            }
            sim.Flags = flags;
        }

        private static SimInput BuildSimInput(in ActorState actor, in MatchInput input)
        {
            SimInput simInput = default;
            simInput.MoveX = input.MoveX;
            simInput.MoveY = input.MoveZ;
            simInput.JumpHeld = (input.Buttons & (uint)MatchButtons.Jump) != 0;
            simInput.HasView = true;
            simInput.Yaw = input.Yaw;
            simInput.Pitch = input.Pitch;
            simInput.Sequence = input.InputSeq;
            return simInput;
        }

        private static ActorFlags MergeSimFlags(ActorFlags matchFlags, in SimActor sim)
        {
            ActorFlags flags = matchFlags & (ActorFlags.Frozen | ActorFlags.Ready | ActorFlags.InputOverrun);
            if (sim.Grounded)
            {
                flags |= ActorFlags.Grounded;
            }
            if ((sim.Flags & SimActorFlags.Flag56) != 0)
            {
                flags |= ActorFlags.CanMove;
            }
            if ((sim.Flags & SimActorFlags.Flag61) != 0)
            {
                flags |= ActorFlags.SlowWalk;
            }
            if ((sim.Flags & SimActorFlags.Flag62) != 0)
            {
                flags |= ActorFlags.OnLadder;
            }
            if ((sim.Flags & SimActorFlags.Flag71) != 0)
            {
                flags |= ActorFlags.Surfing;
            }
            if (sim.PlatformIndex >= 0)
            {
                flags |= ActorFlags.OnPlatform;
            }
            return flags;
        }
    }
}
