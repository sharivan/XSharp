"""Two B72 routes from the ledge left of the gap to the inner corridor."""
import hashlib
import os
import struct
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_x2_snail_passage as passage


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Requires X2 USA")
class Passage(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.paths = passage.routes()

    def test_player_scroll_and_limits_through_the_approach(self):
        # Shared with X2SnailCliffTests. World includes the impact pulse.
        cliff = passage.cliff
        right = cliff.approach(cliff.position(cliff.settled(cliff.asm.load_game("X2"))))
        for jump, expected in (
            (0, "1DFD0D6C4E261EBE98A6E49C954D13CF7A7A20CAA4CEB23125447112D595D318"),
            (313, "2B1F121132D3A35BC317E6B713C3A0A0F53B69F9EF75BDEB5B6E77A053A959AA"),
            (296, "165C8F2F2EA01A66DA1FCAEBECE1B268E3A0BEDFA1E409CB0F7FFB9DE0BD47DC"),
        ):
            rows = [r for r, _ in self.paths[jump][:400]] if jump else right
            digest = hashlib.sha256()
            for r in rows:
                digest.update(struct.pack("<4H2B8HB", *r.world, *r.fractions, *r.effective, *r.requested, r.player[1]))
            self.assertEqual(digest.hexdigest().upper(), expected, jump)
        self.assertEqual(right[29].world[:2], (4986, 687))
        self.assertEqual(right[154].effective[:2], (4866, 4866))
        self.assertEqual(right[154].requested[:2], (5120, 5120))
        self.assertEqual(self.paths[296][266][0].fractions, (136, 248))
        self.assertEqual([r.player[1] for r, _ in self.paths[296][310:313]], [16, 14, 14])

    def test_stream_from_left_and_wait_for_the_real_block(self):
        common = self.paths[313][:295]
        self.assertEqual(common, self.paths[296][:295])
        self.assertEqual([i for i in range(1, 669) if passage.buttons(i, 313) != passage.buttons(i, 296)],
                         [*range(296, 313), *range(320, 337)])
        for i, (row, slots) in enumerate(common, 1):
            expected = [(0x1D18, 2, 8)]
            if i >= 26:
                expected.append((0x1D28, 0 if i == 26 else 2, 9))
            if 35 <= i <= 260:
                expected.append((0x1D38, 0 if i == 35 else 2, 13))
            self.assertEqual(slots, tuple(expected), i)
            self.assertEqual(row.block[0], int(i < 139))
            self.assertEqual(0x08DF87 in row.events, i in (87, 137))
            self.assertEqual(0xE12B in row.events, i in range(88, 115, 2) or i in range(138, 165, 2))
        self.assertEqual(common[38][0].block[1], 12)
        self.assertEqual(common[86][0].block[1], 2)
        self.assertEqual(common[136][0].block[1:], (8, 4896, 784))
        self.assertEqual(common[248][0].door, (1, 0))
        self.assertEqual(common[249][0].door, (1, 2))

    def test_adjacent_locks_tighten_reopen_and_tighten_again(self):
        for jump, path in self.paths.items():
            for i, (row, _) in enumerate(path[:400], 1):
                x, y, _, _ = row.world
                lower = 4864 <= x < 4992 and 704 <= y < 736
                upper = 4960 <= x < 5024 and 608 <= y < 704
                commands = [value for pc, address, value in row.stores
                            if pc == 0x02EB8F and address == 0x1E7E]
                self.assertEqual(commands, [1280] if lower else [512] if upper else [], (jump, i))
                self.assertEqual(row.player[1], 14 if jump == 296 and i >= 312 else 16)
            self.assertEqual(path[286][0].world, (4985, 703, 4857, 607))
            self.assertEqual(path[286][0].effective[3], 1280)
            self.assertEqual(path[287][0].effective[3], 604)
            self.assertEqual(path[288][0].world[3], 604)
            self.assertEqual(next(r.number for r, _ in path if r.world[3] == 512), 364 if jump == 313 else 335)
        late = self.paths[313]
        for i, top, effective, requested in ((304, 574, 572, 1280), (309, 587, 1280, 1280), (322, 593, 1280, 512)):
            r = late[i-1][0]
            self.assertEqual((r.world[3], r.effective[3], r.requested[3]), (top, effective, requested))
        self.assertTrue(all(r.requested[3] == 512 for r, _ in self.paths[296][286:]))

    def test_first_door_and_queued_checkpoint(self):
        for jump, path in self.paths.items():
            delay = 0 if jump == 313 else 4
            at = lambda i: path[i+delay-1][0]
            self.assertEqual(at(407).door, (255, 4))
            self.assertEqual(at(408).player[0], 0x18)
            self.assertEqual(at(459).door, (255, 6))
            self.assertLess(at(459).events.index(0x01E0C6), at(459).events.index(0xDDDE))
            self.assertEqual(at(459).effective[:2], (4866, 4866))
            self.assertEqual(at(460).world[2], 4866)
            self.assertEqual(at(460).player[0], 0x1C)
            self.assertLess(at(575).world[2], 5120)
            self.assertEqual(at(576).world[2], 5120)
            self.assertEqual(at(577).door, (255, 8))
            self.assertEqual(at(659).door, (0, 0))
            self.assertEqual(at(660).player[0], 4)
            for i in range(473, 659):
                self.assertEqual(path[i+delay-1][1][-1], (0x1D38, 0, 3))
            self.assertEqual(path[658+delay][1], ((0x1D38, 1, 3),))

    def test_complete_receipt(self):
        self.assertEqual(passage.render(self.paths), passage.REPORT.read_text(encoding="utf-8"))


if __name__ == "__main__":
    unittest.main()
