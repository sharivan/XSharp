"""The all-clear event is independent of the ordinary return pads."""

import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
from native_probe import Probe

EVENT, SMALL = 0x1518, 0x1818


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Select a local X2 USA image")
class X2RematchClear(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")

    def attempt(self, mask, grounded, occupied=0):
        p = Probe(self.image, db=6, d=EVENT)
        for a, v in ((EVENT, 1), (EVENT+10, 14), (0x1FAD, 12), (0x1FAE, 3), (0x1FB4, 1),
                     (0x1FD9, mask), (0x09D8, 1), (0x09D9, 2), (0x09FF, 16), (0x0A03, grounded)):
            p.put(a, v)
        for n in range(occupied):
            p.put(SMALL + 32*n, 1)
        p.run(0x2AEFC1)
        return p

    def test_no_subset_or_airborne_visit_can_start_the_exit(self):
        for floor in (0, 1, 2, 4, 8, 0xFF):
            for mask in (0, 0xFF, *(0xFF ^ (1 << n) for n in range(8))):
                with self.subTest(mask=mask, floor=floor):
                    p = self.attempt(mask, floor)
                    ready = bool(floor & 4 and mask == 0xFF)
                    self.assertEqual(ready, 0x08DCDD in p.trace)
                    self.assertEqual(ready, 0x02E7B4 in p.trace)
                    if ready:
                        self.assertLess(p.trace.index(0x08DCDD), p.trace.index(0x02E7B4))
                    self.assertEqual((2 if ready else 0, 0, 3, 1),
                                     tuple(p.byte(a) for a in (EVENT+1, 0x1F36, 0x1FAE, 0x1FB4)))

    def test_message_delays_positive_completion_but_never_changes_checkpoint(self):
        for count in (0, 39, 40):
            with self.subTest(occupied=count):
                p = self.attempt(0xFF, 4, count)
                self.assertEqual(0x80 if count < 40 else 0, p.byte(0x1F3F))
                if count < 40:
                    slot = SMALL + 32*count
                    self.assertEqual((1, 0x2A, 0x30), tuple(p.byte(slot+a) for a in (0, 10, 6)))
                    p.run(0x2AEFC1)
                    self.assertEqual((2, 0, 3), tuple(p.byte(a) for a in (EVENT+1, 0x1F36, 0x1FAE)))
                p.put(0x1F3F, 0x7F)
                for _ in range(3):
                    p.run(0x2AEFC1)
                    self.assertEqual((4, 1, 4, 1), tuple(p.byte(a) for a in (EVENT+1, 0x1F36, 0x1FAE, 0x1FB4)))


if __name__ == "__main__":
    unittest.main()
