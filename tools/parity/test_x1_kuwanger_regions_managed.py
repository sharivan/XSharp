"""B72. Project all stage 07 camera records with and without original object slots."""
from io import BytesIO
import json
import os
from pathlib import Path
import sys
import unittest
from zipfile import ZipFile

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
from managed_clock_control import run_control
from managed_field_symbols import DEC29, SYMBOL_CHECK, documents, source_bytes
from test_x1_kuwanger_entry_managed import SOURCES
from test_x1_kuwanger_locks import EVENTS, WRITES, catalog, lifetime_edges, region_edges


DECEMBER_29 = __name__ == "__main__" and sys.argv[1:] == ["--dec29"]


def endpoints(marker, rectangle):
    yield marker.x * 256, marker.y * 256, True
    yield from region_edges(rectangle)


def package(build, regions, *, revision=None):
    paths = (*SOURCES, "XSharp/Engine/NativeX1Terrain.cs")
    yield from documents(build, paths, revision=revision)
    raw = source_bytes("XSharp.LevelSandbox/Assets/Levels/X1/07.xlevel", revision=revision)
    with ZipFile(BytesIO(raw)) as archive:
        events = json.loads(archive.read("events/native.json"))
        entities = json.loads(archive.read("entities/entities.json"))
    markers = [e for e in events if e["type"] == 2 and e["id"] == 0]
    triggers = [e for e in entities if e["ClassName"] == "trigger_camera_lock"]
    if len(markers) != len(triggers) or len(markers) != len(regions):
        raise ValueError("Expected one lock per stage 07 marker")
    for i, (marker, _, rect) in enumerate(regions):
        row = events[EVENTS[i]]
        if tuple(row[k] for k in ("type", "id", "subtype", "x", "y")) != (2, 0, i, marker.x, marker.y):
            raise ValueError(f"Unexpected stage 07 event {marker.index}")
    yield json.dumps(markers)
    yield json.dumps(triggers)


def records(build, regions, *, revision=None):
    yield from package(build, regions, revision=revision)
    for marker, _, rect in regions:
        yield f"{marker.x} {marker.y} {rect.left} {rect.top} {rect.right} {rect.bottom}"
        for x, y, _ in endpoints(marker, rect):
            yield f"{x} {y}"
        for (x, y), _, _ in lifetime_edges(rect):
            yield f"{x} {y}"


PREAMBLE = r"""
#nullable disable
using System.Text.Json.Nodes;
using XSharp.Engine;
using XSharp.Engine.World;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Triggers;
using XSharp.Engine.Graphics;
using XSharp.Engine.IO;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
""" + SYMBOL_CHECK + r"""
var suite = tests.GetType("XSharp.Tests.LadderGapPhysicsTests", true);
var packages = tests.GetType("XSharp.Tests.LevelPackageTests", true);
string markers = Console.ReadLine();
string locks = Console.ReadLine();
int[] Read() => Console.ReadLine().Split(' ').Select(int.Parse).ToArray();
"""


LOAD = r"""
    string mode = original ? "slots" : "ordinary";
    using var fixture = (IDisposable)Activator.CreateInstance(suite);
    var engine = (BaseEngine)suite.GetField("engine", instance).GetValue(fixture);
    engine.UseOriginalObjectSlots = original;
    var player = (Player)suite.GetMethod("PinnedX1Player", instance).Invoke(fixture, [(FixedSingle)256]);
    var field = suite.GetMethod("Set", instance);
    field.Invoke(fixture, ["player", engine.Entities.GetReferenceTo<Player>(player)]);
    engine.Camera.FocusOn = null;
    engine.Camera.PostThink();
    typeof(BaseEngine).GetProperty(nameof(BaseEngine.World)).SetValue(engine, new World(24, 8));
    field.Invoke(fixture, ["partition", new Partition<Entity>(new Box(0, 0, 2048, 6144), 24, 8)]);
    field.Invoke(fixture, ["cameraConstraints", new List<Vector>()]);
    engine.UpdatePlayerPhysicsBeforeActors = true;
    typeof(BaseEngine).GetProperty(nameof(BaseEngine.CurrentStage)).SetValue(engine, (ushort)7);
    var actions = (Dictionary<string, PrecacheAction>)typeof(BaseEngine)
        .GetField("precacheActions", instance).GetValue(engine);
    foreach (var type in new[] { typeof(CameraEventSpawner), typeof(CameraLockTrigger) })
        actions[type.AssemblyQualifiedName] = new(type) { Called = true };

    var files = (Dictionary<string, JsonNode>)packages.GetMethod("Fixture", hidden).Invoke(null, [false, false]);
    files["level.json"]["game"] = "X1";
    files["level.json"]["stageId"] = 7;
    files["events/native.json"] = JsonNode.Parse(markers);
    files["entities/entities.json"] = JsonNode.Parse(locks);
    using var archive = (MemoryStream)packages.GetMethod("Archive", hidden).Invoke(null, [files]);
    var package = LevelPackage.Read(archive);
    field.Invoke(fixture, ["customLevel", new JsonLevelLoader(package)]);
    foreach (var initialize in LevelEntityLoader.Prepare(package))
        initialize(engine);

    var triggers = engine.Entities.OfType<CameraLockTrigger>().ToArray();
    if (triggers.Length != 14) throw new InvalidDataException("Expected 14 stage 07 regions");
"""


PROGRAM = PREAMBLE + r"""
var data = Enumerable.Range(0, 14).Select(i => (bounds: Read(),
    contacts: Enumerable.Range(0, 9).Select(_ => Read()).ToArray(),
    scrolls: Enumerable.Range(0, 8).Select(_ => Read()).ToArray())).ToArray();
foreach (bool original in new[] { true, false })
{
""" + LOAD + r"""
    for (int i = 0; i < data.Length; ++i)
    {
        var (b, contacts, scrolls) = data[i];
        var trigger = triggers.Single(c => c.Hitbox.Left == b[2] && c.Hitbox.Top == b[3] &&
            c.Hitbox.Right == b[4] && c.Hitbox.Bottom == b[5]);
        Console.WriteLine($"REGION {mode} {i} {trigger.X1RegionIndex ?? 255} {trigger.Spawning} " +
            $"{trigger.Origin.X.Floor()} {trigger.Origin.Y.Floor()} {trigger.CameraEntryOffset.HasValue}");
        if (!trigger.Spawning && !trigger.Alive) trigger.Spawn();
        trigger.NotifySpawn();
        trigger.PostSpawn();
        trigger.UpdatePartition(true);
        // Test the rectangle and the retirement callback independently of
        // the camera controller and pool. Only this region visits the player.
        engine.Camera.NoConstraints = true;
        engine.CameraConstraintsBox = new Box(0, 0, 2048, 6144);
        engine.Camera.LeftTop = (b[2], b[3]);
        int count = 0;
        trigger.ApplyLimitsEvent += (_, _) => count++;
        for (int j = 0; j < contacts.Length; ++j)
        {
            var point = contacts[j];
            player.Origin = (FixedSingle.FromSubpixels(point[0]), FixedSingle.FromSubpixels(point[1]));
            player.UpdatePartition(true);
            engine.CameraConstraintsBox = new Box(0, 0, 2048, 6144);
            count = 0;
            trigger.DoFrame();
            var box = engine.CameraConstraintsBox;
            Console.WriteLine($"CONTACT {mode} {i} {j} {count} {box.Left.Floor()} {box.Right.Floor() - 256} " +
                $"{box.Top.Floor()} {box.Bottom.Floor() - 224}");
        }
        for (int j = 0; j < scrolls.Length; ++j)
        {
            var pair = scrolls[j];
            int? failed = trigger.OutsideCameraScroll(pair[0], pair[1]);
            Console.WriteLine($"SCROLL {mode} {i} {j} {failed ?? 32767}");
        }
        engine.CameraConstraintsBox = new Box(0, 0, 2048, 6144);
        // The lowest lock has no extra screen below it. Cross its upper
        // edge so the focus stays within the original 8 by 24 layout.
        foreach (int step in new[] { 0, 1 })
        {
            int y = i == 0 ? b[3] - 319 - step : b[5] + 64 + step;
            engine.Camera.LeftTop = (b[2], y);
            var view = engine.WorldCameraLeftTop;
            bool retired = trigger.TryRetireForCamera();
            Console.WriteLine($"LIFE {mode} {i} {step} {view.X.Floor()} {view.Y.Floor()} " +
                $"{retired} {trigger.KilledOnOffscreen} {trigger.MarkedToRemove} {trigger.Alive}");
        }
    }
}
"""


def expected(regions):
    for mode in ("slots", "ordinary"):
        indexed = mode == "slots"
        for i, (event, _, rect) in enumerate(regions):
            origin = (event.x, event.y) if indexed else (rect.left, rect.top)
            yield "REGION", mode, i, i if indexed else 255, not indexed, *origin, indexed
            for j, (_, _, inside) in enumerate(endpoints(event, rect)):
                # Start from the whole 8 by 24 scene layout. Compare max
                # camera origins, removing viewport width and height once.
                bounds = [0, 1792, 0, 5920]
                if inside:
                    for axis, value in WRITES[i]:
                        bounds[axis] = value
                yield "CONTACT", mode, i, j, int(inside), *bounds
            for j, (_, active, failed) in enumerate(lifetime_edges(rect)):
                yield "SCROLL", mode, i, j, 32767 if active else failed
            for step in (0, 1):
                retiring = indexed and step == 1
                y = rect.top - 319 - step if i == 0 else rect.bottom + 64 + step
                yield "LIFE", mode, i, step, rect.left, y, retiring, retiring, retiring, True


@unittest.skipUnless(os.environ.get("XSHARP_TEST_CLOCK_BUILD") and os.environ.get("XSHARP_TEST_ROM_X1"),
                     "Requires the approved X1 USA image and a supported .NET 9 test build")
class ManagedKuwangerRegions(unittest.TestCase):
    def test_all_package_regions_at_contact_and_retirement_edges(self):
        build = Path(os.environ["XSHARP_TEST_CLOCK_BUILD"]).resolve(strict=True)
        regions = catalog(load_game("X1"))
        inputs = records(build, regions, revision=DEC29 if DECEMBER_29 else None)
        rows = run_control(build, PROGRAM, inputs)
        self.assertEqual(len(rows), 560)
        for actual, fields in zip(rows, expected(regions), strict=True):
            self.assertEqual(actual, " ".join(map(str, fields)))


if __name__ == "__main__":
    unittest.main(argv=[sys.argv[0]] if DECEMBER_29 else None)
