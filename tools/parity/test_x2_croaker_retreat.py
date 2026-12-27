"""X2 USA Croaker Hopper departure, small particle slots and companion cleanup."""

import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
from native_probe import Probe, Z
from test_x2_croaker_weather import (
    BODY, CHILD, DEVICE, SCENE, SMALL, Watch, admit_weapon, advance, aim, clear, fork, markers,
    place, point, stage,
)
from test_x2_croaker_toss import ready
from test_x2_croaker_hop import coordinate, material, signed

SLOTS = tuple(range(0x1818, 0x1D18, 32))


def target(image, *, entry=20):
    p = stage(image)
    events, controller, switch = markers(image)
    e = events[1]
    boot = Probe(image, db=6, m=16, ix=8)
    boot.run(0x00809F, stop={0x0080A5})
    aim(p, e.x, e.y, 695, 854, boot.word(0x09D6))
    place(p, SMALL, controller)
    place(p, DEVICE, switch)
    for tick in range(entry):
        if tick == 2:
            admit_weapon(p, False)
        advance(p, tick)
    place(p, BODY, e)
    return p

BUDGETS = (39, 1, 0)
FIELDS = "tick body retreat child contacts orphan x y vy rng draws candidate free commands".split()


def measure(p, budget):
    for slot in SLOTS[1:40-budget]:
        p.put(slot, 0x0200, 2)
    rows, admission, requests, states = [], {}, {}, {}
    for t in range(20, 217):
        candidates, commands, attempts, particles = [], [], [], []

        def watch(pc):
            if pc == 0x07FF37:
                candidates.append((p.a & 255, p.x))
            if pc == 0x00851E and p.d in (BODY, CHILD):
                commands.append((p.d, p.a & 255))
            if pc == 0x07AB83:
                attempts.append((p.x, p.m, p.ix, bool(p.p & Z), p.word(0x09D6)))
            if pc == 0x07ABBB:
                particles.append((p.word(0x09D6), p.word(p.x+5)))
            if pc == 0x07ABD7:
                a = p.x
                particles.append((p.word(0x09D6), p.word(a+8), p.word(a), p.word(a+2),
                                  p.word(a+10), p.byte(a+17), p.word(a+26), p.word(a+28)))

        p.trace = Watch(watch)
        trace, _ = advance(p, t)
        if len(candidates) != 1 or candidates[0][1] != 6:
            raise AssertionError("Expected one weather decision with region 6")
        if attempts:
            admission[t] = attempts, particles
        if commands:
            requests[t] = commands
        child = p.byte(CHILD) and p.byte(CHILD+1) == 2
        rows.append([t, int(p.byte(BODY+1) == 2), p.byte(BODY+52), int(child),
                     int(0x07AC3D in trace), int(child and p.byte(CHILD+2) == 6),
                     coordinate(p, CHILD, 5) if child else -1, coordinate(p, CHILD, 8) if child else -1,
                     -signed(p.word(CHILD+28)) if child else -1, p.word(0x09D6),
                     trace.count(0x08CB42), candidates[0][0], sum(not p.word(s) for s in SLOTS), len(commands)])
        if t in (20, 21, 22, 23, 24, 25, 48, 49, 56, 200, 202, 203, 204, 213, 214, 215, 216):
            q = fork(p)
            q.trace = trace
            states[t] = q
    return rows, (states, admission, requests)


def retreat_samples(image):
    base = target(image)
    samples, details = {}, {}
    for budget in BUDGETS:
        samples[budget], details[budget] = measure(fork(base), budget)
    return samples, details


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class CroakerRetreatTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")

    def test_switched_retreat_release_and_uninterrupted_random_order(self):
        samples, details = retreat_samples(self.image)
        for budget, rows in samples.items():
            with self.subTest(budget=budget):
                states, admission, requests = details[budget]
                self.assertEqual([states[t].byte(SCENE) for t in (20, 21, 22)], [1, 0, 0])
                self.assertEqual([states[t].byte(BODY+2) for t in (20, 21, 22, 23)], [0, 2, 14, 14])
                self.assertEqual(states[23].word(BODY+32), 0xC4B1)
                self.assertEqual(states[23].byte(BODY+63), 1)
                self.assertEqual([states[t].byte(CHILD+60) for t in (21, 22, 23)], [255, 0, 0])
                self.assertEqual(list(admission), list(range(24, 201, 8)))
                accepted = [t for t, (_, particle) in admission.items() if particle]
                wanted = [] if not budget else list(range(24, 201, 8 if budget == 39 else 32))
                self.assertEqual(accepted, wanted)
                seed = Probe(self.image, db=6)
                seed.put(0x09D6, 0x4E0F, 2)  # Weather has advanced the reset seed twenty times.

                def next_word():
                    seed.run(0x08CB42)
                    return seed.word(0x09D6)

                for r in rows:
                    t = r[0]
                    self.assertEqual(r[1:6], [int(t < 203), 203-t if 23 <= t < 203 else 0,
                                              int(21 <= t <= 213), int(22 <= t <= 213), int(204 <= t <= 213)])
                    if r[3]:
                        i = max(0, t-203)
                        self.assertEqual(r[6:9], [656*256, 884*256 + 32*i*(i+1), 64*i])
                    else:
                        self.assertEqual(r[6:9], [-1]*3)
                    if t in admission:
                        attempts, particle = admission[t]
                        slot = 0x1818 + 32*(1 + ((t-24)//8) % 4) if budget == 39 else 0x1CF8
                        self.assertEqual(attempts, [(slot if particle else 0x1D18,
                                                    8, 16, bool(particle), seed.word(0x09D6))])
                        if particle:
                            x, y = next_word(), next_word()
                            self.assertEqual(particle, [(x, 648+(x & 15)), (y, 868+(y & 31), 1, 16, 0x1410,
                                                                          0x34, 0, 256)])
                    self.assertEqual(r[9:12], [next_word(), 3 if t in accepted else 1, 2])
                self.assertEqual(rows[-1][9], {39: 0x03A1, 1: 0x2A6D, 0: 0x1756}[budget])
                self.assertEqual(requests, {203: [(BODY, 0x23)], 215: [(CHILD, 0x23)]})
                self.assertEqual(rows[4][9], 0x2A55 if budget else 0x5A1D)
                self.check_terminal(states)
                if budget:
                    slot = SLOTS[1] if budget == 39 else SLOTS[-1]
                    self.check_particle(states, slot)
                else:
                    self.assertTrue(all(r[12] == 0 for r in rows))
                    self.assertIn(0x00DAAE, states[24].trace)
                    self.assertNotIn(0x08E0C9, states[203].trace)

    def check_particle(self, states, slot):
        first = states[24]
        self.assertEqual(point(first, slot), (661, 879))
        self.assertEqual([first.byte(slot+off) for off in (1, 2, 10, 11, 19)], [1, 16, 16, 0, 6])
        self.assertLess(first.trace.index(0x07ABD7), first.trace.index(0x07FF37))
        self.assertLess(first.trace.index(0x07FF37), first.trace.index(0x03EAC3))
        self.assertIn(0x03EBCF, states[25].trace)
        self.assertEqual(point(states[25], slot), (661, 878))
        self.assertEqual(point(states[48], slot), (661, 855))
        self.assertEqual(states[48].byte(slot+15), 128)
        self.assertEqual(states[49].word(slot), 0)
        self.assertIn(0x03EBC7, states[49].trace)
        self.assertEqual(states[56].word(slot), 257)

    def check_terminal(self, states):
        self.assertIn(0x07AB24, states[203].trace)
        self.assertIn(0x07A6B6, states[203].trace)
        self.assertIn(0x07AB58, states[203].trace)
        self.assertEqual(states[203].word(BODY), 1025)
        self.assertEqual(states[204].word(BODY), 0)
        self.assertLess(states[204].trace.index(0x07AB3A), states[204].trace.index(0x07AD6F))
        self.assertEqual(states[204].byte(CHILD+59), 0)
        self.assertEqual(states[204].word(CHILD+41), 4)
        self.assertEqual((states[213].word(CHILD+8), states[213].byte(CHILD+7)), (897, 192))
        self.assertEqual([material(states[204], x, y) for x in (640, 656) for y in (880, 896)], [0, 59]*2)
        self.assertIn(0x07AD9C, states[214].trace)
        self.assertEqual(states[214].byte(CHILD+57), 255)
        self.assertEqual(states[215].byte(CHILD+58), 255)
        self.assertEqual(states[216].word(CHILD), 0)
        # An aligned terminal clock still bypasses the nonterminal allocation path.
        p = fork(states[202])
        clear(p, 208)
        p.run(0x00D1C1, limit=16000)
        self.assertIn(0x07AB24, p.trace)
        self.assertNotIn(0x07AB75, p.trace)
        self.assertNotIn(0x08CB42, p.trace)
        # Loss of camera after the terminal request cancels the child without terrain or a second cue.
        p = fork(states[203])
        p.put(0x1E5D, 721, 2)
        for tick in (204, 205):
            clear(p, tick)
            p.run(0x00D1C1, limit=16000)
            self.assertNotIn(0x08E0F0, p.trace)
            if tick == 204:
                self.assertIn(0x07AD75, p.trace)
                self.assertNotIn(0x07AD91, p.trace)
                self.assertEqual((p.byte(CHILD+57), p.byte(CHILD+2)), (64, 4))
        self.assertEqual(p.word(CHILD), 0)

    def test_unpaired_departure_after_child_hits_material(self):
        p = ready(stage(self.image), markers(self.image)[0][2], 64)
        p.put(0x09C2, 0x7F0000, 3)
        for i in range(1024):
            p.put(0x7F0000+i, 64)
        p.put(SCENE, 0)
        for t in range(9, 13):
            clear(p, t)
            p.run(0x00D1C1, limit=8000)
        self.assertIn(0x07AB0F, p.trace)
        self.assertEqual((p.byte(BODY+52), p.word(BODY+55), p.byte(BODY+63), p.word(BODY+32)),
                         (180, 0, 0, 0xC4A7))
        for phase in range(8):
            q = fork(p)
            clear(q, phase)
            q.run(0x00D1C1, limit=8000)
            self.assertEqual(q.byte(BODY+52), 179)
            self.assertEqual(0x07AB7F in q.trace, phase == 0)


if __name__ == "__main__":
    unittest.main()
