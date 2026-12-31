"""R48. Keep the combat clock independent of the presentation and defeat clocks."""
import os
from pathlib import Path
import unittest

import managed_x3_kaiser_clock as study


BASE = os.environ.get("XSHARP_TEST_KAISER_LIVE")
BUILD = os.environ.get("XSHARP_TEST_X3_KAISER_BUILD")
ROM = os.environ.get("XSHARP_TEST_ROM_X3")


class Protocol(unittest.TestCase):
    def test_refuse_skipped_repeated_or_short_outputs(self):
        line = "actor 162 1 " + "0 "*12
        for malformed in ([], [line, line], [line.replace("162 1", "162 2")],
                          [line.replace("162 1", "160 1")], [line+"0"], ["extra 1"]):
            with self.subTest(data=malformed), self.assertRaises(ValueError):
                study.parse(malformed)

    def test_real_properties_and_read_only_bank(self):
        body = study.program()
        self.assertIn('GetProperty("BackgroundCameraPosition", instance)', body)
        self.assertIn('GetProperty("X3Defeat", instance)', body)
        self.assertIn('GetMethod("AdvanceKaiser")', body)
        self.assertIn("File.ReadAllBytes(path)", body)
        self.assertNotIn("File.Write", body)
        self.assertIn("Assembly mismatch", body)
        self.assertIn("Source mismatch", body)


@unittest.skipUnless(ROM and BASE and BUILD, "Requires the opening pair, X3 USA and trusted .NET 9 build")
class Battle(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.scene = study.native.evidence(Path(BASE))
        cls.lines = study.run(Path(BUILD))
        cls.actors, cls.groups = study.parse(cls.lines)
        cls.rows, cls.aims = study.measure(cls.scene, cls.lines)

    def test_periodic_clock_boundary(self):
        for clock, transition in ((162, 94), (59, 69)):
            self.assertEqual([r[10] for r in self.actors[clock]], [1]*(transition-1)+[2]*(191-transition))
        self.assertEqual(self.actors[162][0][:10], (0, 2, 1972, 2688, 76, 0, 0xCB30, 40, 0, 5))
        self.assertEqual(self.actors[162][174][1:6], (12, 1888, 2688, 161, 0))
        self.assertEqual(self.actors[162][174][11], 60)

    def test_camera_and_priority(self):
        self.assertEqual(len(self.rows), 149)
        self.assertEqual(self.rows[0], (1, 6399, 6400, 1972, 2688, 76, 0, 716, -512))
        self.assertEqual(self.rows[93], (94, 6492, 6493, 1945, 2623, 103, 65, 743, -447))
        self.assertEqual(self.rows[-1], (149, 6547, 6548, 1890, 2623, 158, 65, 798, -447))
        self.assertEqual({((r[-2]-r[5]) & 255, (r[-1]-r[6]) & 255) for r in self.rows}, {(128, 0)})
        self.assertEqual(self.groups["priority"][-1], (2, 4, 3))

    def test_directions_and_schedules(self):
        self.assertEqual(self.aims, [(15, 124, -496), (16, 0, -512), (16, 0, -512)])
        self.assertEqual(self.groups["plan"][1], (93, 154, 643, 735, 673))
        self.assertEqual(self.groups["burst"][43], (93, 1, 0))
        self.assertEqual(self.groups["burst"][54][1], 163)

    def test_reject_shifted_record(self):
        changed = list(self.lines)
        index = next(i for i, line in enumerate(changed) if line.startswith("actor 162 94 "))
        changed[index] = changed[index].replace("1945 2623", "1944 2623")
        with self.assertRaises(ValueError):
            study.measure(self.scene, changed)

    def test_report(self):
        self.assertEqual(study.render(self.rows, self.aims), study.DEST.read_text(encoding="utf-8"))


if __name__ == "__main__":
    unittest.main()
