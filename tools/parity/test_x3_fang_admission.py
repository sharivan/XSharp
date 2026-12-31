"""P04. X3 USA ordinary Tornado Fang split admission at the 60th subsequent update."""
from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
from native_probe import C, M, X
from test_x3_bank01_successors import PLAYER, SECOND, W, _idle, _input


THIRD = SECOND + 64
SLOTS = (W, SECOND, THIRD)
FRACTIONS = ((0x20, 0x10), (0x37, 0x50), (0x81, 0x98))


def launch(p, t, fresh=False):
    # The shared stationary helper enters after the per-pass reset at $00:D973.
    p.put(0x1F1E, 0)
    _input(p, t, 0x40 if fresh else 0, 0x40 if fresh else 0)


def exchange(p, a, b):
    if a != b:
        for k in range(64):
            x, y = p.byte(a + k), p.byte(b + k)
            p.put(a + k, y)
            p.put(b + k, x)


def fraction(p, slot):
    return p.byte(slot + 4), p.byte(slot + 7)


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires X3 USA")
class FangAdmission(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        p = _idle(asm.load_game("X3"), 16)
        for slot, (x, y) in zip(SLOTS, FRACTIONS):
            p.put(slot + 4, x)
            p.put(slot + 7, y)
        launch(p, 1, True)
        cls.start = deepcopy(p)
        for t in range(2, 60):
            launch(p, t)
        cls.before = {}
        for gap in (59, 60, 61):
            cls.before[gap] = deepcopy(p)
            launch(p, gap + 1)

    def test_motion_uses_a_row_number_and_a_temporary_byte_displacement(self):
        # The three real variants use the low bits of +$0B. The full byte
        # sweep also checks wrapping without claiming all rows are reachable.
        p = deepcopy(self.start)
        p.d, p.db = W, 6
        for variant in (0, 1, 0x81):
            p.put(W + 11, variant)
            base = p.byte(0x06BA36 + (variant & 3))
            for row in range(256):
                with self.subTest(variant=variant, row=row):
                    p.put(W + 3, row)
                    p.put(0, 0xFFFF, 2)
                    p.run(0x01AB9B, stop=(0x01ABB9,))
                    self.assertEqual(p.byte(W + 3), row)
                    self.assertEqual(p.word(0), (5 * row) & 255)
                    self.assertEqual(p.x, (base + 5 * row) & 255)

    def test_initial_single_and_split_origins_keep_independent_fractions(self):
        p = deepcopy(self.start)
        self.assertEqual((p.byte(W), p.byte(W + 11), p.byte(W + 58)), (0x41, 0, 60))
        self.assertEqual(p.word(0x1FC9) & 0x3FFF, 27 * 256)
        for t in range(2, 11):
            launch(p, t)
        launch(p, 11, True)
        self.assertEqual(p.byte(PLAYER + 0x35), 3)
        self.assertEqual(p.word(0x1FC9) & 0x3FFF, 26 * 256)
        self.assertEqual([p.byte(slot + 11) for slot in SLOTS], [0, 1, 129])
        self.assertEqual([p.byte(slot + 58) for slot in SLOTS], [50, 60, 60])
        self.assertEqual(p.trace.count(0x018B99), 1)
        self.assertEqual(p.trace.count(0x01AA07), 2)
        self.assertEqual(p.trace.count(0x01AA7F), 1)
        for k in (5, 8):
            self.assertEqual(p.word(SECOND + k), p.word(THIRD + k))
        self.assertEqual(tuple(fraction(p, slot) for slot in SLOTS), FRACTIONS)

    def test_expiration_order_depends_on_relative_slot(self):
        for gap, prior in self.before.items():
            self.assertEqual(prior.byte(W + 58), 61 - gap)
            for old in SLOTS:
                with self.subTest(gap=gap, older=hex(old)):
                    p = deepcopy(prior)
                    exchange(p, W, old)
                    launch(p, gap + 1, True)
                    newer, extra = [slot for slot in SLOTS if slot != old]
                    split = gap < 60 or (gap == 60 and old > newer)
                    self.assertEqual(p.byte(PLAYER + 0x35), 2 + split)
                    self.assertEqual(p.word(0x1FC9) & 0x3FFF, 26 * 256)
                    self.assertEqual(p.byte(old + 58), max(0, 60 - gap))
                    self.assertEqual(p.byte(old), 0x41 if gap == 59 else 1)
                    self.assertEqual((p.byte(newer), p.byte(newer + 11), p.byte(newer + 58)),
                                     (1 if split else 0x41, int(split), 60))
                    self.assertEqual((p.byte(extra), p.byte(extra + 11)), (1, 129) if split else (0, 0))
                    self.assertEqual(0x01AB95 in p.trace, split)
                    self.assertEqual(0x01AA7F in p.trace, split)
                    self.assertEqual(0x01AB41 in p.trace, gap == 60)
                    if gap == 60:
                        self.assertLess(p.trace.index(0x04A450), p.trace.index(0x01AB54))
                        self.assertEqual(p.trace.index(0x01AB41) < p.trace.index(0x01AB54), old < newer)

    def test_no_slot_for_the_extra_drill_keeps_the_first_half(self):
        for full in (False, True):
            with self.subTest(full=full):
                p = deepcopy(self.start)
                p.d = SECOND
                p.put(PLAYER + 0x35, 2)
                p.put(SECOND, 1)
                p.put(SECOND + 10, 14)
                if full:
                    for slot in range(THIRD, W + 9 * 64, 64):
                        p.put(slot, 1)
                p.run(0x01AA07, stop=(0x01AA3E,), limit=4000)
                self.assertEqual((p.byte(SECOND), p.byte(SECOND + 11)), (1, 1))
                self.assertEqual(p.p & (M | X | C), M | X | int(full))
                self.assertEqual(p.byte(PLAYER + 0x35), 2 if full else 3)
                self.assertEqual(0x01AAB3 in p.trace, full)
                self.assertEqual(p.byte(THIRD + 11), 0 if full else 129)
                self.assertEqual(fraction(p, THIRD), FRACTIONS[2])
