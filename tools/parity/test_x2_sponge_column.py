"""X2 USA stage 02. The third weather pedestal spans two independent pools."""

from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
from native_probe import Probe


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class X2SpongeColumn(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cpu = Probe(load_game("X2"), db=6)
        cpu.put(0x1FAD, 2)
        cpu.run(0xDB74, limit=4000)
        cpu.run(0xDB8B, limit=35000)
        cls.directory = cpu

    def test_observer_orb_and_lightning_claim_only_allocated_links(self):
        for effects, bodies in ((0, 0), (0, 1), (0, 2), (0, 14), (0, 15), (1, 0), (40, 0), (40, 15)):
            with self.subTest(effects=effects, bodies=bodies):
                cpu = deepcopy(self.directory)
                for slot in range(effects):
                    cpu.put(0x1819 + 32 * slot, 1)
                for slot in range(bodies):
                    cpu.put(0x0D19 + 64 * slot, 1)
                expected = []
                for active, link, address, selector in (
                        (effects < 40, 0xFB65, 0x1818 + 32 * effects, 0x21),
                        (bodies < 15, 0xFB6A, 0x0D18 + 64 * bodies, 0x20),
                        (bodies < 14, 0xFB6F, 0x0D58 + 64 * bodies, 0x2B)):
                    if active:
                        expected.append((link, address, selector))

                for repeat in (False, True):
                    cpu.db, cpu.d, cpu.p = 6, 0, 0x34
                    for addr, value in ((0x1E7A, 2879), (0x1E5D, 2880), (0x1E7C, 224), (0x1E60, 224)):
                        cpu.put(addr, value, 2)
                    cpu.run(0xDC50, limit=2000)
                    links = (0xFB65, 0xFB6A, 0xFB6F)
                    written = [a for a, _ in cpu.writes if a >> 16 == 0x7E and a & 65535 in links]
                    self.assertEqual(written, [] if repeat else [0x7E0000 + link for link, _, _ in expected])
                    self.assertEqual([link for link in links if cpu.byte(0x7E0000 + link)],
                                     [link for link, _, _ in expected])
                    for link, address, selector in expected:
                        self.assertEqual(tuple(cpu.word(address + n) for n in (0, 5, 8, 10, 12)),
                                         (1, 3136, 336, selector, link))


if __name__ == "__main__":
    unittest.main()
