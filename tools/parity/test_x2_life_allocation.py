"""X2 USA camera work through the extra life on the Moth ascent.

Run the column builder and both height loops. No scheduler calls, refresh,
NMI, HDMA or prerecorded timing values enter the measurement.
"""

import os
import unittest

from annotated_routines import load_game
from test_x2_airborne_buster_work import PlayerTrace
from test_x2_solar_descent import stage


FIRST = 0x1518
STRIDE = 0x30
ROW = 0x7EFA34


def scene(image):
    p = stage(image)
    p.put(0x1FAD, 1)
    p.run(0xDB74, limit=4000)
    p.run(0xDB8B, limit=30000)
    for address, value in ((0x1E7A, 576), (0x1E5D, 577), (0x1E7C, 705), (0x1E60, 702)):
        p.put(address, value, 2)
    p.trace = PlayerTrace(p)
    return p


def scan(p):
    p.trace.clear()
    p.run(0xDC50, limit=6000)
    # The trace cost includes the outer JSL of its player harness.
    return p.trace.clocks() - 62


def record(p, slot):
    return bytes(p.byte(FIRST + slot * STRIDE + i) for i in range(STRIDE))


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Requires the X2 USA image")
class LifeAllocation(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")

    def test_word_headers_retained_bytes_and_repeat_scan(self):
        for slot in (0, 1, 6, 15):
            with self.subTest(slot=slot):
                p = scene(self.image)
                self.assertEqual((0, 0xD673), (p.byte(ROW), p.word(ROW + 3)))
                for i in range(slot):
                    # Inactive with a nonzero routine still fails the word test.
                    p.put(FIRST + STRIDE * i + i % 2, 2)
                for i in range(2, STRIDE):
                    p.put(FIRST + STRIDE * slot + i, 0x40 + i)
                old = bytearray(record(p, slot))
                self.assertEqual(16020 + 174 * slot, scan(p))
                self.assertEqual(slot + 1, p.trace.count(0xDA82))
                self.assertLess(p.trace.index(0xDD60), p.trace.index(0xDD92))
                self.assertEqual(1, p.byte(ROW))
                old[0] = 1
                old[5:7] = (848).to_bytes(2, "little")
                old[8:14] = bytes.fromhex("B0 02 04 80 34 FA")
                self.assertEqual(old, record(p, slot))
                self.assertEqual(14344, scan(p))
                self.assertNotIn(0xDA70, p.trace)
                self.assertEqual(old, record(p, slot))

    def test_no_marker_on_exhaustion_and_retry_after_one_retirement(self):
        p = scene(self.image)
        for slot in range(16):
            p.put(FIRST + STRIDE * slot, 1)
        self.assertEqual(17792, scan(p))
        self.assertEqual(16, p.trace.count(0xDA82))
        self.assertIn(0xDA92, p.trace)
        self.assertNotIn(0xDD60, p.trace)
        self.assertEqual(0, p.byte(ROW))
        p.put(FIRST + STRIDE * 4, 0)
        self.assertEqual(16716, scan(p))
        self.assertEqual(1, p.byte(ROW))
        self.assertEqual(0xFA34, p.word(FIRST + STRIDE * 4 + 12))
