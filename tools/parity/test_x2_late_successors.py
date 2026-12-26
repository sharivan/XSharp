"""X2 USA late scene roles and a conditional projectile helper."""

import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game, read
from native_probe import C, N, V, Z, Probe


def span(cpu, start, size):
    return bytes(cpu.byte(start + i) for i in range(size))


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class X2LateSuccessors(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")

    def probe(self, d=0, **registers):
        return Probe(self.image, db=6, d=d, **registers)

    def test_candidate_has_no_bank_local_operand_or_direct_relative_caller(self):
        # The routine is entered explicitly. This absence check cannot rule
        # out dynamically assembled addresses or unreviewed alternate banks.
        bank = read(self.image, 0x2A8000, 32768)
        self.assertNotIn(bytes.fromhex("DA CF"), bank)
        for low in (0x2A, 0xAA):
            self.assertNotIn(bytes([0xDA, 0xCF, low]), self.image)
        rel = (0x10, 0x30, 0x50, 0x70, 0x80, 0x90, 0xB0, 0xD0, 0xF0, 0x82, 0x62)
        for i, op in enumerate(bank):
            if op in rel:
                end = i + (3 if op in (0x82, 0x62) else 2)
                if end <= len(bank):
                    delta = int.from_bytes(bank[i + 1:end], "little", signed=True)
                    self.assertNotEqual((0x8000 + end + delta) & 65535, 0xCFDA)

    def test_candidate_restores_status_and_writes_only_low_coordinates(self):
        for m in (8, 16):
            for ix in (8, 16):
                for status in (0, C | N | V | Z):
                    for full in (False, True):
                        d = 0x0D18
                        p = self.probe(d, m=m, ix=ix, p=status, a=0x3245)
                        p.put(d + 5, 0x1234, 2)
                        p.put(d + 8, 0x4567, 2)
                        p.put(d + 17, 0x42)
                        for slot in range(0x1318, 0x1518, 64):
                            if slot != 0x1358 or full:
                                p.put(slot, 0x0100, 2)
                        for i in range(2, 64):
                            p.put(0x1358 + i, 0xAA)
                        before = p.p
                        p.run(0x2ACFDA)
                        self.assertEqual((p.pc, p.p, p.m, p.ix, p.d, p.db, p.s), (0x2AD000, before, m, ix, d, 6, 0x1FF))
                        edits = [(a & 65535, v) for a, v in p.writes if 0x1318 <= a & 65535 < 0x1518]
                        self.assertEqual(edits, [] if full else [(0x1358, 1), (0x1362, 0x24), (0x1363, 0),
                                                                 (0x1369, 0x42), (0x135D, 0x34), (0x1360, 0x67)])
                        self.assertEqual((p.word(0x135D), p.word(0x1360)), (0xAAAA, 0xAAAA) if full else (0xAA34, 0xAA67))
                        if not full:
                            self.assertEqual(p.x, 0x58 if ix == 8 else 0x1358)

    def test_five_seven_two_roles_do_not_retire_at_the_same_signal(self):
        """Use the actual phase scheduler with just role zero and six admitted.

        After 517, supply extra actor visits to measure retirement latency
        independent of whether the next scene actually keeps either slot alive.
        """
        p = self.probe()
        p.put(0xD4, 1)
        p.run(0xA250, limit=1800)
        main, shake = 0x0D18, 0x0D98
        polls, bursts, commands = [], [], []
        for t in range(1, 538):
            if t <= 517:
                p.d = 0
                p.run(0xA250, stop={0xA2AC}, limit=2500)
            p.d = main
            p.run(0xD211, limit=2000)
            if 0x2FF97F in p.trace:
                polls.append(t)
            if 0x2FF933 in p.trace:
                bursts.append(t)
                self.assertEqual((p.byte(main + 0x33), span(p, 0xCA, 4)), (8, bytes([0xA0, 31, 31, 31])))
            if 0x2FF950 in p.trace:
                self.assertEqual((p.byte(main + 0x33), p.byte(0xCA)), (3, 0x23))
            if t == 38:
                self.assertEqual((p.byte(0x1F54), p.byte(main + 0x33)), (1, 120))
            if t == 158:
                self.assertEqual((p.word(main + 2), p.byte(main + 0x35)), (8, 3))
            if t == 517:
                self.assertEqual((p.word(0xD3), p.byte(0x1F54), p.word(main + 2), p.byte(main + 0x33)),
                                 (4, 255, 0x0608, 19))
            if t >= 59 and p.byte(shake):
                p.d = shake
                p.run(0xD211)
                if 0x08DFB2 in p.trace:
                    commands.append((t, p.byte(0x1E93)))
                    self.assertEqual((p.byte(0x1E8A), p.byte(0x1E8F), p.byte(0x1E91)), (60, 1, 1))
            if t in (517, 518, 535, 536, 537):
                self.assertEqual((p.word(main), p.word(shake)), (0x0201 if t < 536 else 0x0401 if t == 536 else 0,
                                                                  0x0401 if t == 517 else 0))
        self.assertEqual(polls, [284, 410, 536])
        self.assertEqual(bursts, [159, 171, 183, 285, 297, 309, 411, 423, 435])
        self.assertEqual(commands, [(60 + 61 * i, min(i + 1, 4)) for i in range(8)])

    def test_role_six_checks_exit_only_on_its_wait_path(self):
        p = self.probe(0x0D18)
        p.put(0x0D23, 6)
        p.put(0x1F54, 255)
        p.run(0x2FF887)
        p.run(0x2FF887)
        self.assertIn(0x08DFB2, p.trace)
        self.assertEqual((p.byte(0x0D19), p.byte(0x0D4B)), (2, 60))
        p.run(0x2FF887)
        self.assertEqual((p.byte(0x0D19), p.byte(0x0D4B)), (4, 60))

    def create_palettes(self):
        p = self.probe()
        p.put(0xD18, 0x0100, 2)
        p.put(0xD2, 0x0202, 2)
        p.put(0xD4, 0x0802, 2)
        p.put(0x1FAD, 3)
        p.put(0x1FB4, 5)
        p.put(0x09CC, 1)
        p.put(0x7FE20D, 0xE1)
        p.run(0xA250, stop={0xA3C2}, limit=1600)
        self.assertEqual((p.word(0xD62), p.word(0xDA2), p.trace.count(0xA6CF)), (0x086B, 0x0A6B, 2))
        return p

    def assert_copy(self, p, source, start, size):
        self.assertEqual(p.trace.count(0x2FFDB6), size // 2)
        indices = [a & 65535 for a, _ in p.writes if 0x0300 <= a & 65535 <= 0x03FF]
        self.assertEqual(indices, [start + i + j for i in range(size - 2, -1, -2) for j in range(2)])
        self.assertEqual(span(p, start, size), read(self.image, source, size))
        self.assertEqual((p.byte(0xA1), p.db, p.m, p.ix, p.y), (1, 6, 8, 8, 254))

    def test_role_eight_sweeps_three_groups_then_reverses_in_the_fourth(self):
        p = self.create_palettes()
        d = 0x0D58
        p.d = d
        targets = [(group, frame) for group in range(3) for frame in range(8)]
        targets += [(3, frame) for frame in (0, 1, 2, 3, 2, 1, 0, 0, 1, 2, 3)]
        first, idx = 2, 0
        for turn in range(1, 2501):
            p.put(0xA1, 0)
            previous = (p.byte(d + 53), p.byte(d + 54))
            p.run(0xD211)
            self.assertEqual(0x2FFD7A in p.trace, turn == first)
            if turn != first:
                self.assertEqual(p.byte(0xA1), 0)
                continue
            group, frame = targets[idx]
            self.assertEqual(previous, (group, frame))
            base = int.from_bytes(read(self.image, 0x06DCA8 + 2 * group, 2), "little")
            self.assert_copy(p, 0x050000 + base + 32 * frame, 0x0380, 32)
            delay = (79 if group < 2 or group == 2 and frame < 4 or group == 3 and frame == 0 else 15)
            self.assertEqual((p.byte(d + 51), p.x), (delay, 0x7E))
            first += delay
            idx += 1
            if idx == len(targets):
                break
        self.assertEqual(idx, len(targets))

    def test_shared_negative_retires_eight_while_ten_finishes_its_eight_copies(self):
        p = self.create_palettes()
        p.put(0x1F54, 255)
        d = 0x0D98
        for i in range(20):
            p.put(0x0340 + i, 0xAA)
        frames = []
        for turn in range(1, 557):
            if turn <= 3:
                p.d = 0x0D58
                p.run(0xD211)
                self.assertEqual(p.word(0x0D58), (0x0201, 0x0401, 0)[turn - 1])
                self.assertNotIn(0x2FFD7A, p.trace)
            p.d = d
            p.put(0xA1, 0)
            p.run(0xD211)
            if 0x2FFB24 in p.trace:
                self.assert_copy(p, 0x05FEB8 + 16 * len(frames), 0x0342, 16)
                self.assertEqual((p.x, p.byte(d + 51)), (0x40, 79))
                frames.append(turn)
            else:
                self.assertEqual(p.byte(0xA1), 0)
            if turn == 555:
                self.assertEqual((p.byte(d + 1), p.byte(d + 54)), (4, 8))
        self.assertEqual(frames, [2 + 79 * i for i in range(8)])
        self.assertEqual((p.word(d), p.word(0x0340), p.word(0x0352)), (0, 0xAAAA, 0xAAAA))
