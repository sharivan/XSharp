using System.Runtime.CompilerServices;
using XSharp.Bosses.X2;
using XSharp.Engine.Collision;
using XSharp.Engine.IO;
using XSharp.Math.Fixed.Geometry;
using Xunit;
using static XSharp.Bosses.X2.WireSpongeControl;
using static XSharp.Bosses.X2.WireSpongeTerrain;
using Shape = XSharp.Bosses.X2.WireSpongeContact.Shape;

namespace XSharp.Tests;

public sealed class X2WireSpongeTerrainTests
{
    [Fact]
    public void SplitAtTheStagePlacementFallsOnTheFirstVisitAfterRelease()
    {
        // X2 USA, test_x2_boss_victory.defeat_samples(2, weapon=11).
        // Seed the vulnerable receiver at event 107 without replaying its attacks.
        var map = Arena("02");
        var body = new WireSpongeControl();
        typeof(WireSpongeControl).GetProperty(nameof(body.State))!.SetValue(body, Phase.Choose);
        typeof(WireSpongeControl).GetProperty(nameof(body.XRaw))!.SetValue(body, 6272 << 8);
        typeof(WireSpongeControl).GetProperty(nameof(body.YRaw))!.SetValue(body, 135 << 8);
        typeof(WireSpongeControl).GetProperty(nameof(body.Health))!.SetValue(body, (byte)1);
        var room = new Input(6247, 6144, NextRandom: () => 0);
        body.Advance(room with { RemainingHealth = 0, Weapon = 0x0B });
        Assert.Equal(Phase.Defeat, body.State);
        Assert.True(body.Advance(room).CancelChildren);
        Assert.Equal(Phase.Split, body.State);
        var split = new WireSpongeSplit(body);

        for (int t = 2; t <= 176; t++)
        {
            Assert.Equal(t == 175, split.Advance(map));
            Assert.Equal(t >= 175, split.Exploding);
            Assert.Equal(t == 108, split.SpawnDebris);
            Assert.Equal(t == 114, split.SpawnFragment);
            Assert.Equal(t switch { < 78 => 0x12, < 108 => 0, < 114 => 0x18, < 174 => 0x1A, _ => 0x1B },
                split.Animation);
            if (t == 2) Assert.Equal(40, split.Pose);
            int falls = System.Math.Max(0, t - 62);
            int expectedY = t < 78 ? (135 << 8) + falls * (falls + 1) * 32 : 166 << 8;
            Assert.Equal(expectedY, split.YRaw);
            Assert.Equal((6272 << 8) + 16 * System.Math.Max(0, t - 114), split.XRaw);
        }
    }

    [Theory]
    [InlineData("02", 6144, 0, 6352, 82, 166)]
    [InlineData("12", 768, 1024, 960, 74, 1174)]
    public void EntryDropsThroughTheCeilingAndWaitsForHookAcknowledgement(string stage,
        ushort cameraX, ushort cameraY, int expectedX, int moves, int expectedY)
    {
        var map = Arena(stage);
        var body = new WireSpongeControl(stage == "12");
        var input = new Input(cameraX, cameraX, cameraY, Resolve: b => Resolve(b, map));
        Assert.True(body.Advance(input).RequestEntry);
        body.Advance(input);
        Assert.Equal(CollisionData.SOLID, map(body.X, body.Y));
        Assert.Equal((expectedX, (int)cameraY), ((int)body.X, (int)body.Y));
        Assert.False(body.Flight);
        for (int i = 1; i < moves; i++)
        {
            Assert.False(body.Advance(input).ReleaseLinks);
            Assert.Equal(Phase.Dropping, body.State);
            Assert.Equal(cameraY + 2 * i, (int)body.Y);
            Assert.Equal(-512, body.VelocityY);
        }
        Assert.True(body.Advance(input).ReleaseLinks);
        Assert.Equal(Phase.LandingMarker, body.State);
        Assert.Equal(13, body.Animation);
        Assert.Equal(0, body.VelocityY);
        Assert.Equal(expectedY << 8, body.YRaw);
        body.Advance(input with { Marker = true });
        for (int i = 0; i < 30; i++) Assert.False(body.Advance(input).AdvanceAnimation);
        Assert.Equal(Phase.LandingEnd, body.State);
        body.Advance(input with { End = true });
        Assert.Equal(Phase.Pause, body.State);
    }

    [Theory]
    [InlineData("02", 6160, 6384, 16, 192, CollisionData.DOOR)]
    [InlineData("12", 800, 992, 1040, 1200, CollisionData.SOLID)]
    public void PullAndLinkedClimbUseDifferentLimits(string stage, int left, int right, int top, int floor,
        CollisionData entrance)
    {
        var map = Arena(stage);
        var pull = WireSpongeContact.CollisionBox(Shape.Pull);
        int y = top + 119;
        Assert.Equal(entrance, map(left - 1, y));
        Contacts Test(int x, int py, int dx, int up, Box box, bool flight = true) =>
            ResolveProjectile((x << 8) + 18, (py << 8) + 29, dx, up, box, 4, flight, map);
        Assert.Equal(new Contacts(Wall: true, CorrectedX: (ushort)(left + 17)),
            Test(left + 16, y, -512, 0, pull));
        Assert.Equal(new Contacts(Wall: true, CorrectedX: (ushort)(right - 18)),
            Test(right - 17, y, 512, 0, pull));
        int center = (left + right) / 2;
        Assert.False(Test(center, floor - 29, 0, -64, pull).Floor);
        Assert.True(Test(center, floor - 29, 0, -64, pull, false).Floor);
        Assert.False(Test(center, floor - 26, 0, -64, pull).Floor);
        Assert.Equal(new Contacts(Floor: true, CorrectedY: (ushort)(floor - 26)),
            Test(center, floor - 25, 0, -64, pull));

        foreach (bool facingRight in new[] { false, true })
        {
            int offset = facingRight ? 1 : -1;
            var linked = WireSpongeContact.CollisionBox(Shape.Ceiling, facingRight);
            Assert.Equal(new Contacts(Ceiling: true, CorrectedY: (ushort)(top + 32)),
                Test(center, top + 31, 0, 512, linked));
            Assert.False(Test(center, top + 32, 0, 512, linked).Ceiling);
            Assert.Equal(new Contacts(Wall: true, Floor: true,
                CorrectedX: (ushort)(left + 14 - offset), CorrectedY: (ushort)(floor - 27)),
                Test(left + 13 - offset, floor - 26, -512, -512, linked));
        }
    }

    [Fact]
    public void PullStopsAtTheThirdSideProbeThenTestsTheCorrectedFeet()
    {
        var samples = new List<(int, int)>();
        CollisionData Sample(int x, int y)
        {
            samples.Add((x, y));
            return (x, y) is (128, 121) or (127, 125) ? CollisionData.SOLID : CollisionData.NONE;
        }
        var hit = ResolveProjectile(111 << 8, 100 << 8, 256, 0,
            WireSpongeContact.CollisionBox(Shape.Pull), 4, true, Sample);
        Assert.Equal(new Contacts(true, true, false, 110, 86), hit);
        Assert.Equal(new[] { (128, 100), (128, 79), (128, 121), (110, 125), (93, 125), (127, 125) }, samples);
    }

    [Fact]
    public void SeedProbesUseFourPixelRadiusAndTwoPixelInset()
    {
        var samples = new List<(int, int)>();
        CollisionData Sample(int x, int y)
        {
            samples.Add((x, y));
            return (x, y) is (95, 86) or (100, 96) ? CollisionData.SOLID : CollisionData.NONE;
        }
        var hit = ResolveProjectile(99 << 8, 88 << 8, -256, -512, new Box(-4, -4, 8, 8), 2, false, Sample);
        Assert.Equal(new Contacts(true, true, false, 100, 91), hit);
        Assert.Equal(new[] { (95, 88), (95, 86), (100, 96) }, samples);
    }

    private static Func<int, int, CollisionData> Arena(string stage, [CallerFilePath] string source = "")
    {
        using var stream = File.OpenRead(Path.Combine(Path.GetDirectoryName(source)!,
            "..", "XSharp.LevelSandbox", "Assets", "Levels", "X2", stage + ".xlevel"));
        var data = LevelPackage.Read(stream).Entries;
        var layout = data["layouts/layouts.json"][0].GetProperty("scenes");
        var scenes = data["scenes/scenes.json"];
        var blocks = data["blocks/blocks.json"];
        var maps = data["tilemaps/ForegroundTilemap.json"].GetProperty("maps");
        return (x, y) =>
        {
            int scene = layout[y / 256][x / 256].GetInt32();
            int block = scenes[scene].GetProperty("blocks")[y / 32 % 8][x / 32 % 8].GetInt32();
            int map = blocks[block].GetProperty("maps")[y / 16 % 2][x / 16 % 2].GetInt32();
            return (CollisionData)maps[map].GetProperty("collision").GetByte();
        };
    }
}
