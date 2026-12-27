"""Keep the per-bank inventory, candidate edges and follow-up evidence independent."""
from pathlib import Path
import sys
import unittest
from unittest.mock import patch

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
import audit_research_symbols as audit
import native_frontier as frontier


def fixture():
    # One relative arm lacks a listing. The long call goes to an unmapped
    # WRAM address. The final RTS does not contribute a fallthrough.
    image = bytes.fromhex("D0 0E 20 10 80 22 48 27 7E 28 EA 60")
    items = {addr: asm.decode(image, addr, 8, 8) for addr in (0x8000, 0x8002, 0x8005, 0x8009, 0x800B)}
    review = asm.Review("X1")
    review.add(dict(id="x1-example", fields=[], pointers=[]), items)
    return review


class FrontierTests(unittest.TestCase):
    def test_documented_and_local_offsets_come_from_the_same_audit(self):
        with self.assertRaisesRegex(ValueError, "full local"):
            audit.audit(None, {}, offset_sets={})
        with self.assertRaisesRegex(ValueError, "empty map"):
            audit.audit(None, {}, include_local=True, offset_sets={"X1": None})

    def test_one_bank_boundary_splits_a_gap_and_preserves_the_last_byte(self):
        review = fixture()
        code = set(review.covered)
        docs = code | {0x10, 0x8001}
        local = docs | {0xFFFE}
        first, second = frontier.bank_inventory(0x10000, review, docs, local)
        self.assertEqual([b["bank"] for b in (first, second)], ["80", "81"])
        self.assertEqual(first["unaccountedFileRanges"],
                         ["00000A..00000A", "00000C..00000F", "000011..007FFF"])
        self.assertEqual(second["unaccountedFileRanges"],
                         ["008000..008000", "008002..00FFFD", "00FFFF..00FFFF"])
        self.assertEqual((first["instructions"], first["otherDocumented"], second["localOnly"]),
                         (11, 1, 1))
        for b in (first, second):
            self.assertEqual(sum(b[k] for k in frontier.GROUPS), 32768)

    def test_reject_overcredit_inconsistent_ranges_and_nonbank_images(self):
        review = fixture()
        code = set(review.covered)
        for size, docs, local in [(0x8000, set(), code), (0x8000, code, set()), (8, code, code),
                                  (0x8000, code, code | {0x8000}), (0x8000, code, code | {-1})]:
            with self.assertRaises(ValueError):
                frontier.bank_inventory(size, review, docs, local)

    def test_missing_transfers_keep_status_separate_from_prior_evidence(self):
        review = fixture()
        for docs, local, expected in [(set(), set(), "unaccounted"), (set(), {16}, "local only"),
                                      ({16}, {16}, "documented byte")]:
            rows = frontier.direct_gaps("X1", 32768, review, review.direct_calls(), docs, local)
            self.assertEqual([(r["target"], r["fileOffset"], r["evidence"]) for r in rows],
                             [("00:8010", "000010", expected), ("7E:2748", None, "unmapped")])
            self.assertEqual(rows[1]["callers"][0]["operation"], "JSL")
            self.assertEqual(rows[1]["callers"][0]["review"], "x1-example")
        self.assertEqual(frontier.destination_state(32768, 32768, set(), set()), "outside image")

    def test_relative_branch_and_unknown_plp_width_do_not_become_direct_calls(self):
        review = fixture()
        rows = frontier.boundary_gaps("X1", review)
        self.assertEqual([(r["target"], r["edges"]) for r in rows],
                         [("00:800A", {"restored P": ["00:8009"]}),
                          ("00:8010", {"branch": ["00:8000"]})])
        del review.code[5]
        first = frontier.boundary_gaps("X1", review)[0]
        self.assertEqual((first["target"], first["edges"]), ("00:8005", {"return site": ["00:8002"]}))

    def test_follow_ups_read_each_title_once_per_batch_run_and_check_every_target(self):
        group = dict(tests="test_example", targets={"X1 00:8000": "x1-example",
                                                   "X1 00:8002": "x1-example"}, title="Example")
        reviews = {"X1": fixture()}
        visits = {("X1", 0x8000): {"test_example.C.test_a"}, ("X1", 0x8002): {"test_example.C.test_b"}}
        with patch.object(asm, "read_note", side_effect=[{"title": "First"}, {"title": "Next"}]) as load:
            for title in ("First", "Next"):
                rows = frontier.follow_ups([group], reviews, visits, lambda *args: {})
                self.assertEqual([(row["title"], row["entry"], row["tests"]) for row in rows],
                                 [(title, "00:8000", ["test_example.C.test_a"]),
                                  (title, "00:8002", ["test_example.C.test_b"])])
            self.assertEqual(load.call_count, 2)
        del visits["X1", 0x8002]
        with patch.object(asm, "read_note", return_value={"title": "Table"}):
            with self.assertRaisesRegex(ValueError, "No passing probe.*00:8002"):
                frontier.follow_ups([group], reviews, visits, lambda *args: {})

    def test_follow_up_requires_execution_in_the_registered_module(self):
        group = dict(tests="test_example", targets={"X1 00:8000": "x1-example"}, title="Example")
        reviews = {"X1": fixture()}
        visits = {("X1", 0x8000): {"test_example.C.test_a", "test_unrelated.C.test_b"}}
        with patch.object(asm, "read_note", return_value={"title": "Table"}):
            rows = frontier.follow_ups([group], reviews, visits, lambda *args: {})
            self.assertEqual(rows[0]["tests"], ["test_example.C.test_a"])
            for bad in [[group, group], [dict(group, tests="test_other")],
                        [dict(group, targets={"X1 80:8000": "x1-example"})]]:
                with self.assertRaises(ValueError):
                    frontier.follow_ups(bad, reviews, visits, lambda *args: {})


if __name__ == "__main__":
    unittest.main()
