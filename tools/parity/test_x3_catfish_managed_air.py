"""P04. X3 air dash clocks, measured input and the charged Frost attachment."""
from collections import Counter
import os
from pathlib import Path
import unittest

import annotated_routines as asm
from native_x3_catfish_replay import vectors
from native_x3_catfish_scenes import BEGIN, CLIMB, FROST, HEART, NEONS, TORNADO, load_scene, word
from native_x3_catfish_scheduler import TaskProbe, replay_tasks


ROOT = os.environ.get("XSHARP_TEST_X3_CAPTURES")
BIN = os.environ.get("XSHARP_TEST_X3_WALL_MANAGED")
PAD = ((0x8000, 32), (0x4000, 16), (0x0800, 2), (0x0200, 1), (0x0100, 4), (0x0080, 64))
STARTS = {BEGIN: (), CLIMB: (196, 802, 860), HEART: (82, 240),
          NEONS: (190, 348, 406, 504, 562), FROST: (4099, 5360), TORNADO: ()}
SHIELD = 0x10D8


def keys(pad):
    if pad & ~sum(button for button, _ in PAD):
        raise ValueError("Unexpected P1 button")
    return sum(key for button, key in PAD if pad & button)


def speed(row, a):
    return ((word(row, a) ^ 0x8000) - 0x8000) << 8


def position(row, a):
    return (word(row, a) << 16) | (row[a - 1] << 8)


def windows(scene):
    start = None
    for t in range(len(scene)):
        if scene.sample(t)[0x09DA] in (0x54, 0x56, 0x68, 0x6A):
            if start is None:
                start = t
        elif start is not None:
            yield range(start, t)
            start = None
    if start is not None:
        raise ValueError("Unexpected partial air dash")


class Writers(TaskProbe):
    def __init__(self, *args, **kwargs):
        self.events = []
        super().__init__(*args, **kwargs)

    def _write(self, addr, value, bits):
        if addr & 65535 == 0x0A28:
            self.events.append((self.trace[-1], self.d, self.byte(addr), value, bits))
        super()._write(addr, value, bits)


@unittest.skipUnless(ROOT and os.environ.get("XSHARP_TEST_ROM_X3"),
                     "Requires X3 USA and the private Frost Shield movie and trace")
class HeldPose(unittest.TestCase):
    def test_firing_hold_survives_the_outgoing_dash(self):
        image = asm.load_game("X3")
        scene = load_scene(ROOT, FROST)
        for run in windows(scene):
            # Each window includes the fall request and its first controller visit.
            for t, p in replay_tasks(image, scene, run.start, run.stop + 1, vectors(FROST), prepare=Writers):
                before = scene.sample(t - 1)[0x0A28]
                request = t == run.start + 16 or t == run.stop
                dec = 0x04A61B if run.start + 16 < t < run.stop else 0x04A5E0
                events = [] if request else [(dec, 0x09D8, before, before - 1, 8)]
                current = before - int(not request)
                events.append((0x01BBF1, SHIELD, current, current + 1, 8))
                self.assertEqual(p.events, events, t)
                p.events.clear()
                self.assertEqual(p.trace.count(0x01BC09), 1, t)
                self.assertEqual(p.trace.count(0x01BBFD), int(t == run.stop + 1), t)
                if t <= run.stop:
                    self.assertEqual(p.byte(SHIELD + 1), 6 if run.start == 4099 else 2)
                    self.assertEqual(p.byte(SHIELD + 2), 4)
                else:
                    self.assertEqual(p.word(SHIELD + 1), 10)
                    self.assertEqual(p.trace.count(0x0484F7), 1)
                    self.assertNotIn(0x048505, p.trace)
                    self.assertEqual(scene.sample(t - 1)[0x0A5F] & 4, 4)
                    self.assertEqual(p.byte(0x0A5F) & 4, 0)


def inputs(scene, run, with_shield):
    """Include a fall request. In Frost stop before the first floor correction."""
    prior = scene.sample(run.start - 1)
    stop = run.stop
    if scene.sample(stop)[0x09DA] == 8:
        stop += 1
        if with_shield:
            while word(scene.sample(stop + 1), 0x09DA) == 0x0208:
                stop += 1
    rows = range(run.start, stop)
    command = prior[0x0A29] if prior[0x0A2C] == 2 else 0
    timer = word(prior, SHIELD + 0x3A) if with_shield else 0
    record = [
        speed(prior, 0x09F2) >> 8, -speed(prior, 0x09F4) >> 8, prior[0x09E9] & 64, word(prior, 0x0A34),
        keys(scene.pad(run.start - 1)), command, keys(prior[0x0A2B] << 8) if command else 0, prior[0x0A28],
        timer, prior[SHIELD + 1], prior[0x09EF] & 127, prior[0x09DC], prior[0x09DF], prior[0x09CC],
    ]
    record.extend(keys(scene.pad(t)) for t in rows)
    return rows, " ".join(map(str, record))


PROGRAM = r"""
using System.Reflection;
using System.Runtime.Loader;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Weapons;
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
    type.GetMethod("PrepareNativeChargeResources", instance)!.Invoke(suite, null);
    var player = (Player)type.GetMethod("PrepareX3HorizontalDashClock", instance)!.Invoke(suite, null)!;
    var engine = (BaseEngine)type.GetField("engine", instance)!.GetValue(suite)!;
    var tick = player.GetType().GetMethod("Tick", instance)!;
    X3ChargedFrostShieldControl? held = null;
    bool previous = false;
    player.Direction = v[2] > 0 ? Direction.RIGHT : Direction.LEFT;
    player.Origin += new Vector(FixedSingle.FromSubpixels(v[11]), FixedSingle.FromSubpixels(v[12]));
    if (v[8] != 0)
    {
        type.GetMethod("RegisterFrostShield", instance)!.Invoke(suite, null);
        if (!engine.TryFireSelectedWeapon(player, true)) throw new InvalidOperationException("Expected Frost");
        var shield = engine.Entities.OfType<X3FrostShieldWeapon>().Single();
        shield.CreateResources();
        shield.NotifySpawn();
        shield.PostSpawn();
        held = (X3ChargedFrostShieldControl)typeof(X3FrostShieldWeapon).GetField(
            "charge", instance)!.GetValue(shield)!;
        // Run formation to the measured dry scan timer, then supply the prior contact mode.
        int budget = 500;
        while (held.Phase != 4 || held.Timer != v[8])
        {
            if (--budget <= 0) throw new InvalidOperationException("Expected dry scan");
            held.Step(new(player.Origin, (byte)v[10], v[2] != 0, 0, 0, 0),
                      (_, _) => throw new InvalidOperationException("Unexpected terrain"));
        }
        if (v[9] == 6) held.Contact();
        if (held.Routine != v[9] || !engine.HasPlayerFiringPoseSource(player))
            throw new InvalidOperationException("Expected an attached source");
    }
    player.Velocity = new Vector(FixedSingle.FromSubpixels(v[0]), FixedSingle.FromSubpixels(v[1]));
    player.GetType().GetMethod("SetAirSpeed", instance)!.Invoke(
        player, new object[] { FixedSingle.FromSubpixels(v[3]) });
    player.PushKeys((Keys)v[4]);
    if (v[5] > 0)
        player.RestoreCommandDash(new(new((Keys)v[6], (byte)v[5]), false, false, false, false, 0));
    if (v[7] < 128)
        type.GetMethod("SetX3FiringTimer", BindingFlags.NonPublic | BindingFlags.Static)!.Invoke(
            null, new object[] { player, v[7] });
    var start = player.Origin;
    int clock = v[13];
    for (int i = 14; i < v.Length; i++)
    {
        player.AlignX3LogicClock((byte)++clock);
        tick.Invoke(player, new object[] { (Keys)v[i], false });
        if (engine.DispatchingX3HeartTank || engine.DispatchingX3HealthRecovery ||
            player.NativeArmFiringState.Active)
            throw new InvalidOperationException("Unexpected controller owner");

        var control = new ArmorAirDashControl();
        control.Restore(player.ArmorAirDashState);
        if (control.Game != OriginalGame.X3) throw new InvalidOperationException("Expected X3");
        var h = player.HorizontalDashPresentation;
        var image = control.Upward ? control.UpwardGunImage : h?.Image ?? player.AirPresentation?.Image;
        var ticks = control.Upward ? control.UpwardGunTicks : h?.Ticks ?? player.AirPresentation?.Ticks;
        var d = player.Origin - start;
        var vel = player.ControllerVelocity;
        var data = $"{player.State} {control.NativeState} {control.NativeSubstate} " +
                   $"{control.Snapshot.Timer} {control.Snapshot.RecoveryRemaining} " +
                   $"{vel.X.RawValue} {vel.Y.RawValue} {d.X.RawValue} {d.Y.RawValue} " +
                   $"{image ?? 255} {ticks ?? 255} {control.UpwardAnimationFlags} " +
                   $"{player.CommandDashSnapshot.Active}";
        if (held != null && held.Routine != 10)
        {
            var gun = player.FrostShieldGunPose(ref previous);
            held.Step(new(player.Origin, gun, v[2] != 0, clock, 0, 0),
                      (_, _) => throw new InvalidOperationException("Unexpected terrain"));
            int dx = held.Origin.X.Floor() - player.Origin.X.Floor();
            int dy = held.Origin.Y.Floor() - player.Origin.Y.Floor();
            data += $" {gun} {held.Routine} {held.Phase} {held.Timer} {dx} {dy} {held.Image} {held.Remaining}";
        }
        Console.WriteLine(data);
    }
}
"""


@unittest.skipUnless(ROOT and BIN, "Requires the X3 movies and the .NET 9 build of the 999a448e tests")
class ManagedAir(unittest.TestCase):
    def test_all_twelve_air_dash_sequences(self):
        from managed_clock_control import run_control

        path = Path(BIN).resolve(strict=True)
        cases = []
        records = [str(path)]
        for name, expected in STARTS.items():
            scene = load_scene(ROOT, name)
            runs = list(windows(scene))
            self.assertEqual(tuple(run.start for run in runs), expected)
            for run in runs:
                attached = name == FROST
                if attached:
                    b = scene.sample(run.start - 1)
                    self.assertEqual((b[SHIELD], b[SHIELD + 10], b[SHIELD + 2]), (1, 0x16, 4))
                rows, record = inputs(scene, run, attached)
                cases.append((scene, run, rows))
                records.append(record)
        # Negative control. Keep the incoming firing timer and omit the attachment.
        negative_scene, negative_run, _ = cases[-1]
        no_shield, record = inputs(negative_scene, negative_run, False)
        records.append(record)
        results = iter(run_control(path, PROGRAM, records))
        actions = Counter()
        commands = 0
        falls = 0
        primary = []
        poses = []
        contacts = 0
        for scene, run, rows in cases:
            prior = scene.sample(run.start - 1)
            commands += int(scene.sample(run.start)[0x0A56] & 64 == 0)
            for t in rows:
                tag = scene.name, t
                row = scene.sample(t)
                self.assertEqual((row[0x09CC] - scene.sample(t - 1)[0x09CC]) & 255, 1, tag)
                parts = next(results).split()
                self.assertEqual(parts[0], "FALL", tag)
                data = list(map(int, parts[1:12]))
                if t <= run.stop:
                    recovery = row[0x0A26] if word(row, 0x09DA) in (0x0156, 0x016A, 8) else 0
                    self.assertEqual(data[:4], [row[0x09DA], row[0x09DB], row[0x0A2A], recovery], tag)
                    if t in run:
                        actions[word(row, 0x09DA)] += 1
                        self.assertEqual(parts[12] == "True", row[0x0A56] & 64 == 0, tag)
                    else:
                        self.assertEqual(word(row, 0x09DA), 8, tag)
                        falls += 1
                    if word(row, 0x09DA) in (0x0168, 0x006A):
                        self.assertEqual(data[10], row[0x09E7], tag)
                else:
                    # The ordinary fall controller now owns the pose.
                    self.assertEqual(word(row, 0x09DA), 0x0208, tag)
                actual_image = data[8]
                native_image = row[0x09EF] & 127
                if actual_image != native_image:
                    poses.append((t, native_image, actual_image))
                self.assertEqual(data[4:8] + [data[9]], [
                    speed(row, 0x09F2), -speed(row, 0x09F4),
                    position(row, 0x09DD) - position(prior, 0x09DD),
                    position(row, 0x09E0) - position(prior, 0x09E0),
                    row[0x09EB],
                ], tag)
                if scene.name == FROST and t <= run.stop + 1:
                    contacts += 1
                    gun, mode, phase, timer, dx, dy, image, ticks = map(int, parts[13:])
                    if mode != row[SHIELD + 1]:
                        primary.append((t, row[SHIELD + 1], mode))
                    self.assertEqual((gun, phase, timer, dx, dy, image, ticks), (
                        row[0x09EF] & 127, row[SHIELD + 2], word(row, SHIELD + 0x3A),
                        word(row, SHIELD + 5) - word(row, 0x09DD),
                        word(row, SHIELD + 8) - word(row, 0x09E0),
                        row[SHIELD + 0x17] & 127, row[SHIELD + 0x13],
                    ), tag)
        self.assertEqual(actions, {0x0154: 84, 0x0168: 187, 0x0056: 5, 0x006A: 3, 0x0156: 7, 0x016A: 2})
        self.assertEqual((commands, falls, contacts), (4, 8, 45))
        self.assertEqual(poses, [(t, 27, 36) for t in (*range(4117, 4129), *range(5385, 5398))])
        self.assertEqual(primary, [(t, 6, 2) for t in range(4099, 4117)])
        changes = []
        for t in no_shield:
            row = negative_scene.sample(t)
            parts = next(results).split()
            pose = tuple(map(int, parts[9:11]))
            if pose != (row[0x09EF] & 127, row[0x09EB]):
                changes.append((t, *pose))
        self.assertEqual(changes, [(5380, 54, 2), (5381, 54, 1), (5382, 54, 6),
                                   (5383, 54, 5), (5384, 54, 5)])
        self.assertIsNone(next(results, None))


if __name__ == "__main__":
    unittest.main()
