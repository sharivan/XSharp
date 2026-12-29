"""B167. Four attacks in the aligned B95 second Pararoid room with live receiver order."""
import os
from pathlib import Path
import sys
import unittest
from unittest.mock import patch

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
from native_x2_spin_contact import APPLY, LOOKUP, RETURN, SCAN, W
from test_x2_pararoid_receivers import (
    BODY, CENTER, FIRE, LOW, PLAYER, SCANS, START, TOP, Watch, begin, fork, point, visit,
)


RIGHT = W+6*64
BRANCHES = {
    # Activation, queued charge. Then end of observation and each lookup with the native result.
    (2421, False): (2524, (
        (2512, CENTER, W, 30, 0x06F4D2, 25, (4010, 1975), (4034, 1969), 133, 8, 0, 1, 1),
        (2523, CENTER, W, 5, 0x06F4D2, 25, (4010, 1975), (4032, 1964), 128, 6, 2, 0, 255),
    )),
    (2461, False): (2556, (
        (2555, LOW, W, 127, 0x06F460, 128, (4021, 1975), (4032, 1948), 127, 4, 0, 1, 0),
    )),
    (2461, True): (2493, (
        (2492, TOP, RIGHT, 127, 0x06F469, 128, (4006, 1964), (4032, 1980), 127, 4, 0, 1, 0),
    )),
    (2487, True): (2521, (
        (2520, CENTER, RIGHT, 30, 0x06F4DB, 50, (4014, 1964), (4034, 1965), 128, 6, 2, 0, 255),
    )),
}


@unittest.skipUnless(os.getenv("XSHARP_TEST_ROM_X2"), "Supply X2 USA")
class SpinAssembly(unittest.TestCase):
    def test_launch_time_selects_center_or_reflection(self):
        p = begin(load_game("X2"), 118)
        for n in range(START, 2488):
            for first, full in BRANCHES:
                if first == n:
                    with self.subTest(launch=n, charged=full):
                        self._attack(fork(p), n, full)
            visit(p, n)

    def _attack(self, p, first, full):
        stop, expected = BRANCHES[first, full]
        self.assertEqual((point(p, PLAYER), p.word(W), p.byte(CENTER+39)), ((3914, 1967), 0, 30))
        p.put(PLAYER+51, 8)
        p.put(PLAYER+103, 2)
        p.put(0x1FC0, 0xDC00, 2)
        if full:
            p.put(PLAYER+89, 4)  # Queued charge is an input. Do not synthesize charge accumulation.
        hits = []
        for n in range(first, stop+1):
            scans = []

            def observe(pc):
                if pc == SCAN:
                    scans.append(p.d)
                if pc == LOOKUP:
                    self.assertEqual((p.m, p.ix, p.db), (8, 16, 6))
                    addr = 0x06F3A4+p.y
                    self.assertEqual(p.byte(p.x+11), 3 if full else 0)
                    hits.append([n, p.d, p.x, p.byte(p.d+39), addr, p.byte(addr), point(p, p.x), point(p, p.d)])
                if pc == APPLY:
                    hits[-1].extend((p.byte(p.d+39), p.byte(p.x+1), p.byte(p.x+2), p.byte(p.x+48)))
                if pc == RETURN:
                    hits[-1].append(p.a & 255)

            with patch.object(p, "trace", Watch(observe)):
                visit(p, n, FIRE if n == first and not full else 0)
                if n == first:
                    self.assertIn(0x08B7EA, p.trace)
                    self.assertEqual((p.byte(W+10), p.byte(W+48), point(p, W), p.word(0x1FC0)),
                                     (19 if full else 10, 1, (3930, 1964), 0xD900 if full else 0xDB00))
                if full and n == first+14:
                    self.assertEqual((p.trace.count(0x078A25), p.byte(RIGHT+11), p.word(RIGHT+59),
                                      p.byte(RIGHT+48)), (8, 3, W, 1))
                if first == 2421 and 2512 <= n <= 2522:
                    self.assertEqual(scans, SCANS)
                    self.assertEqual((point(p, W), p.byte(W+48), p.byte(CENTER+39) & 127),
                                     ((4010, 1975), 1, 5))
                if first == 2421 and n == 2523:
                    self.assertLess(p.trace.index(0x078818), p.trace.index(LOOKUP))
                if n == stop-1:
                    self.assertEqual(scans, SCANS if first == 2461 else SCANS[:3])
                if n == stop:
                    if first != 2461:
                        self.assertEqual(scans, [CENTER])
                    if full:
                        self.assertEqual((p.byte(RIGHT), p.byte(RIGHT+1), p.byte(RIGHT+48)),
                                         (0, 0, 1) if first == 2461 else (1, 6, 0))
                    elif first == 2421:
                        self.assertEqual((p.byte(W+1), p.byte(W+2), p.byte(W+48), p.byte(W+60)),
                                         (6, 2, 1, 9))
        self.assertEqual(tuple(map(tuple, hits)), expected)


if __name__ == "__main__":
    unittest.main()
