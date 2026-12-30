"""R36/B184. Follow the original X3/11 placement through the compiled Sandbox plan.

The b278f85d private test build excludes X3GravityWellLightTests.cs (CS0103).
"""
from hashlib import sha256
import json
import os
from pathlib import Path
import sys
import unittest
from zipfile import ZipFile

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import ROOT
from managed_clock_control import run_control
from managed_field_symbols import SANDBOX_CHECK, sandbox_documents

B2 = "b278f85d130287be3f85d863e2b8356148211937"
PACKAGE = ROOT / "XSharp.LevelSandbox/Assets/Levels/X3/11.xlevel"
DIGEST = "8d2255d96d26cbf76c49c60ade51624f0b29ee9427a3b5dc397ec58e37ebb636"
SOURCES = (
    "XSharp.Tests/CommonEnemyIntegrationTests.cs",
    "XSharp.Tests/NativeEventActivationTests.cs",
    "XSharp/Engine/IO/LevelPackage.cs",
    "XSharp/Engine/IO/JsonLevelLoader.cs",
    "XSharp/Engine/IO/LevelEntityLoader.cs",
    "XSharp/Engine/Content/EnemyContentRegistry.cs",
    "XSharp/Engine/BaseEngine.cs",
    "XSharp/Engine/StageProgress.cs",
    "XSharp.Enemies.X3/Module.cs",
    "XSharp.Enemies.X3/Roster.cs",
    "XSharp.Bosses.X3/Module.cs",
)

PROGRAM = r"""
#nullable disable
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.IO;
using XSharp.Engine.Players;
using XSharp.Math.Fixed.Geometry;
""" + SANDBOX_CHECK + r"""
var package = LevelPackage.Read(Console.ReadLine());
var actions = LevelEntityLoader.Prepare(package);
var make = tests.GetType("XSharp.LevelSandbox.SandboxContent", true).GetMethod("CreateModules",hidden);
var fixture = tests.GetType("XSharp.Tests.CommonEnemyIntegrationTests",true);
var route = actions.Single(a => a.Target?.GetType().GetField("id",instance)?.GetValue(a.Target) is ushort id
    && id == 0x5B && a.Target.GetType().GetField("position",instance) != null);
object Field(string name) => route.Target.GetType().GetField(name,instance).GetValue(route.Target);
var point = (Vector)Field("position");
Console.WriteLine($"{Field("id")} {Field("subtype")} {point.X.Floor()} {point.Y.Floor()} {Field("sourceGame")==null}");
foreach (bool slots in new[] {false,true})
{
    using var test = (IDisposable)Activator.CreateInstance(fixture);
    var engine=(BaseEngine)fixture.GetField("engine",instance).GetValue(test);
    object Call(string key, params object[] args) => fixture.GetMethod(key,instance).Invoke(test,args);
    Call("PrepareEventSpawning");
    Call("Set","customLevel",new JsonLevelLoader(package));
    Call("Set","<CurrentStage>k__BackingField",package.Stage);
    Call("Set","<CurrentLevelPackage>k__BackingField",package);
    engine.PlayerProfile = PlayerProfile.X3;
    engine.UseOriginalObjectSlots = slots;
    var modules=(IGameContentModule[])make.Invoke(null,[false,true,false]);
    foreach (var module in modules) engine.Content.RegisterModule(module);
    var content = engine.Content;
    var game = engine.CurrentGame;
    var later = content.GetDefaultActorType(game,0x4A);
    bool present = content.RegisteredObjects.Any(a=>a.Game==game && a.EventId==0x5B);
    int before=engine.Entities.Count;
    route(engine);
    bool ok=content.TryCreate(game,0x5B,engine,0,point,out var actor);
    Console.WriteLine($"{slots} {modules.Length} {game} {engine.CurrentStage} {engine.StageObjectEnabled(0x5B)} {later?.Name} {present} {engine.Entities.Count-before} {ok} {actor==null}");
    int accepted=0;
    content.RegisterSubtype(OriginalGame.X3,0x5B,0,(host,subtype,origin)=>{
        accepted++;
        Console.WriteLine($"{accepted} {host==engine} {subtype} {origin.X.Floor()} {origin.Y.Floor()}");
        return null;
    });
    route(engine);
    if(accepted!=1) throw new InvalidDataException("Expected one subtype lookup");
}
"""


class MosquitusPackage(unittest.TestCase):
    def test_same_marker_in_native_and_authored_lists(self):
        self.assertEqual(sha256(PACKAGE.read_bytes()).hexdigest(), DIGEST)
        with ZipFile(PACKAGE) as archive:
            native = json.loads(archive.read("events/native.json"))
            authored = json.loads(archive.read("entities/entities.json"))
        self.assertEqual((len(native), len(authored)), (92, 89))
        for i, j, event, x, y in ((40, 36, 0x5B, 2752, 1920), (87, 74, 0x4A, 4384, 384)):
            self.assertEqual([native[i][k] for k in ("index", "type", "id", "subtype", "x", "y")],
                             [i, 3, event, 0, x, y])
            self.assertEqual(authored[j], {"ClassName": "original_object", "Properties": {
                "origin": {"x": str(x), "y": str(y)}, "id": event, "subid": 0}})

    @unittest.skipUnless(os.getenv("XSHARP_TEST_B2_BUILD"), "Set XSHARP_TEST_B2_BUILD")
    def test_sandbox_calls_factory_in_both_slot_modes(self):
        build = Path(os.environ["XSHARP_TEST_B2_BUILD"])
        self.assertEqual(sha256(PACKAGE.read_bytes()).hexdigest(), DIGEST)
        records = [*sandbox_documents(build, SOURCES, revision=B2), str(PACKAGE)]
        rows = run_control(build, PROGRAM, records, x3_enemies=True)
        expected = ["91 0 2752 1920 True"]
        for slots in (False, True):
            expected += [f"{slots} 9 X3 11 True VoltKurageil False 0 False True", "1 True 0 2752 1920"]
        self.assertEqual(rows, expected)


if __name__ == "__main__":
    unittest.main()
