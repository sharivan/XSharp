"""Dry charged shield. Test the next receiver before the late shield pass.

Use the original actor hitboxes and compare both receiver rows at the exact
15/16 HP boundary. Feedback and terminal effects are outside this probe.
"""
from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
from native_probe import M, X
from test_x3_frost_scan import ARM, arm_ready


def dispatch(p, owner, address):
    p.s, p.d = 0x1FF, owner
    p._status(M | X)
    p.run(address, hooks={0x018000: lambda _: None, 0x04D757: lambda _: None}, limit=3000)


def parent(p):
    return tuple(p.byte(ARM + field) for field in (1, 2, 0x30)) + (p.word(ARM + 0x3A),)


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires the X3 USA image")
class X3FrostReceiverChain(unittest.TestCase):
    def test_only_a_lethal_hit_keeps_the_following_receiver_eligible(self):
        base = arm_ready(asm.load_game("X3"))
        base.put(ARM + 0x11, 0x66)
        first, second = 0x0D58, 0x0D98
        for target in (first, second):
            base.put(target, 0x0201, 2)
            base.put(target + 10, 0x11)
            base.put(target + 14, 1)
            base.put(target + 0x20, 0xBDC3, 2)
            base.put(target + 0x30, 0)
            for field in (5, 8):
                base.put(target + field, base.word(ARM + field), 2)
        for mode in (2, 6):
            for row in (2, 3):
                for initial in (12, 15, 16, 19):
                    with self.subTest(mode=mode, row=row, initial=initial):
                        p = deepcopy(base)
                        p.put(ARM + 1, mode)
                        for target, hp in ((first, initial), (second, 12)):
                            p.put(target + 0x27, hp)
                            p.put(target + 0x28, row)
                        dispatch(p, first, 0x04CB74)
                        lethal = initial <= 15
                        self.assertEqual(p.byte(first + 0x27) & 127, max(initial - 15, 0))
                        self.assertEqual(parent(p), (6, 4, 0, 359) if lethal else (8, 0, 1, 359))
                        dispatch(p, second, 0x04CB74)
                        self.assertEqual(p.byte(second + 0x27), 128 if lethal else 12)
                        dispatch(p, ARM, 0x01BAC8)
                        self.assertEqual(parent(p), (6, 4, 0, 358) if lethal else (10, 0, 8, 359))
