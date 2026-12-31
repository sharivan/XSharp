"""P02 + B167. The first floor after losing the rotor at t4375."""

import os
from pathlib import Path
import unittest

import annotated_routines as asm
from native_x3_b167_earth import (
    BLAST, BODY, CONTACT, END, FIRST, HEIGHTS, LAND, MATERIAL, MOTION, RETIRE, ROTATING, RUN,
    SUPPORT, VOLLEY, instrument, replay_floor,
)
from native_x3_catfish_enemy_control import native
from native_x3_catfish_replay import replay_tasks, vectors
from native_x3_catfish_scenes import FROST, load_scene
from native_x3_frost_schedule import from_pause
from test_x3_b167_frost_managed import AVAILABLE, B2
from test_x3_catfish_managed_arm import ROOT
from test_x3_catfish_managed_frost_charged import BEGIN, BOTH, LAST, variants, visits
from test_x3_catfish_managed_frost_rotor import CONTROL
from test_x3_catfish_managed_frost_stride import parse


def floor_samples(post, depth, solid):
    return [(MATERIAL, post, 8, 16, 0, depth, 59), (SUPPORT, post, 8, 16, 0, 8, 4)] if solid else [
        (MATERIAL, post, 8, 16, x, depth, 0) for x in (0, 248, 8)]


@unittest.skipUnless(ROOT and os.environ.get("XSHARP_TEST_ROM_X3"), "Requires private X3 USA and Frost recording")
class NativeEarthLanding(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X3")
        cls.scene = load_scene(ROOT, FROST)

    def test_pre_support_integration_and_post_support(self):
        data = dict(replay_floor(self.image, self.scene, 4384, 4386))
        for t, origin, moved, final, hit in ((4384, 71029, 71605, 71605, 0), (4385, 71605, 72245, 71477, 4)):
            r, samples, body = data[t]
            self.assertEqual(list(samples), floor_samples(False, 8, False) + floor_samples(True, 8, hit))
            self.assertIn((0x079BC3, 8, 8, origin, 0, 80), body)
            self.assertIn((MOTION, 8, 8, moved, 0, 80), body)
            self.assertIn((CONTACT, 8, 8, final, hit, 80), body)
            self.assertEqual(sum(row[0] == LAND for row in body), int(bool(hit)))
            self.assertEqual(native(r, BODY)[7:10], [-32, 0, 6] if hit else [0, -576, 5])
        r, samples, body = data[4386]
        self.assertEqual(list(samples), floor_samples(False, 12, True) * 2)
        self.assertEqual(body[0], (RUN, 8, 8, 71477, 4, 80))
        self.assertEqual(native(r, BODY)[14], 79)

    def test_last_miss_and_first_hit_one_subpixel_apart(self):
        for height in HEIGHTS:
            with self.subTest(height=height):
                (_, (r, samples, body)), = replay_floor(self.image, self.scene, 4384, 4384, height)
                self.assertIn((MOTION, 8, 8, height, 0, 80), body)
                hit = height >= 280 * 256
                self.assertEqual(list(samples), floor_samples(False, 8, False) + floor_samples(True, 8, hit))
                actual = native(r, BODY)
                self.assertEqual(actual[3], height - 256 * hit)
                self.assertEqual(actual[7:10], [-32, 0, 6] if hit else [0, -576, 5])

    def test_counter_expires_before_motion_then_blast_and_release(self):
        data = dict(replay_floor(self.image, self.scene, 4464, 4467))
        self.assertEqual(data[4464][2][0], (RUN, 8, 8, 71477, 4, 2))
        self.assertEqual(data[4465][2], ((RUN, 8, 8, 71477, 4, 1), (BLAST, 8, 8, 71477, 4, 0)))
        for t in (4466, 4467):
            self.assertEqual(data[t][2], ((RETIRE, 8, 8, 71477, 4, 0),))
        for t, state in zip(range(4464, 4468), ((2, 6), (4, 2), (4, 4), (0, 0))):
            r = data[t][0]
            self.assertEqual(tuple(r[BODY + 1:BODY + 3]), state)
            self.assertEqual([bool(r[m]) for m in (BODY, *ROTATING)], [t < 4467] * 3)


def read_trial(lines, trial):
    rows = {}
    info = []
    for t in range(BEGIN, END + 1):
        line = next(lines)
        while line[0] in "@?#":
            kind, index, *fields = line.split()
            if int(index) != trial:
                raise ValueError("Wrong Earth Commander trial")
            info.append((kind, *map(int, fields)))
            line = next(lines)
        prefix, hits = line.rsplit(";", 1)
        if hits and t >= FIRST:
            raise ValueError("Unexpected incoming rotor probe during the landing")
        if t >= FIRST:
            rows[t] = parse(iter([prefix]), t)
    return rows, info


def body_motion(fields):
    # Native +$36 has changed from an angle index to support. The two
    # release machines use distinct phase codes. Compare these separately.
    return fields[:9] + fields[11:12] + fields[13:]


@unittest.skipUnless(AVAILABLE, "Requires private X3 USA, Frost recording, initial WRAM and b278f85d Earth projection")
class ManagedEarthLanding(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        from managed_clock_control import run_control

        image = asm.load_game("X3")
        cls.scene = load_scene(ROOT, FROST)
        for _, p in replay_tasks(image, cls.scene, 1, BEGIN - 1, vectors(FROST), prepare=from_pause):
            start = p.low()
        packet, = (s for name, end, s in variants(image, cls.scene, start) if name == BOTH and end == LAST)
        directory = Path(B2).resolve(strict=True)
        keys = packet.partition(" ")[2].rsplit(" ", LAST - END)[0]
        lines = iter(run_control(directory, "#define X3_B167\n" + instrument(), [str(directory)] + [CONTROL + " " + keys] * 3,
                                 x3_enemies=True))
        cls.actual, cls.gated, cls.shifted = [read_trial(lines, n) for n in range(1, 4)]
        if next(lines, None) is not None:
            raise ValueError("Extra Earth Commander trial")

    def test_offset_and_landing_threshold_in_compiled_world(self):
        common = [("@", -1, 287, 59)]
        for y in HEIGHTS:
            solid = int(y >= 279 * 256)
            common.append(("?", y, y + 2048, (y >> 8) + 8, solid, solid))
        common.append(("#", 4384, 0, 71029, 0, 0, 1))
        self.assertEqual(self.actual[1], common + [
            ("#", 4384, 1, 71605, 1, 1, 1), ("#", 4385, 0, 71605, 1, 1, 1), ("#", 4385, 1, 71605, 1, 1, 1)])
        common.append(("#", 4384, 1, 71605, 0, 0, 0))
        self.assertEqual(self.gated[1], common + [("#", 4385, 0, 71605, 1, 1, 1), ("#", 4385, 1, 71669, 1, 1, 1)])
        self.assertEqual(self.shifted[1], common + [("#", 4385, 0, 71349, 0, 0, 1), ("#", 4385, 1, 71477, 1, 1, 1)])

    def test_first_divergent_motion_and_counter(self):
        baseline = self.actual[0]
        observed = {t: native(self.scene.sample(t), BODY) for t in range(FIRST, 4467)}
        expected = {
            2: visits((4385, 4463)), 3: visits((4385, 4465)), 7: visits((4384, 4399)), 8: [4384],
            11: [4465], 14: visits((4385, 4464)),
        }
        for k in (0, 1, 2, 3, 4, 5, 6, 7, 8, 11, 13, 14, 15):
            self.assertEqual([t for t in range(FIRST, 4466)
                              if baseline[t][2][BODY][k] != observed[t][k]], expected.get(k, []), k)
        for index, (rows, _) in enumerate((self.actual, self.gated, self.shifted)):
            landing = 4384 if index == 0 else 4385
            for t, row in rows.items():
                actors = row[2]
                self.assertEqual([m in actors for m in (BODY, *ROTATING)], [t < landing + 82] * 3, t)
                if BODY not in actors:
                    continue
                actor = actors[BODY]
                self.assertEqual(actor[9], 5 if t < landing else 6, t)
                self.assertEqual(actor[10], (0, 2, 3)[max(0, t - landing - 79)], t)
                if index:
                    expected = observed[t].copy()
                    if t >= 4385 and index == 1:
                        expected[3] += 192
                    self.assertEqual(body_motion(actor), body_motion(expected), t)

    def test_projectile_slots_during_and_after_landing(self):
        actual, shifted = self.actual[0], self.shifted[0]
        changed = {m: [] for m in VOLLEY}
        for t, row in shifted.items():
            r = self.scene.sample(t)
            actors = row[2]
            self.assertEqual(row[:2] + row[3:], actual[t][:2] + actual[t][3:], t)
            for m in ROTATING:
                self.assertEqual(m in actors, bool(r[m]), (t, m))
                if r[m]:
                    expected = native(r, m)
                    if 4377 <= t < 4466:
                        expected[2] -= 1
                    if t == 4466:
                        expected[9] += 1
                    self.assertEqual(actors[m], expected, (t, m))
            for m in VOLLEY:
                if actors.get(m) == actual[t][2].get(m):
                    continue
                changed[m].append(t)
                self.assertTrue(r[m])
                expected = native(r, m)
                if len(expected) > 11 and expected[11]:
                    expected[9] += 1
                self.assertEqual(actors[m], expected, (t, m))
            others = (actors.keys() | actual[t][2].keys()) - {BODY, *ROTATING, *VOLLEY}
            for m in others:
                self.assertEqual(actors.get(m), actual[t][2].get(m), (t, m))
        for m in VOLLEY:
            self.assertEqual(changed[m], visits((4385, 4385), (4407, 4409), (4431, 4433), (4455, 4457)))


if __name__ == "__main__":
    unittest.main()
