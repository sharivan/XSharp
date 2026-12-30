"""B167. Triad Thunder hit ownership and visit order in two XSharp builds."""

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
foreach (bool blockRestOfPass in new[] { false, true })
foreach (int birth in new[] { 9, 26, 44, 83, 84 })
foreach ((int hp1, int hp2) in new[] { (12, 12), (31, 12), (12, 31), (31, 0), (12, 0) })
{
    if (blockRestOfPass && (hp1 != 31 || hp2 != 12 || birth == 44)) continue;
    bool charged = birth != 9 && birth != 44;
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
    var actions = Field<Dictionary<string, PrecacheAction>>("precacheActions");
    engine.UseOriginalObjectSlots = true;
    var poolType = typeof(SnesObjectPoolController);
    actions[poolType.AssemblyQualifiedName!] = new(poolType) { Called = true };
    Call("RegisterTriadForSlotTests");
    if (charged)
    {
        engine.Camera.LeftTop = (0, 144);
        var player = (Player)Call("StandingPlayer", PlayerPhysicsProfile.MegaManX3, Keys.NONE)!;
        Call("Set", "player", engine.Entities.GetReferenceTo<Player>(player));
        player.PushKeys(Keys.NONE);
        player.PushKeys(Keys.NONE);
        player.GetType().GetMethod("Tick", instance)!.Invoke(player, new object[] { Keys.NONE, true });
        if (!player.Landed) throw new InvalidOperationException("Standing fixture");
    }
    else engine.Player.Origin = (128, 112);
    typeof(BaseEngine).GetProperty(nameof(BaseEngine.RNG))!.SetValue(engine, new RNG(11));
    if (!engine.TryFireSelectedWeapon(engine.Player, charged)) throw new InvalidOperationException("No Triad Thunder");
    var parts = new List<X3TriadThunderWeapon>();
    void Admit()
    {
        while (true)
        {
            var shot = engine.Entities.OfType<X3TriadThunderWeapon>()
                .Where(w => !parts.Contains(w)).OrderBy(w => w.Index).FirstOrDefault();
            if (shot == null) break;
            shot.CreateResources();
            shot.NotifySpawn();
            shot.PostSpawn();
            parts.Add(shot);
        }
    }
    Admit();
    void Advance()
    {
        if (charged) engine.Player.GetType().GetMethod("Tick", instance)!
            .Invoke(engine.Player, new object[] { Keys.NONE, false });
        Call("AdvanceDepartureParts", (object)parts.ToArray());
        Admit();
    }
    for (int i = 2; i < birth; ++i) Advance();
    // The connecting arcs pass close to the player. Isolate the weapon receiver.
    if (birth == 44) engine.Player.Invincible = true;
    var at = charged ? new Vector(128, 256) : parts[birth == 44 ? 3 : 0].Origin;
    var a = (Crablaster)Call("SpawnCrablaster", at, false)!;
    var b = hp2 == 0 ? null : (Crablaster)Call("SpawnCrablaster", at, false)!;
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
    int Mask(Func<X3TriadThunderWeapon, bool> test)
    {
        int mask = 0;
        for (int k = 0; k < parts.Count; k++) if (test(parts[k])) mask |= 1 << k;
        return mask;
    }

    int first = -1, second = -1;
    void Report(Sprite source, Sprite attacker, FixedSingle amount)
    {
        if (attacker is not X3TriadThunderWeapon w || amount <= 0)
            throw new InvalidOperationException("Unexpected damage");
        int index = parts.IndexOf(w);
        if (index < 0) throw new InvalidOperationException("Unknown weapon");
        if (source == a && first < 0) first = index;
        else if (source == b && second < 0) second = index;
        else throw new InvalidOperationException("Duplicate event");
    }
    a.TakeDamageEvent += Report;
    if (b != null) b.TakeDamageEvent += Report;
    var pool = engine.X3WeaponPool().Pool;
    for (int i = 0; i < parts.Count; i++)
    {
        if (!pool.TryGetOwnedSlot(parts[i].Index, out var slot) || slot.Address != 0x10D8 + i * 64)
            throw new InvalidOperationException("Unexpected slot order");
    }
    for (int t = 0; t < 5; ++t)
    {
        Advance();
        first = second = -1;
        int before = Mask(w => w.CanHit(a));
        Step(a);
        if (blockRestOfPass && t == 0 && first == 0 && a.Health > 0)
            parts[first].Damage = 0;
        int next = b == null ? 0 : Mask(w => w.CanHit(b));
        if (b != null) Step(b);
        var cast = parts[0].CastPose;
        Console.WriteLine($"{(blockRestOfPass ? 1 : 0)} {birth} {hp1} {hp2} {t} {before} {next} {a.Health.Floor()} {b?.Health.Floor() ?? 0} " +
            $"{Mask(w => w.MarkedToRemove)} {Mask(w => w.Damage > 0)} {parts.Count} {cast?.Flags ?? 0} {parts[0].Damage.Floor()} {first} {second}");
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
    before_first: int
    before_second: int
    hp1: int
    hp2: int
    pending: int
    armed: int
    parts: int
    marker: int
    parent_damage: int
    first_owner: int
    second_owner: int


class TriadCases:
    @classmethod
    def setUpClass(cls):
        from managed_clock_control import run_control

        directory = Path(cls.directory).resolve(strict=True)
        lines = run_control(directory, PROGRAM, [str(directory)], x3_enemies=True)
        cls.rows = {}
        for line in lines:
            control, first, a, b, age, *values = map(int, line.split())
            key = (control, first, a, b, age)
            if key in cls.rows:
                raise ValueError("Duplicate Triad Thunder visit")
            cls.rows[key] = Visit(*values)
        if len(cls.rows) != 145:
            raise ValueError("Incomplete Triad Thunder run")

    def test_same_part_hits_both_receivers_and_revisits_survivors(self):
        for start in (9, 26, 44, 83, 84):
            amount, index, mask = (5, 3, 56) if start == 44 else (15, 0, 1)
            for a, b in ((12, 12), (31, 12), (12, 31), (31, 0), (12, 0)):
                for t in range(5):
                    r = self.rows[0, start, a, b, t]
                    self.assertEqual((r.before_first, r.before_second), (mask, mask if b else 0))
                    owners = tuple(index if hp > amount * t else -1 for hp in (a, b))
                    self.assertEqual((r.first_owner, r.second_owner), owners)
                    self.assertEqual((r.hp1, r.hp2), tuple(max(0, hp - amount * (t + 1)) for hp in (a, b)))
                    self.assertEqual(r.pending, 0)

    def test_ordinary_parts_remain_enabled(self):
        for start, count, mask in ((9, 3, 7), (44, 6, 63)):
            for t in range(5):
                r = self.rows[0, start, 31, 12, t]
                self.assertEqual((r.parts, r.armed, r.marker, r.parent_damage), (count, mask, 0, 15))

    def test_charged_field_stays_enabled_across_the_marker_edge(self):
        for start in (26, 83, 84):
            for t in range(5):
                r = self.rows[0, start, 31, 12, t]
                expected = (32, 1) if start + t < 85 else (64, 7)
                self.assertEqual((r.marker, r.armed), expected)
                self.assertEqual((r.parts, r.parent_damage), (3, 48))

    def test_disabling_only_the_rest_of_one_pass_is_insufficient(self):
        for start in (9, 26, 83, 84):
            r = self.rows[1, start, 31, 12, 0]
            self.assertEqual((r.hp1, r.hp2, r.parent_damage, r.before_second), (16, 12, 0, 0))
            self.assertEqual((r.first_owner, r.second_owner), (0, -1))
            for t in range(1, 5):
                r = self.rows[1, start, 31, 12, t]
                self.assertEqual((r.hp1, r.hp2), (1 if t == 1 else 0, 0))
                self.assertEqual(r.parent_damage, 15 if start == 9 else 48)
                self.assertEqual((r.first_owner, r.second_owner),
                                 (0 if t <= 2 else -1, 0 if t == 1 else -1))


@unittest.skipUnless(CA, "Requires a trusted private ca446c28 Crablaster projection")
class TriadCA(TriadCases, unittest.TestCase):
    directory = CA


@unittest.skipUnless(B2, "Requires a trusted private b278f85d Crablaster projection")
class TriadB2(TriadCases, unittest.TestCase):
    directory = B2


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires X3 USA")
class TriadMatchedBody(unittest.TestCase):
    def test_adjusted_crablaster_hp_also_reproduces_the_native_gate(self):
        from test_x3_b167_triad import advance, BODY, CRAB, health, OTHER, ready

        for start, late in ((9, 16), (26, 0), (83, 1), (84, 16)):
            for survivor in (BODY, OTHER):
                p = ready(start != 9, start, (CRAB, CRAB), None if start == 9 else (2432, 1392))
                p.put(survivor + 39, 31)
                hits = []
                for t in range(5):
                    hits.extend((t, c.receiver) for c in advance(p, start + t))
                    if not t:
                        self.assertEqual(health(p), (16, 12) if survivor == BODY else (0, 16))
                expected = [(0, BODY)]
                if survivor == OTHER:
                    expected.append((0, OTHER))
                if start in (26, 83):
                    expected.append((2, survivor))
                if start == 26:
                    expected.append((4, survivor))
                    if survivor == BODY:
                        expected.append((4, OTHER))
                self.assertEqual(hits, expected)
                expected_hp = (late, 12 if late else 0) if survivor == BODY else (0, late)
                self.assertEqual(health(p), expected_hp)


if __name__ == "__main__":
    unittest.main()
