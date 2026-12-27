using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies.AxeMax;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void X1AxeMaxBaseSeparatesTheSideFlagFromTheNarrowBody(bool slotted)
    {
        engine.UpdatePlayerPhysicsBeforeActors = true;
        engine.UseOriginalObjectSlots = slotted;
        var player = Target();
        player.ApplyConsolePhysics(PlayerPhysicsProfile.MegaManXStrict);
        player.CreateResources();
        player.SpriteCollider.CheckCollisionWithSolidSprites = true;
        var root = PrepareAxeMaxAudioActor(0);
        InitializePendingAxeMaxSprites();
        var body = root.TrunkBase;
        body.Origin = (101, 120);
        var ignored = new EntitySet<Sprite>(player);

        // Full Penguin recording, translated by (-368, -1040). The first
        // two visits touch only the wider side probe. The third penetrates
        // the narrow body by one pixel. Keep both fractional bytes.
        void Visit(Vector before, int correction, Direction side)
        {
            player.Origin = before;
            TickRecoveryActor(body);
            ignored.Clear();
            var contact = engine.GetPlayerSolidContact(player, ignored);
            Assert.Contains(body, ignored.AsEnumerable());
            Assert.Equal(side, contact.BlockingSides);
            Assert.Equal(before + (correction, 0), player.Origin);
        }
        Visit((82.71875, 106.44140625), 0, Direction.RIGHT);
        Visit((84.1875, 101.6171875), 0, Direction.RIGHT);
        Visit((85.65625, 97.04296875), -1, Direction.RIGHT);
        Visit((86.125, 92.71875), 0, Direction.NONE);
        // The shorter opening recording leaves the wide probe after one
        // visit without touching the physical body.
        Visit((82.71875, 101.71875), 0, Direction.RIGHT);
        Visit((84.1875, 97.14453125), 0, Direction.NONE);

        player.ApplyConsolePhysics(PlayerPhysicsProfile.MegaManX);
        ignored.Clear();
        Assert.Equal(Direction.NONE, engine.GetPlayerSolidContact(player, ignored).BlockingSides);
        Assert.DoesNotContain(body, ignored.AsEnumerable());
    }

    [Theory]
    [InlineData(16, 0, 1, 0, Direction.LEFT)]
    [InlineData(-16, 0, -1, 0, Direction.RIGHT)]
    [InlineData(0, -20, 0, -4, Direction.DOWN)]
    [InlineData(5, 14, 0, 0, Direction.UP | Direction.LEFT)]
    [InlineData(-19, -20, 0, 0, Direction.RIGHT)]
    [InlineData(-19, -21, 0, 0, Direction.NONE)]
    public void X1AxeMaxBaseUsesInclusiveEdgesAndDoesNotPullPlayersDown(
        int dx, int dy, int moveX, int moveY, Direction sides)
    {
        Vector center = (100, 100);
        var position = center + (dx, dy);
        var hitbox = new Box(position + (0, -1), (-6, -14), (6, 14));
        var movement = AxeMaxTrunk.ResolveBody(center, position, hitbox, out var contact);
        Assert.Equal(new Vector(moveX, moveY), movement);
        Assert.Equal(sides, contact);
    }
}
