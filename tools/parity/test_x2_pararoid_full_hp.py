"""X2 USA B94–B98. Clear both aligned encounters from their original HP by raw pad alone.

Each test starts with the isolated room fixture. From that point through the
last blast the harness supplies only the pad, clock and empty per-pass queues.
The three controls fork the running CPU and vary input only.
"""
from dataclasses import dataclass
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
from test_x2_pararoid_tube import AFTER, BEFORE, _plate
from test_x2_pararoid_receivers import (BODY, CENTER, FIRE, JUMP, JUNK, LOW, PARTS, PLAYER, SHOT, START,
                                        approach, begin, fork, point, visit)
from test_x2_pararoid_teardown import Observation


@dataclass(frozen=True)
class Room:
    marker: int
    walk: int
    fire: int
    armor_hit: int
    free: int
    stop: int
    origin: tuple[int, int]
    lethal: tuple[int, int]
    blast: int
    slot: int

    def held(self, n, *, walk=True, release=-10, jump=True):
        age = n - self.free
        keys = approach(self.marker, n)
        if (walk and self.walk <= n < self.fire - 1) or -31 <= age < self.stop:
            keys |= 0x0100
        if self.fire <= n <= self.armor_hit and (n - self.fire) % 2 == 0:
            keys |= FIRE
        if -147 <= age < release or 1 <= age <= 19 and age % 2 == 1:
            keys |= FIRE
        if jump and 9 <= age <= 19:
            keys |= JUMP
        return keys

    @property
    def regular(self):
        ground = range(1, 10, 2) if self.marker == 62 else range(2, 11, 2)
        return (*ground, 11, 13, 15, 17, 19)


FIRST = Room(62, 2694, 2721, 2775, 3054, 2, (2999, 426), (2988, 389), 176, 0x1838)
SECOND = Room(118, 2463, 2488, 2541, 2821, -5, (4011, 1962), (3999, 1925), 169, 0x1818)
WEAPONS = range(SHOT, 0x1318, 64)


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Requires the approved X2 USA image")
class PararoidFullHP(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")

    def test_first_complete_fight(self):
        self._clear(FIRST)

    def test_second_complete_fight(self):
        self._clear(SECOND)

    def _clear(self, room):
        p = begin(self.image, room.marker)
        for n in range(START, room.walk):
            visit(p, n, room.held(n))
        self.assertEqual((p.byte(PLAYER + 39), p.byte(CENTER + 39), p.byte(BODY + 39)), (16, 30, 36))
        self._no_walk(fork(p), room)
        armor = [room.armor_hit - 42 + group * 14 + delta for group in range(3) for delta in (0, 2, 4)]
        armor.append(room.armor_hit)
        previous, launches, blasts = set(), [], []
        for n in range(room.walk, room.free + 19 + room.blast + 23):
            age = n - room.free
            if age == -14:
                self._change_finish(fork(p), room, age, release=-14)
            if age == 9:
                self._change_finish(fork(p), room, age, jump=False)
            obs = Observation(p).run(n, room.held(n))
            self.assertEqual(p.byte(PLAYER + 39), 16, n)
            self.assertEqual(_plate(p), AFTER if room.marker == 62 else BEFORE, n)
            if n <= room.armor_hit:
                current = {s for s in WEAPONS if p.byte(s)}
                launches.extend((n - room.fire, s - SHOT) for s in sorted(current - previous))
                previous = current
                self.assertEqual((p.byte(PLAYER + 53), p.byte(PLAYER + 103)), (len(current), 3))
                self.assertEqual(p.byte(BODY + 39), 36)
                if n in armor:
                    i = armor.index(n)
                    self._hit(obs, CENTER, SHOT + (i % 3) * 64, 30 - 3 * i, 0x06F4C8, 3)
                    self.assertEqual(p.byte(CENTER + 39), 128 + 27 - 3 * i)
                else:
                    self.assertFalse(obs.hits, n)
                if n == room.armor_hit:
                    self.assertEqual((p.byte(JUNK + 57), p.byte(SHOT + 1)), (1, 6))
            elif age < 0:
                self.assertFalse(obs.hits, n)
                self.assertEqual((p.byte(CENTER + 39), p.byte(BODY + 39), p.byte(0x7FCDB7)), (0, 36, 36))
                if age in (-10, -9, -4):
                    self.assertEqual((p.byte(SHOT + 10), p.byte(SHOT + 60)), (3, 30))
                    self.assertEqual((p.word(SHOT + 32), p.byte(SHOT + 48)),
                                     {-10: (0xB5DA, 2), -9: (0xB688, 0), -4: (0xB68C, 0)}[age])
                if age == -1:
                    self.assertEqual(p.word(BODY + 2), 14)
            elif age <= 19:
                self._free(p, obs, room, age)
            else:
                self._ending(p, obs, room, age - 19)
                if obs.effects:
                    blasts.append(age - 19)
        self.assertEqual(launches, [(group * 14 + i * 2, i * 64) for group in range(4) for i in range(3)])
        self.assertEqual(blasts, list(range(room.blast - 160, room.blast + 1, 16)))

    def _hit(self, obs, receiver, weapon, before, row, amount):
        self.assertEqual(len(obs.hits), 1)
        target, slot, _, hp, address, value = obs.hits[0]
        self.assertEqual((target, slot, hp, address, value), (receiver, weapon, before, row, amount))

    def _free(self, p, obs, room, age):
        self.assertEqual(obs.release, age == 0)
        self.assertEqual(p.byte(BODY + 48), 0)
        if age == 0:
            self.assertEqual(point(p, BODY), room.origin)
            self.assertEqual((p.word(BODY + 32), p.byte(BODY + 40)), (0xC320, 2))
            self._hit(obs, BODY, SHOT, 36, 0x06F4A5, 8)
            self.assertEqual((p.byte(BODY + 39), p.byte(SHOT + 1)), (156, 8))
        elif age in room.regular:
            i = room.regular.index(age)
            slot = SHOT if i >= 5 else SHOT + (64 if room.marker == 62 or i % 2 == 0 else 128)
            self._hit(obs, BODY, slot, 28 - 3 * i, 0x06F4A2, 3)
            self.assertEqual(p.byte(BODY + 39), 128 + max(25 - 3 * i, 0))
            self.assertEqual(p.byte(slot + 1), 6 if age == 19 else 8)
        else:
            self.assertFalse(obs.hits, age)
        if age == 19:
            self.assertEqual((p.word(BODY), p.word(BODY + 2), p.byte(BODY + 23)), (0x401, 0x200, 0xB1))
            self.assertEqual(point(p, BODY), room.lethal)
            self.assertEqual(obs.group(0x740, [BODY]), [BODY])

    def _ending(self, p, obs, room, age):
        clock = p.byte(0x09CC)
        self.assertEqual(obs.group(0x740, [BODY]), [BODY] if age < 180 and clock % 2 == 0 else [])
        if age < 180:
            self.assertEqual((point(p, BODY), p.byte(BODY + 23), p.byte(BODY + 44)), (room.lethal, 0xB1, 180 - age))
            self.assertEqual((p.word(BODY + 2), p.byte(BODY + 39), p.byte(BODY + 48)), (0x202, 128, 0))
        if age >= 180:
            self.assertEqual((p.word(BODY), p.word(BODY + 14)), (0, 0))
        if age == 180:
            self.assertEqual((p.word(0x1522), point(p, 0x1518)), (0x0202, room.lethal))
        self.assertEqual(obs.group(0x7C0, PARTS), [CENTER, LOW] if age <= 109 else [], age)
        if age == 108:
            self.assertEqual((p.word(JUNK), p.word(CENTER), p.word(LOW)), (0, 0x401, 0x401))
        if age == 109:
            self.assertEqual((p.word(CENTER), p.word(LOW)), (0, 0))
        if age == room.blast:
            x, y = room.lethal
            self.assertEqual(obs.effects, [(room.slot, x - 4, y, 0x508)])
        if age >= room.blast:
            active = age < room.blast + 22
            self.assertEqual(obs.group(0x740, [room.slot]), [room.slot] if active else [])
            self.assertEqual(p.word(room.slot), 0x101 if active else 0)

    def _no_walk(self, p, room):
        contacts = []
        for n in range(room.walk, room.armor_hit + 15):
            obs = Observation(p).run(n, room.held(n, walk=False))
            contacts.extend(hit[0] for hit in obs.hits)
        self.assertEqual(contacts.count(CENTER), 9)
        self.assertEqual((p.byte(CENTER + 39), p.byte(JUNK + 57)), (3, 0))

    def _change_finish(self, p, room, start, **options):
        contacts = []
        for age in range(start, 20):
            n = room.free + age
            obs = Observation(p).run(n, room.held(n, **options))
            contacts.extend((age, hit[0], hit[-1]) for hit in obs.hits)
        expected = room.regular if start < 0 else room.regular[4:6]
        self.assertEqual(contacts, [(age, BODY, 3) for age in expected])
        self.assertEqual((p.byte(BODY + 1), p.byte(BODY + 39) & 127), (2, 6 if start < 0 else 10))


if __name__ == "__main__":
    unittest.main()
