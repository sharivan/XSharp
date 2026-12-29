"""Stage $0A foreground controllers with the original room, map directory and actor entries."""

from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
from native_placements import decode_directory, DIRECTORIES
from test_x3_bank01_pickups import foreground


SLOT = 0x0D18
SPIKES = 0x07F885
WALL = 0x05BBE6
RESET = 0x3CB52A
RUNNING = [0x80, 0x90, 0xA0, 0xB0, 0x81, 0x91, 0xA1, 0xB1]
FINAL = ([0x82, 0x92, 0xA2, 0xB2, 0x83, 0x93, 0xA3, 0xB3],
         [0x85, 0x95, 0xA5, 0xB5, 0x84, 0x94, 0xA4, 0xB4])


def step(p, pc=SPIKES, slot=SLOT):
    p.d = slot
    p.put(slot+34, p.word(slot+5), 2)
    p.put(slot+36, p.word(slot+8), 2)
    p.put(slot+14, p.byte(slot+14) & 127)
    for a in range(0xE8, 0xEE):
        p.put(a, 0)
    p.put(0xA4, 0)
    p.put(0xA6, 0, 2)
    p.run(pc, limit=15000)


def maps(p):
    return [p.word(a) for a, _ in p.writes if 0x7E2800 <= a < 0x7EE800 and not a & 1]


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires the X3 USA image")
class DopplerTerrainTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        image = load_game("X3")
        cls.stage = foreground(image, 10, 10)
        cls.events = decode_directory(image, DIRECTORIES["X3"])[10][2]

    def place(self, actor, subtype):
        e, = [e for e in self.events if e.kind == 3 and e.selector == actor and e.parameter == subtype]
        p = deepcopy(self.stage)
        p.put(SLOT, 1)
        p.put(SLOT+10, actor | subtype << 8, 2)
        for a, v in ((SLOT+5, e.x), (SLOT+8, e.y), (0x1E5D, e.x-128), (0x1E60, e.y-112),
                     (0x09DD, e.x-110), (0x09E0, e.y+80)):
            p.put(a, v, 2)
        return p

    def test_all_eight_strips_test_proximity_once_then_lower_the_lethal_edge(self):
        for i, groups in enumerate((3, 3, 4, 3, 4, 5, 4, 3)):
            with self.subTest(subtype=i):
                p = self.place(0x36, i)
                x, y = p.word(SLOT+5), p.word(SLOT+8)
                self.assertEqual(1808, y)
                narrow = i >= 4
                old = 0xFF ^ (1 << i)
                p.put(0x1F54, old)
                step(p)
                self.assertEqual((2, 0, narrow), (p.byte(SLOT+1), p.byte(SLOT+2), p.byte(SLOT+53)))
                boundary = x - (50 if narrow else 64)
                p.put(0x09DD, boundary, 2)
                step(p)
                self.assertEqual(0, p.byte(SLOT+2))
                p.put(0x09DD, boundary+1, 2)
                step(p)
                self.assertEqual((2, 8), (p.byte(SLOT+2), p.byte(SLOT+52)))
                self.assertNotIn(0x04D577, p.trace)

                p.put(0x09DD, x-175, 2)
                p.put(0x1E5D, 0, 2)
                expected = ([0x1A, 0x28, 0x1B, 0xDC, 0xAE, 0xDF] + [0x38]*3 if narrow else
                            [0xCC, 0xCD, 0xCE, 0xCF, 0xDC, 0xDD, 0xDE, 0xDF] + [0x38]*4)
                for age in range(1, groups*8+1):
                    p.put(0x1E88, 2)
                    p.put(0x1E89, 0)
                    p.put(0x1E94, 0xFF)
                    step(p)
                    self.assertEqual((3, 16, 3, 1, 1, 0), tuple(p.byte(a) for a in
                                                            (0x1E88, 0x1E89, 0x1E92, 0x1E8E, 0x1E90, 0x1E94)))
                    self.assertEqual((age//8, y+16*(age//8), old),
                                     (p.byte(SLOT+54), p.word(SLOT+8), p.byte(0x1F54)))
                    self.assertEqual(expected if age % 8 == 0 else [], maps(p))
                step(p)
                self.assertEqual((4, 0xFF, []), (p.byte(SLOT+1), p.byte(0x1F54), maps(p)))
                self.assertNotIn(0x04D577, p.trace)
                step(p)
                self.assertEqual(0, p.byte(SLOT))
                self.assertNotIn(0x02D917, p.trace)

    def test_completion_bits_skip_only_the_owning_strip(self):
        for i in range(8):
            p = self.place(0x36, i)
            p.put(0x1F54, 1 << i)
            step(p)
            self.assertEqual(4, p.byte(SLOT+1))
            step(p)
            self.assertEqual((0, 1 << i, []), (p.byte(SLOT), p.byte(0x1F54), maps(p)))

    def test_proximity_keeps_the_high_byte_of_a_reused_slot(self):
        for high in (0, 1, 0x7F, 0x80, 0xFF):
            p = self.place(0x36, 0)
            p.put(SLOT+60, high)
            p.put(0x09DD, p.word(SLOT+5)-64, 2)
            step(p)
            step(p)
            self.assertEqual((64 | high << 8, 2 if 1 <= high <= 128 else 0),
                             (p.word(SLOT+59), p.byte(SLOT+2)))

    def wall(self, subtype=0, fraction=0, generation=0):
        p = self.place(0x38, 0)
        p.put(SLOT+4, fraction)
        p.put(SLOT+11, subtype)
        if generation:
            p.put(SLOT+2, 2)
            p.put(SLOT+53, generation)
        step(p, WALL)
        return p

    def test_wall_waits_at_sixty_four_and_submits_before_moving(self):
        p = self.wall()
        x, y = p.word(SLOT+5), p.word(SLOT+8)
        self.assertEqual((2360, 1727), (x, y))
        self.assertEqual((0, 0x40, 6, 0x98, 0x81), tuple(p.byte(SLOT+n) for n in (14, 17, 18, 22, 23)))
        p.put(0x09E0, y+64, 2)
        step(p, WALL)
        self.assertEqual((0, 0x81, x*256), (p.byte(SLOT+2), p.byte(SLOT+14), p.word(SLOT+5)*256+p.byte(SLOT+4)))
        p.put(0x09E0, y+63, 2)
        step(p, WALL)
        self.assertEqual((2, 60, []), (p.byte(SLOT+2), p.byte(SLOT+52), maps(p)))
        p.put(0x1E5D, 0, 2)
        step(p, WALL)
        self.assertEqual((0, 59, 128), (p.byte(SLOT+14), p.byte(SLOT+52), p.byte(SLOT+4)))
        self.assertEqual(RUNNING, maps(p))

    def test_wall_fraction_side_and_endpoint_select_the_last_patch(self):
        for subtype, fraction, count in ((0, 0, 256), (0, 128, 255), (1, 0, 255), (1, 128, 256)):
            with self.subTest(subtype=subtype, fraction=fraction):
                p = self.wall(subtype, fraction)
                p.put(0x1F53, 0xD0)
                p.put(0x09E0, 1570, 2)
                step(p, WALL)
                x = p.word(SLOT+5)
                speed = -128 if subtype else 128
                position = x*256 + fraction
                last = x
                p.put(SLOT+64+4, 0x7D)
                p.put(SLOT+64+7, 0xED)
                for n in range(1, count+1):
                    step(p, WALL)
                    column = position//256
                    patch = column == x or abs(column-last) >= 16
                    if patch:
                        last = column
                    self.assertEqual(RUNNING if patch else [], maps(p))
                    position += speed
                    self.assertEqual((2, position), (p.byte(SLOT+2), p.word(SLOT+5)*256+p.byte(SLOT+4)))
                    self.assertEqual(int(n >= 60), p.byte(SLOT+64))
                child = SLOT+64
                self.assertEqual((0x38, subtype^1, 2, 1, x+(144 if subtype == 0 else -144), 1599, 0x7D, 0xED),
                                 (p.byte(child+10), p.byte(child+11), p.byte(child+2), p.byte(child+53),
                                  p.word(child+5), p.word(child+8), p.byte(child+4), p.byte(child+7)))
                step(p, WALL)
                self.assertEqual((4, position, 0xD0, []),
                                 (p.byte(SLOT+2), p.word(SLOT+5)*256+p.byte(SLOT+4), p.byte(0x1F53), maps(p)))
                step(p, WALL)
                self.assertEqual((4, 0xD1, FINAL[subtype]), (p.byte(SLOT+1), p.byte(0x1F53), maps(p)))
                step(p, WALL)
                self.assertIn(0x02D917, p.trace)
                self.assertEqual(0, p.byte(SLOT))

    def test_full_pool_consumes_one_request_and_generation_four_never_asks(self):
        for generation in (1, 3, 4):
            p = self.wall(generation=generation)
            for n in range(1, 15):
                p.put(SLOT+64*n, 1)
            p.put(0x09E0, 1900, 2)
            step(p, WALL)
            self.assertEqual(60, p.byte(SLOT+52))
            for n in range(1, 61):
                step(p, WALL)
                self.assertEqual(n == 60 and generation < 4, 0x02D8A7 in p.trace)
            p.put(SLOT+64, 0)
            for _ in range(3):
                step(p, WALL)
                self.assertNotIn(0x02D8A7, p.trace)
                self.assertEqual(0, p.byte(SLOT+64))
            p.put(SLOT+2, 4)
            step(p, WALL)
            self.assertEqual((0, FINAL[0]), (p.byte(0x1F53), maps(p)))

    def test_first_wall_closes_the_room_and_stops_successors_only_below_the_gate(self):
        p = self.wall(generation=3)
        step(p, WALL)
        p.put(0x1F53, 1)
        p.put(0x09E0, 0x6AE, 2)
        step(p, WALL)
        self.assertEqual((2, 59, 128), (p.byte(SLOT+1), p.byte(SLOT+52), p.byte(SLOT+4)))
        p.put(0x09E0, 0x6AF, 2)
        step(p, WALL)
        self.assertEqual((4, 59, 128, []), (p.byte(SLOT+1), p.byte(SLOT+52), p.byte(SLOT+4), maps(p)))
        step(p, WALL)
        self.assertEqual(0, p.byte(SLOT))
        q = self.place(0x38, 0)
        q.put(0x1F53, 1)
        step(q, WALL)
        self.assertEqual((4, 0), (q.byte(SLOT+1), q.byte(SLOT+14)))
        step(q, WALL)
        self.assertEqual(0, q.byte(SLOT))

    def test_reset_rebuilds_five_staggered_edges_then_clears_forty_columns(self):
        for x, flag, active in ((2352, 0x8F, False), (2351, 0x8E, False), (2351, 0x8F, True)):
            p = self.place(0x41, 0)
            p.put(0x1F53, flag)
            p.put(0x09DD, x, 2)
            p.put(SLOT+4, 0x6F)
            p.put(SLOT+7, 0xAA)
            step(p, RESET)
            if active:
                p.put(0x09DD, 2650, 2)
                for n in range(5):
                    step(p, RESET)
                    self.assertEqual((2360+144*(n%2), 1727-128*n, FINAL[n%2], 0x8F, 0x6F, 0xAA),
                                     (p.word(SLOT+5), p.word(SLOT+8), maps(p), p.byte(0x1F53),
                                      p.byte(SLOT+4), p.byte(SLOT+7)))
                step(p, RESET)
                self.assertEqual((4, []), (p.byte(SLOT+1), maps(p)))
                for n in range(40):
                    step(p, RESET)
                    self.assertEqual((2376+16*(n%8), 1727-128*(n//8), [0]*8, 0x8F),
                                     (p.word(SLOT+5), p.word(SLOT+8), maps(p), p.byte(0x1F53)))
                flag = 0x8E
                step(p, RESET)
            self.assertEqual((6, flag, []), (p.byte(SLOT+1), p.byte(0x1F53), maps(p)))
            step(p, RESET)
            self.assertIn(0x02D917, p.trace)
            self.assertEqual(0, p.byte(SLOT))

    def test_wall_carries_along_the_top_and_limits_each_axis_independently(self):
        for subtype, x, y, dx, dy, flags, rider in (
                (0, -54, -83, 0, 0, 0, 0),
                (0, -54, -81, 0, 0, 4, 1),
                (0, -54, -75, 0, -4, 4, 1),
                (0, -54, -74, 0, -4, 4, 1),
                (0, -54, -70, -4, -4, 6, 1),
                (0, -54, 81, -4, 3, 10, 0),
                (0, 8, 0, 4, -4, 6, 1),
                (0, 10, 0, 4, 0, 2, 0),
                (0, 16, 0, 0, 0, 2, 0),
                (1, -10, 0, -5, -4, 5, 1),
                (1, -16, 0, -1, 0, 1, 0),
                (1, 54, 0, 3, -4, 12, 1)):
            with self.subTest(subtype=subtype, x=x, y=y):
                p = self.wall(subtype)
                p.put(0x09E0, 1650, 2)
                step(p, WALL)
                px, py = p.word(SLOT+5)+x, p.word(SLOT+8)+y
                p.put(0x09DD, px, 2)
                p.put(0x09E0, py, 2)
                p.put(0x09F8, 0xB404, 2)
                p.put(0x09FF, 16)
                step(p, WALL)
                self.assertEqual((px+dx, py+dy, flags, rider),
                                 (p.word(0x09DD), p.word(0x09E0), p.byte(0x0A04)&15, p.byte(SLOT+44)&1))
                self.assertLess(p.trace.index(0x04DD5A), p.trace.index(0x05BD0A))
                self.assertLess(p.trace.index(0x05BD0A), p.trace.index(0x04CA30))

    def test_crush_checks_current_ladder_contact_or_two_previous_sides(self):
        for subtype in (0, 1):
            for state, old, x, y, damage in ((0x23, 0, 12, 0, False), (0x24, 0, 12, 0, True),
                                             (0x2A, 0, 12, 0, True), (0x2C, 0, 12, 0, False),
                                             (0x24, 0, -52, -81, False), (0, 1, 50, -84, False),
                                             (0, 3, 50, -84, True)):
                with self.subTest(subtype=subtype, state=state, old=old, x=x, y=y):
                    p = self.wall(subtype)
                    p.put(0x09E0, 1650, 2)
                    step(p, WALL)
                    p.put(0x09DD, p.word(SLOT+5)+(-x if subtype else x), 2)
                    p.put(0x09E0, p.word(SLOT+8)+y, 2)
                    p.put(0x09DA, state)
                    p.put(0x0A36, old)
                    p.put(0x09F8, 0xB404, 2)
                    p.put(0x09FF, 16)
                    step(p, WALL)
                    self.assertEqual((damage, 127 if damage else 0, 0x80 if damage else 16),
                                     (0x04D065 in p.trace, p.byte(0x09FE), p.byte(0x09FF)))
