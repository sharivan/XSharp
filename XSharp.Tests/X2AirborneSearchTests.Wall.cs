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
            var p = new X2PlayerDispatchState
            {
                Motion = new(153 << 8, 192 << 8, (short)(slide ? 256 : 376), (short)(slide ? 0 : -192), 376, -1408, 64),
                Animation = slide ? new(4, 0, 39, 0xA5F6) : new(1, 0, 0x99, 0xA52A),
                CachedFrame = (byte)(slide ? 39 : 25), Mode = (byte)(slide ? 18 : 8), Substate = 2,
                Timers = new(2, 8, 0, 0, 255, 0, (byte)(slide ? 64 : 0)),
                Descriptor20 = 0xA153, Flags11 = 0x62, Contacts2B = contact, SideTile2D = 0x3B,
                Wall = new(6, 2, -512), AirDashEquipped = true, HelmetEquipped = true,
                Shot = new(255, 9, 2, parts), Arm = new(64, 0, 0, 64) { Charged7D = parts }
            };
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
            _ => throw new ArgumentOutOfRangeException(nameof(display))
        };
        Assert.Equal(expected, (work.IntrinsicMasterCycles, (int)player.Mode, (int)player.Substate,
            player.Motion.XRaw, player.Motion.YRaw, (int)player.Motion.VelocityX, (int)player.Motion.VelocityY));
        Assert.Equal(9, player.Shot.Charge57);
        if (display == 540)
            Assert.Equal(new X2WallKickFlash(2, 839, 786, 0x64), work.WallKick);
        else if (display == 562)
            Assert.Equal(new X2WallKickFlash(2, 839, 777, 0x64), work.WallKick);
        else
            Assert.Null(work.WallKick);
    }
}
