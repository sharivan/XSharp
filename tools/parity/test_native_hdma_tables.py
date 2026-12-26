"""Bounded HDMA record sizing, line retention and publication sequences."""
from collections import Counter
from hashlib import sha256
import json
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_hdma_tables as hdma
from native_hdma_tables import asm, Direct, direct


class TableBounds(unittest.TestCase):
    def test_prefix_may_end_before_a_count_or_inside_a_repeated_transfer(self):
        data = bytes((2, 11, 12, 0x83, 21, 22, 23, 24, 25, 26, 0))
        self.assertEqual(direct(data, 2), Direct(11, 5, 2, 4, True))
        self.assertEqual(direct(data, 2, lines=1), Direct(3, 1, 1, 1, False))
        self.assertEqual(direct(data, 2, lines=2), Direct(3, 2, 1, 1, False))
        self.assertEqual(direct(data, 2, lines=4), Direct(8, 4, 2, 3, False))
        self.assertEqual(direct(data, 2, lines=5), Direct(10, 5, 2, 4, False))
        self.assertEqual(direct(data, 2, lines=6), Direct(11, 5, 2, 4, True))

    def test_validation_stops_at_the_first_unavailable_field(self):
        with self.assertRaisesRegex(ValueError, "count"):
            direct(bytes((1, 2)), 1)
        with self.assertRaisesRegex(ValueError, "transfer"):
            direct(bytes((0x82, 2, 3, 4)), 2)
        with self.assertRaisesRegex(ValueError, "parameters"):
            direct(bytes(1), 0)
        with self.assertRaisesRegex(ValueError, "parameters"):
            direct(bytes(1), 2, lines=257)
        with self.assertRaisesRegex(ValueError, "Overlapping"):
            hdma._ranges(bytes(20), {"a": {(0x8000, 8)}, "b": {(0x808004, 4)}})
        with self.assertRaisesRegex(ValueError, "revision"):
            hdma.describe("X1", bytes(1))

    def test_component_latches_retain_each_unselected_component(self):
        # Synthetic enable bits. The third command has no component enables at all.
        data = bytes((1, 0xE3, 2, 0x25, 1, 0, 1, 0xC7, 0))
        self.assertEqual(hdma._latches(data, 6), [(3, 3, 3)] + [(5, 3, 3)] * 3 + [(5, 7, 7)] * 2)
        with self.assertRaisesRegex(ValueError, "one-write"):
            hdma._latches(bytes((0x82, 0, 0)), 2)


@unittest.skipUnless(all(os.environ.get("XSHARP_TEST_ROM_" + game) for game in hdma.GAMES),
                     "Requires the three approved USA images")
class PublishedTables(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.images = {game: asm.load_game(game) for game in hdma.GAMES}
        files = hdma.documents(cls.images)
        cls.reports = {game: json.loads(files[f"{game.lower()}.json"]) for game in hdma.GAMES}
        cls.x1 = cls.reports["X1"]

    def test_distinct_receipts_and_specific_unread_positions(self):
        for game, report in self.reports.items():
            image = self.images[game]
            seen = set()
            sizes = Counter()
            for span in report["ranges"]:
                start = int(span["fileOffset"], 16)
                run = range(start, start + span["length"])
                self.assertTrue(seen.isdisjoint(run))
                seen.update(run)
                self.assertEqual(asm.offset(int(span["address"].replace(":", ""), 16)), start)
                self.assertEqual(sha256(image[run.start:run.stop]).hexdigest(), span["sha256"])
                sizes[span["kind"]] += len(run)
            if game == "X1":
                self.assertEqual(len(seen), 2448)
                self.assertEqual((sizes["sceneColor"], sizes["sceneDirectory"], sizes["equipment"]), (819, 40, 160))
                self.assertEqual((sizes["window"], sizes["descriptor"], sizes["transition"]), (52, 24, 384))
                self.assertEqual((sizes["palette"], sizes["resource"], sizes["panel"]), (9, 48, 629))
                # Cropped command, released pointer's program, skipped selector zero, six unclaimed bytes.
                for addr in (0x868A81, 0x868CFF, 0x868D13, 0x869C07, 0x869E9C, 0x869EA1):
                    self.assertNotIn(asm.offset(addr), seen)
                self.assertIn(asm.offset(0x869E9B), seen)
            else:
                self.assertEqual(sizes, {"descriptor": 7, "staging": 73})

    def test_all_four_clock_residues_and_terminal_release(self):
        scene = self.x1["scene"]
        self.assertEqual(scene["ticksToRelease"], [80, 79, 78, 77])
        first, *middle, last = scene["tables"]
        self.assertEqual((first["address"], first["publications"]), ("86:89B0", [8, 7, 6, 5]))
        self.assertEqual([e["publications"] for e in middle], [[4, 4, 4, 4]] * 18)
        self.assertEqual((last["word"], last["address"], last["published"], last["credited"]),
                         ("86:89AE", "86:8CFF", False, 0))
        self.assertEqual(sum(t["length"] for t in scene["tables"]), 868)
        self.assertEqual(sum(t["bytesFor224"] for t in scene["tables"]), 839)
        self.assertEqual(sum(t["retainedLines"] for t in scene["tables"]), 45)
        self.assertEqual([a["address"] for a in scene["armor"]], ["86:88E8", "86:8910", "86:8938", "86:8960"])

    def test_sampling_before_clear_requires_both_pending_flags_clear(self):
        image = self.images["X1"]
        self.assertEqual(hdma._preclear(image, 0, 0), (0, 0x32, 0x868CFF, 0x86))
        for mask in (1, 0x80, 255):
            self.assertIsNone(hdma._preclear(image, mask, 0))
            self.assertIsNone(hdma._preclear(image, 0, mask))

    def test_last_available_descriptor_and_invalid_eighth_slot(self):
        image = self.images["X1"]
        series = hdma.scene_visits(image, 3, occupied=6)
        self.assertEqual(len(series), 78)
        self.assertEqual([e["updated"] for e in series if e["updated"] is not None], list(range(20)))
        self.assertEqual([(s["pointer"], s["active"]) for s in series[-2:]],
                         [("86:8CE6", True), ("86:8CFF", False)])
        with self.assertRaisesRegex(ValueError, "free HDMA slot"):
            hdma.scene_visits(image, 1, occupied=7)

    def test_progress_inventories_and_the_two_impossible_modifier_pairs(self):
        self.assertEqual(self.x1["progress"], dict(
            masks=256, regularSelections=2048, modified=1024, unmodified=1024, uniqueRebuilds=510,
            stageBits=["01", "80", "04", "08", "10", "40", "20", "02"]))
        cpu = hdma.Board(self.images["X1"])
        hdma._start_board(cpu, 1, 1)
        cpu.run(0x80BDC2, stop=(0x80BDC5,))
        self.assertEqual(cpu.byte(hdma.SCENE + 14), 16)
        self.assertEqual((cpu.word(0xB29), cpu.word(0xAD9)), (0x9BB7, 0x9BB7))
        cpu.run(0x80BFE1)
        self.assertEqual((cpu.word(0xB29), cpu.word(0xAD9)), (0x9BC7, 0x9BB7))
        hdma.display(cpu)
        self.assertEqual(cpu.word(0xAD9), 0x9BC7)

    def test_step_counts_address_reset_and_opposite_end_transitions(self):
        phase = self.x1["transition"]
        self.assertEqual(phase["channels"], [6, 5, 4, 3])
        self.assertEqual(phase["opening"], [7 - i // 3 for i in range(1, 24)])
        self.assertEqual(phase["closing"], [min(7, i // 3) for i in range(25)])
        for step, addresses in enumerate(phase["sourceAtStep"]):
            self.assertEqual(addresses, [asm.label(0x869EA2 + 32 * step)] * 3 + [asm.label(0x869FA2 + 16 * step)])

    def test_cursor_routes_and_panel_dma_through_the_first_end_marker(self):
        board = self.x1["board"]
        self.assertEqual([r["page"] for r in board["routes"]], [0, 2, 4])
        for route in board["routes"]:
            self.assertEqual(sorted(route["visited"]), list(range(16)))
        self.assertEqual(sum(row["cells"] for row in board["streams"]), 549)
        self.assertEqual([row["firstEnd"] for row in board["streams"]], [222, 240, 234, 222, 210, 234, 237, 216])
        for row in board["streams"]:
            self.assertEqual(row["firstEnd"], 3 * row["cells"] + 21)
            self.assertEqual(row["length"], row["cells"] + row["breaks"] + 1)
        pause = self.x1["pause"]
        self.assertEqual([row["lines"] for row in pause], [56, 72, 88, 104, 120] * 2 + [160, 160, 184, 184])
        self.assertEqual([row["address"] for row in pause[10:]], ["86:A0BF", "86:A0D9", "86:A0CC", "86:A0E6"])

    def test_same_73_byte_lists_and_different_adjacent_counts_keep_the_same_rows(self):
        controls = []
        for game, spill, enable in (("X2", 56, "C0"), ("X3", 127, "40")):
            r = self.reports[game]
            self.assertEqual((r["staged"], r["published"], r["encodedRows"], r["publishedRows"]), (73, 64, 217, 213))
            self.assertEqual((r["adjacentCount"], r["adjacentEnables"], r["enable"]), (spill, 0, enable))
            self.assertEqual(r["differentFromFullList"], list(range(213, 224)))
            data, live = hdma._later_setup(game, self.images[game])
            self.assertTrue(data[:64] == live[:64])
            self.assertFalse(data[64:66] == live[64:66])
            controls.append(hdma._latches(live, 224))
        self.assertTrue(controls[0] == controls[1])


if __name__ == "__main__":
    unittest.main()
