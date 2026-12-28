using System.Buffers.Binary;
using System.Reflection;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    private Probe PrepareX2ChargeParticle(bool originalSlots = true)
    {
        var player = PrepareNativeChargeHost();
        engine.PlayerProfile = PlayerProfile.X2;
        engine.PlayerBuster = BusterProfile.X2;
        engine.UseOriginalObjectSlots = originalSlots;
        engine.Camera.Size = (256, 224);
        engine.Camera.SetOrigin(128, 128, false);
        player.Origin = (100, 100);
        player.Health = 16;
        ObserveWeaponRequestsWithoutAllocatingEntities();
        return player;
    }

    private static void TickX2ParticleInput(Probe player, Keys keys)
    {
        TickOnlyWeaponInput(player, keys);
        typeof(Player).GetMethod("UpdateBusterChargeEffects", BindingFlags.Instance | BindingFlags.NonPublic)!
            .Invoke(player, null);
    }

    private static void VisitX2Particle(ChargingEffect effect)
    {
        effect.PreThink();
        effect.DoFrame();
        effect.PostThink();
    }

    private void SpawnX2Particle(Entity effect)
    {
        effect.Spawn();
        engine.spawnedEntities.Remove(effect);
        effect.NotifySpawn();
        effect.PostSpawn();
    }

    [Fact]
    public void X2ChargeParticleUsesTheFirstVacantSharedSlotAndReleasesDuringItsOwnVisit()
    {
        var player = PrepareX2ChargeParticle();
        var slots = SnesObjectPoolController.GetOrCreate(engine, 0x0B48, 32, 12);
        var ram = new byte[8192];
        ram[0x0B68 + 4] = 29;
        ram[0x0B68 + 7] = 33;
        slots.Pool.RestoreVacantRecords(ram);
        Assert.True(slots.Pool.TryAllocate(1000, out _));

        for (int i = 0; i < 20; i++) TickX2ParticleInput(player, Keys.SHOT);
        Assert.Null(player.ChargingEffect);
        TickX2ParticleInput(player, Keys.SHOT);
        var effect = Assert.IsType<ChargingEffect>(player.ChargingEffect);
        Assert.Equal(0x0B68, effect.CameraEventSlotAddress);
        Assert.Equal(10, slots.Pool.FreeCount);
        Assert.True(effect.Spawning && effect.InitializeInCurrentUpdate);
        engine.spawnedEntities.Remove(effect);
        effect.NotifySpawn();
        effect.PostSpawn();
        Assert.Equal(1, effect.NativeParticleImage);
        Assert.Equal(1, effect.NativeParticleStage);

        // A landing and a wall correction must not drag the particle to the
        // corrected contact point. Both subpixels belong to the reused slot.
        typeof(Sprite).GetProperty(nameof(Sprite.RequestedPhysicsOrigin))!
            .SetValue(player, new Vector(97.5, 106.75));
        typeof(Player).GetField("armMotionIntegrated", BindingFlags.Instance | BindingFlags.NonPublic)!
            .SetValue(player, true);
        TickX2ParticleInput(player, Keys.SHOT);
        VisitX2Particle(effect);
        Assert.Equal(new Vector(FixedSingle.FromSubpixels(97 * 256 + 29),
            FixedSingle.FromSubpixels(106 * 256 + 33)), effect.Origin);
        Assert.Equal(2, effect.NativeParticleImage);

        TickX2ParticleInput(player, Keys.NONE);
        Assert.Null(player.ChargingEffect);
        VisitX2Particle(effect);
        Assert.True(effect.MarkedToRemove);
        Assert.Equal(11, slots.Pool.FreeCount);
        Assert.Equal(0, effect.CameraEventSlotAddress);
        Assert.Equal(29, slots.Pool.VacantRecord(1)[4]);
        Assert.Equal(33, slots.Pool.VacantRecord(1)[7]);
    }

    [Fact]
    public void X2ChargeParticleAdvancesIndependentlyWhileTheHeartTankHoldsThePlayer()
    {
        var player = PrepareX2ChargeParticle();
        for (int i = 0; i < 21; i++) TickX2ParticleInput(player, Keys.SHOT);
        var effect = Assert.IsType<ChargingEffect>(player.ChargingEffect);
        engine.spawnedEntities.Remove(effect);
        effect.NotifySpawn();
        effect.PostSpawn();
        var held = player.NativeBusterChargeState;
        engine.HealthCapacity = 26;
        engine.StartHeartTankAcquiring();
        Assert.True(engine.Freezing);
        for (int i = 1; i <= 23; i++)
        {
            effect.AdvanceX2RestrictedPass();
            Assert.Equal((i + 1) % 22, effect.NativeParticleImage);
            Assert.Equal(held, player.NativeBusterChargeState);
            Assert.Equal(0x0B48, effect.CameraEventSlotAddress);
        }
    }

    [Fact]
    public void X2ChargeParticleMakesOnlyOneRequestWhenThePoolIsFull()
    {
        var player = PrepareX2ChargeParticle();
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x0B48, 32, 12).Pool;
        for (int i = 0; i < 12; i++) Assert.True(pool.TryAllocate(1000 + i, out _));
        for (int i = 0; i < 21; i++) TickX2ParticleInput(player, Keys.SHOT);
        Assert.Equal(4, player.NativeBusterChargeState.Phase);
        Assert.Null(player.ChargingEffect);
        pool.Release(1000, (0, 0));
        for (int i = 0; i < 60; i++) TickX2ParticleInput(player, Keys.SHOT);
        Assert.Equal(6, player.NativeBusterChargeState.Phase);
        Assert.Null(player.ChargingEffect);
        Assert.Equal(1, pool.FreeCount);
    }

    [Fact]
    public void X2ChargeParticleKeepsTheUnboundedPresentationOutsideOriginalSlots()
    {
        var player = PrepareX2ChargeParticle(originalSlots: false);
        for (int i = 0; i < 21; i++) TickX2ParticleInput(player, Keys.SHOT);
        Assert.Equal(0, Assert.IsType<ChargingEffect>(player.ChargingEffect).CameraEventSlotAddress);
        Assert.DoesNotContain(engine.Entities.OfType<SnesObjectPoolController>(), p => p.StartAddress == 0x0B48);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void X2ChargeParticleSurvivesRepeatedSelectionsWhileThePaletteResets(bool bounded)
    {
        var shots = new List<bool>();
        var player = ChargeSwitchPlayer(OriginalGame.X2, shots.Add);
        engine.UseOriginalObjectSlots = bounded;
        player.Health = 16;
        ObserveWeaponRequestsWithoutAllocatingEntities();
        for (int i = 0; i < 21; i++) TickX2ParticleInput(player, Keys.SHOT);
        var effect = Assert.IsType<ChargingEffect>(player.ChargingEffect);
        engine.spawnedEntities.Remove(effect);
        effect.NotifySpawn();
        effect.PostSpawn();
        for (int i = 0; i < 8; i++)
        {
            Assert.True(engine.TrySelectWeapon(i % 2 == 0 ? "charge-a" : "charge-b"));
            Assert.Equal(0, player.NativeBusterChargeState.PaletteLevel);
            TickX2ParticleInput(player, Keys.SHOT);
            VisitX2Particle(effect);
            Assert.Same(effect, player.ChargingEffect);
            Assert.True(effect.Visible && !effect.MarkedToRemove);
            Assert.Equal(i + 2, effect.NativeParticleImage);
            Assert.Equal(21 + i, player.NativeBusterChargeState.Counter);
        }
        Assert.Empty(shots);
        TickX2ParticleInput(player, Keys.NONE);
        Assert.Single(shots);
        Assert.Null(player.ChargingEffect);
    }

    [Fact]
    public void X2ChargeParticleDoesNotClaimTheBankForAnX3BusterOnAnX2Map()
    {
        var player = PrepareX2ChargeParticle();
        engine.PlayerBuster = BusterProfile.X3;
        var slot = new byte[0xC0];
        slot[0x37] = 0x40;
        slot[0x57] = 20;
        slot[0x58] = slot[0x5A] = slot[0x5B] = 4;
        player.RestoreMovieCharge(OriginalGame.X3, slot);
        Assert.Equal(0, Assert.IsType<ChargingEffect>(player.ChargingEffect).CameraEventSlotAddress);
        Assert.DoesNotContain(engine.Entities.OfType<SnesObjectPoolController>(), p => p.StartAddress == 0x0B48);
    }

    [Fact]
    public void X2ChargeParticleSpecialWeaponUsesTheSameAdmissionEdge()
    {
        var player = PrepareX2WeaponSlots();
        ObserveWeaponRequestsWithoutAllocatingEntities();
        engine.EquipArmor(XSharp.Engine.Games.ArmorParts.Arms, new(OriginalGame.X2));
        var slot = new byte[0xC0];
        slot[0x37] = 0x40;
        slot[0x57] = 19;
        slot[0x58] = 2;
        player.RestoreMovieCharge(OriginalGame.X2, slot);
        Assert.Null(player.ChargingEffect);
        TickX2ParticleInput(player, Keys.SHOT);
        Assert.Equal(4, player.NativeBusterChargeState.Phase);
        Assert.Equal(0x0B48, Assert.IsType<ChargingEffect>(player.ChargingEffect).CameraEventSlotAddress);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void X2ChargeParticleImportRequiresOneLiveActorAndContinuesItsExistingImage(bool unique)
    {
        var player = PrepareX2ChargeParticle();
        var ram = new byte[8192];
        var x = ram.AsSpan(0x09D8, 0xC0);
        x[0x37] = 0x40;
        x[0x57] = 79;
        x[0x58] = 4;
        x[0x5A] = 1;
        x[0x5B] = 4;
        x[0xA5] = 1;
        var record = ram.AsSpan(0x0B88, 32);
        record[0] = 0xFF;
        record[1] = 1;
        record[4] = 49;
        record[5] = 100;
        record[8] = 104;
        record[10] = 1;
        record[0x13] = 1;
        BinaryPrimitives.WriteUInt16LittleEndian(record[0x14..], 0xD3D5);
        record[0x16] = 0x6F;
        record[0x17] = 0x90;
        if (!unique) record.CopyTo(ram.AsSpan(0x0BA8, 32));

        player.RestoreMovieCharge(OriginalGame.X2, x);
        player.RestoreX2ChargeParticle(ram, SpawnX2Particle);
        if (!unique)
        {
            Assert.Null(player.ChargingEffect);
            TickX2ParticleInput(player, Keys.SHOT);
            Assert.Null(player.ChargingEffect);
            return;
        }
        var effect = Assert.IsType<ChargingEffect>(player.ChargingEffect);
        Assert.Equal(0x0B88, effect.CameraEventSlotAddress);
        Assert.Equal(new Vector(FixedSingle.FromSubpixels(100 * 256 + 49), 104), effect.Origin);
        Assert.Equal(16, effect.NativeParticleImage);
        Assert.Equal(1, effect.NativeParticleStage);
        TickX2ParticleInput(player, Keys.SHOT);
        VisitX2Particle(effect);
        Assert.Equal(17, effect.NativeParticleImage);
        Assert.Equal(2, effect.NativeParticleStage);
        Assert.Same(effect, player.ChargingEffect);
    }
}
