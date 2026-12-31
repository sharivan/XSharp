"""P02. The gameplay queue observed before the normal NMI at $7E:2409."""
import os
import unittest

import annotated_routines as asm
from native_probe import Probe
from native_x3_catfish_scenes import FROST, load_scene
from native_x3_catfish_scheduler import TaskProbe, replay_tasks
from native_x3_frost_schedule import FROST_VECTORS


ROOT = os.environ.get("XSHARP_TEST_X3_CAPTURES")


class Requests(TaskProbe):
    def __init__(self, image, prior):
        super().__init__(image, prior)
        self.commands = []

    def _write(self, addr, value, bits):
        if self.pc == 0x01803A and 0x09A2 <= addr & 65535 < 0x09C2:
            caller = next(pc for pc in reversed(self.trace) if not 0x018000 <= pc <= 0x018046)
            self.commands.append((caller, value & 255))
        return super()._write(addr, value, bits)


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires US X3")
class Commands(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X3")

    def test_special_selection_requests_a_reset_and_returning_to_buster_is_silent(self):
        for old, held, edge, candidate, selected in (
                (0, 16, 16, 0, 0), (0, 16, 16, 2, 2), (2, 16, 16, 4, 4),
                (2, 16, 16, 0, 0), (2, 32, 32, 0, 0), (2, 48, 16, 4, 0),
                (0, 48, 16, 2, 0), (0, 32, 32, 16, 16), (16, 32, 32, 14, 14)):
            with self.subTest(old=old, held=held, edge=edge, candidate=candidate):
                p = Probe(self.image, d=0x09D8, db=6)
                for offset, value in ((0x33, old), (0x36, held), (0x3A, edge)):
                    p.put(p.d + offset, value)
                for slot in (old, candidate):
                    if slot:
                        p.put(0x1FBA + slot, 0x40)
                commands = []
                p.run(0x04AFBF, hooks={0x01802B: lambda q: commands.append((q.trace[-1], q.a & 255))},
                      limit=1500)
                self.assertEqual(p.byte(p.d + 0x33), selected)
                self.assertEqual(commands, [(0x04AD81, 3)] if selected else [])

    @unittest.skipUnless(ROOT, "Requires Frost Shield")
    def test_frost_requests_keep_the_duplicate_shot_and_both_death_orders(self):
        scene = load_scene(ROOT, FROST)
        cases = {
            0x048A3A: (10, [80, 115, 146, 332, 364, 398, 436, 474, 514, 539]),
            0x048470: (8, [81, 496]),
            0x04AD81: (3, [90, 112]),
            0x0485D5: (9, [105, 510]),
            0x01A9F1: (0x40, [182, 365, 587, 597]),
            0x079BD5: (0x13, [273, 297, 321, 345, 378]),
            0x079C71: (0x13, [395]),
            0x01D8EF: (0x15, [353, 357]),
            0x04AC04: (2, [683]),
        }
        expected = {s: [(pc, command)] for pc, (command, samples) in cases.items() for s in samples}
        expected[290] = [(0x07B982, 0x38)] * 2
        expected[291] = [(0x01A95C, 0x2C), (0x04D6E3, 0x23)]
        expected[721] = expected[291] + [(0x079BD5, 0x13)]
        self.assertEqual(36, sum(map(len, expected.values())))
        for sample, requests in sorted(expected.items()):
            with self.subTest(sample=sample):
                (_, probe), = replay_tasks(self.image, scene, sample, sample, FROST_VECTORS, prepare=Requests)
                self.assertEqual(probe.commands, requests)
