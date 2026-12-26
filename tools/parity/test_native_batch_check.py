"""Keep selective instruction checks as strict as the global follow-up register."""
from types import SimpleNamespace
import unittest
from unittest.mock import patch

import native_batch_check as partial


def batch(key="X3 7E:2388", name="test_native_relocation", owner="x3-service-7e2388"):
    return dict(title="Copied code", tests=name, targets={key: owner})


class Subsets(unittest.TestCase):
    def test_keeps_all_groups_for_a_module_in_schedule_order(self):
        rows = [batch(), batch("X1 80:801F", "test_other"), batch("X2 7E:23C0")]
        self.assertEqual(partial.select(rows, ["test_native_relocation"]), [rows[0], rows[2]])

    def test_checks_duplicates_outside_the_request(self):
        with self.assertRaisesRegex(ValueError, "Duplicate scheduled target"):
            partial.select([batch(), batch(name="test_other")], ["test_native_relocation"])

    def test_rejects_empty_and_unsafe_module_requests(self):
        for names in ([], ["test_x", "test_x"], ["test_missing"], ["test_x.py"], ["test_x.a"]):
            with self.subTest(names=names), self.assertRaises(ValueError):
                partial.select([batch(name="test_x")], names)

    def test_requires_targets_and_reserves_original_probes(self):
        for name, row in (("test_input", dict(tests="test_input", targets={})),
                          (partial.queue.PROBES[0], batch(name=partial.queue.PROBES[0]))):
            with self.subTest(name=name), self.assertRaisesRegex(ValueError, "follow-up"):
                partial.select([row], [name])

    def test_missing_modules_fail_before_loading_the_listing(self):
        with self.assertRaisesRegex(ValueError, "under tools/parity"):
            partial.check({}, [batch(name="test_deliberately_absent_module")])

    def test_reports_both_copy_sites_together(self):
        rows = [batch("X3 08:8388"), batch("X2 08:83C0")]
        with self.assertRaises(ValueError) as caught:
            partial.diagnose(rows, {g: SimpleNamespace(by_note={}) for g in ("X2", "X3")}, {})
        errors = str(caught.exception).splitlines()
        self.assertEqual(len(errors), 2)
        for message, pc in zip(errors, ("7E:2388", "7E:23C0")):
            self.assertIn("Missing exact instruction", message)
            self.assertIn("WRAM copy at " + pc, message)

    def test_same_pc_in_another_suite_cannot_cover_a_target(self):
        source = partial.asm.storage("X3", 0x7E2388)
        reviews = {"X3": SimpleNamespace(by_note={"x3-service-7e2388": {
            source: SimpleNamespace(bus=source, m=8, x=8)}})}
        hits = {("X3", 0x7E2388): {"test_native_relocation_extra.Tests.test_wrong"}}
        with self.assertRaisesRegex(ValueError, "No passing probe"):
            partial.diagnose([batch()], reviews, hits)
        hits["X3", 0x7E2388].add("test_native_relocation.Tests.test_right")
        with patch.object(partial.queue, "local_flow", return_value={}):
            self.assertIsNone(partial.diagnose([batch()], reviews, hits))

    def test_counts_cases_and_requested_sites_separately(self):
        with patch.object(partial.asm, "compile_notes"), \
                patch.object(partial.queue.native_execution, "Execution"), \
                patch.object(partial.queue, "trace_cases", return_value=({}, 3)) as trace, \
                patch.object(partial, "diagnose") as check:
            groups = [batch(), batch("X2 7E:23C0")]
            self.assertEqual(partial.check({}, groups), (3, 2))
            self.assertEqual(trace.call_args.args[1], ["test_native_relocation"])
            check.assert_called_once_with(groups, {}, {})


if __name__ == "__main__":
    unittest.main()
