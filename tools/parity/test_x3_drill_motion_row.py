"""P04. Observe the ordinary Tornado Fang row and its transient table offset."""
import os
import unittest

import annotated_routines as asm
from native_x3_catfish_replay import vectors
from native_x3_catfish_scheduler import TaskProbe, replay_tasks
from native_x3_catfish_scenes import TORNADO, load_scene

ROOT = os.environ.get("XSHARP_TEST_X3_CAPTURES")
WEAPON = 0x10D8


class RowTrace(list):
    def __init__(self, cpu):
        super().__init__()
        self.cpu = cpu

    def append(self, pc):
        p = self.cpu
        if pc in (0x01AADE, 0x01AB9D, 0x01ABAA, 0x01ABB3):
            p.events.append((pc, p.d, p.byte(p.d+3), p.word(0)))
        super().append(pc)


class RowProbe(TaskProbe):
    def __init__(self, *args):
        super().__init__(*args)
        self.events = []
        self.trace = RowTrace(self)


@unittest.skipUnless(ROOT and os.environ.get("XSHARP_TEST_ROM_X3"),
                     "Requires US X3 and the private Tornado Fang observations")
class DrillRow(unittest.TestCase):
    def test_first_two_row_loads_preserve_the_raw_counter(self):
        scene = load_scene(ROOT, TORNADO)
        steps = replay_tasks(asm.load_game("X3"), scene, 277, 293, vectors(TORNADO), prepare=RowProbe)
        for n, p in steps:
            row = int(n >= 280) + int(n >= 284)
            self.assertEqual(p.byte(WEAPON+3), row, n)
            self.assertEqual(p.events, [
                (0x01AADE, WEAPON, row-1, 0),
                (0x01AB9D, WEAPON, row, 0),
                (0x01ABAA, WEAPON, row, row*5),
                (0x01ABB3, WEAPON, row, row*5),
            ] if n in (280, 284) else [], n)
            p.events.clear()
