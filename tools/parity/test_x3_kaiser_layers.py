"""R48 / B195. Map, scroll shadows, palette inheritance and OBJ submissions.

Use short CPU controls on the X3 USA image. The optional private ascent
reaches Cap's dialogue only. No transfer is interpreted as a displayed pixel.
"""
import os
from pathlib import Path
import unittest

import annotated_routines as asm
from native_placements import DIRECTORIES, decode_directory
from native_probe import X
from native_resource_streams import descriptor
from native_stage_palettes import GAMES, Reader, resolve
from test_x3_boot_tail import Retired
from test_x3_maoh_exit import MaohText
from test_x3_sigma_defeat import BODY, KAISER, LINKS, contact, packed_pointers
from test_x3_sigma_opening import opening_slot, visit


ROM = os.environ.get("XSHARP_TEST_ROM_X3")
ASCENT = os.environ.get("XSHARP_TEST_DOPPLER_ASCENT")


def words(cpu, *addresses):
    return tuple(cpu.word(addr) for addr in addresses)


def row(cpu, address):
    return words(cpu, *range(address, address + 32, 2))


def camera(cpu):
    """Execute secondary scroll, then the two BG2 pairs in the copied NMI."""
    cpu.d = 0
    cpu.put(0xA6, 0, 2)
    cpu.run(0x00E0C6, limit=5000)
    if 0x00E1B6 not in cpu.trace or 0x00B889 not in cpu.trace:
        raise ValueError("Expected HalfX with streaming enabled")
    dest = words(cpu, 0x7EF001, 0x7EF045) if cpu.word(0xA6) else ()
    saved = cpu.p
    cpu.p &= ~X
    cpu.run(0x7E20D2, stop=(0x7E20E6,))
    cpu.p = saved
    return dest, cpu.writes


@unittest.skipUnless(ROM, "Requires the private X3 USA image")
class KaiserLayers(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X3")

    def test_request_staging_map_priority_and_channel_zero(self):
        p = opening_slot(self.image, KAISER)
        visit(p, 0)
        self.assertIn(0x059962, p.trace)
        self.assertEqual((p.byte(0xF2), p.word(0x42)), (0xDA, 0xB51C))
        address = 0x060000 | p.word(0x06F3C3 + p.byte(0xF2))
        self.assertEqual((address, p.byte(address), *words(p, address + 1, address + 3), p.byte(address + 5)),
                         (0x06F71A, 0xC2, 2048, 0xD800, 0xFF))
        self.assertEqual(descriptor("X3", self.image, 0xC2), (0x06FAFC, 0x29C989, 2048))

        def grant():
            visit(p, 1)
            p.put(0x09CB, 0)

        worker = MaohText(p, 0, grant)
        worker.isolated = 0x10
        p.put(0x09CB, 255)
        worker.run(0x0080FB, stop=Retired(worker), limit=90000)
        self.assertEqual((worker.admissions, p.byte(0xA4)), (2, 8))
        self.assertTrue({0x00B51C, 0x00B730, 0x00B56F, 0x00B5A0}.issubset(worker.trace))
        cells = [(i % 32, i // 32, p.word(0x7F0000 + 2 * i)) for i in range(1024)]
        used = [(x, y, w) for x, y, w in cells if w & 1023]
        self.assertEqual((len(used), {w & 1023 for _, _, w in used}), (123, set(range(299, 419))))
        self.assertEqual({(w >> 10 & 7, w >> 13 & 1) for _, _, w in used}, {(5, 1)})
        self.assertEqual({x for x, _, _ in used}, set(range(10, 22)))
        self.assertEqual({y for _, y, _ in used}, set(range(8, 22)))
        self.assertEqual(sum(1 for _, _, w in cells if w and not w & 1023), 22)
        p.d = 0
        p.run(0x7E2239, stop=(0x7E22CC,), limit=800)
        self.assertEqual([(a & 65535, v) for a, v in p.writes if 0x2100 <= a & 65535 <= 0x43FF],
                         [(0x4301, 0x18), (0x4300, 1), (0x2115, 128), (0x2116, 0), (0x2117, 0x58),
                          (0x4305, 0), (0x4306, 8), (0x4302, 0), (0x4303, 0), (0x4304, 0x7F), (0x420B, 1)])

    def test_ascent_and_checkpoint_palette_follow_different_targets(self):
        spec = GAMES["X3"]
        marker = decode_directory(self.image, DIRECTORIES["X3"])[13][2][26]
        self.assertEqual((marker.address, marker.kind, marker.selector, marker.parameter, marker.x, marker.y),
                         (0x3CFBAD, 2, 0x1A, 0x10, 1920, 2816))
        for crossed, source, steps in ((False, 0x0CE40E, 26), (True, 0x0CE4E8, 30)):
            p = Reader(self.image, spec, 13, 0)
            p.put(0x1FB5, 0)
            p.run(spec.checkpoint, stop=(spec.resume,))
            start = resolve(self.image, spec, 13, 0, 0)
            p.check(spec.call, 0, start, (spec.call + 3,))
            self.assertEqual(start.start, 0x06A499)
            if crossed:
                d = spec.slot
                p.put(d, 1)
                p.put(d + 10, marker.selector)
                p.put(d + 11, marker.parameter)
                for base in (d, spec.player, spec.camera):
                    p.put(base + 5, marker.x, 2)
                    p.put(base + 8, marker.y, 2)
                p.run(spec.events, limit=500)
                self.assertEqual((p.byte(d + 2), p.byte(spec.selector)), (0, 0))
                p.put(spec.player + 8, marker.y - 1, 2)
                other = resolve(self.image, spec, 13, 1, 0)
                p.check(spec.events, 1, other)
                self.assertEqual((other.start, p.byte(d + 2)), (0x06A4A1, 2))
                self.assertIn(0x39C04D, p.trace)
            target = row(p, source)
            self.assertEqual(row(p, 0x03A0), target)
            p.d = BODY
            p.run(0x05979C, limit=2500)
            self.assertEqual(row(p, 0x7FCBE0), target)
            # Supply the BG blackout and an already black OBJ target.
            for a in range(0x300, 0x400):
                p.put(a, 0)
            p.run(0x059986, limit=2500)
            self.assertEqual(row(p, 0x7FC9E0), target)
            p.put(BODY + 3, 6)
            for tick in range(1, steps + 2):
                p.put(0x09CB, 8 * tick)
                p.run(0x059AF6, limit=12000)
                if tick == 1:
                    self.assertTrue(all(row(p, 0x03A0)))
                self.assertEqual(row(p, 0x03A0) == target, tick >= steps)
                self.assertEqual(p.byte(0x1F57), 2 if tick <= steps else 3)
        self.assertEqual(sum(a != b for a, b in zip(row(p, 0x0CE40E), row(p, 0x0CE4E8))), 16)

    def assert_submission(self, p):
        self.assertEqual(p.byte(0xEC), 4)
        self.assertEqual(words(p, 0x0800, 0x0802, 0x0804, 0x0806), (BODY, *LINKS))
        self.assertEqual([p.byte(a + 11) for a in LINKS], [4, 0, 2])
        self.assertTrue(all(words(p, a + 5, a + 8) == words(p, BODY + 5, BODY + 8) for a in LINKS))
        self.assertIn(0x078EBC, p.trace)
        poses = tuple(p.byte(a + 23) & 127 for a in (BODY, *LINKS))
        packed_pointers(p)  # CX4 count read pinned to zero for each descriptor.
        self.assertEqual([v for a, v in p.writes if a == 0x066224], [0x39, 0x39, 0x39, 0x29])
        return poses

    def test_reveal_scroll_hidden_queue_combat_and_exit(self):
        p = opening_slot(self.image, KAISER)
        p.run(0x00E552)
        self.assertEqual((p.byte(0x1E99), *words(p, 0x1EA2, 0x1EA4)), (14, 0xFF80, 0xF400))
        # Supply the settled room from the ascent. Only queue destinations are inspected.
        p.put(0x1E98, 1)
        p.put(0xC1, 0x13, 2)
        p.put(0xCF, 9)
        for address, value in ((0x1E5D, 1792), (0x1E60, 2560), (0x1E9D, 768), (0x1EA0, -512)):
            p.put(address, value, 2)
        visit(p, 0)
        self.assertEqual(camera(p)[0], ())
        self.assertEqual(words(p, 0xB9, 0xBB), (768, 0xFE00))
        # Skip prior job waits. The separate opening test checks the grant counts.
        p.put(0x40, 0)
        p.put(BODY + 2, 4, 2)
        visit(p, 28)
        visit(p, 29)
        self.assertEqual((p.byte(BODY + 57), *words(p, BODY + 5, BODY + 8)), (60, 1972, 2688))
        p.put(BODY + 57, 1)
        for t, x in enumerate((752, 736, 720, 716, 716), 89):
            visit(p, t)
            self.assertEqual((0x062108, 0x58) in p.writes, t == 89)
            self.assertEqual(words(p, 0x1EA2, 0x1EA4), (0xFF4C, 0xF400))
            self.assertEqual(0x02D68E in p.trace, t > 89)
            self.assertEqual((p.byte(BODY + 54) & 1, p.byte(BODY + 18), p.byte(0xEC)), (1, 12, 0))
            dest, writes = camera(p)
            left = 0x581E - 2 * (t - 89)
            self.assertEqual(dest, (left, left + 1) if t < 93 else ())
            self.assertEqual(words(p, 0xB9, 0xBB), (x, 0xFE00))
            self.assertEqual(writes, [(0x06210F, x & 255), (0x06210F, x >> 8), (0x062110, 0), (0x062110, 254)])
        self.assertEqual((80 - (p.word(0xB9) & 255)) % 256, 132)
        self.assertEqual((80 - p.byte(0x1EA2)) % 256, 4)

        # Isolate the dialogue timer boundary and final HP check.
        p.put(BODY + 2, 0x040A, 2)
        p.put(BODY + 57, 1)
        visit(p, 517)
        self.assertEqual((p.byte(BODY + 57), p.byte(0xEC)), (0, 0))
        visit(p, 518)
        self.assertIn(0x059AE4, p.trace)
        self.assertEqual((p.byte(BODY + 54) & 1, p.byte(BODY + 18)), (0, 6))
        self.assertEqual(self.assert_submission(p), (40, 0, 11, 14))
        p.put(BODY + 3, 8)
        p.put(BODY + 57, 1)
        p.put(BODY + 39, 0xA0)
        visit(p, 827)
        self.assertIn(0x059B30, p.trace)
        self.assertEqual(self.assert_submission(p), (40, 0, 11, 14))
        for t in (828, 829, 830):
            visit(p, t)
            self.assert_submission(p)
            camera(p)
            self.assertEqual(words(p, 0xB9, 0xBB), (716, 0xFE00 + int(t == 830)))

        contact(p, 1)
        self.assertIn(0x04CF5C, p.trace)
        self.assert_submission(p)
        p.d = BODY
        p.run(0x059E02)
        self.assertEqual((p.byte(0xC1), p.byte(BODY + 57)), (0x11, 30))
        p.d = 0
        p.run(0x7E2334)
        self.assertEqual(p.writes, [(0x06212C, 0x11), (0x06212D, 0)])
        p.d = BODY
        previous = words(p, 0x1EA2, 0x1EA4)
        for tick in range(1, 31):
            p.run(0x059E10, limit=2500)
            self.assertEqual(words(p, 0x1EA2, 0x1EA4), previous if tick < 30 else (0x8000, 0x8000))


@unittest.skipUnless(ROM and ASCENT, "Requires the X3 USA image and both private ascent runs")
class KaiserAscent(unittest.TestCase):
    def test_live_reverse_crossing_and_camera_history(self):
        from linux_x3_doppler_ascent import block, paired

        image = asm.load_game("X3")
        low, _, _ = paired(Path(ASCENT))
        start, upper = (asm.read(image, source, 32) for source in (0x0CE40E, 0x0CE4E8))
        for n in range(3408, 4089):
            b = block(low, n)

            def word(a):
                return int.from_bytes(b[a:a + 2], "little")

            self.assertEqual((word(0x1D32), word(0x1D30)), (0x101A, 2816), n)
            self.assertEqual((b[0x1D2A], b[0x1F1A]), (0, 0) if n < 3584 else (2, 1), n)
            palette = b[0x3A0:0x3C0]
            self.assertEqual(sum(palette[i:i + 2] != start[i:i + 2] for i in range(0, 32, 2)),
                             3 if n < 3584 else 16, n)
            self.assertEqual(palette == upper, n >= 3584, n)
            if n in (3431, 3583, 3584):
                self.assertEqual((word(0x09E0), word(0x1E60)),
                                 {3431: (2912, 2816), 3583: (2816, 2720), 3584: (2814, 2718)}[n])
            if n >= 3673:
                self.assertEqual(word(0xC1), 0x13 if n < 3837 else 0x17, n)
                self.assertEqual((word(0x1E98), word(0x1EA2), word(0x1EA4), word(0x1E5D), word(0x1E60),
                                  word(0xB9), word(0xBB), b[0xCF]),
                                 (0x0E01, 0xFF80, 0xF400, 1792, 2560, 768, 0xFE00, 9), n)


if __name__ == "__main__":
    unittest.main()
