"""B162. Pin the compiled scrap selector and its metadata to the reviewed X2 build.

The b278f85d private projection excludes X3GravityWellLightTests.cs (CS0103).
"""
import json
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from managed_clock_control import run_control
from managed_field_symbols import SYMBOL_CHECK, documents, source_bytes
from test_x2_pararoid_scraps import SHAPES

B2 = "b278f85d130287be3f85d863e2b8356148211937"
SHEET = "XSharp.Enemies.X2/Assets/Enemies/PararoidS38.json"
SOURCES = (
    "XSharp.Tests/CommonEnemyIntegrationTests.cs",
    "XSharp.Tests/X2PararoidS38ReviewTests.cs",
    "XSharp.Enemies.X2/Enemies/Functional/PararoidS38.cs",
    "XSharp.Enemies.X2/Enemies/Functional/PararoidS38Scrap.cs",
    "XSharp.Enemies.X2/X2ActorDispatcher.cs",
    "XSharp/Engine/Entities/Entity.cs",
)
PROGRAM = r"""
#nullable disable
using XSharp.Engine;
using XSharp.Enemies.X2;
""" + SYMBOL_CHECK + r"""
_ = hidden;
var suite = tests.GetType("XSharp.Tests.CommonEnemyIntegrationTests", true);
var selection = suite.GetMethod("PararoidS38ScrapSelectsItsContactBoxWithItsPoseAndLosesItOnBounce", instance);
foreach ((ushort seed,int width,int height) in new (ushort,int,int)[]{ (1,8,6), (3,12,10), (5,12,10), (7,16,14) })
{
    using var fixture = (IDisposable)Activator.CreateInstance(suite);
    var engine = (BaseEngine)suite.GetField("engine", instance).GetValue(fixture);
    selection.Invoke(fixture,[seed,width,height]);
    var projectile=engine.Entities.OfType<PararoidS38Scrap>().Single();
    if (projectile.SpriteSheetName!=PararoidS38.Data.Key || projectile.CurrentAnimation==null ||
        projectile.ContactDamage!=0 || projectile.CheckTouchingEntities || projectile.Animating)
        throw new InvalidDataException("Changed sheet, pose or post-impact contact");
    Console.WriteLine($"{seed} {projectile.CurrentAnimation.CurrentFrame}");
}
"""


@unittest.skipUnless(os.getenv("XSHARP_TEST_B2_BUILD"), "Requires the b278f85d .NET 9 test build")
class CompiledScrapShots(unittest.TestCase):
    def test_seeded_scrap_choice_and_rebound(self):
        build = Path(os.environ["XSHARP_TEST_B2_BUILD"]).resolve(strict=True)
        observed = run_control(build, PROGRAM, documents(build, SOURCES, revision=B2),
                               x2_enemies=True, x2_gameplay=True)
        sheet = json.loads(source_bytes(SHEET, revision=B2))
        self.assertEqual(sheet["EventId"], 18)
        self.assertEqual(observed, ["1 54", "3 55", "5 56", "7 61"])
        for line, case in zip(observed, SHAPES, strict=True):
            seed, frame = map(int, line.split())
            self.assertEqual(seed, case[0])
            record = sheet["Frames"][frame]
            self.assertEqual(tuple(record[key] for key in ("Width", "Height", "OriginX", "OriginY")),
                             (8, 8, 4, 4))


if __name__ == "__main__":
    unittest.main()
