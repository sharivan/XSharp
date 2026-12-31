"""P04. US X3 player gate, wall facing and armor copy after late weapon writes."""
from collections import Counter
import os
import unittest

import annotated_routines as asm
from native_probe import Probe
from native_x3_catfish_replay import vectors
from native_x3_catfish_scheduler import TaskProbe, replay_tasks
from native_x3_catfish_scenes import TORNADO, load_scene

ROOT = os.environ.get("XSHARP_TEST_X3_CAPTURES")


class ArmorTrace(list):
    def __init__(self, cpu):
        super().__init__()
        self.cpu = cpu

    def append(self, pc):
        p = self.cpu
        if pc in (0x0489BA, 0x0480AA, 0x01BEE6, 0x0481EC):
            p.events.append((pc, p.a & 255, p.byte(0x09EF), p.byte(0x0A7C), p.byte(0x0A43)))
        super().append(pc)


class ArmorProbe(TaskProbe):
    def __init__(self, *args):
        super().__init__(*args)
        self.events = []
        self.trace = ArmorTrace(self)


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires US X3")
class ArmorWrites(unittest.TestCase):
    def test_protection_uses_the_incoming_low_bit(self):
        for timer in (0, 1, 2, 59, 60, 255):
            p = Probe(asm.load_game("X3"), d=0x09D8, db=6)
            p.put(0x09E6, 1)
            p.put(0x0A43, timer)
            p.run(0x0481E4, stop=(0x0481FE,))
            self.assertEqual((p.byte(0x09E6), p.byte(0x0A43)), (timer & 1 if timer else 1, max(0, timer-1)))

    def test_wall_side_and_cell_flip_are_independent(self):
        for flip in (0, 64):
            for side in (0, 64):
                p = Probe(asm.load_game("X3"), d=0x09D8, db=6)
                p.put(p.d+0x0F, flip)
                p.put(p.d+0x4E, side)
                p.put(p.d+0x11, 0x62)
                p.run(0x0489A6, stop=(0x0489BC,))
                self.assertEqual(p.byte(p.d+0x11), 0x22 | (flip ^ side))

    @unittest.skipUnless(ROOT, "Requires the private Tornado Fang recording")
    def test_cache_and_subsequent_armor_copy_use_distinct_images(self):
        counts = Counter()
        scene = load_scene(ROOT, TORNADO)
        image = asm.load_game("X3")
        for start, end in ((854, 1128), (1424, 1514)):
            for n, p in replay_tasks(image, scene, start, end, vectors(TORNADO), prepare=ArmorProbe):
                for pc, value, cell, cache, timer in p.events:
                    if pc == 0x01BEE6:
                        self.assertEqual((value, cache), ((cell-5) | 128, cell), n)
                        self.assertEqual(p.byte(0x09EF), value, n)
                        counts[pc, cell] += 1
                    else:
                        counts[pc] += 1
                        if pc == 0x0481EC:
                            self.assertEqual((value, p.byte(0x0A43)), (timer & 1, timer-1), n)
                            self.assertEqual(p.byte(0x09E6), value, n)
                for slot in (0x0AE8, 0x0B28):
                    self.assertEqual([p.byte(slot+i) for i in (14, 17, 23)],
                                     [p.byte(0x09D8+i) for i in (14, 17, 23)], (n, slot))
                if n == 1428:
                    self.assertEqual((p.byte(0x09EF), p.byte(0x0A7C)), (0xB4, 52))
                p.events.clear()
        self.assertEqual(counts, {0x0480AA: 366, 0x0489BA: 239, 0x0481EC: 60,
                                  (0x01BEE6, 45): 3, (0x01BEE6, 46): 35})
