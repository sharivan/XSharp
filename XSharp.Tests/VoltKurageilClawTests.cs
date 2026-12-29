using XSharp.Bosses.X3;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Weapons;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed class VoltKurageilClawTests
{
    private sealed class Probe : Weapon, INativeWeaponAttack
    {
        public OriginalGame WeaponGame => OriginalGame.X3;
        public byte NativeWeaponIndex { get; init; }
        public bool Reflected { get; private set; }
        public FixedSingle? Contact { get; private set; }

        public void Arm()
        {
            Alive = true;
            Damage = 1;
        }

        public override void Reflect() => Reflected = true;
        protected override Box GetHitbox() => new(-1, -1, 2, 2);
        protected override void OnHit(Enemy enemy, FixedSingle damage) => Contact = damage;
    }

    [Theory]
    [InlineData(false, 4516, 13)]
    [InlineData(true, 4702, 19)]
    public void ClawUsesTheTerrainDescriptorAndDocksDownward(bool right, int startX, int aim)
    {
        // $08:CDE7..CE6A, Doppler II. Floor at Y=704. The terrain
        // descriptor follows the 20x20 combat box at $06:D42B.
        var claw = new KurageilShotControl();
        claw.Start(KurageilShot.Returning, right, new(right ? 4640 : 4576, 564), 0, aim);
        for (int i = 0; i <= 132; i++)
        {
            int travel = System.Math.Max(0, System.Math.Min(i, 92 - i));
            int dock = System.Math.Max(0, i - 92);
            int dx = (right ? -1 : 1) * (614 * travel + 192 * dock);
            int dy = 818 * travel + 64 * dock + (i >= 46 ? 256 : 0);
            Assert.Equal(new Vector(startX + FixedSingle.FromSubpixels(dx), 548 + FixedSingle.FromSubpixels(dy)), claw.Origin);
            Assert.Equal(i >= 92 ? 132 - i : 0, claw.Timer);
            Assert.Equal(i == 132, claw.Done);
            claw.Advance(default, (byte)i, p => p.Y.Floor() >= 704);
        }
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void DetachedClawKeepsReceiverThroughImpactRetraceAndFinalDrift(bool right)
    {
        var claw = new VoltKurageilShot { Alive = true, Health = 6 };
        claw.Control.Start(KurageilShot.Returning, right, new(128, 112), 0, right ? 8 : 24);
        for (int step = 0; step < 70; step++)
        {
            Assert.False(claw.Control.Done);
            if (step is 0 or 1 or 14 or 15 or 16 or 29 or 30 or 31 or 69)
            {
                // $08:CC8D selects row $0D. The four zero entries consume
                // contact without a ricochet. Neither path can damage the claw.
                for (byte column = 0; column < 38; column++)
                {
                    var shot = new Probe { NativeWeaponIndex = column };
                    shot.Arm();
                    shot.Hit(claw);
                    bool blocked = column is 0x08 or 0x0C or 0x15 or 0x1E;
                    Assert.Equal(!blocked, shot.Reflected);
                    if (blocked) Assert.Equal((FixedSingle)0, shot.Contact);
                    else
                    {
                        Assert.Null(shot.Contact);
                        Assert.Equal(OriginalGame.X3, shot.ReflectionSoundGame);
                    }
                    Assert.Equal((FixedSingle)6, claw.Health);
                    Assert.True(claw.Alive);
                    Assert.False(claw.MarkedToRemove);
                }
            }
            claw.Control.Advance(new(128, 112), (byte)step, _ => step == 14);
        }
        Assert.True(claw.Control.Done);
    }
}
