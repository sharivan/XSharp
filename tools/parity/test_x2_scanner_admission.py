"""B66. Check the two Centipede placements and their independent package paths."""
from hashlib import sha256
import json
import os
from pathlib import Path
import unittest
from zipfile import ZipFile

from annotated_routines import ROOT
from managed_clock_control import run_control
from managed_field_symbols import SANDBOX_CHECK, sandbox_documents


PACKAGE = ROOT / "XSharp.LevelSandbox/Assets/Levels/X2/05.xlevel"
DIGEST = "4d2c527cb54284e455d70d9362b759ff1c55204d82a5ed972502bf9a505c0926"
SOURCES = (
    "XSharp.Tests/CommonEnemyIntegrationTests.cs",
    "XSharp.Tests/NativeEventActivationTests.cs",
    "XSharp/Engine/IO/LevelPackage.cs",
    "XSharp/Engine/IO/JsonLevelLoader.cs",
    "XSharp/Engine/IO/LevelEntityLoader.cs",
    "XSharp/Engine/Content/EnemyContentRegistry.cs",
    "XSharp/Engine/BaseEngine.cs",
    "XSharp/Engine/AssetPackages.cs",
    "XSharp/Engine/StageProgress.cs",
    "XSharp.Gameplay.X2/Module.cs",
    "XSharp.Tests/X2RoomGraphicsTests.cs",
    "XSharp.Enemies.X2/Module.cs",
    "XSharp.Enemies.X2/Roster.cs",
    "XSharp.Enemies.X2/Enemies/Functional/TargetingScanner.cs",
    "XSharp.Objects.X2/Module.cs",
    "XSharp.Bosses.X2/Module.cs",
)


class ScannerPackage(unittest.TestCase):
    def test_native_owner_and_scanner_are_distinct(self):
        self.assertEqual(sha256(PACKAGE.read_bytes()).hexdigest(), DIGEST)
        with ZipFile(PACKAGE) as archive:
            native = json.loads(archive.read("events/native.json"))
            authored = json.loads(archive.read("entities/entities.json"))
        self.assertEqual((len(native), len(authored)), (119, 111))
        self.assertEqual([e for e in native if e["type"] == 0 and e["id"] == 0x15], [
            dict(index=59, type=0, id=21, subtype=0, x=3960, y=400, match=0, flags=0)])
        self.assertEqual([e for e in native if e["type"] == 3 and e["id"] in (0x3D, 0x41)], [
            dict(index=78, type=3, id=61, subtype=0, x=4240, y=1608, match=0, flags=4)])
        rows = [(i, e["Properties"]) for i, e in enumerate(authored)
                if e["ClassName"] == "original_object" and e["Properties"]["id"] in (21, 61, 65)]
        self.assertEqual(rows, [(66, {"origin": {"x": "4240", "y": "1608"}, "id": 61, "subid": 0})])
        self.assertFalse(any(e.get("Properties", {}).get("origin") == {"x": "3960", "y": "400"}
                             for e in authored))


def inputs(build):
    if sha256(PACKAGE.read_bytes()).hexdigest() != DIGEST:
        raise ValueError("Unexpected X2/05 level")
    yield from sandbox_documents(build, SOURCES)
    yield str(PACKAGE)


PROGRAM = r"""
using System.Text.Json;
using System.Text.Json.Nodes;
using System.IO.Compression;
using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.IO;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Engine.World;
using XSharp.Gameplay.X2;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
#nullable disable
PREAMBLE
#nullable enable
string path = Console.ReadLine()!;
// A variant changes one JSON array in a private memory stream. The stage on disk is read only.
LevelPackage ReadVariant(string? name, int removed)
{
    if (name == null) return LevelPackage.Read(path);
    using var copy = new MemoryStream();
    copy.Write(File.ReadAllBytes(path));
    copy.Position = 0;
    using (var zip = new ZipArchive(copy, ZipArchiveMode.Update, true))
    {
        var entry = zip.GetEntry(name)!;
        JsonArray array;
        using (var input = entry.Open()) array = JsonNode.Parse(input)!.AsArray();
        array.RemoveAt(removed);
        entry.Delete();
        using var output = zip.CreateEntry(name).Open();
        JsonSerializer.Serialize(output, array);
    }
    copy.Position = 0;
    return LevelPackage.Read(copy);
}
var package = ReadVariant(null, 0);
var actions = LevelEntityLoader.Prepare(package);
var noOwner = LevelEntityLoader.Prepare(ReadVariant("events/native.json",59));
var noScanner = LevelEntityLoader.Prepare(ReadVariant("entities/entities.json",66));
bool Plan(Action<BaseEngine> a) => a.Target != null &&
    a.Target.GetType().GetField("position",instance)!=null && a.Target.GetType().GetField("id",instance)!=null;
object Field(Action<BaseEngine> a,string name) => a.Target!.GetType().GetField(name,instance)!.GetValue(a.Target)!;
int Id(Action<BaseEngine> a) => Convert.ToInt32(Field(a,"id"));
Vector Position(Action<BaseEngine> a) => (Vector)Field(a,"position");
string Key(Action<BaseEngine> a) => Plan(a)
    ? $"obj {Id(a)} {Position(a).X.Floor()} {Position(a).Y.Floor()} {Field(a,"subtype")}"
    : $"method {a.Method.MetadataToken}";
Console.WriteLine($"Plans {package.Game} {package.Stage} {package.NativeControllersEnabled} {actions.Count} {noOwner.Count} {noScanner.Count} {actions.Count(Plan)}");
Console.WriteLine($"Keys {actions.Select(Key).SequenceEqual(noOwner.Select(Key))} {actions.Where(a=>!Plan(a)||Id(a)!=61).Select(Key).SequenceEqual(noScanner.Select(Key))}");
foreach(var v in actions.Where(Plan).Where(a=>Id(a)==61 || Id(a)==65 || Id(a)==21 || Position(a).X.Floor()==3960))
    Console.WriteLine($"Selected {Key(v)}");
var type = tests.GetType("XSharp.Tests.CommonEnemyIntegrationTests", true)!;
var scanner = typeof(X2EnemiesModule).Assembly.GetType("XSharp.Enemies.X2.TargetingScanner", true)!;
var moduleFactory = tests.GetType("XSharp.LevelSandbox.SandboxContent",true)!.GetMethod("CreateModules",hidden)!;
// Vary slot reuse, the three native Sandbox switches as a group, and room resource mounting.
for (int mode=0;mode<8;mode++) {
    using var test=(IDisposable)Activator.CreateInstance(type)!;
    var engine=(BaseEngine)type.GetField("engine",instance)!.GetValue(test)!;
    object? Call(string key,params object?[] args)=>type.GetMethod(key,instance)!.Invoke(test,args);
    Call("PrepareEventSpawning");
    Call("Set","customLevel",new JsonLevelLoader(package));
    Call("Set","<CurrentStage>k__BackingField",package.Stage);
    Call("Set","<CurrentLevelPackage>k__BackingField",package);
    engine.PlayerProfile = PlayerProfile.X2;
    engine.PlayerPhysics = PlayerPhysicsProfile.MegaManX2;
    engine.UseOriginalObjectSlots=(mode&1)!=0;
    bool optional=(mode&2)!=0;
    var modules=(IGameContentModule[])moduleFactory.Invoke(null,[optional,optional,optional])!;
    foreach (var module in modules) engine.Content.RegisterModule(module);
    var owners=engine.Content.CreateLevelControllers(OriginalGame.X2,5,engine).ToArray();
    Console.WriteLine($"Controllers {mode} {modules.Length} "+string.Join(" ",owners.Select(o=>o.GetType().Name)));
    var action=actions.Where(Plan).Single(a=>Id(a)==61);
    using var graphics=(IDisposable)Call("PrepareRoomGraphics",(mode&4)!=0)!;
    const string bank = "Objects/X2/TargetingScanner.bin";
    bool loaded = engine.AssetExistsForPrecache(bank);
    if (loaded)
    {
        using var stream = engine.OpenAssetForPrecache(bank);
        var digest = Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(stream));
        if (digest != "080A1D07B0A3BD171E9E017D724D940EF3B9B96DD4EC7F6A990E9B8CB55CE515")
            throw new InvalidDataException("Unexpected scanner bank");
    }
    action(engine);
    int active=engine.Entities.Count(s=>scanner.IsInstanceOfType(s));
    bool child=engine.Content.TryCreate(OriginalGame.X2,65,engine,0,new Vector(4240,1472),out var actor);
    Console.WriteLine($"Actor {mode} {engine.CurrentGame} {engine.CurrentStage} {active} {child} {actor==null} {loaded}");
}

"""


@unittest.skipUnless(os.environ.get("XSHARP_TEST_CLOCK_BUILD"), "Requires the 999a448e .NET 9 test build")
class ScannerAdmission(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        build = Path(os.environ["XSHARP_TEST_CLOCK_BUILD"])
        cls.rows = [line.split() for line in run_control(
            build, PROGRAM.replace("PREAMBLE", SANDBOX_CHECK), inputs(build), x2_enemies=True, x2_gameplay=True)]

    def test_remove_one_record_at_a_time_in_memory(self):
        self.assertEqual(self.rows[:3], [
            ["Plans", "X2", "5", "True", "115", "115", "114", "50"],
            ["Keys", "True", "True"],
            ["Selected", "obj", "61", "4240", "1608", "0"]])
        self.assertEqual(len(self.rows), 19)

    def test_scanner_creation_and_missing_dynamic_child(self):
        for mode in range(8):
            with self.subTest(original_slots=bool(mode & 1), optional=bool(mode & 2), mounted=bool(mode & 4)):
                row = self.rows[4+2*mode]
                self.assertEqual(row[:-1], ["Actor", str(mode), "X2", "5", "1", "False", "True"])
                self.assertIn(row[-1], ("True", "False"))
                expected = os.environ.get("XSHARP_TEST_SCANNER_BANK")
                if expected is not None:
                    self.assertIn(expected, ("0", "1"))
                    self.assertEqual(row[-1], str(expected == "1"))

    def test_level_controller_inventory(self):
        for mode in range(8):
            with self.subTest(mode=mode):
                expected = ["CameraBoundsController", "PlayerAnimationController",
                            "PlayerWeaponController"] if mode & 2 else []
                self.assertEqual(self.rows[3+2*mode], ["Controllers", str(mode), "9", *expected])


if __name__ == "__main__":
    unittest.main()
