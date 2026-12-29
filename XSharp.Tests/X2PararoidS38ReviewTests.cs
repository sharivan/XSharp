using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Items;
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
    [InlineData(0, false)]
    [InlineData(13, false)]
    [InlineData(0, true)]
    [InlineData(13, true)]
    public void PararoidS38RestoresBoundsThenDrawsForTheItemBeforeRetiring(int firstTick, bool full)
    {
        PrepareEventSpawning();
        Prepare(typeof(PararoidS38));
        PrepareEnemyExplosion();
        PrepareDropSheet(typeof(LifeUp));
        engine.UseOriginalObjectSlots = true;
        Set("cameraConstraints", new List<Vector>());
        engine.CameraConstraintsBox = new Box(3200, 1420, 1400, 600);
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[typeof(PararoidS38Arena).AssemblyQualifiedName!] =
            new(typeof(PararoidS38Arena)) { Called = true };
        var body = engine.Entities.Create<PararoidS38>().Target;
        body.Alive = true;
        body.Visible = false;
        body.Origin = (4000.75, 1888.25);
        var arena = engine.Entities.Create<PararoidS38Arena>().Target;
        arena.Initialize(body);
        arena.RequestLock(new Player { InputLocked = true }, body.PixelOrigin);
        var locked = new Box(3840, 1792, 256, 224);
        var cleared = new Box(3840, 1420, 760, 600);
        Assert.Equal(locked, engine.CameraConstraintsBox);
        var dispatcher = X2EnemyFactories.EnsureDispatcher(engine);
        dispatcher.NotifySpawn();
        dispatcher.PostSpawn();
        var effects = SnesObjectPoolController.GetOrCreate(engine, 0x1818, 32, 40).Pool;
        for (int i = 0; i < 40; i++)
            Assert.True(effects.TryAllocate(1000 + i, out _));
        var items = SnesObjectPoolController.GetOrCreate(engine, 0x1518, 48, 16).Pool;
        if (full)
            for (int i = 0; i < 16; i++)
                Assert.True(items.TryAllocate(2000 + i, out _));
        var wram = new byte[0x2000];
        wram[0x9CC] = unchecked((byte) (firstTick - 1));
        dispatcher.ImportInitialEnemyPool(wram);
        engine.RNG.UpdateSeed(0x1234);
        int draws = 0;
        engine.RNG.Advanced += (before, _) =>
        {
            Assert.False(body.MarkedToRemove);
            Assert.Equal(++draws == 37 ? cleared : locked, engine.CameraConstraintsBox);
            if (draws == 37)
                Assert.Equal(0xC6AB, before);
        };
        arena.BeginDefeat();
        arena.AdvanceDefeat(body);
        Assert.True(arena.Defeating);
        Assert.Equal(0, draws);
        var frame = typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!;
        for (int i = 0; i < 180; i++)
        {
            frame.SetValue(engine, engine.FrameCounter + 1);
            int previous = draws;
            Assert.Empty(engine.Entities.OfType<Item>());
            arena.AdvanceDefeat(body);
            int effectDraws = ((firstTick + i) & 15) == 0 ? 3 : 0;
            Assert.Equal(effectDraws + (i == 179 ? 1 : 0), draws - previous);
            Assert.Equal(i < 179, arena.Defeating);
            Assert.Equal(i < 179 && ((firstTick + i) & 1) == 0, body.Visible);
            Assert.Equal(new Vector(4000.75, 1888.25), body.Origin);
            Assert.Equal(i == 179, body.MarkedToRemove);
        }
        Assert.Equal(37, draws);
        Assert.Equal(0x54FF, engine.RNG.Value);
        Assert.Equal(cleared, engine.CameraConstraintsBox);
        if (full)
        {
            Assert.Empty(engine.Entities.OfType<Item>());
            Assert.Equal(0, items.FreeCount);
            return;
        }
        var item = Assert.IsType<LifeUp>(Assert.Single(engine.Entities.OfType<Item>()));
        Assert.Equal(new Vector(4000, 1888), item.Origin);
        Assert.True(items.TryGetOwnedSlot(item.Index, out var slot));
        Assert.Equal(0x1518, slot.Address);
        item.Kill();
        Assert.False(items.TryGetOwnedSlot(item.Index, out _));
    }

    [Theory]
    [InlineData(0x0000, typeof(SmallHealthRecover))]
    [InlineData(0x6900, typeof(SmallHealthRecover))]
    [InlineData(0x1400, typeof(BigHealthRecover))]
    [InlineData(0x3000, typeof(BigHealthRecover))]
    [InlineData(0xDB00, typeof(SmallAmmoRecover))]
    [InlineData(0x9600, typeof(SmallAmmoRecover))]
    [InlineData(0x4100, typeof(BigAmmoRecover))]
    [InlineData(0xA500, typeof(BigAmmoRecover))]
    [InlineData(0x5000, typeof(LifeUp))]
    [InlineData(0x5500, typeof(LifeUp))]
    public void PararoidS38RowOneUsesBothEndsOfEachDropInterval(ushort seed, Type expected)
    {
        PrepareEventSpawning();
        PrepareDropSheet(expected);
        engine.UseOriginalObjectSlots = false;
        engine.RNG.UpdateSeed(seed);
        PararoidS38Arena.DropDefeatItem(engine, (123.5, 234.25));
        var item = Assert.Single(engine.Entities.OfType<Item>());
        Assert.IsType(expected, item);
        Assert.Equal(new Vector(123, 234), item.Origin);
        Assert.Equal(Consts.ITEM_DURATION_FRAMES, item.DurationFrames);
    }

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
