using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed class X2PararoidS38ReviewTests
{
    [Theory]
    [InlineData(2815)]
    [InlineData(2817)]
    public void AssemblyWaitsForTheExactIntegerCameraTargetAfterThePlayerCrosses(int cameraX)
    {
        var opening = new PararoidS38Opening((2976, 352));
        static CollisionData Empty(Vector _) => CollisionData.NONE;

        Assert.Equal(0, opening.Advance(2848.75, 2816, Empty));
        Assert.Equal(0, opening.Advance(2849, cameraX, Empty));
        Assert.Equal(PararoidS38OpeningPhase.Waiting, opening.Phase);
        Assert.Equal(opening.Placement, opening.Origin);
        Assert.Equal(Vector.NULL_VECTOR, opening.Velocity);

        // Once the arena has taken the lock, only the camera comparison remains.
        Assert.Equal(0, opening.Advance(2848, cameraX, Empty, lockRequested: true));
        Assert.Equal(0x75, opening.Advance(2848, 2816.75, Empty, lockRequested: true));
        Assert.Equal(PararoidS38OpeningPhase.Assembling, opening.Phase);
        Assert.Equal(new Vector(2944, 352), opening.Origin);
        Assert.Equal(new Vector(1.25, -4), opening.Velocity);
        Assert.Equal(0, opening.Advance(null, cameraX, Empty, lockRequested: true));
    }
}

public sealed partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(1, 8, 6)]
    [InlineData(3, 12, 10)]
    [InlineData(5, 12, 10)]
    [InlineData(7, 16, 14)]
    public void PararoidS38ScrapSelectsItsContactBoxWithItsPoseAndLosesItOnBounce(
        ushort seed, int width, int height)
    {
        Prepare(typeof(PararoidS38));
        Floor();
        var actions = Get<Dictionary<string, PrecacheAction>>("precacheActions");
        foreach (var type in new[] { typeof(X2ActorDispatcher), typeof(PararoidS38Scrap), typeof(SnesObjectPoolController) })
            actions[type.AssemblyQualifiedName!] = new(type) { Called = true };
        var dispatcher = X2EnemyFactories.EnsureDispatcher(engine);
        dispatcher.NotifySpawn();
        dispatcher.PostSpawn();
        engine.World.ForegroundLayout.AddMap((112, 96), CollisionData.SOLID);
        engine.RNG.UpdateSeed(seed);
        Assert.True(dispatcher.SpawnPararoidScrap((108, 100), Direction.RIGHT));
        CompleteSpawns();

        var shot = engine.Entities.OfType<PararoidS38Scrap>().Single();
        Assert.Equal((FixedSingle) width, shot.Hitbox.Width);
        Assert.Equal((FixedSingle) height, shot.Hitbox.Height);
        Assert.Equal((FixedSingle) 2, shot.ContactDamage);
        Assert.Equal((FixedSingle) 3.5, shot.Velocity.X);
        for (int i = 0; i < 3; i++)
        {
            shot.PreThink();
            shot.DoFrame();
            shot.PostThink();
        }
        Assert.Equal((FixedSingle) (-1.75), shot.Velocity.X);
        Assert.Equal((FixedSingle) 0, shot.ContactDamage);
        Assert.Equal((FixedSingle) 0, shot.Hitbox.Width);
        Assert.Equal((FixedSingle) 0, shot.Hitbox.Height);
    }
}
