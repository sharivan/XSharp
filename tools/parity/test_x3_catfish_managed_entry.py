"""P04. Imported X3 clocks, guard, charge and first return to walking in Begin."""
from collections import defaultdict
import os
from pathlib import Path
import unittest

import annotated_routines as asm
from native_probe import Probe
from native_x3_catfish_scenes import BEGIN, load_scene, word
from native_x3_frost_post import catfish
from test_x3_catfish_managed_air import BIN, ROOT, keys, position, speed
from test_x3_catfish_managed_landings import WALK


CHECKS = ("delay", "vx", "vy", "x", "y", "image", "ticks", "counter", "phase")
SEQUENCES = ((0, 323), (1, 275), (2, 275))


def materials(image, scene):
    """Read the checkpoint's actual collision classes once. Positive Y is down."""
    p = Probe(image, db=6, d=0x09D8)
    p._ram.update(catfish(image))
    row = scene.sample(239)
    p._ram.update({0x7E0000 + k: v for k, v in enumerate(row)})
    for y in range(0, 225, 16):
        for x in range(-64, 241, 16):
            p.put(0x09DD, word(row, 0x09DD) + x, 2)
            p.put(0x09E0, word(row, 0x09E0) + y, 2)
            p.put(0x0A01, 0, 2)
            p.run(0x04BE53)
            yield p.a & 63


def record(scene, mode, cells, end):
    initial = scene.sample(0)
    values = [initial[0x09CB], initial[0x09CC], scene.sample(239)[0x0A3C], mode,
              initial[0x1FD1], initial[0x1FD7]]
    values.extend(cells)
    values.extend(keys(scene.pad(t)) for t in range(240, end + 1))
    return " ".join(map(str, values))


PROGRAM = r"""
using System.Reflection;
using System.Runtime.Loader;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Games;
using XSharp.Engine.Demos;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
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
string? line;
while ((line = Console.ReadLine()) != null)
{
    int[] v = Array.ConvertAll(line.Split(' '), int.Parse);
    using var suite = (IDisposable)Activator.CreateInstance(type)!;
    var engine = (BaseEngine)type.GetField("engine", instance)!.GetValue(suite)!;
    type.GetMethod("PrepareX2Boots", instance)!.Invoke(suite, new object[] { "x3" });
    engine.PlayerProfile = PlayerProfile.X3;
    engine.EquipArmor(BizHawkStart.DecodeArmor(OriginalGame.X3, (byte)v[4], (byte)v[5]));
    engine.PlayerBuster = BusterProfile.X3;
    type.GetMethod("PrepareNativeChargeResources", instance)!.Invoke(suite, null);
    using var sheet = (IDisposable)type.GetMethod("X2LadderSheet", instance)!.Invoke(suite, null)!;
    engine.PlayerPhysics = PlayerPhysicsProfile.MegaManX3;
    var player = (Player)type.GetMethod("CapturePlayer", instance)!.Invoke(suite, null)!;
    type.GetMethod("Set", instance)!.Invoke(suite, new object[] {
        "player", engine.Entities.GetReferenceTo<Player>(player) });
    player.ApplyConsolePhysics(PlayerPhysicsProfile.MegaManX3);
    var tick = player.GetType().GetMethod("Tick", instance)!;
    var frameCounter = typeof(BaseEngine).GetProperty("FrameCounter")!;
    int index = 6;
    for (int y = 0; y <= 224; y += 16)
        for (int x = -64; x <= 240; x += 16)
        {
            var cell = (CollisionData)v[index++];
            if ((int)cell != 0) engine.World.ForegroundLayout.AddMap((128 + x, 64 + y), cell);
        }
    player.SpawnCollisionDelay = (byte)v[2];
    player.Origin = (128, 64);
    player.AlignX3LogicClock((byte)v[1]);
    player.AlignX3TaskClock((byte)v[0]);
    for (int t = 1; t < 240; t++)
    {
        var ready = new X3StageOpening(239 - t);
        if (ready.StartsTask) player.AdvanceImportedX3Task(teleport: false);
        Console.WriteLine($"{player.X3TaskCounter} {player.X3LogicCounter}");
    }
    if (v[3] != 2)
        engine.Demo.GetType().GetField("readyFrames", instance)!.SetValue(engine.Demo, 239);
    int sample = 240;
    int remaining() => (int)Convert.ToInt32(typeof(Player).GetField(
        "spawnCollisionUpdatesRemaining", instance)!.GetValue(player));
    for (; index < v.Length; index++, sample++)
    {
        var keys = (Keys)v[index];
        if (sample < 242 && v[3] != 1)
        {
            player.AdvanceImportedX3Task(teleport: true);
            if (sample == 240)
            {
                player.BeginImportedTeleport();
                player.Velocity = Vector.NULL_VECTOR;
            }
            else player.Velocity = player.Physics.TeleportSpeed * Vector.DOWN_VECTOR;
        }
        else
        {
            if (sample == 240) player.BeginImportedTeleport();
            frameCounter.SetValue(engine, engine.FrameCounter + 1);
            tick.Invoke(player, new object[] { keys, true });
        }
        var h = player.HorizontalDashPresentation;
        var land = player.X3LandingPresentation;
        var stand = player.X3StandingShotPresentation;
        var idle = player.Standing && !player.Shooting
            ? (Player.X1AirPose?)typeof(Player).GetMethod("IdleRequestCell", instance)!
                .Invoke(player, new object[] { false }) : null;
        var image = land?.Image ?? stand?.Image ?? h?.Image ?? player.MovementRequestPresentation?.Image
            ?? player.AirPresentation?.Image ?? idle?.Image;
        var ticks = land?.Ticks ?? stand?.Ticks ?? h?.Ticks ?? player.X3MovementRequestTicks
            ?? player.AirPresentation?.Ticks ?? idle?.Ticks;
        var velocity = player.ControllerVelocity;
        var pos = player.Origin;
        var charge = player.NativeBusterChargeState;
        Console.WriteLine($"{player.X3TaskCounter} {player.X3LogicCounter} {player.State} {remaining()} " +
            $"{velocity.X.RawValue} {velocity.Y.RawValue} {pos.X.RawValue} {pos.Y.RawValue} " +
            $"{image ?? 255} {ticks ?? 255} {charge.Counter} {charge.Phase} " +
            $"{player.Landed} {player.Shooting} {player.WalkingPresentationIndex ?? -1} {player.WalkingPresentationTicks ?? 255} {engine.Demo.ImportingReady} {player.Velocity.Y.RawValue}");
    }
}
"""


def expected(row, prior):
    return (row[0x0A3C], speed(row, 0x09F2), -speed(row, 0x09F4),
            position(row, 0x09DD) - position(prior, 0x09DD) + (128 << 16),
            position(row, 0x09E0) - position(prior, 0x09E0) + (64 << 16),
            row[0x09EF] & 127, row[0x09EB], row[0x0A2F], row[0x0A30])


def observed(parts):
    values = list(map(int, parts[3:12]))
    if parts[14] != "-1":
        base = 13 if parts[13] == "True" else 3
        values[5] = base + WALK.index(int(parts[14]))
        values[6] = int(parts[15])
    return values


@unittest.skipUnless(ROOT and BIN and os.environ.get("XSHARP_TEST_ROM_X3"),
                     "Requires X3, Begin, .NET 9 and local managed tests")
class ManagedEntry(unittest.TestCase):
    def test_imported_beam_first_charge_dash_jump_and_walk(self):
        from managed_clock_control import run_control

        scene = load_scene(ROOT, BEGIN)
        directory = Path(BIN).resolve(strict=True)
        cells = list(materials(asm.load_game("X3"), scene))
        records = [str(directory)] + [record(scene, m, cells, end) for m, end in SEQUENCES]
        answers = iter(run_control(directory, PROGRAM, records))
        prior = scene.sample(239)
        for mode, end in SEQUENCES:
            with self.subTest(mode=mode):
                differences = defaultdict(list)
                for t in range(1, end + 1):
                    parts = next(answers).split()
                    row = scene.sample(t)
                    self.assertEqual(tuple(map(int, parts[:2])), (row[0x09CB], row[0x09CC]), t)
                    if t < 240:
                        continue
                    self.assertEqual(parts[16] == "True", mode != 2 and t < (268 if mode == 1 else 270), t)
                    self.assertEqual(parts[17], parts[5], t)
                    for field, a, b in zip(CHECKS, observed(parts), expected(row, prior), strict=True):
                        if a != b:
                            differences[field].append(t)
                if mode == 0:
                    self.assertEqual(differences, {})
                elif mode == 1:
                    self.assertEqual(differences, {
                        "delay": list(range(240, 259)), "vy": [240, 269, 270], "y": list(range(240, 261)),
                        "image": list(range(260, 269)), "ticks": [260, 261, 262, *range(267, 276)],
                        "phase": [269, 270], "counter": list(range(270, 276)),
                    })
                else:
                    self.assertEqual(differences, {"vy": [270]})
        self.assertIsNone(next(answers, None))
