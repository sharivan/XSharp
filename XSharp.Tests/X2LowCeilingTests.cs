using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Objects;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X2LowCeilingTests
{
    // The Spin Wheel opens two 32x32 blocks. The roof is left intact from
    // X=6928 to 7007. Use the live replacements and the normal input loop.
    private static void OpenPassage(PackagedStage stage)
    {
        stage.LoadX2(7, 2, levelTest: true);
        var game = stage.Game;
        for (int i = 0; i < 380; i++) stage.Tick();
        var camera = game.Camera;
        var player = game.Player;
        game.SetCameraConstraints((6936, 4800), Array.Empty<Vector>(),
            new CameraConstraintRequest(6656, 7168, 4608, 4864, CameraConstraintEdges.All));
        camera.FocusOn = null!;
        camera.StopMoving();
        player.Origin = (6917, 4831);
        player.Velocity = default;
        camera.SetOrigin((6936, 4800), false);
        camera.FocusOn = player;
        Assert.Single(game.Entities.OfType<CameraEventSpawner>()).RestartScan();
        game.CompleteGameplaySpawns();
        for (int i = 0; i < 5; i++) stage.Tick();
        foreach (int x in new[] { 6959, 6991 })
        {
            var block = Assert.Single(game.Entities.OfType<Breakable>(), b => b.Origin == new Vector(x, 4831));
            Assert.True(block.Alive);
            block.BreakInput();
        }
        for (int i = 0; i < 65; i++) stage.Tick();
        Assert.True(player.Standing && player.Landed && !player.InputLocked);
    }

    [Fact]
    public void IdleJumpChecksBothEdgesOfTheRoofBeforeCommittingTheImpulse()
    {
        using var stage = new PackagedStage(true, nativeCameraBounds: true);
        OpenPassage(stage);
        var player = stage.Game.Player;
        foreach (int x in new[] { 6922, 7013, 6960, 6921, 7014 })
        {
            player.Origin = (x, 4831);
            player.Velocity = default;
            for (int i = 0; i < 6; i++) stage.Tick();
            Assert.True(player.Standing && player.Landed);
            bool starts = x is 6921 or 7014;
            stage.Tick(Keys.JUMP);
            Assert.Equal(new Vector(x, 4831), player.Origin);
            Assert.Equal(starts ? new Vector(0, FixedSingle.FromSubpixels(-1363)) : default, player.Velocity);
            Assert.Equal(starts, player.Jumping);
            Assert.Equal(!starts, player.Landed);
            Assert.Equal(!starts, player.Standing);
            if (!starts)
                for (int i = 0; i < 16; i++)
                {
                    stage.Tick(Keys.JUMP);
                    Assert.True(player.Standing && player.Landed);
                    Assert.Equal(new Vector(x, 4831), player.Origin);
                }
            for (int i = 0; i < 48; i++) stage.Tick();
        }
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void RejectedJumpDoesNotFreezeTheDashOrBufferALaunchOnExit(bool right)
    {
        using var stage = new PackagedStage(true, nativeCameraBounds: true);
        OpenPassage(stage);
        var player = stage.Game.Player;
        int x = right ? 6960 : 6959;
        player.Origin = (x, 4831);
        player.Direction = right ? Direction.RIGHT : Direction.LEFT;
        for (int i = 0; i < 6; i++) stage.Tick();
        Keys dash = Keys.DASH | (right ? Keys.RIGHT : Keys.LEFT);
        var speed = new Vector(FixedSingle.FromSubpixels(right ? 885 : -885), 0);
        var origin = player.Origin;
        for (int t = 1; t <= (right ? 17 : 12); t++)
        {
            stage.Tick(t < 4 || t == 17 ? dash : dash | Keys.JUMP);
            origin += speed;
            Assert.Equal(origin, player.Origin);
            Assert.Equal(speed, player.Velocity);
            Assert.True(player.Landed && player.Dashing);
            Assert.False(player.Jumping || player.Falling);
            if (t is 4 or 5) Assert.Equal((byte)56, player.HorizontalDashPresentation?.Image);
        }
        if (!right) return; // the other exit ends at the ledge
        stage.Tick(dash | Keys.JUMP);
        Assert.True(player.Jumping && !player.Landed);
        Assert.Equal(origin, player.Origin);
        Assert.Equal(new Vector(0, FixedSingle.FromSubpixels(-1363)), player.Velocity);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void DashRecoveryTakesTheUnguardedJumpThenLandsEvenWithJumpHeld(bool steer)
    {
        using var stage = new PackagedStage(true, nativeCameraBounds: true);
        OpenPassage(stage);
        var player = stage.Game.Player;
        player.Origin = (6960, 4831);
        player.Direction = Direction.RIGHT;
        for (int i = 0; i < 6; i++) stage.Tick();
        stage.Tick(Keys.DASH | Keys.RIGHT);
        stage.Tick();
        stage.Tick();
        Assert.True(player.PostDashing);
        var x = FixedSingle.FromSubpixels(6960 * 256 + 885);
        var rise = FixedSingle.FromSubpixels(-1363);
        var dash = FixedSingle.FromSubpixels(steer ? 885 : 0);
        var walk = FixedSingle.FromSubpixels(376);
        var floor = FixedSingle.FromSubpixels(4831 * 256 + 64);
        Keys input = steer ? Keys.DASH | Keys.JUMP | Keys.RIGHT : Keys.JUMP;
        stage.Tick(input);
        Assert.True(player.Jumping && player.BlockedUp && !player.Landed);
        Assert.Equal(new Vector(x, 4834), player.Origin);
        Assert.Equal(new Vector(0, rise), player.Velocity);
        Assert.Equal((byte)54, player.HorizontalDashPresentation?.Image);
        stage.Tick(input);
        Assert.True(player.Falling && !player.Landed);
        Assert.Equal(new Vector(x, 4834), player.Origin);
        Assert.Equal(new Vector(dash, rise), player.Velocity);
        Assert.Equal((byte)23, player.AirPresentation?.Image);
        stage.Tick(input);
        Assert.True(player.Falling && player.Landed);
        Assert.Equal(new Vector(x + dash, floor), player.Origin);
        Assert.Equal(new Vector(dash, FixedSingle.FromSubpixels(64)), player.Velocity);
        Assert.Equal((byte)25, player.AirPresentation?.Image);
        stage.Tick(input);
        if (!steer)
        {
            Assert.True(player.Landing && player.Landed);
            Assert.Equal(new Vector(x, floor), player.Origin);
            Assert.Equal(new Vector(0, FixedSingle.FromSubpixels(64)), player.Velocity);
            for (int i = 0; i < 8; i++) stage.Tick(input);
            Assert.True(player.Standing && player.Landed);
            Assert.Equal(default, player.Velocity);
            return;
        }
        Assert.True(player.WalkingOnly && player.Landed);
        Assert.Equal(new Vector(x + dash + walk, floor), player.Origin);
        Assert.Equal(new Vector(walk, 0), player.Velocity);
        for (int i = 0; i < 10; i++)
        {
            stage.Tick(input);
            Assert.True(player.WalkingOnly && player.Landed);
            Assert.False(player.Falling || player.Jumping);
        }
    }
}
