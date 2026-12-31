"""X3 USA. Separate the five fetched bytes from the terrain and facing remaps."""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
from native_probe import C, N, V, Z, Probe

PLAYER = 0x09D8
# Actions observed in the intro and Sigma probes. The stride is six. The CPU reads five bytes.
ACTIONS = {2: (256, 0, 0), 4: (376, 0, 0), 6: (0, 1363, 64), 8: (0, 0, 64),
           0x10: (376, 1363, 64), 0x12: (256, -512, 0), 0x14: (885, 0, 0), 0x3A: (0, 0, 64)}
WALK = (456, 376, 408, 376, 376, 376)


class Reads(Probe):
    def _data(self, name, mode, arg, pc):
        if pc in (0x04AF74, 0x04AF81, 0x04AF88, 0x04AF96, 0x04CB15, 0x04CB2D):
            self.rows.append((pc, self._effective(mode, arg), self.x, self.m, self.ix, self.db))
        super()._data(name, mode, arg, pc)


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires X3 USA")
class MotionRows(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X3")

    def probe(self, facing, old):
        p = Reads(self.image, d=PLAYER, db=6, p=C | V | N, y=0xF7)
        p.rows = []
        p.put(PLAYER+17, old)
        p.put(PLAYER+0x68, (facing << 8) | 0x40, 2)
        return p

    def test_action_word_sign_comes_from_the_high_byte_of_bit(self):
        for action, (horizontal, vertical, gravity) in ACTIONS.items():
            for facing in (0, 0x40, 0x80, 0xC0):
                p = self.probe(facing, facing ^ 0x40)
                p.put(PLAYER+2, action)
                p.put(PLAYER+31, 0xED)
                p.put(PLAYER+30, 0xFF)
                p.run(0x04AF67)
                off = 3*action
                signed = horizontal if facing & 0x40 else -horizontal
                with self.subTest(action=action, facing=facing):
                    self.assertEqual(p.rows, [(pc, start+off, off, width, 8, 6) for pc, start, width in (
                        (0x04AF74, 0x06B272, 16), (0x04AF81, 0x06B274, 16), (0x04AF88, 0x06B276, 8))])
                    self.assertEqual((p.word(PLAYER+26), p.word(PLAYER+28), p.byte(PLAYER+30)),
                                     (signed & 65535, vertical & 65535, gravity))
                    self.assertEqual((p.byte(0), p.byte(PLAYER+31), p.x, p.y), (action, 0xED, off, 0xF7))
                    self.assertEqual((p.d, p.db, p.m, p.ix, p.s), (PLAYER, 6, 8, 8, 0x1FF))
                    self.assertEqual(p.p & (C | N | V | Z), (V if facing & 0x40 else 0) | (0 if gravity else Z))

    def test_all_surface_bytes_previous_motion_and_independent_facing(self):
        seen = set()
        for surface in range(256):
            # CPX / BPL at CADB..CAFA. The first sign test wraps back to class zero at $83.
            base = (4 if surface == 0 else 0 if surface < 3 or surface >= 0x83 else
                    1 if surface < 5 else 2 if surface < 9 else 3 if surface < 13 else 4)
            for speed, old in ((1, 0), (0xFF00, 0x40), (0, 0), (0, 0x40)):
                positive = bool(old & 64) if speed == 0 else speed == 1
                group = (4 if positive else 5) if base == 4 else base ^ int(positive)
                for facing in (0, 64):
                    p = self.probe(facing, old)
                    p.put(PLAYER+0x2E, surface)
                    p.put(PLAYER+26, speed, 2)
                    p.put(PLAYER+28, 0xFFA1, 2)
                    p.run(0x04AF8E)
                    expected = []
                    if positive and base != 4:
                        expected.append((0x04CB15 if speed else 0x04CB2D, 0x06B46C+base, base, 8, 8, 6))
                    expected.append((0x04AF96, 0x06B326+group*2, group*2, 16, 8, 6))
                    seen.add(group)
                    signed = WALK[group] if facing else -WALK[group]
                    with self.subTest(surface=surface, speed=speed, old=old, facing=facing):
                        self.assertEqual(p.rows, expected)
                        self.assertEqual((p.word(PLAYER+26), p.word(PLAYER+28)), (signed & 65535, 0xFFA1))
                        self.assertEqual((p.d, p.db, p.m, p.ix, p.s, p.x, p.y), (PLAYER, 6, 8, 8, 0x1FF, group*2, 0xF7))
                        # On the positive path BIT supplies Z as well as V. INC sets N and Z on negation.
                        flags = V | (0 if WALK[group] & 0x4040 else Z) if facing else N
                        self.assertEqual(p.p & (V | N | Z), flags)
        self.assertEqual(seen, set(range(6)))


if __name__ == "__main__":
    unittest.main()
