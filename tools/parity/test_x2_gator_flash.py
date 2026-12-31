"""B404. Independent task, display and draw-argument clocks."""
import os
import unittest

import native_x2_gator_flash as study


class Palette(unittest.TestCase):
    def test_first_last_and_hold(self):
        s = study.expected
        self.assertEqual(s(12, 1), (8, 1062, 1063))
        self.assertEqual(s(12, 2), (1032, 2086, 2087))
        self.assertEqual(s(8, 519), (1068, 2122, 2123))
        for stage in study.BASE:
            seq = [s(stage, i) for i in range(521)]
            self.assertEqual([i for i, v in enumerate(seq) if v == seq[0]], [0, 1, 520])
            self.assertEqual(seq[488:490], [(32767,) * 3] * 2)
            self.assertEqual([i for i in range(184) if seq[i] == (32767,) * 3],
                             [70, 71, 80, 81, 90, 91, 162, 163, 172, 173, 182, 183])
        self.assertEqual(len(study.changes(s(12, i) for i in range(521))), 131)

    def test_comparison_rejects_missing_wrong_stage_or_substitution(self):
        records = []
        for stage, base in study.BASE.items():
            for n in range(521):
                lit = study.expected(stage, n)
                records.append(" ".join(map(str, (stage, n, *base, *lit, *base, *lit, True, True))))
        study.compare(records)
        for altered in (records[:-1], records[521:] + records[:521],
                        [records[0].replace("True", "False"), *records[1:]],
                        [*records[:2], records[2].replace("2086", "1062"), *records[3:]]):
            with self.assertRaises(ValueError):
                study.compare(altered)

    @unittest.skipUnless(os.getenv("XSHARP_TEST_ROM_X2"), "Requires X2 USA")
    def test_palette_task(self):
        image = study.asm.load_game("X2")
        for stage in study.BASE:
            self.assertEqual(len(study.replay(image, stage)), 521)

    @unittest.skipUnless(os.getenv("XSHARP_TEST_B404_BUILD"), "Requires pinned XSharp.Tests output")
    def test_overlay(self):
        import managed_x2_gator_flash as managed
        study.compare(managed.run(os.environ["XSHARP_TEST_B404_BUILD"]))

    def test_plane_bounds_and_equal_colors(self):
        import linux_x2_gator_flash as live
        rgb = bytearray(256 * 224 * 3)
        hidden = bytes(rgb)
        rgb[(176*256 + 16)*3] = 8
        self.assertEqual(live.affected(rgb, hidden, (1, 2, 1)), {(1, 3): 1})
        with self.assertRaises(ValueError):
            live.affected(rgb, hidden, (2, 3, 4))
        rgb[(176*256 + 15)*3] = 8
        with self.assertRaises(ValueError):
            live.affected(rgb, hidden, (1, 2, 3))
        with self.assertRaises(ValueError):
            live.script(live.Path("unsafe]]"), "paused")

    @unittest.skipUnless(os.getenv("XSHARP_TEST_B404_RUN"), "Requires private BSNESv115+ capture")
    def test_private_capture(self):
        import linux_x2_gator_flash as live
        result = live.verify(live.Path(os.environ["XSHARP_TEST_B404_RUN"]))
        self.assertEqual((result["changes"], result["displays"], result["pixels"]), (130, 845, 2157795))

    def test_document(self):
        self.assertEqual(study.DEST.read_text(encoding="utf-8"), study.render())


if __name__ == "__main__":
    unittest.main()
