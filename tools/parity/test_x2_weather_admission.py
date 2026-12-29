"""B90. The Wire Sponge automatic controller and four shot receivers are independent."""
from hashlib import sha256
import json
import os
from pathlib import Path
import unittest
from zipfile import ZipFile

from annotated_routines import ROOT
from managed_clock_control import run_control
from managed_field_symbols import SYMBOL_CHECK, documents, source_bytes


PACKAGE = ROOT / "XSharp.LevelSandbox/Assets/Levels/X2/02.xlevel"
DIGEST = "843cdae02d1f3ea4d1a2e187ed566a4bd336ef58517d1203f1bd548eea0fe6c9"
EVENTS = [(8, 6, 720, 848), (22, 20, 1456, 864), (72, 65, 3136, 336), (82, 75, 4304, 336)]
MODULES = "XSharp.LevelSandbox/SandboxContent.cs"
SOURCES = (
    "XSharp.Tests/CommonEnemyIntegrationTests.cs",
    "XSharp.Tests/NativeEventActivationTests.cs",
    "XSharp/Engine/IO/LevelPackage.cs",
    "XSharp/Engine/IO/JsonLevelLoader.cs",
    "XSharp/Engine/IO/LevelEntityLoader.cs",
    "XSharp/Engine/Content/EnemyContentRegistry.cs",
    "XSharp/Engine/BaseEngine.cs",
    "XSharp/Engine/StageProgress.cs",
    "XSharp.Gameplay.X2/Module.cs",
    "XSharp.Gameplay.X2/WeatherSelectionController.cs",
    "XSharp.Enemies.X2/Module.cs",
    "XSharp.Enemies.X2/Roster.cs",
    "XSharp.Enemies.X2/Enemies/Functional/SoleSolar.cs",
    "XSharp.Objects.X2/Module.cs",
    "XSharp.Bosses.X2/Module.cs",
)


class WeatherPackage(unittest.TestCase):
    def test_distinct_rows_match_on_id_subtype_and_position(self):
        self.assertEqual(sha256(PACKAGE.read_bytes()).hexdigest(), DIGEST)
        with ZipFile(PACKAGE) as archive:
            native = json.loads(archive.read("events/native.json"))
            authored = json.loads(archive.read("entities/entities.json"))
        self.assertEqual(len(authored), 106)
        self.assertEqual([e["index"] for e in native if e["type"] == 3 and e["id"] == 32],
                         [v[0] for v in EVENTS])
        self.assertEqual([i for i, e in enumerate(authored)
                          if e["ClassName"] == "original_object" and e["Properties"]["id"] == 32],
                         [v[1] for v in EVENTS])
        for i, j, x, y in EVENTS:
            self.assertEqual([native[i][k] for k in ("index", "type", "id", "subtype", "x", "y")],
                             [i, 3, 32, 0, x, y])
            self.assertEqual(authored[j], {"ClassName": "original_object", "Properties": {
                "origin": {"x": str(x), "y": str(y)}, "id": 32, "subid": 0}})
        for i, j, key, sub, x, y in ((10, 8, 26, 2, 904, 952), (73, 66, 43, 0, 3136, 336)):
            self.assertEqual([native[i][k] for k in ("index", "type", "id", "subtype", "x", "y")],
                             [i, 3, key, sub, x, y])
            self.assertEqual(authored[j], {"ClassName": "original_object", "Properties": {
                "origin": {"x": str(x), "y": str(y)}, "id": key, "subid": sub}})
        self.assertEqual(authored[66]["Properties"]["origin"], authored[65]["Properties"]["origin"])


def inputs(build):
    if sha256(PACKAGE.read_bytes()).hexdigest() != DIGEST:
        raise ValueError("Unexpected X2/02 level")
    yield from documents(build, SOURCES)
    yield sha256(source_bytes(MODULES)).hexdigest()
    yield str(PACKAGE)


PROGRAM = r"""
using XSharp.Enemies.Common;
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
// SandboxContent.cs is linked into the test assembly from a different project.
using (var reader = MetadataReaderProvider.FromPortablePdbStream(
    File.OpenRead(Path.Combine(directory, "XSharp.Tests.pdb"))))
{
    var meta = reader.GetMetadataReader();
    var doc = meta.Documents.Select(h => meta.GetDocument(h)).Single(d =>
        meta.GetString(d.Name).Replace('\\','/').EndsWith("/XSharp.LevelSandbox/SandboxContent.cs", StringComparison.Ordinal));
    if (!Convert.ToHexString(meta.GetBlobBytes(doc.Hash)).Equals(Console.ReadLine(), StringComparison.OrdinalIgnoreCase))
        throw new InvalidDataException("Sandbox module registration changed");
}
var type = tests.GetType("XSharp.Tests.CommonEnemyIntegrationTests", true)!;
using var stream = File.OpenRead(Console.ReadLine()!);
var package = LevelPackage.Read(stream);
var actions = LevelEntityLoader.Prepare(package);
Console.WriteLine($"Plan {actions.Count}");
// Run only the selected original_object actions from the unmodified package.
var planned = actions.Where(a => a.Target != null && a.Target.GetType().GetField("position",instance)!=null &&
    a.Target.GetType().GetField("id",instance)!=null).ToArray();
Console.WriteLine($"Plans {planned.Length}");
var moduleFactory = tests.GetType("XSharp.LevelSandbox.SandboxContent",true)!.GetMethod("CreateModules",hidden)!;
// Small combinations use bit 0 for enemies and bit 1 for gameplay.
// With all nine modules, vary the original slot switch and nativeDust independently.
foreach (int mode in Enumerable.Range(0,8)) {
    using var test=(IDisposable)Activator.CreateInstance(type)!;
    var engine=(BaseEngine)type.GetField("engine",instance)!.GetValue(test)!;
    object? Call(string key,params object?[] args)=>type.GetMethod(key,instance)!.Invoke(test,args);
    Call("PrepareEventSpawning");
    Call("Set","customLevel",new JsonLevelLoader(package));
    Call("Set","<CurrentStage>k__BackingField",package.Stage);
    Call("Set","<CurrentLevelPackage>k__BackingField",package);
    engine.PlayerProfile = PlayerProfile.X2;
    engine.PlayerPhysics = PlayerPhysicsProfile.MegaManX2;
    engine.UseOriginalObjectSlots=mode<4 || (mode&1)!=0;
    bool dust=mode>=4 && (mode&2)!=0;
    Console.WriteLine($"Options {mode} {engine.UseOriginalObjectSlots} {dust}");
    if (mode>=4)
    {
        var modules=(IGameContentModule[])moduleFactory.Invoke(null,[false,false,dust])!;
        foreach (var module in modules) engine.Content.RegisterModule(module);
        Console.WriteLine($"Modules {mode} {modules.Length}");
    }
    else
    {
        if ((mode&1)!=0)engine.Content.RegisterModule(new X2EnemiesModule());
        if ((mode&2)!=0)engine.Content.RegisterModule(new X2GameplayModule());
    }
    Console.WriteLine($"Engine {mode} {engine.CurrentGame} {engine.CurrentStage} {engine.StageObjectEnabled(32)}");
    var owners = engine.Content.CreateLevelControllers(OriginalGame.X2,2,engine).ToArray();
    Console.WriteLine($"Owners {mode} "+string.Join(" ",owners.Select(o=>o.GetType().Name)));
    var orbs = new List<Action<BaseEngine>>();
    foreach(var a in planned)
    {
        object Field(string name)=>a.Target!.GetType().GetField(name,instance)!.GetValue(a.Target)!;
        int id=Convert.ToInt32(Field("id"));
        var position=(Vector)Field("position");
        if (id==26 && position.X.Floor()==904 && position.Y.Floor()==952)
        {
            Call("Prepare",typeof(SoleSolar));
            a(engine);
            Console.WriteLine($"Solar {mode} "+engine.Entities.OfType<SoleSolar>().Count());
        }
        if (id==43 && position.X.Floor()==3136 && position.Y.Floor()==336)
        {
            int before=engine.Entities.Count;
            a(engine);
            Console.WriteLine($"Neighbor {mode} "+(engine.Entities.Count-before));
        }
        if (id!=32) continue;
        orbs.Add(a);
        if ((ushort)Field("subtype") != 0 || Field("sourceGame") != null)
            throw new InvalidDataException("Unexpected object route");
        int n=engine.Entities.Count;
        a(engine);
        bool registered=engine.Content.TryCreate(OriginalGame.X2,32,engine,0,position,out var sprite);
        Console.WriteLine($"Event {mode} {id} {position.X.Floor()} {position.Y.Floor()} {engine.Entities.Count-n} {registered} {sprite==null}");
    }
    // A test-only factory reports each lookup and deliberately returns no sprite.
    int accepted = 0;
    engine.Content.RegisterSubtype(OriginalGame.X2,32,0,(which,subtype,origin)=>{
        accepted++;
        Console.WriteLine($"Probe {mode} {origin.X.Floor()} {origin.Y.Floor()} {subtype}");
        return null!;
    });
    foreach(var a in orbs) a(engine);
    if(accepted!=4) throw new Exception("Unexpected route");

}
"""


@unittest.skipUnless(os.environ.get("XSHARP_TEST_CLOCK_BUILD"), "Requires the 999a448e .NET 9 test build")
class WeatherAdmission(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        build = Path(os.environ["XSHARP_TEST_CLOCK_BUILD"])
        cls.lines = [line.split() for line in run_control(build, PROGRAM.replace("PREAMBLE", SYMBOL_CHECK),
                                                          inputs(build), x2_enemies=True, x2_gameplay=True)]

    def rows(self, name, mode):
        return [v[2:] for v in self.lines if v[:2] == [name, str(mode)]]

    def test_full_sandbox_and_small_module_combinations(self):
        self.assertEqual(self.lines[:2], [["Plan", "110"], ["Plans", "39"]])
        for mode in range(8):
            with self.subTest(mode=mode):
                self.assertEqual(self.rows("Engine", mode), [["X2", "2", "True"]])
                self.assertEqual(self.rows("Options", mode),
                                 [[str(mode not in (4, 6)), str(mode in (6, 7))]])
                self.assertEqual(self.rows("Modules", mode), [["9"]] if mode >= 4 else [])
                owners = (["PlayerWeaponController"] if mode in (6, 7) else [])
                if mode >= 2:
                    owners.append("WeatherSelectionController")
                self.assertEqual(self.rows("Owners", mode), [owners])
                self.assertEqual(self.rows("Solar", mode), [["1" if mode not in (0, 2) else "0"]])

    def test_each_orb_fails_dispatch_even_with_the_weather_owner(self):
        for mode in range(8):
            with self.subTest(mode=mode):
                self.assertEqual(self.rows("Event", mode),
                                 [["32", str(x), str(y), "0", "False", "True"] for _, _, x, y in EVENTS])
                self.assertEqual(self.rows("Neighbor", mode), [["0"]])

    def test_registering_the_exact_subtype_sees_the_four_calls(self):
        for mode in range(8):
            self.assertEqual(self.rows("Probe", mode),
                             [[str(x), str(y), "0"] for _, _, x, y in EVENTS])


if __name__ == "__main__":
    unittest.main()
