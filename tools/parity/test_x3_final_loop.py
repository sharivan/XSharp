"""X3 USA, the direct call to the shared $07:FBDB service at the end of mode six.

Supply the handoff to the local state machine and run the actual scheduler.
The request counts below are grants under test_x3_gauntlet_rooms assumptions,
not emulated frames. The separate type-three experiment forces an actor.
"""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
from native_probe import Probe, Z
from test_x3_gauntlet_history import Staging


STEPS = (0, 32, 64, 96, 64, 32, 0)


class LastLoop(Staging):
    def __init__(self, image):
        super().__init__(image)
        self.checkpoint = 0
        # Supply the mode, phase, flags and counters at the end of test_x3_final_slots.
        # This is an isolated scene entry. No previously loaded buffers are needed.
        for a, v in ((0x09CB, (6891 + 8756) & 255), (0x1FB5, 4), (0x1FB3, 2), (0x1FD3, 1),
                     (0x1FD2, 32), (0x1FB2, 1), (0x1F36, 255), (0x1F18, 36), (0x30, 1),
                     (0xD0, 2), (0xD1, 6), (0xD2, 2), (0xD3, 4), (0xDF, 122), (0xE1, 34),
                     (0xDA, 116), (0xDC, 108)):
            self.put(a, v)
        self.put(0x32, 0x9987, 2)
        self.outer, self.palettes, self.requests, self.transfers_out = [], [], [], []
        self.visits, self.commands, self.after, self.idle = [], [], [], []

    def __contains__(self, pc):
        if pc == 0x00B071:
            self.outer.append((self.grants, self.byte(0xD4), self.byte(0xE0)))
        elif pc == 0x01805B:
            self.palettes.append((self.grants, self.y))
        elif pc == 0x008691:
            self.requests.append((self.grants, self.a & 255))
        elif pc == 0x07FBDB:
            self.visits.append((self.grants, self.d, self.db, self.m, self.ix))
        elif pc == 0x07FC06:
            self.transfers_out.append((self.grants, self.byte(0x1F55), self.y - 32))
        elif pc == 0x01802B:
            self.commands.append((self.grants, self.a & 255))
        elif pc in (0x00FD1A, 0x80FD1A):
            raise ValueError("Unexpected actor bridge on the direct path")
        elif pc == 0x00B0DD:
            self.after.append((self.grants, self.byte(0xD5), self.byte(0xA5), self.byte(0x09CC)))
            if self.byte(0xD5) == 8:
                self.idle.append((self.grants, self.word(0x1F55)))
                if len(self.idle) == 4:
                    return True
        return super().__contains__(pc)


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires X3 USA")
class X3FinalLoopTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X3")

    def test_suspended_setup_installs_the_base_row_and_the_four_sources(self):
        p = Probe(self.image, db=6)
        p.run(0x00B094, stop=(0x00B0A6,), limit=2000)
        self.assertEqual((p.pc, p.m, p.ix, p.d, p.db, p.byte(0xA1)), (0x00B0A6, 8, 8, 0, 6, 1))
        self.assertEqual((p.trace.count(0x01805B), p.trace.count(0x0180A2)), (3, 128))
        self.assertEqual([p.word(0x068180 + i) for i in (0x5E, 0x12, 0xD0)], [0x8464, 0x83BB, 0x8551])
        changes = [a for a, _ in p.writes if 0x060300 <= a < 0x060500]
        expected = []
        for dest, src, length in ((0x0340, 0x0CB360, 32), (0x0360, 0x0CB360, 128),
                                  (0x0300, 0x0CB2C0, 64), (0x0420, 0x0CB580, 32)):
            self.assertTrue(all(p.byte(dest + i) == p.byte(src + i) for i in range(length)))
            expected.extend(0x060000 + dest + i for i in range(length))
        self.assertEqual(changes, expected)

    def test_scheduler_holds_offset_eight_after_the_seventh_copy(self):
        p = LastLoop(self.image)
        p._grants(130000)
        self.assertEqual((p.grants, p.pc, p.d, p.m, p.ix), (155, 0x00B0DD, 0, 8, 8))
        self.assertEqual(p.outer, [(1, 0, 0)] + [(37 + i, 2, 14 - i) for i in range(14)] + [(51, 4, 0)])
        self.assertEqual(p.palettes, [(2, 0x12), (6, 0x5E), (6, 0x12), (6, 0xD0)])
        self.assertEqual(p.requests, [(51, 0x48), (52, 0x49), (53, 0x4A)])
        self.assertEqual(p.after[:3], [(51, 2, 44, 1), (52, 4, 28, 2), (53, 6, 84, 3)])
        self.assertEqual(p.after[3:], [(g, 6 if g < 152 else 8, 0, g - 50) for g in range(54, 156)])
        self.assertEqual(p.visits, [(g, 0, 6, 8, 8) for g in range(54, 153)])
        self.assertEqual(p.transfers_out, [(128 + 4 * i, i, delta) for i, delta in enumerate(STEPS)])
        self.assertEqual(p.commands, [(128, 0x1D)])
        self.assertEqual(p.idle, [(g, 0x0407) for g in range(152, 156)])

    def test_first_step_still_requests_a_full_transfer_and_clears_the_partial_request(self):
        p = Staging(self.image)
        p.put(0x1F56, 1)
        p.put(0xA2, 1)
        p.run(0x07FBDB)
        self.assertEqual((p.ix, p.m, p.d, p.db, p.a & 255, bool(p.p & Z)), (8, 8, 0, 6, 0, True))
        self.assertEqual((p.word(0x1F55), p.word(0xA1), p.word(0x09A2)), (0x0401, 0x0101, 0x001D))
        self.assertEqual(p.trace.count(0x07FBFC), 32)
        self.assertTrue(all(p.byte(0x0340 + i) == p.byte(0x0CB360 + i) for i in range(32)))
        nmi = p.nmi
        nmi.run(0x7E2043, stop=(0x7E209A,))
        self.assertEqual((nmi.ix, nmi.m, p.word(0xA1)), (16, 8, 0))
        self.assertEqual(nmi.writes[-9:], [(0x2121, 0), (0x4301, 0x22), (0x4302, 0), (0x4303, 3),
                                            (0x4305, 0), (0x4306, 2), (0x420B, 1), (0xA1, 0), (0xA2, 0)])

    def test_zero_wraps_and_completion_is_equality_only(self):
        p = Probe(self.image, db=6)
        for start in (0, 1, 2, 255):
            p.put(0x1F56, start)
            p.put(0x1F55, 6)
            p.put(0xA1, 0)
            p.run(0x07FBDB)
            self.assertEqual((p.a & 255, bool(p.p & Z), p.byte(0xA1)), (int(start == 1), start != 1, int(start == 1)))
            self.assertEqual((p.byte(0x1F55), p.byte(0x1F56)), (7, 4) if start == 1 else (6, (start - 1) & 255))
        # Synthetic continuation while no table access can occur.
        p.put(0x1F55, 7)
        p.put(0x1F56, 4)
        p.run(0x07FBDB)
        self.assertEqual((p.a & 255, p.word(0x1F55)), (0, 0x0307))
        self.assertNotIn(0x07FBF5, p.trace)

    def test_forced_actor_bridge_uses_actor_scratch_but_the_same_global_step(self):
        p = Probe(self.image, db=6, d=0x0D18)
        p.put(p.d, 0x0101, 2)
        p.put(p.d + 10, 0x6B)
        p.put(0x1F56, 1)
        p.put(0x10, 0xAABBCC, 3)
        p.run(0x80DD10)
        self.assertEqual((p.pc, p.d, p.db, p.m, p.ix), (0x80FD1E, 0x0D18, 6, 8, 8))
        self.assertIn(0x80FD1A, p.trace)
        self.assertEqual((p.word(p.d + 16), p.byte(p.d + 18)), (0xB360, 12))
        self.assertEqual((p.word(0x10), p.byte(0x12)), (0xBBCC, 0xAA))
        self.assertEqual((p.word(p.d), p.word(0x1F55), p.byte(0xA1)), (0x0101, 0x0401, 1))


if __name__ == "__main__":
    unittest.main()
