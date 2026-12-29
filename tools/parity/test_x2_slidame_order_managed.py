"""B37/B38. Compare active wall contacts and ceiling order at X2/09 event 40.

The device-free 999a448e control adds an empty IX2PlayerTerrainField
observer. It can forward the actual encounter during physics and expose
the actual head flag to the next controller visit. No player position,
velocity, contact or action is assigned after setup.
"""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from managed_clock_control import run_control
from managed_field_symbols import SYMBOL_CHECK
from test_x2_slidame_closure_managed import records
from test_x2_slidame_order import CASE, EARLY, ROWS, motion


PROGRAM = r"""
#nullable disable
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
""" + SYMBOL_CHECK + r"""
var suite = tests.GetType("XSharp.Tests.CommonEnemyIntegrationTests", true);
AppContext.SetData("APP_CONTEXT_BASE_DIRECTORY", Console.ReadLine() + Path.DirectorySeparatorChar);
var open = suite.GetMethod("LoadSlidamePlacement", instance);
var tick = suite.GetMethod("StepSlidamePlayer", instance);
var fall = suite.GetMethod("FallAtX2Encounter", hidden);
var advance = suite.GetMethod("AdvanceSlidameEncounter", instance);
var setFrame = suite.GetMethod("SetSlidameFrame", instance);
int Q(FixedSingle value)
{
    if (value.RawValue % 256 != 0)
        throw new InvalidOperationException("Unexpected subpixel precision");
    return value.RawValue / 256;
}

foreach (string mode in new[] { "stock", "late", "tap", "early", "latch", "both" })
{
    using var fixture = (IDisposable)Activator.CreateInstance(suite);
    var setup = (System.Runtime.CompilerServices.ITuple)open.Invoke(fixture, [40]);
    var engine = (BaseEngine)suite.GetField("engine", instance).GetValue(fixture);
    var body = (Sprite)setup[0];
    var player = (Player)setup[1];
    engine.GetSpriteSheetByName("X Effects").AddFrameSquence("WallSlideEffect")
        .AddFrame(new Box(0, 0, 8, 8), Box.EMPTY_BOX, 1, false);
    var marker = body.PixelOrigin;
    engine.Camera.LeftTop = marker - (128, 112);
    fall.Invoke(null, [player, marker + (-40, 31), Direction.LEFT]);
    player.Health = 16;
    player.GetType().GetMethod("EnableDamage", instance).Invoke(player, []);
    int age = -280;
    bool advanced = false;
    void Log(string stage) => Console.WriteLine($"BANK {mode} {age} {stage} {Q(player.Origin.X)} " +
        $"{Q(player.Origin.Y)} {Q(player.ControllerVelocity.X)} {Q(player.ControllerVelocity.Y)} " +
        $"{player.State} {player.Health.Floor()} {player.Freezed} {((IX2PlayerTerrainField)body).BlocksRise}");
    player.HealthChangedEvent += (_, hp) => { if (hp <= 0) Log("health"); };
    void Actor()
    {
        if (advanced)
            throw new InvalidOperationException("Second actor pass");
        advanced = true;
        Log("before");
        advance.Invoke(fixture, [body]);
        Log("after");
    }

    Relay relay = null;
    if (mode != "stock" && mode != "late")
    {
        var actions = (Dictionary<string, PrecacheAction>)typeof(BaseEngine)
            .GetField("precacheActions", instance).GetValue(engine);
        actions[typeof(Relay).AssemblyQualifiedName] = new(typeof(Relay)) { Called = true };
        relay = engine.Entities.Create<Relay>().Target;
        relay.Source = (IX2PlayerTerrainField)body;
        relay.Report = mode is "latch" or "both";
        relay.Call = () =>
        {
            Log("terrain");
            if (mode is "early" or "both")
                Actor();
        };
        relay.Spawn();
        relay.NotifySpawn();
        relay.PostSpawn();
    }
    for (; age <= 80; age++)
    {
        int frame = 115 + 280 + age;
        bool release = mode == "late" ? age == 45 : age is 25 or 46 or 58 or 70;
        Keys input = age <= 0 ? Keys.NONE : release ? Keys.LEFT : Keys.LEFT | Keys.JUMP;
        if (age <= 0 || relay == null)
            tick.Invoke(fixture, [body, player, frame, input]);
        else
        {
            advanced = false;
            relay.Armed = true;
            setFrame.Invoke(fixture, [frame]);
            player.RefreshSolidContacts();
            player.GetType().GetMethod("Tick", instance).Invoke(player, [input, true]);
            if (!advanced)
                Actor();
        }
        Log("end");
        if (player.Freezed)
            break;
    }
}

// The engine clears and rebuilds the list of fields during OnThink.
// This empty entity is discovered through the same scan as the real body.
public sealed class Relay : Entity, IX2PlayerTerrainField
{
    public IX2PlayerTerrainField Source;
    public Action Call;
    public bool Report;
    public bool Armed;
    public bool ActiveBeforeTerrain => Armed;
    public bool BlocksRise => Report && Source.BlocksRise;
    public void AdvanceBeforeTerrain(Player p) => Call();
    protected override Box GetHitbox() => Box.EMPTY_BOX;
}
"""


def comparable(row):
    x, y, vx, vy, action, hp, *_ = row
    return x, y, vx, vy, "JUMP" if action == "GOING_UP" else action, hp


@unittest.skipUnless(os.environ.get("XSHARP_TEST_CLOCK_BUILD"), "Requires the 999a448e test build and .NET 9")
class ManagedSlidameOrder(unittest.TestCase):
    def test_moving_fields_and_next_visit_ceiling_bit(self):
        build = Path(os.environ["XSHARP_TEST_CLOCK_BUILD"]).resolve(strict=True)
        samples = {}
        for line in run_control(build, PROGRAM, records(build)):
            data = line.split()
            if data[:1] != ["BANK"]:
                continue
            _, mode, age, stage, x, y, vx, vy, state, hp, frozen, head = data
            key = mode, int(age), stage
            self.assertNotIn(key, samples)
            samples[key] = (int(x), int(y), int(vx), int(vy), state, int(hp), frozen == "True", head == "True")

        divergences = {
            "stock": [43, *range(53, 81)],
            "late": [],
            "tap": [43, *range(53, 81)],
            "early": list(range(44, 78)),
            "latch": [43, *range(53, 81)],
            "both": [],
        }
        self.assertEqual(sum(stage == "end" for _, _, stage in samples), 2160)
        self.assertEqual(sum(stage == "health" for _, _, stage in samples), 6)
        for mode, expected in divergences.items():
            moves_before = mode in ("early", "both")
            last = 77 if moves_before else 80
            diff = []
            heads = []
            for age in range(-CASE.first, last + 1):
                key = mode, age
                row = samples[*key, "end"]
                self.assertEqual(row[6], age == last, key)
                if age >= 40 and row[-1]:
                    heads.append(age)
                if mode == "tap":
                    self.assertEqual(row, samples["stock", age, "end"], key)
                if mode == "latch":
                    self.assertEqual(row == samples["stock", age, "end"], not 66 <= age <= 76, key)
                if age > 0 and mode not in ("stock", "late"):
                    before = samples[*key, "before"]
                    after = samples[*key, "after"]
                    self.assertEqual(after[:2], row[:2], key)
                    if moves_before:
                        self.assertEqual(samples[*key, "terrain"], before, key)
                if age == last:
                    # Observe the health write before the managed break
                    # callback freezes the player and clears speed.
                    hit = samples[*key, "health"]
                    self.assertEqual(row[:7], (*hit[:2], 0, 0, "DYING", 0, True), key)
                    self.assertEqual(hit[5:7], (0, False), key)
                    row = hit
                if comparable(row) != motion(age, mode == "late"):
                    diff.append(age)
            self.assertEqual(diff, expected, mode)
            if mode != "late":
                self.assertEqual(heads, [43, 53, 65, 77] if moves_before else [65], mode)

        for age, row in ROWS.items():
            self.assertEqual(samples["both", age, "terrain"][:2], row[0], age)
            self.assertEqual(samples["both", age, "after"][:2], row[3], age)
        for age, row in EARLY.items():
            self.assertEqual(samples["tap", age, "terrain"][:2], ROWS[age][0], age)
            self.assertEqual(samples["tap", age, "before"][:2], row[0], age)
            self.assertEqual(samples["tap", age, "after"][:2], row[3], age)
        self.assertEqual(samples["early", 44, "end"][:5], (224808, 733901, -376, 0, "GOING_UP"))
        self.assertEqual(samples["both", 44, "end"][:5], (224928, 733901, -376, -659, "FALL"))
        self.assertEqual(samples["stock", 80, "health"][:5], (229432, 733908, -256, 0, "WALL_SLIDE"))


if __name__ == "__main__":
    unittest.main()
