"""Compare body, pickup, slot pressure and draw order on X2 Slidame damage."""

from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_slidame_defeat as study


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class SlidameDefeatComparison(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.rows = study.native()
        cls.managed, cls.hashes = study.visits.recorded(study.DEST, study.CASES)
        cls.results = study.analyze(cls.rows, cls.managed)

    def test_body_explosion_and_fragment_admission(self):
        study.asm.verify(study.documents(self.rows, self.managed, self.hashes), study.DEST)
        for key, (tick, seed, capacity) in study.cpu.TRIALS.items():
            with self.subTest(case=key):
                case = f"slidame-hit-{key}"
                rom, host = self.rows[case][0], self.managed[case][0]
                count = min(5 if tick == 22 else 3, max(0, capacity - 1))
                self.assertEqual(rom[:8], [tick, seed, capacity, 1, 0, 0, 1, count])
                self.assertEqual(rom[:8], host[:8])
                self.assertEqual((rom[10], host[10]), (int(capacity > 0),) * 2)
                kinds = ([6, 6, 6, 7, 7][:count] + [0] * (5 - count))
                self.assertEqual(rom[11::3], kinds)
                self.assertEqual(host[11::3], kinds)
                self.assertEqual(rom[8], int(key not in ("rise", "rise-step", "roll189", "full")))
                self.assertEqual(host[8], 0)
                self.assertEqual(rom[9] == host[9], key.endswith("-step"))

    def test_roll_precedes_fragment_draws(self):
        for key, first, final in (("rise", [-256, 1408], 25877), ("moving", [512, 1408], 65062)):
            case = f"slidame-hit-{key}"
            with self.subTest(case=key):
                cpu = self.rows[case][0]
                self.assertEqual(cpu[12:14], first)
                self.assertEqual(cpu[9], final)
                self.assertNotEqual(self.managed[case][0][12:14], first)
                self.assertEqual(self.managed[case+"-step"][0][9:], cpu[9:])
                self.assertEqual(self.results[case+"-step"]["differences"], [] if key == "rise" else ["items"])
        for key in ("none", "one"):
            case = f"slidame-hit-{key}"
            self.assertEqual((self.rows[case][0][9], self.managed[case][0][9]), (702, 188))
        self.assertEqual(self.rows["slidame-hit-roll190"][0][9:], self.rows["slidame-hit-full"][0][9:])

    def test_reject_malformed_defeat_records(self):
        for key in study.CASES:
            with self.subTest(case=key), self.assertRaises(ValueError):
                study.analyze(self.rows, {**self.managed, key: []})
        for i, bad in ((0, 22), (1, -1), (2, 39), (3, 2), (4, True), (5, -1), (6, 4), (7, 6),
                       (8, 2), (9, 65536), (10, 2), (11, 0), (12, -32769), (20, 6)):
            with self.subTest(column=i), self.assertRaises(ValueError):
                wrong = deepcopy(self.managed)
                wrong["slidame-hit-moving"][0][i] = bad
                study.analyze(self.rows, wrong)
