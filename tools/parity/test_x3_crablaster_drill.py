"""P04. X3 USA stationary weapon, Crablaster body, split shell, ring and cleanup controls."""
from copy import deepcopy
from functools import cache
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
from native_x3_frost_post import catfish
from test_x3_bank01_successors import PLAYER, W, _idle


BODY = 0x0D58
CHILDREN = range(0x1318, 0x1518, 64)


def run(p, slot, entry):
    p.d = slot
    p.run(entry, limit=12000)


def initial(image):
    p = _idle(image, 16)
    p._ram.update(catfish(image))
    for a, v in ((0x1E5D, 1782), (0x1E60, 1024), (PLAYER + 5, 1917), (PLAYER + 8, 1167),
                 (BODY + 5, 1952), (BODY + 8, 1168), (PLAYER + 2, 0x0114)):
        p.put(a, v, 2)
    for a, v in ((PLAYER + 17, 64), (PLAYER + 23, 0xBA), (BODY, 1), (BODY + 10, 17),
                 (0x1F1E, 0), (0x1F18, 5)):
        p.put(a, v)
    run(p, BODY, 0x07B68F)
    return p


def frame(p, t):
    # This is a fixed-camera controller experiment. Reset the shared
    # per-pass counters and supply the two clocks without dispatching X.
    for a in (0xA4, 0xE8, 0xE9, 0xEA, 0xEB, 0xEC, 0x09D3):
        p.put(a, 0)
    p.put(0x09CB, t)
    p.put(0x09CC, t)
    if t == 0:
        for a, v in ((W, 1), (W + 10, 14), (W + 4, 168), (PLAYER + 0x35, 1)):
            p.put(a, v)
    if p.byte(W):
        run(p, W, 0x01A9F6)
    for slot in CHILDREN:
        if p.byte(slot) and p.byte(slot + 10) == 9:
            run(p, slot, 0x04F02E)
    if p.byte(BODY):
        run(p, BODY, 0x07B68F)


def body(p):
    return tuple(p.byte(BODY + k) for k in (1, 2, 39, 48, 55, 58))


def ring(p):
    return next(a for a in CHILDREN if p.byte(a) and p.byte(a + 10) == 9 and p.byte(a + 11) == 1)


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires X3 USA")
class DrillReceiver(unittest.TestCase):
    @staticmethod
    @cache
    def projection():
        p = initial(asm.load_game("X3"))
        for t in range(-42, 0):
            frame(p, t)
        prepared = deepcopy(p)
        steps = {}
        for t in range(183):
            frame(p, t)
            if t == 147:
                ring_ready = deepcopy(p)
            steps[t] = (body(p), p.byte(W + 1), p.byte(W + 39), p.byte(W + 48),
                            p.byte(ring(p) + 39) & 127 if t >= 142 else None)

        return prepared, steps, ring_ready

    def test_contact_cooldown_and_shell_threshold(self):
        prepared, _, _ = self.projection()
        self.assertEqual(body(prepared), (2, 4, 12, 0, 6, 0))
        for hp in (12, 7, 6, 4, 2):
            with self.subTest(hp=hp):
                p = deepcopy(prepared)
                p.put(BODY + 39, hp)
                frame(p, 0)
                self.assertEqual((p.word(W + 5), p.word(W + 8)), (1947, 1163))
                self.assertIn(0x07B72D, p.trace)
                if hp == 2:
                    self.assertEqual(body(p), (4, 0, 128, 0, 5, 0))
                    self.assertEqual((p.byte(W + 1), p.byte(W + 48)), (6, 0))
                    self.assertIn(0x07B74F, p.trace)
                    frame(p, 1)
                    self.assertEqual(p.word(BODY), 0)
                    continue
                action = 4 if hp >= 7 else 8
                self.assertEqual(body(p), (10, action, 128 + hp - 2, 16, 5, 0))
                self.assertEqual((p.byte(W + 1), p.byte(W + 48)), (8, 1))
                frame(p, 1)
                self.assertIn(0x07B6F2, p.trace)
                self.assertEqual(0x07B709 in p.trace, hp < 7)
                self.assertEqual(body(p), (10 if hp >= 7 else 2, action, hp - 2, 15 if hp >= 7 else 0, 5, 0))
                self.assertEqual((p.byte(W + 1), p.byte(W + 39), p.byte(W + 48)), (2, 6, 15))

    def test_stationary_camera_keeps_the_last_drill_contact(self):
        _, steps, _ = self.projection()
        self.assertEqual([t for t, row in steps.items() if row[1] == 8], list(range(0, 181, 30)))
        self.assertEqual([steps[t][0][2] & 127 for t in range(0, 181, 30)], [10, 8, 6, 4, 2, 2, 2])
        self.assertEqual([steps[t][2] for t in range(1, 182, 30)], list(range(6, -1, -1)))
        self.assertEqual(steps[90][0], (10, 8, 132, 16, 11, 0))
        self.assertEqual(steps[91][0], (2, 8, 4, 0, 11, 0))
        self.assertEqual(steps[92][0], (2, 6, 4, 0, 4, 1))
        self.assertEqual([steps[t][4] for t in (142, 150, 180)], [8, 6, 4])
        self.assertEqual([steps[t][1] for t in (180, 181, 182)], [8, 10, 0])

    def test_ring_observes_previous_retirement_state(self):
        _, _, ring_ready = self.projection()
        for inactive, retiring in ((False, False), (False, True), (True, False)):
            with self.subTest(inactive=inactive, retiring=retiring):
                p = deepcopy(ring_ready)
                slot = ring(p)
                self.assertEqual(p.word(slot + 62), BODY)
                if inactive:
                    p.put(BODY, 0)
                if retiring:
                    p.put(BODY + 1, 4)
                run(p, slot, 0x04F02E)
                self.assertEqual(0x04F196 in p.trace, inactive or retiring)
                self.assertEqual(0x04F154 in p.trace, not inactive and not retiring)
                self.assertEqual(p.byte(slot + 1), 4 if inactive or retiring else 2)
