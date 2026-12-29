"""X3 USA, $3F:E3A6 and $04:DF93 with the actual stage-zero foreground."""

from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
from native_placements import decode_directory, DIRECTORIES
from test_x3_bank01_pickups import foreground


BODY = 0x0D18
EFFECT = 0x1818
IMPACT = 0x7FCD90
CEILING = 0x3FE3A6
PANEL = 0x04DF93


def step(p, pc):
    p.d = BODY
    for i in range(0xE8, 0xEE):
        p.put(i, 0)
    p.put(0xA4, 0)
    p.put(0xA6, 0, 2)
    p.run(pc, limit=10000)


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires the X3 USA image")
class X3IntroHazardTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        image = load_game("X3")
        cls.stage = foreground(image, 0, 0)
        events = decode_directory(image, DIRECTORIES["X3"])[0][2]
        cls.ceilings = [e for e in events if e.kind == 3 and e.selector == 0x20]
        cls.panels = [e for e in events if e.kind == 3 and e.selector == 0x21]

    def place(self, marker):
        p = deepcopy(self.stage)
        p.put(BODY, 1)
        p.put(BODY + 10, marker.selector, 2)
        p.put(BODY + 5, marker.x, 2)
        p.put(BODY + 8, marker.y, 2)
        p.put(0x1E5D, marker.x - 128, 2)
        p.put(0x1E60, marker.y - 112, 2)
        p.put(0x09DD, marker.x - 72, 2)
        p.put(0x09E0, marker.y + 100, 2)
        return p

    def test_panels_latch_a_wall_impact_and_outlive_the_pulse(self):
        self.assertEqual([(5760, 720 + 112 * i, 0) for i in range(7)],
                         [(m.x, m.y, m.parameter) for m in self.panels])
        for marker in self.panels:
            with self.subTest(y=marker.y):
                p = self.place(marker)
                p.put(IMPACT, 1)
                step(p, PANEL)
                self.assertEqual((0, 2, 12, 0x44), (p.byte(IMPACT), p.byte(BODY+1), p.byte(BODY+18), p.byte(BODY+22)))
                step(p, PANEL)
                self.assertNotIn(0x02D636, p.trace)
                # A separate mine writes the bit, then reaches its ordinary tail twice.
                mine = BODY + 64
                p.d = mine
                p.run(0x07C92B, stop=(0x07C93B,))
                self.assertEqual((1, 2), (p.byte(IMPACT), p.byte(mine+54)))
                p.run(0x07C87A)
                self.assertEqual((1, 1), (p.byte(IMPACT), p.byte(mine+54)))
                step(p, PANEL)
                self.assertEqual((4, 32, 8, 0), (p.byte(BODY+1), p.byte(BODY+52), p.byte(BODY+18), p.byte(0xED)))
                p.d = mine
                p.run(0x07C87A)
                self.assertEqual(0, p.byte(IMPACT))
                for remaining in range(31, -1, -1):
                    step(p, PANEL)
                    self.assertEqual((1, remaining, 1), (p.byte(BODY), p.byte(BODY+52), p.byte(0xED)))
                step(p, PANEL)
                self.assertEqual((0, 24, 4, 4), (p.byte(BODY), p.trace.count(0x02C4C4),
                                                 p.trace.count(0x02D859), p.trace.count(0x04BE35)))
                self.assertEqual([1, 2, 3, 4], [p.byte(EFFECT+32*i+11) for i in range(4)])
                self.assertNotIn(0x02D917, p.trace)

    def test_distance_is_one_sided_and_the_six_cell_patch_runs_without_submission(self):
        self.assertEqual([(x, 1542, 0) for x in (4720, 4912, 5040, 5168)],
                         [(m.x, m.y, m.parameter) for m in self.ceilings])
        for marker in self.ceilings:
            p = self.place(marker)
            step(p, CEILING)
            step(p, CEILING)
            self.assertEqual((2, 0, 0), (p.byte(BODY+1), p.byte(BODY+2), p.byte(0xEC)))
            for dx in (-71, 96):
                q = deepcopy(p)
                q.put(0x09DD, marker.x + dx, 2)
                step(q, CEILING)
                self.assertEqual((2, 16, 0), (q.byte(BODY+2), q.byte(BODY+52), q.byte(0xEC)))
                for i, sign in enumerate((1, -1)):
                    effect = EFFECT + 32 * i
                    self.assertEqual((marker.x + sign * 32, marker.y + 13, 224, 0x17, 2),
                                     (q.word(effect+5), q.word(effect+8), q.word(effect+28),
                                      q.byte(effect+22), q.byte(effect+18)))
            p = q
            for age in range(1, 16):
                step(p, CEILING)
                self.assertEqual((marker.y ^ (7 if age & 1 else 0), 1),
                                 (p.word(BODY+8), p.byte(0xEC)))
                self.assertLess(p.trace.index(0x04CB31), p.trace.index(0x02D636))
            step(p, CEILING)
            self.assertEqual((marker.y, 4, 21, 0, 6), (p.word(BODY+8), p.byte(BODY+2), p.byte(BODY+52),
                                                       p.byte(0xEC), p.trace.count(0x02C4C4)))

    def test_fall_checks_terrain_after_21_steps_then_waits_for_a_real_material(self):
        p = self.place(self.ceilings[0])
        p.put(0x09DD, self.ceilings[0].x - 71, 2)
        for _ in range(18):
            step(p, CEILING)
        for n in range(1, 38):
            step(p, CEILING)
            self.assertEqual(1542 * 256 + 32 * n * (n + 1), 256 * p.word(BODY+8) + p.byte(BODY+7))
            self.assertEqual((-64 * n) & 65535, p.word(BODY+28))
            self.assertEqual(n > 21, 0x04BE4F in p.trace)
            self.assertEqual(2 if n in (5, 6, 13, 14, 21) else 0, p.trace.count(0x02D859))
        step(p, CEILING)
        self.assertEqual((4, 1717, 192, 32), (p.byte(BODY+1), p.word(BODY+8), p.byte(BODY+7), p.byte(0x1E8A)))
        step(p, CEILING)
        self.assertEqual((0, 4, 4), (p.byte(BODY), p.trace.count(0x02D859), p.trace.count(0x04BE35)))

    def test_child_updates_on_its_first_pass_and_releases_after_marker(self):
        p = self.place(self.ceilings[0])
        p.put(0x09DD, self.ceilings[0].x, 2)
        for _ in range(2):
            step(p, CEILING)
        p.d = EFFECT
        for age in range(1, 26):
            p.put(0xEA, 0)
            p.run(0x02F263)
            self.assertEqual(age <= 24, bool(p.byte(EFFECT)))
            self.assertEqual(age <= 24, 0x02D636 in p.trace)
            self.assertEqual(age == 24, bool(p.byte(EFFECT+15) & 128))
            self.assertEqual(1555 * 256 - 224 * min(age, 24), p.word(EFFECT+8)*256 + p.byte(EFFECT+7))

    def test_scripted_delay_uses_the_logic_phase_and_draws_only_when_allocated(self):
        p = self.place(self.ceilings[0])
        p.put(BODY+11, 1)
        step(p, CEILING)
        self.assertEqual((6, 60, 12), (p.byte(BODY+2), p.byte(BODY+52), p.byte(BODY+18)))
        p.put(0x09D6, 0x0D37, 2)
        full = deepcopy(p)
        for i in range(40):
            full.put(EFFECT + 32 * i, 1)
        step(full, CEILING)
        self.assertEqual((1, 0), (full.trace.count(0x02D859), full.trace.count(0x04BE35)))
        for i in range(60):
            p.put(0x09CC, (i + 1) & 1)
            step(p, CEILING)
            draws = 2 if i % 2 and i < 59 else 0
            self.assertEqual(draws, p.trace.count(0x04BE35))
            self.assertNotIn(0x04CB31, p.trace)
        self.assertEqual((2, 30, 4), (p.byte(BODY+2), p.byte(BODY+52), p.byte(BODY+18)))
        self.assertEqual((4718, 1546, 0), (p.word(EFFECT+5), p.word(EFFECT+8), p.word(EFFECT+28)))
        for i in range(30):
            step(p, CEILING)
            self.assertNotIn(0x04CB31, p.trace)
            self.assertEqual(i < 29, 0x02D636 in p.trace)
        self.assertEqual((4, 21, 6), (p.byte(BODY+2), p.byte(BODY+52), p.trace.count(0x02C4C4)))
