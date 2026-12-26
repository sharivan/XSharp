"""Compare event gates, independent of presentation and complete scene playback."""
from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_event_gates as gates


@unittest.skipUnless(all(os.environ.get("XSHARP_TEST_ROM_"+g) for g in ("X1", "X2")), "Set X1 and X2 USA")
class EventGates(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.original = gates.native()
        cls.samples, cls.hashes = gates.visits.recorded(gates.DEST, gates.CASES)
        cls.report = gates.analyze(cls.original, cls.samples)

    def test_reservation_failure_is_visible_before_impact_and_recovery(self):
        for case in self.report["rescue"]:
            full = case["busy"] == 8
            a = case["native"]
            self.assertEqual(a["attempts"], [201])
            self.assertEqual(a["launches"], [] if full else [201])
            self.assertEqual(a["hits"], [] if full else [244])
            self.assertEqual(a["active"], 0 if full else 55)
            self.assertEqual(a["final"], [10, 2 if full else 4])
        # Simulate a future recording in which no projectile ages after a failed request.
        common = deepcopy(self.samples)
        for target, source in zip(common["rescue-8"], self.original["rescue-8"], strict=True):
            target[1:7] = source[1:7]
        case = gates.analyze(self.original, common)["rescue"][2]
        self.assertIsNone(case["firstStateDiff"])
        self.assertEqual(case["native"], case["managed"])

    def test_rocket_clocks_and_wrap(self):
        for row in self.report["white"]:
            initial = row["firstTick"]
            self.assertEqual((row["nativeDraws"], row["nativeEffects"], row["nativeCommands"]),
                             (33, 15, 3) if initial == 0 else (36, 16, 4))
            native = self.original[f"white-{initial}"]
            self.assertEqual([r["visit"] for r in native if r["transfer"]], [64])
            self.assertEqual([r["visit"] for r in native if r["gate"]], list(range(3, 65)))
        changed = deepcopy(self.samples)
        changed["white-254"][-1][8:10] = [1, -1]
        self.assertEqual(gates.analyze(self.original, changed)["white"][-1]["differences"]["destination"], [64])

    def test_item_after_final_effect_with_and_without_a_full_pool(self):
        from test_x2_bank01_actors import pararoid_defeat_samples
        image = gates.asm.load_game("X2")
        for tick in gates.DEFEAT:
            rows = self.original[f"defeat-{tick}"]
            self.assertEqual(rows, pararoid_defeat_samples(image, tick))
            self.assertEqual(sum(r["draws"] for r in rows), 37)
            self.assertEqual([r["visit"] for r in rows if r["drop"]], [180])
            self.assertEqual((rows[-1]["draws"], rows[-1]["seed"], rows[-1]["item"]),
                             (4 if tick else 1, 0x54FF, 4))

    def test_replay_preserves_the_recording(self):
        gates.asm.verify(gates.documents(self.original, self.samples, self.hashes), gates.DEST, False)

    def test_discontinuities_and_missing_visits_are_rejected(self):
        for change in (lambda d: d.pop("rescue-0"), lambda d: d["white-254"].pop(1),
                       lambda d: d["white-1"][5].__setitem__(1, 7),
                       lambda d: d["defeat-13"][8].__setitem__(2, -1),
                       lambda d: d["rescue-8"][39].__setitem__(0, 39),
                       lambda d: d["rescue-7"][1].__setitem__(3, True)):
            changed = deepcopy(self.samples)
            change(changed)
            with self.assertRaises(ValueError):
                gates.analyze(self.original, changed)


if __name__ == "__main__":
    unittest.main()
