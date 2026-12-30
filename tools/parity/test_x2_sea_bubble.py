"""P04. Predict the first Sea bubble, including the writes already visible at H0."""
from collections import Counter
from dataclasses import replace
from pathlib import Path
import os
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
from native_probe import Probe
import native_x2_sea_bubble as model

ROM = os.getenv("XSHARP_TEST_ROM_X2")
PREFIX = os.getenv("XSHARP_TEST_SEA_TIMING")
EXTENSION = os.getenv("XSHARP_TEST_SEA_BUBBLE")


@unittest.skipUnless(ROM, "Set XSHARP_TEST_ROM_X2")
class SeaEdge(unittest.TestCase):
    def test_word_stores_and_stack_push_on_both_sides_of_h0(self):
        image = load_game("X2")
        for pc, stop, a, end, first, final in ((0xD487, 0xD489, 0x18, 32, 0x05, 0x0205),
                                               (0xDCDF, 0xDCE1, 0x00, 32, 0x05, 0x0205),
                                               (0xD45E, 0xD45F, 0x133, 30, 0x1400, 0x1403)):
            for delta in (-2, 0, 2, 4, 6, 8, 10):
                p = Probe(image, db=6, m=16, ix=16, a=0x0205, x=0x1403, s=0x134)
                p._ram.update({0x7E0000+i: 0 for i in range(8192)})
                p.trace = model.Trace(p, None)
                p.trace.edge = end-delta
                p.extra_sites = p.sites = ()
                p.scan = None
                p.splits = []
                p.run(pc, stop=(stop,), limit=1)
                self.assertEqual((p.trace.elapsed, p.word(a)), (end, final))
                self.assertFalse(p.trace.accepted)
                sample = p.trace.sample or model.clk.game.low_wram(p)
                value = int.from_bytes(sample[a:a+2], "little")
                self.assertEqual(value, final if delta < 0 else first if delta < 8 else 0, (pc, delta))
                self.assertEqual(len(p.splits), int(0 <= delta < 8))

    def test_increment_and_load_last_cycles_and_implied_transfer(self):
        sample = model.Trace.final_cycle
        self.assertEqual(sample("INC", "d", 54), (8, False))
        self.assertEqual(sample("LDX", "w", 40), (8, False))
        self.assertEqual(sample("TCD", "i", 14), (6, True))
        with self.assertRaises(ValueError):
            sample("LDX", "w", 42)


def evidence(test, run, low, calls):
    sites, prior = model.check(run, low, calls)
    test.assertEqual((sum(sites.values()), sites[0xCEA4], sites[0x039439], sites[0x039424]), (793, 78, 1, 1))
    test.assertEqual(len(prior), 96)
    test.assertEqual(Counter((r.kind, bool(r.edge), bool(r.command)) for r in run.rows),
                     {("poll", True, False): 60, ("blocked", False, True): 60,
                      ("poll", False, True): 11, ("poll", True, True): 7, ("blocked", False, False): 7})
    test.assertEqual([r.phase.display for r in run.rows if r.edge and r.edge[0] == 0x7E26D4],
                     [737, 743, 785, 788, 790, 798, 800])
    test.assertEqual(run.splits, [[0xD487, 0x18, -2, 6], [0xD45E, 0x134, -4, 4],
                                  [0xDCDF, 0, -4, 4], [0xD45E, 0x134, -4, 4]])
    expected = {
        679: (0xD489, 6, 14, 22), 691: (0xD45F, 4, 34, 42), 703: (0xD6E5, -14, 18, 26),
        753: (0xB62C, -22, 24, 32), 759: (0xDCE1, 4, 50, 58), 761: (0xB634, 4, 50, 58),
        773: (0xB624, -14, 32, 40), 794: (0xD45F, 4, 34, 42),
        798: (0x7E26D4, 8084, 8120, 8128), 800: (0x7E26D4, 1492, 1528, 1536),
    }
    test.assertEqual({r.phase.display: r.edge for r in run.rows if r.phase.display in expected}, expected)
    test.assertEqual([(n, pc, d, *v[2:6]) for n, pc, d, x, *v in run.edges],
                     [(703, 0x03943D, model.CHILD, 4, 2, 1, 1), (703, 0x039468, model.CHILD, 4, 2, 1, 1),
                      (711, 0x03936B, model.LINK, 4, 2, 0, 44), (711, 0x03936E, model.LINK, 0, 2, 0, 44),
                      (800, 0x039424, model.CHILD, 4, 2, 128, 32), (800, 0x039427, model.CHILD, 0, 2, 128, 32),
                      (800, 0x03942F, model.CHILD, 0, 2, 128, 16), (800, 0x039431, model.CHILD, 0, 0, 128, 16)])
    # Changing either a transient byte at the vector boundary or a callback
    # clock must be caught even when all following player positions agree.
    change = bytearray(low)
    change[(679-model.FIRST)*8192+0x18] ^= 1
    with test.assertRaisesRegex(ValueError, "679"):
        model.check(run, change, calls)
    first = list(calls[0])
    first[2] += 2
    with test.assertRaisesRegex(ValueError, "tick"):
        model.check(run, low, [tuple(first), *calls[1:]])
    with test.assertRaisesRegex(ValueError, "Truncated"):
        model.check(replace(run, rows=run.rows[:-1]), low, calls)
    return prior


@unittest.skipUnless(ROM and PREFIX and EXTENSION, "Set XSHARP_TEST_ROM_X2 and both Sea capture folders")
class SeaContinuation(unittest.TestCase):
    def test_bubble_launch_to_next_order(self):
        whole = os.getenv("XSHARP_TEST_SEA_WHOLE") == "1"
        run = model.predict(load_game("X2"), Path(PREFIX), whole=whole)
        low, calls, _ = model.live.receipt(Path(EXTENSION), Path(PREFIX))
        prior = evidence(self, run, low, calls)
        if root := os.getenv("XSHARP_TEST_SCENE_DIR"):
            self.assertEqual(model.compare_field(Path(root), run, prior), (145, 96))


if __name__ == "__main__":
    unittest.main()
