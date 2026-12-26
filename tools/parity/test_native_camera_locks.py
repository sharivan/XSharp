import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
import native_camera_locks as locks


class CameraStructureTests(unittest.TestCase):
    def setUp(self):
        # Three stages. The last two share a row. The two rows name one record.
        self.spec = locks.Layout(0x808000, 0x808015, 3, 0)
        self.image = bytearray.fromhex(
            "06 80 08 80 08 80 0A 80 0A 80 "
            "40 01 1E 00 40 00 10 00 02 01 00 "
            "60 1E 80 00 5E 1E 00 00")

    def test_aliases_and_ordered_commands(self):
        tables, rows, records, writes = locks.decode(self.image, self.spec)
        self.assertEqual(tables, [0x808006, 0x808008, 0x808008])
        self.assertEqual(rows[tables[1]], [0x80800A])
        self.assertEqual(len(records), 1)
        self.assertEqual(records[0x80800A], (320, 30, 64, 16, (2, 1)))
        self.assertEqual(writes[1], (0x808015, 0x1E60, 128, "right"))
        self.assertEqual(writes[2], (0x808019, 0x1E5E, 0, "left"))

    def test_pointers_and_terminators_cannot_leave_their_section(self):
        for at, value in ((0, 4), (2, 9), (6, 12), (8, 11), (20, 1), (10, 0), (18, 7)):
            changed = self.image[:]
            changed[at] = value
            if at == 10:
                changed[11] = 0
            with self.subTest(index=at), self.assertRaises(ValueError):
                locks.decode(changed, self.spec)

    def test_entry_position_does_not_come_from_the_rectangle_midpoint(self):
        tables, rows, records, _ = locks.decode(self.image, self.spec)
        marker = {"eventId": "00", "sourceParameter": "00", "x": 18, "y": 11}
        level = {"stage": 0, "placements": [marker]}
        box = {"origin": {"x": "30", "y": "16"}, "mins": {"x": "0", "y": "0"},
               "maxs": {"x": "290", "y": "48"}}
        props = {"boudingBox": box, "CameraEntryOffset": {"x": "-12", "y": "-5"}}
        entity = {"ClassName": "trigger_camera_lock", "Properties": props}
        self.assertEqual(locks.check_entities("X3", level, tables, rows, records, [entity]), 1)
        props["CameraEntryOffset"]["x"] = "145"
        with self.assertRaisesRegex(ValueError, "Different camera marker"):
            locks.check_entities("X2", level, tables, rows, records, [entity])
        del props["CameraEntryOffset"]
        with self.assertRaisesRegex(ValueError, "Different camera marker"):
            locks.check_entities("X1", level, tables, rows, records, [entity])
        props["CameraEntryOffset"] = {"x": "-12", "y": "-5"}
        self.assertEqual(locks.check_entities("X1", level, tables, rows, records, [entity]), 1)
        box["maxs"]["y"] = "49"
        with self.assertRaisesRegex(ValueError, "Different lock region"):
            locks.check_entities("X1", level, tables, rows, records, [entity])
        with self.assertRaisesRegex(ValueError, "Wrong lock count"):
            locks.check_entities("X1", level, tables, rows, records, [])

    def test_marker_must_select_a_real_record(self):
        tables, rows, records, _ = locks.decode(self.image, self.spec)
        event = {"eventId": "00", "sourceParameter": "01", "x": 200, "y": 12}
        catalog = {"levels": [{"stage": 1, "placements": [event]}]}
        with self.assertRaisesRegex(ValueError, "Unknown camera entry"):
            locks.map_markers(catalog, tables, rows, records)
        event["sourceParameter"] = "00"
        marks = locks.map_markers(catalog, tables, rows, records)
        self.assertEqual(marks[1, 0], [(200, 12)])
        records[0x80800A] = locks.Rectangle(*([8192] * 4), ())
        with self.assertRaisesRegex(ValueError, "empty camera record"):
            locks.map_markers(catalog, tables, rows, records)


@unittest.skipUnless(all(os.environ.get("XSHARP_TEST_ROM_" + g) for g in locks.LAYOUTS),
                     "Set all three ROM paths to check the native lock records")
class NativeLockTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.images = {game: asm.load_game(game) for game in locks.LAYOUTS}
        cls.catalogs = {c["game"]: c for c in asm.read_note(locks.INDEX)["games"]}

    def test_reports_regenerate(self):
        asm.verify(locks.reports(self.images), locks.DEST)

    def test_physical_rows_and_real_markers_are_distinct(self):
        expected = {"X1": (165, 163, 0, 165, 163, 3),
                    "X2": (310, 301, 0, 312, 300, 18),
                    "X3": (455, 397, 14, 405, 373, 205)}
        for game, image in self.images.items():
            tables, rows, records, writes = locks.decode(image, locks.LAYOUTS[game])
            markers = locks.map_markers(self.catalogs[game], tables, rows, records)
            placed = set()
            outside = 0
            for (stage, index), xy in markers.items():
                address = rows[tables[stage]][index]
                placed.add(address)
                right, left, bottom, top, _ = records[address]
                outside += sum(not (left <= x < right and top <= y < bottom) for x, y in xy)
            self.assertEqual((sum(map(len, rows.values())), len(records), sum(r.placeholder for r in records.values()),
                              sum(map(len, markers.values())), len(placed), outside), expected[game])
            if game == "X1":
                self.assertEqual({(addr, v) for _, addr, v, edge in writes.values() if edge is None},
                                 {(0xC0, 0x1517), (0xC9, 0x7F02)})
                self.assertEqual(rows[tables[11]][15:], [rows[tables[12]][0]] * 2)
            if game == "X2":
                self.assertEqual(rows[tables[12]], [])
                self.assertEqual(set(records) - placed, {0x82F846})
                self.assertEqual(rows[tables[8]][0x2D], 0x82F846)
                self.assertEqual(records[0x82F846], (160, 96, 704, 672, (1,)))
            if game == "X3":
                self.assertEqual(tables[11], tables[14])
                self.assertEqual(min(records), rows[tables[1]][0])
                self.assertEqual(len(set(records) - set().union(*map(set, rows.values()))), 1)


if __name__ == "__main__":
    unittest.main()
