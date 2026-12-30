"""X3 USA. Separate the three ordinary sweep gates from their dispatched services."""

import os
import unittest

from native_probe import Probe
from x3_task_work import CameraTrace, asm, cost


def measure(p, entry, shift=0):
    contacts = []

    def adjust(cpu):
        contacts.append(cpu.d)
        cpu.put(0x09E0, (cpu.word(0x09E0) + shift) & 65535, 2)

    p.trace = CameraTrace(p)
    p.run(entry, hooks={0x04C0F7: adjust}, limit=2600)
    return sum(cost(*op, target) for op, target in zip(p.trace.operations, p.trace[1:] + [p.pc])), contacts


@unittest.skipUnless(os.path.isfile(os.environ.get("XSHARP_TEST_ROM_X3", "")), "Requires X3 USA")
class X3SweepServices(unittest.TestCase):
    def test_empty_vehicle_is_the_short_path(self):
        image = asm.load_game("X3")
        for state in (0, 1, 128):
            p = Probe(image, db=6)
            p.put(0x0CC8, state)
            p.put(0x09FF, 19)
            work, _ = measure(p, 0xDA3B)
            if not state:
                self.assertEqual(96, work)
            else:
                self.assertGreater(work, 96)

    def test_apply_the_limit_after_contact(self):
        image = asm.load_game("X3")
        for limit, y, shift, block, final, clocks in (
                (1024, 1008, -1, 0, 1023, 500), (1024, 1008, 0, 0, 1008, 468),
                (1024, 1008, 1, 0, 1009, 468), (1024, 1008, -1, 1, 1008, 244),
                (0, 65519, 0, 0, 65535, 500), (0, 65520, 0, 0, 65520, 468),
                (0, 32751, 0, 0, 32751, 468), (0, 32752, 0, 0, 32768, 500)):
            for page in (0, 0x1098):
                with self.subTest(page=page, y=y, shift=shift, block=block):
                    p = Probe(image, db=6, d=page)
                    p.put(0x09E0, y, 2)
                    p.put(0x09DF, 65)
                    p.put(0x1E6A, limit, 2)
                    p.put(0x0A3C, block)
                    self.assertEqual((clocks, [] if block else [0x09D8]), measure(p, 0x04B58A, shift))
                    self.assertEqual((final, 65), (p.word(0x09E0), p.byte(0x09DF)))

    def test_consume_the_camera_reference(self):
        image = asm.load_game("X3")
        for ptr, dx, dy in ((0x09D8, 0, 0), (0x0CC8, -96, -96), (0x0D18, 96, 96),
                            (0x1098, 255, 224), (0x14D8, 32767, -32768)):
            with self.subTest(ptr=ptr):
                p = Probe(image, db=6, d=0x1098)
                for addr, value in ((0x1F42, ptr), (0x1E5D, 1394), (0x1E60, 1024),
                                    (ptr + 5, 1394 + dx), (ptr + 8, 1024 + dy),
                                    (ptr + 18, 0x0704), (ptr + 20, 0x0B00)):
                    p.put(addr, value & 65535, 2)
                self.assertEqual((568, []), measure(p, 0xDD27))
                self.assertEqual((0, (0x0704 - dx) & 65535, (0x0B00 - dy) & 65535),
                                 (p.word(0x1F42), p.word(0x1E9D), p.word(0x1EA0)))
                self.assertEqual((148, []), measure(p, 0xDD27))
