"""B99. The X2 managed freeze clock for every useful size in a single large refill."""
import os
from pathlib import Path
import unittest

from managed_clock_control import run_control
from test_x2_health_managed import PROGRAM


@unittest.skipUnless(os.getenv("XSHARP_TEST_CLOCK_BUILD"), "Supply the local 999a448e test build and .NET 9")
class ReleaseClock(unittest.TestCase):
    def test_actual_gate_and_health_at_each_useful_amount(self):
        directory = Path(os.environ["XSHARP_TEST_CLOCK_BUILD"]).resolve(strict=True)
        records = [str(directory), *(f"x2 {16-n} 8 {5*n+1}" for n in range(1, 9))]
        rows = iter(run_control(directory, PROGRAM, records))
        for n in range(1, 9):
            first = 5 * n
            for t in range(-10, first + 2):
                row = next(rows).split()
                self.assertEqual(row[:6], list(map(str, [
                    "x2", 8, t, "WALK", 0 < t < first, 0 <= t < first,
                ])), (n, t))
                moves = 11 + min(0, t) + max(0, t - first + 1)
                self.assertEqual(list(map(int, row[7:10])), [
                    min(16, 16 - n + max(t, 0) // 5), 376 * 256 * moves, 0,
                ], (n, t))
        self.assertIsNone(next(rows, None))


if __name__ == "__main__":
    unittest.main()
