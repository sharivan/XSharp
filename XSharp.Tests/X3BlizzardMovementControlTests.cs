using System.Security.Cryptography;
using XSharp.Bosses.X3;
using XSharp.Engine;
using XSharp.Math.Fixed.Geometry;
using Xunit;
using Body = XSharp.Bosses.X3.BlizzardBuffaloControl;
using Phase = XSharp.Bosses.X3.BlizzardBuffaloControl.Phase;

namespace XSharp.Tests;

public sealed class X3BlizzardMovementControlTests
{
    private static readonly Vector Camera = new(5888, 768);

    [Fact]
    public void EntryRequestsTheHelperOnceAndCountsTheFirstChargeAsMovementSixtyFive()
    {
        var body = new Body((160, 90));
        var room = new Body.Input((0, 256), (60, 400));
        int helpers = 0, trails = 0;
        for (int i = 0; i < 500 && body.State != Phase.Charging; i++)
        {
            var result = body.Advance(room, () => 1);
            if (result.RequestHelper)
            {
                helpers++;
                Assert.Equal(Phase.Entering, body.State);
                Assert.False(result.RequestTrail);
            }
            if (result.RequestTrail)
            {
                trails++;
                Assert.Equal(new Vector(360 - trails * 10, 431), result.TrailOrigin);
            }
        }
        Assert.Equal((Phase.Charging, 1, 12), (body.State, helpers, trails));
        var wall = body.Advance(room with { SideContact = true, ResolvedOrigin = (150, 399) }, () => 1);
        Assert.True(wall.RequestTrail);
        Assert.True(wall.Shake);
        Assert.Equal(new Vector(229, 431), wall.TrailOrigin);
        Assert.Equal(new Vector(150, 399), body.Origin);
        Assert.Equal(Phase.ChargePause, body.State);
        Assert.False(body.Advance(room, () => 1).RequestTrail);
    }

    [Fact]
    public void HelperFollowsIntegerAnchorsRestartsAfterHidingAndRetiresWithItsOwner()
    {
        var c = new BlizzardMovementControl();
        c.InitializeHelper();
        Assert.Equal((true, false, 0x62, 2), (c.Active, c.Visible, c.Group, c.Selector));
        var anchor = new Vector(6080.75, 911.5);
        int[] poses = [8, 9, 9, 10, 10, 8];
        foreach (int pose in poses)
        {
            c.Advance(Camera, Phase.Entering, anchor, Direction.LEFT);
            Assert.Equal((new Vector(6106, 907), Direction.LEFT, pose), (c.Origin, c.Facing, c.Frame));
            Assert.True(c.Visible);
        }
        c.Advance(Camera, Phase.Charging, anchor, Direction.RIGHT);
        Assert.Equal(new Vector(6054, 907), c.Origin);
        c.Advance(Camera, Phase.ChargePause, anchor, Direction.RIGHT);
        Assert.Equal((true, 9), (c.Visible, c.Frame));
        c.Advance(Camera, Phase.ChargeRecovery, anchor, Direction.RIGHT);
        Assert.Equal((true, false, 0), (c.Active, c.Visible, c.Age));
        c.Advance(Camera, Phase.GrabRun, anchor, Direction.RIGHT);
        Assert.Equal((true, 8), (c.Visible, c.Frame));
        c.Advance(Camera, Phase.Defeated, anchor, Direction.RIGHT);
        Assert.False(c.Active || c.Visible);
        c.Advance(Camera, Phase.Entering, anchor, Direction.RIGHT);
        Assert.False(c.Active);
    }

    [Theory]
    [InlineData(Phase.Braking, false)]
    [InlineData(Phase.PreparingCharge, false)]
    [InlineData(Phase.PreparingGrab, false)]
    [InlineData(Phase.GrabRun, true)]
    [InlineData(Phase.Carrying, true)]
    [InlineData(Phase.ReleasedRun, true)]
    [InlineData(Phase.Slam, true)]
    [InlineData(Phase.GrabRecovery, false)]
    [InlineData(Phase.Stagger, false)]
    [InlineData(Phase.Beam, false)]
    public void HelperUsesTheMovementLatchAcrossTheGrabSequence(Phase phase, bool shown)
    {
        var c = new BlizzardMovementControl();
        c.InitializeHelper();
        c.Advance(Camera, phase, (6080, 911));
        Assert.Equal(shown, c.Visible);
        Assert.True(c.Active);
        c.Advance(Camera);
        Assert.False(c.Active);
    }

    [Fact]
    public void HiddenByCameraStillClocksAndCanReturnToView()
    {
        var c = new BlizzardMovementControl();
        c.InitializeHelper();
        c.Advance(Camera, Phase.Charging, (6150, 900), Direction.LEFT);
        Assert.Equal((6176, false, 1), (c.Origin.X.Floor(), c.Visible, c.Age));
        c.Advance(Camera, Phase.Charging, (6149, 900), Direction.LEFT);
        Assert.Equal((6175, true, 9), (c.Origin.X.Floor(), c.Visible, c.Frame));
        c.Advance(Camera, Phase.Charging, (5882, 900), Direction.RIGHT);
        Assert.True(c.Visible);
        c.Advance(Camera, Phase.Charging, (5881, 900), Direction.RIGHT);
        Assert.False(c.Visible);
        Assert.True(c.Active);
    }

    [Fact]
    public void TrailAdvancesBeforeSubmissionAndRetiresAfterItsTerminalMovement()
    {
        var c = new BlizzardMovementControl();
        c.InitializeTrail((6120, 943));
        Assert.Equal((0x17, 0, 3, false), (c.Group, c.Selector, c.Frame, c.Visible));
        Assert.Equal(new Vector(0, -0.75), c.Velocity);
        int[] frames = [3,3,3,3,3, 4,4,4,4,4, 5,5,5,5,5, 6,6,6, 7,7,7, 31,31,31];
        for (int i = 0; i < frames.Length; i++)
        {
            c.Advance(Camera);
            Assert.Equal((true, true, frames[i]), (c.Active, c.Visible, c.Frame));
            Assert.Equal(new Vector(6120, 943 - 0.75 * (i + 1)), c.Origin);
        }
        c.Advance(Camera);
        Assert.False(c.Active || c.Visible);
        Assert.Equal(new Vector(6120, 925), c.Origin);
        c.Advance(Camera);
        Assert.Equal(24, c.Age);
    }

    [Fact]
    public void SlotSelectionRespectsHolesAndDoesNotReplaceAnExistingEffect()
    {
        const ulong full = (1UL << 40) - 1;
        Assert.Equal(0, BlizzardMovementControl.FirstFreeSlot(0));
        Assert.Equal(3, BlizzardMovementControl.FirstFreeSlot(0b10111));
        Assert.Equal(39, BlizzardMovementControl.FirstFreeSlot(full >> 1));
        Assert.Equal(-1, BlizzardMovementControl.FirstFreeSlot(full));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void SnapshotResumesBothEffectClocks(bool named)
    {
        var helper = new BlizzardMovementControl();
        var trail = new BlizzardMovementControl();
        helper.InitializeHelper();
        trail.InitializeTrail((6120, 943));
        for (int i = 0; i < 9; i++)
        {
            helper.Advance(Camera, Phase.Carrying, (6060, 910));
            trail.Advance(Camera);
        }
        var a = BossSnapshot.Restore(helper, named);
        var b = BossSnapshot.Restore(trail, named);
        for (int i = 0; i < 16; i++)
        {
            Phase phase = i < 5 ? Phase.Carrying : i < 10 ? Phase.GrabRecovery : Phase.Charging;
            helper.Advance(Camera, phase, (6060 + i, 910));
            a.Advance(Camera, phase, (6060 + i, 910));
            trail.Advance(Camera);
            b.Advance(Camera);
            Assert.Equal((helper.Active, helper.Visible, helper.Origin, helper.Age, helper.Frame),
                (a.Active, a.Visible, a.Origin, a.Age, a.Frame));
            Assert.Equal((trail.Active, trail.Visible, trail.Origin, trail.Age, trail.Frame),
                (b.Active, b.Visible, b.Origin, b.Age, b.Frame));
        }
        Assert.False(b.Active);
    }

    private sealed class SourceFactAttribute : FactAttribute
    {
        public SourceFactAttribute()
        {
            if (!File.Exists(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X3")))
                Skip = "Set XSHARP_TEST_ROM_X3 to verify the movement effects.";
        }
    }

    [SourceFact]
    public void MovementEffectFactoriesClocksAndAnchorsMatchTheLocalSource()
    {
        byte[] rom = File.ReadAllBytes(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X3")!);
        if (rom.Length % 32768 == 512) rom = rom[512..];
        Assert.Equal("B226F7EC59283B05C1E276E2F433893F45027CAC", Convert.ToHexString(SHA1.HashData(rom)));
        void Match(int address, int size, string expected)
        {
            int offset = ((address & 0x7F0000) >> 1) | (address & 0x7FFF);
            Assert.Equal(expected, Convert.ToHexString(SHA256.HashData(rom.AsSpan(offset, size))));
        }
        Match(0x03CDB1, 0x57, "E00B528296461F306EB15C2EC08253D51F769B92A7A737E15F5A5A41F1B1B9A5");
        Match(0x01CFC2, 0x63, "84B2E84F6A0062CA25532C3E9B20396E640A6B697454C90D3ECEBB6D5B47F889");
        Match(0x02DF8A, 0x6C, "E22539CF8ADA01C31CC500CB39632F9BBEF34179B730A3A2F7DB7B1799C64C1C");
        Match(0x02F35B, 0x14, "5AA75ABAD89F140C21A0737AE480A3F7AD46EC9D2E76FE6042543811A8DA8F6B");
        Match(0x3FB5E1, 0x0B, "CDDC8E263F38B2656A1DE6D27D661381703205DF17F5E9AFCA7E39BA97FBAECE");
        Match(0x3FA98E, 0x17, "CDF342D60278DFAA17B411782F017AE51C044A457379F5363786BFB0597FD00E");
        Match(0x06D9FA, 6, "88F679FC34FF05DFE494C5EB0C556EBC1B37ECDEE94E6E4258ACDED08E69F0CE");
    }
}
