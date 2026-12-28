"""Actor $05/$19 on X3 USA. Execute $07:97CA without replacing contact, motion or draw."""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
from test_x3_bank01_pickups import foreground

CAB = 0x0D18
X = 0x09D8


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires the X3 USA image")
class X3ShaftLift(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X3")

    def placed(self, stage=1):
        p = foreground(self.image, stage, 1)
        p.d = CAB
        left, y, actor, route = (1104, 1198, 5, 0) if stage == 1 else (4432, 2464, 0x19, 0x11)
        for at, value in ((CAB, 1), (CAB+10, actor), (CAB+11, route), (X+39, 16), (X+1, 2)):
            p.put(at, value)
        for at, value in ((CAB+5, left), (CAB+8, y), (0x1E5D, left-80), (0x1E60, y-174),
                          (X+5, left+48), (X+8, y-15), (X+16, 0x62FF), (X+32, 0xB404)):
            p.put(at, value, 2)
        # GFX $00, object sets 0 and 6. No stage graphics loader runs in this fixture.
        p.put(0x7F8200, 0xC0 if stage == 1 else 0)
        p.put(0x7F8300, 0x2D if stage == 1 else 0x29)
        self.step(p)
        self.assertEqual((left+48, y, 0xBCC3, 0x80), tuple(p.word(CAB+k) for k in (5, 8, 0x20, 0x1C)))
        self.assertEqual((2, 0, 0, 0x2D if stage == 1 else 0x29, 10, 2), tuple(p.byte(CAB+k) for k in (1, 2, 14, 17, 18, 22)))
        return p

    @staticmethod
    def step(p):
        for obj in (CAB, X):
            p.put(obj+0x22, p.word(obj+5), 2)
            p.put(obj+0x24, p.word(obj+8), 2)
        p.put(X+0x2C, 0)
        p.run(0x0797CA, limit=50000)

    def test_both_stops_through_contact_shake_and_release(self):
        for stage, home, target, steps in ((1, 1198, 688, 1021), (3, 2464, 1472, 1985)):
            p = self.placed(stage)
            self.step(p)
            self.assertEqual((2, 0x81, home), (p.byte(CAB+2), p.byte(CAB+44), p.word(CAB+8)))
            for n in range(1, steps+1):
                p.put(0x1E60, p.word(CAB+8)-140, 2)
                self.step(p)
                self.assertEqual((2, home*256 - n*128, home-15-n//2, (0, 1, 2, 1)[n % 4]),
                                 (p.byte(CAB+2), p.word(CAB+8)*256 + p.byte(CAB+7),
                                  p.word(X+8), p.byte(CAB+23) & 127))
            for n in range(41):
                self.step(p)
                y = target - (3 if n == 40 or n % 2 else 1)
                self.assertEqual((8 if n == 40 else 6, 40-n, y, 128, y-15, 2),
                                 (p.byte(CAB+2), p.byte(CAB+52), p.word(CAB+8), p.byte(CAB+7),
                                  p.word(X+8), p.byte(CAB+23) & 127))
            p.put(0x1F18, 2)
            self.step(p)
            self.assertEqual((4, 0x81), (p.byte(CAB+1), p.byte(CAB+14)))
            self.step(p)
            self.assertEqual(0, p.byte(CAB))

    def test_contacts_and_half_open_edges(self):
        for dx, dy, dash, state, x, y in ((54, -15, False, 2, 54, -15), (-55, -15, False, 0, -55, -15),
                                          (0, -16, True, 0, 0, -16), (0, -15, True, 2, 0, -15),
                                          (0, -8, False, 0, -6, -8), (1, -8, False, 0, 7, -8),
                                          (-54, 20, False, 0, -54, 20), (0, 45, False, 0, 0, 46)):
            p = self.placed()
            p.put(X+32, 0xB418 if dash else 0xB404, 2)
            p.put(X+5, 1152+dx, 2)
            p.put(X+8, 1198+dy, 2)
            self.step(p)
            self.assertEqual((state, x, y), (p.byte(CAB+2), p.word(X+5)-1152, p.word(X+8)-1198))

    def test_draw_limits(self):
        for dx, dy, visible in ((-56, 0, False), (-55, 0, True), (312, 0, True), (313, 0, False),
                                (0, -33, False), (0, -32, True), (0, 255, True), (0, 256, False)):
            p = self.placed()
            p.put(0x1E5D, 1152-dx, 2)
            p.put(0x1E60, 1198-dy, 2)
            self.step(p)
            self.assertEqual(visible, bool(p.byte(CAB+14)), (dx, dy))

    def test_rider_falls_back_to_a_lower_screen(self):
        for top, next_state in ((900, 2), (1024, 10)):
            p = self.placed()
            self.step(p)
            p.put(X+5, 1000, 2)
            p.put(0x1E60, 1246, 2)
            self.step(p)
            self.assertEqual(2, p.byte(CAB+2))
            self.step(p)
            self.assertEqual((4, 96), (p.byte(CAB+2), p.byte(CAB+52)))
            p.put(0x1E60, top, 2)
            for n in range(96):
                self.step(p)
            self.assertEqual((next_state, top+256, 128), (p.byte(CAB+2), p.word(CAB+8), p.byte(CAB+7)))
            if next_state == 10:
                for _ in range(240):
                    self.step(p)
                    if p.byte(CAB+2) == 0:
                        break
                self.assertEqual((0, 1196), (p.byte(CAB+2), p.word(CAB+8)))


if __name__ == "__main__":
    unittest.main()
