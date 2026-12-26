"""Trilogy comparison of the pure rectangle reader. All descriptor inputs are synthetic WRAM."""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
from native_probe import C, N, V, Z, Probe


STARTS = {"X1": 0x849C0E, "X2": 0x08D865, "X3": 0x04CC5C}
LOCAL, PEER = 0x1628, 0x0BA8
A = (-5, -7, 4, 6)
B = (3, 2, 6, 3)


def compare(image, game, x, y, *, a=A, b=B, local=0, peer=0, saved=0x8000):
    p = Probe(image, db=0x86 if game == "X1" else 6, d=LOCAL, ix=16, x=PEER, y=saved, p=V)
    for actor, ptr, box, px, py, flags in (
        (LOCAL, 0x340, a, 256, 256, local), (PEER, 0x348, b, 256 + x, 256 + y, peer)
    ):
        p.put(actor + 4, 0xFF if actor == PEER else 0)
        p.put(actor + 5, px, 2)
        p.put(actor + 7, 0 if actor == PEER else 0xFF)
        p.put(actor + 8, py, 2)
        p.put(actor + 17, flags)
        p.put(actor + 32, ptr if box else 0, 2)
        for i, v in enumerate(box or ()):
            p.put(ptr + i, v & 255)
    p.run(STARTS[game])
    return p


@unittest.skipUnless(all(os.environ.get(f"XSHARP_TEST_ROM_{game}") for game in STARTS),
                     "Requires the three pinned cartridges")
class ContactComparator(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.images = {g: asm.load_game(g) for g in STARTS}

    def test_x3_adds_one_mirror_per_vertical_center(self):
        code = [asm.read(self.images[g], start, 265 if g == "X3" else 249) for g, start in STARTS.items()]
        self.assertEqual(code[0], code[1])
        third = code[2]
        # One BCC displacement changes by 16. Two extra sign tests and negations span eight bytes each.
        branch, first, second = [addr - STARTS["X3"] for addr in (0x04CD09, 0x04CD18, 0x04CD32)]
        self.assertEqual(third[branch] - code[0][branch], 16)
        self.assertEqual(third[:branch] + third[branch + 1:first] + third[first + 8:second] + third[second + 8:],
                         code[0][:branch] + code[0][branch + 1:])
        for game, image in self.images.items():
            for flags, hit in [(0, True), (0x80, game != "X3")]:
                # Without mirroring the two origins touch exactly at dy=-18.
                p = compare(image, game, -8, -18, local=flags)
                self.assertEqual(bool(p.p & C), hit)
            # Mirroring only the peer moves the lower inclusive edge from y=0 to y=4.
            p = compare(image, game, -8, 4, peer=0x80)
            self.assertEqual(bool(p.p & C), game == "X3")

    def test_touching_edges_and_signed_correction_for_both_axes_and_both_faces(self):
        for game, image in self.images.items():
            for local, peer in [(0, 0), (0x40, 0x80), (0x80, 0x40), (0xC0, 0xC0)]:
                x = (-A[0] if local & 64 else A[0]) - (-B[0] if peer & 64 else B[0])
                mirror = 128 if game == "X3" else 0
                y = (-A[1] if local & mirror else A[1]) - (-B[1] if peer & mirror else B[1])
                for dx, dy in [(-11, 0), (-10, 0), (10, 0), (11, 0), (0, -10), (0, -9),
                               (0, 9), (0, 10), (0, 0), (-9, 8), (9, -8), (10, 9)]:
                    p = compare(image, game, x + dx, y + dy, local=local, peer=peer)
                    self.assertEqual(bool(p.p & C), abs(dx) <= 10 and abs(dy) <= 9)
                    self.assertEqual((p.d, p.x, p.y, p.p & (N | Z), p.m, p.ix),
                                     (LOCAL, PEER, 0x8000, N, 8, 16))
                    self.assertEqual(p.word(4), 11 - abs(dx))
                    self.assertEqual(p.word(0), ((1 if dx > 0 else -1) * (11 - abs(dx))) & 0xFFFF)
                    if abs(dx) <= 10:
                        self.assertEqual(p.word(6), 10 - abs(dy))
                        self.assertEqual(p.word(2), ((1 if dy > 0 else -1) * (10 - abs(dy))) & 0xFFFF)
                    else:
                        self.assertEqual(p.word(2), 9)

    def test_null_descriptors_short_circuit_and_oversized_extents_wrap_in_eight_bits(self):
        for game, image in self.images.items():
            for a, b in [(None, B), (A, None)]:
                p = compare(image, game, 0, 0, a=a, b=b, saved=0)
                self.assertEqual((p.p & (N | Z | C | V), p.x, p.y, p.d), (Z | V, PEER, 0, LOCAL))
                self.assertEqual(p.trace.count(STARTS[game] + 0x40), 0)
            for x in [1, 2]:
                p = compare(image, game, x, 0, a=(0, 0, 254, 6), b=(0, 0, 3, 3))
                self.assertEqual(bool(p.p & C), x == 1)


if __name__ == "__main__":
    unittest.main()
