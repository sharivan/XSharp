"""B307. Paired factory rows, changing collision descriptors and real player actions."""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_x1_factory_chute as chute


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "Set XSHARP_TEST_ROM_X1 to the approved image")
class FactoryChute(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.scene = chute.Factory(chute.asm.load_game("X1"))
        cls.result = chute.describe(cls.scene)
        cls.runs, cls.support, cls.ride, cls.kicks = cls.result

    def test_entrance_rows_until_second_spawn(self):
        for index, variant, expected in (
            (1, 0, "0B99B57C12620983AEC012F6D02D93479E990D7263C8F84C23698BA3C259DCA0"),
            (1, 1, "C1A2B3588E304FF469631A23CFF985C311752BE90298EBEDD5116DCE4E086D81"),
            (2, 0, "56366041D8686CCD92EC8DD71D7F06C58037552F77584B4D0918DB1A72B47FD8"),
            (2, 1, "AE6C0087868AAA5E79BB20F27F46AC6EE6B4E2719E28AC72C916308E7196B0DF"),
            (4, 0, "38F81E2D8C2E6B9F66B3BF9345E3A2A8CC6C5E7316003B0779B8FF6E0E7CBEC3"),
            (4, 1, "6A425F2160C71ED8E7F31F0D60F0B584A98067730C47C4F856F863E16D5A6A08"),
            (5, 0, "25EBB135519E2217D1D05F29C4E7514D86C45A55F82D9EF21358BD71DBA54294"),
            (5, 1, "DB61F2139F210903B340EDCACC20AED574A43295455768F5B47713038FDF0983"),
            (6, 0, "3FB47703DCB62B390FF38AF66B108FA63A41046EA7C94FF4049E1EF0FD8D213C"),
            (6, 1, "B0F83E9D34F2510308B9D721BFAEA80C8A247F4BDEEA8906B9AEE9C3314B0168"),
            (8, 0, "E9FD65105D8962EEAE2A27DCA78CE1A5E26BEE48AB27FE93DB9D9C7C23B3715A"),
            (8, 1, "E1523ADB34B50339D8BC5ED4F5366A26ED438D971ECB3C478756E74C184FF006"),
        ):
            with self.subTest(index=index, variant=variant):
                self.assertEqual(chute.entrance(self.scene, index, variant), expected)

    def test_original_source_coordinates_and_spawn_order(self):
        rows = self.scene.rows
        self.assertEqual([(rows[i].address, rows[i].x, rows[i].y) for i in (55, 57, 60)],
                         [(0x85906E, 4464, 265), (0x85907E, 4720, 265), (0x859096, 5072, 265)])
        self.assertEqual([(r["index"], r["variant"]) for r in self.runs],
                         [(55, 0), (55, 1), (57, 0), (57, 1), (60, 0), (60, 1)])

    def test_terrain_changes_first_landing_and_shooter_correction(self):
        self.assertEqual([r["phases"][1] for r in self.runs], [
            (34, 8, 4465, 416, 56), (33, 8, 4465, 409, 56),
            (29, 8, 4721, 384, 56), (28, 8, 4721, 377, 56),
            (29, 8, 5071, 384, 55), (28, 8, 5071, 377, 55)])
        for r in self.runs:
            phase = r["phases"]
            self.assertEqual(phase[2][0] - phase[1][0], 8)
            self.assertEqual(phase[-4][0] - phase[2][0], 0 if r["variant"] else 53)

    def test_shots_precede_conversion_which_precedes_impact(self):
        self.assertEqual([r["shots"] for r in self.runs], [
            [(119, 4475, 412, -1024), (222, 4527, 412, -1024)], [],
            [(114, 4731, 380, -1024)], [], [(114, 5060, 380, 1024)], []])
        self.assertEqual([(r["press"][0][0], r["conversion"], r["impact"]) for r in self.runs],
                         [(193, 232, 235), (185, 223, 227), (160, 195, 198),
                          (152, 185, 190), (150, 185, 188), (143, 176, 181)])

    def test_cannon_and_cargo_graphics_transfers(self):
        self.assertEqual(chute.asm.read(self.scene.image, 0x86B5E9, 12),
                         bytes.fromhex("45 00 10 E0 00 40 47 C0 13 E0 00 40"))

    def test_both_variants_break_on_the_frozen_floor(self):
        for variant, landing in enumerate((438, 436)):
            with self.subTest(variant=variant):
                p = self.scene.prepare(55, variant)
                p.put(0x1F96, 0x40)
                for t in range(1, landing + 1):
                    if t == 240:
                        p.put(chute.P + 5, 4425, 2)
                    chute.cycle(p, t)
                self.assertEqual(p.byte(chute.CHILD + 1), 10)
                chute._queue_reset(p, landing + 1)
                chute.select(p, 0)
                p.run(0x80D267, stop=(0x80D2AD, *chute.STOPS), limit=40000)
                self.assertEqual(p.pc, 0x84A46D)
                self.assertIn(0x879ECF, p.trace)

    def test_drop_then_camera_retirement(self):
        self.assertEqual([(r["phases"][-3][0], r["phases"][-2][0], r["phases"][-1][0])
                          for r in self.runs], [(423, 438, 484), (421, 436, 484),
                                                (418, 440, 485), (416, 438, 485),
                                                (354, 376, 421), (353, 375, 422)])
        for r in self.runs:
            self.assertEqual(r["phases"][-2][4], 0x33)
            self.assertGreaterEqual(r["phases"][-1][3], 544)

    def test_two_compressed_top_surfaces_match_in_world_space(self):
        self.assertEqual(self.support, [(0xCE2A, -29, -23, 22, 380), (0xCE20, -7, -1, 27, 409),
                                        (0xCE34, 0, 6, 26, 409)])

    def test_real_rider_transfer_preserves_relative_position(self):
        self.assertEqual([r["action"] for r in self.ride], [0x208]*2 + [0x20A]*3 + [0] + [0x200]*9)
        for r in self.ride[1:]:
            self.assertEqual(r["pos"], (4465 + (r["t"] - 43 + 1)//2, 380))
            self.assertEqual((r["pos"][0] - r["child"][0], r["flags"]), (-1, 4))

    def test_real_wall_actions_both_sides(self):
        for i, rows in enumerate(self.kicks):
            self.assertEqual([r["action"] for r in rows[:4]], [0x208, 0x12, 0x212, 0x10])
            self.assertEqual([r["prior"] for r in rows[:4]], [0] + [1 + i]*3)
            self.assertEqual([r["t"] for r in rows if r["kick"]], [45])
            self.assertEqual(rows[-1]["pos"], ((4440, 386), (4495, 386))[i])
            self.assertEqual(rows[-1]["rate"], ((-376, 376)[i], 1171))

    def test_every_live_visit_before_release(self):
        # The last pass clears the slot and has no visible sample.
        self.assertEqual(sum(r["phases"][-1][0] - 1 for r in self.runs), 2775)
        self.assertEqual([r["trajectory"] for r in self.runs], [
            "40b8d96a644968aeaaf0652f4eec0ca7d59a3de872a13a170653c987da1617d6",
            "9d60baaea9fe5d079da62baed2d335e5bfff88e9ab7f2dfd2491ea18c00f78b9",
            "30ef378de336af5fab05e45bf08372b71b619482862d826e6a02cbae4b61a441",
            "261b32971267670cd031f744dd4445332cc9af11624d8f39393b9c284d17ee56",
            "6b4fbf4d98b023045d1ac14420c5c35f3ea4d58dc37bbca88b5e56392897e2c6",
            "4984301346bfd918913bf49d98078f6e0e4058f6dc4ab0ae4ed5177e2a3c5a83",
        ])

    def test_report_is_current(self):
        self.assertEqual(chute.DEST.read_text(encoding="utf-8"), chute.render(self.scene, self.result))
