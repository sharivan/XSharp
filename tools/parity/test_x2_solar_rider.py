"""X2 USA Sole Solar upper contact, rider transport and direction changes in stage 02."""

import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
from test_x2_solar_light import (
    BODY, PHASES, SCENE, SMALL, admit, clear, fork, markers, place, point, solar, stage, tick,
)
from test_x2_croaker_hop import coordinate

PLAYER = 0x09D8
FIELDS = 'visit light phase bodyY256 playerY256 frame command beamY'.split()
TRIALS = ((1312, 0), (1312, 1), (1312, 2), (1313, 0), (1313, 2))


def start(image, x):
    p = stage(image)
    _, controller, _ = markers(image)
    place(p, SMALL, controller)
    event = solar(image)[3]
    admit(p, event, x, 888)
    p.put(PLAYER+7, 33)
    return p


def rider_row(p, t, before, command):
    beam = -1
    if command:
        # The projectile scan has already run, so only a new reservation is in phase 0.
        beams = [a for a in range(0x1318, 0x1518, 64) if p.word(a) == 1 and p.byte(a+10) == 7]
        (slot,) = beams
        beam = p.word(slot+8)
    return [t, before, PHASES[p.word(BODY+2)], coordinate(p, BODY, 8),
            coordinate(p, PLAYER, 8), p.byte(BODY+23) & 127, command, beam]


def blocked(prefix, rows):
    """From the last pre-contact snapshot to the first launch. Advance the actor pool only."""
    p = fork(prefix)
    p.put(0x0A3C, 1)
    output = rows[:52]
    for t in range(53, 207):
        clear(p, t)
        p.put(PLAYER+44, 0)
        p.run(0x00D1C1, limit=3000)
        if 0x08CD2E in p.trace or p.byte(PLAYER+44):
            raise AssertionError("Blocked contact still displaced the player")
        output.append(rider_row(p, t, p.byte(SCENE), 0x5E if 0x07B0B6 in p.trace else 0))
    return output


def ride(image, x):
    p = start(image, x)
    rows, snapshots, contacts = [], {}, []
    for t in range(506 if x == 1312 else 246):
        # Clear just the transient player collision mask. No player physics in this experiment.
        p.put(PLAYER+44, 0)
        row, _ = tick(p, t, 0)
        if t:
            rows.append(rider_row(p, t, row[3], row[10]))
            contacts.append((t, p.byte(BODY+44), p.byte(PLAYER+44), int(0x08CD2E in p.trace),
                             p.byte(PLAYER+39), p.byte(PLAYER+7), p.byte(BODY+26), p.word(BODY+28)))
        if t in (21, 52, 53, 81, 106, 107, 142, 143, 178, 179, 185, 206, 242, 243,
                 263, 264, 265, 266, 284, 305, 404, 444, 445, 446, 503):
            snapshots[t] = fork(p)
    return rows, snapshots, contacts


def rider_samples(image):
    light, s, _ = ride(image, 1312)
    dark, _, _ = ride(image, 1313)
    return {(1312, 0): light, (1312, 1): blocked(s[52], light), (1312, 2): light,
            (1313, 0): dark, (1313, 2): dark}


def contact(prefix, x, y, guard=None):
    p = fork(prefix)
    # Reposition current and previous integer centers together.
    for addr, value in ((0x09DD, x), (0x09E0, y), (0x09FA, x), (0x09FC, y)):
        p.put(addr, value, 2)
    if guard:
        p.put(*guard)
    clear(p, 53)
    p.run(0x00D1C1, limit=3000)
    return (p.word(0x09DD)-x, p.word(0x09E0)-y, p.byte(PLAYER+44), p.byte(BODY+44))


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class SolarRiderTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")

    def test_darkening_after_the_64_step_rise(self):
        rows, states, contacts = ride(self.image, 1313)
        self.assertEqual([r[1] for r in rows], [1]*106 + [3]*139)
        self.assertEqual([r[2] for r in rows[105:]], [4, 13]+[14]*70+[15]*65+[1]*3)
        self.assertIn(0x07FA83, states[106].trace)
        self.assertIn(0x07AF7C, states[107].trace)
        self.assertEqual([r[4] for r in rows[178:242]], [y*256+33 for y in range(860, 924)])
        self.assertFalse(any(r[6] for r in rows))
        self.assertEqual(rows[-1][3:5], [952*256, 923*256+33])
        self.assertEqual([t for t, _, _, carried, *_ in contacts if carried], list(range(53, 244)))
        self.assertEqual({c[4:6] for c in contacts}, {(16, 33)})

    def test_rider_carries_integer_motion_and_changes_every_launch_height(self):
        rows, states, contacts = ride(self.image, 1312)
        self.assertEqual([r[1] for r in rows], [1]*21 + [0]*484)
        self.assertIn(0x07F87E, states[21].trace)
        self.assertEqual(point(states[52], BODY), (1304, 917))
        self.assertEqual(point(states[52], PLAYER), (1312, 888))
        self.assertEqual(contacts[51][1:4], (128, 0, 0))
        self.assertEqual({c[1:6] for c in contacts[52:]}, {(129, 4, 1, 16, 33)})
        self.assertEqual([r[3]-r[4] for r in rows[52:]], [29*256-33]*453)
        ordered = (0x00D217, 0x07AF44, 0x08CCE7, 0x08CD25, 0x07AF47, 0x07B361, 0x08CD3F, 0x08CD46)
        self.assertEqual([pc for pc in states[53].trace if pc in ordered], list(ordered))
        self.assertEqual([(t, rows[t-1][3]//256, contacts[t-1][6:]) for t in
                          (143, 185, 263, 264, 265, 266, 444, 445, 446)], [
            (143, 889, (0, 0xFF00)), (185, 930, (0, 0xFF00)), (263, 952, (0, 0xFF00)),
            (264, 953, (0, 0xFF00)), (265, 953, (1, 0)), (266, 952, (1, 256)),
            (444, 888, (1, 256)), (445, 888, (0, 0)), (446, 889, (0, 0xFF00))])
        self.assertIn(0x07B32C, states[265].trace)
        self.assertIn(0x07B347, states[445].trace)
        self.assertNotIn(0x07B34E, states[185].trace)
        self.assertEqual([(r[0], r[3]//256, r[7]) for r in rows if r[6] == 0x5E],
                         [(206, 930, 925), (305, 935, 930), (404, 893, 888), (503, 924, 919)])
        control = blocked(states[52], rows)
        self.assertEqual({r[4] for r in control}, {888*256+33})
        self.assertEqual(control[-1][6:], [94, 883])
        self._height_and_width(states[52])
        self._fractional_turn(states[142])

    def _height_and_width(self, prefix):
        left = start(self.image, 1296)
        for t in range(53):
            clear(left, t)
            left.put(PLAYER+44, 0)
            left.run(0x00D1C1, limit=3000)
        self.assertEqual(point(left, BODY), (1304, 917))
        for origin, center in ((prefix, -1), (left, 1)):
            self.assertEqual(origin.byte(BODY+17) & 64, 64 if center == -1 else 0)
            for dx in range(-20, 21):
                upper = contact(origin, 1304+dx, 888)
                side = contact(origin, 1304+dx, 917)
                below = contact(origin, 1304+dx, 942)
                if abs(dx-center) > 17:
                    self.assertEqual((upper, side, below), ((0, 0, 0, 128),)*3)
                else:
                    self.assertEqual(upper, (0, -1, 4, 129))
                    self.assertEqual(below, (0, 1, 8, 128))
                    amount = min(6, 17-abs(dx-center))
                    self.assertEqual(side, (-amount, 0, 1, 128) if dx <= center else (amount, 0, 2, 128))
        for dy in range(-42, 43):
            hit = contact(prefix, 1304, 917+dy)
            if -29 <= dy <= -23:
                expected = 0, -min(3, 30+dy), 4, 129
            elif -22 <= dy <= 18:
                expected = 6, 0, 2, 128
            elif 19 <= dy <= 25:
                expected = 0, min(3, 26-dy), 8, 128
            else:
                expected = 0, 0, 0, 128
            self.assertEqual(hit, expected, dy)
        for guard in ((0x0CD8, 64), (0x0A3C, 1), (0x09FF, 0), (0x09FF, 128)):
            self.assertEqual(contact(prefix, 1312, 888, guard), (0, 0, 0, 128))
        self.assertEqual(contact(prefix, 1312, 888, (0x09FF, 129)), (0, -1, 4, 129))

    def _fractional_turn(self, prefix):
        # Controlled change after latching the strength. Player fraction $21 must survive.
        p = fork(prefix)
        p.put(SCENE, 1)
        for i in range(1, 5):
            clear(p, 142+i)
            p.put(PLAYER+44, 0)
            p.run(0x00D1C1, limit=3000)
            self.assertEqual(coordinate(p, BODY, 8), 888*256+i*128)
            self.assertEqual(coordinate(p, PLAYER, 8), (859+i//2)*256+33)
            self.assertEqual(point(p, p.word(BODY+51)), (1304, 920+i//2))
            self.assertEqual(point(p, p.word(BODY+53)), (1304, 888+i//2))
            self.assertEqual((p.byte(BODY+31), p.byte(BODY+60)), (0, i*3))


if __name__ == "__main__":
    unittest.main()
