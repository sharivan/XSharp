"""X2 $03:C796 on the foreground of every placed Tiranos."""

from copy import deepcopy
import csv
import hashlib
import os
from pathlib import Path
import struct
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
from native_placements import DIRECTORIES, decode_directory
from native_probe import M, X
from test_x2_bank01_pickups import foreground
from test_x2_boss_victory import clear_queues


ACTOR = 0x0D18
TRACES = Path(__file__).resolve().parents[2] / "docs/parity/native-code/x2/tiranos-patrol.csv"


def spawn(terrain, event, fraction=0):
    p = deepcopy(terrain)
    p.d = ACTOR
    for offset, value in ((0, 1), (7, fraction), (10, event.selector), (11, event.parameter)):
        p.put(ACTOR + offset, value)
    for address, value in ((ACTOR + 5, event.x), (ACTOR + 8, event.y), (0x9DD, 3400), (0x9E0, 1200)):
        p.put(address, value, 2)
    return p


def update(p):
    p.d = ACTOR
    p.p |= M | X
    clear_queues(p)
    # Save the previous integer position as the dispatcher does. Keep the
    # scroll following the actor so the 140 visits test terrain, not culling.
    for offset, saved, scroll, center in ((5, 0x22, 0x1E5D, 128), (8, 0x24, 0x1E60, 112)):
        value = p.word(ACTOR + offset)
        p.put(ACTOR + saved, value, 2)
        p.put(scroll, value - center, 2)
    p.run(0x03C796, limit=4000)


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class TiranosTerrain(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        image = load_game("X2")
        cls.events = decode_directory(image, DIRECTORIES["X2"])
        cls.terrains = {stage: foreground(image, stage) for stage in (8, 11)}

    def test_all_placements(self):
        receipts = []
        for stage, terrain in self.terrains.items():
            for event in self.events[stage][2]:
                if event.kind != 3 or event.selector != 0x3F:
                    continue
                p = spawn(terrain, event)
                digest = hashlib.sha256()
                landing = 0
                for visit in range(1, 141):
                    update(p)
                    outer, inner = p.byte(ACTOR + 1), p.byte(ACTOR + 2)
                    self.assertIn((outer, inner), ((0, 2), (2, 0), (2, 2)))
                    if outer == 2 and not landing:
                        landing = visit
                    phase = 0 if not outer else 1 + inner // 2
                    digest.update(struct.pack(
                        "<iiHHBBB", p.word(ACTOR + 5) * 256 + p.byte(ACTOR + 4),
                        p.word(ACTOR + 8) * 256 + p.byte(ACTOR + 7),
                        p.word(ACTOR + 26), -p.word(ACTOR + 28) & 65535,
                        phase, bool(p.byte(ACTOR + 17) & 64), p.byte(ACTOR + 23) & 127))
                receipts.append([f"{stage:02}", str(event.index), str(event.x), str(event.y),
                                 str(event.parameter), str(landing), digest.hexdigest()])
        with TRACES.open(encoding="ascii", newline="") as stream:
            self.assertEqual(list(csv.reader(stream))[1:], receipts)

    def test_slope_with_reused_fraction(self):
        for index, fraction, landing, x, y, sub in ((8, 128, 14, 496, 1891, 160), (18, 0, 8, 688, 1883, 128)):
            p = spawn(self.terrains[8], self.events[8][2][index], fraction)
            for _ in range(landing - 1):
                update(p)
                self.assertEqual(0, p.byte(ACTOR + 1))
            update(p)
            self.assertEqual((2, x, y, sub), (p.byte(ACTOR + 1), p.word(ACTOR + 5),
                                              p.word(ACTOR + 8), p.byte(ACTOR + 7)))

    def test_stop_and_fire_on_the_descent(self):
        p = spawn(self.terrains[8], self.events[8][2][18])
        for _ in range(70):
            update(p)
        self.assertEqual((727, 1893), (p.word(ACTOR + 5), p.word(ACTOR + 8)))
        p.put(0x9DD, 775, 2)
        p.put(0x9E0, 1893, 2)
        for state, vx, frame in ((0, 384, 1), (6, 0, 0), (6, 0, 11)):
            update(p)
            self.assertNotIn(0x08CD5E, p.trace)
            self.assertEqual((728, 0, 1893, 128, 4, state, vx, frame),
                             (p.word(ACTOR + 5), p.byte(ACTOR + 4), p.word(ACTOR + 8),
                              p.byte(ACTOR + 7), p.byte(ACTOR + 2), p.byte(ACTOR + 3),
                              p.word(ACTOR + 26), p.byte(ACTOR + 23) & 127))
        shots = []
        for visit in range(74, 131):
            update(p)
            if 0x03CA4B in p.trace:
                shots.append(visit)
            self.assertEqual((728, 1893, 128), (p.word(ACTOR + 5), p.word(ACTOR + 8), p.byte(ACTOR + 7)))
        self.assertEqual([94, 106, 118], shots)

    def test_returning_support_after_the_standing_drop_uses_lookahead(self):
        p = spawn(self.terrains[8], self.events[8][2][20])
        p.put(0x9DD, 744, 2)
        p.put(0x9E0, 1440, 2)
        update(p)
        update(p)
        # Temporarily move up two cells so the forward check reads air.
        p.put(ACTOR + 8, 1407, 2)
        update(p)
        update(p)
        self.assertEqual((10, 64), (p.byte(ACTOR + 3), p.byte(ACTOR + 7)))
        p.put(ACTOR + 8, 1439, 2)
        update(p)
        self.assertIn(0x08CDE7, p.trace)
        self.assertEqual((8, 1439, 128, 0), (p.byte(ACTOR + 3), p.word(ACTOR + 8),
                                            p.byte(ACTOR + 7), p.word(ACTOR + 28)))

    def test_the_first_round_copies_y_before_the_ramp_refresh(self):
        for full in (False, True):
            p = spawn(self.terrains[8], self.events[8][2][8], 128)
            if full:
                for slot in range(0x1318, 0x1518, 64):
                    p.put(slot, 1)
            for visit in range(1, 49):
                if visit == 26:
                    p.put(0x9DD, 432, 2)
                    p.put(0x9E0, 1894, 2)
                update(p)
                if visit >= 26:
                    self.assertEqual((478, 1895, 160), (p.word(ACTOR + 5), p.word(ACTOR + 8), p.byte(ACTOR + 7)))
            update(p)
            self.assertEqual(not full, 0x03CA76 in p.trace)
            self.assertEqual((1895 if full else 1896, 160, 6),
                             (p.word(ACTOR + 8), p.byte(ACTOR + 7), p.byte(ACTOR + 23) & 127))
            if not full:
                self.assertEqual((0x1C, 478, 1897), (p.byte(0x1322), p.word(0x131D), p.word(0x1320)))


if __name__ == "__main__":
    unittest.main()
