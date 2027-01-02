using XSharp.Enemies.Common;
using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Items;
using XSharp.Engine.Players;
using XSharp.Engine.Graphics;
using XSharp.Engine.Sound;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private void PrepareTubamailEffects()
    {
        PrepareEnemyExplosion();
        PrepareFacingSprite<X2EnemyExplosion>("X2 Enemy Explosion", "Original", 9);
        PrepareCannonDriverAmbient();
        engine.RNG.UpdateSeed(0);
    }

    private void PrepareCannonDriverAmbient()
    {
        var smoke = typeof(CannonDriverAmbient);
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[smoke.AssemblyQualifiedName!] =
            new PrecacheAction(smoke) { Called = true };
        var sheet = new MemorySheet();
        EnemyDefinition.AddSequences(sheet, CannonDriverAmbient.Data);
        var sheets = Get<List<SpriteSheet>>("spriteSheets");
        var key = CannonDriverAmbient.Data.Key;
        Get<Dictionary<string, int>>("spriteSheetsByName")[key] = sheets.Count;
        sheets.Add(sheet);
        Get<Dictionary<string, int>>("precachedPalettesByName")[key] = 0;
    }

    private Tubamail DescendingTubamail(int sign, bool limited = true)
    {
        PrepareX2CameraPool(limited);
        PrepareTubamailChild();
        PrepareTubamailEffects();
        Target().Origin = (100 + 48 * sign, 300);
        engine.Camera.SetOrigin((128, 300), false);
        var dispatcher = StartX2SlotImporter();
        if (limited) dispatcher.ImportInitialEnemyPool(new byte[8192]);
        var child = engine.Entities.Create<Tubamail>(new { Origin = new Vector(100, 300), Descends = true }).Target;
        if (limited) Assert.True(X2ActorDispatcher.AdmitCameraEnemy(engine, child));
        child.Spawn();
        CompleteImportedEnemy(child);
        StepCrystalRoom(child, limited ? 2 : 1);
        Assert.Equal(new Vector(0, 2), child.Velocity);
        return child;
    }

    [Theory]
    [InlineData(-1, true)]
    [InlineData(1, true)]
    [InlineData(-1, false)]
    [InlineData(1, false)]
    public void TubamailFallsAfterSetupWithTwentyMovementVisitsAndATerminalSmoke(int sign, bool limited)
    {
        var child = DescendingTubamail(sign, limited);
        var dispatcher = X2EnemyFactories.EnsureDispatcher(engine);
        dispatcher.AlignLogicClock(3);
        var commands = new List<NativeSoundRequest>();
        engine.NativeSoundRequested += commands.Add;
        var origin = child.Origin;
        int draws = 0;
        engine.RNG.Advanced += (_, _) => draws++;
        child.Break();
        Assert.Empty(engine.Entities.OfType<CannonDriverAmbient>());
        StepCrystalRoom(child);
        Assert.Equal(origin, child.Origin);
        Assert.Equal(new Vector(sign * 1.75, 0), child.Velocity);
        Assert.Equal(0, child.ContactDamage.Floor());
        Assert.True(child.IgnoreShots);
        Assert.Equal(1, draws);

        for (int visit = 1; visit <= 20; visit++)
        {
            var velocity = new Vector(FixedSingle.FromSubpixels(sign * System.Math.Min(0x480, 0x1C0 + visit * 64)),
                FixedSingle.FromSubpixels(visit * 8));
            origin += velocity;
            StepCrystalRoom(child);
            Assert.Equal(origin, child.Origin);
            Assert.Equal(velocity, child.Velocity);
            Assert.True(child.Alive && !child.MarkedToRemove);
            Assert.Equal(visit + 1, engine.Entities.OfType<CannonDriverAmbient>().Count());
            if (visit != 20) Assert.Empty(engine.Entities.OfType<X2EnemyExplosion>());
        }

        Assert.Equal(22, draws); // Twenty-one trail draws and one row-two drop roll.
        var explosion = Assert.Single(engine.Entities.OfType<X2EnemyExplosion>());
        Assert.Equal(limited ? 0x1818 + 20 * 32 : 0, explosion.NativeSlotAddress);
        Assert.Equal(origin.RoundToFloor(), explosion.Origin);
        Assert.Equal(6, commands.Count(c => c.Action == "Tubamail falling destruction pulse"));
        Assert.Equal("Enemy explosion", commands[^2].Action);
        Assert.Equal("Tubamail falling destruction pulse", commands[^1].Action);
        if (limited) Assert.NotEqual(0, dispatcher.LinkedEnemyPriority(child));
        StepCrystalRoom(child);
        Assert.True(child.MarkedToRemove);
        Assert.Equal(0, dispatcher.LinkedEnemyPriority(child));
        Assert.Equal(22, draws);
    }

    [Theory]
    [InlineData(-1, 0, 4)]
    [InlineData(1, 2, 8)]
    [InlineData(-1, 4, -6)]
    [InlineData(1, 6, -8)]
    [InlineData(-1, 8, 0)]
    [InlineData(1, 10, -2)]
    [InlineData(-1, 12, 6)]
    [InlineData(1, 14, 1)]
    public void TubamailTrailingSmokeKeepsRecycledFractionsAndMovesOppositeFlight(int sign, ushort seed, int offset)
    {
        var child = DescendingTubamail(sign);
        var effects = SnesObjectPoolController.GetOrCreate(engine, 0x1818, 32, 40).Pool;
        var memory = new byte[8192];
        X2RecycledBytes(memory, 0x1818, 192, 128);
        effects.ImportInitialState(memory);
        engine.RNG.UpdateSeed(seed);
        child.Break();
        StepCrystalRoom(child);
        var smoke = Assert.Single(engine.Entities.OfType<CannonDriverAmbient>());
        Assert.Equal(child.Direction, smoke.Direction);
        Assert.Equal(new Vector(-sign, -0.5), smoke.Velocity);
        var point = child.PixelOrigin + (0.75, offset + 0.5);
        Assert.Equal(point, smoke.Origin);
        Assert.False(smoke.Visible);
        for (int i = 0; i < 24; i++)
        {
            StepCrystalRoom(smoke);
            point += (-sign, -0.5);
            Assert.Equal(point, smoke.Origin);
            Assert.True(smoke.Visible);
        }
        Assert.Equal(31, smoke.Motion.Animation.Frame);
        StepCrystalRoom(smoke);
        Assert.True(smoke.MarkedToRemove);
        Assert.Equal(40, effects.FreeCount);
    }

    [Fact]
    public void TubamailFullEffectPoolPreservesDrawsAndTheDestructionClock()
    {
        var child = DescendingTubamail(-1);
        var effects = SnesObjectPoolController.GetOrCreate(engine, 0x1818, 32, 40).Pool;
        for (int i = 0; i < 40; i++) Assert.True(effects.TryAllocate(5000 + i, out _));
        int draws = 0;
        engine.RNG.Advanced += (_, _) => draws++;
        var requests = new List<NativeSoundRequest>();
        engine.NativeSoundRequested += requests.Add;
        X2EnemyFactories.EnsureDispatcher(engine).AlignLogicClock(1);
        child.Break();
        StepCrystalRoom(child, 20);
        Assert.Equal(0, draws);
        Assert.Equal(5, requests.Count);
        StepCrystalRoom(child);
        Assert.Equal(1, draws);
        Assert.Equal("Enemy explosion", requests[^1].Action);
        Assert.Empty(engine.Entities.OfType<X2EnemyExplosion>());
        Assert.Empty(engine.Entities.OfType<CannonDriverAmbient>());
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(1)]
    public void TubamailLinkedJetTracksMovementAndReleasesAfterFallSetup(int sign)
    {
        var child = DescendingTubamail(sign);
        var effects = SnesObjectPoolController.GetOrCreate(engine, 0x1818, 32, 40).Pool;
        StepCrystalRoom(child, 2);
        Assert.Equal(39, effects.FreeCount);
        var jet = Assert.Single(engine.Entities.OfType<TubamailLaunch>());
        Assert.Equal(child.Direction, jet.Direction);
        Assert.False(jet.Visible);
        Assert.Equal(5, jet.CurrentAnimation.CurrentFrame);
        for (int i = 1; i <= 17; i++)
        {
            StepCrystalRoom(child);
            StepCrystalRoom(jet);
            Assert.True(jet.Visible);
            Assert.Equal(5 + i / 2 % 3, jet.CurrentAnimation.CurrentFrame);
            Assert.Equal(child.PixelOrigin, jet.Origin);
        }
        Assert.Equal(new Vector(100 + sign * 2, 302), child.Origin);
        child.Break();
        StepCrystalRoom(child);
        Assert.Equal(new Vector(100 + sign * 2, 302), child.Origin);
        Assert.Equal(new Vector(sign * 2, 0), child.Velocity);
        Assert.Equal(38, effects.FreeCount);
        Assert.True(jet.Alive);
        StepCrystalRoom(jet);
        Assert.True(jet.MarkedToRemove);
        Assert.Equal(39, effects.FreeCount);
        StepCrystalRoom(child);
        Assert.Equal(new Vector(100 + sign * 4.25, 302.03125), child.Origin);
    }

    [Fact]
    public void TubamailDropProbesTheLeadingSideBeforeTheFloorAndKeepsItsFraction()
    {
        var child = DescendingTubamail(1);
        Floor();
        engine.World.ForegroundLayout.AddMap((112, 288), CollisionData.SOLID);
        engine.World.ForegroundLayout.AddMap((96, 304), CollisionData.SOLID);
        child.Break();
        StepCrystalRoom(child, 2);
        Assert.Equal(new Vector(100, 296.03125), child.Origin);
        Assert.Equal(new Vector(100, 296), Assert.Single(engine.Entities.OfType<X2EnemyExplosion>()).Origin);
        Assert.Equal(2, engine.Entities.OfType<CannonDriverAmbient>().Count());
        Assert.False(child.MarkedToRemove);
        StepCrystalRoom(child);
        Assert.True(child.MarkedToRemove);
    }

    [Fact]
    public void TubamailLethalContactSubmitsBeforeAnyFallingEffectAndUsesTheSecondResistanceRow()
    {
        var child = DescendingTubamail(-1);
        engine.PlayerBuster = BusterProfile.X2;
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[typeof(ReinforcedProbe).AssemblyQualifiedName!] =
            new PrecacheAction(typeof(ReinforcedProbe)) { Called = true };
        Get<Dictionary<string, int>>("precachedSoundsByName")["Small Hit"] = 0;
        var shot = TestReinforcedAttack(0);
        shot.Bind(engine.Player);
        shot.Origin = child.Origin + (0, 2);
        Assert.True(SnesObjectPoolController.X2PlayerWeapons(engine).Pool.TryAllocate(shot.Index, out _));
        StepCrystalRoom(child);
        Assert.Equal(1, child.Health.Floor());
        Assert.Empty(engine.Entities.OfType<CannonDriverAmbient>());
        StepCrystalRoom(child);
        Assert.Equal(0, child.Health.Floor());
        Assert.True(child.Visible && child.IgnoreShots);
        Assert.Empty(engine.Entities.OfType<CannonDriverAmbient>());
        StepCrystalRoom(child);
        var trail = Assert.Single(engine.Entities.OfType<CannonDriverAmbient>());
        var dispatcher = X2EnemyFactories.EnsureDispatcher(engine);
        ushort seed = engine.RNG.Value;
        var death = X2MovieActor(child, dispatcher).GetProperty("controller");
        Assert.Equal(6, death.GetProperty("routine").GetInt32());
        Assert.Equal(2, death.GetProperty("step").GetInt32());
        Assert.Equal(20, death.GetProperty("remaining").GetInt32());
        var smoke = X2MovieActor(trail, dispatcher);
        Assert.Equal(0x10, smoke.GetProperty("dispatch").GetInt32());
        Assert.Equal(3, smoke.GetProperty("controller").GetProperty("animationFrame").GetInt32());
        Assert.Equal(seed, engine.RNG.Value);
    }

    [Fact]
    public void TubamailGeneratorRetainsItsCountUntilTheCleanupVisit()
    {
        var (dispatcher, generator) = PrepareX2Tubamail(new byte[8192]);
        PrepareTubamailEffects();
        TickTubamail(generator, 56);
        var child = Assert.Single(engine.Entities.OfType<Tubamail>());
        CompleteImportedEnemy(child);
        Assert.False(child.Descends);
        StepCrystalRoom(child);
        Assert.Equal(new Vector(0, -1.75), child.Velocity);
        child.Break();
        StepCrystalRoom(child, 21);
        Assert.Equal(1, dispatcher.TubamailCount);
        Assert.Equal(101, dispatcher.LinkedEnemyPriority(child));
        Assert.Equal(new Vector(176.25, 306.5625), child.Origin);
        StepCrystalRoom(child);
        Assert.Equal(0, dispatcher.TubamailCount);
        Assert.Equal(0, dispatcher.LinkedEnemyPriority(child));
    }

    [Fact]
    public void TubamailRestoresTheBodyPaletteBeforeTestingBitOneOnMovementOnly()
    {
        var child = DescendingTubamail(1);
        var palettes = Get<List<Palette>>("precachedPalettes");
        Get<Dictionary<string, int>>("precachedPalettesByName")["flashingPalette"] = palettes.Count;
        palettes.Add(new Moq.Mock<Palette>().Object);
        X2EnemyFactories.EnsureDispatcher(engine).AlignLogicClock(1);
        child.Break();
        string normal = TubamailS.Data.Key;
        foreach (string expected in new[] { normal, "flashingPalette", normal, normal, "flashingPalette" })
        {
            StepCrystalRoom(child);
            Assert.Equal(expected, child.PaletteName);
        }
    }

    [Theory]
    [InlineData(187, null)]
    [InlineData(188, typeof(SmallHealthRecover))]
    [InlineData(229, typeof(SmallHealthRecover))]
    [InlineData(230, typeof(BigHealthRecover))]
    [InlineData(253, typeof(BigHealthRecover))]
    public void TubamailRowTwoDrawPrecedesTheFinalTrail(ushort seed, Type expected)
    {
        var child = DescendingTubamail(1);
        PrepareBusterSheet();
        foreach (var type in new[] { typeof(SmallHealthRecover), typeof(BigHealthRecover) })
            Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] = new(type) { Called = true };
        child.Break();
        StepCrystalRoom(child, 20);
        engine.RNG.UpdateSeed(seed);
        var draws = new List<int>();
        engine.RNG.Advanced += (_, value) => draws.Add((byte)value);
        StepCrystalRoom(child);
        Assert.Equal(2, draws.Count);
        Assert.Equal(seed + 2, draws[0]);
        if (expected is null)
            Assert.Empty(engine.Entities.OfType<Item>());
        else
        {
            var pickup = Assert.Single(engine.Entities.OfType<Item>());
            Assert.Equal(expected, pickup.GetType());
            Assert.Equal(0x1518, pickup.CameraEventSlotAddress);
        }
    }
}
