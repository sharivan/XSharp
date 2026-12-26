"""X2 USA Flame Stag wall turn and drop probes."""

from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game, read
from native_probe import M, X, Probe
from test_x2_bank04_stag import BODY, COMMANDS, room


def visit(p, t):
    """Execute the ordinary body dispatch, retaining its camera, pose and position snapshots."""
    p.d = BODY
    p.p |= M | X
    p.put(0x09CC, t & 255)
    for a in (0xE9, 0xEA, 0x09D3, 0x1F38, 0xA4):
        p.put(a, 0)
    p.run(0xD211, hooks=COMMANDS, limit=8000)


def released(image, stage):
    p = room(image, stage)
    visit(p, 0)
    p.put(0x40, 0)
    for t in range(1, 256):
        visit(p, t)
        if p.byte(BODY + 1) == 2:
            return p
    raise ValueError("No release")


def _row(p):
    return (p.byte(BODY + 2), p.byte(BODY + 3), p.word(BODY + 5), p.byte(BODY + 4),
            p.word(BODY + 8), p.byte(BODY + 7), p.word(BODY + 26), p.word(BODY + 28),
            p.byte(BODY + 15), p.byte(BODY + 23) & 127, p.byte(BODY + 43))


def _jump(p, high):
    if high:
        # Isolate a stale high byte. Do not infer a natural source for it.
        p.put(BODY + 63, high)
    p.put(0x09D6, 8, 2)
    for t in range(1, 300):
        visit(p, t)
        yield t, p
        if 0x04C187 in p.trace:
            return
    raise ValueError("First decision missing")


def jump_samples(image, stage=4, high=0):
    """First combat tick is one. Hold the original room and player through the next decision."""
    p = released(image, stage)
    return {t: _row(p) for t, p in _jump(p, high)}


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class X2Bank04StagJump(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")

    def probe(self):
        p = Probe(self.image, d=BODY, db=6)
        p.put(BODY + 22, 0x58)
        return p

    def test_original_rooms_through_first_combat_decision(self):
        expected = {
            # The first two wall visits remain in ascent. Subsequent ones enter the drop turn.
            (4, 0): ((27, 42, 72, 87, 117, 132, 162, 177), 199, (3403, 128, 663, 64)),
            (4, 1): ((20, 35, 65, 80, 110, 125, 155, 170), 190, (3494, 128, 663, 128)),
            (12, 0): ((19, 34, 59, 74, 99, 114, 139, 154, 179, 194), 203, (1385, 0, 1447, 192)),
            (12, 1): ((23, 38, 63, 78, 103, 118, 143, 158, 183, 198), 210, (1409, 0, 1447, 128)),
        }
        for stage in (4, 12):
            start = released(self.image, stage)
            self.assertEqual(start.word(BODY + 62), 0)
            for high in (0, 1):
                walls, floor, landing = expected[stage, high]
                turns = [6, 4, 6, 4] + [10, 8] * ((len(walls) - 4) // 2)
                transitions = [(1, 4, 2), (8, 4, 4)]
                transitions.extend((t, 4, kind) for t, kind in zip(walls, turns))
                transitions.extend([(floor, 4, 12), (floor + 31, 0, 0),
                                    (floor + 32, 6 if stage == 4 else 12, 0)])
                observed, last = [], ()
                for t, p in _jump(deepcopy(start), high):
                    row = _row(p)
                    self.assertEqual(p.word(BODY + 62), high << 8)
                    if row[:2] != last:
                        observed.append((t, *row[:2]))
                        last = row[:2]
                    self.assertEqual(0x08CB42 in p.trace, t == floor + 32)
                    if t < 9:
                        self.assertEqual(row[2:6], _row(start)[2:6])
                        self.assertEqual(row[6:8], (1792 if high else 63744, 1280))
                        self.assertEqual(row[8:10], (13, 34) if t < 7 else (141, 34) if t == 7 else (142, 35))
                    if t == 9:
                        self.assertEqual((p.word(BODY + 32), row[7]), (0xD04E, 1216))
                    if t in walls[1::2]:
                        self.assertEqual((row[7], row[8], row[9]), (1536 if t in walls[:4] else 0, 142, 35))
                        self.assertEqual(row[6], p.word(BODY + 55))
                    if t >= floor:
                        self.assertEqual(row[2:6], landing)
                self.assertEqual(observed, transitions)
                self.assertEqual((p.word(BODY + 32), p.byte(BODY + 15), p.byte(BODY + 19)), (0xD044, 0, 14))

    def test_reversal_word_controls_multiple_startups(self):
        for word in (0, 1, 255, 256, 0x8001):
            p = self.probe()
            p.put(BODY + 62, word, 2)
            for t in (0, 1):
                p.run(0x04C30E)
                reverse = word != 0 if t == 0 else word > 255
                speed = 1792 if reverse else 63744
                self.assertEqual((p.word(BODY + 26), p.word(BODY + 55)), (speed, speed))
                self.assertEqual(bool(p.byte(BODY + 17) & 64), reverse)
                self.assertEqual(p.word(BODY + 62), word & 0xFF00)
                self.assertEqual((p.byte(BODY + 3), p.byte(BODY + 30)), (2, 64))

    def test_ascent_wall_thresholds_use_corrected_y_and_requested_top(self):
        for height in (63, 64, 65):
            for delta in (127, 128, 129):
                p = self.probe()
                p.put(BODY + 3, 4)
                p.put(BODY + 8, 255, 2)
                p.put(0x1E78, 100, 2)
                p.put(0x1E60, 150, 2)
                p.put(0x09E0, 100 + height + delta, 2)

                def touch(c):
                    self.assertEqual(c.word(BODY + 8), 255)
                    c.put(BODY + 8, 100 + height, 2)
                    c.put(BODY + 43, 5)

                p.run(0x04C2FB, hooks={0x08CD5E: touch})
                drop = height < 64 or delta >= 128
                self.assertEqual((p.byte(BODY + 3), 0x04C398 in p.trace), (10 if drop else 6, height >= 64))
                self.assertEqual(p.trace.count(0x08C690), 2 if drop else 1)
                self.assertEqual((p.byte(BODY + 19), p.m, p.ix), (2, 8, 8))

    def test_descent_limits_after_motion_and_floor_wins_corners(self):
        for flags in range(8):
            for speed in (-1537, -1536, -1535):
                p = self.probe()
                p.put(BODY + 3, 8)
                p.put(BODY + 8, 200, 2)
                p.put(BODY + 19, 10)
                p.put(BODY + 28, speed + 64, 2)
                p.put(BODY + 30, 64)

                def touch(c):
                    self.assertEqual(c.word(BODY + 28), speed & 65535)
                    self.assertEqual(c.word(BODY + 8) * 256 + c.byte(BODY + 7), 51200 - speed)
                    c.put(BODY + 43, flags)

                p.run(0x04C2FB, hooks={0x08CD5E: touch})
                phase = 12 if flags & 4 else 10 if flags else 8
                self.assertEqual(p.byte(BODY + 3), phase)
                self.assertEqual(p.word(BODY + 28), max(-1536, speed) & 65535)
                self.assertEqual(0x04C3F3 in p.trace, speed <= -1536)
                self.assertEqual(p.trace.count(0x08C673), 1)

    def test_decision_precedence_and_all_eighty_offsets(self):
        rows = ((4,) * 4 + (6,) * 8 + (10,) * 4,
                (4,) * 5 + (8,) * 7 + (10,) * 4,
                (4,) * 2 + (6,) * 3 + (10,) * 3 + (12,) * 8,
                (4,) * 8 + (8,) * 8, (4,) * 16)
        self.assertEqual(read(self.image, 0x06D07C, 80), bytes(sum(rows, ())))
        for hp, power, height, visible, force, expected in (
                (16, 0, 55, 1, 0, 0), (15, 0, 55, 1, 0, 2), (32, 4, 55, 1, 0, 2),
                (15, 4, 56, 1, 0, 1), (15, 4, 56, 0, 0, 3), (15, 4, 56, 0, 1, 4)):
            for draw, action in enumerate(rows[expected]):
                p = self.probe()
                p.put(BODY + 8, 200 + height, 2)
                p.put(BODY + 14, visible)
                p.put(BODY + 39, hp)
                p.put(0x7FCD90, force)
                p.put(0x7FCD91, power)
                p.put(0x09E0, 200, 2)
                p.put(0x09D6, draw, 2)
                p.run(0x04C133)
                self.assertEqual(p.trace.count(0x08CB42), 1)
                self.assertEqual(p.byte(0x7FCD91), hp if hp < 16 else power)
                self.assertEqual((p.word(BODY + 2), p.word(BODY + 32)), (action, 0xD044))
                self.assertEqual((p.byte(BODY + 38), p.byte(BODY + 19)), (2, 14))


if __name__ == "__main__":
    unittest.main()
