"""P04. Stored-shot requests, motion, clocks and exits in all six X3 Catfish recordings."""
from collections import Counter
import os
from pathlib import Path
import unittest

import annotated_routines as asm
from native_probe import Probe
from native_x3_catfish_replay import vectors
from native_x3_catfish_scenes import BEGIN, CLIMB, FROST, HEART, NEONS, TORNADO, load_scene, word
from native_x3_catfish_scheduler import TaskProbe, replay_tasks
from native_x3_frost_post import catfish
from test_x3_catfish_managed_air import keys, position, speed


ROOT = os.environ.get("XSHARP_TEST_X3_CAPTURES")
BIN = os.environ.get("XSHARP_TEST_X3_WALL_MANAGED")
STARTS = {BEGIN: (), CLIMB: (100, 205, 451, 832), HEART: (263,), NEONS: (380, 535),
          FROST: (1120,), TORNADO: ()}


def windows(scene):
    first = None
    for t in range(len(scene)):
        if scene.sample(t)[0x09DA] in (0x4A, 0x4C, 0x4E, 0x50):
            if first is None:
                first = t
        elif first is not None:
            yield range(first, t)
            first = None
    if first is not None:
        raise ValueError("Unexpected partial arm action")


def cases():
    for name, expected in STARTS.items():
        scene = load_scene(ROOT, name)
        runs = list(windows(scene))
        if tuple(run.start for run in runs) != expected:
            raise AssertionError(f"Unexpected stored-shot runs in {name}")
        for run in runs:
            yield scene, run


def stock(row):
    return [row[0x09D8 + a] for a in (0x57, 0x58, 0x5B, 0x5A, 0x82, 0x8E, 0x8F, 0xB7)]


class Writes(TaskProbe):
    def __init__(self, *args, **kwargs):
        self.changes = []
        super().__init__(*args, **kwargs)

    def _write(self, addr, value, bits):
        low = addr & 65535
        if low in (0x09DA, 0x09E9, 0x0A27, 0x0A31, 0x0A41, 0x0A66, 0x0A67) and self.byte(addr) != (value & 255):
            self.changes.append((self.trace[-1], low, value & 255))
        super()._write(addr, value, bits)


def prepare(p, scene, run):
    """Translate the incoming player and its material grid as a unit."""
    t = run.start
    prior = scene.sample(t - 1)
    p._ram.update({0x7E0000 + i: b for i, b in enumerate(prior)})
    upward = prior[0x09DA] == 0x68
    record = [
        prior[0x09DA], speed(prior, 0x09F2) >> 8, -speed(prior, 0x09F4) >> 8,
        prior[0x09E9] & 64, word(prior, 0x0A34), keys(scene.pad(t - 1)), prior[0x0A2A],
        prior[0x09E7] & 7 if upward else 0, prior[0x09EB] if upward else 0, *stock(prior),
        prior[0x09CC], word(prior, 0x09DD) & 15, prior[0x09DC], word(prior, 0x09E0) & 15, prior[0x09DF],
    ]
    for dy in range(-128, 81, 16):
        for dx in range(-64, 65, 16):
            p.put(0x0A01, dx)
            p.put(0x0A02, dy)
            p.run(0x04BE53)
            record.append(p.a & 63)
    record.extend(keys(scene.pad(j)) for j in range(t, run.stop + 1))
    return " ".join(map(str, record))


PROGRAM = r"""
using System.Reflection;
using System.Runtime.Loader;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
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
    var player = (Player)type.GetMethod("PrepareEquippedX3Arms", instance)!.Invoke(
        suite, new object[] { "x3" })!;
    var engine = (BaseEngine)type.GetField("engine", instance)!.GetValue(suite)!;
    var tick = player.GetType().GetMethod("Tick", instance)!;
    void Call(string name, params object[] args) => player.GetType().GetMethod(name, instance)!.Invoke(player, args);
    player.ApplyConsolePhysics(PlayerPhysicsProfile.MegaManX3);
    int prior = v[0];
    if (prior != 0)
    {
        Call("ClearFloorContact");
        player.Origin = new Vector(FixedSingle.FromPixelsAndSubPixels(224 + v[18], (byte)v[19]),
                                   FixedSingle.FromPixelsAndSubPixels(320 + v[20], (byte)v[21]));
        int index = 22;
        for (int y = 192; y <= 400; y += 16)
            for (int x = 160; x <= 288; x += 16)
            {
                var cell = (CollisionData)v[index++];
                if ((int)cell != 0) engine.World.ForegroundLayout.AddMap((x, y), cell);
            }
        if (prior == 6) Call("AscendingJump", 8);
        else Call("Fall");
        Call("SetAirSpeed", FixedSingle.FromSubpixels(v[4]));
    }
    player.Velocity = new Vector(FixedSingle.FromSubpixels(v[1]), FixedSingle.FromSubpixels(v[2]));
    player.Direction = v[3] != 0 ? Direction.RIGHT : Direction.LEFT;
    if (prior is 0x68 or 0x54)
        player.RestoreArmorAirDash(new(ArmorAirDashPhase.Dash, v[3] != 0, true, (byte)v[6], 0,
            player.Velocity, Vector.NULL_VECTOR, OriginalGame.X3, prior == 0x68, (byte)v[7], (byte)v[8], true));
    player.RestoreNativeBusterCharge(new((byte)v[9], (byte)v[10], (byte)v[11], (byte)v[12],
                                           (byte)v[13], (byte)v[14], (byte)v[15], (byte)v[16]));
    player.PushKeys((Keys)v[5]);
    int clock = v[17];
    var start = player.Origin;
    for (int i = 22 + 14 * 9; i < v.Length; i++)
    {
        player.AlignX3LogicClock((byte)++clock);
        tick.Invoke(player, new object[] { (Keys)v[i], false });
        if (engine.DispatchingX3HeartTank || engine.DispatchingX3HealthRecovery)
            throw new InvalidOperationException("Unexpected item hold");
        var d = player.Origin - start;
        var vel = player.ControllerVelocity;
        var c = player.NativeArmFiringState;
        var charge = player.NativeBusterChargeState;
        var image = player.TryGetNativeArmorPose(out var pose, out var ticks) ? pose.Image : -1;
        int remaining = c.Active ? c.Remaining : ticks ?? -1;
        Console.WriteLine($"{player.State} {c.Active} {c.Air} {c.Second} {c.Script} {image} {remaining} " +
            $"{vel.X.RawValue} {vel.Y.RawValue} {d.X.RawValue} {d.Y.RawValue} " +
            $"{charge.Counter} {charge.Phase} {charge.PaletteLevel} {charge.PaletteTimer} {charge.PaletteIndex} " +
            $"{charge.FirstStored} {charge.SecondStored} {charge.SaberStored} " +
            $"{c.PendingSelector} {player.PendingX3ArmRequest} {player.WallJumpAge}");
    }
}
"""


@unittest.skipUnless(ROOT and os.environ.get("XSHARP_TEST_ROM_X3"),
                     "Requires X3 USA and the six private Catfish recordings")
class ArmRequests(unittest.TestCase):
    def test_direct_and_interrupted_stock_writes(self):
        image = asm.load_game("X3")
        debits, requests, transfers = [], [], []
        checked = 0
        for scene, run in cases():
            for t, p in replay_tasks(image, scene, run.start, run.stop + 1, vectors(scene.name), prepare=Writes):
                checked += 1
                for pc, address, value in p.changes:
                    if address in (0x0A66, 0x0A67):
                        debits.append((t, pc, address, value))
                    if address == 0x0A31:
                        requests.append((t, pc, value))
                if scene.name == HEART and t == 264:
                    # The second stock debit restores the palette. That call
                    # clobbers Y before the kick saves +$4F, even on a left wall.
                    self.assertLess(p.trace.index(0x049C68), p.trace.index(0x04AD88))
                    self.assertLess(p.trace.index(0x04AD88), p.trace.index(0x04A786))
                    self.assertIn((0x04A786, 0x0A27, 0x40), p.changes)
                    self.assertEqual((p.word(0x09DA), p.byte(0x09E9) & 0x40), (0x0010, 0))
                if scene.name == HEART and t == 265:
                    self.assertIn((0x048858, 0x0A41, 0x40), p.changes)
                    self.assertIn((0x048871, 0x09E9, 0x62), p.changes)
                    self.assertEqual((p.word(0x09DA), p.byte(0x10E9) & 0x40), (0x0210, 0x40))
                if 0x04986B in p.trace:
                    actions = [value for _, address, value in p.changes if address == 0x09DA]
                    transfers.append((t, actions))
                    self.assertEqual((p.byte(0x09DB), p.word(0x09F4)), (0, 0x0553))
                p.changes.clear()
        self.assertEqual(checked, 131)
        self.assertEqual(debits, [
            (107, 0x049C9A, 0x0A66, 0), (214, 0x049CC6, 0x0A67, 0),
            (456, 0x049C4A, 0x0A66, 0), (834, 0x049CC6, 0x0A67, 0),
            (264, 0x049C68, 0x0A67, 0), (388, 0x049C9A, 0x0A66, 0),
            (537, 0x049CC6, 0x0A67, 0), (1127, 0x049C9A, 0x0A66, 0),
        ])
        self.assertEqual(requests, [(456, 0x049C48, 6), (457, 0x04A404, 0),
                                    (264, 0x049C66, 8), (265, 0x04A4C7, 0)])
        self.assertEqual(transfers, [(205, [0x4C, 0x50]), (832, [0x4C, 0x50]),
                                     (380, [0x4A, 0x4E]), (535, [0x4C, 0x50])])

    @unittest.skipUnless(BIN, "Requires the current local .NET 9 test build")
    def test_player_from_the_previous_charge_and_movement(self):
        from managed_clock_control import run_control

        runs = list(cases())
        image = asm.load_game("X3")
        p = Probe(image, db=6, d=0x09D8)
        p._ram.update(catfish(image))
        directory = Path(BIN).resolve(strict=True)
        records = [str(directory)] + [prepare(p, scene, run) for scene, run in runs]
        observations = iter(run_control(directory, PROGRAM, records))
        actions, pending, exits = Counter(), [], []
        for scene, run in runs:
            b = scene.sample(run.start - 1)
            for t in range(run.start, run.stop + 1):
                r = scene.sample(t)
                tag = scene.name, t
                self.assertEqual((r[0x09CC] - scene.sample(t - 1)[0x09CC]) & 255, 1, tag)
                raw, active, air, second, *values = next(observations).split()
                script, image, remaining, vx, vy, x, y, *rest = map(int, values)
                self.assertEqual([vx, vy, x, y], [
                    speed(r, 0x09F2), -speed(r, 0x09F4), position(r, 0x09DD) - position(b, 0x09DD),
                    position(r, 0x09E0) - position(b, 0x09E0),
                ], tag)
                self.assertEqual(rest[:8], stock(r), tag)
                selector, request, age = rest[8:]
                if selector:
                    pending.append((t, selector))
                self.assertEqual(request, r[0x0A31], tag)
                state = r[0x09DA]
                self.assertEqual(active == "True", t in run, tag)
                if t in run:
                    self.assertEqual((air == "True", second == "True"), (state >= 0x4E, state == 0x50), tag)
                    self.assertEqual(script, word(r, 0x09EC), tag)
                    self.assertEqual(selector != 0, r[0x09DB] == 0, tag)
                    actions[state, raw] += 1
                else:
                    exits.append((t, state, raw, age))
                if t == run.stop and state == 0:
                    self.assertEqual((r[0x09EF] & 127, r[0x09EB]), (85, 7))
                    self.assertEqual((image, remaining), (-1, -1))
                else:
                    self.assertEqual((image, remaining), (r[0x09EF] & 127, r[0x09EB]), tag)
        self.assertEqual(actions, {(0x4E, "FALL"): 48, (0x50, "FALL"): 51, (0x4A, "STAND"): 16})
        self.assertEqual(pending, [(205, 73), (832, 76), (380, 67), (535, 76)])
        self.assertEqual(exits, [
            (121, 8, "FALL", 0), (223, 0x12, "WALL_SLIDE", 0), (456, 0x12, "WALL_SLIDE", 0),
            (848, 8, "FALL", 0), (264, 0x10, "WALL_JUMP", 1), (402, 8, "FALL", 0),
            (551, 8, "FALL", 0), (1136, 0, "STAND", 0),
        ])
        self.assertIsNone(next(observations, None))


if __name__ == "__main__":
    unittest.main()
