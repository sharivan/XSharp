"""Check the recorded stage-seven landing, gauge and release observations."""
from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_ostrich_battle as audit


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class X2BattleComparison(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.samples = audit.native(audit.asm.load_game("X2"))
        cls.records, cls.hashes = audit.visits.recorded(audit.DEST, audit.CASES)

    def test_replay_recording(self):
        audit.asm.verify(audit.documents(self.samples, self.records, self.hashes), audit.DEST)

    def test_slot_order_aligns_the_body_but_the_empty_gauge_waits(self):
        result = audit.analyze(self.samples, self.records)
        cpu, host, slots = (result[k] for k in ("cpu", "host", "slot-order"))
        self.assertEqual((445, 445), (host["compared"], slots["compared"]))
        self.assertEqual((173, 379, 378), tuple(r["firstGauge"] for r in (cpu, host, slots)))
        self.assertEqual((444, 445, 444), tuple(r["release"] for r in (cpu, host, slots)))
        self.assertEqual([[0, 2], [173, 4], [197, 6], [258, 8], [276, 10], [318, 12], [378, 14], [444, 0]],
                         cpu["steps"])
        self.assertEqual([[t + int(t > 0), step] for t, step in cpu["steps"]], host["steps"])
        self.assertEqual(list(range(380, 443, 2)), cpu["gains"])
        self.assertEqual(list(range(381, 444, 2)), host["gains"])
        self.assertEqual([[t + 1, command] for t, command in cpu["commands"]], host["commands"])
        self.assertEqual([[t, 1] for t in range(200, 233, 8)], host["draws"])
        self.assertEqual([[173, 1, 0]], [[d["t"], d["cpu"], d["managed"]] for d in slots["first"].values()])
        self.assertEqual({"hud": 205}, slots["differences"])
        self.assertEqual(dict(step=7, timer=127, x=1, y256=25, upward=25, right=2, hp=32, frame=12,
                              flags=9, remaining=141, command=68, hud=206, battle=1), host["differences"])

    def test_reject_missing_order_duplicate_visit_bad_hp_or_incomplete_release(self):
        with self.assertRaisesRegex(ValueError, "both update orders"):
            audit.analyze(self.samples, {"host": self.records["host"]})
        for i, column, value, message in (
                (44, "visit", 43, "visit"), (100, "hud", 1, "intermittent"),
                (381, "hp", 2, "HP fill"), (-1, "battle", 0, "release")):
            with self.subTest(column=column):
                changed = deepcopy(self.records)
                changed["host"][i][audit.COLUMNS.index(column)] = value
                with self.assertRaisesRegex(ValueError, message):
                    audit.analyze(self.samples, changed)


if __name__ == "__main__":
    unittest.main()
