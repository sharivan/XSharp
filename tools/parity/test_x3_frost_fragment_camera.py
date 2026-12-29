"""P02 and P04. One camera read at the edge of the detached Frost Shield control."""
import os
import unittest

import annotated_routines as asm
from native_x3_catfish_replay import TaskProbe, replay_tasks, vectors
from native_x3_catfish_scenes import FROST, load_scene, word
from native_x3_frost_detached_damage import FIRST, HELD, ICE, outcome
from test_x3_frost_receiver_recording import ChangedPath


ROOT = os.environ.get("XSHARP_TEST_X3_CAPTURES")
EDGE = 5106
FRAGMENT, CAMERA = 0x18D8, 0x1E5D
READ, COMPARE, CARRY = 0x02D58F, 0x02D596, 0x02D599
RETIRE, MOVE = 0x02FDD2, 0x02FDD9


class EdgeProbe(TaskProbe):
    substitute = False

    def __init__(self, image, prior):
        self.last = word(prior, CAMERA)
        self.reads = []
        self.events = []
        super().__init__(image, prior)
        probe = self

        class History(list):
            def append(self, pc):
                if probe.d == FRAGMENT and pc in (COMPARE, CARRY, RETIRE, MOVE):
                    probe.events.append((pc, probe.a, probe.p & 1, probe.byte(0x0A82)))
                super().append(pc)

        self.trace = History()

    def word(self, addr):
        current = super().word(addr)
        if addr & 65535 == CAMERA and self.trace and self.trace[-1] == READ and self.d == FRAGMENT:
            # Supply the old camera to one SBC only. WRAM itself stays current.
            chosen = self.last if self.substitute and not self.reads else current
            self.reads.append((self.a, self.m, self.ix, self.p & 1, current, chosen))
            return chosen
        return current


class OldCamera(EdgeProbe):
    substitute = True


def compare(image, scene, shifted, prepare):
    visit = ChangedPath(scene)
    visit.sample = lambda t: shifted[t - FIRST]
    path = []
    for t, p in replay_tasks(image, visit, EDGE, EDGE + 4, vectors(FROST), prepare=prepare):
        path.append(p.low())
    return path, p.reads, p.events


@unittest.skipUnless(ROOT and os.environ.get("XSHARP_TEST_ROM_X3"), "Requires X3 USA and Frost Shield")
class FragmentCamera(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        image = asm.load_game("X3")
        scene = load_scene(ROOT, FROST)
        _, frames = outcome(ROOT, change_column=True)
        cls.before = frames[EDGE - FIRST - 1]
        cls.current, cls.reads, cls.events = compare(image, scene, frames, EdgeProbe)
        cls.old, cls.stale, cls.other = compare(image, scene, frames, OldCamera)
        cls.reference = frames[EDGE - FIRST:EDGE - FIRST + len(cls.current)]

    def test_boundary_uses_current_camera_before_motion(self):
        self.assertEqual(tuple(self.current), self.reference)
        self.assertEqual((self.before[FRAGMENT + 10], word(self.before, FRAGMENT + 5),
                          word(self.before, FRAGMENT + 8), self.before[0x0A82]), (55, 2031, 1280, 1))
        self.assertEqual((word(self.before, CAMERA), word(self.current[0], CAMERA)), (1714, 1711))
        self.assertEqual(self.reads, [(2031, 16, 8, 1, 1711, 1711)])
        self.assertEqual([e[0] for e in self.events], [COMPARE, CARRY, RETIRE])
        self.assertEqual(self.events[1], (CARRY, 384, 1, 1))
        self.assertEqual([r[FRAGMENT] for r in self.current], [0] * 5)

    def test_substituting_only_the_previous_read_keeps_the_piece_one_visit(self):
        self.assertEqual(self.stale, [(2031, 16, 8, 1, 1711, 1714), (2033, 16, 8, 1, 1707, 1707)])
        self.assertEqual([e[0] for e in self.other], [COMPARE, CARRY, MOVE, COMPARE, CARRY, RETIRE])
        self.assertEqual(self.other[1], (CARRY, 381, 0, 1))
        self.assertEqual(self.other[4], (CARRY, 390, 1, 1))
        self.assertEqual([word(r, CAMERA) for r in self.old], [word(r, CAMERA) for r in self.current])
        self.assertEqual([r[0x0A82] for r in self.old], [1, 0, 0, 0, 0])
        self.assertEqual([word(r, 0x09D6) for r in self.old], [word(r, 0x09D6) for r in self.current])
        for path, offset in ((self.current, 0), (self.old, 1)):
            for m in (HELD, ICE):
                self.assertEqual([int(bool(r[m])) for r in path], [1] * (2 + offset) + [0] * (3 - offset))
            self.assertEqual([r[0x0A2F] for r in path], [201] * (3 + offset) + list(range(2 - offset)))
