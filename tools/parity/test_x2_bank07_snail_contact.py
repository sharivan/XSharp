"""X2 USA Crystal Snail contact and ejection probes."""

from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
from native_probe import M, X, Probe
from test_x2_bank01_buster import SHOT
from test_x2_bank07_snail_entry import BODY, body_turn, drain, room


SHELL = 0x1318


def ready(image):
    """Stage six with the placed boss in its first exposed idle turn.

    Seed the position, velocity, descriptor, resource state and HP observed
    after admission. The real room task and all intro turns have their own tests.
    """
    p = room(image, 6)
    body_turn(p, 0)
    p.put(0x40, 0)
    body_turn(p, 1)
    for off, value in ((1, 2), (2, 0), (3, 0), (7, 76), (14, 1), (15, 128), (17, 0x29),
                       (22, 0x2E), (30, 64), (39, 32), (43, 4), (47, 0), (54, 0), (55, 0x29),
                       (59, 248), (60, 1), (62, 8)):
        p.put(BODY + off, value)
    for off, value in ((8, 681), (28, 0xFE40), (32, 0xC61E), (49, 0xA49C)):
        p.put(BODY + off, value, 2)
    p.put(0x7F832E, 0x29)
    p.put(0x1F55, 0)
    p.put(0x09F8, 0xA153, 2)
    p.put(0x1F24, 0)
    p.put(0x0A7B, 0)
    return p


def arm_mine(p, dx=-12):
    """Seed an admitted pose-two mine. Its own code computes the position and contact pointer."""
    p.put(0x09DD, 5584 + dx - 25, 2)
    p.put(0x09E0, 687, 2)
    p.put(0x09E9, 64)
    p.put(0x0A0D, 1)
    p.put(0x0A0F, 64)
    p.put(SHOT, 1)
    p.put(SHOT + 10, 13)
    p.put(SHOT + 60, 2)


def actor_pass(p, clock):
    """Weapons, enemy projectiles and actors in native order. Exclude player motion."""
    p.d = 0
    p.p |= M | X
    p.put(0x09CC, clock & 255)
    drain(p)
    p.run(0xCEAB, stop={0xCF10}, limit=12000)


def commands(p):
    return [p.byte(0x09A2 + i) for i in range(0, p.byte(0x09D3), 2)]


def _candidate(p, column, descriptor, dx=0, dy=0, slot=SHOT):
    # Use the native pointer but control integer position and admission.
    for off, val in ((0, 1), (1, 2), (2, 0), (10, column), (17, 0), (48, 0)):
        p.put(slot + off, val)
    for off, val in ((5, p.word(BODY + 5) + dx), (8, p.word(BODY + 8) + dy), (32, descriptor)):
        p.put(slot + off, val, 2)


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class X2Bank07SnailContact(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")

    def probe(self, d=0, **registers):
        return Probe(self.image, db=6, d=d, **registers)

    def test_mine_can_bypass_the_attached_shell_only_through_the_exposed_strip(self):
        base = ready(self.image)
        for right in (False, True):
            for delta in (-20, -19, -10, -9, 0, 21, 22):
                with self.subTest(right=right, delta=delta):
                    dx = -delta if right else delta
                    p = deepcopy(base)
                    p.put(BODY + 17, 0x69 if right else 0x29)
                    # The pending facing is opposite to the contact orientation.
                    p.put(BODY + 57, 0 if right else 64)
                    arm_mine(p, dx)
                    actor_pass(p, 1)
                    self.assertEqual((5584 + dx, 681, 0xB7A6),
                                     tuple(p.word(SHOT + off) for off in (5, 8, 32)))
                    self.assertIn(0x02AC4C, p.trace)
                    self.assertEqual([0x07B5FE, 0x07B602, 0x07C007, 0x07B62C, 0x07B630],
                                     [pc for pc in p.trace if pc in (0x07B5FE, 0x07B602, 0x07C007, 0x07B62C, 0x07B630)])
                    armor, body = -9 <= delta <= 21, -19 <= delta <= -10
                    self.assertEqual((armor, body, 4 if armor else 0, 119 if body else 0),
                                     (0x08DB7D in p.trace, 0x07B685 in p.trace,
                                      p.byte(BODY + 44), p.byte(BODY + 56)))
                    self.assertEqual((29 if body else 32, 18 if body else 0, 1 if armor or body else 0),
                                     (p.byte(BODY + 39) & 127, p.byte(BODY + 2), p.byte(SHOT + 48)))
                    self.assertEqual(not right, bool(p.byte(BODY + 17) & 64))

    def test_rescan_after_reflection_can_reuse_a_column_or_take_the_next_slot(self):
        base = ready(self.image)
        for column, descriptor, expected_hp, expected_gate in ((0, 0xB5DA, 32, 1), (4, 0xB690, 16, 1),
                                                               (15, 0xB7CE, 31, 0)):
            p = deepcopy(base)
            _candidate(p, column, descriptor)
            body_turn(p, 1)
            self.assertEqual(1 if column == 0 else 2, p.trace.count(0x08DA9B))
            self.assertEqual((expected_hp, expected_gate, 4, 5585),
                             (p.byte(BODY + 39) & 127, p.byte(SHOT + 48), p.byte(BODY + 44), p.word(BODY + 5)))
            self.assertEqual([42] if column == 0 else [42, 32, 33], commands(p))
        p = deepcopy(base)
        _candidate(p, 0, 0xB5DA)
        _candidate(p, 13, 0xB7A6, dx=-12, slot=SHOT + 64)
        body_turn(p, 1)
        self.assertEqual([42, 32, 33], commands(p))
        self.assertEqual((4, 8, SHOT + 64, 13, 18, 119),
                         (p.byte(SHOT + 1), p.byte(SHOT + 65), p.word(0x1F30), p.byte(0x1F2F),
                          p.byte(BODY + 2), p.byte(BODY + 56)))
        p = deepcopy(base)
        p.put(BODY + 58, 64)
        _candidate(p, 4, 0xB690)
        body_turn(p, 1)
        self.assertEqual((0xC614, 32, 4, 0), (p.word(BODY + 32), p.byte(BODY + 39),
                                              p.byte(SHOT + 1), p.byte(SHOT + 48)))
        self.assertNotIn(0x07B610, p.trace)

    def test_wall_impact_consumes_two_before_the_hurt_window_weapon_scan(self):
        base = ready(self.image)
        for hp, wall in ((29, 0), (29, 1), (3, 2), (2, 1), (1, 1)):
            with self.subTest(hp=hp, wall=wall):
                p = deepcopy(base)
                for off, value in ((2, 18), (3, 6), (39, hp), (43, wall | 4), (56, 6), (58, 128)):
                    p.put(BODY + off, value)
                p.put(BODY + 26, 0xFC00, 2)
                _candidate(p, 4, 0xB690)
                body_turn(p, 146)
                self.assertNotIn(0x07B5FE, p.trace)
                self.assertIn(0x07B61F, p.trace)
                self.assertEqual((not wall, bool(wall), 128), (0x07B62C in p.trace, 0x07C011 in p.trace,
                                                                p.byte(BODY + 58)))
                self.assertEqual([33] if wall else [32, 33], commands(p))
                self.assertEqual((5585, 256, 1024, 2) if wall else (5580, 0xFC00, 0xFE40, 8),
                                 tuple(p.word(BODY + off) for off in (5, 26, 28)) + (p.byte(SHOT + 1),))
                if hp > 2:
                    self.assertEqual((2, 4, hp - (2 if wall else 8), 59),
                                     (p.byte(BODY + 1), p.word(BODY + 2), p.byte(BODY + 39) & 127, p.byte(BODY + 56)))
                    self.assertIn(0x07B666, p.trace)
                else:
                    self.assertEqual((4, 0, 0), (p.byte(BODY + 1), p.word(BODY + 2), p.byte(BODY + 39)))
                    self.assertEqual(hp == 1, 0x07C01C in p.trace)
                    self.assertIn(0x07B638, p.trace)

    def test_ejection_effect_and_detached_actor_have_distinct_allocations(self):
        p = ready(self.image)
        arm_mine(p)
        for t in range(10):
            actor_pass(p, 1 + t)
        self.assertEqual((0x0212, 29, 110), (p.word(BODY + 2), p.byte(BODY + 39) & 127, p.byte(BODY + 56)))
        for full in (False, True):
            q = deepcopy(p)
            if full:
                for slot in range(0x1818, 0x1D18, 32):
                    q.put(slot, 0x0100, 2)
            body_turn(q, 11)
            self.assertEqual((0x0412, 90, 0), (q.word(BODY + 2), q.byte(BODY + 51), q.word(0x1F56)))
            self.assertEqual(not full, 0x07BF6E in q.trace)
            if not full:
                self.assertEqual((1, 14, 0x0F10, 90, 5584, 681),
                                 (q.word(0x1818), q.word(0x181A), q.word(0x1822),
                                  q.byte(0x1837), q.word(0x181D), q.word(0x1820)))
            q.put(SHOT, 0, 2)
            q.put(BODY + 51, 17)
            body_turn(q, 12)
            self.assertEqual([114], commands(q))
            body_turn(q, 13)
            self.assertEqual([], commands(q))
            if full:
                for slot in range(0x1318, 0x1518, 64):
                    q.put(slot, 0x0100, 2)
                q.put(0x1F56, 0x1458, 2)
            q.put(BODY + 51, 1)
            body_turn(q, 14)
            self.assertEqual((0x0612, 0x1458 if full else SHELL), (q.word(BODY + 2), q.word(0x1F56)))
            self.assertEqual(not full, 0x07BFBB in q.trace)
            if not full:
                self.assertEqual((1, 13), (q.word(SHELL), q.byte(SHELL + 10)))

    def test_recoil_selects_direction_before_motion_and_keeps_the_detached_flag(self):
        base = ready(self.image)
        for detached in (False, True):
            for side in (-32, 32):
                p = deepcopy(base)
                p.put(BODY + 2, 4)
                p.put(BODY + 58, 128 if detached else 0)
                p.put(0x09DD, 5584 + side, 2)
                body_turn(p, 0)
                self.assertEqual((1, 64 if side > 0 else 0, 0xFF00 if side > 0 else 0x100, 545, 5584),
                                 (p.byte(BODY + 3), p.byte(BODY + 57), p.word(BODY + 26),
                                  p.word(BODY + 28), p.word(BODY + 5)))
                self.assertEqual(detached, 0x07B7C6 in p.trace)
                body_turn(p, 1)
                self.assertIn(0x07B7D4, p.trace)
                self.assertEqual((5583 if side > 0 else 5585, 481),
                                 (p.word(BODY + 5), p.word(BODY + 28)))
                self.assertEqual(128 if detached else 0, p.byte(BODY + 58))

    def test_detached_idle_ignores_hurt_and_early_hurt_can_preempt_the_shell_launch(self):
        base = ready(self.image)
        for separated, hurt, action in ((False, 0, 0), (False, 5, 14), (True, 5, 22)):
            p = deepcopy(base)
            p.put(BODY + 58, 128 if separated else 0)
            p.put(BODY + 56, hurt)
            p.put(0x1F56, SHELL, 2)
            p.put(SHELL + 43, 4)
            body_turn(p, 1)
            self.assertEqual((0, 1, 30), (p.byte(BODY + 2), p.byte(BODY + 3), p.byte(BODY + 51)))
            body_turn(p, 2)
            self.assertEqual(action, p.byte(BODY + 2))
            self.assertEqual(separated, 0x07B6DB in p.trace)
        p = deepcopy(base)
        arm_mine(p)
        actor_pass(p, 1)
        actor_pass(p, 2)
        _candidate(p, 4, 0xB690)
        body_turn(p, 3)
        self.assertEqual((4, 0, 21, 59, 128, 0, 0),
                         (p.byte(BODY + 2), p.byte(BODY + 3), p.byte(BODY + 39) & 127, p.byte(BODY + 56),
                          p.byte(BODY + 58), p.word(0x1F56), p.word(SHELL)))
        self.assertNotIn(0x07BF9D, p.trace)

    def test_impact_reads_the_raw_hp_byte_and_consumes_only_the_wall_bit(self):
        for hp in (1, 2, 3, 29, 157):
            p = self.probe(BODY)
            p.put(BODY + 39, hp)
            p.put(BODY + 58, 0x83)
            p.run(0x07C007)
            remain = hp - 2 if hp in (3, 29) else 0
            self.assertEqual((0x81, remain, remain or 255),
                             (p.byte(BODY + 58), p.byte(BODY + 39), p.a & 255))
            p.run(0x07C007)
            self.assertEqual((0x81, remain), (p.byte(BODY + 58), p.byte(BODY + 39)))
            self.assertNotIn(0x07C011, p.trace)

    def test_direct_ejection_continuations_are_superseded_by_contact_on_the_ordinary_wall_turn(self):
        # The normal impact tail has already selected recoil when the next
        # body visit begins. Enter the two alternate offsets directly.
        for floor in (0, 4):
            p = ready(self.image)
            p.d = BODY
            p.put(BODY + 2, 0x0812, 2)
            p.put(BODY + 43, floor)
            p.put(BODY + 28, 0x0400, 2)
            p.run(0x07BB4D)
            self.assertEqual((10 if floor else 8, 960, [9] if floor else []),
                             (p.byte(BODY + 3), p.word(BODY + 28), commands(p)))
            if floor:
                self.assertEqual(0, p.byte(BODY + 15) & 128)
                p.run(0x07BB4D)
                self.assertIn(0x07BC01, p.trace)
                p.put(BODY + 15, 128)
                p.put(0x1F56, SHELL, 2)
                p.put(SHELL + 43, 4)
                p.put(0x09CC, 0)
                p.run(0x07BB4D)
                self.assertEqual(22, p.word(BODY + 2))


if __name__ == "__main__":
    unittest.main()
