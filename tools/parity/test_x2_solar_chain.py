"""X2 USA Strike Chain contact order with a real Sole Solar and two consecutive seekers."""

from typing import NamedTuple
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
from test_x2_solar_flight import (
    BODY, PLAYER, SHOT, WEAPON, Watch, clear, coordinate, counterfire, fork, launch, point, solar, stage,
)
from test_x2_bank01_special import projectile, update
from test_x2_strike_receivers import _fire, _scan
from native_probe import C, M, X


TRIALS = tuple((age, hp, body, unit) for unit in (0, 1) for age, hp, body in (
    (18, 2, 8), (19, 1, 8), (24, 0, 8), (24, 2, 8), (24, 1, 8), (24, 1, 1)))
FIELDS = ("age tipX tipY firstHit seekerLeft firstRoutine openAfterFirst secondHit bodyLeft lastRoutine "
          "impactPhase savedPhase debit drops routine phase movedX timer bodyAlone").split()
REFLECT = ("launchPhase launchSaved impactRoutine impactPhase routine phase movedX movedY timer debit "
           "drops recoveryCommand").split()


def begin(image):
    p = launch(stage(image), solar(image)[0], False, 0)
    counterfire(p, image, 12, 4)
    return p


def hook(p):
    return (p.byte(WEAPON+1), p.byte(WEAPON+2), p.byte(WEAPON+63), p.byte(WEAPON+48),
            *point(p, WEAPON), p.byte(WEAPON+55))


class Scan(NamedTuple):
    receivers: list
    damage: list
    writes: list
    late: tuple
    debit: int
    drops: int
    commands: list


def scan(p, age):
    """Run the weapon, projectile, field and actor scans. The hook also runs in the late weapon pass."""
    clear(p, 212+age)
    if age == 3:
        p.d = PLAYER
        p.run(0x08B711, limit=5000)
        if 0x08B737 not in p.trace or p.byte(WEAPON+10) != 21:
            raise AssertionError("Charged Strike Chain was not admitted")
    receivers, damage, writes, late, commands = [], [], [], [], []
    before = p.word(0x1FC4)

    def observe(pc):
        if pc == 0x08D79A:
            receivers.append((p.d, coordinate(p, p.d, 5), coordinate(p, p.d, 8), *hook(p)))
        if pc == 0x08DAD4:
            damage.append((p.d, p.x, (p.db << 16) + 0xF3A4 + p.y, p.byte(p.d+39), p.m, p.ix))
        if pc == 0x08DB38:
            writes.append((p.d, p.byte(p.d+39), *hook(p)))
        if pc == 0x00CEF1:
            late.append(hook(p))
        if pc == 0x00851E:
            commands.append((p.d, p.a & 255))

    p.trace = Watch(observe)
    p.run(0x00CEAB, stop={0x00CF10}, limit=16000)
    p.trace = list(p.trace)
    return Scan(receivers, damage, writes, late[0], before-p.word(0x1FC4), p.trace.count(0x01A866), commands)


def row(p, age, observed, body_alone):
    first, second = observed.receivers
    if (first[0], second[0]) != (SHOT, BODY):
        raise AssertionError("Receiver order changed")
    touched = [entry[0] for entry in observed.damage]
    routine, phase, _, _, x, _, timer = hook(p)
    return [age, first[7], first[8], int(SHOT in touched), p.byte(SHOT+39) & 127, second[3],
            int(second[6] == 0), int(BODY in touched), p.byte(BODY+39) & 127, *observed.late[:3],
            observed.debit, observed.drops, routine, phase, x, timer, body_alone]


def cases(image):
    """Fork the real encounter before each pass. Ages 18 and 19 and age 24 with 1/8 HP are untouched."""
    p = begin(image)
    samples, visits = {}, {}
    for age in range(1, 38):
        if age in (18, 19, 24):
            # A zero low HP field excludes just the seeker's damage test.
            empty = fork(p)
            empty.put(SHOT+39, empty.byte(SHOT+39) & 128)
            empty_scan = scan(empty, age)
            alone = int(any(d[0] == BODY for d in empty_scan.damage))
            if age == 24:
                samples[age, 0, 8] = row(empty, age, empty_scan, alone)
                for hp, body in ((2, 8), (1, 1)):
                    q = fork(p)
                    if hp == 2:
                        q.put(SHOT+39, 130)
                    if body == 1:
                        q.put(BODY+39, 1)
                    one = scan(q, age)
                    samples[age, hp, body] = row(q, age, one, alone)
        observed = scan(p, age)
        if age in (18, 19, 24):
            samples[age, 2 if age == 18 else 1, 8] = row(p, age, observed, alone)
        visits[age] = observed, hook(p), p.trace, p.word(0x1FC4)
    return samples, visits


def reflection(image, charged):
    """ID $64 at the last included X coordinate in the original test, on the first post-launch visit."""
    p = projectile(image, 21 if charged else 12)
    update(p)
    for _ in range(12 if charged else 3):
        update(p, scheduler=True)
    start = hook(p)
    p.put(BODY, 1)
    p.put(BODY+10, 100)
    p.put(BODY+5, 142 if charged else 139, 2)
    p.put(BODY+8, 94, 2)
    hits, commands = [], []

    def observe(pc):
        if pc == 0x00CEF1:
            hits.append(hook(p))
        if hits and pc == 0x00851E:
            commands.append(p.a & 255)

    p.trace = Watch(observe)
    update(p, scheduler=True)
    if 0x08DB7D not in p.trace or len(hits) != 1 or len(commands) > 1:
        raise AssertionError("Unexpected reflection or scheduler")
    end = hook(p)
    return [*start[1:3], *hits[0][:2], *end[:2], *end[4:7], 1024-(p.word(0x1FC4) & 0x3FFF),
            p.trace.count(0x08DFF5), commands[0] if commands else 0]


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class SolarChainTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")

    def test_tip_at_c525_in_both_directions(self):
        base = stage(self.image)
        event = solar(self.image)[0]
        for left in (False, True):
            initial = launch(base, event, left, 0)
            for charged, radius, shape in ((False, 5, 0xB790), (True, 8, 0xBA17)):
                p = fork(initial)
                p.put(PLAYER + 8, 888, 2)
                for age in range(1, 4):
                    if age == 3:
                        _fire(p, self.image, charged, left)
                    _scan(p, 212 + age, age)
                self.assertEqual((p.word(BODY + 32), p.word(WEAPON + 32)), (0xC525, shape))
                self.assertEqual((p.db, p.byte(BODY + 17) & 64), (6, 0 if left else 64))
                x, y = point(p, BODY)
                x += 1 if left else -1
                y -= 3
                for side in (-1, 1):
                    for beyond in (0, 1):
                        for dx, dy in ((side * (11 + radius + beyond), 0), (0, side * (13 + radius + beyond))):
                            q = fork(p)
                            q.put(WEAPON + 5, x + dx, 2)
                            q.put(WEAPON + 8, y + dy, 2)
                            q.d, q.x, q.p = BODY, WEAPON, (q.p | M) & ~X
                            q.run(0x08D865, limit=500)
                            self.assertEqual(bool(q.p & C), not beyond, (left, charged, dx, dy))

    def test_late_pass_with_the_falling_gun_against_a_seeker_and_its_source(self):
        base = stage(self.image)
        event = solar(self.image)[0]
        for left in (False, True):
            initial = launch(base, event, left, 0)
            for charged in (False, True):
                p = fork(initial)
                p.put(PLAYER + 8, 888, 2)
                writes, releases, debits, drops = [], [], [], []
                tips = []
                energy = 0xDB80
                for age in range(1, 25):
                    if age == 3:
                        _fire(p, self.image, charged, left)
                    turn = _scan(p, 212 + age, age)
                    writes.extend((age, h.receiver, h.hp) for h in turn.hits)
                    if turn.drops:
                        drops.append(age)
                    if not p.byte(BODY + 62):
                        releases.append(age)
                    if age < 3:
                        continue
                    if energy != turn.energy:
                        debits.append((age, energy - turn.energy))
                        energy = turn.energy
                    if p.byte(WEAPON):
                        self.assertEqual(turn.y, 880)
                        tips.append((turn.x - 904) * (-1 if left else 1))
                if charged:
                    expected = [(10, SHOT, 2), (11, SHOT, 1)]
                    expected += [(age, BODY, 27 - age) for age in range(19, 25)]
                    self.assertEqual(tips, [39] * 12 + list(range(33, -22, -6)))
                else:
                    expected = [(8, SHOT, 2), (13, BODY, 8)]
                    self.assertEqual(tips, [39, 39, 39, 35, 31, 31, 27, 23, 19, 15, 15])
                self.assertEqual(writes, expected)
                self.assertEqual(releases, list(range(12 if charged else 9, 20)))
                self.assertEqual(debits, [(age, 16 if charged else 128) for age, _, _ in expected])
                self.assertEqual(drops, [11] if charged else [])
                self.assertEqual(p.byte(BODY + 39) & 127, 2 if charged else 3)

    def test_one_charge_two_late_item_requests_and_the_overwritten_selector(self):
        samples, visits = cases(self.image)
        launch = visits[3]
        order = [0x01A6A4, 0x00D15A, 0x00D1C1, 0x00CEF1, 0x01A6A4, 0x01A746]
        self.assertEqual([pc for pc in launch[2] if pc in order], order)
        self.assertIn(0x01A6DB, launch[2])
        self.assertEqual(launch[3], 0xDB80)
        self.assertEqual(visits[14][1], (2, 2, 2, 0, 968, 878, 18))
        self.assertEqual([k for k, (s, *_) in visits.items() if s.debit], [18, 19, *range(23,30), 36, 37])
        self.assertEqual([k for k, (s, *_) in visits.items() if s.drops], [19, 37])
        for k, (s, tip, trace, energy) in visits.items():
            if k < 4:
                continue
            self.assertEqual(trace.count(0x01A6A4), 1)
            self.assertEqual(s.debit, 16 if s.writes else 0)
            self.assertEqual(s.drops, int(s.late[0] == 6))
            self.assertEqual(trace.count(0x01A874), int(bool(s.writes)))
            self.assertEqual(energy, visits[k-1][3]-s.debit)
            self.assertEqual(tip[3], 0)
            if s.writes:
                self.assertEqual({r[1:3]+r[4:6] for r in s.damage}, {(WEAPON, 0x06F4DD, 8, 16)})
                self.assertLess(trace.index(0x01A874), trace.index(0x01A746))
            if s.drops:
                self.assertLess(trace.index(0x01A868), trace.index(0x01A874))
        self.assertEqual(visits[37][3], 0xDAD0)

        hit, tip, trace, _ = visits[24]
        self.assertEqual(hit.receivers, [
            (SHOT, 235796, 225979, 2, 2, 2, 0, 914, 878, 9),
            (BODY, 231424, 227328, 6, 2, 2, 0, 914, 878, 9)])
        self.assertEqual(hit.writes, [(SHOT, 128, 6, 2, 2, 0, 914, 878, 9),
                                     (BODY, 135, 8, 0, 2, 1, 914, 878, 9)])
        self.assertEqual(hit.commands, [(SHOT, 0x23), (BODY, 0x20)])
        self.assertEqual(tip, (2, 2, 2, 0, 908, 878, 8))
        ordered = (0x08DAD4, 0x08DB31, 0x02D90C, 0x00D1C1, 0x08DAD4, 0x08DB13, 0x08DB23,
                   0x00CEF1, 0x01A86C, 0x01A874, 0x01A894, 0x01A746)
        self.assertEqual([pc for pc in trace if pc in ordered], list(ordered))
        self.assertNotIn(0x01A866, trace)
        self.assertEqual(hit.late, (8, 0, 2, 1, 914, 878, 9))

        self.assertEqual(visits[18][0].receivers[0][1:3], (240928, 225304))
        self.assertEqual(visits[19][0].receivers[0][1:3], (241312, 225304))
        self.assertEqual(samples[18, 2, 8], [18, 950, 878, 1, 1, 8, 0, 0, 8, 8, 0, 2, 16, 0, 2, 2, 944, 14, 0])
        self.assertEqual(samples[19, 1, 8], [19, 944, 878, 1, 0, 6, 1, 0, 8, 6, 2, 2, 16, 1, 2, 2, 938, 13, 0])
        # First receiver absent, surviving, lethal and finally both lethal at the very same weapon position.
        for hp, body, middle in (
                (0, 8, [0, 0, 2, 1, 1, 7, 8, 0, 2, 16, 0]),
                (2, 8, [1, 1, 8, 0, 0, 8, 8, 0, 2, 16, 0]),
                (1, 8, [1, 0, 6, 1, 1, 7, 8, 0, 2, 16, 0]),
                (1, 1, [1, 0, 6, 1, 1, 0, 6, 2, 2, 16, 1])):
            self.assertEqual(samples[24, hp, body], [24, 914, 878, *middle, 2, 2, 908, 8, 1])

    def test_reflection_immediately_after_the_marker_reuses_the_correct_phase(self):
        self.assertEqual(reflection(self.image, False), [2, 0, 4, 0, 10, 0, 125, 94, 16, 128, 0, 0])
        self.assertEqual(reflection(self.image, True), [2, 2, 4, 0, 2, 2, 131, 94, 17, 16, 0, 0])


if __name__ == "__main__":
    unittest.main()
