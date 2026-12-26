"""Protect reproducible cases while allowing a local controller to change."""
from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_engine_comparison as managed
import native_engine_findings as handoff


class Findings(unittest.TestCase):
    def setUp(self):
        self.data = handoff.asm.read_note(handoff.INPUT)

    def test_snapshot_and_generated_handoff(self):
        handoff.asm.verify(handoff.documents(self.data), handoff.DEST)
        sources = set(managed.SOURCES)
        self.assertEqual(len(sources), len(managed.SOURCES))
        for path in sources | {managed.CHIMERA, managed.ENUMS, managed.ADMISSION}:
            handoff.check_path(path, handoff.asm.ROOT, ".cs")
        delta = handoff.differences(self.data, self.data["measurements"])
        self.assertEqual(delta["semi-box"]["hits"],
                         dict(native=[1, 0, 0, 0, 1, 0], managed=[1, 1, 1, 0, 1, 1]))
        self.assertEqual(delta["charged-bounds"]["launch"]["native"][-1][2:4], [0, 32128])
        self.assertEqual(delta["charged-bounds"]["launch"]["managed"][-1][2:4], [1, 34176])
        self.assertEqual(delta["chain-reflect"]["chainLaunch"]["native"][9][4:8], [2, 2, 17, 131])
        self.assertEqual(delta["chain-reflect"]["chainLaunch"]["managed"][9][4:8], [0, 0, 18, 125])
        self.assertEqual(set(delta["road"]), {"released"})
        for side, expected in (("native", [0, 0]), ("managed", [1, 4])):
            self.assertEqual([r[1:3] for r in delta["road"]["released"][side]], [expected] * 5)
        self.assertEqual(set(delta["room"]), {"bursts"})
        for side, total, radius in (("native", 43, 16), ("managed", 42, 8)):
            bursts = delta["room"]["bursts"][side]
            self.assertEqual((len(bursts), bursts[4]), (total, [158, radius]))
        self.assertEqual(delta["hologram"], {"mirrored": dict(native=[6, 10], managed=[6])})
        self.assertEqual(delta["press"]["timers"], dict(native=[1, 48, 48, 1], managed=[48, 48, 48, 1]))
        self.assertEqual(delta["press"]["gates"]["native"][0], "Waiting")
        self.assertEqual(delta["press"]["gates"]["managed"][0], "Warning")
        self.assertEqual(delta["hornet"]["firstEnd"], dict(native=200, managed=174))
        self.assertNotIn("bees", delta["hornet"])
        self.assertEqual(delta["hornet"]["zeroWait"], dict(native=list(range(174, 200)), managed=[]))
        self.assertEqual(delta["pursuit"]["wait"], dict(native=33, managed=65))
        self.assertEqual(delta["reveal"]["defeatVisit"], dict(native=2, managed=3))
        self.assertEqual(delta["reveal"]["contacts"]["native"], [56, 52])
        self.assertEqual(delta["drops"]["requests"], dict(native=4, managed=3))
        self.assertEqual(delta["giga"], {"moved": dict(native=14, managed=19)})
        self.assertEqual(delta["chimera"]["calls"], dict(native=494, managed=465))
        self.assertEqual([r[2] for r in delta["charge"]["blink"]["native"]], [1, 1, 0, 0, 1])
        self.assertEqual([r[2] for r in delta["charge"]["blink"]["managed"]], [0, 0, 1, 1, 0])

    def test_missing_refs_bad_revisions_and_unknown_test_methods_are_rejected(self):
        for change in ("duplicate", "test", "source", "evidence", "image", "result", "metric"):
            d = deepcopy(self.data)
            case = d["cases"][0]
            if change == "duplicate":
                d["cases"].append(case)
            elif change == "test":
                case["tests"] = {"test_native_engine_findings": ["test_nonexistent"]}
            elif change == "source":
                case["managedFiles"] = ["../outside.cs"]
            elif change == "evidence":
                case["evidence"] = "/external.md"
            elif change == "image":
                d["revisions"]["X3"] = "0"*40
            elif change == "result":
                d["measurements"].pop("pursuit")
            elif change == "metric":
                d["measurements"]["pursuit"]["wait"] = True
            with self.subTest(change=change), self.assertRaises(ValueError):
                handoff.validate(d)

    def test_counter_prefix_never_includes_engine_calls(self):
        source = "private void Change() {counter--; rider.Release();}"
        self.assertEqual(managed.prefix(source, "Change", "rider."), "counter--; ")
        for text in (source + source, "private void Change() {}", "void Change() {rider.X();}"):
            with self.assertRaises(ValueError):
                managed.prefix(text, "Change", "rider.")

    @unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "Requires X1 USA 1.0")
    def test_eight_visits_after_one_hit_preserve_the_timer_but_filter_contact(self):
        import test_x1_bank80_successors as routes
        fixture = routes.X1Bank80Successors()
        fixture.rom = handoff.asm.load_game("X1")
        cpu = fixture.chameleon(0)
        checks = []
        for remaining in range(59, 51, -1):
            fixture.chameleon_visit(cpu)
            self.assertEqual((cpu.byte(cpu.d+0x27) & 127, cpu.byte(cpu.d+0x33)), (31, remaining))
            if 0x849B03 in cpu.trace:
                checks.append(remaining)
            cpu.put(0x1228, 0)
        self.assertEqual(checks, [56, 52])

    def test_fixed_fields_disappear_from_difference_report(self):
        obs = deepcopy(self.data["measurements"])
        obs["pursuit"]["wait"] = 33
        self.assertFalse(handoff.differences(self.data, obs)["pursuit"])
        self.assertEqual(self.data["measurements"]["pursuit"]["wait"], 65)
        obs.pop("giga")
        with self.assertRaises(ValueError):
            handoff.differences(self.data, obs)


if __name__ == "__main__":
    unittest.main()
