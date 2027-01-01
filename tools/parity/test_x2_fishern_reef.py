"""B453. Bubble Crab event $19 on the reef, including a return to the wall."""
import csv
import hashlib
import os
from pathlib import Path
import struct
import unittest

from test_x2_beetron_walls import cross, foreground, fork, layouts, load_game, origin, place, placements
from test_x2_morgun_path import ACTORS, facing, phase, point, pose, speed, visit

RECEIPTS = Path(__file__).resolve().parents[2] / "docs/parity/native-code/x2/fishern-reef.csv"


def crab(image):
    p = foreground(image, 3)
    p.put(0x09C5, layouts.pointer_rows(image, layouts.GAMES["X2"])[3][3], 3)
    p.run(0x00CE41, limit=1400)
    p.put(0x7F5E, 0)
    p.run(0x00DB74, limit=7000)
    p.run(0x00DB8B, limit=30000)
    p.put(0x09D6, 0x0D37, 2)
    return p


def enter(prefix, event, player_x):
    p = fork(prefix)
    cross(p, event)
    d = next(slot for slot in ACTORS if p.byte(slot) and origin(p, slot) == (event.x, event.y))
    if p.word(d + 10) != 0x19:
        raise AssertionError("Expected a subtype-zero Fishern")
    place(p, player_x, 708)
    for at, v in ((0x1E5D, 288), (0x1E60, 606), (0x09FA, player_x), (0x09FC, 708)):
        p.put(at, v, 2)
    return p, d


def receipts(image):
    base = crab(image)
    for event in placements.decode_directory(image, placements.DIRECTORIES["X2"])[3][2]:
        if event.kind != 3 or event.selector != 0x19:
            continue
        for player_x in (348, 500):
            p, d = enter(base, event, player_x)
            digest = hashlib.sha256()
            revisit = event.index == 5 and player_x == 348
            for tick in range(500):
                trace = visit(p, tick, d)
                if 0x04915E not in trace:
                    raise AssertionError("Missing Fishern dispatch")
                vx, vy = speed(p, d)
                digest.update(struct.pack("<iihh?B", *point(p, d), vx, -vy, bool(facing(p, d)), pose(p, d)[0]))
                if not revisit and 0x049419 in trace:
                    break
            if not revisit and 0x049419 not in trace:
                raise AssertionError("No stroke decision")
            yield [str(v) for v in (event.index, player_x, tick + 1, digest.hexdigest())]


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class FishernReef(unittest.TestCase):
    def test_all_four_placements_in_both_directions(self):
        with RECEIPTS.open(encoding="ascii", newline="") as stream:
            self.assertEqual(list(csv.reader(stream))[1:], list(receipts(load_game("X2"))))

    def test_left_brake_keeps_the_signed_speed_during_the_pivot(self):
        image = load_game("X2")
        event = placements.decode_directory(image, placements.DIRECTORIES["X2"])[3][2][5]
        p, d = enter(crab(image), event, 348)
        for i in range(1, 351):
            trace = visit(p, i - 1, d)
            if i == 2:
                self.assertTrue({0x04939A, 0x0493A8, 0x08CD5E}.issubset(trace))
                self.assertEqual(2, p.byte(d + 43))
            if 2 <= i <= 28:
                self.assertEqual(((4, 4), 381 * 256 + 32, -480, 0), (phase(p, d), point(p, d)[0],
                                                                   speed(p, d)[0], facing(p, d)))
                self.assertEqual(i == 28, bool(pose(p, d)[2] & 128))
            if i == 139:
                self.assertEqual((4, 0), phase(p, d))
            if i == 140:
                self.assertEqual(((4, 2), 480), (phase(p, d), speed(p, d)[0]))
            if i == 155:
                self.assertEqual(((4, 4), 0), (phase(p, d), speed(p, d)[0]))
            if i == 291:
                self.assertEqual((381, 657), origin(p, d))
            if i == 350:
                self.assertEqual(((406, 657), 512), (origin(p, d), speed(p, d)[0]))
            if i == 29:
                self.assertEqual(((4, 6), 64, -480), (phase(p, d), facing(p, d), speed(p, d)[0]))
            if i in (44, 60, 61):
                self.assertEqual({44: (381, 0), 60: (398, 512), 61: (400, 512)}[i],
                                 (origin(p, d)[0], speed(p, d)[0]))
