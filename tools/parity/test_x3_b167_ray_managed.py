"""B167. Matched Crablaster pairs at the charged cast, release and first two ray timings."""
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
foreach (int birth in new[] {1, 36, 37, 38, 69, 71, 8})
foreach (int variant in new[] { 0, 1, 2, 3 })
foreach ((int hp1,int hp2) in new[] {(12,12),(1,12),(12,1)})
{
    if (variant != 0 && (birth != 1 || hp1 != 12 || hp2 != 12)) continue;
    bool charged = birth != 8;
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
    for (int i = 0; i < 32; ++i) sequence.AddFrame(new Box(0, 0, 32, 32), Box.EMPTY_BOX, 1, i == 0);
    names[BaseEngine.RaySplasherSheet] = sheets.Count;
    sheets.Add(sheet);
    var weapon = typeof(X3RaySplasherWeapon);
    actions[weapon.AssemblyQualifiedName!] = new(weapon) { Called = true };
    using var stream = new MemoryStream(data);
    typeof(BaseEngine).GetProperty(nameof(BaseEngine.RayProgram), instance)!.SetValue(engine, new X3RayProgram(stream));
    var fire = typeof(BaseEngine).GetMethod("FireRaySplasher", instance)!.CreateDelegate<Func<Player, bool, bool>>(engine);
    const string id = BaseEngine.RaySplasherWeaponId;
    engine.RegisterSpecialWeapon(new(id, "Ray Splasher", 7168, 256)
        { SourceGame = OriginalGame.X3, ChargeGame = OriginalGame.X3, ChargedShotCost = 640 },
        new(p => fire(p, false)) { ChargedFire = p => fire(p, true) });
    if (!engine.TryUnlockWeapon(id) || !engine.TrySelectWeapon(id))
        throw new InvalidOperationException("Selection failed");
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
    engine.Player.Direction = Direction.LEFT;
    engine.EquipArmor(new ArmorLoadout { Arms = new ArmorPartEquipment(OriginalGame.X3) });
    engine.Player.Invincible = true;
    if (!engine.TryFireSelectedWeapon(engine.Player, charged)) throw new InvalidOperationException("No Ray Splasher");
    var parts = new List<X3RaySplasherWeapon>();
    void Admit()
    {
        while (true)
        {
            var shot = engine.Entities.OfType<X3RaySplasherWeapon>()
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
    for (int t = 2; t <= birth; ++t) Advance();
    var p0 = engine.Player.Origin.RoundToFloor();
    var at = p0 + (birth switch
    {
        8 => new Vector(-30, -1),
        69 => new Vector(2, -79),
        71 => new Vector(-22, -56),
        _ => new Vector(2, -44)
    });
    if ((variant & 1) != 0) parts[0].Origin = at;
    if ((variant & 2) != 0) parts[0].Damage = 1;
    var a = (Crablaster)Call("SpawnCrablaster", at, false)!;
    var b = (Crablaster)Call("SpawnCrablaster", at, false)!;
    if (!a.OwnsWeaponCollisionPass || !b.OwnsWeaponCollisionPass)
        throw new InvalidOperationException("Missing receiver scan");
    a.Health = hp1;
    b.Health = hp2;
    void Step(Crablaster body)
    {
        if (body.Health <= 0) return;
        body.PreThink();
        body.DoFrame();
        body.PostThink();
    }
    int Mask(Func<X3RaySplasherWeapon, bool> test)
    {
        int mask = 0;
        for (int k = 0; k < parts.Count; k++) if (test(parts[k])) mask |= 1 << k;
        return mask;
    }

    int first = -1, second = -1;
    void Report(Sprite source, Sprite attacker, FixedSingle amount)
    {
        if (attacker is not X3RaySplasherWeapon w || amount <= 0)
            throw new InvalidOperationException("Unexpected damage");
        int index = parts.IndexOf(w);
        if (index < 0) throw new InvalidOperationException("Unknown weapon");
        if (source == a && first < 0) first = index;
        else if (source == b && second < 0) second = index;
        else throw new InvalidOperationException("Duplicate event");
    }
    a.TakeDamageEvent += Report;
    b.TakeDamageEvent += Report;
    var pool = engine.X3WeaponPool().Pool;
    for (int i = 0; i < parts.Count; i++)
    {
        if (!pool.TryGetOwnedSlot(parts[i].Index, out var slot) || slot.Address != 0x10D8 + i * 64)
            throw new InvalidOperationException("Unexpected slot order");
    }
    for (int t = 0; t <= 1; ++t)
    {
        if (t > 0) Advance();
        first = second = -1;
        int before = Mask(w => w.CanHit(a));
        int dx = (parts[0].Origin.X - p0.X).Floor(), dy = (parts[0].Origin.Y - p0.Y).Floor();
        var ray = parts.Count == 2 ? parts[1].Origin - p0 : new Vector(0, 0);
        Step(a);
        int next = Mask(w => w.CanHit(b));
        Step(b);
        Console.WriteLine($"{variant} {birth} {hp1} {hp2} {t} {before} {next} {a.Health.Floor()} {b.Health.Floor()} " +
            $"{Mask(w => w.MarkedToRemove)} {Mask(w => w.Damage > 0)} {parts.Count} {dx} {dy} {first} {second} {ray.X.Floor()} {ray.Y.Floor()}");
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
    first_mask: int
    next_mask: int
    left: int
    right: int
    retiring: int
    active: int
    parts: int
    x: int
    y: int
    first: int
    second: int
    ray_x: int
    ray_y: int


@unittest.skipUnless(B2 and os.environ.get("XSHARP_TEST_ROM_X3"), "Requires private B2 receiver build and X3 USA")
class RayManaged(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        from managed_clock_control import run_control

        directory = Path(B2).resolve(strict=True)
        image = asm.load_game("X3")
        # The four logic fields read by X3RayProgram. Omit the package's graphics prefix.
        fields = ((0x3F8982, 182), (0x06B9C8, 24), (0x06E18E, 128), (0x3FD26A, 79))
        data = b"".join(asm.read(image, a, n) for a, n in fields)
        lines = run_control(directory, PROGRAM, [str(directory), base64.b64encode(data).decode()], x3_enemies=True)
        cls.rows = {}
        for line in lines:
            control, first, a, b, age, *rest = map(int, line.split())
            key = (control, first, a, b, age)
            if key in cls.rows:
                raise ValueError("Duplicate visit")
            cls.rows[key] = Visit(*rest)
        if len(cls.rows) != 48:
            raise ValueError("Incomplete Ray Splasher matrix")

    def test_origin_and_damage_are_independent_requirements_during_the_cast(self):
        for variant in range(4):
            r = self.rows[variant, 1, 12, 12, 0]
            self.assertEqual((r.x, r.y), (2, -44) if variant & 1 else (-17, -2))
            if variant == 3:
                self.assertEqual((r.first_mask, r.next_mask, r.left, r.right, r.retiring, r.active, r.first),
                                 (1, 0, 3, 12, 1, 0, 0))
            else:
                self.assertEqual((r.first_mask, r.next_mask, r.left, r.right, r.retiring, r.active, r.first),
                                 (0, 0, 12, 12, 0, int(variant == 2), -1))
            self.assertEqual(r.second, -1)
        for a, b in ((12, 12), (1, 12), (12, 1)):
            for t in (1, 36):
                r = self.rows[0, t, a, b, 0]
                self.assertEqual((r.x, r.y, r.first_mask, r.left, r.right, r.active), (-17, -2, 0, a, b, 0))
            self.assertEqual(self.rows[0, 36, a, b, 1], self.rows[0, 37, a, b, 0])

    def test_fresh_receivers_at_release_or_alone_in_the_ray_path(self):
        for a, b in ((12, 12), (1, 12), (12, 1)):
            for t in (37, 38, 8, 71):
                r = self.rows[0, t, a, b, 0]
                ray = t in (8, 71)
                if ray:
                    self.assertEqual((r.ray_x, r.ray_y), (-14, -4) if t == 8 else (-21, -57))
                else:
                    self.assertEqual((r.x, r.y), (2, -44 if t == 37 else -47))
                self.assertEqual((r.parts, r.first_mask, r.next_mask, r.first, r.second),
                                 (2, 2, 0, 1, -1) if ray else (1, 1, 0, 0, -1))
                self.assertEqual((r.left, r.right), (max(0, a - (5 if ray else 9)), b))
                self.assertEqual(r.retiring, int(not ray))
                follow = self.rows[0, t, a, b, 1]
                self.assertEqual((follow.left, follow.right, follow.first, follow.second), (r.left, b, -1, -1))

    def test_second_hit_uses_a_different_slot_even_after_a_kill(self):
        for a, b in ((12, 12), (1, 12), (12, 1)):
            r = self.rows[0, 69, a, b, 0]
            self.assertEqual((r.x, r.y, r.ray_x, r.ray_y), (2, -79, 2, -79))
            self.assertEqual((r.parts, r.first_mask, r.next_mask, r.first, r.second), (2, 3, 2, 0, 1))
            self.assertEqual((r.retiring, r.active, r.left, r.right), (1, 0, max(0, a - 9), max(0, b - 5)))
            follow = self.rows[0, 69, a, b, 1]
            self.assertEqual((follow.left, follow.right, follow.first, follow.second), (r.left, r.right, -1, -1))
