"""B167. X3 Spinning Blade in the packaged Crablaster collision pass."""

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
foreach (bool charged in new[] { false, true })
foreach ((int hp1, int hp2) in new[] { (12, 12), (31, 12), (12, 31), (31, 31), (1, 12), (12, 1), (12, 0), (31, 0) })
{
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
    for (int i = 0; i < 74; i++) sequence.AddFrame(new Box(0, 0, 1, 1), Box.EMPTY_BOX, 1, i == 0);
    names[BaseEngine.SpinningBladeSheet] = sheets.Count;
    sheets.Add(sheet);
    var actions = Field<Dictionary<string, PrecacheAction>>("precacheActions");
    engine.UseOriginalObjectSlots = true;
    var poolType = typeof(SnesObjectPoolController);
    actions[poolType.AssemblyQualifiedName!] = new(poolType) { Called = true };
    var kind = typeof(X3SpinningBladeWeapon);
    actions[kind.AssemblyQualifiedName!] = new(kind) { Called = true };
    var fire = typeof(BaseEngine).GetMethod("FireSpinningBlade", instance)!.CreateDelegate<Func<Player, bool, bool>>(engine);
    const string id = BaseEngine.SpinningBladeWeaponId;
    engine.RegisterSpecialWeapon(new(id, "Spinning Blade", 7168, 256)
        { SourceGame = OriginalGame.X3, ChargeGame = OriginalGame.X3, ChargedShotCost = 768 },
        new(p => fire(p, false)) { ChargedFire = p => fire(p, true) });
    engine.TryUnlockWeapon(id);
    engine.TrySelectWeapon(id);
    engine.Player.Origin = (128, 112);
    if (!engine.TryFireSelectedWeapon(engine.Player, charged)) throw new InvalidOperationException("No blade");
    var parts = engine.Entities.OfType<X3SpinningBladeWeapon>().OrderBy(p => p.Index).ToArray();
    if (parts.Length != (charged ? 3 : 2)) throw new InvalidOperationException("Unexpected blade count");
    foreach (var shot in parts)
    {
        shot.CreateResources();
        shot.NotifySpawn();
        shot.PostSpawn();
    }
    var slots = engine.X3WeaponPool().Pool;
    for (int i = 0; i < parts.Length; i++)
        if (!slots.TryGetOwnedSlot(parts[i].Index, out var slot) || slot.Address != 0x10D8 + 64 * i)
            throw new InvalidOperationException("Unexpected weapon order");
    var first = parts[0];
    var second = parts[1];
    // Advance each live blade once in slot order. The actor owns contact.
    void Advance() => Call("AdvanceDepartureParts", (object)parts);
    for (int t = 0; t < (charged ? 21 : 5); t++) Advance();
    if (!charged) engine.Player.Origin = (20, 20);
    var contact = first.Origin;
    var state = charged ? (X3ChargedBladeControl)kind.GetField("control", instance)!.GetValue(first)! : null;
    if (charged && (first.Part != BladePart.Disc || second.Part != BladePart.Hub ||
        parts[2].Part != BladePart.Cable || !state!.Attached))
        throw new InvalidOperationException("Missing held blade");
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
    int Mask(Func<X3SpinningBladeWeapon, bool> test)
    {
        int mask = 0;
        for (int k = 0; k < parts.Length; k++) if (test(parts[k])) mask |= 1 << k;
        return mask;
    }
    for (int t = 0; t <= 1; t++)
    {
        if (!charged && t > 0) Advance();
        int before = Mask(w => w.CanHit(a));
        Step(a);
        int next = b == null ? 0 : Mask(w => w.CanHit(b));
        if (b != null) Step(b);
        if (charged) Advance();
        Console.WriteLine($"{(charged ? 1 : 0)} {hp1} {hp2} {t} {before} {next} {a.Health.Floor()} {b?.Health.Floor() ?? 0} " +
            $"{Mask(w => w.MarkedToRemove)} {Mask(w => w.Damage > 0)} {first.Damage.Floor()} {second.Damage.Floor()} " +
            $"{(state?.Attached == true ? 1 : 0)} {first.Origin.X.Floor() - contact.X.Floor()} {first.Origin.Y.Floor() - contact.Y.Floor()}");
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


class BladeState(NamedTuple):
    before_first: int
    before_second: int
    first_hp: int
    second_hp: int
    pending: int
    damage_enabled: int
    raw_first: int
    raw_second: int
    attached: int
    dx: int
    dy: int


class BladeCases:
    @classmethod
    def setUpClass(cls):
        from managed_clock_control import run_control
        directory = Path(cls.directory).resolve(strict=True)
        lines = run_control(directory, PROGRAM, [str(directory)], x3_enemies=True)
        cls.rows = {}
        for line in lines:
            charged, first, second, visit, *data = map(int, line.split())
            key = (charged, first, second, visit)
            if key in cls.rows:
                raise ValueError("Duplicate blade visit")
            cls.rows[key] = BladeState(*data)
        if len(cls.rows) != 32:
            raise ValueError("Incomplete blade trial")

    def test_two_ordinary_blades_are_spent_independently_of_receiver_survival(self):
        for a, b in ((12, 12), (1, 12), (12, 1), (31, 12), (12, 31), (31, 31)):
            hp = max(0, a - 9), max(0, b - 9)
            for t in (0, 1):
                r = self.rows[0, a, b, t]
                self.assertEqual((r.before_first, r.before_second), (3, 2) if not t else (0, 0))
                self.assertEqual((r.first_hp, r.second_hp), hp)
                self.assertEqual((r.pending, r.damage_enabled), (3, 0))

    def test_only_the_second_blade_stays_live_after_one_receiver(self):
        for hp in (12, 31):
            a, b = [self.rows[0, hp, 0, t] for t in (0, 1)]
            self.assertEqual((a.before_first, a.pending, a.damage_enabled), (3, 1, 2))
            self.assertEqual((b.before_first, b.pending, b.damage_enabled), (2, 3, 0))
            self.assertEqual((a.first_hp, b.first_hp), (hp - 9, max(0, hp - 18)))

    def test_the_held_disc_stays_active_after_survival_and_lethal_damage(self):
        for a, b in ((12, 12), (1, 12), (12, 1), (31, 12), (12, 31), (31, 31), (12, 0), (31, 0)):
            for t in (0, 1):
                r = self.rows[1, a, b, t]
                hp = max(0, a - 30), max(0, b - 30)
                self.assertEqual((r.first_hp, r.second_hp), (0, 0) if t else hp)
                self.assertEqual((r.pending, r.damage_enabled), (0, 1))
                self.assertEqual((r.raw_first, r.raw_second), (50, 0))
                self.assertEqual((r.attached, r.dx, r.dy), (1, 0, 0))
                if not t:
                    self.assertEqual((r.before_first, r.before_second), (1, int(bool(b))))


@unittest.skipUnless(CA, "Requires a trusted private ca446c28 Crablaster projection")
class BladeCA(BladeCases, unittest.TestCase):
    directory = CA


@unittest.skipUnless(B2, "Requires a trusted private b278f85d Crablaster projection")
class BladeB2(BladeCases, unittest.TestCase):
    directory = B2


if __name__ == "__main__":
    unittest.main()
