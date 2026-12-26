"""Follow the final X3 title visit with real scheduler, actor scan and fade code.

Supply an empty world and the mode fields at the start of phase six.
Only the reset context, blank external devices and cooperative grants
come from the entry fixture. The supplied task words are sentinels.
"""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from test_x3_attract_entry import Opening, asm


class Fading(Opening):
    def __init__(self, image):
        super().__init__(image)
        self.grants = []
        self.clock = []

    def byte(self, address):
        if self.pc == 0x8106 and address & 65535 == 0x09CE and self.isolated is None:
            self.grants.append(tuple(super(Fading, self).byte(a)
                                     for a in (0x30, 0xB4, 0x39, 0x3A, 0x3B, 0x09CC, 0x7F8400)))
        return super().byte(address)

    def _write(self, address, value, bits):
        if address == 0x609CC:
            self.clock.append((self.trace[-1], value & 255))
        super()._write(address, value, bits)


def exit_path(image, *, state=4, done=0, clock=198, brightness=15, meter=0, player_phase=2,
              tanks=0, identity=2, grant=0xAF):
    p = Fading(image)
    for a, v in ((0x3A, 2), (0x3B, 6), (0x7F8400, state), (0x09FF, 28), (0x09CC, clock),
                 (0x1F1C, done), (0x1FB2, grant), (0x1F22, meter), (0x1FD2, 28), (0xB4, brightness), (0x60, 2),
                 (0x61, 5), (0x70, 1), (0x71, 7), (0x09D9, player_phase), (0x09DA, 0x18), (0x09E7, 6),
                 (0x1F23, 4), (0x1FD4, tanks), (0x1FFF, identity)):
        p.put(a, v)
    p.put(0x09D6, 0xE80A, 2)
    p.run(0x8864, stop=(0x8869,), limit=20000, hooks=p.hooks)
    return p


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires the X3 USA image")
class TitleExit(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X3")

    def test_final_dispatch_counts_twice_and_fades_to_blank_with_original_delays(self):
        p = exit_path(self.image)
        self.assertEqual(p.clock, [(0x8DE1, 199), (0xD970, 200)])
        self.assertEqual(p.grants, [(2, (29-k)//2, 0, 0, 0, 200, 4) for k in range(30)] +
                         [(2, 128, 0, 0, 0, 200, 4)])
        self.assertEqual((p.word(0x9D6), p.byte(0x9FF), p.byte(0x1FB2)), (0xE80A, 28, 0xAE))
        self.assertNotIn(0x04DBC1, p.trace)
        self.assertIn(0x039077, p.trace)
        self.assertEqual((p.byte(0x1FD2), p.byte(0x1FFF)), (28, 2))
        self.assertEqual((p.word(0x60), p.word(0x70), p.byte(0x3C)), (0, 0, 0))
        self.assertEqual((p.pc, p.m, p.ix, p.s, p.db, p.d), (0x8869, 8, 8, 0x13F, 6, 0))
        self.assertEqual([p.trace.count(k) for k in (0x0588B2, 0x8DF5, 0x8DFA, 0x81B9, 0x865A, 0x8662)],
                         [0, 0, 1, 2, 15, 1])

    def test_uninitialized_meter_would_mask_the_player_boundary(self):
        # An uninitialized player takes the stage-start population count.
        # Mode two conceals the clamp even when the computed limit falls.
        p = exit_path(self.image, player_phase=0)
        self.assertIn(0x0480C5, p.trace)
        self.assertIn(0x04DBC1, p.trace)
        self.assertEqual((p.byte(0x1FD2), p.byte(0x9FF)), (16, 16))
        q = exit_path(self.image, player_phase=0, meter=2)
        self.assertEqual((q.byte(0x1FD2), q.byte(0x9FF)), (16, 28))
        self.assertNotIn(0x039077, q.trace)
        for bits, expected in ((1, 18), (0x7E, 28), (255, 32)):
            r = exit_path(self.image, player_phase=0, tanks=bits)
            self.assertEqual((r.byte(0x1FD2), r.byte(0x9FF)), (expected, min(28, expected)))
        self.assertIn(0x039011, p.trace)
        self.assertIn(0x039077, p.trace)
        self.assertEqual(p.clock, [(0x8DE1, 199), (0xD970, 200)])

    def test_completion_flag_only_decides_while_the_reader_has_not_stopped(self):
        for state, done, clock, level in ((2, 0, 255, 0), (2, 1, 254, 1), (4, 1, 0, 0), (4, 0, 1, 2)):
            p = exit_path(self.image, state=state, done=done, clock=clock, brightness=level)
            self.assertEqual(p.clock, [(0x8DE1, (clock+1)&255), (0xD970, (clock+2)&255)])
            self.assertEqual(0x8DF5 in p.trace, state != 4)
            leave = state == 4 or bool(done)
            self.assertEqual(0x8DFA in p.trace, leave)
            self.assertEqual(p.byte(0x3B), 0 if leave else 6)
            self.assertEqual((p.word(0x60), p.word(0x70)), (0, 0) if leave else (0x0502, 0x0701))
            self.assertEqual(p.byte(0x1FB2), 0xAE if leave else 0xAF)
            self.assertEqual(len(p.grants), 2*level+1 if leave else 0)


if __name__ == "__main__":
    unittest.main()
