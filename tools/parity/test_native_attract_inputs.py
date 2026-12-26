"""Title read counts, controller edge rules and scene gating in the supplied revisions."""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_attract_inputs as demos
import native_lookup
from native_probe import C, V, N, Z, Probe


class TitleFormat(unittest.TestCase):
    def test_disjoint_button_fields_and_count_wrap(self):
        for i in range(16):
            keys, duration = demos.unpack((1 << i) & 255, (1 << i) >> 8)
            place = (8, 9, 10, 11, 4, 5, 14, 15, None, None, None, None, None, None, 12, 7)[i]
            self.assertEqual(keys, 0 if place is None else 1 << place)
            self.assertEqual(duration, 1 << (i-8) if 8 <= i < 14 else 256)

    def test_unaligned_setup_overwrite_and_last_count_lookahead(self):
        data = bytearray(demos.PREFIX+6)
        data[7] = 4
        data[-6:] = bytes([0x30, 0x81, 0x40, 0, 0, 0xD7])
        d = demos.describe(data)
        self.assertTrue(d["setupRewritesDecoded"])
        self.assertEqual((d["visits"], d["ordinary"], d["postEndCount"]), (258, 256, 23))
        self.assertEqual((d["changes"], d["risingBits"], d["zeroCounts"]), (1, 1, 1))
        for bad in (data[:-1], data[:demos.PREFIX], b""):
            with self.assertRaises(ValueError):
                demos.describe(bad)
        for length in (0, 1, 3, 8, 0x1C00):
            data[7:9] = length.to_bytes(2, "little")
            with self.assertRaises(ValueError):
                demos.describe(data)


@unittest.skipUnless(all(os.environ.get("XSHARP_TEST_ROM_"+g) for g in demos.PROFILES),
                     "Set all three pinned ROM paths")
class TitleChecks(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.images = {g: demos.asm.load_game(g) for g in demos.PROFILES}
        cls.reports = {g: demos.catalogue(g, im) for g, im in cls.images.items()}

    def test_every_selector_and_directory_boundary(self):
        demos.asm.verify(demos.documents(self.reports), demos.DEST, False)
        for g, im in self.images.items():
            report = self.reports[g]
            for selector in range(2 if g == "X1" else 3):
                cpu = demos.load(im, report, selector)
                self.assertEqual(cpu.trace.count({"X1": 0x809038, "X2": 0x8C45, "X3": 0x8A05}[g]),
                                 8193 if g == "X1" else 1024)
            with self.assertRaises(ValueError):
                demos.load(im, report, 3)
            with self.assertRaises(ValueError):
                demos.catalogue(g, im[:-1])

    def test_all_inputs_to_termination_and_repeated_stop(self):
        expected = {"X1": (909, 8976, 452, 463), "X2": (311, 5833, 147, 149), "X3": (397, 6417, 181, 183)}
        for g, d in self.reports.items():
            self.assertEqual((d["pairs"], demos.replay(self.images[g], d), d["risingVisits"], d["risingBits"]),
                             expected[g])

    def test_file_lookup_separates_the_unused_first_byte_from_the_last_count(self):
        for g, im in self.images.items():
            d = self.reports[g]
            pos = demos.asm.offset(demos.snes(d["lastCount"]))
            path = demos.DEST/(g.lower()+".json")
            for delta, kind in ((-2, "durationAndFlags"), (-1, "copiedOnly"), (0, "terminalLookahead"),
                                (1, "copiedOnly")):
                item, = native_lookup.matching_spans(g, im, pos+delta, [path])
                self.assertEqual(item["context"]["kind"], kind)
            table = demos.asm.offset(demos.PROFILES[g].table)
            self.assertEqual(demos.locate(d, im, table+2*d["entries"])["kind"], "moveSizeMinusOne")
            with self.assertRaises(ValueError):
                demos.locate(d, im, demos.asm.offset(demos.snes(d["source"])) + d["romBytes"])

    def test_reader_writes_progression_through_long_and_bank_local_addresses(self):
        cpu = Probe(self.images["X3"], db=6, y=0x2F, p=C|V)
        for offset in range(0x40):
            cpu.put(0x7F8406+offset, offset+3)
        cpu.put(0x7F8440, 0x8130, 2)
        cpu.put(0x9D6, 0x7BA6, 2)
        for pos in (0x1FAF, 0x1FB2):
            cpu.put(pos, 0x93)
            cpu.put(0x7F0000+pos, 0x59)
        cpu.run(0x0588B2)
        self.assertEqual((cpu.d, cpu.db, cpu.y, cpu.m, cpu.ix, cpu.p & (C|V|N|Z)), (0, 6, 0x2F, 8, 8, C|V))
        self.assertEqual(demos.controller(cpu, demos.PROFILES["X3"]), (0x3000,)*3)
        self.assertEqual((cpu.word(0x7F8402), cpu.word(0x9D6)), (0x7BA6, 0x7BA6))
        for pos in (0x1FAF, 0x1FB2):
            self.assertEqual((cpu.byte(pos), cpu.byte(0x7F0000+pos)), (0x93, 0))
        self.assertEqual([cpu.byte(0x1FB7+i) for i in range(26)], list(range(13, 17))+list(range(19, 41)))
        self.assertEqual((cpu.byte(0x1FD1), cpu.byte(0x1FD2), cpu.byte(0x1FD4)), (18, 17, 41))

    def test_state_two_checks_equality_and_lookahead_before_ending(self):
        for index, size, state in ((0, 1, 4), (0, 2, 4), (0, 3, 2), (0x1BFC, 65535, 4), (0x1BFE, 65535, 2)):
            cpu = Probe(self.images["X3"], db=6)
            cpu.put(0x7F8400, 0x102, 2)
            cpu.put(0x7F840D, size, 2)
            cpu.put(0x7F8408, index, 2)
            cpu.put(0x7F8443+index, 0xF3)
            cpu.run(0x0588B2)
            self.assertEqual((cpu.byte(0x7F8400), cpu.byte(0x7F8401), cpu.word(0x7F8408)), (state, 51, index+2))
            self.assertLess(cpu.trace.index(0x058A35), cpu.trace.index(0x058A3D))
        cpu.put(0x7F8401, 0)
        cpu.run(0x0588B2)
        self.assertEqual(cpu.byte(0x7F8401), 255)

    def test_phase_four_gates_and_work_order_including_stop(self):
        for rate, mask, gated, admitted, work in ((0x80, 1, 0, False, False), (0xFF, 1, 0, True, True),
                                                  (0, 0, 1, False, True), (0, 0, 0, True, True)):
            cpu = Probe(self.images["X3"], db=6)
            cpu.put(0x3B, 4)
            cpu.put(0x1F32, rate)
            cpu.put(0x1F33, mask)
            cpu.put(0x1F24, gated)
            cpu.put(0x1F36, 0x80)
            cpu.put(0x7F8400, 0x0102, 2)
            cpu.put(0x7F840D, 2, 2)
            cpu.put(0x7F8402, 0x2468, 2)
            calls = []
            hooks = {addr: lambda c: calls.append((c.trace[-1], c.word(0x9D6))) for addr in
                     (0x04BE35, 0xD957, 0xDE3A, 0xA2FA, 0xDD59)}
            cpu.run(0x8C1A, stop={0x8DFA}, hooks=hooks)
            self.assertEqual(0x0588B2 in cpu.trace, admitted)
            self.assertEqual(calls, [(pc, 0x2468 if admitted else 0) for pc in
                                     (0x8D68, 0x8D6C, 0x8D6F, 0x8D72, 0x8D7C)] if work else [])
            self.assertEqual(cpu.byte(0x3B), 6 if admitted else 4)
            if admitted:
                cpu.run(0x8C1A, stop={0x8DFA}, hooks=hooks)
                self.assertNotIn(0x0588B2, cpu.trace)
                self.assertEqual(cpu.pc, 0x8DFA)

    def test_hp_exit_and_pause_diversion_touch_different_words(self):
        for hp, mode, pc in ((0, 0, 0x8DA4), (1, 0, 0x8DA4), (1, 1, 0x8DDE), (1, 0xC0, 0x8625)):
            c = Probe(self.images["X3"], db=6)
            c.put(0x09FF, hp)
            c.put(0x1F24, 1)
            c.put(0x1F37, mode)
            for i in range(6):
                c.put(0xA0E+i, 0xDA)
            c.run(0x8D3D, stop={0x8DDE, 0x8625}, hooks={addr: lambda p: None for addr in
                  (0x04BE35, 0xD957, 0xDE3A, 0xA2FA, 0xDD59, 0xA38F, 0xA4FD)})
            self.assertEqual((c.pc, c.byte(0x3B)), (pc, 0 if hp else 6))
            self.assertEqual(demos.controller(c, demos.PROFILES["X3"]), (0xDADA if hp else 0xDA00,)*3)

    def test_phase_zero_seed_write_is_separate_from_the_reader(self):
        c = Probe(self.images["X3"], db=6)
        c.put(0x7F8406, 0x3579, 2)
        c.run(0x8C4F, stop={0x8C65}, hooks={0xB47A: lambda p: None})
        self.assertEqual((c.word(0x9D6), c.byte(0x7F8400), c.y, c.m), (0x3579, 0, 0x2A, 8))


if __name__ == "__main__":
    unittest.main()
