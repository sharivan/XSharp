"""B72. Send the packaged Kuwanger camera event through both loader policies."""
from io import BytesIO
import json
import os
from pathlib import Path
import sys
import unittest
from zipfile import ZipFile

sys.path.insert(0, str(Path(__file__).resolve().parent))
from managed_clock_control import run_control
from managed_field_symbols import DEC29, SYMBOL_CHECK, documents, source_bytes
from test_x1_iceless_camera_managed import SOURCES as CAMERA_SOURCES
from test_x1_kuwanger_entry import INITIAL, LENGTH, path, rest_path


DECEMBER_29 = __name__ == "__main__" and sys.argv[1:] == ["--dec29"]
SOURCES = (*CAMERA_SOURCES,
           "XSharp.Tests/LevelPackageTests.cs",
           "XSharp.Tests/X1IntroCameraLockTests.cs",
           "XSharp/Engine/Content/EnemyContentRegistry.cs",
           "XSharp/Engine/Entities/CameraEventSpawner.cs",
           "XSharp/Engine/Entities/Triggers/BaseTrigger.cs",
           "XSharp/Engine/Entities/Triggers/CameraLockTrigger.cs",
           "XSharp/Engine/Graphics/PrecacheAction.cs",
           "XSharp/Engine/IO/JsonLevelLoader.cs",
           "XSharp/Engine/IO/LevelPackage.cs",
           "XSharp/Engine/IO/LevelEntityLoader.cs",
           "XSharp/Engine/World/Layout.cs",
           "XSharp/Engine/World/Map.cs",
           "XSharpShared/Engine/Collision/CollisionData.cs")


def records(build, *, revision=None):
    yield from documents(build, SOURCES, revision=revision)
    # Read only the two metadata members. Pass the original marker and
    # trigger to LevelEntityLoader in the repository's empty test package.
    raw = source_bytes("XSharp.LevelSandbox/Assets/Levels/X1/07.xlevel", revision=revision)
    with ZipFile(BytesIO(raw)) as archive:
        marker = json.loads(archive.read("events/native.json"))[65]
        entities = json.loads(archive.read("entities/entities.json"))
    if tuple(marker[k] for k in ("type", "id", "subtype", "x", "y")) != (2, 0, 7, 1552, 2720):
        raise ValueError("Expected event 65 of the stage 07 package")
    locks = []
    for item in entities:
        if item["ClassName"] != "trigger_camera_lock":
            continue
        properties = item["Properties"]
        box = properties.get("boudingBox", properties.get("boundingBox"))
        offset = properties["CameraEntryOffset"]
        if all(int(box["origin"][axis]) + int(offset[axis]) == marker[axis] for axis in ("x", "y")):
            locks.append(item)
    if len(locks) != 1:
        raise ValueError("Expected one lock at the region 07 marker")
    yield json.dumps([marker])
    yield json.dumps(locks)
    for route in LENGTH:
        for _, point, *_ in path(route):
            yield f"{point[0]} {point[1]}"


PROGRAM = r"""
#nullable disable
using System.Text.Json.Nodes;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.World;
using XSharp.Engine.Collision;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Triggers;
using XSharp.Engine.Graphics;
using XSharp.Engine.IO;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
""" + SYMBOL_CHECK + r"""
var suite = tests.GetType("XSharp.Tests.LadderGapPhysicsTests", true);
var packages = tests.GetType("XSharp.Tests.LevelPackageTests", true);
string marker = Console.ReadLine();
string locks = Console.ReadLine();
Vector[] Read(int count) => Enumerable.Range(0, count).Select(i =>
{
    int[] xy = Console.ReadLine().Split(' ').Select(int.Parse).ToArray();
    return new Vector(FixedSingle.FromSubpixels(xy[0]), FixedSingle.FromSubpixels(xy[1]));
}).ToArray();
var before = Read(98);
var after = Read(83);
var policies = new[] { "slots", "ordinary", "untagged", "tagged" };
var modes = policies.Append("after");
foreach (string mode in modes.Concat(modes.Select(p => "focus_" + p)).Concat(policies.Select(p => "walk" + p)))
{
    bool walk = mode.StartsWith("walk");
    bool focus = mode.StartsWith("focus_");
    string policy = walk ? mode[4..] : focus ? mode[6..] : mode;
    bool entrance = policy != "after";
    using var fixture = (IDisposable)Activator.CreateInstance(suite);
    var engine = (BaseEngine)suite.GetField("engine", instance).GetValue(fixture);
    engine.UseOriginalObjectSlots = policy is "slots" or "untagged";
    var player = (Player)suite.GetMethod("PinnedX1Player", instance).Invoke(fixture, [(FixedSingle)256]);
    var field = suite.GetMethod("Set", instance);
    field.Invoke(fixture, ["player", engine.Entities.GetReferenceTo<Player>(player)]);
    var camera = engine.Camera;
    camera.FocusOn = null;
    camera.PostThink();
    typeof(BaseEngine).GetProperty(nameof(BaseEngine.World)).SetValue(engine, new World(28, 8));
    field.Invoke(fixture, ["partition", new Partition<Entity>(new Box(0, 0, 2048, 7168), 28, 8)]);
    field.Invoke(fixture, ["cameraConstraints", new List<Vector>()]);
    engine.UpdatePlayerPhysicsBeforeActors = true;
    if (!focus)
    {
        // Exclude effect spawning. The player and terrain still run normally.
        engine.Content.RegisterPlayerEffect(OriginalGame.X1, PlayerEffectKind.DashSmoke, (_, _) => null);
        engine.Content.RegisterPlayerEffect(OriginalGame.X1, PlayerEffectKind.DashSpark, (_, _) => null);
        if (walk)
            foreach (int x in new[] { 1520, 1536, 1552 })
                engine.World.ForegroundLayout.AddMap((x, 2752), CollisionData.SOLID);
        else if (entrance)
            for (int x = 1504; x <= 1680; x += 16)
                engine.World.ForegroundLayout.AddMap((x, 2752), CollisionData.SOLID);
        else
            for (int x = 1568; x <= 1616; x += 16)
                engine.World.ForegroundLayout.AddMap((x, 880), CollisionData.SOLID);
    }
    typeof(BaseEngine).GetProperty(nameof(BaseEngine.CurrentStage)).SetValue(engine, (ushort)7);

    var points = entrance ? before : after;
    int left = entrance ? 1400 : 1501;
    int top = entrance ? 2560 : 765;
    int upper = entrance ? 2560 : 0;
    engine.CameraConstraintsBox = new Box(1280, upper, 512, 2784 - upper);
    player.Origin = (FixedSingle.FromSubpixels(entrance ? 391176 : 417224),
        FixedSingle.FromSubpixels(entrance ? 700208 : 220966));
    player.UpdatePartition(true);
    camera.FocusOn = player;
    camera.SetOrigin((left + 128, top + 128), false);
    camera.RestoreX1Follow(1280, 1536, player.Origin.X.Floor(), (left, top),
        (upper, 2560, player.Origin.Y.Floor()));

    CameraLockTrigger trigger = null;
    int count = 0;
    if (entrance)
    {
        var actions = (Dictionary<string, PrecacheAction>)typeof(BaseEngine)
            .GetField("precacheActions", instance).GetValue(engine);
        foreach (var type in new[] { typeof(CameraEventSpawner), typeof(CameraLockTrigger) })
            actions[type.AssemblyQualifiedName] = new(type) { Called = true };

        var files = (Dictionary<string, JsonNode>)packages.GetMethod("Fixture", hidden).Invoke(null, [false, false]);
        files["level.json"]["game"] = "X1";
        files["level.json"]["stageId"] = 7;
        files["events/native.json"] = JsonNode.Parse(marker);
        files["entities/entities.json"] = JsonNode.Parse(locks);
        using var archive = (MemoryStream)packages.GetMethod("Archive", hidden).Invoke(null, [files]);
        var package = LevelPackage.Read(archive);
        field.Invoke(fixture, ["customLevel", new JsonLevelLoader(package)]);
        foreach (var initialize in LevelEntityLoader.Prepare(package))
            initialize(engine);
        trigger = engine.Entities.OfType<CameraLockTrigger>().Single();
        Console.WriteLine($"LOCK {mode} {trigger.X1RegionIndex ?? 255} {trigger.Spawning} " +
            $"{trigger.Origin.X.Floor()} {trigger.Origin.Y.Floor()} {trigger.Hitbox.Left.Floor()} " +
            $"{trigger.Hitbox.Top.Floor()} {trigger.Hitbox.Right.Floor()} {trigger.Hitbox.Bottom.Floor()}");

        // Both comparisons start with an already admitted event.
        if (!trigger.Spawning && !trigger.Alive)
            trigger.Spawn();
        trigger.NotifySpawn();
        trigger.PostSpawn();
        if (policy == "tagged")
            trigger.X1RegionIndex = 7;
        if (policy == "untagged")
            trigger.X1RegionIndex = null;
        trigger.ApplyLimitsEvent += (_, _) => count++;
        trigger.UpdatePartition(true);
    }
    int tick = 0;
    var advance = player.GetType().GetMethod("Tick", instance);
    while (tick < (walk ? 133 : points.Length))
    {
        if (focus)
            player.Origin = points[tick];
        else
        {
            Keys input = Keys.NONE;
            if (entrance && (!walk || tick < 63))
            {
                if (tick >= 54) input |= Keys.RIGHT;
                if (tick >= 61) input |= Keys.UP;
                if (tick >= 63) input |= Keys.DASH;
                if (tick >= 75) input |= Keys.JUMP;
            }
            else if (!entrance)
            {
                if (tick >= 70 && tick <= 77) input |= Keys.LEFT;
                if (tick >= 80) input |= Keys.RIGHT;
                if (tick >= 74) input |= Keys.DASH;
                if (tick >= 76) input |= Keys.JUMP;
            }
            advance.Invoke(player, [input, true]);
        }
        player.UpdatePartition(true);
        count = 0;
        if (!focus)
            Console.WriteLine($"PLAYER {mode} {tick+1} {player.Origin.X.RawValue/256} {player.Origin.Y.RawValue/256} " +
                $"{player.ControllerVelocity.X.RawValue/256} {player.ControllerVelocity.Y.RawValue/256} {player.State}");
        trigger?.DoFrame();
        camera.PostThink();
        var edge = camera.FollowSnapshot;
        var bounds = engine.CameraConstraintsBox;
        Console.WriteLine($"ENTRY {mode} {++tick} {player.Origin.X.RawValue / 256} {player.Origin.Y.RawValue / 256} " +
            $"{camera.Left.Floor()} {camera.Top.Floor()} {edge.Left ?? bounds.Left.Floor()} " +
            $"{edge.Right ?? (bounds.Right.Floor() - 256)} {edge.Top?.Floor() ?? bounds.Top.Floor()} " +
            $"{(edge.Bottom?.Floor() ?? bounds.Bottom.Floor()) - 224} {bounds.Left.Floor()} " +
            $"{bounds.Right.Floor() - 256} {bounds.Top.Floor()} {bounds.Bottom.Floor() - 224} {count} " +
            $"{camera.PreviousScroll.X.Floor()} {camera.PreviousScroll.Y.Floor()}");
    }
}
"""


POLICIES = ("slots", "ordinary", "tagged", "untagged")


def expected(route, indexed, release=False):
    """Expected published values, with and without X1RegionIndex."""
    previous = INITIAL[route][2:4]
    rows = rest_path(True) if release else path(route)
    for t, (x, y, vx, up, action), (left, top), active, request, hit in rows:
        if route == "before" and t >= 63 and not indexed:
            # Camera.cs sees the new minimum immediately. Normal moving
            # advances eight pixels per visit and reaches it on 79.
            left = min(1536, 1406 + 8 * (t - 62))
            active = 1536, *active[1:]
            if release and t >= 79:
                x = 1544 * 256 + 112
        row = x, y, left, top, *active, *request, int(hit), *previous
        yield t, row, (vx, up, action)
        previous = left, top


@unittest.skipUnless(os.environ.get("XSHARP_TEST_CLOCK_BUILD"), "Requires a supported test build and .NET 9")
class ManagedKuwangerEntry(unittest.TestCase):
    def test_region_writes_under_each_loader_policy(self):
        build = Path(os.environ["XSHARP_TEST_CLOCK_BUILD"]).resolve(strict=True)
        self.check_build(build, revision=DEC29 if DECEMBER_29 else None)

    def check_build(self, build, *, revision=None):
        self.check_rows(run_control(build, PROGRAM, records(build, revision=revision)))

    def check_rows(self, records):
        locks, entries, players = {}, {}, {}
        for line in records:
            fields = line.split()
            if fields[:1] == ["LOCK"]:
                _, mode, index, spawning, *data = fields
                self.assertNotIn(mode, locks)
                locks[mode] = int(index), spawning, *map(int, data)
            if fields[:1] == ["ENTRY"]:
                _, mode, tick, *data = fields
                key = mode, int(tick)
                self.assertNotIn(key, entries)
                entries[key] = tuple(map(int, data))
            if fields[:1] == ["PLAYER"]:
                _, mode, tick, *data, state = fields
                key = mode, int(tick)
                self.assertNotIn(key, players)
                players[key] = (*map(int, data), state)
        self.assertEqual(len(entries), 2 * (4 * 98 + 83) + 4 * 133)
        self.assertEqual(len(locks), 12)
        self.assertEqual(len(players), 4 * (98 + 133) + 83)
        for policy in (*POLICIES, "after"):
            streamed = policy in ("slots", "untagged")
            indexed = policy in ("slots", "tagged")
            initial = (7, "False", 1552, 2720) if streamed else (255, "True", 1536, 2688)
            route = "after" if policy == "after" else "before"
            for prefix in ("", "focus_", "walk"):
                release = prefix == "walk"
                if release and route == "after":
                    continue
                mode = prefix + policy
                if route == "before":
                    self.assertEqual(locks[mode], (*initial, 1536, 2688, 1696, 2752), mode)
                last_x = INITIAL[route][0]
                for t, row, (vx, up, action) in expected(route, indexed, release):
                    key = mode, t
                    self.assertEqual(entries[key], row, key)
                    if prefix != "focus_":
                        # Before Camera.PostThink, the stationary player is
                        # still at the preceding origin on the clipping ticks.
                        x = last_x if release and t >= 64 else row[0]
                        dash, jump = (64, 76) if route == "before" else (75, 77)
                        states = {0: "STAND", 2: "PRE_WALK", 4: "WALK",
                                  20: "PRE_DASH" if t < dash + 3 else "DASH",
                                  6: "JUMP" if t < jump + 3 else "GOING_UP"}
                        self.assertEqual(players[key], (x, row[1], vx, -up, states[action & 255]), key)
                    last_x = row[0]


if __name__ == "__main__":
    unittest.main(argv=[sys.argv[0]] if DECEMBER_29 else None)
