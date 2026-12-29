"""R42–48 / B190–195. X3 level-object export and b278f85d factory admission."""
import json
import os
from pathlib import Path
import unittest
import zipfile

import annotated_routines as asm
from native_placements import DIRECTORIES, decode_directory


BUILD = os.environ.get("XSHARP_TEST_X3_DOPPLER_B2_MANAGED")
PROGRAM = r"""
using System.Reflection;
using System.Runtime.Loader;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.IO;

string directory = Console.ReadLine()!;
AssemblyLoadContext.Default.Resolving += (context, name) =>
{
    string path = Path.Combine(directory, name.Name + ".dll");
    return File.Exists(path) ? context.LoadFromAssemblyPath(path) : null;
};
var tests = Assembly.LoadFile(Path.Combine(directory, "XSharp.Tests.dll"));
var type = tests.GetType("XSharp.Tests.CommonEnemyIntegrationTests", true)!;
const BindingFlags instance = BindingFlags.Instance | BindingFlags.NonPublic;
using var suite = (IDisposable)Activator.CreateInstance(type)!;
var engine = (BaseEngine)type.GetField("engine", instance)!.GetValue(suite)!;
type.GetMethod("Set", instance)!.Invoke(suite, new object[] { "mmx", DispatchProxy.Create<IRomLevelRuntime, Level>() });
foreach (string part in new[] { "Enemies", "Bosses" })
{
    var module = Assembly.Load("XSharp." + part + ".X3").GetTypes()
        .Single(t => !t.IsAbstract && typeof(IGameContentModule).IsAssignableFrom(t));
    engine.Content.RegisterModule((IGameContentModule)Activator.CreateInstance(module)!);
}
var registry = engine.Content;
foreach (ushort id in new ushort[] { 0x42, 0x4A })
    Console.WriteLine($"Key {id:X2} {registry.GetDefaultActorType(OriginalGame.X3, id)?.Name}");
void Check(ushort stage, ushort id, ushort variant, int x, int y)
{
    typeof(BaseEngine).GetProperty("CurrentStage")!.SetValue(engine, stage);
    bool enabled = engine.StageObjectEnabled(id);
    bool factory = registry.RegisteredObjects.Any(o => o.Game == engine.CurrentGame &&
        o.EventId == id && (o.Subtype == null || o.Subtype == variant));
    var result = engine.AddObjectEvent(id, variant, (x,y));
    Console.WriteLine($"{engine.CurrentGame} {engine.CurrentStage:X2} {id:X2}/{variant:X2} {enabled} {factory} {result?.GetType().Name ?? "-"}");
}
Check(13, 2, 5, 1920, 2624);
Check(13, 0x5E, 0, 1984, 2576);
Check(13, 0x5F, 8, 2000, 2720);
Check(12, 0x48, 1, 2512, 1088);
Check(12, 0x48, 0, 2688, 1152);
public class Level : DispatchProxy
{
    protected override object? Invoke(MethodInfo? method, object?[]? args)
    {
        if (method!.Name == "get_Type") return (byte)OriginalGame.X3;
        if (method.ReturnType == typeof(void) || !method.ReturnType.IsValueType) return null;
        return Activator.CreateInstance(method.ReturnType);
    }
}
"""


class DopplerObjects(unittest.TestCase):
    @unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires the X3 USA image")
    def test_hatch_is_exported_without_an_entity_but_both_stages_keep_the_object_rows(self):
        stages = decode_directory(asm.load_game("X3"), DIRECTORIES["X3"])
        for stage, total, count, indices in (
            (13, 31, 28, (17, 21, 30)), (12, 84, 75, (12, 29, 53, 54, 56)),
        ):
            path = asm.ROOT / f"XSharp.LevelSandbox/Assets/Levels/X3/{stage:02}.xlevel"
            with zipfile.ZipFile(path) as level:
                entities = json.loads(level.read("entities/entities.json"))
                records = json.loads(level.read("events/native.json"))
            self.assertEqual((len(records), len(entities)), (total, count))
            for i in indices:
                e = stages[stage][2][i]
                self.assertEqual(tuple(records[i][k] for k in ("index", "type", "id", "subtype", "x", "y")),
                                 (i, e.kind, e.selector, e.parameter, e.x, e.y))
                matched = [v for v in entities if v["Properties"].get("origin") == {"x": str(e.x), "y": str(e.y)}]
                if e.kind == 3:
                    obj, = [v["Properties"] for v in matched if v["ClassName"] == "original_object"]
                    self.assertEqual((obj["id"], obj["subid"], obj.get("game")), (e.selector, e.parameter, None))
                elif e.selector == 7:
                    door, = [v["Properties"] for v in matched if v["ClassName"] == "boss_door"]
                    self.assertEqual(door["secondDoor"], bool(e.parameter & 128))
                else:
                    self.assertEqual((e.selector, e.parameter, matched), (6, 0x82, []))

    @unittest.skipUnless(BUILD, "Requires the private b278f85d XSharp.Tests output directory")
    def test_enabled_rows_reach_neither_module_nor_legacy_factory(self):
        from managed_clock_control import run_control
        path = Path(BUILD).expanduser().resolve(strict=True)
        self.assertEqual(run_control(path, PROGRAM, [str(path)]), [
            "Key 42 Hotareeca", "Key 4A VoltKurageil",
            "X3 0D 02/05 True False -", "X3 0D 5E/00 True False -", "X3 0D 5F/08 True False -",
            "X3 0C 48/01 True False -", "X3 0C 48/00 True False -",
        ])


if __name__ == "__main__":
    unittest.main()
