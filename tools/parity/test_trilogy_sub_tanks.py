"""Visit every sub-tank against its original static foreground and probe inclusive contact."""

from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import test_x1_bank81_effects as x1
from test_x2_bank01_pickups import setup, step, load_game, ITEM, foreground as fg2, placements
from test_x3_bank01_pickups import place, visit, foreground as fg3


# Stage, X, placed Y, first supported visit, supported integer Y, fraction, downward speed.
TANKS = {
    "X1": [(3, 2580, 880, 13, 887, 8, 550), (4, 2874, 630, 8, 631, 112, 275),
           (5, 1872, 648, 5, 647, 220, 110), (6, 1072, 920, 5, 919, 220, 110)],
    "X2": [(2, 2168, 575, 13, 583, 8, 550), (3, 1912, 1378, 11, 1383, 243, 440),
           (4, 56, 2098, 11, 2103, 243, 440), (5, 3274, 182, 8, 183, 112, 275)],
    "X3": [(2, 3952, 768, 13, 775, 8, 550), (5, 2944, 1912, 5, 1911, 220, 110),
           (7, 2272, 1080, 5, 1079, 220, 110), (8, 2256, 582, 8, 583, 112, 275)],
}
# Player slot, item slot, standing player descriptor and sub-tank descriptor.
SLOTS = {"X1": (x1.PLAYER, x1.ITEM, 0xA552, 0xD8BD),
         "X2": (0x09D8, ITEM, 0xA153, 0xE357), "X3": (0x09D8, ITEM, 0xB404, 0xD50B)}


def actors(game):
    image = load_game(game)
    directory = placements.decode_directory(image, placements.DIRECTORIES[game])
    for stage, (_, _, events) in enumerate(directory[:9]):
        for e in events:
            if e.kind != 0 or e.selector != 5:
                continue
            if game == "X1":
                p = x1.setup(x1.foreground(image, stage), 5, e.parameter, e.x, e.y)
            elif game == "X2":
                p = setup(fg2(image, stage), ITEM, 5, e.parameter, e.x, e.y)
            else:
                p = place(fg3(image, stage, stage), e)
            yield stage, e, p


def tick(p, game):
    {"X1": x1.step, "X2": step, "X3": visit}[game](p)


@unittest.skipUnless(all(os.getenv("XSHARP_TEST_ROM_" + g) for g in TANKS), "Requires all three local USA revisions")
class TrilogySubTanks(unittest.TestCase):
    def test_previous_contact_in_a_reused_slot(self):
        for game in TANKS:
            _, e, p = next(actors(game))
            item = SLOTS[game][1]
            for contact, fraction in ((4, 55), (8, 0)):
                with self.subTest(game=game, prior=contact):
                    q = deepcopy(p)
                    q.put(item + 43, contact)
                    for _ in range(3):
                        tick(q, game)
                    self.assertEqual((q.word(item + 8), q.byte(item + 7), q.byte(item + 14) >> 7),
                                     (e.y, fraction, int(contact == 4)))
                    tick(q, game)
                    self.assertEqual((q.byte(item + 7), q.word(item + 28)), (fraction + 55, 65536 - 55))

    def test_support_and_collection(self):
        for game, expected in TANKS.items():
            player, item, standing, descriptor = SLOTS[game]
            rows = []
            for stage, event, p in actors(game):
                with self.subTest(game=game, stage=stage):
                    for n in range(1, 65):
                        tick(p, game)
                        self.assertEqual(p.word(item + 32), descriptor)
                        self.assertEqual(p.byte(item + 14) >> 7, int(n != 2))
                        if p.byte(item + 2) == 4:
                            break
                    else:
                        self.fail("Sub-tank did not reach support")
                    y = p.word(item + 8)
                    rows.append((stage, event.x, event.y, n, y, p.byte(item + 7), -p.word(item + 28) & 65535))
                    for dx, dy in ((-13, 0), (13, 0), (0, -22), (0, 24),
                                   (-12, -21), (-12, 23), (12, -21), (12, 23)):
                        q = deepcopy(p)
                        q.put(player + 0x27, 16)
                        q.put(player + 0x20, standing, 2)
                        q.put(player + 5, event.x + dx, 2)
                        q.put(player + 8, y + dy, 2)
                        tick(q, game)
                        self.assertEqual(q.byte(item + 2), 6 if abs(dx) <= 12 and -21 <= dy <= 23 else 4)
                    # Contact was latched. Walk away before the claim.
                    q.put(player + 5, event.x - 40, 2)
                    tick(q, game)
                    self.assertEqual((q.byte(item + 3), q.byte(item + 39), q.byte(item + 14) >> 7), (2, 80, 0))
                    for _ in range(80):
                        tick(q, game)
                    self.assertEqual((q.byte(item + 3), q.byte(item + 39)), (4, 0))
                    if game != "X1":  # X1 release additionally queries a cartridge mirror.
                        tick(q, game)
                        self.assertEqual(q.byte(item + 1), 4)
                        tick(q, game)
                        self.assertEqual(q.byte(item), 0)
            self.assertEqual(rows, expected)
