"""X2 USA P04. Isolate the post, pad reader and the opening consumers."""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
from native_probe import C, D, I, Probe

NMI, READ, POST, TASK = 0x1FEF, 0x7E2596, 0x09CE, 0x8100


def fresh(image):
    # Start just after the emulation-to-native exchange. Reset initialized C and I.
    p = Probe(image, db=0, p=C | I)
    p.run(0x8003, stop={TASK}, limit=27000)
    return p


def idle(p):
    pass


def sample(main, key, key2=0):
    # Real CPU saves, gate, post, controller reads and pulls. Model the hardware
    # frame and stop at RTI. Time spent on video and port service is not measured.
    p = Probe(main.image, db=main.db, d=main.d, m=main.m, ix=main.ix,
              a=main.a, x=main.x, y=main.y, p=(main.p | I) & ~D, s=main.s)
    p._ram = main._ram
    p._push(main.pc >> 16, 8)
    p._push(main.pc & 65535, 16)
    p._push(main.p, 8)
    p.put(0x4210, 0x80)
    p.put(0x4212, 0)
    p.put(0x4218, key, 2)
    p.put(0x421A, key2, 2)
    p.run(NMI, stop={0x7E2042}, hooks={0x7E22E0: idle, 0x7E23C3: idle})
    saved = p._pull(8), p._pull(16), p._pull(8)
    if (saved, p.s, p.a, p.db, p.d) != ((main.p, main.pc & 65535, main.pc >> 16),
                                          main.s, main.a, main.db, main.d):
        raise AssertionError("Interrupt did not preserve the caller")
    return p


@unittest.skipUnless(os.getenv("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class PowerInput(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X2")

    def test_first_slot_and_late_loader_keep_the_next_post(self):
        p = fresh(self.image)
        self.assertEqual((p.byte(POST), p.word(0x30), p.word(0x32), p.s), (0, 0x101, 0x81D7, 0x2FF))
        s = sample(p, 0x1000)
        self.assertLess(s.trace.index(0x7E2034), s.trace.index(READ))
        self.assertLess(s.trace.index(0x7E259E), s.trace.index(0x7E25AD))
        self.assertEqual((p.byte(POST), p.word(0xA8), p.word(0xAC)), (255, 0x1000, 0x1000))
        p.run(TASK, stop={0xB290}, limit=2000)
        self.assertLess(p.trace.index(0x81D7), p.trace.index(0x812B))
        self.assertEqual((p.byte(POST), p.byte(0xA0), p.word(0x30)), (0, 0x60, 0x102))
        sample(p, 0x1000)
        p.run(0xB290, stop={0x80F8})
        self.assertIn(0x819D, p.trace)
        self.assertNotIn(0x8125, p.trace)
        self.assertEqual((p.word(0x90), p.byte(POST), p.word(0xA8), p.word(0xAC)), (0x102, 255, 0x1000, 0))

    def test_post_at_first_transfer_is_overwritten_then_cleared_before_last_slot(self):
        p = fresh(self.image)
        # Schedule just the cold transfer continuation in slot zero. Supply the
        # acknowledgement at $2142 and resume each block at its exit, omitting
        # opaque data, peer activity and transfer time.
        frames = []
        p._call_stack = lambda: frames
        p.put(0x32, 0x8246, 2)
        p.put(0x2142, 1)
        p.put(0xB4, 15)
        sample(p, 0)
        p.run(TASK, stop={0x83C5})
        self.assertEqual((p.byte(POST), p.byte(0x09CB), p.byte(0x09CF), p.m, p.ix), (255, 1, 1, 16, 16))
        s = sample(p, 0x1000)
        self.assertNotIn(0x7E202F, s.trace)
        self.assertIn(0x7E2034, s.trace)
        for _ in range(2):
            p.run(0x844E, stop={0x83C5})
            self.assertEqual((p.byte(POST), p.byte(2)), (255, 0xF9))
        p.run(0x844E, stop={0x80F8})
        self.assertIn(0x812B, p.trace)
        self.assertNotIn(0x8125, p.trace)
        self.assertEqual((p.byte(POST), p.byte(0x09CB), p.byte(0x09CF)), (0, 1, 2))
        self.assertEqual((p.word(0xA8), p.word(0xAC)), (0x1000, 0x1000))

    def test_high_nibbles_for_logo_but_start_edge_after_the_opening_handler(self):
        for button, held, edge in ((0x1000, 0x10, 0x10), (0x0800, 0, 8), (0x0010, 0x10, 0),
                                   (0x8000, 0x80, 0x80), (0x1001, 0, 0)):
            p = fresh(self.image)
            for first in (True, False):
                sample(p, button)
                self.assertEqual(p.byte(0xAD), edge if first else 0)
                p.put(0x1FAD, 0)
                p.run(0x8363)
                self.assertEqual(p.byte(0x1FAD), held)
                p.put(0x38, 0x200, 2)
                p.run(0x887D)
                accepted = first and button == 0x1000
                self.assertEqual(p.word(0x38), 2 if accepted else 0x200)


if __name__ == "__main__":
    unittest.main()
