"""X1 cave generator, rock and scanner scheduling with the original stage 02 foreground."""
from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
from audit_research_symbols import evidence_ranges, verify
import native_x1_cave as cave
from native_x1_cave import B, C, ITEM, WEAPON, SMALL, RIGHT, LEFT, admit, fire, scanner, sweep


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "Requires the approved X1 USA image")
class CaveMap(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X1")
        cls.addClassCleanup(cave.initial.cache_clear)
        cls.addClassCleanup(cave.sequence.cache_clear)
        cave.sequence.cache_clear()

    @property
    def rocks(self):
        return cave.sequence(self.image)[0]

    def test_actual_map_settles_then_breaks_with_a_one_pixel_double_contact_boundary(self):
        data = cave.report(self.image)
        asm.verify(cave.documents(data), cave.DEST)
        span_path = "docs/parity/native-x1-cave/x1.json"
        offsets = {k for _, addr, size, digest in evidence_ranges(data, span_path)
                   for k in verify(self.image, addr, size, digest, span_path)}
        self.assertEqual(offsets, set(range(0x034A9C, 0x034AAA))-{0x034AA0, 0x034AA5})
        calls = {s["visit"]: s for s in data["sequence"]}
        self.assertEqual([(s["selected"], s["timer"]) for s in data["sequence"][:4]],
                         [("60", 29), ("00", 30), ("00", 14), ("F0", 30)])
        self.assertEqual([(s["x"], s["y"], s["phase"], s["up"]) for s in data["sequence"][1:6]],
                         [(1672, 616, 2, 0), (1672, 616, 4, -512), (1672, 670, 4, -1408),
                          (1672, 728, 4, 496), (1672, 728, 0, -336)])
        self.assertEqual([calls[82]["written"], calls[112]["written"]], [["7E63B0"], ["7E63AE"]])
        self.assertEqual(calls[82]["queue"], ["5350", "5370"])
        self.assertEqual(calls[112]["queue"], ["534E", "536E"])
        self.assertEqual((calls[1]["left"]["index"], calls[1]["right"]["index"]), ("0286", "0287"))
        solid, empty = dict(index="0227", collision="34"), dict(index="0226", collision="00")
        self.assertEqual((calls[112]["left"], calls[112]["right"]), (solid, solid))
        for row, centers in zip(data["contacts"], ([1666, 1663], [1664], [1665, 1662])):
            self.assertEqual((row["probes"], row["overlaps"], row["weaponPhase"]), (9, 2, 6))
            self.assertEqual((row["burstX"], row["finalImpact"]), (centers, [centers[-1], 728]))
            self.assertEqual(row["written"], ["7E63B0", "7E63AE"][:len(centers)])
            self.assertEqual(row["fragments"], 4*len(centers))
            self.assertEqual(row["queue"], ["5350", "5370", "534E", "536E"][:2*len(centers)])
            self.assertEqual((row["left"], row["right"]), (solid if row["x"] == 1664 else empty, empty))

    def test_both_markers_reach_the_first_attempt_and_reject_a_second_concurrent_pair(self):
        for i, x, y in ((19, 1672, 616), (31, 2984, 552)):
            p = admit(self.image, i)
            for t in range(1, 31):
                if t == 2:
                    left = 1536 if i == 19 else 2848
                    cave.entry.layers._camera(p, left, 512, left+256)
                    p.put(0xBB0, 630, 2)
                sweep(p, t)
                self.assertEqual(p.byte(C), int(t == 30))
            self.assertLess(p.trace.index(0x83EFD6), p.trace.index(0x83BC26))
            self.assertEqual((p.byte(C+10), p.byte(C+11), p.word(C+5), p.word(C+8)), (24, 0, x, y))
            self.assertEqual(p.trace.count(0x83BC7C), 1+(616-y)//16)
        # At the second marker the default centered player is only eight pixels from the candidate.
        p = admit(self.image, 31)
        for t in range(1, 31):
            sweep(p, t)
        self.assertEqual((p.word(0xBAD), p.word(C+5), p.byte(C)), (2976, 2984, 0))
        self.assertLess(p.trace.index(0x83EFD6), p.trace.index(0x83BC60))
        self.assertIn(0x83BC49, p.trace)
        p = admit(self.image)
        sweep(p, 1)
        rows = cave.initial(self.image)[1]
        self.assertEqual(cave.entry._right(p, rows, 2848, 512, 2976), [(31, C), (32, ITEM+48)])
        sweep(p, 2)
        self.assertLess(p.trace.index(0x83EF99), p.trace.index(0x83BC0A))
        self.assertEqual(tuple(p.byte(s) for s in (ITEM, ITEM+48, B, C)), (1, 0, 1, 0))

    def test_item_and_scanner_have_different_y_and_gate_requirements(self):
        base = admit(self.image)
        for x, y, gate, item, actor in ((1087, 512, 0, 0, 0), (1088, 512, 0, 1, 1),
                                         (3231, 512, 0, 1, 1), (3232, 512, 0, 0, 0),
                                         (1536, 319, 0, 0, 1), (1536, 320, 0, 1, 1),
                                         (1536, 512, 1, 0, 1)):
            p = deepcopy(base)
            sweep(p, 1)
            cave.entry.layers._camera(p, x, y, x+128)
            p.put(0x1F3F, gate)
            sweep(p, 2)
            self.assertEqual((p.byte(ITEM), p.byte(B)), (item, actor), (x, y, gate))
            self.assertEqual(0x83EF65 in p.trace, bool(gate))

    def test_single_new_pellet_edits_before_four_effect_initializers(self):
        p = deepcopy(self.rocks[82])
        cave.pellet(p, 1672, 728)
        sweep(p, 83)
        self.assertEqual((p.word(RIGHT), p.word(LEFT), p.byte(WEAPON+1)), (0x0226, 0x0286, 6))
        self.assertEqual((p.word(WEAPON+51), p.word(WEAPON+53)), (1672, 728))
        self.assertEqual((p.trace.count(0x83BE4B), p.trace.count(0x83BEC3), p.trace.count(0x83F945)), (9, 1, 4))
        order = [p.trace.index(pc) for pc in (0x83BE9D, 0x849111, 0x80B8D7, 0x83BEC3, 0x83F945)]
        self.assertEqual(order, sorted(order))
        self.assertEqual([p.byte(s+1) for s in range(SMALL, SMALL+128, 32)], [1]*4)
        self.assertEqual([p.byte(s+11) for s in range(SMALL, SMALL+128, 32)], [0, 32, 0, 32])

    def test_all_four_rng_rows_write_reverse_columns_and_cover_both_velocity_arrays(self):
        observed = set()
        for seed in range(4):
            p, log = fire(self.rocks[82], 1672, seed=seed)
            self.assertEqual(p.byte(B+51), seed*4)
            self.assertEqual((p.word(WEAPON+51), p.word(WEAPON+53)), (1672, 728))
            lookups = [(pc, addr) for pc, addr in log if addr >= 0x86CAAA]
            expected = []
            for i, slot in enumerate(range(SMALL, SMALL+128, 32)):
                k = seed*4+3-i
                expected += [(0x83BEE6, 0x86CAEA+k)]
                expected += [(pc, addr+2*k+j) for pc, addr in ((0x83BEFE, 0x86CAAA), (0x83BF04, 0x86CACA))
                             for j in range(2)]
                self.assertEqual((p.byte(slot), p.byte(slot+10), p.byte(slot+11)), (1, 43, 4+((seed+3-i)&3)))
                self.assertEqual((p.word(slot+5), p.word(slot+8), p.word(slot+12), p.word(slot+30)), (1672, 728, 0, 64))
                self.assertEqual((p.word(slot+26), p.word(slot+28)), (p.word(0x86CAAA+2*k), p.word(0x86CACA+2*k)))
            self.assertEqual(lookups, expected)
            observed.update(addr for _, addr in lookups)
        self.assertEqual(observed, set(range(0x86CAAA, 0x86CAFA)))

    def test_effect_bank_pressure_does_not_cancel_a_second_map_edit(self):
        for free in (0, 1, 3, 4, 5, 7, 8):
            p, _ = fire(self.rocks[112], 1663, capacity=free)
            self.assertEqual((p.word(LEFT), p.word(RIGHT)), (0x0226, 0x0226))
            self.assertEqual((p.word(0xA5), p.word(WEAPON+51)), (32, 1663))
            self.assertEqual(p.trace.count(0x83BEC3), 2)
            self.assertEqual(p.trace.count(0x8282D3), free+int(free < 4)+int(free < 8))
            self.assertEqual([p.word(s+5) for s in range(SMALL, SMALL+free*32, 32)], ([1666]*4+[1663]*4)[:free])

    def test_weapon_filter_and_half_open_bounds(self):
        for x, y, expected in ((1455, 728, False), (1456, 728, True), (3151, 728, True), (3152, 728, False),
                               (1672, 591, False), (1672, 592, True), (1672, 751, True), (1672, 752, False)):
            p = deepcopy(self.rocks[82])
            cave.pellet(p, 1672, 728)
            p.put(WEAPON+5, x, 2)
            p.put(WEAPON+8, y, 2)
            scanner(p)
            self.assertEqual(p.trace.count(0x83BE4B), 9)
            self.assertEqual(0x83BE6C in p.trace, expected)
        for off, value in ((0, 0), (14, 0), (48, 1)):
            p = deepcopy(self.rocks[82])
            cave.pellet(p, 1672, 728)
            p.put(WEAPON+off, value)
            scanner(p)
            self.assertNotIn(0x83BE4B, p.trace)
            self.assertEqual(p.word(RIGHT), 0x0227)

    @unittest.skipUnless(all(os.environ.get("XSHARP_TEST_ROM_"+g) for g in ("X2", "X3")),
                         "Requires the reviewed X2 and X3 images")
    def test_descriptor_block_and_fragment_arrays_are_not_copied_verbatim(self):
        for game in ("X2", "X3"):
            other = asm.load_game(game)
            for addr, size in ((0x86CA9C, 14), (0x86CAAA, 32), (0x86CACA, 32), (0x86CAEA, 16)):
                self.assertEqual(other.find(asm.read(self.image, addr, size)), -1)


if __name__ == "__main__":
    unittest.main()
