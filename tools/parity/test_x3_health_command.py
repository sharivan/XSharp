"""Pinned CPU requests on a due field HP tick, with no consumer or playback."""
from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
from native_probe import C, N, V, Z, Probe


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires the X3 USA image")
class X3HealthCommandTests(unittest.TestCase):
    def test_d8ed_queue_publication_precedes_budget_on_a_due_award(self):
        image = load_game("X3")
        for hp in (8, 15, 16, 17, 0x88, 0x8F):
            for budget in (1, 2):
                with self.subTest(hp=hp, budget=budget):
                    p = Probe(image, d=0x1518, db=6, x=0x88, y=0x77, a=0xF100, p=V)
                    for a, v in ((0x09D3, 30), (0x09FF, hp), (0x1FD2, 16), (0x151B, 2),
                                 (0x153E, 1), (0x153F, budget)):
                        p.put(a, v)
                    clamped = (hp & 127) >= 15
                    expected = min(16, (hp & 127) + 1) | 128
                    before_command = deepcopy(p)
                    before_command.run(0x01D820, stop=(0x01802B,))
                    self.assertEqual(before_command.trace[-3:], [0x01D8EA, 0x01D8ED, 0x01D8EF])
                    self.assertEqual((before_command.pc, before_command.a, before_command.x,
                                      before_command.y, before_command.p & (C | N | V | Z)),
                                     (0x01802B, 0xF115, 2, 0x77, V | int(clamped)))
                    self.assertEqual((before_command.byte(0x09FF), before_command.byte(0x153F),
                                      before_command.byte(0x09D3)), (expected, budget, 30))
                    p.run(0x01D820)
                    writes = [(0x153E, 0), (0x153E, 4)]
                    if clamped:
                        writes.append((0x151B, 4))
                    writes.extend([(0x0609FF, expected), (0x0609C0, 0x15), (0x0609C1, 0), (0x0609D3, 0),
                                   (0x153F, budget - 1)])
                    if budget == 1:
                        writes.append((0x151B, 4))
                    self.assertEqual([(a, v) for a, v in p.writes if a >= 0x0200], writes)
                    self.assertEqual((p.m, p.ix, p.db, p.d, p.x, p.y), (8, 8, 6, 0x1518, 2, 0x77))
                    self.assertEqual(p.a, 0xF104 if budget == 1 else 0xF100)

    @unittest.skipUnless(all(os.environ.get("XSHARP_TEST_ROM_" + game) for game in ("X1", "X2")),
                         "Requires the X1 and X2 images for comparison")
    def test_all_three_titles_share_abort_before_countdown_and_last_pair_order(self):
        for game, entry, d, db, hp, cap, cursor, command, code in (
                ("X1", 0x82E566, 0x1628, 0x86, 0x0BCF, 0x1F9A, 0x0BA3, 0x0B72, 0x0C),
                ("X2", 0x01D62A, 0x1518, 6, 0x09FF, 0x1FD1, 0x09D3, 0x09A2, 0x15),
                ("X3", 0x01D8C7, 0x1518, 6, 0x09FF, 0x1FD2, 0x09D3, 0x09A2, 0x15)):
            image = load_game(game)
            for health in (0, 0x80, 15, 16):
                with self.subTest(game=game, health=health):
                    p = Probe(image, db=db, d=d, x=2, y=0x77)
                    for a, v in ((hp, health), (cap, 16), (d + 3, 2), (d + 38, 4), (d + 39, 2), (cursor, 30)):
                        p.put(a, v)
                    bank = db << 16
                    if not health & 127:
                        p.run(entry)
                        self.assertEqual(p.writes, [(d + 3, 4)])
                        self.assertEqual((p.byte(d + 38), p.byte(d + 39), p.byte(cursor)), (4, 2, 30))
                        continue
                    for remaining in (3, 2, 1):
                        p.run(entry)
                        self.assertEqual(p.writes, [(d + 38, remaining)])
                    p.run(entry)
                    self.assertEqual([(a, v) for a, v in p.writes if a >= 0x0200],
                                     [(d + 38, 0), (d + 38, 4), (d + 3, 4), (bank | hp, 0x90),
                                      (bank | (command + 30), code), (bank | (command + 31), 0),
                                      (bank | cursor, 0), (d + 39, 1)])


if __name__ == "__main__":
    unittest.main()
