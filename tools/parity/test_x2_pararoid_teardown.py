"""X2 USA B96/B98. Timed player shots, delayed disassembly and the final display queues.

The two main runs reduce center HP and saved parasite HP just before the
corresponding launches. All movement, contact, release, remaining HP updates
and display requests then come from the original routines.
"""
import os
from pathlib import Path
import sys
import unittest
from unittest.mock import patch

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
from test_x2_pararoid_receivers import (ATTACKS, BODY, CENTER, FIRE, FIRST, JUMP, JUNK, LIMB_A, LIMB_B,
                                        LOW, PARTS, PLAYER, SECOND, SHOT, START, TOP, Watch, _clock,
                                        approach, begin, fork, point, visit)


FALLS = {LIMB_A: 1, LIMB_B: 1, FIRST: 60, SECOND: 60, TOP: 90}
QUEUE = {0x00D8BC: 0x0740, 0x00D8E6: 0x07C0, 0x00D8FB: 0x0800}


def _live(p, n, held=0):
    """Same input and scheduler as the approach, allowing camera motion after landing."""
    _clock(p, n)
    old = p.word(PLAYER + 0x36)
    p.put(0xA8, held, 2)
    p.run(0x00E52E)
    if (p.word(PLAYER + 0x36), p.word(PLAYER + 0x3A)) != (held, held & ~old):
        raise ValueError(f"Unexpected held or rising pad bits on {n}")
    p.run(0x00CE73, limit=90000)
    if (p.pc, p.d, p.s, p.db) != (0x00CF4E, 0, 0x1FF, 6):
        raise ValueError(f"Incomplete scheduler pass on {n}")


class Observation:
    def __init__(self, p):
        self.p = p
        self.hits = []
        self.queues = []
        self.scans = []
        self.touches = []
        self.effects = []
        self.retired = []
        self.release = False

    def sample(self, pc):
        p = self.p
        if pc in QUEUE:
            if (p.a, p.m, p.ix, p.db) != (p.d, 16, 8, 6):
                raise ValueError(f"Unexpected queue registers at {pc:06X}")
            self.queues.append((QUEUE[pc], p.x, p.d))
        elif pc == 0x01C918:
            self.release = True
        elif pc == 0x08DAD4:
            self.hits.append((p.d, p.x, point(p, p.x), p.byte(p.d + 39), 0x06F3A4 + p.y, p.byte(0x06F3A4 + p.y)))
        elif pc == 0x08D79A:
            self.scans.append(p.d)
        elif pc == 0x08D752:
            self.touches.append(p.d)
        elif pc == 0x08E0C9 and p.d == BODY:
            self.effects.append((p.x, p.word(0), p.word(2), p.word(4)))
        elif pc == 0x00DB5C:
            self.retired.append(p.d)

    def run(self, n, held=0):
        with patch.object(self.p, "trace", Watch(self.sample)):
            _live(self.p, n, held)
        for base, off, slot in self.queues:
            if self.p.word(base + off) != slot:
                raise ValueError(f"Missing display request for {slot:04X} on {n}")
        return self

    def group(self, base, slots):
        return [d for q, _, d in self.queues if q == base and d in slots]


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Requires the approved X2 USA image")
class PararoidTeardown(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")

    def test_first_landing_gate_and_blink(self):
        self._play(62, 180, 3037, (2999, 426), 179, 0x1838)

    def test_second_landing_gate_and_blink(self):
        self._play(118, 183, 2806, (4011, 1962), 172, 0x1818)

    def _play(self, marker, delay, launch, anchor, final, effect):
        p = begin(self.image, marker)
        first = ATTACKS[marker][1]
        self.assertEqual(first.receiver, CENTER)
        for n in range(START, first.launch):
            visit(p, n, approach(marker, n))
        self.assertEqual((p.byte(CENTER + 39), p.byte(CENTER + 40), p.byte(BODY + 39)), (30, 3, 36))
        p.put(CENTER + 39, 3)
        gate = first.impact + delay
        free = gate + 131
        alarms = []
        for n in range(first.launch, free + final + 23):
            age, step, defeat = n - first.impact, n - gate, n - free
            if age == 227:
                self._wrap(p, marker, first.impact)
            if n == launch:
                self.assertEqual(p.byte(0x7FCDB7), 36)
                self._saved_hp(p, launch, free)
                p.put(0x7FCDB7, 1)
            obs = Observation(p).run(n, FIRE if n in (first.launch, launch) else 0)
            hits = []
            if age == 0:
                hits = [(CENTER, SHOT, first.projectile, 3, 0x06F4C8, 3)]
                self.assertEqual((p.byte(CENTER + 39), p.byte(JUNK + 57)), (128, 1))
                self.assertEqual(p.byte(SHOT + 1), 6)
                self.assertEqual(obs.scans, [BODY, TOP, CENTER])
                self.assertEqual(obs.touches, [BODY, TOP, LIMB_A, LIMB_A, CENTER])
            if defeat == 0:
                xy = (3003, 428) if marker == 62 else (4015, 1964)
                hits = [(BODY, SHOT, xy, 1, 0x06F4A2, 3)]
                self.assertEqual((p.word(BODY + 32), p.byte(BODY + 40), p.byte(SHOT + 1)), (0xC320, 2, 6))
            self.assertEqual(obs.release, defeat == 0, n)
            self.assertEqual(obs.hits, hits, n)
            if age >= 0:
                self._pieces(p, obs, step, age, anchor)
            if defeat < 0:
                self.assertEqual(obs.group(0x800, [BODY]), [BODY])
                self.assertEqual((p.byte(BODY + 39), p.byte(BODY + 51)), (36, max(age, 0) & 255))
                if step == 130:
                    self.assertEqual((p.word(BODY + 2), p.byte(BODY + 57)), (14, 0))
            else:
                self._blink(p, obs, defeat, anchor, final, effect)
                if obs.effects:
                    alarms.append(defeat)
        self.assertEqual(alarms, list(range(final % 16, final + 1, 16)))

    def _pieces(self, p, obs, step, age, anchor):
        # Step zero is the successful 1|2 gate. These gates occur at different ages.
        if 0 < age and step <= 258:
            self.assertEqual((p.byte(CENTER + 39), p.byte(JUNK + 57)), (0, 1))
            expected = ([BODY] if age == 256 or step == 131 else []) + [CENTER]
            self.assertEqual(obs.scans, expected, step)
            self.assertEqual(obs.touches, expected, step)
        self.assertEqual(p.word(JUNK), 0x201 if step < 0 else 0x401 if step < 258 else 0)
        if step in (1, 60, 90, 91, 130, 131, 257, 258):
            self.assertEqual(p.byte(JUNK + 24), {1: 59, 60: 30, 90: 0, 91: 39, 130: 128,
                                                131: 127, 257: 1, 258: 0}[step])
        if 0 <= step <= 311:
            self.assertEqual(p.word(0x1E60), anchor[1] - 140)
        for s in (CENTER, LOW):
            self.assertEqual(p.word(s), 0x201 if step < 258 else 0x401 if step == 258 else 0)
            if step <= 259:
                self.assertEqual(point(p, s), point(p, JUNK))
            self.assertEqual(s in obs.retired, step == 259)
            # The stale flag after retirement is insufficient to prove a new queue write.
            self.assertEqual(p.byte(s + 14), 0x81)
        self.assertEqual(JUNK in obs.retired, step == 258)
        if 90 <= step <= 258:
            self.assertEqual(p.byte(LOW + 2), 12)
        if 130 <= step <= 259:
            self.assertEqual((p.byte(CENTER + 23), p.byte(LOW + 23)), (0, 0x8F))
        wanted = set((CENTER, LOW)) if step <= 259 else set()
        for s, request in FALLS.items():
            elapsed = step - request + 1
            self.assertEqual(p.word(s), 0x201 if elapsed <= 0 else 0x401 if elapsed <= 36 else 0)
            if elapsed <= 0:
                wanted.add(s)
            elif elapsed <= 37:
                y = 120 + elapsed * (elapsed + 1) // 8
                self.assertEqual(p.word(s + 8) - p.word(0x1E60), y, (step, s))
                self.assertEqual(p.byte(s + 55), 1)
                self.assertEqual(s in obs.retired, elapsed == 37)
                if y < 240 and p.byte(0x09CC) & 1 == 0:
                    wanted.add(s)
        self.assertEqual(obs.group(0x7C0, PARTS), [s for s in PARTS if s in wanted], step)

    def _wrap(self, start, marker, impact):
        # The attached body gate is an incremented byte. Time a real pellet to its rollover.
        for delta in (-3, 0, 3):
            p = fork(start)
            launch = 256 - (17 if marker == 62 else 15) + delta
            for age in range(227, 258):
                held = JUMP if launch - 4 <= age < launch else FIRE if age == launch else 0
                if age < 255:
                    _live(p, impact + age, held)
                    continue
                obs = Observation(p).run(impact + age, held)
                self.assertEqual(p.byte(BODY + 51), age & 255)
                self.assertEqual(BODY in obs.scans, age == 256)
                self.assertEqual((p.word(BODY + 32), p.byte(BODY + 40)), (0xC33E, 0))
                if delta == 0 and age == 255:
                    self.assertEqual(point(p, SHOT), (3006, 411) if marker == 62 else (4018, 1946))
                    self.assertEqual(point(p, BODY), (2999, 406) if marker == 62 else (4011, 1942))
                xy = (3012, 411) if marker == 62 else (4024, 1946)
                hit = delta == 0 and age == 256
                self.assertEqual(obs.hits, [(BODY, SHOT, xy, 36, 0x06F456, 128)] if hit else [])
                self.assertEqual((p.byte(BODY + 39), p.byte(SHOT + 1)), (36, 4 if hit else 2))

    def _saved_hp(self, start, launch, free):
        # Identical timing, but preserve 36 HP or make the restored amount equal to one hit.
        for hp in (36, 3):
            p = fork(start)
            if hp != 36:
                p.put(0x7FCDB7, hp)
            for n in range(launch, free):
                _live(p, n, FIRE if n == launch else 0)
            self.assertEqual((p.byte(BODY + 39), p.word(BODY + 2)), (36, 14))
            obs = Observation(p).run(free)
            self.assertEqual(len(obs.hits), 1)
            self.assertEqual(obs.hits[0][3:], (hp, 0x06F4A2, 3))
            self.assertEqual((p.byte(BODY + 1), p.byte(BODY + 39)), (4, 128) if hp == 3 else (2, 161))
            self.assertEqual(p.byte(SHOT + 1), 6 if hp == 3 else 8)

    def _blink(self, p, obs, age, anchor, final, effect):
        tick = p.byte(0x09CC)
        blink = age == 0 or age < 180 and tick & 1 == 0
        self.assertEqual(obs.group(0x740, [BODY]), [BODY] if blink else [], age)
        if age < 180:
            self.assertEqual(point(p, BODY), anchor)
            self.assertEqual((p.word(BODY), p.byte(BODY + 2)), (0x401, 0 if age == 0 else 2))
            self.assertEqual((p.byte(BODY + 39), p.byte(BODY + 48), p.byte(BODY + 23)), (128, 0, 0xB2))
            self.assertEqual(p.byte(BODY + 44), 180 - age if age else 0)
            self.assertEqual(p.byte(BODY + 14), 129 if blink else 1)
        else:
            self.assertEqual((p.word(BODY), p.word(BODY + 14)), (0, 0))
        self.assertEqual(BODY in obs.retired, age == 180)
        if age == 180:
            self.assertEqual((p.word(0x1522), point(p, 0x1518)), (0x0202, anchor))
            self.assertEqual((obs.scans, obs.touches), ([BODY], [BODY]))
        gate = 0 < age <= 180 and tick & 15 == 0
        self.assertEqual(len(obs.effects), int(gate))
        if gate:
            slot, x, y, args = obs.effects[0]
            self.assertEqual((x, y, args), (anchor[0] - 4, anchor[1], 0x508))
            self.assertEqual((p.word(slot + 10), point(p, slot)), (0x502, (x, y)))
            if age == final:
                self.assertEqual(slot, effect)
        if age >= final:
            self.assertEqual(obs.group(0x740, [effect]), [effect] if age < final + 22 else [])
            self.assertEqual(effect in obs.retired, age == final + 22)
            self.assertEqual(p.word(effect), 0x101 if age < final + 22 else 0)


if __name__ == "__main__":
    unittest.main()
