"""Optional X2 USA dispatcher checks for the stage 0B hull and its attacks."""

import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
import native_layouts as layouts
from native_probe import M, X
from test_x2_boss_exceptions import BODY, LEFT, RIGHT, SMALL, agile_setup, actor_call


def stage(image):
    p = agile_setup(image, (4, 4), hp=24, dx=96)
    spec = layouts.GAMES["X2"]
    row = layouts.pointer_rows(image, spec)[11]
    p.put(0x09C2, row[4], 3)
    for back in (False, True):
        layer = layouts.read_layer(layouts.Footprint(image), spec, row, back, descriptors=False)
        p.put(0x09C8 if back else 0x09C5, row[8 if back else 3], 3)
        for i, value in enumerate(layer.layout.grid):
            y, x = divmod(i, layer.layout.width)
            p.put((0x7EEC00 if back else 0x7EE800) + 32 * y + x, value)
        for i, value in enumerate(layer.expanded()):
            p.put((0x7EA600 if back else spec.map_base) + i, value)
    for address in (0x1E60, 0x1E78, 0x1E7E):
        p.put(address, 3072, 2)
    p.put(0x9DD, 3200, 2)
    p.put(0x9E0, 3260, 2)
    p.put(0x9FF, 32)
    for base in range(0xB18, 0xD18, 64):
        p.put(base, 0)
    return p


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class AgileFlyer(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")

    def test_charge_reversal_and_return_on_the_stage_foreground(self):
        p = stage(self.image)
        p.put(BODY + 2, 10)
        expected = {
            16: (4, 3192, 0, 512), 17: (4, 3194, 32, 544),
            40: (6, 3271, 0, -1024), 50: (6, 3237, 224, -704)
        }
        for tick in range(88):
            actor_call(p, BODY)
            if tick in expected:
                step, x, fraction, speed = expected[tick]
                self.assertEqual((p.byte(BODY + 3), p.word(BODY + 5), p.byte(BODY + 4), p.word(BODY + 26)),
                                 (step, x, fraction, speed & 65535))
            self.assertEqual((p.byte(BODY + 2), p.byte(BODY + 40)), (10, 0) if tick < 87 else (4, 30))

    def test_extension_then_jitter_and_landing_each_submit_one_patch(self):
        p = stage(self.image)
        for index, d in enumerate((LEFT, RIGHT)):
            p.put(0x1F53 + index, 2)
            p.put(d + 2, 0)
        for tick in range(21):
            actor_call(p, LEFT)
            actor_call(p, RIGHT)
            self.assertEqual((p.byte(0x1F53), p.byte(0x1F54)),
                             (2 if tick < 16 else 4, 2 if tick < 20 else 4))
        self.assertEqual((p.word(LEFT + 5), p.word(RIGHT + 5)), (3096, 3304))
        self.assertEqual((p.byte(0x1322), p.byte(0x1362)), (0x2A, 0x2A))
        p.put(0x1F53, 0x0606, 2)
        for tick in range(57):
            for d, selector in ((LEFT, 3), (RIGHT, 4)):
                actor_call(p, d)
                self.assertEqual(p.byte(d + 0x35), selector)
                self.assertEqual(p.trace.count(0x2AA811), int(tick == 56))
                if tick in (1, 29, 30, 31, 56):
                    self.assertEqual(p.word(d + 8), {1: 3116, 29: 3117, 30: 3115, 31: 3117, 56: 3255}[tick])
        self.assertEqual(p.word(0x1F53), 0)
        self.assertEqual((p.byte(LEFT + 7), p.byte(RIGHT + 7)), (64, 64))

    def test_lower_splits_turn_on_support_and_leave_at_the_gap(self):
        p = stage(self.image)
        d = 0x1318
        for mirrored, start, end in [(0, 3098, 3178), (64, 3302, 3221)]:
            for i in range(64):
                p.put(d + i, 0)
            p.put(d, 1)
            p.put(d + 10, 0x042A, 2)
            p.put(d + 17, mirrored + 2)
            p.put(d + 22, 0x81)
            p.put(d + 5, 3308 if mirrored else 3092, 2)
            p.put(d + 8, 3115, 2)
            for tick in range(63):
                actor_call(p, d, 0x29CD6B)
                if tick == 0:
                    self.assertEqual(p.word(d + 5), start)
                self.assertEqual(p.byte(d + 2), 0 if tick < 39 else 2)
                self.assertEqual(p.byte(d + 1), 2 if tick < 62 else 4)
            self.assertEqual((p.word(d + 5), p.byte(d + 4), p.word(d + 8), p.byte(d + 7)), (end, 128, 3254, 128))

    def test_only_tagged_projectiles_release_the_waiting_receiver(self):
        for route, finish in enumerate((20, 22, 20, 22, 22, 24, 22, 24)):
            for tagged in (False, True):
                p = agile_setup(self.image, hp=24, dx=96)
                d = 0x1318
                p.put(0x1F57, 1)
                p.put(d, 1)
                p.put(d + 10, 0x62A, 2)
                p.put(d + 22, 0x81)
                p.put(d + 55, route | (128 if tagged else 0))
                for tick in range(finish + 1):
                    actor_call(p, d, 0x29CE33)
                    self.assertEqual(p.byte(0x1F57), 0 if tagged and tick == finish else 1)
                if tagged:
                    self.assertEqual((p.word(0x1F58), p.word(0x1F5A), p.word(0x1F5C)),
                                     (p.word(d + 56), 3168 + (route & 3) * 16, 1024 if route < 4 else 64512))

    def test_satellite_flight_and_three_portions_per_scale_step(self):
        p = agile_setup(self.image, hp=24, dx=96)
        d = BODY + 192
        p.d = d
        p.put(d, 1)
        p.put(d + 10, 0x5D)
        # Exercise the CPU's math, motion, cycle and control flow. This is
        # an empty-contact run. Hardware Cx4 submissions and DMA are outside it.
        hooks = {key: lambda cpu: None for key in (0x7E2689, 0x7E2680, 0x08E39B, 0x08E303, 0x08D752, 0x08D79A)}
        expected = {
            5: (0, 3112, 3168, 0x5000), 8: (0, 3123, 3168, 0x4800),
            29: (2, 3189, 3168, 0x1000), 36: (4, 3206, 3168, 0xE00),
            45: (6, 3232, 3173, 0xA00), 70: (6, 3330, 3214, 0xA00)
        }
        for tick in range(71):
            if tick == 5:
                p.put(0x1F57, 0)
                p.put(0x1F58, 3104, 2)
                p.put(0x1F5A, 3168, 2)
                p.put(0x1F5C, 1024, 2)
            p.p |= M | X
            p.run(0x29B5A3, hooks=hooks, limit=2000)
            if tick < 5:
                self.assertEqual(p.byte(0x1F57), int(tick >= 3))
            if tick in expected:
                self.assertEqual((p.byte(d + 3), p.word(d + 5), p.word(d + 8), p.word(d + 55)), expected[tick])

    def test_satellite_burst_releases_on_the_visit_after_its_terminal_pose(self):
        p = agile_setup(self.image, hp=22, dx=96)
        for d in range(SMALL, 0x1D18, 32):
            p.put(d, 0)
        p.put(SMALL, 1)
        p.put(SMALL + 10, 0x2A10, 2)
        p.put(SMALL + 5, 3192, 2)
        p.put(SMALL + 8, 3112, 2)
        p.put(SMALL + 17, 0x3B)
        for frame in [17] * 4 + [18] * 3 + [19] * 2 + [20, 21]:
            actor_call(p, SMALL, 0xD008)
            self.assertEqual((p.byte(SMALL), p.byte(SMALL + 22), p.byte(SMALL + 23) & 127), (1, 0x81, frame))
        actor_call(p, SMALL, 0xD008)
        self.assertEqual(p.byte(SMALL), 0)
