"""P04. Input controls spanning the ordinary-to-charged transitions of Tornado Fang."""
from collections import Counter, defaultdict
from copy import deepcopy
import os
from pathlib import Path
import unittest

import annotated_routines as asm
from native_probe import Probe
from native_x3_catfish_tasks import Trace, WAIT, restore
from native_x3_frost_post import catfish
from test_x3_catfish_managed_arm import BIN, ROOT, TORNADO, keys, load_scene, position, speed, stock, word
from test_x3_catfish_managed_fang_release import RETAINED
from test_x3_fang_admission import SLOTS


WINDOWS = ((181, 1340, 144), (1651, 1910, 480))
GAPS = (59, 60, 61)


def grid(p, row, left):
    """Move only the query center, allowing a full stage window with byte offsets."""
    p._ram.update({0x7E0000 + k: v for k, v in enumerate(row)})
    for y in range(-128, 65, 16):
        for x in range(16, 753, 16):
            delta = x - left
            step = max(-128, min(112, delta))
            p.put(0x09DD, word(row, 0x09DD) + delta - step, 2)
            p.put(0x0A01, step)
            p.put(0x0A02, y)
            p.run(0x04BE53)
            if (p.a & 255) not in (0, 59, 61):
                raise ValueError("Unexpected foreground type in drill control")
            yield p.a & 63


def header(p, scene, start, origin):
    r = scene.sample(start - 1)
    if (word(r, 0x09DA) != 0x0200 or r[0x0A0B] != 16 or any(word(r, m) for m in SLOTS)
            or speed(r, 0x09F2) or speed(r, 0x09F4) or scene.pad(start - 1)):
        raise ValueError("Expected neutral X, Tornado Fang and three free slots")
    return [
        start, r[0x09CC], word(r, 0x09DD) & 15, r[0x09DC], word(r, 0x09E0) & 15, r[0x09DF],
        r[0x09E9] & 64, r[0x0A27], word(r, 0x1FC9) & 16383, 0,
        *stock(r), *(r[m + i] for m in SLOTS for i in RETAINED), origin,
    ], list(grid(p, r, origin))


def controls(image, scene):
    p = Probe(image, db=6, d=0x09D8)
    p._ram.update(catfish(image))
    for start, end, origin in WINDOWS:
        head, cells = header(p, scene, start, origin)
        buttons = [keys(scene.pad(t)) for t in range(start, end + 1)]
        yield " ".join(map(str, [*head, 0, *cells, *buttons]))
    head, cells = header(p, scene, 457, 144)
    for gap in GAPS:
        buttons = [keys(0x4000)] + [0] * (gap - 1) + [keys(0x4000)]
        for early in (0, 1):
            yield " ".join(map(str, [*head, early, *cells, *buttons]))


def observed(r, base):
    def delta(a, b):
        return position(r, a) - position(base, b)

    shots = []
    for m in SLOTS:
        if not r[m]:
            continue
        shot = [
            r[m + 10], r[m + 1], delta(m + 5, 0x09DD) >> 8, delta(m + 8, 0x09E0) >> 8,
            speed(r, m + 26) >> 8, speed(r, m + 28) >> 8, r[m + 23] & 127,
            word(r, m + 20), r[m + 19], r[m + 55], r[m + 58], r[m + 59],
        ]
        if shot[0] == 14:
            shot.extend([r[m + 3], r[m + 48], r[m + 39], r[m + 2], r[m + 11]])
        shots.append(shot)
    player = [
        r[0x0A28], speed(r, 0x09F2), -speed(r, 0x09F4), delta(0x09DD, 0x09DD),
        delta(0x09E0, 0x09E0), *stock(r), word(r, 0x1FC9) & 16383, len(shots),
    ]
    return player, shots


def altered(image, scene):
    """The counterfactual tasks use an uninterrupted scheduler and a fixed poll PC."""
    def step(p, pad):
        p.trace = Trace(p)
        p.resume(pad, WAIT)
        p.trace = []
        p.run(0x9987, stop=(WAIT,), limit=70000)

    base = scene.sample(456)
    p = restore(image, base)
    for gap in range(max(GAPS) + 1):
        if gap in GAPS:
            branch = deepcopy(p)
            step(branch, 0x4000)
            yield gap, observed(bytes(branch.byte(i) for i in range(8192)), base)
        if gap < max(GAPS):
            step(p, 0x4000 if gap == 0 else 0)


PROGRAM = r"""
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
    engine.Camera.Size = (256, 224);
    T Get<T>(string key) => (T)typeof(BaseEngine).GetField(key, instance)!.GetValue(engine)!;
    var sheets = Get<List<SpriteSheet>>("spriteSheets");
    var names = Get<Dictionary<string, int>>("spriteSheetsByName");
    sheets[names["X"]].AddFrameSquence("Shooting").AddFrame(new Box(0, 0, 32, 34), Consts.HITBOX, 6, true);
    var player = (Player)type.GetMethod("PrepareTornadoFang", instance)!.Invoke(suite, null)!;
    player.ApplyConsolePhysics(engine.PlayerPhysics);
    engine.EquipArmor(ArmorParts.Arms, new(OriginalGame.X3));
    engine.TrySetWeaponEnergy(BaseEngine.TornadoFangWeaponId, v[8]);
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
    j += 2;
    for (int y = 128; y <= 320; y += 16)
        for (int x = 16; x <= 752; x += 16)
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
    var start = player.Origin;
    int clock = v[1];
    void TickWeapon(X3TornadoFangWeapon shot)
    {
        shot.PreThink();
        shot.DoFrame();
        shot.PostThink();
    }
    for (int i = j; i < v.Length; i++)
    {
        int t = v[0] + i - j;
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!.SetValue(engine, (long)t);
        engine.Camera.LeftTop = (player.Origin.X.Floor() - 128, 128);
        engine.BeginEntityUpdateFrame();
        player.AlignX3LogicClock((byte)++clock);
        // In the altered order, advance only the existing first slot on the new edge.
        bool early = v[46] == 1 && i == v.Length - 1;
        if (early)
            TickWeapon(engine.Entities.OfType<X3TornadoFangWeapon>().Single(f => f.Alive && !f.MarkedToRemove));
        tick.Invoke(player, new object[] { (Keys)v[i], true });
        var charge = player.NativeBusterChargeState;
        var live = engine.Entities.OfType<X3TornadoFangWeapon>().Where(
            f => !f.MarkedToRemove && (f.Alive || f.Spawning)).OrderBy(f => f.Index).ToArray();
        var slots = new List<string>();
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
            if (!early || born) TickWeapon(fang);
            if (fang.MarkedToRemove || !fang.Alive) continue;
            if (fang.Charged)
            {
                var w = fang.ChargedState;
                slots.Add($"23 {(w.Attached ? 2 : 10)} {w.X - (start.X.RawValue >> 8)} {w.Y - (start.Y.RawValue >> 8)} " +
                    $"{w.Vx} {w.NativeVy} {w.Image} {w.Animation} {w.Remaining} {w.Age} {w.GraphicsClock} {w.ContactClock}");
            }
            else
            {
                var w = fang.OrdinaryState;
                slots.Add($"14 {(w.Alive ? 2 : 10)} {w.X - (start.X.RawValue >> 8)} {w.Y - (start.Y.RawValue >> 8)} " +
                    $"{w.Vx} {w.NativeVy} {w.Image} {w.Animation} {w.Remaining} {w.Timer} {w.Admission} {w.MotionTimer} " +
                    $"{w.MotionRow} {w.Disabled} {w.Contacts} {w.Phase} {(w.Split ? w.Lower ? 129 : 1 : 0)}");
            }
        }
        var d = player.Origin - start;
        var vel = player.ControllerVelocity;
        int gun = player.Shooting ? Consts.SHOT_DURATION - (int)typeof(Player).GetField(
            "shotFrameCounter", instance)!.GetValue(player)! : 255;
        int energy = engine.GetWeaponEnergy(BaseEngine.TornadoFangWeaponId);
        Console.WriteLine($"{t} {gun} {vel.X.RawValue} {vel.Y.RawValue} {d.X.RawValue} {d.Y.RawValue} " +
            $"{charge.Counter} {charge.Phase} {charge.PaletteLevel} {charge.PaletteTimer} {charge.PaletteIndex} " +
            $"{charge.FirstStored} {charge.SecondStored} {charge.SaberStored} {energy} {slots.Count}|" +
            string.Join("|", slots));
    }
}
"""


def parse(rows, t):
    line = next(rows)
    header, *slots = line.split("|")
    index, *player = map(int, header.split())
    shots = [list(map(int, s.split())) for s in slots if s]
    if index != t or len(player) != 15 or len(shots) != player[-1]:
        raise ValueError(f"Unexpected response at {t}")
    return player, shots


@unittest.skipUnless(BIN and ROOT and os.environ.get("XSHARP_TEST_ROM_X3"),
                     "Requires X3 USA, the private Tornado Fang recording and the .NET control")
class DrillAdmission(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        from managed_clock_control import run_control

        image = asm.load_game("X3")
        scene = cls.scene = load_scene(ROOT, TORNADO)
        directory = Path(BIN).resolve(strict=True)
        rows = iter(run_control(directory, PROGRAM, [str(directory), *controls(image, scene)]))
        cls.motion = {t: parse(rows, t) for start, end, _ in WINDOWS for t in range(start, end + 1)}
        cls.variants = {(gap, early): [parse(rows, 457 + j) for j in range(gap + 1)]
                        for gap in GAPS for early in (False, True)}
        if next(rows, None) is not None:
            raise ValueError("Unexpected trailing response")
        cls.synthetic = dict(altered(image, scene))

    def test_ordinary_launches_and_reused_slots(self):
        diff = defaultdict(list)
        counts = Counter()
        for start, end, _ in WINDOWS:
            base = self.scene.sample(start - 1)
            for t in range(start, end + 1):
                row = self.scene.sample(t)
                self.assertEqual((word(row, 0x09DD) - word(row, 0x1E5D), word(row, 0x1E60)), (128, 1024), t)
                player, shots = self.motion[t]
                expected, records = observed(row, base)
                self.assertEqual(player[1:], expected[1:], t)
                if player[0] != expected[0]:
                    self.assertEqual((player[0], expected[0]), (15, 16))
                    diff["timer"].append(t)
                for actual, wanted in zip(shots, records, strict=True):
                    counts[wanted[0]] += 1
                    if wanted[0] == 14:
                        self.assertEqual(actual, wanted, t)
                    else:
                        for i, (x, y) in enumerate(zip(actual, wanted, strict=True)):
                            if x != y:
                                diff[i].append(t)
        self.assertEqual(len(self.motion), 1420)
        self.assertEqual(counts, {14: 679, 23: 484})
        self.assertEqual(dict(diff), {
            "timer": [784, 1820],
            2: [*range(788, 827), 854, 891, 1046, 1057, 1126, 1176, 1179, *range(1824, 1845)],
            3: [854, 891, 1046, 1126, 1176, 1179, *range(1839, 1845)],
            6: [1046, 1126], 11: list(range(1046, 1203)),
        })

    def test_split_and_single_variants_from_identical_preparation(self):
        for gap, count in zip(GAPS, (3, 2, 2), strict=True):
            standard = self.variants[gap, False]
            early = self.variants[gap, True]
            self.assertEqual(standard[:-1], early[:-1])
            self.assertEqual(early[-1], self.synthetic[gap])
            player, shots = early[-1]
            self.assertEqual((player[-2], len(shots)), (6400, count))
            self.assertEqual(shots[0][10], max(0, 60 - gap))
            if gap != 60:
                self.assertEqual(standard[-1], early[-1])
                continue
            actual, volley = standard[-1]
            self.assertEqual(actual[:-1], player[:-1])
            self.assertEqual(len(volley), 3)
            self.assertEqual([shot[16] for shot in volley], [0, 1, 129])
            self.assertEqual([shot[16] for shot in shots], [0, 0])
            self.assertEqual(volley[0], shots[0])
            self.assertEqual(volley[1][:-1], shots[1][:-1])
