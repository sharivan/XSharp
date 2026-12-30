using System.Reflection;
using XSharp.Enemies.Common;
using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Entities;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private SoleSolar SolarSupportFixture(out Player player, int openingTicks = 81)
    {
        Prepare(typeof(SoleSolar));
        PrepareEnemyExplosion();
        Set("precachedSoundsByName", new Dictionary<string, int> { ["X Hurt"] = 0 });
        engine.Camera.SetOrigin(new Vector(100, 116), false);
        engine.PlayerPhysics = PlayerPhysicsProfile.FromName("x2");
        player = Target();
        player.ApplyConsolePhysics(engine.PlayerPhysics);
        player.Origin = (164, 36);
        var body = (SoleSolar) Spawn(typeof(SoleSolar));
        StepSoleSolar(body, openingTicks);
        player.Health = 16;
        typeof(Sprite).GetField("spriteCollider", BindingFlags.NonPublic | BindingFlags.Instance)!
            .SetValue(player, new SpriteCollider(player, player.Hitbox) { CheckCollisionWithSolidSprites = true });
        player.CheckTouchingEntities = true;
        return body;
    }

    [Theory]
    [InlineData(81, false)]
    [InlineData(82, true)]
    [InlineData(83, true)]
    [InlineData(103, true)]
    [InlineData(114, true)]
    [InlineData(115, true)]
    [InlineData(116, true)]
    [InlineData(117, false)]
    public void SoleSolarCorrectsTheFallingPlayerOnlyOnContact(int x, bool supported)
    {
        // Translate the room by (-932,-804). Starting at Y=780, supply the
        // pre-actor fall trajectory through the first correction at Y=814.
        var body = SolarSupportFixture(out var player);
        int writes = 0;
        player.HealthChangedEvent += (_, _) => writes++;
        for (int elapsed = 0; elapsed <= 16; elapsed++)
        {
            var before = new Vector(x, FixedSingle.FromSubpixels(-24 * 256 + 32 * elapsed * (elapsed + 1)));
            player.Origin = before;
            StepSoleSolar(body, 1);
            Assert.Equal(0, writes);
            Assert.Equal(before + (0, supported && elapsed == 16 ? -2 : 0), player.Origin);
        }

        var source = Assert.IsAssignableFrom<IPlayerSolidContactSource>(body);
        Assert.Equal(supported ? Direction.DOWN : Direction.NONE, source.GetPlayerSolidContact(player).BlockingSides);
        if (supported)
        {
            StepSoleSolar(body, 1);
            Assert.Equal(new Vector(x, 7), player.Origin);
            StepSoleSolar(body, 1);
            Assert.Equal(new Vector(x, 7), player.Origin);
        }
        Assert.Equal(16, player.Health.Floor());
        Assert.False(player.TakingDamage);
    }

    [Theory]
    [InlineData(115, 36, 116, 36, Direction.LEFT)]
    [InlineData(83, 36, 82, 36, Direction.RIGHT)]
    [InlineData(103, 36, 109, 36, Direction.LEFT)]
    [InlineData(115, 56, 115, 59, Direction.UP)]
    [InlineData(115, 68, 115, 68, Direction.NONE)]
    public void SoleSolarSidesAndUndersideDoNotMakeTheStemSolid(
        int x, int y, int expectedX, int expectedY, Direction expected)
    {
        var body = SolarSupportFixture(out var player);
        var fraction = FixedSingle.FromSubpixels(128);
        player.Origin = (x + fraction, y + fraction);
        StepSoleSolar(body, 1);
        Assert.Equal(new Vector(expectedX + fraction, expectedY + fraction), player.Origin);
        var source = Assert.IsAssignableFrom<IPlayerSolidContactSource>(body);
        var result = source.GetPlayerSolidContact(player);
        Assert.Equal(expected, result.BlockingSides);
        Assert.Equal(expected & Direction.BOTH_HORIZONTAL, result.WallJumpSide);
        Assert.Equal(16, player.Health.Floor());
    }

    [Fact]
    public void SoleSolarLiftCorrectsBeforeCarryingAndReleasesThePlayerOnDeparture()
    {
        var body = SolarSupportFixture(out var player, 16);
        var fraction = FixedSingle.FromSubpixels(192);
        player.Origin = (103, 73 + fraction);
        StepSoleSolar(body, 1);
        Assert.Equal(SoleSolarPhase.Rising, body.Phase);
        Assert.Equal(new Vector(103, 73 + fraction), player.Origin);
        StepSoleSolar(body, 1);
        Assert.Equal(new Vector(103, 70 + fraction), player.Origin);
        var source = Assert.IsAssignableFrom<IPlayerSolidContactSource>(body);
        Assert.Equal(Direction.DOWN, source.GetPlayerSolidContact(player).BlockingSides);
        StepSoleSolar(body, 63);
        Assert.Equal(new Vector(103, 7 + fraction), player.Origin);
        player.RefreshSolidContacts();
        Assert.True(player.Landed);
        player.Origin = (117, 7 + fraction);
        StepSoleSolar(body, 1);
        Assert.Equal(Direction.NONE, source.GetPlayerSolidContact(player).BlockingSides);
        player.RefreshSolidContacts();
        Assert.False(player.Landed);
        Assert.Equal(16, player.Health.Floor());
    }

    [Fact]
    public void SoleSolarRiderChangesTheTrackingDirectionAndTheBeamOrigin()
    {
        var body = SolarSupportFixture(out var player);
        player.Origin = (103, 7);
        StepSoleSolar(body, 61);
        Assert.Equal(SoleSolarPhase.Charging, body.Phase);
        for (int i = 1; i <= 42; i++)
        {
            StepSoleSolar(body, 1);
            Assert.Equal(new Vector(100, 36 + i), body.Origin);
            Assert.Equal(new Vector(103, 7 + i), player.Origin);
            Assert.Empty(engine.Entities.OfType<EnemyShot>());
        }
        StepSoleSolar(body, 21);
        Assert.Empty(engine.Entities.OfType<EnemyShot>());
        StepSoleSolar(body, 1);
        var shot = Assert.Single(engine.Entities.OfType<EnemyShot>());
        Assert.Equal(new Vector(108, 73), shot.Origin);
        Assert.Equal(5, shot.ContactDamage.Floor());
        Assert.Equal(16, player.Health.Floor());
        Assert.Equal(new Vector(103, 49), player.Origin);
    }

    [Fact]
    public void SoleSolarHalfSpeedCarriesOnlyAtIntegerCrossings()
    {
        var body = SolarSupportFixture(out var player);
        var fraction = FixedSingle.FromSubpixels(33);
        player.Origin = (103, 7 + fraction);
        StepSoleSolar(body, 61);
        body.Light = SoleSolarLight.Partial;
        for (int i = 1; i <= 6; i++)
        {
            StepSoleSolar(body, 1);
            Assert.Equal(new Vector(100, 36 + FixedSingle.FromSubpixels(128 * i)), body.Origin);
            Assert.Equal(new Vector(103, 7 + i / 2 + fraction), player.Origin);
        }
        typeof(Sprite).GetProperty(nameof(Sprite.CheckCollisionWithSolidSprites))!.SetValue(player, false);
        StepSoleSolar(body, 2);
        Assert.Equal(new Vector(100, 38), body.Origin);
        Assert.Equal(new Vector(103, 10 + fraction), player.Origin);
        var source = Assert.IsAssignableFrom<IPlayerSolidContactSource>(body);
        Assert.Equal(Direction.NONE, source.GetPlayerSolidContact(player).BlockingSides);
        Assert.Equal(16, player.Health.Floor());
    }
}
