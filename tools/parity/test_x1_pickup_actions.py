"""B99. Adjacent actions, immunity and the two clocks during an X1 refill.

The first test starts at successful contact. The second starts with a
settled drop, enters at the stage clock and uses raw input through
overlap, healing, release and the first free movement. The notification
entry is observed without device responses, media or cartridge feedback.
"""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from test_x1_bank81_successors import player_probe
from test_x1_pickup_walk import I, P, Window, cell, item, load_game, pose, position, prepare


def start(image, action):
    p = Window(image, db=0x86)
    p._ram = player_probe(image, action=action)._ram
    for addr, value in ((0x1F80, 5), (P, 1), (P + 39, 14), (0x1F9A, 22),
                        (P + 54, 128 if action == 0x14 else 0), (0x1F99, 8)):
        p.put(addr, value)
    # Load the jump vector via its request or use the independent
    # post-device fall initializer. Neither entry writes a pose by hand.
    if action in (6, 8):
        p.start(P)
        p.run(0x8195E2 if action == 6 else 0x818542, limit=6000)
    return p


def advance(p, pad, floor):
    p.start(P)
    p.put(P + 55, pad)
    p.put(P + 43, floor)
    p.run(0x818136, stop=(0x818167, 0x818526, 0x849FBF), hooks={0x8088CD: Window.notify}, limit=6000)
    if (p.pc, p.m, p.ix, p.s, p.frames) != (0x818167, 8, 8, 0x1FF, []):
        raise ValueError("Unexpected action boundary")


def stage(p):
    p.start(0)
    p.put(0xA7, 0x0200, 2)
    p.put(0xE8, 0)
    p.run(0x809A6A, stop=(0x81816B, 0x818526, 0x849FBF), limit=6000)
    if (p.pc, p.d, p.m, p.ix, p.trace[-1]) != (0x81816B, P, 8, 8, 0x818169):
        raise ValueError("Unexpected player boundary")
    before = p.trace.copy()
    # The cartridge paths converge here. Window prohibits a subsequent
    # read of their counter and any checkpoint read after $84:9FBF.
    p.run(0x81817F, stop=(0x80D267, 0x849FBF), hooks={0x8088CD: Window.notify}, limit=6000)
    if p.pc == 0x849FBF:
        p.restored = True
    elif (p.pc, p.s, p.frames) != (0x80D267, 0x1FA, [("RTS", 0x1FD)]):
        raise ValueError("Unexpected stage caller")
    return before + p.trace


def motion(p):
    return position(p), pose(p), p.word(P + 26), p.word(P + 28), p.byte(P + 78), p.byte(P + 82)


def anchor(p):
    return p.word(P + 2), *pose(p)[1:3]


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "Requires X1 USA")
class PickupActions(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X1")

    def test_interruption_between_action_calls_and_across_substate_zero(self):
        # Action, contact age, held upper byte, support, state/cell/ticks
        # on contact and first free visit, signed X and Y changes in 1/256 px.
        for action, age, pad, floor, before, after, change in (
            (0, 3, 0, 4, (0x0200, 0, 77), (0x0200, 0, 76), (0, 0)),
            (2, 4, 2, 4, (0x0202, 81, 4), (0x0004, 81, 4), (0, 0)),
            (2, 5, 2, 4, (0x0004, 81, 4), (0x0204, 3, 1), (-376, 0)),
            (6, 3, 130, 0, (0x0206, 23, 1), (0x0206, 24, 4), (-376, -1107)),
            (8, 2, 2, 0, (0x0208, 25, 1), (0x0208, 26, 4), (-376, 256)),
            (10, 3, 0, 4, (0x020A, 29, 3), (0, 29, 3), (0, 0)),
            (20, 3, 2, 4, (0x0214, 55, 1), (0x0214, 56, 2), (-885, 0)),
        ):
            for amount in (2, 8):
                with self.subTest(action=action, age=age, amount=amount):
                    p = start(self.image, action)
                    for t in range(1, age + 1):
                        advance(p, pad, floor)
                        request = {6: 0x818495, 10: 0x818612, 20: 0x818918}.get(action)
                        self.assertEqual(p.requests, [request] if t == 1 and request else [])
                    self.assertEqual(anchor(p), before)
                    saved = motion(p)
                    if action in (2, 10):
                        self.assertEqual(p.byte(P + 78), (5 if action == 2 else 4) - age)
                    if action == 20:
                        self.assertEqual(p.byte(P + 82), 29)
                    for off, value in ((0, 1), (1, 2), (2, 6), (10, 2), (11, 2 if amount == 2 else 0)):
                        p.put(I + off, value)
                    item(p)
                    old = before[0] & 255
                    self.assertEqual((p.byte(0x0C12), p.byte(0x0C16)), (old, old))
                    for v in range(1, 4*amount + 2):
                        advance(p, pad, floor)
                        self.assertIn(0x818B43, p.trace)
                        self.assertEqual(p.word(P + 2), (before[0] & 0xFF00) | 0x18)
                        item(p)
                        self.assertEqual(p.requests, [0x82E58E] if v % 4 == 0 else [])
                        self.assertEqual(p.restored, v == 4*amount + 1)
                        self.assertEqual(motion(p), saved)
                    self.assertEqual((p.pc, anchor(p), p.byte(0x0C16)), (0x849FBF, before, 0))
                    advance(p, pad, floor)
                    self.assertEqual(anchor(p), after)
                    if action in (2, 10):
                        self.assertEqual(p.byte(P + 78), 0)
                    if action == 20:
                        self.assertEqual(p.byte(P + 82), 28)
                    self.assertEqual(0x81840C in p.trace, before[0] == 4)
                    self.assertNotIn(0x818526, p.trace)
                    self.assertEqual(tuple(a - b for a, b in zip(position(p), saved[0])), change)

    def test_immunity_and_stage_clock_during_overlapping_refills(self):
        for amount, contact in ((2, 19), (8, 18)):
            release = 4*amount + 1
            for initial in (236, 237):
                p = prepare(self.image, False, amount=amount)
                for address, value in ((P + 43, 4), (P + 107, 60), (P + 86, 24),
                                       (P + 48, 1), (0x0B9C, initial)):
                    p.put(address, value)
                for t in range(1, contact + 5*amount + 5):
                    pcs = stage(p)
                    v = t - contact
                    clock = (initial + t) & 255
                    moves = t if v <= 0 else contact + max(0, v - release)
                    with self.subTest(amount=amount, start=initial, contact_offset=v):
                        self.assertEqual((p.word(P + 54), p.byte(P + 43)), (0x0200, 4))
                        self.assertEqual((p.byte(0x0B9C), p.byte(P + 14)), (clock, 1 if v == 0 else clock & 1))
                        self.assertEqual((p.byte(P + 107), p.byte(P + 86), p.byte(P + 48)),
                                         (60 - moves, max(0, 24 - t), 1))
                        self.assertIn(0x818275, pcs)
                        self.assertEqual(0x81827D in pcs, not 1 <= v <= release)
                        self.assertEqual(0x81828B in pcs, t <= 24)
                        self.assertEqual(0x82E54A in pcs, v == 0)
                        self.assertEqual(0x849FAD in pcs, v == release)
                        self.assertEqual(0x818B43 in pcs, 1 <= v <= release)
                        self.assertEqual(p.requests, [0x82E58E] if 0 < v < release and v % 4 == 0 else [])
                        self.assertEqual(p.byte(P + 39) & 127, 14 + min(amount, max(0, v)//4))
                        self.assertEqual(pose(p), cell(False, moves))
                        self.assertEqual(position(p), (166*256 - moves*376, 111*256))


if __name__ == "__main__":
    unittest.main()
