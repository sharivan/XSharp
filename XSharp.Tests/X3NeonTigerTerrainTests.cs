using XSharp.Bosses.X3;
using XSharp.Engine.Collision;
using XSharp.Math.Fixed.Geometry;
using XSharp.Tools.Enemies;
using Xunit;
using static XSharp.Bosses.X3.NeonTigerTerrain;

namespace XSharp.Tests;

public sealed class X3NeonTigerTerrainTests
{
    private sealed class SourceFactAttribute : FactAttribute
    {
        public SourceFactAttribute()
        {
            if (!File.Exists(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X3")))
                Skip = "Set XSHARP_TEST_ROM_X3 to the supplied X3 image.";
        }
    }

    [Fact]
    public void ChargeThroughRecoveryMatchesTheBodyAndDisplayedPaletteOnEveryVisit()
    {
        var map = X3BossTerrainFixture.Arena("08");
        var tiger = new NeonTigerControl((7632, 1408));
        var room = new NeonTigerInput((7470, 1455), (7424, 1280))
        {
            PlayerGrounded = true,
            Probe = (origin, velocity, flight) => Resolve(origin, velocity, flight, map)
        };
        for (int i = 0; i < 3 + 66 + 10 + 50 + 66; i++) tiger.Advance(room);
        tiger.Advance(room with { Damage = 23 });
        for (int i = 1; i < 270; i++) tiger.Advance(room); // First idle and traverse, then idle again.
        Assert.Equal(9, tiger.Health);

        string csv = Path.Combine(NativeLevelAnimationTests.Root, "docs/bosses/review/neon-tiger/charge.csv");
        int update = 2076;
        foreach (string line in File.ReadLines(csv).Skip(1))
        {
            var row = Array.ConvertAll(line.Split(','), int.Parse);
            Assert.Equal(update++, row[0]);
            var result = tiger.Advance(room with { Player = (row[1], row[2]), Random = 2 });
            Assert.Equal(row[0] == 2155, result.Projectile is { Kind: NeonTigerProjectileKind.GroundClaw });
            Assert.Equal((row[4], row[5], row[6]), ((int)tiger.Action, tiger.Step, tiger.Pose));
            Assert.Equal(At(row[7], row[8]), tiger.Origin);
            Assert.Equal(At(row[9], row[10]), tiger.Velocity);
            Assert.Equal((row[11], row[12], row[14]), (tiger.ChargeLevel, tiger.Timer, tiger.Receiver));
            string suffix = row[13] switch { 0 => "", 255 => ".ChargeBlack", int n => $".Charge{n}" };
            Assert.Equal("X3.NeonTiger" + suffix, NeonTigerPalette.Body(tiger, row[3]));
        }
        Assert.Equal(2312, update);

        static Vector At(int x, int y) => new(XSharp.Math.Fixed.FixedSingle.FromSubpixels(x),
            XSharp.Math.Fixed.FixedSingle.FromSubpixels(y));
    }

    [SourceFact]
    public void ProjectileAndWindupRowsMatchTheStagePaletteTable()
    {
        var rom = RomImage.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X3")!);
        for (int row = 0; row < 4; row++)
            for (int i = 0; i < 16; i++)
                Assert.Equal(rom.Number(0x0CEC28 + row * 32 + i * 2, 2), (int) NeonTigerPalette.Row(row)[i]);
    }

    [SourceFact]
    public void BodySelectsNarrowTerrainBoundsAndUsesTheFlightLatch()
    {
        var rom = RomImage.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X3")!);
        Assert.Equal("B226F7EC59283B05C1E276E2F433893F45027CAC", rom.Sha1);
        int descriptor = 0x060000 | rom.Number(0x13DD80, 2);
        Assert.Equal(0x06ECA1, descriptor);
        Assert.Equal(0, rom.Number(descriptor + 5, 2));
        Assert.Equal(14, rom.Number(descriptor + 7));
        Assert.Equal(24, rom.Number(descriptor + 8));
        Assert.Equal(4, rom.Number(descriptor + 9));
        foreach (int address in new[] { 0x13DDCB, 0x13E01C, 0x13E15E, 0x13E231, 0x13E2DF, 0x13E370 })
        {
            Assert.Equal(0x22, rom.Number(address));
            Assert.Equal(0x04C0F7, rom.Number(address + 1, 3));
        }
        Assert.Equal(0x01A9, rom.Number(0x13E2CC, 2));
        Assert.Equal(0x2F85, rom.Number(0x13E2CE, 2));
        Assert.Equal(0x2F64, rom.Number(0x13E2FF, 2));
        Assert.Equal(0x2F74, rom.Number(0x04C622, 2));
    }

    [Theory]
    [InlineData("08", 7424, 1280, CollisionData.DOOR)]
    [InlineData("12", 2816, 1024, CollisionData.SOLID)]
    public void FlatArenaUsesTheNarrowerDescriptorAndPreservesFractions(string stage, int left, int top, CollisionData entrance)
    {
        var map = X3BossTerrainFixture.Arena(stage);
        Assert.Equal(entrance, map(left + 15, top + 167));
        Assert.Equal(CollisionData.SOLID, map(left + 15, top + 143));
        Assert.False(Resolve((left + 30, top + 167), (-4, 0), false, map).Wall);
        Assert.False(Resolve((left + 225, top + 167), (4, 0), false, map).Wall);
        Assert.Equal(new Contact((left + 30.25, top + 167.5), true, false, true),
            Resolve((left + 28.25, top + 169.5), (-4, 3), false, map));
        Assert.Equal(new Contact((left + 225.75, top + 56.25), false, true, true),
            Resolve((left + 226.75, top + 53.25), (4, -4), true, map));
        Assert.False(Resolve((left + 128, top + 163), (0, 2), false, map).Floor);
        Assert.True(Resolve((left + 128, top + 164), (0, 2), false, map).Floor);
        Assert.False(Resolve((left + 128, top + 167), (0, 2), true, map).Floor);
        Assert.True(Resolve((left + 128, top + 168), (0, 2), true, map).Floor);
    }

    [Fact]
    public void SideProbeStopsAtTheFourPixelInsetAndVerticalUsesCorrectedX()
    {
        var samples = new List<(int, int)>();
        CollisionData Sample(int x, int y)
        {
            samples.Add((x, y));
            return (x, y) is (242, 120) or (225, 128) ? CollisionData.SOLID : CollisionData.NONE;
        }

        var hit = Resolve((228, 100), (4, 2), false, Sample);
        Assert.Equal(new Contact((225, 103), true, false, true), hit);
        Assert.Equal(new[] { (242, 100), (242, 80), (242, 120), (225, 128) }, samples);
    }

    [Fact]
    public void InterruptedLegKeepsFlightUntilRecoilActuallyTouchesTheFloor()
    {
        var map = X3BossTerrainFixture.Arena("08");
        var tiger = new NeonTigerControl((7632, 1408));
        var room = new NeonTigerInput((7488, 1447), (7424, 1280))
        {
            PlayerGrounded = true,
            Probe = (position, velocity, flight) => Resolve(position, velocity, flight, map)
        };
        for (int i = 0; i < 3 + 66 + 10 + 50 + 66 + 61 + 7; i++) tiger.Advance(room);
        Assert.True(tiger.Flight);
        tiger.Advance(room with { WeaponId = 0x0A, Damage = 2 });
        Assert.Equal(new Vector(7628, 1445), tiger.Origin);
        Assert.Equal(NeonTigerAction.Recoil, tiger.Action);
        tiger.Advance(room);
        for (int i = 0; i < 16; i++) tiger.Advance(room);
        Assert.Equal(new Vector(7644, 1447), tiger.Origin);
        Assert.True(tiger.Flight);
        tiger.Advance(room);
        Assert.Equal(new Vector(7645, 1447.25), tiger.Origin);
        Assert.False(tiger.Flight);
        Assert.Equal(90, tiger.Invulnerability);
        Assert.Equal(NeonTigerAction.ToWall, tiger.Action);
    }

    [Theory]
    [InlineData("08", 7424, 1280, 7632)]
    [InlineData("12", 2816, 1024, 2944)]
    public void DropAndFourLegTraversalResolveAgainstThePackagedForeground(string stage, int left, int top, int placement)
    {
        var map = X3BossTerrainFixture.Arena(stage);
        int groundProbes = 0, flightProbes = 0;
        var tiger = new NeonTigerControl((placement, top + 128));
        var room = new NeonTigerInput((left + 64, top + 167), (left, top))
        {
            Rematch = stage == "12", RematchSelected = true, PlayerGrounded = true,
            Probe = (position, velocity, flight) =>
            {
                if (flight) flightProbes++;
                else groundProbes++;
                return Resolve(position, velocity, flight, map);
            }
        };

        Advance(3);
        Assert.Equal(NeonTigerPhase.Falling, tiger.Phase);
        Assert.Equal(new Vector(left + 208, top - 32), tiger.Origin);
        Advance(61);
        Assert.Equal(0, groundProbes);
        Advance(4);
        Assert.Equal(4, groundProbes);
        Assert.Equal(new Vector(left + 208, top + 163), tiger.Origin);
        Advance(1);
        Assert.Equal(5, groundProbes);
        Assert.Equal(NeonTigerPhase.Landing, tiger.Phase);
        Assert.Equal(new Vector(left + 208, top + 167), tiger.Origin);
        Assert.Equal(new Vector(0, 3), tiger.Velocity);

        Advance(10 + 50 + 66);
        Assert.Equal(NeonTigerPhase.Combat, tiger.Phase);
        Advance(61);
        Assert.Equal(NeonTigerAction.Traverse, tiger.Action);
        CheckLeg(7, 45, (-4, -2), 30, 77, 7);
        CheckLeg(14, 6, (2, -4), 42, 56, 10);
        CheckLeg(2, 46, (4, 2), 225, 148, 7);
        CheckLeg(14, 5, (-2, 4), 215, 167, 12);
        Assert.Equal(5, groundProbes);
        Assert.Equal(102, flightProbes);
        Advance(10);
        Assert.Equal(NeonTigerAction.Idle, tiger.Action);

        void Advance(int count)
        {
            for (int tick = 0; tick < count; tick++) tiger.Advance(room);
        }

        void CheckLeg(int windup, int moves, Vector velocity, int x, int y, int script)
        {
            Advance(windup);
            Assert.True(tiger.Flight);
            Assert.Equal(velocity, tiger.Velocity);
            Advance(moves - 1);
            Assert.True(tiger.Flight);
            var output = tiger.Advance(room);
            Assert.False(tiger.Flight);
            Assert.Equal(new Vector(left + x, top + y), tiger.Origin);
            Assert.Equal(velocity, tiger.Velocity);
            Assert.Equal(script, tiger.Script);
            if (script == 12) Assert.Equal(0x70, output.Sound);
        }
    }
}
