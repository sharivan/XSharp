"""X2 USA options screen probes."""

import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game, read
from native_probe import C, V, Probe


def span(cpu, start, size):
    return bytes(cpu.byte(start + i) for i in range(size))


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class X2Bank00Options(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")

    def probe(self, d=0, **registers):
        return Probe(self.image, db=6, d=d, **registers)

    def test_ea50_setup_inline_groups_and_last_template_precede_brightness(self):
        for saved in (0xF7, 0xF8):
            p = self.probe(0x1E58)
            for offset in (0x80, 0x81, 0x84, 0x85, 0x86, 0xC8, 0xC9):
                p.put(0x7EFF00 + offset, 0xFF)
            p.put(0x7EFFCA, saved)
            p.put(0xA3, 0x80)
            waits = []
            resources = []

            def wait(c):
                waits.append((c.trace[-1], c.byte(0xA5), c.byte(0xB4), c.word(0x10)))
                c.put(0xA5, 0)  # Separate the producers at the observed scheduler boundaries.

            p.run(0xEA36, stop={0xEAB8}, hooks={0x86CD: lambda c: None, 0xAFB6: lambda c: resources.append(c.y),
                                              0x815F: wait, 0x816B: wait}, limit=12000)
            self.assertEqual((p.d, p.db, p.m, p.ix, p.s), (0, 6, 8, 8, 0x1FC))
            self.assertEqual((p.word(0x7EFFC8), p.word(0x7EFF84), p.byte(0x7EFF86)), (0, 0, 0))
            self.assertEqual(p.word(0x7EFF80), 0xFF00)
            self.assertEqual((p.byte(0x7EFFCA), p.byte(0xA3)), (saved, 0x87))
            self.assertEqual(resources, [0x4E])
            self.assertEqual([n for _, n, _, _ in waits[:12]], [112, 96, 56, 96, 52, 56, 36, 52, 108, 0, 0, 20])
            self.assertEqual([b for _, _, b, _ in waits[11:]], list(range(1, 16)))
            self.assertEqual(waits[11][3], 0x92D6 if saved == 0xF7 else 0x92F0)
            self.assertEqual([pc for pc, *_ in waits[:11]],
                             [0xEA75, 0xEA7B] + [0xEDC1] * 6 + [0xEA8B, 0xEA93, 0xEAA1])
            self.assertEqual(p.trace.count(0x8669), 17)
            self.assertIn(0x018011, p.trace)

    def test_ec63_exit_confirm_restores_the_entry_context_before_fade(self):
        for accept in (0x1000, 0x4000, 0x0080):
            p = self.probe(p=C | V)

            def wait(c):
                c.put(0xA5, 0)
                if c.byte(0xB4) == 15:
                    c.put(0x7EFF80, 7)
                    c.put(0xAC, accept, 2)

            p.run(0xEA36, stop={0x8619}, hooks={0x86CD: lambda c: None, 0xAFB6: lambda c: None,
                                               0x815F: wait, 0x816B: wait}, limit=12000)
            self.assertEqual((p.s, p.d, p.p & (C | V)), (0x1FF, 0, C | V))
            self.assertEqual((p.word(0x9A2), p.word(0x9A4)), (0x04F6, 0x00F1))
            self.assertNotIn(0xEC63, p.trace)

    def test_ec69_all_six_bindings_produce_one_short_row_each(self):
        p = self.probe()
        p.run(0x801A, stop={0x8047}, limit=4000)
        masks = (0x10, 0x02, 0x00, 0xFF, 0x40, 0x01)
        for i, mask in enumerate(masks):
            p.put(0x7EFFC0 + i, mask)
        p.run(0xEC69)
        self.assertEqual(p.byte(0xA5), 96)
        for i, mask in enumerate(masks):
            d = 0x600 + 16 * i
            self.assertEqual((p.byte(d), p.word(d + 1), p.byte(d + 3)), (0x90, 0x933 + 32 * i, 12))
            self.assertEqual(span(p, d + 4, 12)[::2], read(self.image, 0x06B43E + 6 * (8 - mask.bit_length()), 6))
            self.assertEqual(span(p, d + 5, 11)[::2], bytes([0x34] * 6))
        p.run(0x7E227F)
        self.assertEqual([v for k, v in p.writes if k & 65535 == 0x4302], list(range(4, 96, 16)))
        self.assertEqual([v for k, v in p.writes if k & 65535 == 0x4305], [12] * 6)
        self.assertEqual(p.byte(0xA5), 0)

    def test_ecca_wrapped_cursor_and_all_button_combinations(self):
        for mask in range(256):
            p = self.probe(a=mask, p=C | V)
            p.put(0xA5, 0xF8)
            p.put(0x10, 0x1234, 2)
            p.run(0xECCA)
            index = 8 - mask.bit_length()
            self.assertEqual((p.y, p.x, p.byte(0xA5), p.a & 255), (6 * index, 0xF8, 8, 8))
            self.assertEqual((p.word(0x6F9), p.byte(0x6FB)), (0x1234, 12))
            self.assertEqual(span(p, 0x6FC, 12)[::2], read(self.image, 0x06B43E + 6 * index, 6))
            self.assertEqual(span(p, 0x600, 8), bytes(8))

    def step_options(self, p):
        waits = []

        def suspend(c):
            waits.append((c.trace[-1], c.byte(0xA5), c.word(0x10)))
            c.put(0xA5, 0)

        p.run(0xEAB8, stop={0xEAC0})
        p.run(0xEAC0, stop={0xEAB8}, hooks={0x815F: suspend}, limit=8000)
        return waits

    def test_eac0_priority_of_simultaneous_edges_differs_from_hold_priority(self):
        pad = self.probe()
        pad.run(0x801A, stop={0x8047}, limit=4000)
        pad.put(0x421A, 0, 2)
        p = self.probe()
        p.put(0x7EFF80, 1)
        p.put(0x7EFF86, 2)
        changes = []
        for visit in range(1, 47):
            pad.put(0x4218, 0x0C00, 2)
            pad.run(0x7E259C)  # The input service after the ready poll.
            for addr in (0xA8, 0xAA, 0xAC):
                p.put(addr, pad.word(addr), 2)
            waits = self.step_options(p)
            self.assertEqual(p.byte(0x7EFF86), max(0, 2 - visit))
            if p.byte(0x7EFF81) != p.byte(0x7EFF80):
                changes.append((visit, p.byte(0x7EFF80), p.byte(0x7EFF85), len(waits)))
                self.assertEqual(waits[-1][0], 0xEB4E)
            else:
                self.assertEqual(waits, [(0xEBFA, 96, 0x09D3)])
            if visit == 2:
                self.assertEqual((p.byte(0x7EFF84), p.byte(0x7EFF85)), (2, 40))
        self.assertEqual(changes, [(1, 2, 0, 1), (42, 1, 4, 1), (46, 0, 4, 7)])

    def test_ed33_hold_loss_counter_wrap_and_opposite_edge(self):
        for start, current, previous, edge, new, phase, count in (
                (1, 4, 4, 0, 3, 2, 4), (0, 4, 4, 0, 2, 2, 255), (1, 0, 4, 0, 2, 0, 1),
                (5, 8, 4, 8, 1, 2, 5), (1, 12, 4, 0, 1, 2, 4)):
            p = self.probe()
            p.put(0x7EFF80, 2)
            p.put(0x7EFF84, 2)
            p.put(0x7EFF85, start)
            p.put(0xA9, current)
            p.put(0xAB, previous)
            p.put(0xAD, edge)
            self.step_options(p)
            self.assertEqual((p.byte(0x7EFF80), p.byte(0x7EFF84), p.byte(0x7EFF85)), (new, phase, count))

    def test_ed85_group_sizes_and_option_six_variants_on_both_sides(self):
        for old in range(8):
            for direction in (4, 8):
                for option in (0xF7, 0xF8):
                    p = self.probe()
                    p.put(0x7EFF80, old)
                    p.put(0x7EFFCA, option)
                    p.put(0xAD, direction | 1)  # Horizontal input loses to a row change.
                    waits = self.step_options(p)
                    new = (old + (1 if direction == 4 else -1)) % 8
                    self.assertEqual((p.byte(0x7EFF81), p.byte(0x7EFF80)), (old, new))
                    self.assertNotIn(0xEB54, p.trace)
                    self.assertEqual(p.byte(0x9D3), 0)
                    bases = {0: (26, 29), 5: (26, 29), 6: (23, 32), 7: (23, 29)}
                    group = [n + offset for n in bases.get(new, ()) for offset in range(3)]
                    pointers = [p.word(0x068C6F + 2 * i) for i in group]
                    self.assertEqual([w[2] for w in waits[:-1]], pointers)
                    self.assertEqual([w[1] for w in waits[:-1]], [56, 96, 52, 56, 36, 52] if group else [])
                    selected = (0x32 if option == 0xF7 else 0x34) if new == 6 else p.byte(0x06B436 + new) + 1
                    sizes = (12, 12, 12, 20, 20, 12, 20, 12)
                    self.assertEqual(waits[-1], (0xEB4E, sizes[old] + sizes[new], p.word(0x068C6F + 2 * selected)))
                    if old == 6:
                        blank = 0x31 if option == 0xF7 else 0x33
                        self.assertEqual(span(p, 0x601, 2), read(self.image, 0x060002 + p.word(0x068C6F + 2 * blank), 2))

    def test_ebf7_edit_and_idle_paths_redraw_but_exit_idle_only_waits(self):
        for pressed in (0, 0x80):
            p = self.probe()
            p.put(0x7EFFC0, 2)
            p.put(0x7EFFC1, 128)
            p.put(0xAD, pressed)
            self.assertEqual(self.step_options(p), [(0xEBFA, 96, 0x09D3)])
            self.assertEqual(span(p, 0x7EFFC0, 2), bytes([128, 2] if pressed else [2, 128]))
            self.assertEqual(p.trace.count(0xECCA), 6)
        p = self.probe()
        p.put(0x7EFF80, 7)
        self.assertEqual(self.step_options(p), [(0xEC63, 0, 0)])
        self.assertNotIn(0xEC69, p.trace)

    @unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Set the X3 image for the cross-game comparison")
    def test_ed33_hold_handlers_match_x3(self):
        x3 = load_game("X3")
        self.assertEqual(read(self.image, 0xED3F, 70), read(x3, 0xECB6, 70))
        for value, expected in ((0, 0xECB6), (2, 0xECC9)):
            self.assertEqual(int.from_bytes(read(x3, 0xECB2 + value, 2), "little"), expected)


if __name__ == "__main__":
    unittest.main()
