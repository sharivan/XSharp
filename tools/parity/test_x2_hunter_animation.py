"""X2 USA. Check the live group, pose, flags and countdown against the original animation services."""

import hashlib
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
from native_probe import Probe


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class X2HunterAnimation(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")

    def test_every_selector_through_the_first_loop(self):
        groups = (
            (0x3A, 26, "4102416F6A386C7C3D307BFCAC4E8AF98F2B32D665A142AD0BCDB98066CAD1C4"),
            (0x7F, 9, "533E9382A6B6200F2B14C8380E18EAD01A73953B93EC5544EDD3F2C94DB3E447"),
            (0x94, 18, "E2E23A5B9D8162A135F5A3BC0059DE105A8501E9B2DE4153D7A6D850EBF8F585"),
            (0x43, 8, "BB7B5C4720F17AF8F003D864D8F94A49CB5C6CDF5BC6634FDD2D76422C704552"),
            (0x45, 2, "BCCFD883D14B0AE4D8DD28D06F25E23D9AF2A727E4900A6D3B99D0F173A136F8"),
            (0x7C, 14, "D3E4861E903B98E8091019D042EB72154B5A51A5AB4A293C90601ACD06B17F28"),
        )
        for group, count, digest in groups:
            with self.subTest(group=group):
                trace = bytearray()
                for selector in range(count):
                    slot = 0x1318 if group in (0x45, 0x7F) else 0x0D18
                    cpu = Probe(self.image, d=slot, db=6, a=selector)
                    cpu.put(slot + 0x16, group)
                    cpu.put(slot + 0x17, 0xFF)
                    cpu.run(0x08C690)
                    for _ in range(320):
                        self.assertEqual(group, cpu.byte(slot + 0x16))
                        trace.extend((cpu.byte(slot + 0x13), cpu.byte(slot + 15), cpu.byte(slot + 0x17) & 127))
                        cpu.run(0x08C673)
                self.assertEqual(digest, hashlib.sha256(trace).hexdigest().upper())


if __name__ == "__main__":
    unittest.main()
