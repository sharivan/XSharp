"""Optional B79 mounted player, two slopes, turn, release and object comparison."""
from collections import defaultdict
from hashlib import sha256
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game, read
from managed_x2_ride_chaser_gear import commands
from native_cx4_segments import data_rom
from native_obj_order import project
from native_x2_intro_first import bike_tiles, load_tiles, mask
import native_x2_ride_chaser_gear as n

MANAGED = __name__ == "__main__" and sys.argv[1:] == ["--managed"]
REPLAY = MANAGED or (__name__ == "__main__" and sys.argv[1:] == ["--replay"])
DMA = {
    104: ((384, 0x2CA600), (320, 0x2CA780)),
    106: ((480, 0x2CAB80), (256, 0x2CAD60)),
    105: ((448, 0x2CA8C0), (256, 0x2CAA80)),
    107: ((320, 0x2CAE60), (256, 0x2CAFA0)),
    108: ((256, 0x2EFDE0), (256, 0x2EFEE0)),
    25: ((512, 0x2DD680), (512, 0x2DD880), (32, 0x2DDA80)),
}
TIMES = (
    (2, 9, 17, 25, 33, 41, 46, 53, 61, 63, 70, 78, 86, 94, 102, 110, 114, 121, 129, 133, 140, 148),
    (2, 9, 17, 23, 29, 37, 46, 52, 60, 69),
    (2, 9, 17, 22),
    (2,),
)
# Visit through which each input suffix is held. The fourth visit sequence
# uses the second marker. The first three use all individual and joint masks.
STOPS = (153, 75, 24, 7)


def changes(rows):
    result = []
    for i, value in enumerate(rows):
        if not result or result[-1][1] != value:
            result.append((i, value))
    return result


def layers(bits):
    selected = [(owner, group) for bit, owner, group in zip((4, 8, 2), n.FIXED, (94, 95, 93)) if bits & bit]
    return [*selected, (n.PLAYER, 24 if bits & 1 else 0)]


def crop(dots):
    left, right = min(x for x, y in dots), max(x for x, y in dots)
    top, bottom = min(y for x, y in dots), max(y for x, y in dots)
    data = bytes((x, y) in dots for y in range(top, bottom+1) for x in range(left, right+1))
    return left, top, right-left+1, bottom-top+1, len(dots), sha256(data).hexdigest().upper()


@unittest.skipUnless(REPLAY, "Use --replay or --managed with the X2 USA revision and CX4 data ROM")
class RideChaser(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")
        cls.stage = n.Stage(cls.image, data_rom(os.environ["XSHARP_TEST_CX4"]))
        cls.routes = {
            (mode, bits): tuple(cls.stage.motion(mode, bits, stop, 68 if mode == 3 else 15))
            for mode, stop in enumerate(STOPS)
            for bits in ((15,) if mode == 3 else n.LOADOUTS)
        }
        cls.hull = bike_tiles(cls.image, 0x23)
        cls.pixels = {pose: load_tiles(cls.image, pose) for pose in DMA}
        if MANAGED:
            cls.load_commands()

    def test_motor_pulses_over_uneven_ground(self):
        # The two vehicles leave the floor at different times. Event 15
        # misses tick 59 and event 68 misses tick 112.
        expected = {
            (15, 0): (32, 48, 64, 80, 96, 112), (68, 0): (32, 48, 64, 80, 96),
            (15, 5): (27, 43, 75, 91, 107), (68, 5): (27, 43, 59, 75, 91, 107),
            (15, 12): (36, 52, 68, 84, 100), (68, 12): (36, 52, 68, 84, 100),
            (15, 250): (22, 38, 54, 70, 86, 102), (68, 250): (22, 38, 54, 70, 86, 102),
        }
        for (index, phase), pulses in expected.items():
            with self.subTest(index=index, phase=phase):
                sounds = []
                visits = list(self.stage.motion(mode=4, bits=0, end=115, index=index, phase=phase, sounds=sounds))
                self.assertEqual(visits[-1].vehicle[0] >> 8, 1279 if index == 15 else 4001)
                self.assertEqual(sounds, [(2, 0x8549, 0x75), (2, 0x8549, 3)] +
                                 [(t, 0x851E, 0x77 if 35 <= t < 74 else 0x76) for t in pulses])

    def test_gear_is_assembled_before_the_pilot_and_hull(self):
        self.assertEqual(self.stage.hull, (96, 47))
        for (mode, bits), rows in self.routes.items():
            with self.subTest(mode=mode, bits=bits):
                expected = layers(bits)
                plain = self.routes[mode, 15]
                first = rows[2]
                self.assertEqual(first.vehicle, ((3544 if mode == 3 else 824)*256,
                                                 (4947 if mode == 3 else 5523)*256))
                self.assertEqual(first.velocity, (0, 0))
                self.assertEqual(rows[4].velocity, (32, 0))
                self.assertEqual(first.events[:10], (0x2A43E, 0x2A4A5, 0x2A435, 0x2A4A5, 0x8962D,
                                                    0x8B3A4, 0x8B3AA, 0x8C6D2, 0x8C9C1, 0x894C1))
                for row in rows[2:]:
                    t = row.tick
                    ref = plain[t]
                    self.assertEqual((row.player, row.vehicle, row.velocity, row.grade, row.phase, row.body),
                                     (ref.player, ref.vehicle, ref.velocity, ref.grade, ref.phase, ref.body))
                    self.assertEqual((row.selector, row.pilot[1:], row.action, row.dma),
                                     (ref.selector, ref.pilot[1:], ref.action, ref.dma))
                    self.assertEqual(row.pilot[0], expected[-1][1])
                    self.assertEqual(row.events.count(0x182FA), len(expected)-1)
                    self.assertEqual([(s.owner, s.group) for s in row.queue], [*expected, (n.VEHICLE, 34)])
                    self.assertEqual(row.action, 8 if mode == 2 and t >= 22 else 44)
                    for s in row.queue[:-1]:
                        self.assertEqual((s.pose, s.attr, s.bias), (*row.pilot[1:], 0))
                        self.assertEqual((s.x, s.y), tuple(x >> 8 for x in row.player))
                    h = row.queue[-1]
                    self.assertEqual((h.pose, h.attr, h.bias), (*row.body[1:], 96))
                    self.assertEqual((h.x, h.y), tuple(x >> 8 for x in row.vehicle))
                    if row.action == 44:
                        self.assertEqual(row.player, (h.x*256+128, h.y*256+64))
                    if row.dma:
                        self.assertIn(0x8C9C1, row.events)
                        self.assertEqual(row.dma, tuple((128, 0x6000+i*256, size, source)
                                                        for i, (size, source) in enumerate(DMA[row.pilot[1]])))
                self.assertEqual(tuple(r.tick for r in rows if r.dma), TIMES[mode])

    def test_slope_requests_and_return_have_separate_clocks(self):
        rows = self.routes[0, 15]
        self.assertEqual(changes(r.grade[0] for r in rows), [(0,4), (45,1), (62,4), (113,0), (132,4)])
        self.assertEqual(changes(r.selector for r in rows), [(0,0), (2,126), (46,123), (63,127),
                                                           (114,123), (133,127)])
        self.assertEqual(changes(r.pilot[1] for r in rows), [(0,0), (2,104), (53,106), (61,105), (70,106),
                                                           (78,104), (121,106), (129,105), (140,106), (148,104)])
        self.assertEqual(changes(r.body[1] for r in rows), [(0,0), (53,1), (61,2), (71,1), (79,0),
                                                          (121,1), (129,2), (140,1), (148,0)])
        self.assertEqual([r.tick for r in rows if 0x8B3AA in r.events], [2, 46, 63, 114, 133])

    def test_turn_and_jump(self):
        rows = self.routes[1, 15]
        self.assertEqual(changes(r.selector for r in rows), [(0,0), (2,126), (23,128)])
        self.assertEqual(changes(r.pilot[1] for r in rows), [(0,0), (2,104), (29,107), (37,108),
                                                           (52,107), (60,104)])
        self.assertEqual(changes(r.body[1] for r in rows), [(0,0), (23,14), (29,15), (37,16), (46,17),
                                                          (52,18), (70,0)])
        self.assertEqual(changes(r.pilot[2] for r in rows), [(0,2), (2,98), (46,34)])
        self.assertEqual(changes(r.body[2] for r in rows), [(0,0), (1,111), (70,47)])
        jump = self.routes[2, 15]
        self.assertEqual([r.tick for r in jump if 0x2A77F in r.events], [22])
        self.assertEqual(jump[22].events[:4], (0x2A3DF, 0x2A77F, 0x2A41C, 0x2A429))
        self.assertEqual(changes(r.pilot[1] for r in jump), [(0,0), (2,104), (22,25)])
        self.assertEqual(changes(r.body[1] for r in jump), [(0,0), (22,2)])
        self.assertEqual((jump[22].velocity, jump[22].player, jump[22].vehicle),
                         ((608, 1386), (216448, 1414016), (217024, 1412502)))

    def test_first_contact_split_and_direct_divisions(self):
        rows = self.routes[0, 15]
        first, retry, check = 0x8D15D, 0x8D451, 0x8D52A
        self.assertEqual(rows[58].terrain, ((first,989,5568,58), (retry,989,5552,3)))
        for i, x in enumerate((994, 998, 1003), 59):
            y = 5570 if i == 59 else 5571
            dy = 3 if i == 59 else 4
            self.assertEqual(rows[i].terrain, ((first,x,y,63), (check,dy,4,(dy-4)&255),
                                              (first,x-12,y,58), (retry,x-12,y-16,3)))
            self.assertEqual(rows[i].contact, (4, 3))
        self.assertEqual(rows[62].terrain, tuple(item for x in (1007, 995, 1019)
                                                for item in ((first,x,5571,63), (check,4,4,0))))
        self.assertEqual(rows[62].contact, (0, 63))
        self.assertEqual([(r.tick, r.crest) for r in rows if r.crest],
                         [(133, (n.Division(864, 236, 937, 503),))])
        for grade in range(4):
            divisor = 236 if grade < 2 else 251
            for vx in n.SPEEDS:
                cmd = self.stage.divide(grade, vx)
                self.assertEqual((cmd.speed, cmd.divisor, cmd.result),
                                 (abs(vx), divisor, (abs(vx) << 8)//divisor))

    def test_requested_layers_have_independent_opaque_support(self):
        expected = {104:(102,109,44,158), 106:(121,110,48,137), 105:(125,110,32,139),
                    107:(30,43,74,174), 108:(56,0,74,165), 25:(148,176,70,84)}
        # Preserve all untouched tiles. Compare the six requested cells
        # against the isolated load on every dynamic transfer.
        for mode in range(3):
            memory = bytearray(65536)
            for r in self.routes[mode, 15]:
                if not r.dma:
                    continue
                for _, dest, count, source in r.dma:
                    memory[2*dest:2*dest+count] = read(self.image, source, count)
                occupied = set()
                counts = []
                pose = r.pilot[1]
                for actor in r.queue[:-1]:
                    dots = mask(self.image, memory, actor.group, pose, actor.attr)
                    self.assertEqual(dots, mask(self.image, self.pixels[pose], actor.group, pose, actor.attr))
                    counts.append(len(dots-occupied))
                    occupied.update(dots)
                self.assertEqual(tuple(counts), expected[pose])
                if pose == 108:
                    # The leg request is present. Its single 8x8 tile is transparent.
                    actor = r.queue[1]
                    part, = project("X2", self.image, [actor], (actor.x-128, actor.y-112), 0)
                    self.assertEqual((part.entry.tile, part.entry.side, part.entry.y), (5,8,48))
        for pose, tiles in self.pixels.items():
            self.assertNotEqual(mask(self.image, tiles, 24, pose), mask(self.image, tiles, 0, pose))

    @classmethod
    def load_commands(cls):
        cls.states, cls.cells, cls.speeds, cls.samples = {}, {}, {}, defaultdict(list)
        for line in commands(os.environ["XSHARP_TEST_CLOCK_BUILD"]):
            tag, *args = line.split()
            if tag == "CELL":
                mode, bits, frame, w, h, count = map(int, args[:6])
                cls.cells[mode, bits, frame] = w, h, count, *args[6:]
            elif tag == "STATE":
                mode, bits, t, *row = map(int, args)
                cls.states[mode, bits, t] = tuple(row)
            elif tag == "CREST":
                grade, speed, result = map(int, args)
                cls.speeds[grade, speed] = result
            elif tag in ("MAP", "READ", "FLOOR"):
                cls.samples[tag].append(tuple(map(int, args)))
            else:
                raise AssertionError("Unexpected observer response")

    @unittest.skipUnless(MANAGED, "Use --managed with the pinned local build")
    def test_hidden_x_is_replaced_by_the_same_cells_under_all_flags(self):
        flags = {0:0, 1:1, 2:4, 4:2, 8:8, 15:15}
        for (mode, bits), rows in self.routes.items():
            with self.subTest(mode=mode, bits=bits):
                if mode != 0 and bits != 15:
                    continue
                for frame in range(22):
                    self.assertEqual(self.cells[mode, bits, frame], self.cells[0, 0, frame])
                for row in rows:
                    t = row.tick
                    state = self.states[mode, bits, t]
                    self.assertEqual(state[1:], self.states[mode, 15, t][1:])
                    mounted = int(t >= 2 and not (mode == 2 and t >= 22))
                    self.assertEqual(state[:4], (flags[bits], 1-mounted, int(t>0), mounted))
                    if t >= 2:
                        self.assertEqual(state[4], 4 if row.pilot[2] & 64 else 1)
                    if t >= 1:
                        self.assertEqual(state[5], 4 if row.body[2] & 64 else 1)
                        self.assertEqual(state[8], state[9])
                        self.assertEqual(state[12], 1 if row.body[2] & 64 else -1)
        for mode, sequence in enumerate((
                [(0,-1), (1,0), (2,11), (53,12), (67,11), (121,12), (129,13), (139,12), (147,11)],
                [(0,-1), (1,0), (2,11), (23,17), (29,18), (37,19), (46,20), (52,21), (70,11)],
                [(0,-1), (1,0), (2,11), (22,0)],
                [(0,-1), (1,0), (2,11)])):
            self.assertEqual(changes(self.states[mode, 15, i][9] for i in range(STOPS[mode]+1)), sequence)

    @unittest.skipUnless(MANAGED, "Use --managed with the pinned local build")
    def test_first_managed_differences_are_floor_grade_then_drive_then_position(self):
        rows = self.routes[0, 15]
        reports = defaultdict(list)
        for (mode, bits), route in self.routes.items():
            if bits != 15:
                continue
            for r in route:
                s = self.states[mode, bits, r.tick]
                for field, expected, actual in (("position", r.vehicle, s[6:8]),
                                                ("grade", r.grade, s[13:15]),
                                                ("velocity", r.velocity, s[15:17])):
                    if expected != actual:
                        reports[mode, field].append((r.tick, expected, actual))
        self.assertEqual(set(reports), {(0, field) for field in ("grade", "velocity", "position")})
        self.assertEqual(reports[0, "grade"][0], (59, (1,1), (4,1)))
        self.assertEqual(reports[0, "velocity"][0], (60, (1184,0), (1024,0)))
        self.assertEqual(reports[0, "position"][0], (61, (256832,1422080), (256736,1422080)))
        self.assertEqual(rows[132].velocity, (864, 0))
        self.assertEqual(self.states[0, 15, 132][15:17], (928, 969))
        self.assertEqual(self.samples["MAP"], [(994,5570,63), (982,5570,58), (982,5554,3)])
        self.assertEqual(self.samples["READ"], [(1006,5554,0), (1006,5553,0), (1006,5555,0), (994,5570,63)])
        self.assertEqual(self.samples["FLOOR"], [(994,5555,1,4)])
        for grade in range(4):
            divisor = 236 if grade < 2 else 251
            for vx in n.SPEEDS:
                self.assertEqual(self.speeds[grade, vx], (65536//divisor*abs(vx)) >> 8)

    @unittest.skipUnless(MANAGED, "Use --managed with the pinned local build")
    def test_cells_are_consistent_with_unequipped_x_except_the_middle_incline(self):
        # Hull-only cell, observed native pose, observed right-facing pilot attr.
        for index, (body, pose, attr) in enumerate(((0,104,98), (1,106,98), (2,105,98),
                                                    (14,104,98), (15,107,98), (16,108,98),
                                                    (17,108,34), (18,104,34))):
            frame = index if index < 3 else index+3
            # The isolated stage resource is normalized to pattern zero.
            hull = mask(self.image, self.hull, 34, body, 64)
            helmet = mask(self.image, self.pixels[pose], 24, pose, attr)
            pilot = mask(self.image, self.pixels[pose], 0, pose, attr)
            managed = self.cells[0, 0, frame]
            self.assertEqual(crop(hull)[2:], (*managed[:3], managed[4]))
            mounted = self.cells[0, 0, frame+11]
            self.assertNotEqual(crop(hull | helmet)[2:], (*mounted[:3], mounted[4]))
            shape = hull | pilot
            if frame == 1:
                left, top, *_ = crop(shape)
                x = int(mounted[5])-sum(x-left for x, y in shape)
                y = int(mounted[6])-sum(y-top for x, y in shape)
                self.assertNotIn((left+x, top+y), shape)
                shape.add((left+x, top+y))
            self.assertEqual(crop(shape)[2:], (*mounted[:3], mounted[4]))
            mode, visit = ((0,2),(0,53),(0,129),(1,23),(1,29),(1,37),(1,46),(1,60))[index]
            self.assertEqual(self.states[mode, 15, visit][10:12], crop(shape)[:2])
            if frame == 10:
                early = hull | mask(self.image, self.pixels[107], 0, 107, 34)
                self.assertEqual((len(early), len(shape)), (941, 988))


if __name__ == "__main__":
    if REPLAY:
        sys.argv[1:] = []
    unittest.main()
