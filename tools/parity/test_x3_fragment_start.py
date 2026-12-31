"""P02. Destruction, retain-on-full and first-visit fragment costs in US X3."""
from base64 import b64decode
import os
import unittest

from native_x3_catfish_scenes import FROST, load_scene, word
from native_x3_catfish_scheduler import TaskProbe
from x3_task_work import CameraTrace, asm, cost

ROOT = os.environ.get("XSHARP_TEST_X3_CAPTURES")


@unittest.skipUnless(ROOT and os.environ.get("XSHARP_TEST_ROM_X3"), "Requires US X3 and Frost Shield")
class FragmentStart(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.scene = load_scene(ROOT, FROST)
        cls.image = asm.load_game("X3")

    def task(self, n, trace=CameraTrace):
        p = TaskProbe(self.image, self.scene.sample(n-1))
        start = p.admit(self.scene.pad(n), word(self.scene.sample(n), 0x02FD))
        p.run(start, stop=(0x9987,), limit=20000)
        p.trace = trace(p)
        return p

    @staticmethod
    def clocks(p):
        return [cost(*op, dest) for op, dest in zip(p.trace.operations, p.trace[1:] + [p.pc])]

    def test_shell_seed_flows_into_the_eight_launches(self):
        for n, body, other, seed, item, sound in ((291, 21408, 4930, 28178, 2, 0x1F23),
                                                  (721, 21512, 0, 4532, 0, 0x2923),
                                                  (787, 31848, 0, 64616, 2, 0x4223)):
            with self.subTest(sample=n):
                p = self.task(n)
                p.run(0x9987, stop=(0x9C54,), limit=45000)
                clocks = self.clocks(p)
                sweep = p.trace.sweep(clocks)
                visit, = sweep["CrabBreaks"]["Calls"]
                self.assertEqual(visit["NextSeed"], seed)
                self.assertEqual(visit["Command"], sound)
                self.assertEqual((visit["EventBefore"], visit["EventAfter"]), (1, 0))
                self.assertEqual(b64decode(visit["Slots"][-1]["After"])[11], item)
                self.assertEqual(sweep["CrabBreaks"]["Other"], other)
                self.assertEqual(sweep["FragmentStarts"]["Other"], other + body)
                self.assertEqual(len(p.trace.fragment_starts.calls), 8)
                for i, (start, end, row) in enumerate(p.trace.fragment_starts.calls):
                    self.assertEqual(sum(clocks[start:end]), 3188 if i < 4 else 3094)
                    self.assertEqual(row["Seed"], seed)
                    self.assertEqual(row["Checked"], i < 4)
                    if i >= 4:
                        slot = visit["Slots"][i-4]
                        self.assertEqual((slot["Page"], slot["After"]), (row["Page"], row["Before"]))
                    seed = row["NextSeed"]

    def test_no_launch_on_the_integration_visit(self):
        p = self.task(722)
        p.run(0x9987, stop=(0x9C54,), limit=45000)
        sweep = p.trace.sweep(self.clocks(p))
        self.assertNotIn("CrabBreaks", sweep)
        self.assertNotIn("FragmentStarts", sweep)
        self.assertEqual(len(sweep["Fragments"]["Calls"]), 8)

    def edited_break(self, free, full, delta, linked):
        class Edited(CameraTrace):
            def append(self, pc):
                if pc == 0x07B68F:
                    p = self.cpu
                    for i in range(40):
                        p.put(0x1818 + 32*i, int(i >= free), 2)
                    for i in range(16):
                        p.put(0x1518 + 48*i, int(full), 2)
                    if not linked:
                        p.put(p.d+12, 0, 2)
                    p.put(0x09DD, p.word(p.d+5) - delta, 2)
                    p.put(0x09D3, 30)
                super().append(pc)

        class Return:
            def __contains__(self, pc):
                return pc == 0xFB60 and p.trace.breaks.active is not None

        p = self.task(721, Edited)
        p.run(0x9987, stop=Return(), limit=45000)
        p.trace.breaks.observe(p.trace, p.pc)
        (start, end, visit), = p.trace.breaks.calls
        self.assertEqual((visit["Seed"], visit["NextSeed"], visit["NextQueue"]), (53977, 4532, 0))
        self.assertEqual(len(visit["Slots"]), free + int(not full))
        return sum(self.clocks(p)[start:end]), visit["Command"]

    def test_zero_one_and_last_free_record(self):
        for free, full, expected in ((0, True, 47450), (0, False, 45106), (1, False, 39038),
                                     (4, True, 24222), (5, True, 18488), (5, False, 16144)):
            with self.subTest(free=free, full=full):
                self.assertEqual(self.edited_break(free, full, 0, False), (expected, 0x23))

    def test_positional_cue_clamps_on_different_branches(self):
        for delta, expected, extra in ((-255, 0x8123, 58), (-254, 0x8123, 18), (-1, 0xFF23, 18),
                                       (0, 0x23, 0), (253, 0x7E23, 0), (254, 0x7F23, 18)):
            with self.subTest(delta=delta):
                self.assertEqual(self.edited_break(0, True, delta, True), (47450 + 148 + extra, expected))

    def test_high_selector_preserves_motion_and_palette_lookup_uses_the_dispatch_index(self):
        class Edited(CameraTrace):
            def append(self, pc):
                if pc == 0x02FD23:
                    p = self.cpu
                    p.put(p.d + 11, 0x84 if retained else 4)
                    if palette:
                        p.put(p.d + 17, 0xE0)
                        p.put(0x7F8300+p.x, 0x7B)
                super().append(pc)

        for retained, palette, expected in ((False, True, 3328), (True, False, 2012), (True, True, 2152)):
            with self.subTest(retained=retained, palette=palette):
                p = self.task(721, Edited)
                p.run(0x9987, stop=(0x9C54,), limit=45000)
                start, end, row = p.trace.fragment_starts.calls[0]
                before, after = map(b64decode, (row["Before"], row["After"]))
                self.assertEqual(sum(self.clocks(p)[start:end]), expected)
                self.assertEqual(row["NextSeed"], 4532 if retained else 41354)
                self.assertEqual(after[17], 0x6B if palette else 0x66)
                self.assertEqual(before[26:] == after[26:], retained)
