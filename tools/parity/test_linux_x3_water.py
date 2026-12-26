"""Exercise the stage 04 controls without a ROM, firmware or state file."""
from copy import deepcopy
from hashlib import sha256
from importlib.util import find_spec
import json
from pathlib import Path
import sys
from tempfile import TemporaryDirectory
import unittest
from unittest.mock import patch

sys.path.insert(0, str(Path(__file__).resolve().parent))
import linux_x3_water as water


def runs(entries):
    w = bytearray(8192)
    w[0xC1] = 0x17
    w[0x914:0x916] = bytes((0, 255))
    for j, (count, target) in enumerate(entries):
        addr = 0x902+3*j
        w[addr:addr+3] = bytes((count, target & 255, target >> 8))
    return w


class LayerControls(unittest.TestCase):
    def test_cold_start_needs_an_explicit_normal_speed_observer(self):
        with TemporaryDirectory() as tmp:
            folder = Path(tmp)/"unused"
            for mode, lua in [("normal", None), ("step", "observe")]:
                with self.assertRaisesRegex(ValueError, "normal-speed observer"):
                    water.audit.capture(folder, None, None, None, None, "X3", mode, 60, script_text=lua)
                self.assertFalse(folder.exists())

    def test_indirect_entries_use_inclusive_right_edges_and_hold_the_last(self):
        w = runs([(127, 0x912), (93, 0x912), (127, 0x914), (113, 0x914)])
        self.assertEqual(water.windows(w), [0]*220 + [255]*4)
        self.assertEqual(water.windows(runs([(1, 0x912)])), [0]*224)
        self.assertEqual(water.windows(runs([(1, 0x914)])), [255]*224)
        self.assertEqual(water.windows(runs([(2, 0x914), (1, 0x912)])), [255, 255]+[0]*222)
        for data in ([], [(129, 0x914)], [(1, 0x991)], [(1, 0x912)]*6):
            with self.assertRaises(ValueError):
                water.windows(runs(data))

    def test_stale_table_does_not_reenable_an_inactive_plane(self):
        before = runs([(1, 0x912)])
        after = before.copy()
        after[0xC1] = 0x13
        for line in (1, 43, 223):
            release = dict(image=83, v=line, h=168)
            self.assertEqual(water.display_runs(before, before, 82, release), [0]*224)
            self.assertEqual(water.display_runs(after, before, 83, release), [0]*line+[-1]*(224-line))
            self.assertEqual(water.display_runs(after, after, 84, release), [-1]*224)
        with self.assertRaises(ValueError):
            water.display_runs(after, before, 82, release)
        with self.assertRaises(ValueError):
            water.display_runs(before, after, 84, release)
        with self.assertRaises(ValueError):
            water.display_runs(after, before, 83, dict(image=83, v=43, h=0))
        after[0x903] = 0x14
        with self.assertRaises(ValueError):
            water.display_runs(after, before, 83, release)

    def test_private_observers_need_reviewed_content_and_safe_bindings(self):
        sample = "first=[[private]]\nsecond=[[private]]"
        with patch.dict(water.SCRIPTS, {"door-test": sha256(sample.encode()).hexdigest()}):
            s = water.render("door-test", sample, Path("/tmp/test capture"))
            self.assertIn("/tmp/test capture/door-test/]]", s)
            self.assertIn("/tmp/test capture/pilot/stage-4380.State]]", s)
            for invalid in ("/tmp/[test", "/tmp/xyz]]", "/tmp/bad\nname"):
                with self.assertRaises(ValueError):
                    water.render("door-test", sample, Path(invalid))
            with self.assertRaisesRegex(ValueError, "Unreviewed"):
                water.render("door-test", sample+" ", Path("/tmp"))
        with self.assertRaises(ValueError):
            water.sealed("unknown", sample)

    def test_map_layout_is_checked_before_using_the_grid(self):
        v = bytearray(65536)
        for j in range(1024):
            word = 0x2802 + j % 4 if j < 32 else 0x2C01
            v[4096+2*j:4098+2*j] = word.to_bytes(2, "little")
        v[32] = 0x80
        grid = water.pattern(v)
        self.assertEqual(grid[0][:2], bytes((9, 0)))
        self.assertEqual(grid[8][:2], bytes((0, 0)))
        v[4096] ^= 1
        with self.assertRaisesRegex(ValueError, "BG3 map"):
            water.pattern(v)

    @unittest.skipUnless(find_spec("PIL"), "Install Pillow for synthetic video")
    def test_last_column_zero_sample_then_a_one_pixel_mismatch(self):
        from PIL import Image
        images = {key: Image.new("RGB", (256, 224), (255, 255, 255)) for key in ("normal", "bg12obj")}
        c, grid = bytearray(512), [bytes([10])*256]*256
        for y in range(7):
            images["normal"].putpixel((0, y), (123, 123, 123))
        rule = [0]*7 + [-1]*217
        line, dots, counts = water.scan(1, images, grid, 255, -2, rule, c)
        self.assertIsNone(line)
        self.assertEqual((dots, counts[10], counts[0]), (7, 7, 256*224-7))
        images["normal"].putpixel((0, 7), (123, 123, 123))
        with self.assertRaisesRegex(ValueError, r"image 1 at \(0,7\)"):
            water.scan(1, images, grid, 255, -2, rule, c)



class Receipt(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        path = water.audit.ROOT/"docs/parity/cloud-reviews/linux-x3-water.json"
        cls.data = json.loads(path.read_bytes())

    def test_guide_matches_verified_rows_and_writes(self):
        doc = water.audit.ROOT/"docs/parity/cloud-reviews/linux-x3-water.md"
        self.assertEqual(water.guide(self.data), doc.read_text(encoding="utf-8"))
        self.assertIn("1,077 extra dots", water.guide(self.data))

    def test_known_trace_has_four_plane_settings_and_the_door_controls(self):
        self.assertEqual((self.data["romSha1"], self.data["cx4Sha1"], self.data["core"]),
                         (water.audit.REVISIONS["X3"], water.audit.CX4, "BSNESv115+"))
        self.assertEqual((self.data["pilotStates"], self.data["pilotSha256"]), (4201, water.PILOT_LOG))
        self.assertEqual(set(self.data["warnings"]), set(water.SCRIPTS))
        for group, n, compared, zero, planes in (("entry", 73, 68, 15232, 4), ("door", 284, 280, 61643, 2)):
            r = self.data[group]
            self.assertEqual((r["capturesPerProcess"], r["comparedImages"], r["changedColumnZeroPixels"]),
                             (n, compared, zero))
            self.assertEqual(r["matchedRgb5Pixels"], 256*224*compared)
            self.assertEqual(sum(r["pixelsByIndex"].values()), 256*224*compared)
            self.assertEqual(set(r["pixelsByIndex"]), {"0", "9", "10", "11", "14"})
            self.assertEqual(len(set(r["rgbaSha256"].values())), planes)
            self.assertEqual(r["settings"], dict(list(water.PLANES.items())[:planes]))
            ordered = water.indices(group)
            self.assertEqual([v[0] for v in r["rows"]], [i for i in ordered if i-1 in ordered])
            self.assertEqual([len(row) for row in r["rows"]], [len(r["fields"])]*compared)
            self.assertEqual(sum(row[6] for row in r["rows"]), zero)
            previous = {}
            for row in r["rows"]:
                i = row[0]
                if i-1 in previous:
                    self.assertEqual(row[3], previous[i-1])
                previous[i] = row[4]

    def test_entrance_edge_and_hud_in_the_same_world(self):
        rows = {k[0]: k for k in self.data["entry"]["rows"]}
        self.assertIsNone(rows[1382][5])
        self.assertEqual([rows[i][5] for i in (1383, 1428, 1429, 1466, 1467)], [220, 129, 128, 91, 90])
        samples = self.data["entry"]["samples"]
        self.assertEqual([(p["frame"], p["x"], p["y"], p["slot"]) for p in samples],
                         list(water.POINTS))
        example = samples[3]
        self.assertEqual((example["playerX256"], example["playerY256"], example["cameraX"],
                          example["cameraY"], example["action"], example["step"],
                          example["imageSet"], example["image"], example["marker"]),
                         (686392, 245918, 2560, 832, 18, 2, 0, 0xAE, 0xC2))
        self.assertEqual((example["tile"], example["attr"], example["objCgram"], example["bg3Word"]),
                         (4, 0x22, 0x9F, 0x2805))
        self.assertEqual([p["final"] for p in samples[-3:]], [0x0C63, 0x1041, 0x1041])
        for p in samples:
            self.assertNotEqual(p["noObj"], p["final"])
            self.assertEqual(p["final"], water.half(p["objColor"], p["bg3Color"])
                             if p["selected"] else p["objColor"])

    def test_display_waits_one_more_image_for_the_empty_window(self):
        rows = {k[0]: k for k in self.data["door"]["rows"]}
        self.assertEqual(rows[4741][2:11], [4352, -240, -240, 0, 224, 0x441, 1280, 1, 1])
        for i in range(4742, 4996):
            delta = i-4741
            self.assertEqual(rows[i][4], -min(223, delta))
            self.assertEqual(rows[i][5], delta-1 if delta <= 224 else None)
            self.assertEqual(rows[i][6:14], [224, 0x441, 1280+delta, 1, 1, 23, 19, 127])
        self.assertEqual(rows[4996][5:14], [None, 43, 0, 1535, 0, 0, 19, 0, 0])
        self.assertEqual([rows[i][6] for i in range(4997, 5001)], [0]*4)


    def test_probe_order_and_sampled_tm_write(self):
        event = self.data["bus"]
        self.assertEqual(event["checkedImagesPerProbe"], 9)
        def encode(v):
            fields = ("tm", "ts", "c6", "c9", "ca", "wet", "active", "enable", "height")
            return " ".join(map(str, ["visit", v["image"]-1, v["bus"], v["ticks"], v["v"], v["h"],
                                      int(v["pc"], 16), 0x1D78, *[v[key] for key in fields]]))
        rows = [encode(v) for v in event["observations"]]
        visits, start = water.beam(rows)
        self.assertEqual(visits, event["observations"])
        self.assertEqual((start["image"], start["v"], start["h"], start["bus"]),
                         (4996, 43, 168, "W06212C"))
        self.assertEqual([v["h"] for v in visits if v["bus"].startswith("W")],
                         [168, 184, 191, 207, 222, 238])
        step = visits.index(start)
        swapped = rows.copy()
        swapped[step-1], swapped[step] = rows[step], rows[step-1]
        for broken in (rows[:step]+rows[step+1:], swapped, rows[:-1], rows+[rows[step]]):
            with self.assertRaises(ValueError):
                water.beam(broken)


if __name__ == "__main__":
    unittest.main()
