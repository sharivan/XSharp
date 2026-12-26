"""Structural checks and independent replay of the native screen producers."""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_screen_transfers as screens
import native_lookup
import audit_research_symbols as audit


class ScreenGrammar(unittest.TestCase):
    def test_self_reference_unaligned_table_and_target_past_limit(self):
        for data in ("00 80", "03 80 05 80", "0A 80", "04 80 02 80"):
            with self.subTest(data=data), self.assertRaises(ValueError):
                screens.pointers(bytes.fromhex(data), 0x808000, 0x808008)

    def test_source_low_bit_is_independent_of_the_odd_count_terminator(self):
        data = bytes.fromhex("02 00 00 10 01 00 7F 03 20")
        rows, end = screens.direct(data, 0x808000, 0x808008)
        self.assertEqual(end, 0x808007)
        self.assertEqual((rows[0]["size"], rows[0]["source"]), (2, "7F:0001"))
        with self.assertRaisesRegex(ValueError, "Strict crossing"):
            screens.direct(bytes.fromhex("02 00 00 10 FF FF 7F 01 00"), 0x808000, 0x808008)
        with self.assertRaisesRegex(ValueError, "Invalid direct list"):
            screens.direct(bytes(9), 0x808000, 0x808008)

    def test_inline_bound_and_truncated_packet(self):
        data = bytes([125])+bytes(129)
        rows, end = screens.packets(data, 0x808000, 0x808000+len(data))
        self.assertEqual((rows[0]["words"], end), (125, 0x808081))
        for count in (126, 255, 1):
            with self.assertRaises(ValueError):
                screens.packets(bytes([count])+bytes(4+count), 0x808000, 0x808000+4+count)


@unittest.skipUnless(all(os.environ.get("XSHARP_TEST_ROM_"+g) for g in screens.PROFILES),
                     "Requires all pinned images")
class ScreenPrograms(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.images = {g: screens.asm.load_game(g) for g in screens.PROFILES}
        cls.data = {g: screens.catalogue(g, im) for g, im in cls.images.items()}

    def test_receipts_cover_all_programs_and_separate_opaque_inputs(self):
        screens.asm.verify(screens.documents(self.data), screens.DEST)
        for g, expected in {"X1": (67, 121, 64, 43, 20184), "X2": (84, 180, 85, 47, 12832),
                            "X3": (84, 180, 85, 95, 24864)}.items():
            report = self.data[g]
            inline, dma = report["inline"], report["direct"]
            self.assertEqual((sum(map(bool, inline["slots"])), inline["commands"],
                              sum(map(bool, dma["slots"])), dma["commands"], report["opaqueBytes"]), expected)
            union = set()
            for game, addr, length, digest in audit.evidence_ranges(report, g):
                self.assertEqual(game, g)
                bus = screens.snes(addr) if isinstance(addr, str) else addr
                audit.verify(self.images[g], bus, length, digest, g)
                pos = screens.asm.offset(bus)
                union.update(range(pos, pos+length))
            self.assertEqual(len(union), sum(report[k] for k in ("controlBytes", "inlineBytes", "opaqueBytes")))

    def test_directories_with_pointer_to_next_region_never_submit_that_data(self):
        d, im = self.data["X1"], self.images["X1"]
        self.assertEqual(d["direct"]["slots"][64:], [None]*16)
        for mode, index in [("inline", 15), ("direct", 64), ("rectangles", 20)]:
            with self.assertRaisesRegex(ValueError, "Selector"):
                screens.probe(im, d, mode, index)

    def test_x2_and_x3_all_programs_and_both_packet_modes(self):
        for game in ("X2", "X3"):
            screens.replay(self.images[game], self.data[game])

    def test_x1_alias_and_cursor_wrap_on_final_write(self):
        d, im = self.data["X1"], self.images["X1"]
        a, b = [screens.probe(im, d, "rectangles", i) for i in (7, 8)]
        self.assertEqual(a.writes, b.writes)
        last = screens.probe(im, d, "direct", 0x34, cursor=248)
        self.assertEqual(last.byte(0xA3), 0)
        self.assertEqual(last.word(0x5FB), 0x720)
        self.assertEqual(last.word(0x5FD), 0xF8E0)

    def test_lookup_preserves_both_x3_suffixes_and_last_byte_of_exact_input(self):
        d, im = self.data["X3"], self.images["X3"]
        path = screens.DEST/"x3.json"
        for addr in (0x0699A9, 0x2CFFFF):
            item, = native_lookup.matching_spans("X3", im, screens.asm.offset(addr), [path])
            roles = item["context"]["matches"]
            if addr == 0x0699A9:
                self.assertEqual([row["slot"] for row in roles], [30, 31, 32, 64])
                self.assertTrue(all(row["role"] == "record" for row in roles))
            else:
                self.assertTrue(any(row["header"] == "06:9A86" and row["byte"] == 95 for row in roles))


if __name__ == "__main__":
    unittest.main()
