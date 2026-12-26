"""Door lookup, domain, collision alias and DMA boundary regressions."""
from collections import Counter
from dataclasses import replace
from hashlib import sha256
import json
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_door_maps as doors
from native_door_maps import asm, patch


class DoorReceiptTests(unittest.TestCase):
    def test_vram_wrap_and_right_screen(self):
        self.assertEqual([doors.vram_word(x, 0) for x in (0, 15, 16, 255, 256, 511, 512)],
                         [0x5000, 0x5000, 0x5002, 0x501E, 0x5400, 0x541E, 0x5000])
        self.assertEqual(doors.vram_word(7176, 423), doors.vram_word(7176, 679))
        self.assertEqual(doors.vram_word(511, 255), 0x57DE)

    def test_wrong_revision_is_rejected_before_reading_packages(self):
        with self.assertRaisesRegex(ValueError, "revision"):
            doors.describe("X3", b"")


@unittest.skipUnless(all(os.environ.get("XSHARP_TEST_ROM_" + g) for g in doors.GAMES),
                     "Requires all three pinned USA images")
class NativeDoorTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.images = {game: asm.load_game(game) for game in doors.GAMES}
        cls.files = doors.documents(cls.images)
        cls.reports = {g: json.loads(cls.files[g.lower() + ".json"]) for g in cls.images}
        cls.directory = {g: doors.decode_directory(im, doors.DIRECTORIES[g]) for g, im in cls.images.items()}

    def door(self, game, stage, index, *, alternate=False):
        cpu = doors.DoorProbe(self.images[game], game, stage, alternate)
        event = self.directory[game][stage][2][index]
        self.assertEqual((event.index, event.kind), (index, 0))
        return cpu, event

    def test_effective_data_receipts_and_existing_layout_intersections(self):
        for game, expected in (("X1", (264, 66, 848, 109, 921)),
                               ("X2", (348, 114, 1056, 132, 1116)),
                               ("X3", (408, 132, 1016, 129, 1136))):
            with self.subTest(game=game):
                report = self.reports[game]
                image = self.images[game]
                seen, old, tally = set(), set(), Counter()
                for row in report["ranges"]:
                    off = int(row["fileOffset"], 16)
                    self.assertEqual(asm.offset(asm.address(row["address"].replace(":", ""))), off)
                    end = off + row["length"]
                    self.assertEqual(sha256(image[off:end]).hexdigest(), row["sha256"])
                    self.assertTrue(seen.isdisjoint(range(off, end)))
                    seen.update(range(off, end))
                    tally[row["kind"]] += row["length"]
                for row in report["overlaps"]:
                    off = int(row["fileOffset"], 16)
                    old.update(range(off, off + row["length"]))
                self.assertTrue(old <= seen)
                self.assertEqual((len(seen), len(old)), (report["bytes"], report["sharedBytes"]))
                self.assertEqual(tuple(tally[k] for k in doors.KINDS) + (len(old),), expected)
                if game == "X1":
                    self.assertEqual(len(seen.intersection(range(0x35892, 0x35D21))), 330)
                    self.assertTrue(seen.isdisjoint(range(0x35A03, 0x35A0F)))

    def test_placements_against_exported_patterns_and_live_selectors(self):
        expected = {"X1": (30, 28, 28, 36, 1278), "X2": (30, 21, 22, 30, 1080), "X3": (65, 40, 65, 74, 2640)}
        for game, report in self.reports.items():
            base = [c for c in report["cases"] if "progressByte" not in c]
            self.assertEqual((len(base), sum(c["selector"] == "07" for c in base),
                              sum(c["package"] == "matched" for c in base),
                              report["scenarios"], report["queueEntries"]), expected[game])
            self.assertEqual(len(set((c["stage"], c["event"]) for c in base)), report["placements"])
            for case in report["cases"]:
                self.assertEqual(case["editedCells"] * 2, case["dmaCommands"])
                if "progressByte" in case:
                    before = next(c for c in base if (c["stage"], c["event"]) == (case["stage"], case["event"]))
                    self.assertEqual((case["opening"], case["closing"]), (before["opening"], before["closing"]))
        secondary = [c for c in self.reports["X3"]["cases"] if c["stage"] == 14]
        self.assertEqual([(c["directory"], c["closing"]) for c in secondary], [(16, "06:D5F3")] * 5)

    def test_open_then_close_cross_scene_order_and_alias_material(self):
        p, event = self.door("X1", 1, 60)
        self.assertEqual(p.cell(7176, 679), p.cell(7176, 423))
        self.assertEqual(p.cell(7176, 423), (20, 0x7E4940))
        self.assertEqual(p.terrain_at(7176, 423), (337, 0x3D))
        first = patch(p, event, "initial")
        self.assertEqual(first.order, (0, 1, 2, 3, 4, 5))
        self.assertEqual(first.destinations[::2], (0x565E, 0x569E, 0x56DE, 0x5240, 0x5280, 0x52C0))
        self.assertEqual(p.terrain_at(7176, 423), (595, 0x0D))
        self.assertEqual(first, patch(p, event, "repeat"))
        last = patch(p, event, "restore")
        self.assertEqual(last.order, (0, 3, 1, 4, 2, 5))
        self.assertEqual(last.destinations[::2], (0x565E, 0x5240, 0x569E, 0x5280, 0x56DE, 0x52C0))
        self.assertEqual(p.terrain_at(7176, 423), (337, 0x3D))

    def test_excluding_a_descriptor_does_not_suppress_foreground_changes(self):
        for game, event in (("X1", 60), ("X2", 150)):
            p, event = self.door(game, 1, event)
            self.assertEqual(p.terrain_at(event.x, event.y)[1], 0x3D)
            result = patch(p, event, "repeat", (event.x + 33, event.y))
            self.assertEqual((result.visible, result.destinations), ((), ()))
            self.assertEqual(p.proof.counts["map"], 0)
            self.assertEqual(p.terrain_at(event.x, event.y)[1], 0x0D if game == "X1" else 0)
            self.assertEqual(p.word(p.spec.cursor), 0)

    def test_camera_clips_the_unrounded_coordinate_on_all_edges(self):
        for game, stage, index in (("X1", 1, 60), ("X2", 1, 150), ("X3", 0, 76)):
            p, event = self.door(game, stage, index)
            full = (0, 1, 2, 3, 4, 5)
            for dx, dy, cells in (
                    (-33, 0, ()), (-17, 0, (3, 4, 5)), (-16, 0, full), (255, 0, full),
                    (256, 0, (0, 1, 2)), (271, 0, (0, 1, 2)), (272, 0, ()),
                    (0, -33, ()), (0, -32, (2, 5)), (0, -16, (1, 2, 4, 5)), (0, 223, full),
                    (0, 224, (0, 1, 3, 4)), (0, 240, (0, 3)), (0, 256, ())):
                with self.subTest(game=game, dx=dx, dy=dy):
                    r = patch(p, event, "initial", (event.x - dx, event.y - dy))
                    self.assertEqual((r.visible, len(r.destinations)), (cells, 2 * len(cells)))

    def test_special_gate_closes_only_the_first_strip(self):
        p, event = self.door("X1", 5, 99)
        self.assertEqual((event.selector, event.parameter), (0x16, 0x16))
        opened = patch(p, event, "initial")
        self.assertEqual(opened.source, 0x86DA1B)
        right = p.terrain_at(event.x + 16, event.y)
        closed = patch(p, event, "restore")
        self.assertEqual((closed.source, closed.order, len(closed.destinations)), (0x86DBB6, (0, 1, 2), 6))
        self.assertEqual(right, p.terrain_at(event.x + 16, event.y))
        self.assertEqual(p.terrain_at(event.x, event.y), (130, 0x3D))

    def test_x2_hatch_uses_y_anchor_and_secondary_room_gate_uses_its_own_tables(self):
        p, e = self.door("X2", 0, 71)
        row = patch(p, e, "initial")
        self.assertEqual((row.source, row.requested), (0x06E365, (0,) * 6))
        self.assertEqual(p.word(p.spec.slot + 0x1A), e.y)
        self.assertEqual(row.destinations[::2], (0x53CE, 0x53D0, 0x53D2, 0x500E, 0x5010, 0x5012))
        self.assertEqual(patch(p, e, "restore").requested, (22, 23, 24) * 2)
        p, e = self.door("X2", 1, 110)
        self.assertEqual((e.selector, e.parameter), (0x11, 0x80))
        self.assertEqual(patch(p, e, "initial").source, 0x06E519)
        self.assertEqual(patch(p, e, "restore").source, 0x06E3C3)

    def test_x3_initial_gate_and_five_bit_restore_exception(self):
        p, e = self.door("X3", 10, 43)
        before = p.terrain_at(e.x, e.y + 16)
        self.assertIsNone(patch(p, e, "initial").source)
        self.assertEqual(p.terrain_at(e.x, e.y + 16), before)
        self.assertEqual(patch(p, e, "repeat").source, 0x06D677)
        self.assertNotEqual(p.terrain_at(e.x, e.y + 16), before)
        patch(p, e, "restore")
        self.assertEqual(p.terrain_at(e.x, e.y)[1], 0x3D)
        p, e = self.door("X3", 9, 32)
        self.assertEqual(patch(p, e, "initial").source, 0x06D71F)
        for param in (0x11, 0x31, 0x51, 0x91, 0xF1):
            self.assertIsNone(patch(p, replace(e, parameter=param), "restore").source)
        self.assertEqual(p.terrain_at(e.x, e.y), (0, 0))
        self.assertEqual(patch(p, replace(e, parameter=0x12), "restore").source, 0x06D5D5)
        self.assertEqual(p.terrain_at(e.x, e.y)[1], 0x3D)

    def test_x3_one_edit_changes_the_other_two_owners_and_restores_a_different_left_cell(self):
        p, e = self.door("X3", 10, 105)
        points = [(5384, 1703), (5384, 1959), (5640, 1447)]
        self.assertEqual({p.cell(*xy) for xy in points}, {(27, 0x7E5F40)})
        self.assertEqual(p.terrain_at(e.x, e.y)[1], 0x3B)
        patch(p, e, "initial")
        self.assertEqual({p.terrain_at(*xy)[1] for xy in points}, {0})
        patch(p, e, "restore")
        self.assertEqual({p.terrain_at(*xy)[1] for xy in points}, {0x3D})
        self.assertEqual(p.terrain_at(e.x, e.y)[1], 0x3D)


if __name__ == "__main__":
    unittest.main()
