"""X2 USA $08:9602 charge dispatch without the arm upgrade."""

import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
from test_x2_bank08_charge_switch import PLAYER, arm, empty_queues


def base_player(image):
    p = arm(image, 0)
    p.put(0x1FD0, 0x40)  # No arm upgrade.
    p.put(PLAYER+0x57, 103)
    p.put(PLAYER+0x82, 2)
    return p


def charge_bytes(p):
    return tuple(p.byte(PLAYER+off) for off in (0x57, 0x58, 0x5B, 0x5A, 0x82, 0x8E, 0x8F))


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class X2Bank08BaseCharge(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")

    def test_airborne_dash_shot_arms_before_admission(self):
        # Gap Jumps 549 to 550. Seed a synthetic airborne player with the
        # same dash speed and idle counter, then apply a fresh Shot edge.
        p = base_player(self.image)
        p.put(PLAYER+2, 6)
        p.put(PLAYER+3, 2)
        p.put(PLAYER+0x1A, 0x375, 2)
        p.put(PLAYER+0x1C, 0x353, 2)
        p.put(PLAYER+0x37, 0xC1)  # Continue right and jump while firing.
        p.put(PLAYER+0x3B, 64)
        p.put(PLAYER+0x55, 16)  # $08:B86F selects the dash lemon.
        p.put(PLAYER+0x5C, 0x375, 2)
        p.run(0x089428, limit=25000)
        self.assertEqual((0, 2, 0, 0, 2, 0, 0), charge_bytes(p))
        path = (0x089602, 0x08BBD1, 0x08BC19, 0x08BC1F, 0x08B6E7, 0x08B78D)
        self.assertEqual(list(path), [pc for pc in p.trace if pc in path])
        self.assertEqual((1, 6), (p.byte(0x10D8), p.byte(0x10E2)))

    def test_unarmored_thresholds_release_and_counter_wrap(self):
        for ticks, phase, request in ((20, 2, 0), (21, 4, 2), (80, 4, 2),
                                      (81, 6, 8), (257, 6, 8), (326, 6, 8)):
            with self.subTest(held=ticks):
                p = base_player(self.image)
                for i in range(ticks):
                    empty_queues(p)
                    p.put(0x09CC, i)
                    p.run(0x08BBD1, limit=4500)
                    if i == 20:
                        self.assertEqual((20, 4, 4, 4, 0, 0, 0), charge_bytes(p))
                    if i == 80:
                        self.assertEqual((80, 6, 2, 2, 2, 0, 0), charge_bytes(p))
                counter = (ticks-1) & 255
                self.assertEqual((counter, phase), charge_bytes(p)[:2])
                empty_queues(p)
                p.put(PLAYER+0x37, 0)
                p.run(0x08BBD1, limit=4500)
                self.assertEqual((counter, 0, 0, 0), charge_bytes(p)[:4])
                self.assertEqual((0, 0), charge_bytes(p)[5:])
                self.assertEqual(request, p.byte(PLAYER+0x59))

    def test_projectile_gate_is_independent_of_lemon_admission(self):
        p = base_player(self.image)
        p.put(PLAYER+0x7D, 1)
        p.put(PLAYER+0x3B, 64)
        p.run(0x089428, limit=25000)
        self.assertEqual((103, 0, 0, 0, 2, 0, 0), charge_bytes(p))
        self.assertIn(0x08BBD7, p.trace)
        self.assertNotIn(0x08BC19, p.trace)
        self.assertEqual((1, 0), (p.byte(0x10D8), p.byte(0x10E2)))
        p.put(PLAYER+0x3B, 0)
        p.put(PLAYER+0x7D, 0)
        p.run(0x08BBD1, limit=4500)
        self.assertEqual((0, 2, 0, 0, 2, 0, 0), charge_bytes(p))
