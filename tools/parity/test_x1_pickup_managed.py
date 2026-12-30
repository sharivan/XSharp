"""Optional B99 X1 comparison at the source revision in managed_field_symbols.

Use an existing Release build of XSharp.Tests with matching portable
symbols. Only the control compiles. No ROM, disk replay or device needed.
"""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from managed_clock_control import run_control
from managed_field_symbols import SYMBOL_CHECK, documents
from test_x1_pickup_walk import cell


SOURCES = (
    "XSharp.Tests/LadderGapPhysicsTests.cs",
    "XSharp.Tests/X1TankCameraTests.cs",
    "XSharp.Tests/X1HorizontalCameraTests.cs",
    "XSharp/Engine/BaseEngine.cs",
    "XSharp/Engine/Demos/MovieLogicFrame.cs",
    "XSharp/Engine/FrameAdmission.cs",
    "XSharp/Engine/HUDLayouts.cs",
    "XSharp/Engine/Entities/Player.cs",
    "XSharp/Engine/Entities/PlayerX1GunPose.cs",
    "XSharp/Engine/Entities/PlayerArmorGraphics.cs",
    "XSharp/Engine/Entities/Entity.cs",
    "XSharp/Engine/Entities/Sprite.cs",
    "XSharp/Engine/Entities/Items/BigHealthRecover.cs",
    "XSharp/Engine/Entities/Items/SmallHealthRecover.cs",
    "XSharp/Engine/SubTanks.cs",
    "XSharp/Engine/Players/PlayerProfile.cs",
    "XSharpShared/Engine/Consts.cs",
    "XSharpShared/Engine/PlayerPhysicsProfile.cs",
    "XSharpShared/Engine/StrictMegaManXPhysicsProfile.cs",
    "XSharpShared/Math/Fixed/FixedSingle.cs",
    "XSharpShared/Math/Fixed/Geometry/Vector.cs",
)


PROGRAM = r"""
#nullable disable
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Items;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
""" + SYMBOL_CHECK + r"""
var suite = tests.GetType("XSharp.Tests.LadderGapPhysicsTests", true);
var screen = typeof(BaseEngine).GetMethod("HandleScreenEffects", instance);
var frame = typeof(Player).GetField("x1WalkGunFrame", instance);
var remaining = typeof(Player).GetField("x1WalkGunRemaining", instance);
if (typeof(Player).GetProperty("X1WalkingDurations", hidden) == null)
    throw new InvalidOperationException("Missing the ordinary X1 walk clock");

void Run(int amount, int contact, int initial, string mode)
{
    using var fixture = (IDisposable)Activator.CreateInstance(suite);
    var player = (Player)suite.GetMethod("PrepareX1TankCamera", instance).Invoke(fixture, []);
    var engine = (BaseEngine)suite.GetField("engine", instance).GetValue(fixture);
    var tick = player.GetType().GetMethod("Tick", instance);
    engine.PlayerPhysics = PlayerPhysicsProfile.MegaManXStrict;
    engine.UpdatePlayerPhysicsBeforeActors = true;
    engine.HealthCapacity = 22;
    player.Health = initial;
    player.GetType().GetMethod("Walk", instance).Invoke(player, [Direction.LEFT, false]);
    // The fixture has no input device. Supply the same direction on
    // every admitted pre-think, without invoking player logic during holds.
    bool logical = mode is "clock" or "cadence" or "release";
    int admitted = 0;
    if (logical)
        player.PreThinkEvent += _ => { admitted++; player.PushKeys(Keys.LEFT); };
    void Next()
    {
        if (logical)
            engine.AdvanceMovieLogic();
        else
        {
            admitted++;
            tick.Invoke(player, [Keys.LEFT, false]);
        }
    }
    for (int i = 1; i <= contact; i++) Next();
    Item item = amount == 2 ? new SmallHealthRecover() : new BigHealthRecover();
    item.GetType().GetMethod("OnCollecting", instance).Invoke(item, [player]);
    // Keep each actual award callback, changing only when it runs.
    // The second control also separates release from the next move.
    void FourUpdates()
    {
        if (!engine.Freezing || engine.FreezingFrames != 4 || engine.FreezingFrameCounter != 0)
            throw new InvalidOperationException("Missing the ordinary four-count request");
        var award = engine.OnFreezeComplete;
        engine.FreezeForUpdates(4, () =>
        {
            award();
            if (engine.Freezing)
                FourUpdates();
            else if (mode == "release")
                engine.FreezeForUpdates(1, engine.HoldPlayerForCurrentUpdate);
        });
    }
    if (mode is "cadence" or "release")
        FourUpdates();

    bool reset = false;
    int due = System.Math.Min(22 - initial, amount);
    for (int v = 0; v <= 5 * due + 3; v++)
    {
        if (v > 0)
        {
            if (logical)
                Next();
            else
            {
                screen.Invoke(engine, []);
                if (!engine.Freezing)
                {
                    if (!reset && mode == "reset")
                    {
                        frame.SetValue(player, (byte)0);
                        remaining.SetValue(player, (byte)0);
                        reset = true;
                    }
                    Next();
                }
            }
        }
        int x = ((player.Origin.X - 256) * 256).Floor();
        Console.WriteLine($"ROW {mode} {amount} {contact} {initial} {v} {admitted} {x} {player.Origin.Y.Floor()} " +
            $"{player.Health.Floor()} {(engine.Freezing ? 1 : 0)} {player.X1WalkingPresentationIndex ?? -1} " +
            $"{player.X1WalkingPresentationTicks ?? 0} {frame.GetValue(player)} {remaining.GetValue(player)}");
    }
}

foreach (int amount in new[] { 2, 8 })
{
    for (int contact = 1; contact <= 26; contact++)
    {
        Run(amount, contact, 14, "keep");
        Run(amount, contact, 14, "reset");
    }
}
foreach (string mode in new[] { "clock", "cadence", "release" })
{
    Run(2, 19, 14, mode);
    Run(8, 18, 14, mode);
    Run(8, 18, 21, mode);
}
"""


@unittest.skipUnless(os.environ.get("XSHARP_TEST_CLOCK_BUILD"), "Requires the 999a448e test build and .NET 9")
class ManagedPickupWalk(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        build = Path(os.environ["XSHARP_TEST_CLOCK_BUILD"]).resolve(strict=True)
        cls.rows = {}
        for line in run_control(build, PROGRAM, documents(build, SOURCES)):
            if line.startswith("ROW "):
                _, mode, *values = line.split()
                amount, contact, initial, v, *state = map(int, values)
                key = mode, amount, contact, initial, v
                if key in cls.rows:
                    raise ValueError("Repeated managed sample")
                cls.rows[key] = tuple(state)

    def _check(self, amount, contact, initial, mode):
        offsets = (0, 1, 3, 6, 9, 12, 14, 16, 19, 22)
        due = min(22 - initial, amount)
        period = 4 if mode in ("cadence", "release") else 5
        first = period*due + (2 if mode == "release" else 0)
        freeze_until = period*due + int(mode == "release")
        for v in range(5*due + 4):
            key = mode, amount, contact, initial, v
            resumed = max(0, v - first + 1)
            distance = -376*(contact + resumed)
            hp = initial + min(due, v//period)
            age = resumed if mode == "reset" and resumed else contact + resumed
            _, image, ticks, _ = cell(False, age)
            step = image - 3
            expected = (contact + resumed, distance, 303, hp, int(v < freeze_until), offsets[step], ticks, step, ticks)
            self.assertEqual(self.rows[key], expected, key)
        return self.rows[mode, amount, contact, initial, first][-2:]

    def test_phase_preserved_on_first_free_visit(self):
        differences = []
        for amount in (2, 8):
            for contact in range(1, 27):
                preserved = self._check(amount, contact, 14, "keep")
                altered = self._check(amount, contact, 14, "reset")
                self.assertEqual(preserved == altered, contact == 26)
                if preserved != altered:
                    differences.append((amount, contact))
        self.assertEqual(len(differences), 50)

    def test_logical_frame_healing_and_release(self):
        for amount, contact, hp in ((2, 19, 14), (8, 18, 14), (8, 18, 21)):
            due = min(amount, 22 - hp)
            for mode in ("clock", "cadence", "release"):
                self._check(amount, contact, hp, mode)
            for mode, first in (("clock", 5*due), ("cadence", 4*due), ("release", 4*due + 2)):
                before = self.rows[mode, amount, contact, hp, first - 1]
                after = self.rows[mode, amount, contact, hp, first]
                self.assertEqual((before[0], after[0]), (contact, contact + 1))
                self.assertEqual(after[1] - before[1], -376)


if __name__ == "__main__":
    unittest.main()
