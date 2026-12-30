"""Check the two cursor readers, preview publication and inverse stage/weapon tables."""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
from native_cx4_preview import launch
from native_probe import Probe
from native_select_packets import SLOTS


class Cursor(Probe):
    def __init__(self, image):
        super().__init__(image, db=6, d=0x1E58)
        self.rows = []

    def byte(self, addr):
        if 0x069C04 <= addr < 0x069C7E or 0x06BCBB <= addr < 0x06BCC3:
            self.rows.append((self.trace[-1], addr))
        return super().byte(addr)


@unittest.skipUnless(os.getenv("XSHARP_TEST_ROM_X3"), "Requires the X3 USA image")
class CursorSources(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X3")

    def test_main_and_secondary_cursors_disagree_on_the_two_centre_rows(self):
        for i in range(10):
            p = Cursor(self.image)
            p.put(0x1E81, 9*i)
            p.put(0x0D19, 2)
            p.put(0x0D59, 2)
            submitted = []
            hooks = {0x04B94A: lambda c: None, 0x02D636: lambda c: submitted.append(c.d)}
            at = 0x069C04+9*i
            p.run(0x0380C8, hooks=hooks)
            self.assertEqual(p.rows, [(0x0380F6, at), (0x0380F6, at+1),
                                      (0x0380FB, at+2), (0x0380FB, at+3)])
            self.assertEqual((p.word(0xD1D), p.word(0xD20)), (32+48*(i % 5), 36 if i < 5 else 188))
            p.rows.clear()
            p.run(0x03810B, hooks=hooks)
            self.assertEqual((p.rows, submitted), ([], [0xD18]))
            p.put(0x1EBF, 1)
            p.put(0xD5D, 0xCAFE, 2)
            p.put(0xD60, 0xBEEF, 2)
            p.run(0x03810B, hooks=hooks)
            expected = [(0x03813C, at+8)]
            if i != 2:
                expected += [(0x038145, at+4), (0x038145, at+5), (0x03814A, at+6), (0x03814A, at+7)]
                self.assertEqual(submitted, [0xD18, 0xD58])
                pair = (p.word(0xD5D), p.word(0xD60))
                self.assertEqual(pair, (int.from_bytes(asm.read(self.image, at+4, 2), "little"),
                                        int.from_bytes(asm.read(self.image, at+6, 2), "little")))
            else:
                self.assertEqual((submitted, p.word(0xD5D), p.word(0xD60)), ([0xD18], 0xCAFE, 0xBEEF))
            self.assertEqual(p.rows, expected)
            self.assertEqual((p.d, p.db, p.s), (0x1E58, 6, 0x1FF))

    def test_palette_rows_are_written_as_descending_words_before_the_request(self):
        for i, tag in enumerate((1, 2, 0x80, 3, 4, 5, 6, 0xFF, 7, 8)):
            p, _ = launch(self.image, i)
            events = [(a, b) for a, b in p.writes if 0x0604A0 <= a < 0x0604C0 or a == 0x0600A1]
            if tag & 0x80:
                self.assertEqual(events, [])
                self.assertNotIn(0x0382A1, p.trace)
                continue
            row = asm.read(self.image, 0x0CB1C0+32*(tag-1), 32)
            self.assertEqual(events, [(0x0604A0+j+k, row[j+k]) for j in range(30, -1, -2) for k in (0, 1)]
                             + [(0x0600A1, 1)])
            self.assertEqual((p.trace.count(0x0382C3), p.branch_results[0x0382CE]), (16, 3))
            self.assertLess(p.trace.index(0x0382D2), p.trace.index(0x0382DE))

    def test_selector_order_inverts_pause_offsets_but_the_variant_gate_remains_independent(self):
        for slot, stage in enumerate(SLOTS):
            for present in (False, True):
                p = Cursor(self.image)
                p.x, p.a = slot, (1 << slot) if present else 0
                p.run(0x00C320, stop={0x00C32A, 0x00C333})
                self.assertEqual(p.rows, [(0x00C320, 0x069C76+slot)] +
                                 ([(0x00C327, 0x069C5E+slot)] if present else []))
                self.assertEqual((p.pc, p.a & 255), (0xC32A, stage) if present else (0xC333, 0))
            for selected in range(8):
                p = Cursor(self.image)
                p.put(0x1FAE, stage)
                p.put(0x1FBC+2*selected, 0x40)
                p.run(0x00CEF4, stop={0xCF14})
                self.assertEqual(p.rows, [(0x00CF08, 0x06BCBA+stage)])
                self.assertEqual((p.x, p.pc), (2*slot, 0xCF13 if selected == slot else 0xCF14))
            self.assertEqual(asm.read(self.image, 0x069C6D+stage, 1)[0], 2*slot)
        p = Cursor(self.image)
        p.put(0x1FAE, 0x0405, 2)
        p.put(0x1FBC+2*SLOTS.index(5), 0x40)
        p.run(0x00CEF4, stop={0xCF14})
        self.assertEqual((p.pc, p.rows), (0xCF14, []))


if __name__ == "__main__":
    unittest.main()
