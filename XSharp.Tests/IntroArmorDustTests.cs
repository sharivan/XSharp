using XSharp.Enemies.X1;
using XSharp.Engine.Collision;
using XSharp.Engine.Entities;
using XSharp.Math.Fixed.Geometry;
using XSharp.Objects.X1;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Fact]
    public void VileRecoilAndDashSampleTheFloorBeforeMovingAndResetTheFourPuffBudget()
    {
        // Clip 6, frame 691. Replay the last hit's recoil from the stored
        // position, then take the normal grounded dash decision on 693.
        var armor = new IntroArmorCombat(new RoadAttackerArrival((7555.609375, 414.70703125))) { Phase = 8 };
        armor.Hit(1, true);
        var samples = new List<(int Clock, int X, int Y)>();
        for (int clock = 7; clock <= 32; ++clock)
        {
            if (clock == 8)
                armor.Phase = 4;
            armor.Advance(7318, 2, false, () => 2,
                p => p.Y >= 448 ? (byte)CollisionData.SOLID : (byte)0,
                (_, _) => { }, (clock & 3) != 0 ? null : position =>
                {
                    samples.Add((clock, position.X.Floor(), position.Y.Floor()));
                    return true;
                });
        }
        Assert.Equal(new[] { (8, 7556, 414), (12, 7545, 414), (16, 7529, 414),
            (20, 7513, 414), (24, 7497, 414) }, samples);
    }

    [Fact]
    public void VileCenteredDustPreservesSlotFractionsForTheNextHiddenFlash()
    {
        var actor = PrepareIntroArmorTarget();
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1928, 32, 31).Pool;
        var ram = new byte[8192];
        ram[0x1968 + 4] = 176;
        ram[0x1968 + 7] = 9;
        pool.RestoreVacantRecords(ram);
        Assert.True(pool.TryAllocate(5000, out _));
        Assert.True(pool.TryAllocate(5001, out _));
        actor.Combat.Phase = 8;
        actor.Combat.Hit(1, true);
        engine.Player.AlignX1LogicClock(0);
        actor.AdvanceCombat(new RoadAttackerCarrier(), engine.Player, _ => 0);
        var dust = Assert.Single(engine.Entities.OfType<RideArmorDust>());
        Assert.Equal(2, dust.NativeSlot);
        Assert.Equal(new Vector(202.6875, 176.03515625), dust.Origin);
        dust.Kill();
        engine.Player.Hurt(actor, 1);
        var flash = Assert.Single(engine.Entities.OfType<IntroArmorFlash>());
        Assert.Equal(2, flash.NativeSlot);
        Assert.Equal(dust.Origin, flash.Origin);
    }
}
