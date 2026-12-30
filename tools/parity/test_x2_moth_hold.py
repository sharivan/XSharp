"""P01 and G08. Test the stored-shot timing and first held camera scan."""

import json
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_x2_moth_hold as hold


def receipt():
    return json.loads(hold.DEST.with_suffix(".json").read_bytes())


class CameraReceipt(unittest.TestCase):
    def test_complete_receipt_and_changed_instruction_windows(self):
        self.assertEqual(hold.render(receipt()), hold.DEST.with_suffix(".md").read_text(encoding="utf-8"))
        for path in (("482", "before", 1), ("483", "times", "00CEA4"),
                     ("483", "hold", "passCount"), ("483", "hold", "column"),
                     ("483", "hold", "after"), ("483", "hold", "rti"), ("483", "hold", "listed"),
                     ("483", "forks", "delayed", "spans", 1), ("managed", 0, 0)):
            data = receipt()
            row = data
            for key in path[:-1]:
                row = row[key]
            row[path[-1]] += 2
            with self.subTest(path=path), self.assertRaises(ValueError):
                hold.verify(data)

    def test_two_independent_timer_forks(self):
        visit = receipt()["483"]
        forks = visit["forks"]
        total = visit["player"]["cycles"]
        for a, b in (("control", "direction"), ("palette", None)):
            later = total if b is None else forks[b]["cycles"]
            self.assertEqual(later-forks[a]["cycles"], 136)
        for a, b in (("control", "palette"), ("direction", None)):
            later = total if b is None else forks[b]["cycles"]
            self.assertEqual(later-forks[a]["cycles"], 5562+156)
        self.assertEqual(forks["delayed"]["cycles"]-forks["direction"]["cycles"], 60+156)
        self.assertEqual(total-forks["alternate"]["cycles"], 2)
        self.assertIn("08BE46", forks["alternate"]["hits"])
        self.assertNotIn("08BE30", forks["delayed"]["hits"])

    def test_stack_continuation_and_auto_read_service(self):
        from native_x3_poll_clock import Phase, held
        row = receipt()["483"]["hold"]
        # Divider phase of the measured line 225. Both NMI calculations
        # should give the same elapsed time through the end of RTI.
        start = Phase(484, row["divider"], False)
        duration, retries = held(start, row["after"])
        self.assertEqual((duration, retries), (5298, 42))
        self.assertEqual(row["after"]+duration, row["rti"]+52)


PRIVATE = ("XSHARP_TEST_MOTH_PAIRS", "XSHARP_TEST_SCENE_DIR", "XSHARP_TEST_CLOCK_BUILD")


@unittest.skipUnless(all(os.getenv(key) for key in PRIVATE), "Supply private Moth runs and compiled assemblies")
class CameraReplay(unittest.TestCase):
    def test_original_and_compiled_dispatch(self):
        actual = hold.evidence(*(Path(os.environ[key]) for key in PRIVATE))
        hold.verify(actual)
        self.assertEqual(actual, receipt())


if __name__ == "__main__":
    unittest.main()
