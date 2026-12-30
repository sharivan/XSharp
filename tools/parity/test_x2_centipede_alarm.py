"""B62/B63. Compare the actual X2 recovery and fixed color stores to the desktop actor."""

from collections import Counter
import os
import unittest

from annotated_routines import load_game
from managed_clock_control import run_control
from managed_field_symbols import DEC29, SYMBOL_CHECK, documents, source_bytes
from native_probe import Probe
from test_x2_scanner_admission import DIGEST, PACKAGE

SLOT = 0x0D18
CYCLE = (*range(18), *range(14, 0, -1))
SERVICE = (18, 50, 82, 114)
SOURCE = (
    "XSharp.Tests/CommonEnemyIntegrationTests.cs",
    "XSharp.Tests/X2AlarmRoomTests.cs",
    "XSharp.Tests/X2BleckerSpotlightTests.cs",
    "XSharp.Tests/X2BleckerReviewTests.cs",
    "XSharp/Engine/CentipedeAlarmColor.cs",
    "XSharp/Engine/SnesColorComposition.cs",
    "XSharp/Engine/IO/JsonLevelLoader.cs",
    "XSharp/Engine/IO/LevelPackage.cs",
    "XSharp.Enemies.X2/Enemies/Functional/BleckerSpotlight.cs",
    "XSharp.Enemies.X2/Enemies/Functional/CentipedeAlarmActor.cs",
    "XSharpShared/Graphics/Snes/SnesWindowColorFrame.cs",
)


def fixed_color(writes):
    """Resolve all three COLDATA stores in sequence, including overlapping channel selects."""
    rgb = [None]*3
    for value in writes:
        for i, bit in enumerate((0x20, 0x40, 0x80)):
            if value & bit:
                rgb[i] = value & 31
    return tuple(rgb)


def operand(timer):
    low = timer & 31
    return timer if low == 1 else low


def channels():
    return [abs(operand(n)-16) for n in range(16, 144)]


def alarm_actor(image):
    p = Probe(image, db=6, d=SLOT)
    p.put(SLOT+11, 128)
    p.put(0x09DD, 125, 2)
    for addr in range(0xCA, 0xCE):
        p.put(addr, 255)
    p.run(0x2999FF)
    return p


def transfer(p, io):
    """Execute the ROM source of the WRAM service from $7E:2104 up to $7E:212D."""
    for addr in range(0xCA, 0xCE):
        io.put(addr, p.byte(addr))
    io.run(0x088104, stop={0x08812D})
    return [(addr, value) for addr, value in io.writes if addr in (0x2131, 0x2132)]


class AlarmReference(unittest.TestCase):
    @unittest.skipUnless(os.getenv("XSHARP_TEST_FIELD_SOURCE") == "1", "Requires both source trees")
    def test_identical_actor_frame_and_trigger_across_the_two_revisions(self):
        for path in SOURCE:
            if path.startswith("XSharp/Engine/IO/"):
                continue
            with self.subTest(path=path):
                self.assertEqual(source_bytes(path), source_bytes(path, revision=DEC29))

    def test_full_cycle_and_the_reload_exception(self):
        values = channels()
        self.assertEqual(tuple(v & 31 for v in values), CYCLE*4)
        self.assertEqual([values[n-1] for n in SERVICE], [17, 49, 81, 113])
        self.assertEqual(Counter(v & 31 for v in values)[0], 4)
        # Treating all operands as masked loses the four exceptional maxima.
        self.assertEqual([n for n, v in enumerate(values, 1) if (v & 31) != abs(((n+15) & 31)-16)],
                         list(SERVICE))
        self.assertEqual(fixed_color([0x71]), (17, 17, None))
        self.assertEqual(fixed_color([0x71, 0x40, 0x80]), (17, 0, 0))

    def test_color_and_cost_exposure_are_different_questions(self):
        ramp = [n & 31 for n in range(128)]
        self.assertEqual([i for i, v in enumerate(CYCLE*4) if v != ramp[i]],
                         [base+k for base in range(0, 128, 32) for k in range(18, 32)])
        self.assertEqual([bool(v) for v in CYCLE*4], [bool(v) for v in ramp])
        self.assertEqual([i+1 for i, v in enumerate(CYCLE*4) if not v], [1, 33, 65, 97])


@unittest.skipUnless(os.getenv("XSHARP_TEST_ROM_X2"), "Requires the project X2 USA revision")
class NativeAlarm(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")

    def test_detection_through_completion_and_device_register_selection(self):
        p = alarm_actor(self.image)
        io = Probe(self.image, db=0, ix=16)
        self.assertEqual((p.byte(SLOT+1), p.byte(SLOT+58), p.byte(0x1F57)), (4, 15, 1))
        self.assertEqual(transfer(p, io), [(0x2131, 19), (0x2132, 32), (0x2132, 64), (0x2132, 128)])
        raw, red, calls, folds = [], [], [], []
        for i in range(1, 129):
            p.run(0x299A6C)
            self.assertEqual((p.d, p.m, p.ix, p.s), (SLOT, 8, 8, 0x1FF))
            self.assertEqual((p.byte(SLOT+1), p.byte(SLOT+58), p.byte(0x1F57)), (4, i+15, 1))
            if 0x00851E in p.trace:
                calls.append(i)
            self.assertEqual(0x299A8C in p.trace, i in SERVICE)
            if 0x299A93 in p.trace:
                folds.append(i)
            raw.append(p.byte(0xCB))
            stores = transfer(p, io)
            self.assertEqual(stores, [(0x2131, 19), (0x2132, raw[-1] | 32), (0x2132, 64), (0x2132, 128)])
            rgb = fixed_color([value for addr, value in stores if addr == 0x2132])
            self.assertEqual(rgb[1:], (0, 0))
            red.append(rgb[0])
        self.assertEqual(calls, list(SERVICE))
        self.assertEqual(folds, [n for n in range(1, 129) if operand(n+15) < 16])
        self.assertEqual(raw, channels())
        self.assertEqual(red, list(CYCLE)*4)
        p.run(0x299A6C)
        self.assertEqual((p.byte(SLOT+1), p.byte(SLOT+58), p.byte(0x1F57), p.byte(0xCB)), (2, 144, 0, 0))
        self.assertNotIn(0x299A80, p.trace)

    def test_both_sides_of_the_timer_branch_and_last_writer(self):
        for sequence in ((0x20, 0x21, 0x22), (0x22, 0x21, 0x20)):
            p = alarm_actor(self.image)
            colors = []
            for n, timer in enumerate(sequence):
                p.d = SLOT + 64*n
                p.put(p.d+11, 128)
                p.put(p.d+58, timer-1)
                p.run(0x299A6C)
                colors.append(p.byte(0xCB))
            self.assertEqual(colors, [abs(operand(t)-16) for t in sequence])
            self.assertEqual(colors[1], 17)
            self.assertEqual((colors[0], colors[-1]), (16, 14) if sequence[0] == 32 else (14, 16))
            self.assertEqual(p.byte(0xCB), colors[-1])


PROGRAM = r"""
using System.Security.Cryptography;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.IO;
using XSharp.Enemies.X2;
using XSharp.Graphics.Snes;
using XSharp.Math.Fixed.Geometry;
#nullable disable
PREAMBLE

var type = tests.GetType("XSharp.Tests.CommonEnemyIntegrationTests", true);
using var fixture = (IDisposable)Activator.CreateInstance(type);
var engine = (BaseEngine)type.GetField("engine", instance).GetValue(fixture);
type.GetMethod("RegisterBleckerRoom", instance).Invoke(fixture, null);
type.GetMethod("PrepareAlarmSheets", instance).Invoke(fixture, null);
string path = Console.ReadLine();
if (Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(path))) != Console.ReadLine())
    throw new InvalidOperationException("Different Centipede package");
typeof(BaseEngine).GetField("customLevel", instance).SetValue(engine, new JsonLevelLoader(LevelPackage.Read(path)));
typeof(BaseEngine).GetProperty("CurrentStage").SetValue(engine, (ushort)5);
var source = typeof(Blecker).Assembly.GetType("XSharp.Enemies.X2.BleckerSpotlight", true);
var automatic = (Sprite)type.GetMethod("SpawnBleckerPlacement", instance).MakeGenericMethod(source)
    .Invoke(fixture, [(ushort)0x55, (ushort)128, new Vector(80,100)]);
var tick = type.GetMethod("TickBlecker", hidden);
var frame = (SnesWindowColorFrame)typeof(BaseEngine).GetField("snesColor", instance).GetValue(engine);
for (int visit = 0; visit <= 129; visit++)
{
    tick.Invoke(null,[automatic, 1]);
    int red = ((IX2SpotlightColor)automatic).AlarmRed ?? throw new InvalidOperationException("No writer");
    bool effect = engine.ConfigureCentipedeAlarm();
    if (effect != (red != 0) || (effect && (frame.Red != red || frame.MathEnable != 0x13)))
        throw new InvalidOperationException("Unexpected world color");
    Console.WriteLine($"{visit} {red} {effect}");
}
""".replace("PREAMBLE", SYMBOL_CHECK)


class ManagedAlarm(unittest.TestCase):
    def check_build(self, build, revision):
        lines = run_control(build, PROGRAM, [*documents(build, SOURCE, revision=revision),
                                             str(PACKAGE), DIGEST.upper()], x2_enemies=True)
        self.assertEqual(len(lines), 130)
        observed = [0, *(n & 31 for n in range(128)), 0]
        self.assertEqual(lines, [f"{n} {red} {bool(red)}" for n, red in enumerate(observed)])
        native = [0, *(CYCLE*4), 0]
        self.assertEqual(sum(a != b for a, b in zip(observed, native, strict=True)), 56)
        self.assertEqual(list(map(bool, native)), list(map(bool, observed)))

    @unittest.skipUnless(os.getenv("XSHARP_TEST_DEC29_BUILD"), "Requires private ec8ed7b1 assemblies and .NET 9")
    def test_record_each_recovery_write_and_composition_gate(self):
        self.check_build(os.environ["XSHARP_TEST_DEC29_BUILD"], DEC29)

    @unittest.skipUnless(os.getenv("XSHARP_TEST_ACTOR_BUILD"), "Requires private 999a448e assemblies and .NET 9")
    def test_previous_actor_and_composition_gate(self):
        self.check_build(os.environ["XSHARP_TEST_ACTOR_BUILD"], None)


if __name__ == "__main__":
    unittest.main()
