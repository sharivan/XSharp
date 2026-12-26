"""X2 USA Crystal Snail ejection and trail effect probes."""

import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
from native_probe import M, X
from test_x2_bank07_snail_contact import BODY, SHELL, arm_mine, drain, ready


SMALL = 0x1818


def _row(p, t):
    return dict(t=t, header=p.word(SMALL), action=p.byte(SMALL + 2), duration=p.byte(SMALL + 31),
                display=p.byte(SMALL + 14), marker=p.byte(SMALL + 15), image_time=p.byte(SMALL + 19),
                group=p.byte(SMALL + 22), pose=p.byte(SMALL + 23),
                x=p.word(SMALL + 5), y=p.word(SMALL + 8),
                sub_x=p.byte(SMALL + 4), sub_y=p.byte(SMALL + 7),
                vx=p.word(SMALL + 26), up=p.word(SMALL + 28),
                body_hold=p.byte(BODY + 51), shell_header=p.word(SHELL))


def ejection_samples(image, held=()):
    """Start from the mine, t0. Keep both the boss and small-object passes."""
    p = ready(image)
    arm_mine(p)
    rows = []
    for t in range(105):
        p.d = 0
        p.p |= M | X
        p.put(0x09CC, t + 1)
        p.put(0x1F29, int(t in held))
        drain(p)
        p.run(0xCEAB, stop={0xCF3C}, limit=20000)
        row = _row(p, t)
        # $D859 can also be called for weapons, projectiles and the boss.
        i = p.trace.index(0xD02D if t in held else 0xD008)
        row.update(spawn=0x07BF68 in p.trace[:i], launch=0x07BFBB in p.trace[:i],
                   visit=0x03EAC3 in p.trace[i:], submit=0xD859 in p.trace[i:],
                   update=0x03EBB3 in p.trace[i:], clear=0x03EBB7 in p.trace[i:])
        rows.append(row)
    return rows


def rise_samples(image):
    """Natural reuse of the first trail slot during one stage-six rise.

    The controlled rush latch causes the idle reaction. The actor, allocation,
    effect and release sequence is not intercepted.
    """
    p = ready(image)
    p.put(0x09DD, 5400, 2)
    p.put(0x09E0, 687, 2)
    p.put(0x09D6, 31, 2)
    rows = []
    for t in range(44):
        p.d = 0
        p.p |= M | X
        p.put(0x09CC, t)
        p.put(0x1F55, 8 if t < 2 else 0)
        drain(p)
        p.run(0xCEAB, stop={0xCF3C}, limit=20000)
        row = _row(p, t)
        row.update(body_x=p.word(BODY + 5), body_y=p.word(BODY + 8), phase=p.byte(BODY + 3),
                   angle=p.word(BODY + 59), rate=p.word(BODY + 62), right=p.byte(BODY + 57) >> 6 & 1,
                   spawn=0x07C038 in p.trace, effect_visits=p.trace.count(0x03EAC3))
        rows.append(row)
    return rows


def trail_samples(image):
    """Two consecutive allocations through the same slot, with no fraction seeds."""
    p = ready(image)
    p.put(BODY + 59, 184, 2)
    p.put(BODY + 62, 24, 2)
    series = []
    for _ in range(2):
        p.d = BODY
        p.put(0x09CC, 2)
        p.run(0x07C021)
        rows = [_row(p, 0)]
        for turn in range(1, 11):
            p.run(0xD008)
            row = _row(p, turn)
            row.update(submit=0xD859 in p.trace, motion=0x03EBCF in p.trace, clear=0x03EBC7 in p.trace)
            rows.append(row)
        series.append(rows)
    return series


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class X2Bank07SnailEffects(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")

    def test_regular_ejection_spawns_before_the_walker_and_leaves_on_the_launch_tick(self):
        r = ejection_samples(self.image)
        self.assertEqual([10], [q["t"] for q in r if q["spawn"]])
        self.assertEqual((0x0101, 14, 90, 0, 46, 157), tuple(r[10][k] for k in
                         ("header", "action", "duration", "display", "group", "pose")))
        self.assertEqual(list(range(10, 101)), [q["t"] for q in r if q["visit"]])
        self.assertEqual(list(range(11, 101)), [q["t"] for q in r if q["update"]])
        self.assertEqual(list(range(11, 100)), [q["t"] for q in r if q["submit"]])
        self.assertTrue(all(q["body_hold"] == q["duration"] == 100 - q["t"] for q in r[10:101]))
        self.assertTrue(all(q["display"] == 129 and (q["x"], q["y"]) == (5584, 681) for q in r[11:100]))
        self.assertEqual((128, 1), (r[99]["marker"], r[99]["image_time"]))
        self.assertEqual([100], [q["t"] for q in r if q["launch"] and q["clear"]])
        self.assertEqual((1, 0, 0, 0), tuple(r[100][k] for k in ("shell_header", "header", "action", "display")))

    def test_held_regular_effect_is_delayed_and_only_resubmits_an_existing_image(self):
        r = ejection_samples(self.image, (10, 11, 13, 16))
        self.assertTrue(all(q["header"] == 1 and not q["visit"] for q in r[10:12]))
        self.assertEqual((False, False, False, False, True),
                         tuple(r[t]["submit"] for t in (10, 11, 12, 13, 16)))
        self.assertEqual((90, 90, 89, 88, 88, 87), tuple(q["duration"] for q in r[12:18]))
        self.assertEqual((True, 4, 0x0101), (r[100]["launch"], r[100]["duration"], r[100]["header"]))
        self.assertEqual([104], [q["t"] for q in r if q["clear"]])

    def test_same_rise_reuses_the_slot_with_a_one_pixel_shift_in_both_coordinates(self):
        r = rise_samples(self.image)
        self.assertEqual([32, 34, 36, 38, 40, 42], [q["t"] for q in r if q["spawn"]])
        self.assertEqual((5584, 677, 0, 0), tuple(r[32][k] for k in ("x", "y", "sub_x", "sub_y")))
        self.assertEqual((5583, 678, 129), tuple(r[33][k] for k in ("x", "y", "display")))
        self.assertEqual((0, 232, 168, 5), tuple(r[41][k] for k in ("header", "sub_x", "sub_y", "effect_visits")))
        self.assertEqual((5584, 637, 232, 168, 0), tuple(r[42][k] for k in ("x", "y", "sub_x", "sub_y", "display")))
        self.assertEqual((65536 - 99, 65536 - 501), (r[42]["vx"], r[42]["up"]))
        self.assertEqual((5584, 639, 133, 157, 129),
                         tuple(r[43][k] for k in ("x", "y", "sub_x", "sub_y", "display")))

    def test_trail_reuses_both_subpixels_of_a_retired_effect(self):
        first, second = trail_samples(self.image)
        for rows in (first, second):
            self.assertEqual((1, 16, 284, 425), tuple(rows[0][k] for k in ("header", "action", "vx", "up")))
            self.assertEqual((46, 170, 2, False), tuple(rows[1][k] for k in ("group", "pose", "image_time", "submit")))
            self.assertEqual(list(range(2, 10)), [q["t"] for q in rows[1:] if q["motion"] and q["submit"]])
            self.assertEqual((128, 0, True, False), (rows[9]["marker"], rows[10]["header"],
                                                      rows[10]["clear"], rows[10]["submit"]))
        self.assertEqual((224, 184), (first[10]["sub_x"], first[10]["sub_y"]))
        self.assertEqual((5584, 681, 224, 184), tuple(second[0][k] for k in ("x", "y", "sub_x", "sub_y")))
        self.assertEqual((679, 680), (first[2]["y"], second[2]["y"]))
        self.assertEqual((5586, 5587), (first[3]["x"], second[3]["x"]))


if __name__ == "__main__":
    unittest.main()
