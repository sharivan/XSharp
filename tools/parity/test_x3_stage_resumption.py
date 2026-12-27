"""Clock the optional X3 stage acquisition task through a skip.

Pass --complete to let stage 06 return under the same uninterrupted task
scheduler, pulsing the skip button during a suspension and in state 0E.
Supply entry state, input and grants. Use the RAM and output assumptions
of test_x3_gauntlet_rooms. The only recorded values are control state,
addresses and counts. No frame timing or presentation data is modeled.
"""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
from native_probe import C, N, V, Z, Probe
from test_x3_gauntlet_history import Staging


COMPLETE = __name__ == "__main__" and "--complete" in sys.argv
if COMPLETE:
    sys.argv.remove("--complete")
SLOTS = (2, 7, 6, 1, 3, 4, 8, 5)
SCRIPT = 0x0D18


class Acquisition(Staging):
    """Use the completion dispatcher and real object task. No routine hooks."""

    def __init__(self, image, stage, pulses=(), armor=0):
        super().__init__(image)
        self.checkpoint = 0
        self.pulses = dict(pulses)
        self.outer = []
        self.scans = []
        self.states = []
        self.auxiliary = []
        self.copy = []
        self.returns = []
        self.wait = []
        self.controls = []
        self.samples = []
        self.yields = []
        self.launches = []
        for a, v in ((0x1FAE, stage), (0x1FD2, 32), (0x1FD1, armor), (0x1FB2, 1),
                     (0xD0, 2), (0xD1, 4), (0xD2, 10), (0xB4, 15), (0x30, 1), (0x7EFFC2, 32)):
            self.put(a, v)
        self.put(0x7EFFC0, 0x8040, 2)
        self.put(0x32, 0x9987, 2)
        self.slot = 0x1FBA + 2 * SLOTS[stage - 1]
        self.put(self.slot, 0x5C)
        self.weapon = []

    def _write(self, addr, value, bits):
        if (getattr(self, "running", False) and addr >> 16 != 0x7F
                and addr & 0xFFFF in (self.slot, self.slot - 1)):
            self.weapon.append((self.grants, self.trace[-1], bits, addr & 65535, value & ((1 << bits) - 1)))
        super()._write(addr, value, bits)

    def __contains__(self, pc):
        if pc == 0x009DD5:
            return True
        if pc == 0x00998C:
            self.returns.append((self.grants, self.byte(0xD3), self.byte(0xD6)))
        elif pc == 0x00A5C5:
            state = self.word(SCRIPT + 1)
            if not self.states or self.states[-1][-1] != state:
                self.states.append((self.grants, len(self.outer), state))
            self.outer.append(self.grants)
        elif pc == 0x00A5D4:
            self.samples.append(self.grants)
        elif pc == 0x00A5EA:
            self.scans.append(self.grants)
        elif pc == 0x00A699:
            self.copy.append((self.grants, self.a, self.x, self.y, self.db, self.m, self.ix))
        elif pc == 0x00A6B3:
            self.wait.append((self.grants, self.word(0x40)))
        elif pc == 0x00B1E0:
            self.starts.append((self.grants, self.d, self.byte(0x1FAE), self.byte(0x1F18)))
        elif pc == 0x00B47A:
            self.auxiliary.append((self.grants, self.y))
        elif pc == 0x00AA6B:
            self.yields.append((self.grants, self.d, self.m, self.ix))
        elif pc == 0x00A938:
            self.launches.append(self.grants)
        elif pc in (0x009DBF, 0x009DC5, 0x009DD2, 0x00A646, 0x00A6B8, 0x00A6EA,
                    0x00A74A, 0x00A7B7, 0x00A877, 0x00AA42, 0x00AA6A):
            self.controls.append((self.grants, pc, self.d, self.db, self.m, self.ix))
        return super().__contains__(pc)

    def drain(self):
        super().drain()
        # Reload grants one scheduler visit immediately after each drain.
        self.put(0xA9, self.pulses.get(self.grants + 1, 0))

    def follow(self):
        self._grants(2400000)
        expected = {0: [(("RTS", 0x013D), 0x00998C)]}
        if {s: f for s, f in self.calls.frames.items() if f} != expected or self.pc != 0x009DD5:
            raise ValueError("Expected the common post-acquisition reset with only the main call pending")
        return self

@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires X3 USA")
class X3AcquisitionTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X3")

    def test_completion_entry_and_late_skip(self):
        # A pulse on setup cannot skip. The first sampled input lacks a $D0 bit.
        p = Acquisition(self.image, 8, {95: 0xD0, 116: 0x20, 117: 0x40}, 15).follow()
        self.assertEqual(p.returns, [(i, 2, 61 - i) for i in range(1, 61)])
        self.assertEqual(p.controls, [
            (61, 0x009DBF, 0, 6, 8, 8), (92, 0x009DC5, 0, 6, 8, 8),
            (95, 0x009DD2, 0, 6, 8, 8), (100, 0x00A646, 0, 6, 8, 8),
            (115, 0x00A6B8, 0, 6, 8, 8), (115, 0x00A6EA, SCRIPT, 6, 8, 8),
            (117, 0x00AA42, SCRIPT, 6, 8, 8), (118, 0x00AA6A, SCRIPT, 6, 8, 8)])
        self.assertEqual(p.auxiliary, [(93, 32), (96, 32), (98, 52), (100, 48), (102, 88)])
        self.assertEqual(p.copy, [(104, 31 - i, 0xAAC0 + i, 0x320 + i, 0 if i else 6, 16, 16)
                                  for i in range(32)])
        self.assertEqual(p.starts, [(104, 0, 16, 0)])
        self.assertEqual(p.wait, [(i, 0x0102) for i in range(105, 115)] + [(115, 0)])
        self.assertEqual(p.outer, [95, 116, 117])
        self.assertEqual(p.samples, [116, 117])
        self.assertEqual(p.scans, [115, 116])
        self.assertEqual(p.yields, [(115, 0, 8, 8), (116, 0, 8, 8)])
        self.assertEqual(p.weapon, [])
        self.assertEqual((p.grants, p.d, p.db, p.m, p.ix, p.byte(0x1FAE), p.byte(p.slot)),
                         (118, 0, 6, 8, 8, 8, 0x5C))

    def test_gate_reads_only_three_edge_bits_and_honors_protected_states(self):
        for phase in range(0, 18, 2):
            for buttons in (0, 1, 0x10, 0x20, 0x2F, 0x40, 0x80, 0xFF):
                p = Probe(self.image, db=6)
                p.put(0xA8, buttons << 8 | 0xFF, 2)
                p.put(SCRIPT + 1, phase)
                p.run(0x00A5C5, stop=(0x00A5E1,))
                read = phase not in (0, 14)
                target = 16 if read and buttons & 0xD0 else phase
                self.assertEqual((0x00A5D4 in p.trace, p.x, p.byte(SCRIPT + 1), p.d),
                                 (read, target, target, SCRIPT))

    def test_eight_slot_indices_and_the_ignored_armor_checks(self):
        # Separate the pre-worker and post-worker entries. Supply two tags for
        # the WRAM inputs. Test state dispatch without the later actor scans.
        for stage, slot in enumerate(SLOTS, 1):
            for armor in (0, 15):
                with self.subTest(stage=stage, armor=armor):
                    p = Probe(self.image, db=6)
                    p.put(0x1FAE, stage | 0xA500, 2)
                    p.put(0x1FD1, armor)
                    p.run(0x00A65B, stop=(0x00A6AD,), limit=5000)
                    self.assertEqual((p.d, p.db, p.m, p.ix, p.word(0x1FAE), p.byte(SCRIPT + 55)),
                                     (0, 6, 8, 8, 0xA510, stage))
                    self.assertEqual(p.byte(0x069C6D + stage), 2 * slot - 2)
                    self.assertEqual(p.trace.count(0x00A699), 32)
                    self.assertTrue(all(p.byte(0x0320 + i) == p.byte(0x0CAA20 + 32 * slot + i)
                                        for i in range(32)))
                    p.put(0x7F83A1, 0xAC)
                    p.put(0x7F82A1, 0xC7)
                    p.run(0x00A6CD)
                    self.assertEqual((p.d, p.db, p.m, p.ix, p.pc, p.p & (N | Z)), (SCRIPT, 6, 8, 8, 0x00A734, 0))
                    self.assertEqual([v for a, v in p.writes if a == SCRIPT + 0x36], [0, 1, 2, 3, 4, 0])
                    self.assertEqual((p.byte(SCRIPT + 17), p.byte(SCRIPT + 24)), (0xAC, 0xC7))
                    self.assertEqual((p.word(SCRIPT + 5), p.word(SCRIPT + 8), p.word(0xB7), p.word(0xB9)),
                                     (128, 128, 256, 256))
                    self.assertEqual((p.trace.count(0x00A70B), p.trace.count(0x00A70D)), (4, 4))
                    self.assertEqual(p.word(SCRIPT + 1), 2)
                    for t in range(1, 85):
                        p.run(0x00A5C5, stop=(0x00A5E4,))
                        self.assertNotIn(0x00A7B7, p.trace)
                        if t <= 16:
                            self.assertEqual((p.byte(0xB4), p.byte(SCRIPT + 54)), (t - 1, t))
                        elif t == 17:
                            self.assertIn(0x00A74A, p.trace)
                            self.assertEqual(p.x, (p.word(0x068952 + 2 * (stage - 1)) + 12) & 255)
                            self.assertEqual([(a, v) for a, v in p.writes if a in (0x062126, 0x062127)],
                                             [(0x062126, 0), (0x062127, 255)])
                            self.assertEqual(p.word(SCRIPT + 1), 4)
                        elif t == 18:
                            self.assertEqual((p.byte(SCRIPT + 54), p.word(SCRIPT + 1)), (31, 6))
                        elif 19 <= t <= 50:
                            self.assertTrue(all(p.byte(a) == 50 - t for a in (0xCB, 0xCC, 0xCD)))
                            self.assertEqual((p.byte(SCRIPT + 54), bool(p.p & N)), ((49 - t) & 255, t == 50))
                        elif t == 51:
                            self.assertEqual((p.byte(SCRIPT + 53), p.word(SCRIPT + 1)), (30, 8))
                        elif t == 53:
                            self.assertIn(0x00A882 if armor else 0x00A87E, p.trace)
                            self.assertEqual(p.word(SCRIPT + 1), 0x020A)
                        elif 54 <= t < 84:
                            self.assertEqual((p.byte(SCRIPT + 53), p.word(SCRIPT + 1)), (84 - t, 0x040A))
                    self.assertEqual((p.word(SCRIPT + 1), p.byte(SCRIPT + 53), p.word(SCRIPT + 8)), (12, 0, 128))

    if COMPLETE:
        def test_unskipped_stage_six_and_ineligible_pulses(self):
            p = Acquisition(self.image, 6, {95: 0xD0, 673: 0xD0, 1167: 0xD0}).follow()
            self.assertEqual(p.grants, 1262)
            self.assertEqual(p.states, [
                (95, 0, 0), (116, 1, 2), (133, 18, 4), (134, 19, 6), (167, 52, 8), (168, 53, 10),
                (169, 54, 0x020A), (170, 55, 0x040A), (200, 85, 12), (201, 86, 0x020C),
                (234, 119, 0x040C), (298, 183, 0x060C), (731, 550, 0x080C), (753, 572, 0x0A0C),
                (813, 632, 0x0C0C), (900, 719, 0x0A0C), (960, 779, 0x0C0C), (1047, 866, 0x0E0C),
                (1167, 986, 14), (1231, 1050, 16)])
            self.assertEqual(p.launches, list(range(330, 665)))
            self.assertEqual(p.samples, [*range(116, 665), *range(731, 1167), 1231])
            self.assertEqual(p.scans, [*range(115, 664), *range(730, 1231)])
            self.assertEqual([row for row in p.yields if row[1]],
                             [(i, SCRIPT, 16 if i < 728 else 8, 8) for i in range(664, 730)])
            self.assertEqual(p.weapon, [(729, 0x00AABA, 8, 0x1FC2, 255),
                                        (812, 0x04A593, 16, 0x1FC1, 0xFE00),
                                        (959, 0x04A593, 16, 0x1FC1, 0xFD00)])
            self.assertEqual((p.byte(0x1FAE), p.word(0xB7), p.word(0xB9), p.word(0x1FC1)),
                             (6, 0xFF00, 0xFF04, 0xFD00))


if __name__ == "__main__":
    unittest.main()
