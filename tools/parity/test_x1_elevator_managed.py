"""Optional B72 foreground comparison with the 999a448e test build.

No stage package, media, rendering or native image is required. Run the
real player, lift logic and camera with the lift's prior contact conveyed
by the existing SolidSource fixture. Check the player and the two pulse
arguments independently of the logical scroll.
"""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from managed_clock_control import run_control
from managed_field_symbols import SYMBOL_CHECK, documents
from test_x1_elevator_follow import LAST, edges, expected, pulse


SOURCES = (
    "XSharp.Tests/LadderGapPhysicsTests.cs",
    "XSharp.Tests/X1ElevatorContactTests.cs",
    "XSharp.Tests/X1KuwangerCameraTests.cs",
    "XSharp.Tests/X1HorizontalCameraTests.cs",
    "XSharp.Tests/PlayerSolidContactTests.cs",
    "XSharp/Engine/Partition.cs",
    "XSharp/Engine/Entities/IPlayerSolidContactSource.cs",
    "XSharp/Engine/Entities/PlayerSolidContacts.cs",
    "XSharp/Engine/PlayerSolidContacts.cs",
    "XSharp.Objects.Common/OriginalObjectDefinition.cs",
    "XSharp.Objects.X1/BoomerKuwangerElevator.cs",
    "XSharpShared/Engine/Timing/X1KuwangerGraphicsWork.cs",
    "XSharpShared/Engine/Levels/SteppedShakeControl.cs",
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


PROGRAM = r"""
#nullable disable
using XSharp.Engine;
using XSharp.Engine.World;
using XSharp.Engine.Entities;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
""" + SYMBOL_CHECK + r"""
var suite = tests.GetType("XSharp.Tests.LadderGapPhysicsTests", true);
void Run(string mode)
{
    using var fixture = (IDisposable)Activator.CreateInstance(suite);
    var engine = (BaseEngine)suite.GetField("engine", instance).GetValue(fixture);
    var player = (Player)suite.GetMethod("PinnedX1Player", instance).Invoke(fixture, [(FixedSingle)256]);
    var field = suite.GetMethod("Set", instance);
    field.Invoke(fixture, ["player", engine.Entities.GetReferenceTo<Player>(player)]);
    engine.Camera.FocusOn = null;
    engine.Camera.PostThink();
    typeof(BaseEngine).GetProperty(nameof(BaseEngine.World)).SetValue(engine, new World(20, 8));
    field.Invoke(fixture, ["partition", new Partition<Entity>(new Box(0, 0, 2048, 5120), 20, 8)]);
    engine.UpdatePlayerPhysicsBeforeActors = true;
    engine.CameraConstraintsBox = new Box(1024, 4352, 512, 224);
    engine.Camera.SetOrigin((1334, 4480), false);
    player.GetType().GetMethod("EnableVehicleCollisions", instance).Invoke(player, []);
    player.GetType().GetMethod("ClearFloorContact", instance).Invoke(player, []);
    // Use the fixture's exact controller type. Run its logic directly so
    // initialization of a presentation definition is unnecessary.
    var kind = suite.GetMethod("TickKuwangerElevator", hidden).GetParameters()[0].ParameterType;
    var lift = (Sprite)Activator.CreateInstance(kind);
    lift.Origin = (1408, FixedSingle.FromSubpixels(4480*256 + 128));
    var step = kind.GetMethod("OnThink", instance);
    var contact = kind.GetMethod("GetPlayerSolidContact", instance);
    // The unregistered lift never enters the spatial partition. Relay
    // only the controller's own result to the next ordinary contact scan.
    var bridge = suite.GetMethod("SolidSource", instance).Invoke(fixture, [default(PlayerSolidContact)]);
    var publish = bridge.GetType().GetField("Contact", instance);
    var reads = bridge.GetType().GetField("Reads", instance);
    var shake = lift.GetType().GetProperty("CameraShakeOffset", instance);
    var tick = player.GetType().GetMethod("Tick", instance);
    var camera = engine.Camera;
    int Q(FixedSingle value)
    {
        if (value.RawValue % 256 != 0)
            throw new InvalidOperationException("Fraction outside the 8.8 comparison");
        return value.RawValue / 256;
    }
    void Log(int t)
    {
        var edges = camera.FollowSnapshot;
        int pulse = ((Vector)shake.GetValue(lift)).Y.Floor();
        int left = edges.Left ?? engine.CameraConstraintsBox.Left.Floor();
        int right = edges.Right ?? engine.CameraConstraintsBox.Right.Floor() - 256;
        int top = edges.Top?.Floor() ?? engine.CameraConstraintsBox.Top.Floor();
        int bottom = (edges.Bottom?.Floor() ?? engine.CameraConstraintsBox.Bottom.Floor()) - 224;
        Console.WriteLine($"ELEVATOR {mode} {t} {Q(lift.Origin.Y)} {Q(player.Origin.X)} {Q(player.Origin.Y)} " +
            $"{camera.Left.Floor()} {camera.Top.Floor() + pulse} {left} {right} " +
            $"{top} {bottom} {pulse} {Q(player.ControllerVelocity.Y)} " +
            $"{camera.PreviousScroll.X.Floor()} {camera.PreviousScroll.Y.Floor()}");
    }
    player.Origin = (FixedSingle.FromSubpixels(341749), FixedSingle.FromSubpixels(1137993));
    player.GetType().GetMethod("Fall", instance).Invoke(player, []);
    player.GetType().GetMethod("SetAirSpeed", instance).Invoke(player, [player.Physics.WalkingSpeed]);
    player.Velocity = (FixedSingle.FromSubpixels(376), FixedSingle.FromSubpixels(640));
    player.PushKeys(Keys.RIGHT);
    player.PushKeys(Keys.RIGHT);
    player.UpdatePartition(true);
    camera.FocusOn = player;
    camera.PostThink();
    Log(-1);
    for (int t = 0; t <= 1364; t++)
    {
        tick.Invoke(player, [t < 2 ? Keys.RIGHT : t < 14 ? Keys.LEFT : Keys.NONE, false]);
        int before = ((Vector)shake.GetValue(lift)).Y.Floor();
        step.Invoke(lift, []);
        int now = ((Vector)shake.GetValue(lift)).Y.Floor();
        if (mode == "previous") camera.CarryVerticalShake(0, now);
        if (mode == "current") camera.CarryVerticalShake(before, 0);
        var support = (PlayerSolidContact)contact.Invoke(lift, [player]);
        if (support.BlockingSides != Direction.DOWN || support.CarriesUp != (t >= 61 && t <= 1326))
            throw new InvalidOperationException($"Lost elevator support at {t}");
        publish.SetValue(bridge, support);
        camera.PostThink();
        Log(t);
    }
    Console.WriteLine($"READS {mode} {reads.GetValue(bridge)}");
}
foreach (string mode in new[] { "stock", "previous", "current" }) Run(mode);
"""


def published_top(mode, t):
    """Retain the physical pulse. Omit one input to the follow calculation."""
    if mode == "current" and t >= 1328:
        return max(2560, 2607 - 2*(t - 1328)) + pulse(t)
    return edges(t)[1]


def managed(mode, t):
    if t == -1:
        return (1147008, 341749, 1137993, *edges(-1), 0, 640, *edges(-1)[:2])
    row = list(expected(t))
    if mode == "previous":
        row[-1] -= pulse(t - 1)
    if mode == "current" and t >= 1328:
        row[4] = published_top(mode, t)
        row[8] = max(2560, row[4] - pulse(t) - 2)
        row[-1] = published_top(mode, t - 1)
    return tuple(row)


@unittest.skipUnless(os.environ.get("XSHARP_TEST_CLOCK_BUILD"), "Requires the 999a448e test build and .NET 9")
class ManagedElevator(unittest.TestCase):
    def test_previous_and_current_pulses_in_a_moving_window(self):
        build = Path(os.environ["XSHARP_TEST_CLOCK_BUILD"]).resolve(strict=True)
        samples, reads = {}, {}
        for line in run_control(build, PROGRAM, documents(build, SOURCES)):
            if line.startswith("ELEVATOR "):
                _, mode, t, *values = line.split()
                key = mode, int(t)
                self.assertNotIn(key, samples)
                samples[key] = tuple(map(int, values))
            elif line.startswith("READS "):
                _, mode, count = line.split()
                self.assertNotIn(mode, reads)
                reads[mode] = int(count)
        self.assertEqual(reads, dict(stock=1365, previous=1365, current=1365))
        self.assertEqual(len(samples), 3*(LAST + 2))
        for mode in reads:
            changed = []
            for t in range(-1, LAST + 1):
                row = samples[mode, t]
                self.assertEqual(row, managed(mode, t), (mode, t))
                changed.extend((i, t) for i, (old, new) in enumerate(zip(samples["stock", t], row)) if old != new)
            if mode == "stock":
                self.assertFalse(changed)
            if mode == "previous":
                self.assertEqual(changed, [(12, t) for t in range(1, LAST + 1) if pulse(t - 1)])
            if mode == "current":
                self.assertEqual(sorted(changed), [(i, t) for i, a in ((4, 1329), (8, 1328), (12, 1330))
                                                   for t in range(a, a + 26)])


if __name__ == "__main__":
    unittest.main()
