"""Validate contact, immunity, source-specific damage and repeatable HP deltas."""
from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_spike_damage as spikes


class SpikeComparison(unittest.TestCase):
    def setUp(self):
        self.rows, self.hashes = spikes.recorded()
        self.events = {(stage, armor, immune): (2, 16 if immune else 15 if armor else 14, 0)
                       for stage in spikes.STAGE.values() for armor in range(3) for immune in (False, True)}

    def test_no_false_agreement_from_incomplete_immune_controls(self):
        for change in (lambda r: r.pop("0-1"), lambda r: r["0-1"].pop(),
                       lambda r: r["1-5"].reverse(), lambda r: r["0-3"][0].__setitem__(0, True)):
            rows = deepcopy(self.rows)
            change(rows)
            with self.assertRaises(ValueError):
                spikes.report(self.events, rows, {})
        for side in (0, 1):
            rows = deepcopy(self.rows)
            for sample in rows[f"{side}-1"]:
                sample[3+side] = 0
            with self.assertRaises(ValueError):
                spikes.report(self.events, rows, {})

    def test_equal_damage_is_valid_and_different_landing_times_do_not_count_as_hp_deltas(self):
        for side, stage in spikes.STAGE.items():
            for mode in range(6):
                hp = self.events[stage, mode//2, bool(mode % 2)][1]
                for sample in self.rows[f"{side}-{mode}"][side:]:
                    sample[1] = hp
        results = spikes.report(self.events, self.rows, {})["cases"]
        self.assertTrue(all(row["deltaHP"] == 0 for row in results))
        self.assertEqual({row["firstLoss"] for row in results}, {1, 2, None})

    @unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Set X3 USA")
    def test_floor_and_wall_on_both_body_levels_and_immunity(self):
        events = spikes.native(spikes.asm.load_game("X3"))
        for key, (raw, hp, barrier) in events.items():
            self.assertEqual((raw, hp), self.events[key][:2])
            self.assertEqual(barrier, 0 if key[2] else (0, 128, 32)[key[1]])
        self.assertEqual(set(self.hashes), set(spikes.FILES))
        spikes.asm.verify(spikes.documents(events, self.rows, self.hashes), spikes.DEST)


if __name__ == "__main__":
    unittest.main()
