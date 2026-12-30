"""P02 and P04. A late projectile response can differ from the incoming receiver row."""
import os
import unittest

from native_x3_catfish_scenes import FROST, load_scene, word
from native_x3_frost_receivers import BODY, ROTOR
from native_x3_frost_rotor_probe import HIGH, LOW, Scan, rotor_run


ROOT = os.environ.get("XSHARP_TEST_X3_CAPTURES")


@unittest.skipUnless(ROOT and os.environ.get("XSHARP_TEST_ROM_X3"), "Requires X3 USA and Frost Shield")
class RotorDamage(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.scene = load_scene(ROOT, FROST)
        cls.data = {(hit, response): rotor_run(ROOT, hit=hit, response=response)
                    for hit in (False, True) for response in (False, True)}

    def test_early_receiver_and_late_scan_have_independent_outcomes(self):
        prior = self.scene.sample(2971)
        self.assertEqual((prior[ROTOR + 10], prior[ROTOR + 38], prior[ROTOR + 39], prior[ROTOR + 40]),
                         (3, 0, 12, 3))
        for (hit, response), run in self.data.items():
            first = run[2972]
            state = first.ram
            self.assertEqual(first.responses, ((3, 3 if response else 0),))
            self.assertEqual((state[ROTOR + 39], state[ROTOR + 40]), (128 if hit else 12, 3))
            self.assertEqual(first.clears, (ROTOR,) if response else ())
            self.assertEqual((state[ROTOR], state[BODY + 2]), (int(not response), 4 if hit else 2))
            self.assertEqual((state[LOW], state[HIGH]), (int(hit), int(hit)))
            self.assertEqual([t for t, r in run.items() if r.responses],
                             [2972] if response else [2972, 2973] if hit else [2972, 2973, 2974])
            self.assertEqual([run[t].ram[ROTOR] for t in range(2972, 2976)],
                             [0] * 4 if response else [1, 1, 0, 0] if hit else [1, 1, 1, 0])

    def test_horizontal_miss_precedes_the_upper_slot_at_the_same_position(self):
        actual = self.data[True, True]
        self.assertEqual(actual[2972].scans, (Scan(ROTOR, 0xD14D, (22, 19), (21, 19), 1),))
        self.assertEqual(actual[2973].scans, (Scan(LOW, 0xD15F, (26, 31), (), 0),
                                             Scan(HIGH, 0xD173, (22, 3), (29, 19), 1)))
        self.assertEqual(actual[2974].scans, (Scan(LOW, 0xD15F, (26, 4), (23, 5), 1),))
        self.assertEqual([actual[t].clears for t in (2972, 2973, 2974)], [(ROTOR,), (HIGH,), (LOW,)])
        first, second = actual[2973].ram, actual[2974].ram
        for m in (LOW, HIGH):
            self.assertEqual((word(first, m + 5), word(first, m + 8)), (2018, 1161))
        self.assertEqual([first[m + 17] & 64 for m in (LOW, HIGH)], [0, 64])
        self.assertEqual(second[LOW + 17] & 64, 64)

    def test_pending_explosion_consumes_four_extra_draws_and_changes_the_drop(self):
        positive, zero = self.data[True, True], self.data[True, False]
        self.assertEqual((positive[2973].draws, zero[2973].draws), (1, 5))
        self.assertEqual((word(positive[2973].ram, 0x09D6), word(zero[2973].ram, 0x09D6)), (0x6267, 0x278D))
        for t in range(2973, 3046):
            self.assertNotEqual(word(zero[t].ram, 0x09D6), word(self.scene.sample(t), 0x09D6), t)
        for r, kind in ((self.scene.sample(3019), 0), (zero[3019].ram, 2)):
            self.assertEqual((r[0x1518], r[0x1522], r[0x1523]), (1, 2, kind))
        self.assertEqual([r[0x1FB7] & 31 for r in (self.scene.sample(3041), zero[3041].ram)], [13, 12])
