"""B158. Check the four beam decisions without shipping screen data."""
from hashlib import sha256
import json
import os
from pathlib import Path
import unittest

import linux_x2_emitter as emitter
from native_cx4_windows import edges


def cases():
    return json.loads(emitter.DEST.read_bytes())


class MouthWindow(unittest.TestCase):
    def test_reference_and_publication_order(self):
        data = cases()
        ref = json.loads(emitter.REFERENCE.read_bytes())
        self.assertEqual((data["revision"], data["core"], data["frames"], data["pngListSha256"]),
                         (ref["romSha1"], ref["core"], ref["frames"], ref["pngListSha256"]))
        self.assertEqual(data["edgeCopies"], ref["counts"]["039242"]+2)
        points = data["points"]
        self.assertEqual([p["input"] for p in points], [346, 347, 432, 433])
        self.assertEqual([p["tick"] for p in points], [59, 60, 145, 146])
        self.assertEqual([p["x"] for p in points], [0, 1, 89, 90])
        self.assertEqual([p["oam"] for p in points], [70, 70, 66, 66])
        self.assertEqual([p["overlapCount"] for p in points], [6, 11, 5, 5])
        for p in points:
            narrow = p["phase"] == 4
            self.assertEqual(p["display"], p["input"]+1)
            self.assertEqual(p["cell"], [53, 130, 128])
            self.assertEqual(p["ports"], [34 if narrow else 0, 2, 0 if p["tick"] & 1 else 34,
                                          23, 19, 130, 127, 12])
            self.assertEqual(tuple(p["command"]), emitter.command(dict(
                cx=p["camera"][0], cy=p["camera"][1], x=p["child"][0], y=p["child"][1],
                angle=p["angle"], pc="039324" if narrow else "039242")))

    def test_first_visible_row_and_negative_offsets(self):
        data = cases()
        self.assertEqual([p["displayed"][1] for p in data["points"]], [0x395B, 0x0864, 0x395B, 0x041E])
        for p in data["points"]:
            x, y = p["x"], p["y"]
            args = p["command"]
            self.assertEqual((y, args[3]-args[1]), (90, 89))
            rows = edges(args)
            self.assertEqual(rows[:y], [(255, 0)]*y)
            self.assertTrue(rows[y][0] <= x <= rows[y][1])
            shifted = args.copy()
            shifted[3] += 1
            self.assertEqual(edges(shifted)[y], (255, 0))
            self.assertEqual(p["objectColors"], [0x18A5, 0x395B])
            self.assertEqual(p["water"], 0x1840)
            before, inside = p["displayed"]
            self.assertEqual(before, emitter.half(p["water"], p["objectColors"][0]))
            self.assertNotEqual(inside, emitter.half(p["water"], p["objectColors"][1]))
            self.assertEqual(inside == p["objectColors"][1], bool(p["tick"] & 1))

    def test_page_parity_and_corruption(self):
        row = dict(pc="039242", clock=59, angle=102, x=250, y=1200, cx=272, cy=1135)
        result = edges(emitter.command(row))
        raw = bytearray(1024)
        for col, key in enumerate(("left", "right")):
            column = bytes(e[col] for e in result[:226])
            start = 512+col*256
            raw[start:start+226] = column
            row[key] = sha256(column).hexdigest().upper()
        self.assertEqual(emitter.predicted(row, raw), result)
        self.assertTrue(emitter.possible(row, result))
        self.assertFalse(emitter.possible(dict(row, x=230), result))
        with self.assertRaisesRegex(ValueError, "Boundary"):
            emitter.predicted(dict(row, clock=60), raw)
        raw[512+90] ^= 1
        with self.assertRaisesRegex(ValueError, "Boundary"):
            emitter.predicted(row, raw)

    def test_synthetic_transparency_and_horizontal_flip(self):
        oam = bytearray(544)
        vram = bytearray(65536)
        oam[4:8] = bytes((1, 5, 1, 64))
        vram[0xC020] = 1
        self.assertEqual(emitter.point_owner(oam, vram, 1, 5), (1, 1, 5, 1, 64, 129))
        self.assertIsNone(emitter.point_owner(oam, vram, 2, 5))
        vram[0xC000+10] = 64
        self.assertEqual(emitter.point_owner(oam, vram, 1, 5)[0], 0)

    def test_both_plane_omissions_on_the_first_four_crossings(self):
        record = json.loads(emitter.PLANE_DEST.read_bytes())
        self.assertEqual(record["views"], {"normal": None, "bg123": "11110000", "bg12obj": "11011111"})
        self.assertEqual(record["pngListSha256"]["normal"], cases()["pngListSha256"])
        self.assertEqual(len(set(record["pngListSha256"].values())), 3)
        self.assertEqual(record["frames"], 661)
        controls = record["controls"]
        self.assertEqual([p["bg123"] for p in controls],
                         [[0x1062, 0x0C85], [0x1062, 0x0864], [0x0C20, 0x6F7B], [0x0C20, 0x041E]])
        for p, control in zip(cases()["points"], controls, strict=True):
            for name in ("input", "display", "x", "y"):
                self.assertEqual(control[name], p[name])
            self.assertEqual(control["normal"], p["displayed"])
            self.assertEqual(control["bg12obj"], [p["objectColors"][0], p["displayed"][1]])
            vals = p["objectColors"][1], control["normal"][1], control["bg123"][1], control["bg12obj"][1]
            emitter.check_pixel(p["tick"], *vals)
            with self.assertRaisesRegex(ValueError, "submission"):
                emitter.check_pixel(p["tick"] ^ 1, *vals)
            with self.assertRaisesRegex(ValueError, "BG3"):
                emitter.check_pixel(p["tick"], *vals[:-1], p["water"])

    def test_publication_clock_and_held_field(self):
        row = dict(frame=510, clock=223, pc="039324")
        addresses = (0x7E210E, 0x7E2113, 0x7E2118, 0x7E2339, 0x7E233E, 0x7E2104, 0x7E2109, 0x7E2319)
        values = (34, 2, 0, 23, 19, 130, 127, 12)
        flags = {k: (v, 223, pc) for k, v, pc in zip(emitter.REGISTERS, values, addresses, strict=True)}
        self.assertEqual(emitter.publication(row, {512: flags}), 512)
        self.assertEqual(emitter.publication(row, {511: flags}), 511)
        with self.assertRaisesRegex(ValueError, "clock"):
            emitter.publication(dict(row, clock=224), {512: flags})
        with self.assertRaisesRegex(ValueError, "publication"):
            emitter.publication(row, {513: flags})
        with self.assertRaisesRegex(ValueError, "beam settings"):
            bad = {**flags, 0x2125: (34, 223, 0x7E2118)}
            emitter.publication(row, {511: bad, 512: flags})

    @unittest.skipUnless(os.getenv("XSHARP_TEST_SEA_PLANES"), "Requires all three private video runs")
    def test_plane_runs_match_without_timing_or_memory_changes(self):
        self.assertEqual(emitter.plane_evidence(Path(os.environ["XSHARP_TEST_SEA_PLANES"])),
                         json.loads(emitter.PLANE_DEST.read_bytes()))

    def test_overlap_counts_include_delayed_laser_pictures(self):
        record = json.loads(emitter.PLANE_DEST.read_bytes())
        self.assertEqual(record["lastDisplay"], 604)
        wide, narrow = (record["counts"][name] for name in ("wide", "narrow"))
        self.assertEqual(wide, dict(commands=207, candidates=86, deferred=5, displaysOdd=38,
                                    displaysEven=38, pixelsOdd=489, pixelsEven=492))
        self.assertEqual(narrow, dict(commands=125, candidates=125, deferred=47, displaysOdd=52,
                                      displaysEven=52, pixelsOdd=519, pixelsEven=519,
                                      deferredDisplays=26, deferredPixels=214))

    @unittest.skipUnless(os.getenv("XSHARP_TEST_SEA_WINDOW"), "Requires private Sea Canthller observations")
    def test_captured_command_to_screen(self):
        self.assertEqual(emitter.evidence(Path(os.environ["XSHARP_TEST_SEA_WINDOW"])), cases())


if __name__ == "__main__":
    unittest.main()
