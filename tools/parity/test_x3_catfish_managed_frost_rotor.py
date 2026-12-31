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
from test_x3_catfish_managed_frost_charged import BEGIN, LIMIT, ORIGINAL, differences, variants
from test_x3_catfish_managed_frost_stride import parse


CONTROL, HIT, RESPONSE, BOTH = "rotor-control", "rotor-hit", "rotor-response", "rotor-both"
MIRROR, FLIGHT = "rotor-mirror", "rotor-flight"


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

    def test_rotor_and_body_receive_their_first_hits_without_an_extra_call(self):
        # Slot, weapon, damage, row 3, overlap, admission, overlap after the
        # visit, prior and actual HP, extra call, final HP, retirement, routine.
        expected = {
            2972: [(ROTOR, SHIELD, 5, 15, 1, 1, 1, 12, 0, 0, 0, 1, 6)],
            2973: [(BODY, SHIELD, 5, 15, 1, 1, 1, 5, 0, 0, 0, 1, 6)]}
        for name, records in self.contacts.items():
            self.assertEqual(records, expected, name)
            for t in range(2971, 2975):
                self.assertEqual(self.rows[name][t][3][0][:3], [22, 6, 4], (name, t))

    def test_receiver_before_owner_and_cleanup_in_the_same_pass(self):
        for name, trial in self.rows.items():
            actors = trial[2972][2]
            self.assertNotIn(ROTOR, actors, name)
            self.assertEqual(actors[LOW], [4, 0, 188985, 67917])
            self.assertEqual(actors[HIGH], actors[LOW])
            self.assertEqual(actors[BODY][9], 5)
        for t in range(2971, 2975):
            ram = self.scene.sample(t)
            actors = self.rows[CONTROL][t][2]
            for m in (ROTOR, LOW, HIGH):
                self.assertEqual(actors.get(m), native(ram, m) if ram[m] else None, (t, m))

    def test_legacy_corrections_are_inert_through_the_next_recovery(self):
        # The hooks in the shared diagnostic still run on historical builds.
        # On the current engine CanHit admits the rotor without intervention.
        current = self.rows[CONTROL]
        for name in (HIT, RESPONSE, BOTH):
            self.assertEqual(differences(self.rows[name], current), {}, name)
            self.assertEqual(self.arcs[name], self.arcs[CONTROL])
        for name, trial in self.rows.items():
            self.assertEqual(trial[2973][5], 25191)
            self.assertEqual(trial[3019][4][0][:3], [0x1518, 1, 0])
            self.assertEqual(trial[3041][8][0], 13)
            for t in range(2972, LIMIT + 1):
                self.assertEqual(trial[t][5], word(self.scene.sample(t), 0x09D6), (name, t))

    def test_zero_late_response_changes_the_native_drop_and_the_current_run_keeps_it(self):
        current = self.rows[CONTROL]
        admitted = rotor_run(ROOT, hit=True, response=True)
        zero = rotor_run(ROOT, hit=True, response=False)
        for t, event in admitted.items():
            self.assertEqual(current[t][5], word(event.ram, 0x09D6), t)
            for m in (ROTOR, LOW, HIGH):
                self.assertEqual(m in current[t][2], bool(event.ram[m]), (t, m))
        self.assertTrue(zero[2972].ram[ROTOR])
        self.assertEqual(word(zero[2973].ram, 0x09D6), 10125)
        self.assertNotEqual(current[2973][5], word(zero[2973].ram, 0x09D6))
        self.assertNotEqual(current[3019][4][0][1], 1 - (zero[3019].ram[0x1523] >> 1))
        self.assertEqual(zero[3041].ram[0x1FB7] & 31, 12)

    def test_scan_center_sign_is_distinct_from_receiver_admission(self):
        self.assertEqual(self.arcs[CONTROL][2973], [
            (-LOW, 1, 0, 738, 265, 738, 259, 770, 271, 713, 255, 733, 289, 3, 0, 0),
            (-HIGH, 0, 1, 738, 265, 714, 241, 738, 265, 713, 255, 733, 289, 3, 1, 0)])
        self.assertEqual(self.arcs[CONTROL][2974], [
            (-LOW, 1, 1, 738, 267, 706, 261, 738, 273, 716, 255, 736, 289, 3, 1, 1)])
        for name in (MIRROR, FLIGHT):
            self.assertEqual(self.arcs[name][2973], [
                (-LOW, 1, 1, 738, 265, 706, 259, 738, 271, 713, 255, 733, 289, 3, 0, 0),
                (-HIGH, 0, 0, 738, 265, 738, 241, 762, 265, 713, 255, 733, 289, 3, 1, 0)])
            self.assertIn(HIGH, self.rows[name][2973][2])
            self.assertNotIn(LOW, self.rows[name][2973][2])
        self.assertEqual(self.arcs[MIRROR][2974], [
            (-HIGH, 0, 1, 738, 267, 714, 243, 738, 267, 716, 255, 736, 289, 3, 0, 1)])
        self.assertEqual(self.arcs[FLIGHT][2974], [
            (-HIGH, 0, 0, 738, 267, 738, 243, 762, 267, 716, 255, 736, 289, 3, 0, 1)])
        self.assertNotIn(HIGH, self.rows[MIRROR][2974][2])
        self.assertIn(HIGH, self.rows[FLIGHT][2974][2])

    def test_last_projection_affects_the_next_use_of_the_same_physical_slot(self):
        live = self.rows[CONTROL]
        self.assertEqual(differences(self.rows[MIRROR], self.rows[FLIGHT]), {2: [2974]})
        self.assertEqual(differences(self.rows[MIRROR], live), {2: [2973, 3027, 3028]})
        self.assertEqual(differences(self.rows[FLIGHT], live), {2: [2973, 2974, 3027, 3028]})
        for t in (3027, 3028):
            expected = native(self.scene.sample(t), LOW)
            self.assertEqual(live[t][2][LOW], expected, t)
            self.assertEqual(expected[2:4], [164691, 68708])
            for name in (MIRROR, FLIGHT):
                self.assertEqual(self.rows[name][t][2][LOW][2:4], [164665, 68685])
