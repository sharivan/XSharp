"""B343. Exercise first and last green-eye hits with the original pellet acceleration."""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_x1_rangda_window as w

BUILD = os.environ.get("XSHARP_TEST_RANGDA_BUILD")
DIGEST = "026ee2b9c57898e68a0703d691380d1f75dc6e117035e571d793b7fe02d3aaea"


class WindowScope(unittest.TestCase):
    def test_fixture_and_report(self):
        cases = set(w.cases())
        self.assertEqual(len(cases), 56)
        self.assertEqual(len(set(w.last_cases())), 16)
        self.assertEqual({(x, seed) for x, seed, _, _ in cases}, {(80, 0x1239), (176, 0x1204)})
        page = w.PAGE.read_text(encoding="utf-8")
        for marker in (w.host.BUILD, w.host.REVISION, DIGEST):
            self.assertIn(marker, page)

    def test_compiled_parser_rejects_unexpected_seed_pose_and_sequence(self):
        start = "80 4665 11 0 0 Watching GreenOpen 0 184 10 Opening 27 -1 -1 0 0 0 32 0 48568"
        rows, _ = w.parse([start])
        self.assertEqual(rows[80, 11, 0][0], w.Sample(False, -1, 10, 32, 0))
        for a, b in (("4665", "4664"), ("GreenOpen", "BlueOpen"), ("0 Watching", "1 Watching")):
            with self.assertRaises(ValueError):
                w.parse([start.replace(a, b)])


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "Set XSHARP_TEST_ROM_X1 to the private image")
class GreenEye(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = w.asm.load_game("X1")
        cls.native = w.native(cls.image)
        if BUILD:
            cls.observed = w.verify(cls.native, w.host.commands(BUILD, [*w.cases(), *w.last_cases()]))

    def test_open_and_close(self):
        traces, clocks, _ = self.native
        self.assertEqual(sum(map(len, traces.values())), 480)
        for x in w.SIDES:
            self.assertEqual(clocks[x], w.Markers(29, 44, 103, 134))
            self.assertEqual([w.contact(traces[x, launch]) for launch in (8, 9, 10, 11, 12)],
                             [None, None, None, 29, 29])
            self.assertEqual([w.contact(traces[x, launch]) for launch in (88, 89, 90, 91, 92)],
                             [101, 102, 103, None, None])

    def test_edge_geometry_and_gauge(self):
        traces, _, _ = self.native
        for x, early_x, late_x in ((80, 199, 168), (176, 56, 87)):
            self.assertEqual(traces[x, 11][29], w.Sample(True, early_x, 9, 32, 59))
            self.assertEqual(traces[x, 90][103], w.Sample(True, late_x, 9, 32, 59))
            self.assertEqual(traces[x, 90][104], w.Sample(False, -1, 9, 31, 58))
            self.assertEqual(traces[x, 91][104], w.Sample(False, late_x, 10, 32, 0))

    @unittest.skipUnless(BUILD, "Set XSHARP_TEST_RANGDA_BUILD to the trusted Release test directory")
    def test_opposite_misses(self):
        managed, clocks, _, _ = self.observed
        for x in w.SIDES:
            self.assertEqual(clocks[x, 0], w.Markers(27, 42, 101, 130))
            self.assertEqual([w.contact(managed[x, launch, 0]) for launch in (8, 9, 10, 11)],
                             [None, 27, 27, 27])
            self.assertEqual([w.contact(managed[x, launch, 0]) for launch in (88, 89, 90, 91)],
                             [101, None, None, None])

    @unittest.skipUnless(BUILD, "Set XSHARP_TEST_RANGDA_BUILD to the trusted Release test directory")
    def test_clock_control_restores_contacts_only(self):
        managed, clocks, _, _ = self.observed
        traces, native_clocks, _ = self.native
        for x in w.SIDES:
            self.assertEqual(clocks[x, 2], w.Markers(29, 44, 103, 132))
            self.assertNotEqual(clocks[x, 2].idle, native_clocks[x].idle)
            for launch in w.LAUNCHES:
                self.assertEqual(w.contact(managed[x, launch, 2]), w.contact(traces[x, launch]))
            self.assertEqual(managed[x, 90, 2][103].recovery, 60)
            self.assertEqual(traces[x, 90][103].recovery, 59)

    @unittest.skipUnless(BUILD, "Set XSHARP_TEST_RANGDA_BUILD to the trusted Release test directory")
    def test_retirement_and_reduced_command(self):
        _, _, losses = self.native
        _, _, host_losses, _ = self.observed
        for x, point, repeats in ((80, 195, 4), (176, 60, 2)):
            native = losses[x, 11]
            self.assertIsNone(losses[x, 9])
            self.assertEqual((native.hit, native.choose, native.issue), (29, 31, 32))
            self.assertEqual((native.command, native.repeats, native.point, native.gate), (8, repeats, point, 0))
            self.assertEqual(host_losses[x, 11, 2], native._replace(choose=30, issue=31))
            self.assertEqual(host_losses[x, 9, 0].hit, 27)
            self.assertIsNone(host_losses[x, 90, 0])
            self.assertEqual(host_losses[x, 90, 2].hit, losses[x, 90].hit)

    @unittest.skipUnless(BUILD, "Set XSHARP_TEST_RANGDA_BUILD to the trusted Release test directory")
    def test_regeneration(self):
        self.assertEqual(self.observed[3], DIGEST)
        self.assertEqual(sum(map(len, self.observed[0].values())), 3668)
        self.assertEqual(w.render(self.image, self.native, self.observed), w.PAGE.read_text(encoding="utf-8"))


if __name__ == "__main__":
    unittest.main()
