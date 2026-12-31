"""B306. Distinguish a repeated request from a hold and an ordinary animation step."""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_x1_armadillo_clock as clock

NATIVE = "d34f655673e698e8dce2e9003b95e2c611a0ae7531dc45b7dbf696549817ff0e"
MANAGED = "520ccc67b282e4b230681e7c853917791d35040d24ad280a38f285c9fde5c1d0"


class Limits(unittest.TestCase):
    def test_cases_and_omitted_prefixes(self):
        keys = set(clock.cases())
        self.assertEqual(len(keys), 52)
        self.assertEqual(sum(1 for k in keys if k.fork and k.hit is None), 16)
        self.assertEqual(sum(1 for k in keys if k.hit is not None and k.request), 24)
        self.assertEqual(sum(192 if k.fork else 580 for k in keys), 11536)
        page = clock.PAGE.read_text(encoding="utf-8")
        for item in (clock.BUILD, clock.REVISION, NATIVE, MANAGED):
            self.assertIn(item, page)

    def test_differences_apply_to_one_field_and_only_after_the_counter(self):
        inputs = clock.Input(1, 0, 0, 0, 0, 0, -1, -1, 0, 0)
        idle = clock.Row(1, "Wait", 0xCD3C, 20, 128, 11, 32, 0, 0, 0, 0, 1, 1, 0)
        native = clock.Native(inputs, idle, 0, 30)
        host = clock.Managed(idle, 7, 30)
        changed = host._replace(body=idle._replace(remaining=19))
        key = clock.Case(3, 425, 4, 80, 0)
        index = key.fork + key.hit + 140
        expected = [host] * index + [changed] * 31 + [host]
        sequence = [native] * len(expected)
        self.assertEqual(clock.check_pair(key, sequence, expected), 31)
        for offset, bad in ((-1, changed), (0, host), (0, changed._replace(delay=29)),
                            (1, changed._replace(selector=8)), (2, changed._replace(body=idle._replace(frame=10))),
                            (30, host), (31, changed)):
            with self.subTest(offset=offset), self.assertRaises(ValueError):
                attempt = expected[:]
                attempt[index + offset] = bad
                clock.check_pair(key, sequence, attempt)
        with self.assertRaises(ValueError):
            clock.check_pair(key._replace(request=0), sequence, expected)
        with self.assertRaises(ValueError):
            clock.check_pair(key, sequence, expected[:-1])


@unittest.skipUnless(os.getenv("XSHARP_TEST_ROM_X1"), "Private X1 USA 1.0 image required")
class ClockReplay(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = clock.asm.load_game("X1")
        cls.runs = clock.native(cls.image)

    def test_first_shot_and_consecutive_idle_calls(self):
        clock.verify_native(self.runs)
        self.assertEqual(clock.fingerprint([(k, self.runs[k][k.fork:]) for k in clock.cases()]), NATIVE)
        for instruction in clock.instructions(self.image):
            self.assertIn(instruction, clock.PAGE.read_text(encoding="utf-8"))

    def test_reject_missing_attempt_and_changed_caller(self):
        key = clock.Case(11, 456, 8, -80, 1)
        bad = self.runs.copy()
        del bad[key]
        with self.assertRaisesRegex(ValueError, "Missing room"):
            clock.verify_native(bad)
        for t, changes in ((1, {"inputs": self.runs[key][key.fork + 1].inputs._replace(dx=80)}),
                           (key.hit + 139, {"reload_at": 0x83B60A}), (key.hit + 140, {"delay": 29})):
            rows = bad[key] = self.runs[key][:]
            rows[key.fork + t] = rows[key.fork + t]._replace(**changes)
            with self.subTest(t=t), self.assertRaises(ValueError):
                clock.verify_native(bad)

    @unittest.skipUnless(os.getenv("XSHARP_TEST_ARMADILLO_BUILD"), "Pinned .NET 9 test build required")
    def test_managed_reader_and_report(self):
        observations = clock.managed(self.runs, os.environ["XSHARP_TEST_ARMADILLO_BUILD"])
        self.assertEqual(clock.verify(self.runs, observations), (NATIVE, MANAGED))
        self.assertEqual(clock.render(self.image, self.runs, observations), clock.PAGE.read_text(encoding="utf-8"))


if __name__ == "__main__":
    unittest.main()
