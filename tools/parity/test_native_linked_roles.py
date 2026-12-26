"""Exercise the linked group readers on their fixed revisions and verify X2 role completion."""
from pathlib import Path
import os
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_linked_roles as linked
import native_lookup


class GroupBounds(unittest.TestCase):
    def test_one_row_loop_counts_from_relative_word(self):
        raw = bytes([2, 1, 1])+bytes(8)+bytes.fromhex("00 00 F3 FF")
        r = linked.walk_program(raw, 0x808000, 0x80800F, False)
        self.assertEqual((r["period"], r["marker"]), (2, "80:800B"))
        for item in (raw[:1]+bytes([0])+raw[2:], raw[:-1], raw[:-2]+bytes(2), raw[:-2]+b"\xF4\xFF",
                     raw+b"\xFF", raw[:1]+bytes([6])+raw[2:], raw[:-3]+b"\x01"+raw[-2:]):
            with self.assertRaises(ValueError):
                linked.walk_program(item, 0x808000, 0x808000+len(item), False)
        self.assertEqual(linked.walk_program(raw+b"\xFF", 0x808000, 0x808010, True), r)

    def test_scan_both_aliases_excluding_boundary_straddles(self):
        fake = bytes.fromhex("22 DC B9 04 22 DC B9 84")+bytes(32758)+bytes.fromhex("22 DC B9 04")
        self.assertEqual(linked.direct_calls(fake, 0x04B9DC), ["00:8000", "00:8004"])


@unittest.skipUnless(all(os.environ.get("XSHARP_TEST_ROM_"+g) for g in linked.asm.REVISIONS),
                     "Set all three pinned ROM paths")
class LinkedRoles(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.images = {g: linked.asm.load_game(g) for g in linked.asm.REVISIONS}
        cls.reports = {g: linked.catalogue(g, cls.images[g]) for g in linked.PROFILES}

    def test_two_tables_all_commands_and_repeated_cycles(self):
        linked.asm.verify(linked.documents(self.images, self.reports), linked.DEST, False)
        for g, d in self.reports.items():
            groups = [row for record in d["programs"] for row in record["groups"]]
            self.assertEqual((len(d["programs"]), len(groups), sum(r["rows"] for r in groups)), (38, 95, 393))
            self.assertEqual((d["bytes"], sum(s["period"] for s in d["programs"])), (3657, 1972))
            self.assertEqual((len(d["startCalls"]), len(d["advanceCalls"])), (32, 6) if g == "X2" else (0, 0))
            with self.assertRaises(ValueError):
                linked.cycle(self.images[g], d, 38)

    def test_no_direct_x3_call_is_assumed_and_only_35_selectors_have_reviewed_x2_commands(self):
        rows = linked.probe_roles(self.images["X2"], self.reports["X2"])
        self.assertEqual((len(rows), len(set(r["call"] for r in rows))), (35, 32))
        self.assertEqual(set(range(38))-{r["selector"] for r in rows}, {8, 16, 17})
        self.assertEqual([r["selector"] for r in rows if r["acknowledgement"] is None], [28, 30])
        self.assertEqual([(r["selector"], r["acknowledgement"], r["mask"]) for r in rows if r["offset"] == 16],
                         [(25, 111, 255), (26, 111, 15)])
        with self.assertRaises(ValueError):
            linked.dispatch(self.images["X3"], self.reports["X3"], 8, 0x10)
        for index in (1, 20):
            with self.assertRaises(ValueError):
                linked.dispatch(self.images["X2"], self.reports["X2"], 2, index)

    def test_nonexpired_timer_zero_and_alternate_terminal_word(self):
        for g, p in linked.PROFILES.items():
            c = linked.controller(self.images[g], 0)
            c.put(c.d+0x14, 0x1200, 2)
            for count in (0, 2):
                c.put(c.d+0x13, count)
                linked.advance(c, p.update)
                self.assertEqual((c.byte(c.d+0x13), c.word(c.d+0x14)), ((count-1) & 255, 0x1200))
            c.put(0x1200, 0xDE00, 2)  # The CPU skips the second byte on a zero marker.
            c.put(0x1202, 0, 2)
            linked.advance(c, p.update)
            self.assertEqual((c.byte(c.d+0x13), c.word(c.d+0x14)), (0, 0x1202))
            self.assertEqual(c.byte(linked.slot(0)+0x17), 0xD0)

    def test_duplicate_links_are_consumed_in_address_list_order(self):
        for g, p in linked.PROFILES.items():
            c = linked.controller(self.images[g], 0, 0xFE)
            for j in range(4):
                c.put(0x7FBEFE+2*j, linked.slot(0), 2)
            linked.advance(c, p.setter)
            self.assertEqual(c.word(12), 0x106)
            self.assertEqual(sum((a & 65535) == linked.slot(0)+0x10 for a, _ in c.writes), 4)
            self.assertEqual(c.word(linked.slot(0)+0x1C), 0xFCC0)
            self.assertEqual(c.byte(linked.slot(0)+0x17), 0xD0)
            self.assertEqual(c.byte(linked.slot(1)+0x10), 0)

    def test_address_context_knows_delimiter_link_field_and_nonmonotonic_pointer(self):
        for g, d in self.reports.items():
            image = self.images[g]
            root = linked.asm.offset(linked.snes(d["base"]))
            path = linked.DEST/(g.lower()+".json")
            self.assertEqual(linked.locate(d, image, root+12)["target"], d["programs"][6]["start"])
            first = root+76
            hit, = native_lookup.matching_spans(g, image, first+4, [path])
            self.assertEqual(hit["context"]["kind"], "conditional17")
            self.assertEqual(linked.locate(d, image, root+3656)["kind"], "redirect")
            self.assertEqual(linked.locate(d, image, root+3653)["kind"], "delimiter")
            with self.assertRaises(ValueError):
                linked.locate(d, image, root+3657)


if __name__ == "__main__":
    unittest.main()
