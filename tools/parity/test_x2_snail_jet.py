"""Optional B169 replay with X2 USA and local CX4 data. See b169-snail-jet.md."""
from collections import Counter
from hashlib import sha256
import math
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
from managed_x2_snail_jet import observations
import native_x2_snail_jet as j

MANAGED = __name__ == "__main__" and sys.argv[1:] == ["--managed"]
REPLAY = MANAGED or (__name__ == "__main__" and sys.argv[1:] == ["--replay"])

CONTACT = (385, 413, 437, 457, 473)
INTRO = (2, 3, 4, 5, 370, *CONTACT, 474, 503)
RUSH = (11, 12, 14, *range(31, 46), *range(63, 88), *range(175, 186), *range(229, 240))
BIRTHS = (*range(32, 79, 2), *range(178, 231, 2))


def center(row):
    return tuple(v >> 8 for v in row.center)


def normalize(points, x0, y0, mirror):
    return {(x0-x-1 if mirror else x-x0, y-y0): color for (x, y), color in points.items()}


def local(row, dots):
    result = {j.BODY: normalize(dots[j.BODY], *center(row), row.right)}
    for shot in row.shots:
        if shot.submitted:
            result[shot.slot] = normalize(dots[shot.slot], shot.x >> 8, shot.y >> 8, shot.right)
    return result


def zero(page):
    # The CX4 coefficient at angle zero is 4095, one unit below Q12 unity.
    # An exact identity would leave x>24 and y>24 one source pixel ahead.
    source = j.packed(page)
    axis = [24 + ((v-24)*4095 >> 12) for v in range(48)]
    return {(x-24, y-24): value for x in range(48) for y in range(48)
            if (value := source.get((axis[x], axis[y])))}


def selected(row):
    """Use the committed source on the two rotating poses."""
    if row.group == 46:
        return row.pose
    if row.group == 47:
        if row.pose < 2:
            return 48+row.pose
        return 50+row.published[-1][1]
    raise ValueError("Unexpected visible pose group")


def coverage(dots):
    """Count each actor's surviving points in the measured OBJ order."""
    covered = set()
    result = {}
    for slot, samples in dots.items():
        result[slot] = len(samples.keys()-covered)
        covered.update(samples)
    return result


@unittest.skipUnless(REPLAY, "Use --replay or --managed with X2 USA and local CX4 firmware")
class SnailJet(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.stage = j.Stage(load_game("X2"), j.hg.data_rom(os.environ["XSHARP_TEST_CX4"]))
        cls.runs = [tuple(j.trace(cls.stage, right=direction, commits=INTRO if direction is None else RUSH))
                    for direction in (None, False, True)]
        cls.dots = [{row.tick: j.dots(cls.stage, row.parts, row.published) for row in run if row.parts}
                    for run in cls.runs]

    def test_shell_floor_and_rotated_zero(self):
        rows = self.runs[0]
        points = self.dots[0]
        self.assertEqual(tuple(points), INTRO)
        self.assertEqual([r.tick for r in rows if not r.submissions], [0, 1])
        self.assertEqual([center(r) for r in rows[:3]], [(5584, 512)]*3)
        self.assertEqual([len(rows[t].parts) for t in INTRO], [6, 6]+[9]*(len(INTRO)-2))
        self.assertEqual([len(points[t][j.BODY]) for t in (2, 3, 4, 5)], [488, 729, 872, 1020])
        self.assertEqual([rows[t].published for t in range(2, 6)], [j.DIRECT]*3+[j.ZERO])
        self.assertEqual(sum(len(r.requests) for r in rows), 369)
        self.assertEqual([r.tick for r in rows if r.contact == 4 and not rows[r.tick-1].contact], list(CONTACT))
        material = {(x, y): (word, value) for x, y, word, value in j.floor(self.stage.image)}
        self.assertEqual((material[5584, 527], material[5584, 528]), ((559, 59), (94, 0)))
        for x in (5584, 5424):
            self.assertEqual(material[x, 703][1], 0)
            self.assertEqual(material[x, 704], (565, 59))
        for t in range(370, 504):
            self.assertEqual((rows[t].group, rows[t].angle, rows[t].published, rows[t].health), (47, 504, j.ZERO, 0))
        self.assertEqual([center(r) for r in rows[473:504]], [(5584, 686)]*31)
        self.assertEqual((center(rows[504]), rows[504].group, rows[504].pose), ((5584, 681), 46, 19))
        self.assertEqual([r.health for r in rows[627:690:2]], list(range(129, 161)))
        self.assertEqual(rows[691].health, 160)
        for t in (*CONTACT, 474, 503):
            self.assertEqual(center(rows[t]), (5584, 686))
            self.assertEqual(j.bounds(points[t][j.BODY]), (1020, 5561, 669, 5599, 701))
            self.assertEqual(local(rows[t], points[t])[j.BODY], zero(self.stage.pages[0]))

    def test_ring_admission_and_heading(self):
        for right in (False, True):
            rows = self.runs[1+right]
            points = self.dots[1+right]
            self.assertEqual(tuple(points), RUSH)
            self.assertEqual([r.tick for r in rows if r.birth], list(BIRTHS))
            self.assertEqual(sum(len(r.requests) for r in rows), 111)
            for r in rows:
                active = tuple(s.slot for s in r.shots if s.submitted)
                self.assertEqual(r.submissions, (j.BODY, *active))
                if r.parts:
                    self.assertEqual(len(r.parts), 9+4*len(active))
                    self.assertEqual(r.parts[0].entry.slot, 24)
                    self.assertEqual(list(points[r.tick]), list(r.submissions))
                    self.assertTrue(all(part.entry.priority == 2 for part in r.parts))
            for t in BIRTHS:
                slot, (x, y, _, _), (fx, fy) = rows[t].birth
                self.assertNotIn(slot, rows[t].submissions)
                dx, dy = ((99 if right else -99), 501) if t < 79 else ((-425 if right else 425), -284)
                for age, pose in enumerate((42, 42, 43, 43, 46, 46, 47, 47, 47)):
                    s, = [s for s in rows[t+age].shots if s.slot == slot]
                    self.assertEqual(s, j.Shot(slot, x*256+fx+age*dx, y*256+fy+age*dy,
                                               dx, dy, pose, right, age != 0))
                self.assertFalse(any(s.slot == slot for s in rows[t+9].shots))
            self.assertEqual(len(points[33][j.SMALL]), 208)
            self.assertEqual(coverage(points[33])[j.SMALL], 0)
            self.assertEqual(coverage(points[34])[j.SMALL], 54)
            self.assertEqual(len(points[40]), 5)
            self.assertEqual(coverage(points[179])[j.SMALL], 0)
            self.assertEqual(rows[239].submissions, (j.BODY,))

    def test_published_plume_and_mixed_dive(self):
        for k in (1, 2):
            rows, points = self.runs[k], self.dots[k]
            self.assertEqual([r.published for r in rows[11:82]], [j.DIRECT]*71)
            self.assertEqual([r.pose for r in rows[80:86]], [2, 3, 3, 2, 2, 2])
            self.assertEqual([r.tick for r in rows if r.group == 47 and selected(r) == 51], [82, 83, 84])
            for t in (31, 32, 33, 45, 64, 66, 79, 80, 81):
                direct = local(rows[t], points[t])[j.BODY]
                self.assertEqual(direct, normalize(j.packed(self.stage.pages[0]), 24, 24, False))
            still, jet = map(zero, self.stage.pages)
            self.assertEqual(j.bounds(jet.keys()-still.keys()), (136, -23, 10, -6, 23))
            self.assertEqual(sum(still[p] != jet[p] for p in still.keys() & jet.keys()), 42)
            for t in (82, 83, 84):
                self.assertEqual(rows[t].published, j.PLUME)
                self.assertEqual(local(rows[t], points[t])[j.BODY], jet)
            self.assertEqual([r.published for r in rows[177:233]], [j.DIVE]*56)
            self.assertEqual(rows[176].published, ((188, 0),)*3)
            self.assertEqual(rows[233].published, ((164, 0),)*3)
            before, after = (local(rows[t], points[t])[j.BODY] for t in (176, 177))
            self.assertEqual(j.bounds(before), (950, -15, -16, 20, 19))
            self.assertEqual(j.bounds(after), (947, -15, -15, 20, 19))
            self.assertTrue(all(y < -8 for x, y in before.keys() ^ after.keys()))

    @unittest.skipUnless(MANAGED, "Use --managed to compare the field build")
    def test_managed_atlas_actor_and_submissions(self):
        lines = observations(os.environ["XSHARP_TEST_CA_SNAIL_BUILD"])
        self.assertEqual(lines.count("ROOM 0 59"), 1)
        self.assertEqual(lines.count("FRAMES 52"), 3)
        self.assertEqual(lines.count("CAMERA 5376 512"), 2)
        cuts, rows, shots, draws = {}, {}, {}, {}
        for line in lines:
            tag, *values = line.split()
            if tag == "CUT":
                banked, pose, *stats = map(int, values[:-1])
                cut = (*stats, values[-1])
                self.assertEqual(cuts.setdefault((banked, pose), cut), cut)
            if tag == "ROW":
                run, t, *fields = map(int, values[:13])
                rows[run, t] = (*fields, int(values[-1]))
            if tag == "SHOT":
                run, t, slot, x, y, dx, dy, pose, visible, direction = map(int, values)
                self.assertIn(direction, (1, 4))
                shots[run, t, slot] = j.Shot(slot, x, y, dx, dy, pose, direction == 4, bool(visible))
            if tag == "DRAW":
                run, t, slot, pose, x, y, w, h = map(int, values[:8])
                key = run, t, slot
                self.assertNotIn(key, draws)
                draws[key] = (pose, x, y, w, h, *map(float, values[8:]))

        # Check the two paths through the real Precache method. The
        # optional 48x96 texture is withheld in one control.
        self.assertEqual(len(cuts), 16)
        self.assertEqual(cuts[0, 50], cuts[0, 51])
        for banked in (0, 1):
            for pose in (48, 49, 50, 51):
                page = int(pose == 51 and banked)
                expected = normalize(j.packed(self.stage.pages[page]), 24, (17, 19, 24, 24)[pose-48], False)
                self.check_crop(cuts[banked, pose], expected)
        self.assertEqual((len(rows), len(shots)), (1278, 918))
        self.assertEqual(len(draws), 1276+816)
        checked_rings = set()
        for k, run in enumerate(self.runs):
            shifts = Counter()
            for r in run:
                t = r.tick
                mx, my, x, y, pose, published, angle, flags, right, vx, up, radius = rows[k, t]
                if not r.submissions:
                    self.assertEqual((k, pose), (0, -1))
                    continue
                self.assertEqual(((x, y), pose, angle, bool(right), bool(flags & 16)),
                                 (r.center, selected(r), r.angle, r.right, bool(r.birth)), (k, t))
                if k == 0 and 370 <= t <= 504:
                    self.assertEqual(radius, 17 if t < 504 else 22)
                if r.group == 47:
                    self.assertEqual(published, max(0, r.published[-1][0]))
                    self.check_draw(draws[k, t, j.BODY], cuts[1, pose], pose, x, y, right, published)
                if r.birth:
                    _, (bx, by, fx, fy), _ = r.birth
                    self.assertEqual((mx, my), (256*bx+fx, 256*by+fy))
                shift = {}
                for original in r.shots:
                    key = k, t, original.slot
                    projected = shots[key]
                    dx, dy = projected.x-original.x, projected.y-original.y
                    self.assertEqual((projected.dx, projected.dy, projected.right, projected.submitted),
                                     (original.dx, original.dy, original.right, original.submitted))
                    self.assertEqual((dx % 256, dy % 256), (0, 0))
                    age = next(t-b for b in reversed(BIRTHS) if b <= t and run[b].birth[0] == original.slot)
                    birth = run[t-age]
                    self.assertEqual((dx >> 8, dy >> 8), (center(birth)[0]-birth.birth[1][0],
                                                         center(birth)[1]-birth.birth[1][1]))
                    shifts[dx >> 8, dy >> 8, original.submitted] += 1
                    if not original.submitted:
                        self.assertEqual((age, original.pose, projected.pose), (0, 42, 0))
                        self.assertNotIn(key, draws)
                        continue
                    shift[original.slot] = (dx >> 8, dy >> 8)
                    self.assertEqual(projected.pose, original.pose)
                    self.check_draw(draws[key], cuts[1, original.pose], original.pose, projected.x,
                                    projected.y, right, 0)
                    if r.parts:
                        dots = self.dots[k][t][original.slot]
                        mask = normalize(dots, original.x >> 8, original.y >> 8, original.right)
                        for banked in (0, 1):
                            self.check_crop(cuts[banked, original.pose], mask)
                        checked_rings.add((k, original.pose))
                if k and t in (64, 65, 66, 67, 68, 230, 231, 232, 233, 238):
                    # Shift only the ring centers. Preserve the native masks and
                    # OBJ order to isolate the terrain correction from rendering.
                    expected = {68: (14, 18), 238: (71, 0)}.get(t, (0, 0))
                    self.assertEqual(displaced(self.dots[k][t], shift), expected, (k, t))
            if k:
                wall = 4 if k == 1 else -4
                self.assertEqual(shifts, Counter({
                    (0, 0, False): 42, (0, 1, False): 1, (0, 4, False): 7, (wall, 0, False): 1,
                    (0, 0, True): 336, (0, 1, True): 8, (0, 4, True): 56, (wall, 0, True): 8}))
        self.assertEqual(checked_rings, {(k, p) for k in (1, 2) for p in (42, 43, 46, 47)})

    def check_crop(self, cut, expected):
        width, height, ox, oy, *stats, digest = cut
        self.assertEqual(tuple(stats), j.bounds(expected))
        mask = bytes((x-ox, y-oy) in expected for y in range(height) for x in range(width))
        self.assertEqual(sha256(mask).hexdigest().upper(), digest)

    def check_draw(self, draw, cut, pose, x, y, right, angle):
        width, height, ox, oy = cut[:4]
        self.assertEqual(draw[:5], (pose, (x >> 8)-ox, (y >> 8)-oy, width, height))
        cosine = math.cos(angle*math.pi/256)
        self.assertAlmostEqual(draw[5], -cosine if right else cosine, delta=0.00003)
        self.assertAlmostEqual(draw[6], cosine, delta=0.00003)
        if angle == 0:
            self.assertEqual(draw[5:], (-1 if right else 1, 1, 2*((x >> 8)-5376) if right else 0, 0))


def displaced(dots, shift):
    """Number of coverage and in-place palette-index changes in a position-only control."""
    before, after = {}, {}
    for owner, points in dots.items():
        dx, dy = shift.get(owner, (0, 0))
        for (x, y), ink in points.items():
            before.setdefault((x, y), ink)
            after.setdefault((x+dx, y+dy), ink)
    return len(before.keys() ^ after.keys()), sum(after[p] != before[p] for p in before.keys() & after.keys())


if __name__ == "__main__":
    unittest.main(argv=[sys.argv[0]] if REPLAY else sys.argv)
