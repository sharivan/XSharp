using XSharp.Engine;
using XSharp.Engine.Parity;
using XSharp.Engine.Players;
using Xunit;

namespace XSharp.Tests;

public sealed partial class X3TaskClockCaptureTests
{
    private sealed partial class FrostDisplayState
    {
        private readonly byte chips = initial[0x1FD7];
        private readonly bool zero = initial[0xA8E] != 0;
        private SnesBusterChargeControl.State previousCharge = initialCharge;
        public int ChargeVisits { get; private set; }
        public int PoseGates { get; private set; }

        // $04:AF13 precedes the charge and damage handlers. A weapon
        // switch has already selected the palette pair for this visit.
        public ChargeCall ChargeVisit(BaseEngine game)
        {
            var old = previousCharge;
            byte weapon = game.X3ChargeSelection;
            byte next = selection == weapon ? old.PaletteIndex : game.Player.NativeBusterChargeState.PaletteIndex;
            var clock = new X3ChargePaletteClock(old.PaletteLevel, old.PaletteTimer, next, weapon, zero, chips,
                old.FirstStored, old.SecondStored, old.SaberStored, (byte)health, game.Player.X3LogicCounter);
            var visit = clock.Advance();
            ++ChargeVisits;
            return new(clock, visit.Timer, visit.Next, visit.Copied, visit.Notify);
        }

        public SweepInput ProjectPlayer(SweepInput sweep, BaseEngine game, byte[] image, ChargeCall charge)
        {
            var display = sweep.Display;
            Assert.NotNull(display);
            Assert.Equal(charge, Assert.Single(display.Palette));

            // $04:8090 sees a new image before the transfer clears bit 7.
            // A repeated cell may leave it set through the follower pass.
            var armor = game.Player.X3Followers;
            byte next = armor.TransferImage!.Value;
            byte raw = (byte)(next | (next != pose || armor.PlayerPending!.Value ? 128 : 0));
            var gate = new X3PlayerPoseGate((byte)table, (byte)table, raw, pose);
            var request = new RequestCall(gate, gate.Requested);
            Assert.Equal(request, Assert.Single(display.Requests!));
            ++PoseGates;
            TransferCall[] transfers = [];
            if (gate.Requested)
            {
                var start = new X3PoseTransfer(0x09D8, false, raw, table, 0, 0);
                var end = start.Advance(image.AsSpan(5 * 0x8000, 0x8000), out _);
                Assert.Equal(next, end.Pose);
                transfers = [new(start, end)];
            }
            Assert.Equal(display.Transfers, transfers);
            return sweep with { Display = display with { Requests = [request], Transfers = transfers, Palette = [charge] } };
        }
    }
}
