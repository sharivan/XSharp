"""P02 and P04. Compare the managed rotor receipt and held shield interception gates."""
import os
from pathlib import Path
import unittest


BIN = os.environ.get("XSHARP_TEST_X3_WALL_MANAGED")
PROGRAM = r"""
using System.Reflection;
using System.Runtime.Loader;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

string directory = Console.ReadLine()!;
AssemblyLoadContext.Default.Resolving += (context, name) =>
{
    string path = Path.Combine(directory, name.Name + ".dll");
    return File.Exists(path) ? context.LoadFromAssemblyPath(path) : null;
};
var tests = Assembly.LoadFile(Path.Combine(directory, "XSharp.Tests.dll"));
var suiteType = tests.GetType("XSharp.Tests.LadderGapPhysicsTests", true)!;
var enemies = AssemblyLoadContext.Default.LoadFromAssemblyPath(Path.Combine(directory, "XSharp.Enemies.X3.dll"));
var rotorType = enemies.GetType("XSharp.Enemies.X3.EarthCommanderRotor", true)!;
const BindingFlags instance = BindingFlags.Instance | BindingFlags.NonPublic;
using var suite = (IDisposable)Activator.CreateInstance(suiteType)!;
var player = (Player)suiteType.GetMethod("PrepareX3WeaponLaunch", instance)!.Invoke(
    suite, new object[] { BaseEngine.FrostShieldWeaponId })!;
player.Direction = Direction.RIGHT;
var pair = ((X3FrostShieldWeapon, Action))suiteType.GetMethod("StartHeldShield", instance)!.Invoke(suite,[player])!;
var (shield, advance) = pair;
var charge = (X3ChargedFrostShieldControl)typeof(X3FrostShieldWeapon).GetField("charge",instance)!.GetValue(shield)!;
for (int i = 0; i < 70 && charge.Phase != 4; i++) advance();
if (charge.Phase != 4 || !charge.CanDamage) throw new InvalidOperationException("Expected an active shield");
Console.WriteLine($"ready {charge.Routine} {charge.Phase} {charge.Timer} {shield.Damage} {shield.Origin.X.Floor()} {shield.Origin.Y.Floor()}");
// Keep the real rotor out of the sprite factory, which requires the original art.
// For the late scan register the existing test projectile and compare its bounds.
var rotor = (Enemy)Activator.CreateInstance(rotorType)!;
var projectile = (IEnemyProjectile)rotor;
rotor.Alive = true;
rotor.ContactDamage = 0;
rotor.Health = 12;
var slot = (Enemy)suiteType.GetMethod("Incoming", instance)!.Invoke(
    suite, new object[] { shield.Origin, 0, rotor.ContactDamage.Floor(), 12, 4 })!;
slot.GetType().GetProperty("NativeProjectileId")!.SetValue(slot, (byte)3);
var scan = typeof(Enemy).GetMethod("CheckFirstX3Weapon", instance)!;
Console.WriteLine($"flags {projectile.ShieldResponse.HasValue} {projectile.ExcludeFromShieldScan} {rotor.ContactDamage}");
foreach (var (dx,dy) in new[] { (28,-3), (22,-7), (25,-7), (26,-7), (22,-9), (22,-10) })
{
    rotor.Origin = shield.Origin + new Vector(dx,dy);
    slot.Origin = rotor.Origin + new Vector(0, -12);
    Box a = rotor.Hitbox, b = slot.Hitbox;
    if ((a.Left,a.Top,a.Right,a.Bottom) != (b.Left,b.Top,b.Right,b.Bottom))
        throw new InvalidOperationException("Expected the rotor hitbox");
    bool overlap = X3BusterControl.Intersects(shield.Hitbox, rotor.Hitbox);
    bool eligible = shield.CanHit(rotor);
    bool receiver = (bool)scan.Invoke(rotor, null)!;
    advance();
    Console.WriteLine($"at {dx} {dy} {overlap} {eligible} {receiver} {charge.InterceptionRequested} " +
                      $"{charge.InterceptedSlot} {slot.MarkedToRemove} {rotor.Health}");
}
rotor.Origin = shield.Origin + new Vector(22, -7);
slot.Origin = rotor.Origin + new Vector(0, -12);
slot.ContactDamage = 3;
advance();
Console.WriteLine($"forced {charge.InterceptionRequested} {charge.InterceptedSlot} {slot.MarkedToRemove} {rotor.Health}");
var body = new Body { Origin = shield.Origin, Alive = true };
Console.WriteLine($"initial {shield.CanHit(body)} {charge.Routine} {charge.Timer} {shield.Damage}");
shield.NotifyHit(body, 15);
Console.WriteLine($"contact {shield.CanHit(body)} {charge.Routine} {charge.Timer} {shield.Damage}");
advance();
body.Origin = shield.Origin;
Console.WriteLine($"advance {shield.CanHit(body)} {charge.Routine} {charge.Timer} {shield.Damage}");

sealed class Body : Enemy
{
    protected override Box GetHitbox()=>new(-12,-16,24,8);
    public override bool PlayNativeDamageSound(Sprite attacker, FixedSingle damage)=>true;
}
"""


@unittest.skipUnless(BIN, "Requires the local .NET 9 test assemblies for 999a448e")
class ManagedReceivers(unittest.TestCase):
    def test_rotor_and_same_pass_eligibility(self):
        from managed_clock_control import run_control

        path = Path(BIN).resolve(strict=True)
        results = run_control(path, PROGRAM, [str(path)])
        self.assertEqual(results, [
            "ready 2 4 360 5 114 96",
            "flags False False 0",
            "at 28 -3 False False False True -1 False 12",
            "at 22 -7 True False False True -1 False 12",
            "at 25 -7 True False False True -1 False 12",
            "at 26 -7 False False False True -1 False 12",
            "at 22 -9 True False False True -1 False 12",
            "at 22 -10 False False False True -1 False 12",
            "forced True 0 True 12",
            "initial True 2 353 5",
            "contact False 6 353 0",
            "advance True 2 352 5",
        ])


if __name__ == "__main__":
    unittest.main()
