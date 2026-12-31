"""Full-replay weapon window receipts, edge tests and precedence for X3 P02."""
from copy import deepcopy
import itertools
import json
import os
from pathlib import Path
import unittest

import native_x3_frost_switches as study


def saved():
    return json.loads(study.DEST.with_suffix(".json").read_bytes())


class Checks(unittest.TestCase):
    def test_documents_and_clocks(self):
        data = saved()
        self.assertEqual(study.render(data), study.DEST.with_suffix(".md").read_text(encoding="utf-8"))
        self.assertEqual(sum(data["totals"]), 4990992)
        self.assertEqual(data["visits"]*1186 - sum(data["totals"]), 1510660)
        self.assertEqual(len(data["windows"]), 23)
        self.assertEqual(len(data["held"]) + 12 + data["visits"], 5515)
        self.assertEqual([w[1] for w in data["windows"]], [*range(250, 5515, 250), 5515])

    def test_precedence_and_edge(self):
        # Enumerate even the exit combinations absent from this recording.
        for action in (4, 0x18, 0x42):
            for bits in itertools.product((0, 1), repeat=8):
                f = [0]*14
                f[0], f[4] = action, 32
                for pos, bit in zip((10, 11, 12, 7, 2, 9, 8, 13), bits):
                    f[pos] = bit
                reasons = study.gates(f)
                self.assertEqual(len(reasons), sum(bits) + (action != 4))
                self.assertEqual(study.first.selector(f)[0], reasons[0] if reasons else "edge")
                f[4] = 0
                f[8] |= 0x40
                self.assertEqual(study.gates(f), reasons)
                self.assertEqual(study.first.selector(f)[0], reasons[0] if reasons else "no edge")

    def test_hold_and_fresh_l(self):
        data = saved()
        self.assertEqual([row[0] for row in data["switches"]], [90, 112, 996, 997, 1219, 1255])
        self.assertEqual([row[0] for row in data["blocked"]], [1153, 1177, 1198])
        self.assertTrue(all(r[1] > 0 and r[-1] == 32 for r in data["blocked"]))
        self.assertEqual(data["switches"][3][1:5], [48, 32, 16, 0])
        self.assertEqual(data["switches"][0][1:], data["switches"][4][1:])
        self.assertEqual(data["switches"][1][1:], data["switches"][5][1:])

    def test_preserve_order_and_normalize_origins(self):
        rows = [[pc, 14+18*i, 42+i, ()] for i, pc in enumerate(study.first.SITES)]
        normal = study.segment(rows)
        self.assertEqual(normal[0][1:3], [0, 0])
        self.assertEqual(normal[-1][1:3], [54, 3])
        for invalid in (rows[1:], rows[:-1], rows[:2]+rows[1:]):
            with self.assertRaises(ValueError):
                study.segment(invalid)
        with self.assertRaisesRegex(ValueError, "admissions"):
            study.report([])

    def test_changed_windows_or_rejected_edges_fail(self):
        original = saved()
        for key, row, col in (("paths", 0, 1), ("windows", 2, 3), ("windows", 22, 1),
                              ("conditions", -1, 1), ("blocked", 2, 2), ("switches", 4, 0)):
            data = deepcopy(original)
            data[key][row][col] += 1
            with self.subTest(key=key, row=row), self.assertRaises(ValueError):
                study.verify(data)
        for key in ("held", "windows"):
            data = deepcopy(original)
            data[key].pop()
            with self.subTest(missing=key), self.assertRaises(ValueError):
                study.verify(data)


@unittest.skipUnless(os.getenv("XSHARP_TEST_ROM_X3") and os.getenv("XSHARP_TEST_X3_CAPTURES"),
                     "Requires X3 USA and the private P02 scene")
class Replay(unittest.TestCase):
    def test_every_boundary_in_a_single_execution(self):
        game = study.fp.asm.load_game("X3")
        root = Path(os.environ["XSHARP_TEST_X3_CAPTURES"])
        data = study.report(study.first.visits(game, root, study.full.LAST, marks=study.MARKS))
        study.verify(data)
        self.assertEqual(data, saved())


if __name__ == "__main__":
    unittest.main()
