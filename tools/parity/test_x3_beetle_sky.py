"""X3 USA event $05. Exercise both original placements, waits and BG2 scroll."""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
from native_probe import Probe

SLOT = 0x1D18
EVENT = 0x03C4CF


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires the X3 USA image")
class X3BeetleSky(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X3")

    def placed(self, second=False):
        p = Probe(self.image, db=6, d=SLOT)
        p.put(SLOT, 1)
        p.put(SLOT+10, 5)
        p.put(SLOT+11, int(second))
        p.put(SLOT+5, 6560 if second else 2560, 2)
        p.put(SLOT+8, 384 if second else 2944, 2)
        p.put(0x1FAE, 3)
        p.put(0x09DD, 2559, 2)
        p.put(0x1E9D, 1536, 2)
        p.put(0x1EA0, 256, 2)
        return p

    def test_admission_then_two_distinct_transfers_and_scroll(self):
        for second in (False, True):
            with self.subTest(second=second):
                p = self.placed(second)
                p.run(EVENT)
                self.assertEqual((1, 0, 1536, 256),
                                 (p.byte(SLOT), p.byte(SLOT+1), p.word(0x1E9D), p.word(0x1EA0)))
                p.put(0x09DD, 2560, 2)
                p.run(EVENT)
                self.assertEqual((0x81, 2, 12, 0, 0),
                                 (p.byte(SLOT), p.byte(SLOT+1), p.byte(0x1E99),
                                  p.word(0x1E9D), p.word(0x1EA0)))
                # A busy worker delays the object request, then the tile request.
                p.put(0x40, 1)
                p.put(0x1F18, 2)
                p.run(EVENT)
                self.assertEqual((0, 2, 0), (p.byte(SLOT+2), p.byte(0x1F18), p.byte(0x1F61)))
                p.put(0x40, 0)
                p.run(EVENT)
                self.assertEqual((2, 2, 0x13, 1, 0x68), tuple(
                    p.byte(addr) for addr in (SLOT+2, SLOT+3, 0x1F18, 0x1F19, 0x1F61)))
                for _ in range(7):
                    p.run(EVENT)
                    self.assertEqual((2, 0), (p.byte(SLOT+2), p.byte(0x1F5D)))
                p.put(0x40, 0)
                p.run(EVENT)
                self.assertEqual((4, 4), (p.byte(SLOT+2), p.byte(0x1F5D)))
                for _ in range(4):
                    p.run(EVENT)
                    self.assertEqual((0x81, 4), (p.byte(SLOT), p.byte(SLOT+2)))
                p.put(0x1F5D, 0)
                p.put(0x1E5D, 2560, 2)
                p.run(EVENT)
                self.assertEqual((1, 6, 0), (p.byte(SLOT), p.byte(SLOT+2), p.word(0x1E9D)))
                for tick, delta, expected in ((201, 0, 65535), (202, 0, 65535), (203, 4, 2), (204, -3, 65535)):
                    p.put(0x1E7A, 2560-delta, 2)
                    p.put(0x09CC, tick, 2)
                    p.run(EVENT)
                    self.assertEqual((expected, 0), (p.word(0x1E9D), p.word(0x1EA0)))

    def test_duplicate_does_not_clear_the_active_resource(self):
        p = self.placed(True)
        p.put(SLOT+16, 1)
        p.put(SLOT+26, 5)
        p.put(0x1F61, 0x68)
        p.run(EVENT)
        self.assertEqual(1, p.byte(SLOT))
        p.put(0x09DD, 6560, 2)
        p.run(EVENT)
        self.assertEqual((0, 1, 0x68, 1536), (p.byte(SLOT), p.byte(SLOT+16), p.byte(0x1F61), p.word(0x1E9D)))


class X3BeetleLayers(unittest.TestCase):
    @unittest.skipUnless(os.environ.get("XSHARP_TEST_BEETLE_ROOF"), "Requires the private roof capture")
    def test_roof_with_additive_clouds(self):
        self.compare(Path(os.environ["XSHARP_TEST_BEETLE_ROOF"]),
                     ((21195, 22072), (21210, 32346), (21225, 34967), (21255, 32670)), clouds=True)

    @unittest.skipUnless(os.environ.get("XSHARP_TEST_BEETLE_WINDOW"), "Requires the private window capture")
    def test_window_without_clouds(self):
        self.compare(Path(os.environ["XSHARP_TEST_BEETLE_WINDOW"]), ((27390, 7892), (27420, 7892)), clouds=False)

    def compare(self, folder, samples, *, clouds):
        from linux_x3_tunnel import pixels, stage_cell, tile_pixel, u16, visible_objects, visible_source

        for frame, sky_pixels in samples:
            with self.subTest(frame=frame):
                def data(i, domain):
                    return (folder / f"{i}-{domain}.bin").read_bytes()

                video = pixels(folder / f"{frame}.png")
                self.assertEqual(256*224*4, len(video))
                vram, colors, oam = (data(frame, key) for key in ("VRAM", "CGRAM", "OAM"))
                previous = data(frame-1, "WRAM")
                x1, y1, x2, y2, x3, y3 = (u16(previous, a) for a in range(0xB5, 0xC1, 2))
                objects = visible_objects(vram, oam, colors)
                count = 0
                for y in range(224):
                    for x in range(256):
                        source, expected = visible_source(
                            stage_cell(vram, 1, x+x1, y+1+y1),
                            stage_cell(vram, 2, x+x2, y+1+y2), objects.get((x, y)))
                        count += source == "BG2L"
                        if not source.startswith("OBJ"):
                            expected = u16(colors, 2*expected) & 0x7FFF
                            # BG3SC $09. BG1 and BG2 receive saturated addition.
                            u, v = x+x3, y+1+y3
                            word = u16(vram, 0x1000+(u & 256)*8+(v & 248)*8+(u & 248)//4)
                            cloud = clouds and tile_pixel(vram, 0, word & 1023,
                                               (u & 7) ^ (7 if word & 0x4000 else 0),
                                               (v & 7) ^ (7 if word & 0x8000 else 0), 2)
                            if cloud:
                                tone = u16(colors, 2*cloud)
                                expected = sum(min(31, ((expected >> bit) & 31) +
                                                     ((tone >> bit) & 31)) << bit for bit in (0, 5, 10))
                        start = (256*y+x)*4
                        actual = sum((video[start+c] >> 3) << (5*c) for c in range(3))
                        if expected != actual:
                            self.fail(f"{frame} {source} at {x},{y}: {expected} vs {actual}")
                self.assertEqual(sky_pixels, count)


if __name__ == "__main__":
    unittest.main()
