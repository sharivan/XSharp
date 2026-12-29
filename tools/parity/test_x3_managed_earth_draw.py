"""ENG-20261229-07. X3 Earth Commander insertion and Catfish coverage witnesses."""

import os
from pathlib import Path
import unittest

BIN = os.environ.get("XSHARP_TEST_X3_DRAW_MANAGED")
ROOT = os.environ.get("XSHARP_TEST_X3_CAPTURES")
OBJECTS = os.environ.get("XSHARP_TEST_X3_OBJECTS")
PROGRAM = r"""
using System.Reflection;
using System.Runtime.Loader;
using XSharp.Enemies.X3;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Engine.Games;
using XSharp.Engine.Entities;
using XSharp.Engine.IO;
using XSharp.Engine.Levels;
using XSharp.Math.Fixed.Geometry;

string directory = Console.ReadLine()!;
AssemblyLoadContext.Default.Resolving += (context, name) =>
{
    string path = Path.Combine(directory, name.Name + ".dll");
    return File.Exists(path) ? context.LoadFromAssemblyPath(path) : null;
};
var tests = Assembly.LoadFile(Path.Combine(directory, "XSharp.Tests.dll"));
var type = tests.GetType("XSharp.Tests.LadderGapPhysicsTests", true)!;
const BindingFlags instance = BindingFlags.Instance | BindingFlags.NonPublic;
foreach (int available in new[] { 8, 3 })
{
    using var suite = (IDisposable)Activator.CreateInstance(type)!;
    var engine = (BaseEngine)type.GetField("engine", instance)!.GetValue(suite)!;
    void Call(string method, params object[] args) => type.GetMethod(method, instance)!.Invoke(suite, args);
    engine.PlayerProfile = PlayerProfile.X3;
    engine.UpdatePlayerPhysicsBeforeActors = true;
    Call("PrepareDrillReceiver", typeof(EarthCommander), EarthCommander.Data,
        new[] { typeof(EarthCommanderRotor), typeof(EarthCommanderArc), typeof(EarthCommanderFragment),
                typeof(SnesObjectPoolController) });
    Call("Set", "mmx", DispatchProxy.Create<IRomLevelRuntime, Level>());
    if (engine.CurrentGame != OriginalGame.X3) throw new InvalidOperationException();
    var entities = typeof(BaseEngine).GetField("aliveEntities", instance)!;
    entities.SetValue(engine, Activator.CreateInstance(entities.FieldType));
    Call("Set", "sprites", Enumerable.Range(0, Consts.NUM_SPRITE_LAYERS).Select(_ => new List<Sprite>()).ToArray());
    Call("Set", "huds", Enumerable.Range(0, Consts.NUM_SPRITE_LAYERS)
        .Select(_ => new List<XSharp.Engine.Entities.HUD.HUD>()).ToArray());
    engine.Camera.Size = (256, 224);
    engine.Camera.SetOrigin((128, 112), false);
    engine.Player.Origin = (40, 140);
    engine.UseOriginalObjectSlots = true;
    var shots = SnesObjectPoolController.X3EnemyProjectiles(engine).Pool;
    if (available < 8)
    {
        for (int i = 0; i < 8; i++)
            if (!shots.TryAllocate(2000 + i, out _)) throw new InvalidOperationException();
        for (int i = 8 - available; i < 8; i++) shots.Release(2000 + i, (0.25, 0.75));
    }
    var slots = CameraEventSpawner.X3EnemySlots.Pool;
    for (int i = 0; i < 2; i++)
        if (!slots.TryAllocate(3200 + i, out _)) throw new InvalidOperationException();
    var body = engine.Entities.Create<EarthCommander>(
        new { Origin = new Vector(100, 100), SpawnOnCameraColumn = true }).Target;
    if (!CameraEventSpawner.TryReserveX3Enemy(body) || body.CameraEventSlotAddress != 0xD98)
        throw new InvalidOperationException("Unexpected body address");
    body.Spawn();
    body.CreateResources();
    engine.CompleteGameplaySpawns();
    var draws = new Dictionary<Sprite, BaseEngine.MovieDraw>();
    for (int t = 0; t <= 17; t++)
    {
        engine.ObserveMovieDrawQueues(draws);
        var actors = engine.Entities.OfType<EarthCommanderSprite>().Where(a => a.Alive && !a.MarkedToRemove)
            .OrderBy(a => a.ControllerPriority).ToArray();
        foreach (var actor in actors)
        {
            var item = draws[actor];
            if (item.Group != "actors") throw new InvalidOperationException("Unexpected group");
            Console.WriteLine($"{available} {t} {actor.CameraEventSlotAddress} {item.Layer} {item.Order} " +
                $"{(actor.Visible ? 1 : 0)} {actor.CurrentAnimation.CurrentFrame} {(int?)actor.ReleasedQueue ?? -1} " +
                $"{(int?)actor.OriginalObjectPriority ?? -1} {(actor is EarthCommanderArc { Mirrored: true } ? 1 : 0)} " +
                $"{(actor.Direction == Direction.RIGHT ? 1 : 0)} " +
                $"{actor.Origin.X.Floor()-body.Origin.X.Floor()} {actor.Origin.Y.Floor()-body.Origin.Y.Floor()}");
        }
        foreach (var actor in actors)
        {
            actor.PreThink();
            actor.DoFrame();
            actor.PostThink();
        }
        engine.CompleteGameplaySpawns();
    }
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


@unittest.skipUnless(BIN, "Requires isolated X3 enemy metadata and test assemblies")
class EarthDraw(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        from managed_clock_control import run_control
        directory = Path(BIN).resolve(strict=True)
        out = run_control(directory, PROGRAM, [str(directory)], x3_enemies=True)
        cls.records = {}
        for line in out:
            free, t, slot, *fields = map(int, line.split())
            key = (free, t, slot)
            if key in cls.records or len(fields) != 10:
                raise ValueError("Unexpected draw queue observation")
            cls.records[key] = tuple(fields)

    def at(self, free, t):
        return {slot: fields for (k, step, slot), fields in self.records.items() if (k, step) == (free, t)}

    def test_body_rotor_and_two_allocations_of_the_arc_pair(self):
        self.assertEqual(len(self.records), 104)
        for free, first in ((8, 0x1318), (3, 0x1458)):
            parts = [0x0D98, first, first+64, first+128]
            for t in range(18):
                row = self.at(free, t)
                ordered = sorted(row, key=lambda a: row[a][1])
                self.assertEqual(ordered, parts if t >= 10 else parts[:2])
                for k, slot in enumerate(ordered):
                    layer, order, visible, pose, queue, priority, mirror, right, dx, dy = row[slot]
                    self.assertEqual((layer, order, queue, priority), (0, k, -1, -1))
                    self.assertEqual((mirror, right), (int(k == 2), int(k == 2)))
                    self.assertEqual(visible, int(t >= (0, 2, 12, 12)[k]))
                    if t in (12, 13):
                        self.assertEqual((dx, dy), (0, 0))
                        self.assertEqual(pose, ((1, 4, 13, 13) if t == 12 else (2, 5, 14, 14))[k])

    @unittest.skipUnless(ROOT and OBJECTS and os.environ.get("XSHARP_TEST_ROM_X3"),
                         "Requires private X3 Catfish measurements")
    def test_reorder_just_the_four_native_records(self):
        from annotated_routines import load_game
        from linux_x3_object_order import measurements
        from native_obj_order import ink, project
        from native_x3_catfish_scenes import FROST, load_scene, word
        from native_x3_object_order import match, read_events, timeline

        image = load_game("X3")
        folder = Path(OBJECTS)
        measurements(folder, load_scene(ROOT, FROST))
        commands, _, _ = timeline(read_events(folder))
        for display, x, y, native, replacement in (
                (276, 245, 70, (0x0D98, 0x111C), (0x1398, 0x123E)),
                (277, 242, 71, (0x1358, 0x123E), (0x1398, 0x039C)),
                (277, 245, 70, (0x0D98, 0x111C), (0x1358, 0x039C))):
            command = next(c for c in commands if c.start == display-1)
            oam, vram, colors = ((folder/f"{display}-{d}.bin").read_bytes()
                                 for d in ("OAM", "VRAM", "CGRAM"))
            self.assertTrue(match(image, command, oam))
            order = self.at(8, display-264)
            records = list(command.actors)
            self.assertEqual([a.owner for a in records[4:8]], [0x0D98, 0x1318, 0x1358, 0x1398])
            for actor in records[4:8]:
                _, _, visible, pose, _, _, _, right, dx, dy = order[actor.owner]
                self.assertEqual((visible, right, dx, dy), (1, actor.attr >> 6 & 1, 0, 0))
                native_pose = actor.pose & 127
                if actor.owner == 0x1318 and display == 277:
                    self.assertEqual((native_pose, pose), (4, 5))
                else:
                    self.assertEqual(native_pose, pose)
            # The host draws in increasing order. Reverse just these records
            # to read their nearest opaque OBJ contribution first.
            records[4:8] = sorted(records[4:8], key=lambda a: order[a.owner][1], reverse=True)
            for use, expected in ((command.actors, native), (records, replacement)):
                packed = project("X3", image, use, command.camera, command.reserve)
                hits = [(p.owner, word(colors, 2*i)) for p in packed if (i := ink(p.entry, vram, x, y))]
                self.assertEqual(hits[0], expected, (display, x, y))


if __name__ == "__main__":
    unittest.main()
