using Moq;
using Moq.Protected;
using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.IO;
using XSharp.Engine.World;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private static readonly Lazy<LevelPackage> MorgunStage = new(() => PalettePackage("X2", 4));

    private Morgun SetupMorgunPath(int x, int y, bool right, ushort seed)
    {
        PrepareEventSpawning();
        Mock.Get(engine).Protected().Setup<Scene>("CreateScene", ItExpr.IsAny<int>())
            .Returns<int>(id => new Mock<Scene>(id).Object);
        var loader = new JsonLevelLoader(MorgunStage.Value);
        loader.ApplyGeometry(engine);
        Set("customLevel", loader);
        engine.Camera.NoConstraints = true;
        engine.Camera.SetOrigin((x, y), false);
        var player = Target();
        player.Origin = (x - 80, y - 50);
        Prepare(typeof(Morgun));
        Morgun actor = engine.Entities.Create<Morgun>(new { Origin = new Vector(x, y), StartsRight = right });
        actor.Spawn();
        actor.CreateResources();
        actor.NotifySpawn();
        actor.PostSpawn();
        engine.RNG.UpdateSeed(seed);
        return actor;
    }

    [Fact]
    public void MorgunKeepsTheIncomingBodyWhenItsTailChangesOnTheSameVisit()
    {
        var actor = SetupMorgunPath(2672, 264, false, 0x0D37);
        for (int t = 0; t <= 38; ++t)
        {
            StepMorgun(actor);
            Assert.Equal(t >= 2, actor.CheckTouchingEntities);
            if (t == 2)
                Assert.Equal(actor.Origin + new Box(-16, -9, 32, 20), actor.Hitbox);
            if (t is 3 or 37)
            {
                Assert.Equal(actor.Origin + new Box(-16, -9, 20, 22), actor.Hitbox);
                Assert.Equal(actor.Origin + new Box(-9, -12, 14, 24), actor.CollisionBox);
            }
            if (t == 38)
                Assert.Equal(actor.Origin + new Box(-10, -12, 20, 20), actor.Hitbox);
        }
    }

    [Fact]
    public void MorgunQueuesBothIgnitionsOneVisitBeforeFireContact()
    {
        var actor = SetupMorgunPath(2672, 264, false, 0x0D37);
        Prepare(typeof(GasPipe));
        GasPipe Vent(int x, int y, bool right)
        {
            GasPipe pipe = engine.Entities.Create<GasPipe>(new { Origin = new Vector(x, y), StartsRight = right });
            pipe.Spawn();
            pipe.CreateResources();
            pipe.NotifySpawn();
            pipe.PostSpawn();
            return pipe;
        }
        var upper = Vent(2662, 295, true);
        var lower = Vent(2666, 343, false);
        StepMorgun(actor); // Setup visit. The pipe timer starts on visit 1.
        for (int t = 1; t <= 44; t++)
        {
            StepMorgun(actor);
            StepMorgun(upper);
            StepMorgun(lower);
            if (t >= 30)
            {
                Assert.Equal(t < 37 ? "Emitting" : t == 37 ? "Igniting" : "Burning", upper.ActionName);
                Assert.Equal(t < 43 ? "Emitting" : t == 43 ? "Igniting" : "Burning", lower.ActionName);
                Assert.Equal(t >= 38 ? 2 : 0, (int) upper.ContactDamage);
                Assert.Equal(t >= 44 ? 2 : 0, (int) lower.ContactDamage);
            }
        }
    }

    [Fact]
    public void MorgunIgnitesTheTwoGasVentsOnTheOutgoingTailVisits()
    {
        var actor = SetupMorgunPath(2672, 264, false, 0x0D37);
        var upper = new Box(2658 - 19, 295 - 12, 38, 24);
        var lower = new Box(2670 - 19, 343 - 12, 38, 24);
        for (int t = 0; t <= 43; t++)
        {
            StepMorgun(actor);
            if (t is 36 or 37) Assert.Equal(t == 37, actor.HasFlameContact(upper));
            if (t is 42 or 43) Assert.Equal(t == 43, actor.HasFlameContact(lower));
        }
        foreach (int fraction in new[] { 0, 200, 255 })
        {
            actor.Origin = (2654, FixedSingle.FromSubpixels(308 * 256 + fraction));
            Assert.True(actor.HasFlameContact(lower));
            actor.Origin -= (0, 1);
            Assert.False(actor.HasFlameContact(lower));
        }
    }

    [Fact]
    public void MorgunJumpMarkerThirteenPublishesAHorizontalSegment()
    {
        var actor = SetupMorgunPath(2642, 720, true, 0x0D37);
        for (int t = 0; t <= 126; t++) StepMorgun(actor);
        Assert.Equal(new Vector(2748, 784), actor.Origin.RoundToFloor());
        Assert.Equal(Direction.RIGHT, actor.Direction);
        // $06:C891 offsets the mirrored center by -11, with radii 15 and 0.
        foreach (var facing in new[] { Direction.RIGHT, Direction.LEFT })
        {
            actor.Direction = facing;
            int x = 2748 - 11 * facing.GetHorizontalSignal();
            foreach (int dx in new[] { -35, -34, 0, 34, 35 })
            foreach (int dy in new[] { -13, -12, 0, 12, 13 })
            {
                var gas = new Box(x + dx - 19, 784 + dy - 12, 38, 24);
                Assert.Equal(dx is >= -34 and <= 34 && dy is >= -12 and <= 12, actor.HasFlameContact(gas));
            }
        }
    }

    private Morgun PrepareMorgunVolley(int free, int xSub = 0, int ySub = 0)
    {
        var actor = SetupMorgunPath(2672, 264, false, 1);
        engine.UseOriginalObjectSlots = true;
        engine.Player.Origin = (2752, 214);
        var dispatcher = X2EnemyFactories.EnsureDispatcher(engine);
        dispatcher.NotifySpawn();
        dispatcher.PostSpawn();
        var ram = new byte[8192];
        for (int i = free; i < 8; ++i)
            ram[0x1318 + 64 * i] = 1;
        ram[0x131C] = (byte)xSub;
        ram[0x131F] = (byte)ySub;
        dispatcher.ImportInitialEnemyPool(ram);
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.LevelAssetsPrecached))!.SetValue(engine, true);
        return actor;
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    public void MorgunConsumesTheMarkerOnThreeVisitsEvenWhenThePoolIsFull(int free)
    {
        var actor = PrepareMorgunVolley(free);
        for (int visit = 0; visit <= 99; ++visit)
        {
            StepMorgun(actor);
            int attempts = visit switch { < 95 => 0, < 98 => 1, 98 => 2, _ => 3 };
            Assert.Equal(System.Math.Min(free, attempts), engine.Entities.OfType<MorgunFlame>().Count());
        }
        Assert.Equal(6, (byte)typeof(Morgun).GetField("shotIndex",
            System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)!.GetValue(actor)!);
        IX2ProjectileSlotSource pool = Assert.Single(engine.Entities.OfType<X2ActorDispatcher>());
        Assert.False(pool.HasFreeProjectileSlot);
        Vector[] positions = [(2659, 273), (2663, 299), (2623, 1069)];
        foreach (var shot in engine.Entities.OfType<MorgunFlame>())
        {
            int index = shot.ControllerPriority + 100;
            Assert.InRange(index, 0, free - 1);
            Assert.Equal(positions[index], shot.Origin);
            if (index != 2) continue;
            FinishSpawn(shot);
            StepMorgun(shot);
            Assert.False(shot.MarkedToRemove);
            StepMorgun(shot);
            Assert.True(shot.MarkedToRemove);
            Assert.True(pool.HasFreeProjectileSlot);
        }
    }

    [Theory]
    [InlineData(0, 0)]
    [InlineData(240, 200)]
    public void MorgunFirstFlameKeepsTheSlotFractionsAndMovesAfterInitialization(int fx, int fy)
    {
        var actor = PrepareMorgunVolley(1, fx, fy);
        for (int t = 0; t <= 95; ++t) StepMorgun(actor);
        var shot = Assert.Single(engine.Entities.OfType<MorgunFlame>());
        FinishSpawn(shot);
        Vector start = (FixedSingle.FromSubpixels(2659 * 256 + fx), FixedSingle.FromSubpixels(273 * 256 + fy));
        Assert.Equal(start, shot.Origin);
        StepMorgun(shot);
        Assert.Equal(start, shot.Origin);
        Assert.False(shot.Visible);
        for (int i = 1; i <= 89; i++)
        {
            StepMorgun(shot);
            Assert.False(shot.MarkedToRemove);
            Assert.Equal(start + new Vector(FixedSingle.FromSubpixels(i * 284), FixedSingle.FromSubpixels(-i * 425)), shot.Origin);
            Assert.Equal(shot.Origin + new Box(-3, -4, 8, 8), shot.Hitbox);
        }
        Vector last = shot.Origin;
        StepMorgun(shot);
        Assert.True(shot.MarkedToRemove);
        Assert.Equal(last, shot.Origin);
    }

    [Theory]
    [InlineData(2626, 601, 1, 53, 55, 2742, 662)]
    [InlineData(2642, 720, 1, 48, 59, 2774, 782)]
    [InlineData(2672, 264, -1, 2, 21, 2649, 297)]
    [InlineData(2678, 408, -1, 21, 32, 2633, 454)]
    [InlineData(2712, 896, -1, 42, 49, 2617, 955)]
    [InlineData(2690, 1068, -1, 27, 37, 2633, 1119)]
    public void MorgunChecksAheadBeforeSweepingAndRetainsBothFractionsAtTheWall(int x, int y, int sign,
        int ahead, int impact, int stopX, int stopY)
    {
        var actor = SetupMorgunPath(x, y, sign == 1, 0x0D37);
        var expected = actor.Origin;
        for (int tick = 0; tick <= impact; tick++)
        {
            StepMorgun(actor);
            if (tick >= 2)
                expected += new Vector(FixedSingle.FromSubpixels(sign * (128 + 16 * (tick - 1))),
                    FixedSingle.FromSubpixels(512 - 8 * (tick - 1)));
            if (tick == impact)
                expected += new Vector(stopX - expected.X.Floor(), stopY - expected.Y.Floor());
            Assert.True(expected == actor.Origin, $"Visit {tick} expected {expected}, found {actor.Origin}");
            if (tick == ahead) Assert.Equal(14, actor.CurrentAnimation.CurrentFrame);
        }
        for (int i = 1; i <= 16; i++)
        {
            StepMorgun(actor);
            Assert.Equal(expected, actor.Origin);
        }
        Assert.Equal(21, actor.CurrentAnimation.CurrentFrame);
        for (int i = 1; i <= 10; i++)
        {
            StepMorgun(actor);
            expected += new Vector(FixedSingle.FromSubpixels(-sign * (128 + 16 * i)),
                FixedSingle.FromSubpixels(512 - 8 * i));
            Assert.Equal(expected, actor.Origin);
        }
        Assert.Equal(sign == 1 ? Direction.LEFT : Direction.RIGHT, actor.Direction);
        StepMorgun(actor);
        Assert.Equal(Direction.RIGHT, actor.Direction);
        expected += new Vector(FixedSingle.FromSubpixels(-sign * 288 + 16), FixedSingle.FromSubpixels(424));
        Assert.Equal(expected, actor.Origin);
    }

    [Theory]
    [InlineData(0x0D37, 21, 2649, 297, 224, 112)]
    [InlineData(1, 22, 2648, 298, 16, 200)]
    public void MorgunChangesTerrainReachWithTheIncomingMarker(ushort seed, int visit, int x, int y, int fx, int fy)
    {
        var actor = SetupMorgunPath(2672, 264, false, seed);
        for (int i = 0; i <= visit; i++) StepMorgun(actor);
        Assert.Equal(new Vector(FixedSingle.FromSubpixels(x * 256 + fx),
            FixedSingle.FromSubpixels(y * 256 + fy)), actor.Origin);
        var contact = actor.Origin;
        StepMorgun(actor);
        Assert.Equal(contact, actor.Origin);
    }
}
