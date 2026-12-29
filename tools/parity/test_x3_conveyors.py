"""Blast Hornet floor visits in a controller-only BSNES recording."""

import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
from native_probe import Probe


def word(ram, pos):
    return int.from_bytes(ram[pos:pos+2], "little")


def displacement(ram, old, j):
    return (word(ram, j+5) - word(old, j+5)) * 256 + ram[j+4] - old[j+4]


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires the X3 USA image")
class X3ConveyorTerrain(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X3")

    def prepare_terrain(self, box, x, y, old_x, old_y, tiles, fraction=128, airborne=False):
        slot = 0x0D18
        p = Probe(self.image, db=6, d=slot)
        p.put(0x09C2, 0x7E2000, 3)
        for n, (tx, ty, material) in enumerate(tiles, 1):
            p.put(0, tx, 2)
            p.put(2, ty, 2)
            p.put(8, n, 2)
            p.put(0x7E2000+n, material)
            p.run(0x04BEC0)
        for off, value in [(0x20, box), (5, x), (8, y), (0x22, old_x), (0x24, old_y)]:
            p.put(slot + off, value, 2)
        p.put(slot+4, fraction)
        p.put(slot+7, 64)
        p.put(slot+47, int(airborne))
        return p

    def visit(self, *args):
        p = self.prepare_terrain(*args)
        slot = p.d
        p.run(0x04C0F7)
        self.assertEqual((64, 0, 0), (p.byte(slot+7), p.word(slot+26), p.word(slot+28)))
        return p.word(slot+5)*256 + p.byte(slot+4), p.word(slot+8), p.byte(slot+43)

    def test_notor_flat_and_step_up(self):
        for floor, upper, x, y, push in [
            (0x37, 0, 104, 175, -128), (0x38, 0, 104, 175, 128),
            (0x39, 0x45, 96, 175, -256), (0x39, 0x45, 104, 173, -256),
            (0x3A, 0x49, 111, 175, 256), (0x3A, 0x49, 104, 173, 256)
        ]:
            tiles = [(96, 192, floor), (96, 176, upper)]
            self.assertEqual((x*256+128+push, y, 4), self.visit(0xBCDD, x, 175, x, 175, tiles))
        for lower, push in [(0x39, 0), (0x3A, 0), (0x79, -128), (0x7A, 128)]:
            tiles = [(80, 192, lower), (80, 176, 0x45)]
            self.assertEqual((104*256+128+push, 175, 4), self.visit(0xBCDD, 104, 175, 104, 175, tiles))

    def test_hotareeca_side_samples_use_descriptor_center(self):
        for y, flag in [(48, 2), (80, 2), (96, 0), (128, 2)]:
            result = self.visit(0xC8E0, 103, 99, 104, 100, [(48, y, 0x33)], 64, True)
            self.assertEqual(((104 if flag else 103)*256+64, 99, flag), result)

    def test_hotareeca_depth_update_only_on_a_side_miss(self):
        # Translate the row test down one map cell into the ROM's rising band.
        for y, hit in [(48, True), (80, True), (96, False), (128, True)]:
            p = self.prepare_terrain(0xC8E0, 104, 116, 104, 116, [(48, y+16, 0x33)], 0, True)
            j = p.d
            p.put(j+7, 0)
            p.put(j+0x3D, 127)
            p.put(j+0x1A, (-192) & 65535, 2)
            p.put(j+0x1C, 192, 2)
            p.run(0x3DF9F9)
            self.assertEqual((104 if hit else 103, 115, 64, 64),
                             (p.word(j+5), p.word(j+8), p.byte(j+4), p.byte(j+7)))
            self.assertEqual((192, 192) if hit else (0xFF40, 176), (p.word(j+26), p.word(j+28)))
            self.assertEqual(hit, bool(p.byte(j+0x3C)))


class X3Conveyors(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        if not os.getenv("XSHARP_TEST_HORNET_CONVEYORS"):
            raise unittest.SkipTest("Requires the private Blast Hornet conveyor recording")
        cls.root = Path(os.environ["XSHARP_TEST_HORNET_CONVEYORS"])

    def read(self, i):
        return (self.root / f"{i}-WRAM.bin").read_bytes()

    def test_notor_floor_and_fire_visits(self):
        for j, start, push, y, launches in [
            (0xDD8, 20809, 128, 1055, (20850, 20874, 20898, 21048, 21071, 21095)),
            (0xE58, 20851, -128, 927, (20893, 20916, 20940, 21102, 21125, 21149))
        ]:
            old = self.read(start-1)
            moved = 0
            for i in range(start, 21151):
                r = self.read(i)
                self.assertEqual((1, 2, 8, 0x81), (r[j], r[j+1], r[j+10], r[j+14]), i)
                self.assertEqual((y, 0, 0, 4, 0x38 if push > 0 else 0x37, 0),
                                 (word(r, j+8), word(r, j+26), word(r, j+28),
                                  r[j+43], r[j+46], r[j+47]), i)
                self.assertEqual(i == 20858, r[0x9CC] == old[0x9CC], i)
                firing = i in launches
                dx = displacement(r, old, j)
                self.assertEqual(0 if firing or i == 20858 else push, dx, i)
                moved += dx != 0
                if firing:
                    vertical = j == 0xE58 and i >= launches[3]
                    self.assertEqual((4, 0x8A if vertical else 0x88), (r[j+2], r[j+23]), i)
                    shots = [(word(r, k+5) - word(r, j+5), word(r, k+8) - y)
                             for k in range(0x1318, 0x1518, 64) if r[k] and not r[k+1] and r[k+10] == 2]
                    self.assertEqual([(0, -30)] if vertical else [(push // 8, -25)], shots, i)
                old = r
            self.assertEqual(335 if push > 0 else 293, moved)

    def test_waiting_enemy_and_player_on_the_same_route(self):
        old = self.read(20701)
        idle = walk = dash = 0
        for i in range(20702, 21151):
            r = self.read(i)
            j = 0xD98
            if i >= 20809:
                self.assertEqual((1, 2, 8, 0, 2224, 1056, 0, 0),
                                 (r[j], r[j+1], r[j+10], r[j+14], word(r, j+5),
                                  word(r, j+8), r[j+43], r[j+46]), i)
            j = 0x9D8
            if r[0x9CC] != old[0x9CC] and r[j+43] == 4 and r[j+46] in (0x37, 0x38):
                dx = displacement(r, old, j)
                push = 128 if r[j+46] == 0x38 else -128
                vx = (word(r, j+26) + 32768) % 65536 - 32768
                if r[j+2] == 0:
                    self.assertEqual(push, dx, i)
                    idle += 1
                elif r[j+2] == 4 and abs(vx) == 376:
                    self.assertEqual(vx + push, dx, i)
                    walk += 1
                elif r[j+2] == 0x14 and abs(vx) == 885:
                    self.assertEqual(vx + push, dx, i)
                    dash += 1
            old = r
        self.assertEqual((56, 108, 79), (idle, walk, dash))


if __name__ == "__main__":
    unittest.main()
