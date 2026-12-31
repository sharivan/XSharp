"""P04. Vacant body fractions and the first Sea Canthller gate request in X2 USA.

The private b278f85d build excludes X3GravityWellLightTests.cs (CS0103).
"""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from managed_clock_control import run_control
from managed_field_symbols import SYMBOL_CHECK, current_documents, documents
import test_x2_sea_course as course
from test_x2_sea_wait_managed import B2


BODY = course.BODY
INITIAL = 128*256
BEFORE = INITIAL+511+31*383
SOURCES = (
    "XSharpShared/Engine/Parity/ContentObjectSlotPool.cs",
    "XSharpShared/Engine/Parity/SnesObjectSlotPool.cs",
    "XSharpShared/Engine/Parity/X2Cx4Geometry.cs",
    "XSharp.Enemies.X2/X2ActorDispatcher.cs",
    "XSharp.Enemies.X2/X2ActorDispatcher.MovieImport.cs",
    "XSharp.Enemies.X2/Enemies/Functional/SeaCanthller.cs",
    "XSharp.Enemies.X2/Enemies/Functional/SeaCanthllerRoute.cs",
    "XSharp.Tests/SeaCanthllerGateTests.cs",
)

PROGRAM = r"""
#nullable disable
using XSharp.Enemies.X2;
using XSharp.Engine.Parity;
""" + SYMBOL_CHECK + r"""
_ = hidden;
_ = instance;
foreach (bool partial in new[]{true, false})
for (int f = 0; f <= 255; f++)
{
    var pool = new ContentObjectSlotPool(0xD18, 64, 15, true);
    var source = new byte[8192];
    source[0xD1C] = (byte) f;
    source[0xD1F] = 45;
    if (partial) pool.RestoreVacantRecords(source);
    else pool.ImportInitialState(source);
    if (!pool.TryAllocate(10, out var slot) || slot.Address != 0xD18)
        throw new InvalidOperationException("Different first slot");
    var route = new SeaCanthllerRoute();
    route.Reset(slot.ApplyFractions((384, 1216)));
    int x() => route.Origin.X.RawValue >> 8;
    int initial = x(), end236 = -1;
    for(int n = 205; n <= 239; n++)
    {
        var result = route.Advance(313, n-26, () => 0, broken:false);
        if(n == 236) end236 = x();
        if(result.Player != SeaCanthllerRoute.PlayerRequest.Wait) continue;
        Console.WriteLine($"{partial} {f} {initial} {end236} {n} {x()} {route.Origin.Y.RawValue >> 8} {route.Cursor} {route.Velocity.X.RawValue >> 8}");
        break;
    }
}
"""


def prior(image, fraction):
    p = course.body(image, BEFORE+fraction, 307245, 5, 384, 313)
    p.put(BODY+3, 2)
    p.put(BODY+26, 383, 2)
    p.put(0x1F53, 192, 2)
    p.put(0x1F55, 1200, 2)
    p.put(0x09FF, 16)
    p.put(0x09CC, 211)
    return p


def request(fraction):
    return 238 if fraction >= 160 else 239


class SeaFraction(unittest.TestCase):
    @unittest.skipUnless(os.getenv("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2")
    def test_all_fraction_branches_and_four_full_requests(self):
        image = course.load_game("X2")
        for f in range(256):
            p = prior(image, f)
            p.run(0x07D858, stop=(0x07D8B8, 0x07D8C8))
            self.assertEqual(p.pc, 0x07D8B8 if f >= 160 else 0x07D8C8, f)
        for f in (0, 159, 160, 231):
            p = prior(image, f)
            with course.SynchronousMath(image, course.Polar()).attach(p) as unit:
                for n in range(237, request(f)+1):
                    p.put(0x09CC, n-26)
                    p.run(course.ENTRY, stop=(course.END,))
                    wait = request(f) == n
                    self.assertEqual((0x07D93D in p.trace, 0x08DCDD in p.trace), (wait, wait))
                    self.assertEqual((p.byte(0x0A7B), p.word(BODY+53)), (158, 8) if wait else (0, 5))
                    self.assertEqual(course.velocity(p), (0, 0) if wait else (383, 0))
                    x = BEFORE+f+383*(n-236-int(wait))
                    self.assertEqual(course.point(p), (x, 307245))
                self.assertEqual([c.pc for c in unit.calls], [] if f >= 160 else [31, 16])

    @unittest.skipUnless(os.getenv("XSHARP_TEST_B2_BUILD"), "Set XSHARP_TEST_B2_BUILD")
    def test_full_and_vacant_imports_through_the_compiled_route(self):
        build = Path(os.environ["XSHARP_TEST_B2_BUILD"])
        self.check_routes(build, documents(build, SOURCES, revision=B2))

    @unittest.skipUnless(os.getenv("XSHARP_TEST_SEA_ENGINE"), "Set XSHARP_TEST_SEA_ENGINE")
    def test_full_and_vacant_imports_through_the_current_route(self):
        build = Path(os.environ["XSHARP_TEST_SEA_ENGINE"])
        self.check_routes(build, current_documents(build, SOURCES))

    def check_routes(self, build, inputs):
        rows = iter(run_control(build, PROGRAM, inputs, x2_enemies=True))
        for partial in (True, False):
            for f in range(256):
                n = request(f)
                stop = BEFORE+f+383*(n-237)
                self.assertEqual(next(rows), f"{partial} {f} {INITIAL+f} {BEFORE+f} {n} {stop} 307245 8 0")
        self.assertIsNone(next(rows, None))

    @unittest.skipUnless(os.getenv("XSHARP_TEST_SEA_TIMING"), "Set XSHARP_TEST_SEA_TIMING")
    def test_archive_retains_both_fractions_until_the_first_move(self):
        from linux_x2_sea_timing import block, receipt
        low, events, _ = receipt(Path(os.environ["XSHARP_TEST_SEA_TIMING"]))
        def body(n):
            w = block(low, n)
            word = lambda i, k: int.from_bytes(w[BODY+i:BODY+i+k], "little")
            return word(0, 2), word(4, 3), word(7, 3), word(26, 2), word(53, 2), word(55, 2)
        self.assertEqual({body(n)[:4] for n in range(202)}, {(0, 143335, 178989, 128)})
        self.assertEqual(body(202)[:4], (1, 384*256+231, 1216*256+45, 128))
        self.assertEqual(body(203), (1, INITIAL+231, 307245, 128, 0, 772))
        self.assertEqual(body(204), (513, INITIAL+231, 307245, 128, 0, 512))
        for n in range(205, 238):
            self.assertEqual(body(n), (513, INITIAL+231+511+(n-205)*383, 307245, 511 if n == 205 else 383, 5, 384))
        self.assertEqual(body(238), (513, 45766, 307245, 0, 8, 384))
        self.assertEqual([n for n, pc, *_ in events if pc == 0x08DCDD], [238])


if __name__ == "__main__":
    unittest.main()
