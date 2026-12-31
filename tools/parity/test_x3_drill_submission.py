"""P04. Follow both debris allocators and the first active OBJ submission."""
from collections import Counter
import os
import unittest

import annotated_routines as asm
from native_x3_catfish_replay import vectors
from native_x3_catfish_scheduler import TaskProbe, replay_tasks
from native_x3_catfish_scenes import TORNADO, load_scene

ROOT = os.environ.get("XSHARP_TEST_X3_CAPTURES")


class DebrisTrace(list):
    def __init__(self, cpu):
        super().__init__()
        self.cpu = cpu

    def append(self, pc):
        p = self.cpu
        if pc in (0x01C069, 0x01ABFD):
            p.claims.append((pc, p.x, p.byte(p.d+17), p.byte(p.x+17)))
        if pc == 0x038EB3:
            # Read the submissions before the packing routine consumes
            # the lists. At the end of the task all six counts are zero.
            p.lists.append([[p.word(0x700+64*i+2*j) for j in range(p.byte(0xE8+i))] for i in range(6)])
        super().append(pc)


class DebrisProbe(TaskProbe):
    def __init__(self, *args):
        super().__init__(*args)
        self.claims = []
        self.lists = []
        self.trace = DebrisTrace(self)


@unittest.skipUnless(ROOT and os.environ.get("XSHARP_TEST_ROM_X3"),
                     "Requires US X3 and the private Tornado Fang observations")
class DrillSubmission(unittest.TestCase):
    def test_attached_ring_waits_for_the_update_after_setup(self):
        scene = load_scene(ROOT, TORNADO)
        steps = replay_tasks(asm.load_game("X3"), scene, 1484, 1517, vectors(TORNADO), prepare=DebrisProbe)
        submitted = 0
        for n, p in steps:
            slot = 0x1318
            queue = p.lists.pop()[3]
            requested = bool(p.byte(slot+14) & 128)
            self.assertEqual(requested, slot in queue, n)
            self.assertEqual(requested, 1486 <= n <= 1514 and n not in (1487, 1491, 1511), n)
            self.assertEqual(0x04F094 in p.trace, n == 1485, n)
            self.assertEqual(0x04F184 in p.trace, n in (1487, 1491, 1511, 1515), n)
            self.assertEqual(0x04F196 in p.trace, n == 1516, n)
            submitted += requested
        self.assertEqual(submitted, 26)

    def test_creation_attributes_and_submission_slots(self):
        scene = load_scene(ROOT, TORNADO)
        counts = Counter()
        for n, p in replay_tasks(asm.load_game("X3"), scene, 914, 1541, vectors(TORNADO), prepare=DebrisProbe):
            self.assertEqual(len(p.lists), 1, n)
            queues = p.lists.pop()
            for pc, slot, parent, child in p.claims:
                self.assertEqual(child, (parent ^ 0x40) | (0x30 if pc == 0x01C069 else 0), n)
                self.assertEqual((p.byte(slot+10), p.byte(slot+18), p.byte(slot+22)), (16, 0, 19), n)
                self.assertFalse(any(slot in q for q in queues), n)
                counts[pc] += 1
            p.claims.clear()
            for slot in range(0x1818, 0x1D18, 32):
                if p.byte(slot) and p.byte(slot+10) == 16 and p.byte(slot+22) == 19:
                    self.assertEqual(slot in queues[1], bool(p.byte(slot+14) & 128), (n, slot))
            if n == 915:
                self.assertEqual(queues[1], [0x10D8, 0x18D8])
            if n == 1508:
                self.assertEqual(queues[1], [0x1858, 0x1878])
                self.assertEqual(queues[2][:3], [0x10D8, 0x1118, 0x1158])
        self.assertEqual(counts, {0x01C069: 12, 0x01ABFD: 12})
