"""Prove the Cap Sigma marker helper's direct-entry and stack constraints.

By default no case runs the $05:9856 fallthrough. The optional
--counterfactual case replaces only the incoming X at the PHX instruction
to explain the skipped bytes. This is not an observed alternate caller.
"""
from copy import deepcopy
import os
from pathlib import Path
import re
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
from native_probe import C, N, Z, Probe
from test_x3_bank01_pickups import foreground


COUNTERFACTUAL = __name__ == "__main__" and "--counterfactual" in sys.argv
if COUNTERFACTUAL:
    sys.argv.remove("--counterfactual")
BODY = 0x0D18
CASES = ((2001, 2720, 0, 0), (1967, 2720, 64, 0), (1927, 2752, 64, 0x3B), (2048, 2736, 0, 0x3B))


def place(base, x, y, facing):
    p = deepcopy(base)
    p.d = BODY
    p.put(BODY + 5, x, 2)
    p.put(BODY + 8, y, 2)
    p.put(BODY + 15, 0x40)
    p.put(BODY + 17, facing)
    return p


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires X3 USA")
class CapStepControl(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X3")

    def test_direct_transfer_candidates_in_the_headerless_image(self):
        # This byte search can include operand or data coincidences. Decode the
        # two candidates independently. Indirect and runtime entries are open.
        bank = asm.read(self.image, 0x058000, 0x8000)
        near = [0x058000 + m.start() for m in re.finditer(rb"(?=[\x20\x4C][\x3A-\x5B]\x98)", bank)]
        far = re.search(rb"[\x22\x5C][\x3A-\x5B]\x98[\x05\x85]", self.image)
        self.assertIsNone(far)
        self.assertEqual(near, [0x0595E6])
        branches = []
        for i, op in enumerate(bank):
            if op not in (0x10, 0x30, 0x50, 0x70, 0x80, 0x82, 0x90, 0xB0, 0xD0, 0xF0):
                continue
            size = 3 if op == 0x82 else 2
            if i + size <= len(bank):
                target = (0x8000 + i + size + int.from_bytes(bank[i + 1:i + size], "little", signed=True)) & 65535
                if 0x983A <= target < 0x985C:
                    branches.append(0x058000 + i)
        self.assertEqual(branches, [0x059842])
        for pc, op, dest in ((near[0], "JSR", 0x05983A), (branches[0], "BEQ", 0x059848)):
            instruction = asm.decode(self.image, pc, 8, 8)
            self.assertEqual((instruction.mnemonic, asm.destination("X3", instruction)), (op, dest))

    def test_every_facing_byte_overwrites_incoming_x_before_the_push(self):
        p = Probe(self.image, db=6, d=BODY)
        for flags in range(256):
            p.x = 0
            p.put(BODY + 17, flags)
            p.run(0x05983A, stop=(0x05984C,))
            self.assertEqual((p.m, p.ix, p.s), (8, 8, 0x01FF))
            self.assertEqual((p.x, p.word(BODY + 41)), (2, 16) if flags & 64 else (254, 240))

    def test_caller_stack_before_pull_and_at_the_allocation_boundary(self):
        base = foreground(self.image, 13, 13)
        for x, y, facing, terrain in CASES:
            p = place(base, x, y, facing)
            expected = 2 if facing else 254
            before = deepcopy(p)
            before.run(0x0595DC, stop=(0x059853,))
            self.assertEqual((before.pc, before.s, before.d), (0x059853, 0x01FC, BODY))
            self.assertEqual((before.byte(0x01FD), before.word(0x01FE)), (expected, 0x95E8))
            self.assertEqual((before.a & 255, bool(before.p & Z)), (terrain, not (terrain & 3)))
            p.run(0x0595DC, stop=(0x0595E9,))
            self.assertEqual((p.pc, p.s, p.m, p.ix, p.db), (0x0595E9, 0x01FF, 8, 8, 6))
            self.assertEqual(p.trace[-4:], [0x059851, 0x059853, 0x059854, 0x05985C])
            self.assertEqual((p.x, p.a & 255, p.p & (N | Z)), (expected, terrain, 0 if facing else N))
            self.assertFalse(any(a & 65535 in (BODY + 5, BODY + 6) for a, _ in p.writes))

    if COUNTERFACTUAL:
        def test_artificial_zero_x_before_phx_clears_low_byte_only(self):
            base = foreground(self.image, 13, 13)
            for x, y, facing, terrain in CASES:
                p = place(base, x, y, facing)
                p.run(0x05983A, stop=(0x05984C,))
                self.assertNotEqual(p.x, 0)
                p.x = 0
                p.run(0x05984C)
                self.assertEqual(p.trace[-8:], [0x059851, 0x059853, 0x059854, 0x059856,
                                               0x059857, 0x059858, 0x05985A, 0x05985C])
                self.assertEqual((p.a & 255, p.word(BODY + 5), p.s), (x & 255, x & 0xFF00, 0x01FF))
                self.assertEqual(p.p & (N | C | Z), (N if x & 128 else 0) | (Z if not (x & 255) else 0))
                self.assertEqual([(a, v) for a, v in p.writes if a & 65535 in (BODY + 5, BODY + 6)],
                                 [(BODY + 5, 0)])


if __name__ == "__main__":
    unittest.main()
