"""X3 USA. Verify both command 08 lists and the surrounding CPU transfers.

No WRAM, pixels, point data or firmware leaves the test. The two device
calls are synchronous, so their digest cannot certify the displayed frame.
"""
from hashlib import sha256
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
from native_probe import Probe
import native_cx4_segments as seg


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires the X3 USA image")
class SigmaWireframe(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X3")

    def test_map_rows_and_screen_position_are_independent_of_the_event_scroll(self):
        p = Probe(self.image, d=0, db=6)
        p.run(0x00A4BD, limit=20000)
        for i in range(2048):
            y, x = divmod(i, 32)
            tile = 0x2000 + y*12 + x if y < 12 and x < 12 else 0x0200
            self.assertEqual(p.word(0x7FD000 + i*2), tile)
        for x, y in ((128, 72), (0, 0), (255, 128), (16, 32)):
            p = Probe(self.image, d=0x0D18, db=6)
            for a, v in ((0x1E5D, 1792), (0x1E60, 1791), (0xD1D, 1792+x), (0xD20, 1791+y)):
                p.put(a, v, 2)
            p.run(0x02DAE7)
            self.assertEqual((p.word(0xBD), p.word(0xBF), p.byte(0xC1)),
                             ((48-x) & 65535, (48-y) & 65535, 0x17))

    def test_both_map_halves_palette_and_the_single_device_copy(self):
        for command, source, dest in ((0xA2, 0xD000, 0x0800), (0xA4, 0xD800, 0x0C00)):
            p = Probe(self.image, d=0x0D18, db=6, y=command)
            p.run(0x00872F)
            self.assertEqual((p.byte(0xA4), p.word(0x501), p.word(0x503), p.word(0x505), p.byte(0x507)),
                             (8, dest, 2048, source, 0x7F))
        p = Probe(self.image, d=0x0D18, db=6)
        p.run(0x05A28B)
        self.assertEqual([p.word(i) for i in (0x302, 0x304, 0x306)], [p.word(0x06EDB3)]*3)
        p = Probe(self.image, d=0, db=6)
        p.put(0x1F67, 1)
        p.run(0x088388)
        self.assertEqual([(a & 0xFFFF, v) for a, v in p.writes], [
            (0x1F67, 0), (0x2115, 128), (0x2116, 0), (0x2117, 0),
            (0x4300, 1), (0x4301, 24), (0x4302, 0), (0x4303, 0x63), (0x4304, 0),
            (0x4305, 0), (0x4306, 9), (0x420B, 1)])

    @unittest.skipUnless(os.environ.get("XSHARP_TEST_CX4"), "Requires the CX4 data ROM")
    def test_command_pair_at_every_rotation_and_retreat_size(self):
        firmware = seg.data_rom(os.environ["XSHARP_TEST_CX4"])
        source, = [s for s in seg.code.inputs.SOURCES["X3"] if list(s.headers) == [0, 4]]
        commands = seg.host("X3", self.image, source)
        self.assertEqual(2, len(commands))
        inputs = [((i*3) & 127, i) for i in range(1, 113)]
        inputs.extend((i, 112) for i in range(83, 128, 3))
        inputs.extend((0, i) for i in range(112, -1, -1))
        self.assertEqual(len(set(inputs)), 240)
        evidence = sha256()
        for angle, scale in inputs:
            device = seg.SegmentProbe(self.image, firmware)
            evidence.update(bytes((angle, scale)))
            for writes in commands:
                seg.exercise(device, writes, transform=(angle << 8, scale << 8))
                self.assertEqual(device.gpr[12], 16 << 8)
                evidence.update(sha256(device.data[0x300:]).digest())
        self.assertEqual(evidence.hexdigest(), "6b2ca5e2c29255f091d56f521dbabd08dafdfaa44d994a6d482b0afead693ba2")


if __name__ == "__main__":
    unittest.main()
