using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Weapons;
using XSharp.Gameplay.X2;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X2TiranosCrystalHunterStageTests
{
    [Theory]
    [InlineData(false, false)]
    [InlineData(false, true)]
    [InlineData(true, false)]
    [InlineData(true, true)]
    [InlineData(false, false, true)]
    [InlineData(true, true, true)]
    public void CrystalHunterCanReachTheFortressPatrolBeforeOrDuringItsFirstSalvo(
        bool originalSlots, bool salvo, bool lethal = false)
    {
        using var stage = new PackagedStage(originalSlots, nativeCameraBounds: true);
        stage.LoadX2(11, 0);
        var game = stage.Game;
        game.StageSize = (256, 224);
        game.DrawScale = 1;
        for (int i = 0; i < 500 && game.Player is not { Alive: true, Standing: true, Landed: true }; i++)
            stage.Tick();
        var player = game.Player;
        Assert.True(player.Landed && player.Standing);
        Assert.True(game.TryUnlockWeapon(BaseEngine.CrystalHunterWeaponId));
        Assert.True(game.TrySelectWeapon(BaseEngine.CrystalHunterWeaponId));

        // Follow the player into event 21. Neither the patrol nor its shots
        // are created or moved by the test.
        game.Camera.NoConstraints = true;
        player.Origin = (1032, 3151);
        player.Direction = Direction.LEFT;
        for (int i = 0; i < 180 && !game.Entities.OfType<Tiranos>().Any(b => b.Alive); i++)
            stage.Tick();
        var body = Assert.Single(game.Entities.OfType<Tiranos>(), b => b.Alive);
        int age = salvo ? 78 : 60;
        for (int i = 0; i < age && body.ControllerAge < age; i++) stage.Tick();
        Assert.Equal(age, body.ControllerAge);
        Assert.Equal(new Vector(969, 3151), body.Origin.RoundToFloor());
        Assert.Equal(10, body.Health.Floor());
        var rounds = game.Entities.OfType<TiranosProjectile>().Where(b => b.Alive && !b.MarkedToRemove);
        var bullet = salvo ? Assert.Single(rounds) : null;
        if (!salvo) Assert.Empty(rounds);
        if (lethal) body.Health = 1;
        int health = player.Health.Floor();
        stage.Tick(Keys.SHOT);
        var crystal = Assert.Single(game.Entities.OfType<X2CrystalHunterWeapon>(), s => s.Alive);
        Assert.Equal(new Vector(1016, 3148), crystal.Origin.RoundToFloor());
        for (int t = 1; t <= 9; t++)
        {
            stage.Tick();
            if (t <= 8) Assert.False(body.IsCrystallized);
            if (t == 6 && bullet != null)
            {
                Assert.True(bullet.Alive && !bullet.MarkedToRemove);
                Assert.Equal(2, bullet.Health.Floor());
                Assert.Equal(new Vector(3, 0), bullet.Velocity);
                Assert.Equal((2, 2), (bullet.Hitbox.Width.Floor(), bullet.Hitbox.Height.Floor()));
                Assert.Equal(new Vector(993, 3153), bullet.Origin.RoundToFloor());
                Assert.Equal(new Vector(996, 3149), crystal.Origin.RoundToFloor());
                Assert.True(crystal.Hitbox.IsOverlaping(bullet.Hitbox));
                Assert.Equal(CrystalHunterPhase.Flight, crystal.OriginalState.Phase);
                Assert.Equal(0, crystal.OriginalState.ReflectionCooldown);
                Assert.Equal(-832, crystal.OriginalState.Vx);
            }
        }
        if (lethal)
        {
            Assert.False(body.IsCrystallized);
            Assert.Equal(0, body.Health.Floor());
            Assert.Equal(CrystalHunterPhase.Retired, crystal.OriginalState.Phase);
            stage.Tick();
            Assert.True(!body.Alive || body.MarkedToRemove);
            Assert.True(!crystal.Alive || crystal.MarkedToRemove);
            return;
        }

        Assert.Equal(9, body.Health.Floor());
        Assert.Same(body, crystal.CapturedEnemy);
        Assert.True(body.IsCrystallized);
        Assert.Equal(CrystalHunterPhase.Capture, crystal.OriginalState.Phase);
        Assert.Equal(0, crystal.OriginalState.ReflectionCooldown);
        int frozenAge = body.ControllerAge;
        for (int t = 10; t <= 28; t++)
        {
            stage.Tick();
            var state = crystal.OriginalState;
            Assert.Equal(t < 28 ? CrystalHunterPhase.Capture : CrystalHunterPhase.Settled, state.Phase);
            Assert.Equal(t switch { < 18 => 6, < 21 => 7, < 24 => 8, < 28 => 9, _ => 10 }, state.Image);
            if (t == 16 && bullet != null)
            {
                Assert.True(bullet.Alive && !bullet.MarkedToRemove);
                Assert.Equal(new Vector(1023, 3153), bullet.Origin.RoundToFloor());
                Assert.Equal(health, player.Health.Floor());
            }
            if (t == 17)
            {
                Assert.Empty(rounds);
                Assert.Equal(health - (salvo ? 2 : 0), player.Health.Floor());
                if (game.UpdatePlayerPhysicsBeforeActors) Assert.False(player.TakingDamage);
            }
            if (t == 18) Assert.Equal(salvo, player.TakingDamage);
        }
        Assert.Equal(frozenAge, body.ControllerAge);
        Assert.Equal(new Vector(969, 3146), crystal.Origin.RoundToFloor());
        Assert.Equal(new Vector(969, 3151), body.Origin.RoundToFloor());
        Assert.Empty(rounds);
    }
}
