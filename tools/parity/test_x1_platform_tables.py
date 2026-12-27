"""X1 Hover Platform, Turn Cannon, shot and smoke control probes."""
from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
from audit_research_symbols import evidence_ranges, verify
import native_x1_platform_tables as hover
from native_x1_platform_tables import BASE as B, MOUNT as C, SHOT, SMALL, Reads, select, visit
from test_x1_anglerge import _run


class PlatformFixtureIdentity(unittest.TestCase):
    def test_git_and_windows_newlines_describe_the_same_rows(self):
        lf = b"tick,speed\n1,-20\n"
        self.assertEqual(hover.fixture_digest(lf), hover.fixture_digest(lf.replace(b"\n", b"\r\n")))
        self.assertNotEqual(hover.fixture_digest(lf), hover.fixture_digest(lf.replace(b"-20", b"-21")))


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "Requires the approved X1 USA image")
class PlatformTables(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X1")
        cls.addClassCleanup(hover._directory.cache_clear)
        cls.addClassCleanup(hover._area.cache_clear)

    def test_cycle_and_table_footprints(self):
        data = hover.report(self.image)
        asm.verify(hover.documents(data), hover.DEST)
        mounted, inverted = data["runs"]
        for row in data["runs"]:
            self.assertEqual(row["visits"], 191)
            diagonal, horizontal = row["bursts"]
            self.assertEqual([(b["visit"], b["marker"], b["shotID"]) for b in row["bursts"]],
                             [(82, 1, "27"), (191, 2, "13")])
            sign = 1 if row is inverted else -1
            self.assertEqual(diagonal["shots"], [[-9, sign*8], [9, sign*8]])
            self.assertEqual(diagonal["smoke"], [[-12, sign*11], [12, sign*11]])
            self.assertEqual(horizontal["shots"], [[-16, 0], [16, 0]])
            self.assertEqual(horizontal["smoke"], [[-20, 0], [20, 0]])
            self.assertEqual(horizontal["sourceReads"][4], "86:CA84" if sign == 1 else "86:CA7C")
        self.assertEqual([(r["visit"], r["x"], r["fraction"], r["velocity"], r["pause"])
                          for r in mounted["changes"]],
                         [(1, 1388, 0, -384, 0), (33, 1340, 0, 384, 0), (51, 1367, 0, 384, 1),
                          (119, 1367, 0, 384, 0), (159, 1427, 0, 384, 1)])
        self.assertEqual(data["artificialHorizontalY"],
                         [dict(y=8, offset=[-16, 0], vx=512), dict(y=12, offset=[16, 0], vx=512)])
        path = "docs/parity/native-x1-platform-tables/x1.json"
        spans = list(evidence_ranges(data, path))
        self.assertEqual(len(spans), 8)
        offsets = {k for game, addr, size, digest in spans for k in verify(self.image, addr, size, digest, path)}
        self.assertEqual(len(offsets), data["cpuBytes"])
        self.assertEqual(len(offsets), 77)
        self.assertEqual(set(range(0x034A3F, 0x034A9C))-offsets,
                         {0x034A43, 0x034A5B, *range(0x034A51, 0x034A57), *range(0x034A64, 0x034A6C)})

    def test_all_nine_stage_markers_attach_the_same_child_in_an_empty_pool(self):
        for stage, indices in ((7, (33, 38, 39, 47, 48, 49)), (10, (41, 43, 44))):
            for index in indices:
                with self.subTest(stage=stage, marker=index):
                    p, row, claimed = hover.admit(self.image, stage, index)
                    self.assertEqual(claimed, [(index, B)])
                    self.assertEqual((row.selector, row.parameter), (22, 129 if index in (39, 48) else 1))
                    p.put(C+4, 17)
                    p.put(C+7, 39)
                    visit(p, 1)
                    self.assertEqual((p.word(B+5), p.word(B+8)), (row.x, row.y))
                    self.assertEqual(p.word(B+26), (-384 if row.parameter & 128 else 384) & 0xFFFF)
                    self.assertEqual((p.word(B+51), p.byte(B+53), p.word(C+51)), (C, 1, B))
                    self.assertEqual((p.byte(C+1), p.byte(C+10), p.byte(C+11)), (2, 23, 128))
                    self.assertEqual((p.word(C+5), p.word(C+8)), (row.x, row.y-17))
                    self.assertEqual((p.byte(C+4), p.byte(C+7)), (17, 39))
                    visit(p, 1, C)
                    self.assertEqual((p.byte(C+1), p.byte(C+57)), (4, 48))

    def test_pool_failure_allows_an_empty_turn_with_exactly_64_stationary_visits(self):
        p, row, _ = hover.start(self.image, 128)
        for slot in range(C, 0x1228, 64):
            p.put(slot, 1)
        visit(p, 1)
        self.assertIn(0x828321, p.trace)
        self.assertEqual((p.byte(B+53), p.byte(B+1)), (0, 2))
        p.put(C, 0)
        for t in range(2, 34):
            visit(p, t)
        self.assertEqual((p.word(B+5), p.word(B+26), p.byte(B+1), p.byte(B+57)), (row.x-48, 384, 4, 64))
        for t in range(34, 98):
            with Reads(p, hover.FIRST, 0x86CA4D) as seen:
                visit(p, t)
            self.assertIn(0x84AB77, p.trace)
            self.assertIn(0x84AB4C, p.trace)
            self.assertNotIn(0x8491BE, p.trace)
            self.assertEqual({a for _, a in seen},
                             {*range(0x86CA3F, 0x86CA43), *range(0x86CA49, 0x86CA4D)})
            self.assertEqual((p.word(B+5), p.byte(B+4), p.byte(B+57)), (row.x-48, 0, 97-t))
        self.assertEqual((p.byte(B+1), p.byte(C)), (2, 0))
        visit(p, 98)
        self.assertEqual((p.word(B+5), p.byte(B+4)), (row.x-47, 128))

    def test_paused_link_consumes_the_rider_flag_and_uses_a_directional_wall_guard(self):
        base, row, _ = hover.start(self.image, 128)
        visit(base, 1)
        for sign in (-1, 1):
            for delta, flags, reverses in ((-1, True, False), (0, True, True), (47, False, False), (48, False, True)):
                p = deepcopy(base)
                p.put(B+5, row.x+sign*delta, 2)
                p.put(B+26, sign*384, 2)
                p.put(B+43, (1 if sign > 0 else 2) if flags else 0)
                p.put(B+54, 1)
                p.put(B+34, p.word(B+5)-2, 2)
                p.put(B+36, row.y, 2)
                p.put(B+44, 1)
                x = p.word(0xBAD)
                visit(p, 2)
                self.assertNotIn(0x8491BE, p.trace)
                self.assertNotIn(0x82823E, p.trace)
                self.assertIn(0x84AB77, p.trace)
                self.assertIn(0x84AB4C, p.trace)
                self.assertEqual((p.word(0xBAD), p.byte(B+44), p.word(B+34)), (x, 0, p.word(B+5)))
                self.assertEqual((p.word(B+5), p.word(C+5)), (row.x+sign*delta,)*2)
                self.assertEqual(hover._signed(p.word(B+26)), sign*(-384 if reverses else 384))
                if reverses:
                    self.assertEqual(p.byte(C+17) & 64, 64 if sign > 0 else 0)
                self.assertEqual(p.byte(B+1), 2)

    def test_dead_mount_is_cleared_once_and_the_next_call_ignores_the_stale_pause(self):
        p, row, _ = hover.start(self.image, 128)
        visit(p, 1)
        p.put(B+53, 255)
        p.put(B+54, 1)
        p.put(C+2, 0x8855, 2)
        p.put(C+14, 0x8111, 2)
        visit(p, 2)
        self.assertEqual([p.word(C+i) for i in (0, 2, 14)], [0, 0, 0])
        self.assertEqual((p.byte(B+53), p.byte(B+54), p.word(B+5)), (0, 1, row.x))
        visit(p, 3)
        self.assertEqual((p.byte(B+54), p.word(B+5), p.byte(B+4)), (0, row.x-2, 128))

    def test_fixed_volley_stops_on_the_first_missing_shot_or_smoke_record(self):
        # XSharp.Tests/X1HoverPlatformTests.cs applies the same free-slot cases.
        initial, _, _ = hover.start(self.image, 0)
        visit(initial, 1)
        for call, shot_id in ((0x879A26, 19), (0x879A5B, 39)):
            for free, haze, count, smoke_count in ((0, 31, 0, 0), (1, 31, 1, 1),
                                                   (8, 0, 1, 0), (8, 1, 2, 1), (8, 31, 2, 2)):
                p = deepcopy(initial)
                select(p, B)
                for slot in range(SHOT, SHOT+64*(8-free), 64):
                    p.put(slot, 1)
                for slot in range(SMALL, SMALL+32*(31-haze), 32):
                    p.put(slot, 1)
                p.run(call, stop=hover.STOP_AT)
                self.assertIn(p.pc, (0x879A5A, 0x879A8F))
                shots = [s for s in range(SHOT, SHOT+512, 64) if p.byte(s+10) == shot_id]
                smoke = [s for s in range(SMALL, SMALL+992, 32) if p.byte(s+10) == 9]
                self.assertEqual((len(shots), len(smoke)), (count, smoke_count))
                if count:
                    self.assertEqual(shots[0], SHOT+64*(8-free))
                if smoke_count:
                    self.assertEqual(smoke[0], SMALL+32*(31-haze))
                self.assertEqual(p.trace.count(0x828358), min(smoke_count+1, 2))
                self.assertEqual(p.trace.count(0x8282D3), count)

    def test_new_smoke_runs_on_the_firing_pass_and_shot_on_the_next_pass(self):
        p, _, _ = hover.start(self.image, 128)
        for t in range(1, 82):
            visit(p, t)
            visit(p, t, C)

        def sweep(t):
            select(p, 0)
            p.put(0x1F19, 1)
            _run(p, t, 0x80D24D, 0x80D2AD)

        sweep(82)
        self.assertLess(p.trace.index(0x80D4A3), p.trace.index(0x879794))
        self.assertLess(p.trace.index(0x879794), p.trace.index(0x879944))
        self.assertIn(0x879A5D, p.trace)
        self.assertNotIn(0x83AE3F, p.trace)
        self.assertEqual([p.byte(SHOT+i) for i in (0, 1, 10, 56)], [1, 0, 39, 0])
        self.assertEqual(hover._relative(p, SHOT, C), [-9, -8])
        self.assertEqual(p.byte(SMALL+10), 9)
        self.assertNotEqual(p.byte(SMALL+1), 0)
        sweep(83)
        self.assertLess(p.trace.index(0x83AE3F), p.trace.index(0x879794))
        self.assertEqual([p.byte(SHOT+i) for i in (0, 1, 10, 56)], [1, 2, 39, 96])
        self.assertEqual(hover._relative(p, SHOT, C), [-9, -8])
        sweep(84)
        self.assertEqual((p.byte(SHOT+56), p.byte(SHOT+4), p.byte(SHOT+7)), (95, 144, 144))
        self.assertEqual(hover._relative(p, SHOT, C), [-11, -10])

    def test_both_flights_respect_integer_boundaries_after_a_fractional_move(self):
        for mode, x0, x1, y0, y1 in (("flat", -32, 288, -16, 240), ("up", -64, 320, -64, 288)):
            parent = hover.launch(self.image, mode)
            hover._shot(parent, SHOT)
            left, top = parent.word(0x1E4D), parent.word(0x1E50)
            for axis, lo, hi in (("x", x0, x1), ("y", y0, y1)):
                for target in (lo-1, lo, hi-1, hi):
                    p = deepcopy(parent)
                    rx, ry = (target, 112) if axis == "x" else (128, target)
                    dx, dy = (-512, 0) if mode == "flat" else (-368, -368)
                    # Retain 255 subpixels at the measured post-motion point.
                    x, y = (left+rx)*256+255-dx, (top+ry)*256+255-dy
                    p.put(SHOT+4, x, 3)
                    p.put(SHOT+7, y, 3)
                    if mode == "flat":
                        p.put(SHOT+28, 390, 2)
                    hover._shot(p, SHOT)
                    self.assertEqual((p.word(SHOT+5), p.word(SHOT+8)), (left+rx, top+ry))
                    self.assertEqual((p.byte(SHOT+4), p.byte(SHOT+7)), (255, 255))
                    self.assertEqual(p.byte(SHOT), int(lo <= target < hi), (mode, axis, target))
                    self.assertEqual(0x82806E in p.trace, mode == "up")

    def test_age_97_releases_before_motion_even_with_the_camera_tracking_the_projectile(self):
        for mode in ("flat", "up"):
            p = hover.launch(self.image, mode)
            timer = SHOT+(57 if mode == "flat" else 56)
            move = 0x82823E if mode == "flat" else 0x82820A
            for t in range(1, 98):
                p.put(0x1E4D, p.word(SHOT+5)-128, 2)
                p.put(0x1E50, p.word(SHOT+8)-112, 2)
                before = p.word(SHOT+5), p.word(SHOT+8)
                hover._shot(p, SHOT)
                self.assertEqual(p.byte(SHOT), int(t < 97))
                self.assertEqual(p.byte(timer), 97-t)
                self.assertEqual(move in p.trace, 1 < t < 97)
                if t in (1, 97):
                    self.assertEqual((p.word(SHOT+5), p.word(SHOT+8)), before)
            self.assertIn(0x8283A3, p.trace)

    @unittest.skipUnless(all(os.environ.get("XSHARP_TEST_ROM_"+g) for g in ("X2", "X3")),
                         "Requires the approved X2 and X3 USA images")
    def test_the_descriptor_block_and_both_complete_origin_arrays_are_x1_specific(self):
        for game in ("X2", "X3"):
            other = asm.load_game(game)
            for a, n in ((0x86CA3F, 29), (0x86CA5C, 32), (0x86CA7C, 32)):
                self.assertEqual(other.find(asm.read(self.image, a, n)), -1, (game, a))


if __name__ == "__main__":
    unittest.main()
