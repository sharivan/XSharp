"""Two controller-only Volt Catfish alarms. Requires the private BSNES exports."""
from collections import Counter
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))


@unittest.skipUnless(os.environ.get("XSHARP_TEST_VOLT_TRAPPERS"), "Requires Volt Catfish frames 18001–18450")
class TrapperRecordingTests(unittest.TestCase):
    def setUp(self):
        self.folder = Path(os.environ["XSHARP_TEST_VOLT_TRAPPERS"])

    def data(self, frame, domain="WRAM"):
        return (self.folder / f"{frame}-{domain}.bin").read_bytes()

    def test_map_and_active_object_lists(self):
        from linux_x3_tunnel import u16

        roles, bodies = Counter(), Counter()
        for frame in range(18001, 18451):
            ram = self.data(frame)
            # World Y = 2744, row 11 in screen row 10. Include the two
            # boundary cells since the images are mirrored around the center.
            for center, expected in ((568, (72, 70, 71)), (808, (69, 72, 69))):
                cells = []
                for column in range((center - 15) >> 4, ((center + 15) >> 4) + 1):
                    screen = ram[0xE800 + 10*32 + (column >> 4)]
                    cells.append(u16(ram, 0x2800 + screen*512 + 11*32 + (column & 15)*2))
                self.assertEqual(tuple(cells), expected, (frame, center))
            for j in range(0xD18, 0x1318, 64):
                if ram[j] and ram[j+1] == 2 and ram[j+10] == 0x3D:
                    bodies[ram[j+17], ram[j+18]] += 1
            for j in range(0x1818, 0x1D18, 32):
                if ram[j] and ram[j+1] == 2 and ram[j+10] == 0x2D:
                    roles[ram[j+3], ram[j+17], ram[j+18]] += 1
        self.assertEqual(bodies, {(0x2F, 6): 325})
        self.assertEqual(roles, {(0, 0x2F, 4): 149, (0, 0x2F, 12): 176,
                                 (2, 0x2F, 4): 384, (4, 0x0F, 2): 96})

    def test_terminal_image_is_fully_covered_by_low_bg1(self):
        from linux_x3_tunnel import object_colors, stage_cell, u16, verify_stage_frame, visible_objects

        sources = Counter()
        for first, address, center, expected in ((18181, 0x1858, 568, 22656), (18305, 0x1878, 808, 23760)):
            covered = 0
            for frame in range(first - 1, first + 49):
                oam = self.data(frame, "OAM")
                slots = [j for j in range(128) if oam[4*j+1:4*j+3] == bytes((176, 0xD0))
                         and oam[4*j+3] & 63 == 15]
                if frame in (first - 1, first + 48):
                    self.assertFalse(slots, frame)
                    continue
                # The effect exists before its first submission. The camera
                # belongs to the immediately preceding update, not the spawn.
                ram = self.data(frame - 2)
                a = address
                self.assertEqual((ram[a+1], ram[a+3], ram[a+10], ram[a+17], ram[a+18]), (2, 4, 0x2D, 15, 2))
                self.assertEqual((u16(ram, a+5), u16(ram, a+8)), (center, 2744))
                self.assertEqual(len(slots), 2, frame)
                self.assertEqual(slots[1], slots[0]+1, frame)
                scroll = self.data(frame - 1)
                x, y = u16(scroll, 0xB5), u16(scroll, 0xB7)
                for j, dx, flags in zip(slots, (0, -15), (0x4F, 0x0F)):
                    high = (oam[512 + j//4] >> (2*(j % 4))) & 3
                    self.assertEqual(high & 2, 2)
                    self.assertEqual(oam[4*j] - (high & 1)*256 + x, center + dx)
                    self.assertEqual(oam[4*j+1] + y, 2744 - 8)
                    self.assertEqual(oam[4*j+3], flags)
                vram, cgram = self.data(frame, "VRAM"), self.data(frame, "CGRAM")
                objects = visible_objects(vram, oam, cgram)
                dark = object_colors(vram, oam, cgram, slots, 0, 7)
                for (px, py), color in dark.items():
                    self.assertIn(objects[px, py][2], slots)
                    high, index = stage_cell(vram, 1, x+px, y+py+1)
                    self.assertFalse(high)
                    self.assertNotEqual(index, 0)
                    self.assertNotEqual(u16(cgram, index*2) & 0x7FFF, color)
                covered += len(dark)
                sources.update(verify_stage_frame(self.folder, frame)["pixels"])
            self.assertEqual(covered, expected)
        self.assertEqual(sources, {"BG1L": 4298326, "BG2L": 979615, "OBJ2": 158347, "OBJ3": 68736})


if __name__ == "__main__":
    unittest.main()
