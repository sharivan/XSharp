"""Player return costs, pose request ownership and independent dry-path controls for P02."""
from collections import Counter
from copy import deepcopy
from hashlib import sha256
import json
import os
from pathlib import Path
import unittest

import native_x3_frost_tail as study


def saved():
    return json.loads(study.DEST.with_suffix(".json").read_bytes())


class Stored(unittest.TestCase):
    def test_document_and_disjoint_totals(self):
        data = saved()
        study.verify(data)
        study.fp.asm.verify(study.documents(data), study.DEST.parent)
        prefix, requests, transfers, cleanup = data["totals"]
        self.assertEqual((prefix+cleanup, requests+transfers), (13894112, 5018604))
        self.assertEqual(sum(data["totals"]), 18912716)
        self.assertEqual(sum(r[4] for r in data["paths"] if r[2]), 1109)
        self.assertEqual(sum(r[4] for r in data["paths"] if not r[2]), 4373)
        for key, expected in [
                ("windows", "00a56d8a737a61d46de154c4682b6de677c6ad930c0791de8c717feb0ff59f46"),
                ("checks", "8e1589b7d0b0ed10a359c8e03d51debd1937d3e274452abd049f4f64cc0dcff5"),
                ("controls", "95c04dadb434da9df86e158074f728546f67976ae83f3097833d77c1314ee557")]:
            text = json.dumps(data[key], separators=(",", ":"), sort_keys=True)
            self.assertEqual(sha256(text.encode()).hexdigest(), expected)

    def test_known_residual_spans(self):
        examples = {row[0]: row for row in saved()["checks"]}
        self.assertEqual(examples[733][2], [1, 230, 3126, 10, 16, 32])
        self.assertEqual(examples[789][2], [0, 174, 0, 184, 0, 0])
        self.assertEqual(examples[828][2], [1, 230, 4226, 55, 24, 39])
        self.assertEqual(examples[51][2][1:3], [230, 944])
        self.assertEqual(examples[350][-2:], [666, 1310])
        earlier = json.loads(study.dispatch.DEST.with_suffix(".json").read_bytes())
        study.dispatch.verify(earlier)
        for row in earlier["visits"]:
            if row["display"] in (733, 789, 828):
                sample = examples[row["display"]]
                self.assertEqual(row["spans"][-2:], [sample[-2]+214, 470])

    def test_reject_doubled_call_cost_and_unexplained_early_exits(self):
        original = saved()
        for field, row, col, amount in [
                ("windows", 2, 3, 62), ("windows", 0, 5, -470), ("paths", 3, 1, -62),
                ("windows", 1, 4, 1), ("inhibit", 0, 0, 1), ("checks", 1, 4, 10)]:
            changed = deepcopy(original)
            changed[field][row][col] += amount
            with self.subTest(field=field, row=row, col=col), self.assertRaises(ValueError):
                study.verify(changed)

    def test_nonzero_water_and_force_are_not_ordinary_pose_comparisons(self):
        f = {2: 0, 0x6E: 0, 0x70: 0, 0xA7: 0, 0xA8: 0, 0xB4: 0, 0xB5: 0}
        g = {0x1F40: 0, 0x1F41: 0, 0x0CD3: 0}
        self.assertEqual(study.prelude(f, g), 2074)
        for k in (0xA7, 0xB5, 0x70):
            with self.subTest(k=k), self.assertRaises(ValueError):
                study.prelude({**f, k: 1}, g)
        for k in (0x1F40, 0x1F41, 0x0CD3):
            with self.subTest(k=k), self.assertRaises(ValueError):
                study.prelude(f, {**g, k: 64})


@unittest.skipUnless(os.getenv("XSHARP_TEST_ROM_X3"), "Private X3 USA revision")
class Original(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = study.fp.asm.load_game("X3")

    def test_each_initial_action_and_inhibit(self):
        counts = Counter()
        for inhibit in (0, 1):
            for action in range(256):
                actual = study.isolated(self.image, action=action, inhibit=inhibit)
                self.assertEqual(actual[:2], ["048090", 614+study.drift(action, inhibit)])
                counts[actual[1]] += 1
        self.assertEqual(counts, {666: 256, 2074: 253, 728: 1, 760: 1, 792: 1})

    def test_pose_flags_and_counter_wrap(self):
        study.verify_rom(self.image, saved())
        evaluate = lambda *fields: study.evaluate(self.image, fields)
        self.assertEqual(evaluate(0xCE45, 69, 138, 10, 250, 240), [0, 174, 0, 138, 250, 240])
        self.assertEqual(evaluate(0xCE45, 69, 138, 9, 250, 240), [1, 230, 3126, 10, 10, 16])
        self.assertEqual(evaluate(0xCE45, 68, 138, 10, 250, 240), [1, 144, 3126, 10, 10, 16])
        self.assertEqual(evaluate(0xCE45, 69, 10, 9, 250, 240), [1, 230, 232, 10, 250, 240])
        with self.assertRaises(ValueError):
            evaluate(0xFFFF, 69, 138, 9, 250, 240)
        with self.assertRaises(ValueError):
            evaluate(0xCE45, 69, 138, 9, 250, 256)

    @unittest.skipUnless(os.getenv("XSHARP_TEST_X3_STOCK_BUILD"), "Needs the private .NET 9 build")
    def test_compiled_request_and_transfer_controls(self):
        from managed_x3_frost_tail import managed
        cases = [row[1] for row in saved()["checks"]]
        cases.extend([[0xCE45, 69, 138, 10, 250, 240], [0xCE45, 69, 138, 9, 250, 240],
                      [0xCE45, 68, 138, 10, 250, 240], [0xCE45, 69, 10, 9, 250, 240]])
        self.assertEqual(managed(self.image, os.environ["XSHARP_TEST_X3_STOCK_BUILD"], cases),
                         [study.evaluate(self.image, row) for row in cases])

    @unittest.skipUnless(os.getenv("XSHARP_TEST_X3_STOCK_BUILD") and os.getenv("XSHARP_TEST_X3_CAPTURES"),
                         "Needs the private recording and .NET 9 build")
    def test_replay_all_post_action_boundaries(self):
        iterator = study.visits(self.image, Path(os.environ["XSHARP_TEST_X3_CAPTURES"]))
        self.assertEqual(study.report(self.image, iterator, os.environ["XSHARP_TEST_X3_STOCK_BUILD"]), saved())


if __name__ == "__main__":
    unittest.main()
