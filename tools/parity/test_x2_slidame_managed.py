"""B37/B38. Check the three late Slidame ladder climbs at revision 999a448e.

Run against an existing .NET 9 test build and the packaged geometry of
stages 00 and 09. Verify each input package and portable symbol before
using the test fixture. No display or stage images are needed.
"""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import ROOT
from managed_clock_control import run_control
from managed_field_symbols import SYMBOL_CHECK, documents, source_bytes
from test_x2_slidame_motion import CASES, MARKERS, approach, cells


SOURCES = (
    "XSharp.Tests/LadderGapPhysicsTests.cs",
    "XSharp.Tests/CommonEnemyIntegrationTests.cs",
    "XSharp.Tests/NativeLevelAnimationTests.cs",
    "XSharp.Tests/NativeEventActivationTests.cs",
    "XSharp.Tests/SlidameControlTests.cs",
    "XSharp.Tests/X2EncounterPlayer.cs",
    "XSharp.Tests/X2SlidameEncounterTests.cs",
    "XSharp.Tests/X2SlidameReachabilityTests.cs",
    "XSharp.Enemies.X2/Enemies/Functional/Slidame.cs",
    "XSharp.Enemies.X2/Enemies/Functional/SlidameFieldContact.cs",
    "XSharp.Enemies.X2/Enemies/Functional/SlidameSideDevice.cs",
    "XSharp.Enemies.X2/Enemies/Functional/SlidameTerrain.cs",
    "XSharp/Engine/BaseEngine.cs",
    "XSharp/Engine/IO/JsonLevelLoader.cs",
    "XSharp/Engine/IO/LevelPackage.cs",
    "XSharp/Engine/Entities/Entity.cs",
    "XSharp/Engine/Entities/Sprite.cs",
    "XSharp/Engine/Entities/Player.cs",
    "XSharp/Engine/Entities/PlayerX1Victory.cs",
    "XSharp/Engine/Entities/PlayerX1ControllerDispatch.cs",
    "XSharp/Engine/Entities/PlayerSolidContacts.cs",
    "XSharp/Engine/Entities/PlayerTerrainMotion.cs",
    "XSharp/Engine/Entities/PlayerX2FieldTerrain.cs",
    "XSharp/Engine/PlayerSolidContacts.cs",
    "XSharp/Engine/Players/PlayerProfile.cs",
    "XSharp/Engine/World/World.cs",
    "XSharp/Engine/World/Map.cs",
    "XSharp/Engine/World/Layout.cs",
    "XSharpShared/Engine/Consts.cs",
    "XSharpShared/Engine/PlayerPhysicsProfile.cs",
    "XSharpShared/Engine/MegaManX2PhysicsProfile.cs",
    "XSharpShared/Math/Fixed/FixedSingle.cs",
    "XSharpShared/Math/Fixed/Geometry/Box.cs",
    "XSharpShared/Math/Fixed/Geometry/Vector.cs",
)


def records(build):
    for level in ("00", "09"):
        name = f"XSharp.LevelSandbox/Assets/Levels/X2/{level}.xlevel"
        if (ROOT / name).read_bytes() != source_bytes(name):
            raise ValueError("Wrong stage package " + level)
    yield from documents(build, SOURCES)
    yield str(ROOT)


PROGRAM = r"""
#nullable disable
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
""" + SYMBOL_CHECK + r"""
var suite = tests.GetType("XSharp.Tests.CommonEnemyIntegrationTests", true);
// Point the fixture's checkout lookup at the same verified package directory.
AppContext.SetData("APP_CONTEXT_BASE_DIRECTORY", Console.ReadLine() + Path.DirectorySeparatorChar);
var open = suite.GetMethod("LoadSlidamePlacement", instance);
var tick = suite.GetMethod("StepSlidamePlayer", instance);
var fall = suite.GetMethod("FallAtX2Encounter", hidden);
int Q(FixedSingle value)
{
    if (value.RawValue % 256 != 0)
        throw new InvalidOperationException("Fraction outside the 8.8 comparison");
    return value.RawValue / 256;
}

void Run(int index, int dx, int dy, int walk, int down, int parked, int ladderX, string mode)
{
    using var fixture = (IDisposable)Activator.CreateInstance(suite);
    var setup = (System.Runtime.CompilerServices.ITuple)open.Invoke(fixture, [index]);
    var engine = (BaseEngine)suite.GetField("engine", instance).GetValue(fixture);
    var body = (Sprite)setup[0];
    var player = (Player)setup[1];
    var marker = body.PixelOrigin;
    engine.Camera.LeftTop = marker - (128, 112);
    fall.Invoke(null, [player, marker + (dx, dy), Direction.LEFT]);
    player.Health = 16;
    int first = index == 40 ? 115 : 51;
    int top = marker.Y.Floor() + dy + 17;
    var fg = engine.World.ForegroundLayout;
    // Use native map cells directly. The managed world pixel offset is (0, -1).
    int Cell(int x, int y) => (int)(fg.GetMapAtCell(y >> 4, x >> 4)?.CollisionData ?? 0);
    int t = 0;
    player.BlockedUpEvent += _ => Console.WriteLine($"HEAD {index} {mode} {t} " +
        $"{Q(player.Origin.X)} {Q(player.Origin.Y)} {Q(player.Velocity.Y)} {player.State} {player.OnLadderOnly}");
    Console.WriteLine($"START {index} {mode} {marker.X.Floor()} {marker.Y.Floor()} {engine.CurrentStage}");
    bool gate = mode == "gate" || mode == "heldgate";
    int up = mode == "hold" || mode == "heldgate" ? 64 : 26;
    for (; t <= parked + up + 2; t++)
    {
        int head = Cell(player.Origin.X.Floor(), player.Origin.Y.Floor() - 22);
        Keys input = t < walk ? Keys.NONE : t < down ? Keys.RIGHT : t < down + 44 ? Keys.DOWN :
            t <= parked ? Keys.NONE : t <= parked + up ? Keys.UP : Keys.JUMP;
        if ((gate || mode == "split") && input == Keys.UP && head == 0x3B)
        {
            // Expand StepSlidamePlayer and Probe.Tick only at this contact.
            // Keep Up and all timers. The split control changes no values.
            suite.GetMethod("SetSlidameFrame", instance).Invoke(fixture, [first + t]);
            player.RefreshSolidContacts();
            player.PushKeys(input);
            typeof(Player).GetMethod("OnThink", instance).Invoke(player, []);
            int vy = Q(player.Velocity.Y);
            if (gate && player.OnLadderOnly && vy < 0)
                player.Velocity = player.Velocity.XVector;
            Console.WriteLine($"GATE {index} {mode} {t} {head} {vy} {Q(player.Velocity.Y)} {player.State}");
            typeof(Sprite).GetMethod("OnPostRender", instance).Invoke(player, []);
            typeof(Player).GetMethod("DoPhysics", instance).Invoke(player, []);
            suite.GetMethod("AdvanceSlidameEncounter", instance).Invoke(fixture, [body]);
        }
        else
            tick.Invoke(fixture, [body, player, first + t, input]);
        if (engine.Camera.LeftTop != marker - (128, 112))
            throw new InvalidOperationException($"Unexpected scroll at {index} visit {t}");
        Console.WriteLine($"SLIDE {index} {mode} {t} {Q(player.Origin.X)} {Q(player.Origin.Y)} " +
            $"{Q(player.ControllerVelocity.X)} {Q(player.ControllerVelocity.Y)} {player.State} {player.Health.Floor()} " +
            $"{head} {Cell(ladderX, top - 1)} {Cell(ladderX, top)} {Cell(ladderX, top + 16)}");
    }
}
foreach (string mode in new[] { "stock", "split", "gate" })
{
    if (mode != "split")
    {
        Run(56, 0, 63, 6, 47, 315, 6584, mode);
        Run(55, -40, 15, 6, 53, 364, 1432, mode);
    }
    Run(40, -40, 31, 241, 253, 385, 872, mode);
}
Run(40, -40, 31, 241, 253, 385, 872, "hold");
Run(40, -40, 31, 241, 253, 385, 872, "heldgate");
"""


def reference(case, mode, t):
    # The CPU hold fork checks the same stationary pose through Up 64,
    # followed by exactly the same two Jump visits as the shorter route.
    if mode in ("hold", "heldgate") and t > case.parked + 26:
        age = t - case.parked
        t = case.parked + (26 if age <= 64 else age - 38)
    return approach(case, t)


def managed(case, mode, t):
    x, y, vx, vy, state, hp = reference(case, mode, t)
    age = t - case.parked
    if mode in ("gate", "heldgate") or age < 25:
        return x, y, vx, vy, state, hp
    if mode == "hold" and age >= 28:
        # Two mounts, separated by another ceiling collision on Up 37.
        if age <= 36:
            y -= 432
            vy, state = 64, "LADDER" if age == 36 else "PRE_LADDER_CLIMB"
        elif age <= 38:
            y -= 552
            vy, state = -376, "GOING_UP" if age == 37 else "FALL"
        else:
            y -= 488
            if age <= 47:
                vy, state = 64, "LADDER" if age == 47 else "PRE_LADDER_CLIMB"
    else:
        y -= 376 if age == 25 else 496
        if age < 28:
            vy = -376
        if age in (26, 27):
            state = "GOING_UP" if age == 26 else "FALL"
    return x, y, vx, vy, state, hp


@unittest.skipUnless(os.environ.get("XSHARP_TEST_CLOCK_BUILD"), "Requires the 999a448e test build and .NET 9")
class ManagedSlidame(unittest.TestCase):
    def test_ladder_ceiling_after_the_field_rewrite(self):
        build = Path(os.environ["XSHARP_TEST_CLOCK_BUILD"]).resolve(strict=True)
        samples, markers, gates, blocked = {}, {}, [], []
        for line in run_control(build, PROGRAM, records(build)):
            if line.startswith("START "):
                _, index, mode, *point = line.split()
                key = int(index), mode
                self.assertNotIn(key, markers)
                markers[key] = tuple(map(int, point))
            if line.startswith("GATE "):
                gates.append(line)
            if line.startswith("HEAD "):
                blocked.append(line)
            if line.startswith("SLIDE "):
                _, index, mode, tick, x, y, vx, vy, state, hp, head, *values = line.split()
                key = int(index), mode, int(tick)
                self.assertNotIn(key, samples)
                motion = int(x), int(y), int(vx), int(vy), state, int(hp)
                samples[key] = motion, int(head), tuple(map(int, values))
        expected_gates, expected_blocked = [], []
        self.assertEqual((len(samples), len(markers)), (3620, 9))
        for mode in ("stock", "split", "gate", "hold", "heldgate"):
            long = mode in ("hold", "heldgate")
            gate = mode in ("gate", "heldgate")
            up = 64 if long else 26
            for case in CASES:
                index = case.marker
                if (mode == "split" or long) and index != 40:
                    continue
                self.assertEqual(markers[index, mode], (*MARKERS[index], 0 if index == 56 else 9))
                errors = []
                stop = case.parked + up + 3
                for t in range(stop):
                    key = index, mode, t
                    motion, head, material = samples[key]
                    self.assertEqual(material, cells(case, t), key)
                    self.assertEqual(motion, managed(case, mode, t), key)
                    age = t - case.parked
                    if mode == "split" or (long and age <= 26):
                        self.assertEqual(samples[key], samples[index, "gate" if gate else "stock", t], key)
                    if motion != reference(case, mode, t):
                        errors.append(t)
                    if 24 <= age <= up:
                        self.assertEqual(head, 19 if age == 24 else 59, key)
                    if (gate or mode == "split") and 25 <= age <= up:
                        after = 0 if gate else -376
                        expected_gates.append(f"GATE {index} {mode} {t} 59 -376 {after} LADDER")
                self.assertEqual(errors, [] if gate else list(range(case.parked + 25, stop)))
                if not gate:
                    for age in ((26, 37) if long else (26,)):
                        t = case.parked + age
                        x, y = managed(case, mode, t)[:2]
                        expected_blocked.append(f"HEAD {index} {mode} {t} {x} {y} -376 LADDER True")
        self.assertEqual(gates, expected_gates)
        self.assertEqual(blocked, expected_blocked)


if __name__ == "__main__":
    unittest.main()
