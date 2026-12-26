from collections import Counter
import os
from pathlib import Path
import struct
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_placements as source
from annotated_routines import REVISIONS, load_game, verify


def record(column, selector, param, x, y=32, flags=4, kind=3, match=0):
    return bytes([column]) + source.RECORD.pack((match << 2) | kind, y, selector, param, x | flags << 13)


class NativePlacements(unittest.TestCase):
    def test_bit_fields_last_column_and_terminal_header(self):
        data = record(2, 9, 0x81, 95, 0x82FE, 1, 2, 0x3C)
        data += source.RECORD.pack(1, 0x2222, 23, 4, 0xE040)
        data += record(4, 11, 128, 128, kind=0) + bytes([4, 98, 99])
        rows, size = source.decode_stream(data, 0x818100)
        self.assertEqual(size, len(data) - 2)
        self.assertEqual([e.address for e in rows], [0x818101, 0x818108, 0x818110])
        self.assertEqual(rows[0].exported(), dict(index=0, type=2, id=9, subtype=0x81,
                                                  x=95, y=0x82FE, match=0x3C, flags=1))
        self.assertEqual((rows[1].flags, rows[1].column, rows[1].x), (7, 2, 64))
        self.assertEqual(rows[-1].parameter, 128)

    def test_missing_terminator_and_moved_placement(self):
        data = record(2, 6, 8, 89)
        for bad in [b"", data[:-1], data, data + bytes([1]), record(3, 6, 8, 89) + bytes([3])]:
            with self.assertRaises(ValueError):
                source.decode_stream(bad, 0x818100)

    def test_directory_does_not_consume_following_data(self):
        image = bytearray(32768)
        for i in range(source.SLOTS):
            struct.pack_into("<H", image, i * 2, 0x8020 + i)
            image[32 + i] = 0xFF
        sections = source.decode_directory(image, 0x808000)
        self.assertEqual(sections[-1], (0x80802F, 1, []))
        for offset, value in ((0, 0x801F), (8, 0x8022), (30, 0x8030)):
            with self.subTest(offset=offset):
                corrupt = bytearray(image)
                struct.pack_into("<H", corrupt, offset, value)
                with self.assertRaises(ValueError):
                    source.decode_directory(corrupt, 0x808000)

    def test_export_keeps_every_field_including_the_heart_tank_mask(self):
        rows, _ = source.decode_stream(record(0, 0x0B, 128, 1, kind=0) + bytes([0]), 0x818000)
        exported = rows[0].exported()
        source.verify_events("X1", 1, rows, [exported])
        for name in exported:
            with self.subTest(name=name), self.assertRaisesRegex(ValueError, "81:8001"):
                source.verify_events("X1", 1, rows, [dict(exported, **{name: 4 if name == "subtype" else 11 + exported[name]})])
        for invalid in ([], [dict(exported, index=False)], [exported, exported]):
            with self.assertRaises(ValueError):
                source.verify_events("X1", 1, rows, invalid)

    def test_secondary_event_location(self):
        self.assertEqual(source.stream_location("X3", 14), ("11.xlevel", "events/vile-alive.json"))
        self.assertEqual(source.stream_location("X3", 11), ("11.xlevel", "events/native.json"))


@unittest.skipUnless(all(os.environ.get("XSHARP_TEST_ROM_" + g) for g in REVISIONS), "Local USA images required")
class OriginalPlacements(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.images = {g: load_game(g) for g in REVISIONS}

    def test_all_streams_and_heart_tank_order(self):
        expected = {
            "X1": ([87, 62, 417, 581], [128, 8, 2, 16, 4, 64, 32, 1]),
            "X2": ([145, 203, 529, 550], [1, 128, 64, 2, 8, 16, 4, 32]),
            "X3": ([211, 194, 673, 559], [1, 2, 4, 8, 16, 32, 64, 128])
        }
        for g, (totals, masks) in expected.items():
            sections = source.decode_directory(self.images[g], source.DIRECTORIES[g])
            counts = Counter()
            hearts = []
            for index, (_, _, rows) in enumerate(sections):
                with self.subTest(game=g, slot=index):
                    if index >= (15 if g == "X3" else 13):
                        self.assertFalse(rows)
                        continue
                    counts.update(row.kind for row in rows)
                    hearts.extend((index, row.parameter) for row in rows if row.kind == 0 and row.selector == 0x0B)
                    source.verify_events(g, index, rows, source.read_events(source.LEVELS, g, index))
            self.assertEqual([counts[k] for k in range(4)], totals)
            self.assertEqual(hearts, list(enumerate(masks, 1)))

    def test_all_placements_link_to_the_dispatch_word_in_the_correct_family(self):
        import re
        import native_placements as placements
        import native_dispatch as dispatch
        count = 0
        for game, image in self.images.items():
            slots = (dispatch.DEST / (game.lower() + ".md")).read_text(encoding="utf-8")
            events = (placements.DEST / (game.lower() + ".md")).read_text(encoding="utf-8")
            anchors = re.findall(r'<a id="([^"]+)"></a>', slots)
            self.assertEqual(len(anchors), len(set(anchors)))
            words = dict(re.findall(r'<a id="([^"]+)"></a>`[A-F0-9]{2}` \| `([0-9A-F:]+)`', slots))
            self.assertEqual(set(words), set(anchors))
            tables = {spec.family: spec for spec in dispatch.DISPATCH[game] if spec.family is not None}
            links = re.findall(r'\(\.\./native-dispatch/([a-z0-9]+)\.md#([a-z0-9-]+)\)', events)
            records = [row for _, _, rows in placements.decode_directory(image, placements.DIRECTORIES[game])
                       for row in rows]
            self.assertEqual(len(records), len(links))
            for row, (page, anchor) in zip(records, links):
                self.assertEqual(page, game.lower())
                expected = tables[row.kind].table + 2 * row.selector
                self.assertEqual(words[anchor], f"{expected >> 16:02X}:{expected & 0xFFFF:04X}")
            count += len(records)
        self.assertEqual(count, 4211)

    def test_regenerate_from_supplied_images(self):
        verify(source.reports(self.images), source.DEST)


if __name__ == "__main__":
    unittest.main()
