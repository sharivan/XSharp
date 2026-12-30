"""P02 and P04. Last Earth Commander arc projections and subsequent Frost Shield slots."""
from collections import Counter, defaultdict
import os
import unittest

import annotated_routines as asm
from native_probe import C
from native_x3_catfish_replay import TaskProbe, replay_tasks, vectors
from native_x3_catfish_scenes import FROST, load_scene, word


ROOT = os.environ.get("XSHARP_TEST_X3_CAPTURES")
BODIES = range(0x0D18, 0x10D8, 64)
CHILDREN = range(0x1318, 0x1518, 64)
CLOSURE = (0x04EC0A, 0x04EC79, 0x04ED55, 0x04EC85, 0x04ECA5)


def position(r, m):
    return tuple((word(r, m + i + 1) << 8) | r[m + i] for i in (4, 7))


def velocity(r, m):
    return tuple(((word(r, m + i) ^ 0x8000) - 0x8000) * sign for i, sign in ((26, 1), (28, -1)))


def exits(scene):
    """Classify from the owner seen at the start of the projectile pass."""
    before = scene.sample(0)
    for t in range(1, len(scene)):
        r = scene.sample(t)
        for m in CHILDREN:
            if not (r[m] and r[m + 10] == 4 and r[m + 1] == 4 and before[m + 1] == 2):
                continue
            d = word(before, m + 62)
            if d not in BODIES or before[d + 10] != 6:
                raise ValueError("Expected an Earth Commander owner")
            if before[d + 1] == 4 or not before[d + 14]:
                yield t, m, d
        before = r


class FinalArc(TaskProbe):
    def __init__(self, image, prior):
        super().__init__(image, prior)
        self.events = defaultdict(list)
        cpu = self

        class Watch(list):
            def append(self, pc):
                if pc in CLOSURE:
                    m = cpu.d
                    cpu.events[m].append((pc, cpu.p & C, cpu.byte(m + 57), cpu.byte(m + 4), cpu.byte(m + 7)))
                super().append(pc)

        self.trace = Watch()


class Path(TaskProbe):
    def __init__(self, image, prior):
        self.paths = []
        super().__init__(image, prior)
        self.paths.clear()

    def run(self, *args, **kwargs):
        super().run(*args, **kwargs)
        self.paths.append(tuple(self.trace))


class Alternate:
    """Check every changed output in the caller using the same buttons and interrupt positions."""

    def __init__(self, scene):
        self.scene = scene
        self.pad, self.sample = scene.pad, scene.sample

    def __len__(self):
        return len(self.scene)

    def check(self, p, t):
        pass


def paired(image, scene, v, first, last, release):
    class Stale(Path):
        def __init__(self, image, prior):
            super().__init__(image, prior)
            for slot, t in release.items():
                for offset in (4, 7):
                    self.put(slot + offset, scene.sample(t - 1)[slot + offset])

    reference = replay_tasks(image, scene, first, last, v, prepare=Path)
    changed = replay_tasks(image, Alternate(scene), first, last, v, prepare=Stale)
    for (t, actual), (u, altered) in zip(reference, changed, strict=True):
        if t != u or actual.paths != altered.paths:
            raise AssertionError(f"Instruction path differs at {t}")
        count = sum(map(len, actual.paths))
        actual.paths.clear()
        altered.paths.clear()
        diff = [i for i in range(8192) if actual.byte(i) != altered.byte(i)]
        yield t, actual, altered, diff, count


@unittest.skipUnless(ROOT and os.environ.get("XSHARP_TEST_ROM_X3"), "Requires X3 USA and private Frost Shield")
class FrostArcs(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X3")
        cls.scene = load_scene(ROOT, FROST)
        cls.vectors = vectors(FROST)
        cls.returns = list(exits(cls.scene))

    def test_terminal_projections_before_owner_checks(self):
        slots = defaultdict(list)
        for t, m, d in self.returns:
            slots[t].append((m, d))
        self.assertEqual(list(slots), [397, 840, 841, 917, 918, 2059, 3029, 3683, 4466, 4486, 4487, 4742, 5109])
        counts = Counter()
        for t, pairs in slots.items():
            (_, p), = replay_tasks(self.image, self.scene, t, t, self.vectors, prepare=FinalArc)
            before, after = self.scene.sample(t - 1), self.scene.sample(t)
            for m, d in pairs:
                rotating = bool(before[m + 11] & 128)
                carry = int(rotating and before[d + 17] >= before[m + 56])
                records = p.events[m]
                self.assertEqual(tuple(row[0] for row in records), CLOSURE, (t, m))
                self.assertEqual(records[2][1], carry, (t, m))
                self.assertEqual(records[2][2], before[m + 57] - 1, (t, m))
                self.assertEqual(records[3][3:], (after[m + 4], after[m + 7]), (t, m))
                x, y = position(before, d)
                vx, vy = velocity(before, d)
                self.assertEqual(position(after, m), (x + vx + carry, y + vy), (t, m))
                counts[rotating, carry] += 1
        self.assertEqual(counts, {(False, 0): 8, (True, 0): 6, (True, 1): 14})

    def test_next_reservation_including_same_step_reuse(self):
        counts = Counter()
        for t, m, _ in self.returns:
            before, after = self.scene.sample(t - 1), self.scene.sample(t)
            changed = position(before, m) != position(after, m)
            for u in range(t + 1, len(self.scene)):
                r = self.scene.sample(u)
                self.assertEqual((r[m + 4], r[m + 7]), (after[m + 4], after[m + 7]), (t, m, u))
                if r[m]:
                    self.assertEqual(r[m + 1], 0, (t, m, u))
                    counts[changed, r[m + 10]] += 1
                    break
            else:
                counts[changed, None] += 1
        self.assertEqual(counts, {(True, 4): 14, (False, 4): 4, (True, 9): 7, (True, 3): 1, (True, None): 2})
        self.assertEqual((self.scene.sample(840)[0x1399], self.scene.sample(841)[0x1399]), (4, 0))

    def test_replacing_only_vacant_fractions_leaves_the_post_path_unchanged(self):
        total = 0
        for t, p, q, diff, count in paired(self.image, self.scene, self.vectors, 721, 734,
                                            {0x1358: 397, 0x13D8: 397}):
            total += count
            self.assertEqual(diff, ([0x135C, 0x135F] if t < 723 else []) + [0x13DC, 0x13DF], t)
            self.assertEqual(p.word(0x13D8), 0)
            self.assertEqual((p.byte(0x13DC), p.byte(0x13DF)), (108, 233))
            self.assertEqual((q.byte(0x13DC), q.byte(0x13DF)), (107, 201))
        self.assertEqual(total, 138744)
        for t, p, q, diff, _ in paired(self.image, self.scene, self.vectors, 777, 781, {0x13D8: 397}):
            self.assertEqual(diff, [0x13DC, 0x13DF] if t < 780 else [], t)

    def test_the_first_spark_inherits_a_whole_pixel_difference(self):
        heights = []
        for t, p, q, diff, _ in paired(self.image, self.scene, self.vectors, 1042, 1047, {0x1318: 917}):
            extra = {1045: [0x1320], 1046: [0x133C], 1047: [0x1320]}
            self.assertEqual(diff, [0x131F] + extra.get(t, []), t)
            heights.append((p.word(0x1320), q.word(0x1320)))
        self.assertEqual(heights, [(1158, 1158), (1158, 1158), (1157, 1157), (1156, 1155),
                                   (1154, 1154), (1153, 1152)])

    def test_spark_motion_inside_observed_lifetimes(self):
        # Hold the occupied intervals fixed. A one-step position prediction
        # alone cannot tell us whether a changed trajectory retires earlier.
        sparks = []
        for t, m, _ in self.returns:
            n = next((u for u in range(t + 1, len(self.scene)) if self.scene.sample(u)[m]), None)
            if n is None or self.scene.sample(n)[m + 10] != 9:
                continue
            start = self.scene.sample(n)
            x, y = position(start, m)
            vx, vy = velocity(self.scene.sample(n + 1), m)
            self.assertIn((vx, vy), ((-361, -361), (361, -361)))
            prior = self.scene.sample(t - 1)
            dx, dy = (prior[m + i] - start[m + i] for i in (4, 7))
            different = []
            for u in range(n, len(self.scene)):
                r = self.scene.sample(u)
                if not r[m] or r[m + 10] != 9:
                    break
                self.assertEqual(position(r, m), (x, y), (m, u))
                if (x >> 8, y >> 8) != ((x + dx) >> 8, (y + dy) >> 8):
                    different.append(u)
                if u != n:
                    x += vx
                    y += vy
            sparks.append((t, m, n, u - n, len(different), different[0] if different else None))
        self.assertEqual(sparks, [
            (917, 0x1318, 1042, 98, 24, 1045), (918, 0x13D8, 1395, 98, 64, 1397),
            (918, 0x1418, 1395, 98, 65, 1397), (2059, 0x1318, 2098, 98, 25, 2102),
            (2059, 0x1358, 2098, 65, 34, 2100), (3029, 0x1418, 3135, 2, 0, None),
            (4742, 0x1358, 4912, 98, 67, 4914),
        ])
