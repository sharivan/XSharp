"""X2 event 45. Keep the edge pattern, the two priority columns and the final row distinct."""

import hashlib
import os
from pathlib import Path
import struct
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game, read
from native_cx4_segments import SegmentProbe
from native_resource_streams import probe
from test_x2_gator_wave import samples


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Requires the local X2 USA image")
class GatorOil(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")

    def test_bg3_overlay_window(self):
        self.assertEqual(read(self.image, 0x009E56, 16).hex(), "a03020b6af205f81a03220b6af205f81")
        self.assertEqual(read(self.image, 0x009371, 18).hex(), "a9178dc100a9098dce00a9ff8dbf008dc000")
        tiles, _ = probe("X2", self.image, 0x80)
        page, _ = probe("X2", self.image, 0x81)
        self.assertEqual((tiles.x, page.x), (3072, 2048))
        for y in range(32):
            for x in range(32):
                value = 0x200
                if 22 <= y <= 27:
                    value = (y - 22) * 32 + x
                    if 2 <= x < 30:
                        value |= 0x2000
                self.assertEqual(page.word(0x7F0000 + 64 * y + 2 * x), value, (x, y))
        # The transfer after command 0C updates 160 tiles, leaving the last row alone.
        self.assertIn(bytes.fromhex("a0a022078700"), read(self.image, 0x00D2C6, 48))
        self.assertTrue(all(tiles.word(0x7F0000 + i) == 0xFF00 for i in range(2560, 3072, 2)))

    def test_managed_wave_fixtures_cover_every_lane_and_support_visit(self):
        expected = {
            "approach": "95F7426E58424A1E89C61AB8B509311AC1F63883A6D4CFC7CC3CAA84B96F1B26",
            "crossing": "23504E97A3CBEF6B71943D584813F3B69B7A3752D0FFB48BA5C4DC4F7C56D2F7",
            "waiting": "23504E97A3CBEF6B71943D584813F3B69B7A3752D0FFB48BA5C4DC4F7C56D2F7",
            "held": "DBDC1366E1685F25073663C31CE8A0BA660EA9B1815DA00CD5FBE585AD5C86D7",
            "three": "DBDC1366E1685F25073663C31CE8A0BA660EA9B1815DA00CD5FBE585AD5C86D7",
            "four": "2C50027D71C18901CFB1A48DADE8B8394D62E0A8AC38C02845C56D0CAEEF85C6",
            "five": "EE3E22967D6FB15E69A5CCCAF1E9F116CED5DC9FD019BBA8165C145AA78A3954",
            "swap": "2C50027D71C18901CFB1A48DADE8B8394D62E0A8AC38C02845C56D0CAEEF85C6",
        }
        actual = {}
        for route, visits in samples(self.image).items():
            digest = hashlib.sha256()
            for row in visits:
                # Profile, height, velocity, projected Y, wave flag and all 128 samples.
                digest.update(struct.pack("<13i", *row[5:8], row[9], row[10], *row[11:]))
            actual[route] = digest.hexdigest().upper()
        self.assertEqual(expected, actual)

    def test_cx4_plane_matches_managed_projection(self):
        self.assertEqual(read(self.image, 0x01E331, 7).hex(), "bfe09f2f9d006a")
        pattern = read(self.image, 0x2F9FE0, 32)
        self.assertEqual(hashlib.sha256(pattern).hexdigest(),
                         "370572a9f748b83927e036692d29eba0d90d4f9b963f846351f14a4896d4af79")
        for samples, digest in (
            (bytes(128), "f5a320cee3e8b84007d6e84d3e90b04b5456b7d40ad8b64dc3d142bda8bdead2"),
            (bytes((i % 27 - 13) & 255 for i in range(128)),
             "4fe26f6dace092829045fb04d24b2d29311c678d2e01d365412f5a8ef854913d"),
        ):
            with self.subTest(digest=digest):
                cx = SegmentProbe(self.image, b"")
                cx.data[0xA00:0xA20] = pattern
                cx.data[0xB00:0xB80] = samples
                cx.gpr[0], cx.gpr[1] = samples[0], 0
                cx.run(0xC00)
                pixels = bytearray()
                for y in range(40):
                    for x in range(16, 240):
                        tile = (y // 8 * 32 + x // 8) * 16 + (y & 7) * 2
                        bit = 7 - (x & 7)
                        pixels.append((cx.data[tile] >> bit & 1) + 2 * (cx.data[tile + 1] >> bit & 1))
                pixels.extend([2] * (224 * 8))
                self.assertEqual(hashlib.sha256(pixels).hexdigest(), digest)


if __name__ == "__main__":
    unittest.main()
