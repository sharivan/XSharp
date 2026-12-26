"""Uniform byte runs must remain unexplained and stop at evidence and bank boundaries."""
from hashlib import sha256
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
import audit_research_symbols as audit
import native_frontier as frontier
import native_gap_survey as gaps


def survey(image, local=(), direct=(), possible=()):
    review = asm.Review("X1")
    banks = frontier.bank_inventory(len(image), review, set(), set(local))
    game = dict(banks=banks, directGaps=direct, possibleSuccessors=possible,
                totals={"unaccounted": len(image)-len(local)})
    return gaps.survey(image, game)


class Survey(unittest.TestCase):
    def test_threshold_partial_runs_and_bank_boundary(self):
        image = bytes([255])*31 + bytes([3])*32 + bytes([4])*(65536-63)
        s = survey(image)
        self.assertEqual(s["remaining"], [dict(fileOffset="000000", highMirror="80:8000", size=31, targets=[])])
        self.assertEqual(s["uniformBytes"], 65536-31)
        first, second, third = s["uniformRuns"]
        self.assertEqual((first["value"], first["size"], first["fileOffset"]), ("03", 32, "00001F"))
        self.assertEqual(first["digest"], sha256(bytes([3])*32).hexdigest())
        self.assertEqual((second["size"], third["size"], third["highMirror"]), (32768-63, 32768, "81:8000"))
        self.assertFalse(list(audit.evidence_ranges(dict(game="X1", gapSurvey=s), "survey")))

    def test_evidence_splits_runs_before_classification_and_targets_use_storage(self):
        image = bytes(32768)
        s = survey(image, local=(31, 64), direct=[dict(fileOffset="000001", target="80:8001")],
                   possible=[dict(fileOffset="000020", target="7E:2680"),
                             dict(fileOffset="00003F", target="80:803F"), dict(fileOffset=None, target="7E:0000")])
        self.assertEqual(s["uniformWithTargets"], 1)
        self.assertEqual(s["remaining"][0]["targets"], ["80:8001"])
        first, second = s["uniformRuns"]
        self.assertEqual((first["targets"], first["size"]), (["7E:2680", "80:803F"], 32))
        self.assertEqual((second["targets"], second["size"]), ([], 32768-65))
        self.assertEqual(s["remainingBytes"] + s["uniformBytes"], 32766)

    def test_no_gaps_and_no_uniform_bytes(self):
        image = bytes(range(256))*128
        all_gap = survey(image)
        self.assertEqual((all_gap["remainingBytes"], len(all_gap["remaining"])), (32768, 1))
        self.assertFalse(all_gap["uniformRuns"])
        empty = survey(image, local=range(32768))
        self.assertFalse(empty["remaining"] or empty["uniformRuns"])

    def test_malformed_overlapping_and_cross_bank_intervals_fail(self):
        for ranges in (["000004..000003"], ["000001..000010", "000010..000020"],
                       ["007FF1..008000"], ["000002..000005"]):
            game = dict(banks=[dict(fileOffset="000000", unaccountedFileRanges=ranges)],
                        directGaps=[], possibleSuccessors=[], totals=dict(unaccounted=32))
            with self.subTest(ranges=ranges), self.assertRaises(ValueError):
                gaps.survey(bytes(65536), game)


if __name__ == "__main__":
    unittest.main()
