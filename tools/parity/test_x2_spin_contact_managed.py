"""B167. Isolate managed damage resolution and notify an already-overlapping controller."""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from managed_clock_control import run_control
from managed_field_symbols import SYMBOL_CHECK, documents
from managed_x2_field_plan import FIELD_REVISION


SOURCES = (
    "XSharp/Engine/Entities/Weapons/Weapon.cs",
    "XSharp/Engine/Entities/Weapons/X2SpecialWeapon.cs",
    "XSharp/Engine/Entities/Weapons/X2SpinWheelWeapon.cs",
    "XSharp/Engine/Entities/Enemies/Enemy.cs",
    "XSharpShared/Engine/Players/X2/X2SpinWheelControl.cs",
    "XSharpShared/Engine/Players/X2/X2ChargedSpinWheelControl.cs",
    *(f"XSharp.Enemies.X2/Enemies/Functional/{actor}.cs"
      for actor in ("Tiranos", "SoleSolar", "DiskBoy08", "CannonDriver")),
)

PROGRAM = r"""
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Weapons;
using XSharp.Enemies.X2;
using XSharp.Gameplay.X2;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
""" + SYMBOL_CHECK + r"""

const BindingFlags path = BindingFlags.Instance|BindingFlags.NonPublic;
foreach (var receiver in new Enemy[] { new Tiranos(), new SoleSolar(), new DiskBoy08(), new CannonDriver() })
{
    var resolve = receiver.GetType().GetMethod("GetWeaponDamage",path)!;
    List<int> values = [];
    foreach (bool mode in new bool[] {false,true})
    {
        var weapon = new X2SpinWheelWeapon { Charged=mode };
        values.Add((int)(FixedSingle)resolve.Invoke(receiver,[weapon,weapon.BaseDamage])!);
    }
    Console.WriteLine($"{receiver.GetType().Name} {values[0]} {values[1]}");
}

var victim = new Receiver();
var notify = typeof(Weapon).GetMethod("NotifyHit",path)!;
var type = typeof(X2SpinWheelWeapon);
foreach (var (part,health,damage) in new[] { (0,10,10), (0,20,10), (0,10,-1), (7,8,50), (7,60,50), (7,8,0) })
{
    var shot = new X2SpinWheelWeapon { Charged=true, FragmentNumber=part };
    var control = (X2ChargedSpinWheelControl)type.GetField("charge",path)!.GetValue(shot)!;
    if (part==0) control.Begin((488,1901));
    else control.BeginFragment(part,(488,1901));
    control.Step(392,1776,1);
    victim.Health = health;
    if (damage >= 0) notify.Invoke(shot,[victim,(FixedSingle)damage]);
    var at = shot.ChargedState;
    int burst = 0;
    for(int step=2;step<=14;step++)
    {
        control.Step(392,1776,1);
        if(control.BurstRequested)burst=step;
    }
    Console.WriteLine($"charge {part} {health} {damage} {at.Routine} {at.CanDamage} {at.Visible} {control.Alive} {burst}");
}
var normal = new X2SpinWheelWeapon();
var wheel = (X2SpinWheelControl)type.GetField("wheel",path)!.GetValue(normal)!;
wheel.Begin((488,1901),false);
var terrain = new Empty();
for(int step=1;step<=15;step++)
{
    wheel.Step(terrain,392,1776,16+step);
    if(step==1 || step==12)
    {
        victim.Health = step==1 ? 10 : 5;
        notify.Invoke(normal,[victim,(FixedSingle)5]);
    }
    var state = normal.OrdinaryState;
    Console.WriteLine($"ordinary {step} {state.Routine} {state.ContactInhibited} {state.ImpactTimer} {state.Speed}");
}
sealed class Receiver : Enemy
{
    protected override Box GetHitbox() => new(Vector.NULL_VECTOR,(-9,-9),(9,9));
    public override bool PlayNativeDamageSound(Sprite attacker, FixedSingle damage) => true;
}
sealed class Empty : IX2SpinWheelTerrain
{
    public byte MaterialAt(Vector origin) => throw new InvalidOperationException();
    public int SlopeAccelerationIndex(Vector origin,short speed,bool right) => throw new InvalidOperationException();
    public X2SpinWheelContact Resolve(Vector origin,Vector velocity,bool falling) => throw new InvalidOperationException();
}
"""


@unittest.skipUnless(os.getenv("XSHARP_TEST_CA_BUILD"), "Supply .NET 9 and ca446c28 test build")
class ManagedSpin(unittest.TestCase):
    def test_damage_and_contact_in_isolation(self):
        directory = Path(os.environ["XSHARP_TEST_CA_BUILD"]).resolve(strict=True)
        inputs = documents(directory, SOURCES, revision=FIELD_REVISION)
        rows = run_control(directory, PROGRAM, inputs,
                           x2_gameplay=True, x2_enemies=True)
        self.assertEqual(rows, """Tiranos 2 2
SoleSolar 2 2
DiskBoy08 5 10
CannonDriver 2 2
charge 0 10 10 4 True False False 0
charge 0 20 10 4 True False False 0
charge 0 10 -1 2 True False True 14
charge 7 8 50 2 True True True 0
charge 7 60 50 4 True True False 0
charge 7 8 0 4 True True False 0
ordinary 1 4 False 0 1024
ordinary 2 4 True 10 1024
ordinary 3 4 True 9 1016
ordinary 4 4 True 8 1008
ordinary 5 4 True 7 1000
ordinary 6 4 True 6 992
ordinary 7 4 True 5 984
ordinary 8 4 True 4 976
ordinary 9 4 True 3 968
ordinary 10 4 True 2 960
ordinary 11 4 True 1 952
ordinary 12 4 False 10 944
ordinary 13 4 True 10 944
ordinary 14 4 True 9 936
ordinary 15 4 True 8 928""".splitlines())


if __name__ == "__main__":
    unittest.main()
