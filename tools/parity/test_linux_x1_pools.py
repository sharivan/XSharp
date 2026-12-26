"""Public controls for Snes9x stage loads, two background planes and the object pass."""
from hashlib import sha256
import json
from pathlib import Path
import sys
from tempfile import TemporaryDirectory
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import linux_probe_series as series
import linux_x1_pools as pools


class SmallControls(unittest.TestCase):
    def test_legacy_and_current_x1_routes_use_distinct_cores(self):
        old = series.Trial("old")
        new = series.Trial("new", snes9x=True)
        self.assertEqual(series.series_core("X1", {"a": old}), "BSNESv115+")
        self.assertEqual(series.series_core("X1", {"a": new}), "Snes9x")
        for name in ("X2", "X3"):
            self.assertEqual(series.series_core(name, {"a": old}), "BSNESv115+")
            with self.assertRaisesRegex(ValueError, "must use X1"):
                series.series_core(name, {"a": new})
        for collection in ({}, {"a": old, "b": new}):
            with self.assertRaisesRegex(ValueError, "mixed cores"):
                series.series_core("X1", collection)

    def test_smaller_domain_set_keeps_the_full_hash_and_size_checks(self):
        with TemporaryDirectory() as tmp:
            root = Path(tmp)
            row = []
            for domain, size in pools.DOMAINS.items():
                raw = bytes(size)
                (root/f"1-{domain}.bin").write_bytes(raw)
                row.append(sha256(raw).hexdigest().upper())
            (root/"frames.csv").write_text("frame,lag,WRAM,VRAM\n1,0,"+",".join(row)+"\n")
            fields = ["frame", "lag"]
            records = series.records(root, fields, [1], pools.DOMAINS)
            self.assertEqual(set(series.memory(root, 1, records[1], pools.DOMAINS)), {"WRAM", "VRAM"})
            with self.assertRaises(ValueError):
                series.records(root, fields, [1])
            for changed in (bytes(65535), bytes(65535)+b"\x01"):
                (root/"1-VRAM.bin").write_bytes(changed)
                with self.assertRaisesRegex(ValueError, "VRAM"):
                    series.memory(root, 1, records[1], pools.DOMAINS)

    def test_transfer_includes_common_tiles_and_stops_at_the_job_size(self):
        material = bytes([9])*512 + bytes([3])*7488
        v = bytearray(65536)
        v[0x2000:0x2000+len(material)] = material
        v[0x2000+len(material)] = 6
        pools.check_patterns(v, material)
        for addr in (0x2000, 0x21ff, 0x2200, 0x21ff+7488):
            v[addr] ^= 1
            with self.assertRaisesRegex(ValueError, "character bytes"):
                pools.check_patterns(v, material)
            v[addr] ^= 1

    def test_tile_bound_applies_to_the_partial_column_at_the_right(self):
        v = bytearray(65536)
        v[0xA800:0xA802] = (0x2001).to_bytes(2, "little")
        _, flags, last = pools.plane(v, 1, (1, 255), 64)
        self.assertEqual((last, flags[254], flags[255]), (1, 0, 1))
        with self.assertRaisesRegex(ValueError, "Tile exceeds"):
            pools.plane(v, 1, (1, 255), 32)

    def test_resource_at_completion_precedes_the_checkpoint_window(self):
        for stage, job, size, at in ((2, 13, 29696, 939), (11, 148, 7488, 922)):
            rows = []
            for i in range(905, 1021):
                words = [i, 0 if i < 909 else stage, 4 if i >= at else 2,
                         22 if 909 <= i < at else 0, job if i >= 916 else 15,
                         int(916 <= i < at-1), 156, size if i == at-1 else 0, 0]
                rows.append(["load", *map(str, words)])
            self.assertEqual(pools.validate_job(rows, stage, at)["bytes"], size)
            for i, column, other in ((909, 2, "0"), (916, 5, "27"), (at-1, 8, "0"), (at, 4, "22")):
                target = rows[i-905]
                before, target[column] = target[column], other
                with self.assertRaises(ValueError):
                    pools.validate_job(rows, stage, at)
                target[column] = before

    def test_dual_priority_transparency_and_bypass(self):
        pal = [0x2800, 0x0C80, 0x7357]
        self.assertEqual(pools.background(11, 1, 2, 0, 1, pal), (0x3DEB, True))
        self.assertEqual(pools.background(11, 0, 2, 0, 1, pal), (pal[2], False))
        self.assertEqual(pools.background(11, 0, 0, 1, 1, pal), (pal[0], False))
        for args in ((11, 1, 2, 1, 1), (11, 1, 2, 0, 0), (2, 1, 2, 0, 1), (11, 1, 0, 0, 1)):
            self.assertEqual(pools.background(*args, pal), (pal[1], False))

    def test_green_result_matches_six_bit_expansion_for_all_input_pairs(self):
        for x in range(32):
            for y in range(32):
                green = (2*x + (x >> 4) + 2*y + (y >> 4)) >> 2
                a, b = (x << 5) | 31, (y << 5) | (31 << 10)
                self.assertEqual(pools.snes9x_half(a, b), (15 << 10) | (green << 5) | 15)
        self.assertEqual(pools.snes9x_half(0x5B76, 0x6291), 0x5F13)
        self.assertEqual(pools.half(0x5B76, 0x6291), 0x5EF3)

    def test_effect_scan_excludes_unoccupied_and_next_pool_slots(self):
        w = bytearray(131072)
        w[0x1948], w[0x1952] = 1, 24
        for p in (0x1928, 0x1968, 0x1CE8, 0x1D08):
            w[p], w[p+10] = int(p != 0x1968), 12
        self.assertEqual(pools.removals("both", 1339, w), [])
        self.assertEqual([r[2] for r in pools.removals("both", 1340, w)], ["1948", "1928", "1CE8"])
        self.assertEqual([r[2] for r in pools.removals("both", 1341, w)], ["1928", "1CE8"])
        self.assertEqual(pools.effect(w)["children"], 2)
        self.assertEqual(pools.box([119, 255, 256]), [0, 0, 256, 2])
        self.assertIsNone(pools.box([]))
        w[0x194A] = 2
        with self.assertRaisesRegex(ValueError, "follower"):
            pools.removals("follow", 1340, w)


class PublishedPools(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        folder = series.audit.ROOT/"docs/parity/cloud-reviews"
        cls.report = json.loads((folder/"linux-x1-pools.json").read_text("utf-8"))
        cls.markdown = (folder/"linux-x1-pools.md").read_text("utf-8")
        cls.cases = cls.report["cases"]

    def test_receipt_and_guide_agree_with_the_checked_routes(self):
        self.assertEqual(self.markdown, pools.guide(self.report))
        p = self.report["provenance"]
        self.assertEqual((p["core"], p["romSha1"]), ("Snes9x", series.audit.REVISIONS["X1"]))
        self.assertIn("snes9xWbxZstSha256", p)
        self.assertNotIn("bsnesWbxZstSha256", p)
        self.assertEqual(set(p["warnings"]), set(pools.TRIALS))
        self.assertEqual(len(pools.TRIALS), 33)
        self.assertEqual(p["routes"], {key: trial.pilot_hash for key, trial in pools.TRIALS.items()
                                       if trial.pilot_hash})
        self.assertTrue(all(t.snes9x for t in pools.TRIALS.values()))
        self.assertEqual(sum(g["pixels"] for g in self.cases.values()), 6193152)
        self.assertEqual(sum(g["matches"] for g in self.cases.values()), 282)

    def test_timing_controls_and_object_partition(self):
        for key in pools.CASES:
            row = self.cases[key]
            stage, cp, variant, start, stop = pools.profile(key)
            self.assertEqual((row["checkpoint"], row["variant"]), (cp, variant))
            self.assertEqual(row["objectsFrom"], start-1)
            self.assertEqual([f["frame"] for f in row["frames"]], list(range(start, stop+1)))
            self.assertEqual(row["job"]["resource"], "0D" if stage == 2 else "94")
            self.assertLessEqual(32*(max(row["highestTiles"])+1), 512+row["job"]["bytes"])
            self.assertEqual(row["job"]["complete"]+1, row["job"]["checkpointWrite"])
            for f in row["frames"]:
                stats = f["counts"]
                self.assertEqual(f["lag"], 0)
                self.assertEqual(stats["dependsOnOBJ"], stats["objDirect"]+stats.get("objMixed", 0))
            self.assertEqual(sum(f["counts"]["dependsOnBG1"] for f in row["frames"]),
                             row["totals"]["dependsOnBG1"])
        self.assertEqual([self.cases[k]["totals"]["currentScrollMisses"] for k in pools.CASES],
                         [1248814, 1251283, 0, 0])
        self.assertEqual([self.cases[k]["totals"]["currentPaletteMisses"] for k in pools.CASES],
                         [3365, 0, 102, 44])

    def test_world_point_maps_surface_tile_and_dry_background(self):
        wet, dry = [self.cases[k]["pins"][0] for k in ("wet", "dry")]
        self.assertEqual((wet["world"], wet["screen"]), ([288, 705], [96, 192]))
        self.assertEqual(wet["texels"][0], dict(vram="AE08", word="27A1", slot="19", color="724D"))
        self.assertEqual(dry["texels"][0]["word"], "0000")
        self.assertEqual(wet["texels"][1], dry["texels"][1])
        self.assertEqual((wet["views"]["normal"], wet["views"]["noobj"], wet["views"]["nofg"]),
                         ("724D", "724D", "1903"))
        self.assertEqual(dry["views"]["normal"], "1903")
        self.assertEqual(pools.phases(self.cases["wet"]["frames"], "slot19"),
                         [(1333, 0x724D), (1334, 0x4DA8), (1342, 0x7B55),
                          (1350, 0x724D), (1358, 0x4DA8), (1366, 0x7B55)])

    def test_displacement_landing_and_child_timing(self):
        differences = self.report["playerDifferences"]
        self.assertEqual([r["frame"] for r in differences], list(range(1347, 1351)))
        self.assertEqual([r["wet"][1]-r["dry"][1] for r in differences], [-1, -2, -1, 0])
        self.assertEqual((differences[-1]["wet"][2], differences[-1]["dry"][2]), (8, 4))
        wet = self.cases["wet"]["frames"]
        self.assertEqual(next(r["frame"] for r in wet if r["follower"]["children"]), 1348)
        self.assertEqual(wet[18]["follower"], dict(status=1, kind=24, mode=2, latch=1,
                                                 x=321, y=704, children=4))
        self.assertFalse(any(r["follower"]["mode"] for r in self.cases["dry"]["frames"]))
        for key, expected in zip(pools.INTERVENTIONS, ((1, 1352, 20, 2053), (21, 1350, 22, 3572),
                                                      (17, 1350, 22, 4777))):
            data = self.report["interventions"][key]
            self.assertEqual((data["resets"], data["firstChanged"], data["changedImages"],
                              data["changedPixels"]), expected)
            self.assertEqual(sum(f["changed"] for f in data["frames"]), expected[-1])
            self.assertEqual(data["rgbaSequences"]["normal"], self.cases["wet"]["rgbaSequences"]["normal"])

    def test_fortress_object_and_one_green_unit_on_two_independent_routes(self):
        a, b = [self.cases[k] for k in ("3", "4")]
        self.assertEqual([s["totals"]["mixedTerrain"] for s in (a, b)], [675780, 430080])
        self.assertEqual([s["totals"]["objMixed"] for s in (a, b)], [31643, 8337])
        for case, count in ((a, 56), (b, 61)):
            self.assertEqual([f["counts"]["greenCarry"] for f in case["frames"]], [count]*15)
            self.assertEqual(case["example"]["observed"]-case["example"]["rgb555"], 32)
        self.assertEqual(a["pins"][1]["views"]["normal"], "3DEB")
        v = b["pins"][1]["views"]
        self.assertEqual((v["normal"], v["noobj"], v["nobg2"], v["obj"]), ("5A0D", "3DEB", "40C4", "40C4"))
        self.assertEqual(pools.snes9x_half(int(v["obj"], 16), int(v["bg2"], 16)), 0x5A0D)


if __name__ == "__main__":
    unittest.main()
