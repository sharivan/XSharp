"""P04. Measured X3 controller labels and motion in translated local wall tests."""
from collections import Counter
import os
from pathlib import Path
import unittest

import annotated_routines as asm
from native_probe import C, Probe
from native_x3_catfish_scenes import BEGIN, CLIMB, FROST, HEART, NEONS, TORNADO, load_scene, word
from native_x3_frost_post import catfish


ROOT = os.environ.get("XSHARP_TEST_X3_CAPTURES")
BIN = os.environ.get("XSHARP_TEST_X3_WALL_MANAGED")
SCOPES = {BEGIN: (11, 143, 4), CLIMB: (14, 182, 4), HEART: (2, 26, 0),
          NEONS: (7, 87, 0), FROST: (0, 0, 0), TORNADO: (1, 13, 0)}
# The only buttons present in these windows and their preparation inputs.
PAD = ((0x8000, 32), (0x4000, 16), (0x0800, 2), (0x0200, 1), (0x0100, 4), (0x0080, 64))


def keys(scene, t):
    pad = scene.pad(t)
    if pad & ~sum(button for button, _ in PAD):
        raise ValueError(f"Unexpected P1 button at {scene.name} {t}")
    return sum(key for button, key in PAD if pad & button)


def runs(scene):
    """Keep a repeated request in the same series until action $10 actually ends."""
    start = None
    for t in range(len(scene)):
        if scene.sample(t)[0x09DA] == 0x10:
            if start is None:
                start = t
        elif start is not None:
            yield range(start, t)
            start = None
    if start is not None:
        raise AssertionError("Unexpected partial kick")


def advanced(scene, t):
    return scene.sample(t)[0x09CC] != scene.sample(t - 1)[0x09CC]


def signed(row, a):
    return (word(row, a) ^ 0x8000) - 0x8000


def position(row, a):
    return word(row, a) * 256 + row[a - 1]


def setup(p, scene, window):
    """Prepare a single local controller. No later positions or labels enter the host."""
    t = window.start
    prior = scene.sample(t - 1)
    action = word(prior, 0x09DA)
    p._ram.update({0x7E0000 + i: b for i, b in enumerate(prior)})
    p.run(0x04CA52)
    if not p.p & C or p.y not in (0, 0x40):
        raise ValueError(f"Unexpected wall probe at {scene.name} {t}")
    left = int(p.y == 0x40)
    # Retain the player's within-cell Y and both fractions. Sample the
    # wall column at ten metatile boundaries with the native material reader.
    y = word(prior, 0x09E0) & 15
    materials = []
    for level in range(176, 336, 16):
        p.put(0x0A01, -14 if left else 14)
        p.put(0x0A02, level - 240 - y)
        p.run(0x04BE53)
        materials.append(p.a & 63)
    warm = {0x0212: 8 - prior[0x0A4F], 0x0012: 0, 0x0208: 0, 0x0008: 2, 0x0250: 1}[action]
    record = [left, prior[0x09DC], y, prior[0x09DF], signed(prior, 0x09F2), -signed(prior, 0x09F4),
              action, warm, keys(scene, t - max(1, warm)), prior[0x09CC], *materials, word(prior, 0x0A34)]
    record.extend(keys(scene, j) for j in range(t - warm, t))
    record.extend(keys(scene, j) for j in window if advanced(scene, j))
    return " ".join(map(str, record))


PROGRAM = r"""
using System.Reflection;
using System.Runtime.Loader;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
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
    bool left = v[0] != 0;
    int action = v[6], warm = v[7], clock = v[9];
    using var suite = (IDisposable)Activator.CreateInstance(type)!;
    var engine = (BaseEngine)type.GetField("engine", instance)!.GetValue(suite)!;
    bool first = action == 0x0008, second = action == 0x0250;
    Player player;
    if (first || second)
    {
        // Climb enters the fall from shot one. Heart interrupts shot two.
        player = (Player)type.GetMethod("PrepareX3InterruptedArm", instance)!.Invoke(
            suite, new object[] { second, (byte)2, false, "x3" })!;
    }
    else
    {
        var setup = type.GetMethod("PrepareX3DustSlide", instance)!;
        var stage = setup.GetParameters()[2].DefaultValue!;
        player = (Player)setup.Invoke(suite, new object[] { left, false, stage })!;
    }
    var tick = player.GetType().GetMethod("Tick", instance)!;
    void Step(int k) => tick.Invoke(player, new object[] { (Keys)k, false });
    if (!first)
    {
        // The first-arm fixture already has its own wall and incoming pose.
        int wall = left ? 192 : 256;
        for (int j = 0; j < 10; j++)
            engine.World.ForegroundLayout.AddMap((wall, 176 + 16*j), (CollisionData)v[10+j]);
        int x = second ? 219 : left ? 214 : 249;
        player.Origin = new Vector(FixedSingle.FromPixelsAndSubPixels(x, (byte)v[1]),
                                   FixedSingle.FromPixelsAndSubPixels(240 + v[2], (byte)v[3]));
        if (second)
        {
            player.GetType().GetProperty("ResolvedWallContact", instance)!.SetValue(player, Direction.NONE);
            player.RestoreNativeArmFiring(default);
            player.PushKeys(Keys.LEFT | Keys.DASH);
        }
        else
        {
            if (action == 0x0208)
            {
                player.GetType().GetMethod("Fall", instance)!.Invoke(player, null);
                player.GetType().GetMethod("SetAirSpeed", instance)!.Invoke(
                    player, new object[] { FixedSingle.FromSubpixels(v[20]) });
            }
            player.Velocity = new Vector(FixedSingle.FromSubpixels(v[4]), FixedSingle.FromSubpixels(v[5]));
            player.PushKeys((Keys)v[8]);
        }
    }
    for (int i = 0; i < warm; i++) Step(v[21+i]);
    var start = player.Origin;
    for (int i = 21 + warm; i < v.Length; i++)
    {
        player.AlignX3LogicClock((byte)++clock);
        Step(v[i]);
        // Exclude higher-priority owners before applying controller_fields.
        if (engine.DispatchingX3HeartTank || engine.DispatchingX3HealthRecovery ||
            player.NativeArmFiringState.Active || player.ArmorAirDashState.Phase.ToString() != "Inactive")
            throw new InvalidOperationException("Unexpected controller owner");
        var d = player.Origin - start;
        var vxy = player.ControllerVelocity;
        int offset = 0;
        if (player.WallJumpAge == 2 && !first && !second)
        {
            var flash = engine.Entities.OfType<X3WallKickFlash>().Last();
            offset = flash.Origin.Y.Floor() - player.Origin.Y.Floor();
        }
        Console.WriteLine($"{player.WallJumpAge} {player.State} {d.X.RawValue} {d.Y.RawValue} " +
                          $"{vxy.X.RawValue} {vxy.Y.RawValue} {offset} {player.Direction} {player.WalkingResumeUpdatesRemaining}");
    }
}
"""


@unittest.skipUnless(ROOT and BIN and os.environ.get("XSHARP_TEST_ROM_X3"),
                     "Requires X3 USA, private Catfish scenes and the current local test build")
class Kicks(unittest.TestCase):
    def test_projection_of_all_wall_controllers(self):
        from managed_clock_control import run_control

        directory = Path(BIN).resolve(strict=True)
        image = asm.load_game("X3")
        p = Probe(image, db=6, d=0x09D8)
        p._ram.update(catfish(image))
        scenes = [load_scene(ROOT, name) for name in SCOPES]
        records = [str(directory)] + [setup(p, scene, window) for scene in scenes for window in runs(scene)]
        self.assertEqual(len(records) - 1, 34)
        rows = iter(run_control(directory, PROGRAM, records))
        labels, heights = Counter(), Counter()
        for scene in scenes:
            requests = steps = held = 0
            for window in runs(scene):
                before = scene.sample(window.start - 1)
                arm = word(before, 0x09DA) in (0x0008, 0x0250)
                result = None
                age = 0
                for t in window:
                    r = scene.sample(t)
                    where = scene.name, t
                    if advanced(scene, t):
                        if not r[0x09DB]:
                            age = 0
                            requests += 1
                        age += 1
                        steps += 1
                        result = next(rows).split()
                        labels[result[1]] += 1
                        if age == 2 and not arm:
                            dy = int(result[6])
                            self.assertEqual(dy, (18, 0, -16)[r[0x0A59]], where)
                            heights[dy] += 1
                    else:
                        held += 1
                    self.assertIsNotNone(result, where)
                    self.assertEqual(int(result[0]), age, where)
                    self.assertEqual(result[1], "WALL_JUMP", where)
                    self.assertEqual(result[7], "RIGHT" if r[0x09E9] & 64 else "LEFT", where)
                    self.assertEqual(int(result[8]), r[0x0A27], where)
                    xy = [position(r, a) - position(before, a) for a in (0x09DD, 0x09E0)]
                    expected = [*xy, signed(r, 0x09F2), -signed(r, 0x09F4)]
                    self.assertEqual(list(map(int, result[2:6])), [v << 8 for v in expected], where)
            self.assertEqual((requests, steps, held), SCOPES[scene.name])
        self.assertIsNone(next(rows, None))
        self.assertEqual(labels, {"WALL_JUMP": 451})
        self.assertEqual(heights, {18: 29, 0: 3, -16: 1})


if __name__ == "__main__":
    unittest.main()
