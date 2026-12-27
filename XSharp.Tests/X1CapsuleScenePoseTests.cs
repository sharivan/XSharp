using Moq;
using System.IO.Compression;
using System.Reflection;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Demos;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    private DashSheet RegisterX1CapsuleSheet(string key, int count)
    {
        var sheet = new DashSheet();
        for (int i = 0; i < count; i++)
            sheet.AddFrame(new Box(0, 0, 32, 34), Consts.HITBOX);
        var sheets = (List<SpriteSheet>)typeof(BaseEngine).GetField("spriteSheets",
            BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(engine)!;
        var keys = (Dictionary<string, int>)typeof(BaseEngine).GetField("spriteSheetsByName",
            BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(engine)!;
        keys.Add(key, sheets.Count);
        sheets.Add(sheet);
        return sheet;
    }

    private (Probe, X1CapsulePlayerScene) StartX1CapsuleWait(bool capture, byte? timer = null, bool alreadyIdle = false)
    {
        engine.PlayerProfile = PlayerProfile.X1Strict;
        var player = StandingPlayer(engine.PlayerPhysics, Keys.NONE);
        if (alreadyIdle)
        {
            player.Tick(Keys.NONE, true);
            Assert.NotNull(player.X1StandPresentation);
        }
        else
            player.Walk(Direction.RIGHT);
        if (timer.HasValue)
        {
            typeof(Player).GetProperty(nameof(Player.Shooting))!.SetValue(player, true);
            typeof(Player).GetField("shotFrameCounter", BindingFlags.Instance | BindingFlags.NonPublic)!
                .SetValue(player, Consts.SHOT_DURATION - timer.Value);
            player.SetFiringPose(PlayerState.WALK, Direction.RIGHT, 3);
        }
        var actions = (Dictionary<string, PrecacheAction>)typeof(BaseEngine)
            .GetField("precacheActions", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(engine)!;
        actions[typeof(X1CapsulePlayerScene).AssemblyQualifiedName!] = new(typeof(X1CapsulePlayerScene)) { Called = true };
        var scene = engine.Entities.Create<X1CapsulePlayerScene>(new { PlayerOwner = player }).Target;
        scene.Spawn();
        if (capture) scene.RequestCaptureAt(player.Origin.X);
        scene.NotifySpawn();
        scene.PostSpawn();
        return (player, scene);
    }

    private void CheckX1CapsuleTexture(Probe player, SpriteSheet sheet, int frame)
    {
        var calls = Mock.Get(engine).Invocations;
        calls.Clear();
        player.DrawPose();
        var draw = Assert.Single(calls.Where(c => c.Method.Name == nameof(BaseEngine.RenderSprite)));
        Assert.Same(sheet.GetFrame(frame).Texture, draw.Arguments[0]);
    }

    [Fact]
    public void X1CapsuleScenePoseOverridesTheOutgoingRequestAndKeepsTheLastWaitCell()
    {
        using var sheet = X2LadderSheet();
        using var wait = RegisterX1CapsuleSheet(X3CapsulePresentation.WaitKeyFor(OriginalGame.X1), 20);
        using var celebration = RegisterX1CapsuleSheet(X3CapsulePresentation.PlayerKeyFor(OriginalGame.X1), 5);
        var (player, scene) = StartX1CapsuleWait(true);
        Assert.Null(scene.GetPlayerPose(player));
        player.Tick(Keys.NONE, true);
        Assert.NotNull(player.X1RequestPresentation);
        CheckX1CapsuleTexture(player, wait, 0);
        for (int visit = 0; visit < 80; visit++)
            player.Tick(Keys.NONE, true);
        var before = scene.WaitState;
        CheckX1CapsuleTexture(player, wait, 5);
        scene.RequestCelebration();
        CheckX1CapsuleTexture(player, wait, 5);
        Assert.Equal(before, scene.WaitState);
        player.Tick(Keys.NONE, true);
        CheckX1CapsuleTexture(player, celebration, 0);
        Assert.Equal((byte)8, scene.CelebrationState?.Remaining);
    }

    [Theory]
    [InlineData("penguin-stage-capsule", 99, 896)]
    [InlineData("penguin-stage-cave", 1849, 2749)]
    public void X1CapsuleScenePoseReadsEveryWaitVisitAndReleasesTheFinalCell(string clip, int first, int release)
    {
        using var sheet = X2LadderSheet();
        using var trace = new GZipStream(File.OpenRead(Path.Combine(NativeLevelAnimationTests.Root,
            "docs", "parity", clip, "native", "scene.bin.gz")), CompressionMode.Decompress);
        var ram = new byte[8192];
        for (int i = 0; i < first; i++)
            trace.ReadExactly(ram);

        var (player, scene) = StartX1CapsuleWait(false);
        player.Tick(Keys.NONE, true);
        Assert.Null(MovieSceneTrace.SelectedX1CapsulePose(engine, player));
        using var wait = RegisterX1CapsuleSheet(X3CapsulePresentation.WaitKeyFor(OriginalGame.X1), 20);
        for (int i = first; i <= release; i++)
        {
            trace.ReadExactly(ram);
            if (i > first)
                scene.AdvancePlayerControl(player);
            Assert.Equal((ram[0xBBF], ram[0xBBB]), scene.Presentation!.Value);
            if (i != first && i != release) continue;
            var before = scene.WaitState;
            var selected = MovieSceneTrace.SelectedX1CapsulePose(engine, player);
            var cell = System.Text.Json.JsonSerializer.SerializeToElement(selected);
            Assert.Equal(ram[0xBBF], cell.GetProperty("Image").GetByte());
            Assert.Equal(ram[0xBBB], cell.GetProperty("Ticks").GetByte());
            Assert.Equal(X3CapsulePresentation.WaitKeyFor(OriginalGame.X1), cell.GetProperty("Sheet").GetString());
            Assert.Equal(0, cell.GetProperty("Base").GetInt32());
            CheckX1CapsuleTexture(player, wait, 0);
            Assert.Equal(before, scene.WaitState);
        }

        scene.Release();
        Assert.Null(MovieSceneTrace.SelectedX1CapsulePose(engine, player));
        Assert.Equal(new Player.X1RequestPose(ram[0xBBF], "Stand", 0), player.X1RequestPresentation);
        Assert.Equal(ram[0xBBB], player.X1MovementRequestTicks);
        CheckX2StandingCell(player, sheet, "Stand", 0);
        trace.ReadExactly(ram);
        player.Tick(Keys.NONE, true);
        Assert.Equal(ram[0xBBB], player.X1StandPresentation?.Ticks);
    }

    [Fact]
    public void X1CapsuleScenePoseLeavesTheFiringWalkVisibleOnLateCapture()
    {
        using var sheet = X2LadderSheet();
        var (player, scene) = StartX1CapsuleWait(true, 11);
        Assert.Null(scene.GetPlayerPose(player));
        Assert.Equal("ShootWalking", player.CurrentAnimationName);
        CheckX2StandingCell(player, sheet, "ShootWalking", player.WalkingPresentationIndex ?? player.CurrentAnimation.CurrentFrame);
        player.Tick(Keys.NONE, true);
        Assert.False(player.Shooting);
        Assert.Equal((byte)80, scene.WaitState?.Remaining);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void X1CapsuleScenePoseKeepsTheTerminalCelebrationUntilIdleInitialization(bool alreadyIdle)
    {
        using var sheet = X2LadderSheet();
        using var celebration = RegisterX1CapsuleSheet(X3CapsulePresentation.PlayerKeyFor(OriginalGame.X1), 5);
        var (player, scene) = StartX1CapsuleWait(true, alreadyIdle: alreadyIdle);
        player.Tick(Keys.NONE, true);
        scene.RequestCelebration();
        var animation = (X1CapsulePlayerAnimation)typeof(X1CapsulePlayerScene)
            .GetField("celebration", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(scene)!;
        animation.Restore(new(false, 3, 32, false));
        player.Tick(Keys.NONE, true);
        Assert.Equal(X1CapsulePlayerScene.ScenePhase.IdleInitialization, scene.Phase);
        CheckX1CapsuleTexture(player, celebration, 0);
        Assert.Equal((byte)32, scene.CelebrationState?.Remaining);
        player.Tick(Keys.NONE, true);
        Assert.Null(scene.GetPlayerPose(player));
        Assert.Equal((byte)79, player.X1StandPresentation?.Ticks);
        CheckX2StandingCell(player, sheet, "Stand", 0);
    }

    [Theory]
    [InlineData(false, 98, 896)]
    [InlineData(true, 947, 1469)]
    public void X1CapsuleScenePoseSuspendsTheNativeShotCountdownUntilIdle(bool capture, int request, int exit)
    {
        // Penguin capsule +$50 survives action $1E and action $38. The
        // first idle visit consumes one tick. Underflow restarts the row.
        using var sheet = X2LadderSheet();
        using var trace = new GZipStream(File.OpenRead(Path.Combine(NativeLevelAnimationTests.Root,
            "docs", "parity", "penguin-stage-capsule", "native", "scene.bin.gz")), CompressionMode.Decompress);
        var ram = new byte[8192];
        for (int i = 0; i <= request; i++)
            trace.ReadExactly(ram);
        byte saved = ram[0xBF8];
        var (player, scene) = StartX1CapsuleWait(capture, saved);
        player.Tick(Keys.NONE, true);
        Assert.False(player.Shooting);
        for (int i = request + 1; i <= exit; i++)
        {
            trace.ReadExactly(ram);
            Assert.Equal(saved, ram[0xBF8]);
        }
        if (capture)
        {
            scene.RequestCelebration();
            var animation = (X1CapsulePlayerAnimation)typeof(X1CapsulePlayerScene)
                .GetField("celebration", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(scene)!;
            animation.Restore(new(false, 3, 32, false));
            player.Tick(Keys.NONE, true);
        }
        else
            scene.Release();
        for (int i = 0; i <= saved + 1; i++)
        {
            trace.ReadExactly(ram);
            player.Tick(Keys.NONE, true);
            Assert.Equal(new Player.X1StandPose(ram[0xBBF], ram[0xBBB], "Stand", 0, 0xA378), player.X1StandPresentation);
            CheckX2StandingCell(player, sheet, "Stand", 0);
            if (capture && i == 0)
                scene.BeginWalkout();
        }
    }
}
