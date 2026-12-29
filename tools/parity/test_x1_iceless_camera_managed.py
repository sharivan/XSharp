"""B72. Check the managed camera in isolation using the 418 Rev 1 focus positions."""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from managed_clock_control import run_control
from managed_field_symbols import DEC29, SYMBOL_CHECK, documents
from test_x1_iceless_camera import BOUNDS, position, samples, scroll


DECEMBER_29 = __name__ == "__main__" and sys.argv[1:] == ["--dec29"]
SOURCES = (
    "XSharp.Tests/LadderGapPhysicsTests.cs",
    "XSharp.Tests/X1HorizontalCameraTests.cs",
    "XSharp.Tests/X1KuwangerCameraTests.cs",
    "XSharp/Engine/Partition.cs",
    "XSharp/Engine/BaseEngine.cs",
    "XSharp/Engine/Entities/Player.cs",
    "XSharp/Engine/Entities/Camera.cs",
    "XSharp/Engine/Entities/Entity.cs",
    "XSharp/Engine/Entities/Sprite.cs",
    "XSharp/Engine/World/World.cs",
    "XSharpShared/Engine/Consts.cs",
    "XSharpShared/Engine/PlayerPhysicsProfile.cs",
    "XSharpShared/Engine/StrictMegaManXPhysicsProfile.cs",
    "XSharpShared/Math/Fixed/FixedSingle.cs",
    "XSharpShared/Math/Fixed/Geometry/Box.cs",
    "XSharpShared/Math/Fixed/Geometry/Vector.cs",
)


def records(build, history, *, revision=None):
    yield from documents(build, SOURCES, revision=revision)
    for r in history:
        x, y = position(r)
        yield f"{x} {y}"


PROGRAM = r"""
#nullable disable
using XSharp.Engine;
using XSharp.Engine.World;
using XSharp.Engine.Entities;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
""" + SYMBOL_CHECK + r"""
var suite = tests.GetType("XSharp.Tests.LadderGapPhysicsTests", true);
var points = Enumerable.Range(0, 419).Select(i =>
{
    int[] xy = Console.ReadLine().Split(' ').Select(int.Parse).ToArray();
    return new Vector(FixedSingle.FromSubpixels(xy[0]), FixedSingle.FromSubpixels(xy[1]));
}).ToArray();

_ = hidden;
foreach (string mode in new[] { "exact", "integer", "late" })
{
    using var fixture = (IDisposable)Activator.CreateInstance(suite);
    var engine = (BaseEngine)suite.GetField("engine", instance).GetValue(fixture);
    var player = (Player)suite.GetMethod("PinnedX1Player", instance).Invoke(fixture, [(FixedSingle)256]);
    var field = suite.GetMethod("Set", instance);
    field.Invoke(fixture, ["player", engine.Entities.GetReferenceTo<Player>(player)]);
    var camera = engine.Camera;
    camera.FocusOn = null;
    camera.PostThink();
    typeof(BaseEngine).GetProperty(nameof(BaseEngine.World)).SetValue(engine, new World(28, 8));
    field.Invoke(fixture, ["partition", new Partition<Entity>(new Box(0, 0, 2048, 7168), 28, 8)]);
    engine.UpdatePlayerPhysicsBeforeActors = true;
    engine.CameraConstraintsBox = new Box(1280, 0, 512, 2784);
    player.Origin = points[0];
    player.UpdatePartition(true);
    camera.FocusOn = player;
    camera.SetOrigin((1664, 1119), false);
    camera.RestoreX1Follow(1280, 1536, 1720, (1536, 991), (0, 2560, 1111));
    for (int i = 1; i <= 418; i++)
    {
        Vector origin = mode == "late" ? points[i - 1] : mode == "integer" ? points[i].RoundToFloor() : points[i];
        player.Origin = origin;
        player.UpdatePartition(true);
        camera.PostThink();
        if (player.Origin != origin)
            throw new InvalidOperationException("Unexpected horizontal clip");
        var edge = camera.FollowSnapshot;
        var bounds = engine.CameraConstraintsBox;
        Console.WriteLine($"FOCUS {mode} {i} {camera.Left.Floor()} {camera.Top.Floor()} " +
            $"{camera.PreviousScroll.X.Floor()} {camera.PreviousScroll.Y.Floor()} " +
            $"{edge.Left ?? bounds.Left.Floor()} {edge.Right ?? (bounds.Right.Floor() - 256)} " +
            $"{edge.Top?.Floor() ?? bounds.Top.Floor()} {(edge.Bottom?.Floor() ?? bounds.Bottom.Floor()) - 224}");
    }
}
"""


@unittest.skipUnless(os.environ.get("XSHARP_TEST_CLOCK_BUILD"), "Requires a supported test build and .NET 9")
class ManagedIcelessCamera(unittest.TestCase):
    def test_exact_integer_and_one_visit_late_focus(self):
        build = Path(os.environ["XSHARP_TEST_CLOCK_BUILD"]).resolve(strict=True)
        self.check_build(build, revision=DEC29 if DECEMBER_29 else None)

    def check_build(self, build, *, revision=None):
        history = samples()
        results = {}
        for line in run_control(build, PROGRAM, records(build, history, revision=revision)):
            fields = line.split()
            if fields[:1] == ["FOCUS"]:
                _, mode, tick, *data = fields
                key = mode, int(tick)
                self.assertNotIn(key, results)
                results[key] = tuple(map(int, data))
        self.assertEqual(len(results), 1254)
        for mode in ("exact", "integer", "late"):
            changed = []
            for tick in range(1, 419):
                source = tick - int(mode == "late")
                row = results[mode, tick]
                self.assertEqual(row, (*scroll(history[source]), *scroll(history[max(0, source - 1)]), *BOUNDS),
                                 (mode, tick))
                if row[:2] != scroll(history[tick]):
                    changed.append(tick)
            if mode == "late":
                self.assertEqual((len(changed), changed[0]), (92, 95))
            else:
                self.assertEqual(changed, [])


if __name__ == "__main__":
    unittest.main(argv=[sys.argv[0]] if DECEMBER_29 else None)
