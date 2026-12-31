"""P02. X3 pose and weapon request lengths consumed on the next NMI."""
import os
import unittest

import annotated_routines as asm
from native_probe import Probe
from native_x3_catfish_scheduler import TaskProbe, replay_tasks
from native_x3_catfish_scenes import FROST, load_scene
from native_x3_frost_schedule import FROST_VECTORS


ROOT = os.environ.get("XSHARP_TEST_X3_CAPTURES")


class PaletteProbe(TaskProbe):
    def __init__(self, image, prior):
        super().__init__(image, prior)
        self.requests = []

    def _write(self, addr, value, bits):
        if addr & 65535 in (0xA1, 0xA2) and hasattr(self, "requests") and self.pc < 0x7E0000:
            self.requests.append((self.pc, value & 255))
        super()._write(addr, value, bits)


class Requests(list):
    def __init__(self, cpu):
        super().__init__()
        self.cpu = cpu
        self.calls = []
        self.sizes = None

    def append(self, pc):
        super().append(pc)
        p = self.cpu
        cursor = 0xA4
        if pc == 0x00872F:
            self.calls.append((p.d, p.word(p.s + 1), p.y, p.byte(cursor)))
        if pc == 0x04BCA2:
            self.calls.append((p.d, p.word(p.d + 0x31), p.byte(p.d + 0x17), p.byte(cursor)))
        if pc == 0x038DAE:
            self.sizes = tuple(p.word(0x503 + x) for x in range(0, p.byte(cursor), 8))


def observe(image, prior):
    cpu = TaskProbe(image, prior)
    cpu.trace = Requests(cpu)
    return cpu


@unittest.skipUnless(os.path.isfile(os.environ.get("XSHARP_TEST_ROM_X3", "")), "Requires US X3")
class ObjectUploads(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X3")

    def test_units_in_the_pose_budget_truncate_but_the_dma_length_does_not(self):
        for size in (1, 2, 5, 6, 18, 32, 66, 128, 254, 255):
            p = Probe(self.image, d=0x09D8, db=6)
            p.put(p.d + 0x17, 0x85)
            p.put(p.d + 0x31, 0x1400, 2)
            p.put(0x140A, 0x100, 2)
            p.put(0x1500, size)
            p.put(0x1504, 0x8000, 2)
            p.run(0x04BCA2)
            self.assertEqual((p.word(0x503), p.byte(0x1F38)), (size * 16, size >> 1))

    def test_the_bank_edge_is_inclusive_and_prior_commands_are_preserved(self):
        p = Probe(self.image, d=0x09D8, db=6)
        p.y = 0x56
        p.put(0xA4, 8)
        p.put(0x503, 456, 2)
        p.run(0x00872F)
        self.assertEqual(p.byte(0xA4), 24)
        self.assertEqual([p.word(0x503 + offset) for offset in (0, 8, 16)], [456, 96, 96])
        self.assertEqual(p.word(0x515) + p.word(0x513), 65536)

    @unittest.skipUnless(ROOT, "Requires Frost Shield")
    def test_weapon_calls_append_to_the_live_pose_and_disappear_on_reuse(self):
        scene = load_scene(ROOT, FROST)

        def check(sample, calls, sizes):
            (_, p), = replay_tasks(self.image, scene, sample, sample, FROST_VECTORS, prepare=observe)
            self.assertEqual(p.trace.calls, calls, sample)
            self.assertEqual(p.trace.sizes, sizes, sample)

        for n in (46, 89, 91, 113, 167, 171, 722):
            check(n, [], ())
        check(47, [(0x09D8, 0xCE45, 0x81, 0)], (512, 512, 32))
        check(90, [(0x09D8, 0xB064, 0x4E, 0)], (1024, 384, 256, 64, 64))
        check(111, [(0x09D8, 0xCE45, 0x86, 0)], (512, 480))
        check(112, [(0x09D8, 0xB064, 0x4C, 0)], (64, 64))
        check(168, [(0x09D8, 0xCE45, 0xB9, 0), (0x10D8, 0xA6FE, 0x66, 24)], (512, 512, 224, 1024))
        check(169, [(0x10D8, 0xA70E, 0x64, 0)], (768,))
        check(170, [(0x10D8, 0xA70E, 0x62, 0)], (256,))
        for n in (573, 583):
            check(n, [(0x09D8, 0xCE45, 0xB1, 0)], (512, 512, 32))
        check(733, [(0x09D8, 0xCE45, 0x8A, 0)], (512, 512))

    @unittest.skipUnless(ROOT, "Requires Frost Shield")
    def test_palette_crossing_charge_and_selector_share_the_two_requests(self):
        scene = load_scene(ROOT, FROST)

        def check(sample, full, partial, writers):
            (_, p), = replay_tasks(self.image, scene, sample, sample, FROST_VECTORS, prepare=PaletteProbe)
            self.assertEqual((p.byte(0xA1), p.byte(0xA2)), (full, partial), sample)
            self.assertEqual(p.requests, writers, sample)

        for n in (16, 349, 350, 357, 358, 686, 688, 722):
            check(n, 0, 0, [])
        for n in (15, 351):
            check(n, 1, 0, [(0x04BC92, 1)])
        check(516, 1, 0, [(0x00B70B, 1)])
        for n in (127, 547):
            check(n, 2, 0, [(0x04BC92, 1), (0x00B70B, 2)])
        restore = [(0x0180B5, 1), (0x04B71F, 0), (0x04B722, 1)]
        for n in (689, 733):
            check(n, 0, 1, restore)
        check(687, 1, 1, [(0x0180B5, 1), (0x04AF32, 0), (0x04AF35, 1), (0x04BC92, 1)])
        for n in (90, 112):
            check(n, 0, 3, restore + [(0x0180B5, 1), (0x0180B5, 1), (0x04B71F, 0),
                                     (0x04B722, 2), (0x04B090, 0), (0x04B093, 3)])
