"""Clock, state and image checks independent of the private X3 emulator files."""
from collections import defaultdict
import json
from pathlib import Path
from types import SimpleNamespace
import sys
from tempfile import TemporaryDirectory
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import linux_x3_drain as drain


class Beam(unittest.TestCase):
    def test_long_dots_short_line_and_wrap(self):
        self.assertEqual([drain.beam(0, n, False)[1] for n in
                          (1290, 1292, 1294, 1296, 1308, 1310, 1312, 1314, 1362)],
                         [322, 323, 323, 323, 326, 327, 327, 327, 339])
        self.assertEqual(drain.beam(0, 15*1364+1358, True), (240, 339))
        self.assertEqual(drain.beam(0, 16*1364-4, True), (241, 0))
        self.assertEqual(drain.beam(0, 16*1364-4, False), (240, 339))
        self.assertEqual(drain.beam(0, 37*1364-4, True), (0, 0))
        self.assertEqual(drain.beam(0, 37*1364, False), (0, 0))

    def test_two_clock_phase_needs_resolving_evidence(self):
        a = SimpleNamespace(site="001FF3", tick=100, v=225, h=21)
        b = SimpleNamespace(site="7E2000", tick=132, v=225, h=29)
        c = SimpleNamespace(site="tap", tick=134, v=225, h=29)
        d = SimpleNamespace(site="tap", tick=100+37*1364-4, v=0, h=21)
        with self.assertRaisesRegex(ValueError, "ambiguous"):
            drain.infer([a, b])
        self.assertEqual(drain.infer([a, b, c]), (84, None))
        self.assertEqual(drain.infer([a, b, c, d]), (84, True))
        d.h = 20
        self.assertEqual(drain.infer([a, b, c, d]), (84, False))
        d.h = 22
        with self.assertRaisesRegex(ValueError, "Inconsistent"):
            drain.infer([a, b, c, d])

    def test_same_reported_dot_straddles_the_fast_ppu_boundary(self):
        for v in (1, 43, 46, 224):
            self.assertEqual([drain.render_rows(v, x) for x in (508, 510, 512, 514, 516)],
                             [v-1, v-1, v-1, v, v])
        for v, h in ((0, 0), (225, 12), (43, -4), (45, 513), (1, 1364)):
            with self.assertRaises(ValueError):
                drain.render_rows(v, h)

    def test_raster_requires_a_contiguous_column_at_the_left_edge(self):
        dry = [0]*(256*224)
        for rows in (0, 1, 43, 46, 224):
            full = dry.copy()
            full[:256*rows:256] = [4]*rows
            self.assertEqual(drain.prefix_diff(full, dry), rows)
        for bad in (1, 256, 256*223+255):
            broken = dry.copy()
            broken[bad] = 1
            with self.assertRaisesRegex(ValueError, "shape"):
                drain.prefix_diff(broken, dry)
        with self.assertRaisesRegex(ValueError, "dimensions"):
            drain.prefix_diff(dry[:-1], dry)

    def test_clock_differences_include_moved_forty_clock_intervals(self):
        path = [(2, "001FF3"), (34, "7E2000"), (96, "7E2076"), (160, "39B829"), (190, "end")]
        masked = [(100, "001FF3"), (132, "7E2000"), (154, "7E2076"), (188, "39B829")]
        delta = drain.changes(path, masked)
        self.assertEqual((delta["earlierBy"], delta["plus40"], delta["minus40"]), (70, 1, 0))
        self.assertEqual(delta["others"], [dict(pc="7E2076", normal=64, control=34, difference=30)])
        with self.assertRaisesRegex(ValueError, "Different path"):
            drain.changes(path, masked[:2]+masked[3:])
        with self.assertRaisesRegex(ValueError, "No fetch"):
            drain.changes(path, masked[:-1])

    def test_pc_trace_must_be_ordered_and_include_the_full_four_nmis(self):
        with TemporaryDirectory() as t:
            root = Path(t)
            p = root/"cycles.csv"
            text = "".join(f"{n},001FF3\n{n+32},7E2000\n{n+90},{stop}\n" for n, stop in
                           zip((2, 102, 202, 302), ("39B871", "39B871", "39B860", "7E233E")))
            p.write_text(text)
            self.assertEqual(list(drain.trace(root, 17)), [17, 18, 19, 20])
            for error in (text.replace("34,7E", "32,7E", 1), text.replace("92,", "93,", 1),
                          text.replace("39B860", "39B871"), text.replace("2,001FF3", "2,foo", 1)):
                p.write_text(error)
                with self.assertRaises(ValueError):
                    drain.trace(root, 17)

    def test_suppress_rejects_unrestored_width_or_address(self):
        path = [(32, "7E2073"), (62, "7E2076")]
        log = dict(suppress=[["70", "7E2073", "32", "257", "52"]],
                   restore=[["70", "7E2076", "62", "256", "257", "52"]])
        self.assertEqual(drain.suppressed("walk-md", 70, log, path), ["7E2073"])
        for i, wrong in enumerate(("69", "7E2075", "60", "0", "259", "36")):
            new = log["restore"][0].copy()
            new[i] = wrong
            with self.assertRaises(ValueError):
                drain.suppressed("walk-md", 70, dict(log, restore=[new]), path)

    def test_byte_count_control_requires_the_original_y_and_flags(self):
        w = bytearray(131072)
        log = defaultdict(list, length=[["70", "7E2059", "544", "528", "36"]],
                          restoreY=[["70", "7E205C", "528", "544", "36"]])
        result = drain.check_control("walk-len528", 70, log, w, ("",))
        self.assertEqual(result["oamLength"], 528)
        for idx, bad in ((0, "71"), (1, "7E205D"), (2, "527"), (3, "543"), (4, "52")):
            new = log["restoreY"][0].copy()
            new[idx] = bad
            with self.assertRaisesRegex(ValueError, "Y restore"):
                drain.check_control("walk-len528", 70, dict(log, restoreY=[new]), w, ("",))


class PublishedDrain(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        base = drain.series.audit.ROOT/"docs/parity/cloud-reviews"
        cls.data = json.loads((base/"linux-x3-drain.json").read_text("utf-8"))
        cls.cases = cls.data["cases"]
        cls.markdown = (base/"linux-x3-drain.md").read_text("utf-8")

    def test_guide_and_trusted_route(self):
        self.assertEqual(drain.guide(self.data), self.markdown)
        proof = self.data["provenance"]
        self.assertEqual((proof["game"], proof["core"], proof["romSha1"]),
                         ("X3", "BSNESv115+", drain.series.audit.REVISIONS["X3"]))
        self.assertEqual(proof["routes"], {"pilot": drain.TRIALS["pilot"].pilot_hash})
        self.assertEqual(set(proof["warnings"]), set(drain.TRIALS))
        self.assertEqual((len(drain.TRIALS), len(self.cases)), (53, 29))
        for name, spec in drain.TRIALS.items():
            if name in drain.ROUTES:
                self.assertEqual((spec.route, spec.seed), ("pilot", 4380))
            elif name != "pilot":
                route = name.split("-")[0]
                self.assertEqual((spec.route, spec.seed), (route, self.cases[route]["frame"]-3))

    def test_inputs_move_the_event_without_changing_its_path(self):
        points = [(4996, 109668, 43, 170), (5004, 109662, 43, 163), (5015, 109668, 43, 171),
                  (4963, 109660, 43, 165), (5001, 109668, 43, 166), (5026, 114002, 46, 226)]
        for key, expected in zip(drain.ROUTES, points):
            case = self.cases[key]
            r = case["release"]
            self.assertEqual((case["frame"], r["elapsed"], r["v"], r["h"]), expected)
            self.assertEqual((r["fromEvent"], r["helperInstructions"], r["action"]), (970, 14, 30))
            self.assertEqual(case["door"]["priorToAdvance"], case["frame"]-557)
            self.assertEqual(case["door"]["x"], 4581)
            self.assertEqual(len(case["load"]["active"]), 16+int(key == "charge"))
            self.assertEqual(case["display"]["rgbaSequences"]["observer"],
                             case["display"]["rgbaSequences"]["normal"])
        self.assertEqual(self.cases["walk"]["release"]["visit"]["W06212C"], [109662, 43, 168])
        self.assertEqual(self.cases["walk"]["release"]["writeClock"], 1785102504)
        self.assertEqual(self.cases["charge"]["load"]["active"][0], "0B48=FF.01.01.00")
        self.assertEqual(self.cases["charge"]["pathSpans"]["00DC2D-00DC3E"],
                         dict(clocks=3258, instructions=115))

    def test_interrupts_and_store_phases(self):
        for name, case in self.cases.items():
            nmi = case["interrupts"]
            self.assertEqual([i["advance"] for i in nmi], list(range(case["frame"]-2, case["frame"]+2)))
            self.assertEqual([i["after"] for i in nmi], [1533, 1534, 1535, 1535])
            self.assertEqual([i["c4"] for i in nmi], [128, 128, 128, 0])
            self.assertEqual([i["descriptor"] for i in nmi], [1, 1, 0, 0])
            r = case["release"]
            pc = r["visit"]
            self.assertEqual(pc["39B829"][0]-pc["W06212C"][0], 6)
            self.assertEqual(pc["W06212C"][0]-pc["39B826"][0], 64 if name == "walk-hd" else 24)
            m = nmi[2]
            self.assertEqual(r["writeClock"], m["origin"]+r["elapsed"])
            self.assertEqual(drain.beam(m["phase"], r["elapsed"]+32, m["shortLine240"]), (r["v"], r["h"]))
            self.assertEqual(r["predictedRows"], drain.render_rows(r["v"], r["lineClock"]))
            if "display" in case:
                self.assertEqual(case["display"]["changedRows"], [224, 224, r["predictedRows"], 0])
                self.assertIn(name+"-no-water", drain.TRIALS)
        self.assertEqual(sum("display" in v for v in self.cases.values()), 17)

    def test_isolated_transfers_and_paths(self):
        for key, delta in (("walk-md", 4536), ("walk-hd", 88), ("jump-hd", 136),
                           ("charge-oam", 4528), ("charge-pal", 832), ("charge-md", 5320),
                           ("charge-hd", 88), ("charge-cancel", 0)):
            self.assertEqual(self.cases[key]["comparison"]["earlierBy"], delta)
        self.assertEqual(self.cases["charge-nopalette"]["release"]["elapsed"], 112894)
        self.assertEqual([self.cases[k]["release"]["helperInstructions"] for k in drain.EXTRA],
                         [14, 14, 9, 4, 14, 14])
        self.assertEqual([self.cases[k]["display"]["changedRows"][2] for k in drain.EXTRA],
                         [42, 36, 42, 42, 43, 43])
        self.assertEqual([len(self.cases[k]["load"]["excluded"]) for k in drain.EXTRA[:2]], [1, 8])

    def test_adjacent_lengths_and_two_sides_of_dot_128(self):
        for key, pair in zip(drain.LIMITS, ((508, 42), (504, 42), (512, 42), (514, 46), (526, 43))):
            case = self.cases[key]
            self.assertEqual((case["release"]["lineClock"], case["display"]["changedRows"][2]), pair)
            self.assertEqual(case["load"]["oamLength"], int(key.split("len")[1]))
        self.assertEqual([self.cases[k]["release"]["h"] for k in drain.LIMITS[2:4]], [128, 128])


if __name__ == "__main__":
    unittest.main()
