"""Run X2 USA wall and ceiling receivers with the ordinary and charged chain.

The fixture admits real placements, fixes the gun at a chosen separation,
and executes both weapon dispatches around the enemy pass. After launch
there is no repositioning, forced contact or damage injected by the test.
"""
from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game, read
from test_x2_bank02_actors import BODY, SHOT, enemy_visit, foreground, place, placements, point


def receiver(image, stage, event):
    p = foreground(image, stage)
    place(p, BODY, event)
    for at, value in ((0x1E5D, event.x - 128), (0x1E60, event.y - 80),
                      (0x09DD, event.x - 96), (0x09E0, event.y + 64), (0x09F8, 0xA153)):
        p.put(at, value, 2)
    p.put(0x09FF, 16)
    for tick in range(4):
        enemy_visit(p, tick)
    return p


def contact(base, charged, dx=0, dy=0, *, hp=None, visits=1):
    p = deepcopy(base)
    x, y = point(p, BODY)
    # Pose two points right and offsets the muzzle by (25, -6).
    # Keep the previous X synchronized so the pre-movement attachment
    # correction at $01:9A7E sees no horizontal travel.
    for at, value in ((0x09DD, x - 25 + dx), (0x09E0, y + 6 + dy)):
        p.put(at, value, 2)
        p.put(at + 0x1D, value, 2)
    for at, value in ((0x09E9, 64), (0x0A0D, 1), (0x0A0F, 64), (0x1F44, 2),
                      (0x1F35, 0), (SHOT, 1), (SHOT + 4, 0), (SHOT + 7, 0),
                      (SHOT + 10, 0x15 if charged else 0x0C), (SHOT + 60, 2)):
        p.put(at, value)
    p.put(0x1FC4, 0xC400, 2)
    if hp is not None:
        p.put(BODY + 0x27, hp)
    result = []
    for tick in range(4, 4 + visits):
        for at in (0xE9, 0xEA, 0xA4, 0x09D3, 0x1F38):
            p.put(at, 0)
        p.put(0x09CC, tick)
        p.run(0xCEAB, stop={0xCF10}, limit=27000)
        result.append((p.byte(BODY + 39) & 127, p.byte(SHOT + 1), p.word(0x1FC4) & 16383,
                       p.trace.count(0x08DB02), p.trace.count(0x01A86C), p.trace.count(0x01A868)))
    return result


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the USA image")
class MountedChain(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")
        events = placements.decode_directory(cls.image, placements.DIRECTORIES["X2"])
        cls.cases = []
        for stage, index, actor, hp, ordinary_edge in ((9, 62, 0x2D, 4, 16), (6, 14, 0x44, 5, 14)):
            event = events[stage][2][index]
            assert (event.kind, event.selector) == (3, actor)
            cls.cases.append((receiver(cls.image, stage, event), hp, ordinary_edge))

    def test_original_table_and_inclusive_edges(self):
        for p, hp, edge in self.cases:
            self.assertEqual((p.byte(BODY + 39), p.byte(BODY + 40)), (hp, 3))
            offset = int.from_bytes(read(self.image, 0x06F3A4 + 2 * 3, 2), "little")
            self.assertEqual(0x06F3A4 + offset, 0x06F4C8)
            for charged, column, amount in ((False, 12, 5), (True, 21, 1)):
                self.assertEqual(read(self.image, 0x06F4C8 + column, 1)[0], amount)
                boundary = edge + 3 * charged
                for distance in (boundary - 1, boundary, boundary + 1):
                    hit = distance <= boundary
                    result, = contact(p, charged, dx=distance)
                    self.assertEqual((result[0], result[3]), (max(0, hp - amount * hit), int(hit)))

    def test_wall_approach_snaps_with_the_terrain_descriptor_and_keeps_both_fractions(self):
        self.assertEqual((1, 0, 6, 9, 4), tuple(read(self.image, 0x06CD8A + 5, 5)))
        directory = placements.decode_directory(self.image, placements.DIRECTORIES["X2"])
        count = 0
        terrain = {}
        for stage in range(13):
            events = directory[stage][2]
            for event in events:
                if event.kind != 3 or event.selector != 0x2D or event.parameter & 128:
                    continue
                if stage not in terrain:
                    terrain[stage] = foreground(self.image, stage)
                right = bool(event.parameter & 64)
                for fraction in (0, 255):
                    p = deepcopy(terrain[stage])
                    place(p, BODY, event)
                    p.put(BODY + 4, fraction)
                    p.put(BODY + 7, fraction)
                    for at, value in ((0x1E5D, event.x - 128), (0x1E60, event.y - 80),
                                      (0x09DD, event.x + 56), (0x09E0, event.y + 6), (0x09F8, 0xA153)):
                        p.put(at, value, 2)
                    p.put(0x09FF, 16)
                    for tick in range(18):
                        enemy_visit(p, tick)
                        self.assertEqual((fraction, fraction), (p.byte(BODY + 4), p.byte(BODY + 7)))
                        side = p.byte(BODY + 43) & 3
                        if side:
                            self.assertEqual(2 if right else 1, side)
                            self.assertEqual(7 if right else 8, p.word(BODY + 5) & 15)
                            self.assertEqual(0xCD8A, p.word(BODY + 32))
                            if stage == 9 and event.x == 1832 and event.y == 1312:
                                self.assertEqual((1, 1831), (tick, p.word(BODY + 5)))
                            break
                        self.assertEqual(event.x + (tick + 1) * (-1 if right else 1), p.word(BODY + 5))
                    else:
                        self.fail(f"No wall at stage {stage} ({event.x}, {event.y})")
                    count += 1
        self.assertEqual(64, count)

    def test_actual_wall_mounts_mirror_the_front_and_rear_limits(self):
        events = placements.decode_directory(self.image, placements.DIRECTORIES["X2"])
        for index, sign in ((127, -1), (133, 1)):
            event = events[3][2][index]
            self.assertEqual((event.kind, event.selector), (3, 0x2D))
            p = receiver(self.image, 3, event)
            self.assertEqual(bool(p.byte(BODY + 17) & 64), sign > 0)
            for charged in (False, True):
                for direction, edge in ((sign, 16), (-sign, 10)):
                    boundary = edge + 3 * charged
                    for distance in (boundary - 1, boundary, boundary + 1):
                        result, = contact(p, charged, dx=direction * distance)
                        self.assertEqual(result[3], int(distance <= boundary))

    def test_normal_retracts_only_on_survival_and_charged_repeats_until_lethal(self):
        for p, hp, _ in self.cases:
            self.assertEqual(contact(p, False, visits=2), [(0, 2, 896, 1, 0, 0), (0, 2, 896, 0, 0, 0)])
            self.assertEqual(contact(p, False, hp=6, visits=2), [(1, 10, 896, 1, 0, 0), (1, 0, 896, 0, 0, 0)])
            expected = [(hp - n, 2, 1024 - 16 * n, 1, 1, int(n == hp)) for n in range(1, hp + 1)]
            expected.append((0, 2, 1024 - 16 * hp, 0, 0, 0))
            self.assertEqual(contact(p, True, visits=hp + 1), expected)
