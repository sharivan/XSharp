"""X3 $04:8000 before the player input helpers. The three map reads have their own clock."""
import os
import unittest

from native_probe import Probe
from x3_task_work import CameraTrace, asm, cost


@unittest.skipUnless(os.path.isfile(os.environ.get("XSHARP_TEST_ROM_X3", "")), "Requires X3 USA")
class PlayerPrepass(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X3")

    def visit(self, *, vx=0, facing=0, kind=0, water=0, held=0, pressed=0, mask=0, step=0, history=0):
        p = Probe(self.image, d=0, db=6)
        page = 0x09D8
        for offset, word in ((5, 135), (8, 131), (0x1A, vx & 65535), (0x2B, 0x1209),
                             (0x36, 0x4200), (0x3A, 0x4400), (0x9C, held), (0x9E, pressed)):
            p.put(page + offset, word, 2)
        for offset, value in ((0x11, facing), (0x1E, 35), (0x27, 32), (0x2E, kind), (0x30, 2),
                              (0x72, 0x81), (0x74, step), (0x7E, mask), (0x88, 8),
                              (0xAE, 0x41), (0xAF, history)):
            p.put(page + offset, value)
        p.put(0x1F1D, 1)
        p.put(0x1F40, water, 2)
        p.put(0x09C2, 0x7F6000, 3)
        p.trace = trace = CameraTrace(p)
        p.run(0xD98B, stop=(0x04804E,), limit=5000)
        clocks = [cost(*op, pc) for op, pc in zip(trace.operations, trace[1:] + [p.pc])]
        sweep = trace.services(clocks, [(1, len(trace))], [])
        return trace, clocks, sweep

    def test_direction_selection_observes_horizontal_velocity_before_facing(self):
        # Each entry is (work through $800C, low byte of the accumulator).
        for vx, facing, values in (
                (0, 0, ((616, 5), (634, 0), (686, 1), (738, 2), (790, 3), (814, 5))),
                (0, 64, ((606, 4), (674, 1), (726, 0), (778, 3), (830, 2), (804, 4))),
                (1, 0, ((600, 4), (668, 1), (720, 0), (772, 3), (824, 2), (798, 4))),
                (-256, 64, ((610, 5), (628, 0), (680, 1), (732, 2), (784, 3), (808, 5)))):
            # CPX sets N from the wrapped difference. At $83 the first
            # subtraction becomes negative even though $83 exceeds 13.
            for kind, path in zip((0, 1, 2, 3, 4, 5, 8, 9, 12, 13, 130, 131, 255),
                                  (0, 1, 1, 2, 2, 3, 3, 4, 4, 5, 5, 1, 1)):
                work, index = values[path]
                trace, clocks, sweep = self.visit(vx=vx, facing=facing, kind=kind, history=0x82)
                self.assertIn("Prepass", sweep)
                row = sweep["Prepass"]
                self.assertEqual((vx, kind, facing), (row["Entry"]["VelocityX"], row["Entry"]["Kind2E"],
                                                      row["Entry"]["Flags11"]))
                self.assertEqual(index, row["After"]["Index65"])
                self.assertEqual(work, sum(clocks[1:trace.index(0x04800C)]))
                self.assertEqual((2, 130, 4, 27, 11), tuple(row["After"][name] for name in
                                 ("History72", "HistoryAE", "HistoryAF", "Contact5E", "Gate8A")))
                self.assertEqual(3, len(sweep["Terrain"]["Queries"]))
                self.assertEqual(sum(clocks[trace.index(0x04804B):]), row["Other"])
                self.assertEqual(work + 3000, sweep["Terrain"]["Other"] - row["Other"])

    def test_gravity_and_fire_masks_are_sampled_before_motion(self):
        for water, gravity, extra in ((0, 35, 0), (130, 32, 88), (131, 35, 32), (132, 64, 78),
                                      (32899, 64, 78)):
            for held, pressed in ((1, 2), (0x4001, 2), (1, 0x4002), (0x4001, 0x4002)):
                _, _, sweep = self.visit(water=water, held=held, pressed=pressed)
                row = sweep["Prepass"]
                after = row["After"]
                clear = bool((held | pressed) & 0x4000)
                self.assertEqual(gravity, after["Gravity1E"])
                self.assertEqual(held | (0x200 if clear else 0x4200), after["Held36"])
                self.assertEqual(pressed | (0x400 if clear else 0x4400), after["Pressed3A"])
                self.assertEqual(0x400 if clear else 0x4400, after["PreviousA0"])
                self.assertEqual(3616 + extra + 174 * clear, sweep["Terrain"]["Other"] - row["Other"])

    def test_other_contacts_or_incomplete_windows_stay_in_the_remainder(self):
        for changed in (dict(mask=0x10), dict(step=1), dict(history=1)):
            _, _, sweep = self.visit(**changed)
            self.assertNotIn("Prepass", sweep)
        trace, clocks, _ = self.visit()
        edge = trace.index(0x048023)
        split = trace.services(clocks, [(1, edge), (edge, len(trace))], [])
        self.assertNotIn("Prepass", split)
        self.assertEqual(3, len(split["Terrain"]["Queries"]))

    def test_partial_probes_do_not_borrow_the_next_terrain_return(self):
        trace, clocks, sweep = self.visit()
        prepass = trace.prepass
        other = sweep["Terrain"]["Other"]
        window = [(1, len(trace))]
        self.assertEqual(sweep["Prepass"], prepass.project(trace, window, clocks, other))
        # An incomplete first query must not consume the second query's
        # return. The second one is still charged by Terrain.
        site = trace.index(0x04BEBF, prepass.start, prepass.stop)
        trace[site] = 0
        self.assertIsNone(prepass.project(trace, window, clocks, other))
        trace[site] = 0x04BEBF
        prepass.stop = trace.index(0x04B336) + 1
        self.assertIsNone(prepass.project(trace, window, clocks, other))
