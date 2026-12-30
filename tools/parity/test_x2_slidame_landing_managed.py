"""B38. Check survival, landing and a second Jump in the packaged X2/09 shaft."""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from managed_clock_control import run_control
from managed_field_symbols import SYMBOL_CHECK
from test_x2_slidame_closure_managed import records
from test_x2_slidame_landing import CASE, focus, motion
from test_x2_slidame_managed import managed


PROGRAM = r"""
#nullable disable
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Math.Fixed;
""" + SYMBOL_CHECK + r"""
var suite = tests.GetType("XSharp.Tests.CommonEnemyIntegrationTests", true);
AppContext.SetData("APP_CONTEXT_BASE_DIRECTORY", Console.ReadLine() + Path.DirectorySeparatorChar);
var open = suite.GetMethod("LoadSlidamePlacement", instance);
var tick = suite.GetMethod("StepSlidamePlayer", instance);
var fall = suite.GetMethod("FallAtX2Encounter", hidden);
int Q(FixedSingle value)
{
    if (value.RawValue % 256 != 0)
        throw new InvalidOperationException("Unexpected subpixel precision");
    return value.RawValue / 256;
}

foreach (string mode in new[] { "stock", "gate", "wide" })
{
    using var fixture = (IDisposable)Activator.CreateInstance(suite);
    var setup = (System.Runtime.CompilerServices.ITuple)open.Invoke(fixture, [40]);
    var engine = (BaseEngine)suite.GetField("engine", instance).GetValue(fixture);
    var body = (Sprite)setup[0];
    var player = (Player)setup[1];
    var marker = body.PixelOrigin;
    engine.Camera.LeftTop = marker - (128, 112);
    fall.Invoke(null, [player, marker + (-40, 31), Direction.LEFT]);
    player.Health = 16;
    player.GetType().GetMethod("EnableDamage", instance).Invoke(player, []);
    var fg = engine.World.ForegroundLayout;
    int top = 2816, left = 768;
    for (int age = -385; age <= 87; age++)
    {
        int t = 385 + age;
        Keys input = t < 241 ? Keys.NONE : t < 253 ? Keys.RIGHT : t < 297 ? Keys.DOWN :
            age <= 0 ? Keys.NONE : age <= 26 ? Keys.UP : age <= 28 || age is >= 72 and <= 81 ? Keys.JUMP : Keys.NONE;
        int head = (int)(fg.GetMapAtCell((player.Origin.Y.Floor() - 22) >> 4,
            player.Origin.X.Floor() >> 4)?.CollisionData ?? 0);
        if (mode == "gate" && input == Keys.UP && head == 0x3B)
        {
            suite.GetMethod("SetSlidameFrame", instance).Invoke(fixture, [115 + t]);
            player.RefreshSolidContacts();
            player.PushKeys(input);
            typeof(Player).GetMethod("OnThink", instance).Invoke(player, []);
            if (player.OnLadderOnly && player.Velocity.Y < 0)
                player.Velocity = player.Velocity.XVector;
            Console.WriteLine($"CLAMP {age} {Q(player.Velocity.Y)}");
            typeof(Sprite).GetMethod("OnPostRender", instance).Invoke(player, []);
            typeof(Player).GetMethod("DoPhysics", instance).Invoke(player, []);
            suite.GetMethod("AdvanceSlidameEncounter", instance).Invoke(fixture, [body]);
        }
        else
            tick.Invoke(fixture, [body, player, 115 + t, input]);

        // This isolated fixture does not dispatch the camera. Carry the
        // same focus rule using each run's own player position.
        if (mode == "wide")
            top = Math.Max(top, player.Origin.Y.Floor() - 256);
        else if (t > 0)
        {
            left += Math.Clamp(player.Origin.X.Floor() - left - 128, -8, 8);
            int y = player.Origin.Y.Floor() - top;
            top += Math.Clamp(y < 96 ? y - 96 : y > 128 ? y - 128 : 0, -8, 8);
        }
        engine.Camera.LeftTop = (left, top);
        Console.WriteLine($"LAND {mode} {age} {Q(player.Origin.X)} {Q(player.Origin.Y)} " +
            $"{Q(player.ControllerVelocity.X)} {Q(player.ControllerVelocity.Y)} {player.State} " +
            $"{player.Health.Floor()} {left} {top} {player.Freezed} {player.DeadByAbiss}");
        if (player.Freezed)
            break;
    }
}
"""


def reference(mode, age):
    if age <= 28:
        return managed(CASE, mode, CASE.parked + age)
    x, y, vx, vy, state, hp = motion(age, -496 if mode == "stock" else 0)
    if 75 <= age <= 81:
        state = "GOING_UP"
    return x, y, vx, vy, state, hp


@unittest.skipUnless(os.environ.get("XSHARP_TEST_CLOCK_BUILD"), "Requires the 999a448e test build and .NET 9")
class ManagedSlidameLanding(unittest.TestCase):
    def test_fall_after_the_ladder_and_ground_jump_below_the_shaft(self):
        build = Path(os.environ["XSHARP_TEST_CLOCK_BUILD"]).resolve(strict=True)
        samples, clamps = {}, []
        for line in run_control(build, PROGRAM, records(build)):
            data = line.split()
            if data[:1] == ["LAND"]:
                _, mode, age, x, y, vx, vy, state, hp, left, top, frozen, abyss = data
                key = mode, int(age)
                self.assertNotIn(key, samples)
                samples[key] = (int(x), int(y), int(vx), int(vy), state, int(hp),
                                int(left), int(top), frozen, abyss)
            if data[:1] == ["CLAMP"]:
                clamps.append(tuple(map(int, data[1:])))
        self.assertEqual(clamps, [(25, 0), (26, 0)])
        self.assertEqual(len(samples), 1385)
        for mode in ("stock", "gate", "wide"):
            wide = mode == "wide"
            camera = 768, 2816
            for age in range(-CASE.parked, 53 if wide else 88):
                row = reference("stock" if wide else mode, age)
                camera = focus(camera, age, row[0] // 256, row[1] // 256, wide)
                self.assertEqual(samples[mode, age], (*row, *camera, "False", "False"), (mode, age))
        self.assertEqual(samples["wide", 53],
                         (223440, 787272, 0, 0, "DYING", 0, 768, 2819, "True", "True"))


if __name__ == "__main__":
    unittest.main()
