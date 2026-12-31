"""B406. Separate the rematch player handler, campaign flags and subsequent stage confirmation."""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_x2_sigma_departure as dep


BUILD = os.environ.get("XSHARP_TEST_SIGMA_DEPARTURE_BUILD")
DIGEST = "b92fdf0768b2bc86bcd8e0aedf312f3e1e190178c72272ebe83216e8653871ab"


class Host(unittest.TestCase):
    def test_historical_sources_and_observation_digest(self):
        dep.host.check_sources()
        self.assertEqual(len(dep.host.SOURCES), 26)
        lines = dep.host.expected()
        self.assertEqual(len(lines), 461)
        self.assertEqual(dep.host.digest(lines), DIGEST)

    @unittest.skipUnless(BUILD, "Set XSHARP_TEST_SIGMA_DEPARTURE_BUILD for the pinned .NET 9 control")
    def test_live_host_departures_and_stage_selection(self):
        self.assertEqual(dep.host.verify(BUILD), DIGEST)


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the approved X2 USA image")
class Departure(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = dep.asm.load_game("X2")
        cls.result = dep.describe(cls.image)
        cls.rows, cls.branches, cls.poses, cls.top, cls.selection = cls.result

    def test_dispatch_vectors_and_bank(self):
        self.assertEqual(dep.pointers(self.image, 0x08B0B2, 8),
                         (0x08B0C2, 0x08B132, 0x08B140, 0x08B198, 0x08B1C0, 0x08B1F2, 0x08B210, 0x08B234))
        self.assertEqual(dep.pointers(self.image, 0x00BFFD, 4), (0xC005, 0xC02D, 0xC03D, 0xC05F))

    def test_matching_player_and_room_clocks(self):
        self.assertEqual([r.step for r in self.rows], [0x041E, 0x001A, 0x041A, 0x061A]
                         + [0x081A]*32 + [0x0C1A]*8 + [0x0E1A]*21 + [0x0018])
        self.assertEqual([r.room for r in self.rows], list(range(480, 414, -1)))
        self.assertEqual([r.wait for r in self.rows], [0]*3 + [32] + list(range(32, 0, -1)) + [0]*30)
        self.assertFalse(any(r.pose or r.request for r in self.rows))
        self.assertEqual([(r.completion, r.endpoint) for r in self.rows], [(1, False)]*65 + [(255, True)])

    def test_three_gate_reads_are_independent_of_variant_four(self):
        self.assertEqual(len(self.branches), 9)
        for (stage, variant, admitted, repeat), row in self.branches.items():
            skip = not admitted or variant == 5 or stage == 12 or stage < 9 and repeat
            self.assertEqual(row, (32, False, 12) if skip else (296, True, 10))

    def test_marker_separates_selecting_speed_from_moving(self):
        self.assertEqual([r.marker for r in self.rows], [0]*43 + [128]*23)
        self.assertEqual(self.poses, {127: (12, 0xF800), 128: (14, 2726)})
        self.assertEqual([r.speed for r in self.rows], [0xF800]*44 + [2726]*22)
        self.assertEqual([r.height for r in self.rows], [943*256 - 2726*max(0, i-44) for i in range(66)])

    def test_top_edge_after_motion(self):
        self.assertEqual(self.top, {-68: (24, 255), -65: (24, 255), -64: (0x0E1A, 1), -63: (0x0E1A, 1)})
        self.assertEqual([(r.camera, divmod(r.height, 256)) for r in self.rows[-2:]], [(787, (730, 8)), (784, (719, 98))])

    def test_selector_requires_the_map_gate_and_uses_variant(self):
        selected = dep.Selection((88,), 47, 5, 0, 63, 4, 137)
        self.assertEqual(self.selection, [selected, selected,
                         dep.Selection((87,), 47, 12, 0, 63, 3, 136),
                         dep.Selection((), 0, 0, 0, 63, 4, 2)])

    def test_short_host_counterfactual_matches_room_clock_and_motion(self):
        short = list(dep.host.visits("short"))
        for i, row in enumerate(self.rows):
            fields = short[i].split()
            self.assertEqual(int(fields[4]), row.room)
            self.assertEqual(int(fields[5]), int(row.request))
            self.assertEqual(int(fields[6]), self.rows[0].height - row.height)
            self.assertEqual(fields[7], str(row.completion == 1))
            if i <= 35:
                self.assertEqual(int(fields[3]), row.wait)

    def test_host_selection_agrees_at_map_handoff(self):
        for line, s in zip(dep.host.expected()[-3:], [self.selection[i] for i in (0, 2, 3)]):
            _, var, gate, count, exits, stage, checkpoint, cursor, bypass = line.split()
            self.assertEqual((int(var), int(gate), int(count), int(exits)), (s.variant, int(bool(s.press)), len(s.press), s.exit_visits))
            self.assertEqual((int(stage), int(checkpoint), int(cursor), bypass), (s.stage, s.checkpoint, s.cursor, "True"))

    def test_regenerate(self):
        self.assertEqual(dep.DEST.read_text(encoding="utf-8"), dep.render(self.image, self.result))


if __name__ == "__main__":
    unittest.main()
