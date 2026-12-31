"""B405/B406. Final rematch, native signal transition and the two inherited RNG/clock inputs."""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_x2_last_rematch as probe


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the approved X2 USA image")
class LastRematch(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = probe.asm.load_game("X2")
        cls.result = probe.describe(cls.image)
        cls.cases = cls.result.cases

    def test_full_health_ostrich_and_ordered_last_bit(self):
        self.assertEqual(self.result.hits,
                         ((552, 29), (754, 26), (815, 23), (959, 20), (1020, 17), (1163, 14),
                          (1223, 11), (1364, 8), (1424, 5), (1565, 2), (1626, 0)))
        self.assertEqual(self.result.stores, (
            (2270, 0x08E2FA, 0x1FB4, 1, 8, 0x0D18, 8, 8),
            (2270, 0x08E2FF, 0x1F36, 128, 8, 0x0D18, 8, 8),
            (2270, 0x08F0AE, 0x1FD9, 255, 8, 0x0D18, 8, 8),
        ))

    def test_actual_return_differs_from_first_transfer_by_one_birth_visit(self):
        last, _, _, _, base = self.cases
        self.assertEqual([(r.tick, r.phase, r.point) for i, r in last.run.rows.items() if i in (23, 24, 25, 26)],
                         [(132, 0, ()), (133, 2, ()), (134, 2, (486, 1021)), (135, 2, ())])
        self.assertEqual((base.run.rows[25].point, base.run.rows[26].point), ((), (518, 958)))
        self.assertEqual((last.run.rows[25].seed, last.run.rows[25].draws), (0x6634, (102, 253)))

    def test_clock_and_seed_cross(self):
        self.assertEqual([(c.clock, c.seed) for c in self.cases],
                         [(108, 0xFFA7), (139, 0xFFA7), (108, 0x9459), (139, 0x9459), (139, 0x9459)])
        self.assertEqual([next(v.point for v in c.run.rows.values() if v.slot) for c in self.cases],
                         [(486, 1021), (637, 964), (585, 902), (518, 958), (518, 958)])
        self.assertEqual(self.cases[3].run.rows, self.cases[4].run.rows)

    def test_clock_selects_birth_and_shake_visits(self):
        for case in self.cases:
            rows = case.run.rows
            early = case.clock == 108
            first = 25 if early else 26
            self.assertEqual([i for i, r in rows.items() if r.slot], list(range(first, 399, 2)))
            self.assertEqual([i for i, r in rows.items() if r.shake], list(range(83 if early else 52, 399, 64)))
            self.assertEqual(rows[398].camera, (384, 790 if early else 784))

    def test_window_signal_and_task_invariants(self):
        rows = self.cases[0].run.rows
        invariant = ("phase", "mask", "window", "task", "worker", "reads", "exit")
        for c in self.cases:
            self.assertEqual(len(c.run.rows), 399)
            self.assertEqual(probe.hub.timeline(c.run), (24, 25 if c.clock == 108 else 26, 117, 282, 283, 332, 333, 398))
            for key in invariant:
                self.assertEqual([getattr(c.run.rows[t], key) for t in range(399)],
                                 [getattr(rows[t], key) for t in range(399)])

    def test_releases_and_world_quadrants(self):
        for c in self.cases:
            s = c.stats
            self.assertEqual((s.total, s.phases, s.retained), (187, (46, 83, 25, 33), 11))
            self.assertEqual(sum(s.early) + s.ordinary + s.retained, s.total)
        self.assertEqual([(c.stats.early, c.stats.boxes) for c in self.cases[:4]], [
            ((0, 2), (40, 42, 57, 48)), ((0, 2), (47, 53, 50, 37)),
            ((1, 1), (39, 45, 45, 58)), ((0, 5), (44, 54, 41, 48)),
        ])

    def test_short_departure_survives_different_camera_history(self):
        rows = self.result.player
        self.assertEqual(len(rows), 66)
        self.assertFalse(any(r.request or r.pose for r in rows))
        self.assertEqual([r.step for r in rows[36:]], [0x0C1A]*8 + [0x0E1A]*21 + [0x18])
        self.assertEqual([(r.wait, r.room, r.camera, r.completion, r.endpoint) for r in (rows[3], rows[65])],
                         [(32, 477, 789, 1, False), (0, 415, 790, 255, True)])
        self.assertEqual([r.height for r in rows], [943*256 - 2726*max(0, i-44) for i in range(66)])

    def test_observation_digests(self):
        self.assertEqual([probe.digest(c.run) for c in self.cases[:4]], [
            "2e9f0ce14a55b5405d3d783f1d48546f0866d0c5da3c0c3ac39dcb3f0e33db95",
            "2abdb2ce6f204fe63368ca02c668f17017bc3859dd434c96f5dffe002c38e3f8",
            "8e8fd31536c26a0478707f6e0cc262ae689e69898b80576a7cff0ffe6b428c42",
            "4f25cf216fc03ccd92dc40d713ec8da75dedd592001c48c37f18db3550950bf8",
        ])

    def test_regenerate(self):
        self.assertEqual(probe.DEST.read_text(encoding="utf-8"), probe.render(self.image, self.result))


if __name__ == "__main__":
    unittest.main()
