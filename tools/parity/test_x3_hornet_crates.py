"""Private BSNES checks for stage 01 columns, including OAM exhaustion."""

import os
from pathlib import Path
import struct
import unittest


def word(data, pos):
    return int.from_bytes(data[pos:pos + 2], "little")


def crate_pieces(data):
    palette = 4 + word(data, 2)
    pos = palette + 32
    for _ in range(2):
        pos += 1 + data[pos] * 4
    return data[palette:palette + 32], [
        struct.unpack_from("<BbbB", data, pos + 1 + 4 * n) for n in range(data[pos])]


def crate_oam(oam):
    """Preserve order and signed nine-bit X, including offscreen pieces."""
    for n in range(128):
        x, y, tile, attr = oam[n*4:n*4 + 4]
        if y == 240 or (attr & 63) != 0x2D:
            continue
        high = (oam[512 + n//4] >> (2 * (n % 4))) & 3
        yield (x - 256 * (high & 1), y - 256 if y > 240 else y, tile,
               attr >> 6, 16 if high & 2 else 8)


class X3HornetCrates(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        if not os.getenv("XSHARP_TEST_HORNET_CRATES"):
            raise unittest.SkipTest("Requires the four private Blast Hornet crate visits")
        cls.root = Path(os.environ["XSHARP_TEST_HORNET_CRATES"])
        art = Path(__file__).resolve().parents[2] / "XSharp.Enemies.X3/obj/Release/net9.0/CarryArmDeck.bin"
        cls.palette, cls.pieces = crate_pieces(art.read_bytes())

    def read(self, visit, i, domain="WRAM"):
        return (self.root / f"horn{visit}" / f"{i}-{domain}.bin").read_bytes()

    def test_roles_and_release(self):
        self.assertEqual(0x80, self.read(43, 33257)[0xD58 + 11])
        for visit, i, x, y, mask, count in [(43, 33490, 6792, 2264, 1, 6),
                                           (53, 33900, 7000, 2216, 2, 5),
                                           (59, 34350, 7208, 2216, 4, 5)]:
            r = self.read(visit, i)
            boxes = [j for j in range(0xD18, 0x10D8, 64) if r[j] and r[j+10] == 0x4B and word(r, j+5) == x]
            self.assertEqual(count, len(boxes))
            self.assertEqual(mask, r[boxes[0]+11])
            for index, j in enumerate(boxes):
                self.assertEqual(y - 48 * index, word(r, j+8))
                self.assertEqual((2, 6, 3 if index else 1), tuple(r[j+1:j+4]))
                self.assertEqual(0xCC78 if index else 0xCC82, word(r, j+32))
                self.assertEqual(15, r[j+40])
                if index:
                    self.assertEqual(boxes[0], word(r, j+56))
        j = 0xD58
        for i, hp in [(33601, 8), (33615, 5), (33617, 2), (33619, 0)]:
            self.assertEqual(hp, self.read(46, i)[j+39] & 127)
        for i in range(33620, 33626):
            self.assertEqual(i - 33619, self.read(46, i)[j+54])
        self.assertEqual(255, self.read(46, 33626)[j+58])
        self.assertEqual(30, self.read(46, 33627)[j+53])
        for i, height, speed in [(33662, 2024, 0), (33663, 2024.25, 64),
                                 (33708, 2294.25, 2944), (33709, 2020.25, 0),
                                 (33770, 2020.50, 64)]:
            r = self.read(46, i)
            self.assertEqual(int(256 * height), word(r, j+8) * 256 + r[j+7])
            self.assertEqual(-speed & 65535, word(r, j+28))
        self.assertEqual(60, self.read(46, 33709)[j+53])
        # On re-entry the first column occupies a different slot in free fall.
        r = self.read(53, 33990)
        self.assertEqual((75, 1, 0, 0, 2024), (r[0xD22], r[0xD23], r[0xD1A], r[0xD1B], word(r, 0xD20)))

    def test_impact_wall_slide_and_tied_slots(self):
        for i in range(34230, 34237):
            r = self.read(59, i)
            j = 0xDD8
            self.assertEqual(2215, word(r, j+8))
            self.assertEqual((4, 4, i - 34230, 34261 - i), (r[j+2], r[j+43], r[j+54], r[0x1E8A]))
        r = self.read(59, 34237)
        self.assertEqual(60, r[0xDD8+53])
        self.assertEqual(2020, word(r, 0xDD8+8))
        for i, action in [(34350, 0), (34410, 18)]:
            r = self.read(59, i)
            self.assertEqual((7178, 129, action), (word(r, 0x9DD), r[0xA04], r[0x9DA]))

        for i, order in [(33778, [41] * 20 + [45] * 3 + [41] * 20),
                         (33806, [45] * 9 + [41] * 20 + [45] * 27)]:
            r = self.read(53, i - 1)
            self.assertEqual([6, 6, 6], [r[j + 18] for j in (0xD58, 0xD98, 0xD18 if i == 33778 else 0xDD8)])
            oam = self.read(53, i, "OAM")
            self.assertEqual(order, [oam[j+3] & 63 for j in range(0, 512, 4)
                                    if oam[j+1] != 240 and (oam[j+3] & 63) in (41, 45)])

    def test_queue_six_pieces_and_limits(self):
        self.assertEqual(9, len(self.pieces))
        for visit, start, end, totals in [(43, 33390, 33600, (8772, 0, 0)),
                                          (46, 33602, 34200, (2715, 336, 11)),
                                          (53, 33753, 34029, (7353, 0, 0)),
                                          (59, 33753, 34500, (13939, 107, 7))]:
            packed = missing = saturated = 0
            for i in range(start, end + 1):
                oam = self.read(visit, i, "OAM")
                state = self.read(visit, i - 1)
                if self.read(visit, i)[0x9CC] == state[0x9CC]:
                    # Frames held through the extra vblank still show the preceding image.
                    self.assertEqual(self.read(visit, i - 1, "OAM"), oam)
                    state = self.read(visit, i - 2)
                expected = []
                for slot in range(0xD18, 0x10D8, 64):
                    if not state[slot] or state[slot+10] != 0x4B or state[slot+14] != 0x81:
                        continue
                    self.assertEqual((6, 0x2C, 0x82, 0x60),
                                     (state[slot+18], *state[slot+22:slot+25]))
                    x = word(state, slot+5) - word(state, 0x1E5D)
                    y = word(state, slot+8) - word(state, 0x1E60)
                    for flags, u, v, tile in self.pieces:
                        if -16 < y + v < 224:
                            expected.append(((x + u + 256) % 512 - 256, y + v,
                                             tile + 0x60, flags >> 6, 16))
                actual = list(crate_oam(oam))
                # Every non-crate OBJ occupying an entry leaves one less available.
                capacity = len(actual) + sum(y == 240 for y in oam[1:512:4])
                self.assertEqual(expected[:capacity], actual, (visit, i))
                if actual:
                    self.assertEqual(self.palette, self.read(visit, i, "CGRAM")[448:480])
                packed += len(actual)
                if len(expected) > capacity:
                    saturated += 1
                    missing += len(expected) - capacity
            self.assertEqual(totals, (packed, missing, saturated))
