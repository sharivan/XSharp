"""Require real hazard contacts and distinguish request values from admitted damage."""
from copy import deepcopy
import json
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_spike_profiles as profiles


@unittest.skipUnless(all(os.environ.get("XSHARP_TEST_ROM_"+g) for g in profiles.GAMES), "Set X1, X2, X3 USA")
class SpikeProfiles(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.events = profiles.native()
        cls.samples, cls.hashes = profiles.visits.recorded(profiles.DEST, profiles.CASES)

    def test_coverage_of_each_source_game_and_each_protection_level(self):
        docs = profiles.documents(self.events, self.samples, self.hashes)
        self.assertEqual(json.loads(docs["comparison.json"])["outcomes"]["comparisons"], 60)
        for (game, _, _, armor, immune), (request, hp, *_) in self.events.items():
            self.assertEqual(request, 8 if game == "X1" else 2)
            self.assertEqual(hp, 16 if immune else 16 - (request >> armor))
        profiles.asm.verify(docs, profiles.DEST)

    def test_no_missing_surfaces_or_inactive_immune_controls(self):
        incomplete = dict(self.events)
        incomplete.pop(("X2", 9, "up", 0, False))
        with self.assertRaises(ValueError):
            profiles.analyze(incomplete, self.samples)
        for side, flag in profiles.FLAGS.items():
            broken = deepcopy(self.samples)
            for row in broken[f"profile-x1-{side}-1"]:
                row[flag] = 0
            with self.assertRaises(ValueError):
                profiles.analyze(self.events, broken)

    def test_identical_hp_valid_even_if_other_managed_samples_change(self):
        matching = deepcopy(self.samples)
        for (game, _, side, armor, immune), (_, hp, *_) in self.events.items():
            matching[f"profile-{game.lower()}-{side}-{2*armor+immune}"][-1][1] = hp
        docs = profiles.documents(self.events, matching, self.hashes)
        report = json.loads(docs["comparison.json"])["outcomes"]
        self.assertEqual(report["different"], 0)
        self.assertEqual(len(report["directControls"]), 4)


if __name__ == "__main__":
    unittest.main()
