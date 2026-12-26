using System.Reflection;
using XSharp.Engine;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Entities.Weapons;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    // 0a765fea:tools/parity/test_x3_bank01_03_hud.py, kangaroo_schedule.
    // Supplied support, held input and one contact after the vehicle/weapon pass.
    // The floor and source are translated by (-4096, -1280) into the CPU test room.
    [Theory]
    [InlineData(0, true)]
    [InlineData(69, true)]
    [InlineData(70, false)]
    [InlineData(71, false)]
    [InlineData(72, false)]
    [InlineData(73, false)]
    [InlineData(74, false)]
    [InlineData(75, true)]
    public void KangarooReleaseConsumesTheLaunchMarkerEvenDuringContactRecoil(int hitAfter, bool fires)
    {
        const BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic;
        var armor = PrepareDrillDispatch(true);
        var pilot = armor.Rider;
        var scripts = engine.RideArmorScripts;
        var pool = engine.X3WeaponPool().Pool;
        var type = typeof(ChimeraRideArmor);
        type.GetMethod("Enter", flags)!.Invoke(armor, [ChimeraState.Idle]);
        var contact = engine.Entities.Create<ChimeraRideArmor>().Target;
        contact.Alive = true;
        contact.Origin = (123, 160);
        var think = type.GetMethod("OnThink", flags)!;
        var physics = type.GetMethod("DoPhysics", flags)!;
        var clock = typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!;
        int recovery = hitAfter == 0 ? 115 : 120;
        for (int visit = 1; visit <= 138; visit++)
        {
            clock.SetValue(engine, (long)visit);
            armor.ReadRiderInput(pilot, visit <= 66 ? Keys.SHOT : Keys.NONE, Keys.NONE);
            think.Invoke(armor, null);
            physics.Invoke(armor, null);
            Assert.False(armor.MarkedToRemove);
            Assert.Equal(visit < 61 ? ChimeraState.Idle : visit < 67 ? ChimeraState.Drilling :
                visit < recovery ? ChimeraState.DrillRelease :
                visit < recovery + 17 ? ChimeraState.DrillRecovery : ChimeraState.Idle, armor.Phase);
            Assert.Equal(visit is >= 62 and < 74, armor.PunchActive);
            if (visit is >= 67 and < 75)
                Assert.Equal(visit < 70 ? 22 : visit < 74 ? 30 : 31, armor.CurrentAnimation.CurrentFrame);
            if (visit >= recovery && visit < recovery + 17)
                Assert.Equal(RideArmorArt.Image(scripts, RidePose.DrillRecovery, visit - recovery + 1),
                    armor.CurrentAnimation.CurrentFrame);

            // $00:DB9F precedes the late enemy contact. Dispatch the actual
            // head through retirement, including the shaft's earlier release.
            var heads = engine.Entities.OfType<X3KangarooDrill>().ToArray();
            foreach (var head in heads)
            {
                if (head.Spawning)
                {
                    head.NotifySpawn();
                    head.PostSpawn();
                    var shaft = Assert.Single(engine.Entities.OfType<X3KangarooDrillShaft>());
                    shaft.NotifySpawn();
                    shaft.PostSpawn();
                }
                else if (head.Alive && !head.MarkedToRemove)
                {
                    head.PreThink();
                    head.DoFrame();
                    head.PostThink();
                }
            }
            bool hasHead = fires && visit is >= 75 and < 118;
            bool hasShaft = fires && visit is >= 75 and < 117;
            int expectedFree = 9 - (armor.PunchActive ? 1 : 0) - (hasHead ? 1 : 0) - (hasShaft ? 1 : 0);
            Assert.Equal(expectedFree, pool.FreeCount);
            if (hasHead)
            {
                var head = Assert.Single(heads);
                Assert.Equal(0xBB0A, pool.ReadRetainedWord(head.Index, 0x20));
                int age = visit - 74;
                int length = age <= 7 ? age : age <= 36 ? 7 : 43 - age;
                int facing = hitAfter > 0 && visit > hitAfter ? -1 : 1;
                Assert.Equal(armor.PixelOrigin + (facing * (44 + length * 8), 5), head.Origin);
                if (hasShaft)
                {
                    var shaft = Assert.Single(engine.Entities.OfType<X3KangarooDrillShaft>());
                    Assert.Equal(armor.PixelOrigin + (108 * facing, 6), shaft.Origin);
                }
            }
            int elapsed = visit - hitAfter;
            if (hitAfter != 0 && elapsed is >= 1 and <= 5)
            {
                // $03:A5BC restores the pre-kick speed after the zero X step.
                Assert.Equal(FixedSingle.FromSubpixels(elapsed == 5 ? 0x600 : (5 - elapsed) * 64), armor.Velocity.X);
                Assert.Equal((FixedSingle)159, armor.Origin.Y);
            }
            if (visit != hitAfter) continue;
            contact.Hurt(armor, 1);
            Assert.Equal(Direction.LEFT, armor.Direction);
            Assert.Equal(31, armor.Health.Floor());
            Assert.Equal(0x79, armor.DamageCooldown);
        }
        Assert.Equal(new Vector(hitAfter == 0 ? 128 : 129.5, 159), armor.Origin);
    }

    // $03:A56C and $03:A5BC, 0a765fea:tools/parity/test_x3_banks03_04.py.
    // Exercise both signs in a drill action without support. The contact
    // writes the kick and direction, including equality on the right path.
    [Theory]
    [InlineData(123, 1, false)]
    [InlineData(128, -1, false)]
    [InlineData(133, -1, false)]
    [InlineData(123, 1, true)]
    [InlineData(133, -1, true)]
    public void KangarooDrillRecoilRestoresOnlyStoredXAfterTheFinalStep(int attackerX, int sign, bool fatal)
    {
        const BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic;
        var armor = PrepareDrillDispatch(false);
        var type = typeof(ChimeraRideArmor);
        type.GetMethod("Enter", flags)!.Invoke(armor, [ChimeraState.DrillDash]);
        type.GetField("drillCharge", flags)!.SetValue(armor, 61);
        armor.Origin = (128, 128);
        armor.Direction = sign > 0 ? Direction.RIGHT : Direction.LEFT;
        armor.Velocity = (FixedSingle.FromSubpixels(0x120), FixedSingle.FromSubpixels(-0x235));
        if (fatal) armor.Health = 1;
        var attacker = engine.Entities.Create<ChimeraRideArmor>().Target;
        attacker.Alive = true;
        attacker.Origin = (attackerX, 128);
        attacker.Hurt(armor, 1);
        Assert.Equal(sign > 0 ? Direction.LEFT : Direction.RIGHT, armor.Direction);
        Assert.Equal(fatal, armor.Overheating);
        var think = type.GetMethod("OnThink", flags)!;
        var physics = type.GetMethod("DoPhysics", flags)!;
        int x = 0x8000, y = 0x8000;
        for (int step = 0; step <= 4; step++)
        {
            armor.ReadRiderInput(armor.Rider, Keys.SHOT, Keys.NONE);
            think.Invoke(armor, null);
            physics.Invoke(armor, null);
            int dx = sign * (256 - 64 * step);
            if (step != 0) x += dx;
            y += step * 64;
            Assert.Equal(ChimeraState.DrillDash, armor.Phase);
            Assert.Equal(new Vector(FixedSingle.FromSubpixels(x), FixedSingle.FromSubpixels(y)), armor.Origin);
            Assert.Equal(new Vector(FixedSingle.FromSubpixels(step == 4 ? 0x120 : dx),
                FixedSingle.FromSubpixels(step * 64)), armor.Velocity);
        }
    }
}
