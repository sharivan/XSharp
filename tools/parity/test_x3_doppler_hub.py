"""X3 USA. Complete pads, foreground patches and the separate story transfer."""
from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
from native_placements import decode_directory, DIRECTORIES
from native_probe import Probe
from test_x3_bank01_pickups import foreground
from test_x3_doppler_terrain import maps
from test_x3_gauntlet import PADS, SAVED, pads, transfer
from test_x3_gauntlet_rooms import Reload


SLOT = 0x1818
PATCH = [0x11, 0xDE, 0, 0, 0xEE, 0x17, 0xFE, 0, 0, 0x10E, 0x18, 0xFF, 0, 0, 0x10F]


class RecordStarts:
    def __init__(self, p):
        self.p = p
        self.origins = []
        self.cells = []

    def __contains__(self, pc):
        if pc == 0x02C411:
            self.origins.append((self.p.a & 255, self.p.word(0x2C), self.p.word(0x2E)))
        elif pc == 0x02C4B3:
            self.cells.append((self.p.word(0), self.p.word(2)))
        return False


class HyperReload(Reload):
    def __init__(self, image):
        super().__init__(image)
        self.shots = {}
        self.clears = []
        self.final = {}

    def _write(self, addr, value, bits):
        if self.running and self.arrival and addr in SAVED[2:5]:
            self.clears.append((self.grants, self.trace[-1], addr, value, bits))
        super()._write(addr, value, bits)

    def __contains__(self, pc):
        if pc in (0x009C28, 0x048204, 0x048207, 0x00998C):
            self.shots[pc, self.grants] = tuple(self.byte(a) for a in SAVED)
            if pc == 0x00998C:
                self.final[self.grants] = self.word(0x1FCB)
        return super().__contains__(pc)


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires the X3 USA image")
class DopplerHubTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X3")
        cls.stage = foreground(cls.image, 12, 12)
        events = decode_directory(cls.image, DIRECTORIES["X3"])[12][2]
        cls.marker, = [e for e in events if e.kind == 1 and 0x3A <= e.selector <= 0x40]

    def test_camera_marker_patches_each_completed_pad_in_subtype_order_then_retires(self):
        e = self.marker
        self.assertEqual((21, 0x40, 0, 896, 1088), (e.index, e.selector, e.parameter, e.x, e.y))
        for mask in (0, 1, 2, 4, 8, 16, 32, 64, 128, 0xA5, 0x5A, 255):
            with self.subTest(mask=mask):
                p = deepcopy(self.stage)
                p.put(SLOT, 1)
                p.put(SLOT+5, e.x, 2)
                p.put(SLOT+8, e.y, 2)
                p.put(SLOT+10, e.selector | e.parameter << 8, 2)
                p.put(SLOT+12, 0xFA6B, 2)
                p.put(SLOT+14, 0xFFFF, 2)
                p.put(0x1FDA, mask)
                p.put(0x1E5D, 752, 2)
                p.put(0x1E60, 1024, 2)
                stop = RecordStarts(p)
                p.run(0x00DB07, stop=stop, limit=90000)
                self.assertEqual(8, p.trace.count(0x01ED55))
                self.assertEqual([(0, PADS[n][1], PADS[n][2]) for n in range(1, 9)
                                  if mask & 1 << (n-1)], stop.origins)
                self.assertEqual([(x + dx, y + dy) for _, x, y in stop.origins
                                  for dx in (-16, 0, 16) for dy in (-32, -16, 0, 16, 32)], stop.cells)
                self.assertEqual(PATCH * mask.bit_count(), maps(p))
                self.assertEqual((0, 0, e.x, e.y, 0x40, 0xFA6B, 0),
                                 tuple(p.word(SLOT+i) for i in (0, 2, 5, 8, 10, 12, 14)))
                self.assertEqual(mask, p.byte(0x1FDA))
                p.run(0x00DB07, limit=2000)
                self.assertNotIn(0x01ED50, p.trace)
                self.assertFalse(maps(p))

    def test_count_and_story_flag_are_independent_of_the_rematch_selector(self):
        for bitmap in range(256):
            for flag, progress in ((0x80, 0), (0x40, 3), (0, 5)):
                with self.subTest(bitmap=bitmap, flag=flag, progress=progress):
                    p = Probe(self.image, db=6)
                    p.put(0x1FAF, progress)
                    p.put(0x1FB0, flag)
                    p.put(0x1FDA, bitmap ^ 255)
                    p.put(0x1FE0, 9)
                    for i in range(8):
                        # Ignore low energy bytes and all high flags except bit six.
                        p.put(0x1FBB + 2*i, 0xFFFF if bitmap & 1 << i else 0xBFFF, 2)
                    p.run(0x009DD8, stop=(0x009E0A, 0x009DF3, 0x009E36))
                    if progress == 5:
                        self.assertEqual(0x009E36, p.pc)
                        self.assertNotIn(0x00A49D, p.trace)
                        continue
                    self.assertEqual((bitmap, bitmap.bit_count()), (p.byte(0), p.byte(1)))
                    enter = bitmap.bit_count() == 2 and not flag & 0x40
                    self.assertEqual(0x009E0A if enter else 0x009DF3, p.pc)
                    self.assertEqual((bitmap ^ 255, 9), (p.byte(0x1FDA), p.byte(0x1FE0)))
                    if enter:
                        # Continue to the loader reset. Do not replace the
                        # checkpoint selector or the stage writer.
                        p.run(0x009E0A, stop=(0x00A598,), hooks={0x0084CA: lambda q: None})
                        self.assertEqual((12, 7, flag), (p.byte(0x1FAE), p.byte(0x1FB5), p.byte(0x1FB0)))
                        p.run(0x009E1A)
                        self.assertEqual((12, flag | 0x40), (p.byte(0xD3), p.byte(0x1FB0)))


    def test_active_hyper_charge_reloads_its_mode_while_player_spawn_clears_all_three_stocks(self):
        p = HyperReload(self.image)
        saved = (16, 0x12, 2, 1, 0x80, 4)
        for addr, value in zip(SAVED, saved, strict=True):
            p.put(addr, value)
        p.put(0x1FCC, 0x44)
        transfer(p, pads(self.image)[8])
        self.assertEqual(saved, tuple(p.byte(a) for a in SAVED))
        p.follow()
        start = p.arrival[0]
        self.assertEqual((*saved[:-1], 6), p.shots[0x009C28, start])
        self.assertEqual([(start, 0x0480CC+2*i, addr, 0, 8)
                          for i, addr in enumerate(SAVED[2:5])], p.clears)
        for t in range(start, 149):
            phase = 6 if t <= 138 else 4 if t == 139 else 2
            self.assertEqual((16, 0x12, 0, 0, 0, phase), p.shots[0x00998C, t])
            self.assertEqual(0x4400, p.final[t])
            if t > start:
                self.assertEqual(p.shots[0x00998C, t-1], p.shots[0x048204, t])
                self.assertEqual(p.shots[0x00998C, t], p.shots[0x048207, t])
        self.assertEqual((0x0022, 0x0422, 0, 0x041E), tuple(p.frames[t][0] for t in (start, 137, 138, 139)))
