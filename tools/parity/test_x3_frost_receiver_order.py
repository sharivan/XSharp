"""P02 and P04. Separate the early receiver, owner response and late shield scan.

Use a real active charged Frost Shield with supplied target rectangles. Calls to
feedback and the terminal effect are opaque. This controls the receivers and
their order without relying on exported state or a particular recording.
"""
from copy import deepcopy
import os
import unittest

import annotated_routines as asm
from native_probe import M, X
from native_x3_frost_post import intrinsic
from test_x3_frost_scan import ARM, SHOT, arm_ready


BODY = 0x0D98
PAIR = 0x1418, 0x1458
RESUME = (0x01BCFE, 0x01BD00, 0x01BD02, 0x01BD04, 0x01BD06,
          0x01BD08, 0x01BD0A, 0x01BD0D, 0x01BD0F, 0x01BD11)


def receiver(p, target, hp, row=2, *, dx=0, dy=0, lock=0):
    rotor = target == SHOT
    for offset, value in ((0, 1), (1, 2), (10, 3 if rotor else 0x11), (14, 1),
                          (0x27, hp), (0x28, row), (0x30, lock)):
        p.put(target + offset, value)
    p.put(target + 5, p.word(ARM + 5) + dx, 2)
    p.put(target + 8, p.word(ARM + 8) + dy, 2)
    p.put(target + 0x20, 0xD14D if rotor else 0xBDC3, 2)
    if rotor:
        p.put(SHOT + 0x3E, BODY, 2)
        p.put(BODY + 1, 2)


def visit(p, direct, start, stop=()):
    p.d, p.s = direct, 0x1FF
    p._status(M | X)
    p.run(start, stop=stop, hooks={0x018000: lambda _: None, 0x04D757: lambda _: None}, limit=3000)


def weapon(p):
    return p.byte(ARM + 1), p.byte(ARM + 2), p.byte(ARM + 0x30), p.word(ARM + 0x3A)


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires X3 USA")
class FrostReceiverOrder(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.ready = arm_ready(asm.load_game("X3"))
        cls.ready.put(ARM + 0x11, 0x66)

    def test_lethal_contact_leaves_the_next_receiver_eligible_in_the_same_pass(self):
        for mode in (2, 6):
            for hp in (12, 15, 16, 19):
                with self.subTest(mode=mode, hp=hp):
                    p = deepcopy(self.ready)
                    p.put(ARM + 1, mode)
                    receiver(p, 0x0D58, hp)
                    receiver(p, BODY, 12)
                    visit(p, 0x0D58, 0x04CB74)
                    lethal = hp <= 15
                    self.assertEqual(p.a & 255, 255 if lethal else 1)
                    self.assertEqual(p.byte(0x0D58 + 39), 128 + max(0, hp - 15))
                    self.assertIn(0x04CF60 if lethal else 0x04CF4E, p.trace)
                    self.assertEqual(weapon(p), (6, 4, 0, 359) if lethal else (8, 0, 1, 359))
                    visit(p, BODY, 0x04CB74)
                    self.assertEqual(p.byte(BODY + 39), 128 if lethal else 12)
                    self.assertEqual(0x04CEDC in p.trace, lethal)
                    self.assertEqual(p.a & 255, 255 if lethal else 0)
                    visit(p, ARM, 0x01BAC8)
                    self.assertEqual(weapon(p), (6, 4, 0, 358) if lethal else (10, 0, 8, 359))
                    self.assertIn(0x01BCFE if lethal else 0x01BD19, p.trace)
                    self.assertEqual(0x04CC0E in p.trace, lethal)

    def test_active_dry_parent_resumes_the_same_dispatch_without_changing_primary_mode(self):
        tails = []
        for mode in (2, 6):
            p = deepcopy(self.ready)
            p.put(ARM + 1, mode)
            costs = []

            class Meter(list):
                def append(self, pc):
                    if pc in RESUME:
                        item = p.executed[pc, p.p & (M | X)]
                        costs.append((pc, intrinsic(p, item)))
                    super().append(pc)

            p.trace = Meter()
            visit(p, ARM, 0x01BAC8)
            self.assertEqual(weapon(p), (mode, 4, 0, 358))
            self.assertEqual(tuple(pc for pc, _ in costs), RESUME if mode == 6 else ())
            if mode == 6:
                self.assertEqual([cost for _, cost in costs], [16, 30, 30, 16, 16, 30, 32, 30, 30, 24])
                self.assertEqual(sum(cost for _, cost in costs), 254)
            tails.append(p.trace[p.trace.index(0x01BB5B):])
        self.assertEqual(*tails)

    def test_rotor_receives_damage_before_late_removal_at_the_same_edges(self):
        for dx, dy, hit in ((28, -3, False), (22, -7, True), (25, -7, True),
                            (26, -7, False), (22, -9, True), (22, -10, False)):
            with self.subTest(dx=dx, dy=dy):
                p = deepcopy(self.ready)
                p.put(ARM + 1, 6)
                receiver(p, SHOT, 12, 3, dx=dx, dy=dy)
                visit(p, SHOT, 0x04EBA3, (0x04EBBC,))
                self.assertEqual(p.pc, 0x04EBD1 if hit else 0x04EBBC)
                self.assertEqual((p.byte(SHOT + 1), p.byte(SHOT + 39)), (4, 128) if hit else (2, 12))
                self.assertEqual(0x04CF60 in p.trace, hit)
                self.assertEqual(p.byte(SHOT), 1)
                visit(p, ARM, 0x01BAC8)
                self.assertEqual(0x04CC35 in p.trace, hit)
                self.assertEqual(p.byte(SHOT), int(not hit))

    def test_rotor_mode_four_and_late_response_are_independent_gates(self):
        for lock, row in ((0, 3), (1, 3), (1, 0)):
            with self.subTest(lock=lock, row=row):
                p = deepcopy(self.ready)
                p.put(ARM + 1, 6)
                receiver(p, SHOT, 12, row, dx=22, dy=-7, lock=lock)
                p.put(BODY + 0x3C, SHOT, 2)
                for offset, value in ((0, 1), (2, 2), (10, 6), (0x16, 9), (0x26, 2)):
                    p.put(BODY + offset, value)
                for taken in (0x1358, 0x1398, 0x13D8):
                    p.put(taken, 1)
                visit(p, SHOT, 0x04EBA3, (0x04EBBC,))
                self.assertEqual(p.byte(SHOT + 1), 2 if lock else 4)
                self.assertEqual(0x04EBCD in p.trace, not lock)
                visit(p, BODY, 0x079C44)
                self.assertEqual(0x079C68 in p.trace, not lock)
                self.assertEqual((p.byte(BODY + 2), p.byte(BODY + 38)), (2, 2) if lock else (4, 3))
                self.assertEqual(p.byte(BODY + 0x38), 0 if lock else 80)
                for n, arc in enumerate(PAIR):
                    self.assertEqual(p.byte(arc), int(not lock))
                    if not lock:
                        self.assertEqual((p.byte(arc + 10), p.byte(arc + 11), p.word(arc + 62)),
                                         (4, 0x80 + n, BODY))
                visit(p, ARM, 0x01BAC8)
                self.assertIn(0x04CC35 if row else 0x04CC46, p.trace)
                self.assertEqual((p.byte(SHOT), p.byte(SHOT + 1)), (0, 0) if row else (1, 2))


if __name__ == "__main__":
    unittest.main()
