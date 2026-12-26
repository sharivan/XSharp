"""CPU-backed X1 layer, edge, palette and OAM tests. No emulator or image output."""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_x1_stage_composition as stages
from native_x1_stage_composition import ACTOR, EVENT, EFFECT, Probe


class Projection(unittest.TestCase):
    def test_preserve_the_sixth_sum_bit_and_never_borrow_from_a_neighbor(self):
        self.assertEqual(stages.half_add(0x7FFF, 0x7FFF), 0x7FFF)
        self.assertEqual(stages.half_add(0x7FFF, 0), 0x3DEF)
        self.assertEqual(stages.subtract(0x001F, 22), 9)
        self.assertEqual(stages.subtract(0x7C00, 22), 9 << 10)
        self.assertEqual(stages.subtract(0x03E0, 22), 9 << 5)

    def test_224_visible_lines_and_the_clamp(self):
        self.assertIsNone(stages.first_wet(15))
        self.assertEqual(stages.first_wet(16), 223)
        self.assertEqual(stages.first_wet(238), 1)
        self.assertEqual(stages.first_wet(239), 0)
        self.assertEqual(stages.first_wet(256), 0)
        with self.assertRaisesRegex(ValueError, "clamp"):
            stages.first_wet(257)
        with self.assertRaisesRegex(ValueError, "revision"):
            stages.describe(b"wrong")


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "Requires the approved X1 USA image")
class StageComposition(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.scene = stages.Scene(stages.asm.load_game("X1"))
        cls.sources = stages.classification(cls.scene)
        cls.water = stages.water(cls.scene)
        cls.light = stages.lighting(cls.scene)

    def test_only_stage_one_has_the_non_intro_producer(self):
        markers = self.sources["markers"]
        self.assertEqual([(m["stage"], m["event"]) for m in markers if m["id"] == "19"],
                         [("00", 0), ("00", 53), ("00", 86), ("01", 2), ("01", 29), ("01", 63)])
        self.assertEqual([m["event"] for m in markers if m["id"] == "27"], [1, 28])
        self.assertFalse(any(m["id"] == "08" for m in markers))
        for n in (0, 53, 86):
            cpu = Probe(self.scene.image, db=0x86, d=EFFECT)
            stages._insert(cpu, self.scene.events[0][n], EFFECT)
            cpu.run(0x82F033)
            self.assertIn(0x82F0D2, cpu.trace)
            self.assertNotIn(0x82F04B, cpu.trace)
            self.assertEqual(cpu.byte(EVENT + 10), 17)
        for n in (2, 29, 63):
            cpu = self.scene.prepare(1)
            stages._water_marker(self.scene, cpu, n)
            self.assertEqual(cpu.word(0xBE), 111)

    def test_duplicate_precedes_map_setup_and_full_logical_pool_does_not_roll_it_back(self):
        for duplicate in (False, True):
            cpu = self.scene.prepare(1)
            for i in range(16):
                addr = EVENT + 16 * i
                cpu.put(addr, 1)
                cpu.put(addr + 10, 16 if duplicate and i == 15 else 17)
            stages._insert(cpu, self.scene.events[1][2], EFFECT)
            cpu.d = EFFECT
            cpu.run(0x82F033, limit=12000)
            self.assertEqual(cpu.word(EFFECT), 0)
            self.assertEqual(cpu.trace.count(0x82F061), 0 if duplicate else 1088)
            self.assertNotIn(0x82FCA9, cpu.trace)
            self.assertEqual(cpu.byte(0xA3), 0 if duplicate else 8)
            self.assertEqual(cpu.word(0x302), 0x412B if duplicate else 0x5565)
            self.assertEqual(cpu.word(0xC9), 0 if duplicate else 0x7F02)

    def test_camera_high_byte_can_shift_the_line_and_stage_six_scroll_alone_cannot_tint(self):
        cpu = self.scene.prepare(6)
        stages._insert(cpu, self.scene.events[6][56], EVENT)
        cpu.d = EVENT
        cpu.put(0x1E50, 432, 2)
        cpu.put(0x1F2D, 0x01AB, 2)
        cpu.run(0x82FCA9)
        self.assertEqual((cpu.word(0x1F2D), cpu.word(0xBE), cpu.byte(EVENT + 7)), (256, 0, 48))
        cpu.put(0x1F2E, 0)
        for _ in range(49):
            cpu.run(0x82FCA9)
        self.assertEqual((cpu.word(0xBE), cpu.byte(EVENT + 7), cpu.word(0xC9)), (256, 48, 0))
        self.assertEqual(cpu.byte(0xA3), 0)

    def test_tiles_survive_background_animation_with_different_scrolling(self):
        cpu = self.scene.prepare(1)
        stages._water_marker(self.scene, cpu, background=True)
        stages._water_publication(cpu, True)
        for y in (0, 591, 730, 760):
            cpu.put(0x1E90, y, 2)
            cpu.run(0x80D35B, limit=12000)
            cpu.run(0x80D3B1)
            stages._publish(cpu)
            self.assertEqual(stages._channels(cpu), {5: (0x42, 16, 0xAE6, 127)})
            self.assertEqual((cpu.word(0xBE), cpu.word(0x302)), (111, 0x5565))
        self.assertEqual(self.water["camera"], [16, 287])
        self.assertEqual((self.water["initialBg3Y"], self.water["firstWet"]), (111, 128))
        self.assertEqual(self.water["controls"], ["17", "13", "02", "7F"])
        self.assertEqual(self.water["sweepCount"], 513)

    def test_amenhopper_one_index_on_both_sides(self):
        for case, y in zip(self.water["cases"][:2], (159, 128)):
            self.assertEqual(case["firstWet"], y)
            self.assertEqual(case["actor"]["frame"], "AF:BA17")
            self.assertEqual((case["actor"]["raw17"], case["actor"]["marker"]), ("85", "00"))
            self.assertEqual((case["oam"]["index"], case["oam"]["tile"], case["oam"]["attribute"]),
                             (16, "72", "28"))
            self.assertEqual([(s["x"], s["y"], s["cgram"], s["bgr555"], s["projected"])
                              for s in case["samples"]],
                             [(125, y - 1, "CF", "20A5", "20A5"), (125, y, "CF", "20A5", "3905"),
                              (125, y + 1, "CF", "20A5", "3905")])

    def test_hud_palette_two_is_the_second_operand_under_high_priority_bg3(self):
        case = self.water["cases"][2]
        self.assertEqual(case["oam"], dict(index=0, x=8, y=80, size=16, tile="86", attribute="34",
                                           palette=2, priority=3))
        self.assertEqual([(s["x"], s["y"], s["main"], s["cgram"], s["projected"])
                          for s in case["samples"]], [(10, 86, "OBJ", "A1", "7FFF"),
                                                      (10, 87, "BG3", "A1", "6AB2")])

    def test_foreground_and_fortress_crossings_restore_distinct_masks(self):
        opening, closing, fortress = self.sources["crossings"]
        self.assertEqual([c["x"] for c in (opening, closing, fortress)], [5184, 6976, 2816])
        standard = ["17", "00", "00", "00"]
        blend = ["13", "10", "02", "4B"]
        region = ["17", "15", "02", "7F"]
        self.assertEqual(self.sources["cameraLock"]["controls"], region)
        for entry, masks in ((opening, [blend, standard]), (closing, [standard, blend]),
                             (fortress, [standard, region])):
            self.assertEqual([v["controls"] for v in entry["visits"]], [standard, *masks])

    def test_single_pair_publishes_before_selecting_the_color_window(self):
        for key, positions, rows in (("left", [223, 217, 211, 205], [[235, 255]] * 3 + [[229, 255]]),
                                     ("right", [32, 38, 44, 50], [[0, 20]] * 3 + [[0, 26]])):
            seq = self.light[key]["sequence"]
            self.assertEqual([r["actors"][0]["x"] for r in seq], positions)
            self.assertEqual([r["actors"][0]["raw17"] for r in seq], ["80", "80", "80", "81"])
            self.assertEqual([r["actors"][0]["marker"] for r in seq], ["00"] * 4)
            self.assertEqual([r["actors"][0]["phase"] for r in seq], [2, 4, 4, 4])
            self.assertEqual([r["controls"][2] for r in seq], ["00", "20", "20", "20"])
            self.assertEqual([r["edges"][0]["sample"] for r in seq], rows)
            for r in seq:
                e, = r["edges"]
                self.assertEqual((r["hdma"], e["first"], e["last"], e["rows"]), ("C0", 32, 80, 49))

    def test_single_pixel_outside_both_horizontal_entry_limits_delays_activation(self):
        for left, relative in ((1302, 224), (1495, 31)):
            seq = stages.hotarion(self.scene, (left, 512), 2, (24,), 56, visits=3)["sequence"]
            self.assertEqual(seq[0]["actors"][0]["x"], relative)
            self.assertEqual([r["actors"][0]["phase"] for r in seq], [0, 2, 4])
            self.assertEqual([r["hdma"] for r in seq], ["00", "C0", "C0"])
            self.assertEqual([r["controls"][2] for r in seq], ["00", "00", "20"])

    def test_two_phase_two_calls_copy_the_previous_last_writers_contour(self):
        for order in ((86, 87), (87, 86)):
            seq = stages.hotarion(self.scene, (6585, 768), 45, order, 110, visits=3)["sequence"]
            before, latched, rebuilt = [[e["sha256"] for e in r["edges"]] for r in seq]
            self.assertNotEqual(before[0], before[1])
            self.assertEqual(latched, [before[1]] * 2)
            self.assertEqual(rebuilt, before)
            self.assertEqual(seq[1]["calls"], ["87:A740"] * 2)
            self.assertEqual([r["hdma"] for r in seq], ["F0"] * 3)
            self.assertEqual([e["sample"] for e in seq[1]["edges"]],
                             [[235, 255] if order[1] == 87 else [0, 40]] * 2)

    def test_actor_and_backdrop_on_the_same_line(self):
        samples = self.light["left"]["samples"]
        self.assertEqual(samples["oam"], dict(index=16, x=207, y=47, size=16, tile="00", attribute="29",
                                              palette=4, priority=2))
        obj = samples["obj"]
        self.assertEqual((obj["x"], obj["y"], obj["bgr555"], obj["projected"]), (219, 56, "737C", "737C"))
        self.assertEqual([(r["x"], r["y"], r["projected"]) for r in samples["backdrop"]],
                         [(234, 56, "0000"), (235, 56, "0C40")])


if __name__ == "__main__":
    unittest.main()
