using XSharp.Gameplay.X2;
using Xunit;

namespace XSharp.Tests;

public sealed partial class X2AirborneSearchTests
{
    // X2 USA $08:98DC, $08:9C09. The same gates are checked independently
    // in native_x2_neons_wall.py with a vertical wall at X160.
    [Theory]
    [InlineData(false, false, 0, 16548, 8)]
    [InlineData(false, false, 1, 16904, 18)]
    [InlineData(false, true, 0, 21412, 16)]
    [InlineData(false, true, 1, 21412, 16)]
    [InlineData(true, true, 0, 14154, 16)]
    [InlineData(true, true, 1, 14154, 16)]
    public void SecondShotUsesTheLiveWallWithoutClearingItsChargeGate(bool slide, bool jump,
        byte contact, int expected, byte mode)
    {
        foreach (byte parts in new byte[] { 1, 2 })
        {
            var p = WallPlayer(slide, contact, parts);
            ushort pressed = jump ? (ushort)0x8000 : (ushort)0;
            var work = X2PlayerDispatchWorkPlanner.MeasureNormal(p, new((ushort)(0x4100 | pressed), pressed, 0, 0),
                (x, y) => x is >= 160 and < 176 && y is >= 160 and < 224 ? (byte)0x3B : (byte)0);
            Assert.Equal(expected, work.IntrinsicMasterCycles);
            Assert.Equal(mode, work.Player.Mode);
            Assert.Equal(mode == 8 ? 2 : 0, work.Player.Substate);
            Assert.Equal(jump ? 153 : 154, work.Player.Motion.XRaw >> 8);
            Assert.Equal(jump ? 192 : 193, work.Player.Motion.YRaw >> 8);
            Assert.Equal(jump ? 64 : 0, work.Player.Timers.WalkGrace);
            Assert.Equal(p.Shot, work.Player.Shot);
            Assert.Equal(parts, work.Player.Arm.Charged7D);
            var mismatch = p with { Shot = p.Shot with { Active35 = 0 } };
            Assert.Throws<NotSupportedException>(() => X2PlayerDispatchWorkPlanner.MeasureNormal(mismatch,
                new((ushort)(0x4100 | pressed), pressed, 0, 0), (_, _) => 0x3B));
        }
    }

    private static X2PlayerDispatchState WallPlayer(bool slide, byte contact, byte parts) =>
        new()
        {
            Motion = new(153 << 8, 192 << 8, (short)(slide ? 256 : 376), (short)(slide ? 0 : -192), 376, -1408, 64),
            Animation = slide ? new(4, 0, 39, 0xA5F6) : new(1, 0, 0x99, 0xA52A),
            CachedFrame = (byte)(slide ? 39 : 25), Mode = (byte)(slide ? 18 : 8), Substate = 2,
            Timers = new(2, 8, 0, 0, 255, 0, (byte)(slide ? 64 : 0)),
            Descriptor20 = 0xA153, Flags11 = 0x62, Contacts2B = contact, SideTile2D = 0x3B,
            Wall = new(6, 2, -512), AirDashEquipped = true, HelmetEquipped = true,
            Shot = new(255, 9, 2, parts), Arm = new(64, 0, 0, 64) { Charged7D = parts }
        };

    // $08:BC19 and $BC4E. The empty pair of counters resumes charge
    // without skipping the wall search, palette reload or effect gate.
    [Theory]
    [InlineData(9, 0, 6, 22332, 0, 6)]
    [InlineData(18, 0, 6, 22332, 0, 6)]
    [InlineData(19, 0, 6, 23598, 4, 0)]
    [InlineData(20, 4, 0, 22392, 3, 0)]
    [InlineData(23, 1, 0, 27894, 2, 2)]
    [InlineData(27, 1, 2, 27892, 2, 0)]
    [InlineData(78, 2, 2, 22392, 1, 2)]
    [InlineData(79, 1, 2, 28008, 2, 0)]
    [InlineData(80, 2, 0, 22392, 1, 0)]
    [InlineData(81, 1, 0, 27894, 2, 2)]
    [InlineData(137, 1, 2, 27892, 2, 0)]
    [InlineData(138, 2, 0, 22392, 1, 0)]
    public void SecondShotUsesTheLiveWallWhileRecharging(byte count, byte timer, byte selector, int clocks,
        byte nextTimer, byte nextSelector)
    {
        var state = WallPlayer(false, 1, 0);
        var player = state with
        {
            Shot = new(255, count, (byte)(count < 20 ? 2 : count < 80 ? 4 : 6), 0),
            Arm = state.Arm with
            {
                TriggerA5 = (byte)(count < 20 ? 10 : 11), PaletteCountdown5A = timer,
                PaletteTimer5B = (byte)(count < 20 ? 0 : count < 80 ? 4 : 2), PaletteSelector82 = selector
            }
        };
        var work = X2PlayerDispatchWorkPlanner.MeasureNormal(player, new(0xC100, 0x8000, 0, 0),
            (x, y) => x is >= 160 and < 176 && y is >= 160 and < 224 ? (byte)0x3B : (byte)0);
        Assert.Equal(clocks, work.IntrinsicMasterCycles);
        Assert.Equal(16, work.Player.Mode);
        Assert.Equal(0, work.Player.Substate);
        Assert.Equal(count + 1, work.Player.Shot.Charge57);
        Assert.Equal(count < 19 ? 2 : count < 79 ? 4 : 6, work.Player.Shot.ChargeMode58);
        Assert.Equal(count < 19 ? 10 : 11, work.Player.Arm.TriggerA5);
        Assert.Equal(nextTimer, work.Player.Arm.PaletteCountdown5A);
        Assert.Equal(nextSelector, work.Player.Arm.PaletteSelector82);
        Assert.Equal(timer == 1, work.ArmDisplay.CopiedSelector.HasValue);
        Assert.Equal(count == 19, work.ChargeParticleRequested);
        Assert.Throws<NotSupportedException>(() => X2PlayerDispatchWorkPlanner.MeasureNormal(player,
            new(0x100, 0, 0, 0), (_, _) => 0));
    }

    [Theory]
    [InlineData(6, 2)]
    [InlineData(8, 2)]
    [InlineData(0x10, 0)]
    [InlineData(0x10, 2)]
    [InlineData(0x10, 4)]
    [InlineData(0x12, 0)]
    [InlineData(0x12, 2)]
    [InlineData(0x54, 1)]
    [InlineData(0x56, 0)]
    [InlineData(0x56, 1)]
    public void SecondShotUsesTheLiveWallStateOnImport(byte mode, byte substate)
    {
        foreach (byte active in new byte[] { 0, 1, 2 })
        {
            var ram = X2AirborneBusterWorkTests.Initial();
            var actor = ram.AsSpan(0x09D8);
            actor[2] = mode;
            actor[3] = substate;
            actor[0x35] = active;
            actor[0x50] = 255;
            actor[0x57] = 9;
            actor[0x7D] = 2;
            actor[0x7E] = 64;
            actor[0x8F] = 0;
            var loaded = X2AirborneBusterWorkTests.Load(ram).Player;
            Assert.Equal(mode, loaded.Mode);
            Assert.Equal(substate, loaded.Substate);
            Assert.Equal(active == 2, loaded.SecondArmInFlight);
            if (active == 2)
            {
                Assert.Equal(new X2JumpShotState(255, 9, 2, 2), loaded.Shot);
                Assert.Equal(2, loaded.Arm.Charged7D);
            }
        }
    }

    // $00:CEA4..CEA8 before movement against the wall is corrected at $CF1A.
    private static void CheckWallVisit(int display, X2PlayerDispatchWork work)
    {
        var player = work.Player;
        var expected = display switch
        {
            536 => (13292, 18, 0, 212323, 205402, 885, -640),
            537 => (22470, 18, 2, 211555, 205402, 256, 0),
            538 => (15390, 18, 2, 211555, 205402, 256, 0),
            539 => (19320, 16, 0, 211299, 205402, 256, 0),
            540 => (18050, 16, 2, 211299, 205402, 256, 0),
            541 => (10142, 16, 2, 211299, 205402, 256, 0),
            542 => (10142, 16, 2, 211299, 205402, 256, 0),
            543 => (14814, 16, 2, 211299, 205402, 256, 0),
            544 => (10846, 16, 4, 211299, 205402, -376, 1363),
            545 => (11636, 16, 4, 210923, 204103, -376, 1299),
            546 => (11636, 16, 4, 210547, 202868, -376, 1235),
            547 => (11660, 16, 4, 210171, 201697, -376, 1171),
            548 => (11772, 16, 4, 209795, 200590, -376, 1107),
            549 => (11636, 16, 4, 209419, 199547, -376, 1043),
            550 => (11636, 16, 4, 209043, 198568, -376, 979),
            551 => (11636, 16, 4, 208667, 197653, -376, 915),
            552 => (15518, 6, 2, 208667, 197653, -376, 915),
            553 => (12710, 6, 2, 209043, 196802, 376, 851),
            554 => (12700, 6, 2, 209419, 196015, 376, 787),
            555 => (12700, 6, 2, 209795, 195292, 376, 723),
            556 => (13382, 6, 2, 210171, 194633, 376, 659),
            557 => (12700, 6, 2, 210547, 194038, 376, 595),
            558 => (16374, 8, 2, 210923, 194102, 376, -64),
            559 => (12936, 8, 2, 211299, 194230, 376, -128),
            560 => (12936, 8, 2, 211675, 194422, 376, -192),
            561 => (21412, 16, 0, 211419, 194422, 376, -192),
            562 => (18032, 16, 2, 211419, 194422, 376, -192),
            563 => (11062, 16, 2, 211419, 194422, 376, -192),
            564 => (11062, 16, 2, 211419, 194422, 376, -192),
            565 => (15734, 16, 2, 211419, 194422, 376, -192),
            566 => (11766, 16, 4, 211419, 194422, -376, 1363),
            567 => (12556, 16, 4, 211043, 193123, -376, 1299),
            568 => (12580, 16, 4, 210667, 191888, -376, 1235),
            569 => (12692, 16, 4, 210291, 190717, -376, 1171),
            570 => (12556, 16, 4, 209915, 189610, -376, 1107),
            571 => (12556, 16, 4, 209539, 188567, -376, 1043),
            572 => (12556, 16, 4, 209163, 187588, -376, 979),
            573 => (13822, 16, 4, 208787, 186673, -376, 915),
            574 => (16498, 6, 2, 208787, 186673, -376, 915),
            575 => (13690, 6, 2, 209163, 185822, 376, 851),
            576 => (13680, 6, 2, 209539, 185035, 376, 787),
            577 => (19182, 6, 2, 209915, 184312, 376, 723),
            578 => (14362, 6, 2, 210291, 183653, 376, 659),
            579 => (19180, 6, 2, 210667, 183058, 376, 595),
            580 => (13680, 6, 2, 211043, 182527, 376, 531),
            581 => (19182, 6, 2, 211419, 182060, 376, 467),
            582 => (14362, 6, 2, 211795, 181657, 376, 403),
            583 => (23210, 18, 0, 211659, 181721, 376, -64),
            584 => (23394, 18, 2, 211659, 181721, 256, 0),
            585 => (21816, 18, 2, 211659, 181721, 256, 0),
            586 => (16314, 18, 2, 211659, 181721, 256, 0),
            587 => (25810, 18, 2, 211659, 181721, 256, 0),
            588 => (16352, 18, 2, 211659, 181721, 256, 0),
            589 => (25370, 16, 0, 211403, 181721, 256, 0),
            590 => (19150, 16, 2, 211403, 181721, 256, 0),
            591 => (16796, 16, 2, 211403, 181721, 256, 0),
            592 => (11160, 16, 2, 211403, 181721, 256, 0),
            593 => (21334, 16, 2, 211403, 181721, 256, 0),
            594 => (11974, 16, 4, 211403, 181721, -885, 1363),
            595 => (18154, 16, 4, 210518, 180422, -885, 1299),
            596 => (12654, 16, 4, 209633, 179187, -885, 1235),
            597 => (18156, 16, 4, 208748, 178016, -885, 1171),
            598 => (12654, 16, 4, 207863, 176909, -885, 1107),
            599 => (18154, 16, 4, 206978, 175866, -885, 1043),
            600 => (12654, 16, 4, 206093, 174887, -885, 979),
            601 => (18156, 16, 4, 205208, 173972, -885, 915),
            602 => (16536, 6, 2, 205208, 173972, -885, 915),
            603 => (19228, 6, 2, 206093, 173121, 885, 851),
            604 => (13718, 6, 2, 206978, 172334, 885, 787),
            605 => (19220, 6, 2, 207863, 171611, 885, 723),
            606 => (14400, 6, 2, 208748, 170952, 885, 659),
            607 => (22854, 8, 2, 209633, 171016, 885, -64),
            608 => (13916, 8, 2, 210518, 171144, 885, -128),
            609 => (19418, 8, 2, 211403, 171336, 885, -192),
            610 => (17528, 8, 2, 212288, 171592, 885, -256),
            611 => (19440, 8, 2, 213173, 171912, 885, -320),
            612 => (14052, 8, 2, 214058, 172296, 885, -384),
            613 => (19486, 8, 2, 214943, 172744, 885, -448),
            614 => (18656, 8, 2, 215828, 173256, 885, -512),
            615 => (19484, 8, 2, 216713, 173832, 885, -576),
            616 => (13984, 8, 2, 217598, 174472, 885, -640),
            617 => (27218, 4, 2, 217974, 173704, 376, 0),
            618 => (16672, 4, 2, 218350, 173448, 376, 0),
            619 => (18560, 4, 2, 218726, 173448, 376, 0),
            620 => (16672, 4, 2, 219102, 173192, 376, 0),
            621 => (31732, 20, 1, 219987, 172936, 885, 0),
            622 => (17322, 20, 1, 220872, 172424, 885, 0),
            623 => (25124, 20, 1, 221757, 172168, 885, 0),
            624 => (18528, 20, 1, 222642, 171656, 885, 0),
            625 => (18152, 20, 1, 223527, 171144, 885, 0),
            626 => (13332, 20, 1, 224412, 170632, 885, 0),
            627 => (24898, 20, 1, 225297, 170376, 885, 0),
            628 => (13332, 20, 1, 226182, 169864, 885, 0),
            629 => (18152, 20, 1, 227067, 169352, 885, 0),
            630 => (13332, 20, 1, 227952, 169096, 885, 0),
            631 => (25072, 20, 1, 228837, 168584, 885, 0),
            632 => (13356, 20, 1, 229722, 168072, 885, 0),
            633 => (18534, 20, 1, 230607, 167816, 885, 0),
            634 => (13462, 20, 1, 231492, 167816, 885, 0),
            635 => (25376, 20, 1, 232377, 167816, 885, 0),
            636 => (13462, 20, 1, 233262, 167816, 885, 0),
            637 => (18282, 20, 1, 234147, 167816, 885, 0),
            638 => (13462, 20, 1, 235032, 167816, 885, 0),
            639 => (25550, 20, 1, 235917, 167816, 885, 0),
            640 => (13462, 20, 1, 236802, 167816, 885, 0),
            641 => (18282, 20, 1, 237687, 167816, 885, 0),
            642 => (13462, 20, 1, 238572, 167816, 885, 0),
            643 => (24854, 20, 1, 239457, 167816, 885, 0),
            644 => (20286, 6, 0, 239457, 167816, 0, 1363),
            645 => (24772, 6, 2, 240342, 166517, 885, 1299),
            646 => (13680, 6, 2, 241227, 165282, 885, 1235),
            647 => (19180, 6, 2, 242112, 164111, 885, 1171),
            648 => (17292, 6, 2, 242997, 163004, 885, 1107),
            649 => (19182, 6, 2, 243882, 161961, 885, 1043),
            650 => (13680, 6, 2, 244767, 160982, 885, 979),
            651 => (19180, 6, 2, 245652, 160067, 885, 915),
            652 => (18352, 6, 2, 246537, 159216, 885, 851),
            653 => (19206, 6, 2, 247422, 158429, 885, 787),
            654 => (13816, 6, 2, 248307, 157706, 885, 723),
            655 => (19180, 6, 2, 249192, 157047, 885, 659),
            656 => (14362, 6, 2, 250077, 156452, 885, 595),
            657 => (22856, 8, 2, 250962, 156516, 885, -64),
            658 => (13916, 8, 2, 251847, 156644, 885, -128),
            659 => (19416, 8, 2, 252732, 156836, 885, -192),
            660 => (17884, 18, 0, 253105, 157092, 885, -256),
            661 => (28896, 18, 2, 252593, 157092, 256, 0),
            662 => (20310, 18, 2, 252593, 157092, 256, 0),
            663 => (20672, 16, 0, 252337, 157092, 256, 0),
            664 => (19090, 16, 2, 252337, 157092, 256, 0),
            665 => (16662, 16, 2, 252337, 157092, 256, 0),
            666 => (11160, 16, 2, 252337, 157092, 256, 0),
            667 => (21332, 16, 2, 252337, 157092, 256, 0),
            668 => (11974, 16, 4, 252337, 157092, -885, 1363),
            669 => (18156, 16, 4, 251452, 155793, -885, 1299),
            670 => (12654, 16, 4, 250567, 154558, -885, 1235),
            671 => (18154, 16, 4, 249682, 153387, -885, 1171),
            672 => (12654, 16, 4, 248797, 152280, -885, 1107),
            673 => (18156, 16, 4, 247912, 151237, -885, 1043),
            674 => (12678, 16, 4, 247027, 150258, -885, 979),
            675 => (18290, 16, 4, 246142, 149343, -885, 915),
            676 => (16536, 6, 2, 246142, 149343, -885, 915),
            677 => (19230, 6, 2, 247027, 148492, 885, 851),
            678 => (17392, 8, 2, 247912, 148556, 885, -64),
            679 => (19454, 8, 2, 248797, 148684, 885, -128),
            680 => (13954, 8, 2, 249682, 148876, 885, -192),
            681 => (23030, 8, 2, 250567, 149132, 885, -256),
            682 => (13916, 8, 2, 251452, 149452, 885, -320),
            683 => (19416, 8, 2, 252337, 149836, 885, -384),
            684 => (13916, 8, 2, 253222, 150284, 885, -448),
            685 => (24090, 8, 2, 254107, 150796, 885, -512),
            686 => (13916, 8, 2, 254992, 151372, 885, -576),
            _ => throw new ArgumentOutOfRangeException(nameof(display))
        };
        Assert.Equal(expected, (work.IntrinsicMasterCycles, (int)player.Mode, (int)player.Substate,
            player.Motion.XRaw, player.Motion.YRaw, (int)player.Motion.VelocityX, (int)player.Motion.VelocityY));
        Assert.Equal(display <= 562 ? 9 : display - 553, player.Shot.Charge57);
        Assert.Equal(display < 573 ? 2 : display < 633 ? 4 : 6, player.Shot.ChargeMode58);
        if (display == 540)
            Assert.Equal(new X2WallKickFlash(2, 839, 786, 0x64), work.WallKick);
        else if (display == 562)
            Assert.Equal(new X2WallKickFlash(2, 839, 777, 0x64), work.WallKick);
        else if (display == 590)
            Assert.Equal(new X2WallKickFlash(2, 839, 727, 0x64), work.WallKick);
        else if (display == 664)
            Assert.Equal(new X2WallKickFlash(2, 999, 631, 0x64), work.WallKick);
        else
            Assert.Null(work.WallKick);
    }
}
