"""X2 USA B95/B97. Two aligned encounters, lower components and ordered Buster hits.

Only the independent geometry, facing and priority controls alter an already
running encounter. Launch times below each branch from a neutral parent run.
"""
from dataclasses import dataclass
import os
from pathlib import Path
import sys
import unittest
from unittest.mock import patch

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
from test_x2_bank01_buster import SHOT
from test_x2_pararoid_tube import ARMOR, BODY, JUMP, JUNK, PLAYER, START, Watch, _clock, begin, fork, point, visit


TOP, FIRST, LIMB_A, CENTER, SECOND, LIMB_B, LOW, AUX, CAP = range(0x0D98, 0x0FD8, 64)
PARTS = TOP, FIRST, LIMB_A, CENTER, SECOND, LIMB_B, LOW
INITIAL = 0x80, 0x83, 0x89, 0, 0x86, 0x8C, 0x8F
MOVING = 0x97, 0x9A, 0xA0, 3, 0x9D, 0xA3, 0xA6
RISING = 0x98, 0x9B, 0xA1, 4, 0x9E, 0xA4, 0xA7
SCANS = [BODY, TOP, CENTER, LOW]
CONTACTS = [BODY, TOP, LIMB_A, LIMB_A, CENTER, LIMB_B, LIMB_B, LOW]
FIRE = 0x4000


@dataclass(frozen=True)
class Shot:
    launch: int
    impact: int
    receiver: int
    projectile: tuple[int, int]
    anchor: tuple[int, int]


ATTACKS = {
    62: (Shot(2554, 2569, TOP,    (2999, 425), (3022, 444)),
         Shot(2726, 2743, CENTER, (3003, 428), (3022, 434)),
         Shot(2800, 2819, LOW,    (3015, 428), (3020, 397))),
    118: (Shot(2463, 2478, TOP,    (4014, 1964), (4034, 1987)),
          Shot(2492, 2507, CENTER, (4014, 1964), (4032, 1972)),
          Shot(2522, 2537, CENTER, (4014, 1964), (4032, 1957)),
          Shot(2552, 2569, LOW,    (4027, 1964), (4034, 1942))),
}


def approach(index, n):
    return JUMP if index == 62 and (n == 2213 or 2536 <= n <= 2540) else 0


def _enemy_pass(p, n):
    _clock(p, n)
    p.run(0x00D1C1, limit=50000)


def _bytes(p, slots, offset):
    return tuple(p.byte(s + offset) for s in slots)


def _debit(p):
    if (p.m, p.ix, p.db) != (8, 16, 6):
        raise ValueError("Unexpected register widths at $08:DAD4")
    address = 0x06F3A4 + p.y
    return p.d, p.x, address, p.byte(address)


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Requires the approved X2 USA image")
class PararoidReceivers(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")

    def test_first_assembly_and_three_live_launches(self):
        self._play(62, 2799, 2548, 2197)

    def test_second_assembly_and_four_live_launches(self):
        self._play(118, 2566, 2211, 2198)

    def _play(self, marker, ready, attached, allocation):
        self.assertEqual(ARMOR, CENTER)
        p = begin(self.image, marker)
        launches = {shot.launch: shot for shot in ATTACKS[marker]}
        history = []
        for n in range(START, ready + 23):
            if n in launches:
                self._shoot(fork(p), launches[n])
            age = n - ready
            selected = []

            def watch(pc):
                if pc == 0x08C690 and p.d in PARTS + (AUX, CAP):
                    selected.append((p.d, p.a & 255))

            if n == allocation or age in (4, 20):
                with patch.object(p, "trace", Watch(watch)):
                    visit(p, n, approach(marker, n))
            else:
                visit(p, n, approach(marker, n))
            if n < allocation:
                self.assertFalse(any(p.byte(s) for s in (JUNK, *PARTS, AUX, CAP)))
                continue
            current = point(p, JUNK)
            history.append(current)
            if n == allocation:
                self._records(p, selected, marker)
            if n == attached:
                self.assertEqual((p.byte(CENTER + 40), p.byte(BODY + 57)), (3, 4))
            if n >= attached:
                self.assertEqual(_bytes(p, (BODY, TOP, LIMB_A, CENTER, LIMB_B, LOW), 39),
                                 (36, 127, 255, 30, 255, 127), n)
                self.assertEqual(point(p, LOW), current, n)
                self.assertEqual(point(p, CENTER), current, n)
            if marker == 118 and 2387 <= n <= 2390:
                # Current coordinates, one-update history, two-update history.
                allowed = (0, 0, 0, 0, 0, 0, 0)
                if n == 2388:
                    allowed = (0, 0, 0, 129, 0, 0, 129)
                elif n == 2389:
                    allowed = (129, 129, 0, 129, 129, 0, 129)
                elif n == 2390:
                    allowed = (129,) * 7
                self.assertEqual(_bytes(p, PARTS, 14), allowed)
            if n == ready:
                self.assertEqual(p.word(JUNK + 2), 6)
                self._facing(p, n)
            if age >= 1:
                self._poses(p, age, history, selected)

    def _records(self, p, selected, marker):
        slots = PARTS + (AUX, CAP)
        self.assertEqual(p.word(JUNK + 10), 0x14 if marker == 62 else 0x214)
        self.assertEqual(tuple(p.word(s + 10) for s in slots),
                         (0x15, 0x215, 0x615, 0x414, 0x415, 0x815, 0xA15, 0x614, 0xC15))
        self.assertEqual([p.word(s + 51) for s in slots], [JUNK] * 9)
        self.assertEqual(selected, list(zip(slots, (0x19, 0x1A, 0x1C, 4, 0x1B, 0x1D, 0x29, 5, 0x28))))
        self.assertEqual(_bytes(p, slots, 23), INITIAL + (0x86, 0xB2))
        self.assertEqual(_bytes(p, slots, 14), (0x81 if marker == 62 else 0,) * 9)
        self.assertEqual(_bytes(p, slots, 18), (4,) * 7 + (2, 2))
        self.assertEqual(tuple(p.word(s + 32) for s in PARTS),
                         (0xC3FD, 0, 0xC411, 0xC3C5, 0, 0xC407, 0xC41B))
        self.assertEqual(p.byte(CENTER + 40), 5)
        self.assertEqual(point(p, LOW), (3022, 444) if marker == 62 else (4032, 2032))

    def _poses(self, p, age, history, selected):
        self.assertEqual(p.word(JUNK + 2), 0x0406)
        self.assertEqual(_bytes(p, PARTS, 17), (1, 1, 1, 0, 1, 1, 1))
        self.assertEqual(_bytes(p, PARTS, 14), (0x81,) * 7)
        for s in (TOP, FIRST, SECOND):
            self.assertEqual(point(p, s), history[-2])
        for s in (LIMB_A, LIMB_B):
            self.assertEqual(point(p, s), history[-3])
        if age in (3, 19):
            pose = 4 if age == 3 else 6
            self.assertEqual((p.byte(JUNK + 55), p.byte(JUNK + 56)), (pose, pose - 2))
            self.assertEqual((p.byte(TOP + 3), *_bytes(p, PARTS[1:], 2)), (pose,) * 7)
        if age in (4, 20):
            ids = (10, 13, 19, 1, 16, 22, 30) if age == 4 else (11, 14, 20, 2, 17, 23, 34)
            self.assertEqual(selected, list(zip(PARTS, ids)))
        if age < 11:
            frames = INITIAL
        elif age == 11:
            frames = (0x80, 0x83, 0x89, 3, 0x86, 0x8C, 0x8F)
        elif age == 12:
            frames = (0x97, 0x9A, 0x89, 3, 0x9D, 0x8C, 0xA6)
        else:
            frames = MOVING if age < 20 else RISING
        self.assertEqual(_bytes(p, PARTS, 23), frames, age)
        self.assertEqual(p.byte(BODY + 23), 0xC9 if age < 12 else 0xCC if age < 21 else 0xCD)

    def _facing(self, start, n):
        # Supply a boundary pair only to the enemy pass. The earlier body slot lags.
        x = start.word(JUNK + 5)
        for delta in (-1, 0):
            p = fork(start)
            p.put(PLAYER + 5, x + delta, 2)
            facing = 0 if delta < 0 else 64
            for step in (1, 2):
                _enemy_pass(p, n + step)
                self.assertEqual(p.byte(BODY + 17), 2 if step == 1 else facing | 2)
                self.assertEqual((p.byte(JUNK + 17), p.byte(CENTER + 17)), (facing, facing))
                self.assertEqual(_bytes(p, (TOP, FIRST, SECOND, LIMB_A, LIMB_B, LOW), 17), (facing | 1,) * 6)
            self.assertEqual(p.word(JUNK + 26), 0xFF74 if delta < 0 else 140)

    def _shoot(self, p, shot):
        hits = []
        self.assertEqual((p.byte(SHOT), p.byte(CENTER + 39)), (0, 30))
        for n in range(shot.launch, shot.impact + 2):
            def observe(pc):
                if pc == 0x08DAD4:
                    hits.append((n, *_debit(p), point(p, p.x), point(p, p.d)))
            with patch.object(p, "trace", Watch(observe)):
                visit(p, n, FIRE if n == shot.launch else 0)
            if n == shot.launch:
                self.assertEqual((p.word(SHOT + 10), p.word(SHOT + 32), p.byte(SHOT + 17)), (0, 0xB5DA, 0x44))
                if n == 2554:
                    self._boundaries(p)
            if n == shot.impact:
                numeric = shot.receiver == CENTER
                self.assertEqual((p.byte(SHOT + 1), p.byte(SHOT + 48)), (8 if numeric else 4, 1))
                self.assertEqual((p.byte(CENTER + 39), p.byte(BODY + 39)), (155 if numeric else 30, 36))
        row = (0x06F4C8, 3) if numeric else (0x06F456, 128)
        self.assertEqual(hits, [(shot.impact, shot.receiver, SHOT, *row, shot.projectile, shot.anchor)])
        self.assertEqual((p.word(SHOT), p.byte(SHOT + 48)), (0 if numeric else 0x201, 2))
        self.assertEqual((p.byte(CENTER + 39), p.byte(BODY + 39)), (27 if numeric else 30, 36))

    def _boundaries(self, start):
        # The live #62 pellet is already allocated. For each branch, move it
        # relative to the stationary assembly before a single enemy scan.
        self.assertEqual([point(start, s) for s in SCANS], [(3022, 444)] * 4)
        for x, y, receiver in (
                (-19, -15, CENTER), (-4, -15, CENTER), (-19, 13, CENTER), (-4, 13, CENTER),
                (-20, -15, None), (-19, 14, None), (-19, -16, TOP), (-4, -16, TOP),
                (-3, -15, BODY), (0, -13, BODY), (-4, 14, LOW), (-4, 43, LOW), (-4, 44, None),
                (22, 6, None), (-25, 14, None)):
            self._priority(start, [(x, y)], [receiver])
        for gates, receiver in (([], BODY), ([BODY], TOP), ([BODY, TOP], CENTER)):
            self._priority(start, [(0, -16)], [receiver], gates)
        # The shifted anchor will be inside during this visit. The
        # weapon check still reads the previous display byte at +$0E.
        for x, y, hidden in ((-23, -17, TOP), (-4, -15, CENTER), (-4, 14, LOW)):
            self._priority(start, [(x, y)], [hidden])
            self._priority(start, [(x, y)], [None], hidden=hidden)
        self._priority(start, [(-4, 13)], [LOW], [CENTER])
        self._priority(start, [(-4, 13)], [None], [SHOT])
        self._priority(start, [(-4, -15), (-4, -16)], [CENTER, TOP])
        self._priority(start, [(0, -16)] * 4, [BODY, TOP, CENTER, None])
        self._priority(start, [(0, -16), (-4, -16), (-4, -15), (-4, 14)], SCANS)

    def _priority(self, start, offsets, results, gates=(), hidden=None):
        p = fork(start)
        for i, (x, y) in enumerate(offsets):
            slot = SHOT + 64 * i
            if i:
                for j in range(64):
                    p.put(slot + j, start.byte(SHOT + j))
            p.put(slot + 5, 3022 + x, 2)
            p.put(slot + 8, 444 + y, 2)
        for s in gates:
            p.put(s + 48, 1)
        if hidden is not None:
            p.put(hidden + 14, 0)
        scans, touches, hits = [], [], []

        def inspect(pc):
            if pc == 0x08D79A:
                scans.append(p.d)
            if pc == 0x08D752:
                touches.append(p.d)
            if pc == 0x08DAD4:
                hits.append(_debit(p))

        with patch.object(p, "trace", Watch(inspect)):
            _enemy_pass(p, 2555)
        self.assertEqual((scans, touches), (SCANS, CONTACTS))
        if hidden is not None:
            self.assertEqual(p.byte(hidden + 14), 0x81)
        wanted = [(s, SHOT + 64 * results.index(s), *((0x06F4C8, 3) if s == CENTER else (0x06F456, 128)))
                  for s in SCANS if s in results]
        self.assertEqual(hits, wanted, (offsets, gates))
        self.assertEqual(p.byte(CENTER + 39), 155 if CENTER in results else 30)
        for i, result in enumerate(results):
            slot = SHOT + 64 * i
            self.assertEqual(p.byte(slot + 1), 2 if result is None else 8 if result == CENTER else 4)
            self.assertEqual(p.byte(slot + 48), int(result is not None or slot in gates))


if __name__ == "__main__":
    unittest.main()
