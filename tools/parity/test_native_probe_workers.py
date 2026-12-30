"""Exercise exact fetch and test attribution across the optional parallel reduction."""
from collections import defaultdict
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
import native_probe_workers as workers
import native_review_queue as queue


class Evidence:
    def __init__(self):
        self.shapes = {}

    def record(self, game, ins, mask, test):
        shape = game, ins.bus, ins.raw, ins.m, ins.x
        row = self.shapes.setdefault(shape, [test, 0])
        row[1] |= mask
        return ins.m == 8


class WorkerTests(unittest.TestCase):
    def test_union_preserves_first_witness_and_rejects_unmatched_fetches(self):
        samples = workers.Observations({("X1", 0x808000)})
        branch = asm.decode(bytes.fromhex("D0 00"), 0x808000, 8, 8)
        samples.record("X1", branch, 2, "one.test_a")
        samples.record("X1", branch, 1, "one.test_b")
        samples.record("X1", branch._replace(m=16), 1, "one.wrong_mode")
        samples.record("X2", branch, 1, "one.other_game")
        samples.record("X1", branch._replace(bus=0x008000), 1, "one.mirror")
        first = Evidence()
        visits, count = workers.reduce_results([(5, samples.events.values())], first)
        self.assertEqual(count, 5)
        self.assertEqual(visits, {("X1", 0x808000): {"one.test_a", "one.test_b"}})
        self.assertEqual(len(first.shapes), 4)
        self.assertEqual(first.shapes["X1", 0x808000, branch.raw, 8, 8], ["one.test_a", 3])

    def test_inconsistent_parent_or_schedule_fails_before_starting_workers(self):
        for images, modules, jobs in (({}, ["probe"], 0), ({}, ["probe", "probe"], 1),
                                      ({}, ["wrong"], 2), ({"X1": b""}, ["probe"], 1)):
            with self.assertRaises(ValueError):
                workers.parallel(images, modules, [{"tests": "probe", "targets": {"X1 80:8000": ""}}],
                                 Evidence(), jobs)

    @unittest.skipUnless(all(os.getenv("XSHARP_TEST_ROM_"+g) for g in queue.ORIGINAL), "Three USA images")
    def test_distinct_modules_match_serial_cases_and_all_observed_shapes(self):
        images = {g: asm.load_game(g) for g in queue.ORIGINAL}
        modules = ["test_native_rechecks", "test_x1_shared_queue"]
        schedule = [dict(tests=modules[0], targets={"X1 80:8867": ""}),
                    dict(tests=modules[1], targets={"X1 80:8147": ""})]
        plain, parallel = Evidence(), Evidence()
        visits, tests = queue.trace_cases(images, modules, plain)
        accepted = defaultdict(set)
        for group, pc in zip(modules, (0x808867, 0x808147)):
            accepted["X1", pc].update(t for t in visits["X1", pc] if t.startswith(group+"."))
            self.assertTrue(accepted["X1", pc])
        names, count = workers.parallel(images, modules, schedule, parallel, 2)
        self.assertEqual(count, tests)
        self.assertEqual(dict(names), dict(accepted))
        self.assertEqual(parallel.shapes, plain.shapes)


if __name__ == "__main__":
    unittest.main()
