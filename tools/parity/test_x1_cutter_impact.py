"""Resolve an actual blade against one actor, then run the following weapon pass."""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
from test_x1_bank83_weapons import M, X, PLAYER, WEAPON, snapshot, weapon, visit


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "Requires the approved X1 USA image")
class CutterImpact(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X1")

    def strike(self, selector, hp, row, right=True):
        p = weapon(self.image, selector, right)
        for _ in range(9):
            visit(p)
        actor = 0x0E68
        for offset, value in ((0, 1), (14, 1), (39, hp), (40, row)):
            p.put(actor + offset, value)
        p.put(actor + 5, p.word(WEAPON + 5), 2)
        p.put(actor + 8, p.word(WEAPON + 8), 2)
        p.put(actor + 32, 0xCA9C, 2)
        p.d = actor
        p.p |= M | X
        p.x &= 255
        p.y &= 255
        p.run(0x849B43, limit=6000)
        self.assertIn(0x849E10, p.trace)
        self.assertEqual((p.byte(0x1F1D), p.word(0x1F1E)), (selector, WEAPON))
        return p, p.byte(actor + 39), p.byte(WEAPON + 1), p.byte(WEAPON + 48)

    def test_damage_boundary_does_not_turn_a_surviving_blade_early(self):
        for selector, damage in ((13, 6), (22, 10)):
            for right in (False, True):
                for hp in (damage - 1, damage, damage + 1):
                    with self.subTest(selector=selector, right=right, hp=hp):
                        p, health, action, blocked = self.strike(selector, hp, 1, right)
                        lethal = hp <= damage
                        self.assertEqual((health, action, blocked),
                                         (128, 6, 0) if lethal else (129, 8, 1))
                        before = snapshot(p, 8)
                        visit(p)
                        after = snapshot(p, 9)
                        self.assertEqual(after["alive"], int(lethal))
                        self.assertEqual(after["x"], before["x"] + (before["vx"] if lethal else 0))
                        self.assertEqual(after["timer"], before["timer"] - int(lethal))
                        self.assertEqual(p.byte(WEAPON + 57), int(lethal and selector == 13))

    def test_reflection_and_zero_damage_retire_before_the_next_motion(self):
        for selector in (13, 22):
            for row, action in ((0, 4), (5, 8)):
                with self.subTest(selector=selector, row=row):
                    p, health, state, blocked = self.strike(selector, 16, row)
                    self.assertEqual((health & 127, state, blocked), (16, action, 1))
                    start = p.word(WEAPON + 5)
                    visit(p)
                    self.assertEqual((p.byte(WEAPON), p.word(WEAPON + 5)), (0, start))

    def test_lethal_hit_suppresses_the_catch_refund(self):
        p, _, _, _ = self.strike(13, 6, 1)
        for _ in range(9):
            visit(p)
        self.assertEqual((p.byte(WEAPON + 2), p.byte(WEAPON + 57)), (2, 1))
        p.put(PLAYER + 5, p.word(WEAPON + 5) + 4, 2)
        visit(p)
        self.assertIn(0x8284C0, p.trace)
        self.assertEqual((p.byte(WEAPON), p.byte(0x1F94)), (0, 0))
