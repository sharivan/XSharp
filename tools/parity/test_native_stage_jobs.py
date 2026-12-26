"""Compare byte selectors, worker publication and packed transfer extents."""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import audit_research_symbols as audit
import native_lookup
import native_stage_jobs as jobs


class Structure(unittest.TestCase):
    def test_early_alias_and_odd_length_empty_list(self):
        image = bytes.fromhex("04 80 04 80 FF 7B")
        self.assertEqual(jobs.directory(image, 0x808000, 0x808005), [0x808004]*2)
        self.assertEqual(jobs.parse(image, 0x808004, 0x808005), (None, []))
        with self.assertRaises(ValueError):
            jobs.parse(image[:-1], 0x808004, 0x808005)

    def test_reject_ambiguous_bounds_and_malformed_last_pair(self):
        for data in (b"", bytes.fromhex("00 80"), bytes.fromhex("03 80 04 80"), bytes.fromhex("05 80")):
            with self.subTest(row=data), self.assertRaises(ValueError):
                jobs.directory(data, 0x808000, 0x808005)
        for data in ("0A 00 00 00 80 FF", "0A 01 00 00 80 FF", "0A 02 00 00 00 FF",
                     "0A 02 00 00 80 FE", "FF 02 00 00 80 FF",
                     "0A 02 00 00 80 02 00 00 80 FF", "0A FF"):
            raw = bytes.fromhex(data)
            with self.subTest(row=data), self.assertRaises(ValueError):
                jobs.parse(raw+b"\x00", 0x808000, 0x808000+len(raw))

    def test_full_last_copy_and_prefetch_have_different_effects(self):
        # One literal followed by a length-three copy at distance one.
        self.assertEqual(jobs.editor_counts("X2", bytes.fromhex("40 00 0C 01"), 0x808000, 2), (4, 4))
        # Eight literals use the next control byte but produce no extra output.
        self.assertEqual(jobs.editor_counts("X3", bytes(10), 0x808000, 8), (10, 8))
        self.assertEqual(jobs.editor_counts("X1", bytes.fromhex("81 00 01 02"), 0x808000, 8), (4, 8))
        for bad in (bytes.fromhex("80 04 02"), bytes(9)):
            with self.assertRaises(ValueError):
                jobs.editor_counts("X2", bad, 0x808000, 8)


@unittest.skipUnless(all(os.environ.get("XSHARP_TEST_ROM_"+g) for g in jobs.PROFILES),
                     "Requires the three configured images")
class Staging(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.images = {g: jobs.asm.load_game(g) for g in jobs.PROFILES}
        cls.data = {g: jobs.catalogue(g, image) for g, image in cls.images.items()}

    def test_directory_extents_and_worker_boundaries_do_not_count_past_the_terminator(self):
        jobs.asm.verify(jobs.documents(self.data), jobs.DEST)
        for g, expected in {"X1": (60, 44, 392, 3, 3, 0), "X2": (65, 56, 464, 1, 3, 2),
                            "X3": (113, 109, 879, 3, 3, 2)}.items():
            d = self.data[g]
            records = list(d["lists"].values())
            self.assertEqual((len(d["slots"]), len(records), d["controlBytes"],
                              sum(r.get("directDelta", 0)>0 for r in records),
                              sum(r.get("deferredDelta", 0)>0 for r in records),
                              sum(r.get("deferredDelta", 0)<0 for r in records)), expected)
            (game, addr, count, digest), = audit.evidence_ranges(d, g)
            bus = jobs.snes(addr) if isinstance(addr, str) else addr
            self.assertEqual((game, bus, count), (g, jobs.PROFILES[g].root, d["controlBytes"]))
            self.assertEqual(bus+count, jobs.streams.WORKERS[g].directory)
            audit.verify(self.images[g], bus, count, digest, g)

    def test_all_reads_both_paths_with_distinct_busy_durations_and_wrapping_cursor(self):
        for game, count in {"X1": (240, 248), "X2": (260, 260), "X3": (452, 448)}.items():
            self.assertEqual(jobs.replay(self.images[game], self.data[game]), count)

    def test_direct_and_deferred_second_sources_in_each_game(self):
        for game, selector, direct, deferred in (("X1", 0, 2048, 2048), ("X1", 34, 1536, 1536),
                                                 ("X2", 60, 0, 2048), ("X2", 118, 0, 2048),
                                                 ("X3", 118, 0, 2048)):
            for mode, source in [(False, direct), (True, deferred)]:
                cpu, rows = jobs.probe(self.images[game], self.data[game], selector, deferred=mode,
                                       cursor=248, busy=3)
                self.assertEqual(len(rows), 2)
                self.assertEqual(int.from_bytes(rows[1][-3:], "little"), 0x7F0000+source)
                self.assertEqual((cpu.a, cpu.p, cpu.x), (255, 0x33, 8))
                self.assertEqual(cpu.trace.count(jobs.PROFILES[game].suspend), 0)
                if game == "X2":
                    self.assertEqual(cpu.trace.count(0xB097 if mode else 0xAFF3), 1 if mode else 2)
                    self.assertEqual(cpu.word(0xF9), 2048 if mode else 0)

    def test_no_worker_or_dma_write_for_empty_lists_and_reject_bad_selectors(self):
        for game, mode in (("X2", False), ("X3", True)):
            selector = 0x3E if game == "X2" else 0x88
            d = self.data[game]
            cpu, rows = jobs.probe(self.images[game], d, selector, deferred=mode, cursor=248)
            self.assertEqual((cpu.x, cpu.y, rows), (248, 1, []))
            for invalid in (-2, 1, len(d["slots"])*2):
                with self.assertRaises(ValueError):
                    jobs.probe(self.images[game], d, invalid, deferred=mode)

    def test_x2_registration_preserves_user_registers_and_samples_the_selector_later(self):
        for m in (8, 16):
            for x in (8, 16):
                a, b = (0xBE, 0x5E) if x == 8 else (0xC0DE, 0xBA55)
                cpu = jobs.Probe(self.images["X2"], db=6, x=a, y=b, d=0xAA0, s=0x2FF, m=m, ix=x, p=0xC3)
                cpu.put(0xF2, 0x3E)
                cpu.run(0x00B03B)
                self.assertEqual((cpu.x, cpu.y, cpu.d, cpu.m, cpu.ix, cpu.s), (a, b, 0xAA0, m, x, 0x2FF))
                self.assertEqual((cpu.word(0x40), cpu.word(0x42), cpu.byte(0xF2)), (0x0101, 0xB058, 0x3E))
                cpu.d = 0
                cpu.put(0xF2, 0x50)
                cpu.run(cpu.word(0x42), stop=(0x008157,))
                self.assertEqual((cpu.word(0xF3), cpu.byte(0xA4)), (0xF990, 0))

    def test_real_editor_length_differences_and_exclusive_end_addresses(self):
        for g, expected in {"X1": [], "X2": [("03", 49, 13), ("04", 1, 0)],
                            "X3": [("00", 31, 61), ("04", 1, 0)]}.items():
            entries = self.data[g]["stages"]
            self.assertEqual([(r["stage"], r["extraInput"], r["extraOutput"]) for r in entries
                              if r["extraInput"] or r["extraOutput"]], expected)
            for r in entries:
                self.assertEqual(jobs.asm.offset(jobs.snes(r["editorEnd"])) -
                                 jobs.asm.offset(jobs.snes(r["workerEnd"])), r["extraInput"])
            if g != "X1":
                self.assertEqual(entries[4]["lookahead"], 1)
        self.assertEqual(self.data["X2"]["stages"][3]["editorEnd"], "1C:C1B1")
        self.assertEqual(self.data["X3"]["stages"][0]["editorEnd"], "1E:83CA")

    def test_lookup_reports_two_sources_without_claiming_unrelated_bytes(self):
        def lookup(pc):
            return native_lookup.matching_spans("X2", self.images["X2"], jobs.asm.offset(pc),
                                                 [jobs.DEST/"x2.json"])
        self.assertEqual(lookup(0x06F86D)[0]["context"]["selector"], "3C")
        value = lookup(0x06F96C)[0]["context"]
        self.assertEqual(value["role"], "size")
        self.assertEqual(value["transfer"]["directSource"], "7F:0000")
        self.assertEqual(value["transfer"]["deferredSource"], "7F:0800")
        self.assertEqual(lookup(0x06F970)[0]["context"]["role"], "terminator")
        self.assertEqual(lookup(0x06FA01), [])


if __name__ == "__main__":
    unittest.main()
