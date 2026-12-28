"""X1 $80:E1CB recomputes four independent limits after tracking the player."""
import gzip
import os
from pathlib import Path
import struct
import unittest

import annotated_routines as asm
from native_probe import Probe


@unittest.skipUnless(os.environ.get('XSHARP_TEST_ROM_X1'), 'Set XSHARP_TEST_ROM_X1 for X1 USA')
class CapsuleLimitTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.rom = asm.load_game('X1')

    def test_both_complete_pans_propagate_their_own_effective_edges(self):
        # Scroll and player positions are inputs here. In the managed route
        # tests both are computed independently from the controller port.
        for clip, first, last in [('capsule', 97, 950), ('cave', 1847, 2820)]:
            path = Path(__file__).resolve().parents[2] / 'docs/parity' / f'penguin-stage-{clip}/native/scene.bin.gz'
            with gzip.open(path) as stream:
                stream.seek((first - 1) * 8192)
                limits = struct.unpack_from('<4H', stream.read(8192), 0x1E56)
                for t in range(first, last + 1):
                    row = stream.read(8192)
                    cpu = Probe(self.rom, db=0x80, d=0x1E48, m=16)
                    for address in (0xBAD, 0xBB0, 0xBCA, 0xBCC, 0x1E4D, 0x1E50, 0x1E52,
                                    0x1E5E, 0x1E60, 0x1E68, 0x1E6E, 0x1E70, 0x1E72, 0x1E74, 0x1E76):
                        cpu.put(address, struct.unpack_from('<H', row, address)[0], 2)
                    for edge, value in enumerate(limits):
                        cpu.put(0x1E56 + 2 * edge, value, 2)
                    cpu.run(0x80E1CB, limit=160)
                    limits = tuple(cpu.word(a) for a in range(0x1E56, 0x1E5E, 2))
                    self.assertEqual(limits, struct.unpack_from('<4H', row, 0x1E56), (clip, t))

    def test_both_focus_thresholds_include_the_carry_from_subtraction(self):
        # Asymmetric old and new edges and movement away from the center
        # distinguish each branch, including the exact -3 and +1 cutoffs.
        for excess in (-3, -2, -1, 0, 1):
            for delta in (-4, 0, 3):
                cpu = Probe(self.rom, db=0x80, d=0x1E48, m=16)
                for address in (0x1E4D, 0x1E50, 0x1E56, 0x1E58, 0x1E5A, 0x1E5C):
                    cpu.put(address, 256, 2)
                for address in (0x1E5E, 0x1E68):
                    cpu.put(address, 128, 2)
                for address in (0x1E60, 0x1E6E):
                    cpu.put(address, 512, 2)
                for address in (0x1E70, 0x1E72, 0x1E74, 0x1E76):
                    cpu.put(address, 128, 2)
                for address in (0xBAD, 0xBB0):
                    cpu.put(address, 384 + excess, 2)
                for address in (0xBCA, 0xBCC):
                    cpu.put(address, 384 + excess - delta, 2)
                cpu.put(0x1E52, 2, 2)
                cpu.run(0x80E1CB, limit=160)
                pair = (128, 512) if -2 <= excess <= 0 else (254 + min(0, delta), 258 + max(0, delta))
                self.assertEqual(pair * 2, tuple(cpu.word(a) for a in range(0x1E56, 0x1E5E, 2)), (excess, delta))
