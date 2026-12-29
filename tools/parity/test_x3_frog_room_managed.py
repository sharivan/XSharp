"""B141. Compare the stage-04 room wait against the managed Frog and Hotareeca."""
from collections import defaultdict
from copy import deepcopy
import os
from pathlib import Path
import unittest

import annotated_routines as asm
from test_x3_frog_room import BODY, VEHICLE, foreground, markers, material
from test_x3_frog_room_exit import advance, board, motion


BIN = os.environ.get("XSHARP_TEST_X3_WALL_MANAGED")
# On foot, mounted, suppress the world check on the admission visit, one visit early.
BASE = ((1, 13), (1, 0), (1, -1), (0, 13), (0, 0))
EXITS = ((-1, 83, 1), (-1, 83, 2), (-1, 84, 1), (-1, 84, 2), (13, 24, 1), (13, 27, 1))
RUNS = (tuple((mode, right, -1, 0) for mode, right in BASE + ((2, 13), (2, 0), (3, 13), (3, 0)))
        + tuple((1, *case) for case in EXITS))


def native(p):
    return (motion(p), (p.word(BODY + 5), p.word(BODY + 8)), p.byte(BODY + 2),
            bool(p.byte(VEHICLE + 43) & 4), bool(p.byte(0x0CD3) & 64), bool(p.byte(0x0A46)))


def tracks(base, event):
    """Reuse common prefixes. Replay three visits for each Up+Jump variation."""
    ready = {mounted: board(base, event, mounted) for mounted in (0, 1)}
    cuts = {}
    result = {}
    for mounted, press in BASE:
        p = deepcopy(ready[mounted])
        data = []
        for t in range(88):
            if mounted and any((press, t) == case[:2] for case in EXITS):
                cuts[press, t] = deepcopy(p)
            advance(p, t, press)
            data.append(native(p))
        result[mounted, press, -1, 0] = data
    for press, chord, duration in EXITS:
        data = result[1, press, -1, 0][:chord]
        p = deepcopy(cuts[press, chord])
        for t in range(chord, chord + 3):
            advance(p, t, press, chord, duration)
            data.append(native(p))
        result[1, press, chord, duration] = data
    return result


PROGRAM = r"""
using System.Reflection;
using System.Linq.Expressions;
using System.Runtime.Loader;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Games;
using XSharp.Engine.Graphics;
using XSharp.Engine.IO;
using XSharp.Engine.Players;
using XSharp.Engine.World;
using XSharp.Math.Fixed.Geometry;

string directory = Console.ReadLine()!;
AssemblyLoadContext.Default.Resolving += (context, name) =>
{
    string path = Path.Combine(directory, name.Name + ".dll");
    return File.Exists(path) ? context.LoadFromAssemblyPath(path) : null;
};
const BindingFlags instance = BindingFlags.Instance | BindingFlags.NonPublic;
var tests = Assembly.LoadFile(Path.Combine(directory, "XSharp.Tests.dll"));
var type = tests.GetType("XSharp.Tests.LadderGapPhysicsTests", true)!;
var enemyType = Assembly.Load("XSharp.Enemies.X3").GetType("XSharp.Enemies.X3.Hotareeca", true)!;
var enter = enemyType.GetMethod("EnterRoom", instance)!;
// Read only the logical entry state. Access instance fields directly,
// since the static enemy definition requires the art package.
var actor = Expression.Parameter(enemyType);
Func<object, object?> Read(string name)
{
    var target = Expression.Parameter(typeof(object));
    var value = Expression.Field(Expression.Convert(target, enemyType), name);
    return Expression.Lambda<Func<object, object?>>(Expression.Convert(value, typeof(object)), target).Compile();
}
var wait = Read("entryWait");
var stage = Read("entry");
var owns = Read("ownsRoom");
var initialize = Expression.Lambda(
    Expression.Assign(Expression.Field(actor, "depthOrigin"), Expression.Constant(1392)), actor).Compile();
var controls = enemyType.GetMethod("ControlsPlayer")!;
string? line;
while ((line = Console.ReadLine()) != null)
{
    int[] v = Array.ConvertAll(line.Split(' '), int.Parse);
    using var suite = (IDisposable)Activator.CreateInstance(type)!;
    var engine = (BaseEngine)type.GetField("engine", instance)!.GetValue(suite)!;
    void Set(string key, object value) => type.GetMethod("Set", instance)!.Invoke(suite, new object[] { key, value });
    bool mounted = v[0] != 0;
    var sw = type.GetMethod("PrepareFrogSwim", instance)!.Invoke(suite, new object[] {4400,1439})!;
    var armor = (ChimeraRideArmor)sw.GetType().GetField("Item1")!.GetValue(sw)!;
    var pilot = armor.Rider;
    Set("player", engine.Entities.GetReferenceTo<Player>(pilot));
    Set("mmx", DispatchProxy.Create<IRomLevelRuntime, Level>());
    engine.PlayerPhysics = PlayerPhysicsProfile.MegaManX3;
    engine.PlayerProfile = PlayerProfile.X3;
    pilot.CapturePhysics(PlayerPhysicsProfile.MegaManX3);
    var world = new World(7,20);
    typeof(BaseEngine).GetProperty("World")!.SetValue(engine, world);
    int ii = 4;
    for (int y = 1344; y <= 1504; y += 16)
        for (int x = 4352; x <= 4608; x += 16)
        {
            var cell = (CollisionData)v[ii++];
            if ((int)cell != 0) world.ForegroundLayout.AddMap((x, y), cell);
        }
    engine.Camera.LeftTop = (4352,1280);
    pilot.Origin = mounted ? (4400,1439) : (4400,1455);
    pilot.GetType().GetMethod("EnableVehicleCollisions", instance)!.Invoke(pilot, null);
    pilot.SetStandState(Direction.RIGHT);
    typeof(Sprite).GetProperty("WasLanded", instance | BindingFlags.Public)!.SetValue(pilot, true);
    if (mounted && !pilot.MountVehicle(armor)) throw new InvalidOperationException("Mount");
    if (!mounted) armor.Alive = false;
    armor.CheckTouchingEntities = false;
    typeof(Sprite).GetProperty("CheckCollisionWithWorld")!.SetValue(armor, true);
    var collide = typeof(Sprite).GetProperty("CheckCollisionWithWorld")!;
    var tick = pilot.GetType().GetMethod("Tick", instance)!;
    // Allocate a slot and attach the logical owner without requesting art.
    // Preserve its index, count and links so the engine itself finds the
    // IPlayerControlSource during the next player pass.
    var body = (Sprite)Activator.CreateInstance(enemyType)!;
    var entities = engine.Entities;
    var slot = entities.Create<Slot>().Target;
    body.Index = slot.Index;
    body.previous = slot.previous;
    entities[slot.Index] = body;
    var refs = (EntityReference[])typeof(EntityFactory).GetField("references", instance)!.GetValue(entities)!;
    refs[slot.Index] = null!;
    var reference = entities.GetOrCreateReferenceTo(body.Index, enemyType, true);
    body.reference = reference;
    body.previous.Target.next = reference;
    typeof(EntityFactory).GetField("lastEntity", instance)!.SetValue(entities, reference);
    body.CheckTouchingEntities = false;
    body.Alive = true;
    body.Origin = (4480, 1408);
    initialize.DynamicInvoke(body);
    // v = mode, first Right, chord start, duration, then collision classes.
    for (int t = -1; t <= (v[2] < 0 ? 87 : v[2] + 2); t++)
    {
        var keys = v[1] >= 0 && t >= v[1] ? Keys.RIGHT : Keys.NONE;
        if (v[2] >= 0 && t >= v[2] && t < v[2] + v[3]) keys |= Keys.UP | Keys.JUMP;
        if (mounted) armor.PreThink();
        tick.Invoke(pilot, new object[] { keys, true });
        if (mounted)
        {
            // Leave collision active again for the real integration in PostThink.
            bool omit = v[0] >= 2 && t == v[1] + (v[0] == 2 ? 65 : 64);
            if (omit) collide.SetValue(armor, false);
            armor.DoFrame();
            if (omit) collide.SetValue(armor, true);
            armor.PostThink();
        }
        if (t >= 0) enter.Invoke(body, null);
        Console.WriteLine($"{v[0]} {v[1]} {t} {pilot.Origin.X.RawValue >> 8} {pilot.Origin.Y.RawValue >> 8} " +
            $"{armor.Origin.X.RawValue >> 8} {armor.Origin.Y.RawValue >> 8} {armor.Velocity.X.RawValue >> 8} {armor.Velocity.Y.RawValue >> 8} " +
            $"{body.Origin.X.Floor()} {body.Origin.Y.Floor()} {stage(body)} {owns(body)} " +
            $"{pilot.InputLocked} {wait(body) != null} {controls.Invoke(body, new[] { pilot })} " +
            $"{armor.Phase} {armor.Landed} {pilot.State} {pilot.MountedVehicle != null} {v[2]} {v[3]}");
    }
}
public class Level : DispatchProxy
{
    protected override object? Invoke(MethodInfo? method, object?[]? args)
    {
        if (method!.Name == "get_Type") return (byte)OriginalGame.X3;
        if (method.Name == "get_ObjLoad") return 8;
        if (method.ReturnType == typeof(void) || !method.ReturnType.IsValueType) return null;
        return Activator.CreateInstance(method.ReturnType);
    }
}
public class Slot : Entity
{
    protected override Box GetHitbox() => Box.EMPTY_BOX;
}
"""


def expected_differences(mode, press):
    if mode == 0 or press == -1:
        return {}
    first = press + 65
    if mode == 2:
        return {"support": [first - 1], "pilotX": [87]}
    tail = list(range(first, 88))
    later = [87] if press == 0 else []
    return {"support": [first - 1, *later], "pilotX": tail, "armorX": tail, "armorY": tail,
            "vx": [first + 1, *later], "vy": tail}


@unittest.skipUnless(BIN and os.environ.get("XSHARP_TEST_ROM_X3"), "Requires X3 USA, .NET 9 and managed tests")
class ManagedRoom(unittest.TestCase):
    def test_entry_body_wait_ownership_landing_and_dismount(self):
        from managed_clock_control import run_control

        directory = Path(BIN).resolve(strict=True)
        image = asm.load_game("X3")
        base = foreground(image, 4, 4)
        event = markers(image, 4)[96]
        cells = [material(base, x, y) & 63 for y in range(1344, 1505, 16) for x in range(4352, 4609, 16)]
        records = [str(directory)] + [" ".join(map(str, [*case, *cells])) for case in RUNS]
        lines = run_control(directory, PROGRAM, records)
        self.assertEqual(len(lines), 1210)
        actual = {}
        for line in lines:
            parts = line.split()
            mode, press, t = map(int, parts[:3])
            chord, duration = map(int, parts[-2:])
            key = (mode, press, chord, duration, t)
            self.assertNotIn(key, actual)
            actual[key] = parts
        reference = tracks(base, event)
        for case in RUNS:
            mode, press, chord, duration = case
            rows = reference[min(mode, 1), press, chord, duration]
            self.assertEqual(actual[case + (-1,)][11], "WaitingForRoom")
            diffs = defaultdict(list)
            for t, (motion_row, body, action, support, mounted, hold) in enumerate(rows):
                parts = actual[case + (t,)]
                self.assertEqual(tuple(map(int, parts[9:11])), body, (case, t))
                self.assertEqual(parts[11], {2: "SetUp", 4: "Rising", 6: "Ready"}[action])
                self.assertEqual(parts[12], "True")
                locked, wait, controlled = (v == "True" for v in parts[13:16])
                self.assertEqual(parts[19] == "True", mounted, (case, t))
                self.assertEqual((wait, controlled), (mode == 0, mode == 0 and t <= 84))
                self.assertEqual(locked, mounted if mode else hold)
                if chord >= 0 and t >= chord:
                    self.check_exit(case, t, parts, motion_row, hold)
                    continue
                fields = ("pilotX", "pilotY", "armorX", "armorY", "vx", "vy")
                for field, a, b in zip(fields, map(int, parts[3:9]), motion_row, strict=True):
                    if a != b and (mode or field.startswith("pilot")):
                        diffs[field].append(t)
                if mode and support != (parts[17] == "True"):
                    diffs["support"].append(t)
                if mode == 2 and t == 87:
                    self.assertEqual(motion_row[0] - int(parts[3]), 256)
                if mode and press >= 0 and t == press + 65:
                    self.assertEqual(parts[16], "FrogHop" if mode == 2 else "Landing")
            expected = expected_differences(mode, press) if chord < 0 else {}
            self.assertEqual(diffs, expected, case)

    def check_exit(self, case, t, parts, motion_row, hold):
        _, _, chord, duration = case
        values = tuple(map(int, parts[3:9]))
        if chord == 24:
            self.assertEqual(parts[16], "FrogHop")
            self.assertEqual(values, motion_row)
            return
        if t == chord:
            self.assertEqual(parts[16], "Dismounting")
            self.assertEqual(values[:2], motion_row[:2])
            return
        self.assertEqual(hold, chord < 84)
        self.assertEqual(parts[13:16], ["False"] * 3)
        if t == chord + 1:
            self.assertEqual(parts[18], "FALL" if duration == 1 else "JUMP")
            self.assertEqual(values[1], 1439 * 256 + (64 if duration == 1 else -1299))
            if chord == 27:
                self.assertEqual((values[0] // 256, motion_row[0] // 256), (4404, 4402))
            else:
                self.assertEqual(values[0], motion_row[0])
                self.assertEqual(values[1] // 256, motion_row[1] // 256)
