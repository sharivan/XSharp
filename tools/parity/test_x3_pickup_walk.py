"""B99. Resume a walk from the ordinary recovery action on every tick of both rows."""
from copy import deepcopy
import os
import unittest

import annotated_routines as asm
from native_probe import Probe


PLAYER = 0x09D8
ITEM = 0x1518


def walk(p, pad=2, support=4):
    """Enter at the pending-action consumer. Supply directions and contact bits."""
    p.d = PLAYER
    p.put(PLAYER + 0x37, pad)
    p.put(PLAYER + 0x5E, support)
    p.run(0x048213, stop=(0x048244,), limit=5000)


def cycle(image, firing):
    """One complete walk period. Copy the CPU before branching into an item hold."""
    p = Probe(image, db=6, d=PLAYER)
    for a, v in ((0x1FAE, 5), (0x09DA, 4), (0x09FF, 14), (0x1FD2, 22),
                 (0x0A47, 0 if firing else 0x50), (0x0A28, 31 if firing else 255)):
        p.put(a, v)
    p.put(0x09DD, 512, 2)
    p.put(0x09E0, 192, 2)
    for t in range(1, 29 if firing else 27):
        walk(p)
        yield t, p


def contact(prior, amount):
    p = deepcopy(prior)
    p.d = ITEM
    for a, v in ((ITEM, 1), (ITEM + 1, 2), (ITEM + 2, 6), (ITEM + 10, 2), (ITEM + 11, 2 if amount == 2 else 0)):
        p.put(a, v)
    p.run(0x01D820)
    return p


def pose(p):
    return p.byte(0x09EF) & 127, p.byte(0x09EB)


def position(p):
    return p.word(0x09DD) * 256 + p.byte(0x09DC)


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires X3 USA")
class PickupWalk(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X3")

    def recover(self, prior, amount):
        p = contact(prior, amount)
        self.assertIn(0x04D0E8, p.trace)
        self.assertEqual((p.byte(0x0A7B), p.byte(0x0A42), p.byte(0x0A46)), (0x98, 4, 1))
        for i in range(1, 4 * amount + 2):
            walk(p)
            self.assertIn(0x049364, p.trace)
            self.assertEqual(p.word(0x09DA), 0x0018)
            p.d = ITEM
            p.run(0x01D820)
            release = i == 4 * amount + 1
            self.assertEqual(0x04D130 in p.trace, release)
            self.assertEqual((p.byte(0x09FF) & 127, p.byte(0x0A46)), (14 + i // 4, int(not release)))
            self.assertEqual((position(p), pose(p), p.word(0x09EC), p.byte(0x0A28)),
                             (position(prior), pose(prior), prior.word(0x09EC), prior.byte(0x0A28)))
        self.assertIn(0x04D15C, p.trace)
        self.assertEqual((p.byte(0x0A7B), p.byte(0x0A7D) & 128), (0x84, 0))
        return p

    def test_each_tick_of_neutral_and_firing_walk_for_each_pickup_size(self):
        for firing, length in ((False, 26), (True, 28)):
            seen = set()
            for t, prior in cycle(self.image, firing):
                seen.add(pose(prior))
                for amount in (2, 8):
                    tag = firing, t, amount
                    p = self.recover(prior, amount)
                    walk(p)
                    path = (0x04B900, 0x0483EC, 0x0483FE, 0x048447, 0x048458)
                    self.assertEqual(tuple(pc for pc in p.trace if pc in path), path, tag)
                    self.assertNotIn(0x048238, p.trace)
                    self.assertEqual((p.d, p.db, p.m, p.ix), (PLAYER, 6, 8, 8))
                    self.assertEqual((p.word(0x09DA), p.byte(0x0A7B)), (0x0204, 0), tag)
                    self.assertEqual(position(p) - position(prior), -376, tag)
                    self.assertEqual(pose(p), (13, 2) if firing else (3, 1), tag)
                    self.assertEqual(p.word(0x09EC), 0xCF88 if firing else 0xCEE3, tag)
                    self.assertEqual(p.byte(0x0A28), 30 - t if firing else 255, tag)
            self.assertEqual(len(seen), length)

    def test_first_free_visit_installs_the_row_before_input_and_floor_tests(self):
        for firing in (False, True):
            prior = next(p for t, p in cycle(self.image, firing) if t == 19)
            before = self.recover(prior, 2)
            for pad, support, branch, action, dx, resume in (
                (1, 4, 0x048444, 0x0204, 376, 0),    # Reverse.
                (0, 4, 0x048441, 0, 0, 10),          # Release.
                (2, 6, 0x04842C, 0, 0, 0),           # Matching wall.
                (2, 0, 0x048435, 8, 0, 0),           # Lost floor.
            ):
                p = deepcopy(before)
                walk(p, pad, support)
                self.assertLess(p.trace.index(0x0483FE), p.trace.index(branch))
                self.assertEqual(0x048458 in p.trace, bool(dx))
                self.assertEqual((p.word(0x09DA), p.byte(0x0A27)), (action, resume))
                self.assertEqual(position(p) - position(prior), dx)
                self.assertEqual(pose(p), (13 if firing else 3, 2 + int(firing) - int(bool(dx))))
                self.assertEqual(p.byte(0x0A28), 12 - int(bool(dx)) if firing else 255)
