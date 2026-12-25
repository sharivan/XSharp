import json
import os
from pathlib import Path
import sys
from tempfile import TemporaryDirectory
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
import native_events as events


class EventBridgeTests(unittest.TestCase):
    def setUp(self):
        self.tmp = TemporaryDirectory()
        self.addCleanup(self.tmp.cleanup)
        self.folder = Path(self.tmp.name)
        self.image = bytes.fromhex("22 0A 80 80 60 22 0A 80 80 60 6B")
        self.note = {
            "id": "x1-event-00", "game": "X1",
            "blocks": [{"at": at, "count": n, "m": 8, "x": 8, "notes": {}}
                       for at, n in [("808000", 2), ("808005", 2), ("80800A", 1)]],
            "pointers": [{"at": f"{i + 1:06X}", "target": "80800A", "width": 3, "use": f"{i:06X}"}
                         for i in (0x808000, 0x808005)]
        }

    def run_check(self):
        (self.folder / "x1-event-00.json").write_text(json.dumps(self.note), encoding="utf-8")
        destinations = [(0x808000, 0x80800A), (0x808005, 0x80800A)]
        return events.verify_handler("X1", self.image, 0, destinations, self.folder)

    def test_multiple_bridges_can_share_a_handler(self):
        self.assertEqual(self.run_check(), "../native-code/x1/x1-event-00.md")

    def test_missing_pointer_for_second_bridge(self):
        self.note["pointers"].pop()
        with self.assertRaisesRegex(ValueError, "Missing long pointer"):
            self.run_check()

    def test_missing_first_instruction_at_shared_destination(self):
        self.note["blocks"].pop()
        with self.assertRaisesRegex(ValueError, "Incomplete entry"):
            self.run_check()

    def test_missing_return_after_long_call(self):
        self.note["blocks"][0]["count"] = 1
        with self.assertRaisesRegex(ValueError, "Incomplete entry"):
            self.run_check()


@unittest.skipUnless(all(os.environ.get("XSHARP_TEST_ROM_" + game) for game in asm.REVISIONS),
                     "Set all three local ROM paths to check the dispatch and placements")
class NativeEventTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.images = {game: asm.load_game(game) for game in asm.REVISIONS}

    def test_generated_inventory_has_matching_reviews_and_hashes(self):
        reports = events.reports(self.images)
        asm.verify(reports, events.DEST)
        for group in json.loads(reports["ranges.json"])["entries"]:
            self.assertEqual(group["romSha1"], asm.REVISIONS[group["game"]])
            for span in group["ranges"]:
                at = int(span["address"].replace(":", ""), 16)
                self.assertEqual(asm.receipt(self.images[group["game"]], at, span["length"]), span)

    def test_directory_aliases_and_placement_limits(self):
        totals = {"X1": (30, 0, 26, 417), "X2": (21, 7, 17, 529), "X3": (22, 2, 17, 673)}
        for catalog in asm.read_note(events.INDEX)["games"]:
            game = catalog["game"]
            root = asm.ROOT / "XSharp.LevelSandbox/Assets/Levels" / game
            table, counts = events.resolve_directory(game, self.images[game], catalog, root)
            self.assertEqual(len(table), 35)
            handlers = {p for _, _, p in table if p is not None}
            self.assertEqual((len(handlers), sum(p is None for _, _, p in table),
                              len(counts), sum(sum(c.values()) for c in counts.values())), totals[game])
            self.assertTrue(all(table[i][2] is not None for i in counts))
            self.assertEqual(len({table[i][2] for i in range(0x15, 0x1B)}), 1)
            if game == "X3":
                self.assertEqual(sum(c[14] for c in counts.values()), 35)
                self.assertEqual(table[7][2], table[8][2])
                self.assertEqual(table[7][2], 0x39B6C4)
            if game == "X1":
                self.assertNotIn(0x0A, counts)
                self.assertIsNotNone(table[0x0A][2])

    def test_mutated_parameters_are_detected(self):
        catalog = asm.read_note(events.INDEX)["games"][0]
        item = catalog["levels"][0]["placements"][0]
        item["sourceParameter"] = f"{int(item['sourceParameter'], 16) ^ 1:02X}"
        root = asm.ROOT / "XSharp.LevelSandbox/Assets/Levels/X1"
        with self.assertRaisesRegex(ValueError, "Changed X1"):
            events.resolve_directory("X1", self.images["X1"], catalog, root)


if __name__ == "__main__":
    unittest.main()
