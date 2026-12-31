using XSharp.Enemies.X3;
using XSharp.Engine;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Players;
using XSharp.Math.Fixed.Geometry;
using Xunit;
using Phase = XSharp.Engine.Players.X2ShoryukenActionControl.Phase;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X3HotareecaFinishTests
{
    [Fact]
    public void ShoryukenIsHeldForTheFreezeAndEndsWhenTheX3WaitTakesControl()
    {
        using var stage = new PackagedStage(true, nativeCameraBounds: true) { ProfileOverride = PlayerProfile.X2 };
        stage.LoadX3(4, 0, levelTest: true);
        var game = stage.Game;
        for (int i = 0; i < 470 && game.Player is not { Alive: true, Standing: true, Landed: true, InputLocked: false }; i++)
            stage.Tick();
        var player = game.Player;
        Assert.True(player.Landed && player.Standing && !player.InputLocked);
        game.PlayerHasShoryuken = true;
        player.Health = 32;
        player.Invincible = true;

        // Isolate an airborne kill on the opening stretch of stage 04.
        // Use the room gate and real projectile, without playing the route.
        game.PrecacheEntityAssets(typeof(Hotareeca));
        game.ObjectTile = 8;
        var body = game.Entities.Create<Hotareeca>(new { Origin = player.Origin + (10, -20), KillOnOffscreen = false }).Target;
        body.Spawn();
        for (int i = 0; i < 200 && (!body.Alive || !body.CheckTouchingEntities); i++) stage.Tick();
        Assert.True(body.CheckTouchingEntities && body.Alive && !player.InputLocked);
        body.Origin = player.Origin + (18, -26);
        body.Health = 1;
        foreach (var input in new[] { Keys.RIGHT, Keys.DOWN, Keys.DOWN | Keys.RIGHT, Keys.SHOT })
            stage.Tick(input);
        Assert.True(player.Shoryukening);
        for (int i = 0; i < 20 && body.Health > 0; i++) stage.Tick();
        Assert.Equal(0, body.Health);
        Assert.Equal(Phase.Diagonal, player.TechniqueSnapshot.ShoryukenAction?.Phase);

        for (int i = 1; i <= 32; i++) stage.Tick();
        var held = (player.Origin, player.Velocity, player.TechniqueSnapshot.ShoryukenAction);
        Assert.Equal(Phase.Rise, held.ShoryukenAction?.Phase);
        Assert.Equal(109, player.TechniqueSnapshot.ShoryukenImage);
        Assert.True(player.InputLocked && game.FreezingSprites && game.ShoryukenWeaponActive);
        Assert.NotEmpty(Trails());
        for (int i = 0; i < 60; i++)
        {
            stage.Tick();
            Assert.Equal(held, (player.Origin, player.Velocity, player.TechniqueSnapshot.ShoryukenAction));
        }

        // $3F:E2BA releases the pools. $04:936E replaces the player
        // action instead of restoring $42 as X2 $08:DC9C would do.
        stage.Tick();
        Assert.Equal(held.Origin, player.Origin);
        Assert.Equal(Vector.NULL_VECTOR, player.Velocity);
        Assert.False(game.FreezingSprites || player.Shoryukening || player.TechniqueSnapshot.ShoryukenMotionPrepared);
        Assert.False(game.ShoryukenWeaponActive);
        Assert.Empty(Trails());
        stage.Tick();
        Assert.Equal(held.Origin + (0, 0.25), player.Origin);
        Assert.Equal(new Vector(0, 0.25), player.Velocity);

        for (int i = 95; i <= 674; i++)
        {
            stage.Tick();
            Assert.True(player.InputLocked);
            Assert.False(player.Shoryukening || game.ShoryukenWeaponActive);
        }
        Assert.True(player.Standing && player.Landed);
        Assert.Empty(Trails());
        var landing = player.Origin;
        stage.Tick();
        Assert.False(player.InputLocked);
        Assert.True(!body.Alive || body.MarkedToRemove);
        stage.Tick();
        Assert.True(player.Standing && player.Landed);
        Assert.Equal(landing, player.Origin);
        Assert.False(player.Shoryukening || game.ShoryukenWeaponActive);
        Assert.Empty(Trails());

        IEnumerable<X2ShoryukenTrailEffect> Trails() =>
            game.Entities.OfType<X2ShoryukenTrailEffect>().Where(f => f.Alive && !f.MarkedToRemove);
    }
}
