"""X2 USA Raider Killer charge response, linked shot and parent release."""

from collections import defaultdict
from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
from native_probe import Probe
from test_x2_bank08_charge_switch import arm, warm
from test_x2_crab_rematch import play, world
from test_x2_scanner_route import BODY, SHOTS, buttons, route, state


def three_captures(t):
    """Variant of CP1. Let go of jump and dash through the last two station checks."""
    if t < 757:
        return buttons(t)
    if t >= 2110:
        return 0
    if t < 890 or 1042 <= t < 1250 or t >= 1790 or t % 20 == 0:
        return 0x0100
    return 0x8180


def charge(p):
    return tuple(p.byte(a) for a in (0x0A2F, 0x0A30, 0x0A33))


def position(p, d):
    return p.word(d + 5), p.word(d + 8)


def effect(p):
    return tuple(p.byte(a) for a in (0xC1, 0xC2, 0xC9, 0xCA, 0xCB, 0xCC, 0xCD))


def marker(image, side=0, relative=74):
    """Controlled body one step before the positive special marker."""
    p = Probe(image, db=6, d=BODY)
    for off, value in ((0, 1), (1, 2), (2, 8), (3, 2), (10, 0x33), (15, 1),
                       (17, side | 0x29), (19, 2), (22, 0x3D)):
        p.put(BODY + off, value)
    p.put(BODY + 5, (5632 + relative) & 65535, 2)
    p.put(BODY + 8, 1460, 2)
    p.put(0x1E5D, 5632, 2)
    p.put(0x1E6E, 5632, 2)
    p.put(0x1E78, 1296, 2)
    return p


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class RaiderSpecial(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")

    def test_checkpoint_one_three_captures_and_four_shot_inputs(self):
        # t0 is the first normal gameplay pass. The common prefix ends at
        # t3329. Every branch gets the same complete probe, including WRAM,
        # controller history, shot fractions, immunity and RNG.
        expected = {
            0x03C52B: [602, 907, 1249], 0x039EA7: [2106],
            0x039FF7: [2313, 2627, 2941], 0x03C72A: [2313, 2627, 2941],
            0x03C776: [2497, 2811, 3125], 0x03A0E8: [3255], 0x03A152: [3256], 0x03A18B: [3256],
        }
        hits = defaultdict(list)

        def observe(t, p):
            for pc in set(p.trace).intersection(expected):
                hits[pc].append(t)
            self.assertEqual(p.byte(0x1F59), sum(t >= change for change in expected[0x03C52B]), t)
            if t == 2105:
                self.assertEqual((world(p), p.byte(0x09FF)), ((5697, 1471, 5569, 1296), 11))
                self.assertEqual((p.word(BODY + 10), position(p, BODY)), (0x33, (5824, 1460)))
            if t == 3256:
                self.assertEqual((state(p), p.word(0x09D6)), ((1, 2, 4, 0), 29863))

        root, jobs = route(self.image, 3330, observe, inputs=three_captures)
        self.assertEqual(jobs, [(363, 12, 374), (1921, 18, 1938)])
        self.assertEqual(hits, expected)
        self.assertEqual((world(root), root.byte(0x09FF)), ((5693, 1464, 5632, 1296), 7))
        self.assertEqual((state(root), charge(root)), ((1, 2, 4, 8), (0, 0, 0)))
        self.assertEqual((root.word(0x09D6), root.byte(0x09CC)), (0xF246, 2))
        shot = SHOTS[0]
        self.assertEqual((root.byte(shot), root.byte(shot + 4), root.byte(shot + 7)), (0, 210, 210))

        # Hold [start, end). The release control reaches 20 before the marker,
        # then drops the level on that precise pass. Neutral never presses Shot.
        for start, end, at_recovery, ordinary, linked in (
            (3331, 3504, (20, 4, 4), [], [3398]),
            (3332, 3504, (19, 2, 0), [3385], [3453]),
            (3330, 3351, (20, 0, 0), [3385, 3459], []),
            (3330, 3330, (0, 0, 0), [3385, 3459], []),
        ):
            with self.subTest(shot_from=start, until=end):
                p = deepcopy(root)
                normal, special, damage = [], [], []
                early = start == 3331
                for t in range(3330, 3504):
                    self.assertEqual((p.byte(0xD2), p.byte(0x40), p.byte(0x50)), (4, 0, 0), t)
                    play(p, 0x4000 if start <= t < end else 0)
                    self.assertEqual(p.byte(0x1F59), 3)
                    if t == 3350 and end == 3351:
                        self.assertEqual(charge(p), (20, 4, 4))
                    if t == 3351:
                        self.assertLess(p.trace.index(0x08BBD1), p.trace.index(0x03A321))
                        self.assertEqual((charge(p), p.byte(BODY + 2)), (at_recovery, 8 if early else 2))
                        self.assertEqual(0x03A326 in p.trace, early)
                        writes = [(a & 65535, v) for a, v in p.writes if a & 65535 in (0x0A33, BODY + 2)]
                        level = [(0x0A33, at_recovery[2])] if early or end == 3351 else []
                        self.assertEqual(writes, level + [(BODY + 2, 8 if early else 2)])
                    if t == 3406 and not early:
                        self.assertEqual(0x03A241 in p.trace, start == 3332)
                        self.assertEqual((p.byte(BODY + 53), p.byte(BODY + 2)), (19, 8 if start == 3332 else 2))
                        self.assertIn(0x03A23A, p.trace)
                    if 0x03A519 in p.trace:
                        normal.append(t)
                        self.assertEqual((p.word(shot + 10), position(p, shot)), (0x15, (5659, 1450)))
                        self.assertEqual((p.byte(shot + 4), p.byte(shot + 7)), (210 if t == 3385 else 18, 210))
                    if 0x03A41E in p.trace:
                        special.append(t)
                        self.assertEqual((p.word(shot + 10), position(p, shot)), (0x0615, (5678, 1452)))
                        self.assertEqual((p.byte(shot + 4), p.byte(shot + 7), p.word(shot + 56)), (0, 0, BODY))
                        self.assertNotIn(0x03E0A8, p.trace)
                    if 0x08D9E9 in p.trace:
                        damage.append(t)
                        # Body contact at $03:A0FB surrounds the HP subtraction.
                        self.assertLess(p.trace.index(0x03A0FB), p.trace.index(0x08D9E9))
                        self.assertLess(p.trace.index(0x08D9E9), p.trace.index(0x03A0FF))
                        self.assertEqual(p.word(BODY + 32), 0xCE26)
                    if early and 3398 <= t <= 3474:
                        self.check_linked_shot(t, p)
                self.assertEqual((normal, special), (ordinary, linked))
                self.assertEqual(damage, [3411] if early else [3411, 3503])
                self.assertEqual((p.byte(0xD2), p.byte(0x09FF)), (4, 3) if early else (6, 0))
                self.assertEqual(world(p), (5667, 1471, 5632, 1296))
                if early:
                    self.assertEqual((position(p, BODY), p.word(BODY + 32)), ((5689, 1384), 0xCE30))
                    self.check_emitter_finish(p)
                if start == 3332:
                    self.assertEqual((position(p, BODY), p.byte(BODY + 56), p.byte(shot + 58)), ((5706, 1460), 1, 12))

    def check_emitter_finish(self, p):
        # Follow only the surviving branch. Continue to hold Shot. The next
        # emitter reuses the freed linked slot and its nonzero X fraction.
        d = SHOTS[0]
        for t in range(3504, 3569):
            self.assertEqual(p.byte(0xD2), 4, t)
            play(p, 0x4000)
            if t == 3525:
                self.assertEqual((state(p, d), p.word(d + 10), position(p, d)), ((1, 0, 0, 0), 0x0215, (5648, 1382)))
                self.assertEqual((p.byte(d + 4), p.byte(d + 7), p.byte(d + 17)), (80, 0, 41))
            if 3526 <= t <= 3538:
                self.assertEqual((p.byte(d + 1), p.byte(d + 17)), (4 if t == 3538 else 2, 43))
            if t == 3538:
                self.assertEqual((p.trace.count(0x03A519), p.trace.count(0x03E024)), (3, 3))
                self.assertEqual([p.byte(s + 55) for s in SHOTS[1:4]], [0, 1, 2])
                self.assertEqual([position(p, s) for s in SHOTS[1:4]], [(5648, 1403), (5636, 1402), (5660, 1402)])
                self.assertEqual([(p.byte(s + 4), p.byte(s + 7)) for s in SHOTS[1:4]], [(210, 46), (0, 0), (0, 0)])
            if t == 3539:
                self.assertLess(p.trace.index(0x03DFCA), p.trace.index(0x03E08D))
                self.assertEqual([position(p, s) for s in SHOTS[1:4]], [(5648, 1407), (5633, 1404), (5662, 1404)])
            if t in (3564, 3565):
                self.assertEqual(p.byte(SHOTS[2] + 1), 4 if t == 3564 else 0)
            self.assertEqual(p.byte(0x09FF), 3 if t < 3568 else 0)
        self.assertLess(p.trace.index(0x03A0FB), p.trace.index(0x08D9E9))
        self.assertLess(p.trace.index(0x08D9E9), p.trace.index(0x03A0FF))
        self.assertEqual((p.byte(0xD2), position(p, BODY), p.word(BODY + 32)), (6, (5672, 1438), 0xCE3A))

    def check_linked_shot(self, t, p):
        d = SHOTS[0]
        self.assertEqual(p.byte(BODY + 56), int(t < 3474))
        if 3399 <= t <= 3473:
            self.assertEqual((p.word(d + 10), p.word(d + 56)), (0x0615, BODY))
            self.assertEqual(effect(p)[:4], (23, 19, 0, 132) if t < 3430 else (23, 19, 2, 4))
            self.assertEqual(effect(p)[4:], (max(0, 3430 - t),) * 3)
            self.assertEqual(p.byte(d + 58), 3460 - t if 3430 <= t < 3460 else 0)
        if 3399 <= t <= 3460:
            self.assertEqual((position(p, d), p.word(0xBD), p.word(0xBF)), ((5678, 1452), 230, 0xFF84))
        if 3461 <= t <= 3473:
            n = t - 3460
            x = 5678 * 256 - 256 * n - 8 * n * (n + 1)
            self.assertEqual((p.word(d + 26), p.word(d + 5), p.byte(d + 4)),
                             ((-256 - 16 * n) & 65535, x >> 8, x & 255))
            self.assertEqual((p.word(0xBD), p.byte(d + 1)), (256 + 20 + 5632 - (x >> 8), 4 if t == 3473 else 2))
        if t == 3474:
            self.assertIn(0x03E1B1, p.trace)
            self.assertEqual((state(p, d), effect(p)), ((0, 0, 0, 0), (19, 0, 2, 4, 0, 0, 0)))


    def test_landing_and_volley_use_display_level_after_their_own_gates(self):
        # Supply held Buster input without arm upgrades. Run the real charge
        # clock first. The separate marker, count and timer controls are local.
        for count, level in ((19, 0), (20, 4), (80, 2)):
            charged = arm(self.image, 0)
            charged.put(0x1FD0, 0)
            warm(charged, count)
            self.assertEqual(charge(charged)[2], level)
            for captures in range(4):
                for busy in (0, 1):
                    for call, gate, clock in ((0x03A308, 0x03A321, 0),
                                              (0x03A219, 0x03A23A, 1),
                                              (0x03A219, 0x03A23A, 2)):
                        with self.subTest(level=level, captures=captures, busy=busy, clock=clock):
                            p = deepcopy(charged)
                            p.d = BODY
                            p.put(BODY + 2, 2 if clock else 4)
                            p.put(BODY + 3, 6 if clock else 8)
                            p.put(BODY + 5, p.word(0x09DD) + 1, 2)
                            p.put(BODY + 15, 0x80)
                            p.put(BODY + 19, 2)
                            p.put(BODY + 52, 2)
                            p.put(BODY + 53, clock)
                            p.put(BODY + 56, busy)
                            p.put(0x1F59, captures)
                            p.run(call)
                            reads_level = captures == 3 and busy == 0 and clock != 1
                            self.assertEqual(gate in p.trace, reads_level)
                            action = 8 if level and reads_level else 2
                            step = 0 if action == 8 or not clock else (2 if clock == 1 else 6)
                            self.assertEqual((p.byte(BODY + 2), p.byte(BODY + 3)), (action, step))
                            self.assertEqual((p.byte(BODY + 52), p.byte(BODY + 53)),
                                             (2 - int(clock == 1), max(0, clock - 1)))
                            self.assertEqual((p.m, p.ix, p.d, p.db), (8, 8, BODY, 6))

    def test_busy_unsigned_limits_and_animation_request_capacity(self):
        for side in (0, 64):
            for x in (-1, 0, 47, 48, 199, 200):
                for busy in (0, 1):
                    with self.subTest(side=side, x=x, busy=busy):
                        p = marker(self.image, side, x)
                        p.put(BODY + 3, 0)
                        p.put(BODY + 56, busy)
                        p.run(0x03A3D1)
                        allow = not busy and ((x & 65535) < 200 if side else (x & 65535) >= 48)
                        self.assertEqual(state(p)[2:], (8, 2) if allow else (0, 0))
                        self.assertEqual(0x03A3FA in p.trace, not allow)
                        self.assertEqual(0x03A3D7 in p.trace, not busy)
                        self.assertEqual((p.m, p.ix), (8, 8))

            for first in (0, 7, 8):
                p = marker(self.image, side)
                p.put(BODY + 3, 0)
                for i, d in enumerate(SHOTS):
                    if i < first:
                        p.put(d + 1, 2)  # nonzero routine with status still clear
                    p.put(d + 4, 0xA7)
                    p.put(d + 7, 0xB4)
                p.run(0x03A3D1)
                self.assertEqual((p.word(BODY + 20), p.byte(BODY + 19)), (0xC596, 16))
                requests = []
                for t in range(1, 109):
                    p.run(0x03A401)
                    self.assertEqual((p.m, p.ix), (8, 8))
                    if 0x03A410 in p.trace:
                        requests.append(t)
                        self.assertLess(p.trace.index(0x00851E), p.trace.index(0x00DB1C))
                        self.assertEqual(0x03A41E in p.trace, first < len(SHOTS))
                        self.assertEqual((p.word(BODY + 20), p.byte(BODY + 15)), (0xC5AE, 1))
                    self.assertEqual(p.byte(BODY + 56), int(t >= 46 and first < len(SHOTS)))
                    self.assertEqual(state(p)[2:], (8, 2) if t < 108 else (0, 0))
                self.assertEqual(requests, [46])
                for i, d in enumerate(SHOTS):
                    if i == first:
                        self.assertEqual((p.word(d + 10), p.word(d + 56), p.byte(d + 17)), (0x0615, BODY, side))
                        self.assertEqual((position(p, d), p.byte(d + 4), p.byte(d + 7)),
                                         ((5734 if side else 5678, 1452), 0, 0))
                    else:
                        self.assertEqual((p.byte(d), p.byte(d + 4), p.byte(d + 7)), (0, 0xA7, 0xB4))

    def test_both_horizontal_edges_and_raw_parent_pointer_on_cleanup(self):
        # These small camera-relative displacements put movement one at the
        # last retained position and movement two at the first rejected one.
        for side, x, retained, retired in ((0, 59, 247, 248), (64, 199, 48, 47)):
            p = marker(self.image, side, x)
            p.put(0xC1, 0x13)
            p.run(0x03A401)
            d = SHOTS[0]
            p.d = d
            for t in range(64):
                p.run(0x03E0A8)
                if t == 0:
                    self.assertEqual((p.word(d + 26), p.byte(d + 31)),
                                     (0x0100, 16) if side else (0xFF00, 240))
                    self.assertEqual(p.word(0xBF), 132 if side else 0xFF84)
                if t == 62:
                    self.assertEqual((p.word(0xBD), p.byte(d + 1)), (retained, 2))
                if t == 63:
                    self.assertEqual((p.word(0xBD), p.byte(d + 1)), (retired, 4))
                self.assertEqual(p.byte(BODY + 56), 1)
            # Controlled reuse only. Do not assume the live route can replace
            # the parent during this one-pass retirement boundary.
            p.put(BODY + 10, 0x43)
            p.put(BODY + 56, 0xA7)
            p.put(BODY + 57, 0x38)
            p.put(0xCB, 21)
            p.run(0x03E0A8)
            self.assertLess(p.trace.index(0x03E1B1), p.trace.index(0x00DB67))
            self.assertEqual((p.word(BODY + 56), p.byte(BODY + 10), p.word(d + 56)), (0x3800, 0x43, BODY))
            self.assertEqual((state(p, d), p.m, p.ix), ((0, 0, 0, 0), 8, 8))
            self.assertEqual(effect(p), (19, 0, 2, 4, 21, 0, 0))


    def test_split_requests_obey_capacity_facing_and_ascending_scan_order(self):
        for side in (0, 64):
            for free in ((), (0,), (4,), (1, 2), (0, 4), (0, 1, 2), (4, 5, 6), (0, 4, 7)):
                with self.subTest(side=side, free=free):
                    p = marker(self.image, side)
                    p.put(0x1E60, 1296, 2)
                    parent = SHOTS[3]
                    for i, d in enumerate(SHOTS):
                        if i not in free:
                            p.put(d + 1, 2)
                        p.put(d + 4, 5 + i)
                        p.put(d + 7, 9 + i)
                    p.put(parent, 1, 2)
                    p.put(parent + 10, 0x0215, 2)
                    p.put(parent + 5, 5750, 2)
                    p.put(parent + 8, 1382, 2)
                    p.put(parent + 17, 0x29 | side)
                    p.put(parent + 22, 0x3D)
                    for t in range(13):
                        p.d = 0
                        p.run(0x00D15A, limit=5000)
                        self.assertEqual(p.trace.count(0x03A519), 3 if t == 12 else 0)
                    self.assertEqual(p.trace.count(0x03E024), sum(i > 3 for i in free))
                    self.assertEqual([i for i, d in enumerate(SHOTS) if p.byte(d)], sorted((*free, 3)))
                    self.assertEqual(p.byte(parent + 1), 4)
                    sign = 1 if side else -1
                    for kind, i in enumerate(free):
                        d = SHOTS[i]
                        self.assertEqual((p.word(d + 10), p.byte(d + 55)), (0x0415, kind))
                        self.assertEqual((p.byte(d + 17), p.byte(d + 1)), (0x2B | side, 2 if i > 3 else 0))
                        self.assertEqual(position(p, d), (5750 + sign * (0, 12, -12)[kind], 1402 + int(not kind)))
                        self.assertEqual((p.byte(d + 4), p.byte(d + 7)), (5 + i, 9 + i))
                    p.d = 0
                    p.run(0x00D15A, limit=5000)
                    self.assertEqual((p.byte(parent), p.trace.count(0x03E024)), (0, sum(i < 3 for i in free)))
                    self.assertEqual(p.trace.count(0x03E08D), sum(i > 3 for i in free))
                    for kind, i in enumerate(free):
                        d = SHOTS[i]
                        vx = sign * (0, 722, -722)[kind]
                        vy = -722 if kind else -1024
                        self.assertEqual((p.word(d + 26), p.word(d + 28)), (vx & 65535, vy & 65535))
                        self.assertEqual((p.byte(d + 4), p.byte(d + 7)),
                                         ((5 + i + vx * (i > 3)) & 255, (9 + i - vy * (i > 3)) & 255))


if __name__ == "__main__":
    unittest.main()
