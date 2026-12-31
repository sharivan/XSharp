"""P02 + B167. One early hold, a vertical exit, then a horizontal exit in slot $18B8."""

import os
from pathlib import Path
import unittest

import annotated_routines as asm
from native_x3_b167_tail import (
    ADVANCE, CHECK_X, CHECK_Y, CUT, END, FINAL, RETIRE, RETURN, SITE, START, boundary, instrument, opening,
)
from native_x3_catfish_replay import replay_tasks, vectors
from native_x3_catfish_scenes import FROST, load_scene
from native_x3_frost_detached_damage import LAST
from native_x3_frost_effect_dispatch import RESTRICTED
from native_x3_frost_fragment_probe import FROZEN
from native_x3_frost_schedule import from_pause
from test_x3_b167_frost_managed import AVAILABLE, B2
from test_x3_catfish_managed_arm import ROOT
from test_x3_catfish_managed_frost_charged import BOTH, variants, visits
from test_x3_catfish_managed_frost_earth import point


def native_slot(r):
    if r[SITE]:
        return r[SITE + 10], *point(r, SITE)
    return 0, r[SITE + 4], r[SITE + 7]


@unittest.skipUnless(ROOT and os.environ.get("XSHARP_TEST_ROM_X3"), "Requires private X3 USA and Frost recording")
class NativeTail(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X3")
        cls.scene = load_scene(ROOT, FROST)

    def test_the_early_hold_changes_the_later_dust_reservation(self):
        for suppress in (False, True):
            rows = opening(self.image, self.scene, suppress)
            reads = [t for t, (_, seen) in rows.items() if (RESTRICTED, SITE, 0x88) in seen]
            self.assertEqual(reads, visits((349, 357)))
            self.assertEqual(native_slot(rows[436][0]), (0, 64, 176))
            self.assertEqual(native_slot(rows[439][0])[0], 0 if suppress else 11)
            self.assertEqual(native_slot(rows[443][0])[0], 49 if suppress else 11)
            self.assertEqual(native_slot(rows[468][0]), (0, 64, 240 if suppress else 176))
            if suppress:
                for age in range(25):
                    expected = 73392 - 8 * age * (age + 1)
                    self.assertEqual(native_slot(rows[443 + age][0]), (49, 128320, expected))

    def test_vertical_boundary_preserves_or_omits_a_horizontal_step(self):
        self.assertEqual(native_slot(self.scene.sample(CUT - 1)), (55, 154688, 106448))
        for delta in (0, 47, 48, 64):
            (r, events), (released, _) = boundary(self.image, self.scene, CUT, delta)
            exits = delta >= 48
            y = 352 if exits else 351
            self.assertEqual(events[:-1], (
                (CHECK_X, 16, 8, 20, 0, 648, 128, 1),
                (CHECK_Y, 16, 8, y, 0, 648, 128, 1),
                (RETURN, 16, 8, y, int(exits), 648, 128, 1),
            ))
            self.assertEqual(events[-1][:3], (RETIRE if exits else ADVANCE, 8, 8))
            self.assertEqual(r[0x0A82], int(not exits))
            result = [154688, 106448 + delta] if exits else [154048, 108800 + delta]
            self.assertEqual(point(r, SITE), result)
            self.assertEqual(native_slot(released), (0, result[0] & 255, result[1] & 255))

    def test_left_boundary_one_subpixel_below_and_at_minus_64(self):
        self.assertEqual(native_slot(self.scene.sample(FINAL - 1)), (55, 17856, 67760))
        for delta in (0, 63, 64, 128):
            (r, events), (released, _) = boundary(self.image, self.scene, FINAL, delta)
            exits = delta < 64
            x = 65535 if exits else 0
            self.assertEqual(events[0], (CHECK_X, 16, 8, x, int(exits), 134, 128, 3))
            test_y = () if exits else ((CHECK_Y, 16, 8, 200, 0, 134, 128, 3),)
            self.assertEqual(events[1:-2], test_y)
            self.assertEqual(events[-2], (RETURN, 16, 8, x if exits else 200, int(exits), 134, 128, 3))
            self.assertEqual(events[-1][:3], (RETIRE if exits else ADVANCE, 8, 8))
            self.assertEqual((r[0x0A82], released[0x0A82]), (2 if exits else 3, 2))
            self.assertEqual(bool(r[SITE]), not exits)
            self.assertFalse(released[SITE])


KINDS = {
    "free": 0, "X3GroundDashSpark": 11, "X3DashDust": 49, "X3FrostFragment": 55,
    "CrablasterShellPiece": 43, "EarthCommanderFragment": 43, "X3ArmOrbTrail": 50,
}


def policies(lines):
    states = [{} for _ in range(4)]
    frozen = [[] for _ in range(4)]
    for line in lines:
        if line.startswith("? "):
            _, index, t = line.split()
            frozen[int(index)].append(int(t))
        elif line.startswith("^ "):
            _, index, t, kind, x, y = line.split()
            row, visit = states[int(index)], int(t)
            if visit in row:
                raise ValueError("Duplicate effect owner")
            row[visit] = (KINDS[kind], int(x), int(y))
    # controls() in the stride host keeps the completed update at 828.
    held = set(vectors(FROST)) - {828}
    for row in states:
        if sorted(row) != [t for t in range(START, END + 1) if t not in held]:
            raise ValueError("Missing or unexpected owner observations")
    return states, frozen


@unittest.skipUnless(AVAILABLE, "Requires private X3 USA, Frost recording, initial WRAM and b278f85d Earth projection")
class ManagedTail(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        from managed_clock_control import run_control

        image = asm.load_game("X3")
        cls.scene = load_scene(ROOT, FROST)
        for _, p in replay_tasks(image, cls.scene, 1, START - 1, vectors(FROST), prepare=from_pause):
            start = p.low()
        packet, = (s for name, end, s in variants(image, cls.scene, start) if name == BOTH and end == LAST)
        directory = Path(B2).resolve(strict=True)
        records = [str(directory)] + [FROZEN + " " + packet.partition(" ")[2]] * 4
        cls.states, cls.frozen = policies(run_control(directory, "#define X3_B167\n" + instrument(), records, x3_enemies=True))

    def test_one_hold_controls_both_exit_dates(self):
        first = visits((349, 357))
        later = visits((763, 767), (3962, 3970), (4035, 4043), (4363, 4367))
        self.assertEqual(self.frozen, [[], first, later, first + later])
        for n, row in enumerate(self.states):
            early = n in (1, 3)
            self.assertEqual(row[443][0], 11 if early else 49)
            self.assertEqual(row[468], (0, 64, 176 if early else 240))
            self.assertEqual(row[4189], (55, 154688, 106448 if early else 106512))
            self.assertEqual(row[4190], (55, 154048, 108800) if early else (0, 64, 16))
            self.assertEqual(row[4191], (0, 192, 0) if early else (0, 64, 16))
            self.assertEqual(row[5450][1], 17856 if early else 17984)
            self.assertEqual(row[5451][0], 0 if early else 55)
            self.assertEqual(row[5452][0], 0)

    def test_every_fraction_delta_in_each_pair(self):
        for old, restored in (self.states[:2], self.states[2:]):
            self.assertEqual(len(old), 5419)
            self.assertEqual([t for t in old if old[t][0] != restored[t][0]], visits(
                (358, 382), (396, 402), (408, 410), (428, 435), (439, 467), (4190, 4190), (5451, 5451)))
            for lower, upper, count, expected in ((468, 4189, 3703, (0, 64)), (4190, 5450, 1259, (128, 16))):
                times = [t for t in old if lower <= t <= upper]
                self.assertEqual(len(times), count)
                for t in times:
                    self.assertEqual(tuple((old[t][k] - restored[t][k]) & 255 for k in (1, 2)), expected, t)

    def test_all_holds_match_every_observed_owner_and_retained_coordinate(self):
        hidden = []
        for t, state in self.states[3].items():
            r = self.scene.sample(t)
            expected = native_slot(r)
            if expected[0] == 50 and (expected[1] >> 8, expected[2] >> 8) == (0x7F00 - 1280, 0x7F00 - 896):
                # The two offscreen history words are absolute sentinels.
                expected = 50, expected[1] + (1280 << 8), expected[2] + (896 << 8)
                hidden.append(t)
            self.assertEqual(state, expected, t)
        self.assertEqual(hidden, [1127, 1128])
        self.assertEqual(self.states[3][5033], (43, 173120, 69808))
        self.assertEqual(self.states[3][5092], (0, 64, 128))
        self.assertEqual(self.states[3][5384], (0, 64, 0))
        self.assertEqual(self.states[3][5385], (55, 59456, 56320))
        self.assertEqual(self.states[3][5451], (0, 192, 176))


if __name__ == "__main__":
    unittest.main()
