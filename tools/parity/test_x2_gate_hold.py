"""X2 USA. Measure the visit from the first held player call to the item sweep."""

import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from native_probe import Probe
from test_x2_airborne_buster_work import PlayerTrace, cost
from test_x2_boss_exceptions import load_game


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Requires X2 USA")
class GateHoldTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")

    def before(self, *, life=16, face=64, direction=0, ticks=0, cell=None, color=2,
              camera=(0x1C00, 0x2FF), warning=0, lock=8):
        # Construct a stationary player with a fall pending, not a save state.
        p = Probe(self.image, db=6, s=0x136, p=0x36)
        x = 0x9D8
        for offset, value in ((1, 2), (2, 0x18), (0x11, face | 0x22), (0x17, 0x9B),
                              (0x1E, 64), (0x27, life), (0x57, 0x5C), (0x58, 6 if ticks else 0),
                              (0x5A, ticks), (0x5B, 2 if ticks else 0), (0x69, face), (0x6A, lock),
                              (0x6E, 1), (0x73, warning), (0x82, color if ticks else 0),
                              (0xA2, 32), (0xA4, 27), (0xA5, int(cell is not None))):
            p.put(x + offset, value)
        for offset, value in ((5, 0x1C88), (8, 0x329), (0x1C, 0xFF40), (0x20, 0xA153),
                              (0x36, direction), (0x3A, direction)):
            p.put(x + offset, value, 2)
        p.put(0x9C2, 0x16E000, 3)
        p.put(0x1FD1, 16)
        p.put(0x1E5D, camera[0], 2)
        p.put(0x1E60, camera[1], 2)
        for address in range(0x1F25, 0x1F2B):
            p.put(address, 1)
        if cell is not None:
            slot = 0xB48
            p.put(slot, 0x1FF, 2)
            for offset, value in ((10, 1), (15, 128 if cell == 21 else 0), (16, 4), (17, face | 0x24),
                                  (18, 2), (19, 1), (22, 0x70), (23, 128 | cell)):
                p.put(slot + offset, value)
            p.put(slot + 20, 0xD3A5 + cell * 3, 2)

        return p

    def visit(self, **kwargs):
        p = self.before(**kwargs)
        x = 0x9D8
        p.trace = PlayerTrace(p)
        p.run(0xCE75, stop={0xCED7}, limit=5000)
        durations = [cost(*op, end) for op, end in zip(p.trace.operations, p.trace[1:] + [p.pc])]
        points = [p.trace.index(pc) for pc in (0xCE75, 0xCEA4, 0xCEA8, 0xCEAB, 0xCECA)] + [len(durations)]
        parts = [sum(durations[a:b]) for a, b in zip(points, points[1:])]
        self.assertEqual([612, 32, 2156], parts[::2])
        self.assertEqual([0x88, 0x1C, 0x29, 3], [p.byte(i) for i in range(x + 0x22, x + 0x26)])
        self.assertEqual([0x40, 0xFF], [p.byte(x + i) for i in (0x1C, 0x1D)])
        return p, sum(parts)

    def test_unfinished_hatch_submits_before_the_late_player(self):
        for item, foe, ticks, queue, cx, cy, work, visible in (
                (0, 0, 2, 0, 0x1C00, 0x2FF, 23682, True),
                (15, 14, 2, 0, 0x1C00, 0x2FF, 23682, True),
                (3, 2, 2, 0, 0x1C00, 0x2FF, 23886, True),
                (0, 0, 1, 0, 0x1C00, 0x2FF, 24256, True),
                (0, 0, 2, 31, 0x1CA8, 0x317, 23682, True),
                (0, 0, 2, 32, 0x1C00, 0x2FF, 23510, True),
                (0, 0, 2, 0, 0x1CA9, 0x2FF, 23134, False),
                (0, 0, 2, 0, 0x1B68, 0x2FF, 23134, False),
                (0, 0, 2, 0, 0x1C00, 0x318, 23298, False),
                (0, 0, 2, 0, 0x1C00, 0x217, 23298, False)):
            with self.subTest(item=item, foe=foe, camera=(cx, cy), queue=queue, ticks=ticks):
                p = self.before(camera=(cx, cy))
                p.d, p.p = 0x14D8, 0x37
                p.put(0xEB, queue)
                p.put(0x9FA, 0x1C88, 2)
                p.put(0x9FC, 0x329, 2)
                p.put(0xA01, 0x800, 2)
                p.put(0xA07, 8)
                p.put(0xD18 + 64 * foe, 1)
                p.put(0xD22 + 64 * foe, 14)
                if item == 3:
                    # Hidden owners on both sides of the hatch plus a second enemy.
                    for a in (0x1518, 0x1518 + 48 * 5, 0xD18 + 64 * 3):
                        p.put(a, 1)
                door = 0x1518 + 48 * item
                for offset, value in ((0, 0x8FF), (5, 0x1C88), (8, 0x307), (10, 0x8006), (14, 0x81),
                                      (18, 4 | ticks << 8), (20, 0xC948 if ticks == 1 else 0xC94B)):
                    p.put(door + offset, value, 2)
                p.put(door + 23, 0x8E)
                p.trace = PlayerTrace(p)
                p.run(0xCED7, stop={0xCF26}, limit=3500)
                costs = [cost(*op, end) for op, end in zip(p.trace.operations, p.trace[1:] + [p.pc])]
                self.assertEqual(work, sum(costs))
                self.assertEqual(13652, sum(costs[p.trace.index(0xCF1A):p.trace.index(0xCF1E)]))
                self.assertEqual((6, 16, 0, 0), tuple(p.byte(i) for i in range(0xA01, 0xA05)))
                self.assertEqual((1, 0, 0), (p.byte(0x1F28), p.byte(0xA7B), p.byte(0x1F2E)))
                self.assertEqual(129 if visible else 0, p.byte(door + 14))
                self.assertEqual(4 if ticks == 1 else 1, p.byte(door + 19))
                submitted = visible and queue < 32
                self.assertEqual(queue + submitted, p.byte(0xEB))
                if submitted:
                    self.assertEqual(door, p.word(0x7C0 + 2 * queue))

    def test_health_boundary_warning_and_input_timers(self):
        for args, clocks, warning in ((dict(life=2), 16836, 30), (dict(life=4), 16836, 30),
                                      (dict(life=5), 16848, 0), (dict(life=2, face=0), 16856, 30),
                                      (dict(warning=15), 17002, 0), (dict(warning=15, lock=0), 17026, 0),
                                      (dict(life=2, direction=0x4000), 16836, 30),
                                      (dict(life=2, direction=0x100), 17038, 30)):
            with self.subTest(args=args):
                p, work = self.visit(**args)
                self.assertEqual((clocks, warning), (work, p.byte(0xA4B)))
                timings = [2, 20, 2, 12, 1] if args.get("direction") == 0x100 else [0] * 5
                self.assertEqual(timings, [p.byte(i) for i in (0xA57, 0xA58, 0xA2C, 0xA29, 0xA2B)])

    def test_palette_and_particle_have_independent_clocks(self):
        self.assertEqual(22408, self.visit(ticks=1)[1])
        for color in (0, 2, 4, 6):
            for ticks in (1, 2):
                for cell in (0, 19, 20, 21):
                    with self.subTest(color=color, ticks=ticks, cell=cell):
                        p, work = self.visit(ticks=ticks, cell=cell, color=color)
                        self.assertEqual((19662 if ticks == 2 else 25162 + (2 if color in (0, 4) else 0))
                                         + (108 if cell == 21 else 0), work)
                        self.assertEqual((3 - ticks, color if ticks == 2 else color ^ 2, 2 - ticks),
                                         (p.byte(0xA32), p.byte(0xA5A), p.byte(0xA2)))
                        self.assertEqual((1, 0x48, 0x0B), (p.byte(0xEA), p.byte(0x780), p.byte(0x781)))
                        self.assertEqual((128 if cell == 20 else 0, 128 | (cell + 1) % 22),
                                         (p.byte(0xB57), p.byte(0xB5F)))

    def test_camera_culling_preserves_animation(self):
        for camera, clocks in (((0x1500, 0x2FF), 24614), ((0x1C00, 0x600), 24778)):
            p, work = self.visit(ticks=1, cell=20, camera=camera)
            self.assertEqual((clocks, 0, 149), (work, p.byte(0xEA), p.byte(0xB5F)))
