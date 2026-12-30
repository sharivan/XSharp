"""Optional .NET 9 controls for A15, A16, A17, B72, B85 and B89.

Use an existing 999a448e test build with portable symbols. Only the small
control is compiled, in a temporary directory. The source revision must
be available in local Git. No ROM input or device output is required.
"""
from hashlib import sha256
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import ROOT
from managed_clock_control import run_control
from managed_field_symbols import SYMBOL_CHECK, documents, source_bytes


STAGE = "XSharp.LevelSandbox/Assets/Levels/X2/07.xlevel"
SOURCES = (
    "XSharp.Bosses.X1/EagleBoarding.cs",
    "XSharp.Bosses.X1/EagleRoom.cs",
    "XSharp.Bosses.X2/Controllers/OverdriveRocketControl.cs",
    "XSharp.Bosses.X2/OverdriveRocket.cs",
    "XSharp.Objects.X1/X1AirportGlass.cs",
    "XSharp.Objects.X1/X1AirportPlacements.cs",
    "XSharp.Objects.X1/X1FallingPlatform.cs",
    "XSharp.Tests/BusterProfileTests.cs",
    "XSharp.Tests/CommonEnemyIntegrationTests.cs",
    "XSharp.Tests/ImportedFacingTests.cs",
    "XSharp.Tests/IntroRoadDropTests.cs",
    "XSharp.Tests/LevelReaderTests.cs",
    "XSharp.Tests/NativeEventActivationTests.cs",
    "XSharp.Tests/StagePaletteRetentionTests.cs",
    "XSharp.Tests/X1AirportRoutesTests.cs",
    "XSharp.Tests/X1AirportTests.cs",
    "XSharp.Tests/X2OstrichArrivalTests.cs",
    "XSharp/Engine/BaseEngine.cs",
    "XSharp/Engine/Entities/Camera.cs",
    "XSharp/Engine/Entities/Enemies/Enemy.cs",
    "XSharp/Engine/Entities/Entity.cs",
    "XSharp/Engine/Entities/EntitySet.cs",
    "XSharp/Engine/Entities/Player.cs",
    "XSharp/Engine/Entities/PlayerX1StandPresentation.cs",
    "XSharp/Engine/Entities/Sprite.cs",
    "XSharp/Engine/Entities/Weapons/BusterLemon.cs",
    "XSharp/Engine/Entities/Weapons/BusterWeapon.cs",
    "XSharp/Engine/Entities/Weapons/Weapon.cs",
    "XSharp/Engine/Graphics/Palette.cs",
    "XSharp/Engine/IO/JsonLevelLoader.cs",
    "XSharp/Engine/IO/LevelPackage.cs",
    "XSharp/Engine/IO/StagePaletteWriteMasks.Generated.cs",
    "XSharp/Engine/IO/StagePaletteWrites.cs",
    "XSharp/Engine/PlayerBuster.cs",
    "XSharp/Engine/PlayerProfiles.cs",
    "XSharp/Engine/Players/BusterProfile.cs",
    "XSharp/Engine/Players/PlayerProfile.cs",
    "XSharp/Engine/World/World.cs",
    "XSharp/Engine/X1AirportPrograms.cs",
    "XSharpShared/Engine/Consts.cs",
    "XSharpShared/Engine/PlayerPhysicsProfile.cs",
    "XSharpShared/Engine/StrictMegaManXPhysicsProfile.cs",
    "XSharpShared/Graphics/Color.cs",
    "XSharpShared/Math/Fixed/FixedSingle.cs",
    "XSharpShared/Math/Fixed/Geometry/Box.cs",
    "XSharpShared/Math/Fixed/Geometry/Vector.cs",
)


def requests(build):
    archive = ROOT / STAGE
    if sha256(archive.read_bytes()).digest() != sha256(source_bytes(STAGE)).digest():
        raise ValueError("The stage 07 package differs from the reference")
    yield from documents(build, SOURCES)
    yield str(archive)


PROGRAM = r"""
#nullable disable
using System.Diagnostics;
using System.Globalization;
using System.IO.Compression;
using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Engine.IO;
using XSharp.Engine.Players;
using XSharp.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

""" + SYMBOL_CHECK + r"""
string archive = Console.ReadLine();
var suite = tests.GetType("XSharp.Tests.CommonEnemyIntegrationTests", true);
Type Actor(string module, string name) => AssemblyLoadContext.Default
    .LoadFromAssemblyPath(Path.Combine(directory, module + ".dll")).GetType(module + "." + name, true);

object Invoke(object owner, string name, params object[] args) =>
    owner.GetType().GetMethod(name, instance).Invoke(owner, args);

void Tick(Entity entity) => suite.GetMethod("TickRecoveryActor", hidden).Invoke(null, [entity]);

IDisposable Prepare(Type type, string sheet, int poses, out BaseEngine engine, out Player player)
{
    var fixture = (IDisposable)Activator.CreateInstance(suite);
    engine = (BaseEngine)suite.GetField("engine", instance).GetValue(fixture);
    Invoke(fixture, "PrepareEventSpawning");
    engine.PlayerProfile = PlayerProfile.X1Strict;
    engine.PlayerBuster = BusterProfile.X1Strict;
    engine.Camera.NoConstraints = true;
    engine.Camera.SetOrigin(6104, 232, false);
    player = (Player)Invoke(fixture, "Target");
    engine.PlayerPhysics = engine.PlayerProfile.Physics;
    player.CapturePhysics(engine.PlayerPhysics);
    suite.GetMethod("PrepareFacingSprite", instance).MakeGenericMethod(type)
        .Invoke(fixture, [sheet, "Original", poses]);
    return fixture;
}

Sprite Spawn(IDisposable fixture, BaseEngine engine, Type type, Vector origin, int? subtype = null)
{
    var sprite = (Sprite)engine.Entities.Create(type, null).Target;
    if (subtype.HasValue)
        type.GetProperty("Subtype", instance).SetValue(sprite, (ushort)subtype.Value);
    sprite.Origin = origin;
    sprite.Spawn();
    Invoke(fixture, "FinishSpawn", sprite);
    sprite.Origin = origin;
    return sprite;
}

void Set(object owner, string name, object value) =>
    owner.GetType().GetField(name, instance).SetValue(owner, value);

FixedSingle Sub(int whole, int fraction) => FixedSingle.FromSubpixels(256 * whole + fraction);

// A device-free fixture lacks the presentation program. Accept exactly the
// expected call site after the state change and propagate every other error.
void UntilProgram(BaseEngine engine, Type owner, string method, int line, Action action)
{
    try { action(); }
    catch (TargetInvocationException failure) when (failure.GetBaseException() is NullReferenceException &&
                                                  engine.AirportPrograms == null)
    {
        var frame = new StackTrace(failure.GetBaseException(), true).GetFrame(0);
        if (frame.GetMethod().DeclaringType == owner && frame.GetMethod().Name == method &&
            frame.GetFileLineNumber() == line)
            return;
        throw;
    }
    throw new InvalidOperationException("Missing presentation boundary " + method);
}

void Takeoff()
{
    Type type = Actor("XSharp.Objects.X1", "X1FallingPlatform");
    using var fixture = Prepare(type, "X1 Airport lift", 10, out var engine, out var player);
    engine.Camera.SetOrigin(5451, 265, false);
    player.Health = 13;
    var support = Spawn(fixture, engine, type, (5440, Sub(288, 220)));
    foreach (int y in new[] { 264, 265, 283, 284, 285, 302, 303, 304 })
    {
        player.Origin = (5440, y);
        object side = Invoke(support, "Resolve", player);
        Console.WriteLine($"side {y} {side} {player.Origin.Y.Floor()}");
    }
    foreach (int rate in new[] { -1299, 0, 64 })
    {
        support.Origin = (5440, Sub(288, 220));
        support.Velocity = Vector.NULL_VECTOR;
        player.Origin = (Sub(5451, 96), Sub(260, 188));
        player.Velocity = (0, Sub(0, rate));
        type.GetProperty("Phase", instance).SetValue(support, 4);
        Set(support, "contact", Direction.DOWN);
        UntilProgram(engine, type, "OnThink", 99, () => Invoke(support, "OnThink"));
        if (support.Origin.Y != Sub(289, 28) || player.Origin.Y != Sub(rate < 0 ? 260 : 261, 188))
            throw new InvalidOperationException("Unexpected carry or fraction");
        Console.WriteLine($"carry {rate} {support.Origin.Y.Floor()} {player.Origin.Y.Floor()}");
    }
}

void Panels(int index, int visit)
{
    Type type = Actor("XSharp.Objects.X1", "X1AirportGlass");
    using var fixture = Prepare(type, "X1 Glass test", 1, out var engine, out var player);
    Invoke(fixture, "PrepareBusterSheet");
    Invoke(fixture, "PrepareEnemyExplosion");
    var sounds = (Dictionary<string, int>)typeof(BaseEngine).GetField("precachedSoundsByName", instance).GetValue(engine);
    sounds["Small Hit"] = 0;
    player.Health = 16;
    int x = index == 39 ? 1416 : 1912;
    int sign = index == 39 ? -1 : 1;
    engine.Camera.SetOrigin((index == 39 ? 1376 : 1632) + 128, 640, false);
    player.Origin = (x + 28 * sign, 611);
    player.Direction = sign < 0 ? Direction.RIGHT : Direction.LEFT;
    var center = Spawn(fixture, engine, type, (1664, 632), 128);
    var panel = Spawn(fixture, engine, type, (x, 608), index == 39 ? 0 : 1);
    Tick(panel);
    Set(center, "initialized", true);
    Set(center, "collapsing", true);
    Set(center, "mapDelay", 2);
    Set(center, "pair", visit == 48 ? 7 : 8);
    Tick(center);
    Tick(panel);
    bool cleared = (bool)type.GetProperty("Cleared", instance).GetValue(panel);
    if (panel.MarkedToRemove || panel.Health != 2 || (int)type.GetField("mapDelay", instance).GetValue(center) != 1)
        throw new InvalidOperationException("Unexpected panel state");
    var shot = engine.ShootLemon(player, player.Origin, false, 42).Target;
    if (!engine.spawnedEntities.Remove(shot))
        throw new InvalidOperationException("Missing pellet");
    Invoke(fixture, "FinishSpawn", shot);
    shot.CheckTouchingEntities = shot.KillOnOffscreen = false;
    shot.Origin = (x + 12 * sign, 608);
    UntilProgram(engine, type, "OnTakeDamagePost", 134, () => Tick(panel));
    Console.WriteLine($"panel {index} {visit} {cleared} {panel.Health.Floor()}");
}

void Boarding(int start, string mode)
{
    Type type = Actor("XSharp.Bosses.X1", "EagleBoarding");
    using var fixture = Prepare(type, "X1 Airport boarding", 10, out var engine, out var player);
    var deck = Spawn(fixture, engine, type, (6208, 352));
    var camera = engine.Camera;
    int left = start - 128;
    int fx = start == 6212 ? 112 : 140, fy = start == 6212 ? 9 : 16;
    bool follow = mode != "actor";
    player.Health = 9;
    player.Origin = (Sub(start, fx), Sub(339, fy));
    player.BeginEncounterHold(deck);
    if (!player.IsEncounterHeldBy(deck))
        throw new InvalidOperationException("Missing boarding hold");
    var phase = type.GetProperty("Phase", instance);
    phase.SetValue(deck, Enum.Parse(phase.PropertyType, "Moving"));
    Set(deck, "segment", 0);
    Set(deck, "delay", 64);

    if (follow)
    {
        typeof(BaseEngine).GetProperty("World", instance)
            .SetValue(engine, new XSharp.Engine.World.World(4, 28));
        typeof(BaseEngine).GetField("cameraConstraints", instance).SetValue(engine, new List<Vector>());
        engine.CameraConstraintsBox = new Box(5584, 0, 1072, 511);
        engine.NoCameraConstraints = camera.NoConstraints = false;
        camera.FocusOn = player;
        camera.SetOrigin(left + 128, 371, false);
        Set(camera, "followLeft", mode == "unset" ? null : (int?)(mode == "old" ? 5584 : 5984));
        Set(camera, "followRight", mode == "measured" ? left - 2 : 6400);
        if (!(bool)Invoke(camera, "UsesX1HorizontalFollow", player))
            throw new InvalidOperationException("Expected X1 strict follow");
        type.Assembly.GetType("XSharp.Bosses.X1.EagleRoom", true)
            .GetMethod("SetBounds", hidden).Invoke(null, [deck.Origin, 5984, 5984, null]);
        if (mode != "measured")
            camera.PostThink();
        var pair = camera.FollowSnapshot;
        Console.WriteLine($"limits {mode} {start} {camera.Left.Floor()} {pair.Left} {pair.Right}");
    }

    int previous = start;
    for (int visit = 17; visit <= 228; visit++)
    {
        if (follow) Tick(player);
        Tick(deck);
        if (follow) camera.PostThink();
        int x = player.Origin.X.Floor(), y = player.Origin.Y.Floor();
        if (player.Origin.X != Sub(x, fx) || player.Origin.Y != Sub(y, fy))
            throw new InvalidOperationException("Rider fraction changed");
        if (visit < 80 && previous != x)
            Console.WriteLine($"clip {mode} {start} {visit} {x}");
        previous = x;
        if (visit is 17 or 227 or 228)
            Console.WriteLine($"ride {mode} {start} {visit} {deck.Origin.X.Floor()} {deck.Origin.Y.Floor()} {x} {y}");
    }
}

void Transfer()
{
    Type reader = tests.GetType("XSharp.Tests.LevelReaderTests", true);
    Type memoryTexture = reader.GetNestedType("MemoryTexture", BindingFlags.NonPublic);
    Type memoryPalette = reader.GetNestedType("MemoryPalette", BindingFlags.NonPublic);
    Type source = typeof(JsonLevelLoader).GetNestedType("PaletteSource", BindingFlags.NonPublic);
    var write = source.GetMethod("WriteRows", instance);
    object Make(Type type, params object[] parameters) =>
        Activator.CreateInstance(type, instance, null, parameters, null);
    Palette Bank(int index)
    {
        var texture = (ITexture)Make(memoryTexture, 256, 1, (Format)0);
        return (Palette)Invoke(Make(memoryPalette, texture, index, "bank" + index, 256), "Initialize");
    }

    using var level = ZipFile.OpenRead(archive);
    JsonDocument Read(ZipArchive file, string name)
    {
        using var data = file.GetEntry(name).Open();
        return JsonDocument.Parse(data);
    }

    using var metadata = Read(level, "level.json");
    var selectors = StagePaletteWrites.Read(metadata.RootElement, level.GetEntry("events/native.json") != null);
    if (!selectors.TryGetRows(2, false, out byte rows) || rows != 0x42)
        throw new InvalidOperationException("Unexpected arena mask");
    using var index = Read(level, "resources/index.json");
    Color[] LowerBank(int obj, int key, string layer)
    {
        var entry = index.RootElement.EnumerateArray().Single(row =>
            row.GetProperty("objectTile").GetInt32() == obj &&
            row.GetProperty("backgroundTile").GetInt32() == 0 &&
            row.GetProperty("palette").GetInt32() == key);
        using var packed = level.GetEntry(entry.GetProperty("path").GetString()).Open();
        using var nested = new ZipArchive(packed, ZipArchiveMode.Read);
        using var doc = Read(nested, "palettes/" + layer + "Palette.json");
        var selected = doc.RootElement.GetProperty("colors");
        var result = new Color[256];
        for (int i = 0; i < 128; i++)
        {
            var value = uint.Parse(selected[i].GetString().AsSpan(1), NumberStyles.HexNumber,
                                   CultureInfo.InvariantCulture);
            result[i] = Color.FromRgba(value);
        }
        return result;
    }
    foreach (int obj in new[] { 9, 12 })
    foreach (string layer in new[] { "Foreground", "Background" })
    {
        var fresh = LowerBank(obj, 2, layer);
        object owner = Make(source, fresh, 256, false);
        foreach (int prior in new[] { 4, 5, 6, 7 })
        foreach (bool same in new[] { false, true })
        {
            var before = LowerBank(obj, prior, layer);
            using var previous = Bank(0);
            using var other = Bank(1);
            var target = same ? previous : other;
            for (int i = 0; i < 128; i++)
                previous.SetColor(previous.Texture, i, before[i]);
            write.Invoke(owner, [previous, target, rows]);
            int[] counts = new int[8];
            for (int i = 0; i < 128; i++)
            {
                var current = target.GetColor(i);
                if (!current.Equals(((rows & (1 << (i / 16))) != 0 ? fresh : before)[i]))
                    throw new InvalidOperationException("Unexpected retained row");
                if (i % 16 != 0 && !current.Equals(fresh[i]))
                    counts[i / 16]++;
            }
            Console.WriteLine($"rows {obj} {layer} {prior} {same} {string.Join(',', counts)}");
            write.Invoke(owner, [previous, target, (byte)255]);
            if (Enumerable.Range(0, 128).Any(i => !target.GetColor(i).Equals(fresh[i])))
                throw new InvalidOperationException("Full replacement differs");
        }
    }
}

Transfer();
Takeoff();
foreach (int index in new[] { 39, 46 })
foreach (int visit in new[] { 48, 54 })
    Panels(index, visit);
foreach (string mode in new[] { "actor", "unset", "old", "measured" })
foreach (int start in mode == "actor" ? new[] { 6208, 6212, 6249 } : new[] { 6212, 6249 })
    Boarding(start, mode);
"""


@unittest.skipUnless(os.environ.get("XSHARP_TEST_CLOCK_BUILD"), "Supply the local 999a448e test build and .NET 9")
class ManagedFieldChecks(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        build = Path(os.environ["XSHARP_TEST_CLOCK_BUILD"]).resolve(strict=True)
        cls.lines = run_control(build, PROGRAM, requests(build))

    def records(self, kind):
        return [line for line in self.lines if line.startswith(kind + " ")]

    def test_ostrich_row_writer(self):
        expected = {
            4: "0,0,15,13,12,0,0,0",
            5: "0,0,15,13,12,0,0,0",
            6: "0,0,15,13,12,15,0,15",
            7: "10,0,15,13,12,15,0,15",
        }
        self.assertEqual(self.records("rows"), [
            f"rows {obj} {layer} {prior} {same} {counts}"
            for obj in (9, 12) for layer in ("Foreground", "Background")
            for prior, counts in expected.items() for same in (False, True)
        ])

    def test_guard_collapse_reaches_the_damage_callback(self):
        self.assertEqual(self.records("panel"), [
            f"panel {index} {visit} False 1" for index in (39, 46) for visit in (48, 54)
        ])

    def test_platform_center_and_carry(self):
        self.assertEqual(self.records("side"), [
            "side 264 NONE 264", "side 265 DOWN 265", "side 283 DOWN 275", "side 284 UP 284",
            "side 285 UP 285", "side 302 UP 302", "side 303 UP 303", "side 304 NONE 304",
        ])
        self.assertEqual(self.records("carry"), [
            "carry -1299 289 260", "carry 0 289 261", "carry 64 289 261",
        ])

    def test_boarding_and_camera_follow(self):
        self.assertEqual(self.records("limits"), [
            "limits unset 6212 6076 5984 5984", "limits unset 6249 6113 5984 5984",
            "limits old 6212 6076 5984 5984", "limits old 6249 6113 5984 5984",
            "limits measured 6212 6084 5984 6082", "limits measured 6249 6121 5984 6119",
        ])
        self.assertEqual(self.records("clip"), [
            "clip unset 6249 33 6232", "clip old 6249 33 6232", "clip measured 6249 77 6247",
            "clip measured 6249 78 6245", "clip measured 6249 79 6243",
        ])
        result = {
            "actor": ((6208, 6048), (6212, 6052), (6249, 6089)),
            "unset": ((6212, 6052), (6249, 6072)),
            "old": ((6212, 6052), (6249, 6072)),
            "measured": ((6212, 6052), (6249, 6083)),
        }
        rides = []
        for mode, paths in result.items():
            for start, end in paths:
                rides.append(f"ride {mode} {start} 17 6208 351 {start} 338")
                rides.extend(f"ride {mode} {start} {visit} 6048 221 {end} 208" for visit in (227, 228))
        self.assertEqual(self.records("ride"), rides)


if __name__ == "__main__":
    unittest.main()
