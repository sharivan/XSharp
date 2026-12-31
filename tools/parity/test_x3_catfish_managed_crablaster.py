"""P04. Tornado Fang in Catfish, with a shared headless Crablaster host."""
from collections import Counter
import os
from pathlib import Path
import unittest

import annotated_routines as asm
from native_probe import Probe
from native_x3_catfish_tasks import Trace, WAIT, restore
from native_x3_frost_post import catfish
from test_x3_catfish_managed_arm import ROOT, TORNADO, keys, load_scene, position, speed, word
from test_x3_catfish_managed_fang_admission import header, observed
from test_x3_crablaster_drill import BODY, CHILDREN


BIN = os.environ.get("XSHARP_TEST_X3_CRAB_MANAGED")
SECOND, THIRD = 0x0E18, 0x0D98
START, END = 1341, 1650


def entry(image, scene):
    p = Probe(image, db=6, d=0x09D8)
    p._ram.update(catfish(image))
    r = scene.sample(START - 1)
    head, cells = header(p, scene, START, 144)
    if r[BODY + 10] != 17 or r[BODY + 55] != 8:
        raise ValueError("Expected the first volley with eight ticks left")
    other = scene.sample(1364)
    if other[SECOND + 10] != 17 or other[SECOND + 1]:
        raise ValueError("Expected the second reservation before its first dispatch")
    for data, address in ((r, BODY), (other, SECOND)):
        if word(data, address + 8) != 1168 or data[address + 4]:
            raise ValueError("Unexpected receiver placement")
    bodies = [word(r, BODY + 5) - 1760, r[BODY + 7], word(other, SECOND + 5) - 1760, other[SECOND + 7]]
    # The two ascending sparks reach the terrain just above the camera top.
    p.put(0x09E0, word(r, 0x09E0) - 32, 2)
    upper = []
    for y in (-128, -112):
        for x in range(16, 753, 16):
            delta = x - 144
            step = max(-128, min(112, delta))
            p.put(0x09DD, word(r, 0x09DD) + delta - step, 2)
            p.put(0x0A01, step)
            p.put(0x0A02, y)
            p.run(0x04BE53)
            upper.append(p.a & 63)
    return head + [r[0x09FF]] + bodies + upper + cells


def events(scene, start, end, buttons):
    """External projectile reservations and free-slot fractions only."""
    foreign = set()
    for t in range(start, end + 1):
        r = scene.sample(t - 1)
        row = [buttons(scene.pad(t))]
        for slot in CHILDREN:
            unavailable = r[slot] and r[slot + 10] != 9
            if t != start and bool(unavailable) == (slot in foreign):
                row.append(-2)
            elif unavailable:
                foreign.add(slot)
                row.append(-1)
            else:
                if r[slot]:
                    raise ValueError("Unexpected direct slot transfer")
                foreign.discard(slot)
                row.append(r[slot + 4] | (r[slot + 7] << 8))
        yield row


def controls(image, scene):
    first = entry(image, scene)
    rows = list(events(scene, START, END, keys))
    for mode, last in ((0, END), (1, 1516), (2, 1423)):
        values = [*first, mode]
        for t, row in enumerate(rows[:last - START + 1], START):
            if mode == 2 and t == 1422:
                row = [keys(scene.pad(t) & ~0x8000), *row[1:]]
            values.extend(row)
        yield " ".join(map(str, values))


def without_jump(image, scene):
    """One changed P1 edge from observation 1421, then the next original input."""
    p = restore(image, scene.sample(1421))
    for t in (1422, 1423):
        p.trace = Trace(p)
        p.resume(scene.pad(t) & (~0x8000 if t == 1422 else 0xFFFF), WAIT)
        p.trace = []
        p.run(0x9987, stop=(WAIT,), limit=70000)
        yield bytes(p.byte(i) for i in range(8192))


PROGRAM = r"""
using XSharp.Enemies.X3;
using System.Reflection;
using System.Runtime.Loader;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Games;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Engine.World;
using XSharp.Engine.Levels;
using XSharp.Math.Fixed;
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
string? line;
while ((line = Console.ReadLine()) != null)
{
    int[] v = Array.ConvertAll(line.Split(' '), int.Parse);
    using var suite = (IDisposable)Activator.CreateInstance(type)!;
    var engine = (BaseEngine)type.GetField("engine", instance)!.GetValue(suite)!;
    engine.PlayerProfile = PlayerProfile.X3;
    engine.UpdatePlayerPhysicsBeforeActors = true;
    bool full = v[0] == 1;
    if (full)
    {
        typeof(BaseEngine).GetProperty("World")!.SetValue(engine, new World(3, 5));
        typeof(BaseEngine).GetField("partition", instance)!.SetValue(
            engine, new Partition<Entity>(new Box(0, 0, 1280, 768), 3, 5));
    }
    engine.Camera.Size = (256, 224);
    T Get<T>(string key) => (T)typeof(BaseEngine).GetField(key, instance)!.GetValue(engine)!;
    var sheets = Get<List<SpriteSheet>>("spriteSheets");
    var names = Get<Dictionary<string, int>>("spriteSheetsByName");
    sheets[names["X"]].AddFrameSquence("Shooting").AddFrame(new Box(0, 0, 32, 34), Consts.HITBOX, 6, true);
    var player = (Player)type.GetMethod("PrepareCrablasterHost", instance)!.Invoke(suite, null)!;
    player.ApplyConsolePhysics(engine.PlayerPhysics);
    engine.EquipArmor(ArmorParts.Arms, new(OriginalGame.X3));
    engine.TrySetWeaponEnergy(BaseEngine.TornadoFangWeaponId, v[8]);
    if (full && !engine.TrySelectWeapon(null!)) throw new InvalidOperationException("Expected Buster");
    var tick = player.GetType().GetMethod("Tick", instance)!;
    var effects = sheets[names["X Effects"]];
    foreach (var key in new[] { "DashSmokeEffect", "DashSparkEffect", "PreDashSparkEffect" })
        effects.AddFrameSquence(key).AddFrame(new Box(0, 0, 8, 8), Box.EMPTY_BOX, 1, false);

    void Call(string name) => player.GetType().GetMethod(name, instance)!.Invoke(player, null);
    Call("ClearFloorContact");
    player.Origin = new Vector(FixedSingle.FromPixelsAndSubPixels(v[45] + v[2], (byte)v[3]),
                               FixedSingle.FromPixelsAndSubPixels(256 + v[4], (byte)v[5]));
    int j = 18;
    var ram = new byte[8192];
    foreach (int slot in new[] { 0x10D8, 0x1118, 0x1158 })
        foreach (int offset in new[] { 4, 7, 0x13, 0x14, 0x15, 0x1A, 0x1B, 0x1C, 0x1D })
            ram[slot + offset] = (byte)v[j++];
    engine.UseOriginalObjectSlots = true;
    var poolController = typeof(SnesObjectPoolController);
    Get<Dictionary<string, PrecacheAction>>("precacheActions")[poolController.AssemblyQualifiedName!] =
        new PrecacheAction(poolController) { Called = true };
    engine.X3WeaponPool().Pool.ImportInitialState(ram);
    player.Health = v[46];
    player.CheckTouchingEntities = true;
    Get<Dictionary<string, int>>("precachedSoundsByName")["X Hurt"] = 0;
    typeof(BaseEngine).GetProperty(nameof(BaseEngine.RNG))!.SetValue(engine, new RNG(1));
    j += 6;
    int returnX = full ? v[j++] : 0, returnY = full ? v[j++] : 0;
    var enemyPool = SnesObjectPoolController.X3EnemyProjectiles(engine).Pool;
    var external = new bool[8];
    void ReserveOthers(int offset)
    {
        bool reload = false;
        for (int index = 0; index < 8; ++index)
        {
            int slot = 0x1318 + index * 64, owner = 2000 + index, signal = v[offset + index];
            ram[slot] = 1;
            if (signal == -2) continue;
            if (signal == -1)
            {
                if (!enemyPool.TryAllocateAt(owner, index, out _))
                    throw new InvalidOperationException("Unavailable external projectile slot");
                external[index] = true;
                continue;
            }
            if (external[index]) enemyPool.ReleaseController(owner);
            external[index] = false;
            ram[slot] = 0;
            ram[slot + 4] = (byte)signal;
            ram[slot + 7] = (byte)(signal >> 8);
            reload = true;
        }
        if (reload) enemyPool.RestoreVacantRecords(ram);
    }
    for (int y = 96; y <= 320; y += 16)
        for (int x = 16; x <= (full ? 1152 : 752); x += 16)
        {
            var cell = (CollisionData)v[j++];
            if ((int)cell != 0) engine.World.ForegroundLayout.AddMap((x, y), cell);
        }
    Call("ConfirmFloorContact");
    if (!player.Landed) throw new InvalidOperationException("Missing support");
    player.Velocity = Vector.NULL_VECTOR;
    player.Direction = v[6] != 0 ? Direction.RIGHT : Direction.LEFT;
    player.GetType().GetProperty("WalkingResumeUpdates", instance)!.SetValue(player, v[7]);
    player.RestoreNativeBusterCharge(new((byte)v[10], (byte)v[11], (byte)v[12], (byte)v[13],
                                        (byte)v[14], (byte)v[15], (byte)v[16], (byte)v[17]));
    player.PushKeys((Keys)v[9]);
    engine.Camera.NoConstraints = true;
    engine.Camera.LeftTop = (player.Origin.X.Floor() - 128, 128);
    var start = player.Origin;
    int clock = v[1];
    void Advance(Entity shot)
    {
        shot.PreThink();
        shot.DoFrame();
        shot.PostThink();
    }
    Crablaster MakeBody(int x, int fraction, int xPart = 0)
    {
        var origin = new Vector(FixedSingle.FromPixelsAndSubPixels(x, (byte)xPart),
                                FixedSingle.FromPixelsAndSubPixels(272, (byte)fraction));
        var c = (Crablaster)type.GetMethod("SpawnCrablaster", instance)!.Invoke(suite,
            new object[] { origin, false })!;
        c.KillOnOffscreen = true;
        c.SmallHealthDropOdd = c.SmallAmmoDropOdd = 0;
        return c;
    }
    var bodies = new List<Crablaster>();
    if (!full)
    {
        bodies.Add(MakeBody(v[47], v[48]));
        for (int warm = 0; warm < 40; warm++) Advance(bodies[0]);
    }
    var scanner = new CameraEventScanner();
    scanner.Reset((ushort)(player.Origin.X.Floor() - 128), 128);
    int mode = v[j++];
    for (int i = j; i < v.Length; i += 9)
    {
        int t = v[0] + (i - j) / 9;
        ReserveOthers(i + 1);
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!.SetValue(engine, (long)(clock + 1));
        engine.Camera.LeftTop = (player.Origin.X.Floor() - 128, 128);
        engine.BeginEntityUpdateFrame();
        player.AlignX3LogicClock((byte)++clock);
        tick.Invoke(player, new object[] { (Keys)v[i], true });
        var charge = player.NativeBusterChargeState;
        var live = engine.Entities.OfType<X3TornadoFangWeapon>().Where(
            f => !f.MarkedToRemove && (f.Alive || f.Spawning)).OrderBy(f => f.Index).ToArray();

        // BaseEngine defers the weapon pass if a charged Fang is already alive.
        // Mode 3 is the early-pass counterexample in the full recording.
        bool late = mode != 3 && live.Any(f => f.Charged && f.Alive);
        foreach (var fang in live)
        {
            bool born = fang.Spawning && !fang.Alive;
            if (born)
            {
                fang.CreateResources();
                fang.NotifySpawn();
                fang.PostSpawn();
                fang.CheckTouchingEntities = false;
            }
            if (!late) Advance(fang);
        }
        var sparks = engine.Entities.OfType<CrablasterShot>().Where(
            f => !f.MarkedToRemove && (f.Alive || f.Spawning)).OrderBy(f => f.Index).ToArray();
        void TickBodies()
        {
            foreach (var body in bodies)
                if (body.Alive && !body.MarkedToRemove) Advance(body);
            if (!full)
            {
                if (t == 1365) bodies.Add(MakeBody(v[49], v[50]));
                return;
            }
            var bands = scanner.Step((ushort)engine.Camera.LeftTop.X.Floor(), 128);
            if (bands.Any(b => b.Contains((ushort)v[47], 272)))
                bodies.Add(bodies.Count == 0 ? MakeBody(v[47], v[48]) : MakeBody(v[47], returnY, returnX));
            if (bands.Any(b => b.Contains((ushort)v[49], 272))) bodies.Add(MakeBody(v[49], v[50]));
        }
        if (mode == 1) TickBodies();
        var shots = new List<string>();
        foreach (var spark in sparks)
        {
            if (!spark.Alive && spark.Spawning)
            {
                spark.KillOnOffscreen = false;
                spark.CreateResources();
                spark.NotifySpawn();
                spark.PostSpawn();
            }
            Advance(spark);
            if (spark.MarkedToRemove || !spark.Alive) continue;
            shots.Add($"{spark.Side} {spark.SlotAddress} {spark.Health.Floor()} " +
                $"{spark.Origin.X.RawValue>>8} {spark.Origin.Y.RawValue>>8} {spark.CurrentAnimation?.CurrentFrame ?? -1} {spark.AnimationTicks}");
        }
        if (mode != 1) TickBodies();
        if (late)
            foreach (var fang in live) Advance(fang);
        var slots = new List<string>();
        foreach (var fang in live)
        {
            if (fang.MarkedToRemove || !fang.Alive) continue;
            if (fang.Charged)
            {
                var h = fang.ChargedState;
                slots.Add($"23 {(h.Attached ? 2 : 10)} {h.X - (start.X.RawValue >> 8)} {h.Y - (start.Y.RawValue >> 8)} " +
                    $"{h.Vx} {h.NativeVy} {h.Image} {h.Animation} {h.Remaining} {h.Age} {h.GraphicsClock} {h.ContactClock}");
                continue;
            }
            var w = fang.OrdinaryState;
            var controller = typeof(X3TornadoFangWeapon).GetField("normal", instance)!.GetValue(fang)!;
            bool pending = (bool)typeof(X3TornadoFangControl).GetField("contactPending", instance)!.GetValue(controller)!;
            int routine = !w.Alive ? 10 : pending ? (w.Disabled == 1 ? 8 : 6) : 2;
            int variant = w.Contacts < 7 ? 2 : w.Split ? (w.Lower ? 129 : 1) : 0;
            slots.Add($"14 {routine} {w.X - (start.X.RawValue >> 8)} {w.Y - (start.Y.RawValue >> 8)} " +
                $"{w.Vx} {w.NativeVy} {w.Image} {w.Animation} {w.Remaining} {w.Timer} {w.Admission} {w.MotionTimer} " +
                $"{w.MotionRow} {w.Disabled} {w.Contacts} {w.Phase} {variant}");
        }
        var d = player.Origin - start;
        var vel = player.ControllerVelocity;
        int gun = player.Shooting ? Consts.SHOT_DURATION - (int)typeof(Player).GetField(
            "shotFrameCounter", instance)!.GetValue(player)! : 255;
        int energy = engine.GetWeaponEnergy(BaseEngine.TornadoFangWeaponId);
        var crabs = bodies.Select(c => $"{c.Health.Floor()} {c.DrillTicks} {c.AttackTicks} {c.ActionCode} " +
            $"{c.CurrentAnimation?.CurrentFrame ?? -1} {c.AnimationTicks} {c.Origin.X.Floor()} {c.Origin.Y.Floor()} " +
            $"{(c.Alive && !c.MarkedToRemove ? 1 : 0)} {(c.ShellBroken ? 1 : 0)} " +
            $"{(c.Retiring ? 1 : 0)} {((bool)typeof(Crablaster).GetField("pendingDeath", instance)!.GetValue(c)! ? 1 : 0)} " +
            $"{c.Origin.X.RawValue >> 8} {c.Origin.Y.RawValue >> 8} {c.Velocity.X.RawValue >> 8} {-c.Velocity.Y.RawValue >> 8}");
        string selection = full ? engine.SelectedSpecialWeapon?.Id switch
        {
            null => " 0", BaseEngine.TornadoFangWeaponId => " 16", _ => " -1"
        } : "";
        Console.WriteLine($"{t} {player.State} {gun} {vel.X.RawValue} {vel.Y.RawValue} {d.X.RawValue} {d.Y.RawValue} " +
            $"{charge.Counter} {charge.Phase} {charge.PaletteLevel} {charge.PaletteTimer} {charge.PaletteIndex} " +
            $"{charge.FirstStored} {charge.SecondStored} {charge.SaberStored} {energy} {slots.Count} {player.Health.Floor()}{selection}|" +
            string.Join("|", slots) + ";" + string.Join("|", crabs) + ";" + string.Join("|",shots));
    }
}
"""


def parse(rows, t, full=False):
    prefix, bodies, children = next(rows).split(";")
    head, *weapons = prefix.split("|")
    index, state, *columns = head.split()
    if int(index) != t or len(columns) != 16 + int(full):
        raise ValueError(f"Unexpected response at {t}")

    def fields(parts):
        return [list(map(int, part.split())) for part in parts if part]

    actors = {m: data for m, data in zip((BODY, SECOND, THIRD), fields(bodies.split("|"))) if data[8]}
    sparks = {m: data for _, m, *data in fields(children.split("|"))}
    return state, list(map(int, columns)), fields(weapons), actors, sparks


def point(r, m, left):
    return [(position(r, m + 5) >> 8) - (left << 8), (position(r, m + 8) >> 8) - (896 << 8)]


def native_bodies(r, left=1760):
    actors = {}
    for m in (BODY, SECOND, THIRD):
        if not r[m] or r[m + 10] != 17 or not r[m + 1]:
            continue
        hp = r[m + 39] & 127
        actors[m] = [
            hp, r[m + 48], r[m + 55], r[m + 2], r[m + 23] & 127, r[m + 19],
            word(r, m + 5) - left, word(r, m + 8) - 896, 1, int(bool(r[m + 58])),
            int(r[m + 1] == 4 and hp != 0), int(r[m + 1] == 4 and hp == 0),
            *point(r, m, left), speed(r, m + 26) >> 8, speed(r, m + 28) >> 8,
        ]
    return actors


def check_lethal_handoff(test, records):
    """The second placement leaves discharge on the lethal visit."""
    for t, states in ((1537, (2, 6, 0)), (1538, (0, 0, 1))):
        body = records[t][3][SECOND]
        test.assertEqual((body[0], body[3], body[11]), states, t)
    test.assertNotIn(SECOND, records[1539][3])


def native_children(r, left=1760):
    return {m: [r[m + 39] & 127, *point(r, m, left), r[m + 23] & 127, r[m + 19]] for m in CHILDREN
            if r[m] and r[m + 10] == 9 and r[m + 1]}


@unittest.skipUnless(BIN and ROOT and os.environ.get("XSHARP_TEST_ROM_X3"),
                     "Requires X3 USA, Tornado Fang and a local build with Crablaster metadata")
class ManagedCrablaster(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        from managed_clock_control import run_control

        image = asm.load_game("X3")
        scene = cls.scene = load_scene(ROOT, TORNADO)
        directory = Path(BIN).resolve(strict=True)
        output = iter(run_control(directory, PROGRAM, [str(directory), *controls(image, scene)], x3_enemies=True))
        cls.main, cls.body_first, cls.delayed = (
            {t: parse(output, t) for t in range(START, last + 1)} for last in (END, 1516, 1423))
        if next(output, None) is not None:
            raise ValueError("Unexpected trailing response")
        cls.changed = list(without_jump(image, scene))

    def test_player_and_all_drill_records(self):
        base = self.scene.sample(START - 1)
        counts = Counter()
        for t, (_, fields, shots, _, _) in self.main.items():
            r = self.scene.sample(t)
            player, expected = observed(r, base)
            self.assertEqual(fields, [*player, r[0x09FF]], t)
            self.assertEqual(shots, expected, t)
            self.assertEqual((word(r, 0x09DD) - word(r, 0x1E5D), word(r, 0x1E60)), (128, 1024), t)
            counts.update(w[1] for w in shots)
        self.assertEqual(len(self.main), 310)
        self.assertEqual(counts, {2: 458, 8: 11, 6: 1, 10: 3})

    def test_receivers_and_child_slots(self):
        bodies, children = Counter(), Counter()
        for t, (_, _, _, actors, shots) in self.main.items():
            r = self.scene.sample(t)
            expected = native_bodies(r)
            self.assertEqual(actors, expected, t)
            self.assertEqual(shots, native_children(r), t)
            bodies.update(actors.keys())
            children.update(shots.keys())
        check_lethal_handoff(self, self.main)
        self.assertEqual(bodies, {BODY: 175, SECOND: 174})
        self.assertEqual(children, {0x1398: 70, 0x13D8: 97, 0x1498: 97, 0x14D8: 80, 0x1318: 32})

    def test_ring_reads_the_previous_body_state(self):
        changed = []
        for t, record in self.body_first.items():
            standard = self.main[t]
            self.assertEqual(record[:4], standard[:4], t)
            if record[4] != standard[4]:
                changed.append(t)
        self.assertEqual(changed, [1515, 1516])
        self.assertEqual(self.main[1515][4][0x1318][-2:], [31, 2])
        self.assertEqual(self.body_first[1515][4][0x1318][-2:], [30, 1])
        self.assertNotIn(0x1318, self.body_first[1516][4])

    def test_delayed_jump_delays_damage_by_one_update(self):
        for t in range(START, 1422):
            self.assertEqual(self.main[t], self.delayed[t], t)
        base = self.scene.sample(START - 1)
        for t, row in enumerate(self.changed, 1422):
            _, fields, shots, bodies, sparks = self.delayed[t]
            player, expected = observed(row, base)
            self.assertEqual(fields, [*player, row[0x09FF]], t)
            self.assertEqual(shots, expected, t)
            self.assertEqual(bodies, native_bodies(row), t)
            self.assertEqual(sparks, native_children(row), t)
        self.assertEqual([(self.main[t][0], self.main[t][1][-1]) for t in (1422, 1423)],
                         [("JUMP", 19), ("TAKING_DAMAGE", 19)])
        self.assertEqual([(self.delayed[t][0], self.delayed[t][1][-1]) for t in (1422, 1423)],
                         [("DASH", 22), ("JUMP", 19)])
