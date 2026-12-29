"""B167. Acid Burst retention with real XSharp Crablaster receiver passes."""

import os
from pathlib import Path
from typing import NamedTuple
import unittest

import annotated_routines as asm
from native_probe import Probe

CA = os.environ.get("XSHARP_TEST_X3_DRILL_CA_MANAGED")
B2 = os.environ.get("XSHARP_TEST_X3_DRILL_B2_MANAGED")
ROM = os.environ.get("XSHARP_TEST_ROM_X3")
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
byte[] timer = Convert.FromHexString(Console.ReadLine()!);
foreach (int trial in new[] { 0, 1, 3, 4, 5, 6 })
foreach ((int hp1, int hp2) in new[] { (12, 12), (1, 12), (12, 1), (12, 0), (1, 0) })
{
    bool preserveFlightClock = trial == 6;
    if (preserveFlightClock && hp2 != 0) continue;
    bool floor = trial == 5;
    var part = floor ? AcidPart.Normal : preserveFlightClock ? AcidPart.Droplet : (AcidPart)trial;
    using var suite = (IDisposable)Activator.CreateInstance(type)!;
    var engine = (BaseEngine)type.GetField("engine", instance)!.GetValue(suite)!;
    object? Call(string method, params object[] args) => type.GetMethod(method, instance)!.Invoke(suite, args);
    engine.PlayerProfile = PlayerProfile.X3;
    engine.UpdatePlayerPhysicsBeforeActors = true;
    Call("PrepareCrablasterHost");
    Call("Set", "mmx", DispatchProxy.Create<IRomLevelRuntime, Level>());
    engine.Camera.Size = (256, 224);
    engine.Camera.LeftTop = (0, 0);
    T Field<T>(string name) => (T)typeof(BaseEngine).GetField(name, instance)!.GetValue(engine)!;
    var sheets = Field<List<SpriteSheet>>("spriteSheets");
    var names = Field<Dictionary<string, int>>("spriteSheetsByName");
    var sheet = (SpriteSheet)Activator.CreateInstance(type.GetNestedType("Sheet", BindingFlags.NonPublic)!, true)!;
    var sequence = sheet.AddFrameSquence("Original");
    for (int i = 0; i < 57; i++) sequence.AddFrame(new Box(0, 0, 1, 1), Box.EMPTY_BOX, 1, i == 0);
    sheet.AddFrameSquence("HawkVapor").AddFrame(new Box(0, 0, 1, 1), Box.EMPTY_BOX, 1, true);
    names[BaseEngine.X3WeaponEffects] = sheets.Count;
    names[BaseEngine.AcidBurstSheet] = sheets.Count;
    sheets.Add(sheet);
    var actions = Field<Dictionary<string, PrecacheAction>>("precacheActions");
    engine.UseOriginalObjectSlots = true;
    var poolType = typeof(SnesObjectPoolController);
    actions[poolType.AssemblyQualifiedName!] = new(poolType) { Called = true };
    var vapor = typeof(XSharp.Engine.Entities.Effects.X3HawkVapor);
    actions[vapor.AssemblyQualifiedName!] = new(vapor) { Called = true };
    var kind = typeof(X3AcidBurstWeapon);
    actions[kind.AssemblyQualifiedName!] = new(kind) { Called = true };
    typeof(BaseEngine).GetField("acidBurstProgram", instance)!.SetValue(engine, timer);
    typeof(BaseEngine).GetProperty(nameof(BaseEngine.RNG))!.SetValue(engine, new RNG(11));
    engine.Player.Origin = (128, 112);
    if (!engine.SpawnAcid(engine.Player, (128, 112), Direction.LEFT, part, AcidSurface.Floor))
        throw new InvalidOperationException("No part");
    var parts = new List<X3AcidBurstWeapon>();
    void Admit()
    {
        while (true)
        {
            var shot = engine.Entities.OfType<X3AcidBurstWeapon>()
                .Where(w => !parts.Contains(w)).OrderBy(w => w.Index).FirstOrDefault();
            if (shot == null) break;
            shot.CreateResources();
            shot.NotifySpawn();
            shot.PostSpawn();
            parts.Add(shot);
        }
    }
    Admit();
    var first = parts[0];
    engine.Player.Origin = (20, 20);
    void Advance() => Call("AdvanceDepartureParts", (object)parts.ToArray());
    if (floor)
    {
        kind.GetMethod("Splash", instance)!.Invoke(first, new object[] { AcidSurface.Floor });
        for (int i = 1; i <= 30; i++)
        {
            Advance();
            Admit();
            if (parts.Count != (i < 21 ? 1 : 5) || parts.Any(w => w.Damage != 0))
                throw new InvalidOperationException("Early or missing droplet");
        }
    }
    else
    {
        int age = part switch { AcidPart.Splash => 9, AcidPart.Droplet => 10, _ => 1 };
        for (int i = 0; i < age; i++)
        {
            if (part == AcidPart.Droplet && first.Damage != 0)
                throw new InvalidOperationException("Premature activation");
            Advance();
        }
    }
    int expected = floor ? 5 : part == AcidPart.High ? 2 : 1;
    if (parts.Count != expected) throw new InvalidOperationException("Incorrect Acid Burst pool size");
    var pool = engine.X3WeaponPool().Pool;
    for (int i = 0; i < expected; i++)
    {
        var member = parts[i];
        if (!pool.TryGetOwnedSlot(member.Index, out var slot) || slot.Address != 0x10D8 + 64 * i)
            throw new InvalidOperationException("Unexpected weapon order");
        if (i > 0 && member.Part != (floor ? AcidPart.Droplet : AcidPart.Low))
            throw new InvalidOperationException("Unexpected child type");
    }
    var a = (Crablaster)Call("SpawnCrablaster", first.Origin, false)!;
    var b = hp2 == 0 ? null : (Crablaster)Call("SpawnCrablaster", first.Origin, false)!;
    if (!a.OwnsWeaponCollisionPass || b is { OwnsWeaponCollisionPass: false })
        throw new InvalidOperationException("Missing receiver scan");
    a.Health = hp1;
    if (b != null) b.Health = hp2;
    void Step(Crablaster body)
    {
        if (body.Health <= 0) return;
        body.PreThink();
        body.DoFrame();
        body.PostThink();
    }
    int Mask(Func<X3AcidBurstWeapon, bool> test)
    {
        int mask = 0;
        for (int k = 0; k < parts.Count; k++) if (test(parts[k])) mask |= 1 << k;
        return mask;
    }
    int length = floor ? 4 : part == AcidPart.High ? 2 : (hp2 == 0 ? 32 : 2);
    for (int t = 0; t < length; ++t)
    {
        if (floor || t > 0) Advance();
        int before = Mask(w => w.CanHit(a));
        // In trial 6, change only the pose timer selected after first contact.
        FieldInfo clock = kind.GetField("animation", instance)!;
        var prior = preserveFlightClock && t == 0
            ? typeof(object).GetMethod("MemberwiseClone", instance)!.Invoke(clock.GetValue(first), null)
            : null;
        Step(a);
        if (prior != null) clock.SetValue(first, prior);
        int next = b == null ? 0 : Mask(w => w.CanHit(b));
        if (b != null) Step(b);
        Console.WriteLine($"{trial} {hp1} {hp2} {t} {before} {next} {a.Health.Floor()} {b?.Health.Floor() ?? 0} " +
            $"{Mask(w => w.MarkedToRemove)} {Mask(w => w.Damage > 0)} {first.NativeWeaponIndex}");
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


class Visit(NamedTuple):
    before: int
    next_body: int
    hp1: int
    hp2: int
    pending: int
    armed: int
    column: int


class AcidCases:
    @classmethod
    def setUpClass(cls):
        from managed_clock_control import run_control

        directory = Path(cls.directory).resolve(strict=True)
        p = Probe(asm.load_game("X3"), db=6)
        # Supply only the in-memory command table read by ReadAcidBurst.
        timer = bytes(p.byte(0x3F836B + i) for i in range(0xEE)).hex()
        lines = run_control(directory, PROGRAM, [str(directory), timer], x3_enemies=True)
        cls.rows = {}
        for line in lines:
            trial, first, second, visit, *data = map(int, line.split())
            key = (trial, first, second, visit)
            if key in cls.rows:
                raise ValueError("Duplicate Acid Burst visit")
            cls.rows[key] = Visit(*data)
        if len(cls.rows) != 304:
            raise ValueError("Incomplete Acid Burst run")

    def test_single_parts_turn_off_for_the_second_receiver_even_after_a_kill(self):
        for trial, column, damage in ((0, 7, 9), (3, 16, 9), (4, 24, 5)):
            for a, b in ((12, 12), (1, 12), (12, 1)):
                for t in range(2):
                    self.assertEqual(self.rows[trial, a, b, t],
                                     Visit(int(t == 0), 0, max(0, a - damage), b, 0, 0, column))

    def test_charged_high_low_pair(self):
        for a, b in ((12, 12), (1, 12), (12, 1)):
            for t in range(2):
                hp = max(0, a - 9), max(0, b - 9)
                self.assertEqual(self.rows[1, a, b, t],
                                 Visit(0 if t else 3, 0 if t else 2, *hp, 0, 0, 16))
        for a in (12, 1):
            self.assertEqual(self.rows[1, a, 0, 0], Visit(3, 0, max(0, a - 9), 0, 0, 2, 16))
            self.assertEqual(self.rows[1, a, 0, 1], Visit(2, 0, 0, 0, 0, int(a == 1) * 2, 16))

    def test_floor_children_admit_different_parts_after_a_kill(self):
        # Masks use bit 0 for the parent, 1..4 for the four ordered drops.
        for a, b, hp, masks in (
                (12, 12, ((7, 7), (2, 7), (2, 7), (2, 7)), (20, 4, 4, 4)),
                (1, 12, ((0, 7), (0, 2), (0, 2), (0, 2)), (20, 4, 4, 4)),
                (12, 1, ((7, 0), (2, 0), (2, 0), (2, 0)), (20, 4, 4, 4)),
                (12, 0, ((7, 0), (2, 0), (0, 0), (0, 0)), (28, 20, 4, 4)),
                (1, 0, ((0, 0),) * 4, (28,) * 4)):
            for t, pair in enumerate(hp):
                r = self.rows[5, a, b, t]
                self.assertEqual((r.hp1, r.hp2), pair)
                self.assertEqual((r.armed, r.pending, r.column), (masks[t], 0, 7))
                if t == 0:
                    self.assertEqual((r.before, r.next_body), (26, 24 if b else 0))

    def test_deferred_removal_and_droplet_clock_control(self):
        for trial, column, damage, expiry in ((0, 7, 9, 29), (3, 16, 9, 30), (4, 24, 5, 23), (6, 24, 5, 4)):
            for initial in (1, 12):
                for t in range(32):
                    self.assertEqual(self.rows[trial, initial, 0, t],
                                     Visit(int(t == 0), 0, max(0, initial - damage), 0,
                                           int(t >= expiry), 0, column))


@unittest.skipUnless(CA and ROM, "Requires a private ca446c28 Crablaster projection and X3 USA")
class AcidCA(AcidCases, unittest.TestCase):
    directory = CA


@unittest.skipUnless(B2 and ROM, "Requires a private b278f85d Crablaster projection and X3 USA")
class AcidB2(AcidCases, unittest.TestCase):
    directory = B2


@unittest.skipUnless(ROM, "Requires X3 USA")
class AcidClockRoute(unittest.TestCase):
    def test_droplet_impact_keeps_the_old_clock_only_on_actor_contact(self):
        from test_x3_b167_acid import advance, DROPS, trial

        p = trial(False, (12,), 75)
        clean = trial(False, (), 75)
        for t, contacts in enumerate((0, 1, 2, 3, 3, 0), 76):
            cells = advance(p, t)
            self.assertEqual(advance(clean, t), [])
            slot = {76: 0, 77: 2, 78: 3}.get(t)
            self.assertEqual([c.weapon for c in cells], [] if slot is None else [DROPS[slot]])
            self.assertEqual(p.trace.count(0x019453), contacts)
            self.assertNotIn(0x01944C, p.trace)
            if t <= 80:
                for i in (0, 2, 3):
                    self.assertEqual(p.byte(DROPS[i] + 19), p.byte(DROPS[1] + 19))
            if t == 79:
                self.assertIn(0x01944C, clean.trace)
                self.assertEqual(clean.byte(DROPS[3] + 2), 2)
                self.assertNotEqual(clean.byte(DROPS[3] + 19), clean.byte(DROPS[1] + 19))
            if t == 80:
                self.assertEqual(p.trace.count(0x0192C2), 3)
                self.assertEqual([p.byte(s + 1) for s in DROPS], [10, 2, 10, 10])
        self.assertEqual([p.word(s) for s in DROPS], [0, 0x0201, 0, 0])


if __name__ == "__main__":
    unittest.main()
