"""Run the X3 USA entrance, retained collision probe and stationary stage 06 guard."""
import os
from pathlib import Path
import struct
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
from test_x3_bank01_pickups import foreground
from test_x3_vehicle_controls import boarded, vehicle_visit


BODY = 0x0D58


def place(p, role=1):
    p.d = BODY
    x, y = (1440, 928) if role == 1 else (4480, 2208)
    for offset, value in ((0, 1), (5, x), (8, y), (10, 0x2D | role << 8)):
        p.put(BODY+offset, value, 2)
    p.run(0x07F1AD, limit=4000)


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires the X3 USA image")
class HammaHamma(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X3")

    def stage(self):
        p = foreground(self.image, 6, 6)
        p.put(0x09FF, 16)
        for address, value in ((0x1E5D, 1280), (0x1E60, 768), (0x09DD, 1316), (0x09E0, 927)):
            p.put(address, value, 2)
        return p

    def test_helit_release_changes_only_the_first_landing_probe(self):
        for reuse in (False, True):
            p = self.stage()
            if reuse:
                p.d = BODY
                for offset, value in ((0, 1), (5, 832), (8, 782), (10, 0x0D)):
                    p.put(BODY+offset, value, 2)
                p.run(0x07A90A, limit=5300)
                p.put(BODY+7, 32)
                p.run(0x02D917, limit=7000)
                self.assertEqual((0, 1), (p.byte(BODY), p.byte(BODY+0x2F)))
            place(p)
            self.assertEqual((0xE6, 128, 1312, 1, 1), (p.byte(0x0A7B), p.byte(0x0A46), p.word(0x0A88),
                                                      p.byte(0x1F1D), p.byte(0x1F4F)))
            limits = (0x1E6E, 0x1E70, 0x1E78, 0x1E7E)
            self.assertEqual((1280, 1280, 768, 768), tuple(map(p.word, limits)))
            p.put(0x09DD, 1310, 2)
            p.run(0x07F434)
            self.assertEqual(144, p.byte(BODY+0x35))
            p.put(0x09DD, 1311, 2)
            for i in range(144):
                p.run(0x07F434)
                self.assertEqual(6 if i < 143 else 8, p.byte(BODY+2))
            self.assertEqual((1280, 1280, 768, 1632), tuple(map(p.word, limits)))
            self.assertEqual((800, 0xFA80, int(reuse)), (p.word(BODY+8), p.word(BODY+28), p.byte(BODY+47)))
            for floor, count, fraction in ((927, 24, 32), (1183, 46, 32), (1407, 41, 160), (1695, 52, 160)):
                if not reuse and floor == 927:
                    count = 23
                for tick in range(1, count+1):
                    # The normal actor sweep saves both previous integer coordinates before dispatch.
                    p.put(BODY+0x22, p.word(BODY+5), 2)
                    p.put(BODY+0x24, p.word(BODY+8), 2)
                    p.put(0xA4, 0)
                    p.run(0x07F47B, limit=22000)
                    if tick != count:
                        self.assertEqual((8, 0xE6), (p.byte(BODY+2), p.byte(0x0A7B)))
                self.assertEqual((1440, floor, fraction if reuse else (fraction+96) % 256, 0, 0xFA80),
                                 (p.word(BODY+5), p.word(BODY+8), p.byte(BODY+7), p.byte(BODY+47), p.word(BODY+28)))
                self.assertEqual((16, 3, 1, 1), tuple(p.byte(a) for a in (0x1E8A, 0x1E93, 0x1E8F, 0x1E91)))
                if floor == 1695:
                    self.assertEqual((0, 0x80, 0, 0, 2), (p.byte(BODY+2), p.byte(0x0A7B), p.byte(0x1F1D),
                                                         p.byte(0x1F4F), p.byte(BODY+0x28)))
                else:
                    self.assertEqual((10, 1), (p.byte(BODY+2), p.byte(BODY+53)))
                    p.run(0x07F4B6, limit=100000)
                    self.assertEqual((8, 1320, floor+24), (p.byte(BODY+2), p.word(0x2C), p.word(0x2E)))

    def test_both_fragment_lists_agree_and_floor_effects_keep_their_own_priority(self):
        pairs = asm.read(self.image, 0x06C3DD, 34)
        offsets = [(int.from_bytes(pairs[i:i+1], "little", signed=True), pairs[i+1])
                   for i in range(0, len(pairs)-2, 2)]
        self.assertEqual([(-112, 24), (-112, 40), (-104, 32), (-96, 24), (-96, 40), (-80, 32),
                          (-64, 24), (-64, 40), (-48, 32), (-32, 24), (-32, 40), (-16, 32),
                          (0, 24), (0, 40), (16, 24), (16, 40)], offsets)
        self.assertEqual(b"\0\0", pairs[-2:])
        self.assertEqual(offsets, list(struct.iter_unpack("<hh", asm.read(self.image, 0x06C40F, 64))))
        variants = [3+x for x in asm.read(self.image, 0x06C3FF, 16)]
        self.assertEqual([4, 6, 5, 7, 5, 4, 6, 7, 5, 6, 4, 7, 5, 6, 7, 4], variants)
        self.assertEqual((-512, -256, 128, 384, -640, -384, 256, 512, 768, 1024, 1408, 640,
                          896, 1152, 1280, 512), struct.unpack("<16h", asm.read(self.image, 0x06DAE6, 32)))
        p = self.stage()
        place(p)
        p.put(BODY+8, 927, 2)
        p.run(0x07F4B6, limit=100000)
        for index, (x, y) in enumerate(offsets):
            for kind, slot in ((2, 0x1818 + index*32), (20, 0x1A18 + index*32)):
                self.assertEqual((kind, 1440+x, 927+y), (p.byte(slot+10), p.word(slot+5), p.word(slot+8)))
            self.assertEqual((variants[index], 0x2D, 0x7F, 0xD0),
                             tuple(p.byte(slot+offset) for offset in (11, 17, 22, 24)))

    def test_action_66_falls_then_walks_and_holds_without_snapping(self):
        p = self.stage()
        place(p)
        p.d = 0x09D8
        p.put(0x09DA, 0x66, 2)
        p.put(0x09DC, 110)
        p.put(0x09DF, 81)
        p.put(0x09E0, 904, 2)
        p.put(0x09F2, 885, 2)
        p.put(0x09F4, 1043, 2)
        for tick in range(1, 23):
            # Input to the action comes from the preceding player collision pass.
            if tick == 16:
                p.put(0x0A36, 4)
                p.put(0x09E0, 927, 2)
            p.run(0x04A1BA, limit=4000)
            self.assertEqual(2 if tick < 16 else 4 if tick == 16 else 6 if tick < 20 else 8, p.byte(0x09DB))
            self.assertEqual(0 if tick < 17 else 0xFE88, p.word(0x09F2))
            self.assertEqual(-min(14, tick-1)*64 & 65535, p.word(0x09F4))
            self.assertEqual(1316*256+110 - min(2, max(0, tick-17))*0x178, p.word(0x09DD)*256+p.byte(0x09DC))
            self.assertEqual(64 if tick >= 20 else 0, p.byte(0x0A41))

    def test_armored_entrance_selects_the_vehicle_approach_and_release(self):
        for model in (0, 1, 2):
            p = boarded(self.image, model)
            place(p)
            self.assertEqual((1312, 38, 1, 1), (p.word(0x0D04), p.word(0x0CCA), p.byte(0x0CF8), p.byte(0x1F4F)))
            # Translate the approach in X to the fixture's supported floor.
            p.put(0x0D04, 4224, 2)
            p.put(0x0CCD, 4229, 2)
            for tick in range(8):
                self.assertEqual((38, 8) if tick < 4 else (40, int(tick > 4)),
                                 vehicle_visit(p, held=0xC180, pressed=0xC180))
                self.assertEqual(4229*256 - min(3, tick)*0x130, p.word(0x0CCD)*256+p.byte(0x0CCC))
            p.run(0x04D169)
            self.assertEqual((2, 0, 0), (p.word(0x0CCA), p.byte(0x0CF8), p.byte(0x1F4F)))

    def test_stationary_guard_schedules_four_groups_then_repairs_exactly_four_map_cells(self):
        p = self.stage()
        p.put(BODY+0x2F, 1)
        place(p, 2)
        self.assertEqual((15, 0), (p.byte(BODY+40), p.byte(BODY+47)))
        p.put(BODY+39, 0)
        p.run(0x07F2B4)
        slots = range(0x1818, 0x1D18, 32)
        for tick in range(64):
            self.assertEqual((2, 12, 64-tick), (p.byte(BODY+1), p.byte(BODY+2), p.byte(BODY+53)))
            p.put(0xA4, 0)
            p.run(0x07F4C4, limit=22000)
            live = [s for s in slots if p.byte(s)]
            self.assertEqual(5*(1+tick//16), len(live))
            self.assertEqual([4448, 4464, 4480, 4496, 4512], [p.word(s+5) for s in live[-5:]])
            self.assertTrue(all(p.byte(s+10) == 0x10 and 2240 <= p.word(s+8) < 2248 for s in live))
            self.assertTrue(all(p.byte(s+17) == 0x34 and p.byte(s+22) == 8 for s in live[-5:]))
            self.assertNotIn(0x02C411, p.trace)
        p.run(0x07F4C4, limit=22000)
        self.assertIn(0x02C411, p.trace)
        self.assertEqual((4, 0, 4456, 2232), (p.byte(BODY+1), p.byte(BODY+2), p.word(0x2C), p.word(0x2E)))
        self.assertEqual([0x266, 0x267]*2, [int.from_bytes(asm.read(self.image, 0x05EC9A+i, 2), "little")
                                            for i in range(0, 8, 2)])


if __name__ == "__main__":
    unittest.main()
