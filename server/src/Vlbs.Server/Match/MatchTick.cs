namespace Vlbs.Server.Match
{
    public static partial class MatchTick
    {
        public const int StateRateHz = 20;

        public static void Step(MatchRoom room)
        {
            RoomState state = room.State;
            if (state.Stage == MatchStage.Closed)
            {
                return;
            }
            if (state.Stage == MatchStage.Lobby)
            {
                DrainCommands(room);
                return;
            }
            state.Tick++;
            DrainCommands(room);
            if (room.IsClosed)
            {
                return;
            }
            MatchLifecycle.TickOfflineGrace(room);
            if (room.IsClosed || state.Frozen)
            {
                return;
            }
            if (state.Phase == MatchPhase.Running)
            {
                AdvanceActors(room);
                AdvanceRoundTimer(room);
            }
            EmitStates(room);
        }

        private static void DrainCommands(MatchRoom room)
        {
            MatchCommand command;
            while (!room.IsClosed && room.Commands.TryDequeue(out command))
            {
                ApplyCommand(room, in command);
            }
        }

        private static void ApplyCommand(MatchRoom room, in MatchCommand command)
        {
            RoomState state = room.State;
            switch (command.Kind)
            {
                case MatchCommandKind.ActorJoin:
                    MatchLifecycle.Join(room, command.AccountId, command.Team);
                    break;
                case MatchCommandKind.ActorLeave:
                    ApplyLeave(room, in command);
                    break;
                case MatchCommandKind.ActorOffline:
                    ApplyOffline(room, in command);
                    break;
                case MatchCommandKind.ActorReconnect:
                    ApplyReconnect(room, in command);
                    break;
                case MatchCommandKind.Freeze:
                    MatchLifecycle.Freeze(room);
                    break;
                case MatchCommandKind.Unfreeze:
                    MatchLifecycle.Unfreeze(room);
                    break;
                case MatchCommandKind.Close:
                    MatchLifecycle.Close(room);
                    break;
                default:
                    ApplyActorCommand(room, in command);
                    break;
            }
        }

        private static void ApplyLeave(MatchRoom room, in MatchCommand command)
        {
            if (command.AccountId != 0)
            {
                MatchLifecycle.Leave(room, command.AccountId);
                return;
            }
            int slot;
            if (room.TryGetSlotByActorId(command.ActorId, out slot))
            {
                MatchLifecycle.RemoveActor(room, slot);
            }
        }

        private static void ApplyOffline(MatchRoom room, in MatchCommand command)
        {
            int slot = ResolveSlot(room, in command);
            if (slot >= 0)
            {
                MatchLifecycle.SetOffline(room, slot + 1);
            }
        }

        private static void ApplyReconnect(MatchRoom room, in MatchCommand command)
        {
            long accountId = command.AccountId;
            if (accountId == 0)
            {
                int slot = ResolveSlot(room, in command);
                if (slot < 0)
                {
                    return;
                }
                accountId = room.State.Actors[slot].AccountId;
            }
            MatchLifecycle.Reconnect(room, accountId);
        }

        private static void ApplyActorCommand(MatchRoom room, in MatchCommand command)
        {
            RoomState state = room.State;
            int slot = ResolveSlot(room, in command);
            if (slot < 0)
            {
                return;
            }
            ref ActorState actor = ref state.Actors[slot];
            switch (command.Kind)
            {
                case MatchCommandKind.Ready:
                    MatchLifecycle.SetReady(room, actor.ActorId, command.Param != 0);
                    break;
                case MatchCommandKind.RequestSnapshot:
                    room.Outbox.MarkNeedsSnapshot(actor.ActorId);
                    break;
                case MatchCommandKind.SelectSlot:
                    ApplySelectSlot(room, ref actor, command.Param);
                    break;
                case MatchCommandKind.Respawn:
                    if (state.Stage == MatchStage.Match && actor.Status == ActorStatus.Online)
                    {
                        ApplyRespawn(room, slot, ref actor);
                    }
                    break;
            }
        }

        private static void ApplySelectSlot(MatchRoom room, ref ActorState actor, uint param)
        {
            int slot = (int)(param & 0xFFu);
            if (slot > MatchInput.MaxSlot || actor.EquipmentSlot == slot)
            {
                return;
            }
            actor.EquipmentSlot = slot;
            MatchLifecycle.EmitEvent(room, MatchEventType.WeaponSwitch, actor.ActorId, (uint)slot);
        }

        private static void ApplyRespawn(MatchRoom room, int slot, ref ActorState actor)
        {
            SpawnPlacement placement = room.Spawns.ResolveTeam(actor.Team, ref room.State.Rng, true);
            if (!placement.Success)
            {
                return;
            }
            MatchLifecycle.ApplySpawn(room, slot, in placement);
            MatchLifecycle.EmitEvent(room, MatchEventType.Respawn, actor.ActorId, (uint)placement.Source);
        }

        private static int ResolveSlot(MatchRoom room, in MatchCommand command)
        {
            if (command.ActorId > 0)
            {
                int slot;
                return room.TryGetSlotByActorId(command.ActorId, out slot) ? slot : -1;
            }
            return command.AccountId == 0 ? -1 : room.FindSlotByAccountId(command.AccountId);
        }

        private static void AdvanceActors(MatchRoom room)
        {
            uint mask = room.State.ActiveMask;
            while (mask != 0)
            {
                uint bit = mask & (~mask + 1);
                int slot = FirstSlot(bit);
                mask &= mask - 1;
                ref ActorState actor = ref room.State.Actors[slot];
                if (actor.Status == ActorStatus.Online)
                {
                    StepActor(room, slot, ref actor);
                }
            }
        }

        private static void StepActor(MatchRoom room, int slot, ref ActorState actor)
        {
            RoomState state = room.State;
            MatchInputRing ring = room.InputRings[slot];
            long overrun = ring.OverrunCount;
            ActorInputState inputState = state.Inputs[slot];
            if (overrun != inputState.SeenOverrunCount)
            {
                inputState.SeenOverrunCount = overrun;
                actor.Flags |= ActorFlags.InputOverrun;
                state.InputOverrunMask |= 1u << slot;
                state.TotalInputOverruns++;
                room.Outbox.MarkNeedsSnapshot(actor.ActorId);
            }
            bool gotNew;
            ReadInputs(ring, ref inputState, ref actor, out gotNew);
            MatchInput effective = BuildEffectiveInput(room.Config, inputState, actor, gotNew);
            state.Inputs[slot] = inputState;
            StepMovement(room, slot, ref actor, in effective);
        }

        private static void ReadInputs(MatchInputRing ring, ref ActorInputState inputState,
            ref ActorState actor, out bool gotNew)
        {
            gotNew = false;
            uint latestSeq = actor.LastInputSeq;
            MatchInput latest = inputState.LastInput;
            MatchInput incoming;
            while (ring.TryRead(out incoming))
            {
                if (!incoming.IsValid())
                {
                    continue;
                }
                if (inputState.HasInput && incoming.InputSeq <= latestSeq)
                {
                    continue;
                }
                latest = incoming;
                latestSeq = incoming.InputSeq;
                inputState.HasInput = true;
                gotNew = true;
            }
            if (!gotNew)
            {
                if (inputState.HasInput)
                {
                    inputState.TicksSinceInput++;
                }
                return;
            }
            inputState.LastInput = latest;
            inputState.TicksSinceInput = 0;
            actor.LastInputSeq = latestSeq;
        }

        private static MatchInput BuildEffectiveInput(MatchConfig config, in ActorInputState inputState,
            in ActorState actor, bool gotNew)
        {
            if (!inputState.HasInput)
            {
                MatchInput idle = default;
                idle.Yaw = actor.Yaw;
                idle.Pitch = actor.Pitch;
                idle.Slot = (byte)actor.EquipmentSlot;
                return idle;
            }
            if (!gotNew && inputState.TicksSinceInput > config.InputHoldTicks)
            {
                return MatchInput.Stop(in inputState.LastInput);
            }
            return inputState.LastInput;
        }

        private static void AdvanceRoundTimer(MatchRoom room)
        {
            RoomState state = room.State;
            if (state.PhaseTicksLeft > 0)
            {
                state.PhaseTicksLeft--;
            }
            if (state.PhaseTicksLeft == 0)
            {
                state.Phase = MatchPhase.Ended;
                MatchLifecycle.EmitEvent(room, MatchEventType.MatchEnd, 0, 0);
            }
        }

        private static void EmitStates(MatchRoom room)
        {
            RoomState state = room.State;
            state.StateAccumulator += StateRateHz;
            if (state.StateAccumulator < state.TickRate)
            {
                return;
            }
            state.StateAccumulator -= state.TickRate;
            uint mask = state.ActiveMask;
            while (mask != 0)
            {
                int slot = FirstSlot(mask & (~mask + 1));
                mask &= mask - 1;
                ActorState actor = state.Actors[slot];
                if (actor.Status != ActorStatus.Online)
                {
                    continue;
                }
                OutboxItem item = new OutboxItem();
                item.Kind = OutboxKind.State;
                item.Channel = OutboxChannel.Sequenced;
                item.Delivery = OutboxDelivery.Sequenced;
                item.RoomId = room.Config.RoomId;
                item.ActorId = actor.ActorId;
                item.Sequence = ++room.StateSeq;
                room.Outbox.TryWriteSequenced(item);
            }
        }

        private static int FirstSlot(uint bit)
        {
            int slot = 0;
            while ((bit & 1u) == 0)
            {
                bit >>= 1;
                slot++;
            }
            return slot;
        }
    }
}
