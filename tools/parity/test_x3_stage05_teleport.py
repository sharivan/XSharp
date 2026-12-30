"""P04. Catfish READY exit, teleport impulse, prior contact and first charge."""
from copy import deepcopy
import os
import unittest

import annotated_routines as asm
from test_x3_camera_follow import EFFECTIVE, PARAMETERS, REQUEST, SCROLL, STANDARD, put
from test_x3_player_actions import D, available, foreground


SHOT = 0x4000
BOUNDS = (256, 1536, 2560, 2560)


def ready(base):
    """Before the first player dispatch. Empty pools, valid stage, deliberate stale guard."""
    p = deepcopy(base)
    p.d = 0
    put(p, SCROLL, (256, 2560))
    put(p, REQUEST, BOUNDS)
    put(p, EFFECTIVE, BOUNDS)
    put(p, PARAMETERS, STANDARD)
    p.put(0x1E59, 2)
    for address, value in ((0x1FAE, 5), (0x1FD2, 20), (0x1FD4, 0x82), (0x1FD1, 0xDA),
                           (0x1F45, 1), (0x1F4F, 1), (D + 0x27, 20), (D + 0x64, 11),
                           (0x09CB, 99), (0x09CC, 30)):
        p.put(address, value)
    p.put(0x09D6, 0xF1E9, 2)
    return p


def step(p, held=SHOT):
    """Fresh task with the recorded input convention and empty outgoing queues."""
    available(p)
    p.put(0x09CB, p.byte(0x09CB) + 1)
    previous = p.word(D + 0x36)
    p.put(D + 0x38, previous, 2)
    p.put(D + 0x3A, held & ~previous, 2)
    p.put(D + 0x36, held, 2)
    p.run(0x00D957, hooks={0x01802B: lambda _: None, 0x018000: lambda _: None}, limit=28000)


def pose(p):
    return p.byte(D + 0x17) & 127, p.byte(D + 0x13)


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires X3 USA")
class Teleport(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        p = ready(foreground(asm.load_game("X3"), 5, 5))
        cls.states = {}
        cls.before = deepcopy(p)
        for t in range(240, 276):
            step(p)
            cls.states[t] = deepcopy(p)

    def test_guard_reloaded_before_the_two_stationary_visits_end(self):
        p = deepcopy(self.before)
        step(p)
        self.assertEqual([pc for pc in p.trace if pc in (0x0480E9, 0x048180, 0x00E5D7)],
                         [0x0480E9, 0x048180, 0x00E5D7])
        for t in range(240, 271):
            if t > 240:
                step(p)
            self.assertEqual((p.byte(0x09CB), p.byte(0x09CC)), (t - 140, t - 209))
            self.assertEqual(p.byte(D + 0x64), min(18, max(259 - t, 0)))
            self.assertEqual(p.word(D + 2), 0x22 if t == 240 else 0x222 if t <= 261 else 0x422 if t <= 269 else 0)
            self.assertEqual((p.word(D + 5), p.word(D + 8)), (384, min(2719, 2560 + 8 * max(0, t - 241))))
            self.assertEqual((p.word(D + 26), p.word(D + 28)), (0, 0 if t == 240 else 0xF800))
            self.assertEqual(0x04921A in p.trace, 242 <= t <= 259)
            self.assertEqual(0x04B597 in p.trace, t >= 259)
            self.assertEqual(0x04C61E in p.trace, t >= 261)
            self.assertEqual(bool(p.byte(D + 43) & 4), t >= 261)
            self.assertEqual(bool(p.byte(D + 94) & 4), t >= 262)
            self.assertEqual(p.byte(D + 0x7D), int(t < 270))
        self.assertEqual(self.states[271].word(D + 28), 0)
        self.assertIn(0x0482F4, self.states[271].trace)

    def test_floor_delay_changes_contact_and_the_following_request(self):
        for delay, contact, y in ((4, 261, 2719), (5, 262, 2719), (6, 263, 2735)):
            p = deepcopy(self.states[257])
            p.put(D + 0x64, delay)
            for t in range(258, contact + 2):
                step(p)
                self.assertEqual(0x04C0F7 in p.trace, t >= contact)
                self.assertEqual(0x049224 in p.trace, t == contact + 1)
                self.assertEqual(p.word(D + 2), 0x222 if t <= contact else 0x422)
                self.assertEqual(p.word(D + 8), y if t >= contact else 2560 + 8 * (t - 241))

    def test_prior_contact_cancels_the_remaining_guard(self):
        p = deepcopy(self.states[257])
        p.put(D + 43, 4)
        step(p)
        self.assertEqual([pc for pc in p.trace if pc in (0x04921A, 0x049226, 0x04B597)],
                         [0x04921A, 0x049226, 0x04B597])
        self.assertEqual((p.byte(D + 0x64), p.word(D + 2), pose(p)), (0, 0x422, (61, 2)))

    def test_completion_marker_and_deferred_top_read(self):
        self.assertEqual([pose(self.states[t]) for t in range(261, 273)],
                         [(60, 255), (61, 2), (61, 1), (66, 1), (65, 1), (64, 1), (63, 1),
                          (62, 1), (0, 255), (0, 255), (0, 80), (0, 80)])
        for bit in (0, 128):
            p = deepcopy(self.states[268])
            p.put(D + 0xC3, bit | 3)
            for a in (0x1E6A, 0x1E78):
                p.put(a, 2544, 2)
            step(p)
            self.assertIn(0x049248, p.trace)
            self.assertEqual((p.byte(D + 15) & 128, p.byte(D + 0xC3)), (128, bit | 3))
            step(p)
            self.assertEqual(p.byte(D + 0xC3), 3)
            self.assertEqual(0x04923C in p.trace, bool(bit))
            self.assertEqual(0x00E5F9 in p.trace, not bit)
            self.assertEqual((p.word(0x1E6A), p.word(0x1E78)), (2544 if bit else 2560,) * 2)
            self.assertIn(0x04A81C, p.trace)

    def test_first_shot_requires_a_new_edge_after_the_idle_initializer(self):
        self.assertEqual([self.states[t].word(0x0A2F) for t in range(269, 274)], [0, 0, 512, 513, 514])
        self.assertEqual([self.states[t].byte(D + 80) for t in range(269, 274)], [0, 0, 0, 255, 255])
        for first in (269, 270, 271, 272):
            p = deepcopy(self.states[268])
            p.put(D + 0x36, 0, 2)
            for t in range(269, 273):
                step(p, SHOT if t >= first else 0)
            self.assertEqual(p.byte(0x10D8), int(first == 272))
            self.assertEqual(p.byte(0x10E2), 0)
            self.assertEqual(pose(p), (49, 4) if first == 272 else (0, 80))
            self.assertEqual(p.byte(D + 80), 15 if first == 272 else 255)
