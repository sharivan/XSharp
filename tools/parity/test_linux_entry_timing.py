"""Public timing invariants and optional replay of the two private capture pairs."""
from copy import deepcopy
import json
import os
from pathlib import Path
import unittest


class EntryTiming(unittest.TestCase):
    @staticmethod
    def reference(module):
        return json.loads((module.DEST/"movie.json").read_text(encoding="utf-8"))

    def test_window_gate_distinguishes_the_two_owners_and_second_font_visit(self):
        import linux_x2_hologram as gate
        data = self.reference(gate)
        self.assertEqual(gate.describe(data), (gate.DEST/"movie.md").read_text(encoding="utf-8"))
        self.assertEqual(data["movieSha256"], gate.reference()["movie_sha256"])
        self.assertEqual(data["lowSha256"], gate.reference()["scene_sha256"])
        self.assertEqual((data["frames"], data["callbacks"]), (968, 50))
        self.assertEqual(data["fontFrame"], 494)
        self.assertEqual(data["owner"], [456, 846])
        self.assertEqual(data["window"], [493, 808])
        self.assertEqual(data["portrait"], [587, 759])
        self.assertEqual(data["busy"], [0, 8, 16, 0])
        self.assertEqual(data["textChanges"], [680, 709, 710, 711, 717, 746, 747, 748, 757])
        self.assertEqual(data["domains"], ["WRAM:131072", "VRAM:65536", "CGRAM:512",
                                          "OAM:544", "APURAM:65536"])

    def test_gate_rejects_a_stale_accumulator_or_moved_request(self):
        import linux_x2_hologram as gate
        events = gate.expected_events()
        self.assertEqual(len(events), 50)
        self.assertEqual(gate.check_events(events), 494)
        for i, k in ((1, "a"), (4, "busy"), (5, "d"), (6, "a"), (7, "pc"), (8, "frame"),
                     (10, "y"), (11, "cursor"), (12, "sub"), (43, "x"), (49, "busy")):
            with self.subTest(position=i, column=k), self.assertRaises(ValueError):
                bad = deepcopy(events)
                bad[i][k] = "000000" if k == "pc" else bad[i][k] ^ 1
                gate.check_events(bad)
        with self.assertRaises(ValueError):
            gate.check_events(events[:-1])

    def test_attract_uses_the_real_dispatch_clock(self):
        import linux_x3_attract as title
        data = self.reference(title)
        self.assertEqual(title.describe(data), (title.DEST/"movie.md").read_text(encoding="utf-8"))
        self.assertEqual((data["frames"], data["callbacks"]), (343, 355))
        self.assertEqual(data["loader"], 11594)
        self.assertEqual(data["dispatch"], [11640, 11643, 11756])
        self.assertEqual(data["polls"], [11766, 11929, 164])
        self.assertEqual(data["reader"], [11930, 11936, 7])
        self.assertEqual(data["firstInputVisit"], 176)
        self.assertEqual(data["stage"], 0)
        self.assertEqual(data["checkpoint"], 1)
        self.assertEqual((data["scratch"]["cpu"], data["scratch"]["console"]), (0, 1279))
        self.assertEqual(data["domains"], ["WRAM:131072", "VRAM:65536", "CGRAM:512",
                                          "OAM:544", "APURAM:65536"])

    def test_attract_observer_requires_same_clock_and_fields(self):
        import linux_x3_attract as title
        cpu = dict(phase=(0, 1), playback=(0, 200, 0, 63522),
                   camera=(1024, 2560, 768, 736), player=(0, 0),
                   banner=(0, 0, 0, 0), action=0, hp=160)
        end = dict(phase=0, sub=1, state=0, logic=200, buttons=0, seed=63522,
                   savedY=1024, left=2560, top=768, previous=736, x=0, y=0,
                   ready=0, step=0, item=0, flag=0, action=0, hp=160)
        self.assertEqual(title.match_visit(cpu, end, 1), 18)
        for name in end:
            with self.subTest(field=name), self.assertRaisesRegex(ValueError, name):
                title.match_visit(cpu, {**end, name: end[name] ^ 1}, 1)

    @unittest.skipUnless(os.environ.get("XSHARP_TEST_X2_WINDOW_PAIR"), "Requires private X2 window runs")
    def test_private_moth_window_pair(self):
        import linux_x2_hologram as gate
        data = gate.verify(Path(os.environ["XSHARP_TEST_X2_WINDOW_PAIR"]))
        self.assertEqual(data, self.reference(gate))

    @unittest.skipUnless(os.environ.get("XSHARP_TEST_X3_TITLE_PAIR"), "Requires private X3 cold runs")
    def test_private_x3_title_pair(self):
        import linux_x3_attract as title
        data = title.verify(Path(os.environ["XSHARP_TEST_X3_TITLE_PAIR"]))
        self.assertEqual(data, self.reference(title))


if __name__ == "__main__":
    unittest.main()
