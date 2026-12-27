"""Sole Solar ($1A) in stage 02 with a real weather switch and applied light."""

import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
from test_x2_croaker_weather import (
    BODY, DEVICE, SCENE, SMALL, Watch, admit_weapon, advance, aim, clear, fork, markers, place, point, stage,
)
from test_x2_bank02_actors import placements


def solar(image):
    events = placements.decode_directory(image, placements.DIRECTORIES["X2"])[2][2]
    return [e for e in events if e.kind == 3 and e.selector == 0x1A]


FIELDS = "visit candidate region light phase y frame marker charge strength command".split()
PHASES = {
    0x0000: 0, 0x0002: 1, 0x0202: 2, 0x0402: 3, 0x0004: 4, 0x0204: 5,
    0x0006: 6, 0x0008: 6, 0x0206: 7, 0x0406: 8, 0x0208: 9, 0x0408: 10,
    0x0608: 11, 0x0808: 12, 0x000A: 13, 0x020A: 14, 0x040A: 15,
}


def switch(image):
    """Weather owner and switch at count 0. Leave its request queue and countdown intact."""
    p = stage(image)
    _, controller, lever = markers(image)
    aim(p, lever.x, lever.y, 695, 854, 0x0D37)
    place(p, SMALL, controller)
    place(p, DEVICE, lever)
    for tick in range(20):
        if tick == 2:
            admit_weapon(p, True)
        trace, _ = advance(p, tick)
        if tick == 2 and 0x07FD27 not in trace:
            raise AssertionError("Crystal hit did not enqueue a weather change")
    return p


def admit(p, event, x, y):
    """Place at a real marker. Stationary player and camera are controlled inputs."""
    aim(p, event.x, event.y, x, y, p.word(0x09D6))
    for address, value in ((0x09F8, 0xA153), (0x09D8, 0x0201), (0x09FA, x), (0x09FC, y)):
        p.put(address, value, 2)
    p.put(0x09FF, 16)
    p.put(0x09E9, 64)
    place(p, BODY, event)


def tick(p, t, origin, setups=None):
    before = p.word(SCENE)
    commands, choices, rates = [], [], []

    def watch(pc):
        if pc == 0x00851E and p.d == BODY:
            commands.append(p.a & 255)
        if pc == 0x07FF37:
            choices.append((p.a & 255, p.x))
        if setups is not None and pc == 0x03EACB and p.d in (0x1838, 0x1858):
            setups.append((t, p.d, p.a & 255, p.word(p.d+10), p.word(p.d+2)))
        if pc == 0x07AFF9:
            rates.append((p.db, p.x, p.byte((p.db << 16) + 0xC533 + p.x),
                          p.a & 255, p.m, p.ix))

    p.trace = Watch(watch)
    trace, _ = advance(p, t+origin)
    p.trace = trace
    (choice,) = choices
    if len(commands) > 1 or len(rates) > 1:
        raise AssertionError("Unexpected repeated request")
    return ([t, *choice, before, PHASES[p.word(BODY+2)], p.word(BODY+8), p.byte(BODY+23) & 127,
             p.byte(BODY+15) & 1, p.byte(BODY+60), p.byte(BODY+31), commands[0] if commands else 0],
            rates[0] if rates else None)


def run_light(p, event):
    admit(p, event, event.x+48, event.y-64)
    rows, rates, states, changes, setups = [], {}, {}, [], []
    for t in range(341):
        row, rate = tick(p, t, 20, setups)
        if t:
            rows.append(row)
        if rate is not None:
            rates[t] = rate
        if row[3] != p.word(SCENE):
            changes.append((t, p.word(SCENE)))
        if t in (0, 1, 2, 16, 17, 18, 81, 118, 141, 142, 143, 202, 203, 204, 274,
                 277, 278, 279, 304, 305, 325, 326, 338, 339):
            states[t] = fork(p)
    return rows, rates, states, changes, setups


def solar_light_samples(image):
    p = switch(image)
    return {e.x: run_light(fork(p), e) for e in solar(image)[:2]}

@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class SolarLightTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")

    def test_the_seven_markers_and_the_two_darkness_thresholds(self):
        events = solar(self.image)
        self.assertEqual([(e.address, e.x, e.y, e.parameter) for e in events], [
            (0x29DB1C, 904, 952, 2), (0x29DB24, 1032, 904, 0), (0x29DB3A, 1224, 952, 0),
            (0x29DB5F, 1304, 952, 0), (0x29DD4D, 4608, 424, 2), (0x29DD5C, 4744, 432, 0),
            (0x29DD6C, 4912, 392, 2)])
        base = stage(self.image)
        for e in events:
            p = fork(base)
            admit(p, e, e.x, e.y-64)
            for t in (0, 1):
                clear(p, t)
                p.run(0x00D1C1)
            self.assertEqual((p.word(BODY+2), p.word(BODY+51)), (2, SMALL))
            self.assertEqual((p.byte(BODY+39), p.word(BODY+32), p.word(BODY+55)), (8, 0xC525, e.y))
            self.assertEqual((point(p, SMALL), p.word(SMALL+10)), ((e.x, e.y+32), 0x0910))
            for light, dx in ((0, -128), (0, -127), (0, 127), (0, 128), (1, 0), (2, 0), (3, 0)):
                q = fork(p)
                q.put(0x09DD, e.x+dx, 2)
                q.put(SCENE, light)
                clear(q, 2)
                q.run(0x00D1C1)
                awake = abs(dx) < 128 and light < (3 if e.parameter else 2)
                self.assertEqual(q.word(BODY+2), 0x0202 if awake else 2)
                self.assertEqual(0x07AF1F in q.trace, awake)
                if awake:
                    self.assertEqual(bool(q.byte(BODY+17) & 64), dx >= 0)

    def test_applied_light_follows_crystal_switch_and_consumer_order(self):
        runs = solar_light_samples(self.image)
        for x, (rows, rates, s, changes, setups) in runs.items():
            with self.subTest(x=x):
                self.assertEqual(changes, [(1, 0), (118, 1), (202, 2)])
                self.assertEqual([r[3] for r in rows], [1] + [0]*117 + [1]*84 + [2]*138)
                self.assertEqual({tuple(r[1:3]) for r in rows}, {(2, 6)})
                self.assertEqual([r[4] for r in rows[:142]], [1]+[2]*15+[3]*64+[4]*61+[5])
                y = 952 if x == 904 else 904
                self.assertEqual([r[5] for r in rows[:81]], [y]*17 + list(range(y-1, y-65, -1)))
                self.assertEqual((s[1].word(BODY+51), s[141].word(BODY+53)), (0x1838, 0))
                self.assertEqual((s[142].word(BODY+53), s[142].word(0x1858+10)), (0x1858, 0x0010))
                self.assertEqual(setups[:2], [(1, 0x1838, 9, 0x0910, 0x0C0C),
                                              (142, 0x1858, 10, 0x0A10, 0x0C0C)])
                self.assertEqual([r[9] for r in rows], [0]*141+[1]*199)
                self.assertEqual((s[141].byte(BODY+15) & 128, rows[141][6]), (128, 7))
                self.assertEqual([r[8] for r in rows[141:202]], list(range(0, 181, 3)))
                self.assertEqual([rates[t] for t in range(143, 203)],
                                 [(6, 1, 3, n, 8, 16) for n in range(0, 180, 3)])
                route = s[202].trace
                path = (0x07AFE8, 0x07AFF9, 0x00D008, 0x07FC1E)
                self.assertEqual([pc for pc in route if pc in path], list(path))
        rows, rates, s, _, _ = runs[904]
        self.assertEqual(list(rates), list(range(143, 279)))
        self.assertEqual([rates[t] for t in range(203, 279)], [(6, 2, 1, n, 8, 16) for n in range(180, 256)])
        self.assertEqual([r[8] for r in rows[202:278]], list(range(181, 256))+[0])
        self.assertNotIn(0x07B2D2, s[278].trace)
        self.assertEqual((s[278].word(BODY+53), s[278].word(0x1858)), (0, 0))
        self.assertEqual((s[279].byte(BODY+59), s[279].byte(BODY+31)), (2, 1))
        self.assertEqual([(r[0], r[6]) for r in rows if r[7]], [(304, 16), (324, 16)])
        self.assertEqual([(r[0], r[10]) for r in rows if r[10]], [(305, 19), (325, 19)])
        self.assertEqual(s[305].byte(0x1358+10), 8)
        self.assertEqual(s[326].word(BODY+2), 0x0808)
        rows, rates, s, _, _ = runs[1032]
        self.assertEqual(list(rates), list(range(143, 203)))
        self.assertEqual([r[8] for r in rows[202:]], [180]*138)
        self.assertEqual([r[4] for r in rows[202:]], [13]+[14]*70+[15]*65+[1]*2)
        self.assertIn(0x07AFE3, s[203].trace)
        self.assertIn(0x07B1CD, s[204].trace)
        self.assertEqual((s[203].word(BODY+53), s[204].word(BODY+53)), (0x1858, 0))
        self.assertEqual([r[5] for r in rows[274:338]], list(range(841, 905)))
        self.assertFalse(any(r[-1] for r in rows))
        self.assertEqual(s[339].word(BODY+51), 0x1838)
        self._opening_controls(runs[904][2][141])

    def _opening_controls(self, prefix):
        # Freeze weather input at the opening marker. Only advance the actor pool.
        for light, rate, calls in ((0, 6, 43), (1, 3, 86), (2, 1, 256)):
            p = fork(prefix)
            p.put(SCENE, light)
            observed, budget = [], []

            def watch(pc):
                if pc == 0x07AFF9:
                    observed.append((p.db, p.x, p.byte(0x06C533+p.x), p.m, p.ix))
                if pc == 0x07B0FD:
                    budget.append((p.db, p.x, p.byte(0x06C52F+p.x), p.m, p.ix))

            p.trace = Watch(watch)
            for t in range(142, 144+calls):
                clear(p, t+20)
                p.run(0x00D1C1, limit=3000)
                if t == 142:
                    self.assertEqual((p.byte(BODY+31), p.word(BODY+53)), (light, 0x1858))
                if t == 142+calls:
                    self.assertEqual((p.word(BODY+2), p.byte(BODY+60)), (8, (calls*rate) & 255))
            self.assertEqual(observed, [(6, light, rate, 8, 16)]*calls)
            self.assertEqual(budget, [(6, light, 3-light, 8, 8)])
            self.assertEqual((p.word(BODY+2), p.byte(BODY+59)), (0x0208, 3-light))
        # Artificial high byte, stop before the out-of-domain ADC.
        p = fork(prefix)
        p.run(0x00D1C1, limit=3000)
        p.put(SCENE+1, 1)
        p.run(0x00D1C1, stop={0x07AFF9}, limit=3000)
        self.assertEqual((p.pc, p.x, p.m, p.ix), (0x07AFF9, 0x0101, 8, 16))
        self.assertIn(0x07B3CD, p.trace)


if __name__ == "__main__":
    unittest.main()
