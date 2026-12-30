"""X2 USA final room. Exercise both attack entries with fixed device reads."""

import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game, read
from test_x2_room_effects import VIRUS, replacement, virus_visit


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class X2Bank2AVirusCombat(unittest.TestCase):
    def test_hidden_health_row(self):
        image = load_game("X2")
        offset = int.from_bytes(read(image, 0x06F3A4 + 28 * 2, 2), "little")
        row = read(image, 0x06F3A4 + offset, 38)
        self.assertEqual({i: v for i, v in enumerate(row) if v != 128},
                         {2: 1, 3: 1, 4: 2, 12: 2, 21: 1, 29: 1, 36: 7, 37: 127})

    def test_warp_uses_new_button_words_not_hit_immunity(self):
        p = replacement(load_game("X2"))
        d = VIRUS
        p.put(0x09DD, 3632, 2)
        p.put(0x09E0, 3502, 2)
        for visit in range(1, 428):
            virus_visit(p, visit)
        p.put(d + 39, 8)
        p.put(0x09D6, 1, 2)  # choose the player on the first warp
        for t in range(428, 682):
            edge = t >= 621 and t % 2
            p.put(0x0A12, 0x0301 if edge else 0, 2)
            if t >= 532:
                p.put(0x09DD, 3632 + t % 11, 2)
            virus_visit(p, t)
            self.assertEqual(0x00851E in p.trace, t in (429, 511, 681))
            if t == 448:
                self.assertEqual((p.byte(d + 59), p.byte(0x883)), (0, 1))
            if 530 <= t < 679:
                self.assertEqual(p.byte(d + 2), 14)
            if 531 <= t <= 679:
                self.assertEqual(p.byte(0x894), 30 - max(0, (t - 619) // 2))
                self.assertEqual(p.byte(d + 61), (t - 531) * 3 & 255)
            if 532 <= t <= 679:
                self.assertEqual(p.word(d + 5), p.word(0x09DD))
            if t == 679:
                self.assertEqual(p.word(d + 2), 2)

    def test_first_alternate_is_a_column_then_two_projectiles(self):
        image = load_game("X2")
        p = replacement(image)
        d = VIRUS
        p.put(0x09DD, 3632, 2)
        p.put(0x09E0, 3502, 2)
        # The Cx4 read ports are all zero. A one-visit chase runs in
        # place. This isolates the post-move rotations from its trajectory.
        before, transitions, calls = None, [], []
        for visit in range(1, 730):
            virus_visit(p, visit)
            state = p.byte(d + 2), p.byte(d + 3)
            if visit >= 427 and state != before:
                transitions.append((visit, *state))
            before = state
            if 0x2ADB33 in p.trace or 0x2ADBEA in p.trace:
                calls.append((visit, p.trace.count(0x2ADB33), p.trace.count(0x2ADBEA)))
                self.assertEqual(p.byte(0x0898), 247)
            if visit == 468:
                self.assertEqual((p.word(0x0892), p.byte(0x1318 + 10), p.byte(d + 57)), (0x1318, 0x2D, 105))
            if 469 <= visit <= 573:
                i = visit - 469
                self.assertEqual(0x2AD595 in p.trace, i % 9 == 0)
                self.assertEqual(0x08E0F0 in p.trace, i % 8 == 0)
                self.assertEqual(p.trace.count(0x00851E), int(i % 9 == 0) + int(i % 8 == 0))
                self.assertEqual(p.byte(0xCB), 16 - abs((visit & 15) - 8))
                if i % 8 == 0:
                    slot = 0x1818 + (i // 8) * 32
                    self.assertEqual((p.word(slot + 10), p.word(slot + 5), p.word(slot + 8)),
                                     (0x0502, 0x0E00 | ((p.byte(d + 5) - 16) & 255), 3520))
            if visit == 627:
                self.assertEqual([p.word(slot + 51) for slot in (0x1318, 0x1358)], [32, 480])
        self.assertEqual(calls, [(468, 1, 0), (627, 0, 2)])
        self.assertEqual(transitions, [
            (427, 2, 0), (428, 4, 0), (429, 4, 2), (430, 4, 4), (431, 8, 0), (432, 12, 0),
            (433, 12, 2), (441, 12, 4), (442, 12, 6), (443, 12, 8), (451, 12, 10),
            (459, 12, 12), (468, 12, 14), (573, 12, 16), (582, 2, 0), (583, 4, 0),
            (584, 4, 2), (585, 4, 4), (586, 8, 0), (587, 10, 0), (588, 10, 2),
            (616, 10, 4), (617, 10, 6), (626, 10, 8), (627, 10, 10), (666, 10, 12), (729, 2, 0),
        ])


if __name__ == "__main__":
    unittest.main()
