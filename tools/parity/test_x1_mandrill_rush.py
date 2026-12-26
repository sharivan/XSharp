"""Spark Mandrill running punch from the stage 06 entrance, plus controlled contact edges."""
from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
from native_probe import Probe
from test_x1_boss_victory import B, _opening, _scan


def rush_trace(image, player_dx):
    """Start at the real first action scan. Fix the player's X and gate damage with $0C32."""
    p = deepcopy(_opening(image, 6)[0])
    p.put(0xBAD, p.word(B + 5) + player_dx, 2)
    p.put(0xC32, 1)
    rows = []
    for visit in range(430, 540):
        _scan(p, visit, stop=(0x88A362,))
        if p.pc not in (0x80D50F, 0x88A362):
            raise ValueError(f"Unexpected punch stop at {p.pc:06X}")
        rows.append(dict(visit=visit, x=p.word(B + 5), y=p.word(B + 8),
                         vx=(p.word(B + 26) ^ 32768) - 32768, sub=p.byte(B + 3),
                         cursor=p.word(B + 20), marker=p.byte(B + 15), timer=p.byte(B + 52),
                         contacts=p.byte(B + 43), probes=p.trace.count(0x8490A0),
                         stride=0x88A0D6 in p.trace, shake=0x84A311 in p.trace,
                         request=[p.byte(a) for a in (0x1E79, 0x1E82, 0x1E7E, 0x1E80, 0x1E84)],
                         fist=0x88A108 in p.trace or 0x88A12B in p.trace,
                         choose=p.pc == 0x88A362))
        if p.pc == 0x88A362:
            return rows
    raise ValueError("No new action selection in the punch fixture")


def _materials(image, right, values):
    """Place the 34, 50 and 56 probes in three distinct WRAM map cells."""
    p = Probe(image, d=B, db=0x86)
    x = 120 if right else 132
    p.put(B + 5, x, 2)
    p.put(B + 8, 96, 2)
    p.put(B + 22, 0x91)
    p.put(B + 17, 0 if right else 64)
    p.put(B + 26, 0xBEEF, 2)
    p.put(0xBAD, x if right else x - 1, 2)
    p.put(0xB92, 0x7F4000, 3)
    for i, (dx, value) in enumerate(zip((34, 50, 56), values, strict=True), 1):
        column = (x + (dx if right else -dx)) // 16
        p.put(0x7E2000 + 2 * (96 + column), i, 2)
        p.put(0x7F4000 + i, value)
    p.run(0x88A059)
    return p


def _punch(image, x, y, right):
    p = Probe(image, d=B, db=0x86)
    for off, v in ((5, 128), (8, 128), (17, 64 if right else 0), (14, 0x81),
                   (39, 128), (3, 6), (52, 5), (22, 0x91)):
        p.put(B + off, v)
    for a, v, w in ((0xBC8, 0xA552, 2), (0xBCF, 16, 1), (0xBAD, x, 2), (0xBB0, y, 2)):
        p.put(a, v, w)
    # A positive intersection is enough. Leave the damage path unexecuted.
    p.run(0x88A059, stop=(0x849D07, 0x88A12F))
    return p


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "Set XSHARP_TEST_ROM_X1 for X1 USA")
class RunningPunch(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X1")

    def test_natural_room_first_punch_and_same_x_stationary_control(self):
        for dx, impact, chosen in ((-56, 470, 532), (0, 460, 522)):
            rows = rush_trace(self.image, dx)
            self.assertEqual((rows[0]["probes"], rows[0]["sub"], rows[0]["vx"], rows[0]["cursor"]),
                             (3, 2, -1024, 0xDF92) if dx else (1, 4, 0, 0xDFB6))
            self.assertEqual([r["visit"] for r in rows if r["shake"]], [impact])
            self.assertEqual([r["visit"] for r in rows if r["choose"]], [chosen])
            self.assertEqual([r["visit"] for r in rows if r["stride"]], list(range(434, 471)) if dx else [])
            first = rows[impact - 430]
            self.assertEqual(first["request"], [30, 3, 1, 1, 0])
            self.assertEqual((first["x"], first["marker"], first["contacts"] & 3),
                             (7488, 128, 2) if dx else (7632, 1, 0))
            for row in rows:
                t = row["visit"]
                x = 7632 - 4 * max(0, min(t, 469) - 433) if dx else 7632
                self.assertEqual((row["x"], row["y"]), (x, 930))
                self.assertEqual(row["fist"], (431 if dx else 461) <= t <= impact + 30)
                if impact <= t < impact + 30:
                    self.assertEqual((row["sub"], row["timer"]), (6, impact + 30 - t))
                elif t >= impact + 30:
                    self.assertEqual((row["sub"], row["timer"]), (8, chosen - t))

    def test_first_blocked_probe_short_circuits_and_keeps_previous_velocity(self):
        for right in (False, True):
            for first in (0, 1, 2, None):
                for solid in (0x34, 0x80):
                    p = _materials(self.image, right, [solid if first == i else 0x33 for i in range(3)])
                    count = 3 if first is None else first + 1
                    self.assertEqual(p.trace.count(0x8490A0), count)
                    self.assertEqual(bool(p.byte(B + 17) & 64), right)
                    displacement = (34, 50, 56)[count - 1]
                    self.assertEqual(p.word(B + 41), (displacement if right else -displacement) & 255)
                    self.assertEqual((p.byte(B + 3), p.word(B + 26), p.word(B + 20)),
                                     (2, 0x400 if right else 0xFC00, 0xDF92)
                                     if first is None else (4, 0xBEEF, 0xDFB6))

    def test_punch_box_edges_with_mirrored_offsets(self):
        for right in (False, True):
            cx, cy = (152 if right else 104), 125
            for dx in (-31, -30, 0, 30, 31):
                for dy in (-22, -21, 0, 21, 22):
                    p = _punch(self.image, cx + dx, cy + dy, right)
                    self.assertEqual(p.word(B + 32), 0xCFD6)
                    self.assertEqual(p.pc, 0x849D07 if abs(dx) <= 30 and abs(dy) <= 21 else 0x88A12F)
                    self.assertNotIn(0x849D07, p.trace)

    def test_stagger_uses_the_remaining_timer_and_all_three_player_gates(self):
        for delayed, contact, lock in ((0, 0, 0), (0, 1, 0), (0, 2, 0x7F), (0, 4, 0),
                                       (1, 3, 0), (0, 3, 0x80)):
            for timer in (1, 2):
                p = _materials(self.image, True, [0x34, 0, 0])
                p.put(B + 3, 6)
                p.put(B + 52, timer)
                p.put(0xC32, delayed)
                p.put(0xC06, contact)
                p.put(0xC2F, lock)
                p.put(0xBAA, 0x2201, 2)
                p.run(0x88A059)
                expected = timer == 2 and not delayed and bool(contact & 3) and lock < 128
                self.assertEqual(0x84A008 in p.trace, expected)
                self.assertEqual((p.word(0xBAA), p.byte(0xC2D)), (0x36, 32) if expected else (0x2201, 0))
                self.assertEqual((p.byte(B + 3), p.byte(B + 52)), (8, 32) if timer == 1 else (6, 1))


if __name__ == "__main__":
    unittest.main()
