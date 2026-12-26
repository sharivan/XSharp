"""Public regressions for X1 stage selection, layer evidence and the publication boundary."""
from hashlib import sha256
import json
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import linux_probe_series as series
import linux_x1_glow as glow


def window(left):
    prior = bytearray(131072)
    live = bytearray(131072)
    live[0xC3] = 0xC0
    for i, base in enumerate((left, left+255)):
        at = 0xB22 + 10*i
        for j, lines in enumerate((240, 240, 1)):
            prior[at+j*3] = lines
            prior[at+j*3+1:at+j*3+3] = (base+112*j).to_bytes(2, "little")
        for data in (prior, live):
            data[65536+base:65536+base+224] = bytes([9+12*i])*224
    live[0xAD2:0xAE6] = prior[0xB22:0xB36]
    return live, prior


class Controls(unittest.TestCase):
    def test_selected_job_checks_each_transfer_boundary(self):
        common, data = b"\x19"*512, b"\x20"*24064
        job = dict(bytes=len(data), sha256=sha256(data).hexdigest().upper())
        v = bytearray(65536)
        v[0x2000:0x8000] = common+data
        v[0x8000] = 1
        glow.patterns(v, job, common)
        for error in (0x2000, 0x21FF, 0x2200, 0x7FFF):
            v[error] ^= 1
            with self.assertRaisesRegex(ValueError, "patterns"):
                glow.patterns(v, job, common)
            v[error] ^= 1
        with self.assertRaisesRegex(ValueError, "common"):
            glow.patterns(v[:-1], job, common)

    def test_stage_latch_and_worker_completion_do_not_share_a_gate(self):
        for stage, job, size, gate in ((1, 39, 24064, 935), (6, 96, 19456, 931)):
            rows = []
            for t in range(905, 1021):
                state = (t, stage if t >= 909 else 0, 2 if t < gate else 4,
                         22 if 909 <= t < gate else 0, 27 if t < 916 else job,
                         int(916 <= t < gate-1), 0, size if t == gate-1 else 0, 0)
                rows.append(["load", *map(str, state)])
            self.assertEqual(glow.pools.validate_job(rows, stage, gate)["complete"], gate-1)
            for t, k, x in ((909, 2, 0), (917, 5, 27), (gate-1, 6, 1), (gate, 3, 2)):
                row = rows[t-905]
                before, row[k] = row[k], str(x)
                with self.assertRaises(ValueError):
                    glow.pools.validate_job(rows, stage, gate)
                row[k] = before

    def test_intensity_uses_rounding_per_component(self):
        for n in range(32):
            for level in range(16):
                self.assertEqual(glow.scale(n*1057, level), round(n*level/15)*1057)
        self.assertEqual(glow.scale(0x5565, 2), 0x0C21)
        self.assertEqual(glow.scale(0x7FFF, 128), 0)
        with self.assertRaises(ValueError):
            glow.scale(0x5565, 16)
        self.assertEqual([glow.front(*row) for row in (
            (0, 0, 0, 1), (0, 1, 1, 0), (1, 0, 0, 1), (1, 2, 0, 1), (1, 2, 1, 1))], [0, 2, 1, 2, 1])

    def test_indirect_wave_lengths_and_published_buffer(self):
        prev = bytearray(131072)
        prev[0x1E90:0x1E92] = (591).to_bytes(2, "little")
        start = 0xDA3E
        for i, count in enumerate((112, 57, 144, 144, 144, 135, 1)):
            source = start if 2 <= i <= 5 else start+34
            prev[0xB36+3*i:0xB39+3*i] = bytes([count])+source.to_bytes(2, "little")
        words = [591+k % 4 for k in range(17)]+[591]
        prev[0x1DA3E:0x1DA62] = b"".join(n.to_bytes(2, "little") for n in words)
        live = bytearray(prev)
        live[0xC3] = 32
        live[0xAAF:0xAB6] = bytes.fromhex("01 42 10 E6 0A 00 7F")
        live[0xAE6:0xB1B] = prev[0xB36:0xB6B]
        self.assertEqual(glow.water_table(live, prev), (start, words))
        self.assertEqual(glow.wave_lines(words), [591]*169 + [591, 592, 593, 594]*13 + [591, 592, 593])
        for addr in (0xC3, 0xAB0, 0xAE9, 0x1DA42, 0x1DA61):
            live[addr] ^= 1
            with self.assertRaises(ValueError):
                glow.water_table(live, prev)
            live[addr] ^= 1

    def test_prior_contents_of_selected_edges_and_inclusive_width(self):
        for base in (0xD1FE, 0xD3FC):
            live, prior = window(base)
            spans = [(9, 21)]*224
            self.assertEqual(glow.published_window(live, prior), (spans, 0))
            live[0x10000+base+111] = 11
            live[0x10000+base+255+112] = 20
            live[0x10000+base+223] = 25
            self.assertEqual(glow.published_window(live, prior), (spans, 2+1+13))
            self.assertEqual(spans[223], (9, 21))
            live[0xADC] = 0
            with self.assertRaisesRegex(ValueError, "published"):
                glow.published_window(live, prior)
            live[0xC3] = 0
            self.assertEqual(glow.published_window(live, prior), ([(255, 0)]*224, 0))

    def test_mixed_window_halves_fail_even_if_selector_copy_matches(self):
        live, prior = window(0xD1FE)
        other, _ = window(0xD3FC)
        live[0xADC:0xAE6] = prior[0xB2C:0xB36] = other[0xADC:0xAE6]
        with self.assertRaisesRegex(ValueError, "Mixed light"):
            glow.published_window(live, prior)


class Measurements(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        folder = series.audit.ROOT/"docs/parity/cloud-reviews"
        cls.report = json.loads((folder/"linux-x1-glow.json").read_text("utf-8"))
        cls.markdown = (folder/"linux-x1-glow.md").read_text("utf-8")
        cls.water, cls.lamp = ({f["frame"]: f for f in cls.report[tag]["frames"]} for tag in ("water", "lamp"))

    def test_pinned_route_and_guide(self):
        self.assertEqual(self.markdown, glow.guide(self.report))
        p = self.report["provenance"]
        self.assertEqual((p["core"], p["romSha1"]), ("Snes9x", series.audit.REVISIONS["X1"]))
        self.assertIn("snes9xWbxZstSha256", p)
        self.assertEqual(set(p["warnings"]), set(glow.TRIALS))
        self.assertEqual(len(glow.TRIALS), 21)
        self.assertEqual(p["routes"], {k: t.pilot_hash for k, t in glow.TRIALS.items() if t.pilot_hash})
        self.assertTrue(all(t.snes9x for t in glow.TRIALS.values()))
        for tag, expected in (("water", ("27", 24064, 934, 990)), ("lamp", ("60", 19456, 930, 2550))):
            data = self.report[tag]
            stage, at, _, first, last = glow.SETS[tag]
            route = data["route"]
            job = route["job"]
            self.assertEqual((job["resource"], job["bytes"], job["complete"], route["restore"]), expected)
            self.assertEqual((job["first"], job["stage"], job["checkpointWrite"]), (916, stage, at))
            self.assertEqual(route["matchedStateRows"], last-route["restore"])
            self.assertEqual([f["frame"] for f in data["frames"]], list(range(first, last+1)))
            self.assertFalse(any(f["lag"] for f in data["frames"]))
            self.assertLessEqual((max(data["highestTile"])+1)*32, job["bytes"]+512)

    def test_wet_region_and_divider(self):
        w = self.water
        self.assertEqual((w[1018]["displayLevel"], w[1018]["nextLevel"]), (128, 2))
        self.assertEqual((w[1019]["entry1"], w[1019]["descriptor"], w[1019]["changed"]), (0x5565, 0, 0))
        self.assertEqual((w[1020]["isolatedColor"], w[1020]["descriptor"]), (0x0C21, 0x2002))
        self.assertEqual((w[1044]["displayLevel"], w[1045]["displayLevel"]), (14, 15))
        self.assertEqual([n for n, f in w.items() if f["underwaterObj"]], list(range(1203, 1229)))
        self.assertEqual(sum(f["underwaterObj"] for f in w.values()), 8284)
        for n in range(1019, 1229):
            t, f = n-1018, w[n]
            self.assertEqual((f["divider"], f["slotPhase"]), (4-t % 4, t//4))
            if n >= 1020:
                self.assertEqual((f["changed"], f["wave"]["base"]), (96*256, 591))
                self.assertEqual(f["wave"]["buffer"], "DA1A" if n % 2 == 0 else "DA3E")
        samples = {(s["frame"], *s["screen"]): s["actual"] for s in self.report["water"]["probes"]}
        for n, result in ((1209, 0x5A2E), (1214, 0x4DCB)):
            p = samples[n, 126, 128]
            self.assertEqual((p["normal"], p["bg123"]), (result, 0x6A8F))
            self.assertEqual(glow.pools.snes9x_half(p["obj"], p["bg3"]), result)
        p = samples[1214, 128, 153]
        self.assertEqual((p["obj"], p["normal"], p["bg123"]), (0x7FFF, 0x28A6, 0x28A6))

    def test_first_water_image_and_delayed_enable(self):
        self.assertEqual([(n, f["bg2Mismatch"]) for n, f in self.water.items() if f["bg2Mismatch"]],
                         [(1020, 30563)])
        d = self.report["delayed"]["frames"]
        self.assertEqual([f["frame"] for f in d], list(range(1018, 1025)))
        self.assertEqual([(f["frame"], f["changed"]) for f in d if any(f["changed"].values())],
                         [(1020, dict(normal=15561, bg2=31331))])
        self.assertEqual([(f["frame"], f["wramOffsets"]) for f in d if f["frame"] != 1020 and f["wramOffsets"]],
                         [(1022, ["02FD"])])
        self.assertEqual((d[2]["delayedMask"], d[2]["originalMask"], self.water[1020]["blackRows"]), (0, 32, 14))

    def test_lamp_composition_and_one_late_reuse(self):
        data = self.lamp
        self.assertEqual([n for n, f in data.items() if f["protected"]], list(range(2777, 2842)))
        self.assertEqual([n for n, f in data.items() if "cpu" in f], list(range(2767, 2842)))
        self.assertEqual([(n, f["overwritten"]) for n, f in data.items() if f["overwritten"]], [(2824, 1610)])
        self.assertEqual([sum(f["visibleSprites"][i] for f in data.values()) for i in range(2)], [431361, 9288])
        self.assertEqual(sum(f["protected"] for f in data.values()), 384290)
        for n, f in data.items():
            self.assertEqual(sum(f["sources"]), glow.SIZE)
            self.assertEqual(sum(f["protectedSources"]), f["protected"])
            self.assertEqual(sum((b-a+1)*(d-c+1) for a, b, c, d in f["bands"]), f["protected"])
            if n > 2590:
                self.assertEqual(data[n-1]["nextSubtract"], f["subtract"])
            if "cpu" in f:
                v = f["cpu"]
                self.assertEqual((v["second"], v["publications"], v["toggles"]),
                                 (n == 2824, 2 if n == 2824 else 1, 2 if n == 2824 else 1))
        f = data[2824]["cpu"]
        self.assertEqual((f["motion"], f["x"], f["hp"], f["live"], f["pending"]), (1, -65, 0, 0xD1FE, 0xD1FE))
        self.assertEqual([data[n]["protected"] for n in (2823, 2824, 2825)], [12340, 12340, 11008])
        self.assertEqual((data[2841]["actor"], data[2841]["reservation"], data[2841]["bands"]),
                         (None, 0, [[42, 42, 0, 39]]))
        self.assertEqual((data[2841]["mask"], data[2842]["mask"]), (192, 0))
        probes = {(s["frame"], *s["screen"]): s["actual"] for s in self.report["lamp"]["probes"]}
        self.assertEqual([probes[2797, x, 56]["normal"] for x in (130, 131)], [0x229D, 0x229D])
        self.assertEqual([probes[2797, x, 56]["bg123"] for x in (130, 131)], [0, 0x394A])
        self.assertEqual([probes[n, 12, 18]["normal"] for n in (2824, 2825)], [0x530E, 0x0040])
        self.assertEqual([probes[n, 0, 20]["normal"] for n in (2824, 2825)], [0x0040, 0x530E])


if __name__ == "__main__":
    unittest.main()
