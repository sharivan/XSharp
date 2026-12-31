"""P04. Managed Catfish fall, terrain correction and the next landing dispatch."""
import os
from pathlib import Path
import unittest

import annotated_routines as asm
from native_probe import Probe
from native_x3_catfish_scenes import FROST, TORNADO, load_scene, word
from native_x3_frost_post import catfish
from test_x3_catfish_landing_recording import LANDINGS
from test_x3_catfish_managed_air import BIN, ROOT, SHIELD, keys, position, speed


DASH = {4130: (4099, 4117, 4151, 4211), 5399: (5360, 5385, 5409, 5515)}
WALK = (0, 1, 3, 6, 9, 12, 14, 16, 19, 22)


def terrain(p, row):
    """Query the X3 stage foreground at the player's initial offset within each cell."""
    p._ram.update({0x7E0000 + k: v for k, v in enumerate(row)})
    for y in range(-64, 97, 16):
        for x in range(-112, 113, 16):
            p.put(0x0A01, x)
            p.put(0x0A02, y)
            p.run(0x04BE53)
            yield p.a & 63


def streams(p, scene):
    for first, *_ in LANDINGS[scene.name]:
        direct = range(first - 1, first + (19 if scene.name == TORNADO and first == 276 else 5))
        yield first, "direct", direct, inputs(p, scene, direct, "direct")
        if scene.name == FROST and first in DASH:
            start, _, _, stop = DASH[first]
            for variant in ("full", "restore", "blank"):
                rows = range(start, first if variant == "blank" else stop + 1)
                yield first, variant, rows, inputs(p, scene, rows, variant)


def inputs(p, scene, rows, variant):
    row = scene.sample(rows.start - 1)
    clock = row[0x0A29] if row[0x0A2C] == 2 else 0
    held = (scene.name == FROST and row[SHIELD] and row[SHIELD + 10] == 22 and
            row[SHIELD + 1] in (2, 6))
    values = [
        speed(row, 0x09F2) >> 8, -speed(row, 0x09F4) >> 8, row[0x09E9] & 64, word(row, 0x0A34),
        keys(scene.pad(rows.start - 1)), clock, keys(row[0x0A2B] << 8) if clock else 0, row[0x0A28],
        word(row, SHIELD + 58) if held else 0, row[SHIELD + 1], row[SHIELD + 2],
        row[0x09DC], row[0x09DF], row[0x09CC], word(row, 0x09DD) & 15, word(row, 0x09E0) & 15,
        int(scene.name == TORNADO), int(variant == "restore"),
    ]
    values.extend([0] * 165 if variant == "blank" else terrain(p, row))
    values.extend(keys(scene.pad(t)) for t in rows)
    return " ".join(map(str, values))


def kinematics(before, row):
    return (speed(row, 0x09F2), -speed(row, 0x09F4),
            position(row, 0x09DD) - position(before, 0x09DD),
            position(row, 0x09E0) - position(before, 0x09E0))


def program(observer=""):
    """Place a supplementary test observation immediately after each complete player and shield step."""
    return r"""
using System.Reflection;
using System.Runtime.Loader;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Games;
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
    engine.PlayerProfile = PlayerProfile.X3;
    if (v[16] == 1) type.GetMethod("PrepareTornadoFang", instance)!.Invoke(suite, null);
    else type.GetMethod("PrepareNativeChargeResources", instance)!.Invoke(suite, null);
    // The existing no-display sheet supplies the player's sequence names and clocks.
    using var sheet = (IDisposable)type.GetMethod("X2LadderSheet", instance)!.Invoke(suite, null)!;
    engine.PlayerPhysics = PlayerPhysicsProfile.MegaManX3;
    Player player;
    if (v[16] == 1)
    {
        player = (Player)type.GetMethod("CapturePlayer", instance)!.Invoke(suite, null)!;
        type.GetMethod("Set", instance)!.Invoke(suite, new object[] {
            "player", engine.Entities.GetReferenceTo<Player>(player) });
        player.ApplyConsolePhysics(PlayerPhysicsProfile.MegaManX3);
        player.GetType().GetMethod("ClearFloorContact", instance)!.Invoke(player, null);
        player.GetType().GetMethod("Fall", instance)!.Invoke(player, null);
    }
    else
    {
        player = (Player)type.GetMethod("PrepareX3HorizontalDashClock", instance)!.Invoke(suite, null)!;
        type.GetMethod("RegisterFrostShield", instance)!.Invoke(suite, null);
    }
    var tick = player.GetType().GetMethod("Tick", instance)!;
    void FireTimer(int value) =>
        type.GetMethod("SetX3FiringTimer", BindingFlags.NonPublic | BindingFlags.Static)!
            .Invoke(null, new object[] { player, value });
    int Timer() => player.Shooting ? Consts.SHOT_DURATION -
        (int)typeof(Player).GetField("shotFrameCounter", instance)!.GetValue(player)! : 255;
    bool previous = false;
    player.Direction = v[2] != 0 ? Direction.RIGHT : Direction.LEFT;
    player.Origin = new Vector(FixedSingle.FromPixelsAndSubPixels(224 + v[14], (byte)v[11]),
                               FixedSingle.FromPixelsAndSubPixels(224 + v[15], (byte)v[12]));
    int startPad = 18;
    for (int y = 160; y <= 320; y += 16)
        for (int x = 112; x <= 336; x += 16)
        {
            var cell = (CollisionData)v[startPad++];
            if ((int)cell != 0) engine.World.ForegroundLayout.AddMap((x, y), cell);
        }
    X3ChargedFrostShieldControl? held = null;
    if (v[8] != 0)
    {
        if (!engine.TryFireSelectedWeapon(player, true)) throw new InvalidOperationException("Expected Frost");
        var shield = engine.Entities.OfType<X3FrostShieldWeapon>().Single();
        shield.CreateResources();
        shield.NotifySpawn();
        shield.PostSpawn();
        held = (X3ChargedFrostShieldControl)typeof(X3FrostShieldWeapon).GetField(
            "charge", instance)!.GetValue(shield)!;
        int budget = 500;
        while (held.Phase != v[10] || held.Timer != v[8])
        {
            if (--budget <= 0) throw new InvalidOperationException("Expected a retained shield");
            held.Step(new(player.Origin, 59, v[2] != 0, 0, 0, 0),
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
    if (v[7] < 128) FireTimer(v[7]);
    var start = player.Origin;
    int clock = v[13], requests = 0;
    byte last = 8;
    for (int i = startPad; i < v.Length; i++)
    {
        player.AlignX3LogicClock((byte)++clock);
        tick.Invoke(player, new object[] { (Keys)v[i], true });
        var control = new ArmorAirDashControl();
        control.Restore(player.ArmorAirDashState);
        if (held != null && held.Routine != 10)
        {
            if ((last == 0x54 && control.NativeState == 0x56) || (last == 0x56 && control.NativeState == 8))
                requests++;
            last = control.NativeState;
            var gun = player.FrostShieldGunPose(ref previous);
            held.Step(new(player.Origin, gun, player.Direction == Direction.RIGHT, clock, 0, 0),
                      (_, _) => throw new InvalidOperationException("Unexpected terrain"));
            // A single diagnostic override. Only the incoming timer and observed
            // request count enter this expression on release.
            if (v[17] == 1 && held.Routine == 10) FireTimer(v[7] + requests);
        }
        var h = player.HorizontalDashPresentation;
        var land = player.X3LandingPresentation;
        var stand = player.X3StandingShotPresentation;
        var idle = player.Standing && !player.Shooting
            ? (Player.X1AirPose?)typeof(Player).GetMethod("IdleRequestCell", instance)!
                .Invoke(player, new object[] { false }) : null;
        var image = land?.Image ?? stand?.Image ?? h?.Image ?? player.AirPresentation?.Image ?? idle?.Image;
        var ticks = land?.Ticks ?? stand?.Ticks ?? h?.Ticks ?? player.AirPresentation?.Ticks ?? idle?.Ticks;
        var d = player.Origin - start;
        var vel = player.ControllerVelocity;
        Console.WriteLine($"{player.State} {control.NativeState} {control.NativeSubstate} " +
            $"{vel.X.RawValue} {vel.Y.RawValue} {d.X.RawValue} {d.Y.RawValue} " +
            $"{image ?? 255} {ticks ?? 255} {Timer()} {held?.Routine ?? 0} {requests} " +
            $"{player.Landing} {player.Standing} {player.Shooting} " +
            $"{player.WalkingPresentationIndex ?? -1} {player.WalkingPresentationTicks ?? 255}");
""" + observer + r"""
    }
}
"""


PROGRAM = program()


def presentation(fields):
    if fields[15] == "-1":
        return int(fields[7]), int(fields[8])
    base = 13 if fields[14] == "True" else 3
    return base + WALK.index(int(fields[15])), int(fields[16])


@unittest.skipUnless(ROOT and BIN and os.environ.get("XSHARP_TEST_ROM_X3"),
                     "Requires X3 USA, private recordings and the .NET tests")
class ManagedLandings(unittest.TestCase):
    def compare(self, output, scene, first, variant, rows):
        before = scene.sample(rows.start - 1)
        timer_diff, image_diff, ticks_diff, motion_diff = [], [], [], []
        for t in rows:
            fields = next(output).split()
            row = scene.sample(t)
            actual = tuple(map(int, fields[3:7]))
            wanted = kinematics(before, row)
            if actual != wanted:
                motion_diff.append((t, tuple(x - y for x, y in zip(actual, wanted, strict=True))))
            if variant == "blank":
                continue
            self.assertEqual(fields[12] == "True", word(row, 0x09DA) == 0x020A, t)
            timer, held, requests = map(int, fields[9:12])
            if timer != row[0x0A28]:
                timer_diff.append(t)
            if variant == "direct" and t < first:
                # Fall() binds a fresh row in this fixture. The prior animation age is unknown to it.
                continue
            image, ticks = presentation(fields)
            expected = row[0x09EF] & 127
            if image != expected:
                image_diff.append((t, image, expected))
            if ticks != row[0x09EB]:
                ticks_diff.append((t, ticks, row[0x09EB]))
            if variant != "direct" and t == DASH[first][1]:
                self.assertEqual((held, requests), (10, 2))
                self.assertEqual(timer, before[0x0A28] + requests if variant == "restore" else 16)

        if variant == "blank":
            pixels = {4130: 3, 5399: 4}[first]
            self.assertEqual(motion_diff[0], (first - 1, (0, 0, 0, pixels << 16)))
            return

        self.assertEqual(motion_diff, [])
        if variant == "direct":
            self.assertEqual(timer_diff, list(rows) if first in (3023, 3144, 3531) else [])
            self.assertEqual(image_diff, [])
            self.assertEqual(ticks_diff, [])
            return
        start, release, expiry, _ = DASH[first]
        self.assertEqual(timer_diff, list(range(start, release if variant == "restore" else expiry)))
        # The recovery flag forces image 27 even when Frost is selected.
        # Keep the independent firing-clock and post-landing diagnostics.
        wrong = []
        if variant == "full":
            if first == 4130:
                for t in range(4134, 4151):
                    image = scene.sample(t)[0x09EF] & 127
                    wrong.append((t, image - (10 if t < 4137 else 9), image))
            else:
                # The early return to idle advances the blink by five visits.
                start = 5404
                ticks = []
                for cell, count in ((0, 80), (1, 4), (2, 8), (1, 4), (0, 48)):
                    for i in range(count):
                        t = start + i
                        if t >= rows.stop:
                            break
                        row = scene.sample(t)
                        expected = row[0x09EF] & 127
                        if expected != cell:
                            wrong.append((t, cell, expected))
                        if count - i != row[0x09EB]:
                            ticks.append((t, count - i, row[0x09EB]))
                    start += count
                self.assertEqual(ticks_diff, ticks)
                self.assertEqual(len(ticks_diff), 112)
        self.assertEqual(image_diff, wrong)
        if first != 5399 or variant != "full":
            self.assertEqual(ticks_diff, [])

    def test_direct_landings_and_two_held_dash_exits(self):
        from managed_clock_control import run_control

        image = asm.load_game("X3")
        p = Probe(image, db=6, d=0x09D8)
        p._ram.update(catfish(image))
        directory = Path(BIN).resolve(strict=True)
        scenes = (load_scene(ROOT, FROST), load_scene(ROOT, TORNADO))
        cases = [(scene, *case) for scene in scenes for case in streams(p, scene)]
        self.assertEqual(len(cases), 17)
        output = iter(run_control(directory, PROGRAM, [str(directory)] + [case[-1] for case in cases]))
        for scene, first, variant, rows, _ in cases:
            with self.subTest(name=scene.name, landing=first, mode=variant):
                self.compare(output, scene, first, variant, rows)
        self.assertIsNone(next(output, None))


if __name__ == "__main__":
    unittest.main()
