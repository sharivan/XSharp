"""P04 and B61. Cover Stag enemy slots, repeated admission and independent controls."""

import json
import os
from pathlib import Path
import unittest

import native_x2_stag_actors as actors


def receipt():
    return json.loads(actors.DEST.with_suffix(".json").read_bytes())


class ActorHistory(unittest.TestCase):
    def test_four_identities_cover_every_measured_occupation(self):
        data = receipt()
        actors.verify(data)
        pipes = json.loads(actors.vents.DEST.with_suffix(".json").read_bytes())
        census = data["observed"]
        self.assertEqual(census["occupied"][-1], pipes["observed"]["occupied"])
        self.assertEqual(census["occupied"][1], pipes["observed"]["morgun"])
        self.assertEqual(sum(census["held"]), 78)
        self.assertEqual(sum(census["occupied"]), 19334)
        self.assertEqual(sum(data["visits"])+pipes["calls"]["slots"]+sum(census["held"])+1, 19334)
        self.assertEqual(sum(census["links"]), data["visits"][2])

    def test_a_duplicate_can_return_in_another_slot(self):
        rows = receipt()["camera"]
        self.assertEqual(len(rows), 27)
        self.assertEqual(sum(int(prior == after != 0) for _, prior, after, *_ in rows), 18)
        self.assertEqual([r for r in rows if r[1] and r[2] and r[1] != r[2]], [[2993, 0xDD8, 0xE98, 456, 452, 2]])
        self.assertEqual([i for i, *_, n in rows if not n], [1849, 1862, 2980, 2994])
        self.assertEqual(sum(1 for _, prior, *_ in rows if prior), 23)

    def test_separate_random_and_weapon_boundaries(self):
        data = receipt()
        self.assertEqual([i for i, _, a, b in data["rng"] if a != b], [223, 393, 683, 1283, 1698, 1865])
        self.assertEqual(sorted(row["marker"] for row in data["hits"]), [70, 71, 76, 79, 86, 87])
        for item in data["hits"]:
            self.assertEqual(item["before"][2:], [1, 1])
            if item["display"] == 2055:
                self.assertEqual(item["shape"], [[0x88, 2, 0xC85F, 1, 1, False], [0x8C, 4, 0xC823, 128, 0, True]])
            elif "shape" in item:
                self.assertTrue(all(entry[-1] for entry in item["shape"]))

    def test_observed_and_derived_data_are_checked(self):
        self.assertEqual(actors.render(receipt()), actors.DEST.with_suffix(".md").read_text(encoding="utf-8"))
        for path in (("observed", "held", 2), ("observed", "links", 0), ("observed", "spans", 1, 3),
                     ("visits", 1), ("counts", "duplicates"), ("counts", "instructions"), ("camera", 3, 4),
                     ("camera", 25, 2), ("rng", 1, 3), ("exit", 1, 4), ("transfer", 2), ("hits", 3, "body", 0),
                     ("hits", 1, "hit", 2), ("hits", 5, "orientation", 1), ("hits", 5, "shape", 0, 5)):
            data = receipt()
            v = data
            for field in path[:-1]:
                v = v[field]
            v[path[-1]] += 1
            with self.subTest(path=path), self.assertRaises(ValueError):
                actors.verify(data)

    def test_unknown_data_stays_unavailable(self):
        sample = bytearray(actors.vents.LOW)
        ram = actors.ActorRAM(sample, {0x7F81FE: 2})
        self.assertEqual(ram.get(0x7F81FE), 2)
        ram[0x7F81FE] = 7
        self.assertEqual(ram.get(0x7F81FE), 7)
        with self.assertRaises(ValueError):
            ram.get(0x7F81FF)


@unittest.skipUnless(os.getenv("XSHARP_TEST_SCENE_DIR"), "Requires Stag Final Climb")
class Observations(unittest.TestCase):
    def test_all_held_and_pending_slots(self):
        memory = list(actors.vents.samples(Path(os.environ["XSHARP_TEST_SCENE_DIR"])))
        self.assertEqual(actors.observed(memory), receipt()["observed"])
        memory[216] = bytearray(memory[216])
        memory[216][0x0D18+19] ^= 1
        with self.assertRaises(ValueError):
            actors.observed(memory)


@unittest.skipUnless(os.getenv("XSHARP_TEST_SCENE_DIR") and os.getenv("XSHARP_TEST_ROM_X2"),
                     "Requires the pinned X2 USA image and Stag recording")
class PrivateDispatch(unittest.TestCase):
    def test_all_remaining_dispatches(self):
        root = Path(os.environ["XSHARP_TEST_SCENE_DIR"])
        self.assertEqual(actors.evidence(actors.vents.asm.load_game("X2"), root), receipt())


if __name__ == "__main__":
    unittest.main()
