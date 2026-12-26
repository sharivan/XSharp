"""Protect reproducible cases while allowing a local controller to change."""
from copy import deepcopy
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
        for path in sources | {managed.CHIMERA, managed.ENUMS}:
            handoff.check_path(path, handoff.asm.ROOT, ".cs")
        delta = handoff.differences(self.data, self.data["measurements"])
        self.assertEqual(delta["pursuit"]["wait"], dict(native=33, managed=65))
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
