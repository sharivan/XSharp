using System.Reflection;
using XSharp.Engine;
using XSharp.Engine.Demos;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X3ChargeParticleSlotTests
{
    [Fact]
    public void ChargeUsesTheFirstVacantEffectAndKeepsThePreContactWordsAndSlotFractions()
    {
        using var stage = new PackagedStage(true, nativeCameraBounds: true);
        stage.LoadX3(5, 0);
        var engine = stage.Game;
        MovieSceneTrace.WaitForStand(engine, 1200);
        var x = engine.Player;
        var slots = SnesObjectPoolController.GetOrCreate(engine, 0x0B48, 32, 12).Pool;
        var ram = new byte[8192];
        ram[0x0B68 + 4] = 17;
        ram[0x0B68 + 7] = 11;
        slots.RestoreVacantRecords(ram);
        Assert.True(slots.TryAllocate(4096, out _));
        for (int i = 0; i < 20; i++) stage.Tick(Keys.SHOT);
        Assert.Null(x.ChargingEffect);
        stage.Tick(Keys.SHOT);
        var effect = Assert.IsType<ChargingEffect>(x.ChargingEffect);
        Assert.Equal(0x0B68, effect.CameraEventSlotAddress);
        Assert.True(slots.TryGetOwnedSlot(effect.Index, out var occupied));
        Assert.Equal(effect.CameraEventSlotAddress, occupied.Address);
        Assert.Equal(1, effect.NativeParticleImage);
        Assert.Equal(1, effect.NativeParticleStage);
        Assert.Null(effect.Parent);

        // Separate both axes from the committed player position. The
        // integration fractions must not propagate to the effect.
        int left = x.Origin.X.Floor() - 4, top = x.Origin.Y.Floor() + 3;
        typeof(Sprite).GetProperty(nameof(Sprite.RequestedPhysicsOrigin))!
            .SetValue(x, new Vector(left + 0.5, top + 0.75));
        typeof(Player).GetField("armMotionIntegrated", BindingFlags.Instance | BindingFlags.NonPublic)!
            .SetValue(x, true);
        effect.PreThink();
        effect.DoFrame();
        effect.PostThink();
        Assert.Equal(new Vector(FixedSingle.FromSubpixels(256 * left + 17),
            FixedSingle.FromSubpixels(256 * top + 11)), effect.Origin);
        Assert.Equal(2, effect.NativeParticleImage);
        Assert.True(effect.Visible);

        // The negative-status actor continues under $1F27. The player
        // charge clock stays held and the stale motion request is ignored.
        x.Health = 8;
        x.Heal(2);
        var held = x.NativeBusterChargeState;
        for (int i = 0; i < 8; i++)
        {
            stage.Tick(Keys.SHOT);
            Assert.Equal(held.Counter, x.NativeBusterChargeState.Counter);
            Assert.Equal(3 + i, effect.NativeParticleImage);
            Assert.Equal(occupied.ApplyFractions(x.Origin), effect.Origin);
            Assert.Same(effect, x.ChargingEffect);
        }
        for (int i = 0; i < 4 && x.ChargingEffect != null; i++) stage.Tick();
        Assert.Null(x.ChargingEffect);
        Assert.True(slots.IsVacant(1));
        Assert.Equal(17, slots.VacantRecord(1)[4]);
        Assert.Equal(11, slots.VacantRecord(1)[7]);
    }

    [Fact]
    public void AFullBankConsumesTheOnlyRequestUntilTheNextCharge()
    {
        using var stage = new PackagedStage(true, nativeCameraBounds: true);
        stage.LoadX3(5, 0);
        var engine = stage.Game;
        MovieSceneTrace.WaitForStand(engine, 1200);
        var x = engine.Player;
        var slots = SnesObjectPoolController.GetOrCreate(engine, 0x0B48, 32, 12).Pool;
        for (int i = 0; i < 12; i++) Assert.True(slots.TryAllocate(4096 + i, out _));
        for (int i = 0; i < 21; i++) stage.Tick(Keys.SHOT);
        Assert.Equal(4, x.NativeBusterChargeState.Phase);
        Assert.Null(x.ChargingEffect);
        slots.Release(4096, (0, 0));
        for (int i = 0; i < 61; i++) stage.Tick(Keys.SHOT);
        Assert.Equal(6, x.NativeBusterChargeState.Phase);
        Assert.Null(x.ChargingEffect);
        Assert.True(slots.IsVacant(0));

        stage.Tick();
        // The charged shot keeps the charge gate closed until its owner
        // receives the retirement callback. The new 20-tick counter starts
        // on the first admitted hold, independently of flight distance.
        Assert.Equal(0, x.NativeBusterChargeState.Phase);
        for (int i = 0; i < 90 && x.NativeBusterChargeState.Phase == 0; i++)
        {
            stage.Tick(Keys.SHOT);
            Assert.Null(x.ChargingEffect);
        }
        Assert.Equal(2, x.NativeBusterChargeState.Phase);
        Assert.Equal(0, x.NativeBusterChargeState.Counter);
        for (int i = 0; i < 19; i++) stage.Tick(Keys.SHOT);
        Assert.Null(x.ChargingEffect);
        stage.Tick(Keys.SHOT);
        Assert.Equal(4, x.NativeBusterChargeState.Phase);
        var effect = Assert.IsType<ChargingEffect>(x.ChargingEffect);
        Assert.Equal(0x0B48, effect.CameraEventSlotAddress);
    }
}
