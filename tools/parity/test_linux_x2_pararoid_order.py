"""B164 and B165. Synthetic arbitration, measured display boundaries and optional private reproduction."""

from itertools import product
import json
import os
from pathlib import Path
from types import SimpleNamespace
import unittest

import linux_x2_pararoid_order as check
from native_obj_order import Entry, Placement, ink, mode1_winner
from test_x2_pararoid_draw_managed import HOST_BACK, NATIVE_FRONT


class Raster(unittest.TestCase):
    def test_continuation_must_be_a_single_sequence_of_controller_words(self):
        self.assertEqual(check.controller(True, None), tuple(
            check.held(s, True) for s in range(1, check.TURN+1)))
        self.assertEqual(check.controller(False, (0, 0x200, 0x8000)), (0, 0x200, 0x8000))
        for pads in ((), (1,), (False,), (-16,), (65536,), ("16",), [0]):
            with self.assertRaisesRegex(ValueError, "single SNES"):
                check.controller(False, pads)
        with self.assertRaisesRegex(ValueError, "single SNES"):
            check.controller(True, (0,))

    def test_obj_pixels_include_both_flips_page_and_character_wrap(self):
        vram = bytes(((i*53) ^ (i>>7) ^ (i>>9)) & 255 for i in range(65536))
        for side, bits, page, x, y in product((8, 16), (0, 64, 128, 192), (0, 1),
                                            (-7, 0, 242, 255), (34, 219, 249)):
            entry = Entry(7, x, y, 255, 0x2C | bits | page, side)
            observed = list(check.inked(entry, vram))
            expected = []
            for i, j in product(range(side), repeat=2):
                px, py = x+i, (y+j) & 255
                if 0 <= px < 256 and py < 224 and (value := ink(entry, vram, px, py)):
                    expected.append((px, py, x+(i//8)*8, value))
            self.assertEqual(sorted(observed), sorted(expected), entry)

    def test_fetch_loses_lower_slots_and_the_right_column_first(self):
        # Seventeen large squares yield 34 columns. A single extra square adds only one if clipped.
        for flip, x in product((0, 64), (249, -8, 48)):
            sprites = [Entry(k, 10, 12, 0, flip, 16) for k in range(17)]
            sprites.append(Entry(17, x, 12, 8, 0, 16))
            number, width, lost = check.fetch_rows(sprites)
            self.assertEqual((number, width), (18, 36 if x == 48 else 35))
            rejected = {(0, 10), (0, 18)} if x == 48 else {(0, 18)}
            self.assertEqual(lost, {y: rejected for y in range(12, 28)})
            kept, cut = check.coverage(sprites, b"\xff"*65536, lost)
            self.assertEqual(kept[18, 12][0][0], 1)
            self.assertEqual(kept[10, 12][0][0], int(x == 48))
            self.assertEqual(cut[18, 12][0][0], 0)

    def test_out_of_scope_object_evaluation_is_rejected(self):
        sprites = [Entry(k, 8, 222, 0, 0, 8) for k in range(33)]
        with self.assertRaisesRegex(ValueError, "evaluation overflow"):
            check.fetch_rows(sprites)

    def test_rank_cache_agrees_in_all_108_opaque_configurations(self):
        for bits in range(4):
            entry = Entry(0, 0, 0, 0, bits << 4, 8)
            for mask in product((None, True, False), repeat=3):
                flags = {i: flag for i, flag in enumerate(mask, 1) if flag is not None}
                expected = (mode1_winner(9, entry, flags), mode1_winner(9, None, flags),
                            mode1_winner(9, entry, {k: v for k, v in flags.items() if k != 1}))
                self.assertEqual(check.priorities(bits, tuple(flags.items())), expected)

    def test_two_screen_bg1_bit_order_and_transparent_pixel(self):
        vram = bytearray(65536)
        word = 0xEC07
        vram[0xA800:0xA802] = word.to_bytes(2, "little")
        vram[0x2000+32*7+14] = 1
        self.assertEqual(check.scenery(vram, 256, 0, 1), (word, 49))
        self.assertEqual(check.scenery(vram, 257, 0, 1), (word, 0))
        self.assertEqual(check.scenery(vram, 0, 0, 1), (0, 0))
        self.assertEqual(check.scenery(vram, 256, 0, 2), (0, 0))

    def test_high_floor_beats_the_winning_obj_even_with_a_later_high_priority_arm(self):
        # Two opaque cells of one actor must count once. The second actor is on a higher OBJ priority.
        entries = [Entry(i, 10, 60, 0, 0x30 if i == 18 else 0x20, 8) for i in range(19)]
        owners = (check.CENTER, check.CENTER, check.FAR)
        placements = [Placement(e, a, 4, n, 0) for n, (e, a) in enumerate(zip(entries[16:], owners))]
        plane = SimpleNamespace(palette=(0, 1, 2, 3), layers=lambda x, y: {1: (0x2001, 3)} if y == 60 else {})
        points = {(10, y): [(16, 1), (17, 2), (18, 2)] for y in (60, 61)}
        def screen(a, b):
            return {(10, 60): (a*8, 0, 0), (10, 61): (b*8, 0, 0)}
        screens = [screen(3, 1), screen(1, 1), screen(3, 0), screen(1, 1)]
        data = check.measure(1, entries, placements, plane, points, {}, {}, screens)
        self.assertEqual(data["counts"], {"BG1H": 1, "OBJ2": 1, "restored": 1})
        self.assertEqual(data["masks"]["E58"], [2, 2, 1, 60, 61, 61, 61])
        self.assertEqual(data["masks"]["ED8"][:3], [2, 0, 0])
        self.assertEqual(data["pairs"], {"E58>ED8": 1})
        self.assertEqual(data["examples"]["E58>ED8"], [10, 61, 16, 18, 1, 2])
        screens[0] = screen(2, 1)
        with self.assertRaisesRegex(ValueError, "BG1H"):
            check.measure(1, entries, placements, plane, points, {}, {}, screens)

    def test_overflow_witness_checks_empty_columns_too(self):
        plane = SimpleNamespace(palette=(0, 1))
        blank = {(x, 0): (0, 0, 0) for x in range(256)}
        args = (7, (), (), plane, {}, {0: {(9, 0)}}, {(0, 0): [(9, 1)]}, (None, blank))
        result = check.measure(*args)
        self.assertEqual(result["counts"], {"changed": 1})
        blank[255, 0] = (8, 0, 0)
        with self.assertRaisesRegex(ValueError, "overflow at 255,0"):
            check.measure(*args)


class Measurements(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.both = json.loads(check.DATA.read_bytes())
        cls.route, cls.turn = cls.both["primary"], cls.both["turn"]

    def test_tube_and_first_floor_cover_are_distinct_from_an_omission(self):
        a = self.route["attachment"]
        self.assertEqual([a[str(i)][1] for i in (66, 138, 211, 284)], [0xB9, 0xBA, 0xBB, 0xAD])
        self.assertEqual(a["342"][6:], [401, 401, 401, 161, 185, 161, 185])
        self.assertEqual(a["343"][6:], [401, 401, 383, 168, 192, 168, 190])
        self.assertEqual(self.route["actors"]["D18"]["withoutBG1"], [343, 203, 191, 22, 0x2C8D, 4364, 4229])
        self.assertEqual(a["343"], a["345"])
        self.assertEqual(a["343"], a["403"])
        self.assertEqual((a["344"], a["402"]), ([], []))
        self.assertEqual(a["404"][5:], [2, 68, 20, 20, 146, 161, 146, 149])
        self.assertEqual([a[str(i)][8] for i in (409, 416, 417)], [50, 62, 62])

    def test_rear_arm_and_feet_first_visible_display(self):
        actors = self.route["actors"]
        self.assertEqual(actors["ED8"]["opaque"][0], 27)
        self.assertEqual(actors["ED8"]["visible"][0], 607)
        self.assertEqual(actors["ED8"]["firstRows"], [189, 190])
        self.assertEqual(actors["F18"]["visible"][0], 601)
        self.assertEqual(actors["F18"]["firstRows"], [190, 190])
        self.assertEqual(self.route["walk"]["66"]["ED8"][2:5], [201, 138, 0])
        self.assertEqual(self.route["walk"]["607"]["ED8"][2:5], [201, 132, 2])
        self.assertEqual(self.route["winners"]["E58>ED8"][:8], [727, 741, 15, 889, 153, 84, 53, 65])
        self.assertEqual(self.route["winners"]["E18>E58"][:4], [605, 629, 2, 4])
        self.assertEqual(self.turn["actors"]["F18"]["visible"], [605, 914, 308])

    def test_first_appearance_and_last_command_are_different_from_cell_admission(self):
        for key, inked, shown, rows, end, accepted, last_visible in (
                ("D18", 66, 66, [88, 103], 1137, 1137, 1137),
                ("D98", 31, 31, [156, 161], 921, 921, 919),
                ("DD8", 43, 43, [155, 158], 891, 891, 889),
                ("E18", 48, 48, [190, 190], 833, 831, 825),
                ("E58", 31, 31, [158, 179], 1066, 1066, 1056),
                ("E98", 27, 27, [166, 190], 891, 891, 887),
                ("ED8", 27, 607, [189, 190], 833, 829, 823),
                ("F18", 33, 601, [190, 190], 1066, 1040, 958),
                ("F58", 38, 38, [175, 182], 423, 423, 423),
                ("F98", 33, 33, [160, 167], 429, 429, 429)):
            actor = self.route["actors"][key]
            start = 66 if key == "D18" else 26
            self.assertEqual(actor["command"][:2], [start, end], key)
            self.assertEqual(actor["accepted"][:2], [start, accepted], key)
            self.assertEqual(actor["opaque"][0], inked, key)
            self.assertEqual(actor["visible"][:2], [shown, last_visible], key)
            self.assertEqual(actor["firstRows"], rows, key)

    def test_the_branch_changes_the_walk_before_the_attachment(self):
        self.assertEqual(self.both["sharedContinuation"], check.opening.END)
        for n in range(1, check.opening.END+1):
            self.assertEqual(check.held(n), check.held(n, turn=True))
        self.assertNotEqual(check.held(426), check.held(426, turn=True))
        for step, expected in ((667, [False]*5), (668, [True]*4+[False]), (669, [True]*5)):
            parts = self.turn["walk"][str(step)]
            self.assertEqual([bool(parts[k][1] & 64) for k in ("E18", "E58", "ED8", "F18", "D18")], expected)
        winners = self.turn["winnersAfterTurn"]
        self.assertEqual(winners["E98>ED8"][0], 668)
        self.assertEqual(winners["E18>E58"][0], 703)
        self.assertNotIn("ED8>E58", winners)

    def test_command_counts_include_only_complete_pairs(self):
        self.assertEqual((self.route["commands"], self.route["accepted"]), (18510, 75674))
        self.assertEqual((self.route["clippedRows"], self.route["counts"]["changed"]), (434, 690))
        for route, last in ((self.route, check.LAST), (self.turn, check.TURN)):
            self.assertEqual((route["producers"], route["displays"]), (last, last-1))
            self.assertLessEqual(route["maxObjects"], 32)
            self.assertGreater(route["maxTiles"], 34)
            self.assertEqual(route["firstLoss"][:3], [423, 175, 188])
        self.assertNotIn("restored", self.turn["counts"])

    def test_a_stable_floor_does_not_explain_the_repeated_blink(self):
        self.assertEqual(self.route["horizon"], dict(
            first=66, last=727, samples=662, distinct=[[2816, 257, 0, 0x0908, 47, 80, 0x2C8D, 57]]))
        self.assertEqual(self.turn["horizon"]["distinct"][1], [2816, 259, 80, 0x2C8D, 63, 80, 0x2C8D, 62])
        self.assertEqual(self.route["settlingOmissions"], list(range(344, 403, 2)))
        winners = self.route["burialWinners"]
        self.assertEqual(winners["343"], winners["403"])
        self.assertEqual(winners["404"], {"D98>D18": 5, "E58>D18": 43})
        self.assertEqual(winners["409"], {"E58>D18": 18})
        self.assertEqual(winners["416"], {"E58>D18": 6})

    def test_fixed_geometry_and_isolated_host_order(self):
        address = dict(zip(NATIVE_FRONT, check.MAIN, strict=True))
        self.assertEqual(check.HOST, tuple(address[i] for i in reversed(HOST_BACK)))
        fixed = self.route["fixedOrder"]
        self.assertEqual(fixed["complete"], [26, 829, 793])
        self.assertEqual(fixed["changes"], {
            "D98>E58": 120341, "D98>E98": 5112, "E18>E58": 4, "E58>E98": 45210})
        self.assertEqual(fixed["samples"]["727"], [153, 84, 53, 58, [
            [53, "E58", 10534], [58, "E98", 6377], [65, "ED8", 5252]]])
        self.assertEqual(fixed["samples"]["605"][:4], [221, 184, 67, 75])
        turned = self.turn["fixedOrder"]
        self.assertEqual(turned["complete"], [26, 914, 889])
        self.assertEqual(turned["changes"], {
            "D98>E58": 134094, "D98>E98": 5987, "E18>E58": 257, "E58>E98": 46982})
        self.assertEqual(turned["samples"]["668"][:4], [228, 151, 72, 72])
        self.assertEqual(turned["samples"]["703"][:4], [170, 102, 45, 53])
        self.assertEqual(self.turn["winnersAfterTurn"]["E98>ED8"][:4], [668, 914, 247, 12499])
        self.assertNotIn("E58>ED8", self.turn["winnersAfterTurn"])

    @unittest.skipUnless(all(os.getenv(k) for k in (
        "XSHARP_TEST_ROM_X2", "XSHARP_TEST_PARAROID_DISPLAY", "XSHARP_TEST_PARAROID_TURN")),
        "Requires X2 and six private BizHawk layer runs")
    def test_private_recordings(self):
        a = Path(os.environ["XSHARP_TEST_PARAROID_DISPLAY"])
        b = Path(os.environ["XSHARP_TEST_PARAROID_TURN"])
        data, _ = check.verify(a, b)
        self.assertEqual(data, self.both)


if __name__ == "__main__":
    unittest.main()
