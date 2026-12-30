"""B91. Project X2 USA Sole Solar's body, stem and charge through one height cycle."""

from collections import Counter
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
from native_obj_order import Submission, address, project
from test_x2_solar_stem import (
    BODY, CHARGE, SCENE, STEM, actor, early, fire, late, point, publication, reset_lists,
    setup, solar, table, through,
)


def queue(p):
    for lane in range(6):
        for i in range(p.byte(0xE8+lane)):
            d = p.word(0x700+64*lane+2*i)
            yield Submission(d, lane, *point(p, d), p.byte(d+17), p.byte(d+22),
                             p.byte(d+23) & 127, p.byte(d+24))


def actors(image, p):
    """Resolve the queues in submission order. Ordinals exclude any prior HUD."""
    camera = p.word(0x1E5D), p.word(0x1E60)
    rows = list(queue(p))
    placements = project("X2", image, rows, camera, 0)
    for k, row in enumerate(rows):
        parts = [v.entry for v in placements if v.record == k]
        yield row, parts, (row.x-camera[0], row.y-camera[1])


def extent(entries, origin):
    x, y = origin
    return (min(e.x for e in entries)-x, min(e.y for e in entries)-y,
            max(e.x+e.side for e in entries)-x, max(e.y+e.side for e in entries)-y)


def cycle(image, right):
    event = solar(image)[1]
    p = setup(table(image), event)
    p.put(0x09DD, event.x+(64 if right else -64), 2)
    for t in range(305):
        if t in (151, 250):
            p.put(SCENE, 2 if t == 151 else 0)
        actor(p, t)
        late(p)
        yield t, point(p, BODY), p.byte(BODY+23) & 127, list(actors(image, p))


@unittest.skipUnless(os.getenv("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class SolarAttachments(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")

    def test_all_markers_project_stem(self):
        prefix = table(self.image)
        sets = {s: publication(self.image, s)[2:4] for s in (0, 1, 5)}
        for event, key in zip(solar(self.image), (0, 0, 0, 1, 5, 5, 5), strict=True):
            p = through(setup(prefix, event, *sets[key]), 2)
            stem = CHARGE if event.index == 86 else STEM
            [(row, parts, center)] = [v for v in actors(self.image, p) if v[0].owner == stem]
            self.assertEqual((row.queue, row.group, row.pose, row.bias),
                             (3, 21, 35, 0 if key == 5 else 96))
            self.assertEqual({e.attr & 15 for e in parts}, {9 if key == 5 else 13})
            self.assertEqual((len(parts), extent(parts, center)), (8, (-3, -32, 5, 32)))

    def test_facing_flash_and_order(self):
        for right in (False, True):
            counts = Counter()
            poses = Counter()
            for t, (x, y), pose, groups in cycle(self.image, right):
                order = ([CHARGE] if 143 <= t <= 151 else []) + ([BODY] if t else []) + ([STEM] if t >= 2 else [])
                self.assertEqual([row.owner for row, _, _ in groups], order, t)
                ordinal = 0
                for row, parts, center in groups:
                    counts[row.owner] += 1
                    self.assertEqual(row.group, 21)
                    self.assertEqual(row.queue, {CHARGE: 1, BODY: 2, STEM: 3}[row.owner])
                    self.assertEqual((row.x, row.y), (x, y+32 if row.owner == STEM else y))
                    self.assertEqual(center, (row.x-904, row.y-792))
                    self.assertEqual([e.slot for e in parts], list(range(ordinal, ordinal+len(parts))))
                    self.assertEqual(bool(row.attr & 64), right and t >= 2 and row.owner != STEM)
                    flash = row.owner == BODY and t in (143, 145, 147, 149)
                    self.assertEqual({e.attr & 15 for e in parts}, {1 if flash else 13})
                    if row.owner == BODY:
                        self.assertEqual(row.pose, pose)
                        self.assertEqual(extent(parts, center)[1::2], (-24, 8))
                    elif row.owner == STEM:
                        self.assertEqual((row.pose, address("X2", self.image, row)), (35, 0x0DEEC6))
                        self.assertEqual((len(parts), extent(parts, center)), (8, (-3, -32, 5, 32)))
                        self.assertEqual({e.side for e in parts}, {8})
                        if t in (2, 142, 143, 151):
                            self.assertEqual(ordinal, {2: 9, 142: 20, 143: 23, 151: 29}[t])
                    else:
                        poses[row.pose] += 1
                    ordinal += len(parts)
            self.assertEqual(counts, {BODY: 304, STEM: 303, CHARGE: 9})
            self.assertEqual(poses, {36: 3, 37: 4, 38: 2})

    def test_lethal_fork_last_body_first_detached_pose(self):
        p = through(setup(table(self.image), solar(self.image)[1]), 142)
        fire(p, self.image)
        for t in range(143, 158):
            reset_lists(p)
            early(p, t)
            late(p)
            if t < 153:
                continue
            selected = [(s.owner, s.pose) for s in queue(p) if s.owner in (BODY, STEM, CHARGE)]
            self.assertEqual(selected, {
                153: [(CHARGE, 38), (BODY, 7), (STEM, 35)], 154: [(CHARGE, 39), (STEM, 35)],
            }.get(t, [(STEM, 44)]))
            row, parts, center = next(v for v in actors(self.image, p) if v[0].owner == STEM)
            self.assertEqual(row.y, 872+int(t == 157))
            self.assertEqual(extent(parts, center), (-3, -32, 5, 32))


if __name__ == "__main__":
    unittest.main()
