"""Flood flags, screen controls and full-speed BG2 tracking in X1."""
import json
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
import native_x1_flooded_pools as pools
from native_probe import C, N, V, Z, Probe


def _report():
    return json.loads((pools.DEST / "evidence.json").read_text(encoding="utf-8"))["stages"]


class ScreenInputs(unittest.TestCase):
    def test_reconstruct_every_recorded_half_add_against_its_operands(self):
        forest, fortress = _report()
        self.assertEqual((forest["stage"], fortress["stage"]), ("02", "0B"))
        self.assertEqual([r["colors"] for r in forest["samples"]], [["4DA8", "7B55", "724D"]] * 5)
        for case in fortress["samples"]:
            result = []
            for a, b in zip(case["highOnly"], case["lowOnly"], strict=True):
                half = sum((((int(a, 16) >> k & 31) + (int(b, 16) >> k & 31)) // 2) << k
                           for k in (0, 5, 10))
                result.append(f"{half:04X}")
            self.assertEqual(case["combined"], result)
        self.assertEqual([r["combined"] for r in fortress["samples"]], [
            ["2CC2"] * 3, ["3DEB"] * 3, ["2CE3", "24C2", "3546"],
            ["2CC2"] * 3, ["3DEB"] * 3, ["28C3", "3947", "3104"]])

    def test_synthetic_single_plane_byte_and_both_flip_bits(self):
        data = bytearray(32)
        data[16 + 2 * 5] = 0x40
        for flags, x, y in ((0, 1, 5), (0x4000, 6, 5), (0x8000, 1, 2), (0xC000, 6, 2)):
            self.assertEqual(pools._ink(data, flags, x, y), 4)
            self.assertEqual(pools._ink(data, flags, x ^ 1, y), 0)


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "Set XSHARP_TEST_ROM_X1 for X1 USA")
class FloodedPools(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X1")

    def test_flag_six_changes_the_foreground_and_surface_rounding_is_half_open(self):
        for flag in (0, 0x3F, 0x40, 0x5C, 0x80, 0xFF):
            cpu = pools._variant(self.image, 2, flag)
            for x in (287, 288, 383, 384):
                for y in (695, 696, 711, 712):
                    with self.subTest(flag=flag, x=x, y=y):
                        hit = bool(flag & 64) and 288 <= x < 384 and 696 <= y < 712
                        self.assertEqual(pools._material(cpu, x, y) == 14, hit)
            self.assertEqual(pools._material(cpu, 1104, 864), 0x3B)
            for x in (1344, 1391, 1408, 1663):
                self.assertEqual(pools._material(cpu, x, 864), 13 if flag & 64 else 0)

    def test_complete_layout_extents_and_both_background_priority_classes(self):
        for stage, row in zip((2, 11), _report(), strict=True):
            _, counts = pools._foreground(self.image, stage)
            self.assertEqual(counts, row["foreground"])
            back = pools.Layer(self.image, stage, True)
            if stage == 2:
                self.assertEqual(counts["transitions"], {"00 to 0D": 210, "00 to 0E": 43,
                                                        "3B to 0E": 20, "3B to 3B": 60, "3C to 3C": 7})
                self.assertEqual(set(back.high()), {(x, y) for y in range(512, 688, 8)
                                                     for x in range(16, 240, 8)})
                continue
            selected = [back.descriptor(x, y)[0] for x, y in back.high() if y >= 768]
            self.assertEqual((len(selected), selected.count(0x3408)), (7168, 6678))
            self.assertTrue(all((v >> 10) == 13 for v in selected))
            self.assertEqual(pools._ink(pools._patterns(self.image), 8, 7, 7), 8)

    def test_actual_stage_placements_publish_expected_register_changes(self):
        for stage, row in zip((2, 11), _report(), strict=True):
            for admission in row["admissions"]:
                actual = pools._admission(self.image, stage, admission["checkpoint"], int(admission["flag"], 16))
                self.assertEqual(actual, admission)
            _, palette = pools._phase_words(self.image, stage)
            self.assertEqual(palette, row["script"])

    def test_full_tracking_table_and_offsets_before_the_vertical_tail(self):
        self.assertEqual(asm.read(self.image, 0x80DF22, 2), (0xDFCA).to_bytes(2, "little"))
        for x, offset, result, flags in ((100, -9, 91, C), (1, -1, 0, C | Z),
                                         (32767, 1, 32768, N | V), (5, 1, 6, 0)):
            cpu = Probe(self.image, db=0x86, d=0x1E88, m=16, p=C, x=4, y=99)
            cpu.put(0x1E4D, x, 2)
            cpu.put(0x1E92, offset & 65535, 2)
            cpu.put(0x1E90, 0xA55A, 2)
            cpu.run(0x80DFCA, stop=(0x80DFD2,))
            self.assertEqual((cpu.a, cpu.word(0x1E8D), cpu.p & (N | V | Z | C)), (result, result, flags))
            self.assertEqual((cpu.d, cpu.db, cpu.m, cpu.ix, cpu.x, cpu.y, cpu.word(0x1E90)),
                             (0x1E88, 0x86, 16, 8, 4, 99, 0xA55A))

    def test_mode_four_both_axes_cross_the_signed_page_gate(self):
        # Isolate tracking. With no incremental upload the shadows still publish.
        for delta, applied in ((15, 15), (16, 16), (17, 16), (263, 16), (264, 8), (265, 9)):
            for sign in (-1, 1):
                p = Probe(self.image, db=0x86, d=0x1DF8, p=C | N)
                p.put(0x1E89, 4)
                p.put(0x1E8D, 1600, 2)
                p.put(0x1E90, 720, 2)
                p.put(0x1E92, 24, 2)
                p.put(0x1E94, (-12) & 65535, 2)
                p.put(0x1E4D, 1600 - 24 + sign * delta, 2)
                p.put(0x1E50, 720 + 12 - sign * delta, 2)
                status = p.p
                p.run(0x80DEF1)
                self.assertIn(0x80DFCA, p.trace)
                self.assertNotIn(0x80B5F4, p.trace)
                self.assertEqual((p.word(0xB8), p.word(0xBA)), (1600 + sign * applied, 720 - sign * applied))
                self.assertEqual((p.d, p.p, p.s), (0x1DF8, status, 0x1FF))


@unittest.skipUnless(all(os.environ.get("XSHARP_TEST_ROM_" + game) for game in ("X1", "X2", "X3")),
                     "Set the three XSHARP_TEST_ROM variables for a cross-title encoding check")
class CameraEncoding(unittest.TestCase):
    def test_two_axis_formula_moves_its_foreground_operands_between_titles(self):
        for game, pc, source, tail in (("X1", 0x80DFCA, 0x1E4D, 0xDF3F),
                                       ("X2", 0x00DFB5, 0x1E5D, 0xDF2A),
                                       ("X3", 0x00E1A3, 0x1E5D, 0xE118)):
            ins = list(asm.walk(asm.load_game(game), pc, 9, 16, 8, {}))
            self.assertEqual([r.mnemonic for r in ins], ["LDA", "CLC", "ADC", "STA"] * 2 + ["JMP"])
            self.assertEqual([int.from_bytes(r.raw[1:], "little") for r in ins if len(r.raw) > 1],
                             [source, 10, 5, source + 3, 12, 8, tail])


if __name__ == "__main__":
    unittest.main()
