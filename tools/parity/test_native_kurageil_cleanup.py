"""Validate the recorded .NET controller study without any private images."""
from copy import deepcopy
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_kurageil_cleanup as study


class KurageilCleanup(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.native = study.native()
        cls.rows, cls.inputs = study.visits.recorded(study.DEST, study.CASES)

    def test_rebuild_and_check_probe_and_report_hashes(self):
        for name, text in study.documents(self.native, self.rows, self.inputs).items():
            self.assertEqual((study.DEST/name).read_text(encoding="utf-8"), text)
        for f in study.FILES:
            if f.startswith(("tools/parity/native_kurageil", "tools/parity/test_x3_kurageil", "docs/parity/")):
                self.assertEqual(self.inputs[f], study.asm.source_sha256(study.asm.ROOT/f))

    def test_relative_endpoints_and_three_defeat_passes(self):
        result = study.analyze(self.native, self.rows)
        self.assertEqual(len(result), 20)
        for key, r in result.items():
            with self.subTest(case=key):
                self.assertEqual((r["nativeChoice"], r["controllerChoice"]), (98, 96))
                self.assertEqual(r["nativeElapsed"], r["controllerElapsed"])
                fields = r["fields"]
                self.assertEqual([fields[k] for k in ("full", "active", "bodyX")], [64, 66, 256])
                if key.endswith("normal"):
                    self.assertEqual((fields["phase"], fields["timer"], fields["fighting"]), (2, 112, 1))
                    self.assertEqual(r["controllerClose"], r["selector"])
                    self.assertEqual(fields["shot"]-96, (67, 67, 47, 73, 73)[fields["role"]-1])
                else:
                    self.assertEqual((fields["phase"], fields["timer"], fields["fighting"]), (8, 0, 0))
                    self.assertEqual(r["controllerClose"], -1)

    def test_only_the_already_open_lower_right_port_stays_changed(self):
        result = study.analyze(self.native, self.rows)
        changed = {k: r["nativeWordsLeft"] for k, r in result.items() if not r["finalMatchesIdlePolicy"]}
        self.assertEqual(changed, {"kurageil_5_next": 30, "kurageil_5_after": 30})
        self.assertEqual([result[f"kurageil_5_{e}"]["fields"]["before"]
                          for e in ("normal", "at", "next", "after")], [4, 0, 4, 4])
        self.assertEqual([result[f"kurageil_{i}_after"]["selector"] for i in range(1, 6)], [5, 6, 9, 7, 6])

    def test_reject_changed_pages_and_ambiguous_case_records(self):
        for index in (0, 4, 5, 6, 11, 17, 18, 49, 50, 81):
            rows = deepcopy(self.rows)
            rows["kurageil_5_next"][0][index] ^= 1
            with self.subTest(index=index), self.assertRaises(ValueError):
                study.analyze(self.native, rows)
        rows = deepcopy(self.rows)
        rows.pop("kurageil_1_at")
        with self.assertRaises(ValueError):
            study.analyze(self.native, rows)
        rows = deepcopy(self.rows)
        rows["kurageil_3_normal"] *= 2
        with self.assertRaises(ValueError):
            study.analyze(self.native, rows)


if __name__ == "__main__":
    unittest.main()
