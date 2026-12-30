"""B141. Mounted Hotareeca controls at touchdown and at wait release."""
from copy import deepcopy
import os
import unittest

import annotated_routines as asm
from test_x3_frog_room import BODY, RIGHT, foreground, markers, place, room, visit
from test_x3_vehicle_controls import JUMP, UP, VEHICLE, position


def board(base, event, mounted=True):
    p = room(base, mounted)
    visit(p, 255, 0)
    place(p, BODY, event)
    return p


def advance(p, t, press, exit_at=-1, duration=0):
    if t == 12:
        # The isolated scatter control in test_x3_frog_room establishes this boundary.
        p.put(0x40, 0)
    buttons = RIGHT if t >= press >= 0 else 0
    if exit_at >= 0 and exit_at <= t < exit_at + duration:
        buttons |= UP | JUMP
    visit(p, t, buttons)


def motion(p):
    """Player and vehicle coordinates followed by chassis speed, 1/256 px, Y down."""
    return (256 * p.word(0x09DD) + p.byte(0x09DC), 256 * p.word(0x09E0) + p.byte(0x09DF),
            *position(p), (p.word(0x0CE2) ^ 32768) - 32768, 32768 - (p.word(0x0CE4) ^ 32768))


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires X3 USA")
class FrogRoomExit(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        image = asm.load_game("X3")
        cls.start = board(foreground(image, 4, 4), markers(image, 4)[96])

    def test_floor_is_reached_before_support_is_latched(self):
        p = deepcopy(self.start)
        for t in range(80):
            advance(p, t, 13)
            if t == 77:
                at_height = deepcopy(p)
                self.assertEqual(motion(p), (4476 * 256, 1439 * 256, 4476 * 256 + 40, 1439 * 256, 376, 800))
                self.assertEqual(p.byte(VEHICLE + 43) & 4, 0)
            elif t == 78:
                self.assertEqual(motion(p), (4477 * 256, 1439 * 256, 4477 * 256 + 160, 1439 * 256 + 64, 376, 832))
                self.assertEqual(p.byte(VEHICLE + 43) & 4, 4)
                self.assertEqual(p.word(VEHICLE + 2), 0x0420)
                self.assertIn(0x0399AB, p.trace)
            elif t == 79:
                self.assertEqual(p.word(VEHICLE + 2), 10)
                self.assertIn(0x039997, p.trace)
        # One earlier lower contact, all other state carried from 77.
        p = at_height
        p.put(VEHICLE + 43, p.byte(VEHICLE + 43) | 4)
        advance(p, 78, 13)
        self.assertEqual(p.word(VEHICLE + 2), 10)
        self.assertNotIn(0x0399AB, p.trace)
        self.assertEqual(motion(p), (4476 * 256, 1439 * 256, 4476 * 256 + 40, 1439 * 256, 376, 800))

    def test_hop_windup_and_first_moving_visit_treat_the_same_chord_differently(self):
        p = deepcopy(self.start)
        for t in range(27):
            advance(p, t, 13, 24, 1)
            if t == 24:
                self.assertIn(0x03994B, p.trace)
                self.assertNotIn(0x03996C, p.trace)
                self.assertEqual(p.word(VEHICLE + 2), 0x0220)
        for duration in (1, 2):
            q = deepcopy(p)
            advance(q, 27, 13, 27, duration)
            self.assertEqual([pc for pc in q.trace if pc in (0x03994C, 0x03996C, 0x039973)],
                             [0x03994C, 0x03996C, 0x039973])
            self.assertEqual((q.word(VEHICLE + 2), q.word(0x09DA)), (22, 0x041E))
            advance(q, 28, 13, 27, duration)
            self.assertEqual([pc for pc in q.trace if pc in (0x03A1E3, 0x03A227, 0x04845C)],
                             [0x03A1E3, 0x03A227, 0x04845C])
            self.assertEqual((q.byte(0x0CD3) & 64, q.byte(0x0A46)), (0, 128))
            self.assertEqual((q.word(0x09DA), q.word(0x09DD), q.word(0x09E0), q.word(0x09F4)),
                             (0x0204, 4402, 1439, 0) if duration == 1 else (0x0206, 4404, 1433, 0x0513))

    def test_release_checks_the_post_player_action_on_visit_84(self):
        p = deepcopy(self.start)
        for t in range(83):
            advance(p, t, -1)
        for chord in (83, 84):
            for duration in (1, 2):
                q = deepcopy(p)
                for t in range(83, 88):
                    advance(q, t, -1, chord, duration)
                    if t == chord:
                        self.assertEqual((q.word(0x09DA), q.word(VEHICLE + 2)), (0x041E, 22))
                    if t == 84:
                        self.assertEqual((q.word(BODY + 8), q.byte(BODY + 2)), (1392, 6))
                        self.assertIn(0x04D1EF, q.trace)
                        self.assertEqual(0x04D1F6 in q.trace, chord == 83)
                        self.assertEqual(0x04D208 in q.trace, chord == 84)
                        self.assertEqual(q.byte(0x0A7B), 128 if chord == 84 else 0)
                    if t == chord + 1:
                        self.assertIn(0x03A1E3, q.trace)
                        self.assertEqual(q.byte(0x0CD3) & 64, 0)
                        self.assertEqual((q.word(0x09DA), q.word(0x09E0), q.word(0x09F4)),
                                         (0x020A, 1439, 0) if duration == 1 else (0x0206, 1433, 0x0513))
                    self.assertEqual(q.byte(0x0A46), 128 if t < 84 or chord == 83 else 0)
