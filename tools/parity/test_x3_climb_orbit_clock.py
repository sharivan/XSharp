"""P04. Active arm orbit, jump release and the suspended capsule shot."""
from collections import Counter
import os
import unittest

from native_x3_catfish_replay import vectors
from native_x3_catfish_scenes import CLIMB, load_scene, word
from native_x3_catfish_scheduler import TaskProbe, replay_tasks
from x3_task_work import CameraTrace, asm, cost

ROOT = os.environ.get("XSHARP_TEST_X3_CAPTURES")
FRONTS = {
    148: 212400, 149: 211482, 150: 263258, 153: 225032, 154: 276818,
    156: 214078, 157: 215754, 158: 241570, 159: 208978, 160: 277946,
    186: 189142, 187: 191722, 189: 205660, 190: 199514, 191: 270716,
}


def cycles(trace):
    return [cost(*op, dest) for op, dest in zip(trace.operations, trace[1:] + [trace.cpu.pc])]


class FlightProbe(TaskProbe):
    def step(self, pc, vector):
        self.sample += 1
        if self.sample in FRONTS:
            self.run(pc, stop=(0x9987,), limit=20000)
            self.trace = self.flight = CameraTrace(self)
            self.run(0x9987, stop=(0x9C54,), limit=45000)
            self.clocks = cycles(self.flight)
            self.trace = []
            pc = 0x9C54
        super().step(pc, vector)


@unittest.skipUnless(ROOT and os.environ.get("XSHARP_TEST_ROM_X3"), "Requires US X3 and Catfish captures")
class ClimbOrbitClock(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.scene = load_scene(ROOT, CLIMB)
        cls.image = asm.load_game("X3")

    def test_the_history_pages_run_from_launch_across_all_three_interrupts(self):
        # The six readers depend on high WRAM. Start before the core
        # allocates them and preserve that memory through each interrupt.
        first = 106

        def start(*args):
            probe = FlightProbe(*args)
            probe.sample = first - 1
            return probe

        measured = {}
        for n, p in replay_tasks(self.image, self.scene, first, 192, vectors(CLIMB), prepare=start):
            self.assertEqual(n, p.sample)
            if n not in FRONTS:
                continue
            t = p.flight
            measured[n] = sum(p.clocks)
            self.assertEqual((4, 3, 6), (t.count(0x01C0E8), t.count(0x01C4D0), t.count(0x018756)))
            self.assertEqual(n in (156, 189), 0x01C3C9 in t)
            self.assertEqual(n in (189, 190, 191), 0x04A938 in t)
            if n not in (154, 160, 191):
                continue
            sweep = t.sweep(p.clocks)
            calls = Counter(c["Entry"] for c in sweep["Wrappers"]["Calls"])
            self.assertEqual((4, 6), (calls[0x01C0E8], calls[0x018756]))
            self.assertEqual(2 if n == 191 else 1, calls[0x04F242])
            self.assertEqual(4 if n == 191 else 0, calls[0x02FD2B])
            self.assertEqual(n == 160, 0x07C24E in t)
            self.assertEqual(n == 191, 0x04F40F in t)
            self.assertEqual(n == 160, 0x04A680 in t)
        self.assertEqual(FRONTS, measured)

    def begin(self, n, stop):
        p = TaskProbe(self.image, self.scene.sample(n - 1))
        pc = p.admit(self.scene.pad(n), word(self.scene.sample(n), 0x02FD))
        p.run(pc, stop=(stop,), limit=45000)
        p.trace = CameraTrace(p)
        return p

    def test_pattern_wrap_reads_the_first_cell_after_clearing_the_index(self):
        for index, expected, elapsed in ((0, 6, 526), (42, 48, 526), (96, 6, 656)):
            with self.subTest(index=index):
                p = self.begin(154, 0x01C3BE)
                self.assertEqual(0x1118, p.d)
                p.put(p.d + 0x37, index)
                p.run(0x01C3BE, stop=(0x01C3E9,))
                self.assertEqual(expected, p.byte(p.d + 0x37))
                self.assertEqual(elapsed, sum(cycles(p.trace)))
                self.assertEqual(index == 96, 0x01C3C9 in p.trace)

    def test_holding_jump_skips_the_fall_script_and_both_sheet_rebinds(self):
        for held in (False, True):
            with self.subTest(held=held):
                p = self.begin(160, 0x0484AA)
                if held:
                    p.put(0x09D8 + 0x37, p.byte(0x09D8 + 0x37) | 128)
                p.run(0x0484AA, stop=(0x048059,), limit=12000)
                self.assertEqual(not held, 0x04A680 in p.trace)
                self.assertEqual((1, 1) if held else (0, 0), (p.byte(0x0AE9), p.byte(0x0B29)))
                self.assertEqual(0xCF09 if held else 0xCF24, p.word(0x09EC))

    def test_capsule_claim_search_charges_each_occupied_projectile_once(self):
        for busy in (0, 1, 2):
            with self.subTest(busy=busy):
                p = self.begin(160, 0x02D8DE)
                for i in range(3):
                    # $02:D8E3 checks both bytes of the occupancy word.
                    value = 0x0100 if i == 0 else 1
                    p.put(0x1318 + 64*i, value if i < busy else 0, 2)
                p.run(0x02D8DE, stop=(0x07C254,))
                self.assertEqual(0x1318 + 64*busy, p.x)
                self.assertEqual(46 + 174*busy + 68 + 98 + 44, sum(cycles(p.trace)))
