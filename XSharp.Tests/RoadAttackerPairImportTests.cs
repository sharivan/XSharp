using XSharp.Enemies.X1;
using XSharp.Engine.Collision;
using XSharp.Engine.Entities;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private SnesObjectPoolController PrepareStoppedRoadAttacker(out byte[] ram)
    {
        PrepareEventSpawning();
        Prepare(typeof(RoadAttacker));
        PrepareEnemyExplosion();
        Floor();
        Target().Origin = (300, 160);
        engine.UseOriginalObjectSlots = true;
        var slots = SnesObjectPoolController.GetOrCreate(engine, 0x0E68, 64, 15);
        // TAScar update 1170 and cars before Vile update 0 have identical low WRAM.
        ram = new byte[8192];
        Convert.FromHexString(
            "0106020040431BF0B301110097FB0080" +
            "0069060819B21F8E0000000000003000" +
            "DFC8431BB301020303000C0400003500" +
            "000000280F1C3240E9C8000002080000").CopyTo(ram, 0x0EE8);
        Convert.FromHexString(
            "0106020000431B00B301120093FA0080" +
            "00690401C6B11F830000000000000000" +
            "33C9431BB30103800300000000000000" +
            "000000E80E0000000003000000000000").CopyTo(ram, 0x0F28);
        // Translate both actors and their previous positions by whole scenes
        // to put the road surface at Y=192 in the small integration world.
        foreach (int address in new[] { 0x0EE8, 0x0F28 })
            ram[address + 6] = ram[address + 9] = ram[address + 0x23] = ram[address + 0x25] = 0;
        slots.Pool.RestoreVacantRecords(ram);
        return slots;
    }

    [Fact]
    public void RoadAttackerPairImportKeepsSlotsDeckAndCountdownAcrossTheMovieBoundary()
    {
        var slots = PrepareStoppedRoadAttacker(out var ram);
        Assert.True(RoadAttacker.TryImportPair(engine, slots, ram, SpawnImportedActor));
        var chassis = Assert.Single(engine.Entities.OfType<RoadAttacker>());
        var shell = Assert.Single(engine.Entities.OfType<RoadAttackerBody>());
        Assert.Same(chassis, shell.Owner.Target);
        Assert.Null(chassis.Carrier);
        Assert.True(slots.Pool.TryGetOwnedSlot(chassis.Index, out var carSlot));
        Assert.True(slots.Pool.TryGetOwnedSlot(shell.Index, out var bodySlot));
        Assert.Equal(0x0EE8, carSlot.Address);
        Assert.Equal(0x0F28, bodySlot.Address);
        Assert.Equal(bodySlot, shell.Slot);
        Assert.Equal(13, slots.Pool.FreeCount);
        Assert.False(RoadAttacker.TryImportPair(engine, slots, ram, SpawnImportedActor));
        Assert.Equal(new Vector(67.25, 179.9375), chassis.Origin);
        Assert.Equal(new Vector(67, 179), shell.Origin);
        Assert.True(chassis.PreserveRiderSubpixels);
        Assert.Equal(CollisionData.SOLID, chassis.CollisionData);
        Assert.Equal(0, chassis.ContactDamage.Floor());
        Assert.Equal(14, chassis.CurrentAnimation.CurrentFrame);
        Assert.Equal(3, shell.CurrentAnimation.CurrentFrame);
        for (int frame = 1; frame <= 29; frame++)
        {
            foreach (var actor in new Sprite[] { chassis, shell })
            {
                actor.PreThink();
                actor.DoFrame();
                actor.PostThink();
            }
            Assert.Equal(frame < 28 ? 3 : 0, chassis.Health.Floor());
            Assert.Equal(frame < 29 ? 14 : 31, chassis.CurrentAnimation.CurrentFrame);
            Assert.Equal(frame < 29 ? 2 + ((frame - 1) / 2 % 2) : 31, shell.CurrentAnimation.CurrentFrame);
            Assert.Equal(new Vector(67.25, 179.9375), chassis.Origin);
            Assert.Equal(new Vector(67, 179), shell.Origin);
        }
        chassis.Kill();
        Assert.True(shell.MarkedToRemove);
        Assert.Equal(15, slots.Pool.FreeCount);
        // $81:DA14 installs the final wheel script even on a timeout.
        // No hit occurred, so the incoming +$3C must remain untouched.
        Assert.True(slots.Pool.TryAllocateAt(5000, 2, out var next));
        Assert.Equal(0x0EE8, next.Address);
        Assert.Equal(4, slots.Pool.ReadRetainedByte(5000, 0x13));
        Assert.Equal(0xB26B, slots.Pool.ReadRetainedWord(5000, 0x14));
        Assert.Equal(0x9F1F, slots.Pool.ReadRetainedWord(5000, 0x16));
        Assert.Equal(2, slots.Pool.ReadRetainedByte(5000, 0x3C));
    }

    [Fact]
    public void RoadAttackerHitLeavesItsReturnPhaseForTheNextOwnerOfThatSlot()
    {
        var slots = PrepareStoppedRoadAttacker(out var ram);
        Assert.True(RoadAttacker.TryImportPair(engine, slots, ram, SpawnImportedActor));
        var car = Assert.Single(engine.Entities.OfType<RoadAttacker>());
        Assert.True(slots.Pool.TryGetOwnedSlot(car.Index, out var before));
        Assert.Equal(2, slots.Pool.ReadRetainedByte(car.Index, 0x3C));
        engine.Player.Hurt(car, 1);
        Assert.Equal(2, car.Health.Floor());
        car.Kill();
        Assert.True(slots.Pool.TryAllocateAt(5000, 2, out var next));
        Assert.Equal(before.Address, next.Address);
        Assert.Equal(6, slots.Pool.ReadRetainedByte(5000, 0x3C));
        Assert.Equal(4, slots.Pool.ReadRetainedByte(5000, 0x3B));
        Assert.Equal(8, slots.Pool.ReadRetainedByte(5000, 0x13));
        Assert.Equal(0x8E1F, slots.Pool.ReadRetainedWord(5000, 0x16));
    }

    [Theory]
    [InlineData(2)]
    [InlineData(4)]
    [InlineData(6)]
    public void RoadAttackerLethalHitDuringShakeRestoresTheOriginalChassisPhase(int phase)
    {
        var motion = new RoadAttackerMotion((80, 80)) { Phase = phase, Step = 2 };
        motion.Hit(2);
        motion.Advance(100, false, _ => 0, () => 0);
        Assert.Equal(10, motion.Phase);
        motion.Hit(1);
        Assert.Equal(10, motion.Phase);
        motion.Hit(0);
        Assert.Equal(phase, motion.Phase);
        Assert.Equal(2, motion.Step);
        Assert.Equal(0, motion.HP);
    }

    [Theory]
    [InlineData(0x0EE8, 0x01, 2)]
    [InlineData(0x0EE8, 0x33, 0x29)]
    [InlineData(0x0F28, 0x00, 0)]
    [InlineData(0x0F28, 0x0A, 0x11)]
    [InlineData(0x0F28, 0x33, 0x68)]
    [InlineData(0x0F28, 0x13, 0)]
    public void RoadAttackerPairImportDeclinesUnsupportedLinksBeforeReservingEitherSlot(int slot, int offset, byte value)
    {
        var slots = PrepareStoppedRoadAttacker(out var ram);
        ram[slot + offset] = value;
        Assert.False(RoadAttacker.TryImportPair(engine, slots, ram, SpawnImportedActor));
        Assert.Equal(15, slots.Pool.FreeCount);
        Assert.Empty(engine.Entities.OfType<RoadAttacker>());
        Assert.Empty(engine.Entities.OfType<RoadAttackerBody>());
    }
}
