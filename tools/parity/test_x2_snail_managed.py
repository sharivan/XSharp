"""B72. Replay X2 lock contacts and camera motion against the 999a448e test build."""
from hashlib import sha256
from itertools import product
import json
import os
from pathlib import Path
import sys
import unittest
from zipfile import ZipFile

sys.path.insert(0, str(Path(__file__).resolve().parent))
from managed_clock_control import run_control
import native_x2_snail_passage as passage
from native_x2_snail_passage import cliff

BIN = os.environ.get("XSHARP_TEST_CLOCK_BUILD")
PACKAGE = cliff.asm.ROOT / "XSharp.LevelSandbox/Assets/Levels/X2/06.xlevel"
SOURCES = {
    "entities/entities.json": "2c75ad7f5cd6042308bd2cd50ee8a3a2e986add806ce68f455b0c639c9f1504b",
    "events/native.json": "d9aeaf2a1890c6c3e69dbee59cae8bdd86bd06a8a22a92cac800d9189df7fa80",
}


def metadata():
    with ZipFile(PACKAGE) as package:
        entities, native = [package.read(key) for key in SOURCES]
    if any(sha256(raw).hexdigest() != expected
           for raw, expected in zip((entities, native), SOURCES.values(), strict=True)):
        raise ValueError("Expected X2 stage 06 camera and placement metadata from 999a448e")
    selected = {"logic_camera_group", "trigger_camera_lock",
                "trigger_background_scroll", "trigger_change_dynamic_property"}
    rows = [r for r in json.loads(entities) if r["ClassName"] in selected]
    return json.dumps(rows), json.dumps(json.loads(native))


# Limit controller, events/native.json, original object slots and same-visit impact advancement.
MODES = tuple(product((1, 0), repeat=4))


def inputs(streams):
    yield str(Path(BIN).resolve())
    yield from metadata()
    for start, rows in streams.values():
        for mode in MODES:
            line = (*mode[:3], len(rows), mode[3], *start)
            yield " ".join(map(str, line))
            for r in rows:
                x, y = [(n << 8)+f for n, f in zip(r.world, r.fractions)]
                yield f"{x} {y} {int(0x08DF87 in r.events)}"


# Use existing test constructors and the package event loader. Only the player
# coordinates and the two requests from the block come from the CPU route.
PROGRAM = r"""
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.Loader;
using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Triggers;
using XSharp.Engine.Graphics;
using XSharp.Engine.Parity;
using XSharp.Engine.Players;
using XSharp.Engine.World;
using XSharp.Enemies.X2;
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
var host = tests.GetType("XSharp.Tests.CameraConstraintObserverTests", true)!;
const BindingFlags instance = BindingFlags.Instance | BindingFlags.NonPublic;
int[] Read(string s) => Array.ConvertAll(s.Split(' '), int.Parse);
using var data = JsonDocument.Parse(Console.ReadLine()!);
using var native = JsonDocument.Parse(Console.ReadLine()!);
var entries = data.RootElement.EnumerateArray().ToArray();
string? line;
while ((line = Console.ReadLine()) != null)
{
    int[] v = Read(line);
    using var observer = (IDisposable)Activator.CreateInstance(host)!;
    var engine = (BaseEngine)host.GetField("engine", instance)!.GetValue(observer)!;
    var suite = RuntimeHelpers.GetUninitializedObject(type);
    type.GetField("engine", instance)!.SetValue(suite, engine);
    void Call(string name, params object?[] args) => type.GetMethod(name, instance)!.Invoke(suite, args);
    typeof(BaseEngine).GetProperty("RNG")!.SetValue(engine, new RNG(1));
    Call("Set", "spawnedEntities", new EntitySet<Entity>());
    Call("Set", "removedEntities", new EntitySet<Entity>());
    var limits = new X2CameraLimits(4624,4864,512,1280);
    NativeCameraBoundsController? policy = null;
    if (v[0] != 0)
        policy = (NativeCameraBoundsController)host.GetMethod("CreatePolicy", instance)!.Invoke(
            observer, new object[] {limits, limits, false})!;
    else
    {
        typeof(BaseEngine).GetProperty("World")!.SetValue(engine, new World(6, 22));
        var cam = engine.Entities.Create<Camera>(new {Width=(FixedSingle)256, Height=(FixedSingle)224}).Target;
        Call("Set", "camera", engine.Entities.GetReferenceTo(cam));
        var target = engine.Entities.Create<Player>().Target;
        Call("Set", "player", engine.Entities.GetReferenceTo(target));
        cam.FocusOn = target;
    }
    typeof(BaseEngine).GetProperty("World")!.SetValue(engine, new World(6, 22));
    if (engine.World.ForegroundLayout.Width != 5632 || engine.World.ForegroundLayout.Height != 1536) throw new Exception("world");
    var camera = engine.Camera;
    var player = engine.Player;
    Call("PrepareCameraLocks", entries, v[1] != 0 ? native.RootElement : null, "X2", v[2] != 0);
    Call("Set", "partition", new Partition<Entity>(new Box(0, 0, 8192, 4096), 16, 16));
    Call("Set", "cameraConstraints", new List<Vector>());
    engine.CameraConstraintsBox = new Box(4624,512,496,992);
    if (engine.CurrentGame != OriginalGame.X2) throw new Exception("expected X2");
    var alive = (EntitySet<Entity>)engine.AliveEntities;
    if (policy != null)
    {
        policy.Alive = true;
        alive.Add(policy);
    }
    player.Alive = true;
    player.CheckTouchingEntities = true;
    player.CapturePhysics(PlayerPhysicsProfile.MegaManX2);
    engine.PlayerProfile = PlayerProfile.X2;
    player.Origin = (v[5],v[6]);
    player.UpdatePartition(true);
    camera.SetOrigin(v[7]+128,v[8]+128,false);
    var scanner = engine.Entities.OfType<CameraEventSpawner>().Single();
    var locks = engine.Entities.OfType<CameraLockTrigger>().ToArray();
    var all = engine.Entities.Where(r => r is CameraLockTrigger or ChangeDynamicPropertyTrigger
        or BackgroundScrollTrigger).ToArray();
    int contacts = 0;
    foreach (var r in locks)
        r.ApplyLimitsEvent += (_, actor) => { if (actor == player) contacts++; };
    scanner.OnCameraUpdated();
    var precache = (Dictionary<string,PrecacheAction>)typeof(BaseEngine).GetField("precacheActions",instance)!.GetValue(engine)!;
    precache[typeof(CrystalImpact).AssemblyQualifiedName!] = new PrecacheAction(typeof(CrystalImpact)) {Called=true};
    void Admit(Entity obj)
    {
        engine.spawnedEntities.Remove(obj);
        Call("FinishSpawn", obj);
    }
    void Remove(Entity obj)
    {
        engine.removedEntities.Remove(obj);
        Call("FinishRemoval", obj);
    }
    for (int i=1;i<=v[3];i++)
    {
        int[] a = Read(Console.ReadLine()!);
        engine.BeginEntityUpdateFrame();
        contacts = 0;
        policy?.BeforePlayerUpdate(player);
        player.Origin = new Vector(FixedSingle.FromSubpixels(a[0]), FixedSingle.FromSubpixels(a[1]));
        foreach (var r in all.Where(r => r.Spawning).OrderBy(r => r.CameraEventSlotAddress))
            Admit(r);
        if (a[2] == 1) CrystalImpact.Request(false);
        foreach (var impact in engine.Entities.OfType<CrystalImpact>().ToArray())
        {
            if (impact.Spawning && v[4] == 1) Admit(impact);
            if (impact.Alive)
            {
                impact.PreThink();
                impact.DoFrame();
                if (impact.MarkedToRemove) Remove(impact);
            }
            else if (impact.Spawning) Admit(impact);
        }
        foreach (var r in all.Where(r => r.Alive).OrderBy(r => r.CameraEventSlotAddress))
        {
            r.PreThink();
            if (r is ChangeDynamicPropertyTrigger d) d.TryRetireForCamera();
            else r.DoFrame();
            if (r.MarkedToRemove) Remove(r);
        }
        camera.PostThink();
        policy?.OnCameraUpdated();
        foreach (var r in locks.Where(r => r.Alive && r.UsesX2EventSlot).ToArray())
            if (r.TryRetireForCamera()) Remove(r);
        scanner.OnCameraUpdated();
        var drawn = engine.ObserveForegroundScroll();
        var state = engine.CameraConstraintsBox;
        string residents = string.Join(" ", locks.Where(r => r.Alive || r.Spawning)
            .OrderBy(r => r.CameraEventSlotAddress).Select(r => $"{r.CameraEventSlotAddress} {r.Hitbox.Left.Floor()}"));
        Console.WriteLine($"{i} {camera.Left.Floor()} {camera.Top.Floor()} {state.Bottom.Floor()-224} " +
            $"{policy?.RequestedBounds.MaxY ?? -1} {drawn.X.Floor()} {drawn.Y.Floor()} {contacts} " +
            $"{camera.EventScroll.X.Floor()} {camera.PreviousScroll.X.Floor()} {residents}");
    }
}
"""


# The wall-jump branches use native arrivals from the left. The right
# ledge starts with both regions already in view, a different scan order.
DEFAULT = {
    0: ([[1, 33]], [[1, 32]], 8, 51),
    313: ([[287, 313], [322, 363]], [[287, 308], [322, 362]], 298, 73),
    296: ([[287, 334]], [[287, 333]], 298, 73),
}


def cpu_streams():
    p = cliff.position(cliff.settled(cliff.asm.load_game("X2")))
    streams = {0: (cliff.START, cliff.approach(p, count=154))}
    for jump, path in passage.routes().items():
        streams[jump] = (passage.START, [r for r, _ in path[:400]])
    return streams


@unittest.skipUnless(BIN and os.environ.get("XSHARP_TEST_ROM_X2") and PACKAGE.is_file(),
                     "Requires X2 USA, stage 06 package and 999a448e test assemblies")
class ManagedCliff(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.streams = cpu_streams()
        lines = run_control(BIN, PROGRAM, inputs(cls.streams), x2_gameplay=True, x2_enemies=True)
        cls.results = {}
        index = 0
        for route, (_, rows) in cls.streams.items():
            for mode in MODES:
                selected = lines[index:index+len(rows)]
                cls.results[route, mode] = [tuple(map(int, line.split())) for line in selected]
                index += len(rows)
        if index != len(lines):
            raise AssertionError(("Incomplete camera observations", len(lines), index))

    def test_vertical_policy_and_all_marker_contacts(self):
        for (route, mode), actual in self.results.items():
            _, rows = self.streams[route]
            scroll, bounds, peak_at, peak = DEFAULT[route]
            vertical = []
            active = []
            with self.subTest(route=route, mode=mode):
                for r, a in zip(rows, actual, strict=True):
                    self.assertEqual((a[0], a[7]), (r.number, r.events.count(0x02EB8F)))
                    self.assertEqual(a[2], a[6])
                    if mode[0]:
                        self.assertEqual(a[4], r.requested[3])
                    vertical.append(r.world[3]-a[2])
                    if a[3] != r.effective[3]:
                        active.append(r.number)
                self.assertEqual(passage.spans(i+1 for i, delta in enumerate(vertical) if delta),
                                 [] if mode[0] else scroll)
                self.assertEqual(passage.spans(active), [] if mode[0] else bounds)
                if not mode[0]:
                    self.assertEqual(max(map(abs, vertical)), peak)
                    self.assertEqual(vertical[peak_at-1], peak)
                    if route:
                        self.assertEqual([a[2] for a in actual[285:289]], [609, 601, 593, 585])

    def test_live_regions_and_extra_lower_lock(self):
        for (route, mode), actual in self.results.items():
            def residents(i):
                slot = 0x1D18 if mode[2] else 0
                second, third = (slot+16, slot+32) if slot else (0, 0)
                found = [(slot, 4864)]
                if not route or i >= 26:
                    found.append((second, 4960))
                if route and 35 <= i <= (260 if slot else 261):
                    found.append((third, 4720))
                return tuple(v for pair in sorted(found) for v in pair)

            with self.subTest(route=route, mode=mode):
                for a in actual:
                    self.assertEqual(a[10:], residents(a[0]), a[0])

    def test_impact_clock_and_distinct_event_scroll(self):
        for (route, mode), actual in self.results.items():
            start, rows = self.streams[route]
            prior = start[2]
            displayed, event, history = [], [], []
            with self.subTest(route=route, mode=mode):
                for r, a in zip(rows, actual, strict=True):
                    self.assertEqual(a[1], r.world[2] - 3*int(0xE12B in r.events))
                    self.assertEqual((a[8], a[9]), (a[1], prior))
                    if a[5] != r.world[2]:
                        displayed.append(r.number)
                    if a[8] != r.world[2]:
                        event.append(r.number)
                    if r.number > 1 and a[9] != rows[r.number-2].world[2]:
                        history.append(r.number)
                    prior = a[1]
                begin = (87, 137) if route else (49, 99)
                self.assertEqual(passage.spans(displayed), [] if mode[3] else [[i, i+28] for i in begin])
                self.assertEqual(event, [r.number for r in rows if 0xE12B in r.events])
                self.assertEqual(history, [i+1 for i in event])


if __name__ == "__main__":
    unittest.main()
