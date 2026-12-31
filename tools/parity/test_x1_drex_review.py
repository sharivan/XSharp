"""B435 and B437. X1 USA D-Rex priority, charge death and color addition.

The B347 control keeps the small-effect pool full. Both lethal probes
also exercise the actual burst activations with free slots.
The local PPU checks use the real OAM list and staged pattern data. No
graphics leave the probe. Rows are tested at both common Y origins.
"""
from collections import Counter
from copy import deepcopy
import os
import unittest

import annotated_routines as asm
import native_x1_flooded_pools as maps
import native_x1_oam_order as oam
from native_x1_drex_planes import B, CHARGE, HEAD, NORMAL, PRIMARY, SECONDARY, _bytes, _stage
from test_x1_cave_body import RoomWindow
from test_x1_fortress_victory import FRONTIERS, SMALL, STOP, _launch, _scan, select
from test_x1_strip_flash import BUFFER, _levels


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "Requires the X1 USA cartridge")
class DRexReview(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        image = asm.load_game("X1")
        p, cls.graphics = _stage(image)
        cls.before_hit = {}
        cls.frames = {}
        for t in range(1023):
            if t in (833, 834):
                cls.before_hit[t] = deepcopy(p)
            select(p, 0)
            p.put(0xB9C, t)
            for addr in (0xA3, 0xA5, 0xA6, 0x1F25, 0xBD4, *range(0xE7, 0xEE)):
                p.put(addr, 0)
            p.run(0x80D24D, stop=(STOP, *FRONTIERS), limit=30000, hooks={0x8087B0: lambda q: None})
            if p.pc != STOP or p.s != 0x1FF:
                raise ValueError(f"Bad D-Rex actor sweep on visit {t}")
            if t in (834, 865, 895, 927, 952, 966, 1000, 1022):
                cls.frames[t] = deepcopy(p)

    def test_obj_selection_precedes_comparison_with_upper_bg2(self):
        image = self.frames[834].image
        back = maps.Layer(image, 11, True)
        chars, _ = maps._characters(image, 11, maps.jobs.catalogue("X1", image),
                                     maps.tiles.catalogue("X1", image), maps._patterns(image))
        jaw = set()
        for y in range(134, 176):
            for x in range(673, 764):
                word, _ = back.descriptor(x, y)
                if maps._ink(chars, word, x, y):
                    self.assertEqual((word >> 10) & 15, 13)
                    jaw.add((x, y))
        self.assertEqual(len(jaw), 3276)
        self.assertEqual(oam.mode1_high_bg3(2, {"BG1L", "BG2H"}), "BG2H")
        self.assertEqual(oam.mode1_high_bg3(3, {"BG1L", "BG2H"}), "OBJ3")
        results = {}
        for t, source in self.frames.items():
            p = deepcopy(source)
            select(p, 0)
            packed = oam.pack(p)
            oam.cross_check(p, packed)
            self.assertEqual(p.byte(0xC0), 0x17)
            owners = (HEAD, PRIMARY) if t == 834 else (HEAD, PRIMARY, SECONDARY) if t <= 895 else (HEAD, SECONDARY)
            self.assertEqual(tuple(a for a in packed.consumed if a in (HEAD, PRIMARY, SECONDARY)), owners)
            ink = {}
            previous = -1
            for owner in owners:
                pieces = packed.parts(owner)
                self.assertGreater(pieces[0].index, previous)
                previous = pieces[-1].index
                head = owner == HEAD
                self.assertEqual(p.byte(owner + 18), 2 if head else 4)
                palette = (6 if t in (865, 895, 927) else 4) if head else 5
                self.assertEqual({(part.palette, part.priority) for part in pieces}, {(palette, 3 if head else 2)})
                self.graphics.palette = palette
                ink[owner] = {point for part in pieces for point, _ in self.graphics.sample(part)}
            shots = set().union(*(ink[owner] for owner in owners[1:]))
            sx, sy = p.word(0xB8), p.word(0xBA)
            bases = [{((x-sx) & 1023, (y-sy-origin) & 255) for x, y in jaw} for origin in (0, 1)]
            results[t] = (len(shots), len(shots & ink[HEAD]), *(len(shots & base) for base in bases))
            for y in {y for _, y in shots}:
                objects, tiles = oam.line_load(p, y)
                self.assertLessEqual(objects, 32)
                self.assertLessEqual(tiles, 34)
            oam.publish(p)
        self.assertEqual(results, {
            834: (148, 26, 4, 7), 865: (716, 81, 5, 11), 895: (716, 87, 6, 13),
            927: (828, 173, 84, 101), 952: (828, 173, 84, 101), 966: (3268, 953, 684, 739),
            1000: (810, 11, 0, 0), 1022: (402, 0, 0, 0),
        })

    def test_a_lethal_charge_reloads_both_rows_before_the_first_burst(self):
        for first, seed, attr in ((833, CHARGE, 0x3D), (834, NORMAL, 0x39)):
            # RoomWindow preserves the stack at the effect activation
            # boundary. No device counter or readback enters the model.
            p = RoomWindow(self.before_hit[first])
            for slot in SMALL:
                p.put(slot, 0, 2)
            bursts = Counter()
            peak = 0
            _launch(p, HEAD, p.word(HEAD + 5) - 1, p.word(HEAD + 8) - 4, 0xD59D)
            for age in range(492):
                _scan(p, first + age)
                bursts.update(owner for owner, _ in p.effects)
                peak = max(peak, sum(bool(p.byte(s)) for s in SMALL))
                self.assertEqual(p.byte(HEAD + 39) & 127, 0)
                self.assertEqual(0x88BBE1 in p.trace, age == 42)
                self.assertEqual(p.byte(HEAD + 17), attr if age < 42 else 0x39)
                self.assertEqual(_bytes(p, 0x3A0), asm.read(p.image, seed if age < 42 else NORMAL, 32))
                self.assertEqual(p.byte(0xCA), 0 if age < 298 else 0x3F)
                self.assertEqual(p.byte(0xAA1), int(298 <= age < 490))
                self.assertEqual(p.byte(0xC0), 0x17 if age < 491 else 0x15)
                if age in (298, 315, 330, 421, 489):
                    levels = _levels(_bytes(p, BUFFER, 224))
                    self.assertEqual((levels[95], levels[153]), {
                        298: (0, 1), 315: (5 if first & 1 else 4, 1), 330: (16, 15),
                        421: (31, 31), 489: (31, 31)
                    }[age])
            self.assertEqual((bursts, peak), ({HEAD: 64 if first & 1 else 63, B: 32}, 9))
