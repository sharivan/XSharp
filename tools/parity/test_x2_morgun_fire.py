"""B61. X2 USA Morgun terrain selection, aim, animation and shot slots.

The complete passes include projectile dispatch before the enemy slots.
Focused forks dispatch just one actor, preserving occupied projectile slots.
"""

import os
from pathlib import Path
import sys
import unittest
from unittest.mock import patch

sys.path.insert(0, str(Path(__file__).resolve().parent))
from test_x2_morgun_path import (
    ACTORS, SHOTS, Watch, approach, directory, facing, fork, load_game, origin,
    phase, place, point, pose, speed, stage, start, visit,
)


def prelock(prefix, event, tick, *, reverse):
    p, d = start(prefix, event, reverse=reverse, seed=1)
    for t in range(2, tick):
        visit(p, t, d)
    if (phase(p, d), p.byte(d + 55)) != ((6, 0), 1):
        raise AssertionError("Missed the last remaining preparation visit")
    return p, d


def target(p, d, dx, dy):
    x, y = origin(p, d)
    place(p, x + dx, y + dy)
    p.put(0x09FA, x + dx, 2)
    p.put(0x09FC, y + dy, 2)


def lock(prefix, d, tick, dx, dy):
    p = fork(prefix)
    target(p, d, dx, dy)
    raw, indexes = [], []

    def watch(pc):
        if pc in (0x02BB2F, 0x02BB3E):
            raw.append(p.a & 255)
        elif pc == 0x02BB58:
            indexes.append(p.x)

    with patch.object(p, "trace", Watch(watch)):
        visit(p, tick, d)
    return p, raw, indexes


def reservations(p, tick, slot=None):
    attempts, sums, ignitions = [], [], []

    def watch(pc):
        if pc == 0x02BB8B:
            attempts.append((p.d, p.byte(p.d + 57), p.x, bool(p.p & 2), p.m, p.ix))
        elif pc == 0x02BBA8:
            sums.append((p.a & 255, p.byte(p.d + 56), p.p & 1))
        elif pc == 0x02CB9D:
            ignitions.append((tick, p.d))

    with patch.object(p, "trace", Watch(watch)):
        trace = visit(p, tick, slot)
    return attempts, sums, ignitions, trace


def sectors():
    quadrant = ((0, -96), (19, -94), (37, -89), (53, -80), (68, -68), (80, -53), (89, -37), (94, -19))
    for turn in range(4):
        for x, y in quadrant:
            yield ((x, y), (-y, x), (-x, -y), (y, -x))[turn]


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class MorgunFire(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        image = load_game("X2")
        cls.prefix = stage(image)
        cls.events = directory(image)
        cls.left, cls.a = prelock(cls.prefix, cls.events[76], 94, reverse=True)
        cls.right, cls.b = prelock(cls.prefix, cls.events[71], 131, reverse=False)

    def test_seed_changes_the_terrain_shape_before_the_first_wall(self):
        for reverse in (False, True):
            for seed, selected in ((0x0D37, 0), (1, 1)):
                prefix, d = start(self.prefix, self.events[76], reverse=reverse, seed=seed)
                self.assertEqual(prefix.byte(d + 54), selected)
                for tick in range(2, 20):
                    visit(prefix, tick, d)
                insets = []

                def inset(pc):
                    if pc == 0x08CE89:
                        insets.append(prefix.y)

                with patch.object(prefix, "trace", Watch(inset)):
                    visit(prefix, 20, d)
                self.assertEqual(insets, [0xC819 if selected else 0xC805])
                self.assertEqual((origin(prefix, d), speed(prefix, d)), ((2650, 296), (-432, -360)))
                self.assertEqual(prefix.byte(d + 15) & 15, 10 + selected)
                for toggle in (0, 1):
                    p = fork(prefix)
                    p.put(d + 15, p.byte(d + 15) ^ toggle)
                    raw, wall = [], []

                    def watch(pc):
                        if pc == 0x02BA10:
                            raw.append((point(p, d), p.word(d + 32)))
                        if pc == 0x08CEB8 and p.x == d:
                            x, y = origin(p, d)
                            ox, oy = [(p.byte(d + off) ^ 128) - 128 for off in (41, 42)]
                            wall.append((x + ox, y + oy, p.a & 63))

                    with patch.object(p, "trace", Watch(watch)):
                        visit(p, 21, d)
                    narrow = selected ^ toggle
                    self.assertEqual(raw, [((2648 * 256 + 224, 297 * 256 + 112), 0xC819 if narrow else 0xC805)])
                    self.assertEqual(speed(p, d), (-448, -352))
                    self.assertEqual(wall, [(2640, 296, 0), (2640, 286, 0), (2640, 306, 0)]
                                     if narrow else [(2639, 297, 0x3B)])
                    self.assertEqual((origin(p, d), p.byte(d + 43), phase(p, d)),
                                     ((2648, 297), 0, (2, 2)) if narrow else ((2649, 297), 2, (2, 4)))
                    if narrow and not toggle:
                        wall.clear()
                        with patch.object(p, "trace", Watch(watch)):
                            visit(p, 22, d)
                        self.assertEqual(wall, [(2639, 297, 0x3B)])
                        self.assertEqual((origin(p, d), p.byte(d + 4), p.byte(d + 7)), ((2648, 298), 16, 200))

    def test_all_32_integer_sectors_and_both_folds(self):
        indices = set()
        for prefix, d, tick, right in ((self.left, self.a, 94, False), (self.right, self.b, 131, True)):
            for sector, (x, y) in enumerate(sectors()):
                with self.subTest(sector=sector, right=right):
                    p, raw, lookup = lock(prefix, d, tick, x, y)
                    self.assertEqual(raw, [sector])
                    fold = min(sector, 32 - sector)
                    expected = 3 if fold <= 5 else 7 if fold <= 10 else 11
                    if right and sector in (0, 16):
                        expected = 30 if sector == 0 else 22
                        self.assertEqual(lookup, [])
                    else:
                        self.assertEqual(lookup, [32 - fold if right else fold])
                        indices.update(lookup)
                        if right:
                            expected = 32 - expected
                    self.assertEqual((p.byte(d + 56), p.word(d + 57), phase(p, d), pose(p, d)),
                                     (expected, 0, (6, 2), (24, 2, 3)))
        self.assertEqual(indices, set(range(32)))

    def test_lock_survives_moving_player_and_shot_index_keeps_advancing(self):
        for prefix, d, tick, sign in ((self.left, self.a, 94, 1), (self.right, self.b, 131, -1)):
            p, raw, _ = lock(prefix, d, tick, 80, -50)
            self.assertEqual(raw, [6])
            code = 7 if sign == 1 else 25
            self.assertEqual(p.byte(d + 56), code)
            target(p, d, 0, 80)
            found = []
            for age in range(1, 7):
                attempts, sums, _, trace = reservations(p, tick + age, d)
                self.assertNotIn(0x08DD6A, trace)
                if not attempts:
                    continue
                index = len(found) * 2
                slot = SHOTS[len(found)]
                self.assertLess(trace.index(0x02BB83), trace.index(0x00DB1C))
                self.assertEqual(attempts, [(d, index, slot, True, 8, 16)])
                self.assertEqual(sums, [((sign * index) & 255, code, 0)])
                self.assertEqual((p.byte(slot + 10), p.byte(slot + 11), facing(p, slot)),
                                 (14, code + sign * index, facing(p, d) ^ 64))
                x, y = origin(p, d)
                mx, my = origin(p, slot)
                found.append((age, mx - x, my - y, pose(p, d)))
            self.assertEqual(found, [(1, sign * 11, -25, (24, 1, 3)), (4, sign * 15, 1, (10, 2, 5)),
                                     (5, -sign * 25, 771, (10, 1, 5))])
            self.assertEqual(p.word(d + 57), 6)

    def test_eight_word_slots_and_reused_position_fractions(self):
        prefix, _, _ = lock(self.left, self.a, 94, 80, -50)
        for vacancy in range(9):
            p = fork(prefix)
            for slot in SHOTS[:vacancy]:
                p.put(slot, 0x0100, 2)  # An inactive byte alone is insufficient for allocation.
            if vacancy < 8:
                slot = SHOTS[vacancy]
                p.put(slot + 4, 198)
                p.put(slot + 7, 71)
            attempts, sums, _, trace = reservations(p, 95, self.a)
            self.assertEqual(attempts, [(self.a, 0, 0x1318 + vacancy * 64, vacancy < 8, 8, 16)])
            self.assertLess(trace.index(0x02BB83), trace.index(0x00DB1C))
            self.assertEqual(p.word(self.a + 57), 2)
            if vacancy < 8:
                self.assertEqual(sums, [(0, 7, 0)])
                self.assertEqual((p.word(slot), origin(p, slot), p.byte(slot + 4), p.byte(slot + 7)),
                                 (1, (2659, 273), 198, 71))
            else:
                self.assertEqual(sums, [])
                self.assertIn(0x00DB31, trace)
                self.assertNotIn(0x02BB8D, trace)
                self.assertTrue(all(p.word(s) == 0x0100 for s in SHOTS))

    def test_failed_first_attempt_has_no_retry_at_its_offset(self):
        p, _, _ = lock(self.left, self.a, 94, 80, -50)
        for slot in SHOTS:
            p.put(slot, 1, 2)
        requests = []
        for tick in range(95, 100):
            if tick == 98:
                p.put(SHOTS[4], 0, 2)
            attempts, _, _, trace = reservations(p, tick, self.a)
            if attempts:
                self.assertIn(0x02BB83, trace)
                requests.append((tick, *attempts[0][1:4]))
        self.assertEqual(requests, [(95, 0, 0x1518, False), (98, 2, SHOTS[4], True), (99, 4, 0x1518, False)])
        self.assertEqual((origin(p, SHOTS[4]), p.byte(SHOTS[4] + 11), p.word(self.a + 57)), ((2663, 299), 9, 6))

    def test_two_vent_firing_route_and_out_of_range_third_reservation(self):
        p, d = approach(self.prefix, self.events[76], seed=1, reverse=True)
        launches, gas = [], []
        for tick in range(149):
            attempts, _, ignitions, trace = reservations(p, tick)
            gas.extend(ignitions)
            for owner, index, slot, ok, _, _ in attempts:
                self.assertEqual((owner, ok, p.word(slot)), (d, True, 1))
                launches.append((tick, index, slot, p.byte(slot + 11), origin(p, slot)))
            if tick in (22, 63):
                self.assertEqual((origin(p, d), phase(p, d)), ((2648, 298), (2, 4)))
            if 64 <= tick < 94:
                self.assertEqual((phase(p, d), p.byte(d + 55)), ((6, 0), 94 - tick))
            if tick == 94:
                self.assertEqual((p.byte(d + 56), phase(p, d)), (3, (6, 2)))
            if tick == 100:
                third = SHOTS[2]
                self.assertEqual((p.byte(third + 1), p.byte(third + 55), speed(p, third), origin(p, third)),
                                 (1, 90, (501, 99), (2623, 1069)))
            if tick == 101:
                self.assertIn(0x15FA80, trace)
                self.assertEqual((p.word(SHOTS[2]), p.byte(SHOTS[2] + 55), origin(p, SHOTS[2])),
                                 (0, 90, (2623, 1069)))
            if 121 <= tick < 133:
                self.assertEqual(phase(p, d), (6, 4))
            if 133 <= tick < 148:
                self.assertEqual((phase(p, d), p.byte(d + 55)), ((6, 6), 148 - tick))
        self.assertEqual(launches, [(95, 0, 0x1318, 3, (2659, 273)), (98, 2, 0x1358, 5, (2663, 299)),
                                    (99, 4, 0x1398, 7, (2623, 1069))])
        self.assertEqual(gas, [(96, 0x0D58)])
        self.assertEqual((origin(p, d), phase(p, d), facing(p, d), speed(p, d)),
                         ((2648, 298), (2, 0), 64, (128, -512)))

    def test_right_facing_pair_reuses_the_first_actors_third_slot(self):
        p, d = approach(self.prefix, self.events[71], seed=1)
        self.assertEqual(d, ACTORS[1])
        launches = []
        for tick in range(139):
            attempts, _, _, _ = reservations(p, tick)
            for owner, index, slot, ok, _, _ in attempts:
                self.assertTrue(ok)
                launches.append((tick, owner, index, slot, p.byte(slot + 11), origin(p, slot)))
        self.assertEqual(launches, [
            (128, ACTORS[0], 0, 0x1318, 25, (2732, 637)),
            (131, ACTORS[0], 2, 0x1358, 23, (2728, 663)),
            (132, ACTORS[0], 4, 0x1398, 21, (2768, 1433)),
            (132, d, 0, 0x13D8, 25, (2764, 757)),
            (135, d, 2, 0x1398, 23, (2760, 783)),
            (136, d, 4, 0x1418, 21, (2800, 1553)),
        ])
        self.assertEqual((p.word(0x1418), p.word(0x1398)), (0, 0x0101))


if __name__ == "__main__":
    unittest.main()
