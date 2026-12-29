"""B167. Hamma Hamma's body and one linked mace against live drill objects."""

import os
from pathlib import Path
from typing import NamedTuple
import unittest

CA = os.environ.get("XSHARP_TEST_X3_HAMMA_CA_MANAGED")
B2 = os.environ.get("XSHARP_TEST_X3_HAMMA_B2_MANAGED")
PROGRAM = r"""
using System.Reflection;
using System.Runtime.Loader;
using XSharp.Enemies.X3;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Graphics;
using XSharp.Engine.Entities.Weapons;
using XSharp.Math.Fixed;
using XSharp.Engine.Players;
using XSharp.Engine.Games;
using XSharp.Engine.Entities;
using XSharp.Engine.IO;
using XSharp.Engine.Levels;
using XSharp.Math.Fixed.Geometry;

string directory = Console.ReadLine()!;
AssemblyLoadContext.Default.Resolving += (context, name) =>
{
    string path = Path.Combine(directory, name.Name + ".dll");
    return File.Exists(path) ? context.LoadFromAssemblyPath(path) : null;
};
var tests = Assembly.LoadFile(Path.Combine(directory, "XSharp.Tests.dll"));
var type = tests.GetType("XSharp.Tests.LadderGapPhysicsTests", true)!;
const BindingFlags instance = BindingFlags.Instance | BindingFlags.NonPublic;
foreach (bool charged in new[] { false, true })
foreach (bool right in new[] { false, true })
foreach (bool floor in new[] { false, true })
// At (0,-14) on the ordinary guard, present its first mace before the body.
foreach ((int dx, int dy) in new[] { (0,0), (-4,0), (4,0), (0,-20), (0,-24), (0,-28), (0,-40), (0,-14) })
{
    using var suite = (IDisposable)Activator.CreateInstance(type)!;
    var engine = (BaseEngine)type.GetField("engine", instance)!.GetValue(suite)!;
    object? Call(string method, params object[] args) => type.GetMethod(method, instance)!.Invoke(suite, args);
    engine.PlayerProfile = PlayerProfile.X3;
    engine.UpdatePlayerPhysicsBeforeActors = true;
    Call("PrepareDrillReceiver", typeof(HammaHamma), HammaHamma.Data,
        new[] { typeof(HammaHammaMace), typeof(HammaHammaLink), typeof(HammaHammaFragment), typeof(SnesObjectPoolController) });
    Call("Set", "mmx", DispatchProxy.Create<IRomLevelRuntime, Level>());
    if (engine.CurrentGame != OriginalGame.X3 || !engine.TryFireSelectedWeapon(engine.Player, charged))
        throw new InvalidOperationException("Unable to fire drill");
    var shot = engine.Entities.OfType<X3TornadoFangWeapon>().Single();
    shot.CreateResources();
    shot.NotifySpawn();
    shot.PostSpawn();
    engine.Camera.Size = (256, 224);
    engine.Camera.LeftTop = (0, 0);
    Vector origin = shot.Origin - (dx,dy);
    engine.Player.Origin = origin + (right ? 70 : -70,0);
    var body = engine.Entities.Create<HammaHamma>(new { Origin = origin, BreaksFloorOnDefeat = floor }).Target;
    body.Spawn();
    body.CreateResources();
    body.NotifySpawn();
    body.PostSpawn();
    if (body.OwnsWeaponCollisionPass || !body.Alive || !shot.Alive || body.Direction != (right ? Direction.RIGHT : Direction.LEFT))
        throw new InvalidOperationException("Unexpected collision setup");
    long Reflection() => (long)typeof(X3TornadoFangWeapon).GetField("reflectionDeadline", instance)!.GetValue(shot)!;
    if (!floor && dy == -14)
    {
        if (!(bool)typeof(HammaHamma).GetMethod("Launch", instance)!.Invoke(body, new object[] { false })!)
            throw new InvalidOperationException("Missing first mace");
        var mace = engine.Entities.OfType<HammaHammaMace>().Single();
        mace.CreateResources();
        mace.NotifySpawn();
        mace.PostSpawn();
        if (mace.Owner?.Target != body || mace.Origin != origin + (right ? -1 : 1, -26) ||
            !shot.CanHit(mace) || !shot.CanHit(body)) throw new InvalidOperationException("Expected both overlaps");
        shot.Hit(mace);
    }
    bool allow = shot.CanHit(body);
    if (allow) shot.Hit(body);
    bool next = shot.CanHit(body);
    bool Later(int frame)
    {
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!.SetValue(engine, (long)frame);
        return shot.CanHit(body);
    }
    Console.WriteLine($"{(charged? 1 : 0)} {(right? 1 : 0)} {(floor? 1 : 0)} {dx} {dy} " +
        $"{(allow? 1 : 0)} {body.Health.Floor()} {shot.Damage.Floor()} {Reflection()} " +
        $"{(next? 1 : 0)} {(Later(15)? 1 : 0)} {(Later(16)? 1 : 0)}");
}
public class Level : DispatchProxy
{
    protected override object? Invoke(MethodInfo? method, object?[]? args)
    {
        if (method!.Name == "get_Type") return (byte)OriginalGame.X3;
        if (method.ReturnType == typeof(void) || !method.ReturnType.IsValueType) return null;
        return Activator.CreateInstance(method.ReturnType);
    }
}
"""


class Contact(NamedTuple):
    allowed: int
    hp: int
    raw: int
    reflection_until: int
    same_visit: int
    at_15: int
    at_16: int


class HammaCases:
    @classmethod
    def setUpClass(cls):
        from managed_clock_control import run_control
        directory = Path(cls.directory).resolve(strict=True)
        lines = run_control(directory, PROGRAM, [str(directory)], x3_enemies=True)
        cls.rows = {}
        for line in lines:
            charged, right, floor, dx, dy, *data = map(int, line.split())
            key = (charged, right, floor, dx, dy)
            if key in cls.rows:
                raise ValueError("Duplicate Hamma Hamma probe")
            cls.rows[key] = Contact(*data)
        if len(cls.rows) != 64:
            raise ValueError("Incomplete Hamma Hamma probe")

    def test_body_contact_in_front_and_behind(self):
        for charged in (False, True):
            for right in (False, True):
                for floor in (False, True):
                    for dx in (-4, 0, 4):
                        r = self.rows[charged, right, floor, dx, 0]
                        reflect = not floor and (dx >= 0 if right else dx <= 0)
                        hp = 31 if reflect else 30 if floor or charged else 29
                        self.assertEqual((r.allowed, r.hp), (1, hp))
                        self.assertEqual(r.raw, int(charged))
                        self.assertEqual(r.reflection_until, 16 if reflect and charged else 0)
                        self.assertEqual((r.same_visit, r.at_15, r.at_16), (0, 0, int(charged)))

    def test_shots_above_the_body(self):
        for charged in (False, True):
            for right in (False, True):
                for floor in (False, True):
                    for dy in (-20, -24, -28, -40):
                        r = self.rows[charged, right, floor, 0, dy]
                        if not charged and dy == -20:
                            self.assertEqual(r, Contact(1, 30 if floor else 31, 0, 0, 0, 0, 0))
                        else:
                            self.assertEqual(r, Contact(0, 31, 1 if charged else 2, 0, 0, 0, 0))

    def test_linked_mace_contact_leaves_the_body_intact(self):
        for charged in (False, True):
            for right in (False, True):
                r = self.rows[charged, right, False, 0, -14]
                self.assertEqual(r, Contact(0, 31, int(charged), 16 * charged, 0, 0, int(charged)))
                # The subtype-two control uses the same weapon location, without the mace.
                floor = self.rows[charged, right, True, 0, -14]
                self.assertEqual(floor, Contact(1, 30, int(charged), 0, 0, 0, int(charged)))


@unittest.skipUnless(CA, "Requires a trusted private ca446c28 Hamma Hamma projection")
class HammaCA(HammaCases, unittest.TestCase):
    directory = CA


@unittest.skipUnless(B2, "Requires a trusted private b278f85d Hamma Hamma projection")
class HammaB2(HammaCases, unittest.TestCase):
    directory = B2


if __name__ == "__main__":
    unittest.main()
