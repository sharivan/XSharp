"""P02 and B167. Recheck the charged receiver in the b278f85d Catfish projection."""

from collections import Counter, defaultdict
import os
from pathlib import Path
import unittest

import annotated_routines as asm
from native_x3_catfish_enemy_control import PROGRAM, native
from native_x3_catfish_replay import replay_tasks, vectors
from native_x3_catfish_scenes import FROST, load_scene, word
from native_x3_frost_detached_damage import BODY as CRAB, HELD, ICE, LAST
from native_x3_frost_receivers import BODY as OWNER, ROTOR
from native_x3_frost_rotor_probe import HIGH, LOW
from native_x3_frost_schedule import INITIAL, from_pause
from test_x3_catfish_managed_arm import ROOT
from test_x3_catfish_managed_frost_charged import BEGIN, BOTH, drops, occupancy, variants, visits
from test_x3_catfish_managed_frost_earth import point
from test_x3_catfish_managed_frost_rotor import CONTROL, FLIGHT
from test_x3_catfish_managed_frost_stride import parse

B2 = os.environ.get("XSHARP_TEST_X3_EARTH_B2_MANAGED")
AVAILABLE = B2 and ROOT and os.environ.get(INITIAL) and os.environ.get("XSHARP_TEST_ROM_X3")


def parse_run(lines):
    result = {}
    events = defaultdict(list)
    for t in range(BEGIN, LAST + 1):
        prefix, hits = next(lines).rsplit(";", 1)
        result[t] = parse(iter([prefix]), t)
        for hit in hits.split("|"):
            if not hit:
                continue
            values = tuple(map(int, hit.split()))
            # A zero record is the legacy late response control. Field 9
            # of a positive record is the extra incoming call in that control.
            if values[0] == 0 or (values[0] > 0 and values[9] != 0):
                raise ValueError("This revision comparison requires native host admission")
            events[t].append(values)
    return result, dict(events)


@unittest.skipUnless(AVAILABLE, "Requires private X3 USA, Frost recording, initial WRAM and b278f85d Earth projection")
class FrostReceiverB2(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        from managed_clock_control import run_control

        image = asm.load_game("X3")
        cls.scene = load_scene(ROOT, FROST)
        for _, p in replay_tasks(image, cls.scene, 1, BEGIN - 1, vectors(FROST), prepare=from_pause):
            start = p.low()
        packet, = (s for name, end, s in variants(image, cls.scene, start) if name == BOTH and end == LAST)
        directory = Path(B2).resolve(strict=True)
        records = [str(directory), *(label + " " + packet.partition(" ")[2] for label in (CONTROL, FLIGHT))]
        lines = iter(run_control(directory, "#define X3_B167\n" + PROGRAM, records, x3_enemies=True))
        cls.actual, cls.hits = parse_run(lines)
        cls.facing, cls.other = parse_run(lines)
        if next(lines, None) is not None:
            raise ValueError("Extra Frost Shield observations")

    def test_the_attached_mode_is_retained_after_both_lethal_returns(self):
        modes = []
        active = 0
        for t, row in self.actual.items():
            r = self.scene.sample(t)
            if not r[HELD] or r[HELD + 10] != 22:
                continue
            active += 1
            shot = row[3][0]
            self.assertEqual(shot[:2], [22, r[HELD + 1]], t)
            if r[HELD + 1] == 6:
                self.assertEqual(shot[2], r[HELD + 2], t)
                self.assertEqual(shot[2], 4)
                self.assertEqual(shot[5], word(r, HELD + 58), t)
                modes.append(t)
        self.assertEqual(active, 1679)
        self.assertEqual(modes, visits((2837, 3165), (3935, 4116)))

    def test_real_receiver_before_owner_and_large_health_after_clear(self):
        self.assertEqual(sorted(self.hits), [2972, 2973, 2974])
        for records in (self.hits, self.other):
            self.assertEqual(records[2972], [(ROTOR, HELD, 5, 15, 1, 1, 1, 12, 0, 0, 0, 1, 6)])
            self.assertEqual(records[2973][0], (OWNER, HELD, 5, 15, 1, 1, 1, 5, 0, 0, 0, 1, 6))
        actors = self.actual[2972][2]
        r = self.scene.sample(2972)
        self.assertEqual(actors[OWNER][:10], native(r, OWNER)[:10])
        self.assertNotIn(ROTOR, actors)
        self.assertFalse(r[ROTOR])
        for address in (LOW, HIGH):
            self.assertEqual(actors[address], [4, 0, 188985, 67917])
            self.assertEqual(actors[address], native(r, address))
        for t in range(2971, 3046):
            r = self.scene.sample(t)
            self.assertEqual(self.actual[t][5], word(r, 0x09D6), t)
            self.assertEqual(self.actual[t][4], drops(r), t)
            self.assertEqual(self.actual[t][8][0], r[0x1FB7] & 31, t)
        self.assertEqual(self.actual[2973][5], 0x6267)
        self.assertEqual(self.actual[3019][4][0][:3], [0x1518, 1, 0])
        self.assertEqual(self.actual[3041][8][0], 13)

    def test_active_facing_changes_two_later_slot_reuses(self):
        # The same flight-only geometry control now runs through the last
        # visit. Compare every emitted category including reserve and RNG.
        affected = {}
        for t, row in self.actual.items():
            other = self.facing[t]
            self.assertEqual(row[:2] + row[3:], other[:2] + other[3:], t)
            delta = {m for m in row[2].keys() | other[2].keys() if row[2].get(m) != other[2].get(m)}
            if delta:
                affected[t] = delta
                r = self.scene.sample(t)
                for m in delta:
                    self.assertEqual(other[2].get(m), native(r, m) if r[m] else None, (t, m))
        self.assertEqual(affected, {2973: {LOW, HIGH}, 2974: {HIGH}, 3027: {LOW}, 3028: {LOW},
                                    3981: {HIGH}, 3982: {HIGH}})
        self.assertEqual([event[0] for event in self.hits[2973][1:]], [-LOW, -HIGH])
        self.assertEqual([event[0] for event in self.hits[2974]], [-HIGH])
        self.assertEqual([event[0] for event in self.other[2974]], [-LOW])
        for t, address, actual, expected in (
                (3027, LOW, [164665, 68685], [164691, 68708]),
                (3981, HIGH, [208979, 51556], [208953, 51533])):
            for visit in (t, t + 1):
                self.assertEqual(self.actual[visit][2][address][2:4], actual)
                self.assertEqual(self.facing[visit][2][address][2:4], expected)

    def test_unrelated_residuals_after_the_rotor(self):
        mismatches = defaultdict(list)
        totals = Counter()
        for t, row in self.actual.items():
            r = self.scene.sample(t)
            if {m: v[:2] for m, v in row[2].items()} != occupancy(r):
                mismatches["active"].append(t)
            if row[5] != word(r, 0x09D6):
                mismatches["rng"].append(t)
            if row[4] != drops(r):
                mismatches["items"].append(t)
            for shot in row[3]:
                totals[shot[0]] += 1
                if shot[0] == 33:
                    self.assertEqual(shot[8:], [22, 15, 9], t)
            if 3166 <= t <= 3275:
                self.assertEqual(row[3][1][3] - point(r, ICE)[0], 4 << 8, t)
        self.assertEqual(totals, {13: 3014, 22: 1739, 33: 243})
        self.assertEqual(mismatches, {
            "active": visits((2973, 2974), (4466, 4466), (5033, 5121)),
            "rng": visits((5032, 5515)),
            "items": visits((5033, 5129))})
        for t in (4466, 5032):
            r = self.scene.sample(t)
            if t == 4466:
                missing = occupancy(r).keys() - self.actual[t][2].keys()
                self.assertEqual(missing, {0x0D58, 0x1398, 0x13D8})
            else:
                self.assertEqual((self.actual[t][2][CRAB][4], native(r, CRAB)[4]), (0, 3))
                self.assertEqual((self.actual[t][5], word(r, 0x09D6)), (38790, 6349))


if __name__ == "__main__":
    unittest.main()
