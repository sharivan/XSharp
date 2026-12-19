using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Items;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private SnesObjectPoolController PrepareImportedAmmo(out byte[] ram)
    {
        PrepareEventSpawning();
        PrepareBusterSheet();
        var type = typeof(BigAmmoRecover);
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] = new(type) { Called = true };
        Floor();
        Target().Origin = (150, 175);
        engine.UseOriginalObjectSlots = engine.UpdatePlayerPhysicsBeforeActors = true;
        var slots = SnesObjectPoolController.GetOrCreate(engine, 0x1628, 48, 16);

        // Cars before Vile 489 and Vile 0 have the same active record.
        // Translate the current and previous pixel words by 28, 1 scenes.
        ram = new byte[8192];
        Convert.FromHexString(
            "0102040100371CEFB901010074FB8100" +
            "002400021CA807820000000090FC3700" +
            "A5D8371CB90113D80000060400103500").CopyTo(ram, 0x1628);
        ram[0x1628 + 6] = ram[0x1628 + 9] = ram[0x1628 + 0x23] = ram[0x1628 + 0x25] = 0;
        slots.Pool.RestoreVacantRecords(ram);
        return slots;
    }

    [Fact]
    public void ImportedAmmoResumesTheVileHandoffWithoutDrawingAnotherDrop()
    {
        var slots = PrepareImportedAmmo(out var ram);
        var seed = engine.RNG.Value;
        X1DropImport.Restore(engine, ram, SpawnImportedActor);
        var item = Assert.Single(engine.Entities.OfType<BigAmmoRecover>());
        Assert.True(slots.Pool.TryGetOwnedSlot(item.Index, out var slot));
        Assert.Equal(0x1628, slot.Address);
        Assert.True(item.UseX1RecoveryMotion);
        Assert.True(item.Blinking);
        X1DropImport.Restore(engine, ram, SpawnImportedActor);
        Assert.Same(item, Assert.Single(engine.Entities.OfType<Item>()));
        Assert.Equal(seed, engine.RNG.Value);

        for (int frame = 0; frame <= 19; frame++)
        {
            if (frame > 0)
                TickRecoveryActor(item);
            Assert.False(item.MarkedToRemove);
            Assert.Equal(15, slots.Pool.FreeCount);
            Assert.Equal(new Vector(55, FixedSingle.FromSubpixels(0xB9EF)), item.Origin);
            Assert.Equal(new Vector(0, FixedSingle.FromSubpixels(0x370)), item.Velocity);
            Assert.Equal(19 - frame, item.DurationFrames - (item.DurationFrameCounter - 2));
            Assert.Equal(frame % 2 != 0, item.InvisibleOnNextFrame);
            // The terminal $04 phase keeps the cursor of the last live image.
            Assert.Equal((2 + System.Math.Min(frame, 18)) % 8, item.CurrentAnimation.CurrentFrame);
        }
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!.SetValue(engine, engine.FrameCounter + 1);
        TickRecoveryActor(item);
        Assert.True(item.MarkedToRemove);
        Assert.Equal(16, slots.Pool.FreeCount);
    }

    [Fact]
    public void ImportedAmmoRestoresTheHiddenHalfOfTheCycleInANonFirstSlot()
    {
        var slots = PrepareImportedAmmo(out var ram);
        // Vile update 1 has one remaining tick of the first middle image.
        var source = ram.AsSpan(0x1628, 48);
        source.CopyTo(ram.AsSpan(0x1658));
        source.Clear();
        ram[0x1658 + 0x0E] = 1;
        ram[0x1658 + 0x13] = 1;
        ram[0x1658 + 0x26] = 18;
        ram[0x1658 + 0x27] = 0xD7;
        X1DropImport.Restore(engine, ram, SpawnImportedActor);
        var item = Assert.Single(engine.Entities.OfType<BigAmmoRecover>());
        Assert.True(slots.Pool.TryGetOwnedSlot(item.Index, out var slot));
        Assert.Equal(0x1658, slot.Address);
        Assert.True(item.InvisibleOnNextFrame);
        Assert.Equal(3, item.CurrentAnimation.CurrentFrame);
        TickRecoveryActor(item);
        Assert.False(item.InvisibleOnNextFrame);
        Assert.Equal(4, item.CurrentAnimation.CurrentFrame);
    }

    [Theory]
    [InlineData(0x01, 4)]    // retiring
    [InlineData(0x02, 2)]    // falling
    [InlineData(0x0A, 8)]    // terrain actor
    [InlineData(0x0B, 128)]  // permanent pickup
    [InlineData(0x14, 0)]    // unrelated animation
    [InlineData(0x26, 0)]    // exhausted timer
    [InlineData(0x28, 1)]    // stationary pickup
    public void UnsupportedItemRecordsDoNotConsumeDropSlots(int offset, byte value)
    {
        var slots = PrepareImportedAmmo(out var ram);
        ram[0x1628 + offset] = value;
        X1DropImport.Restore(engine, ram, SpawnImportedActor);
        Assert.Empty(engine.Entities.OfType<Item>());
        Assert.Equal(16, slots.Pool.FreeCount);
    }
}
