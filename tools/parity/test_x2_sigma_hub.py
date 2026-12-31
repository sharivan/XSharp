"""B405. Regress the X2 hub over three interleaved dialogue input schedules."""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_x2_sigma_hub as probe


class Source(unittest.TestCase):
    def test_historical_gate_and_control_sources(self):
        probe.check_host()


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the approved X2 USA image")
class Hub(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = probe.asm.load_game("X2")
        cls.runs, cls.controls = probe.describe(cls.image)
        cls.rows = cls.runs["start"].rows

    def test_entry_hold_then_first_even_tick(self):
        self.assertEqual((probe.stack(self.image, 0), probe.stack(self.image, 3)), (0x13F, 0x1FF))
        self.assertTrue(all(not r.phase and not r.mask and not r.window for t, r in self.rows.items() if t < 24))
        self.assertEqual((self.rows[24].phase, self.rows[24].mask), (2, 128))
        self.assertEqual([(self.rows[t].tick, self.rows[t].slot) for t in (24, 25, 26)], [(164, 0), (165, 0), (166, 0x1838)])
        self.assertEqual([self.rows[t].window for t in (24, 26, 27, 28, 116, 117)],
                         [(0, 0, 0, 0), (0, 2, 0, 0), (0, 4, 0, 0), (1, 0, 0, 0), (1, 0, 88, 48), (1, 2, 88, 48)])

    def test_worker_reads_and_window_release(self):
        for mode, duration, pulses in (("start", 165, 0), ("advance", 320, 0), ("page", 934, 4)):
            run = self.runs[mode]
            rows = run.rows
            self.assertEqual(run.pulses, pulses)
            self.assertEqual(probe.timeline(run), (24, 26, 117, 117+duration, 118+duration,
                                                    167+duration, 168+duration, 233+duration))
            finished = 117+duration
            self.assertEqual((rows[117].reads, rows[118].reads, rows[finished].reads), (0, 1, 244))
            self.assertEqual((rows[finished-1].task, rows[finished].task, rows[finished].worker),
                             (2, 0, duration+1))
            self.assertEqual(rows[finished+1].window, (1, 4, 88, 48))
            self.assertEqual(rows[finished+49].window, (1, 4, 40, 0))
            self.assertEqual(rows[finished+50].window, (1, 6, 39, 0))
            self.assertFalse(rows[finished+51].window)
            self.assertEqual([rows[finished+i].mask for i in (49, 50, 51)], [128, 0, 0])

    def test_positive_exit_preserves_the_burst_clock(self):
        for run in self.runs.values():
            rows = run.rows
            end = max(rows)
            positive = end-65
            self.assertEqual(rows[positive-1].exit, (4, 0, 3, 1))
            self.assertEqual(rows[positive].exit, (8, 1, 4, 1))
            self.assertEqual(rows[end].exit, (8, 255, 4, 1))
            for t, r in rows.items():
                self.assertEqual(r.tick, (140+t) & 255)
                self.assertEqual(r.phase, 0 if t < 24 else 2 if t < positive else 4)
                self.assertEqual(bool(r.slot), t >= 25 and not (r.tick & 1))
                self.assertEqual(r.shake, t >= 25 and not (r.tick & 63))
                self.assertEqual(len(r.draws), 2*bool(r.slot) + (t >= 25 and r.tick % 16 == 0))

    def test_every_tick_with_an_unchanged_random_state(self):
        clocks = self.controls[0]
        self.assertEqual(len(clocks), 256)
        for tick, attempt in clocks.items():
            if tick % 2:
                self.assertEqual(attempt, (0, (), (), 0x4DE0, False))
            elif tick % 16:
                self.assertEqual(attempt, (0x1838, (201, 134), (585, 902), 48518, False))
            else:
                self.assertEqual(attempt, (0x1838, (201, 134, 190), (518, 958), 14526, tick % 64 == 0))

    def test_origin_and_capacity_are_independent_of_the_draws(self):
        clocks, pressure, shifted, neighbors = self.controls
        for t in 62, 64:
            self.assertEqual(pressure[t, 0], clocks[t]._replace(slot=0))
            self.assertEqual(pressure[t, 1], clocks[t])
        self.assertEqual(shifted, clocks[62]._replace(point=(602, 893)))
        self.assertEqual([[bool(r.slot) for r in run] for run in neighbors],
                         [[False, True, False], [False, False, True], [False, True, False]])
        self.assertEqual([run[0].tick for run in neighbors], [163, 164, 165])

    def test_first_bursts_and_slot_reuse(self):
        self.assertEqual([(self.rows[t].point, self.rows[t].slot) for t in (26, 28, 30, 48, 50, 334)],
                         [((518, 958), 0x1838), ((485, 864), 0x1858), ((554, 817), 0x1878),
                          ((412, 942), 0x1998), ((395, 895), 0x1838), ((528, 871), 0x1818)])
        self.assertEqual(self.rows[48].releases[0][0], 0x1838)
        self.assertEqual(self.rows[36].draws, (114, 146, 243))
        self.assertEqual(self.rows[36].point, (530, 1011))
        self.assertEqual(self.rows[52].point, (425, 990))

    def test_camera_motion_changes_visibility_before_retirement(self):
        slot = self.rows[84].slot
        self.assertEqual(self.rows[84].point, (413, 769))
        self.assertEqual([(self.rows[t].camera, dict(self.rows[t].live).get(slot)) for t in (84, 85, 86)],
                         [((384, 784), 129), ((384, 787), 0), ((384, 784), None)])
        self.assertIn((slot, 0, 0), self.rows[86].releases)
        other = self.runs["advance"].rows
        self.assertEqual([(t, r.point) for t, r in other.items() if r.slot and not dict(r.live)[r.slot]],
                         [(502, (471, 770)), (512, (554, 768))])

    def test_totals_intervals_and_retirement_causes(self):
        expected = {
            "start": (187, 398, 6, (0, 5), 171, 11, (384, 639, 769, 1023), (44, 54, 41, 48), (46, 83, 25, 33)),
            "advance": (264, 552, 8, (2, 6), 245, 11, (384, 639, 768, 1023), (72, 76, 54, 62), (46, 160, 25, 33)),
            "page": (571, 1166, 18, (0, 11), 549, 11, (384, 639, 768, 1023), (147, 139, 117, 168), (46, 467, 25, 33)),
        }
        for mode, run in self.runs.items():
            self.assertEqual(probe.distribution(run), expected[mode])

    def test_report_rebuild(self):
        self.assertEqual(probe.render(self.image, (self.runs, self.controls)), probe.DEST.read_text(encoding="utf-8"))


if __name__ == "__main__":
    unittest.main()
