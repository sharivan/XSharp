using System.Reflection;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.HUD;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private X1CapsulePlayerScene PrepareCapsuleEmission()
    {
        PrepareEventSpawning();
        engine.UseOriginalObjectSlots = true;
        PrepareFacingSprite<X1ArmorCapsuleParticleEffect>(X1CapsulePresentation.BodyKey, "Original", 14);
        var type = typeof(X1CapsulePlayerScene);
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] =
            new PrecacheAction(type) { Called = true };
        return engine.Entities.Create<X1CapsulePlayerScene>().Target;
    }

    [Fact]
    public void CapsuleWindowLeavesGeometryForTheNextX1ParticleInsteadOfHudCoordinates()
    {
        PrepareEventSpawning();
        engine.UseOriginalObjectSlots = true;
        PrepareFacingSprite<X1CapsuleDialogueHUD>(X1CapsuleDialoguePresentation.Key, "Dialogue", 1);
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1928, 32, 31).Pool;
        var ram = new byte[8192];
        ram[0x1928 + 9] = 2;
        ram[0x1928 + 11] = 14;
        pool.RestoreVacantRecords(ram);
        Assert.True(X1CapsuleEffectSlots.TryOpenWindow(8, 11, out var hud));
        Assert.False(pool.IsVacant(0));
        hud.Target.Spawn();
        hud.Target.Kill();
        Assert.True(pool.TryAllocateAt(9000, 0, out var after));
        Assert.Equal(new Vector(0.5, FixedSingle.FromSubpixels(88)), after.ApplyFractions(Vector.NULL_VECTOR));
        Assert.Equal(0x0B50, pool.ReadRetainedWord(9000, 5));
        Assert.Equal(0x0230, pool.ReadRetainedWord(9000, 8));
        Assert.Equal(0x0E2A, pool.ReadRetainedWord(9000, 10));
    }

    [Fact]
    public void X1CapsuleBeamUsesTheAccumulatorAndThePreviouslyReleasedFractions()
    {
        var scene = PrepareCapsuleEmission();
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1928, 32, 31).Pool;
        var ram = new byte[8192];
        ram[0x1928 + 4] = 128;
        ram[0x1928 + 7] = 88;
        ram[0x1928 + 31] = 0xEE;
        pool.RestoreVacantRecords(ram);

        // Capsule input 975. Start just after the ordinary gameplay draw.
        // The four horizontal draws precede the four initialization calls.
        engine.RNG.UpdateSeed(0xA77E);
        var pulse = new X1ArmorCapsulePulseControl();
        var reserved = new List<X1ArmorCapsuleParticleEffect>();
        bool Allocate() => X1CapsuleEffectSlots.TryReserveParticle(scene, reserved);
        for (int i = 0; i < 7; i++)
            Assert.Empty(pulse.AdvanceParticles(false, Allocate, engine.RNG.NextValue));
        var emissions = pulse.AdvanceParticles(false, Allocate, engine.RNG.NextValue);
        Assert.Equal(4, reserved.Count);
        Assert.Equal(27, pool.FreeCount);
        Assert.Equal(0xFEFF, engine.RNG.Value);

        scene.ApplyAcquisitionUpdate(new(X1ArmorCapsuleAcquisitionControl.Boundary.None, emissions),
            reserved, default, (128, 224), Direction.RIGHT, 0);
        int[] dx = [4, 7, -15, 15], speed = [1851, 817, 1301, 2243];
        for (int i = 0; i < 4; i++)
        {
            var particle = reserved[i];
            FinishSpawn(particle);
            Assert.Equal(i, particle.NativeSlot);
            Assert.True(particle.UpdateAfterCamera && particle.Visible);
            Assert.Equal(new Vector(128 + dx[i] + (i == 0 ? 0.5 : 0),
                200 + FixedSingle.FromSubpixels(speed[i] + (i == 0 ? 88 : 0))), particle.Origin);
            Assert.Equal(new Vector(0, FixedSingle.FromSubpixels(speed[i])), particle.Velocity);
            Assert.Equal(Direction.LEFT, particle.Direction);
            Assert.Equal(12, particle.CurrentAnimation.CurrentFrame);
        }
        Assert.Equal(0xAE83, engine.RNG.Value);

        var first = reserved[0];
        for (int visit = 1; visit <= 7; visit++)
        {
            typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!.SetValue(engine, engine.FrameCounter + 1);
            first.PreThink();
            first.DoFrame();
            first.PostThink();
            Assert.Equal(visit == 7, first.MarkedToRemove);
        }
        Assert.Equal(0xAE83, engine.RNG.Value);
        Assert.True(pool.TryAllocateAt(9000, 0, out var replacement));
        Assert.Equal(new Vector(0.5, FixedSingle.FromSubpixels(53)), replacement.ApplyFractions(Vector.NULL_VECTOR));
        Assert.Equal(0x0137, pool.ReadRetainedWord(9000, 10));
        Assert.Equal(240, pool.ReadRetainedWord(9000, 12));
        Assert.Equal(0xB718, pool.ReadRetainedWord(9000, 20));
        Assert.Equal(0x8C26, pool.ReadRetainedWord(9000, 22));
        Assert.Equal(0, pool.ReadRetainedWord(9000, 26));
        Assert.Equal(unchecked((ushort)-2235), pool.ReadRetainedWord(9000, 28));
        Assert.Equal(0x0040, pool.ReadRetainedWord(9000, 30));
    }

    [Theory]
    [InlineData(3, 7, 0x2C)]
    [InlineData(8, 2, 0x28)]
    [InlineData(8, 3, 0x57)]
    public void X1CapsuleBeamSamplesTheObjectAttributesOnceOnItsFirstVisit(int stage, int selector, int expected)
    {
        var scene = PrepareCapsuleEmission();
        SelectX1SlotResources(stage, selector);
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1928, 32, 31).Pool;
        var ram = new byte[8192];
        ram[0x1928 + 0x11] = 0x57;
        pool.RestoreVacantRecords(ram);
        var reserved = new List<X1ArmorCapsuleParticleEffect>();
        Assert.True(X1CapsuleEffectSlots.TryReserveParticle(scene, reserved));
        var particle = Assert.Single(reserved);
        Assert.Equal(0x57, pool.ReadRetainedByte(particle.Index, 0x11));
        particle.Origin = (120, 100);
        particle.Spawn();
        FinishSpawn(particle);
        Assert.Equal(expected, pool.ReadRetainedByte(particle.Index, 0x11));

        SelectX1SlotResources(8, 2);
        particle.Kill();
        Assert.True(pool.TryAllocateAt(9000, 0, out _));
        Assert.Equal(expected, pool.ReadRetainedByte(9000, 0x11));
    }

    [Fact]
    public void X1BeamRestoresAnInitializedRecordWithItsFractionBeforeTheFirstMove()
    {
        var seeded = new X1ArmorCapsuleParticleControl(1, 600, 88);
        var restored = new X1ArmorCapsuleParticleControl(1, 600);
        restored.Restore(seeded.Snapshot);
        restored.Advance(() => 0xFDFB);
        Assert.Equal(607 * 256 + 147, restored.Snapshot.YRaw);
        Assert.Equal(640, restored.Snapshot.TargetY);
    }

    [Fact]
    public void X1CapsuleCrystalReusesBothParticleFractionsAndRetiresAfterItsLastMarker()
    {
        PrepareEventSpawning();
        engine.UseOriginalObjectSlots = true;
        PrepareFacingSprite<X1CapsuleCrystalEffect>(X1CapsulePresentation.CrystalKey, "Original", 4);
        var player = Target();
        player.Origin = (128.125, 191.25);
        player.Direction = Direction.RIGHT;
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1928, 32, 31).Pool;
        var ram = new byte[8192];
        ram[0x1928 + 4] = 128;
        ram[0x1928 + 7] = 81;
        ram[0x1928 + 28] = 0x45;
        pool.RestoreVacantRecords(ram);
        Assert.True(X1CapsuleEffectSlots.TrySpawnCrystal(player, out var glint));
        var actor = glint.Target;
        FinishSpawn(actor);
        Assert.False(actor.Visible);
        Assert.Equal(0, actor.NativeSlot);
        for (int age = 1; age <= 9; ++age)
        {
            typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!.SetValue(engine, engine.FrameCounter + 1);
            actor.PreThink();
            actor.DoFrame();
            actor.PostThink();
            Assert.Equal(age == 9, actor.MarkedToRemove);
            Assert.Equal(new Vector(128.5, 191 + FixedSingle.FromSubpixels(81)), actor.Origin);
            if (age < 9)
            {
                Assert.True(actor.Visible);
                Assert.Equal(System.Math.Min(3, age / 2), actor.CurrentAnimation.CurrentFrame);
            }
        }
        Assert.True(pool.TryAllocateAt(9000, 0, out var next));
        Assert.Equal(new Vector(0.5, FixedSingle.FromSubpixels(81)), next.ApplyFractions(Vector.NULL_VECTOR));
        Assert.Equal(0x2D10, pool.ReadRetainedWord(9000, 10));
        Assert.Equal(0xE744, pool.ReadRetainedWord(9000, 20));
        Assert.Equal(0x83A3, pool.ReadRetainedWord(9000, 22));
        Assert.Equal(0x45, pool.ReadRetainedWord(9000, 28));
    }

    [Fact]
    public void FullX1PoolStopsTheBurstBeforeItsFirstHorizontalDraw()
    {
        var scene = PrepareCapsuleEmission();
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1928, 32, 31).Pool;
        for (int i = 0; i < 31; ++i)
            Assert.True(pool.TryAllocate(9000 + i, out _));
        var pulse = new X1ArmorCapsulePulseControl();
        var reserved = new List<X1ArmorCapsuleParticleEffect>();
        for (int i = 0; i < 8; ++i)
            Assert.Empty(pulse.AdvanceParticles(false, () => X1CapsuleEffectSlots.TryReserveParticle(scene, reserved),
                () => throw new InvalidOperationException("Full effect pool consumed RNG.")));
        Assert.Empty(reserved);
        Assert.Empty(engine.Entities.OfType<X1ArmorCapsuleParticleEffect>());
        Assert.False(X1CapsuleEffectSlots.TryOpenWindow(8, 11, out _));
        Assert.Empty(engine.Entities.OfType<X1CapsuleDialogueHUD>());
    }
}
