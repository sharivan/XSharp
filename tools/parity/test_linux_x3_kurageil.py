"""X3 private experiment contract and offline receipt validation."""
from copy import deepcopy
import json
import os
from pathlib import Path
import sys
from tempfile import TemporaryDirectory
import unittest
from unittest.mock import patch

sys.path.insert(0, str(Path(__file__).resolve().parent))
import linux_x3_kurageil as live


class KurageilDisplay(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.receipt = json.loads((live.DEST/"paired.json").read_bytes())

    def test_rebuild_and_check_the_archived_page_inputs(self):
        for name, text in live.documents(self.receipt).items():
            self.assertEqual((live.DEST/name).read_text(encoding="utf-8"), text)
        native = json.loads(live.NATIVE.read_bytes())
        requests = native["trials"]["5-after"]["requests"]
        for key in live.ROUTES:
            record = self.receipt["trials"][key]["summary"]
            self.assertEqual(record["firstTick"]-record["active"]-1, 48)
            self.assertEqual(record["choice"]-record["firstTick"]+1, 30)
            for actual, expected in zip(record["transfers"], requests, strict=True):
                self.assertEqual(actual, dict(frame=expected["visit"]+1925,
                                             selector=expected["request"]["selector"],
                                             runs=len(expected["request"]["transfers"]),
                                             bytesQueued=expected["request"]["length"],
                                             wordsChanged=expected["modifiedWords"],
                                             wordsLeft=expected["againstIdle"]))

    def test_publication_precedes_actor_updates(self):
        record = self.receipt["trials"]["observed"]["summary"]
        enabled = [i for i, m, s, _, _ in record["masks"] if i > 2025 and m & s & 2]
        future = [i for i, _, _, m, s in record["masks"] if i > 2025 and m & s & 2]
        self.assertEqual(enabled, self.receipt["difference"]["changedImages"])
        self.assertFalse(set(enabled) & set(future))
        self.assertEqual(len(enabled)+len(future), 65)
        self.assertEqual(live.sites(2025, "restored")[-6:],
                         ["7E2336", "7E233B", "3CBBEC", "3CBBF4", "control", "state"])

    def test_earliest_shift_or_missing_receipt_is_detected(self):
        for field in ("screen", "pair", "frame", "mask", "event", "image", "source", "warning", "core"):
            record = deepcopy(self.receipt)
            result = record["trials"]["restored"]
            if field == "screen":
                record["difference"]["inclusiveBounds"][1] += 1
            if field == "pair":
                record["pairs"] -= 1
            if field == "frame":
                result["images"].pop()
            if field == "mask":
                result["summary"]["masks"][6][1] ^= 2
            if field == "event":
                result["summary"]["transfers"][1]["wordsChanged"] = 30
            if field == "image":
                result["images"][7] = record["trials"]["observed"]["images"][7]
            if field == "source":
                record["requestsSha256"] = "1"*64
            if field == "warning":
                result["warnings"][0]["waterboxHashMismatch"] += 1
            if field == "core":
                record["waterboxFileSha256"] = "0"*64
            with self.subTest(field=field), self.assertRaises(ValueError):
                live.validate(record)

    def test_cold_start_inputs_and_no_capture_inside_git(self):
        with TemporaryDirectory() as tmp:
            root = Path(tmp).resolve()
            a = live.script(root, "normal", "observed")
            b = live.script(root, "paused", "restored")
            self.assertIn("local STEP,CONTROL=false,false", a)
            self.assertIn("local STEP,CONTROL=true,true", b)
            self.assertEqual(a.replace("false,false", "true,true", 1), b)
            self.assertIn("not movie.isloaded()", a)
            with self.assertRaises(ValueError):
                live.script(root/"bad]]", "normal", "observed")
            with self.assertRaises(ValueError):
                live.script(root, "turbo", "observed")
            with patch.object(live, "check_inputs"), patch.object(live.audit, "capture") as run:
                with self.assertRaises(ValueError):
                    live.capture(root, root/"EmuHawk.exe", root/"input", root/"cx4", "normal", "observed")
                (root/".git").mkdir()
                with self.assertRaises(ValueError):
                    live.script(root/"out", "normal", "observed")
                run.assert_not_called()

    def test_separate_scanlines_do_not_add_unchanged_pixels_between_the_extremes(self):
        data = bytes(256 * 224 * 4)
        changed = bytearray(data)
        for x, y in ((14, 1), (9, 7), (203, 97), (48, 97), (14, 208)):
            start = 4 * (y * 256 + x)
            changed[start:start+4] = bytes((9, 8, 7, 6))
        self.assertEqual([5, 9, 1, 203, 208], live.visual_difference(data, changed))
        self.assertEqual([5, 9, 1, 203, 208], live.visual_difference(changed, data))
        self.assertEqual([256 * 224, 0, 0, 255, 223], live.visual_difference(data, b"\xFF" * len(data)))
        with self.assertRaisesRegex(ValueError, "Unexpected RGBA buffer"):
            live.visual_difference(data[:-1], data[:-1])

    def test_pixel_positions_use_inclusive_bounds_and_alpha(self):
        a = bytes(256*224*4)
        b = bytearray(a)
        self.assertIsNone(live.visual_difference(a, b))
        b[3] = 1
        b[-2] = 3
        self.assertEqual(live.visual_difference(a, b), [2, 0, 0, 255, 223])
        with self.assertRaises(ValueError):
            live.visual_difference(a, b[:-1])

    def test_private_runs(self):
        paths = {k: os.environ.get("XSHARP_TEST_KURAGEIL_"+k.upper()) for k in live.ROUTES}
        if not any(paths.values()):
            self.skipTest("Requires both private X3 display experiments")
        self.assertTrue(all(paths.values()), "Provide both display routes")
        roots = {k: Path(p) for k, p in paths.items()}
        self.assertEqual(live.verify(roots), self.receipt)
        rows = live.observations(roots["observed"]/"normal")
        source = json.loads(live.NATIVE.read_bytes())
        for site, field in (("7E22BC", "dest"), ("3CBEAC", "acc"), ("7E2336", "acc"), ("3CBBEC", "main")):
            altered = deepcopy(rows)
            row = next(r for r in altered if r["site"] == site)
            row[field] ^= 1
            with self.subTest(site=site), self.assertRaises(ValueError):
                live.analyze(altered, "observed", source)


if __name__ == "__main__":
    unittest.main()
