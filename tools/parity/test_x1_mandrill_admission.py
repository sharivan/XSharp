"""Spark Mandrill entry, fixed-color writes, fall, landing and handoff to the existing boss sweep."""
from copy import deepcopy
from functools import cached_property
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
from native_x1_stage_composition import _port, subtract
from test_x1_boss_victory import B, _room, _scan
from test_x1_stage_admission import _publish


def _admission(image, stage=6, cleared=False, command=0):
    p = _room(image, 6)
    p.put(0x1F7A, stage)
    p.put(0x1F92, 0x40 if cleared else 0)
    p.put(0x1F26, command)
    p.put(0xC0, 0x17)
    p.put(0xB3, 15)
    return p


def entry_trace(image):
    """Count from the first already placed visit. Keep the player and camera fixed."""
    p = _admission(image, command=1)
    rows = []
    for i in range(1, 430):
        calls = []
        _scan(p, i, on_command=lambda q: calls.append(q.trace[-1]))
        if p.pc != 0x80D50F:
            raise ValueError(f"Unexpected stop {p.pc:06X} on visit {i}")
        colors = [p.byte(0xCB + j) for j in range(3)]
        ports = {}
        if i in (1, 31, 59, 60, 179, 180, 181, 211, 212, 213, 239, 251, 335, 429):
            # Snapshot an isolated publication without adding scheduler calls.
            q = deepcopy(p)
            _publish(q)
            ports = {r: _port(q, r) for r in (0x2130, 0x2131, 0x2132)}
        rows.append(dict(visit=i, phase=p.byte(B + 1), sub=p.byte(B + 2), marker=p.byte(B + 15),
                         timer=p.byte(B + 52), cursor=p.word(B + 20), player=p.byte(0xBAA),
                         colors=colors, cgwsel=p.byte(0xC9), cgadsub=p.byte(0xCA), ports=ports,
                         hp=p.byte(B + 39), meter=p.word(0x1F0E), commands=calls,
                         y=p.word(B + 8) * 256 + p.byte(B + 7), shake=p.byte(0x1E7A),
                         landed=0x889CCB in p.trace))
    return rows


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "Set XSHARP_TEST_ROM_X1 for X1 USA")
class MandrillAdmission(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X1")

    @cached_property
    def rows(self):
        """Run the native visits inside each consuming test for per-case PC evidence."""
        return entry_trace(self.image)

    def test_plant_clear_and_fortress_bypass_on_first_visit(self):
        # Change only the stage check for the second case. No claim about the rematch placement.
        for stage, cleared, keep in ((6, True, False), (11, True, True), (6, False, True)):
            p = _admission(self.image, stage=stage, cleared=cleared)
            _scan(p, 1)
            self.assertEqual((p.byte(B), p.byte(0x1F23), p.byte(B + 52)), (1, 0, 59) if keep else (0, 1, 0))
            self.assertEqual((p.byte(0xBAA), p.byte(0xCA)), (30, 0xAF) if keep else (0, 0))
            self.assertNotIn(0x889C1E, p.trace)
        p = _admission(self.image, command=0x80)
        seen = []
        _scan(p, 1, on_command=lambda q: seen.append((q.trace[-1], q.a & 255)))
        self.assertEqual(seen, [(0x889C1E, 0x2E)])
        self.assertEqual([(r["visit"], r["commands"]) for r in self.rows if r["commands"]],
                         [(1, [0x889C1E]), (429, [0x889D66])])

    def test_masks_switch_on_marker_one_and_clear_on_the_negative_marker(self):
        for r in self.rows:
            i = r["visit"]
            level = min(i, 31) if i <= 180 else max(0, 211 - i)
            mask = 0xAF if i < 180 else 0x9F if i < 212 else 0
            self.assertEqual((r["cgwsel"], r["cgadsub"], r["colors"]), (0, mask, [level] * 3))
            if r["ports"]:
                self.assertEqual(r["ports"], {0x2130: [0], 0x2131: [mask],
                                              0x2132: [0x20 | level, 0x40 | level, 0x80 | level]})
        self.assertEqual([(self.rows[n - 1]["cursor"], self.rows[n - 1]["marker"]) for n in (60, 180, 212)],
                         [(0xDF3F, 0), (0xDF51, 1), (0xDF54, 128)])
        self.assertEqual(subtract(0x7FFF, self.rows[30]["colors"][0]), 0)

    def test_zero_level_holds_until_the_negative_marker(self):
        p = _admission(self.image)
        for i in range(1, 181):
            _scan(p, i)
        for a in (0xCB, 0xCC, 0xCD):
            p.put(a, 0)
        _scan(p, 181)
        self.assertIn(0x889CA8, p.trace)
        self.assertNotIn(0x889CAA, p.trace)
        self.assertEqual((p.byte(B + 2), p.byte(0xCA), p.byte(0xCB)), (2, 0x9F, 0))

    def test_fall_landing_and_meter_pointer_after_the_second_animation(self):
        transitions = []
        for i, r in enumerate(self.rows):
            state = r["phase"], r["sub"]
            if not i or state != (self.rows[i - 1]["phase"], self.rows[i - 1]["sub"]):
                transitions.append((r["visit"], *state))
            n = max(0, r["visit"] - 212)
            self.assertEqual(r["y"], 840 * 256 + 32 * n * (n + 1) if n <= 26 else 930 * 256 + 128)
            self.assertEqual(r["player"], 30 if r["visit"] < 429 else 0)
            self.assertEqual(r["meter"], B if r["visit"] >= 251 else 0)
        self.assertEqual([r["visit"] for r in self.rows if r["landed"]], [239])
        self.assertEqual(self.rows[238]["shake"], 30)
        self.assertEqual(transitions, [(1, 0, 1), (60, 2, 0), (180, 2, 2), (212, 2, 4), (239, 2, 6),
                                       (251, 2, 8), (335, 2, 10), (399, 2, 12), (429, 4, 4)])
        self.assertEqual((self.rows[398]["hp"], self.rows[398]["timer"]), (0xA0, 30))


if __name__ == "__main__":
    unittest.main()
