using XSharp.Enemies.X1;
using XSharp.Engine;
using XSharp.Math.Fixed.Geometry;
using XSharp.Serialization;
using Xunit;

namespace XSharp.Tests;

public sealed class DeathRogumerCannonTests
{
    [Theory]
    [InlineData(false, Direction.LEFT)]
    [InlineData(true, Direction.RIGHT)]
    public void SourceInitializerFacesPlayerAndFirstPreparationFiresAfterNineteenUpdates(bool right, Direction facing)
    {
        var b = new DeathRogumerCannonMotion(right);
        var shots = new List<Direction>();
        for (int i = 0; i < 18; i++)
            b.Advance(right, false, 0, d => { shots.Add(d); return false; });
        Assert.Empty(shots);
        b.Advance(right, false, 0, d => { shots.Add(d); return false; });
        Assert.Equal(facing, Assert.Single(shots));
        Assert.Equal(90, b.Wait);
        Assert.False(b.Preparing);
        for (int i = 0; i < 89; i++)
            b.Advance(right, false, 0, d => { shots.Add(d); return true; });
        Assert.Single(shots);
    }
    [Fact]
    public void TurningCompletesItsOwnScriptBeforeFlippingAndReloading()
    {
        var b = new DeathRogumerCannonMotion(false);
        // During the shot script flags06 suppress tracking. Test the post-shot closed interval.
        for (int i = 0; i < 19; i++)
            b.Advance(false, false, 0, _ => true);
        b.Advance(true, false, 0, _ => throw new InvalidOperationException());
        Assert.Equal(4, b.Mode);
        Assert.Equal(Direction.LEFT, b.Facing);
        for (int i = 0; i < 33; i++)
            b.Advance(true, false, 0, _ => false);
        Assert.Equal(2, b.Mode);
        Assert.Equal(Direction.RIGHT, b.Facing);
        Assert.InRange(b.Wait, 89, 90);
    }
    [Fact]
    public void ContactConeGateKeepsSourceClosedPoseOrStartsTurn()
    {
        var b = new DeathRogumerCannonMotion(true);
        for (int i = 0; i < 19; i++)
            b.Advance(true, false, 0, _ => false);
        b.Advance(true, true, 8, _ => false);
        Assert.Equal(2, b.Mode);
        Assert.Equal(0, b.Animation.Frame);
        b.Advance(true, true, 0, _ => false);
        Assert.Equal(4, b.Mode);
    }
    [Theory]
    [InlineData(Direction.LEFT, -190)]
    [InlineData(Direction.RIGHT, 190)]
    public void ProjectileUsesOwnFramesTwoPixelMotionAndPreMovementTimeout(Direction direction, int travel)
    {
        var b = new DeathRogumerCannonShotMotion((200.5, 100.25), direction);
        b.Advance(() => false, () => true);
        Assert.Equal(6, b.Animation.Frame);
        for (int i = 0; i < 95; i++)
            b.Advance(() => false, () => true);
        Assert.Equal(new Vector(200.5 + travel, 100.25), b.Origin);
        Assert.Equal(1, b.Remaining);
        Assert.False(b.Finished);
        b.Advance(() => throw new InvalidOperationException(), () => true);
        Assert.True(b.Finished);
        Assert.True(b.RequestsExplosion);
    }
    [Fact]
    public void ContactExplodesBeforeMovementButDrawCullRemovesSilently()
    {
        var b = new DeathRogumerCannonShotMotion((100, 100), Direction.RIGHT);
        b.Advance(() => false, () => true);
        b.Advance(() => true, () => true);
        Assert.Equal(new Vector(100, 100), b.Origin);
        Assert.True(b.RequestsExplosion);
        var c = new DeathRogumerCannonShotMotion((100, 100), Direction.RIGHT);
        c.Advance(() => false, () => true);
        c.Advance(() => false, () => false);
        Assert.True(c.Finished);
        Assert.False(c.RequestsExplosion);
    }
    [Fact]
    public void SnapshotRetainsPreparationAndTurningState()
    {
        var b = new DeathRogumerCannonMotion(true);
        for (int i = 0; i < 9; i++)
            b.Advance(true, false, 0, _ => false);
        using var buffer = new MemoryStream();
        using var serializer = new BinarySerializer(buffer);
        serializer.WriteObject(b);
        string[] first = Observe();
        buffer.Position = 0;
        b = (DeathRogumerCannonMotion) serializer.ReadObject();
        Assert.Equal(first, Observe());
        string[] Observe()
        {
            var rows = new List<string>();
            for (int i = 0; i < 150; i++)
            {
                bool fired = false;
                b.Advance(i < 50, false, 0, _ => fired = true);
                rows.Add($"{b.Mode}:{b.Wait}:{b.Facing}:{b.Animation.Frame}:{fired}");
            }
            return rows.ToArray();
        }
    }
}

public partial class CommonEnemyIntegrationTests
{
    [Fact]
    public void DeathRogumerCannonEmitsOwnNativeProjectileAtTheSourceMuzzle()
    {
        Prepare(typeof(DeathRogumerCannon));
        Target().NoClip = true;
        var cannon = (DeathRogumerCannon) Spawn(typeof(DeathRogumerCannon));
        cannon.KillOnOffscreen = false;
        for (int i = 0; i < 19; i++)
        {
            cannon.PreThink();
            cannon.DoFrame();
            cannon.PostThink();
            CompleteSpawns();
        }
        var shot = Assert.Single(engine.Entities.OfType<DeathRogumerCannonShot>());
        Assert.Equal(cannon.Origin + (32, -2), shot.Origin);
        Assert.Equal(6, shot.CurrentAnimation.CurrentFrame);
        Assert.Equal(2, shot.Health.Floor());
        Assert.Equal(2, shot.ContactDamage.Floor());
        Assert.True(shot.IgnoreShots);
        Assert.Empty(engine.Entities.OfType<XSharp.Enemies.Common.EnemyShot>());
    }
}
