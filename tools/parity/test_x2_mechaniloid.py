"""X2 USA $07:934F and the linked type 3 / small actor passes."""

import hashlib
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from native_probe import M, X, Probe
from test_x2_boss_exceptions import BODY, SHOT, TARGET, SMALL, cf0_visit, launch, load_game


class GraphicsTask(Probe):
    """Independent scheduler stack sharing the actor's low WRAM."""

    def __init__(self, owner, *, suspend_key=None):
        super().__init__(owner.image, db=6, m=16, ix=16)
        self._ram = owner._ram
        self.calls = []
        self.suspend_key = suspend_key

    def _call_stack(self):
        return self.calls

    def byte(self, address):
        # A synthetic post at the final BIT of either job. The adjacent
        # control puts the post at $B342, after the same two output bytes.
        if (self.suspend_key is not None and address == 0x0609CE and self.trace[-1] == 0x8186
                and self.byte(0x98) == self.suspend_key and self.word(0xFB) == 2):
            self.put(0x09CE, 0xFF)
            self.suspend_key = None
        return super().byte(address)


def requested(image):
    p = launch(image, 7270, 1150, camera_x=7168, camera_y=767)
    p.put(SHOT, 0)
    p.d = BODY
    for a, v in ((BODY, 1), (BODY + 10, 14), (0x1F39, 0), (0x1FAD, 0),
                 (0x1F18, 9), (0x1F1A, 4), (0xCF, 9)):
        p.put(a, v)
    p.put(0x09DD, 7304, 2)
    p.put(0x09E0, 811, 2)
    p.run(0x07934F, stop={0xB1A8})
    return p


def opening(image):
    # One input held constant throughout, with no incoming weapons.
    p = launch(image, 7270, 1150, camera_x=7168, camera_y=1000)
    p.put(SHOT, 0)
    p.d = BODY
    p.put(BODY, 1)
    p.put(BODY + 10, 14)
    p.put(0x09DD, 7220, 2)
    p.put(0x09E0, 1200, 2)
    p.put(0x1F18, 10)
    p.put(0x1F1A, 5)
    p.run(0x07937B)
    return p


def observations(image, seed=0, length=830):
    p = opening(image)
    p.put(0x09D6, seed, 2)
    for tick in range(length):
        cf0_visit(p, tick)
        if tick < 34:
            continue
        # The vector at $7F:BE00 follows F, D, C, B, A allocation order.
        def xy(d):
            return [p.word(d + i + 1) * 256 + p.byte(d + i) for i in (4, 7)]

        def speed(i):
            return (p.word(BODY + i) + 32768) % 65536 - 32768

        row = [tick, *xy(BODY), speed(26), speed(28), p.byte(BODY + 2),
               p.byte(BODY + 3), p.byte(BODY + 39) & 127, p.byte(0x1F53), p.byte(0x1F5B),
               p.word(TARGET + 5), p.word(TARGET + 8), p.byte(TARGET + 23) & 127,
               p.byte(SMALL + 2 * 32 + 23) & 127 if p.byte(SMALL + 2 * 32 + 1) == 2 else 0]
        for i in (*range(16, 20), *range(12, 16), *range(7, 12), *range(2, 7), 0, 1):
            d = p.word(0x7FBE00 + i * 2)
            row.extend([*xy(d), p.byte(d + 23) & 127, p.byte(d + 17), p.byte(d + 18), p.byte(d + 25)])
        yield row


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class MechaniloidTests(unittest.TestCase):
    def test_hatch_load_selects_mode_two_and_holds_the_owner_until_the_transfer_finishes(self):
        p = requested(load_game("X2"))
        self.assertEqual((2, 10, 5, 2, 0x30, 0x101, 0xAD38),
                         (p.byte(BODY + 1), p.byte(0x1F18), p.byte(0x1F1A), p.byte(0xCF),
                          p.byte(0x0A7A) & 0x30, p.word(0x40), p.word(0x42)))
        # Isolate the gate. The active loader span is a separate observation
        # in x2-mechaniloid.md, not a measurement of decompression here.
        for busy in (1, 2, 0x80, 0xFF):
            p.put(0x40, busy)
            p.run(0x07937B)
            self.assertEqual((2, 0, 0), (p.byte(BODY + 1), p.word(BODY + 5), p.byte(BODY + 51)))
        p.put(0x40, 0)
        p.run(0x07937B)
        self.assertEqual((4, 7424, 688, 33), (p.byte(BODY + 1), p.word(BODY + 5),
                                              p.word(BODY + 8), p.byte(BODY + 51)))

    def test_last_decoder_poll_controls_one_extra_actor_visit_before_the_same_uploads(self):
        image = load_game("X2")
        for key, early in ((6, False), (6, True), (5, False), (5, True)):
            with self.subTest(resource=key, before_bit=early):
                p = requested(image)
                one, six = GraphicsTask(p), GraphicsTask(p, suspend_key=key if early else None)
                one.run(0x8085, stop={0x809F})
                p.s = p.word(0x36)
                jobs = []
                while p.byte(0x40) and len(jobs) < 16:
                    if jobs:
                        p.run(0x07937B)
                        self.assertEqual((2, 0), (p.byte(BODY + 1), p.byte(BODY + 51)))
                    # Drain the preceding queue. No elapsed-time model.
                    p.put(0xA4, 0)
                    p.put(0x1F38, 0)
                    p.put(0x09CE, 0xFF)
                    one.p |= M | X
                    one.x = 0x10
                    one.run(0x810A, stop={0x8118}, limit=6000)
                    six.p |= M | X
                    six.x = 0x60
                    six.run(0x812B, stop={0x80F8, 0xB342}, limit=200000)
                    if six.pc == 0xB342:
                        if p.byte(0x98) == key and not early:
                            p.put(0x09CE, 0xFF)
                        six.run(0xB342, stop={0x80F8})
                        self.assertEqual(0, p.byte(0x09CE))
                    if p.byte(0xF5):
                        self.assertEqual((2, 0x0102, 0xFF), (p.word(0xFB), p.word(0x90), p.byte(0x09CE)))
                    jobs.append((p.byte(0x40), p.byte(0x98), p.byte(0xF5), p.byte(0xA4), p.byte(0x1F38)))
                expected = [(2, 6, 1, 0, 0)] if key == 6 and early else []
                expected += [(2, 6, 0, 0, 0)] * 2
                if key == 5 and early:
                    expected.append((2, 5, 1, 0, 0))
                expected.append((2, 5, 0, 0, 0))
                expected += [(2, 5, 0, 8, 32)] * 6 + [(2, 5, 0, 8, 16), (0, 5, 0, 0, 0)]
                self.assertEqual(expected, jobs)
                self.assertIn(0xADC2, one.trace)
                self.assertEqual(2, p.byte(BODY + 1))
                p.put(0x09DD, 7280, 2)
                p.run(0x07937B)
                self.assertEqual((4, 7400, 688, 33), (p.byte(BODY + 1), p.word(BODY + 5),
                                                     p.word(BODY + 8), p.byte(BODY + 51)))

    def test_owner_roles_and_effect_slots_for_each_visit_through_the_first_punch(self):
        states = list(observations(load_game("X2")))
        self.assertEqual(len(states), 796)
        self.assertTrue(all(len(row) == 134 for row in states))
        self.assertEqual([(row[0], row[7]) for row in states if row[0] in (277, 278, 339, 340)],
                         [(277, 0), (278, 1), (339, 31), (340, 32)])
        self.assertEqual([row[0] for row in states if row[5] == 4 and row[6] == 0], [342])
        trace = "".join(" ".join(map(str, row)) + "\n" for row in states)
        self.assertEqual(hashlib.sha256(trace.encode("ascii")).hexdigest().upper(),
                         "4DB59D94FFE9C875263183D30E1C8A07F10C8F2BCEC671BF7429C8438881537A")

    def test_jump_then_short_jump_use_the_signed_player_distance_and_landing_programs(self):
        states = list(observations(load_game("X2"), seed=1, length=1090))
        self.assertEqual([r[0] for r in states if r[5:7] == [14, 0]], [695, 867, 1039])
        self.assertEqual([r[0] for r in states if r[5:7] == [2, 0]], [34, 745, 917, 1089])
        trace = "".join(" ".join(map(str, row)) + "\n" for row in states)
        self.assertEqual(hashlib.sha256(trace.encode("ascii")).hexdigest().upper(),
                         "D9DD9C31383B90A38423F45EA9B9F5A27F63E67E70D3D7CA3CE70D3ADA28D6C9")


if __name__ == "__main__":
    unittest.main()
