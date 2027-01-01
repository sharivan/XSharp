"""Regression cases for type 1 $16, stage 01 terrain, the first overlap and quota."""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_x1_stage01_columns as columns
from native_probe import C, Z


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "Requires X1 USA")
class ColumnTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = columns.asm.load_game("X1")
        cls.report = columns.describe(cls.image)
        cls.trace = cls.report["replay"]
        cls.frames = {s["age"]: s for s in cls.trace["samples"]}

    def test_centered_sound_on_active_visits_including_last_one(self):
        for remaining, clock, audible in ((255, 15, False), (255, 16, True),
                                           (2, 0, True), (1, 0, False)):
            with self.subTest(remaining=remaining, clock=clock):
                cpu = self.call(phase_time=remaining)
                cpu.put(0x0B9C, clock)
                cpu.run(columns.ENTRY, limit=20000)
                self.assertEqual(cpu.trace.count(0x8088CD), int(audible))
                self.assertEqual(cpu.byte(0x0BA3), 2 if audible else 0)
                if audible:
                    self.assertEqual(cpu.word(0x0B72), 0x0075)

    def call(self, **values):
        return columns.active_dispatch(self.image, **values)

    def test_event_manifest_and_current_export_boundary(self):
        r, p = self.report, self.report["package"]
        self.assertEqual((r["entry"]["fileOffset"], p["source"]["fileOffset"]), ("00F483", "0286BD"))
        self.assertEqual(p["event"], dict(index=35, type=1, id=22, subtype=0, x=4544, y=656, match=0, flags=4))
        self.assertEqual((p["entitiesAtOrigin"], p["cycleFiles"]), ([], []))
        self.assertEqual((self.trace["geometryBytes"], r["ranges"][0]["length"]), (40, 16))

    def test_relative_map_origins_are_two_rows_above_nominal_bottom(self):
        columns_data = self.report["columns"]
        self.assertEqual([c["mapY"] for c in columns_data], [688, 672, 640, 656])
        self.assertEqual([c["y"] + c["halfHeight"] - c["mapY"] for c in columns_data], [32] * 4)
        first, start, end = self.trace["mapVisits"]
        self.assertEqual(first["firstBytes"], ["7E:6D28", "7E:6914", "7E:6758", "7E:637C"])
        self.assertEqual(first["unadjustedFirstBytes"], ["7E:6D68", "7E:6954", "7E:6798", "7E:63BC"])
        self.assertEqual([r["selectors"] for r in (first, start, end)],
                         [["0B"] * 4, ["10", "11", "12", "13"], ["0C", "0D", "0E", "0F"]])
        self.assertEqual([(r["age"], r["mapWords"], r["queueBytes"], r["dmaStarts"])
                          for r in (first, start, end)], [(240, 8, 0, 0), (300, 116, 256, 8), (555, 116, 256, 8)])

    def test_palette_order_and_double_tick_include_active_expiry(self):
        self.assertEqual(self.trace["totals"], dict(scans=254, contacts=1016, ticks=813, publications=143, setups=3))
        self.assertEqual(self.trace["periodicCommands"], list(range(304, 545, 16)))
        expected = {
            0: (0, 240, 0, 6, ["85:D920"]),
            239: (0, 1, 1, 1, []),
            240: (2, 60, 1, 4, ["85:D940", "85:D8E0"]),
            299: (2, 1, 1, 1, []),
            300: (4, 255, 1, 6, ["85:D900", "85:D920"]),
            301: (4, 254, 2, 4, []),
            303: (4, 252, 2, 6, ["85:D940"]),
            555: (0, 240, 2, 6, ["85:D940"]),
            556: (0, 239, 1, 5, []),
        }
        for age, row in expected.items():
            frame = self.frames[age]
            self.assertEqual(tuple(frame[k] for k in ("phase", "time", "ticks", "clock", "writes")), row, age)

    def test_same_scan_children_and_backlink_after_expiry(self):
        rows = self.trace["children"]
        self.assertEqual([r["born"] for r in rows], list(range(301, 407, 15)))
        self.assertEqual([r["slot"] for r in rows], [f"{s:04X}" for s in range(0x1968, 0x1A49, 32)])
        self.assertEqual((rows[0]["x"], rows[0]["y"], rows[0]["seed"]), (4582, 602, "A30D"))
        self.assertEqual([(r["retireY"], r["free"] - r["retire"]) for r in rows if "free" in r], [(431, 1)] * 5)
        self.assertEqual([r.get("free") for r in rows], [473, 525, 508, 554, None, 548, None, None])
        self.assertEqual([(r["tailTimer"], r["tailRate"]) for r in rows if "tailTimer" in r],
                         [(57, "FE38"), (57, "FE38"), (57, "01C8")])
        self.assertEqual([self.frames[i]["resets"] for i in (554, 555, 556, 557, 558)], [0, 3, 3, 3, 0])

    def test_borrowed_header_skips_the_only_vacancy_then_restores(self):
        empty, only, busy, last = self.report["pressure"]
        self.assertEqual((empty["slot"], busy["slot"], last["slot"]), ("1968", "1968", "1928"))
        self.assertEqual((only["remaining"], only["seed"], only["retry"]), (8, "1234", 15))
        self.assertNotIn("slot", only)
        self.assertEqual(only["adjacentWrites"], ["DE03", "DE0F", "DE0B", "DE07", "DE03", "0000"])
        self.assertEqual((busy["adjacentWrites"][-1], last["adjacentWrites"][-1]), ("12AB", "5501"))

    def test_more_than_one_camera_match_can_consume_the_interval(self):
        for timer, countdown, quota, position in ((1, 14, 7, (5282, 573)), (2, 15, 7, (5058, 589)), (3, 1, 8, (0, 0))):
            cpu = self.call(camera=(4992, 432), timer=timer)
            self.assertEqual((cpu.trace.count(0x81F63A), cpu.byte(0x192B), cpu.byte(0x1934)), (2, countdown, quota))
            self.assertEqual((cpu.word(0x196D), cpu.word(0x1970)), position)
        cpu = self.call(camera=(4992, 432), player=(5296, 560))
        self.assertEqual((cpu.trace.count(0x81F63A), cpu.trace.count(0x849C0E), cpu.byte(0x192B)), (1, 2, 15))
        self.assertLess(cpu.trace.index(0x81F64A), cpu.trace.index(0x81F5A6))
        cpu = self.call(camera=(4992, 432), quota=0)
        self.assertEqual((cpu.trace.count(0x81F63A), cpu.trace.count(0x849C0E), cpu.word(0xBA6)), (0, 4, 0x1234))

    def test_camera_is_half_open_but_only_gates_requests(self):
        for dx, dy in [(-65, 0), (-64, 0), (319, 0), (320, 0), (0, -65), (0, -64), (0, 287), (0, 288)]:
            eligible = -64 <= dx < 320 and -64 <= dy < 288
            cpu = self.call(camera=(4592 - dx, 584 - dy), player=(4592, 584))
            self.assertEqual((cpu.byte(0xBE4), cpu.byte(0x1968), cpu.byte(0x1934)), (1, eligible, 8 - eligible))

    def test_contact_edges_and_speed(self):
        data = self.report["activeSamples"]
        self.assertEqual(sum(s["probes"] for rows in data.values() for s in rows), 96)
        for pose, bottom in (("standing", 735), ("dash", 723)):
            r = data[pose][0]
            self.assertEqual((r["x"], r["y"], r["liftY"]), ([4570, 4614], [435, bottom], [439, bottom - 4]))
        cpu = self.call(player=(4592, 584), speed=112, previous=65535)
        self.assertEqual((cpu.word(0xBC4), cpu.word(0xBAD), cpu.word(0xBB0)), (112, 2295, 583))
        self.assertEqual((cpu.word(0x196D), cpu.word(0x1970)), (4578, 597))

    def test_displaced_centers_affect_overlap_and_child_origin(self):
        for dy in (-10, -2, 0, 2, 10):
            for outside in (0, 1):
                cpu = self.call(player=(4592, 735 + dy + outside), displacement=dy)
                self.assertEqual((cpu.word(0x1930), cpu.byte(0xBE4), cpu.word(0x1970)),
                                 (dy & 65535, 1 - outside, 597 + dy))

    def test_position_rejection_and_hp_branches(self):
        for point in ((4443, 512), (6144, 512), (4444, 848)):
            cpu = self.call(player=point)
            self.assertEqual((cpu.pc, cpu.m, cpu.ix, cpu.byte(0x1933)), (0x81F49D, 16, 8, 255))
            self.assertFalse(cpu.sources or cpu.geometry)
        for point in ((4444, 512), (6143, 512), (4444, 847)):
            cpu = self.call(player=point, hp=0x81)
            self.assertEqual((cpu.pc, cpu.m, cpu.ix, cpu.byte(0x1933)), (0x81F5E8, 8, 8, 254))
        for hp, status in ((0, Z), (0x80, C)):
            cpu = self.call(hp=hp)
            self.assertEqual((cpu.pc, cpu.m, cpu.ix, cpu.p & (C | Z)), (0x81F4C1, 8, 8, status))
            self.assertEqual((cpu.byte(0x1933), len(cpu.fixed)), (255, 32 if hp else 0))
        self.assertEqual(self.report["hp80"]["source"]["address"], "85:D8E0")

    def test_expiry_clears_only_low_rate_and_never_retests_player(self):
        cpu = self.call(phase_time=1, player=(4592, 584))
        self.assertEqual((cpu.byte(0x192A), cpu.byte(0x1933), cpu.word(0xBC4), cpu.byte(0xBE4)), (0, 240, 0xFE00, 0))
        self.assertNotIn(0x849C0E, cpu.trace)


if __name__ == "__main__":
    unittest.main()
