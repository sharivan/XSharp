"""Catfish $37. Check a complete capture, including the four-pixel lookahead.
The drawing queue is bypassed. Run reaction 5 in two pieces because the
native dispatch explicitly pulls its caller's return address from the stack.
"""
import hashlib
import os
from pathlib import Path
import struct
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
from native_probe import Probe


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires the X3 USA image")
class CatfishPlatformTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X3")

    def platform(self):
        a = 0x0D18
        p = Probe(self.image, db=6, d=a)
        for pos, value, size in ((0, 1, 1), (5, 1080, 2), (8, 896, 2), (10, 0x37, 1)):
            p.put(a + pos, value, size)
        p.run(0x01CBBB, limit=5000)
        self.assertEqual((p.byte(a + 0x16), p.byte(a + 0x28), p.word(a + 0x20)), (0x73, 17, 0xC5D4))
        # Only the solid row at Y=912 is needed in this room.
        p.put(0x09C2, 0x7E2000, 3)
        p.put(0x7E2001, 0x3B)
        for i in range(16):
            p.put(0x7E2800 + (9 * 16 + i) * 2, 1, 2)
        return p

    def bind(self, p, column):
        p.put(0x10D8, 1)
        p.put(0x10E2, column)
        p.d = 0x10D8
        p.put(2, 1 if column == 0x15 else 60)
        p.run(0x01A5AB, limit=6000)
        p.d = 0x0D18
        self.assertEqual(p.byte(p.d + 1), 6 if column == 0x15 else 2)

    def update(self, p):
        a = p.d
        p.put(a + 0x24, p.word(a + 8), 2)
        state = p.byte(a + 1)
        if state == 6:
            p.run(0x04B94A, limit=4000)
            p.run(0x02DD4F, stop={0x02DD58})
            p.run(0x01CBF3, limit=6000)
        else:
            p.run({2: 0x01CC5A, 8: 0x01CC24}[state], limit=6000, hooks={0x02D636: lambda q: None})

    def test_image_motion_and_reentry(self):
        p = self.platform()
        a = p.d
        self.bind(p, 0x0C)
        for _ in range(180):
            self.update(p)
        self.assertEqual(p.word(a + 8), 896)
        self.bind(p, 0x15)
        digest = hashlib.sha256()
        for t in range(263 + 1 + 274):
            if t == 263:
                p.put(0x10D8, 0)
            self.update(p)
            digest.update(struct.pack("<BHHB", p.byte(a + 7), p.word(a + 8), p.word(a + 28), p.byte(a + 23) & 127))
            if t == 255:
                self.assertEqual((p.word(a + 8), p.byte(a + 7)), (704, 192))
            if t == 263:
                self.assertEqual((p.byte(a + 1), p.byte(a + 52)), (8, 60))
            if t == 323:
                self.assertEqual((p.word(a + 1), p.word(a + 28)), (0x0202, 0xFF20))
        self.assertEqual((p.word(a + 8), p.byte(a + 7), p.word(a + 1)), (895, 0, 2))
        self.assertEqual(digest.hexdigest(), "27ed5b0a841f61a9553da19f38fdd5ca0a266c70b3fd969185201d873b4b5601")
        self.bind(p, 0x15)


if __name__ == "__main__":
    unittest.main()
