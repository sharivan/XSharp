"""X1 actor $69 action six, the two range checks and the same-tick $31 sweep."""
from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
from test_x1_bank82_successors import select
from test_x1_boss_victory import B, _scan
from test_x1_fortress_victory import SMALL, _launch
from test_x1_fortress_69 import CONTACT_LIMIT, _entry


def _check(condition, reason):
    if not condition:
        raise ValueError(reason)


def _decision(image, distance, seed=2, *, free=31, override=0):
    p = deepcopy(_entry(image))
    # Start the existing phase-four selector on its decision visit. Vertical
    # separation prevents an unrelated body collision in the movement cases.
    p.put(B + 2, 4)
    p.put(B + 52, 6)
    p.put(0xBAD, 2864 + distance, 2)
    p.put(0xBB0, 1280, 2)
    p.put(0xC16, override)
    p.put(0xBA6, seed, 2)
    for slot in SMALL[:free]:
        p.put(slot, 0, 2)
    _scan(p, 131, stop=(CONTACT_LIMIT,))
    _check(p.pc == 0x80D50F, "Unexpected action-selection boundary")
    return p


def _step(p, age):
    _scan(p, 131 + age, stop=(CONTACT_LIMIT,))
    _check(p.pc == 0x80D50F and p.s == 0x1FF, "Unexpected dash exit")


def _run(image, distance, *, second=None, free=31):
    p = _decision(image, distance, free=free)
    _check(p.byte(B + 2) == 6, "Dash was not selected")
    rows = []
    for age in range(128):
        if age == 1 and second is not None:
            p.put(0xBAD, 2864 + second, 2)
        if age:
            _step(p, age)
        emit = 0x88E337 in p.trace
        created = []
        if emit:
            for slot in SMALL:
                if p.word(slot) == 1 and p.word(slot + 10) == 0x31:
                    created.append((slot, p.word(slot + 5), p.word(slot + 8), p.byte(slot + 17)))
        _check(len(created) == int(0x88E33F in p.trace), "Inconsistent dust allocation")
        row = dict(age=age, action=p.byte(B + 2), sub=p.byte(B + 3), timer=p.byte(B + 12),
                   marker=p.byte(B + 15), shape=p.word(B + 32), target=p.word(B + 60),
                   x=p.word(B + 5), dx=(p.word(B + 26) ^ 0x8000) - 0x8000,
                   request=emit, dust=created[0] if created else None)
        # Same order as $80:D267..D29D without unrelated camera and player work.
        select(p, 0)
        p.run(0x80D35B, limit=12000)
        _check(p.trace.count(0x82F8FE) == p.trace.count(0x80F540), "Unexpected dust dispatch")
        slot = SMALL[0]
        row.update(first=(p.byte(slot), p.byte(slot + 14), p.byte(slot + 15),
                          p.byte(slot + 17), p.word(slot + 8), p.byte(slot + 7)))
        rows.append(row)
        if row["action"] == 4:
            return rows, p
    raise ValueError("No return to the decision state")


def fortress_dash(image, distance, *, second=None, free=31):
    """Signed player X offsets on decision and target visits, positive to the right."""
    return _run(image, distance, second=second, free=free)[0]


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "Set XSHARP_TEST_ROM_X1 for X1 USA")
class Dash(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X1")

    def test_three_low_bits_choose_the_dash_on_both_sides(self):
        for distance in (-128, -1, 0, 80, 128, 160):
            actual = []
            for seed in range(8):
                p = _decision(self.image, distance, seed=seed)
                self.assertIn(0x88E08B, p.trace)
                self.assertEqual(p.trace.count(0x849086), 1)
                actual.append((p.byte(B + 2), p.byte(B + 56)))
            self.assertEqual(actual, [(0, 1), (0, 0)] + [(6, 0)] * 3 + [(2, 0)] * 3)
        p = _decision(self.image, 80, override=30)
        self.assertEqual((p.byte(B + 2), p.byte(B + 56)), (0, 1))
        self.assertNotIn(0x849086, p.trace)

    def test_four_pixel_motion_and_dust_precede_the_return_to_selection(self):
        for sign in (1, -1):
            rows, p = _run(self.image, 128 * sign)
            self.assertEqual(len(rows), 45)
            self.assertEqual([r["sub"] for r in rows], [0] + [2] * 9 + [4] * 34 + [0])
            self.assertEqual([r["x"] for r in rows], [2864] + [2864 + 4 * sign * k for k in range(44)])
            self.assertTrue(all((r["target"], r["shape"], r["dx"]) ==
                                (2864 + sign * 180, 0xD82A, sign * 1024) for r in rows[1:]))
            self.assertEqual([r["age"] for r in rows if r["request"]], list(range(5, 45, 3)))
            for row in rows:
                if row["request"]:
                    _, x, y, flags = row["dust"]
                    self.assertEqual((x, y, flags), (row["x"] - 4 * sign, 1455, 70 if sign == 1 else 6))
            self.assertEqual((rows[-1]["action"], rows[-1]["timer"]), (4, 40))
            _step(p, 45)
            self.assertEqual((p.word(B + 32), p.byte(B + 12)), (0xD820, 39))

    def test_facing_and_target_are_sampled_on_different_visits(self):
        steady = fortress_dash(self.image, 0)
        crossed, p = _run(self.image, 0, second=-1)
        self.assertEqual((steady[9]["marker"], crossed[9]["marker"]), (128, 128))
        self.assertEqual((steady[10]["x"], steady[10]["target"], steady[10]["sub"]), (2900, 2916, 4))
        self.assertEqual((crossed[-1]["age"], crossed[-1]["x"], crossed[-1]["target"]), (10, 2900, 2915))
        self.assertEqual((crossed[-1]["action"], crossed[-1]["timer"]), (4, 0))
        _step(p, 11)
        self.assertIn(0x88E08B, p.trace)
        self.assertEqual((steady[-1]["age"], steady[-1]["timer"]), (12, 40))
        # Second threshold accepts nine but not ten. Sign tests here concern local coordinates only.
        for distance, gap, age in ((1, 9, 12), (2, 10, 13), (-1, -9, 12), (-2, -10, 13)):
            rows = fortress_dash(self.image, distance)
            self.assertEqual(rows[12]["target"] - rows[12]["x"], gap)
            self.assertEqual((rows[-1]["age"], rows[-1]["timer"]), (age, 40))

    def test_one_slot_reuses_the_old_fraction_without_stalling_movement(self):
        rows = fortress_dash(self.image, 100, free=1)
        full = fortress_dash(self.image, 100, free=0)
        keys = ("x", "action", "sub", "target", "request", "timer")
        self.assertEqual([tuple(r[k] for k in keys) for r in rows], [tuple(r[k] for k in keys) for r in full])
        self.assertFalse(any(r["dust"] for r in full))
        self.assertEqual([r["age"] for r in rows if r["dust"]], [5, 32])
        self.assertEqual(rows[5]["dust"], (0x1928, 2876, 1455, 70))
        self.assertEqual(rows[5]["first"], (1, 0, 0, 68, 1455, 0))
        self.assertEqual(rows[6]["first"], (1, 129, 0, 68, 1454, 240))
        self.assertEqual(rows[29]["first"], (1, 129, 128, 68, 1436, 64))
        self.assertEqual(rows[30]["first"], (0, 0, 0, 68, 1436, 64))
        self.assertEqual(rows[32]["first"], (1, 0, 0, 68, 1455, 64))

    def test_forward_rectangle_includes_the_last_pixel_on_each_axis(self):
        self.assertEqual(tuple(asm.read(self.image, 0x86D82A, 4)), (240, 4, 12, 12))
        self.assertEqual(tuple(asm.read(self.image, 0x86BE1D, 4)), (0, 0, 4, 4))
        for sign in (-1, 1):
            base = _decision(self.image, 64 * sign)
            _step(base, 1)
            for dx, dy in ((-1, 0), (0, 0), (32, 0), (33, 0), (16, -17), (16, -16), (16, 16), (16, 17)):
                p = deepcopy(base)
                x = 2864 + sign * (4 + dx)
                _launch(p, B, x, 1439 + dy, 0xD82A, hp=1)
                _scan(p, 133, stop=(CONTACT_LIMIT,))
                self.assertEqual((p.word(B + 5), p.word(B + 8)), (2864 + 4 * sign, 1435))
                self.assertIn(0x88DCA7, p.trace)
                accepted = 0 <= dx <= 32 and abs(dy) <= 16
                self.assertEqual((p.byte(B + 1), p.byte(B + 39)), (6, 128) if accepted else (4, 1))
                if accepted:
                    self.assertEqual(p.pc, 0x80D50F)
                else:
                    self.assertIn(p.pc, (0x80D50F, CONTACT_LIMIT))


if __name__ == "__main__":
    unittest.main()
