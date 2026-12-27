"""X3 USA bank 04. A held Tornado Fang consumes stock before the charge pass."""

import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
from test_x3_player_actions import D, player, visit


def equipped(image, selector=12, *, amount=0x1C00, full=False, gate=0):
    p = player(image)
    p.put(0x1FD1, 2)
    p.put(0x1FC9, 0x4000 | amount, 2)
    for off, value in ((0x33, 16), (0x37, 64), (0x39, 64), (0x57, 140), (0x58, 8),
                       (0x5A, 1), (0x5B, 1), (0x67, 3), (0x82, selector),
                       (0x8E, 1), (0x8F, 1), (0x7D, gate)):
        p.put(D+off, value)
    if full:
        for i in range(9):
            p.put(0x10D8+64*i, 1)
    return p


def charge(p):
    return tuple(p.byte(D+off) for off in (0x57, 0x58, 0x5B, 0x5A, 0x82, 0x8E, 0x8F))


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Set XSHARP_TEST_ROM_X3 to the X3 USA image")
class X3FangCharge(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X3")

    def test_allocation_and_full_pool_rearm_on_the_same_visit(self):
        path = (0x04B7C5, 0x04B80C, 0x04B821, 0x04AB61, 0x04ABC3)
        for full in (False, True):
            for selector in (12, 14):
                with self.subTest(full=full, selector=selector):
                    p = equipped(self.image, selector, full=full)
                    visit(p, 4)
                    self.assertEqual(list(path), [pc for pc in p.trace if pc in path])
                    self.assertEqual(0 if full else 0x17, p.byte(0x10E2))
                    self.assertEqual((0, 2, 0, 0, selector, 0, 0), charge(p))

    def test_release_on_the_deployment_visit_does_not_cancel_the_attempt(self):
        for full in (False, True):
            for previous in (0, 64):
                with self.subTest(full=full, previous=previous):
                    p = equipped(self.image, full=full)
                    p.put(D+0x37, 0)
                    p.put(D+0x39, previous)
                    visit(p, 4)
                    self.assertLess(p.trace.index(0x04B821), p.trace.index(0x04AB61))
                    self.assertEqual(0 if full else 0x17, p.byte(0x10E2))
                    self.assertEqual((0, 0, 0, 0, 12, 0, 0), charge(p))

    def test_sustained_and_cleanup_visits_are_gated_by_the_previous_projectile_pass(self):
        for held in (False, True):
            with self.subTest(held=held):
                p = equipped(self.image)
                visit(p, 4)
                p.put(D+0x35, 1)
                p.put(D+0x7D, 1)
                p.put(D+0x37, 64 if held else 0)
                for _ in range(2):
                    visit(p, 4)
                    self.assertEqual((0, 2, 0, 0, 12, 0, 0), charge(p))
                p.put(D+0x35, 0)
                p.put(D+0x7D, 0)
                visit(p, 4)
                self.assertEqual((int(held), 2 if held else 0, 0, 0, 12, 0, 0), charge(p))

    def test_energy_veto_keeps_the_stock_and_a_preexisting_gate_blocks_only_the_charge_tick(self):
        p = equipped(self.image, amount=255)
        visit(p, 4)
        self.assertNotIn(0x04B821, p.trace)
        self.assertEqual((141, 8, 1, 2, 14, 1, 1), charge(p))
        p = equipped(self.image, gate=1)
        visit(p, 4)
        self.assertIn(0x04B821, p.trace)
        self.assertEqual((140, 0, 0, 0, 12, 0, 0), charge(p))


if __name__ == "__main__":
    unittest.main()
