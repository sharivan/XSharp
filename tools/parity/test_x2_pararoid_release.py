"""X2 USA Pararoid S-38 armor and release probes."""

import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
from native_probe import M, X
from test_x2_bank04_pararoid import BODY, JUNK, chassis, fixture


ARMOR = 0x0E58
AUX = 0x0F58
SEEDS = {4: 301, 6: 305, 14: 308}
SCENARIOS = ((4, 10), (6, 10), (14, 10), (14, 11))


def _visit(p, clock):
    for a in (0xE9, 0xEA, 0xA4, 0xA5, 0x1F38, 0x09D3):
        p.put(a, 0)
    p.put(0x09CC, clock & 255)
    p.run(0xD1C1, limit=22000)


def _formation(image):
    p = chassis(image, False)
    if (p.word(0x7FCDA3), p.word(ARMOR + 10), p.word(AUX + 10)) != (ARMOR, 0x414, 0x614):
        raise ValueError("Unexpected chassis allocation order")
    # Give all nine children their normal initialization before the parent
    # signals activation. The armor's damage class must be five at this point.
    p.put(BODY, 0)
    p.put(JUNK, 0)
    _visit(p, 0)
    if p.byte(ARMOR + 40) != 5:
        raise ValueError("Uninitialized damage class")
    p.put(JUNK, 1)
    p.d = JUNK
    p.run(0xD211, limit=4000)
    if p.byte(ARMOR + 40) != 3 or 0x048525 not in p.trace:
        raise ValueError("Expected the chassis activation signal")
    return p


def release_visits(image, action, hp, last=285):
    """First arena, full enemy pass and one injected shot. t0 is the hit.

    Stage the combat state at the first fight coordinates of the junk
    fixture. Choose a new RNG seed, leave the action to the ROM and hold
    the camera and player position fixed. No attack is supplied after t0.
    """
    p = _formation(image)
    row = next(r for r in fixture(False) if r[7] == 6)
    if row[:11] != (2799, 189, 2890, 774144, 104064, 0, 128, 6, 0, 255, 2):
        raise ValueError("First combat sample changed")
    for addr, value in ((BODY, 0x201), (BODY + 2, 0x0A0C), (BODY + 5, row[3] >> 8),
                        (BODY + 8, row[4] >> 8), (BODY + 14, 0x8081), (BODY + 17, 0x602),
                        (BODY + 20, 0xAD23), (BODY + 22, 0xC90C), (BODY + 32, 0xC33E),
                        (BODY + 38, 0x2404), (BODY + 57, 0x0404), (0x09DD, row[2]),
                        (0x09E0, 432), (0x09FF, 16), (0x7FCDB7, 36), (JUNK + 2, 6),
                        (JUNK + 55, 0x0202), (JUNK + 26, row[5]), (JUNK + 28, row[6])):
        p.put(addr, value, 2)
    p.put(BODY + 19, 14)
    p.put(JUNK + 4, row[3], 3)
    p.put(JUNK + 7, row[4], 3)
    p.put(JUNK + 39, row[9])
    p.put(ARMOR + 39, hp)
    p.put(0x09D6, SEEDS[action], 2)
    _visit(p, 190)
    lo = next(v for addr, v in p.writes if addr & 65535 == 0x09D6)
    hi = next(v for addr, v in p.writes if addr & 65535 == 0x09D7)
    draw = lo | (hi << 8)
    if (p.byte(JUNK + 3), p.byte(JUNK + 39), p.trace.count(0x048648)) != (action, 0, 1):
        raise ValueError("Unexpected combat decision")
    p.put(0x10D8, 0x0201, 2)
    p.put(0x10E2, 2)
    p.put(0x10DD, 2996, 2)
    p.put(0x10E0, 406, 2)
    p.put(0x10F8, 0xB5EA, 2)
    for t in range(last + 1):
        if t == 1:
            p.put(0x10D8, 0)
        _visit(p, 191 + t)
        yield t, p, draw


def release_samples(image, action, hp, last=285):
    """Retain the distinct lifecycle, body dispatch and allocation clocks."""
    rows = []
    for t, p, draw in release_visits(image, action, hp, last):
        rows.append(dict(t=t, seed=SEEDS[action], draw=draw, action=action,
                         hp=p.byte(ARMOR + 39) & 127, bodyHP=p.byte(BODY + 39) & 127,
                         bodyAction=p.byte(BODY + 2), bodyY=p.word(BODY + 8),
                         armor=p.word(ARMOR), display=p.byte(ARMOR + 14),
                         chassis=p.word(JUNK), age=p.byte(JUNK + 24), signal=p.byte(JUNK + 57),
                         chassisY=(p.word(JUNK + 8) << 8) | p.byte(JUNK + 7),
                         gate=int(0x0485DC in p.trace), request=int(0x0489BC in p.trace),
                         release=int(0x01C918 in p.trace), fall=int(0x04899F in p.trace),
                         contact=int(0x048A5E in p.trace), effect=int(0x048A68 in p.trace),
                         step=int(0x0489DC in p.trace), clear=int(0x048AD2 in p.trace),
                         shot=p.byte(0x10D9)))
    return rows


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class X2PararoidRelease(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")

    def test_release_after_real_selection_and_full_enemy_pass(self):
        for action, hp in SCENARIOS:
            with self.subTest(action=action, hp=hp):
                rows = release_samples(self.image, action, hp, 397 if hp == 10 else 285)
                self.check_release(action, hp, rows)


    def check_release(self, action, hp, rows):
        def events(key):
            return [r["t"] for r in rows if r[key]]
        self.assertEqual(rows[0]["draw"], {4: 816, 6: 820, 14: 823}[action])
        self.assertEqual(events("contact"), [0])
        self.assertEqual({r["bodyHP"] for r in rows}, {36})
        self.assertEqual({r["hp"] for r in rows}, {hp - 10})
        self.assertEqual(rows[0]["shot"], 6 if hp == 10 else 8)
        if hp == 11:
            for key in ("effect", "gate", "fall", "request", "release", "step", "clear"):
                self.assertEqual(events(key), [])
            self.assertTrue(all(r["armor"] == 0x201 for r in rows))
            return
        gate = {4: 122, 6: 138, 14: 1}[action]
        for key, t in (("effect", 0), ("gate", gate), ("fall", gate + 91), ("request", gate + 130),
                       ("release", gate + 131), ("step", gate + 258), ("clear", gate + 259)):
            self.assertEqual(events(key), [t])
        self.assertEqual(rows[0]["signal"], 1)
        self.assertEqual((rows[gate]["chassis"], rows[gate + 1]["age"]), (0x401, 59))
        self.assertEqual([rows[gate + i]["age"] for i in (60, 90, 91, 129, 130, 131, 257, 258)],
                         [30, 0, 39, 1, 128, 127, 1, 0])
        y = rows[gate]["chassisY"]
        for i in range(91, 259):
            self.assertEqual(rows[gate + i]["chassisY"], y + 128 * (i - 90))
        self.assertEqual([rows[gate + i]["bodyAction"] for i in (129, 130, 131)], [12, 14, 4])
        self.assertEqual(rows[gate + 131]["bodyY"], 426)
        # Header expiry and the final display submission are independent.
        self.assertEqual([rows[gate + i]["chassis"] for i in (257, 258)], [0x401, 0])
        self.assertEqual([rows[gate + i]["armor"] for i in (257, 258, 259)], [0x201, 0x401, 0])
        self.assertEqual(rows[gate + 259]["display"], 0x81)

    def part(self, p, slot):
        p.d = slot
        p.p |= M | X
        p.x = p.y = 0
        for a in (0xE9, 0xEA, 0xA4, 0xA5, 0x1F38, 0x09D3):
            p.put(a, 0)
        p.run(0xD211, limit=4000)

    def test_center_queues_pose_and_copies_integer_origin_without_its_fractions(self):
        p = chassis(self.image, False)
        p.put(ARMOR + 4, 127)
        p.put(ARMOR + 7, 64)
        p.put(ARMOR + 53, 0x1F)
        p.put(JUNK + 17, 0x40)
        self.part(p, ARMOR)
        self.assertEqual((p.word(ARMOR + 32), p.word(ARMOR + 49)), (0xC3C5, 0xA523))
        self.assertEqual((p.word(ARMOR + 38), p.byte(ARMOR + 40)), (0x1E02, 5))
        self.assertEqual((p.byte(ARMOR + 17), p.word(ARMOR + 20)), (0x40, 0xB56D))
        for pose, pointer, ticks in ((2, 0xB56D, 15), (4, 0xB549, 7), (6, 0xB554, 3),
                                     (8, 0xB554, 1), (10, 0xB559, 1)):
            p.put(JUNK + 5, 3000 + pose, 2)
            p.put(JUNK + 8, 400 + pose, 2)
            p.put(JUNK + 55, pose)
            p.put(JUNK + 56, 2 if pose != 2 else 4)
            self.part(p, ARMOR)
            self.assertEqual(p.byte(ARMOR + 2), pose)
            self.assertNotIn(0x08C690, p.trace)
            self.assertEqual((p.word(ARMOR + 5), p.word(ARMOR + 8)), (3000 + pose, 400 + pose))
            self.assertEqual((p.byte(ARMOR + 4), p.byte(ARMOR + 7)), (127, 64))
            p.put(JUNK + 56, pose)
            self.part(p, ARMOR)
            self.assertEqual((p.byte(ARMOR + 2), p.word(ARMOR + 20), p.byte(ARMOR + 19)), (0, pointer, ticks))
            self.assertEqual(0x08C690 in p.trace, pose != 8)
            order = [0x08D79A, 0x08D752, 0x08C673, 0x08C9B8, 0xD859]
            self.assertEqual([q for q in p.trace if q in order], order)
        # A stale high header byte prevents the word test from recognizing
        # the missing chassis. A fully empty word schedules retirement.
        p.put(JUNK, 0)
        self.part(p, ARMOR)
        self.assertEqual(p.word(ARMOR), 0x201)
        p.put(JUNK, 0, 2)
        self.part(p, ARMOR)
        self.assertEqual(p.word(ARMOR), 0x401)
        self.assertIn(0x08D79A, p.trace)
        self.part(p, ARMOR)
        self.assertEqual((p.word(ARMOR), p.byte(ARMOR + 14)), (0, 0x81))
        order = [0x00DB5C, 0x08C9B8, 0xD859]
        self.assertEqual([q for q in p.trace if q in order], order)

    def test_subtype_six_waits_for_display_then_uses_the_pre_advance_marker(self):
        p = chassis(self.image, False)
        p.put(JUNK + 14, 0)
        self.part(p, AUX)
        self.assertEqual((p.word(AUX + 1), p.word(AUX + 20), p.byte(AUX + 19)), (2, 0xB572, 5))
        p.put(JUNK + 14, 1)
        self.part(p, AUX)
        self.assertEqual((p.word(AUX + 1), p.byte(AUX + 19)), (0x202, 5))
        p.put(JUNK, 0, 2)
        for n in range(1, 19):
            p.put(JUNK + 5, 2990 + n, 2)
            self.part(p, AUX)
            self.assertEqual(p.word(AUX + 5), 2990 + n)
            self.assertEqual(p.byte(AUX + 1), 4 if n == 18 else 2)
            self.assertEqual(p.byte(AUX + 15), 0x80 if n >= 17 else 0)
            self.assertIn(0x08C673, p.trace)
        self.part(p, AUX)
        self.assertEqual((p.word(AUX), p.byte(AUX + 14)), (0, 0x81))
        self.assertLess(p.trace.index(0xDB5C), p.trace.index(0xD859))

    def test_subtype_six_wait_checks_only_low_header_and_can_leave_wide_indexes(self):
        for visible in (False, True):
            p = chassis(self.image, False)
            p.put(JUNK + 14, 0)
            p.put(JUNK, 0)
            p.put(JUNK + 5, 3022 if visible else 1000, 2)
            self.part(p, AUX)
            self.assertEqual((p.byte(AUX + 1), p.byte(AUX + 2)), (4, 0))
            self.assertEqual((p.ix, p.m, p.byte(AUX + 14)), (8, 8, 0x81) if visible else (16, 8, 0))
