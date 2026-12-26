"""Check exact operands, width interpretations and condition decisions in the probe ledger."""
from pathlib import Path
import sys
from types import SimpleNamespace
import unittest
from unittest.mock import patch

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
import native_execution as execution
import native_review_queue as queue
from native_probe import Probe

# LDA #$00 at M=8, NOP, BNE to the distant RTS, two NOPs and RTS.
IMAGE = bytes.fromhex("A9 00 EA D0 02 EA EA 60")


def make_review():
    review = asm.Review("X1")
    for name, starts, m in [("x1-first", (0, 2, 3, 7), 8), ("x1-another", (2,), 16)]:
        items = {0x8000 + i: asm.decode(IMAGE, 0x8000 + i, m, 8) for i in starts}
        review.add(dict(id=name, fields=[], pointers=[]), items)
    return review


class ExecutionTests(unittest.TestCase):
    def setUp(self):
        self.execution = execution.Execution({"X1": make_review()})

    def test_unreviewed_runs_are_not_credited_and_only_the_observed_condition_counts(self):
        class Pass(unittest.TestCase):
            def test_entry(self):
                Probe(IMAGE, db=0).run(0x8000)

        with patch.object(queue.importlib, "import_module", return_value=SimpleNamespace(Example=Pass)):
            visits, tests = queue.trace_cases({"X1": IMAGE}, ["example"], self.execution)
        self.assertEqual({addr for _, addr in visits}, {0x8000, 0x8002, 0x8003, 0x8007})
        report = self.execution.report([dict(review="x1-first")], tests)
        item = report["games"]["X1"]
        self.assertEqual((item["instructions"], item["reached"], item["matchingWidths"]), (4, 4, 4))
        self.assertEqual(item["reviews"]["x1-another"]["matchingWidths"], 0)
        self.assertEqual(item["reviews"]["x1-another"]["reached"], 1)
        self.assertEqual((item["observed"], item["bothDirections"]), (1, 0))
        missing, = item["partialBranches"]
        self.assertEqual((missing["unseenOutcome"], missing["canonicalNext"]), ("taken", "00:8007"))
        gap, = item["candidateRuns"]
        self.assertEqual((gap["entry"], gap["length"], gap["count"]), ("00:8005", 2, 2))
        self.assertIn("[x1-first]", execution.render(report)["execution.md"])

    def test_fixed_length_in_another_width_matches_the_opcode_but_only_one_listing(self):
        self.assertTrue(self.execution.record("X1", asm.decode(IMAGE, 0x8002, 16, 8), 0, "t"))
        self.assertTrue(self.execution.record("X1", asm.decode(IMAGE, 0x8007, 16, 16), 0, "t"))
        item = self.execution.game_report("X1", [])
        self.assertEqual((item["reached"], item["matchingWidths"]), (2, 1))
        self.assertEqual(item["reviews"]["x1-first"]["matchingWidths"], 0)
        self.assertEqual(item["reviews"]["x1-another"]["matchingWidths"], 1)

    def test_an_extra_immediate_byte_or_entry_in_an_operand_requires_review(self):
        self.assertFalse(self.execution.record("X1", asm.decode(IMAGE, 0x8000, 16, 8), 0, "t"))
        self.assertFalse(self.execution.record("X1", asm.decode(IMAGE, 0x8001, 8, 8), 0, "t"))
        item = self.execution.game_report("X1", [])
        self.assertEqual((item["reached"], item["openStarts"]), (0, 2))
        self.assertEqual([r["reason"] for r in item["candidateRuns"]], ["operand length", "inside instruction"])

    def test_physical_aliases_and_repeated_runs_do_not_inflate_branch_counts(self):
        branch = asm.decode(IMAGE, 0x8003, 8, 8)
        self.execution.record("X1", branch, 2, "t")
        self.execution.record("X1", branch, 2, "u")
        self.assertEqual(self.execution.game_report("X1", [])["partialBranches"][0]["canonicalNext"], "00:8005")
        self.execution.record("X1", branch._replace(bus=0x808003), 1, "v")
        item = self.execution.game_report("X1", [])
        self.assertEqual((item["reached"], item["observed"], item["bothDirections"]), (1, 1, 1))
        self.assertEqual(item["partialBranches"], [])
        with self.assertRaisesRegex(ValueError, "conditional result"):
            self.execution.record("X1", branch, 0, "w")


if __name__ == "__main__":
    unittest.main()
