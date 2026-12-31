"""ENG-20261231-01. Hold the controller, input, camera and motion constant."""
import os
from pathlib import Path
import unittest

import managed_x3_frost_piece_reservations as r


class Structure(unittest.TestCase):
    def test_each_omission_is_one_death(self):
        for j in range(6, 10):
            mask, end = r.PROFILES[f"without-{r.DEATHS[j]}"]
            self.assertEqual(mask ^ r.PROFILES["four-and-hurt"][0], 1 << j)
            self.assertEqual(end, 3259)

    def test_no_fragment_correction_or_explicit_slot(self):
        for snippet in (r.RESERVE, r.COUNTER, r.RELEASE_CLOCK, r.INJURY, r.RELEASE):
            for token in ("0x18", "0x19", "FrostFragment", "ObserveFragment", "fxMem", "SetValue", "Origin ="):
                self.assertNotIn(token, snippet)
        self.assertIn("ordinary.Origin", r.RESERVE)
        self.assertIn("TryAllocate", r.COUNTER)
        self.assertIn("impact.ApplyFractions", r.RELEASE_CLOCK)

    def test_counter_uses_no_absolute_observations(self):
        for t in (*r.DEATHS, 3187, 3204, 3565, 3582):
            self.assertNotIn(str(t), r.COUNTER + r.RELEASE_CLOCK)
        self.assertEqual([m >> 15 for m, _ in r.AGES.values()], [4, 5, 6])
        self.assertTrue(all(m & 0x1FFF == 0x1FFF for m, _ in r.AGES.values()))

    def test_unknown_or_truncated_record_is_rejected(self):
        for rows in ([], ["~ 1 5515"], ["~ 0 5515", "! 291 0 4"]):
            with self.assertRaises(ValueError):
                r.results(["original"], rows)


@unittest.skipUnless(all(os.getenv(key) for key in ("XSHARP_TEST_X3_FROST_PIECES",
                     "XSHARP_TEST_ROM_X3", "XSHARP_TEST_X3_CAPTURES",
                     "XSHARP_TEST_X3_FROST_INITIAL_WRAM")), "Requires private Frost control and .NET 9")
class Reservations(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.scene, cls.trials = r.run(Path(os.environ["XSHARP_TEST_X3_FROST_PIECES"]))
        cls.delta = r.check(cls.scene, cls.trials)

    def test_positions_and_slots_before_counts(self):
        self.assertEqual(self.delta["original"].lengths(), (92, 83, 67, 1))
        self.assertEqual(self.delta["last-two"].lengths(), (92, 82, 67, 1))
        self.assertEqual(self.delta["ten"].lengths(), (67, 67, 67, 1))
        self.assertEqual(self.delta["hurt-only"].lengths(), (94, 85, 69, 0))
        for name in ("four-and-hurt", "ten-and-hurt"):
            self.assertEqual(self.delta[name].lengths(), (0, 0, 0, 0))

    def test_two_late_explosions_leave_earlier_fractions(self):
        for name, y in (("original", (0xA0, 0x70)), ("last-two", (0x60, 0x70)),
                        ("four-and-hurt", (0x20, 0xB0))):
            born = r.created(self.trials[name], 3166)
            self.assertEqual(tuple(s for s, _, _ in born), r.host.FIRST)
            self.assertEqual(tuple(b for _, _, b in born), (0x20, 0xB0, *y))
            self.assertEqual(tuple(a for _, a, _ in born), (0, 0x90, 0x60, 0))

    def test_player_takes_a_slot_before_the_explosion_releases(self):
        trace = [a for a in self.trials["four-and-hurt"].rows if a.t == 3162 and a.slot in (0x18D8, 0x1918)]
        self.assertEqual([(a.stage, a.kind, a.slot) for a in trace],
                         [("player", "X3GroundDashSpark", 0x1918), ("end", "-", 0x18D8)])

    def test_hurt_alone_restores_only_the_count(self):
        partial = self.trials["hurt-only"]
        self.assertEqual(r.markers(partial), ((3187, 3204, 0x18D8, 0x40, 0x80),))
        self.assertEqual(tuple(s for s, _, _ in r.created(partial, 3191)), (0x18F8, 0x1918, 0x19D8, 0x19F8))
        fixed = self.trials["four-and-hurt"]
        self.assertEqual(r.created(fixed, 3191), ((0x18D8, 0x40, 0x80), (0x1918, 0, 0x20),
                                                (0x19D8, 0x80, 0xD0), (0x19F8, 0, 0xF0)))

    def test_leave_one_out_keeps_fraction_and_slot_errors_separate(self):
        for death, counts, start in ((2838, (75, 34, 0, 0), 3166), (2904, (55, 14, 0, 0), 3191),
                                     (3019, (75, 18, 0, 0), 3166)):
            d = self.delta[f"without-{death}"]
            self.assertEqual((d.lengths(), d.full[0]), (counts, start))
        self.assertEqual(r.created(self.trials["without-2904"], 3191)[2], (0x19D8, 0x80, 0x90))
        self.assertEqual(self.delta["without-3140"].members[0], 3191)

    def test_spawning_and_advancing_are_different(self):
        accelerated = self.trials["advance"]
        self.assertEqual(r.added(accelerated)[-1], (3140, 3161, 0x18D8))
        self.assertEqual(r.markers(accelerated), ((3187, 3204, 0x18D8, 0x40, 0x40),))
        self.assertEqual(self.delta["advance"].members[0], 3191)
        self.assertEqual(r.created(accelerated, 3191)[0], (0x18F8, 0x60, 0x80))

    def test_two_observed_recoil_markers(self):
        expected = r.native_owners(self.scene)
        self.assertEqual(len(expected), 15)
        self.assertEqual(r.host_owners(self.trials["age-5"]), expected)
        for age in (4, 5, 6):
            trial = self.trials[f"age-{age}"]
            self.assertEqual([t for t, a, held, _ in trial.counters if not held and a == age],
                             [3182+age, 3560+age])
            self.assertEqual(r.markers(trial), ((3182+age, 3199+age, 0x18F8, 0x60, 0x80),
                                                (3560+age, 3577+age, 0x18D8, 0x40, 0x90)))

    def test_report(self):
        self.assertEqual(r.DOC.read_text(encoding="utf-8"), r.render(self.scene, self.trials))


if __name__ == "__main__":
    unittest.main()
