"""P04. Fresh Catfish stage-05 player RAM, camera and moving-column enemies."""
from copy import deepcopy
import os
import unittest

import annotated_routines as asm
from native_x3_catfish_scenes import BEGIN, load_scene, word
from native_x3_frost_post import catfish
from test_x3_camera_follow import EFFECTIVE, PREVIOUS, PUBLISHED, REQUEST, SCROLL, put, words
from test_x3_camera_rectangles import scan
from test_x3_catfish_managed_air import ROOT
from test_x3_stage05_teleport import D, foreground, ready, step


CAMERA = SCROLL + PREVIOUS + PUBLISHED + EFFECTIVE + REQUEST
HEADERS = tuple(slot + offset for slot in range(0x0D18, 0x1318, 64)
                for offset in (0, 1, 2, 10))


def player_differences(p, row):
    return [j for j in range(198) if p.byte(D + j) != row[D + j]]


def update(p, pad):
    step(p, pad)
    scan(p)


@unittest.skipUnless(ROOT and os.environ.get("XSHARP_TEST_ROM_X3"), "Requires X3 USA and Begin")
class BeginEntry(unittest.TestCase):
    def test_from_ready_without_a_wram_snapshot(self):
        scene = load_scene(ROOT, BEGIN)
        image = asm.load_game("X3")
        p = ready(foreground(image, 5, 5))
        p._ram.update(catfish(image))
        for t in range(240, 446):
            b = scene.sample(t)
            if t == 312:
                # Force an unmoving viewport just before the first horizontal clip.
                clipped = deepcopy(p)
                put(clipped, (0x1E5D, 0x1E68, 0x1E70), (256, 256, 256))
                step(clipped, scene.pad(t))
                self.assertEqual((clipped.word(D + 5), word(b, D + 5)), (504, 508))
            update(p, scene.pad(t))
            self.assertEqual(player_differences(p, b), [], t)
            self.assertEqual(words(p, CAMERA), tuple(word(b, k) for k in CAMERA), t)
            self.assertEqual(tuple(p.byte(k) for k in HEADERS), tuple(b[k] for k in HEADERS), t)
            self.assertEqual((p.byte(0x09CB), p.byte(0x09CC)), tuple(b[0x09CB:0x09CD]), t)
            if t in (304, 346):
                slot, actor = (0x0D18, 0x3D) if t == 304 else (0x0D58, 0x11)
                self.assertIn(0x00DE87, p.trace)
                self.assertEqual((p.word(slot), p.byte(slot + 10)), (1, actor))
            if t in (348, 349, 350):
                expected = {348: (8, 2, 2, 1), 349: (8, 8, 2, 1), 350: (8, 0, 1, 0)}
                self.assertEqual(tuple(p.byte(k) for k in (0x10D9, 0x1119, 0x0A0D, 0x0A3B)), expected[t])

        # Both inventory entries are still absent. Test the change at the next command.
        without = deepcopy(p)
        self.assertEqual(scene.pad(446) & 0x10, 0x10)
        update(without, scene.pad(446))
        self.assertEqual(player_differences(without, scene.sample(446)), [0x33, 0x67, 0x82])
        self.assertEqual(without.byte(D + 0x33), 0)
        for a in (0x1FC8, 0x1FCA):
            self.assertEqual(scene.sample(0)[a], 0xDC)
            p.put(a, 0xDC)
        update(p, scene.pad(446))
        self.assertEqual(player_differences(p, scene.sample(446)), [])
        self.assertEqual((p.byte(D + 0x33), p.byte(0x1FC8), p.byte(0x1FCA)), (14, 220, 220))
        # The weapon meter consumes the refresh bit after camera/event work.
        p.d = 0
        p._status(0x20)
        p.run(0x03919F)
        self.assertEqual([pc for pc in p.trace if pc in (0x0391CE, 0x03920F, 0x03925C)],
                         [0x0391CE, 0x03920F, 0x03925C])
        self.assertEqual(p.byte(0x1FC8), 0x5C)
        for k in (0x1F23, 0x1FC8, 0x1FCA):
            self.assertEqual(p.byte(k), scene.sample(446)[k])
