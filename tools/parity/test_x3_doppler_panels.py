"""R43–46 / B190–193. Compiled X3 door metadata and pre-crossing output."""
import json
import os
from pathlib import Path
import unittest
from zipfile import ZipFile

import annotated_routines as asm


BUILD = os.environ.get("XSHARP_TEST_X3_DOPPLER_B2_MANAGED")
PROGRAM = r"""
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed.Geometry;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.World;
using XSharp.Engine.Players;
using System.Text.Json;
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
typeof(BaseEngine).GetProperty("World")!.SetValue(engine, new World(6, 16));
typeof(BaseEngine).GetProperty("CurrentStage")!.SetValue(engine, (ushort)12);
engine.Camera.NoConstraints = true;
engine.Camera.LeftTop = (1024, 1024);
var player = (Player)type.GetMethod("Target", instance)!.Invoke(suite, null)!;
var actions = (Dictionary<string, PrecacheAction>)typeof(BaseEngine).GetField("precacheActions", instance)!.GetValue(engine)!;
var machineType = Assembly.Load("XSharp.Enemies.X3").GetTypes().Single(t => t.Name == "WeaponDispenser");
foreach (Type target in new[] { typeof(BossDoor), typeof(BossDoorSprite), typeof(DopplerPad), machineType })
    actions[target.AssemblyQualifiedName!] = new PrecacheAction(target) { Called = true };
var contact = typeof(BossDoor).GetMethod("OnStartTrigger", instance)!;
var metadata = typeof(LevelEntityLoader).GetMethod("ApplyMetadata", BindingFlags.Static | BindingFlags.NonPublic)!;
engine.DopplerCompletionMask = 0x7F;
var pad = engine.Entities.Create<DopplerPad>(new {Origin = new Vector(1112, 1298)}).Target;
pad.Pad = 8;
pad.Alive = true;
typeof(DopplerPad).GetMethod("OnThink", instance)!.Invoke(pad, null);
var machine = engine.Entities.Create(machineType, new {Origin = new Vector(800, 1240)}).Target;
machine.Alive = true;
machineType.GetMethod("OnThink", instance)!.Invoke(machine, null);
Console.WriteLine($"live {((IX3RoomDoorLock)pad).BlocksRoomDoor} {((IX3RoomDoorLock)machine).BlocksRoomDoor}");
string? line;
while ((line = Console.ReadLine()) != null)
{
    using var document = JsonDocument.Parse(line);
    var properties = document.RootElement;
    var pos = JsonLevelLoader.Position(properties.GetProperty("origin"));
    var second = properties.GetProperty("secondDoor").GetBoolean();
    var door = engine.AddBossDoor(second ? (byte)128 : (byte)0, pos).Target;
    metadata.Invoke(null, new object?[] { door, properties, null, null, null, null });
    player.Origin = pos + (-10, 3);
    int calls = 0;
    door.StartTriggerEvent += (_, _) =>
    {
        calls++;
        // Stop here, before any scene changes following the measured output.
        door.Locked = true;
    };
    string Reached(BossDoorStyle style)
    {
        door.Style = style;
        var results = "";
        foreach (var (mask, keepPad, keepMachine) in new[] {
            (127, true, true), (127, true, false), (127, false, true),
            (127, false, false), (255, true, true), (0, true, true) })
        {
            engine.DopplerCompletionMask = (byte)mask;
            pad.Alive = keepPad;
            machine.Alive = keepMachine;
            door.Locked = false;
            int before = calls;
            contact.Invoke(door, new object[] { player });
            results += calls - before;
        }
        engine.DopplerCompletionMask = 127;
        return results;
    }
    var supplied = door.Style;
    Console.WriteLine($"{pos.X.Floor()} {door.State} {supplied} {door.Orientation} {door.RoomPanel} " +
        $"{Reached(supplied)} {Reached(BossDoorStyle.Room)}");
}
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


@unittest.skipUnless(BUILD, "Requires the private b278f85d XSharp.Tests output directory")
class DopplerPanels(unittest.TestCase):
    def test_exported_and_forced_room_styles_with_either_or_both_live_lock_owners(self):
        from managed_clock_control import run_control
        directory = Path(BUILD).expanduser().resolve(strict=True)
        with ZipFile(asm.ROOT / "XSharp.LevelSandbox/Assets/Levels/X3/12.xlevel") as level:
            entities = json.loads(level.read("entities/entities.json"))
        doors = [v["Properties"] for v in entities if v["ClassName"] == "boss_door"]
        self.assertTrue(all("Style" not in row for row in doors))
        results = run_control(directory, PROGRAM, [str(directory)] + [json.dumps(row) for row in doors])
        self.assertEqual(results, ["live True True"] + [
            f"{x} READY Standard VERTICAL False 111111 000110" for x in (504, 1272, 2552)
        ])


if __name__ == "__main__":
    unittest.main()
