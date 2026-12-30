"""R26/B174. Feed the seven packaged Blizzard Buffalo rows to the compiled X3 loader."""

from hashlib import sha256
from itertools import chain
import json
import os
from pathlib import Path
import sys
import unittest
from zipfile import ZipFile

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import ROOT
from managed_clock_control import run_control
from managed_field_symbols import SYMBOL_CHECK, documents
from test_x3_snow_rider_admission import EVENTS


B2 = "b278f85d130287be3f85d863e2b8356148211937"
PACKAGE = ROOT / "XSharp.LevelSandbox/Assets/Levels/X3/02.xlevel"
DIGEST = "5973de0ed08889b0120e616c025ca99ed10a50946110fc4aba966703bfcbabe3"
SOURCES = (
    "XSharp.Enemies.X3/Roster.cs",
    "XSharp.Enemies.X3/Enemies/Functional/SnowRider.cs",
    "XSharp.Enemies.X3/Enemies/Functional/SnowRiderPilot.cs",
    "XSharp.Enemies.Common/ContentEnemyRegistration.cs",
    "XSharp/Engine/BaseEngine.cs",
    "XSharp/Engine/Content/EnemyContentRegistry.cs",
    "XSharp/Engine/IO/LevelPackage.cs",
    "XSharp/Engine/IO/JsonLevelLoader.cs",
    "XSharp/Engine/IO/LevelEntityLoader.cs",
    "XSharp.Tests/CommonEnemyIntegrationTests.cs",
    "XSharp.Tests/NativeEventActivationTests.cs",
)

PROGRAM = r"""
#nullable disable
using XSharp.Engine;
using XSharp.Engine.IO;
using XSharp.Engine.Content;
using XSharp.Enemies.Common;
using XSharp.Enemies.X3;
using XSharp.Math.Fixed.Geometry;
""" + SYMBOL_CHECK + r"""
var suite=tests.GetType("XSharp.Tests.CommonEnemyIntegrationTests",true);
var register=typeof(X3EnemyRoster).GetMethod("Register",hidden);
var package=LevelPackage.Read(Console.ReadLine());
object Field(Action<BaseEngine> action,string name) =>
    action.Target?.GetType().GetField(name,instance)?.GetValue(action.Target);
var placements=LevelEntityLoader.Prepare(package)
    .Where(a=>Convert.ToInt32(Field(a,"id"))==35 && Field(a,"position") is Vector).ToArray();
Console.WriteLine($"{package.Stage} {placements.Length}");
foreach(bool useSlots in new[]{false,true})
foreach(bool variant in new[]{false,true})
{
 using var fixture=(IDisposable)Activator.CreateInstance(suite);
 var engine=(BaseEngine)suite.GetField("engine",instance).GetValue(fixture);
 object Call(string key,params object[] args)=>suite.GetMethod(key,instance).Invoke(fixture,args);
 Call("PrepareEventSpawning");
 Call("Set","customLevel",new JsonLevelLoader(package));
 Call("Set","<CurrentStage>k__BackingField",package.Stage);
 Call("Set","<CurrentLevelPackage>k__BackingField",package);
 engine.UseOriginalObjectSlots=useSlots;
 Call("PrepareFamily",typeof(SnowRider),new HashSet<Type>());
 var registry=engine.Content;
 register.Invoke(null,[registry]);
 if(variant)
     registry.RegisterSubtype(OriginalGame.X3,35,2,(host,sub,point)=>
         ContentEnemyRegistration.Create(host,SnowRiderPilot.Data,sub,point));
 Console.WriteLine($"{engine.CurrentGame} {useSlots} {variant} {registry.GetDefaultActorType(OriginalGame.X3,35).Name}");
 foreach(var action in placements)
 {
     var origin=(Vector)Field(action,"position");
     action(engine);
     var enemy=engine.Entities.OfType<ContentEnemy>().Single(e=>e.Origin==origin);
     var name=enemy.GetType().Name;
     bool ejected=enemy is SnowRiderPilot pilot && pilot.Ejected;
     Console.WriteLine($"{origin.X.Floor()} {origin.Y.Floor()} {Field(action,"subtype")} {name} {enemy.Subtype} {enemy.SpawnOnNear} {ejected}");
 }
}
"""


class PackagedPilots(unittest.TestCase):
    def test_both_catalogs_preserve_the_form(self):
        self.assertEqual(sha256(PACKAGE.read_bytes()).hexdigest(), DIGEST)
        with ZipFile(PACKAGE) as level:
            raw = json.loads(level.read("events/native.json"))
            objects = json.loads(level.read("entities/entities.json"))
        self.assertEqual([(r["index"], r["x"], r["y"], r["subtype"]) for r in raw
                          if r["type"] == 3 and r["id"] == 35],
                         [(i, x, y, form) for i, _, x, y, form, _ in EVENTS])
        self.assertEqual([row["Properties"] for row in objects
                          if row["ClassName"] == "original_object" and row["Properties"]["id"] == 35],
                         [{"origin": {"x": str(x), "y": str(y)}, "id": 35, "subid": form}
                          for _, _, x, y, form, _ in EVENTS])

    @unittest.skipUnless(os.getenv("XSHARP_TEST_B2_BUILD"), "Set XSHARP_TEST_B2_BUILD for b278f85d")
    def test_original_actions_and_an_exact_subtype_override(self):
        self.assertEqual(sha256(PACKAGE.read_bytes()).hexdigest(), DIGEST)
        build = Path(os.environ["XSHARP_TEST_B2_BUILD"])
        records = chain(documents(build, SOURCES, revision=B2), [str(PACKAGE)])
        lines = iter(run_control(build, PROGRAM, records, x3_enemies=True))
        self.assertEqual(next(lines), "2 7")
        for slots in (False, True):
            for exact in (False, True):
                self.assertEqual(next(lines), f"X3 {slots} {exact} SnowRider")
                for _, _, x, y, form, _ in EVENTS:
                    actor = "SnowRiderPilot" if exact and form == 2 else "SnowRider"
                    self.assertEqual(next(lines), f"{x} {y} {form} {actor} {form} True False")
        self.assertIsNone(next(lines, None))


if __name__ == "__main__":
    unittest.main()
