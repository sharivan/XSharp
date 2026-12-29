"""P04 and B61. Verify X2 Gas Pipe lifetimes, queue timing and the late-position control."""

import json
import os
from pathlib import Path
import unittest

import native_x2_stag_vents as v


def receipt():
    return json.loads(v.DEST.with_suffix(".json").read_bytes())


class VentTests(unittest.TestCase):
    def test_frame_rejects_unobserved_high_memory(self):
        initial = bytearray(8192)
        initial[0x0E66] = 129
        ram = v.Frame(initial)
        self.assertEqual(ram.get(0x7E0E66), 129)
        ram[0x7E0E66] = 1
        self.assertEqual((initial[0x0E66], ram.get(0x7E0E66)), (129, 1))
        with self.assertRaises(ValueError):
            ram.get(0x7F823D)
        ram[0x7F823D] = 19
        self.assertEqual(ram.get(0x7F823D), 19)

    def test_the_two_complete_burns_have_different_display_lengths(self):
        data = receipt()
        self.assertEqual([f["span"][2] for f in data["fires"]], [80, 105, 55, 105])
        self.assertEqual([f["span"][1]-f["span"][0]+1 for f in data["fires"]], [80, 105, 57, 107])
        self.assertEqual(sum(n for _, n in data["observed"]["held"]), 54)
        self.assertEqual(64*data["calls"]["slots"], 756224)
        self.assertEqual(data["observed"]["occupied"]*64, 759680)

    def test_queue_controls_change_one_byte_and_keep_the_gas_descriptor(self):
        first, second, third, fourth = receipt()["fires"]
        for event in (first, fourth):
            self.assertGreater(event["target"], event["pipe"])
            self.assertEqual(event["change"][0], event["target"]+32)
            self.assertEqual(event["descriptor"], 0xC800+event["change"][2])
        for event in (second, third):
            self.assertEqual(event["change"], [event["pipe"]+14, 0, 1])
            self.assertEqual(event["prior"], [0, 129])
        for event in (first, second, third, fourth):
            self.assertEqual(event["compare"][1], [event["target"], 0x1F, event["descriptor"], 0])

    def test_tail_equality_and_the_later_morgun_position(self):
        _, early, late = receipt()["fires"][1]["geometry"]
        self.assertEqual(v.geometry_hits(early), (True, True))
        self.assertEqual(v.geometry_hits(late), (True, False))
        for fraction in (0, 80, 255):
            self.assertEqual(v.geometry_hits([13, 21, 27, 21, 96, fraction]), (True, False))
            self.assertEqual(v.geometry_hits([13, 22, 27, 21, 96, fraction]), (False, False))
        self.assertEqual(v.geometry_hits([13, 20, 27, 21, 96, 255]), (True, True))

    def test_original_and_deliberately_armed_controls_are_separate(self):
        cases = receipt()["descent"]
        self.assertEqual([r[1] for r in cases if r[5]], [0x0E58]*3)
        self.assertTrue(all(r[6] == 18 for r in cases))
        self.assertEqual([(i, d) for i, d, *rest in cases if rest[-1] == 144], [(499, 0xD98), (500, 0xD98)])
        frozen, forced, free, both = receipt()["withdrawn"]["cases"]
        self.assertEqual([row[0] for row in (frozen, forced, free, both)], [False, True, False, False])
        self.assertEqual(frozen[1][:3], forced[1][:3])
        self.assertEqual(free[1], both[1])

    def test_report_and_changed_dependencies(self):
        self.assertEqual(v.render(receipt()), v.DEST.with_suffix(".md").read_text(encoding="utf-8"))
        for path in (("observed", "held", 1, 1), ("observed", "occupied"), ("observed", "morgun"),
                     ("observed", "placements", 11, 1), ("observed", "phases", "gas"),
                     ("calls", "eligible"), ("calls", "instructions"), ("calls", "contacts"),
                     ("winners", "1F"), ("fires", 3, "compare", 1, 3), ("fires", 2, "prior", 0),
                     ("fires", 1, "change", 0), ("fires", 0, "geometry", 1, 2),
                     ("fires", 2, "span", 1), ("fires", 1, "end", 2), ("fires", 0, "countdown", 1),
                     ("players", 1, 4), ("late", 1, 2), ("descent", 3, 6), ("withdrawn", "cases", 0, 1, 2)):
            bad = receipt()
            item = bad
            for part in path[:-1]:
                item = item[part]
            item[path[-1]] += 1
            with self.subTest(path=path), self.assertRaises(ValueError):
                v.verify(bad)


@unittest.skipUnless(os.getenv("XSHARP_TEST_SCENE_DIR"), "Requires the pinned Stag recording")
class ObservedVents(unittest.TestCase):
    def test_recover_all_markers_and_occupations(self):
        frames = list(v.samples(Path(os.environ["XSHARP_TEST_SCENE_DIR"])))
        self.assertEqual(v.observed(frames), receipt()["observed"])
        self.assertEqual(v.player(frames), receipt()["players"])
        frames[421] = bytearray(frames[421])
        frames[421][0x0E58+32] ^= 1
        with self.assertRaises(ValueError):
            v.observed(frames)


@unittest.skipUnless(os.getenv("XSHARP_TEST_SCENE_DIR") and os.getenv("XSHARP_TEST_ROM_X2"),
                     "Requires the pinned X2 USA image and Stag recording")
class PrivateDispatch(unittest.TestCase):
    def test_every_gas_pipe_from_the_preceding_sample(self):
        root = Path(os.environ["XSHARP_TEST_SCENE_DIR"])
        self.assertEqual(v.evidence(v.asm.load_game("X2"), root), receipt())


if __name__ == "__main__":
    unittest.main()
