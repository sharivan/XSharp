using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Parity;
using Xunit;

namespace XSharp.Tests;

public sealed partial class X3TaskClockCaptureTests
{
    private sealed partial class FrostActorWalk
    {
        private ulong vacantSmall;
        public int VacantEffect { get; private set; }
        public int VacantSmall(int? claimed = null)
        {
            ulong slots = vacantSmall;
            if (claimed is int first) slots &= ~(1UL << first);
            return System.Numerics.BitOperations.TrailingZeroCount(slots | 1UL << 40);
        }

        private void SampleVacancies(Dictionary<ushort, Slot> slots)
        {
            vacantSmall = (1UL << 40) - 1;
            foreach (ushort page in slots.Keys)
                if (page is >= 0x1818 and < 0x1D18) vacantSmall &= ~(1UL << ((page - 0x1818) / 32));
            VacantEffect = 0;
            while (VacantEffect < 12 && slots.ContainsKey((ushort)(0x0B48 + 32 * VacantEffect)))
                ++VacantEffect;
        }
    }

    private sealed partial class FrostDisplayState
    {
        private byte tapWindow = initial[X + 0x51], tapMask = initial[X + 0x53];
        private byte tapPhase = initial[X + 0x54], dustBudget = initial[X + 0x75];
        public int MovementClocks { get; private set; }
        public int TapClocks { get; private set; }
        public int WalkCalls { get; private set; }
        public int DashCalls { get; private set; }
        public int PrepareCalls { get; private set; }
        public int TapCalls { get; private set; }

        public SweepInput ProjectActions(SweepInput sweep, BaseEngine game, FrostActorWalk actors, byte[] task)
        {
            var charge = game.Player.NativeBusterChargeState;
            var old = previousCharge;
            ushort held = mapped.Held;
            byte pressed = (byte)(mapped.Pressed >> 8);
            bool fire = (held & 0x4000) != 0;
            bool dashPressed = (mapped.Pressed & 0x80) != 0;
            bool locked = lockInput != 0;
            // +A3 selects a separate setup on entry to and exit from
            // recovery. The direction window still ages on those visits.
            bool transition = locked != (lastAction == 0x18);
            bool right = (prepass.Flags11 & 64) != 0;
            byte cleanup = fire && old.Phase != 0 ? (byte)32 : (byte)0;
            int work = X3PlayerActionClock.Cleanup(cleanup, out byte cleared);

            PrepareInput? setup = null;
            TapInput? tap = null;
            if (!transition && !locked && (pressed & 0x4B) == 0 && tapPhase == 0 &&
                (fire ? old.Phase is 4 or 6 : old.Phase == 0) &&
                (!dashPressed || lastAction == 4 && right && game.Player.State == PlayerState.PRE_DASH))
            {
                work += X3PlayerActionClock.Prepare(old.Phase, old.Counter, out byte level,
                    out byte timer, dashPressed);
                setup = new(old.Phase, old.Counter, level, timer, dashPressed);
                ++PrepareCalls;
            }
            else if (!transition && !dashPressed)
            {
                tap = ProjectTap(sweep, actors, task, fire, pressed, locked);
                (tapWindow, tapMask, tapPhase) = (tap.After.Window, tap.After.Mask, tap.After.Phase);
                ++TapCalls;
            }
            else if (tapPhase == 2 && --tapWindow == 0) tapPhase = 0;
            Assert.Equal(sweep.Taps, tap);

            WalkInput? walk = null;
            DashInput? dash = null;
            byte direction = (byte)((held >> 8) & 3);
            if (lastAction == 4 && pose is >= 3 and <= 12 && game.Player.State == PlayerState.WALK &&
                (pressed & 0xC0) == 0 && direction is 1 or 2)
            {
                bool left = direction == 2;
                work += X3PlayerActionClock.Walking(left, prepass.Kind2E, prepass.VelocityX, out byte facing);
                walk = new(left, prepass.Kind2E, prepass.VelocityX, facing);
                ++WalkCalls;
            }
            if (game.Player.State is PlayerState.PRE_DASH or PlayerState.DASH &&
                !locked && (pressed & 0xC0) == 0 && (held & 0x380) == 0x180 && game.Player.Direction == Direction.RIGHT)
            {
                bool startup = lastAction != 0x14;
                byte budget = startup ? (byte)0 : dustBudget;
                byte logic = game.Player.X3LogicCounter;
                int? first = budget < 6 && (logic & 3) == 0 ? actors.VacantSmall() : null;
                work += X3PlayerActionClock.Dash(startup, budget, logic, false, false, first, out dustBudget);
                int? spark = null;
                if (pose == 55 && game.Player.X3Followers.TransferImage == 56)
                {
                    spark = actors.VacantSmall(first);
                    work += X3MovementSparkClock.GroundRequest(spark.Value, first);
                }
                dash = new(startup, budget, logic, false, false, first, dustBudget, spark);
                ++DashCalls;
            }

            Assert.NotNull(sweep.Action);
            var action = new ActionInput(sweep.Action.Other, cleanup, cleared, setup, walk, dash);
            Assert.Equal(sweep.Action, action);
            if (setup != null) Assert.Equal((charge.Phase, charge.Counter), (setup.LevelAfter, setup.TimerAfter));
            if (tap != null) Assert.Equal((charge.Phase, charge.Counter), (tap.After.Level, tap.After.Timer));
            MovementClocks += work;
            return sweep with { Action = action, Taps = tap };
        }

        private TapInput ProjectTap(SweepInput sweep, FrostActorWalk actors, byte[] task,
            bool fire, byte pressed, bool locked)
        {
            var old = previousCharge;
            var before = new X3PlayerTapClock(tapWindow, tapMask, tapPhase, old.Counter, old.Phase, 0);
            X3ChargeStart? start = null;
            if (!locked && fire && old.Phase == 2 && old.Counter == 19)
                start = new(task[0x9D4], initial[X + 0xA5], false, actors.VacantEffect);
            var after = before.Advance(fire, pressed, locked, start, out var effect, out int work);
            ThresholdInput? threshold = null;
            if (start is { } request && effect is { } result)
            {
                // The effect reservation and the queue command are
                // observable before the first particle controller call.
                Assert.Equal(task[0x9D3], result.Next);
                Assert.Equal((ushort?)task[0x9A2 + request.Cursor], result.Command);
                Assert.Equal(0x0B48 + request.FirstFree!.Value * 32, Assert.Single(sweep.Particles!.Calls).Entry.Page);
                threshold = new(request.Cursor, request.Latch, request.Suppressed, request.FirstFree, result.Next,
                    result.Latch, result.Command, result.Slot, result.Family, result.Blink, result.Index);
            }
            TapClocks += work;
            Assert.NotNull(sweep.Taps);
            return new(before, fire, pressed, locked, after, sweep.Taps.Other, threshold);
        }
    }
}
