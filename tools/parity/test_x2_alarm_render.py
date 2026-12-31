"""B227. Verify the actual stage 5 writer, color, layer submissions and readback calls."""
from collections import Counter
import os
import unittest

import managed_x2_alarm_render as alarm


class CopySize(unittest.TestCase):
    def test_three_physical_target_pairs(self):
        self.assertEqual(alarm.payload(1, 1), 458752)
        self.assertEqual(alarm.payload(4, 3), 21 * 2**20)
        self.assertEqual(alarm.payload(4, 372), 2604 * 2**20)

    def test_probe_word_saturates_red_only(self):
        self.assertEqual(alarm.pixel(0), 0xFF182139)
        self.assertEqual(alarm.pixel(14), 0xFF8C2139)
        self.assertEqual(alarm.pixel(28), 0xFFFF2139)
        self.assertEqual(alarm.pixel(31), alarm.pixel(28))


@unittest.skipUnless(os.getenv(alarm.BUILD) and os.getenv("XSHARP_TEST_ROM_X2"),
                     "Requires the private X2 USA ROM and .NET 9 build at " + alarm.HOST)
class Corridor(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = alarm.asm.load_game("X2")
        cls.data = alarm.trace(os.environ[alarm.BUILD])
        cls.cases, cls.native = alarm.compare(cls.image, cls.data)
        cls.run4x = cls.cases["Original", 4, True]

    def test_source_and_trigger(self):
        rows = self.run4x
        self.assertEqual(len(self.data), 1770)
        self.assertEqual({r["windows"] for r in self.data}, {0})
        self.assertEqual((rows[130]["y"], rows[131]["y"]), (408, 404))
        self.assertEqual((rows[131]["x"], rows[131]["cx"], rows[131]["cy"]), (837, 709, 280))
        self.assertEqual([r["source"][0]["red"] for r in rows[130:134]], [None, 0, 0, 1])
        self.assertEqual([r["source"][0]["red"] for r in rows[259:262]], [31, 0, None])

    def test_native_moving_actor(self):
        cpu = self.native[True]
        self.assertEqual([t for t, q in enumerate(cpu) if q.tile or q.detected], [131])
        self.assertEqual({(q.x, q.y, q.count) for q in cpu[131:261]}, {(819, 376, 49)})
        self.assertEqual((cpu[260].phase, cpu[260].alarm, cpu[261].x, cpu[261].count), (2, 0, 820, 48))
        self.assertEqual([t for t, q in enumerate(cpu) if q.submitted], list(range(0, 295, 2)))

    def test_gate_and_saturation(self):
        cpu = self.native[True]
        self.assertEqual([cpu[t].raw for t in range(149, 246, 32)], [17, 49, 81, 113])
        self.assertEqual([cpu[t].red for t in range(149, 246, 32)], [17]*4)
        differences = [t for t, q in enumerate(cpu) if q.red != (self.run4x[t]["source"][0]["red"] or 0)]
        self.assertEqual(differences, [start+i for start in (150, 182, 214, 246) for i in range(14)])
        self.assertEqual({self.run4x[t]["reads"] for t in differences}, {3})

    def test_pairs_and_sprite_runs(self):
        for (path, scale, hit), rows in self.cases.items():
            with self.subTest(path=path, scale=scale, hit=hit):
                expected = {(0, 0): 171, (3, 3): 124} if hit else {(0, 0): 295}
                self.assertEqual(Counter((r["reads"], r["writes"]) for r in rows), expected)
                self.assertEqual(Counter(tuple(r["submitted"]) for r in rows if r["reads"]),
                                 {("", "Blecker", ""): 64, ("", "Blecker,BleckerSpotlight", ""): 60} if hit else {})

    def test_no_second_jump(self):
        for path in ("Original", "X2Final"):
            negative = self.cases[path, 4, False]
            self.assertEqual(negative[:125], self.run4x[:125])
            self.assertEqual([r["cx"] for r in negative], [r["cx"] for r in self.run4x])
            self.assertEqual(sum(r["source"][0]["Visible"] for r in negative), 148)
            self.assertFalse(any(r["source"][0]["red"] is not None for r in negative))
            self.assertFalse(any(r.alarm or r.tile for r in self.native[False]))

    def test_report(self):
        self.assertEqual(alarm.render(self.image, self.data), alarm.DEST.read_text(encoding="utf-8"))


if __name__ == "__main__":
    unittest.main()
