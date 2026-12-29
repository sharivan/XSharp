using System.Reflection;
using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Entities;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private Beetron ApproachBeetron(int dx, int dy, bool solid = false)
    {
        Prepare(typeof(Beetron));
        Floor();
        var player = Target();
        var beetron = (Beetron) Spawn(typeof(Beetron));
        beetron.KillOnOffscreen = false;
        if (solid)
            typeof(Sprite).GetField("spriteCollider", BindingFlags.NonPublic | BindingFlags.Instance)!
                .SetValue(player, new SpriteCollider(player, player.Hitbox) { CheckCollisionWithSolidSprites = true });
        player.Origin = beetron.Origin + (dx, dy);
        return beetron;
    }

    [Theory]
    [InlineData(0, 14, 0, Direction.RIGHT, 0)]
    [InlineData(4, 14, 4, Direction.RIGHT, 0)]
    [InlineData(5, 20, 8, Direction.UP, 8)]
    [InlineData(-25, 20, -27, Direction.DOWN, 0)]
    public void BeetronOnlyStartsLiftingWithContactOnTop(int y, int afterX, int afterY, Direction side, int dy)
    {
        var body = ApproachBeetron(20, y, true);
        Vector origin = body.Origin;
        AdvanceBeetron(body);
        Assert.Equal(origin + (afterX, afterY), engine.Player.Origin);
        Assert.Equal(side, body.GetPlayerSolidContact(engine.Player).BlockingSides);
        Assert.Equal(FixedSingle.FromSubpixels(dy), body.Velocity.Y);
        AdvanceBeetron(body);
        if (side == Direction.DOWN)
            Assert.Equal(FixedSingle.FromSubpixels(-8), body.Velocity.Y);
        else if (side == Direction.RIGHT)
            Assert.Equal("Attack", body.CurrentAnimationName);
        else
            Assert.Equal(FixedSingle.FromSubpixels(16), body.Velocity.Y);
    }

    [Fact]
    public void BeetronWaitsForTheIncomingEndMarkerBeforeStartingTheJet()
    {
        var body = ApproachBeetron(64, 0);
        Vector origin = body.Origin;
        for (int tick = 0; tick <= 23; tick++)
        {
            AdvanceBeetron(body);
            Assert.True(body.Origin == origin, $"Started moving at {tick} with speed {body.Velocity}");
        }
        AdvanceBeetron(body);
        Assert.Equal(origin + new Vector(FixedSingle.FromSubpixels(24), 0), body.Origin);
    }

    [Fact]
    public void BeetronOrdinaryContactUsesTheExtendedBodyBeforeTheDrillSpins()
    {
        var body = ApproachBeetron(64, 0);
        AdvanceBeetron(body);
        var bounds = body.Origin + new Box(-26, -11, 78, 22);
        Assert.Equal(bounds, body.Hitbox);
        Assert.Equal(bounds, body.CollisionBox);
        Assert.Equal(4, body.ContactDamage.Floor());
    }
}
