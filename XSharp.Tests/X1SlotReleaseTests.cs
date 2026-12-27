using System.Buffers.Binary;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Enemies.TurnCannon;
using XSharp.Engine.Entities.Items;
using XSharp.Engine.Entities.Triggers;
using XSharp.Engine.Entities.Weapons;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    // Seed only the former occupant. The final bytes must come from this
    // actor and be available to the very next allocation in the same slot.
    private byte[] RecycleX1Record(Entity actor, int start, int stride, int count,
        int age, Vector previous, Vector position, bool initialized = true)
    {
        PrepareEventSpawning();
        engine.UseOriginalObjectSlots = true;
        var bank = SnesObjectPoolController.GetOrCreate(engine, start, stride, count);
        actor.Origin = position;
        actor.Index = 71;
        actor.LastOrigin = previous;
        actor.Alive = initialized;
        actor.RestoreImportedAge(age);
        Assert.True(bank.TryReserveUntilDeath(actor, out var first));
        Assert.Equal(start, first.Address);
        var pool = bank.Pool;
        pool.WriteRetainedWord(actor.Index, 10, 0x7A7B);
        pool.WriteRetainedWord(actor.Index, 12, 0xFAE3);
        pool.WriteRetainedWord(actor.Index, 14, 0x8081);
        if (stride >= 48) pool.WriteRetainedWord(actor.Index, 0x29, 0xFC04);
        if (stride == 64)
        {
            pool.WriteRetainedWord(actor.Index, 0x1E, 0x1F08);
            pool.WriteRetainedByte(actor.Index, 0x36, 0x04);
            pool.WriteRetainedByte(actor.Index, 0x28, 0x7F);
        }
        pool.WriteRetainedByte(actor.Index, 4, 0x65);
        pool.WriteRetainedByte(actor.Index, 7, 0x19);
        if (stride >= 32)
            pool.WriteRetainedByte(actor.Index, 18, 0x5D);

        bank.ReleaseSlot(actor, position);
        byte[] result = pool.VacantRecord(0).ToArray();
        Assert.Equal(stride, result.Length);
        Assert.Equal(0u, BinaryPrimitives.ReadUInt32LittleEndian(result));
        Assert.Equal(0, ReadX1Residue(result, 14));
        Assert.True(pool.TryAllocate(72, out var reused));
        Assert.Equal(first.Address, reused.Address);
        Assert.Equal(ReadX1Residue(result, 10), pool.ReadRetainedWord(72, 10));
        Assert.Equal(result[4], reused.FractionX);
        Assert.Equal(result[7], reused.FractionY);
        return result;
    }

    private static int ReadX1Residue(byte[] record, int offset) =>
        BinaryPrimitives.ReadUInt16LittleEndian(record.AsSpan(offset));

    [Theory]
    [InlineData(SplitterTriggerOrientation.VERTICAL, DynamicProperty.OBJECT_TILE, 0x15)]
    [InlineData(SplitterTriggerOrientation.HORIZONTAL, DynamicProperty.PALETTE, 0x1A)]
    public void X1SlotReleaseSplitterKeepsUnusedBytesAndPlacementPointer(
        SplitterTriggerOrientation orientation, DynamicProperty property, int id)
    {
        var trigger = new ChangeDynamicPropertyTrigger
        {
            Orientation = orientation, Property = property, Forward = 6, Backward = 5
        };
        var r = RecycleX1Record(trigger, 0x1D08, 16, 16, 11, (10, 12), (412, 384));
        Assert.Equal(0x65, r[4]);
        Assert.Equal(0x19, r[7]);
        Assert.Equal(412, ReadX1Residue(r, 5));
        Assert.Equal(384, ReadX1Residue(r, 8));
        Assert.Equal(id, r[10]);
        Assert.Equal(0x56, r[11]);
        Assert.Equal(0xFAE3, ReadX1Residue(r, 12));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void X1SlotReleaseBusterRetainsItsOwnPoseAndThePreDispatchWords(bool semi)
    {
        // A normal pellet leaves on the last displacement. Semi-charged
        // flight schedules a later dispatch with no further displacement.
        BusterWeapon shot = semi
            ? new BusterSemiCharged { InitialX1GunPose = 6 }
            : new BusterLemon { InitialX1GunPose = 32 };
        shot.Direction = Direction.RIGHT;
        var r = RecycleX1Record(shot, 0x1228, 64, 8, semi ? 40 : 31, (105, 90), (111.25, 90));
        Assert.Equal(semi ? 1 : 0, ReadX1Residue(r, 10));
        Assert.Equal(semi ? 6 : 32, r[0x3C]);
        Assert.Equal(semi ? 0x66 : 0x64, r[0x11]);
        Assert.Equal(semi ? 0x0E : 8, r[0x16]);
        Assert.Equal(semi ? 0xBE31 : 0xBE1D, ReadX1Residue(r, 0x20));
        Assert.Equal(semi ? 111 : 105, ReadX1Residue(r, 0x22));
        Assert.Equal(90, ReadX1Residue(r, 0x24));
        Assert.Equal(0x40, r[4]);
    }

    [Theory]
    [InlineData(14, 176, 2, 0x0000, 4)]  // Pursuit keeps the previous occupant's +36.
    [InlineData(70, 115, 4, 0x1717, 4)]  // Sector 20 has two negative components.
    [InlineData(130, 100, 4, 0x1617, 2)] // Sector 12 has positive X and negative upward speed.
    public void X1SlotReleaseJammingerUsesBodyClockAndSignedRates(
        int targetX, int targetY, int phase, int rates, int quadrant)
    {
        var actor = new Jamminger();
        var control = actor.OriginalControl;
        control.Initialize((110, 80));
        control.Advance((targetX, targetY));
        var before = control.Origin;
        control.Advance((targetX, targetY));
        Assert.Equal(phase, control.Phase);
        var r = RecycleX1Record(actor, 0xE68, 64, 15, 3, before, control.Origin);
        Assert.Equal(0x36, ReadX1Residue(r, 10));
        Assert.Equal(4, r[0x12]);
        Assert.Equal(control.Animation.Remaining, r[0x13]);
        Assert.Equal((int)control.Animation.ScriptAddress, ReadX1Residue(r, 0x14));
        Assert.Equal(0x59, r[0x16]);
        Assert.Equal(control.Animation.Frame | 128, r[0x17]);
        Assert.Equal(unchecked((ushort)control.Horizontal), ReadX1Residue(r, 0x1A));
        Assert.Equal(unchecked((ushort)control.Upward), ReadX1Residue(r, 0x1C));
        // $83:DE30 and DE43 write magnitudes only after both distances
        // fall below 64. For +/-361 the signed shifts give 22 and -23.
        Assert.Equal(rates, ReadX1Residue(r, 0x1E));
        Assert.Equal(quadrant, r[0x36]);
        Assert.Equal(3, r[0x28]);
        Assert.Equal(0xD0C2, ReadX1Residue(r, 0x20));
        Assert.Equal(before.X.Floor(), ReadX1Residue(r, 0x22));
        Assert.Equal(control.Counter, r[0x34]);
        Assert.Equal(110, ReadX1Residue(r, 0x37));
    }

    [Theory]
    [InlineData(-1, 2, 95)]
    [InlineData(1, 18, 79)]
    [InlineData(1, 97, 0)]
    public void X1SlotReleaseTurnCannonDiagonalDistinguishesCullingFromTimeout(
        int horizontal, int age, int left)
    {
        var speed = FixedSingle.FromSubpixels(0x170);
        var shot = new TurnCannonShot { Velocity = (horizontal < 0 ? -speed : speed, -speed) };
        var r = RecycleX1Record(shot, 0x1428, 64, 8, age, (102, 102), (101, 101));
        Assert.Equal(0x27, r[10]);
        Assert.Equal(0x7A, r[11]); // $27 selects its script by literal, not by +0B.
        Assert.Equal(0x0202, ReadX1Residue(r, 0x26));
        Assert.Equal(1, r[0x28]);
        Assert.Equal(0xCA57, ReadX1Residue(r, 0x20));
        Assert.Equal(left == 0 ? 101 : 102, ReadX1Residue(r, 0x22));
        Assert.Equal(left, r[0x38]);
    }

    [Fact]
    public void X1SlotReleaseHorizontalTurnCannonKeepsThePriorVerticalWord()
    {
        StartX1CannonVolley(8, 31, false);
        engine.CompleteGameplaySpawns();
        var shot = Assert.Single(engine.Entities.OfType<TurnCannonShot>(), s => s.CameraEventSlotAddress == 0x1428);
        var bank = SnesObjectPoolController.GetOrCreate(engine, 0x1428, 64, 8);
        bank.Pool.WriteRetainedWord(shot.Index, 0x1C, 0xFE90);
        bank.Pool.WriteRetainedByte(shot.Index, 0x38, 0xAA);
        DispatchCannonShot(shot);
        shot.Kill();
        var r = bank.Pool.VacantRecord(0).ToArray();
        Assert.Equal(0x0513, ReadX1Residue(r, 10));
        Assert.Equal(0xFE90, ReadX1Residue(r, 0x1C));
        Assert.Equal(0xCA57, ReadX1Residue(r, 0x20));
        Assert.Equal(0x0202, ReadX1Residue(r, 0x26));
        Assert.Equal(1, r[0x28]);
        Assert.Equal(0xAA, r[0x38]);
        Assert.Equal(96, r[0x39]);
    }

    [Theory]
    [InlineData(true, false, 0x0001, 0xD8A5)]
    [InlineData(true, true, 0x0101, 0xD89B)]
    [InlineData(false, false, 0x0002, 0xD8A5)]
    [InlineData(false, true, 0x0202, 0xD89B)]
    public void X1SlotReleaseRecoveryRetainsItsDescriptorAndLaunchRates(
        bool ammo, bool small, int identity, int descriptor)
    {
        Item item = (ammo, small) switch
        {
            (true, true) => new SmallAmmoRecover(), (true, false) => new BigAmmoRecover(),
            (false, true) => new SmallHealthRecover(), _ => new BigHealthRecover()
        };
        item.UseX1RecoveryMotion = true;
        item.Velocity = (0, 1.5);
        var r = RecycleX1Record(item, 0x1628, 48, 16, 20, (110, 80), (110, 81.5));
        Assert.Equal(identity, ReadX1Residue(r, 10));
        Assert.Equal(ammo ? 7 : 0x12, r[0x16]);
        Assert.Equal(0xFE80, ReadX1Residue(r, 0x1C));
        Assert.Equal(0x37, ReadX1Residue(r, 0x1E));
        Assert.Equal(descriptor, ReadX1Residue(r, 0x20));
        Assert.Equal(81, ReadX1Residue(r, 0x24));
        Assert.Equal(0xFC04, ReadX1Residue(r, 0x29)); // No terrain query since the previous signed probe.
    }

    [Fact]
    public void X1SlotReleaseHeartTankKeepsUnknownPlacementData()
    {
        var r = RecycleX1Record(new HeartTank(), 0x1628, 48, 16, 18, (102, 105), (102, 105));
        Assert.Equal(0x0B, r[10]);
        Assert.Equal(0x7A, r[11]); // No placement parameter was supplied.
        Assert.Equal(0xFAE3, ReadX1Residue(r, 12));
        Assert.Equal(0x38, r[0x16]);
        Assert.Equal(0xDAA3, ReadX1Residue(r, 0x20));
    }

    [Theory]
    [InlineData(0, 1, 0xA85D, 0x85)]
    [InlineData(21, 2, 0xA878, 0x8D)]
    public void X1SlotReleaseExplosionUsesDistinctFirstAndTerminalCursors(int age, int ticks, int cursor, int image)
    {
        var r = RecycleX1Record(new X1SmallExplosionEffect(), 0x1928, 32, 31, age, (0, 0), (135, 94));
        Assert.Equal(0x0502, ReadX1Residue(r, 10));
        Assert.Equal(ticks, r[0x13]);
        Assert.Equal(cursor, ReadX1Residue(r, 0x14));
        Assert.Equal(8, r[0x16]);
        Assert.Equal(image, r[0x17]);
    }

    [Fact]
    public void X1SlotReleaseImpactRetiresAtOneTickOnImageTwo()
    {
        var r = RecycleX1Record(new X1LemonImpact(), 0x1928, 32, 31, 6, (0, 0), (111, 72));
        Assert.Equal(0x0109, ReadX1Residue(r, 10));
        Assert.Equal(0xFF, r[0x12]);
        Assert.Equal(1, r[0x13]);
        Assert.Equal(0xAE5D, ReadX1Residue(r, 0x14));
        Assert.Equal(0x17, r[0x16]);
        Assert.Equal(0x82, r[0x17]);
    }

    [Fact]
    public void X1SlotReleasePendingJammingerLeavesThePreviousBodyClockAlone()
    {
        var r = RecycleX1Record(new Jamminger(), 0xE68, 64, 15, 0, (0, 0), (95, 108), false);
        Assert.Equal(0x36, r[10]);
        Assert.Equal(0x5D, r[0x12]);
        Assert.Equal(0x1F08, ReadX1Residue(r, 0x1E));
        Assert.Equal(0x7F, r[0x28]);
        Assert.Equal(0, ReadX1Residue(r, 0x20));
    }

    [Theory]
    [InlineData(false, 0x22, 0x5D, 0xCB75, 0x60)]
    [InlineData(true, 0x24, 2, 0xAECD, 0x17)]
    public void X1SlotReleaseMovementFlashKeepsLaunchFacingAndOnlyWritesItsOwnQueue(
        bool kick, int attributes, int queue, int cursor, int assembly)
    {
        PrepareEventSpawning();
        engine.UseOriginalObjectSlots = true;
        var bank = SnesObjectPoolController.GetOrCreate(engine, 0x1928, 32, 31);
        var flash = new X1MovementFlash { Direction = Direction.LEFT };
        typeof(X1MovementFlash).GetProperty(nameof(X1MovementFlash.WallKick))!.SetValue(flash, kick);
        var ram = new byte[8192];
        ram[0x1928 + 0x11] = 0x6E;
        ram[0x1928 + 0x12] = 0x5D;
        bank.Pool.RestoreVacantRecords(ram);
        flash.Index = 0;
        bank.ReserveAtUntilDeath(flash, 0);
        flash.Direction = Direction.RIGHT; // Latched on allocation, before Spawn resets the host direction.
        flash.Alive = true;
        bank.ReleaseSlot(flash, (93, 92));
        var r = bank.Pool.VacantRecord(0);
        Assert.Equal(kick ? 0x0E10 : 0x010B, BinaryPrimitives.ReadUInt16LittleEndian(r[10..]));
        Assert.Equal(attributes, r[0x11]);
        Assert.Equal(queue, r[0x12]);
        Assert.Equal(cursor, BinaryPrimitives.ReadUInt16LittleEndian(r[0x14..]));
        Assert.Equal(assembly, r[0x16]);
    }

    [Fact]
    public void X1SlotReleaseDashDustTestsMarkerBeforeAnotherAnimationStep()
    {
        var dust = new X1DashDust();
        typeof(X1ExpandingSmoke).GetField("age", System.Reflection.BindingFlags.Instance |
            System.Reflection.BindingFlags.NonPublic)!.SetValue(dust, 24);
        Assert.Equal(1, dust.Remaining);
        var r = RecycleX1Record(dust, 0x1928, 32, 31, 24, (0, 0), (106, 105));
        Assert.Equal(0x31, ReadX1Residue(r, 10));
        Assert.Equal(2, r[0x13]);
        Assert.Equal(0xAE52, ReadX1Residue(r, 0x14));
        Assert.Equal(0x9F, r[0x17]);
        Assert.Equal(0x10, ReadX1Residue(r, 0x1E));
    }

    [Fact]
    public void X1SlotReleaseDoesNotInterpretAStorageAddressAsAGame()
    {
        PrepareX2CameraPool(true);
        var bank = SnesObjectPoolController.GetOrCreate(engine, 0x1228, 64, 8);
        var shot = new BusterLemon { Index = 70, InitialX1GunPose = 12, Alive = true };
        Assert.True(bank.TryReserveUntilDeath(shot, out _));
        bank.Pool.WriteRetainedWord(shot.Index, 10, 0x5958);
        bank.ReleaseSlot(shot, (88, 74));
        Assert.Equal(0x5958, BinaryPrimitives.ReadUInt16LittleEndian(bank.Pool.VacantRecord(0)[10..]));
    }
}
