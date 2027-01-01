using System.Globalization;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using Moq;
using Moq.Protected;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies.Minibosses.ThunderSlimer;
using XSharp.Engine.Entities.Logical;
using XSharp.Engine.Players;
using XSharp.Engine.World;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private static Stream SlimerResource(string file) =>
        typeof(ThunderSlimerTests).Assembly.GetManifestResourceStream("Objects/X1/" + file)
        ?? throw new FileNotFoundException(file);

    [Theory]
    [InlineData(true, 0x18E8)]
    [InlineData(false, 0x35F1)]
    public void X1ThunderSlimerShellCombinesOnlyOverObjects(bool half, int expected)
    {
        static int Pixel(int word)
        {
            static int Expand(int n) => (n << 3) | (n >> 2);
            return unchecked((int)0xFF000000) | (Expand(word & 31) << 16)
                | (Expand(word >> 5 & 31) << 8) | Expand(word >> 10);
        }

        // Native t198 at (106,31), then uncovered tile, uncovered body,
        // and an overflowing red/blue pair with a nonsaturating green sum.
        int shell = Pixel(0x214C), body = Pixel(0x14A5);
        int[] tiles = [shell, shell, 0, Pixel(0x7C3F)];
        ForegroundBlend.Composite(tiles, [body, 0, body, Pixel(0x7C5F)], half);
        Assert.Equal(new[] { Pixel(expected), shell, body, Pixel(half ? 0x7C3F : 0x7C7F) }, tiles);
    }

    [Fact]
    public void X1ThunderSlimerPaletteProgramIncludesTheSecondObjectRow()
    {
        using var row = SlimerResource("ThunderSlimerPalette.bin");
        Assert.Equal(32, row.Length);
        Assert.Equal("D0779C8ACE8A59009CC8115C4AD1D6E10569D42971D80A93DBA98AA05B990B1A",
            Convert.ToHexString(SHA256.HashData(row)));
    }

    // Independent OBJ decode at the assembly pivot. Covers both ends of
    // the body range, powered and outage bolt images, and the goo bank.
    [Theory]
    [InlineData(false, 0, "90CA23E2AF56C2AFD608F32CA360C4CD8D1084AA112F1AB6236C6D3F63DD7140")]
    [InlineData(false, 16, "CBA338C5BD66D3D19BD0868BC2B6B58D2657A228458B222EE34C2DACF70C07F2")]
    [InlineData(false, 17, "88939D0203C3E50C1CC486D2A12FC5B95E7639E5105DCADA2A169091188567FC")]
    [InlineData(false, 18, "CF4B63FA05ACE90112AEF9290D12E7DA71730ECB708A93928FAA81657D05118C")]
    [InlineData(false, 27, "61A74FE4D61E9F2F656A9D8B27F0D1C8CDB72D1AB63FA65F68780EA20BF172F1")]
    [InlineData(true, 0, "912447CDE258EF85B8A7FA6D4F7468D4502A9D4271ACB699B78E61993E6E470C")]
    [InlineData(true, 4, "6A282E8B998F5D795EBBA4A286D90C39244010BA82F7D9C2698C9C505C3082F1")]
    [InlineData(true, 12, "8CCBF3CC4691B2B63B330B43FF38363955BB123F4FD3EF31BB5012EFCFA68DB1")]
    public void X1ThunderSlimerSeparatesBodyAndLightningPalettes(bool goo, int index, string expected)
    {
        using var stream = SlimerResource("ThunderSlimer.bin");
        using var palette = SlimerResource("ThunderSlimerPalette.bin");
        var art = BaseEngine.ReadSlimer(stream, palette);
        var frame = (goo ? art.Goo : art.Body).Frames[index];
        var canvas = new int[256 * 320];
        for (int y = 0; y < frame.Height; y++)
            Array.Copy(frame.Pixels, y * frame.Width, canvas, (160 + y - frame.Y) * 256 + 128 - frame.X, frame.Width);
        Assert.Equal(expected, Convert.ToHexString(SHA256.HashData(MemoryMarshal.AsBytes(canvas.AsSpan()))));
    }

    private static IEnumerable<int[]> SlimerVisits([CallerFilePath] string source = "")
    {
        var path = Path.Combine(Path.GetDirectoryName(source)!, "../docs/parity/native-slimer-anchor/native.csv");
        foreach (string line in File.ReadLines(path))
            if (line.StartsWith("slimer_live,", StringComparison.Ordinal))
                yield return line.Split(',').Skip(1).Select(v => int.Parse(v, CultureInfo.InvariantCulture)).ToArray();
    }

    private ThunderSlimer SpawnSlimerBody(Vector origin)
    {
        using var stream = SlimerResource("ThunderSlimer.bin");
        using var palette = SlimerResource("ThunderSlimerPalette.bin");
        Set("slimerScripts", BaseEngine.ReadSlimer(stream, palette).Scripts);
        PrepareFacingSprite<ThunderSlimer>(BaseEngine.SlimerSheet, "Original", 32);
        PrepareFacingSprite<SlimerProjectile>(BaseEngine.SlimerGooSheet, "Original", 24);
        var actor = engine.Entities.Create<ThunderSlimer>(new { Origin = origin }).Target;
        actor.Spawn();
        FinishSpawn(actor);
        return actor;
    }

    private (ThunderSlimer Body, BackgroundFollow Follow, BackgroundTransition Transition) EnterSlimerRoom()
    {
        Set("playerProfile", PlayerProfile.X1);
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.World))!.SetValue(engine, new World(8, 16));
        Mock.Get(engine).Protected().Setup<Scene>("CreateScene", ItExpr.IsAny<int>())
            .Returns<int>(id => new Mock<Scene>(id).Object);
        Set("cameraConstraints", new List<Vector>());
        engine.CameraConstraintsBox = new Box(2816, 768, 2816, 224);
        for (int i = 0; i <= 198; i++) engine.World.ForegroundLayout.AddMap();
        foreach (int x in new[] { 2896, 3072 })
            for (int y = 912; y <= 944; y += 16)
                engine.World.ForegroundLayout.AddMap((x, y));

        PrepareEventSpawning();
        var player = Target();
        player.NoClip = true;
        player.Origin = (2880, 768);
        engine.Camera.NoConstraints = true;
        engine.Camera.SetOrigin((2880, 753), false);
        var follow = SpawnTestController<BackgroundFollow>();
        follow.TargetName = "test-background";
        follow.Change((0, 384), BackgroundFollowMode.Half);
        var marker = SpawnTestController<BackgroundTransition>();
        marker.Target = follow.TargetName;
        marker.BandMode = BackgroundBandMode.Vertical;
        marker.MinimumY = 768;
        marker.MinimumX = 2816;
        marker.MaximumX = 3104;
        marker.HiddenTicks = 0;
        marker.FirstPage = (0, 1024);
        marker.SecondPage = (256, 1024);
        for (int i = 0; i < 35; i++) AdvanceBackgroundEntrance(follow, marker);
        Assert.True(follow.BackgroundVisible);
        Assert.Equal(new Vector(256, 1024), follow.BackgroundCameraPosition);
        Assert.Equal(BackgroundFollowMode.Hold, follow.Mode);

        var actor = SpawnSlimerBody((3126, 929));
        typeof(ThunderSlimer).GetField("outage", System.Reflection.BindingFlags.Instance |
            System.Reflection.BindingFlags.NonPublic)!.SetValue(actor, true);
        return (actor, follow, marker);
    }

    [Fact]
    public void X1ThunderSlimerHeldBackgroundTracksTheNewBodyAndPostMotionCameraEveryVisit()
    {
        var (actor, follow, marker) = EnterSlimerRoom();
        var player = engine.Player;
        engine.RNG.UpdateSeed(0x1234);
        int visits = 0;
        foreach (var row in SlimerVisits())
        {
            Assert.Equal(++visits, row[0]);
            player.Origin = (row[1], 943);
            player.AlignX1LogicClock((byte)visits);
            engine.Camera.SetOrigin((row[2] + 128, row[4] + 128), false);
            var before = follow.BackgroundCameraPosition;
            TickRecoveryActor(actor);
            Assert.Equal(before, follow.BackgroundCameraPosition);
            engine.Camera.SetOrigin((row[3] + 128, row[5] + 128), false);
            if (marker.Alive && !marker.MarkedToRemove)
                AdvanceBackgroundEntrance(follow, marker);
            else
                StepScenery(follow);

            Assert.Equal(new Vector(row[6], row[7]), actor.Origin.RoundToFloor());
            Assert.Equal(new Vector(row[8], row[9]), follow.BackgroundCameraPosition);
            Assert.Equal(row[10] != 0, follow.BackgroundVisible);
            Assert.Equal(row[11] != 0, actor.ContactDamage != 0);
        }
        Assert.Equal(300, visits);
        var held = follow.BackgroundCameraPosition;
        engine.Camera.SetOrigin((3100, 900), false);
        StepScenery(follow);
        Assert.Equal(held, follow.BackgroundCameraPosition);
    }

    [Fact]
    public void X1ThunderSlimerCannotMoveATrackingPageOrRetainAnUnconsumedAnchor()
    {
        var (actor, follow, _) = EnterSlimerRoom();
        for (int i = 0; i < 25; i++) TickRecoveryActor(actor);
        follow.Change((0, 0), BackgroundFollowMode.Full);
        var old = follow.BackgroundCameraPosition;
        TickRecoveryActor(actor);
        StepScenery(follow);
        var expected = BackgroundFollow.Advance(old, engine.Camera.LeftTop, default, BackgroundFollowMode.Full);
        Assert.Equal(expected, follow.BackgroundCameraPosition);
        follow.Change(default, BackgroundFollowMode.Hold);
        StepScenery(follow);
        Assert.Equal(expected, follow.BackgroundCameraPosition);
        TickRecoveryActor(actor);
        follow.RiseTo((0, 512), 256, 16);
        StepScenery(follow);
        Assert.Equal(new Vector(0, 768), follow.BackgroundCameraPosition);
        for (int i = 0; i < 17; i++) StepScenery(follow);
        Assert.Equal(new Vector(0, 512), follow.BackgroundCameraPosition);
    }

    [Fact]
    public void X1ThunderSlimerRemovalReleasesOnlyItsOwnHeldPage()
    {
        var (actor, follow, _) = EnterSlimerRoom();
        for (int i = 0; i < 26; i++) TickRecoveryActor(actor);
        var offset = follow.Offset;
        StepScenery(follow);
        var last = follow.BackgroundCameraPosition;
        Assert.Same(actor, follow.HeldSlimer);
        Assert.True(follow.UpperBackgroundOverTerrain);
        Assert.Equal((byte)2, actor.OriginalObjectPriority);
        actor.Kill();
        FinishRemoval(actor);
        Assert.Null(follow.HeldSlimer);
        Assert.False(follow.UpperBackgroundOverTerrain);
        Assert.Equal(BackgroundFollowMode.Half, follow.Mode);
        Assert.Equal(offset, follow.Offset);
        StepScenery(follow);
        Assert.Equal(BackgroundFollow.Advance(last, engine.Camera.LeftTop, offset, BackgroundFollowMode.Half),
            follow.BackgroundCameraPosition);
    }

    [Theory]
    [InlineData(0, 48, 4)]
    [InlineData(1, 48, 0)]
    [InlineData(1, 46, 0)]
    [InlineData(1, 45, 4)]
    [InlineData(2, 49, 4)]
    public void X1ThunderSlimerZeroDrawBypassesTheUnsignedDamageGateButNotTheLiveChildCheck(
        ushort seed, int health, int count)
    {
        var (actor, _, _) = EnterSlimerRoom();
        engine.Player.AlignX1LogicClock(63);
        for (int i = 0; i < 26; i++) TickRecoveryActor(actor);
        actor.Health = health;
        engine.RNG.UpdateSeed(seed);
        engine.Player.AlignX1LogicClock(64);
        TickRecoveryActor(actor);
        var children = engine.Entities.OfType<SlimerProjectile>().ToArray();
        Assert.Equal(count, children.Length);
        Assert.All(children, child =>
        {
            Assert.Same(actor, child.Shooter);
            Assert.True(child.Goo);
        });
        if (count == 0) return;
        Assert.Equal(new Vector[] { (20, -20), (29, -23), (-29, -23), (-20, -20) },
            children.Select(child => child.Origin - actor.Origin).ToArray());
        engine.RNG.UpdateSeed(0);
        engine.Player.AlignX1LogicClock(128);
        TickRecoveryActor(actor);
        Assert.Equal(children, engine.Entities.OfType<SlimerProjectile>().ToArray());
    }
}
