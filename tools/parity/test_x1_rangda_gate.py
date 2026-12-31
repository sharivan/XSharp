"""B343. Door release, scheduler draws and early OAM across six starts."""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_x1_rangda_gate as check


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "Requires the approved X1 USA image")
class RangdaGate(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = check.asm.load_game("X1")
        cls.result = check.describe(cls.image)
        cls.source, cls.events, cls.routes = cls.result

    def test_checkpoint_preloads_group_seven(self):
        self.assertEqual(self.source, 0x86AC06)
        self.assertEqual([x.address for x in self.events], [0x85A2A3, 0x85A2AB, 0x85A2B3])
        for route in self.routes.values():
            r = route["rows"]
            self.assertEqual((r[199]["set"], r[524]["set"], r[525]["set"]), (7, 7, 8))
            self.assertEqual(r[271]["action"], 0x0218)
            self.assertEqual(r[323]["action"], 0x021C)
        self.assertEqual(self.routes[0]["restore"], (0x2B96, 0x0204))

    def test_admission_precedes_close_and_dispatch(self):
        for route in self.routes.values():
            r = route["rows"]
            self.assertEqual((r[423]["room"], r[424]["room"], r[524]["phase"]), (0, 1, 0))
            self.assertEqual((r[424]["camera"], r[441]["camera"]), ((5089, 0), (5120, 0)))
            self.assertEqual((r[441]["player"], r[465]["player"]), ((5147, 111), (5147, 175)))
            self.assertEqual((r[524]["door"], r[525]["door"]), (0x08FF, 0))
            self.assertEqual([r[u]["phase"] for u in (525, 526, 527)], [2, 4, 6])
            for pc, u in ((0x81E715, 271), (0x81E77B, 313), (0x81E788, 323), (0x81E7DE, 441),
                          (0x81E801, 525), (0x88A9AD, 525), (0x88A9D1, 526), (0x88A9F4, 527)):
                self.assertEqual(route["sites"][pc], [u])
            self.assertEqual(route["commands"], [(525, 0x23), (626, 0x24)])

    def test_indexed_early_pose_through_last_reveal_step(self):
        self.assertEqual(self.routes[0]["samples"], {
            u: (1954, 594 if u < 535 else 1954, 594) for u in range(528, 560)})
        for route in self.routes.values():
            self.assertEqual(route["sites"][0x88AA09], [535, 543, 551, 559])

    def test_gauge_publication_precedes_increment_and_release(self):
        for route in self.routes.values():
            r, sites = route["rows"], route["sites"]
            self.assertEqual(sites[0x88AA27], [560])
            self.assertEqual((r[559]["owner"], r[560]["owner"]), (0, 0x0E68))
            self.assertEqual(sites[0x88AA3E], list(range(562, 625, 2)))
            self.assertEqual([r[u]["hp"] for u in (560, 562, 624, 625, 626)], [0, 1, 32, 32, 32])
            self.assertEqual(sites[0x88AA46], [626])
            self.assertEqual([r[u]["action"] for u in (625, 626, 627)], [0x041E, 0, 0x0200])

    def test_scheduler_draw_separates_rounds_from_command(self):
        self.assertEqual(self.routes[0]["stream"], (0xC4E1, 0x4E2F, 0xEA19, 0xBED7, 0x3C13, 0xB4C7))
        for route in self.routes.values():
            self.assertEqual(route["sites"][0x88AAD0], [627])
            self.assertEqual(route["sites"][0x88AAEB], [628])
            self.assertEqual(route["rows"][627]["eyes"], (0x0100, 0x0100))

    def test_only_input_delay_changes_the_first_command(self):
        self.assertEqual({d: r["order"] for d, r in self.routes.items()}, {
            0: (2, "R", 2, 5), 1: (3, "R", 2, 3), 2: (2, "R", 2, 3),
            3: (1, "R", 4, 3), 6: (2, "L", 8, 3), 15: (2, "L", 6, 3)})
        self.assertEqual({d: r["model"] for d, r in self.routes.items()}, {
            0: (2, "R", 4, 5), 1: (3, "R", 2, 5), 2: (2, "R", 2, 3),
            3: (1, "R", 2, 3), 6: (2, "R", 4, 4), 15: (2, "R", 4, 2)})

    def test_each_attack_reaches_its_own_gate(self):
        for route in self.routes.values():
            selected = int(route["order"][1] == "L")
            r = route["rows"]
            self.assertEqual(r[628]["eyes"][selected] & 255, route["order"][2])
            self.assertEqual(r[656]["gate"], (1, 1))
            self.assertEqual(r[657]["gate"], (selected, 1-selected))
            self.assertEqual(route["sites"][0x88AE4E], [657])

    def test_report_is_current(self):
        self.assertEqual(check.DEST.read_text(encoding="utf-8"), check.render(self.image, self.result))


if __name__ == "__main__":
    unittest.main()
