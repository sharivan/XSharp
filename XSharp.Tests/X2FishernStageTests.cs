using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X2FishernStageTests
{
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void FirstShaftSwimmerClearsTheReefAndReturnsDuringWallJumps(bool originalSlots)
    {
        using var stage = new PackagedStage(originalSlots, nativeCameraBounds: true);
        stage.LoadX2(3, 0);
        var game = stage.Game;
        for (int i = 0; i < 500 && game.Player is not { Alive: true, PlayerSpawning: false, InputLocked: false }; i++)
            stage.Tick();
        var player = game.Player;
        var fish = Assert.Single(game.Entities.OfType<Fishern>(), a => a.PixelOrigin == new Vector(373, 645));
        Assert.False(fish.Alive);

        bool cleared = false, returned = false, leftWall = false;
        for (int i = 0; i < 930; i++)
        {
            // Cross the two ledges, drop down the shaft and keep the
            // swimmer in range while bouncing against the left wall.
            Keys keys = player.Origin.Y < 480 && i < 500 ? Keys.RIGHT : Keys.LEFT;
            // The first Batton hit now reaches X at 127. Wait for
            // control before the ledge at X=313 and the step at X=409.
            if (i is >= 185 and < 201 or >= 267 and < 283 || i >= 455 && i % 58 < 10)
                keys |= Keys.JUMP;
            stage.Tick(keys);
            Assert.False(player.Dying);
            leftWall |= player.WallSliding && player.Origin.X < 400 && player.Origin.Y > 775;
            if (!fish.Alive || fish.MarkedToRemove)
            {
                Assert.False(cleared);
                continue;
            }
            if (fish.Direction == Direction.RIGHT && fish.Origin.X > 500) cleared = true;
            if (cleared && fish.Direction == Direction.LEFT && fish.Origin.X < 405) returned = true;
            if (returned && leftWall && fish.Direction == Direction.RIGHT && fish.Origin.X > 425)
                return;
        }
        Assert.Fail($"Fishern at {fish.Origin}, cleared={cleared}, returned={returned}, X at wall={leftWall}");
    }
}
