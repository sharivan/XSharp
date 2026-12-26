"""Exercise the three small-effect interpreters, controller gates and event-package joins."""
from collections import Counter
from hashlib import sha256
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_palette_cycles as cycles
from native_palette_cycles import asm, placements, snes


class ClockInput(unittest.TestCase):
    def test_revision_and_directory_end_are_checked_before_reading(self):
        for game, profile in cycles.PROFILES.items():
            with self.assertRaisesRegex(ValueError, "revision"):
                cycles.describe(game, b"")
            for index in (-1, profile.count):
                with self.assertRaisesRegex(ValueError, "directory"):
                    cycles._program(b"", profile, index)


@unittest.skipUnless(all(os.environ.get("XSHARP_TEST_ROM_" + g) for g in cycles.PROFILES),
                     "Requires the three approved USA images")
class PalettePrograms(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.images = {g: asm.load_game(g) for g in cycles.PROFILES}
        cls.reports = {g: cycles.describe(g, image) for g, image in cls.images.items()}

    def test_every_placement_and_all_shipped_definitions_including_the_alternate_route(self):
        expected = {"X1": (28, 20, 27, 30, 24, 130, 8249, 27),
                    "X2": (123, 60, 60, 75, 67, 354, 3820, 63),
                    "X3": (189, 91, 91, 104, 77, 607, 5509, 95)}
        for g, r in self.reports.items():
            counts = r["counts"]
            self.assertEqual(tuple(counts[k] for k in ("events", "raw", "effective", "selectors", "headers",
                                                        "frames", "eligible", "packagePrograms")), expected[g])
            directory = placements.decode_directory(self.images[g], placements.DIRECTORIES[g])
            actual = [(int(group["stage"], 16), index, int(group["raw"], 16))
                      for group in r["placements"] for index in group["events"]]
            self.assertEqual(sorted(actual), [(stage, row.index, row.parameter)
                                              for stage, (_, _, rows) in enumerate(directory)
                                              for row in rows if (row.kind, row.selector) == (1, 0x33)])
            self.assertEqual(sum(v["events"] for v in r["packages"]), len(actual))
        alternate, = [v for v in self.reports["X3"]["packages"] if v["vileAlive"]]
        self.assertEqual((alternate["stage"], alternate["package"], alternate["events"]),
                         ("0E", "11.xlevel", 12))
        self.assertEqual(alternate["selectors"], ["42", "43", "64", "65", "66", "67"])

    def test_range_union_never_charges_the_same_byte_twice(self):
        expected = {"X1": (60, 120, 408, 3200), "X2": (150, 600, 1259, 3268), "X3": (208, 832, 1690, 4046)}
        for g, report in self.reports.items():
            offsets = set()
            totals = Counter()
            evidence = Counter()
            for span in report["ranges"]:
                start = asm.offset(snes(span["address"]))
                self.assertEqual(start, int(span["fileOffset"], 16))
                end = start + span["length"]
                self.assertTrue(offsets.isdisjoint(range(start, end)))
                offsets.update(range(start, end))
                self.assertEqual(sha256(self.images[g][start:end]).hexdigest(), span["sha256"])
                totals[span["kind"]] += span["length"]
                evidence[span["evidence"]] += span["length"]
            self.assertEqual(tuple(totals[k] for k in ("pointer", "bounds", "command", "colors")), expected[g])
            self.assertEqual(len(offsets), report["counts"]["bytes"])
            self.assertEqual(evidence, Counter(report["counts"]["byEvidence"]))
        self.assertEqual(self.reports["X3"]["counts"]["byEvidence"]["boundary"], 110)

    def test_program_rollover_and_request_wrap_preserve_the_next_byte(self):
        p = cycles.PROFILES["X1"]
        image = self.images["X1"]
        program = self.reports["X1"]["programs"]["1C"]
        self.assertEqual((program["firstRepeat"], program["period"], program["loopFrame"]), (3060, 255, 11))
        cpu = cycles.Reader(image, p, db=p.db, d=p.slot, a=0x1C)
        cpu.put(0xA1, 0x12FE, 2)
        cpu.visit(p.init)
        self.assertEqual((cpu.word(0xA1), cpu.byte(cpu.d + 19)), (0x12FF, 255))
        for _ in range(254):
            cpu.visit(p.tick)
        self.assertEqual(cpu.word(0xA1), 0x12FF)
        self.assertEqual(cpu.byte(cpu.d + 19), 1)
        cpu.visit(p.tick)
        self.assertEqual((cpu.word(0xA1), cpu.byte(cpu.d + 19)), (0x1200, 255))
        self.assertEqual(cpu.reads, cycles._expected(p, program, 1, 0))

    def test_x1_remaps_only_the_program_and_retains_the_raw_activation_interval(self):
        groups = self.reports["X1"]["placements"]
        for stage, add, flag in (("04", 10, "1F96"), ("06", 14, "1F90")):
            rows = [g for g in groups if g["stage"] == stage]
            self.assertEqual(sum(len(g["events"]) for g in rows), 7 if stage == "04" else 3)
            for group in rows:
                self.assertEqual((group["bit6"], group["initial"], group["acquiredMode02"]),
                                 (flag, group["raw"], group["raw"]))
                self.assertEqual(int(group["acquired"], 16), int(group["raw"], 16) + add)
        p, image = cycles.PROFILES["X1"], self.images["X1"]
        cpu = cycles._actor(image, p, 6, 4)
        cpu.put(0x1F96, 64)
        cycles._dispatch(cpu, p)
        self.assertEqual(cpu.word(p.slot + 20), 0x81AA)
        cpu.put(p.hp, 1)
        cpu.put(p.player, 4240, 2)
        cycles._dispatch(cpu, p)
        self.assertEqual(cpu.byte(p.slot + 19), 9)
        cpu.put(p.player, 5496, 2)
        cycles._dispatch(cpu, p)
        self.assertEqual(cpu.byte(p.slot + 19), 9)
        cpu.put(p.player, 4239, 2)
        cpu.put(p.hp, 0x80)
        cycles._dispatch(cpu, p)
        self.assertEqual(cpu.word(p.slot), 0x0181)
        cpu.put(p.hp, 1)
        cycles._dispatch(cpu, p)
        self.assertEqual(cpu.word(p.slot), 0)

    def test_x1_alias_survives_while_exact_raw_duplicate_clears_the_placement_marker(self):
        p, image = cycles.PROFILES["X1"], self.images["X1"]
        rows = placements.decode_directory(image, placements.DIRECTORIES["X1"])[4][2]
        row = next(r for r in rows if (r.kind, r.selector, r.parameter) == (1, 0x33, 4))
        for other, live in ((4, False), (6, True)):
            cpu = cycles._actor(image, p, 4, 4, row)
            cpu.put(p.slot + 32, 0x0100, 2)
            cpu.put(p.slot + 42, other << 8 | 0x33, 2)
            cycles._dispatch(cpu, p)
            self.assertEqual(bool(cpu.word(p.slot)), live)
            self.assertEqual(bool(cpu.reads), live)
            self.assertEqual(cpu.byte(0x7EFA02 + 5 * row.index), int(live))

    def test_x2_stage_eight_gate_applies_only_to_the_running_clock(self):
        p, image = cycles.PROFILES["X2"], self.images["X2"]
        cpu = cycles._actor(image, p, 0x22, 8)
        cpu.put(0x1F38, 1)
        cpu.put(p.pause, 1)
        cpu.put(p.player + 3, 512, 2)
        cpu.put(p.hp, 1)
        cycles._dispatch(cpu, p)
        self.assertEqual((cpu.byte(p.slot + 1), cpu.byte(0xA1)), (2, 0))
        cycles._dispatch(cpu, p)
        self.assertEqual((cpu.byte(p.slot + 1), cpu.byte(0xA1), cpu.byte(p.slot + 19)), (4, 1, 4))
        cpu.put(p.pause, 0)
        cycles._dispatch(cpu, p)
        self.assertEqual((cpu.limits, cpu.byte(p.slot + 19)), ([], 4))
        cpu.put(0x1F38, 0)
        for x, y, remaining in [(0, 511, 4), (0, 1023, 4), (1535, 512, 4), (1534, 1022, 3), (0, 512, 2)]:
            cpu.put(p.player, x, 2)
            cpu.put(p.player + 3, y, 2)
            cycles._dispatch(cpu, p)
            self.assertEqual(cpu.byte(p.slot + 19), remaining)

    def test_x2_cross_program_jump_retains_destination_and_count_after_tick_24(self):
        p, image = cycles.PROFILES["X2"], self.images["X2"]
        programs = self.reports["X2"]["programs"]
        a, b = programs["4A"], programs["49"]
        self.assertEqual((a["firstRepeat"], a["period"], a["loopFrame"]), (48, 24, 4))
        self.assertEqual(a["frames"][3]["jump"], dict(at="05:857E", displacement=-30, target="05:8561"))
        self.assertEqual(a["frames"][4:], b["frames"])
        self.assertEqual((a["firstColor"], b["firstColor"]), (55, 71))
        cpu = cycles.Reader(image, p, db=p.db, d=p.slot, a=0x4A)
        cpu.visit(p.init)
        for _ in range(24):
            cpu.visit(p.tick)
        self.assertEqual((cpu.word(p.slot + 20), cpu.byte(p.slot + 15), cpu.byte(p.slot + 24)), (0x8561, 110, 4))
        self.assertEqual([k & 65535 for k, _ in cpu.writes if 0x300 <= k & 65535 < 0x400],
                         list(range(0x36E, 0x376)))
        self.assertNotIn("4A", {r["raw"] for r in self.reports["X2"]["placements"]})

    def test_x3_stage_two_inventory_rejects_before_duplicate_scan(self):
        p, image = cycles.PROFILES["X3"], self.images["X3"]
        rows = placements.decode_directory(image, placements.DIRECTORIES["X3"])[2][2]
        # Both paths retire, but inventory rejection writes $87 and a duplicate writes zero.
        row = next(r for r in rows if (r.kind, r.selector, r.parameter) == (1, 0x33, 0x59))
        for value, marker in ((0, 0x87), (64, 0)):
            cpu = cycles._actor(image, p, row.parameter, 2, row)
            cpu.put(0x1FC0, value)
            cpu.put(p.slot + 32, 1)
            cpu.put(p.slot + 42, 0x5933, 2)
            cycles._dispatch(cpu, p)
            self.assertEqual(cpu.word(p.slot), 0)
            self.assertFalse(cpu.reads)
            self.assertEqual(cpu.byte(0x7EFA02 + row.index * 5), marker)
        groups = [r for r in self.reports["X3"]["placements"] if r["stage"] == "02"]
        self.assertEqual(sum(len(r["events"]) for r in groups if r["initial"] is None), 11)
        self.assertEqual(sum(len(r["events"]) for r in groups if r["acquired"] is None), 9)

    def test_x3_suppression_precedes_both_axis_checks_and_never_restarts(self):
        p, image = cycles.PROFILES["X3"], self.images["X3"]
        cpu = cycles._actor(image, p, 0x35, 5)
        cpu.put(p.player, 256, 2)
        cpu.put(p.player + 3, 512, 2)
        cpu.put(p.hp, 0x81)
        cycles._dispatch(cpu, p)
        for flag, phase, remaining in ((128, 2, 0), (0, 4, 4), (128, 4, 4), (127, 4, 3)):
            cpu.put(0x1F5F, flag)
            cycles._dispatch(cpu, p)
            self.assertEqual((cpu.byte(p.slot + 1), cpu.byte(p.slot + 19)), (phase, remaining))
            self.assertEqual(len(cpu.limits), 0 if flag & 128 else 8)

    def test_zero_duration_headers_stop_before_the_first_long_read(self):
        r = self.reports["X3"]
        blocked = {code: v for code, v in r["programs"].items() if "boundary" in v}
        self.assertEqual(set(blocked), {"3F", "40", "41", "46", "47", "5A", "5B", "5C"})
        self.assertEqual(len({v["header"]["address"] for v in blocked.values()}), 6)
        self.assertFalse(set(blocked).intersection(a["raw"] for a in r["placements"]))
        for v in blocked.values():
            self.assertEqual(v["frames"], [])
            self.assertEqual((v["boundary"]["source"], v["boundary"]["stopBefore"]), ("0C:FFFF", "04:BC7E"))
        self.assertFalse(any(s["kind"] == "colors" and s["evidence"] == "boundary" for s in r["ranges"]))


if __name__ == "__main__":
    unittest.main()
