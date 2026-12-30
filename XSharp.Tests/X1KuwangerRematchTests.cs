using XSharp.Bosses.X1;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies.Bosses.Bosspider;
using XSharp.Engine.Players;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X1KuwangerRematchTests
{
    [Theory]
    [InlineData(false, 256)]
    [InlineData(false, 304)]
    [InlineData(true, 256)]
    [InlineData(true, 304)]
    public void FirstFortressDoorKeepsTheRematchWhenTheShaftScrollEndsLower(bool originalSlots, int top)
    {
        using var level = new PackagedStage(originalSlots, nativeCameraBounds: true);
        level.LoadX1(9, 4, levelTest: true);
        var game = level.Game;
        game.PlayerPhysics = (originalSlots ? PlayerProfile.X1Strict : PlayerProfile.X1).Physics;
        for (int i = 0; i < 330; i++) level.Tick();
        var finalBoss = Assert.IsType<Bosspider>(game.Boss);
        var actor = Assert.Single(game.Entities.OfType<Kuwanger>());

        // Bring the camera up through the event bands before walking into
        // the actual 07/0C door. Keep the arrival height across its scroll.
        game.CameraConstraintsBox = new Box(3840, top, 256, 224);
        var scan = Assert.Single(game.Entities.OfType<CameraEventSpawner>());
        for (int y = 416; y >= top; y -= 16)
        {
            game.Camera.SetOrigin((3968, y + 128), false);
            scan.OnCameraUpdated();
        }
        var player = game.Player;
        player.Origin = (4032, 355);
        player.StopMoving();
        player.UpdatePartition(true);
        bool crossing = false;
        for (int step = 0; step < 860; step++)
        {
            player.Invincible = true;
            level.Tick(game.BossBattle || player.Origin.X >= 4224 ? Keys.NONE : Keys.RIGHT);
            crossing |= player.CrossingBossDoor;
            if (game.Boss == actor && game.BossBattle && actor.Visible && !player.InputLocked)
                break;
        }
        Assert.True(crossing);
        Assert.Equal(new Vector(4096, top), game.Camera.LeftTop);
        Assert.True(game.BossBattle);
        Assert.Same(actor, game.Boss);
        Assert.True(actor.Alive && actor.Visible);
        Assert.False(player.InputLocked);
        Assert.False(finalBoss.Alive);
        Assert.Equal(actor.MaxHealth, actor.Health);
    }
}
