"""Wire Sponge's X2 seed termination and linked support retirement."""
from hashlib import sha256
import os
from pathlib import Path
from struct import pack
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game, read
from native_obj_order import Submission, project
from native_object_pixels import opaque_points
from native_x2_sponge_cable import resources
from native_probe import Probe


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Requires the X2 USA image")
class ThornTests(unittest.TestCase):
    def test_flying_seed_uses_the_body_page_in_the_encounter_atlas(self):
        image = load_game("X2")
        binding, vram, valid = resources(image)
        seed = 0x1318
        p = Probe(image, db=6, d=seed)
        for address, value in binding.items():
            p.put(address, value)
        p.put(seed, 1)
        p.run(0x03DA3B, stop=(0x03DA5F,), limit=400)
        self.assertEqual([p.byte(seed + i) for i in (17, 18, 22, 23, 24)],
                         [0x29, 6, 62, 0x80 | 94, 0])

        # Same serialization as EmbeddedCropsAndPivotsMatchAllEncounterAssemblies.
        # Compose the 113 poses from the loaded tiles, independently of the PNG.
        colors = {}
        for row in (0x05B7A0, 0x05B7E0):
            colors[row, 0] = 0
            for i in range(1, 16):
                k = int.from_bytes(read(image, row + i * 2, 2), "little")
                colors[row, i] = ((k & 31) << 19) | ((k & 992) << 6) | ((k >> 7) & 248)

        digest = sha256()
        for pose in range(113):
            attr = 0x28 if 76 <= pose <= 93 or 96 <= pose <= 102 else 0x29
            row = 0x05B7E0 if 76 <= pose <= 85 or 96 <= pose <= 102 else 0x05B7A0
            actor = Submission(seed, 6, 128, 128, attr, 62, pose, 0)
            cells = project("X2", image, [actor], (0, 0), 24)
            dots = opaque_points(cells, vram, valid)
            if pose == 94:
                self.assertEqual(len(dots), 52)
            xs, ys = zip(*dots)
            left, top = min(xs), min(ys)
            width, height = max(xs) + 1 - left, max(ys) + 1 - top
            digest.update(pack("<iiii", width, height, 128 - left, 128 - top))
            for y in range(top, top + height):
                for x in range(left, left + width):
                    ink = dots[x, y][0][1] & 15 if (x, y) in dots else 0
                    digest.update(pack("<i", colors[row, ink]))
        self.assertEqual(digest.hexdigest(), "7a00ee314ef1b6ee5335040a7f268d061bc1ad6c20230859faa34ec89bdac0ed")

    def test_charge_and_weapon_suffixes_share_one_burst(self):
        image = load_game("X2")
        seed, first = 0x1318, 0x1818
        # Supply the post-weapon-scan health or enter at the owner signal check.
        for entry, hp, burst, linked in ((0x03DAFA, 5, True, False), (0x03DC0F, 2, True, True),
                                         (0x03DC20, 0x80, True, True), (0x03DC20, 0x82, False, False)):
            for full in (False, True):
                p = Probe(image, db=6, d=seed)
                p.put(seed, 1)
                p.put(seed + 5, 6175, 2)
                p.put(seed + 8, 172, 2)
                p.put(seed + 39, hp)
                p.put(seed + 56, first, 2)
                p.put(0x7FCD94, int(entry != 0x03DC20))
                for i in range(40 if full else 3):
                    p.put(first + i*32, 1)
                cues = []
                p.run(entry, stop=(0x03DC3E,), limit=3400, hooks={0x851E: lambda q: cues.append(q.a & 255)})
                self.assertEqual(cues, [0x23] if burst else [])
                self.assertEqual(p.trace.count(0x08E0F0), int(burst))
                self.assertEqual(p.byte(seed), int(not burst))
                self.assertEqual(p.byte(first + 1), 6 if linked else 0)
                if burst and not full:
                    self.assertEqual((p.byte(0x1882), p.word(0x187D), p.word(0x1880)), (2, 6175, 172))
                else:
                    self.assertEqual(p.byte(0x1882), 0)


if __name__ == "__main__":
    unittest.main()
