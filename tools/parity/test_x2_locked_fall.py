"""X2 USA. A scripted fall advances palette and gravity with the buster held."""

from itertools import product
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
from test_x2_airborne_buster_work import PlayerTrace, cost, dispatch
from test_x2_bank08_charge_switch import PLAYER, arm
from test_x2_charge_particle_work import EFFECT, step as visit_particle


def falling(image, *, vy=-1344, life=16, low=0, counter=92, timer=0, selector=0, lock=0x80):
    p = arm(image, 0)
    p.trace = PlayerTrace(p)
    p.put(0x1FD0, 0)
    p.put(0x1FD1, 16)
    p.put(0x1E5D, 8, 2)
    for address in (0xA8, 0xAA, PLAYER + 0x36):
        p.put(address, 0x4000 if timer else 0, 2)
    for offset, value in ((0, 0), (2, 0x1E), (3, 2), (4, 92), (7, 138), (15, 0x82),
                          (17, 0x72), (19, 4), (23, 0x1B), (30, 64), (39, life), (0x2B, 0),
                          (0xA2, 0x30), (0x57, counter), (0x58, 6 if timer else 0), (0x5A, timer),
                          (0x5B, 2 if timer else 0), (0x6E, lock), (0x73, low), (0x82, selector),
                          (0xA4, 0x1B), (0xA5, int(bool(timer)))):
        p.put(PLAYER + offset, value)
    for offset, value in ((5, 137), (8, 99), (20, 0xA530), (28, vy)):
        p.put(PLAYER + offset, value & 65535, 2)
    return p


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Requires the approved X2 USA image")
class LockedFall(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")

    def test_action_request_changes_the_cached_frame_before_gravity(self):
        for charged, cached, life in product((False, True), (0x1B, 0x3C), (4, 5)):
            with self.subTest(charged=charged, cached=cached, life=life):
                p = falling(self.image, life=life, vy=-512, timer=int(charged))
                for offset, value in ((2, 0x18), (3, 0), (17, 0x62), (23, cached | 0x80),
                                      (0xA3, 0x9E), (0xA4, cached)):
                    p.put(PLAYER + offset, value)
                p.put(PLAYER + 0x31, 0x9609, 2)
                replacement = cached != 0x1B
                self.assertEqual(11614 + 5562 * charged - 12 * (life == 4) + 4098 * replacement, dispatch(p))
                self.assertIn(0x08A749, p.trace)
                self.assertEqual((0x1E, 2, 138, 99, 0x72, 4, 0x49, 0, 0x1B),
                                 tuple(p.byte(PLAYER + i) for i in (2, 3, 7, 8, 17, 19, 0x6F, 0xA3, 0xA4)))
                self.assertEqual((0, 0xA530), (p.word(PLAYER + 28), p.word(PLAYER + 20)))
                self.assertEqual(0x1B if replacement else 0x9B, p.byte(PLAYER + 23))
                self.assertEqual((24 * replacement, 40 * replacement, int(charged)),
                                 (p.byte(0xA4), p.byte(0x1F38), p.byte(0xA2)))

    def test_consecutive_locked_falls_keep_the_same_charge_but_post_every_second_visit(self):
        for charged in (False, True):
            p = falling(self.image, vy=-1280, life=16 if charged else 2, low=0 if charged else 30,
                        timer=2 if charged else 0, selector=2 if charged else 0, counter=92 if charged else 69)
            if charged:
                for index, value in ((0, 0xFF), (1, 1), (10, 1), (14, 0x81), (15, 128), (16, 4),
                                     (17, 0x74), (18, 2), (19, 1), (22, 0x70), (23, 0x95)):
                    p.put(EFFECT + index, value)
                p.put(EFFECT + 20, 0xD3E4, 2)
            cycles = particles = copies = 0
            for visit in range(16):
                p.trace.clear()
                cycles += dispatch(p)
                copies += p.byte(0xA2)
                self.assertEqual(92 if charged else 69, p.byte(PLAYER + 0x57))
                if charged:
                    particles += visit_particle(p)
                    self.assertEqual(0x80 | visit, p.byte(EFFECT + 23))
                    self.assertEqual(p.word(PLAYER + 8), p.word(EFFECT + 8))
            self.assertEqual((216360, 39948, 8) if charged else (171200, 0, 0), (cycles, particles, copies))

    def test_facing_and_obj_bits_remain_independent(self):
        for old, facing, layer in product((0x22, 0x62), (0, 0x40), (0, 0x10, 0x20, 0x30)):
            with self.subTest(flags=old, direction=facing, layer=layer):
                p = falling(self.image)
                p.put(PLAYER + 17, old)
                p.put(PLAYER + 0x69, facing)
                p.put(PLAYER + 0xA2, layer)
                self.assertEqual(10714 + 10 * (old == 0x22) + 10 * (facing == 0), dispatch(p))
                self.assertEqual(2 | facing | layer, p.byte(PLAYER + 17))

    def test_one_loading_actor_reads_the_task_before_the_scheduler_resumes_it(self):
        for slot, busy in product((0x0D18, 0x0D58, 0x1098), (0, 1, 2, 3)):
            with self.subTest(slot=hex(slot), task=busy):
                p = falling(self.image)
                p.d = 0
                p.put(0x40, busy)
                p.put(slot, 1)
                p.put(slot + 1, 2)
                p.put(slot + 10, 14)
                p.put(0x7F8305, 0x29)
                p.run(0xCEA8, stop={0xCF1A}, limit=10000)
                self.assertEqual(p.pc, 0xCF1A)
                self.assertIn(0x07937B, p.trace)
                self.assertEqual(0x079380 in p.trace, not busy)
                self.assertEqual((2, 0, 0) if busy else (4, 33, 0x29),
                                 tuple(p.byte(slot + i) for i in (1, 51, 17)))
                if not busy:
                    self.assertEqual((257, 688), (p.word(slot + 5), p.word(slot + 8)))
                clocks = sum(cost(*operation, following) for operation, following in
                             zip(p.trace.operations, p.trace[1:] + [p.pc]))
                self.assertEqual(clocks, 15194 + 400 + (354 if busy else 2036))

    def test_first_delay_transitions_on_the_decrement_to_zero(self):
        for remaining in (0, 1, 2, 32, 33, 34, 255):
            with self.subTest(remaining=remaining):
                p = falling(self.image)
                p.d = 0
                slot = 0x0D18
                for offset, value in ((0, 1), (1, 4), (10, 14), (17, 0x29), (51, remaining)):
                    p.put(slot + offset, value)
                p.run(0xCEA8, stop={0xCF1A}, limit=10000)
                self.assertEqual(p.pc, 0xCF1A)
                self.assertIn(0x0793D8, p.trace)
                self.assertEqual((remaining - 1) & 255, p.byte(slot + 51))
                self.assertEqual(6 if remaining == 1 else 4, p.byte(slot + 1))
                clocks = sum(cost(*operation, following) for operation, following in
                             zip(p.trace.operations, p.trace[1:] + [p.pc]))
                self.assertEqual(clocks, 15194 + 400 + (890 if remaining == 1 else 850))

    def test_gravity_moves_before_the_limit_is_written_back(self):
        for vy in (0, -1, -1280, -1343, -1344, -1345, -1408, -2048):
            with self.subTest(velocity=vy):
                p = falling(self.image, vy=vy)
                self.assertEqual(10682 + 32 * (vy <= -1344), dispatch(p))
                self.assertEqual((137, 92), (p.word(PLAYER + 5), p.byte(PLAYER + 4)))
                self.assertEqual(99 * 256 + 138 - (vy - 64), p.word(PLAYER + 8) * 256 + p.byte(PLAYER + 7))
                self.assertEqual(max(-1408, vy - 64) & 65535, p.word(PLAYER + 28))
                self.assertEqual((0x1E, 2, 4, 0xA530), (p.byte(PLAYER + 2), p.byte(PLAYER + 3),
                                                       p.byte(PLAYER + 19), p.word(PLAYER + 20)))

    def test_every_nonzero_lock_preserves_charge_while_the_palette_advances(self):
        for lock, timer, selector in product((1, 64, 128, 129), (1, 2), (0, 2)):
            with self.subTest(lock=lock, timer=timer, selector=selector):
                p = falling(self.image, lock=lock, timer=timer, selector=selector)
                copy = timer == 1
                self.assertEqual(10774 + (5502 - selector if copy else 0), dispatch(p))
                self.assertIn(0x08BE18, p.trace)
                self.assertEqual((92, 6, 2, 3 - timer, selector ^ (2 if copy else 0), int(copy)),
                                 tuple(p.byte(PLAYER + i) for i in (0x57, 0x58, 0x5B, 0x5A, 0x82)) + (p.byte(0xA2),))
        p = falling(self.image, timer=2, lock=0)
        self.assertEqual(12110, dispatch(p))
        self.assertEqual(93, p.byte(PLAYER + 0x57))

    def test_quarter_health_and_its_first_recovery(self):
        for life, low, timer in product((3, 4, 5), (0, 1, 30), (0, 1)):
            with self.subTest(life=life, low=low, timer=timer):
                p = falling(self.image, life=life, low=low, timer=timer)
                hp = -12 if life <= 4 else 108 if low else 0
                self.assertEqual(10714 + hp + (5562 if timer else 0), dispatch(p))
                self.assertIn(0x08BFAD, p.trace)
                self.assertEqual(30 if life <= 4 else 0, p.byte(PLAYER + 0x73))


if __name__ == "__main__":
    unittest.main()
