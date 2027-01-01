"""Original X3 USA $04:CC5C inclusive edges and $04:CB74 weapon scan costs."""
import os
import unittest

from native_probe import Probe
from test_x2_airborne_buster_work import PlayerTrace, cost
from test_x3_task_resume import asm


def run(p, start, stop=()):
    p.trace = PlayerTrace(p)
    p.run(start, stop=stop, limit=4000)
    return sum(cost(*op, dst) for op, dst in zip(p.trace.operations, p.trace[1:] + [p.pc]))


def actor(p, page, x, y, address, flags=0):
    p.put(page+5, x & 65535, 2)
    p.put(page+8, y & 65535, 2)
    p.put(page+17, flags)
    p.put(page+32, address, 2)


@unittest.skipUnless(os.path.isfile(os.environ.get("XSHARP_TEST_ROM_X3", "")), "Requires X3 USA")
class X3ActorCollisionWork(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X3")

    def pair(self, page=0xD18):
        p = Probe(self.image, d=page, x=0x10D8, db=6, ix=16)
        p.put(0x342, 3)
        p.put(0x343, 2)
        p.put(0x352, 1)
        p.put(0x353, 2)
        return p

    def test_horizontal_miss_leaves_the_vertical_radius_sum(self):
        for dx, dy, hit, x, y, work in (
            (10, 10, 0, 5, 4, 2200), (-10, 10, 0, -5, 4, 2254),
            (1, 10, 0, -4, 5, 3032), (1, -10, 0, -4, -5, 3086),
            (-1, -1, 1, 4, 4, 3140), (4, 4, 1, -1, -1, 3032),
            (-4, -4, 1, 1, 1, 3140), (5, 4, 0, 0, 4, 2200),
            (4, 5, 0, -1, 0, 3032), (0, 0, 1, -5, -5, 3032),
        ):
            for page in (0xD18, 0xD00):
                with self.subTest(dx=dx, dy=dy, page=page):
                    p = self.pair(page)
                    actor(p, p.d, 128+dx, 128+dy, 0x340)
                    actor(p, p.x, 128, 128, 0x350)
                    clocks = run(p, 0x04CC5C)
                    self.assertEqual((hit, x & 65535, y & 65535, work - (0 if page & 255 else 30)),
                                     (p.p & 1, p.word(0), p.word(2), clocks))

    def test_both_flags_negate_the_signed_offset_and_radius_is_only_a_byte(self):
        for wrapped, result in ((False, (1, 65531, 4, 3186)), (True, (0, 0, 4, 2304))):
            p = self.pair(0x1318)
            actor(p, p.d, 65535, 128, 0x340, 64)
            actor(p, p.x, int(wrapped), 128, 0x350, 128)
            p.put(0x340, 255)
            p.put(0x351, 255)
            if wrapped:
                p.put(0x342, 255)
            clocks = run(p, 0x04CC5C)
            self.assertEqual(result, (p.p & 1, p.word(0), p.word(2), clocks))

    def test_carried_shield_checks_the_updated_lateral_spark(self):
        for dx, dy, hit, ox, oy, work in ((54, 39, 0, 32, 25, 2218), (40, 51, 0, 18, 25, 2218),
                                           (22, 0, 0, 0, 25, 2218), (21, 0, 1, -1, -26, 3050)):
            for facing in (0x2D, 0x6D):
                with self.subTest(dx=dx, dy=dy, facing=facing):
                    p = Probe(self.image, d=0x10D8, x=0x13D8, db=6, ix=16)
                    actor(p, p.d, 128+dx, 128+dy, 0xBACA, 0x26)
                    actor(p, p.x, 128, 128, 0xD1F9, facing)
                    clocks = run(p, 0x04CC5C)
                    self.assertEqual((hit, ox & 65535, oy & 65535, work + (32 if facing & 64 else 0)),
                                     (p.p & 1, p.word(0), p.word(2), clocks))

    def test_missing_boxes_preserve_both_scratch_words(self):
        for first, second, expected in ((0, 0x350, 178), (0x340, 0, 246)):
            p = self.pair()
            actor(p, p.d, 128, 128, first)
            actor(p, p.x, 128, 128, second)
            p.put(0, 0x4433, 2)
            p.put(2, 0x2211, 2)
            clocks = run(p, 0x04CC5C)
            self.assertEqual((0, 0x4433, 0x2211, expected), (p.p & 1, p.word(0), p.word(2), clocks))

    def scan(self, page=0xD18, *, health=0x90, delay=0, visible=0x81, exclusion=0, shots=()):
        p = Probe(self.image, d=page, db=6)
        p.put(page+0x27, health)
        p.put(page+0x30, delay)
        p.put(page+14, visible)
        p.put(page+0x2F, exclusion)
        actor(p, page, 128, 128, 0x340)
        for index, family, disabled, hit in shots:
            at = 0x10D8 + 64*index
            p.put(at, 1)
            p.put(at+10, family)
            p.put(at+48, disabled)
            actor(p, at, 128 if hit else 200, 128, 0x350)
        clocks = run(p, 0x04CB74, (0x04CEDC,))
        self.assertEqual(health & 127, p.byte(page+0x27))
        return clocks, p.trace.count(0x04CC5C), p.x if p.pc == 0x04CEDC else 0

    def test_life_is_masked_before_disabled_and_visible(self):
        for hp, delay, visible, cycles, penalty in (
            (0x80, 0, 1, 202, 12), (0x90, 1, 1, 248, 18),
            (0x90, 0, 0, 294, 24), (0x90, 0, 1, 2124, 24),
        ):
            for page in (0xD18, 0xD00):
                self.assertEqual((cycles - (0 if page & 255 else penalty), 0, 0),
                                 self.scan(page, health=hp, delay=delay, visible=visible))

    def test_weapon_scan_stops_or_skips_before_the_hitbox_comparison(self):
        for index, family, disabled, exclusion, hit, pairs, expected in (
            (0, 0, 1, 0, 0, 0, 2178), (0, 0, 0, 0, 0, 1, 4650),
            (0, 0, 0, 0, 1, 1, 3634), (0, 12, 0, 0, 0, 0, 556),
            (0, 21, 0, 0, 0, 0, 588), (0, 18, 0, 0, 1, 1, 3632), (0, 18, 0, 0, 0, 1, 4648),
            (0, 18, 0, 1, 0, 0, 2294), (1, 0, 0, 0, 1, 1, 3836),
            (8, 0, 0, 0, 1, 1, 5250),
        ):
            shots = [(index, family, disabled, hit)]
            self.assertEqual((expected, pairs, 0x10D8 + 64*index if hit else 0),
                             self.scan(exclusion=exclusion, shots=shots))
        shots = [(0, 18, 0, 1), (1, 13, 0, 0), (2, 18, 1, 1), (3, 13, 0, 1), (4, 13, 0, 1)]
        self.assertEqual((2, 0x1198), self.scan(exclusion=1, shots=shots)[1:])
        shots[1] = 1, 12, 0, 1
        self.assertEqual((0, 0), self.scan(exclusion=1, shots=shots)[1:])


if __name__ == "__main__":
    unittest.main()
