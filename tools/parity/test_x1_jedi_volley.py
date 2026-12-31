"""B353 guard, seeded decision and projectile-slot regression tests."""
from collections import Counter
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_x1_jedi_volley as probe


BUILD = os.environ.get("XSHARP_TEST_JEDI_BUILD")


class Host(unittest.TestCase):
    def test_recorded_clock(self):
        rows = probe.host()
        self.assertEqual(rows[:2], ["idle SLASHING 240 IDLE 235 0", "guard 749 SHOOTING_BEAM_SABER 749 0 0 0"])
        self.assertEqual(sum(r.endswith(" 101 0") for r in rows), 4)
        self.assertEqual(len(probe.managed.SOURCES), 21)

    @unittest.skipUnless(BUILD, "Set XSHARP_TEST_JEDI_BUILD to rerun CompleteThink")
    def test_compiled_clock(self):
        self.assertEqual(probe.host(BUILD), probe.host())


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "Set XSHARP_TEST_ROM_X1 to the approved X1 image")
class Volley(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = probe.asm.load_game("X1")
        cls.result = probe.describe(cls.image)
        cls.saves, cls.recovery, cls.decisions, cls.runs, cls.late, _, cls.residual = cls.result

    def test_terminal_recovery_and_guard_expiry(self):
        self.assertEqual(len(self.recovery), 17)
        self.assertEqual(sorted(seed & 15 for _, seed, _ in self.recovery[1:]), list(range(16)))
        for _, after, action in self.recovery:
            self.assertEqual(action, 14 if (after & 15) < 6 else 8)
        self.assertEqual([(p.word(0xBA6), p.word(probe.ROOT+2), p.byte(probe.ROOT+51))
                          for p in self.saves.values()],
                         [(235, 262, 22), (749, 8, 22), (749, 264, 59), (749, 264, 1), (2293, 4, 0)])

    def test_all_position_buckets_across_equalities(self):
        self.assertEqual(len(self.decisions), 238)
        for x in (63, 64, 88, 89, 128, 247, 248):
            for y in (168, 169):
                group = [d for d in self.decisions if (d.x, d.y) == (x, y) and d.seed != 749]
                if x == 63:
                    self.assertTrue(all(d.action == 2 and d.after == d.seed and d.calls == 0 for d in group))
                    continue
                self.assertEqual(sorted(d.after & 15 for d in group), list(range(16)))
                bucket = 2 * (abs(168 - x) >= 80) + (y <= 168)
                counts = Counter(d.action for d in group)
                self.assertEqual(tuple(counts[a] for a in (0, 2, 4)),
                                 ((2, 6, 8), (7, 9, 0), (6, 1, 9), (5, 9, 2))[bucket])

    def test_birth_velocity_and_release(self):
        for run in self.runs[:2]:
            self.assertEqual([h.birth for h in run.shots], [162, 174, 186, 198, 210])
            self.assertEqual([h.slot for h in run.shots], [0x1428, 0x1468, 0x1428, 0x1468, 0x1428])
            self.assertEqual([h.vx * run.facing for h in run.shots], [1228, 1444, 1636, 1828, 1984])
            self.assertEqual([h.vy for h in run.shots], [-1636, -1444, -1228, -912, -496])
            self.assertEqual([h.first for h in run.shots], [166, 178, 190, 202, 214])
            self.assertEqual([h.release for h in run.shots], [179, 193, 207, 225, 239])
            self.assertEqual(dict(run.active)[231], (0x1428,))
            self.assertEqual(dict(run.active)[239], ())

    def test_slot_pressure_consumes_each_marker(self):
        self.assertEqual(self.runs[0].shots, self.runs[2].shots)
        self.assertEqual([h.parameter for h in self.runs[3].shots], [1, 3, 5])
        self.assertEqual(self.runs[4].shots, [])
        self.assertEqual([h.parameter for h in self.late.shots], [2, 4])
        for run in [*self.runs, self.late]:
            self.assertEqual(run.attempted, list(zip(probe.MARKERS, range(1, 6))))
            self.assertEqual(run.final.word(0xBA6), 0x1A0F)

    def test_retained_fraction_moves_the_first_integer_center(self):
        left, right = self.runs[:2]
        self.assertEqual([(h.fx, h.fy) for h in left.shots],
                         [(96, 64), (0, 0), (56, 184), (192, 64), (48, 16)])
        self.assertEqual([(h.fx, h.fy) for h in right.shots],
                         [(96, 64), (0, 0), (136, 184), (64, 64), (144, 16)])
        main, cleared = self.residual
        self.assertEqual(main[4], (167, 158, 168, 200, 8))
        self.assertEqual(cleared[4], (167, 158, 167, 104, 200))
        self.assertEqual(main[-1][3:], (left.shots[2].fx, left.shots[2].fy))

    def test_regeneration(self):
        self.assertEqual(probe.DEST.read_text(encoding="utf-8"), probe.render(self.image, self.result))


if __name__ == "__main__":
    unittest.main()
