"""B167. b278f85d Parasitic Bomb on linked Earth Commander parts and ordinary pairs."""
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
foreach (int start in new[] {2481, 2440, 2482, 2483, 0, -1, -2})
foreach (int variant in new[] {0, 1, 15, -1})
{
    if (start > 2481 && variant != 0 || start == 0 && variant < 0 || start < 0 && variant != 0)
        continue;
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
    engine.Player.Origin = (128, 112);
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
    foreach (var kind in new[] { typeof(EarthCommander), typeof(EarthCommanderRotor),
                                 typeof(EarthCommanderArc), typeof(EarthCommanderFragment) })
        actions[kind.AssemblyQualifiedName!] = new PrecacheAction(kind) { Called = true };
    var group = (SpriteSheet)Activator.CreateInstance(type.GetNestedType("Sheet", BindingFlags.NonPublic)!)!;
    XSharp.Enemies.Common.EnemyDefinition.AddSequences(group, EarthCommander.Data);
    names[EarthCommander.Data.Key] = sheets.Count;
    sheets.Add(group);
    if (start == -2) engine.Player.Direction = Direction.RIGHT;
    if (!engine.TryFireSelectedWeapon(engine.Player, false)) throw new InvalidOperationException("No bomb");
    var shot = engine.Entities.OfType<Bomb>().Single();
    Start(shot);
    if (!engine.X3WeaponPool().Pool.TryGetOwnedSlot(shot.Index, out var slot) || slot.Address != 0x10D8)
        throw new InvalidOperationException("Unexpected weapon slot");
    void Next() => Call("AdvanceDepartureParts", (object)new Weapon[] {shot});
    static void OmitDrops(Enemy target)
    {
        target.SmallHealthDropOdd = target.SmallAmmoDropOdd = target.BigHealthDropOdd =
            target.BigAmmoDropOdd = target.LifeUpDropOdd = 0;
        target.NothingDropOdd = 1;
    }
    int receiver = 0, amount = 0;
    void Record(Sprite source, Sprite attacker, FixedSingle value)
    {
        if (attacker != shot || value <= 0 || receiver != 0)
            throw new InvalidOperationException("Unexpected damage callback");
        receiver = source is EarthCommanderRotor ? 4 : 1;
        amount = value.Floor();
    }
    if (start < 0)
    {
        var path = new List<int>();
        for (int t = 1; t <= 4; t++)
        {
            if (t > 1) Next();
            if (t == 2) shot.Reflect();
            path.Add((shot.Origin.X - p0.X).Floor());
            path.Add((shot.Origin.Y - p0.Y).Floor());
        }
        Console.WriteLine($"mirror {start} {string.Join(" ", path)} {shot.Damage.Floor()}");
        continue;
    }
    if (start == 0)
    {
        var left = (Crablaster)Call("SpawnCrablaster", shot.Origin, false)!;
        var right = (Crablaster)Call("SpawnCrablaster", shot.Origin, false)!;
        if (!left.OwnsWeaponCollisionPass || !right.OwnsWeaponCollisionPass)
            throw new InvalidOperationException("Receiver pass");
        left.Health = variant == 1 ? 2 : 12;
        right.Health = variant == 15 ? 2 : 12;
        OmitDrops(left);
        OmitDrops(right);
        left.TakeDamageEvent += Record;
        right.TakeDamageEvent += Record;
        Next();
        int before = shot.CanHit(left) ? 1 : 0;
        Visit(left);
        int after = shot.CanHit(right) ? 1 : 0;
        Visit(right);
        Console.WriteLine($"crab {variant} {before} {after} {left.Health.Floor()} {right.Health.Floor()} {amount} " +
            $"{(shot.MarkedToRemove ? 1 : 0)}");
        continue;
    }
    if (variant != -1)
    {
        byte[] reservation = new byte[0x2000];
        reservation[0x0D18] = 1;
        CameraEventSpawner.X3EnemySlots.Pool.ImportInitialState(reservation);
    }
    EarthCommander Add(int x, int y)
    {
        var body = engine.Entities.Create<EarthCommander>(new
        {
            Origin = p0 + new Vector(x - 2495, y - 1439), SpawnOnCameraColumn = true,
        }).Target;
        if (!CameraEventSpawner.TryReserveX3Enemy(body)) throw new InvalidOperationException("No enemy slot");
        body.Spawn();
        return body;
    }
    var bodies = start switch
    {
        2482 => new[] {Add(2481, 1435), Add(2482, 1434)},
        2483 => new[] {Add(2482, 1434), Add(2481, 1435)},
        _ => new[] {Add(start, 1435)}
    };
    int expected = start == 2440 ? 7 : 4;
    for (int t = 1; t <= expected + 1; t++)
    {
        if (t > 1) Next();
        var rotors = engine.Entities.OfType<EarthCommanderRotor>().OrderBy(r => r.CameraEventSlotAddress).ToArray();
        if (variant > 0 && t == expected + 1) shot.Damage = variant;
        int active = 0, eligible = 0;
        void Receiver(Enemy target, int bit)
        {
            if (target.MarkedToRemove || !engine.CanUpdateGameplayEntity(target)) return;
            active |= bit;
            OmitDrops(target);
            if (target.Alive && shot.CanHit(target)) eligible |= bit;
            target.TakeDamageEvent += Record;
            Visit(target);
            target.TakeDamageEvent -= Record;
        }
        if (t > 1)
        {
            for (int j = 0; j < rotors.Length; j++) Receiver(rotors[j], 4 << j);
            for (int j = 0; j < bodies.Length; j++) Receiver(bodies[j], 1 << j);
        }
        if (t < expected - 1) continue;
        string Describe(Enemy e) =>
            $"{e.CameraEventSlotAddress}/{e.Health.Floor()}/{(e.Origin.X - p0.X).Floor()}/{(e.Origin.Y - p0.Y).Floor()}/" +
            $"{(e.IsParasitized ? 1 : 0)}/{(e.MarkedToRemove ? 1 : 0)}";
        Console.WriteLine($"earth {start} {variant} {t} {active} {eligible} {receiver} {amount} " +
            $"{shot.NativeWeaponIndex} {shot.Damage.Floor()} {(shot.Origin.X - p0.X).Floor()} {(shot.Origin.Y - p0.Y).Floor()} " +
            $"{(shot.MarkedToRemove ? 1 : 0)} {string.Join(" ", bodies.Select(Describe))} {string.Join(" ", rotors.Select(Describe))}");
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


class Actor(NamedTuple):
    slot: int
    hp: int
    dx: int
    dy: int
    linked: int
    retiring: int


class Visit(NamedTuple):
    active: int
    eligible: int
    receiver: int
    amount: int
    column: int
    damage: int
    dx: int
    dy: int
    retiring: int
    actors: tuple[Actor, ...]


@unittest.skipUnless(B2 and os.environ.get("XSHARP_TEST_ROM_X3"), "Requires private B2 receiver build and X3 USA")
class BombManaged(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        from managed_clock_control import run_control

        directory = Path(B2).resolve(strict=True)
        image = asm.load_game("X3")
        data = asm.read(image, 0x3F8459, 240) + asm.read(image, 0x06E10E, 256)
        lines = run_control(directory, PROGRAM, [str(directory), base64.b64encode(data).decode()], x3_enemies=True)
        cls.rows = {}
        cls.extras = {}
        for line in lines:
            name, *fields = line.split()
            if name != "earth":
                key = name, int(fields[0])
                if key in cls.extras:
                    raise ValueError("Duplicate control")
                cls.extras[key] = tuple(map(int, fields[1:]))
                continue
            start, control, t, *rest = map(int, fields[:12])
            key = (start, control, t)
            if key in cls.rows:
                raise ValueError("Duplicate visit")
            actors = tuple(Actor(*map(int, s.split("/"))) for s in fields[12:])
            cls.rows[key] = Visit(*rest, actors)
        if (len(cls.rows), len(cls.extras)) != (30, 5):
            raise ValueError("Incomplete Parasitic Bomb matrix")

    def test_body_or_rotor_can_be_captured_but_the_other_keeps_all_hp(self):
        for start, t, at, linked, active in (
            (2481, 4, (-14, -6), (1, 0), 4),
            (2440, 7, (-55, -8), (0, 1), 1),
        ):
            for step in (t - 1, t, t + 1):
                stock = self.rows[start, 0, step]
                early = self.rows[start, -1, step]
                self.assertEqual(early.actors[0].slot, 0x0D18)
                self.assertEqual(early._replace(actors=(early.actors[0]._replace(slot=0x0D58), early.actors[1])), stock)
                self.assertEqual(tuple(a.slot for a in stock.actors), (0x0D58, 0x1318))
                self.assertEqual(tuple(a.hp for a in stock.actors), (5, 12))
                self.assertEqual((stock.amount, stock.retiring), (0, 0))
                if step < t:
                    self.assertEqual((stock.column, stock.damage), (8, 16))
                    continue
                self.assertEqual(tuple(a.linked for a in stock.actors), linked)
                self.assertEqual((stock.column, stock.damage, stock.dx, stock.dy), (30, 0, *at))
                if step > t:
                    self.assertEqual((stock.active, stock.eligible), (active, 0))
            if start == 2440:
                # The rotor is captured before the body moves. The later copy moves only the rotor.
                self.assertEqual(self.rows[start, 0, t].actors[1].dy, -9)

    def test_enabling_contact_changes_the_debit_and_cleanup(self):
        for start, t, hit in ((2481, 4, 4), (2440, 7, 1)):
            for amount in (1, 15):
                for step in (t - 1, t):
                    self.assertEqual(self.rows[start, amount, step], self.rows[start, 0, step])
                visit = self.rows[start, amount, t + 1]
                self.assertEqual((visit.active, visit.eligible, visit.receiver, visit.amount), (hit, hit, hit, 15))
                self.assertEqual((visit.retiring, visit.damage), (1, 0))
                self.assertEqual([a.linked for a in visit.actors], [0, 0])
                self.assertEqual([a.hp for a in visit.actors], [0, 0 if hit == 4 else 12])
                self.assertEqual(visit.actors[0].retiring, int(hit == 4))

    def test_first_of_two_bodies_owns_the_only_link(self):
        for start, at in ((2482, (-14, -6)), (2483, (-13, -7))):
            capture = self.rows[start, 0, 4]
            self.assertEqual([a.slot for a in capture.actors], [0x0D58, 0x0D98, 0x1318, 0x1358])
            self.assertEqual([a.linked for a in capture.actors], [1, 0, 0, 0])
            self.assertEqual((capture.dx, capture.dy), at)
            later = self.rows[start, 0, 5]
            self.assertEqual((later.active, later.eligible, later.amount), (14, 0, 0))
            self.assertEqual([a.hp for a in later.actors], [5, 5, 12, 12])

    def test_ordinary_pairs_and_direct_reflect(self):
        for variant, hp in ((0, (10, 12)), (1, (0, 12)), (15, (10, 2))):
            self.assertEqual(self.extras["crab", variant], (1, 0, *hp, 2, 1))
        for side, sign in ((-1, -1), (-2, 1)):
            path = tuple(x for dx in (14, 17, 14, 11) for x in (sign * dx, -4))
            self.assertEqual(self.extras["mirror", side], (*path, 0))


if __name__ == "__main__":
    unittest.main()
