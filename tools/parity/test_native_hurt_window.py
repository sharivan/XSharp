"""Verify the X2 recoil visits, controls, fixture timing and recorded evidence."""
from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_hurt_window as study


class DurationSource(unittest.TestCase):
    def test_duration_reader_rejects_missing_looping_and_ambiguous_sources(self):
        source = 'sequence = spriteSheet.AddFrameSquence("TakingDamage");\nsequence.AddFrame(0,0,0,0,0,0,2);'
        self.assertEqual(study.durations(source), [2])
        for raw in ("", source*2, source.replace("2);", "0);"), source.replace("2);", "2,true);"),
                    source.replace("2);", "duration);"), source.replace("2);", "Read());")):
            with self.assertRaises(ValueError):
                study.durations(raw)


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class HurtWindowComparison(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.samples = study.native()
        cls.recorded, cls.inputs = study.visits.recorded(study.DEST, study.CASES)

    def test_health_and_recovery_use_separate_clocks(self):
        study.asm.verify(study.documents(self.samples, self.recorded, self.inputs), study.DEST)
        report = study.analyze(self.samples, self.recorded)
        self.assertEqual(sum(row["differentRecoilVisits"] for row in report.values()), 112)
        for key, row in report.items():
            with self.subTest(key=key):
                armor, mode = map(int, key.split("-")[1:])
                cpu = (31, 22)[armor] if mode <= 1 else 6 if mode == 2 else 8
                host = 5 if mode == 3 else 29
                self.assertEqual((row["cpuHP"], row["managedHP"], row["differentHPVisits"]),
                                 (14+armor, 14+armor, 0))
                self.assertEqual((row["cpuEntryVY"], row["managedEntryVY"]),
                                 (-256 if armor else -512, -512))
                self.assertEqual((row["cpuExit"], row["cpuTimerStart"], row["cpuExitAction"]),
                                 (cpu, cpu, 0 if mode <= 1 else 18))
                self.assertEqual((row["managedExit"], row["managedInvincibleStart"]), (host, host))
                self.assertEqual(row["cpuFirstWall"], (None, 6, 6, 8, 8)[mode])
                self.assertEqual(row["managedFirstEvent"], (None, 3, 3, 5, 5)[mode])
                self.assertEqual(row["managedEventAge"], (None, 2, 2, 4, 4)[mode])
                self.assertEqual(row["managedEvents"], int(mode != 0))
                self.assertEqual((row["differentRecoilVisits"], row["firstRecoilDifference"]),
                                 (abs(cpu-host), min(cpu, host)))

    def test_wrong_inputs_or_ambiguous_callbacks_are_not_comparisons(self):
        for i in range(10):
            measured = deepcopy(self.recorded)
            samples = deepcopy(self.samples)
            rows = measured["hurt2-1-3"]
            fields = study.MANAGED.index
            if i == 0:
                rows.pop()
            elif i == 1:
                rows[1][0] = rows[0][0]
            elif i == 2:
                rows[0][fields("x")] += 256
            elif i == 3:
                rows[5][fields("left")] = 0
            elif i == 4:
                rows[4][fields("firstEventAge")] = -1
            elif i == 5:
                rows[7][fields("firstEventAge")] += 1
            elif i == 6:
                rows[7][fields("events")] = 0
            elif i == 7:
                del measured["hurt2-0-3"]
            elif i == 8:
                samples["hurt2-1-3"][5]["wallExit"] = 1
            else:
                rows[3][fields("hurt")] = 2
            with self.subTest(case=i), self.assertRaises(ValueError):
                study.analyze(samples, measured)


if __name__ == "__main__":
    unittest.main()
