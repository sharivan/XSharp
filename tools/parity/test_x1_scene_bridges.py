"""X1 USA v1.0. Stage-card effects and the ordinary Cutter dispatch.

Isolate the scene slots and the weapon, item and HUD passes. The timed refill
stops before the release helper. The catch is a separate test with a full
energy byte, never a continuation through the cartridge device boundary.
"""
from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
from native_probe import M, X, Probe
from test_x1_bank81_effects import ITEM, settled, state
from test_x1_bank83_riders import SMALL, visit as actor_visit
from test_x1_bank83_weapons import PLAYER, WEAPON, weapon, visit as weapon_visit


def portrait(image, stage, later):
    p = Probe(image, db=0x86)
    p.put(0x1F7A, stage)
    if later:
        p.run(0x80984F, stop=(0x809894,))
        p.put(0x1E50, 256, 2)
    else:
        p.run(0x8096A3, stop=(0x809707,))
    return p, SMALL if later else SMALL + 96


def equipment(image):
    p = Probe(image, db=0x86)
    p.put(0x1F99, 15)
    p.run(0x80AF80)
    p.put(0x1E4D, 128, 2)
    p.put(0x1E50, 256, 2)
    return p


def slot_visit(p, slot, tick=0):
    p.put(0xA3, 0)
    p.put(0x1F25, 0)
    # Mirror the submission bit clear at $80:D369. No other slot advances.
    p.put(slot + 14, p.byte(slot + 14) & 127)
    actor_visit(p, tick, slot, 0x80F4A7)
    return p.byte(slot + 15), p.byte(slot + 19), p.byte(slot + 23)


def weapon_and_item(p):
    p.put(0xA3, 0)
    p.put(0x1F25, 0)
    p.d = 0
    p.p |= M | X
    p.x &= 255
    p.y &= 255
    p.run(0x80D233, stop=(0x80D267, 0x81E0EF), limit=8000)


def refresh(p):
    p.d = 0
    p.p |= M
    p.p &= ~X
    p.run(0x80D90B)


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "Set XSHARP_TEST_ROM_X1 for X1 USA")
class SceneBridges(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X1")

    def test_stage_card_first_negative_marker_and_held_duration(self):
        # Visit zero is initialization. Isolate extensions beyond a phase
        # boundary so the original slot cannot be replaced mid-measurement.
        for stage, (variant, first, second, hold) in enumerate((
                (6, 40, 54, 102), (41, 30, 188, 204), (22, 0, 60, 114), (30, 0, 37, 70),
                (37, 0, 47, 96), (43, 16, 38, 70), (20, 121, 48, 96), (24, 109, 27, 91)), 1):
            for later, mark in ((False, first), (True, second)):
                p, s = portrait(self.image, stage, later)
                self.assertEqual((p.byte(s + 2), p.word(s + 10)), (2, 16 + ((variant + later) << 8)))
                if later:
                    self.assertEqual(p.byte(0xD7), hold)
                    self.assertLess(mark, hold)
                for t in range(mark + 1):
                    status = slot_visit(p, s, t)
                    self.assertEqual(bool(status[0] & 128), t == mark, (stage, later, t))
                    if t:
                        self.assertIn(0x82EDFD, p.trace)
                        self.assertEqual(p.byte(s + 14), 129)
                for _ in range(3):
                    self.assertEqual(slot_visit(p, s), status)
                    self.assertNotIn(0x82EDFD, p.trace)
                    self.assertIn(0x82EE01, p.trace)
                    self.assertEqual(p.byte(s), 1)

    def test_initial_small_scan_releases_only_mode_zero_on_the_sign(self):
        p, _ = portrait(self.image, 1, False)
        slots = [SMALL + i * 32 for i in range(4)]
        p.run(0x80D35B, limit=6000)
        self.assertEqual(p.trace.count(0x80F4A7), 4)
        self.assertEqual([p.byte(s + 11) for s in slots], [4, 5, 4, 6])
        self.assertEqual([p.byte(s + 22) for s in slots], [52, 52, 52, 118])
        for s in slots:
            p.put(s + 15, 0x80)
        p.run(0x80D35B, limit=6000)
        self.assertEqual([p.byte(s) for s in slots], [0, 0, 0, 1])
        self.assertEqual([p.trace.count(addr) for addr in (0x82EDE3, 0x82EE01)], [3, 1])

    def test_stage_seven_replacement_precedes_the_isolated_marker(self):
        p, s = portrait(self.image, 7, False)
        # One initialization, 88 phase-two and 31 phase-four updates.
        for tick in range(120):
            slot_visit(p, s, tick)
        self.assertEqual(p.byte(s + 15) & 128, 0)
        # Phase six omits the update until changing mode on its last visit.
        p.d = 0
        p.run(0x80977C, stop=(0x809790,))
        self.assertEqual((p.byte(s), p.byte(s + 1), p.byte(s + 2)), (2, 0, 4))
        slot_visit(p, s)
        self.assertIn(0x82EDCE, p.trace)
        slot_visit(p, s)
        self.assertIn(0x82EE05, p.trace)
        self.assertNotIn(0x82EDF9, p.trace)
        p.put(s + 15, 0x80)
        slot_visit(p, s)
        self.assertIn(0x848EEA, p.trace)

    def test_demo_equipment_holds_the_same_marker_with_wider_bounds(self):
        p = equipment(self.image)
        for i in range(4):
            s = SMALL + 32 * i
            self.assertEqual((p.byte(s + 2), p.byte(s + 11)), (6, 36 - i))
            init = slot_visit(p, s)
            self.assertEqual(init[:2], (128, 8))
            self.assertEqual(slot_visit(p, s), init)
            self.assertIn(0x82EE0D, p.trace)
            self.assertNotIn(0x82EE11, p.trace)
            p.put(s + 15, 0x7F)
            self.assertEqual(slot_visit(p, s)[1], 7)
            self.assertIn(0x82EE11, p.trace)
        for mode, low_x, low_y, high_x, high_y in ((2, -32, -16, 288, 240), (6, -96, -80, 352, 304)):
            p.put(SMALL + 2, mode)
            p.put(SMALL + 15, 0x81)
            for axis, lo, hi in ((5, low_x, high_x), (8, low_y, high_y)):
                for value in (lo - 1, lo, hi - 1, hi):
                    p.put(SMALL + 5, 128, 2)
                    p.put(SMALL + 8, 256, 2)
                    p.put(SMALL + axis, value + (128 if axis == 5 else 256), 2)
                    slot_visit(p, SMALL)
                    self.assertEqual(p.byte(SMALL + 14), 129 if lo <= value < hi else 0)
                    self.assertEqual(p.byte(SMALL), 1)

    def test_refill_freezes_the_weapon_after_movement_seventeen(self):
        p = settled(self.image, 1, 0x81)
        # A prepared small energy pick-up on the flat support. Start X at
        # the item's position just before movement 17 to isolate ordering.
        p.put(ITEM + 5, 222, 2)
        p.put(WEAPON, 1)
        p.put(WEAPON + 10, 13)
        p.put(PLAYER + 5, 128, 2)
        p.put(PLAYER + 8, p.word(ITEM + 8), 2)
        p.put(PLAYER + 17, 64)
        p.put(PLAYER + 39, 16)
        p.put(PLAYER + 32, 0xA552, 2)
        p.put(0x0BDD, 1)
        p.put(0x0BDB, 14)
        p.put(0x1F93, 0x5B00, 2)
        for _ in range(17):  # Initialization plus movements 1..16.
            weapon_visit(p)
        p.put(PLAYER + 5, 222, 2)
        for t in range(6):
            weapon_and_item(p)
            self.assertEqual((p.byte(WEAPON), p.word(WEAPON + 5), p.byte(WEAPON + 58)), (1, 204, 0))
            self.assertEqual(0x80F722 in p.trace, t == 0)
            self.assertEqual(0x80D410 in p.trace, t > 0)
            self.assertEqual([p.byte(k) for k in range(0x1F13, 0x1F1A)], [int(t < 5)] * 7)
            self.assertEqual(p.word(0x1F93), 0x5B00 if t < 4 else 0xDC00 if t == 4 else 0x5C00)
            if not t:
                self.assertLess(p.trace.index(0x80F722), p.trace.index(0x81E027))
                self.assertEqual((state(p), p.byte(ITEM + 38), p.byte(ITEM + 39)), ((2, 6, 2), 4, 2))
            if t == 5:
                self.assertEqual((p.pc, state(p)), (0x81E0EF, (4, 6, 4)))
                break
            refresh(p)
            self.assertEqual(p.word(0x1F93), 0x5B00 if t < 4 else 0x5C00)

    def test_catch_writes_a_pending_29_and_the_equipped_hud_clamps_it(self):
        seed = weapon(self.image, 13, True)
        for _ in range(18):  # Initialization plus 17 displacements.
            weapon_visit(seed)
        for equipped, before, after, hud in ((14, 0x5C00, 0xDD00, 0x5C00),
                                             (14, 0x5B80, 0xDC80, 0x5C80),
                                             (14, 0x5A00, 0xDB00, 0x5B00),
                                             (0, 0x5C00, 0xDD00, 0xDD00)):
            p = deepcopy(seed)
            p.put(PLAYER + 5, 222, 2)
            p.put(0x0BDB, equipped)
            p.put(0x1F93, before, 2)
            weapon_and_item(p)
            self.assertEqual((p.byte(WEAPON), p.word(0x1F93)), (0, after))
            self.assertLess(p.trace.index(0x80F722), p.trace.index(0x8284D7))
            self.assertIn(0x80F726, p.trace)
            self.assertEqual([v for addr, v in p.writes if addr == 0x861F94],
                             [(before >> 8) + 1, after >> 8])
            refresh(p)
            self.assertEqual(p.word(0x1F93), hud)
            self.assertEqual(0x80D974 in p.trace, bool(equipped and after >= 0xDC00))


if __name__ == "__main__":
    unittest.main()
