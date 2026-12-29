"""Run both Sonic Slicer dispatchers with X2's real weapon and effect passes."""

import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
from native_probe import M, X
from test_x2_bank01_special import SHOT, projectile, update


def tick(p):
    p.p |= M | X
    p.x &= 255
    p.y &= 255
    update(p, scheduler=True)


def signed(value):
    return (value + 0x8000) % 65536 - 0x8000


def motion(p, addr=SHOT):
    return (signed(p.word(addr + 5)) * 256 + p.byte(addr + 4),
            signed(p.word(addr + 8)) * 256 + p.byte(addr + 7),
            signed(p.word(addr + 26)), -signed(p.word(addr + 28)))


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to X2 USA")
class SonicSlicerTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")

    def test_split_precedes_motion_and_effects_follow_distinct_history_entries(self):
        p = projectile(self.image, 11)
        near, far = 0x0B68, 0x0B48
        for t in range(113):
            tick(p)
            if t == 0:
                self.assertEqual([p.word(0x7FB800 + i * 2) for i in range(64)], [0x7F00] * 64)
                self.assertEqual([p.byte(a + 11) for a in (near, far)], [0, 1])
                self.assertEqual([p.byte(a + 23) for a in (near, far)], [0x88, 0x8C])
            if t == 24:
                self.assertEqual((p.byte(SHOT + 15), p.byte(SHOT + 64)), (128, 0))
            if t == 25:
                self.assertEqual(motion(p), (32000, 24064, 768, 128))
                self.assertEqual(motion(p, SHOT + 64), (32000, 24064, 896, 128))
                self.assertEqual((p.byte(0x1F64), p.byte(0xA0D), p.byte(0xA3F)), (3, 3, 2))
            if t == 26:
                self.assertEqual(motion(p), (32768, 24188, 768, 124))
                self.assertEqual(motion(p, SHOT + 64), (32896, 24184, 896, 120))
            if t in (28, 29, 32, 33):
                for delay, obj in ((29, near), (33, far)):
                    if t == delay - 1:
                        self.assertEqual(p.word(obj + 5), 0x7F00)
                    if t == delay:
                        self.assertEqual((p.word(obj + 5), p.word(obj + 8)), (128, 94))
            if t in (80, 81, 82):
                self.assertEqual(motion(p), (74240, 24944, 768, -92))
                self.assertEqual(p.byte(SHOT + 1), 2 if t == 80 else 10)
                if t == 82:
                    self.assertEqual((p.byte(SHOT + 55), p.word(0x7FB800 + 92)), (30, 65535))
            if t in (111, 112):
                self.assertEqual((p.byte(SHOT), p.byte(0x1F64), p.byte(0xA0D)),
                                 (1, 1, 2) if t == 111 else (0, 0, 0))

    def test_contacts_are_consumed_on_the_next_visit_in_side_then_vertical_order(self):
        p = projectile(self.image, 11)
        for t in range(42):
            if t in (34, 36, 38, 40):
                p.put(SHOT + 43, {34: 1, 36: 4, 38: 8, 40: 6}[t])
            tick(p)
            if t == 34:
                self.assertEqual(motion(p), (37376, 25036, -768, 92))
                spark = 0x0BC8
                self.assertEqual((p.word(spark + 5), p.word(spark + 8), p.byte(spark + 22),
                                  p.byte(spark + 23), p.byte(spark + 19)), (149, 97, 0x41, 0x90, 3))
            if t == 36:
                self.assertEqual(motion(p), (35840, 25076, -768, -48))
            if t == 38:
                self.assertEqual(motion(p), (34304, 25046, -768, 22))
            if t == 40:
                self.assertEqual(motion(p), (33536, 25064, 768, 18))
                self.assertEqual((p.byte(SHOT + 1), p.byte(SHOT + 2)), (10, 0))

    def test_full_small_pool_and_a_single_effect_slot_do_not_prevent_launch(self):
        for free in (0, 1):
            p = projectile(self.image, 11)
            for i in range(free, 12):
                p.put(0x0B48 + 32 * i, 1)
            p.put(0x1F64, 5)
            update(p)
            self.assertEqual((p.word(SHOT + 57), p.byte(0x1F64)), (0xB880, 7))
            self.assertEqual((p.byte(0x0B52), p.byte(0x0B53)), (2, 1) if free else (0, 0))

    def test_charged_fan_bends_above_the_camera_and_retires_only_below_it(self):
        p = projectile(self.image, 20)
        for t in range(88):
            tick(p)
            if t == 11:
                self.assertEqual(p.byte(0xA55), 5)
                self.assertEqual([p.byte(SHOT + i * 64 + 11) for i in range(5)], [0, 4, 3, 2, 1])
                self.assertEqual([motion(p, SHOT + i * 64)[2:] for i in range(5)],
                                 [(0, -2304), (-787, -2165), (787, -2165), (-400, -2269), (400, -2269)])
            if t == 12:
                self.assertEqual(motion(p, SHOT + 64), (31213, 21974, -787, -2090))
            if t == 40:
                self.assertEqual(motion(p), (32000, -7952, 0, 16))
                self.assertEqual((p.byte(SHOT + 2), p.byte(SHOT + 14)), (4, 0))
            if t == 64:
                self.assertEqual(motion(p), (32000, 20720, 0, 1808))
            if t == 86:
                self.assertEqual((p.byte(SHOT + 1), p.byte(0xA55)), (10, 3))
        self.assertEqual((p.byte(SHOT), p.byte(0xA55), p.byte(0xA0D)), (0, 0, 0))

    def test_hit_replaces_the_box_and_alternates_scan_only_for_the_charged_form(self):
        for actor in (11, 20):
            p = projectile(self.image, actor, right=False)
            for t in range(47):
                if t == 28:
                    p.put(SHOT + 1, 6)
                tick(p)
                if 28 <= t <= 30:
                    self.assertEqual(p.word(SHOT + 32), 0xB77A if actor == 11 else 0xB9F5)
                    self.assertEqual(p.byte(SHOT + 48), 8 if actor == 11 else t & 1)
                if t == 45 and actor == 20:
                    self.assertEqual((p.byte(SHOT + 1), p.byte(SHOT + 48)), (10, 10))
            self.assertEqual(p.byte(SHOT), int(actor == 11))


if __name__ == "__main__":
    unittest.main()
