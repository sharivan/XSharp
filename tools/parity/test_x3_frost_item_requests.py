"""P02. Run the X3 HP transaction and the player request consumer in visit order."""
import csv
import os
import unittest

import annotated_routines as asm
from native_probe import Probe


# Contact sample, initial HP, player action and phase, pickup parameter.
CASES = ((349, 19, 0x14, 1, 2), (763, 21, 0x14, 1, 0), (3962, 17, 0x14, 1, 2),
         (4035, 19, 6, 2, 2), (4363, 21, 4, 2, 0))
TABLE = asm.ROOT / "docs/parity/x23-movies/health-recovery.csv"


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires the X3 USA image")
class FrostRequests(unittest.TestCase):
    def test_item_follows_the_player_and_releases_on_its_own_next_visit(self):
        image = asm.load_game("X3")
        with TABLE.open(newline="") as stream:
            expected = {int(row["frame"]): tuple(int(row[k]) for k in ("start", "hp", "capacity", "remaining", "gate"))
                        for row in csv.DictReader(stream)}
        seen = {}
        held = []
        for start, hp, action, phase, parameter in CASES:
            p = Probe(image, db=6, d=0x1518)
            for a, v in ((0x09FF, hp), (0x1FD2, 22), (0x09DA, action), (0x09DB, phase), (0x1518, 1),
                         (0x1519, 2), (0x151A, 6), (0x1522, 2), (0x1523, parameter)):
                p.put(a, v)
            # Contact has already dispatched the current player action. Each
            # subsequent request is consumed before that visit's item update.
            for delta in range(36):
                if delta:
                    p.d = 0x09D8
                    p.run(0x048213, stop=(0x04823F,))
                    if p.byte(0x09DA) == 0x18:
                        self.assertEqual(p.word(0x09DA), 0x18)
                        p.run(0x04823F, stop=(0x048244,))
                        self.assertIn(0x049364, p.trace)
                        held.append(start + delta)
                free = p.byte(0x1519) == 4
                if not free:
                    p.d = 0x1518
                    p.run(0x01D820)
                    self.assertEqual((p.m, p.ix, p.d, p.db), (8, 8, 0x1518, 6))
                seen[start + delta] = (start, p.byte(0x09FF) & 127, p.byte(0x1FD2),
                                       p.byte(0x153F), p.byte(0x1F25))
                if free:
                    # Stop before dispatch. The restored action can change the
                    # player again on this same visit.
                    self.assertEqual((p.byte(0x09DA), p.byte(0x09DB)), (action, phase if action == 0x14 else 0))
                    self.assertEqual((p.byte(0x0A7B), p.byte(0x0A7D) & 128), (0, 0))
                    break
                release = 0x04D130 in p.trace
                self.assertEqual([p.byte(a) for a in range(0x1F25, 0x1F2C)], [0 if release else 1] * 7)
                if release:
                    self.assertEqual((p.byte(0x1518), p.byte(0x1519), p.byte(0x1F4F)), (1, 4, 0))
                    self.assertEqual((p.byte(0x0A46), p.byte(0x0A7B)), (0, action | 128))
                    self.assertEqual(bool(p.byte(0x0A7D) & 128), action == 0x14)
                    self.assertEqual((p.byte(0x153E), p.byte(0x153F)), (4, 0 if parameter else 7))
                else:
                    self.assertEqual((p.byte(0x1518), p.byte(0x1519), p.byte(0x1F4F)), (0x81, 2, 0x7F))
                    self.assertEqual((p.byte(0x0A46), p.byte(0x0A7B)), (1, 0 if delta else 0x98))
                    self.assertEqual(p.byte(0x153E), 4 - delta % 4)
            else:
                self.fail(f"Item at {start} never released")
        self.assertEqual(seen, expected)
        self.assertEqual(len(held), 37)


if __name__ == "__main__":
    unittest.main()
