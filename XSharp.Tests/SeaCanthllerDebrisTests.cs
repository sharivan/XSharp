using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(5, 15, 12, 11, 0, 2)]
    [InlineData(6, 50, 7, 13, 1, 2)]
    [InlineData(7, -12, 20, 19, 0, 2)]
    [InlineData(6, 50, 7, 13, 0, 1)]
    [InlineData(7, -12, 20, 19, 0, 0)]
    public void SeaCanthllerDetachedPieceKeepsParentVelocityAndRetiresAfterBothSceneClaims(
        int piece, int dx, int dy, int image, int first, int available)
    {
        // X2 USA $03:96F4, $03:973D and $01:F068. The earlier allocation
        // is the explosion at the offset. Only the debris inherits motion.
        engine.UseOriginalObjectSlots = true;
        Prepare(typeof(SeaCanthller));
        PrepareSlidameDestruction();
        engine.Camera.SetOrigin((128, 128), false);
        var body = (SeaCanthller) Spawn(typeof(SeaCanthller));
        body.ActiveEncounter!.Advance(400, false);
        CompleteSpawns();
        var part = engine.Entities.OfType<SeaCanthllerPart>().Single(p => p.Part == piece);
        body.Origin = (146.5, 120.25);
        body.Velocity = (-0.5, -1.25);
        part.Origin = (146.125, 120.875);

        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1818, 32, 40).Pool;
        for (int i = 0; i < 40; i++)
            Assert.True(pool.TryAllocate(14000 + i, out _));
        for (int i = first; i < first + available; i++)
            pool.Release(14000 + i, (22.75, 11.25));

        ushort seed = engine.RNG.Value;
        part.Health = 0;
        Assert.False(part.MarkedToRemove);
        Assert.True(part.IgnoreShots);
        Assert.Equal(0, (int) part.ContactDamage);
        Assert.Equal(5, (int) body.Health);
        CompleteSpawns();
        Assert.Equal(seed, engine.RNG.Value);
        Assert.False(pool.HasFree);
        if (available > 0)
        {
            var explosion = Assert.Single(engine.Entities.OfType<X2EnemyExplosion>());
            Assert.Equal(0x1818 + 32 * first, explosion.NativeSlotAddress);
            Assert.Equal(new Vector(146 + dx, 120 + dy), explosion.PixelOrigin);
        }
        else
            Assert.Empty(engine.Entities.OfType<X2EnemyExplosion>());

        // $03:946B still follows once, even with no room for either request.
        body.Origin = (151.5, 119.25);
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!.SetValue(engine, 1L);
        part.PreThink();
        part.DoFrame();
        part.PostThink();
        Assert.True(part.MarkedToRemove);
        Assert.Equal(new Vector(151.125, 119.875), part.Origin);
        Assert.Equal(5, (int) body.Health);
        if (available < 2)
        {
            Assert.Empty(engine.Entities.OfType<X2EnemyDebris>());
            return;
        }

        var fragment = Assert.Single(engine.Entities.OfType<X2EnemyDebris>());
        Assert.Equal(0x1818 + 32 * (first + 1), fragment.NativeSlotAddress);
        Assert.Equal(piece + 0x5F, fragment.FragmentSubtype);
        Assert.Equal(SeaCanthller.Data.Key, fragment.SpriteSheetName);
        Assert.Equal(image, fragment.CurrentAnimation.CurrentFrame);
        Assert.Equal(body.Velocity, fragment.Velocity);
        Assert.False(fragment.Visible);
        Vector position = (146.75, 120.25);
        Assert.Equal(position, fragment.Origin);
        for (int tick = 1; tick <= 17; tick++)
        {
            fragment.PreThink();
            fragment.DoFrame();
            fragment.PostThink();
            var velocity = new Vector(-0.5, FixedSingle.FromSubpixels(-320 + tick * 8));
            position += velocity;
            Assert.Equal(position, fragment.Origin);
            Assert.Equal(velocity, fragment.Velocity);
            Assert.Equal(image, fragment.CurrentAnimation.CurrentFrame);
            Assert.Equal(16 - tick % 16, fragment.OriginalState.AnimationRemaining);
            Assert.Equal((tick & 1) != ((first + 1) & 1), fragment.Visible);
        }
        engine.Camera.SetOrigin((700, 500), false);
        fragment.PreThink();
        fragment.DoFrame();
        fragment.PostThink();
        Assert.True(fragment.MarkedToRemove);
        Assert.Equal(position, fragment.Origin);
        Assert.True(pool.HasFree);
        Assert.Equal(seed, engine.RNG.Value);
    }
}
