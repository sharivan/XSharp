"""Public controls for the X3 foreground. No private assets required."""
import json
from pathlib import Path
import sys
from tempfile import TemporaryDirectory
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import linux_x3_foreground as fg


class ForegroundControls(unittest.TestCase):
    def test_historical_duplicate_field_preserves_both_substeps(self):
        with TemporaryDirectory() as t:
            p = Path(t)
            names = [f"col{i}" for i in range(37)]
            names[14] = names[34] = "step"
            row = ["88", "state", *map(str, range(2, 37))]
            (p/"stage.csv").write_text(",".join(names)+"\n"+",".join(row)+"\n"
                                       +",".join([*row[:1], "39B9FD", *row[2:]])+"\n")
            states, taps = fg.route(p)
            self.assertEqual((states[88]["step"], states[88]["substep"]), (14, 34))
            self.assertEqual(taps, {89: ["39B9FD"]})

    def test_NMI_requires_the_right_accumulator_and_restored_values(self):
        for enabled in (True, False):
            expected = fg.ACTIVE if enabled else fg.CLEAR
            tap = [(a, 235, 50, x, *(fg.ACTIVE if i == 5 else expected), 1500, 2100)
                   for i, (a, x) in enumerate(zip(fg.NMI, (0, expected[2], expected[3], 19,
                                                          expected[1], 0)))]
            self.assertEqual(fg.effect(tap, fg.ACTIVE, not enabled), list(expected))
            for i, col in ((1, 3), (2, 3), (4, 3), (5, 5)):
                different = [list(t) for t in tap]
                different[i][col] ^= 1
                with self.assertRaises(ValueError):
                    fg.effect(different, fg.ACTIVE, not enabled)
            with self.assertRaises(ValueError):
                fg.effect(tap[:2]+tap[3:], fg.ACTIVE, not enabled)

    def test_controlled_return_requires_real_player_and_flags(self):
        for x, inside, flags in ((1023, False, 181), (1024, True, 180),
                                 (2031, True, 180), (2032, False, 55)):
            pc = "39BA7F" if inside else "39BA83"
            trace = f"""loaded 2085
loaded 2103 39BA72 7464 1668 20 1668 16 2 75
compare 2103 39BA72 7464 {x} 20 1668 16 2 75
leaving 2103 {pc} 7464 {x} {flags} 1668 16 2 75
restored 2103 {pc} 7464 1668 {flags} 1668 16 2 75"""
            self.assertEqual(fg.boundary(trace, x)["inside"], inside)
            for bad in (trace.replace(" 7464 ", " 7448 "), trace.replace(" 1668 16 ", " 2020 16 "),
                        trace.replace(f"1668 {flags}", "1668 20"), trace+trace):
                with self.assertRaises(ValueError):
                    fg.boundary(bad, x)

    def test_two_rows_must_come_from_the_prior_queued_source(self):
        w, v = bytearray(0xA00), bytearray(65536)
        rom = bytes(range(16))
        for i in (0, 1):
            a, b = 0x500+8*i, 0xC000+512*i
            w[a+1:a+3] = (b//2).to_bytes(2, "little")
            w[a+3:a+5] = (8).to_bytes(2, "little")
            w[a+5:a+8] = (0x808000+8*i).to_bytes(3, "little")
            v[b:b+8] = rom[8*i:8*i+8]
        self.assertEqual([row["offset"] for row in fg.actor(w, v, rom)["uploads"]], [0, 8])
        v[0xC202] ^= 1
        with self.assertRaisesRegex(ValueError, "OBJ transfer"):
            fg.actor(w, v, rom)

    def test_independent_tile_and_sprite_operands(self):
        n = 256*224
        v = bytearray(65536)
        # First BG1 tile, texel (0,1), first bitplane.
        v[0x2002] = 128
        v[0xB000:0xB002] = (1).to_bytes(2, "little")
        c = bytearray(512)
        c[2:4] = (0x0905).to_bytes(2, "little")
        prior = dict(left=0, top=0, bg2x=0, bg2y=0)
        images = {p: [0]*n for p in fg.BAND}
        for p in ("bg1", "bg2", "off", "noobj", "normal"):
            for y in range(0, 224, 8):
                for x in range(0, 256, 8):
                    images[p][256*y+x] = 0x0905
        images["bg2"][0] = 0
        images["obj"][0] = 0x40C4
        images["normal"][0] = 0x24E4
        blocks = {"VRAM": v, "CGRAM": c}
        self.assertEqual(fg.overlap(images, blocks, prior), 1)
        for plane in ("obj", "bg1", "bg2", "noobj", "normal"):
            images[plane][0] ^= 2
            with self.assertRaises(ValueError):
                fg.overlap(images, blocks, prior)
            images[plane][0] ^= 2


class Observations(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        folder = fg.series.audit.ROOT/"docs/parity/cloud-reviews"
        cls.data = json.loads((folder/"linux-x3-foreground.json").read_text("utf-8"))
        cls.markdown = (folder/"linux-x3-foreground.md").read_text("utf-8")

    def test_pinned_series_and_generated_guide(self):
        proof = self.data["provenance"]
        self.assertEqual(proof["game"], "X3")
        self.assertEqual(proof["romSha1"], fg.series.audit.REVISIONS["X3"])
        self.assertEqual(proof["core"], "BSNESv115+")
        self.assertEqual(proof["routes"], {k: t.pilot_hash for k, t in fg.TRIALS.items()
                                          if t.pilot_hash})
        self.assertEqual(set(proof["warnings"]), set(fg.TRIALS))
        self.assertEqual(len(fg.TRIALS), 19)
        self.assertEqual(fg.guide(self.data), self.markdown)

    def test_screen_follows_shadow_and_waits_for_the_door(self):
        observations = {r["advance"]: r for g in self.data["scenes"].values()
                        for r in g["observations"]}
        self.assertEqual(len(observations), 62)
        for n, r in observations.items():
            self.assertEqual(r["screen"], list(fg.ACTIVE if 1520 <= n <= 5093 else fg.CLEAR))
            self.assertEqual(r["shadow"], 75 if 1519 <= n < 5093 else 0)
        self.assertEqual(observations[4905]["x"], 2032)
        self.assertEqual(observations[5093]["x"], 2075)
        clock = self.data["timing"]
        self.assertEqual((clock["crossing"], clock["cleanup"], clock["afterCrossing"]),
                         (4905, 5093, 188))
        self.assertEqual(clock["logicHolds"], [2650, 2655, 2662, 2666, 2679, 2684, 2740])
        for group in ("entry", "upper", "clear"):
            self.assertEqual(self.data["scenes"][group]["changed"], 0)

    def test_register_controls_and_visible_difference(self):
        limits = self.data["limits"]
        self.assertEqual([q["x"] for q in limits], list(fg.LIMITS))
        self.assertEqual([q["flags"] for q in limits], [181, 180, 180, 55])
        for q in limits:
            inside = q["x"] in (1024, 2031)
            self.assertEqual(q["inside"], inside)
            self.assertEqual(q["changed"], [0]*5 if inside else [0, 0, 375, 348, 348])
            self.assertEqual(q["changedWram"], [] if inside else
                             [0xC2, 0xC9, 0xCA, 0x1D28, 0x1D29, 0xFA20])

    def test_interior_poses_and_RGB5(self):
        sample = self.data["scenes"]["band"]
        self.assertEqual(set(sample["rgbaSequences"]), set(fg.BAND))
        self.assertEqual(sample["changed"], sum(r["changed"] for r in sample["observations"]))
        self.assertEqual((sample["samples"], sample["changed"], sample["isolatedLayerPixels"]),
                         (33, 6127, 3784704))
        self.assertEqual(sample["observations"][15]["changed"], 375)
        self.assertEqual([p["visible"] for p in sample["points"]], [0x24E4, 0x2D28, 0x49A3, 0x1D8B])
        for p in sample["points"][:-1]:
            self.assertEqual(p["visible"], fg.half(p["bgColor"], p["objColor"]))
        self.assertEqual([(p["pointer"], p["image"], p["marker"], p["uploads"][0]["source"])
                          for p in sample["poses"]],
                         [(0x0DBAA2, 12, 137, 0x2DA4A0), (0x0DBBD4, 22, 137, 0x2DCD00)])


if __name__ == "__main__":
    unittest.main()
