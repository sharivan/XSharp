using Moq;
using System.Reflection;
using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    private SpriteSheet X2LadderSheet()
    {
        // Physics belongs to the host snapshot. Restored players resolve it from the engine.
        engine.PlayerPhysics = PlayerPhysicsProfile.MegaManX2;
        var sheet = new DashSheet();
        Player.AddPlayerSequences(sheet);
        var sheets = (List<SpriteSheet>)typeof(BaseEngine).GetField("spriteSheets",
            BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(engine)!;
        sheets[0] = sheet;
        return sheet;
    }

    private static JsonDocument X2LadderClip(string name) =>
        JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Fixtures", "X2", name)));

    private static Keys X2LadderKeys(JsonElement row) =>
        Input(row) | (row.GetProperty("buttons").GetString()![0] == '.' ? Keys.NONE : Keys.UP);

    private void CheckX2LadderRequest(Probe player, SpriteSheet sheet, Player.X1AirPose expected)
    {
        Assert.Equal(expected, player.X2LadderRequestPresentation);
        var before = (player.Origin, player.Velocity, player.State, player.Hitbox, player.CurrentAnimation.CurrentFrame);
        var calls = Mock.Get(engine).Invocations;
        calls.Clear();
        player.DrawPose();
        var draw = Assert.Single(calls.Where(c => c.Method.Name == nameof(BaseEngine.RenderSprite)));
        Assert.Same(sheet.GetFrameSequence(expected.Sequence)[expected.Index].Texture, draw.Arguments[0]);
        Assert.Equal(before, (player.Origin, player.Velocity, player.State, player.Hitbox, player.CurrentAnimation.CurrentFrame));

        using var stream = new MemoryStream();
        using var serializer = new EngineBinarySerializer(stream);
        serializer.WriteSnapshotHeader();
        serializer.WriteObject(player, ignoreItems: true);
        stream.Position = 0;
        Assert.True(serializer.ReadSnapshotHeader());
        var restored = Assert.IsType<Probe>(serializer.ReadObject(ignoreItems: true));
        serializer.Resolve();
        Assert.Equal(stream.Length, stream.Position);
        Assert.Equal(expected, restored.X2LadderRequestPresentation);
    }

    [Fact]
    public void X2LadderRequestAfterFallingKeepsTheAirPoseBeforeTheMountStarts()
    {
        using var geometry = LoadGeometry();
        using var ceiling = X2LadderClip("gap-first-ceiling.json");
        using var mount = X2LadderClip("gap-first-ladder-mount.json");
        using var sheet = X2LadderSheet();
        engine.Camera.SetOrigin((256, 512), false);
        var trace = ceiling.RootElement.GetProperty("trace");
        var player = FallingPlayer(trace[0], PlayerPhysicsProfile.MegaManX2);
        for (int i = 1; i < trace.GetArrayLength(); i++)
            player.Tick(X2LadderKeys(trace[i]), animate: true);
        var expected = new Player.X1AirPose(25, 3, "GoingUp", 0);
        Assert.Equal(expected, player.AirPresentation);

        trace = mount.RootElement.GetProperty("trace");
        player.Tick(X2LadderKeys(trace[1]), animate: true);
        Assert.True(player.PreLadderClimbing);
        CheckX2LadderRequest(player, sheet, expected);
        player.Tick(X2LadderKeys(trace[2]), animate: true);
        Assert.Null(player.X2LadderRequestPresentation);
        Assert.Equal(6, player.X2LadderClockOverride);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void X2LadderRequestDistinguishesHeldRiseFromNewlyInitializedFall(bool release)
    {
        using var clip = release ? LoadGeometry() : X2LadderClip("gap-rising-ladder-mount.json");
        using var sheet = X2LadderSheet();
        engine.Camera.SetOrigin((256, 512), false);
        Probe player;
        if (release)
        {
            // Gap 3579, translated by the geometry fixture's horizontal offset.
            // Jump release installs the fall row before the post-motion Up probe.
            player = engine.Entities.Create<Probe>();
            player.Prepare(PlayerPhysicsProfile.MegaManX2);
            player.Origin = (FixedSingle.FromSubpixels(51398), FixedSingle.FromSubpixels(100432));
            player.ClearFloorContact();
            player.AscendingJump(11);
            player.Velocity = (0, -FixedSingle.FromSubpixels(723));
            player.PushKeys(Keys.JUMP);
            player.PushKeys(Keys.JUMP);
        }
        else
        {
            foreach (var cell in clip.RootElement.GetProperty("cells").EnumerateArray())
                engine.World.ForegroundLayout.AddMap((cell[0].GetInt32(), cell[1].GetInt32()), (CollisionData)cell[2].GetInt32());
            player = FallingPlayer(clip.RootElement.GetProperty("trace")[0], PlayerPhysicsProfile.MegaManX2);
            player.AscendingJump(15);
        }
        Assert.True(player.AirPresentation is { Image: 25, Ticks: 2 });
        var origin = player.Origin;
        player.Tick(release ? Keys.UP : Keys.UP | Keys.JUMP, animate: true);
        Assert.True(player.PreLadderClimbing);
        Assert.Equal(origin.Y + FixedSingle.FromSubpixels(release ? 64 : 0), player.Origin.Y);
        CheckX2LadderRequest(player, sheet, new Player.X1AirPose(25, (byte)(release ? 4 : 2), "GoingUp", 0));
    }

    [Theory]
    [InlineData(4, 71, 4)]
    [InlineData(8, 70, 3)]
    [InlineData(22, 69, 3)]
    public void X2LadderRequestToFallHoldsTheExactMovingCellAndTick(int frame, int image, int ticks)
    {
        using var geometry = LoadGeometry();
        using var clip = X2LadderClip("gap-first-ladder-release.json");
        using var sheet = X2LadderSheet();
        engine.Camera.SetOrigin((256, 512), false);
        var trace = clip.RootElement.GetProperty("trace");
        var player = FallingPlayer(trace[0], PlayerPhysicsProfile.MegaManX2);
        player.ClingToLadder();
        player.CurrentAnimation.Start(frame);
        player.CurrentAnimation.Stop();
        var origin = player.Origin;

        player.Tick(X2LadderKeys(trace[1]), animate: true);
        Assert.True(player.Falling);
        Assert.Equal(origin, player.Origin);
        CheckX2LadderRequest(player, sheet, new Player.X1AirPose((byte)image, (byte)ticks, "LadderMoving", frame));
        player.Tick(X2LadderKeys(trace[2]), animate: true);
        Assert.Null(player.X2LadderRequestPresentation);
        Assert.True(player.AirPresentation is { Image: 25, Ticks: 3 });
    }

    [Fact]
    public void X2LadderRequestsHoldTheLastMovingCellAndTheClimbEndMarker()
    {
        using var clip = X2LadderClip("gap-ladder-top-climb.json");
        using var sheet = X2LadderSheet();
        foreach (var cell in clip.RootElement.GetProperty("cells").EnumerateArray())
            engine.World.ForegroundLayout.AddMap((cell[0].GetInt32(), cell[1].GetInt32()), (CollisionData)cell[2].GetInt32());
        var trace = clip.RootElement.GetProperty("trace");
        var player = FallingPlayer(trace[0], PlayerPhysicsProfile.MegaManX2);
        player.ClingToLadder();
        player.CurrentAnimation.Start(7); // First movement cell with one tick left.
        engine.Camera.SetOrigin((256, 512), false);
        for (int i = 1; i <= 5; i++)
            player.Tick(X2LadderKeys(trace[i]), animate: true);
        Assert.True(player.TopLadderClimbing);
        CheckX2LadderRequest(player, sheet, new Player.X1AirPose(69, 3, "LadderMoving", 11));

        for (int i = 6; i <= 19; i++)
            player.Tick(X2LadderKeys(trace[i]), animate: true);
        Assert.True(player.Standing);
        CheckX2LadderRequest(player, sheet, new Player.X1AirPose(73, 255, "TopLadderClimbing", 7));
        player.Tick(X2LadderKeys(trace[20]), animate: true);
        Assert.Null(player.X2LadderRequestPresentation);
        Assert.Equal("Stand", player.CurrentAnimationName);
        Assert.Equal(1, player.CurrentAnimation.CurrentFrame);
    }
}
