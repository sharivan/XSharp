using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies.TurnCannon;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    // Kuwanger Stage (after Iceless), X1 USA Rev 1, BSNESv115+.
    // Use camera-relative coordinates so the small test world can hold the whole flight.
    private (TurnCannonShot Shot, Player Player) PrepareCannonContact(int address, Vector launch, Vector target)
    {
        StartX1CannonVolley(8, 31, true);
        engine.CompleteGameplaySpawns();
        var shot = Assert.Single(engine.Entities.OfType<TurnCannonShot>(), s => s.CameraEventSlotAddress == address);
        engine.Camera.SetOrigin((128, 112), false);
        engine.UpdatePlayerPhysicsBeforeActors = true;
        PrepareEnemyExplosion();
        Get<Dictionary<string, int>>("precachedSoundsByName")["X Hurt"] = 0;

        var player = engine.Player;
        player.CapturePhysics(PlayerPhysicsProfile.MegaManXStrict);
        player.Origin = target;
        player.Velocity = Vector.NULL_VECTOR;
        player.Health = 13;
        player.CheckTouchingEntities = true;
        shot.Origin = launch;
        return (shot, player);
    }

    private static void DispatchCannonShot(TurnCannonShot shot)
    {
        StepScenery(shot);
        shot.PostThink();
    }

    [Theory]
    [InlineData(-1, false, false)] // One pixel outside.
    [InlineData(0, false, true)]   // Recorded shared Y edge.
    [InlineData(1, false, true)]   // One pixel inside.
    [InlineData(0, true, false)]   // A rejected hit does not consume the projectile.
    public void X1TurnCannonDiagonalTestsAfterMotionAndReleasesOnlyOnAcceptedDamage(
        int targetOffset, bool immune, bool hit)
    {
        // $1468 allocates at 1138. The player stands still through the hit at 1220.
        var (shot, player) = PrepareCannonContact(0x1468, (65.5, 230.28125), (185.25, 95.21484375 + targetOffset));
        if (immune)
            player.MakeInvincible(120);
        var speed = new Vector(1.4375, -1.4375);
        Assert.Equal(speed, shot.Velocity);
        DispatchCannonShot(shot); // 1139, initialization only.
        Assert.Equal(new Vector(65.5, 230.28125), shot.Origin);
        for (int step = 1; step <= 80; step++)
        {
            DispatchCannonShot(shot);
            Assert.Equal(new Vector(65.5, 230.28125) + step * speed, shot.Origin);
            Assert.Equal((FixedSingle)13, player.Health);
            Assert.False(shot.MarkedToRemove);
        }
        Assert.Equal(new Vector(180.5, 115.28125), shot.Origin);
        DispatchCannonShot(shot);
        Assert.Equal(new Vector(181.9375, 113.84375), shot.Origin);
        Assert.Equal(speed, shot.Velocity);
        Assert.Equal((FixedSingle)(hit ? 11 : 13), player.Health);
        Assert.Equal(hit, player.TakingDamage);
        Assert.Equal(hit, shot.MarkedToRemove);
        Assert.Equal(hit ? 0 : 0x1468, shot.CameraEventSlotAddress);
        if (hit)
        {
            Assert.Equal(Direction.LEFT, player.Direction);
            Assert.Equal(Vector.NULL_VECTOR, player.Velocity);
        }
    }

    [Fact]
    public void X1TurnCannonDiagonalWaitsForPreviousSubmissionAtTheFirstSharedXEdge()
    {
        // $1428 allocates at 466. Its initialization does not submit the projectile.
        var (shot, player) = PrepareCannonContact(0x1428, (78.1875, 85.84375), (65.85546875, 100.55078125));
        DispatchCannonShot(shot); // 467, +0E still clear.
        DispatchCannonShot(shot); // 468, +0E becomes $81 after the contact check.
        Assert.Equal(new Vector(76.75, 84.40625), shot.Origin);
        Assert.Equal(shot.Hitbox.Left.Floor(), player.Hitbox.Right.Floor());
        Assert.Equal((FixedSingle)13, player.Health);
        Assert.False(shot.MarkedToRemove);

        player.Origin += (0, 0.25); // Player update preceding projectile dispatch 469.
        DispatchCannonShot(shot);
        Assert.Equal(new Vector(75.3125, 82.96875), shot.Origin);
        Assert.Equal((FixedSingle)11, player.Health);
        Assert.True(player.TakingDamage);
        Assert.Equal(Direction.RIGHT, player.Direction);
        Assert.True(shot.MarkedToRemove);
        Assert.Equal(0, shot.CameraEventSlotAddress);
    }

    [Fact]
    public void X1TurnCannonDiagonalExpiresBeforeAnotherMoveOrContact()
    {
        // $1428 from allocation 310 to expiry 407, translated by (1280, 536).
        // Keep the player clear until a synthetic contact on the expiry dispatch.
        var (shot, player) = PrepareCannonContact(0x1428, (150.75, 188.40625), (200, 80));
        DispatchCannonShot(shot);
        for (int step = 0; step < 95; step++)
            DispatchCannonShot(shot);
        var last = new Vector(14.1875, 51.84375);
        Assert.Equal(last, shot.Origin);
        Assert.False(shot.MarkedToRemove);
        player.Origin = last;
        DispatchCannonShot(shot);
        Assert.Equal(last, shot.Origin);
        Assert.Equal((FixedSingle)13, player.Health);
        Assert.True(shot.MarkedToRemove);
        Assert.Equal(0, shot.CameraEventSlotAddress);
    }
}
