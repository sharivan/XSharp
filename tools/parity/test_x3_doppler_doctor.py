"""R43–46 / B190–193. Stage 12 final panel and both $48 markers.

Admit the actors from moving columns, then supply an approach at the panel.
Keep the ordinary scene and moving scan in order, with synthetic palette
sentinels, fresh output queues and command transfers suppressed.
"""
from copy import deepcopy
import os
import unittest

import annotated_routines as asm
from test_x3_bank01_pickups import foreground
from test_x3_camera_follow import EFFECTIVE, PARAMETERS, PREVIOUS, REQUEST, SCROLL, STANDARD, put, words
from test_x3_doppler_gate import BODY, prepare, scan
from test_x3_player_actions import D, available, player


PANEL = 0x1518
STAGING = 0x7EFB0B
DOOR = 0x7EFB10
DOCTOR = 0x7EFB1A


def approach(image, mask, gate, *, early=False):
    base = foreground(image, 12, 12)
    base.run(0x00DD75, limit=65000)
    p = player(image, stage=12, x=2538, y=1084, action=0, base=base)
    prepare(p)
    p.put(0x1FDA, mask)
    p.put(0x1F5F, gate)
    p.put(0x1FB5, 2)
    scan(p, 2240)
    scan(p, 2272)
    if early:
        scan(p, 2432)
    p.put(0x1E58, 0)
    p.put(0x1E59, 2)
    for a in (SCROLL, PREVIOUS):
        put(p, a, (2304, 1024))
    put(p, PARAMETERS, STANDARD)
    for a in (REQUEST, EFFECTIVE):
        put(p, a, (2048, 2304, 1024, 1024))
    p.put(0x03A0, 0x1337, 2)
    p.put(0x0480, 0x2337, 2)
    return p


def step(p, t):
    available(p)
    p.put(0x09CB, t)
    p.put(0x09CC, t)
    p.put(0x1F38, 0)
    p.run(0x00D957, limit=45000)
    scene = set(p.trace)
    p.d = 0
    p.run(0x00DE3A, limit=25000)
    return scene


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires the X3 USA image")
class DoctorAdmission(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X3")

    def test_bit_zero_denies_the_final_panel_after_the_first_marker_sets_bit_seven(self):
        for mask in (127, 255):
            p = approach(self.image, mask, 1)
            self.assertIn(0x13D5D1, step(p, 0))
            for t in (1, 2):
                trace = step(p, t)
                self.assertIn(0x01E0B3, trace)
                self.assertNotIn(0x01E0E8, trace)
                self.assertEqual((p.word(PANEL), p.byte(0x1F5F), p.byte(DOCTOR)), (0x0201, 0x81, 0))

    def cross(self, mask, *, early=False):
        p = approach(self.image, mask, 0, early=early)
        self.assertEqual(words(p, (BODY + 10, BODY + 5, BODY + 8, BODY + 12)), (0x0148, 2512, 1088, 0xFB0B))
        self.assertEqual(words(p, (PANEL + 10, PANEL + 5, PANEL + 8)), (0x8707, 2552, 1079))
        result = []
        for t in range(255):
            if t == 254 and not early:
                busy = deepcopy(p)
                busy.put(0x40, 1)
                trace = step(busy, t)
                self.assertIn(0x13D633, trace)
                self.assertEqual((busy.byte(BODY + 2), busy.word(0x1F1F)), (2, 0))
            trace = step(p, t)
            marker = early or t >= 106
            self.assertEqual((p.byte(STAGING), p.byte(DOOR), p.byte(DOCTOR)), (1, 1, int(marker)), t)
            self.assertEqual((p.byte(0x1FDA), p.byte(0x1F5F)), (mask, 128), t)
            self.assertEqual(p.byte(0x1F27), int(1 <= t < 253))
            self.assertEqual(0x02D8A7 in p.trace, t == 106 and not early)
            self.assertEqual(p.word(0x1F1F), BODY if t == 254 and not early else 0)
            if t == 0:
                self.assertIn(0x13D5D1, trace)
                self.assertEqual((p.byte(BODY + 2), p.word(0x7FC9E0), p.word(0x03A0)), (1, 0x1337, 0))
                if early:
                    self.assertEqual((p.word(BODY + 0x40 + 10), p.byte(BODY + 0x40 + 2)), (0x48, 2))
            if t == 1:
                self.assertTrue({0x01E0F1, 0x04D394} <= trace)
                self.assertEqual((p.word(BODY), p.word(BODY + 0x40), p.word(PANEL)), (0, 0, 0x04FF))
            if t == 53:
                self.assertEqual((p.word(PANEL), p.word(0x1E70), p.word(D + 26)), (0x06FF, 2560, 116))
            if t in (105, 106, 170, 171):
                self.assertEqual(p.word(0x1E5D), {105: 2431, 106: 2433, 170: 2560, 171: 2560}[t])
            if 106 <= t < 253 and not early:
                self.assertEqual(words(p, (BODY, BODY + 2, BODY + 10, BODY + 12)), (1, 0, 0x48, 0xFB1A))
            if t == 171:
                self.assertIn(0x01E1D2, trace)
                self.assertEqual((p.word(PANEL), p.byte(0x0A7B)), (0x08FF, 0x9E))
            if t == 253:
                self.assertEqual(p.word(PANEL), 0)
                if not early:
                    self.assertIn(0x13D61D, trace)
                    self.assertEqual((p.byte(BODY + 2), p.byte(0x1F57)), (2, 30))
            result.append((p.word(0x1E5D), p.word(PANEL), p.word(D + 2), p.word(D + 5), p.word(D + 8),
                           p.word(BODY), p.word(BODY + 2), p.word(0x1F1F)))
        if early:
            self.assertFalse(any(p.byte(a) for a in range(BODY, 0x10D8, 0x40)))
            self.assertEqual(p.word(0x0480), 0x2337)
        else:
            self.assertIn(0x13D660, trace)
            self.assertEqual(words(p, (BODY + 5, BODY + 8, BODY + 32)), (2768, 1192, 0xEA6F))
            self.assertEqual((p.byte(BODY + 2), p.byte(0x1F57), p.word(0x7FCAC0), p.word(0x0480)),
                             (4, 0, 0x2337, 0))
        return result

    def test_clear_latch_admits_the_body_with_either_mask(self):
        self.assertEqual(self.cross(127), self.cross(255))

    def test_premature_body_admission_consumes_the_marker_before_the_enemy_clear(self):
        self.cross(127, early=True)


if __name__ == "__main__":
    unittest.main()
