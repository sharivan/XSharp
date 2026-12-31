"""B417. X2 USA Tiranos and Crystal Hunter, with the original combat dispatcher.

Player position, ordinary standing request, camera and the single body
placement are fixtures. Weapon allocation, shot timing, movement and contacts
execute the cartridge routines. There is no video or input replay here.
"""

from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
from native_placements import DIRECTORIES, decode_directory
from native_probe import M, X
from test_x2_bank01_pickups import foreground
from test_x2_boss_victory import clear_queues
from test_x2_slidame_contact import Watch, place
from test_x2_solar_flight import counterfire
from test_x2_tiranos_slopes import ACTOR, spawn, update

PLAYER = 0x09D8
CRYSTAL = 0x10D8
ROUND = 0x1318


def position(p, slot):
    return p.word(slot + 5), p.word(slot + 8)


def dispatch(p):
    clear_queues(p)
    p.p |= M | X
    p.put(0x1E5D, 904, 2)
    p.put(0x1E60, 3072, 2)
    p.run(0x00CEAB, stop={0x00CF10}, limit=16000)


def fire(p, image):
    counterfire(p, image, 2, 0)
    p.put(PLAYER + 39, 32)
    p.put(0, 0)  # $08:B77A, standing pose
    p.d = PLAYER
    p.p |= M | X
    clear_queues(p)
    p.run(0x08B711, limit=5000)


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class TiranosCrystal(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")
        cls.events = decode_directory(cls.image, DIRECTORIES["X2"])
        cls.terrains = {stage: foreground(cls.image, stage) for stage in (8, 11)}

    def encounter(self, age):
        event = self.events[11][2][21]
        self.assertEqual((3, 0x3F, 0, 944, 3160), (event.kind, event.selector, event.parameter, event.x, event.y))
        p = spawn(self.terrains[11], event)
        place(p, 1032, 3151, hp=32)
        for t in range(1, age + 1):
            dispatch(p)
            self.assertEqual(t == 77, 0x03CA4B in p.trace)
        self.assertEqual((969, 3151), position(p, ACTOR))
        self.assertEqual((10, 1), (p.byte(ACTOR + 39), p.byte(ACTOR + 40)))
        fire(p, self.image)
        self.assertEqual(7, p.byte(CRYSTAL + 10))
        return p

    def test_the_round_crosses_the_crystal_and_the_body_becomes_passive(self):
        for age in (60, 78):
            p = self.encounter(age)
            reads = []

            def observe(pc):
                if pc == 0x08DAD4:
                    reads.append((p.d, p.x, (p.db << 16) + 0xF3A4 + p.y))

            p.trace = Watch(observe)
            for t in range(29):
                dispatch(p)
                self.assertNotIn(0x018D8E, p.trace)
                if t == 0:
                    self.assertEqual((1016, 3148), position(p, CRYSTAL))
                if age == 78 and t == 6:
                    # The round was submitted on the preceding visit. Its
                    # player test runs, but only the patrol scans weapons.
                    self.assertEqual((993, 3153), position(p, ROUND))
                    self.assertEqual((996, 3149), position(p, CRYSTAL))
                    self.assertEqual((0x1C, 2), (p.byte(ROUND + 10), p.byte(ROUND + 39)))
                    self.assertEqual(0xFCC0, p.word(CRYSTAL + 26))
                    self.assertEqual(2, p.trace.count(0x08D752))
                    self.assertEqual(1, p.trace.count(0x08D79A))
                    self.assertLess(p.trace.index(0x03E27B), p.trace.index(0x03C87D))
                if t < 9:
                    self.assertEqual([], reads)
                    self.assertEqual((10, 2), (p.byte(ACTOR + 39), p.byte(CRYSTAL + 1)))
                if t == 9:
                    self.assertEqual([(ACTOR, CRYSTAL, 0x06F411)], reads)
                    self.assertEqual((0x89, 8, 1, ACTOR), (p.byte(ACTOR + 39), p.word(CRYSTAL + 1),
                                                          p.byte(CRYSTAL + 48), p.word(CRYSTAL + 56)))
                if t >= 10:
                    self.assertEqual(6, p.byte(ACTOR + 1))
                    self.assertEqual((969, 3151), position(p, ACTOR))
                    self.assertNotIn(0x08D79A, p.trace)
                if t == 16 and age == 78:
                    self.assertEqual((1023, 3153), position(p, ROUND))
                    self.assertEqual((1, 32), (p.byte(ROUND), p.byte(PLAYER + 39)))
                if t == 17 and age == 78:
                    self.assertEqual((0, 30), (p.byte(ROUND), p.byte(PLAYER + 39) & 127))
                if t in (10, 18, 21, 24, 27, 28):
                    self.assertEqual({10: 6, 18: 7, 21: 8, 24: 9, 27: 9, 28: 10}[t], p.byte(CRYSTAL + 23))
                if t == 28:
                    self.assertEqual((8, 8), (p.byte(CRYSTAL + 1), p.byte(CRYSTAL + 2)))
                    self.assertEqual((969, 3146), position(p, CRYSTAL))
            self.assertEqual(0, p.byte(ROUND))
            self.assertEqual(30 if age == 78 else 32, p.byte(PLAYER + 39) & 127)

    def test_round_checks_the_moved_center_and_both_inclusive_edges(self):
        prefix = self.encounter(78)
        self.assertEqual((0xE122, 1, 1), (prefix.word(ROUND + 32),
                                         prefix.byte(0x06E124), prefix.byte(0x06E125)))
        for sign in (-1, 1):
            for delta in (-1, 0, 1):
                for dx, dy in ((sign * (7 + delta), -1), (0, -1 + sign * (15 + delta))):
                    with self.subTest(dx=dx, dy=dy):
                        p = deepcopy(prefix)
                        p.put(ROUND + 5, 1032 + dx - 3, 2)
                        p.put(ROUND + 8, 3151 + dy, 2)
                        p.d = ROUND
                        p.p |= M | X
                        clear_queues(p)
                        p.run(0x03E216, limit=2000)
                        self.assertNotIn(0x08D79A, p.trace)
                        self.assertEqual(int(delta > 0), p.byte(ROUND))
                        self.assertEqual(30 if delta <= 0 else 32, p.byte(PLAYER + 39) & 127)

    def test_same_response_in_both_stages_including_the_initial_fall(self):
        for stage, expected in ((8, 13), (11, 4)):
            events = [e for e in self.events[stage][2] if e.kind == 3 and e.selector == 0x3F]
            self.assertEqual(expected, len(events))
            for event in events:
                with self.subTest(stage=stage, event=event.index):
                    p = spawn(self.terrains[stage], event)
                    update(p)
                    fire(p, self.image)
                    # Isolate the row selection on each terrain. Center
                    # one live crystal on the first submitted body here.
                    p.put(CRYSTAL + 1, 2)
                    p.put(CRYSTAL + 32, 0xB694, 2)
                    for k in (5, 8):
                        p.put(CRYSTAL + k, p.word(ACTOR + k), 2)
                    update(p)
                    self.assertIn(0x08D79A, p.trace)
                    self.assertEqual((0x89, 8, ACTOR),
                                     (p.byte(ACTOR + 39), p.byte(CRYSTAL + 1), p.word(CRYSTAL + 56)))

    def test_one_remaining_hp_sends_both_slots_to_cleanup(self):
        p = self.encounter(60)
        p.put(ACTOR + 39, 1)
        for _ in range(10):
            dispatch(p)
        self.assertEqual((4, 0x80, 6, 0), (p.byte(ACTOR + 1), p.byte(ACTOR + 39),
                                           p.byte(CRYSTAL + 1), p.byte(CRYSTAL + 48)))


if __name__ == "__main__":
    unittest.main()
