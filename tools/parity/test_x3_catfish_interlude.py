"""P04. Exercise the Begin scheduler with an opaque external call.

Keep separate from the all-byte movie comparisons. No device payload,
external routine or interrupted accumulator participates in this probe.
"""
from collections import Counter
import csv
import os
import unittest

import annotated_routines as asm
from native_x3_catfish_scenes import BEGIN, load_scene
from native_x3_catfish_scheduler import TaskProbe
from native_x3_frost_post import Trace, WAIT


ROOT = os.environ.get("XSHARP_TEST_X3_CAPTURES")
BEAM = os.environ.get("XSHARP_TEST_X3_BEGIN_VECTORS")
CONTROL = (
    (0x0030, 0x00A1),  # task records and current task
    (0x00A8, 0x00B4),  # both pads, previous words and edges
    (0x00D0, 0x00D4),  # stage state
    (0x09CB, 0x09D1),  # counters, post and inhibit
    (0x09D8, 0x0A98),  # player
    (0x1818, 0x1D18),  # all 40 effect slots
    (0x1E18, 0x1E19),  # NMI clear
    (0x1F63, 0x1F64),  # pad gate
)


def interruptions(path):
    # Select only control fields. A can contain transient device data.
    fields = ("stacked", "sp", "d", "db", "status", "x", "y", "nmi")
    with open(path, newline="", encoding="utf-8-sig") as stream:
        for row in csv.DictReader(stream):
            t = int(row["frame"])
            if int(row["pc"]) == 0x7E2000 and 39 <= t <= 74:
                yield t, tuple(int(row[name]) for name in fields)


@unittest.skipUnless(ROOT and BEAM and os.environ.get("XSHARP_TEST_ROM_X3"),
                     "Requires X3 USA, Catfish Begin and the private Begin vector log")
class Interlude(unittest.TestCase):
    def check_control(self, scene, p, t):
        for start, end in CONTROL:
            actual = bytes(p.byte(i) for i in range(start, end))
            self.assertEqual(actual, scene.sample(t)[start:end], (t, hex(start)))

    def test_single_task_admission_across_36_reentries(self):
        scene = load_scene(ROOT, BEGIN)
        p = TaskProbe(asm.load_game("X3"), scene.sample(37), y=1)
        # NMI 38, followed by the ordinary scheduler. Stop before the
        # stage-indexed read and tail jump to the external service.
        p.run(p.admit(scene.pad(38), WAIT), stop=(0x009B9B,))
        self.assertEqual((p.pc, p.s, p.word(0x13C)), (0x009B9B, 0x13B, 0x998B))
        self.assertEqual((p.byte(0x09CB), p.byte(0x09CF), len(p.trace)), (190, 7, 131))
        self.check_control(scene, p, 38)
        entries = list(interruptions(BEAM))
        self.assertEqual([t for t, _ in entries], list(range(39, 75)))
        p.trace = Trace(p)
        positions = Counter()
        changes = []
        previous = None
        for t, (pc, sp, d, db, status, x, y, nmi) in entries:
            self.assertEqual((d, db, sp), (0, 6, 0x131 if t < 70 else 0x137))
            self.assertEqual(nmi, p.byte(0x09CF))
            positions[pc] += 1
            if previous and (previous[0] - x, y - previous[1]) == (382, 382):
                changes.append(t)
            previous = x, y
            # External registers are boundary conditions. A zero sentinel
            # checks preservation without consuming the interrupted A.
            p.a, p.x, p.y, p.p, p.s = 0, x, y, status, sp + 4
            p.interrupt(pc, scene.pad(t))
            self.assertEqual((p.a, p.x, p.y, p.p, p.s, p.d, p.db), (0, x, y, status, sp + 4, d, db))
            self.assertEqual((len(p.trace), p.trace.elapsed, p.trace.dma), (85, 2380, []))
            self.assertNotIn(0x7E2409, p.trace)
            self.assertEqual(p.trace.count(0x7E25DC), 1)
            self.assertEqual((p.byte(0x09CE), p.byte(0x09CF)), (255, nmi + 1))
            self.assertEqual(p.word(0x13C), 0x998B)
            if t < 74:
                self.check_control(scene, p, t)
        self.assertEqual(positions, {0x8427: 1, 0x8450: 12, 0x8453: 22, 0x8455: 1})
        self.assertEqual(changes, [t for t in range(40, 75) if t not in (45, 51, 69, 70, 71)])

        # Supply P, X and Y at the opaque near return. These are the
        # measured task-save values. Consume the original active frame.
        p.trace = []
        p.pc = pc
        p.p, p.x, p.y = 0x35, 0, 0xC9
        self.assertEqual(p.calls.pop(), ("RTS", 0x13B))
        start = p._pull(16) + 1
        self.assertEqual(start, 0x998C)
        p.run(start, stop=(WAIT,))
        self.assertEqual((p.pc, p.s, len(p.trace)), (WAIT, 0x2FF, 95))
        self.assertEqual((p.word(0x30), p.word(0x34), p.byte(0x09CE)), (0x0102, 0x138, 0))
        self.assertEqual(p.trace.count(0x00812E), 1)
        self.assertEqual(bytes(p.byte(i) for i in range(0x139, 0x13E)), scene.sample(74)[0x139:0x13E])
        self.check_control(scene, p, 74)
        # Cross into the ordinary scheduler without reloading sample 74.
        p.step(p.admit(scene.pad(75), WAIT + 3), None)
        self.assertEqual((p.byte(0x09CB), p.byte(0x09CF)), (191, 44))
        self.check_control(scene, p, 75)


if __name__ == "__main__":
    unittest.main()
