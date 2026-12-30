"""B91. Compare X2 USA assembly bounds to the compiled body and available auxiliary frames.

The b278f85d private test build excludes X3GravityWellLightTests.cs (CS0103).
"""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
from test_x2_solar_attachments import BODY, cycle, extent
from managed_clock_control import run_control
from managed_field_symbols import SYMBOL_CHECK, documents

B2 = "b278f85d130287be3f85d863e2b8356148211937"
SOURCES = (
    "XSharp/Engine/Entities/Entity.cs",
    "XSharp/Engine/Entities/Sprite.cs",
    "XSharp/Engine/Entities/Player.cs",
    "XSharp/Engine/Entities/Enemies/Enemy.cs",
    "XSharp.Enemies.Common/ContentEnemy.cs",
    "XSharp.Enemies.Common/EnemyDefinition.cs",
    "XSharp.Enemies.X2/Enemies/Functional/SoleSolar.cs",
    "XSharp.Tests/CommonEnemyIntegrationTests.cs",
    "XSharp.Tests/X2SoleSolarReviewTests.cs",
)

HEAD = r"""
#nullable disable
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Graphics;
using XSharp.Enemies.X2;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
""" + SYMBOL_CHECK + r"""
var suite = tests.GetType("XSharp.Tests.CommonEnemyIntegrationTests",true);
var step = suite.GetMethod("StepSoleSolar", hidden);
"""
PROGRAM = HEAD + r"""
foreach (bool right in new[]{false,true})
{
    using var fixture = (IDisposable)Activator.CreateInstance(suite);
    var engine = (BaseEngine)suite.GetField("engine",instance).GetValue(fixture);
    suite.GetMethod("Prepare",instance).Invoke(fixture,[typeof(SoleSolar)]);
    engine.Camera.SetOrigin(new Vector(100,116),false);
    var player = (Player)suite.GetMethod("Target",instance).Invoke(fixture,null);
    player.Origin = (right?164:36,36);
    var body = (SoleSolar)suite.GetMethod("Spawn",instance).Invoke(fixture,[typeof(SoleSolar)]);
    if (!right)
    {
        var frames = SoleSolar.Data.Art.Frames;
        Console.WriteLine(frames.Length);
        foreach (var f in frames)
            Console.WriteLine($"{f.Width} {f.Height} {f.OriginX} {f.OriginY}");
    }
    for (int t=0; t<=304; t++)
    {
        if (t==151) body.Light=SoleSolarLight.Dim;
        if (t==250) body.Light=SoleSolarLight.Bright;
        if (t>0) step.Invoke(null,[body,1]);
        var users = engine.Entities.OfType<Sprite>().Count(s=>s.SpriteSheetName==body.SpriteSheetName);
        Console.WriteLine($"{t} {body.Origin.X.Floor()+932} {body.Origin.Y.Floor()+804} {body.ControllerAge} {body.Phase} {body.Direction} {body.CurrentAnimation.CurrentFrame} {engine.Entities.Count()} {users} {body.Visible}");
    }
}
"""

PHASES = {
    0: "Initializing", 1: "Dormant", 2: "Waking", 17: "Rising", 81: "Open", 142: "Charging",
    151: "Retracting", 152: "Closing", 222: "Lowering", 287: "Dormant", 288: "Waking", 303: "Rising",
}


@unittest.skipUnless(os.getenv("XSHARP_TEST_ROM_X2") and os.getenv("XSHARP_TEST_B2_BUILD"),
                     "Set XSHARP_TEST_ROM_X2 and XSHARP_TEST_B2_BUILD for the b278f85d control")
class SolarAssemblyControl(unittest.TestCase):
    def test_body_pose_matches_missing_queues_have_distinct_frames(self):
        image = load_game("X2")
        build = Path(os.environ["XSHARP_TEST_B2_BUILD"])
        lines = iter(run_control(build, PROGRAM, documents(build, SOURCES, revision=B2),
                                 x2_gameplay=True, x2_enemies=True))
        frames = [tuple(map(int, next(lines).split())) for _ in range(int(next(lines)))]
        self.assertEqual(len(frames), 55)
        self.assertEqual((frames[35], frames[44]), ((8, 64, 3, 32),)*2)
        for right in (False, True):
            extras = []
            for t, (x, y), pose, groups in cycle(image, right):
                phase = PHASES[max(k for k in PHASES if k <= t)]
                direction = "RIGHT" if right and t >= 2 else "LEFT"
                self.assertEqual(next(lines), f"{t} {x} {y} {t} {phase} {direction} {pose} 3 1 True")
                for row, parts, center in groups:
                    w, h, ox, oy = frames[row.pose]
                    if row.attr & 64:
                        ox = w-ox
                    self.assertEqual(extent(parts, center), (-ox, -oy, w-ox, h-oy))
                    if row.owner != BODY:
                        self.assertNotEqual(row.pose, pose)
                        extras.append((t, row.pose))
            self.assertEqual((len(extras), extras[0], extras[-1]), (312, (2, 35), (304, 35)))
        self.assertIsNone(next(lines, None))


if __name__ == "__main__":
    unittest.main()
