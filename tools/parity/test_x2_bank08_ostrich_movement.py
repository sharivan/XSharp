"""X2 USA Overdrive Ostrich run, hop and braking visits on the original stage-seven terrain."""
from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
from native_probe import M, X
from test_x2_bank07_08_crab_ostrich import charge
from test_x2_boss_victory import BODY, SHOT, clear_queues, receiver


# The third element is the initial distance in front of the body in integer pixels.
CASES = {
    "run-right": (4, True, 96), "run-left": (4, False, 96),
    "hop-right": (6, True, 96), "hop-left": (6, False, 96),
    "marker-right": (4, True, 25), "marker-left": (4, False, 26),
    "after-right": (4, True, 26), "after-left": (4, False, 27),
}
COLUMNS = ("t action step timer horizontal upward x256 y256 frame flags remaining shape grounded "
           "commandCount firstCommand secondCommand").split()


def movement_start(image, action, right, distance):
    """Use the real placement and map. Hold the player above contact and remove the setup shot."""
    p = receiver(image, 7, hp=24, dx=78)
    charge(p, action, right)
    p.put(SHOT, 0, 2)
    p.put(0x09DD, 6184 + (distance if right else -distance), 2)
    p.put(0x09E0, 768, 2)
    p.put(0x09D6, 0x0D37, 2)
    return p


def movement_turn(p, t):
    p.d = BODY
    p.p |= M | X
    clear_queues(p)
    p.put(0x09CC, t)
    p.run(0xD211, limit=7000)

    def b(off):
        return p.byte(BODY + off)

    def w(off):
        return p.word(BODY + off)

    def speed(off):
        return (w(off) ^ 32768) - 32768

    count = p.trace.count(0x851E)
    if count > 2 or p.byte(0x09D3) != 2 * count or 0x08D963 in p.trace:
        raise AssertionError("Unexpected command or contact in the isolated charge")
    queue = tuple((p.byte(0x09A2 + 2 * i), p.byte(0x09A3 + 2 * i)) for i in range(count))
    return dict(t=t, action=b(2), step=b(3), timer=b(52), horizontal=speed(26), upward=speed(28),
                x256=256 * w(5) + b(4), y256=256 * w(8) + b(7), frame=b(23) & 127, flags=b(15),
                remaining=b(19), shape=w(32), grounded=int(bool(b(43) & 4)), commandCount=count,
                firstCommand=queue[0][0] if count else 0, secondCommand=queue[1][0] if count == 2 else 0,
                queue=queue, callers=tuple(p.trace[i - 1] for i, pc in enumerate(p.trace) if pc == 0x851E),
                hop=b(54), hopCount=b(55), flight=b(47), acceleration=b(31),
                playerX=p.word(0x09DD), playerY=p.word(0x09E0))


def movement_samples(image, action, right, distance=96, *, limit=211):
    """t0 is step zero. Return after the final braking pose, before the next decision draw."""
    p = movement_start(image, action, right, distance)
    rows = []
    for t in range(limit):
        row = movement_turn(p, t)
        rows.append(row)
        if row["action"] == 0:
            break
    return rows


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class X2Bank08OstrichMotion(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")

    def test_real_stage_run_hop_and_marker_boundary_on_both_sides(self):
        # Brake start, sign transition, decision, then final X and Y in subpixels and residual X rate.
        expected = {
            "run-right": (84, 107, 149, 1625392, 232384, -12),
            "run-left": (83, 106, 148, 1541632, 241536, 12),
            "hop-right": (86, 109, 151, 1627024, 231872, -12),
            "hop-left": (90, 114, 156, 1535344, 240000, 24),
            "marker-right": (61, 84, 126, 1606624, 236800, -12),
            "marker-left": (61, 84, 126, 1559584, 244992, 12),
            "after-right": (62, 85, 127, 1607440, 236608, -12),
            "after-left": (62, 85, 127, 1558768, 245056, 12),
        }
        for key, args in CASES.items():
            action, right, distance = args
            with self.subTest(case=key):
                rows = movement_samples(self.image, *args)
                brake, changed, last, x, y, vx = expected[key]
                self.assertEqual([43, brake, changed, last],
                                 [next(r["t"] for r in rows if r["step"] == i) for i in (6, 16, 18, 0)])
                self.assertEqual((last + 1, 0, x, y, vx, 0),
                                 (len(rows), *(rows[-1][k] for k in ("action", "x256", "y256", "horizontal", "upward"))))
                self.assertEqual((4, 45, 0xCF06), tuple(rows[0][k] for k in ("step", "timer", "shape")))
                self.assertEqual((816 if right else -816, 45, 0),
                                 tuple(rows[43][k] for k in ("horizontal", "timer", "upward")))
                self.assertEqual((0xCF06, 36, 44), tuple(rows[brake][k] for k in ("shape", "acceleration", "frame")))
                self.assertTrue(all((r["x256"], r["y256"]) == (x, y) for r in rows[changed:]))
                if action == 6:
                    self.assertEqual((2, 1, 1216), tuple(rows[44][k] for k in ("hop", "flight", "upward")))
                    self.assertEqual((4, 1, 0xCF1A), tuple(rows[50][k] for k in ("hop", "flight", "shape")))
                    self.assertEqual((6, 255), (rows[65]["hop"], rows[65]["flight"]))
                    self.assertEqual((6, 255, 1, 0xCF06),
                                     tuple(rows[brake - 1][k] for k in ("hop", "flight", "grounded", "shape")))
                    self.assertEqual((0, 0, 0), tuple(rows[brake][k] for k in ("hop", "flight", "upward")))
                    self.assertEqual((0x08EDC4, 0x08ED2D), rows[brake]["callers"])
                    self.assertEqual(((112, 18), (114, 20)) if right else ((112, 230), (114, 229)),
                                     rows[brake]["queue"])
                else:
                    self.assertTrue(all(r["shape"] == 0xCF10 for r in rows[1:brake]))
                    self.assertEqual((0x08EC53,), rows[brake]["callers"][-1:])
                    if distance < 96:
                        r = rows[61]
                        self.assertEqual(32 if brake == 61 else 31,
                                         (r["x256"] // 256 - r["playerX"]) * (1 if right else -1))
                        if brake == 61:
                            self.assertEqual((0x08F4A7, 0x08EC53), r["callers"])
                            self.assertEqual(((112, 14), (114, 16)) if right else ((112, 241), (114, 240)),
                                             r["queue"])
                        else:
                            self.assertEqual(((112,), (114,)), tuple(tuple(a for a, _ in r["queue"])
                                                                     for r in rows[61:63]))

    def test_one_pixel_more_after_a_hop_landing_delays_the_brake_and_preserves_vertical_rate(self):
        for right, t, distance, step in ((True, 86, 105, 6), (False, 90, 118, 8)):
            p = movement_start(self.image, 6, right, 96)
            for tick in range(t):
                movement_turn(p, tick)
            for extra in (0, 1):
                q = deepcopy(p)
                q.put(0x09DD, 6184 + (distance + extra) * (1 if right else -1), 2)
                row = movement_turn(q, t)
                self.assertEqual(32 - extra, (row["x256"] // 256 - row["playerX"]) * (1 if right else -1))
                self.assertEqual((step, -64, (112,)) if extra else (16, 0, (112, 114)),
                                 (row["step"], row["upward"], tuple(v for v, _ in row["queue"])))

    def test_acceleration_and_asymmetric_saturation_with_a_distant_target(self):
        for action in (4, 6):
            for right in (True, False):
                # An artificial distance keeps the crossing predicate false through step 14.
                rows = movement_samples(self.image, action, right, 1200)
                sign = 1 if right else -1
                expected = {87: (6, 1, 0, 816), 88: (8, 32, 8, 824), 119: (8, 1, 8, 1072),
                            120: (10, 60, 0, 1072), 179: (10, 1, 0, 1072), 180: (12, 0, 8, 1080),
                            205: (12, 0, 8, 1280), 206: (14, 0, 0, 1280) if right else (12, 0, 8, 1288),
                            207: (14, 0, 0, 1280 if right else 1288)}
                for t, values in expected.items():
                    row = rows[t]
                    self.assertEqual(values, (row["step"], row["timer"], row["acceleration"], sign * row["horizontal"]))
                if action == 6:
                    self.assertEqual(5 if right else 4, rows[210]["hopCount"])
                    self.assertTrue(any(r["frame"] == 13 for r in rows))
                    self.assertTrue(any(r["frame"] == 16 for r in rows))

    def test_braking_at_zero_requires_negative_rightward_or_nonnegative_leftward_velocity(self):
        for right in (True, False):
            p = movement_start(self.image, 4, right, 96)
            for t in range(85):
                previous = movement_turn(p, t)
            self.assertEqual(16, previous["step"])
            # The same brake detached from the floor retains the new vertical rate.
            airborne = deepcopy(p)
            airborne.put(BODY + 7, 0)
            airborne.put(BODY + 8, 780, 2)
            airborne.put(BODY + 28, 0, 2)
            row = movement_turn(airborne, 85)
            self.assertEqual((0, -64, 780 * 256 + 64), (row["grounded"], row["upward"], row["y256"]))
            self.assertIn(0x08EC88, airborne.trace)
            self.assertNotIn(0x08EC8A, airborne.trace)
            for delta in (-1, 0, 1):
                q = deepcopy(p)
                q.put(BODY + 26, (36 + delta) * (1 if right else -1), 2)
                row = movement_turn(q, 85)
                rate = delta if right else -delta
                ended = rate < 0 if right else rate >= 0
                self.assertEqual((rate, 18 if ended else 16, previous["x256"] + rate),
                                 (row["horizontal"], row["step"], row["x256"]))


if __name__ == "__main__":
    unittest.main()
