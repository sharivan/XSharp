"""Independent checks for USA reset paths, metadata and installed interrupt stubs."""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_cartridge as rom
from native_cartridge import asm
import native_lookup
from native_probe import C, I, M, N, X


class CartridgeTests(unittest.TestCase):
    def test_implicit_mirror_begins_at_one_mib_and_only_for_48_bank_images(self):
        image = bytearray(0x200000)
        image[0xFFFFF] = 1
        image[0x100000] = 2
        image[0x17FFFF] = 4
        image[0x180000] = 8
        self.assertEqual(rom.checksum(image[:0x180000], 11), 13)
        self.assertEqual(rom.checksum(image, 11), 15)
        for bad, code in [(image[512:], 11), (image, 10), (image[:0x100000], 11)]:
            with self.assertRaises(ValueError):
                rom.checksum(bad, code)

    def test_valid_pair_cannot_hide_an_edited_payload_or_false_map(self):
        image = bytearray(0x200000)
        image[0x7FD7] = 11
        image[0x7FDC:0x7FE0] = bytes.fromhex("F6 FD 09 02")
        self.assertEqual(rom.header(image)["checksum"], "0209")
        image[42] = 1
        with self.assertRaisesRegex(ValueError, "after mirroring"):
            rom.header(image)
        image[0x7FDC] = 0
        with self.assertRaisesRegex(ValueError, "pair"):
            rom.header(image)

    def test_bad_record_lengths_ports_and_terminators_are_rejected(self):
        for data in ("00", "01", "FF", "04 33 21", "02 00 00", "02 00 21 00 00"):
            with self.assertRaises(ValueError):
                rom.port_program(bytes.fromhex(data).ljust(0x67, b"\0"), 0x8000)

    def test_templates_are_unambiguous_only_in_the_installed_program_bank(self):
        image = bytes(0x40000)
        for g, begin in [("X2", 0x1FEF), ("X3", 0x1FF3)]:
            for i in range(12):
                src = 0x068075 + i
                self.assertEqual(asm.runtime(g, src), begin + i)
                self.assertEqual(asm.storage(g, begin + i), src)
                self.assertEqual(native_lookup.location(g, image, begin + i), ("rom", 0x30075 + i))
            for addr in (begin - 1, begin + 12, 0x7E0000 | begin, 0x060000 | begin):
                self.assertEqual(asm.storage(g, addr), addr)
            self.assertEqual(asm.runtime("X1", 0x068075), 0x068075)


@unittest.skipUnless(all(os.environ.get("XSHARP_TEST_ROM_" + g) for g in asm.REVISIONS),
                     "Requires the three headerless USA images")
class ResetTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.images = {g: asm.load_game(g) for g in asm.REVISIONS}

    def test_revision_sums_and_vector_tables_match_the_generated_report(self):
        files = rom.build(self.images)
        asm.verify(files, rom.DEST)
        for g, checksum, code in [("X1", "55FB", None), ("X2", "09B7", "ARXE"), ("X3", "4055", "AR3E")]:
            h = rom.header(self.images[g])
            self.assertEqual((h["checksum"], h.get("gameCode")), (checksum, code))
            self.assertEqual((h["region"], h["version"], h["ramExponent"]), (1, 0, 0))
        with self.assertRaisesRegex(ValueError, "Unexpected"):
            rom.describe("X2", self.images["X1"])

    def test_first_task_stacks_gates_and_nonzero_memory_outside_the_word_clear(self):
        for g, task, boundary, last in [("X1", 0x852C, 0x808099, 0x1FA0),
                                       ("X2", 0x81D7, 0x80F8, 0x1FDD),
                                       ("X3", 0x81DA, 0x80FB, 0x1FE1)]:
            for fill in (0x35, 0xE7):
                c = rom.startup(g, self.images[g], fill)
                self.assertEqual((c.s, c.pc, c.d, c.m, c.ix), (0x2FF, boundary, 0, 8, 8))
                self.assertEqual(c.p, N | C | M | X | (0 if g == "X1" else I))
                self.assertEqual((c.byte(0), c.byte(last), c.byte(last + 1)), (0, 0, fill))
                self.assertEqual(c.word(0x1FFE), 0 if g == "X3" else fill * 0x101)
                self.assertEqual([v for a, v in c.writes if a & 65535 == 0x4200], [0, 0, 0xB1])
                self.assertEqual([v for a, v in c.writes if a & 65535 == 0x420D], [1] if g == "X1" else [])
                self.assertEqual((c.word(0x30), c.word(0x32)), (0x0101, task))
                self.assertEqual([c.byte(p) for p in range(0x40, 0xA0, 16)], [0] * 6)
                self.assertEqual([c.word(p) for p in range(0x36, 0xA6, 16)], list(range(0x13F, 0x2C0, 64)))
                self.assertEqual(c.word(0xBA6 if g == "X1" else 0x9D6), 0x0D37)

    def test_all_native_and_emulation_interrupt_words_enter_the_expected_jump(self):
        for g, stub, nmi, irq, fallback in [("X1", 0xFFA4, 0x808168, 0x8084A1, 0x808097),
                                           ("X2", 0x1FEF, 0x7E2000, 0x7E23C0, 0x80F2),
                                           ("X3", 0x1FF3, 0x7E2000, 0x7E23C0, 0x80F5)]:
            # Fetch the JML only, without simulating interrupt entry or a return.
            c = rom.startup(g, self.images[g])
            for vector in (0xFFE4, 0xFFE6, 0xFFE8, 0xFFEA, 0xFFEE, 0xFFF4, 0xFFF8, 0xFFFA, 0xFFFE):
                entry, dest = {0xFFEA: (stub, nmi), 0xFFEE: (stub + 4, irq)}.get(vector, (stub + 8, fallback))
                self.assertEqual(c.word(vector), entry)
                saved = c.p, c.x, c.y, c.a, c.s, c.db
                c.run(entry, stop={dest}, limit=1)
                self.assertEqual((c.trace, c.writes, c.pc), ([entry], [], dest))
                self.assertEqual((c.p, c.x, c.y, c.a, c.s, c.db), saved)
            if g != "X1":
                c.put(stub + 5, 0x68)
                with self.assertRaisesRegex(ValueError, "template"):
                    rom.vector_table(g, self.images[g], c)


if __name__ == "__main__":
    unittest.main()
