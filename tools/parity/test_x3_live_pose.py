"""X3 US. Follow the pose request from X through the fixed armor slots."""
import os
import unittest

from native_x3_catfish_scenes import BEGIN, CLIMB, FROST, HEART, NEONS, TORNADO, load_scene, word
from native_x3_catfish_scheduler import TaskProbe
from x3_task_work import CameraTrace, asm

ROOT = os.environ.get("XSHARP_TEST_X3_CAPTURES")


class PoseTrace(CameraTrace):
    def __init__(self, cpu):
        super().__init__(cpu)
        self.changes = []
        self.cursor = len(cpu.writes)

    def append(self, pc):
        writes = self.cpu.writes
        for address, value in writes[self.cursor:]:
            if address in (0x09EF, 0x0A7C, 0x0AFF, 0x0B3F):
                self.changes.append((self[-1], address, value))
        self.cursor = len(writes)
        super().append(pc)


@unittest.skipUnless(ROOT and os.environ.get("XSHARP_TEST_ROM_X3"), "Requires US X3 and Catfish captures")
class PlayerPoseRequest(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X3")
        cls.frost = load_scene(ROOT, FROST)

    def check(self, scene, n, pointer, ticks, image, *, load, transfer):
        before, after = scene.sample(n - 1), scene.sample(n)
        cpu = TaskProbe(self.image, before)
        start = cpu.admit(scene.pad(n), word(after, 0x02FD))
        cpu.run(start, stop=(0x9987,), limit=20000)
        cpu.trace = trace = PoseTrace(cpu)
        cpu.run(0x9987, stop=(0x9C54,), limit=45000)
        self.assertEqual((cpu.word(0x09EC), cpu.byte(0x09EB)), (pointer, ticks))
        self.assertEqual((word(after, 0x09EC), after[0x09EB]), (pointer, ticks))
        self.assertEqual(0x04BCA2 in trace, transfer)
        self.assertLess(trace.index(0x048090), trace.index(0x018387))
        writes = []
        if load:
            writes.extend(((0x04B9A9, 0x09EF, image), (0x04B9AD, 0x09EF, image | 128)))
        if transfer:
            writes.append((0x04BCB1, 0x09EF, image))
        raw = image if transfer else image | 128 if load else before[0x09EF]
        writes.extend(((0x0480AA, 0x0A7C, image), (0x018387, 0x0AFF, raw), (0x018387, 0x0B3F, raw)))
        self.assertEqual(trace.changes, writes)
        for address in (0x09EF, 0x0AFF, 0x0B3F):
            self.assertEqual((cpu.byte(address), after[address]), (raw, raw))

    def test_early_release_keeps_the_repeated_rise_cell_pending(self):
        self.check(self.frost, 88, 0xCF09, 4, 25, load=True, transfer=True)
        for n in range(89, 92):
            self.check(self.frost, n, 0xCF24, 92 - n, 25, load=n == 89, transfer=False)
        self.check(self.frost, 92, 0xCF27, 4, 26, load=True, transfer=True)

    def test_ceiling_holds_the_outgoing_cell_then_transfers_a_different_image(self):
        self.check(self.frost, 499, 0xCF03, 1, 23, load=False, transfer=False)
        self.check(self.frost, 500, 0xCF24, 3, 25, load=True, transfer=True)

    def test_first_fall_visit_can_request_the_wall_slide(self):
        scene = load_scene(ROOT, NEONS)
        self.assertEqual([word(scene.sample(n), 0x09DA) for n in (105, 106, 107)],
                         [0x0206, 0x0012, 0x0212])
        self.check(scene, 106, 0xCF24, 3, 25, load=True, transfer=False)
        self.check(scene, 107, 0xD020, 5, 39, load=True, transfer=True)

    def test_climb_before_the_first_interrupt_uses_a_new_image(self):
        scene = load_scene(ROOT, CLIMB)
        self.check(scene, 58, 0xCF06, 2, 24, load=False, transfer=False)
        self.check(scene, 59, 0xCF24, 3, 25, load=True, transfer=True)

    def test_other_rise_exits_including_the_shooting_row(self):
        for title, n, ticks, previous in ((BEGIN, 708, 4, 153), (CLIMB, 360, 4, 25),
                                           (HEART, 235, 1, 153), (TORNADO, 1682, 2, 34)):
            with self.subTest(title=title, sample=n):
                scene = load_scene(ROOT, title)
                old = scene.sample(n - 1)
                shooting = title == TORNADO
                self.assertEqual((word(old, 0x09EC), old[0x09EB], old[0x09EF]),
                                 (0xCFD9 if shooting else 0xCF09, ticks, previous))
                self.check(scene, n, 0xCFEC if shooting else 0xCF24, 3, previous & 127, load=True, transfer=False)
