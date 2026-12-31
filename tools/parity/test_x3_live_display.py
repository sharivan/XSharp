"""X3 US. Catfish script call ordering before the first missed Frost task."""
from collections import Counter
import os
import unittest

from native_x3_catfish_scenes import FROST, load_scene, word
from native_x3_catfish_scheduler import TaskProbe
from x3_task_work import CameraTrace, asm, cost

ROOT = os.environ.get("XSHARP_TEST_X3_CAPTURES")


class SelectionTrace(CameraTrace):
    def __init__(self, cpu):
        super().__init__(cpu)
        self.selected = []

    def append(self, pc):
        if pc == 0x04B967:
            p = self.cpu
            self.selected.append((p.d, p.byte(p.d + 22), p.a & 255))
        super().append(pc)


@unittest.skipUnless(ROOT and os.environ.get("XSHARP_TEST_ROM_X3"), "Requires US X3 and Frost Shield")
class FrostDisplayCalls(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X3")
        cls.scene = load_scene(ROOT, FROST)

    def trace(self, n):
        cpu = TaskProbe(self.image, self.scene.sample(n - 1))
        start = cpu.admit(self.scene.pad(n), word(self.scene.sample(n), 0x02FD))
        cpu.run(start, stop=(0x9987,), limit=20000)
        cpu.trace = trace = SelectionTrace(cpu)
        cpu.run(0x9987, stop=(0x9C54,), limit=45000)
        return trace

    def test_rows_selected_before_the_next_advance(self):
        for n, page, group, selectors in (
            (80, 0x09D8, 0, [0x66]), (81, 0x09D8, 0, [0x51]), (89, 0x09D8, 0, [0x55]),
            (105, 0x09D8, 0, [0x5A, 0x5C]), (168, 0x09D8, 0, [0x6E, 0x1E]),
            (291, 0x10D8, 0x10, [5]), (291, 0x1958, 8, [5]), (326, 0x1518, 0x12, [4]),
            (395, 0x0D98, 9, [2]), (396, 0x1358, 9, [3, 6]), (683, 0x0B48, 0x6F, [0]),
        ):
            with self.subTest(sample=n, page=page):
                self.assertEqual([(sheet, row) for slot, sheet, row in self.trace(n).selected if slot == page],
                                 [(group, selector) for selector in selectors])

    def test_palette_precedes_charge_and_follows_weapon_switch(self):
        for n, level, timer, index, weapon in ((90, 0, 0, 12, 16), (683, 0, 0, 12, 14),
                                               (684, 4, 4, 0, 14), (733, 4, 1, 2, 14)):
            with self.subTest(sample=n):
                trace = self.trace(n)
                i, _, kind, call = trace.display.calls[0]
                self.assertEqual((kind, trace[i - 1:i + 1]), ("Palette", [0x04AB67, 0x04AF13]))
                old = call["Before"]
                self.assertEqual((old["Level"], old["Timer"], old["Next"], old["Weapon"]),
                                 (level, timer, index, weapon))

    def test_controller_reselections_before_and_after_the_tick(self):
        for n, page, caller, first, last, bound in (
            (238, 0x10D8, 0x01A744, 0x8BA1, 0x8BA4, 0x8BA9),
            (239, 0x10D8, 0x01A7DE, 0x8BA9, 0x8BA9, 0x8BA9),
            (313, 0x1958, 0x01F346, 0x85B0, 0x85B3, 0x85B3),
            (326, 0x1518, 0x01D81B, 0x9AC4, 0x9AC4, 0x9AC4),
            (363, 0x10D8, 0x01A8A3, 0x8C17, 0x8C1A, 0x8C1F),
            (395, 0x0D98, 0x0799DA, 0x85F7, 0x85F7, 0x85F7),
            (683, 0x0B48, 0x018570, 0xDA89, 0xDA8C, 0xDA8C),
        ):
            with self.subTest(sample=n):
                trace = self.trace(n)
                (i, call), = [(i, q) for i, _, kind, q in trace.display.calls
                              if kind == "Ticks" and q["Before"]["Page"] == page]
                self.assertEqual(trace[i - 1:i + 1], [caller, 0x04B94A])
                self.assertEqual((call["Before"]["Pointer"], call["After"]["Pointer"]), (first, last))
                self.assertEqual(word(self.scene.sample(n), page + 0x14), bound)

    def test_the_fragment_tick_precedes_each_flicker_gate(self):
        for n, count in ((291, 0), (292, 8), (349, 4), (350, 4), (358, 6), (733, 8)):
            with self.subTest(sample=n):
                trace = self.trace(n)
                calls = trace.display.calls
                gates = [index for index, (_, _, key, _) in enumerate(calls) if key == "Flicker"]
                self.assertEqual(len(gates), count)
                for index in gates:
                    start, _, _, call = calls[index]
                    previous, end, key, tick = calls[index - 1]
                    self.assertEqual(trace[previous - 1:previous + 1], [0x02FDDD, 0x04B94A])
                    self.assertEqual((key, end, trace[start]), ("Ticks", start, 0x02FDE1))
                    self.assertEqual(call["Before"]["Page"], tick["Before"]["Page"])

    def test_last_sweep_before_the_extra_display(self):
        t = self.trace(733)
        costs = [cost(*op, pc) for op, pc in zip(t.operations, t[1:] + [t.cpu.pc])]
        work = Counter()
        order = []
        for i, j, kind, call in t.display.calls:
            work[kind] += sum(costs[i:j])
            if kind == "Ticks":
                order.append(call["Before"]["Page"])
        self.assertEqual(order, [0x09D8, 0x1118, 0x0B48, 0x1318, 0x0D18, 0x0D98, *range(0x1858, 0x1978, 32)])
        self.assertEqual(work, dict(Ticks=6458, Palette=6102, Requests=230, Transfers=3126, Steering=284, Flicker=1288))
        self.assertEqual(sum(work.values()), 17488)
