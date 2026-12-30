"""B72. Stage 05 lock residents, held visits and the restored camera scan."""
from collections import defaultdict
from itertools import groupby
import os
from pathlib import Path
import unittest

import annotated_routines as asm
import native_camera_locks as locks
from native_x3_catfish_scenes import CLIMB, FROST, HEART, TORNADO, load_scene, word
from test_x3_camera_follow import PLAYER, REQUEST, SCROLL
from test_x3_camera_rectangles import SLOTS
from test_x3_catfish_camera import BIN, ROOT, pack, read, samples, tick, xy
from test_x3_catfish_managed_locks import LEVEL, metadata


# Occupied indexes at entry, final sample, occupied records, lock callbacks,
# last sample with a different address when the list is compressed at entry.
CASES = {
    HEART: ((2, 3, 4, 5), 481, 2197, 175, 481),
    CLIMB: ((0, 1, 2, 3, 4, 6), 1363, 2999, 371, 99),
    TORNADO: ((0, 2, 3, 5, 6), 2035, 2446, 0, 388),
    FROST: ((0, 1, 2), 5515, 3171, 0, 0),
}
RESIDENT, COMPACT, RESTART = range(3)


def actors(row, rectangles):
    for a in SLOTS:
        if not row[a]:
            continue
        actor = row[a + 10]
        if actor == 0:
            b = rectangles[row[a + 11]]
            coords = b.left, b.top, b.right, b.bottom
        else:
            if actor not in (4, 0x15, 0x17, 0x18):
                raise AssertionError("Unexpected stage 05 event type")
            coords = word(row, a + 5), word(row, a + 8), -1, -1
        yield (a, row[a + 1], *coords)


def inputs(scene, rectangles, mode):
    visits = samples(scene)
    first = scene.sample(0)
    seeds = list(actors(first, rectangles))
    yield pack(len(visits), *read(first, SCROLL), *read(first, REQUEST), len(seeds), mode)
    for actor in seeds:
        a = actor[0]
        yield pack(*actor, *first[a:a + 16])
    for t in visits:
        row = scene.sample(t)
        # External capsule entry and exit. The host carries its own earlier box.
        signal = {920: 1, 1313: 2}.get(t, 0) if scene.name == CLIMB else 0
        yield pack(tick(scene.sample(t - 1), row), *read(row, SCROLL), *xy(row), row[0x1F2A], signal)


def expected(scene, t, rectangles):
    prior, row = scene.sample(t - 1), scene.sample(t)
    contacts = 0
    if tick(prior, row) and not row[0x1F2A]:
        x, y = read(row, PLAYER)
        for a in SLOTS:
            if prior[a] and prior[a + 10] == 0:
                b = rectangles[prior[a + 11]]
                contacts += b.left <= x < b.right and b.top <= y < b.bottom
    return (*read(row, REQUEST), contacts), list(actors(row, rectangles))


def intervals(times):
    groups = groupby(enumerate(times), key=lambda pair: pair[1] - pair[0])
    result = []
    for _, group in groups:
        values = [t for _, t in group]
        result.append((values[0], values[-1]))
    return result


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
    Call("PrepareCameraLocks", entries, native.RootElement, "X3", true);
    Call("Set", "cameraConstraints", new List<Vector>());
    Call("Set", "partition", new Partition<Entity>(new Box(0, 0, 4096, 4096), 16, 16));
    engine.CameraConstraintsBox = new Box(v[3], v[5], v[4]-v[3]+256, v[6]-v[5]+224);
    var scanner = engine.Entities.OfType<CameraEventSpawner>().Single();
    var regions = engine.Entities.OfType<CameraLockTrigger>().ToArray();
    var all = engine.Entities.Where(r => r is CameraLockTrigger or ChangeDynamicPropertyTrigger
        or BackgroundScrollTrigger).ToArray();
    if (regions.Length != 40 || all.Length != 55) throw new InvalidDataException("Expected stage 05 entries");
    var player = engine.Entities.Create<Player>().Target;
    Call("Set", "player", engine.Entities.GetReferenceTo<Player>(player));
    player.Alive = true;
    player.CheckTouchingEntities = true;
    player.UpdatePartition(true);
    int contacts = 0;
    foreach (var r in regions)
        r.ApplyLimitsEvent += (_, actor) => { if (actor == player) contacts++; };
    engine.Camera.SetOrigin(v[1]+128, v[2]+128, false);
    ((CameraEventScanner) typeof(CameraEventSpawner).GetField("scanner", instance)!.GetValue(scanner)!).Reset(
        (ushort)v[1], (ushort)v[2]);
    var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1D18, 16, 16, engine.CurrentGame);
    byte[] scene = new byte[8192];
    for (int n=0; n<v[7]; n++)
    {
        int[] values = Read(Console.ReadLine()!);
        byte[] raw = Array.ConvertAll(values[6..], k => (byte)k);
        if (v[8] == 2)
        {
            raw.CopyTo(scene, values[0]);
            continue;
        }
        var candidates = all.Where(r =>
        {
            if (r is CameraLockTrigger)
            {
                var h = r.Hitbox;
                return h.Left.Floor() == values[2] && h.Top.Floor() == values[3] &&
                    h.Right.Floor() == values[4] && h.Bottom.Floor() == values[5];
            }
            if (values[4] != -1 || (r is BackgroundScrollTrigger) != (values[16] == 4)) return false;
            var pos = r.ProximitySpawnOrigin;
            return pos.X.Floor() == values[2] && pos.Y.Floor() == values[3];
        }).ToArray();
        if (candidates.Length != 1)
            throw new InvalidOperationException("Expected one matching type-two event");
        var r = candidates[0];
        if (v[8] == 0)
        {
            if (!pool.TryRestoreUntilDeath(r, (ushort)values[0], raw))
                throw new InvalidOperationException("Failed restoring initial slot");
        }
        else
        {
            if (!pool.TryReserveUntilDeath(r, out var slot)) throw new InvalidOperationException("Expected a free slot");
            r.CameraEventSlotAddress = slot.Address;
        }
        r.Spawn();
        if (values[1] != 0)
        {
            engine.spawnedEntities.Remove(r);
            Call("FinishSpawn", r);
        }
    }
    if (v[8] == 2)
        engine.RestartImportedCameraEvents(new HashSet<Type>(), scene);
    Box saved = engine.CameraConstraintsBox;
    for (int t=0;t<v[0];t++)
    {
        int[] a = Read(Console.ReadLine()!);
        contacts = 0;
        if (a[0] != 0)
        {
            engine.Camera.SetOrigin(a[1]+128, a[2]+128, false);
            player.Origin = new Vector(FixedSingle.FromSubpixels(a[3]), FixedSingle.FromSubpixels(a[4]));
            if (a[6] == 1)
            {
                saved = engine.CameraConstraintsBox;
                engine.CameraConstraintsBox = new Box(saved.Left, saved.Top, 256, 224);
            }
            if (a[6] == 2) engine.CameraConstraintsBox = saved;
            if (a[5] == 0)
            {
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


# Fresh scan with no checkpoint actors. Count, last lifetime or marker difference,
# last address difference, and number of type-two actors on the first visit.
RESTARTED = {
    HEART: (1849, 349, 481, 3), CLIMB: (2855, 108, 108, 4),
    TORNADO: (2241, 205, 388, 4), FROST: (3088, 84, 263, 2),
}


@unittest.skipUnless(ROOT and BIN and LEVEL and os.environ.get("XSHARP_TEST_ROM_X3"),
                     "Requires the X3 USA ROM, Catfish recordings, level metadata and managed assemblies")
class Residents(unittest.TestCase):
    def compare(self, scene, rectangles, mode, lines):
        indexes, last, count, touches, compact_end = CASES[scene.name]
        initial = actors(scene.sample(0), rectangles)
        self.assertEqual(tuple((a[0] - 0x1D18) // 16 for a in initial), indexes)
        self.assertEqual(len(lines), last)
        seen = contacts = 0
        differences = defaultdict(list)
        for t, line in enumerate(lines, 1):
            v = tuple(map(int, line.split()))
            self.assertEqual((len(v) - 5) % 6, 0)
            got = [v[i:i + 6] for i in range(5, len(v), 6)]
            words, target = expected(scene, t, rectangles)
            self.assertEqual(v[:5], words, t)
            seen += len(got)
            contacts += v[4]
            if got != target:
                differences["slots"].append(t)
            if sorted(a[1:] for a in got) != sorted(a[1:] for a in target):
                differences["markers"].append(t)
            if t == 1 and mode == RESTART:
                self.assertEqual(len(got), RESTARTED[scene.name][3])
                self.assertEqual({actor[1] for actor in got}, {0} if scene.name == FROST else {2})
                self.assertEqual({actor[1] for actor in target}, {2})
        self.assertEqual(contacts, touches)
        if mode == RESTART:
            count, marker_end, address_end, _ = RESTARTED[scene.name]
        else:
            marker_end = 0
            address_end = compact_end if mode == COMPACT else 0
        self.assertEqual(seen, count)
        self.assertEqual(intervals(differences["slots"]), [(1, address_end)] if address_end else [])
        self.assertEqual(intervals(differences["markers"]), [(1, marker_end)] if marker_end else [])

    def test_resume_at_recorded_addresses_compact_list_and_restart(self):
        from managed_clock_control import run_control

        tables, rows, records, _ = locks.decode(asm.load_game("X3"), locks.LAYOUTS["X3"])
        rectangles = [records[ptr] for ptr in rows[tables[5]]]
        directory = Path(BIN).resolve(strict=True)
        scenes = [load_scene(ROOT, name) for name in CASES]
        runs = [(scene, variant) for variant in (RESTART, RESIDENT, COMPACT) for scene in scenes]
        data = [str(directory), *metadata()]
        for scene, mode in runs:
            data.extend(inputs(scene, rectangles, mode))
        output = run_control(directory, PROGRAM, data)
        offset = 0
        for scene, mode in runs:
            end = offset + len(samples(scene))
            with self.subTest(name=scene.name, mode=mode):
                self.compare(scene, rectangles, mode, output[offset:end])
            offset = end
        self.assertEqual(len(output), 3 * 9394)


if __name__ == "__main__":
    unittest.main()
