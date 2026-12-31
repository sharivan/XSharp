"""Verify all 64 signed Mecha Arm pose pairs independently of angle reachability."""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game, read
from native_probe import C, N, V, Z, Probe
from test_x2_bank07_mecha import ANCHOR, CLAW, point


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Approved X2 USA image required")
class MechaOffsets(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")

    def exercise(self, claw):
        if claw:
            slot, parent, pointer, angle = CLAW, 0x1898, 0x33, 0x35
            start, base, xsite, ysite = 0x078EF1, 0x06C069, 0x078F01, 0x078F1B
        else:
            slot, parent, pointer, angle = 0x1818, ANCHOR, 0x1A, 0x1E
            start, base, xsite, ysite = 0x01E7CF, 0x06E755, 0x01E7DF, 0x01E7F9
        outputs, offsets = [], set()
        for selector in range(256):
            # The low six bits select the vector. Vary caller width and carry separately.
            ix = 8 if not claw or selector & 64 else 16
            p = Probe(self.image, db=6, d=slot, ix=ix, p=(C | N | V) if selector & 128 else Z)
            status = p.p
            ox, oy = (1, 65530) if selector & 64 else (6344, 856)
            p.put(parent + 5, ox, 2)
            p.put(parent + 8, oy, 2)
            p.put(slot + pointer, parent, 2)
            p.put(slot + angle, selector)
            p.put(slot + 4, 0x39)
            p.put(slot + 7, 0x65)
            data, observed = p._data, []

            def track(name, mode, arg, pc):
                if pc in (xsite, ysite):
                    self.assertEqual((name, mode, p.db, p.d, p.m, p.ix),
                                     ("LDA", "wy", 6, slot, 8, 8))
                    observed.append((pc, p.y, p._effective(mode, arg)))
                return data(name, mode, arg, pc)

            p._data = track
            p.run(start)
            cursor = 2 * (selector & 63)
            self.assertEqual(observed, [(xsite, cursor, base + cursor), (ysite, cursor, base + cursor + 1)])
            offsets.update(addr for _, _, addr in observed)
            dx, dy = ((v ^ 128) - 128 for v in read(self.image, base + cursor, 2))
            self.assertEqual(point(p, slot), ((ox + dx) & 65535, (oy + dy + (12 if claw else 0)) & 65535))
            self.assertEqual((p.byte(slot + 4), p.byte(slot + 7)), (0x39, 0x65))
            self.assertEqual(point(p, parent), (ox, oy))
            self.assertEqual((p.d, p.db, p.p, p.s, p.ix), (slot, 6, status, 511, ix))
            self.assertEqual(p.byte(slot + angle), selector)
            outputs.append((dx, dy))
        self.assertEqual(offsets, set(range(base, base + 128)))
        self.assertEqual(outputs, outputs[:64] * 4)
        return outputs[:64]

    def test_claw_reads_every_signed_pair_and_preserves_caller_flags(self):
        offsets = self.exercise(True)
        self.assertEqual([offsets[i] for i in (16, 32, 48)], [(7, 0), (0, 8), (-8, 0)])

    def test_links_use_their_own_radius_without_twelve_extra_pixels(self):
        offsets = self.exercise(False)
        self.assertEqual([offsets[i] for i in (16, 32, 48)], [(13, 0), (0, 14), (-14, 0)])
