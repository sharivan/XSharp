"""B344. Keep birth planes, queue ordering and body admission separate."""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_x1_octopus_layers as m

BUILD = os.environ.get("XSHARP_TEST_OCTOPUS_BUILD")
DIGEST = "5201cb9db5d1f41fe88fded8ed5de3fa339902962604e08205e5f8d9463421f8"


class OrderScope(unittest.TestCase):
    def test_reproduction_and_matrix(self):
        page = m.PAGE.read_text(encoding="utf-8")
        self.assertEqual(len(set(m.host.ORDERS)), 24)
        self.assertEqual(len(set(m.host.SOURCES)), 27)
        for key in (m.host.REVISION, m.host.BUILD, DIGEST):
            self.assertIn(key, page)

    def test_slot_order_and_player_anchor(self):
        visit = m.Lists((0, 1), (2, 7, 9), True)
        self.assertEqual(visit.back_to_front(), ("B", "X", "E9", "E7", "E2", "S1", "S0"))
        self.assertEqual(m.Lists((), (5,), False).back_to_front(), ("X", "E5"))


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "Set XSHARP_TEST_ROM_X1")
class OctopusLayers(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = m.asm.load_game("X1")
        cls.data = {stage: m.timeline(cls.image, stage) for stage in m.STAGES}
        if BUILD:
            cls.lines = m.host.commands(BUILD, cls.data)
            cls.measured = m.compare(cls.data, cls.lines)

    def test_original_queue_counts(self):
        self.assertEqual(self.data[1], self.data[11])
        for rows in self.data.values():
            self.assertEqual(len(rows), 396)
            self.assertEqual(sum(len(r.smoke) for r in rows), 1536)
            self.assertEqual(sum(len(r.bursts) for r in rows), 1794)
            self.assertEqual(sum(bool(r.bursts) and r.body for r in rows), 310)
            self.assertEqual(sum(bool(r.smoke) for r in rows), 220)
            self.assertEqual(sum(len(set(b.bursts) - set(a.bursts)) for a, b in zip(rows, rows[1:])), 78)

    def test_reuse_and_terminal_submission(self):
        rows = self.data[11]
        self.assertEqual(rows[64], m.Lists((0,), (1,), True))
        self.assertIn(1, rows[86].bursts)
        self.assertNotIn(1, rows[87].bursts + rows[87].smoke)
        self.assertIn(1, rows[88].smoke)
        self.assertEqual(rows[100].bursts, (7, 9, 11, 12, 13, 14))
        self.assertEqual(rows[373]._replace(body=False), rows[374])
        self.assertEqual(rows[394], m.Lists((), (5,), False))
        self.assertEqual(rows[395], m.Lists((), (), False))

    @unittest.skipUnless(BUILD, "Set XSHARP_TEST_OCTOPUS_BUILD")
    def test_live_first_and_switched_planes(self):
        self.assertEqual(self.measured.first[1], ("B", "S0", "X", "E1"))
        self.assertEqual(self.measured.first[11], ("X", "B", "E1", "S0"))
        self.assertEqual(self.measured.toggles[1], (0, 0, 1, 0, 0))
        self.assertEqual(self.measured.toggles[11], (1, 0, 0, 0, 1))

    @unittest.skipUnless(BUILD, "Set XSHARP_TEST_OCTOPUS_BUILD")
    def test_persistent_and_new_lists(self):
        correct = m.Counts(0, 0, 0, 24)
        expected = {
            1: (m.Counts(220, 0, 12, 0), m.Counts(220, 0, 0, 0), correct, correct),
            11: (m.Counts(374, 16, 12, 6), correct, m.Counts(374, 16, 12, 6), correct),
        }
        for stage in m.STAGES:
            for mode, target in zip(m.host.MODES, expected[stage], strict=True):
                self.assertEqual(m.counts(self.data, self.measured, stage, mode), target)
                self.assertEqual(m.failures(self.data, self.measured, stage, mode), [])

    @unittest.skipUnless(BUILD, "Set XSHARP_TEST_OCTOPUS_BUILD")
    def test_adjacent_insertions(self):
        orders = self.measured.orders
        early = ("X", "B", "S0", "E1")
        late = ("X", "S0", "B", "E1")
        self.assertEqual(orders[11, "N", early], ("X", "B", "E1", "S0"))
        self.assertEqual(orders[11, "N", late], ("X", "E1", "S0", "B"))
        self.assertEqual(orders[11, "Q", late], ("B", "X", "E1", "S0"))
        self.assertEqual(orders[1, "L", late], ("B", "X", "E1", "S0"))

    @unittest.skipUnless(BUILD, "Set XSHARP_TEST_OCTOPUS_BUILD")
    def test_reject_wrong_slot_or_missing_visit(self):
        altered = self.lines.copy()
        i = next(i for i, row in enumerate(altered) if row.startswith("11 N T 64 "))
        altered[i] = altered[i].replace("S0", "S1")
        for rows in (altered, self.lines[:-1]):
            with self.assertRaises(ValueError):
                m.compare(self.data, rows)

    @unittest.skipUnless(BUILD, "Set XSHARP_TEST_OCTOPUS_BUILD")
    def test_regeneration(self):
        self.assertEqual(len(self.lines), 3364)
        self.assertEqual(self.measured.digest, DIGEST)
        self.assertEqual(m.render(self.image, self.data, self.measured), m.PAGE.read_text(encoding="utf-8"))


if __name__ == "__main__":
    unittest.main()
