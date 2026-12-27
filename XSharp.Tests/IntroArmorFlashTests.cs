using XSharp.Enemies.X1;
using XSharp.Engine.Entities;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Fact]
    public void VilePalettePreservesNativeIndicesForTheDamageFlash()
    {
        // US 1.1 $85:C0A2, OBJ bank 4. Only index zero is transparent.
        int[] colors = [0x40EB, 0x7558, 0x73B0, 0x3F5E, 0x2A5B, 0x19B8, 0x192F, 0x2080,
            0x30C0, 0x3D00, 0x5122, 0x7BDE, 0x5294, 0x35AD, 0x14A5];
        Assert.Equal(colors, RoadAttackerPassenger.Colors.Skip(1)
            .Select(c => (c.R >> 3) | (c.G >> 3) << 5 | (c.B >> 3) << 10));
    }

    private RoadAttackerPassenger PrepareIntroArmorTarget()
    {
        engine.UseOriginalObjectSlots = true;
        PrepareEventSpawning();
        PreparePassenger();
        PrepareSupport();
        Target();
        var actor = engine.Entities.Create<RoadAttackerPassenger>().Target;
        actor.Origin = (202.5, 144.25);
        actor.Spawn();
        engine.spawnedEntities.Remove(actor);
        FinishSpawn(actor);
        actor.BeginCombat(new RoadAttackerArrival(actor.Origin));
        return actor;
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void IntroArmorRescueImpactConsumesTheFirstFlashTickAndSharesTheDamageGate(bool alreadyFlashing)
    {
        var body = PrepareIntroArmorTarget();
        body.Combat.Position = new Vector(170, 414);
        body.Combat.Phase = 26;
        var rescue = new IntroRescueMotion(body.Combat, (130, 417), 3, Vector.NULL_VECTOR);
        for (int tick = 0; tick < 243; ++tick)
            rescue.Advance(body.Combat, _ => 0);
        if (alreadyFlashing)
            engine.Player.Hurt(body, 1);
        int health = body.Health.Floor();
        rescue.Advance(body.Combat, _ => 0);
        Assert.True(rescue.HitThisUpdate);
        Assert.Equal(!alreadyFlashing, body.SyncEscape(rescue));
        Assert.Equal(health - IntroRescueMotion.RescueDamage, body.Health.Floor());
        Assert.Equal(4, body.FlashCooldown);
        Assert.Equal(7 * 256, body.Combat.Recoil);
        for (int tick = 1; tick <= 5; tick++)
        {
            rescue.Advance(body.Combat, _ => 0);
            Assert.False(body.SyncEscape(rescue));
            Assert.Equal(System.Math.Max(0, 4 - tick), body.FlashCooldown);
            Assert.Equal(7 * 256 - 64 * tick, body.Combat.Recoil);
        }
    }

    [Fact]
    public void VileHitReservesTheFlashBeforeThePelletAndFollowsTheArmorForTwentyUpdates()
    {
        var actor = PrepareIntroArmorTarget();
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1928, 32, 31).Pool;
        var ram = new byte[8192];
        // The first hit in the encounter still exposes the old record on frame 680.
        ram[0x1928 + 4] = 0xD0;
        ram[0x1928 + 5] = 0x42;
        ram[0x1928 + 6] = 0x1D;
        ram[0x1928 + 8] = 0x20;
        ram[0x1928 + 9] = 1;
        pool.RestoreVacantRecords(ram);
        engine.Player.Hurt(actor, 1);
        var flash = Assert.Single(engine.Entities.OfType<IntroArmorFlash>());
        Assert.Equal(0, flash.NativeSlot);
        Assert.Equal(1, engine.FindFreeX1SmallEffectSlot(31));
        engine.spawnedEntities.Remove(flash);
        FinishSpawn(flash);
        Assert.False(flash.Visible);
        Assert.Equal((byte)4, flash.OriginalObjectPalette);
        Assert.Equal(RoadAttackerPassenger.Sheet, flash.PaletteName);
        Assert.Equal(new Vector(7490.8125, 288), flash.Origin);
        Assert.Equal(35, flash.CurrentAnimation.CurrentFrame);
        Assert.Equal(0xC3ED, flash.AnimationState.ScriptAddress);
        for (int age = 1; age <= 21; age++)
        {
            actor.Origin += (1, 0);
            flash.PreThink();
            flash.DoFrame();
            Assert.Equal(age == 21, flash.MarkedToRemove);
            if (age == 21) break;
            Assert.True(flash.Visible);
            Assert.Equal(new Vector(202.8125 + age, 144), flash.Origin);
            Assert.Equal(age == 20 ? 39 : 35 + age / 2 % 5, flash.CurrentAnimation.CurrentFrame);
            Assert.Equal(0xC3ED + 3 * (age / 2), flash.AnimationState.ScriptAddress);
            Assert.Equal(2 - age % 2, flash.AnimationState.Remaining);
            Assert.Equal(age == 20 ? 0x80 : 0, flash.AnimationState.Flags);
            flash.PostThink();
        }
        Assert.Equal(0, engine.FindFreeX1SmallEffectSlot(31));
        Assert.Equal(31, pool.FreeCount);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void VileFlashCooldownDoesNotBlockFurtherDamageAndAllowsOverlappingFlashes(bool firstAllocationFails)
    {
        var actor = PrepareIntroArmorTarget();
        var carrier = new RoadAttackerCarrier();
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1928, 32, 31).Pool;
        if (firstAllocationFails)
            for (int i = 0; i < 31; i++)
                Assert.True(pool.TryAllocate(5000 + i, out _));
        // Isolate the flash allocator between the four-tick dust emissions.
        // IntroArmorDustTests covers the shared slot when both effects run.
        engine.Player.AlignX1LogicClock(1);
        actor.Combat.Phase = 8; // Wait before the punch without crossing a movement boundary.
        for (int tick = 0; tick <= 5; tick++)
        {
            actor.AdvanceCombat(carrier, engine.Player, _ => 0);
            engine.Player.Hurt(actor, 1);
            if (tick == 0 && firstAllocationFails)
                for (int i = 0; i < 31; i++)
                    pool.Release(5000 + i, (0, 0));
            Assert.Equal(126 - tick, actor.Health.Floor());
            int expected = (firstAllocationFails ? 0 : 1) + (tick == 5 ? 1 : 0);
            Assert.Equal(expected, engine.FindFreeX1SmallEffectSlot(31));
        }
        Assert.Equal(firstAllocationFails ? new[] { 0 } : new[] { 0, 1 },
            engine.Entities.OfType<IntroArmorFlash>().Select(f => f.NativeSlot).Order());
    }
}
