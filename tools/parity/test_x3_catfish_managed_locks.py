"""B72. X3 lock residence and physical contacts against the 999a448e package metadata."""
from collections import Counter
from hashlib import sha256
import json
import os
from pathlib import Path
import unittest
import zipfile

import annotated_routines as asm
import native_camera_locks as locks
from native_x3_catfish_scenes import BEGIN, CLIMB, NEONS, load_scene, word
from test_x3_camera_follow import PLAYER, REQUEST, SCROLL
from test_x3_camera_rectangles import SLOTS
from test_x3_catfish_camera import BIN, ROOT, pack, read, tick, xy


LEVEL = os.environ.get("XSHARP_TEST_X3_CATFISH_LEVEL")
SOURCES = {
    "entities/entities.json": "0750e08dc15ee2019955192fe3a0858c9cefd51a1d70fa3b58baf3e45ca01523",
    "events/native.json": "2d8fd26e5e70d4db5d569e489a3790481959d8a8d5f40730c569e84797ce4766",
}
WINDOWS = ((BEGIN, 240, 1354, 542), (CLIMB, 361, 919, 330), (NEONS, 1, 701, 563))


def metadata():
    with zipfile.ZipFile(LEVEL) as level:
        entities, native = (level.read(n) for n in SOURCES)
    if not all(sha256(data).hexdigest() == digest
               for data, digest in zip((entities, native), SOURCES.values(), strict=True)):
        raise ValueError("Expected stage 05 package metadata from XSharp 999a448e")
    allowed = {"trigger_camera_lock", "logic_camera_group", "trigger_change_dynamic_property",
               "trigger_background_scroll"}
    rows = [e for e in json.loads(entities) if e["ClassName"] in allowed]
    return [json.dumps(rows), json.dumps(json.loads(native))]


def inputs(scene, start, stop, *, native=True):
    initial = scene.sample(start - 1)
    # Begin and Climb start on an empty type-two list. Neons has two initial residents.
    yield pack(stop - start + 1, *read(initial, SCROLL), *read(initial, REQUEST),
               int(scene.name == NEONS), int(native))
    for t in range(start, stop + 1):
        row = scene.sample(t)
        yield pack(tick(scene.sample(t - 1), row), *read(row, SCROLL), *xy(row))


def expected(scene, t, rectangles):
    before, row = scene.sample(t - 1), scene.sample(t)
    x, y = read(row, PLAYER)
    touched = 0
    if tick(before, row) and not row[0x1F2A]:
        for a in SLOTS:
            if before[a] and before[a + 10] == 0:
                box = rectangles[before[a + 11]]
                touched += box.left <= x < box.right and box.top <= y < box.bottom
    state = []
    for a in SLOTS:
        if not row[a]:
            continue
        if row[a + 10] == 0:
            box = rectangles[row[a + 11]]
            state.append((a, row[a + 1], box.left, box.top, box.right, box.bottom))
        else:
            if row[a + 10] not in (0x15, 0x18):
                raise AssertionError("Unexpected type-two sibling")
            state.append((a, row[a + 1], word(row, a + 5), word(row, a + 8), -1, -1))
    return (*read(row, REQUEST), touched), state


PROGRAM = r"""
using System.Reflection;
using System.Runtime.CompilerServices;
using XSharp.Engine.World;
using System.Runtime.Loader;
using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Triggers;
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
var type = tests.GetType("XSharp.Tests.CommonEnemyIntegrationTests", true)!;
const BindingFlags instance = BindingFlags.Instance | BindingFlags.NonPublic;
int[] Read(string s) => Array.ConvertAll(s.Split(' '), int.Parse);
using var data = JsonDocument.Parse(Console.ReadLine()!);
using var native = JsonDocument.Parse(Console.ReadLine()!);
var entries = data.RootElement.EnumerateArray().ToArray();
string? line;
while ((line = Console.ReadLine()) != null)
{
    int[] v = Read(line);
    var host = tests.GetType("XSharp.Tests.CameraConstraintObserverTests", true)!;
    using var observer = (IDisposable)Activator.CreateInstance(host)!;
    var engine = (BaseEngine)host.GetField("engine", instance)!.GetValue(observer)!;
    // PrepareCameraLocks needs the camera test host alone. The full integration
    // constructor also brings in the unrelated enemy roster and its art.
    var suite = RuntimeHelpers.GetUninitializedObject(type);
    type.GetField("engine", instance)!.SetValue(suite, engine);
    void Call(string name, params object?[] args) => type.GetMethod(name, instance)!.Invoke(suite, args);
    typeof(BaseEngine).GetProperty("RNG")!.SetValue(engine, new RNG(1));
    typeof(BaseEngine).GetProperty("World")!.SetValue(engine, new World(16, 16));
    Call("Set", "spawnedEntities", new EntitySet<Entity>());
    Call("Set", "removedEntities", new EntitySet<Entity>());
    var camera = engine.Entities.Create<Camera>(new {Width=(FixedSingle)256, Height=(FixedSingle)224}).Target;
    Call("Set", "camera", engine.Entities.GetReferenceTo(camera));
    Call("PrepareCameraLocks", entries, v[8] == 1 ? native.RootElement : null, "X3", true);
    Call("Set", "cameraConstraints", new List<Vector>());
    Call("Set", "partition", new Partition<Entity>(new Box(0, 0, 4096, 4096), 16, 16));
    engine.CameraConstraintsBox = new Box(v[3], v[5], v[4]-v[3]+256, v[6]-v[5]+224);
    var scanner = engine.Entities.OfType<CameraEventSpawner>().Single();
    var regions = engine.Entities.OfType<CameraLockTrigger>().ToArray();
    var all = engine.Entities.Where(r => r is CameraLockTrigger or ChangeDynamicPropertyTrigger
        or BackgroundScrollTrigger).ToArray();
    if (regions.Length != 40 || all.Length != 55) throw new InvalidDataException("Expected stage 05 entries");
    var player = engine.Entities.Create<Player>().Target;
    player.Alive = true;
    player.CheckTouchingEntities = true;
    player.UpdatePartition(true);
    int contacts = 0;
    foreach (var r in regions)
        r.ApplyLimitsEvent += (_, actor) => { if (actor == player) contacts++; };
    engine.Camera.SetOrigin(v[1]+128, v[2]+128, false);
    if (v[7] == 0)
        ((CameraEventScanner) typeof(CameraEventSpawner).GetField("scanner", instance)!.GetValue(scanner)!).Reset((ushort)v[1], (ushort)v[2]);
    else scanner.OnCameraUpdated();
    for (int t=0;t<v[0];t++)
    {
        int[] a = Read(Console.ReadLine()!);
        contacts = 0;
        if (a[0] != 0)
        {
            engine.Camera.SetOrigin(a[1]+128, a[2]+128, false);
            player.Origin = new Vector(FixedSingle.FromSubpixels(a[3]), FixedSingle.FromSubpixels(a[4]));
            foreach (var r in all.Where(r => r.Spawning).OrderBy(r => r.CameraEventSlotAddress))
            {
                engine.spawnedEntities.Remove(r);
                Call("FinishSpawn", r);
            }
            foreach (var r in all.Where(r => r.Alive).OrderBy(r => r.CameraEventSlotAddress))
            {
                r.PreThink();
                // The shared pool needs the lifetime, independent of the side effect.
                if (r is ChangeDynamicPropertyTrigger d) d.TryRetireForCamera();
                else r.DoFrame();
                if (r.MarkedToRemove)
                {
                    engine.removedEntities.Remove(r);
                    Call("FinishRemoval", r);
                }
            }
            scanner.OnCameraUpdated();
        }
        var b = engine.CameraConstraintsBox;
        var state = all.Where(r => (r.Alive || r.Spawning) && r.CameraEventSlotAddress != 0)
            .OrderBy(r => r.CameraEventSlotAddress).Select(r =>
            {
                string slot = $"{r.CameraEventSlotAddress} {(r.Spawning ? 0 : 2)}";
                var h = r.Hitbox;
                return r is CameraLockTrigger
                    ? $"{slot} {h.Left.Floor()} {h.Top.Floor()} {h.Right.Floor()} {h.Bottom.Floor()}"
                    : $"{slot} {r.Origin.X.Floor()} {r.Origin.Y.Floor()} -1 -1";
            });
        Console.WriteLine($"{b.Left.Floor()} {b.Right.Floor()-256} {b.Top.Floor()} {b.Bottom.Floor()-224} {contacts} "
            + string.Join(" ", state));
    }
}
"""


@unittest.skipUnless(ROOT and BIN and LEVEL and os.environ.get("XSHARP_TEST_ROM_X3"),
                     "Requires private X3 recordings, package metadata, ROM and .NET tests")
class ManagedLocks(unittest.TestCase):
    def test_stream_order_and_effect_of_missing_native_metadata(self):
        from managed_clock_control import run_control

        tables, rows, records, _ = locks.decode(asm.load_game("X3"), locks.LAYOUTS["X3"])
        rectangles = [records[ptr] for ptr in rows[tables[5]]]
        directory = Path(BIN).resolve(strict=True)
        scenes = {n: load_scene(ROOT, n) for n, *_ in WINDOWS}
        data = [str(directory), *metadata()]
        for name, first, last, _ in WINDOWS:
            data.extend(inputs(scenes[name], first, last))
        data.extend(inputs(scenes[CLIMB], 361, 919, native=False))
        output = iter(run_control(directory, PROGRAM, data))

        def observed():
            v = tuple(map(int, next(output).split()))
            self.assertEqual((len(v) - 5) % 6, 0)
            return v[:5], [v[i:i + 6] for i in range(5, len(v), 6)]

        checked = Counter()
        for name, first, last, expected_contacts in WINDOWS:
            scene = scenes[name]
            for t in range(first, last + 1):
                result = observed()
                self.assertEqual(result, expected(scene, t, rectangles), (name, t))
                checked[name] += result[0][4]
            self.assertEqual(checked[name], expected_contacts, name)
        self.assertEqual(sum(checked.values()), 1435)

        # Missing native events leave the logical lines outside the bounded event list.
        # All lock geometry and request values remain comparable in this control.
        missing, shifted = [], []
        for t in range(361, 920):
            (words, slots) = expected(scenes[CLIMB], t, rectangles)
            actual, seen = observed()
            self.assertEqual(actual, words, t)
            other = [x for x in slots if x[-1] < 0]
            if other:
                missing.append(t)
                self.assertEqual(other, [(0x1D38, 0 if t == 466 else 2, 1224, 1248, -1, -1)])
            locks_only = [x for x in slots if x[-1] >= 0]
            if seen != locks_only:
                shifted.append(t)
                self.assertEqual([x[1:] for x in seen], [x[1:] for x in locks_only], t)
                diffs = [(a[0], b[0]) for a, b in zip(seen, locks_only, strict=True) if a[0] != b[0]]
                self.assertEqual(diffs, [(0x1D38, 0x1D48), (0x1D48, 0x1D58)], t)
        self.assertEqual(missing, list(range(466, 628)))
        self.assertEqual(shifted, list(range(547, 788)))
        self.assertIsNone(next(output, None))


if __name__ == "__main__":
    unittest.main()
