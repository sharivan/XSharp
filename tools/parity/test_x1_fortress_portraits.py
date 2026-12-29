"""Fortress X1, $87:ACD5 through ADCC, with controlled text cues.

The controller can remain allocated without submitting a face. Observe
the submission request independently of display transfer or image output.
"""
from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
from test_x1_bank83_riders import ACTOR, actor, visit
from test_x1_capsule_release import admit


@unittest.skipUnless(os.environ.get('XSHARP_TEST_ROM_X1'), 'Requires the approved X1 USA image')
class FortressPortraits(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.room = admit(load_game('X1'), (), 0)

    def prepare(self, variant):
        p = deepcopy(self.room)
        actor(p, ACTOR, 0x3C, 25, 37)
        p.put(ACTOR + 11, variant)
        self.assertEqual((0, False), self.advance(p, 0))
        self.assertEqual((25, 37), (p.byte(ACTOR+4), p.byte(ACTOR+7)))
        self.assertEqual((2880 if variant == 6 else 2752, 1384),
                         (p.word(ACTOR+5), p.word(ACTOR+8)))
        return p

    @staticmethod
    def advance(p, cue, mouth=0):
        p.put(0x1F3C, cue)
        p.put(0x1F3D, mouth)
        p.put(0x1F2C, 0)
        visit(p, 0)
        return (p.byte(ACTOR+2) if p.word(ACTOR) else None, 0x8280B4 in p.trace)

    @staticmethod
    def pose(p):
        return p.word(ACTOR+20), p.byte(ACTOR+19), p.byte(ACTOR+23) & 127

    def test_replies_keep_two_different_cue_pairs(self):
        for variant, start, end in ((4, 3, 5), (5, 1, 2)):
            p = self.prepare(variant)
            self.assertEqual((0, False), self.advance(p, start - 1))
            self.assertEqual((1, True), self.advance(p, start))
            self.assertEqual((0xD857, 6, 5), self.pose(p))
            for _ in range(6):
                self.assertEqual((1, True), self.advance(p, 0))
            self.assertEqual((0xD85A, 6, 8), self.pose(p))
            self.assertEqual((1, True), self.advance(p, end + 1, 2))
            self.assertEqual((0xD857, 6, 5), self.pose(p))
            self.assertEqual((None, False), self.advance(p, end, 1))

    def test_prior_hold_byte_selects_the_wounded_reply(self):
        for before, after, cursor, image in ((0, 1, 0xD87D, 10), (2, 1, 0xD885, 11),
                                              (1, 0, 0xD885, 11), (1, 0x81, 0xD885, 11)):
            p = self.prepare(6)
            self.assertEqual((1, True), self.advance(p, 1, before))
            self.assertEqual((0xD885, 10, 9), self.pose(p))
            self.assertEqual((1, True), self.advance(p, 1, after))
            self.assertEqual((cursor, 9, 9), self.pose(p))
            for _ in range(9):
                self.assertEqual((1, True), self.advance(p, 1, after))
            self.assertEqual((cursor + 3, 10, image), self.pose(p))
            self.assertEqual((None, False), self.advance(p, 2, 0))

    def test_last_submission_and_hidden_reentry_of_the_other_speaker(self):
        p = self.prepare(7)
        for cue, phase, submitted in ((1, 2, True), (1, 2, True), (2, 4, True), (2, 4, False),
                                      (5, 4, False), (7, 4, False), (6, 6, True), (0, 6, True)):
            self.assertEqual((phase, submitted), self.advance(p, cue))
            self.assertEqual((0xD848, 8, 4), self.pose(p))
        self.assertEqual((None, False), self.advance(p, 7))


if __name__ == '__main__':
    unittest.main()
