"""P02 and P04. Compare incoming X3 rotor damage with late shield interception."""
from functools import cache
from pathlib import Path
import unittest

import annotated_routines as asm
from native_x3_catfish_enemy_control import BIN, PROGRAM, native
from native_x3_catfish_replay import replay_tasks, vectors
from native_x3_catfish_scenes import FROST, load_scene, word
from native_x3_frost_fragment_probe import AVAILABLE, ROOT
from native_x3_frost_receivers import BODY, ROTOR, SHIELD
from native_x3_frost_rotor_probe import HIGH, LOW, rotor_run
from native_x3_frost_schedule import from_pause
from test_x3_catfish_managed_frost_charged import BEGIN, LIMIT, ORIGINAL, differences, variants, visits
from test_x3_catfish_managed_frost_stride import parse


CONTROL, HIT, RESPONSE, BOTH = "rotor-control", "rotor-hit", "rotor-response", "rotor-both"
MIRROR, FLIGHT = "rotor-mirror", "rotor-flight"
MODES = {CONTROL: (False, False), HIT: (True, False), RESPONSE: (False, True),
         BOTH: (True, True), MIRROR: (True, True), FLIGHT: (True, True)}


def decode(output, name):
    rows, contacts, arcs = {}, {}, {}
    for t in range(BEGIN, LIMIT + 1):
        prefix, events = next(output).rsplit(";", 1)
        rows[t] = parse(iter([prefix]), t)
        for row in events.split("|"):
            if not row:
                continue
            values = tuple(map(int, row.split()))
            if values[0] < 0:
                arcs.setdefault(t, []).append(values)
            else:
                contacts.setdefault(t, []).append(values)
    if not contacts:
        raise ValueError(f"Missing rotor records for {name}")
    return rows, contacts, arcs


@cache
def rotor_profiles():
    from managed_clock_control import run_control

    image = asm.load_game("X3")
    scene = load_scene(ROOT, FROST)
    for _, p in replay_tasks(image, scene, 1, BEGIN - 1, vectors(FROST), prepare=from_pause):
        prior = p.low()
    packet, = (line for label, limit, line in variants(image, scene, prior) if label == ORIGINAL and limit == LIMIT)
    directory = Path(BIN).resolve(strict=True)
    runs = {}
    for names in ((CONTROL, HIT), (RESPONSE, BOTH), (MIRROR, FLIGHT)):
        records = [str(directory), *(name + " " + packet.partition(" ")[2] for name in names)]
        output = iter(run_control(directory, PROGRAM, records, x3_enemies=True))
        for name in names:
            runs[name] = decode(output, name)
        if next(output, None) is not None:
            raise ValueError("Unexpected trailing rotor response")
    return runs


@unittest.skipUnless(AVAILABLE, "Requires X3 USA, private Frost Shield, initial WRAM and enemy metadata")
class RotorProfiles(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        profiles = rotor_profiles()
        cls.rows = {name: trial[0] for name, trial in profiles.items()}
        cls.contacts = {name: trial[1] for name, trial in profiles.items()}
        cls.arcs = {name: trial[2] for name, trial in profiles.items()}
        cls.scene = load_scene(ROOT, FROST)

    def test_two_equal_geometry_checks_and_an_admitted_body(self):
        for name, (hit, response) in MODES.items():
            records = self.contacts[name]
            rotor, scan = records[2972]
            # Slot, weapon, base damage, row 3, intersection, CanHit,
            # intersection after the visit, prior and actual HP, extra call,
            # resulting HP, retirement and weapon routine before its late pass.
            self.assertEqual(rotor[:9], (ROTOR, SHIELD, 5, 15, 1, 0, 1, 12, 12))
            self.assertEqual(rotor[9:], (1, 0, 1, 6) if hit else (0, 12, 0, 2))
            self.assertEqual(scan, (0, 3 if response else 0, 1, int(not response)))
            body, = (r for r in records[2973] if r[0] == BODY)
            self.assertEqual(body, (BODY, SHIELD, 5, 15, 1, 1, 1, 5, 0, 0, 0, 1, 6))
            self.assertEqual(sum(r[9] for event in records.values() for r in event if r[0]), int(hit))
            self.assertEqual(self.rows[name][2971][3][0][:3], [22, 2, 4])
            self.assertEqual(self.rows[name][2972][3][0][:3], [22, 2, 4])

    def test_receiver_and_late_response_separately(self):
        for name, (hit, response) in MODES.items():
            actors = self.rows[name][2972][2]
            self.assertEqual(ROTOR in actors, not response)
            self.assertEqual((LOW in actors, HIGH in actors), (hit, hit))
            if hit:
                self.assertEqual(actors[LOW], [4, 0, 188985, 67917])
                self.assertEqual(actors[HIGH], actors[LOW])
            self.assertEqual(actors[BODY][9], 5 if hit else 2)
        for name, expected in ((CONTROL, ({ROTOR}, {ROTOR})), (HIT, ({ROTOR, LOW, HIGH}, {HIGH})),
                               (RESPONSE, ({ROTOR, LOW}, {LOW})), (BOTH, ({HIGH}, {HIGH}))):
            for t, slots in enumerate(expected, 2973):
                self.assertEqual(set(self.rows[name][t][2]) & {ROTOR, LOW, HIGH}, slots)
        for t, expected in enumerate(({LOW, HIGH}, {LOW}, set()), 2972):
            r = self.scene.sample(t)
            self.assertEqual({m for m in (ROTOR, LOW, HIGH) if r[m]}, expected)

    def test_deltas_through_the_next_recovery(self):
        current = self.rows[BOTH]
        shared = ((2972, 2974), (2977, 3018), (3086, 3139))
        self.assertEqual(differences(self.rows[CONTROL], current), {2: visits(*shared)})
        self.assertEqual(differences(self.rows[RESPONSE], current), {
            2: visits(*shared[:2], (3027, 3028), shared[2])})
        self.assertEqual(differences(self.rows[HIT], current), {
            2: visits((2972, 2973), (3027, 3028)), 5: visits((2973, 3277)),
            4: visits((3019, 3044)), 8: visits((3041, 3165)), 3: visits((3252, 3277)),
            1: visits((3253, 3277)), 0: visits((3265, 3277))})
        for name, trial in self.rows.items():
            lone_hit = name == HIT
            self.assertEqual(trial[2973][5], 10125 if lone_hit else 25191)
            self.assertEqual(trial[3019][4][0][:3], [0x1518, int(not lone_hit), 0])
            self.assertEqual(trial[3041][8][0], 12 if lone_hit else 13)

    def test_trial_with_different_late_response_also_changes_the_cpu_drop(self):
        trial = self.rows[HIT]
        zero = rotor_run(ROOT, hit=True, response=False)
        for t, event in zero.items():
            r = event.ram
            self.assertEqual(trial[t][5], word(r, 0x09D6), t)
            self.assertEqual(trial[t][8][0], r[0x1FB7] & 31, t)
            for m in (ROTOR, LOW, HIGH):
                self.assertEqual(m in trial[t][2], bool(r[m]), (t, m))
        for t in (3019, 3041):
            self.assertEqual(trial[t][4][0][1], 1 - (zero[t].ram[0x1523] >> 1))

    def test_scan_center_sign_is_distinct_from_receiver_admission(self):
        lower = (-LOW, 1, 0, 738, 265, 706, 259, 738, 271, 713, 255, 733, 289, 3, 0, 0)
        upper = (-HIGH, 0, 1, 738, 265, 738, 241, 762, 265, 713, 255, 733, 289, 3, 1, 0)
        self.assertEqual(self.arcs[BOTH][2973], [lower, upper])
        for name in (MIRROR, FLIGHT):
            self.assertEqual(self.arcs[name][2973], [
                (-LOW, 1, 1, 738, 265, 738, 259, 770, 271, 713, 255, 733, 289, 3, 0, 0),
                (-HIGH, 0, 0, 738, 265, 714, 241, 738, 265, 713, 255, 733, 289, 3, 1, 0)])
            self.assertEqual(self.contacts[name], self.contacts[BOTH])
            self.assertEqual(self.rows[name][2973][2][LOW], native(self.scene.sample(2973), LOW))
            self.assertNotIn(HIGH, self.rows[name][2973][2])
        self.assertEqual(self.arcs[MIRROR][2974], [
            (-LOW, 1, 1, 738, 267, 738, 261, 770, 273, 716, 255, 736, 289, 3, 0, 1)])
        self.assertEqual(self.arcs[FLIGHT][2974], [
            (-LOW, 1, 0, 738, 267, 706, 261, 738, 273, 716, 255, 736, 289, 3, 0, 1)])
        self.assertIn(LOW, self.rows[MIRROR][2974][2])
        self.assertNotIn(LOW, self.rows[FLIGHT][2974][2])

    def test_last_projection_affects_the_next_use_of_the_same_physical_slot(self):
        live = self.rows[FLIGHT]
        self.assertEqual(differences(self.rows[MIRROR], live), {2: [2974]})
        self.assertEqual(differences(self.rows[BOTH], live), {2: [2973, 2974, 3027, 3028]})
        for t in (3027, 3028):
            expected = native(self.scene.sample(t), LOW)
            self.assertEqual(live[t][2][LOW], expected, t)
            self.assertEqual(expected[2:4], [164691, 68708])
            self.assertEqual(self.rows[BOTH][t][2][LOW][2:4], [164665, 68685])
