"""B99. Optional X1 recoil visibility control for the 999a448e build.

Exercise the actor's visibility flag without a display. The unmodified
callback, a timing control and a timing plus visibility control all
use the same engine, player, phase and successful pickup handler.
"""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from managed_clock_control import run_control
from managed_field_symbols import SYMBOL_CHECK, documents
from test_x1_pickup_managed import SOURCES
from test_x1_pickup_walk import cell


FILES = SOURCES + ("XSharp.Tests/X1RecoilBlinkTests.cs", "XSharp/Engine/Entities/PlayerCheats.cs")
PROGRAM = r"""
#nullable disable
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Items;
using XSharp.Engine.Players;
""" + SYMBOL_CHECK + r"""
var suite = tests.GetType("XSharp.Tests.LadderGapPhysicsTests", true);
if (typeof(Player).GetProperty("X1WalkingDurations", hidden) == null)
    throw new InvalidOperationException("Missing the X1 walk clock");
var blink = typeof(Player).GetMethod("OnBlink", instance);
var age = typeof(Sprite).GetProperty("BlinkAge", instance);

foreach (int amount in new[] { 2, 8 })
foreach (byte start in new byte[] { 236, 237 })
foreach (string mode in new[] { "stock", "timing", "visibility" })
{
    using var fixture = (IDisposable)Activator.CreateInstance(suite);
    var player = (Player)suite.GetMethod("PrepareX1TankCamera", instance).Invoke(fixture, []);
    var engine = (BaseEngine)suite.GetField("engine", instance).GetValue(fixture);
    var tick = player.GetType().GetMethod("Tick", instance);
    engine.PlayerPhysics = PlayerPhysicsProfile.MegaManXStrict;
    engine.UpdatePlayerPhysicsBeforeActors = true;
    engine.HealthCapacity = 22;
    player.Health = 14;

    // Reproduce the noncharging protection entry from X1RecoilBlinkTests.
    player.GetType().GetMethod("StartRecoil", instance).Invoke(player, []);
    for (int i = 0; i < 30; i++) tick.Invoke(player, [Keys.NONE, true]);
    if (player.TakingDamageFrameCounter != 30 || player.RemainingInvincibilityFrames != 0)
        throw new InvalidOperationException("Unexpected recoil duration");
    player.PushKeys(Keys.NONE);
    typeof(Player).GetMethod("OnThink", instance).Invoke(player, []);
    player.PostThink();
    if (player.RemainingInvincibilityFrames != 60 || !player.Blinking)
        throw new InvalidOperationException("Recoil did not install protection");

    player.AlignX1LogicClock(start);
    player.GetType().GetMethod("Walk", instance).Invoke(player, [Direction.LEFT, false]);
    int admitted = 0, contact = amount == 2 ? 19 : 18;
    player.PreThinkEvent += _ => { admitted++; player.PushKeys(Keys.LEFT); };
    var initialX = player.Origin.X;
    void FourUpdates()
    {
        var award = engine.OnFreezeComplete;
        engine.FreezeForUpdates(4, () =>
        {
            award();
            if (engine.Freezing) FourUpdates();
            else engine.FreezeForUpdates(1, engine.HoldPlayerForCurrentUpdate);
        });
    }
    for (int t = 1; t <= contact + 5 * amount + 4; t++)
    {
        engine.AdvanceMovieLogic();
        if (t == contact)
        {
            Item item = amount == 2 ? new SmallHealthRecover() : new BigHealthRecover();
            item.GetType().GetMethod("OnCollecting", instance).Invoke(item, [player]);
            if (mode != "stock") FourUpdates();
            if (mode == "visibility") player.InvisibleOnNextFrame = false;
        }
        else if (mode == "visibility" && t > contact && admitted == contact)
        {
            // Call only the original flag setter at the existing age.
            // No extra post-think, animation, timer or motion update.
            blink.Invoke(player, [age.GetValue(player)]);
        }
        int delta = ((player.Origin.X - initialX) * 256).Floor();
        Console.WriteLine($"BLINK {amount} {start} {mode} {t} {admitted} {player.X1LogicCounter} " +
            $"{player.RemainingInvincibilityFrames} {(player.InvisibleOnNextFrame ? 0 : 1)} " +
            $"{player.X1WalkingPresentationTicks ?? 0} {player.Health.Floor()} {delta} {age.GetValue(player)}");
    }
}
"""


@unittest.skipUnless(os.environ.get("XSHARP_TEST_CLOCK_BUILD"), "Requires the 999a448e test build and .NET 9")
class ManagedPickupBlink(unittest.TestCase):
    def test_clock_immunity_and_held_visibility_on_both_parities(self):
        build = Path(os.environ["XSHARP_TEST_CLOCK_BUILD"]).resolve(strict=True)
        samples = {}
        for line in run_control(build, PROGRAM, documents(build, FILES)):
            if line.startswith("BLINK "):
                _, amount, start, mode, t, *row = line.split()
                key = int(amount), int(start), mode, int(t)
                self.assertNotIn(key, samples)
                samples[key] = tuple(map(int, row))
        self.assertEqual(len(samples), 570)
        errors = dict(stock=0, timing=0, visibility=0)
        for amount, contact in ((2, 19), (8, 18)):
            for start in (236, 237):
                for mode in errors:
                    period = 5 if mode == "stock" else 4
                    first = period*amount + (0 if mode == "stock" else 2)
                    mismatches = []
                    for t in range(1, contact + 5*amount + 5):
                        v = t - contact
                        moves = t if v <= 0 else contact + max(0, v - first + 1)
                        clock = (start + t) & 255
                        native = 1 if v == 0 else clock & 1
                        visible = native if mode == "visibility" or not 0 <= v < first else (start + contact) & 1
                        hp = 14 + min(amount, max(0, v)//period)
                        ticks = cell(False, moves)[2]
                        expected = (moves, clock, 60 - moves, visible, ticks, hp, -376*moves, moves + 1)
                        key = amount, start, mode, t
                        self.assertEqual(samples[key], expected, key)
                        if samples[key][3] != native:
                            mismatches.append(v)
                    if mode == "visibility":
                        self.assertFalse(mismatches)
                    else:
                        self.assertEqual(mismatches, ([] if (start + contact) & 1 else [0]) + list(range(1, first, 2)))
                    errors[mode] += len(mismatches)
        self.assertEqual(errors, dict(stock=52, timing=46, visibility=0))


if __name__ == "__main__":
    unittest.main()
