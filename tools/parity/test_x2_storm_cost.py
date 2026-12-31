"""Wire Sponge B205. Protect native boundaries, pass scope and deterministic receipts."""
from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_x2_storm_cost as storm


class StormCost(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.data = storm.read()

    def test_receipt(self):
        self.assertEqual(storm.DEST.with_suffix(".md").read_text(encoding="utf-8"), storm.render(self.data))
        self.assertEqual(len(self.data["outputs"]), 5)

    def test_activation_beyond_clear_candidate(self):
        events = {row["t"]: row for row in self.data["states"]}
        for t in (119,136,156,186):
            self.assertEqual((events[t]["Candidate"],events[t]["active"]), (0,True))
        self.assertIsNone(events[187]["frame"])
        for mutate in (lambda d: d["states"][3].update(active=False),
                       lambda d: d["states"][4]["frame"].update(Y=146),
                       lambda d: d["states"][6]["frame"].update(Page=3),
                       lambda d: d["pose"].update(visible=1),
                       lambda d: d["calls"].update(fg1=0),
                       lambda d: d["outputs"].update(rainUpper=""),
                       lambda d: d.update(nativeDigest="")):
            bad = deepcopy(self.data)
            mutate(bad)
            with self.assertRaises(ValueError):
                storm.check(bad)

    def test_pass_counts(self):
        self.assertEqual(storm.work(1), (2,2,917504))
        self.assertEqual(storm.work(4,flash=True), (2,3,18350080))
        self.assertEqual(storm.work(2,separated=True,objects=2), (6,6,11010048))
        self.assertEqual(storm.work(1,flash=True,objects=1), (3,4,1605632))
        with self.assertRaises(ValueError):
            storm.work(1,objects=-1)

    def test_cost_is_not_a_threshold(self):
        altered = deepcopy(self.data)
        altered["timing"]["platforms"] = [9876543,8192]
        storm.check(altered)
        del altered["timing"]["flashBackdrop4"]
        with self.assertRaises(ValueError):
            storm.check(altered)

    @unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Supply the approved X2 USA image")
    def test_weather_and_pixels(self):
        image = storm.asm.load_game("X2")
        rows = storm.native(image)
        self.assertEqual(len(rows),84)
        self.assertEqual(sum(r[2] for r in rows),81)
        self.assertEqual([r for r in rows if r[0] in storm.SAMPLES],storm.adjusted(self.data["states"]))
        self.assertEqual(storm.sha256(bytes(v for row in rows for v in row)).hexdigest(),self.data["nativeDigest"])
        lower, upper, counts = storm.viewport()
        self.assertEqual(counts,self.data["counts"])
        bank = storm.decode(image)
        self.assertEqual(storm.oracle(bank,lower,upper),self.data["outputs"])

    @unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2") and os.environ.get("XSHARP_TEST_X2_STORM_BUILD"),
                         "Supply the approved X2 USA image and the recorded trusted build")
    def test_release(self):
        replay = storm.compare(Path(os.environ["XSHARP_TEST_X2_STORM_BUILD"]))
        self.assertEqual(dict(replay,timing=self.data["timing"]),self.data)


if __name__ == "__main__":
    unittest.main()
