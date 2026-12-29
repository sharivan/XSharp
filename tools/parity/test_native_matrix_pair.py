"""Exercise the seven isolated instructions following the three short-queue tail jumps."""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
from native_probe import C, D, I, M, N, Probe, V, X, Z


# Source in ROM, execution site, target of the preceding JMP, usual data bank.
SITES = {"X1": (0x8083C8, 0x8083C8, 0x80BA09, 0x86),
         "X2": (0x0882CF, 0x7E22CF, 0x7E2408, 6),
         "X3": (0x0882CF, 0x7E22CF, 0x7E244E, 6)}


def install(game, image):
    """Leave the transferred bytes in place. Do not seed the candidate code by hand."""
    cpu = Probe(image, db=0)
    if game != "X1":
        cpu.run(0x00801A, stop={0x008036}, limit=4000)
    return cpu


@unittest.skipUnless(all(os.getenv("XSHARP_TEST_ROM_"+g) for g in SITES), "Three USA images")
class MatrixPair(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.images = {g: asm.load_game(g) for g in SITES}

    def test_reset_copies_even_the_unselected_port_pair_and_the_final_fill_word(self):
        for game, length, last in (("X2", 0x05DE, 0xDF00), ("X3", 0x0624, 0x2400)):
            image = self.images[game]
            cpu = install(game, image)
            self.assertEqual((cpu.pc, cpu.m, cpu.ix, cpu.db, cpu.x, cpu.s), (0x8036, 16, 16, 8, 0xFFFE, 0x1FF))
            self.assertEqual((cpu.trace.count(0x802B), cpu.branch_results[0x8034]), (length//2, 3))
            payload = asm.read(image, 0x088000, length)
            writes = [(a, v) for a, v in cpu.writes if a >= 0x7E0000]
            self.assertEqual(writes, [(0x7E2000+i+j, payload[i+j])
                                      for i in range(length-2, -1, -2) for j in (0, 1)])
            self.assertEqual(cpu.word(0x7E2000+length-2), last)
            self.assertEqual(bytes(cpu.byte(0x7E22CF+i) for i in range(17)), payload[0x2CF:0x2E0])
            self.assertNotIn(0x7E22CF, cpu.trace)

    def test_preceding_queue_jump_does_not_enter_the_port_sequence(self):
        for game, (source, pc, target, db) in SITES.items():
            self.assertEqual(asm.runtime(game, source), pc)
            cpu = install(game, self.images[game])
            cpu._status(M | X)
            cpu.db = db
            cpu.run(pc-3, stop={target})
            self.assertEqual((cpu.pc, cpu.trace, cpu.writes), (target, [pc-3], []))

    def test_direct_entry_programs_both_ports_in_order_without_touching_indices(self):
        for game, (source, pc, _, db) in SITES.items():
            image = self.images[game]
            self.assertEqual(asm.read(image, source, 17), asm.read(self.images["X1"], 0x8083C8, 17))
            cpu = install(game, image)
            for incoming in (M | X, M | C | I | D | V | Z | N):
                cpu.a, cpu.d, cpu.db = 0x9A54, 0x1234, db
                cpu.x, cpu.y = 0xAC12, 0xB734
                cpu._status(incoming)
                before = cpu.x, cpu.y, cpu.d, cpu.db, cpu.s
                cpu.run(pc)
                self.assertEqual(cpu.trace, [pc+i for i in (0, 3, 5, 8, 11, 13, 16)])
                self.assertEqual(cpu.pc, pc+16)
                self.assertEqual(cpu.writes, [(db << 16 | port, v) for port in (0x211B, 0x211C) for v in (0, 1)])
                self.assertEqual((cpu.a, cpu.p), (0x9A01, incoming & ~(N | Z)))
                self.assertEqual((cpu.x, cpu.y, cpu.d, cpu.db, cpu.s), before)
                self.assertFalse(any(0x2134 <= (a & 65535) <= 0x2136 for a, _ in cpu.writes))


if __name__ == "__main__":
    unittest.main()
