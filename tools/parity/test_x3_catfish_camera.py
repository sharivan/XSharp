"""B72. X3 camera in the six Catfish recordings and two controlled wall approaches."""
from collections import Counter
import os
from pathlib import Path
import unittest

import annotated_routines as asm
from native_probe import Probe
from native_x3_catfish_scenes import BEGIN, CLIMB, FROST, HEART, NEONS, TORNADO, SCENES, load_scene, word
from test_x3_camera_follow import (
    EFFECTIVE, HISTORY, PARAMETERS, PLAYER, PREVIOUS, PUBLISHED, REQUEST, SCROLL, STANDARD,
    approaches, put, words,
)


ROOT = os.environ.get("XSHARP_TEST_X3_CAPTURES")
BIN = os.environ.get("XSHARP_TEST_X3_WALL_MANAGED")
# Primary follow, camera gated by a pickup, no logic update.
CLOCKS = {
    BEGIN: (1108, 0, 7), CLIMB: (1355, 0, 8), HEART: (392, 89, 0),
    NEONS: (701, 0, 0), FROST: (5445, 37, 33), TORNADO: (2035, 0, 0),
}
LATCHES = {
    BEGIN: (533, 549, 641, 689, 1013, 1199), CLIMB: (426, 762, 920, 1313), HEART: (309, 363),
    NEONS: (200, 295, 432, 460, 523, 614), FROST: (), TORNADO: (),
}
EDGES = ((BEGIN, 679, 1), (CLIMB, 174, -1))


def read(row, addresses):
    return tuple(word(row, a) for a in addresses)


def xy(row):
    return tuple((word(row, a) << 8) | row[a - 1] for a in PLAYER)


def samples(scene):
    # Begin first dispatches player logic on 240. Keep loader motion separate.
    return range(240 if scene.name == BEGIN else 1, len(scene))


def tick(before, row):
    delta = (row[0x09CC] - before[0x09CC]) & 255
    if delta > 1:
        raise AssertionError("Unexpected logic-clock advance")
    return delta


def request(name, t, before, row):
    if read(before, REQUEST) == read(row, REQUEST):
        return 0
    return 2 if name == CLIMB and t in (920, 1313) else 1


def pack(*fields):
    return " ".join(map(str, fields))


def header(r, count, player=None, original=True):
    return pack(*read(r, EFFECTIVE), *read(r, REQUEST), *read(r, SCROLL), *(player or xy(r)),
                count, int(original))


def inputs(scene, rows, *, original=True, queue_scene=False, extra=None):
    yield header(scene.sample(rows.start - 1), len(rows), original=original)
    for t in rows:
        before, r = scene.sample(t - 1), scene.sample(t)
        action = request(scene.name, t, before, r)
        advance = tick(before, r) if t != extra else 1
        if r[0x0A7B] == 0x98 and before[0x0A7B] != 0x98:
            if action or r[0x1522] not in (2, 11):
                raise AssertionError("Unexpected item contact")
            amount = 0 if r[0x1522] == 11 else 2 if r[0x1523] else 8
            yield pack(advance, *xy(r), 3, r[0x1FD2], r[0x09FF] & 127, amount)
        elif action:
            yield pack(advance, *xy(r), 1 if queue_scene else action, *read(r, REQUEST))
        else:
            yield pack(advance, *xy(r), 0)


def edge_inputs(r, side):
    x, y = xy(r)
    start, targets = approaches(word(r, SCROLL[0]), side, x & 255)
    yield header(r, len(targets), player=(start, y))
    for target in targets:
        yield pack(1, target, y, 0)


def camera_pass(p, before, r):
    """The surrounding dispatch supplies player motion and the late item gate."""
    p.trace.clear()
    if not tick(before, r):
        return 0
    # Re-enter at the gate on each player pass. Stop before the strip descriptor.
    p.d, p.s = 0, 0x1FF
    p._status(0x30)
    if not before[0x1F2B]:
        put(p, HISTORY, words(p, PLAYER))
    for a, coord in zip(PLAYER, xy(r), strict=True):
        p.put(a - 1, coord, 3)
    p.put(0x1F2B, r[0x1F2B])
    p.run(0xDA08, stop=(0xDA16, 0xDFEA))
    return 2 if p.pc == 0xDA16 else 1


PROGRAM = r"""
using System.Reflection;
using System.Runtime.Loader;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Parity;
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
var type = tests.GetType("XSharp.Tests.CameraConstraintObserverTests", true)!;
var rom = AssemblyLoadContext.Default.LoadFromAssemblyPath(Path.Combine(directory, "XSharp.RomCompatibility.dll"));
var loader = rom.GetType("XSharp.MegaEDX.MMXCoreLoader", true)!;
const BindingFlags instance = BindingFlags.Instance | BindingFlags.NonPublic;
int[] Read() => Array.ConvertAll(Console.ReadLine()!.Split(' '), int.Parse);
X2CameraLimits Limits(int[] v, int j) => new(v[j], v[j+1], v[j+2], v[j+3]);
Box World(X2CameraLimits lim) => new(lim.MinX, lim.MinY, lim.MaxX - lim.MinX + 256, lim.MaxY - lim.MinY + 224);
Vector Position(int[] v, int j) => new(FixedSingle.FromSubpixels(v[j]), FixedSingle.FromSubpixels(v[j+1]));
string Values(X2CameraLimits v) => $"{v.MinX} {v.MaxX} {v.MinY} {v.MaxY}";
string? line;
while ((line = Console.ReadLine()) != null)
{
    int[] v = Array.ConvertAll(line.Split(' '), int.Parse);
    using var suite = (IDisposable)Activator.CreateInstance(type)!;
    var engine = (BaseEngine)type.GetField("engine", instance)!.GetValue(suite)!;
    engine.UseOriginalObjectSlots = v[13] != 0;
    var core = Activator.CreateInstance(loader)!;
    loader.BaseType!.GetProperty("Type")!.SetValue(core, (byte)OriginalGame.X3);
    typeof(BaseEngine).GetField("mmx", instance)!.SetValue(engine, core);
    var policy = (X3CameraBoundsController)type.GetMethod("CreatePolicy", instance)!.Invoke(
        suite, new object[] { Limits(v, 0), Limits(v, 4), true })!;
    var camera = engine.Camera;
    var player = engine.Player;
    player.CapturePhysics(PlayerPhysicsProfile.MegaManX3);
    engine.PlayerProfile = PlayerProfile.X3;
    player.Origin = Position(v, 10);
    camera.SetOrigin(new Vector(v[8] + 128, v[9] + 128), false);
    if (engine.CurrentGame != OriginalGame.X3) throw new InvalidOperationException("Expected X3");
    var screen = typeof(BaseEngine).GetMethod("HandleScreenEffects", instance)!;
    var held = typeof(BaseEngine).GetMethod("IsRecoveryPassHeld", instance)!;
    var before = typeof(Player).GetMethod("OnBeforeMove", instance)!;
    var fading = typeof(BaseEngine).GetProperty(nameof(BaseEngine.FadingControl))!;
    if (fading.GetValue(engine) == null)
        fading.SetValue(engine, Activator.CreateInstance(fading.PropertyType));
    if (engine.RNG == null) typeof(BaseEngine).GetProperty(nameof(BaseEngine.RNG))!.SetValue(engine, new RNG());
    for (int i = 0; i < v[12]; ++i)
    {
        int[] a = Read();
        int admission = 0;
        if (a[0] != 0)
        {
            engine.BeginEntityUpdateFrame();
            screen.Invoke(engine, null);
            bool admitted = !engine.Freezing;
            if (admitted)
            {
                policy.BeforePlayerUpdate(player);
                object[] argument = { Position(a, 1) };
                before.Invoke(player, argument);
                player.Origin = (Vector)argument[0];
                if (a[3] == 1) policy.OnCameraConstraintsRequested(World(Limits(a, 4)));
                if (a[3] == 2 && !policy.TrySetSceneBounds(World(Limits(a, 4)), out _))
                    throw new InvalidOperationException("Expected direct scene request");
                if (a[3] == 3)
                {
                    engine.HealthCapacity = a[4];
                    player.Health = a[5];
                    if (a[6] == 0) engine.StartHeartTankAcquiring();
                    else player.Heal(a[6]);
                }
                if (!(bool)held.Invoke(engine, new object[] { camera })!)
                {
                    camera.PostThink();
                    admission = 1;
                }
                else admission = 2;
                if (!engine.Freezing) policy.OnCameraUpdated();
            }
            else admission = 2;
        }
        Console.WriteLine($"{camera.Left.Floor()} {camera.Top.Floor()} {Values(policy.EffectiveBounds)} " +
            $"{Values(policy.RequestedBounds)} {player.Origin.X.RawValue} {player.Origin.Y.RawValue} {admission}");
    }
}
"""


def expected(scene, t):
    r = scene.sample(t)
    admission = tick(scene.sample(t - 1), r) * (1 + r[0x1F2B])
    return [*read(r, SCROLL), *read(r, EFFECTIVE), *read(r, REQUEST), *(x << 8 for x in xy(r)), admission]


@unittest.skipUnless(ROOT, "Requires the six private X3 Catfish recordings")
class RecordedCamera(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.scenes = {n: load_scene(ROOT, n) for n in SCENES}

    @unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires X3 USA")
    def test_continuous_primary_scroll_and_saved_history(self):
        image = asm.load_game("X3")
        policies = Counter()
        coordinates = (*SCROLL, *PREVIOUS, *EFFECTIVE, *REQUEST, *PLAYER, *HISTORY)
        for name, scene in self.scenes.items():
            rows = samples(scene)
            entries, counts = [], Counter()
            p = Probe(image, db=6)
            p._ram.update({0x7E0000 + i: x for i, x in enumerate(scene.sample(rows.start - 1))})
            self.assertEqual(words(p, PARAMETERS), STANDARD)
            self.assertEqual((p.byte(0x1E59), p.byte(0x1E88)), (2, 0))
            for t in rows:
                before, r = scene.sample(t - 1), scene.sample(t)
                action = request(name, t, before, r)
                if action:
                    entries.append(t)
                    policies[action] += 1
                if action == 2:
                    put(p, REQUEST, read(r, REQUEST))
                gate = camera_pass(p, before, r)
                counts[gate] += 1
                tag = name, t
                self.assertEqual(gate, tick(before, r) * (1 + r[0x1F2B]), tag)
                self.assertEqual(p.trace.count(0xE02B), int(gate == 1), tag)
                self.assertNotIn(0xE2C3, p.trace, tag)
                self.assertNotIn(0xE2DF, p.trace, tag)
                if action == 1:
                    put(p, REQUEST, read(r, REQUEST))
                self.assertEqual(words(p, coordinates), read(r, coordinates), tag)
                self.assertEqual(words(p, SCROLL), read(r, PUBLISHED), tag)
                self.assertEqual(read(r, PARAMETERS), STANDARD, tag)
                self.assertEqual((r[0x1E59], r[0x1E88]), (2, 0), tag)
            self.assertEqual((counts[1], counts[2], counts[0]), CLOCKS[name])
            self.assertEqual(tuple(entries), LATCHES[name])
        self.assertEqual(policies, {1: 16, 2: 2})

    @unittest.skipUnless(BIN, "Requires a local .NET 9 build of the 999a448e tests")
    def test_follow_with_controlled_inputs_contacts_and_exit_controls(self):
        from managed_clock_control import run_control

        variants = (
            # First altered visit, first clean visit, first differing field and values.
            (FROST, range(349, 361), {"original": False}, 358, (0, 1814, 1811)),
            (CLIMB, range(920, 946), {"queue_scene": True}, 943, (5, 1536, 554)),
            (CLIMB, range(1313, 1364), {"queue_scene": True}, 1330, (5, 512, 514)),
            (BEGIN, range(538, 558), {"extra": 538}, 544, (1, 2574, 2570)),
        )
        directory = Path(BIN).resolve(strict=True)
        records = [str(directory)]
        for scene in self.scenes.values():
            records.extend(inputs(scene, samples(scene)))
        for name, rows, options, _, _ in variants:
            records.extend(inputs(self.scenes[name], rows, **options))
        for name, t, side in EDGES:
            records.extend(edge_inputs(self.scenes[name].sample(t), side))
        lines = iter(run_control(directory, PROGRAM, records))

        def observed():
            return list(map(int, next(lines).split()))

        checked = 0
        for scene in self.scenes.values():
            for t in samples(scene):
                self.assertEqual(observed(), expected(scene, t), (scene.name, t))
                checked += 1
        self.assertEqual(checked, 11210)
        for name, rows, _, exit_t, first in variants:
            changed = []
            for t in rows:
                differences = [(k, a, b) for k, (a, b) in enumerate(
                    zip(observed(), expected(self.scenes[name], t), strict=True)) if a != b]
                if differences:
                    changed.append(t)
                if t == rows.start:
                    self.assertEqual(differences[0], first)
            self.assertEqual(changed, list(range(rows.start, exit_t)))

        # The recordings supply settled camera limits and fractions. Only the
        # controlled approach substitutes the player's requested integer X.
        for name, t, side in EDGES:
            r = self.scenes[name].sample(t)
            x, y = xy(r)
            self.assertEqual(word(r, 0x09F2), (376 * side) & 65535)
            self.assertEqual(r[0x09DA], 4)
            self.assertEqual(x & 255, 22 if side > 0 else 123)
            camera_x = word(r, SCROLL[0])
            self.assertEqual(camera_x, word(r, EFFECTIVE[int(side > 0)]))
            start, targets = approaches(camera_x, side, x & 255)
            differences = []
            for i, target in enumerate(targets, 1):
                actual = observed()
                managed = min(target, (camera_x + 250) << 8) if side > 0 else max(target, (camera_x + 6) << 8)
                self.assertEqual(actual, [*read(r, SCROLL), *read(r, EFFECTIVE), *read(r, REQUEST),
                                          managed << 8, y << 8, 1])
                bound = camera_x + (248 if side > 0 else 8)
                native = min(target >> 8, bound) if side > 0 else max(target >> 8, bound)
                if managed != (native << 8) | (target & 255):
                    differences.append(i)
            self.assertEqual(differences, [2, 3, 4, 5, 6])
            self.assertEqual(managed, start)
        self.assertIsNone(next(lines, None))


if __name__ == "__main__":
    unittest.main()
