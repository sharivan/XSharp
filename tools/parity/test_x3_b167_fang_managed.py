"""ENG-20261229-08. Isolate live X3 Fang target gates in the packaged enemy classes."""

import os
from pathlib import Path
from typing import NamedTuple
import unittest

CA = os.environ.get("XSHARP_TEST_X3_DRILL_CA_MANAGED")
B2 = os.environ.get("XSHARP_TEST_X3_DRILL_B2_MANAGED")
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
foreach (bool charged in new[] { true, false })
foreach ((int hp1, int hp2) in new[] { (12,12), (6,12), (12,6), (2,2), (10,12), (2,12), (12,2), (12,0), (10,0) })
// 0 baseline, 1 hidden before receiver, 2 early reentry, 3/4 late reentry,
// 5 expire only the charged weapon's first deadline at visit 2.
foreach (int mode in hp2 != 0 ? new[] { 0 } : hp1 == 10 ? (charged ? new[] { 0, 5 } : new[] { 0 }) :
    charged ? new[] { 0, 1, 2, 3, 5 } : new[] { 0, 1, 2, 4 })
{
    using var suite = (IDisposable)Activator.CreateInstance(type)!;
    var engine = (BaseEngine)type.GetField("engine", instance)!.GetValue(suite)!;
    object? Call(string method, params object[] args) => type.GetMethod(method, instance)!.Invoke(suite, args);
    engine.PlayerProfile = PlayerProfile.X3;
    engine.UpdatePlayerPhysicsBeforeActors = true;
    var (a, shot) = ((Crablaster, X3TornadoFangWeapon))Call("PrepareCrablasterContact", charged)!;
    var b = hp2 == 0 ? null : (Crablaster)Call("SpawnCrablaster", shot.Origin, false)!;
    Call("Set", "mmx", DispatchProxy.Create<IRomLevelRuntime, Level>());
    if (engine.CurrentGame != OriginalGame.X3 || !a.OwnsWeaponCollisionPass || b is { OwnsWeaponCollisionPass: false })
        throw new InvalidOperationException("Expected original scan");
    engine.Camera.Size = (256, 224);
    engine.Camera.LeftTop = (0, 0);
    engine.Player.Origin = (20, 20);
    a.Health = hp1;
    if (b != null) b.Health = hp2;
    void Step(Crablaster receiver)
    {
        if (receiver.Health <= 0) return;
        receiver.PreThink();
        receiver.DoFrame();
        receiver.PostThink();
    }
    var deadlines = (List<long>)typeof(X3TornadoFangWeapon).GetField("victimDeadlines", instance)!.GetValue(shot)!;
    Vector initial = shot.Origin;
    int last = charged ? 20 : hp1 == 12 && hp2 == 0 ? 34 : 0;
    int away = mode switch { 2 => 6, 3 => 19, 4 => 32, _ => 0 };
    for (int t = 0; t <= last; t++)
    {
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!.SetValue(engine, (long)t);
        if (!charged && t != 0)
        {
            shot.PreThink();
            shot.DoFrame();
            shot.PostThink();
        }
        if (mode == 1) shot.Visible = false;
        if (away != 0) a.Origin = t > 0 && t <= away ? initial + (60,0) : initial;
        if (mode == 5 && t == 2)
        {
            if (deadlines.Single() != 16 || a.Health <= 0) throw new InvalidOperationException();
            deadlines[0] = t;
        }
        bool shown = shot.Visible;
        bool accepts = shot.CanHit(a);
        Step(a);
        bool next = b != null && shot.CanHit(b);
        if (b != null) Step(b);
        Console.WriteLine($"{(charged ? 1 : 0)} {hp1} {hp2} {mode} {t} {a.Health.Floor()} {b?.Health.Floor() ?? 0} " +
            $"{a.DrillTicks} {b?.DrillTicks ?? 0} {(accepts ? 1 : 0)} {(next ? 1 : 0)} " +
            $"{shot.Damage.Floor()} {(a.ShellBroken ? 1 : 0)} {(b?.ShellBroken == true ? 1 : 0)} " +
            $"{(shown ? 1 : 0)} {shot.Origin.X.Floor()-initial.X.Floor()} {shot.Origin.Y.Floor()-initial.Y.Floor()}");
    }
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


class Row(NamedTuple):
    first: int
    second: int
    first_hold: int
    second_hold: int
    accepts_first: int
    accepts_second: int
    raw_damage: int
    first_broken: int
    second_broken: int
    shown_before_scan: int
    dx: int
    dy: int


class FangCases:
    @classmethod
    def setUpClass(cls):
        from managed_clock_control import run_control
        directory = Path(cls.directory).resolve(strict=True)
        rows = run_control(directory, PROGRAM, [str(directory)], x3_enemies=True)
        cls.records = {}
        for line in rows:
            charged, first, second, mode, visit, *data = map(int, line.split())
            key = (charged, first, second, mode, visit)
            if key in cls.records:
                raise ValueError("Duplicate receiver visit")
            cls.records[key] = Row(*data)
        if len(cls.records) != 442:
            raise ValueError("Incomplete receiver experiment")

    def test_slot_order_and_lethal_responses(self):
        for charged in (False, True):
            for first, second in ((12, 12), (6, 12), (12, 6), (2, 2), (10, 12), (2, 12), (12, 2)):
                with self.subTest(charged=charged, hp=(first, second)):
                    r = self.records[charged, first, second, 0, 0]
                    self.assertEqual((r.accepts_first, r.accepts_second), (1, int(charged)))
                    expected = (max(0, first - 6), max(0, second - 6)) if charged else (first - 2, second)
                    self.assertEqual((r.first, r.second), expected)
                    self.assertEqual((r.first_hold, r.second_hold), (16 if r.first else 0,
                                                                    16 if charged and r.second else 0))
                    self.assertEqual(r.raw_damage, int(charged))

    def test_continued_overlap_and_both_returns(self):
        for charged, live, late_mode, late in ((False, 30, 4, 33), (True, 17, 3, 20)):
            for mode in (0, 1, 2, late_mode):
                with self.subTest(charged=charged, mode=mode):
                    last = late if mode == late_mode else live
                    rows = [self.records[charged, 12, 0, mode, t] for t in range(last + 1)]
                    hp = [12] + [r.first for r in rows]
                    self.assertEqual([t for t, r in enumerate(rows) if hp[t] != r.first], [0, last])
                    self.assertEqual((hp[1], hp[-1]), (6, 0) if charged else (10, 8))
                    self.assertEqual([r.first_hold for r in rows[:17]], list(range(16, -1, -1)))
                    self.assertTrue(all(r.shown_before_scan == int(mode != 1) for r in rows))
                    self.assertEqual((rows[16].dx, rows[16].dy), (0, 0) if charged else (1, 0))
                    if mode == late_mode:
                        self.assertEqual(rows[live].accepts_first, 0)
                        self.assertEqual(rows[live].raw_damage, 1 if charged else 2)
                    else:
                        self.assertEqual(rows[16].accepts_first, int(charged))
                    self.assertEqual(rows[last].accepts_first, 1)

    def test_charged_two_receiver_recovery(self):
        pair = [self.records[1, 12, 12, 0, t] for t in range(18)]
        self.assertTrue(all((r.first, r.second) == (6, 6) for r in pair[:17]))
        self.assertEqual((pair[17].first, pair[17].second), (0, 0))
        self.assertEqual([r.first_hold for r in pair[:17]], [r.second_hold for r in pair[:17]])
        self.assertEqual([(r.accepts_first, r.accepts_second) for r in pair[16:]], [(1, 1)] * 2)

    def test_expire_only_the_first_target_deadline_early(self):
        for hp, baseline, expiry in ((10, 16, 2), (12, 17, 17)):
            for mode, death in ((0, baseline), (5, expiry)):
                rows = [self.records[1, hp, 0, mode, t] for t in range(18)]
                self.assertEqual([r.first_hold for r in rows[:2]], [16, 0 if hp == 10 else 15])
                self.assertEqual(rows[2].first_broken, int(hp == 10))
                self.assertEqual(rows[2].accepts_first, int(mode == 5))
                self.assertEqual(next(t for t, r in enumerate(rows) if not r.first), death)


@unittest.skipUnless(CA, "Requires a trusted private ca446c28 Crablaster projection")
class FangCA(FangCases, unittest.TestCase):
    directory = CA


@unittest.skipUnless(B2, "Requires a trusted private b278f85d Crablaster projection")
class FangB2(FangCases, unittest.TestCase):
    directory = B2


if __name__ == "__main__":
    unittest.main()
