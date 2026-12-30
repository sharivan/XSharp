"""B167. b278f85d charged Parasitic Bomb reservations, movement, receiver order and release."""
import base64
import os
from pathlib import Path
from typing import NamedTuple
import unittest

import annotated_routines as asm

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
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.World;
using Bomb = XSharp.Engine.Entities.Weapons.X3ParasiticBombWeapon;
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
var data = Convert.FromBase64String(Console.ReadLine()!);
foreach (int group in new[] {0, 1, 2, 3, 4, 5})
foreach (int initial in new[] {12, 5, 6})
{
    if (group != 0 && initial != 12) continue;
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
    var sheets = Field<List<SpriteSheet>>("spriteSheets");
    var names = Field<Dictionary<string, int>>("spriteSheetsByName");
    var sheet = (SpriteSheet)Activator.CreateInstance(type.GetNestedType("Sheet", BindingFlags.NonPublic)!)!;
    var sequence = sheet.AddFrameSquence("Original");
    for (int i = 0; i < 49; ++i) sequence.AddFrame(new Box(0, 0, 32, 32), Box.EMPTY_BOX, 1, i == 0);
    names[BaseEngine.BombSheet] = sheets.Count;
    sheets.Add(sheet);
    var weapon = typeof(Bomb);
    actions[weapon.AssemblyQualifiedName!] = new(weapon) { Called = true };

    typeof(BaseEngine).GetField("bombProgram", instance)!.SetValue(engine, data);
    var fire = typeof(BaseEngine).GetMethod("FireBomb", instance)!.CreateDelegate<Func<Player, bool, bool>>(engine);
    const string id = BaseEngine.ParasiticBombWeaponId;
    engine.RegisterSpecialWeapon(new(id, "Parasitic Bomb", 7168, 256)
        { SourceGame = OriginalGame.X3, ChargeGame = OriginalGame.X3, ChargedShotCost = 0 },
        new(p => fire(p, false)) { ChargedFire = p => fire(p, true), ShotCost = (_, charged) => charged ? 0 : 256 });
    if (!engine.TryUnlockWeapon(id) || !engine.TrySelectWeapon(id))
        throw new InvalidOperationException("Selection failed");
    engine.Camera.LeftTop = (0, 144);
    var standing = (Player)Call("StandingPlayer", PlayerPhysicsProfile.MegaManX3, Keys.NONE)!;
    Call("Set", "player", engine.Entities.GetReferenceTo<Player>(standing));
    standing.PushKeys(Keys.NONE);
    standing.PushKeys(Keys.NONE);
    standing.GetType().GetMethod("Tick", instance)!.Invoke(standing, new object[] { Keys.NONE, true });
    if (!standing.Landed) throw new InvalidOperationException("Standing fixture");
    typeof(BaseEngine).GetProperty(nameof(BaseEngine.RNG))!.SetValue(engine, new RNG(11));
    engine.Player.Direction = Direction.LEFT;
    engine.EquipArmor(new ArmorLoadout { Arms = new ArmorPartEquipment(OriginalGame.X3) });
    engine.Player.Invincible = true;
    var p0 = engine.Player.Origin;
    static void Start(Sprite item)
    {
        item.CreateResources();
        item.NotifySpawn();
        item.PostSpawn();
    }
    static void Visit(Sprite item)
    {
        if (!item.Alive && item.Spawning) Start(item);
        item.PreThink();
        item.DoFrame();
        item.PostThink();
    }
    var player = engine.Player;
    player.RestoreNativeBusterCharge(new(140, 8, 1, 1, 4, 1, 1));
    player.PushKeys(Keys.SHOT);
    var clock = typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!;
    var fireInput = type.GetMethod("TickOnlyWeaponInput", BindingFlags.NonPublic | BindingFlags.Static)!;
    var output = new List<Bomb>();
    var ownership = engine.X3WeaponPool().Pool;
    int Slot(Bomb b) => ownership.TryGetOwnedSlot(b.Index, out var owned) ? owned.Address : 0;
    int mark = 0, cost = 0;
    void Admit(int time)
    {
        foreach (var b in engine.Entities.OfType<Bomb>().Where(b => !output.Contains(b)).OrderBy(b => b.Index))
        {
            b.CreateResources();
            b.NotifySpawn();
            var at = b.Origin - p0;
            b.PostSpawn();
            var after = b.Origin - p0;
            if (group == 2 && b.Cursor < 0)
                b.Origin = p0 + new Vector(-14, -4);
            output.Add(b);
            Console.WriteLine($"birth {group} {initial} {time} {Slot(b)} {at.X.Floor()} {at.Y.Floor()} " +
                $"{after.X.Floor()} {after.Y.Floor()}");
        }
    }
    Crablaster? first = null, next = null;
    void Record(Sprite source, Sprite attacker, FixedSingle value)
    {
        if (attacker is not Bomb b || value <= 0)
            throw new InvalidOperationException("Unexpected damage callback");
        mark = 1 + output.IndexOf(b);
        cost += value.Floor();
    }
    for (int t = 1; t <= 62; t++)
    {
        clock.SetValue(engine, (long)t);
        if (group != 1)
            fireInput.Invoke(null, new object[] {player, group == 5 && t >= 49 ? Keys.NONE : Keys.SHOT});
        else if (t == 1)
        {
            player.PushKeys(Keys.SHOT);
            for (int k = 0; k < 4; ++k)
                if (!engine.TryFireSelectedWeapon(player, true)) throw new InvalidOperationException("Admission");
        }
        if (t == 2)
        {
            var at = p0 + new Vector(-83, -4);
            first = (Crablaster)Call("SpawnCrablaster", at, false)!;
            next = (Crablaster)Call("SpawnCrablaster", at, false)!;
            first.Health = initial;
            next.Health = 12;
            first.TakeDamageEvent += Record;
            next.TakeDamageEvent += Record;
        }
        Admit(t);
        if (group is 3 or 4 && t == 47)
        {
            var probe = output.Single(b => Slot(b) == 0x11D8);
            probe.Origin = p0 + new Vector(group == 3 ? -67 : -68, -4);
            probe.Velocity = new Vector(-4, 0);
        }
        foreach (var b in output.Where(b => b.Alive && !b.MarkedToRemove).OrderBy(Slot))
            Visit(b);
        Admit(t);
        string Describe(Bomb b)
        {
            var mode = weapon.GetField("mode", instance)!.GetValue(b);
            var target = (EntityReference<Enemy>?)weapon.GetField("target", instance)!.GetValue(b);
            return $"{Slot(b):X}/{mode}/{(b.Origin.X-p0.X).Floor()}/{(b.Origin.Y-p0.Y).Floor()}/{b.Damage.Floor()}/{(target?.Target == first && first != null ? 1 : target?.Target == next && next != null ? 2 : 0)}";
        }
        var pre = string.Join(" ", output.Where(b => b.Alive && !b.MarkedToRemove).Select(Describe));
        mark = cost = 0;
        if (first is { Alive:true, MarkedToRemove:false } && first.Health > 0) Visit(first);
        if (next is { Alive:true, MarkedToRemove:false } && next.Health > 0) Visit(next);
        Console.WriteLine($"{group} {initial} {t} {engine.GetWeaponEnergy(id)} {first?.Health.Floor() ?? 0} {next?.Health.Floor() ?? 0} {mark} {cost} {pre}");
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


class Weapon(NamedTuple):
    mode: str
    dx: int
    dy: int
    damage: int
    target: int


class Sample(NamedTuple):
    energy: int
    left: int
    right: int
    index: int
    amount: int
    active: dict[int, Weapon]


W, SECOND, BEE, LATER = 0x10D8, 0x1118, 0x11D8, 0x1218


@unittest.skipUnless(B2 and os.environ.get("XSHARP_TEST_ROM_X3"), "Requires private B2 receiver build and X3 USA")
class BeeManaged(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        from managed_clock_control import run_control

        directory = Path(B2).resolve(strict=True)
        image = asm.load_game("X3")
        data = asm.read(image, 0x3F8459, 240) + asm.read(image, 0x06E10E, 256)
        lines = run_control(directory, PROGRAM, [str(directory), base64.b64encode(data).decode()], x3_enemies=True)
        cls.rows = {}
        cls.births = {}
        for line in lines:
            fields = line.split()
            if fields[0] == "birth":
                group, hp, t, slot, *at = map(int, fields[1:])
                key = (group, hp, slot)
                if key in cls.births:
                    raise ValueError("Unexpected reuse")
                cls.births[key] = t, *at
                continue
            group, hp, t, *summary = map(int, fields[:8])
            active = {}
            for part in fields[8:]:
                address, mode, *details = part.split("/")
                slot = int(address, 16)
                if slot in active:
                    raise ValueError("Duplicate weapon slot")
                active[slot] = Weapon(mode, *map(int, details))
            key = (group, hp, t)
            if key in cls.rows:
                raise ValueError("Duplicate visit")
            cls.rows[key] = Sample(*summary, active)
        if (len(cls.births), len(cls.rows)) != (48, 496):
            raise ValueError("Incomplete cursor and bee controls")

    def first(self, group, slot, mode, target):
        return next(t for t in range(1, 63) if (part := self.rows[group, 12, t].active.get(slot)) and
                    (part.mode, part.target) == (mode, target))

    def test_cursor_admission_and_first_post_spawn(self):
        for group in (0, 1):
            for k, (x, y) in enumerate(((-16, -20), (-16, 20), (16, -20), (16, 20))):
                slot = W + 64 * k
                t = 1 if group else k + 1
                self.assertEqual(self.births[group, 12, slot], (t, x, y, 0, 0))
                self.assertEqual(self.rows[group, 12, t].active[slot], Weapon("Cursor", 0, 0, 0, 0))
            self.assertEqual(self.first(group, W, "Cursor", 1), 5)
            self.assertEqual(self.first(group, SECOND, "Cursor", 2), 5 if group else 6)
            self.assertEqual(self.first(group, W, "Lock", 1), 17)
            self.assertEqual(self.first(group, SECOND, "Lock", 2), 19 if group else 20)
            for slot, birth, energy in ((BEE, 33, 6912), (LATER, 35 if group else 36, 6656)):
                self.assertEqual(self.births[group, 12, slot], (birth, -14, -4, -17, -2))
                self.assertEqual(self.rows[group, 12, birth - 1].energy, energy + 256)
                self.assertEqual(self.rows[group, 12, birth].energy, energy)
                self.assertEqual(self.first(group, slot, "Pursuit", 0), birth + 9)

    def test_damage_and_second_receiver(self):
        for hp, first, final in ((12, (7, 12), (2, 12)), (5, (0, 12), (0, 7)), (6, (1, 12), (0, 12))):
            for t in range(2, 63):
                row = self.rows[0, hp, t]
                self.assertEqual((row.left, row.right), (hp, 12) if t < 49 else first if t < 52 else final)
                self.assertEqual((row.index, row.amount), {49: (5, 5), 52: (6, 5)}.get(t, (0, 0)))
                if t in (49, 52):
                    self.assertEqual(row.active[BEE if t == 49 else LATER], Weapon("Armed", -70, -2, 5, 0))

    def test_batch_muzzle_and_gate_order_are_distinct(self):
        for group, contacts in ((0, [49, 52]), (1, [49, 51]), (2, [50, 53]), (3, [47, 52]), (4, [47, 52])):
            self.assertEqual([t for t in range(1, 63) if self.rows[group, 12, t].amount], contacts)
        for t, slot in ((33, BEE), (36, LATER)):
            self.assertEqual(self.rows[2, 12, t].active[slot], Weapon("Bee", -14, -4, 0, 0))
        for group, dx in ((3, -71), (4, -72)):
            self.assertEqual(self.rows[group, 12, 47].active[BEE], Weapon("Armed", dx, -4, 5, 0))

    def test_release_on_first_eligible_visit(self):
        for t in range(1, 49):
            self.assertEqual(self.rows[5, 12, t], self.rows[0, 12, t])
        for t in range(49, 63):
            self.assertEqual(self.rows[5, 12, t], Sample(6656, 12, 12, 0, 0, {}))


if __name__ == "__main__":
    unittest.main()
