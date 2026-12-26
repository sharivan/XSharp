"""X2 USA Overdrive Rocket probes."""

import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
from native_probe import Probe


def span(cpu, start, size):
    return bytes(cpu.byte(start + i) for i in range(size))


D = 0x0D18


def rocket(image):
    p = Probe(image, d=D, db=6)
    p.put(D, 1)
    p.put(D + 10, 0x3E)
    p.put(0x1FAD, 7)
    for addr, value in ((D + 5, 7424), (D + 8, 5040), (0x9DD, 7784), (0x9E0, 4972),
                        (0x1E5D, 7680), (0x1E60, 4864), (0x09D6, 0x1234)):
        p.put(addr, value, 2)
    return p


def update(p, tick):
    p.put(0x9CC, tick)
    p.put(0x9D3, 0)
    p.run(0xD211, limit=4000)


def rocket_whiten_samples(image, first_tick=1):
    """Enter the white transition at the observed post-braking position."""
    p = rocket(image)
    p.put(D + 1, 2)
    p.put(D + 2, 8)
    p.put(D + 5, 7808, 2)
    p.put(D + 7, 2686 * 256 + 208, 3)
    p.put(D + 28, 0x0400, 2)
    p.put(0x9DD, 7822, 2)
    p.put(0x1E5D, 7679, 2)
    rows = []
    for i in range(64):
        tick = (first_tick + i) & 255
        old = p.word(0x9D6)
        update(p, tick)
        rows.append(dict(visit=i + 1, tick=tick, before=old, seed=p.word(0x9D6),
                         draws=p.trace.count(0x08CB42), effect=p.trace.count(0xDA97),
                         gate=p.trace.count(0x08E10B), command=p.byte(0x9A2) if p.byte(0x9D3) else 0,
                         white=p.byte(0xCB), step=p.byte(D + 3), transfer=int(0x01CC79 in p.trace),
                         playerX=p.word(0x9DD), playerY=p.word(0x9E0), cameraX=p.word(0x1E5D),
                         cameraY=p.word(0x1E60), background=p.word(0xBF)))
    return rows


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class X2Bank01Rocket(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")

    def probe(self, d=0, **registers):
        return Probe(self.image, db=6, d=d, **registers)

    def test_cc61_every_counted_white_visit_runs_the_explosion_gate(self):
        for first in (1, 0, 254):
            rows = rocket_whiten_samples(self.image, first_tick=first)
            self.assertEqual(len(rows), 64)
            seed = 0x1234
            for r in rows:
                v, tick = r["visit"], r["tick"]
                self.assertEqual((r["gate"], r["white"], r["step"]),
                                 (v >= 3, max(0, (v - 2) // 2), 2 if v == 1 else 6 if v == 64 else 4))
                cue = v >= 3 and tick % 16 == 0
                effect = v >= 3 and tick % 4 == 0
                self.assertEqual((r["draws"], r["effect"], r["before"]), (2 * effect + cue, effect, seed))
                command = 0
                for j in range(2 * effect + cue):
                    high = (3 * seed >> 8) & 255
                    seed = high << 8 | (high + seed) & 255
                    if cue and not j:
                        command = (0x23, 0x26)[seed & 1]
                self.assertEqual((r["command"], r["seed"]), (command, seed))
                self.assertEqual((r["transfer"], r["background"]), (v == 64, -8 * v & 0xFFFF))
                self.assertEqual((r["playerX"], r["playerY"], r["cameraX"], r["cameraY"]),
                                 (6127, 96, 5984, 0) if v == 64 else (7822, 4972, 7679, 4864))
            if first == 1:
                self.assertEqual((sum(r["effect"] for r in rows), sum(bool(r["command"]) for r in rows)),
                                 (16, 4))
                self.assertEqual((sum(r["draws"] for r in rows), seed), (36, 0xC6AB))

    def prepare(self):
        p = rocket(self.image)
        p.put(0x9DD, 7423, 2)
        update(p, 0)
        self.assertEqual((p.word(D + 5), p.word(D + 8), p.byte(D + 2)), (7424, 5040, 0))
        p.put(0x9DD, 7424, 2)
        update(p, 1)
        self.assertEqual((p.word(D + 5), p.word(D + 8), p.byte(D + 2), p.byte(D + 51)), (7808, 4992, 2, 33))
        self.assertEqual((p.word(0x1E70), p.byte(0x1E99), p.byte(0x1EAA)), (7680, 10, 10))
        self.assertEqual((p.word(D + 0x12), p.word(D + 0x14), p.byte(D + 0x27)), (0x580, 0x1F0, 127))
        for i in range(1, 34):
            update(p, i)
            self.assertEqual((p.byte(D + 1), p.byte(D + 2)), (2, 0) if i == 33 else (0, 2))
            self.assertEqual((p.byte(D + 51), p.word(0x1F42)), (33 - i, D))
        return p

    def board(self, p, x, y):
        # An explicit descriptor with center Y -16 and half extents (8,8).
        # This tests the native two-pass correction independent of player pose selection.
        p.put(0x09F8, 0xE647, 2)
        p.put(0x09FF, 16)
        p.put(0x09E0, y, 2)
        p.put(0x09DD, x, 2)
        p.put(0x09FA, x, 2)
        update(p, 35)

    def test_cb41_distinguishes_contacts_and_uses_corrected_x_for_facing(self):
        p = self.prepare()
        for x in (7680, 7681):
            p.put(0x09DD, x, 2)
            update(p, 1)
            self.assertEqual(p.word(0x1E6E), 0 if x == 7680 else 7680)
        self.board(p, 7808, 4892)
        self.assertEqual((p.byte(D + 44), p.byte(D + 52), p.byte(D + 2)), (1, 0, 0))
        self.assertIn(0x08CD2E, p.trace)
        for x, moved in ((7784, 7784), (7808, 7802), (7825, 7831), (7833, 7833)):
            p = self.prepare()
            self.board(p, x, 4995)
            self.assertEqual((p.byte(D + 44), p.byte(D + 52), p.byte(D + 2)), (1, 1, 2))
            self.assertEqual((p.word(0x09DD), p.byte(0x0A41)), (moved, 64 if moved < 7808 else 0))
            self.assertEqual((p.byte(D + 51), p.byte(0x1E8A), p.byte(0x0A7B)), (120, 120, 0x9E))
            self.assertEqual(p.trace.count(0x08D651), 2)
            self.assertEqual(p.trace.count(0x08CC7F), 2)
            self.assertLess(p.trace.index(0x01CB3D), p.trace.index(0x01CB41))

    def test_cb41_lethal_receiver_result_restores_health_and_retains_the_platform(self):
        for hp in (1, 127):
            p = self.prepare()
            p.put(D + 0x27, hp)
            p.put(0x10D8, 1)
            p.put(0x10D9, 2)
            p.put(0x10E2, 2)
            p.put(0x10DD, 7808, 2)
            p.put(0x10E0, 4932, 2)
            p.put(0x10F8, 0xB5EA, 2)
            update(p, 1)
            self.assertEqual((p.byte(D + 1), p.word(D + 32)), (2, 0xD4F1))
            self.assertEqual((p.byte(D + 0x27), p.byte(0x10D9)), (127, 6) if hp == 1 else (245, 8))
            self.assertEqual(0x01CB4C in p.trace, hp == 1)

    def test_cbad_launch_flight_current_contact_transfer_and_cleanup(self):
        p = self.prepare()
        self.board(p, 7784, 4995)
        requests = []
        for i in range(1, 121):
            update(p, i)
            if p.byte(0x9D3):
                requests.append((i, p.byte(0x9A2)))
            self.assertEqual((p.byte(D + 51), p.byte(D + 2)), (120 - i, 2 if i < 120 else 4))
        self.assertEqual(requests, [(i, 0x78) for i in range(8, 120, 16)] + [(120, 0x79)])
        self.assertEqual((p.word(D + 26), p.word(D + 28), p.word(D + 30), p.byte(0x0A7B)), (0, 0, 16, 0xC0))

        checkpoints = {1: (4, 4991, 240, 16), 144: (4, 4339, 128, 2304),
                       145: (6, 4330, 112, 2304), 146: (6, 4321, 128, 2288),
                       225: (6, 3812, 240, 1024), 226: (6, 3809, 0, 1024),
                       510: (6, 2690, 192, 1024), 511: (8, 2686, 208, 1024)}
        for i in range(1, 512):
            update(p, i)
            if i in checkpoints:
                self.assertEqual((p.byte(D + 2), p.word(D + 8), p.byte(D + 7), p.word(D + 28)), checkpoints[i])
            self.assertEqual((p.word(0x09E0), p.byte(D + 44)), (p.word(D + 8) + 3, 1))
            self.assertEqual((0x08DFA9 in p.trace, 0x08E10B in p.trace), (i % 32 == 0, i >= 146))
            self.assertEqual(p.word(0xBF), -8 * i & 0xFFFF)

        for i in range(1, 65):
            update(p, i)
            self.assertEqual(0x00E26D in p.trace, i != 64)
        self.assertLess(p.trace.index(0x018011), p.trace.index(0x00B1A8))
        self.assertLess(p.trace.index(0x00B1A8), p.trace.index(0x01CD10))
        self.assertEqual((p.word(0x9DD), p.word(0x9E0), p.word(0x1E5D), p.word(0x1E60)), (6088, 96, 5984, 0))
        self.assertEqual(tuple(p.word(a) for a in (0x1E6E, 0x1E70, 0x1E78, 0x1E7E)), (6048, 7680, 0, 792))
        self.assertEqual((p.byte(0x1FB4), p.byte(0x1F1A), p.byte(D + 53)), (1, 2, 64))
        for y in (767, 768):
            p.put(0x9E0, y, 2)
            update(p, 0)
            self.assertEqual((p.byte(D + 3), p.byte(0xCB)), (6 if y == 767 else 8, 31))
            self.assertNotIn(0x08E10B, p.trace)
        for level in range(30, -1, -1):
            update(p, 0)
            self.assertEqual(span(p, 0xCB, 3), bytes([level]) * 3)
            self.assertEqual(p.byte(D + 1), 2 if level else 4)
        self.assertEqual((p.byte(0xCA), p.byte(0x1E98), p.byte(0x1EAA)), (0, 1, 0))
        update(p, 0)
        self.assertIn(0x01CD0C, p.trace)
        self.assertEqual(span(p, D, 4), bytes(4))

    def test_cbda_latched_boarding_without_the_current_contact_does_not_carry(self):
        p = self.prepare()
        self.board(p, 7784, 4995)
        p.put(0x09FF, 0)
        for i in range(121):
            update(p, 1)
        self.assertEqual((p.byte(D + 52), p.byte(D + 44), p.byte(D + 2)), (1, 0, 4))
        self.assertEqual((p.word(D + 8), p.word(0x09E0)), (4991, 4995))
        self.assertNotIn(0x08CD2E, p.trace)


if __name__ == "__main__":
    unittest.main()
