"""R31/B179. X3 USA, Carrier, held rock or mine, exhaust and rear support."""

from collections import Counter
from dataclasses import replace
import csv
import hashlib
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
from native_obj_order import Submission, mode1_winner
from native_object_programs import catalogue
from native_placements import decode_directory, DIRECTORIES
from native_x3_object_order import repack
from native_object_pixels import object_page, opaque_points
from test_x3_bank01_pickups import foreground
from test_x3_player_actions import available


BODY, CARGO, MOUNT, EXHAUST = 0x0D18, 0x0D58, 0x1318, 0x1818
CAM = (0x1E5D, 0x1E60)


# Age zero is the pair of release writes. The managed renderer consumes
# the same contact coordinates, attachment pose and per-pixel winners.
def overlap_samples(stage, right):
    source = Path(__file__).resolve().parents[2] / "docs/parity/cloud-reviews/b179-carrier-overlap.csv"
    with source.open(encoding="ascii", newline="") as stream:
        return [row for row in csv.DictReader(stream)
                if (int(row["stage"]), int(row["right"])) == (stage, int(right))]


def winner_mask(overlap):
    mask = bytearray(256 * 224)
    for (x, y), entries in overlap.items():
        # Only the body and cargo may cover this part of the rear support.
        mask[256 * y + x] = {CARGO: 1, BODY: 2}[entries[0][0].owner]
    return hashlib.sha256(mask).hexdigest()


HELD = {
    (7, True): ((133, 100), [(53, 212), (62, 207)]),
    (7, False): ((108, 100), [(54, 209), (63, 207)]),
    (0, True): ((101, 100), [(44, 210), (49, 209), (61, 239)]),
    (0, False): ((150, 100), [(44, 209), (62, 238)]),
}


def fixture(image, event, stage, metadata, right):
    p = foreground(image, stage, stage)
    for a, b in metadata:
        p.put(a, b)
    x, y = event.x, event.y
    for a, v in ((CAM[0], x - 128), (CAM[1], y - 100),
                 (0x09DD, x + (76 if right else -76)), (0x09E0, y + 60),
                 (BODY + 5, x), (BODY + 8, y)):
        p.put(a, v, 2)
    for a, v in ((BODY, 1), (BODY + 10, event.selector), (BODY + 11, event.parameter),
                 (0x09FF, 32), (0x1FD2, 32)):
        p.put(a, v)
    return p


def visit(p, t):
    available(p)
    p.put(0x09CC, t)
    p.run(0x00DC59, limit=36000)
    p.run(0x00DCC0, limit=36000)
    enemy = set(p.trace)
    p.run(0x00DB07, limit=36000)
    return enemy


def records(p):
    # Sweep order, before the six lists are traversed. Position and pose
    # come from the live records at pack time, after owner writes.
    return tuple(Submission(s, p.byte(s + 18), p.word(s + 5), p.word(s + 8),
                            p.byte(s + 17), p.byte(s + 22), p.byte(s + 23), p.byte(s + 24))
                 for s in (MOUNT, BODY, CARGO, EXHAUST) if p.byte(s) and p.byte(s + 14) & 128)


def collect(image, actors, camera, page):
    ordered, placed = repack(image, actors, camera)
    points = opaque_points(placed, *page[:2])
    overlap = {xy: seq for xy, seq in points.items()
               if {MOUNT, CARGO} <= {o.owner for o, _ in seq}}
    return ordered, placed, overlap


@unittest.skipUnless(os.getenv("XSHARP_TEST_ROM_X3"), "Set XSHARP_TEST_ROM_X3")
class Carrier(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X3")
        cls.events = decode_directory(cls.image, DIRECTORIES["X3"])
        data = catalogue("X3", cls.image)
        cls.pages = {7: object_page("X3", cls.image, data, 7, 0, (0x8A, 0xAC)),
                     0: object_page("X3", cls.image, data, 0, 4, (0x8A, 0x31))}

    def test_placements_and_graphics_scope(self):
        self.assertEqual([(stage, e.index, e.parameter, e.x, e.y)
                          for stage, (_, _, rows) in enumerate(self.events)
                          for e in rows if (e.kind, e.selector) == (3, 0x35)],
                         [(0, 58, 4, 5760, 584), (7, 0, 1, 640, 1840), (7, 1, 1, 896, 1840),
                          (13, 3, 2, 672, 3696), (13, 5, 2, 864, 3696),
                          (13, 7, 2, 1056, 3760), (13, 8, 2, 1216, 3696)])
        for stage, key, low, attr in ((7, 0x8A, 0, 0x29), (7, 0xAC, 128, 0x2B),
                                      (0, 0x8A, 160, 0x2D), (0, 0x31, 80, 0x2B)):
            meta = dict(self.pages[stage][2])
            self.assertEqual((meta[0x7F8200 + key], meta[0x7F8300 + key]), (low, attr))

    def run_case(self, stage, right):
        rock = stage == 7
        hit = (10 if right else 9) if rock else 50
        event = self.events[stage][2][1 if rock else 58]
        page = self.pages[stage]
        p = fixture(self.image, event, stage, page[2], right)
        camera = tuple(p.word(addr) for addr in CAM)
        expected_writes = (0x3CAD49, 0x3CAD52) if rock else (0x3CAEC6, 0x3CAECD)
        samples = overlap_samples(stage, right)
        first = (2 if rock else 6) - hit
        self.assertEqual([int(row["age"]) for row in samples], list(range(first, 31)))
        for t in range(hit + 31):
            enemy = visit(p, t)
            self.assertEqual([pc in enemy for pc in expected_writes], [t == hit] * 2)
            age = t - hit
            rows = records(p)
            if age < first:
                self.assertNotIn(MOUNT, [part.owner for part in rows])
                continue
            self.assertEqual((p.word(BODY + 57), p.word(BODY + 60)), (CARGO, MOUNT))
            self.assertEqual((p.byte(CARGO + 10), p.byte(MOUNT + 10), p.byte(MOUNT + 11)),
                             (0x33 if rock else 0x1B, 0x18, 1))
            self.assertEqual((p.byte(CARGO + 59), p.byte(MOUNT + 53)), (int(t >= hit),) * 2)
            # The mount runs in the projectile sweep before the carrier writes
            # release. It enters the final state one visit after pose 15.
            done = 19 if rock else 25
            self.assertEqual(p.byte(MOUNT + 3), 4 if age >= done else 2 if age > 0 else 0)
            sample = samples[age - first]
            self.assertEqual(p.byte(MOUNT + 23) & 127, int(sample["supportPose"]))
            self.assertEqual((p.word(CARGO + 5), p.word(CARGO + 8)),
                             (int(sample["cargoX"]), int(sample["cargoY"])))
            self.assertEqual(tuple(p.byte(a) for a in range(0xEB, 0xEE)), (1, 2, 1))
            self.assertEqual(tuple(p.word(a) for a in (0x7C0, 0x800, 0x802, 0x840)),
                             (BODY, CARGO, EXHAUST, MOUNT))
            order, placed, both = collect(self.image, rows, camera, page)
            self.assertEqual([(o.owner, o.queue) for o in order],
                             [(BODY, 4), (CARGO, 6), (EXHAUST, 6), (MOUNT, 8)])
            self.assertEqual({v.entry.priority for v in placed}, {2})
            self.assertEqual((order[0].attr & 64 != 0, order[-1].attr & 64 != 0), (right, right))
            count = Counter(seq[0][0].owner for seq in both.values())
            self.assertEqual(count, Counter({CARGO: int(sample["payload"]), BODY: int(sample["body"])}))
            self.assertEqual(winner_mask(both), sample["maskSha256"], (stage, right, age))
            if age != -1:
                continue
            xy, witness = HELD[stage, right]
            self.assertEqual([(o.entry.slot, color) for o, color in both[xy]], witness)
            self.assertEqual([o.pose & 127 for o in (order[0], order[1], order[-1])],
                             [1, 1, 12] if rock else [0, 0, 11])
            self.assertGreater(count[CARGO], 0)
            self.assertNotIn(MOUNT, count)
            # Raising OBJ priority alone cannot promote a covered part.
            high = (replace(rows[0], attr=rows[0].attr | 0x10), *rows[1:])
            _, _, raised = collect(self.image, high, camera, page)
            self.assertEqual(raised.keys(), both.keys())
            self.assertEqual([s[0] for s in raised.values()], [s[0] for s in both.values()])
            self.assertEqual({o.entry.priority for o, _ in raised[xy] if o.owner == MOUNT}, {3})
            # Change the queue only. The support was visited in the earlier
            # projectile sweep, so in a tie it precedes the payload.
            tie = (replace(rows[0], queue=6), *rows[1:])
            new, _, changed = collect(self.image, tie, camera, page)
            self.assertEqual([o.owner for o in new], [BODY, MOUNT, CARGO, EXHAUST])
            self.assertEqual(both.keys(), changed.keys())
            self.assertEqual(Counter(seq[0][0].owner for seq in changed.values()),
                             {BODY: count[BODY], MOUNT: count[CARGO]})
            for xy, seq in both.items():
                winner = seq[0][0]
                self.assertEqual(mode1_winner(9, winner.entry, {1: False}), "OBJ2")
                self.assertEqual(mode1_winner(9, winner.entry, {1: True}), "BG1H")
                self.assertEqual(mode1_winner(9, changed[xy][0][0].entry, {1: True}), "BG1H")
            with self.assertRaisesRegex(ValueError, "Missing tile"):
                opaque_points(placed, page[0], bytes(65536))

    def test_rock(self):
        for right in (True, False):
            with self.subTest(right=right):
                self.run_case(7, right)

    def test_mine(self):
        for right in (True, False):
            with self.subTest(right=right):
                self.run_case(0, right)


if __name__ == "__main__":
    unittest.main()
