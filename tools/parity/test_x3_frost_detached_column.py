"""P04. Dry Frost Shield expiry, launch anchor and damage column of the detached child."""
from copy import deepcopy
from functools import cache
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
from native_probe import C, M, N, V, X, Z
from test_x3_frost_receiver_order import receiver, visit
from test_x3_frost_scan import ARM, arm_ready, tick


BODY = 0x0D58
ICE = ARM + 64
ROW = 0x06E55D


def point(p, m):
    return p.word(m + 5), p.word(m + 8)


def release(base, *, shift=(0, 0), invalid=False):
    p = deepcopy(base)
    p.put(ARM + 58, 1, 2)
    p.put(ICE + 4, 164)
    p.put(ICE + 7, 64)
    p.put(ICE + 59, 0x6E)
    for a, delta in zip((0x09DD, 0x09E0), shift):
        p.put(a, p.word(a) + delta, 2)
    if invalid:
        p.put(0x09EF, 23)
    tick(p, 45, walker_only=True)
    return p


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires X3 USA")
class DetachedColumn(unittest.TestCase):
    @staticmethod
    @cache
    def ready():
        return arm_ready(asm.load_game("X3"))

    def test_expiry_copies_parent_words_then_samples_the_current_player(self):
        base = self.ready()
        origin = point(base, ARM)
        for invalid in (False, True):
            for delta in ((0, 0), (-4, 0), (7, -3)):
                with self.subTest(invalid=invalid, delta=delta):
                    p = release(base, shift=delta, invalid=invalid)
                    self.assertEqual((p.word(ARM + 1), point(p, ARM), p.byte(ARM + 48)), (10, origin, 180))
                    self.assertEqual((p.word(ICE + 10), p.word(ICE + 1), p.byte(ICE + 48)), (0x8021, 0x0C02, 0))
                    self.assertEqual((p.byte(ICE + 4), p.byte(ICE + 7), p.word(ICE + 58)), (164, 64, 0x6EB4))
                    final = origin if invalid else (origin[0] + delta[0], origin[1] + delta[1])
                    self.assertEqual(point(p, ICE), final)
                    self.assertLess(p.trace.index(0x01BD5F), p.trace.index(0x018B99))
                    self.assertEqual(0x018BE4 in p.trace, invalid)
                    self.assertEqual(0x018C1F in p.trace, not invalid)
                    for offset, old, new in zip((5, 8), origin, final):
                        writes = [v for a, v in p.writes if offset <= (a & 65535) - ICE <= offset + 1]
                        expected = [old] if invalid else [old, new]
                        self.assertEqual(writes, [v for n in expected for v in (n & 255, n >> 8)])
                    for at, width in ((0x01BC09, X), (0x01BC11, M | X), (0x01BD4E, M),
                                      (0x01BD53, M), (0x01BD5A, 0), (0x01BD5F, 0),
                                      (0x01BB0A, M | X), (0x01BB2E, X), (0x01BB3E, M | X)):
                        self.assertIn((at, width), p.executed)

    def test_the_two_columns_straddle_twelve_hp_and_test_equality_separately(self):
        for parent, slot, column, damage in ((True, ARM, 22, 15), (False, ICE, 33, 9)):
            base = deepcopy(self.ready()) if parent else release(self.ready())
            self.assertEqual(base.byte(slot + 10), column)
            self.assertEqual(base.byte(ROW + column), damage)
            for hp in (8, 9, 10, 12, 14, 15, 16):
                with self.subTest(weapon=column, hp=hp):
                    p = deepcopy(base)
                    receiver(p, BODY, hp)
                    p.d, p.x = BODY, slot
                    p._status(M)
                    p.run(0x04CEDC, stop=(0x04CEFB,))
                    offset = ROW + column - 0x06E4A5
                    self.assertEqual((p.m, p.ix, p.db, p.a, p.y, p.x), (16, 16, 6, offset, offset, slot))
                    self.assertEqual(p.word(0x1F30), slot)
                    p.run(0x04CEFB, stop=(0x04CF11,))
                    self.assertEqual((p.m, p.ix, p.a, p.byte(0x1F2F)), (8, 16, damage, column))
                    self.assertFalse(p.p & (N | Z))
                    p.run(0x04CF11, stop=(0x04CF40,))
                    expected = N if hp < damage else C | Z if hp == damage else C
                    self.assertEqual((p.a, p.p & (C | Z | N | V)), ((hp - damage) & 255, expected))
                    p.run(0x04CF40, stop=(0x04CFA3,), hooks={0x018000: lambda _: None})
                    lethal = hp <= damage
                    self.assertEqual(0x04CF42 in p.trace, hp >= damage)
                    self.assertIn(0x04CF60 if lethal else 0x04CF4E, p.trace)
                    self.assertEqual(p.byte(BODY + 39), 128 + max(0, hp - damage))
                    self.assertEqual((p.byte(slot + 1), p.byte(slot + 48)), (6, 0) if lethal else (8, 1))

    def test_the_actual_scan_skips_the_locked_parent(self):
        for hp in (9, 12):
            p = release(self.ready())
            receiver(p, BODY, hp)
            visit(p, BODY, 0x04CB74)
            self.assertEqual((p.word(0x1F30), p.byte(0x1F2F)), (ICE, 33))
            self.assertEqual(p.byte(BODY + 39), 128 + hp - 9)
            self.assertEqual((p.byte(ARM + 1), p.byte(ICE + 1)), (10, 6 if hp == 9 else 8))
            self.assertEqual(p.a & 255, 255 if hp == 9 else 1)
