"""Test program boundaries and native reads independently of any dialogue renderer."""
import os
from pathlib import Path
import sys
import unittest
from dataclasses import replace

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_dialogue_programs as text
import native_lookup


class TextFormat(unittest.TestCase):
    def test_find_minimum_before_first_payload_and_keep_aliases(self):
        profile = replace(text.PROFILES["X1"], table=0x808000)
        self.assertEqual(text.directory(bytes.fromhex("08 80 06 80 08 80"), profile),
                         [0x808008, 0x808006, 0x808008])
        for bad in ("00 80", "03 80 04 80", "06 80 01 80"):
            with self.assertRaises(ValueError):
                text.directory(bytes.fromhex(bad), profile)

    def test_operand_can_look_like_an_end_command(self):
        data = bytes.fromhex("89 82 8B 80 C0 83 82 41 82")
        r = text.parse(data, 0x808000, 0x808009, False)
        self.assertEqual(r["controls"], {"80": 1, "82": 1, "83": 1, "89": 1})
        self.assertEqual((r["attributes"], r["glyphs"], r["operands"]), (1, 1, 3))
        for bad in ("89 82", "8D 82", "82 82", "80", "87"):
            data = bytes.fromhex(bad)
            with self.assertRaises(ValueError):
                text.parse(data, 0x808000, 0x808000+len(data), False)

    def test_counted_zero_is_distinct_from_glyph_delay_zero(self):
        units = list(text.tokens(bytes.fromhex("88 00 40 41 87 00 8A 82")))
        self.assertEqual(text.timing(units, "page"), dict(wait=259, visibility=[258]))
        for mode in ("start", "advance"):
            self.assertEqual(text.timing(units, mode), dict(wait=3, visibility=[2]))
        with self.assertRaises(ValueError):
            text.timing([], "unknown")


@unittest.skipUnless(all(os.environ.get("XSHARP_TEST_ROM_"+g) for g in text.PROFILES),
                     "Set all three pinned ROM paths")
class TextTasks(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.images = {g: text.asm.load_game(g) for g in text.PROFILES}
        cls.reports = {g: text.catalogue(g, image) for g, image in cls.images.items()}

    def test_inventory_and_previous_receipts(self):
        text.asm.verify(text.documents(self.reports), text.DEST, False)
        for g, expected in {"X1": (35, 35, 10420, 32, 5), "X2": (59, 59, 10210, 40, 5),
                            "X3": (122, 120, 15890, 69, 13)}.items():
            d = self.reports[g]
            self.assertEqual((len(d["slots"]), len(d["programs"]), sum(s["length"] for s in d["spans"]),
                              sum(r["capsuleSubset"] for r in d["programs"].values()),
                              len(text.verify_capsules(d))), expected)
            with self.assertRaises(ValueError):
                text.catalogue(g, self.images[g][1:])
            with self.assertRaises(ValueError):
                text.probe(self.images[g], d, len(d["slots"]), "page")

    def test_exercise_aliased_offsets_and_program_boundaries_in_all_three_modes(self):
        for g, selectors in {"X1": (0x8F, 0x90, 34), "X2": (0, 11, 58),
                             "X3": (19, 105, 32, 36, 121)}.items():
            d = self.reports[g]
            for i in selectors:
                for mode in ("start", "page", "advance"):
                    cpu = text.probe(self.images[g], d, i, mode)
                    self.assertEqual((cpu.d, cpu.db), (0, 0x86 if g == "X1" else 6))
        d = self.reports["X1"]
        self.assertEqual([d["programs"][d["slots"][i]]["timing"]["page"]["wait"]
                          for i in (15, 16)], [2599, 3673])

    def test_lookup_finds_both_aliases_and_identifies_operands(self):
        im = self.images["X3"]
        d = self.reports["X3"]
        path = text.DEST/"x3.json"
        for selector, pair in ((105, [19, 105]), (32, [32, 36])):
            at = text.asm.offset(text.snes(d["slots"][selector]))
            item, = native_lookup.matching_spans("X3", im, at, [path])
            self.assertEqual(item["context"]["selectors"], pair)
        address = text.snes(d["slots"][11])
        record = d["programs"][d["slots"][11]]
        offset, op, _ = next(t for t in text.tokens(text.asm.read(im, address, record["length"])) if t[2])
        pos = text.asm.offset(address)+offset
        self.assertEqual(text.locate(d, im, pos)["kind"], "control")
        self.assertEqual(text.locate(d, im, pos+1)["kind"], "operand")
        self.assertEqual(text.locate(d, im, pos+1)["command"], f"{op:02X}")


if __name__ == "__main__":
    unittest.main()
