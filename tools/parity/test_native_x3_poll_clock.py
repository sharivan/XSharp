"""P02 timing controls. Public arithmetic requires no private machine images or recordings."""
from copy import deepcopy
import json
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_x3_poll_clock as clock


class Forecast(unittest.TestCase):
    def test_absolute_divider_at_the_fractional_tick(self):
        # Residual master clocks matter only where the whole-tick floor equals the command.
        with self.assertRaises(ValueError):
            clock.retirement(138, 8889)
        self.assertEqual(clock.retirement(138, 8889, origin=3617066332), (7, 9546))
        self.assertEqual(clock.retirement(138, 8889, origin=3617066334), (8, 10912))
        self.assertEqual(clock.elapsed_ticks(3617066334, 3617075880), 8890)
        self.assertEqual(clock.elapsed_ticks(3617066336, 3617075882), 8889)
        self.assertEqual(clock.retirement(158, 7619, origin=0), (6, 8182))
        self.assertEqual(clock.retirement(158, 7619, origin=2), (7, 9548))
        for bad in (-2, 3, 2.0):
            with self.assertRaises(ValueError):
                clock.retirement(138, 8889, origin=bad)

    def test_device_advances_only_on_negative_clock_including_alignment(self):
        self.assertEqual(clock.elapsed_ticks(0, 0), 0)
        self.assertEqual(clock.elapsed_ticks(0, 1), 1)
        self.assertEqual(clock.elapsed_ticks(clock.CPU_HZ-1, clock.CPU_HZ), 0)
        self.assertEqual(clock.elapsed_ticks(clock.CPU_HZ, clock.CPU_HZ+1), 1)
        self.assertEqual(clock.elapsed_ticks(0, clock.CPU_HZ), clock.CX4_HZ)
        with self.assertRaises(ValueError):
            clock.elapsed_ticks(2, 1)

    @classmethod
    def setUpClass(cls):
        cls.data = json.loads(clock.DEST.with_suffix(".json").read_bytes())
        cls.estimate = clock.compute(cls.data)

    def test_origins_and_framing(self):
        origin = clock.phase(self.data["anchors"])
        self.assertEqual((origin.display, origin.odd, origin.origin), (719, True, 6943570916))
        self.assertEqual(origin.at(720).origin - origin.origin, 357364)
        self.assertEqual(origin.at(721).origin - origin.at(720).origin, 357368)
        with self.assertRaises(ValueError):
            clock.phase(self.data["anchors"][:2])
        anchors = deepcopy(self.data["anchors"])
        anchors[2]["h"] += 2
        with self.assertRaises(ValueError):
            clock.phase(anchors)

    def test_dma_starts_on_the_clock_edge_including_the_previous_halt(self):
        self.assertEqual(clock.dma_cost(0, [[96, 8, 544]]), 8*544+24)
        self.assertEqual(clock.dma_cost(0, [[102, 8, 544]]), 8*544+32)
        self.assertEqual(clock.dma_cost(0, [[102, 6, 96], [164, 8, 64]]),
                         8*(96+64)+30+24)
        self.assertEqual([self.estimate[i]["dma"] for i in (733, 827, 828, 2910)], [4376, 4376, 17370, 4384])

    def test_full_cpu_step_changes_the_command_length(self):
        self.assertEqual(clock.overrun(74), 4)
        self.assertEqual(clock.overrun(-2), 2)
        self.assertEqual(clock.retirement(158, 7620), (7, 9548))
        self.assertEqual(clock.retirement(158, 7618), (6, 8182))
        with self.assertRaisesRegex(ValueError, "divider"):
            clock.retirement(158, 7619)
        self.assertEqual((clock.reads(6*1324-158), clock.reads(7*1324-158)), (101, 118))

    def test_status_and_interrupt_boundaries(self):
        self.assertEqual([clock.reads(i) for i in (36, 37, 114, 115)], [1, 2, 2, 3])
        self.assertEqual(clock.acceptance(-30), (0x038DF0, 14))
        self.assertEqual(clock.acceptance(-1206), (0x817F, 14))
        self.assertEqual(clock.acceptance(-2518), (0x8131, 14))
        for before in (-32, -1208, -2520):
            with self.assertRaises(ValueError):
                clock.acceptance(before)
        self.assertEqual(clock.wait(-18), (0x8106, 14))
        self.assertEqual(clock.wait(-20), (0x8103, 34))

    def test_recovery_is_predicted_and_cannot_be_replaced_by_running_another_task(self):
        self.assertEqual(len(self.estimate), 35)
        self.assertEqual([i for i in self.estimate if "busy" in self.estimate[i]], [733, 789, 2910, 4011])
        self.assertEqual([r["busy"] for r in self.estimate.values() if "busy" in r], [20, 0, 43, 42])
        self.assertEqual((self.estimate[827]["pc"], self.estimate[827]["accepted"]), (0x8131, 16))
        self.assertEqual(self.estimate[733]["recovery"], self.data["vectors"]["735"][0])
        self.assertEqual(self.estimate[828]["reads"], [5, 118])
        for series, key, slot in (("vectors", "734", 2), ("vectors", "729", 1),
                                  ("vectors", "2912", 0), ("returns", "4012", None)):
            data = deepcopy(self.data)
            if slot is None:
                data[series][key] += 2
            else:
                data[series][key][slot] += 2
            with self.subTest(key=key), self.assertRaises(ValueError):
                clock.compute(data)

    def test_report(self):
        self.assertEqual(clock.render(self.data), clock.DEST.with_suffix(".md").read_text(encoding="utf-8"))


if __name__ == "__main__":
    unittest.main()
