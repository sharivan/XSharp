"""B449. Ground, airborne and ladder inputs for the active Intro pilot."""
from copy import deepcopy
import json
import os
from pathlib import Path
import sys
import unittest

import annotated_routines as asm
from test_x3_zero_actions import PLAYER, SHOT, signature, start, visit


RECEIPT = Path(__file__).resolve().parents[2] / "docs/parity/cloud-reviews/b449-zero-movement.json"
UP, DOWN, LEFT, RIGHT = 0x800, 0x400, 0x200, 0x100
DASH, JUMP = 0x80, 0x8000
TOWER = {"ladder", "pause", "release", "air-mount", "kick", "kick-shot", "wall-shot", "wall-land"}


def plan(name, t, right):
    forward, back = (RIGHT, LEFT) if right else (LEFT, RIGHT)
    if name == "ladder":
        return UP if t < 145 else DOWN
    if name == "pause":
        if t in (22, 51, 90, 142):
            return SHOT | (back if t in (22, 90) else forward)
        if t < 16 or 66 <= t < 106:
            return UP
        if 32 <= t < 55 or t >= 131:
            return DOWN
        return 0
    if name == "release":
        return UP if t < 28 else JUMP if t == 29 else 0
    if name == "air-mount":
        return JUMP if t < 12 else UP
    if name == "jump":
        return JUMP if t < 53 else 0
    if name == "turn-jump":
        return back | JUMP if t < 7 else JUMP if t < 52 else 0
    if name == "tap":
        return JUMP if t < 8 else 0
    if name == "jump-shot":
        return (JUMP if t < 53 else 0) | (SHOT if t in (3, 20) else 0)
    if name == "jump-late":
        return (JUMP if t < 52 else 0) | (SHOT if t in (9, 39) else 0)
    if name == "air-pair":
        return (JUMP if t >= 150 else 0) | (SHOT if t < 152 or t == 160 else 0)
    if name == "dash":
        return DASH if t < 34 else 0
    if name == "dash-cut":
        return DASH if t < 9 else 0
    if name == "dash-shot":
        return (DASH if t < 31 else 0) | (SHOT if t in (2, 16) else 0)
    if name == "dash-quick":
        return (DASH if t < 9 else 0) | (SHOT if t == 5 else 0)
    if name == "idle":
        return SHOT if t == 0 else 0
    if name == "walk":
        return forward if t < 32 else 0
    if name == "walk-shot":
        return (forward if t < 36 else 0) | (SHOT if t in (2, 21) else 0)
    if name == "walk-jump":
        return (forward if t < 20 else 0) | (JUMP if 16 <= t < 38 else 0) | (SHOT if t in (12, 28) else 0)
    if name in ("kick", "kick-shot"):
        return ((LEFT if t < 32 else RIGHT) | (JUMP if t < 24 or t >= 32 else 0)
                | (SHOT if name == "kick-shot" and t in (29, 46) else 0))
    if name == "wall-land":
        return back | JUMP if t < 42 else back if t < 70 else forward | JUMP
    if name == "wall-shot":
        return (LEFT if t < 35 else RIGHT) | (JUMP if t < 24 else 0) | (SHOT if t in (27, 45) else 0)
    raise ValueError(name)


def route(image, name, right, count):
    if name == "wall-land" and not right:
        p = start(image, right, 5352, 1511, 1350)
    elif name in TOWER:
        p = start(image, right, 5432, 1575, 1350)
    else:
        p = start(image, right)
    for t in range(count):
        held = plan(name, t, right)
        row = visit(p, t + 4, held)
        if row[6] != 28:
            raise AssertionError(("Interrupted pose", name, t))
        yield row, p


def collect(image):
    result = {}
    for name, count, directions in (
        ("ladder", 280, (False, True)), ("pause", 182, (False, True)),
        ("release", 60, (True,)), ("air-mount", 72, (True,)),
        ("jump", 58, (True,)), ("tap", 38, (False,)), ("jump-shot", 58, (False, True)),
        ("jump-late", 62, (True,)), ("air-pair", 203, (False, True)),
        ("dash", 48, (True,)), ("dash-cut", 32, (True,)), ("dash-shot", 43, (True,)),
        ("dash-quick", 40, (False,)), ("idle", 277, (True,)), ("walk", 44, (True,)),
        ("walk-shot", 62, (False, True)), ("walk-jump", 68, (True,)),
        ("turn-jump", 58, (False, True)), ("wall-land", 85, (False, True)),
        ("kick", 72, (False,)), ("kick-shot", 72, (False,)), ("wall-shot", 64, (False,)),
    ):
        for right in directions:
            positions, poses = bytearray(), bytearray()
            for row, _ in route(image, name, right, count):
                positions.extend(row[:4])
                poses.extend(row[4:6])
            key = name + ("-right" if right else "-left")
            result[key] = dict(visits=count, position=signature(positions), pose=signature(poses))
    return result


@unittest.skipUnless(os.getenv("XSHARP_TEST_ROM_X3"), "Requires the supplied X3 USA revision")
class ZeroMovement(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X3")

    def test_gameplay_receipts(self):
        self.assertEqual(json.loads(RECEIPT.read_text()), collect(self.image))

    def test_air_phase_countdown_and_dash_underflow(self):
        checks = {
            "jump-shot": {
                3: (32, 1, 0x04A3DC, 0x04A3FD), 19: (25, 1, 0x04A5E8, 0x04A5F8),
                20: (102, 4, 0x04A3DC, 0x04A3FD), 36: (27, 2, 0x04A5E8, 0x04A5F8),
            },
            "dash-shot": {33: (28, 3, 0x048B75, 0x04A61F)},
            "kick-shot": {45: (34, 4, 0x048926, 0x04B8F4), 46: (34, 3, 0x04A3DC, 0x04A3FD)},
        }
        for name, checkpoints in checks.items():
            for t, (row, p) in enumerate(route(self.image, name, name != "kick-shot", max(checkpoints) + 1)):
                if t in checkpoints:
                    image, ticks, *routines = checkpoints[t]
                    self.assertEqual((row[4], p.byte(PLAYER + 19)), (image, ticks))
                    for address in routines:
                        self.assertIn(address, p.trace)

    def test_rung_hold_and_firing_reset(self):
        samples = {
            16: (1564, 71, 1, 1), 21: (1564, 71, 1, 1), 22: (1564, 74, 7, 0),
            38: (1564, 71, 8, 0), 39: (1566, 71, 7, 0), 50: (1582, 69, 2, 0),
            51: (1582, 74, 7, 1), 67: (1582, 71, 8, 1), 68: (1580, 71, 7, 1),
        }
        for t, (row, p) in enumerate(route(self.image, "pause", True, 69)):
            if t in samples:
                self.assertEqual((p.word(PLAYER + 8), row[4], p.byte(PLAYER + 19), row[5]), samples[t])

    def test_wall_floor_edge_and_first_idle_turn(self):
        contacts = {
            56: (1575, 0x212, 41, 1, 3), 57: (1575, 0, 41, 1, 2),
            58: (1575, 0x200, 0, 1, 80), 59: (1575, 2, 0, 0, 79),
            60: (1575, 0x202, 81, 0, 7), 61: (1575, 0, 81, 0, 7),
            62: (1575, 0x200, 0, 0, 80), 63: (1575, 0x200, 0, 0, 79),
            70: (1575, 6, 0, 0, 73), 71: (1570, 0x206, 23, 1, 3),
        }
        for t, (row, p) in enumerate(route(self.image, "wall-land", True, 72)):
            if t == 45:
                for y, result, landed in ((1567, 1569, False), (1568, 1575, True)):
                    q = deepcopy(p)
                    q.put(PLAYER + 8, y, 2)
                    q.put(PLAYER + 7, 0)
                    visit(q, 50, LEFT)
                    self.assertIn(0x04C185, q.trace)
                    self.assertEqual((q.word(PLAYER + 8), bool(q.byte(PLAYER + 43) & 4)), (result, landed))
            if t in contacts:
                self.assertEqual((p.word(PLAYER + 8), p.word(PLAYER + 2), row[4], row[5],
                                  p.byte(PLAYER + 19)), contacts[t])
            if t in (59, 63):
                # At 59 the previous-facing probe looks right despite
                # left input. At 63 the probe sees the wall on the left.
                self.assertIn(0x04C9E3, p.trace)
                self.assertEqual(0x04C9EF in p.trace, t == 63)
                self.assertEqual(0x048333 in p.trace, t == 59)
            if t in (60, 61):
                self.assertIn(0x0483B6, p.trace)
                self.assertEqual(0x0483BE in p.trace, t == 61)
            if t == 70:
                self.assertIn(0x04831F, p.trace)
                self.assertNotIn(0x048328, p.trace)

    def test_opposite_face_of_the_wall(self):
        for t, (row, p) in enumerate(route(self.image, "wall-land", False, 64)):
            if t in (59, 63):
                self.assertIn(0x04C9E3, p.trace)
                self.assertEqual(0x04C9EF in p.trace, t == 59)
                self.assertEqual(0x048333 in p.trace, t == 59)
            if 56 <= t <= 63:
                self.assertEqual(p.word(PLAYER + 5), 5369)
                self.assertEqual(p.word(PLAYER + 8), 1511)
                self.assertEqual(row[4], [41, 41, 0, 0, 81, 81, 0, 0][t - 56])
                self.assertEqual(row[5], int(t >= 59))

    def test_crest_and_foot_probes(self):
        samples = {
            114: (1419, 80, 69), 115: (1419, 80, 69), 116: (1399, 80, 72),
            128: (1393, 80, 73), 129: (1383, 80, 73), 130: (1383, 80, 0),
            145: (1383, 80, 0), 146: (1383, 80, 73), 154: (1383, 80, 72),
            155: (1408, 200, 71), 275: (1585, 8, 70), 276: (1575, 8, 70), 277: (1575, 8, 0),
        }
        for t, (row, p) in enumerate(route(self.image, "ladder", True, 278)):
            if t in samples:
                self.assertEqual((p.word(PLAYER + 8), p.byte(PLAYER + 7), row[4]), samples[t])
            self.assertEqual(0x049FF5 in p.trace, t == 276)


if __name__ == "__main__":
    if sys.argv[1:] == ["--write"]:
        RECEIPT.write_text(json.dumps(collect(asm.load_game("X3")), indent=2) + "\n")
    else:
        unittest.main()
