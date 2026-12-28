"""X3 USA Gravity Beetle. Run the projectile palette writer and the complete
window program. Hash the two WRAM edges before display, including empty rows.
Only the audio command is intercepted. Frame counter 1 skips particle requests.
"""
import hashlib
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
from native_probe import Probe


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires the X3 USA image")
class GravityWindowTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X3")

    def test_child_uses_obj_five_in_either_direction(self):
        for flags in (0x29, 0x69):
            p = Probe(self.image, db=6, d=0x0D18, x=0x1318, ix=16)
            p.put(p.d + 0x11, flags)
            p.put(p.d + 0x16, 0x5B)
            p.run(0x13F949)
            self.assertEqual((p.byte(0x1322), p.byte(0x1329), p.byte(0x132E)),
                             (0x22, flags + 2, 0x5C))
            self.assertEqual([p.word(0x0CEAA8 + 2 * i) for i in range(16)], [
                0x4A0D, 0x2042, 0x5D63, 0x65E5, 0x6F64, 0x7FE4, 0x0DDD, 0x12DE,
                0x1BDF, 0x1C9C, 0x40CC, 0x3D69, 0x522F, 0x66D5, 0x7BDE, 0x18A5])

    def run_window(self, x):
        p = Probe(self.image, db=6, d=0x1818)
        p.put(p.d, 1)
        p.put(p.d + 5, 6656 + x, 2)
        p.put(p.d + 8, 300, 2)
        p.put(p.d + 10, 0x23)
        p.put(0x09CC, 1)
        sounds = []
        p.run(0x01D175, limit=4000, hooks={0x01802B: lambda q: sounds.append(q.a & 255)})
        self.assertEqual(sounds, [0x71])
        self.assertEqual((p.byte(0x08ED), p.byte(0x08F4)), (1, 1))

        def edges():
            return bytes(p.byte(page + row) for row in range(89) for page in (0x7FE100, 0x7FE200))

        yield edges()
        for _ in range(80):
            p.run(0x01D1F2, limit=4000)
            yield edges()
        self.assertEqual(p.byte(p.d + 2), 4)
        p.put(0x1F54, 4)
        p.run(0x01D21B)
        yield edges()
        while True:
            p.run(0x01D231, limit=4000, stop={0x02D928})
            if p.pc == 0x02D928:
                break
            yield edges()
        self.assertEqual((p.byte(0x08ED), p.byte(0x08F4)), (0, 0))

    def test_initialization_expansion_hold_and_closing(self):
        for x, count, expected in (
            (171, 157, "db6b4e74703fefa3987dec432bc08f112d64455d96c579617a527e06c7c6f87f"),
            (38, 119, "7b7da1668643269cd434be1820ad24630213509c2cabc3446ff6de6270622421"),
            (232, 157, "c88050af21d669b1f7879ca802038ee164da9f07f27a52b7124a3ffe534be21d"),
            (128, 157, "19b9b0bd828d8b8cedd76da24ae8b7fc223e6f56b683577b9750be53fe696dbc"),
        ):
            with self.subTest(x=x):
                rows = list(self.run_window(x))
                self.assertEqual(len(rows), count)
                self.assertEqual(hashlib.sha256(b"".join(rows)).hexdigest(), expected)


if __name__ == "__main__":
    unittest.main()
