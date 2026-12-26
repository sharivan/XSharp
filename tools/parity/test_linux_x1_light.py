"""Check the X1 layer and bus evidence using synthetic inputs and the public receipt."""
from collections import Counter
import json
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import linux_x1_light as light


def plant_pair():
    w = bytearray(131072)
    w[0xC3] = 0xC0
    for p, base in ((0xAD2, 0xD1FE), (0xADC, 0xD2FD)):
        for j, n in enumerate((240, 240, 1)):
            start = p+3*j
            w[start] = n
            w[start+1:start+3] = (base+j*112).to_bytes(2, "little")
    w[0x1D1FE:0x1D1FE+224] = b"\xff"*224
    return w


class DisplayTests(unittest.TestCase):
    def test_adjacent_windows_cross_an_indirect_block_and_a_single_dot(self):
        w = plant_pair()
        for y in (111, 112):
            w[0x1D1FE+y], w[0x1D2FD+y] = 242, 255
        w[0x1D1FE+114], w[0x1D2FD+114] = 2, 2
        self.assertEqual(light.intervals(light.ranges(w, 0xC0)), [[111, 112, 242, 255], [114, 114, 2, 2]])
        w[0xC3] = 0
        self.assertEqual(light.intervals(light.ranges(w, 0)), [])
        with self.assertRaises(ValueError):
            light.ranges(w, 0xC0)

    def test_rejects_shifted_indirect_reads_and_unknown_layout(self):
        for p in (0xAD2, 0xAD3, 0xAD6, 0xAD9, 0xAE5):
            w = plant_pair()
            w[p] ^= 1
            with self.subTest(address=p), self.assertRaises(ValueError):
                light.ranges(w, 0xC0)

    def test_fixed_subtraction_never_borrows_between_channels(self):
        self.assertEqual(light.subtract(0x0C40, 1), 0x0820)
        self.assertEqual(light.subtract(0x0C40, 22), 0)
        self.assertEqual(light.subtract(0x7FFF, 22), (9 << 10)+(9 << 5)+9)
        self.assertEqual(light.subtract(0x7C01, 2), 29 << 10)

    def test_signed_oam_coordinates_and_second_character_page(self):
        o, v = bytearray(544), bytearray(65536)
        o[0:4] = bytes((255, 255, 0, 0xC5))
        o[512] = 1
        v[0xE000+2*6] = 2
        self.assertEqual(light.obj(v, o, 0, 0, 0), (0, 0xC5, 0xA1))
        with self.assertRaises(ValueError):
            light.obj(v, o, 0, 1, 0)
        with self.assertRaises(ValueError):
            light.obj(v, o, 0, 7, 0)

    def test_priority_uses_opacity_before_tile_priority(self):
        v = bytearray(65536)
        origins = [(0, 0), (0, 0)]
        self.assertEqual(light.foreground(v, origins, 0, 1, 1), 1)
        v[0xB001] = 32
        self.assertEqual(light.foreground(v, origins, 0, 1, 1), 2)
        self.assertEqual(light.foreground(v, origins, 0, 1, 0), 1)
        self.assertEqual(light.foreground(v, origins, 0, 0, 0), 0)
        v[0xA001] = 32
        self.assertEqual(light.foreground(v, origins, 0, 1, 1), 1)


class PublishedLights(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        root = light.series.audit.ROOT/"docs/parity/cloud-reviews"
        cls.receipt = json.loads((root/"linux-x1-light.json").read_text("utf-8"))
        cls.guide = (root/"linux-x1-light.md").read_text("utf-8")

    def test_reproducible_guide_and_replay_counts(self):
        r = self.receipt
        self.assertEqual(light.guide(r), self.guide)
        self.assertEqual(r["romSha1"], light.series.audit.REVISIONS["X1"])
        audit = r["characters"]
        self.assertFalse(audit["stagePatternsVerified"])
        self.assertEqual((audit["source"], audit["checks"], audit["byteStart"]), ("Intro", 112, 0x2200))
        self.assertEqual([(k, d["resource"], d["bytes"]) for k, d in audit["jobs"].items()],
                         [("0", "1B", 18432), ("1", "27", 24064), ("6", "60", 19456)])
        self.assertEqual(audit["jobs"]["0"]["sha256"],
                         "A0C15888917945CA9B8BCAAE4895832A95B0F3A3AD91D46B17D4F38D7BAFF65F")
        self.assertIn("mixed-stage controls", self.guide)
        with self.assertRaisesRegex(ValueError, "character set"):
            light.retained_intro(bytes(65536), {int(k): v for k, v in audit["jobs"].items()}, 1)
        self.assertEqual(len(light.TRIALS), 17)
        self.assertEqual(set(r["warnings"]), set(light.TRIALS))
        self.assertEqual(r["routes"], {k: t.pilot_hash for k, t in light.TRIALS.items() if t.pilot_hash})
        for k, ranges in (("water", light.WATER), ("hot", light.HOT)):
            self.assertEqual(r[k]["samples"], len(light.indices(ranges)))
            self.assertEqual([s["frame"] for s in r[k]["observations"]], light.indices(ranges))
        self.assertEqual(r["hot"]["rgbaSequences"]["normal"], r["hot"]["rgbaSequences"]["beam"])
        self.assertEqual(r["hot"]["rgbaSequences"]["bg3"], r["hot"]["rgbaSequences"]["empty"])

    def test_water_timing_and_layer_witnesses(self):
        w = self.receipt["water"]
        states = {s["frame"]: s for s in w["observations"]}
        self.assertEqual((states[1014]["wram"], states[1014]["cgram"], states[1014]["descriptor"]),
                         (0x5565, 0x412B, 0))
        self.assertEqual((states[1015]["cgram"], states[1015]["descriptor"]), (0x5565, 0x2002))
        self.assertTrue(all(r["firstRow"] == (128 if n >= 1015 else None) for n, r in states.items()))
        filled = Counter(r["full"] for r in states.values() if "full" in r)
        self.assertEqual(filled, {2048: 35, 2031: 6})
        self.assertEqual(sum(r.get("halved", 0) for r in states.values()), 923750)
        expected = [(0xA1, 0x7FFF, 0x7FFF), (0x98, 0x7900, 0x6522), (0xA1, 0x7FFF, 0x6AB2)]
        self.assertEqual([(r["index"], r["source"], r["final"]) for r in w["points"]], expected)

    def test_active_ranges_and_buffer_handoff(self):
        h = self.receipt["hot"]
        states = {r["frame"]: r for r in h["observations"]}
        self.assertEqual([states[i]["actor"]["x"] for i in (2692, 2693, 2694)], [224, 218, 212])
        self.assertEqual([states[i]["actor"]["step"] for i in (2692, 2693, 2694)], [0, 2, 4])
        self.assertEqual(states[2718]["line56"], [102, 255])
        self.assertEqual(states[2718]["nextLine56"], [96, 255])
        for r in states.values():
            spans = r["activeRanges"]
            self.assertEqual(r["protected"], sum((b-a+1)*(d-c+1) for a, b, c, d in spans))
            self.assertTrue(all(0 <= a <= b < 224 and 0 <= c <= d < 256 for a, b, c, d in spans))
            self.assertTrue(all(a[1] < b[0] for a, b in zip(spans, spans[1:])))
            self.assertEqual(sum(r["sources"]), 57344)
            self.assertEqual(sum(r["protectedSources"]), r["protected"])
        self.assertEqual(sum(r["protected"] for r in states.values()), 127138)
        self.assertEqual(states[2758]["activeRanges"], [[42, 42, 0, 39]])
        self.assertEqual(states[2759]["activeRanges"], [])
        self.assertIsNone(states[2758]["actor"])

    def test_register_order_and_identical_sprites_on_both_sides(self):
        p = self.receipt["ports"]
        self.assertEqual(p["frames"], 213)
        for i, expected in ((2694, ("87A749", 4, 98, 32)), (2758, ("87A970", 55, 81, 0))):
            r = p["boundaries"][str(i)]
            self.assertEqual(tuple(q["site"] for q in r[:6]), light.WRITES)
            self.assertEqual([q["A"] for q in r[1:6]], [0xAF, 0x36, 0x56, 0x96, 0xC0])
            self.assertIn(expected, [(q["site"], q["V"], q["H"], q["A"]) for q in r[6:]])
        self.assertEqual(p["boundaries"]["2759"][5]["A"], 0)
        pairs = self.receipt["hot"]["points"]
        self.assertEqual(len(pairs), 6)
        for l, r in zip(pairs[::2], pairs[1::2]):
            self.assertEqual(l["slot"], r["slot"])
            self.assertEqual(l["index"], r["index"])
            self.assertEqual({l["empty"], r["empty"]}, {0, 0x0C40})
            self.assertEqual(len({l["source"], r["source"], l["final"], r["final"]}), 1)


if __name__ == "__main__":
    unittest.main()
