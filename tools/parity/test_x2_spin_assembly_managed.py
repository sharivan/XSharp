"""B167. Compiled ca446c28 armor geometry, resolved damage and subsequent contact eligibility."""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from managed_clock_control import run_control
from managed_field_symbols import SYMBOL_CHECK, documents

REVISION = "ca446c283199bf107b5a92f8aff9a1259dec39bd"
SOURCES = (
    "XSharp.Tests/X2PararoidS38SmokeTests.cs",
    "XSharp.Enemies.X2/Enemies/Functional/PararoidS38Armor.cs",
    "XSharp/Engine/Entities/Enemies/Enemy.cs",
    "XSharp/Engine/Entities/Weapons/Weapon.cs",
    "XSharp/Engine/Entities/Weapons/X2SpinWheelWeapon.cs",
    "XSharpShared/Engine/Players/X2/X2SpinWheelControl.cs",
    "XSharpShared/Engine/Players/X2/X2ChargedSpinWheelControl.cs",
)
PROGRAM = r"""
#nullable disable
using XSharp.Enemies.X2;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Weapons;
using XSharp.Gameplay.X2;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
""" + SYMBOL_CHECK + r"""
_ = hidden;
var kind = typeof(X2SpinWheelWeapon);
var resolve = typeof(PararoidS38Armor).GetMethod("GetWeaponDamage",instance);
var notify = typeof(Weapon).GetMethod("NotifyHit",instance);
foreach(bool charged in new[] {false,true})
foreach(int hp in new[] {30,60})
{
    var armor = new PararoidS38Armor { Health=30, Origin=charged ? (4034,1965) : (4034,1969) };
    var shot = new X2SpinWheelWeapon { Charged=charged, FragmentNumber=charged?3:0 };
    var wheel = (X2SpinWheelControl)kind.GetField("wheel",instance).GetValue(shot);
    var part = (X2ChargedSpinWheelControl)kind.GetField("charge",instance).GetValue(shot);
    if(charged)
    {
        part.BeginFragment(3,(3930,1964));
        for(int i=0; i<19; i++) part.Step(3840,1792,9);
        shot.Origin=part.Origin;
    }
    else
    {
        wheel.Begin((4010,1975),true);
        wheel.Step(new Empty(),3840,1792,1);
        shot.Origin=wheel.Origin;
    }
    shot.Damage=(charged?part.CanDamage:wheel.CanDamage) ? shot.BaseDamage : 0;
    int power=((FixedSingle)resolve.Invoke(armor,[shot,shot.Damage])).Floor();
    bool eligible=shot.CanHit(armor);
    shot.Origin-=(1,0);
    bool outside=shot.CanHit(armor);
    shot.Origin+=(1,0);
    // Keep the prescribed amount independent of the receiver's damage policy.
    var silent=new Silent { Health=hp };
    notify.Invoke(shot,[silent,(FixedSingle)(charged?50:25)]);
    bool next=shot.CanHit(armor);
    int state=charged?part.Snapshot.Routine:wheel.Snapshot.Routine;
    if(charged) part.Step(3840,1792,9);
    else wheel.Step(new Empty(),3840,1792,2);
    bool later=charged?part.CanDamage:wheel.CanDamage;
    Console.WriteLine($"{charged} {hp} {shot.Origin.X.Floor()} {shot.Origin.Y.Floor()} {power} {eligible} {outside} {state} {next} {later}");
}
sealed class Silent : Enemy
{
    protected override Box GetHitbox()=>new(-9,-9,18,18);
    public override bool PlayNativeDamageSound(Sprite attacker, FixedSingle damage)=>true;
}
sealed class Empty : IX2SpinWheelTerrain
{
    public byte MaterialAt(Vector origin)=>throw new InvalidOperationException();
    public int SlopeAccelerationIndex(Vector origin,short speed,bool right)=>throw new InvalidOperationException();
    public X2SpinWheelContact Resolve(Vector origin,Vector velocity,bool falling)=>throw new InvalidOperationException();
}
"""


@unittest.skipUnless(os.getenv("XSHARP_TEST_CA_BUILD"), "Supply the ca446c28 .NET 9 build")
class SpinAssemblyManaged(unittest.TestCase):
    def test_armor_and_immediate_second_eligibility(self):
        build = Path(os.environ["XSHARP_TEST_CA_BUILD"]).expanduser().resolve(strict=True)
        rows = run_control(build, PROGRAM, documents(build, SOURCES, revision=REVISION),
                           x2_gameplay=True, x2_enemies=True)
        self.assertEqual(rows, [
            "False 30 4010 1975 2 True False 4 True False",
            "False 60 4010 1975 2 True False 4 True False",
            "True 30 4014 1964 2 True True 2 True True",
            "True 60 4014 1964 2 True True 4 True False",
        ])


if __name__ == "__main__":
    unittest.main()
