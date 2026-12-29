"""P02 and P04. Casts, pickups, Earth Commander and Crablaster from the initial pause."""
from collections import Counter, defaultdict
import os
from pathlib import Path
import unittest

import annotated_routines as asm
from native_x3_catfish_enemy_control import ACTORS, BIN, FIRST, PROGRAM, actor_fields, native, opening
from native_x3_catfish_replay import vectors
from native_x3_catfish_scenes import FROST, load_scene, word
from test_x3_catfish_managed_arm import ROOT, position, speed, stock
from test_x3_catfish_managed_fang_admission import SLOTS
from test_x3_catfish_managed_fang_full import LEFT, buttons


BEGIN, END = 13, 1120
ITEM = 0x1518
ITEM_BYTES = (4, 7, 26, 27, 28, 29, 43)


def controls(image, scene, end=END):
    """The input movie and known held updates are the only external clocks after t0."""
    r = scene.sample(0)
    if (word(r, 0x09DA) != 0x0200 or r[0x0A0B] or any(word(r, m) for m in (*SLOTS, *ACTORS, ITEM))
            or speed(r, 0x09F2) or speed(r, 0x09F4)
            or (word(r, 0x09DD), word(r, 0x09E0)) != (1522, 1167)
            or (word(r, FIRST), r[FIRST + 10]) != (0x0201, 55)
            or word(r, 0x1FC9) & 16383 or any(scene.pad(t) for t in range(1, BEGIN))):
        raise ValueError("Unexpected Frost Shield start")
    extra = [*(r[m + 58] for m in SLOTS), *(r[ITEM + i] for i in ITEM_BYTES), word(r, 0x09D6)]
    header = opening(image, r, BEGIN, 0x1FC7, extra)
    # At 828 the interrupt reached the late wait. The gameplay counter advanced.
    held = set(vectors(FROST)) - {828}
    pads = []
    for t in range(BEGIN, end + 1):
        pad = scene.pad(t)
        keys = buttons(pad & ~0x0400) | (8 if pad & 0x0400 else 0)
        pads.append(keys | (65536 if t in held else 0))
    for mode in (0, 1):
        yield "frost " + " ".join(map(str, [*header, mode, *pads]))


def parse(rows, t):
    def records(value):
        return [list(map(int, row.split())) for row in value.split("|") if row]

    header, actors, shields, items, rng = next(rows).split(";")
    return *actor_fields(header, actors, t), records(shields), records(items), int(rng)


def point(r, m):
    return [(position(r, m + 5) >> 8) - (LEFT << 8), (position(r, m + 8) >> 8) - (896 << 8)]


def player(r, base):
    def delta(address):
        return position(r, address) - position(base, address)

    return [r[0x0A28], speed(r, 0x09F2), -speed(r, 0x09F4), delta(0x09DD), delta(0x09E0), *stock(r),
            word(r, 0x1FC7) & 16383, sum(bool(r[m]) for m in SLOTS), r[0x09FF], r[0x0A0B]]


@unittest.skipUnless(BIN and ROOT and os.environ.get("XSHARP_TEST_ROM_X3"),
                     "Requires X3 USA, Frost Shield and private X3 enemy metadata")
class FrostEarth(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        from managed_clock_control import run_control

        cls.scene = load_scene(ROOT, FROST)
        directory = Path(BIN).resolve(strict=True)
        inputs = [str(directory), *controls(asm.load_game("X3"), cls.scene)]
        rows = iter(run_control(directory, PROGRAM, inputs, x3_enemies=True))
        cls.main, cls.final = ({t: parse(rows, t) for t in range(BEGIN, END + 1)} for _ in range(2))
        if next(rows, None) is not None:
            raise ValueError("Unexpected trailing response")

    def test_player_shields_and_rng_across_the_interruption(self):
        base = self.scene.sample(0)
        for t in range(1, BEGIN):
            r = self.scene.sample(t)
            self.assertEqual(player(r, base), player(base, base), t)
            self.assertEqual((r[0x09CC], word(r, 0x09D6)), (base[0x09CC], word(base, 0x09D6)), t)
        count = 0
        for t, (_, fields, _, shields, _, rng) in self.main.items():
            r = self.scene.sample(t)
            self.assertEqual(fields, player(r, base), t)
            self.assertEqual(rng, word(r, 0x09D6), t)
            expected = [[r[m + 10], r[m + 1], r[m + 2], *point(r, m), r[m + 58], r[m + 23] & 127, r[m + 19]]
                        for m in range(0x10D8, 0x1318, 64) if r[m]]
            self.assertEqual(shields, expected, t)
            count += len(expected)
        self.assertEqual(count, 865)
        self.assertEqual(self.main[733], self.main[734])
        self.assertEqual(self.main[734][-1], 0x37E0)

    def test_real_health_drops_and_camera_holds(self):
        drops, held, visits = [], [], 0
        for t, (_, _, _, _, items, _) in self.main.items():
            r = self.scene.sample(t)
            expected = []
            for m in range(ITEM, 0x1818, 48):
                if not r[m]:
                    continue
                self.assertEqual((m, r[m + 10]), (ITEM, 2))
                expected.append([m, {0: 1, 2: 0}[r[m + 11]], int(bool(r[m + 1])), *point(r, m),
                                 speed(r, m + 28) >> 8, int(r[m] >= 128 or r[m + 1] == 4)])
                if r[m + 1] == 0 and not self.scene.sample(t - 1)[m]:
                    drops.append((t, r[m + 11]))
            self.assertEqual(items, expected, t)
            visits += len(items)
            if r[ITEM] & 128:
                held.append(t)
                self.assertEqual(word(r, 0x1E5D), word(self.scene.sample(t - 1), 0x1E5D), t)
            else:
                self.assertEqual(word(r, 0x1E5D), word(r, 0x09DD) - 128, t)
            self.assertEqual(word(r, 0x1E60), 1024, t)
        self.assertEqual(visits, 177)
        self.assertEqual(drops, [(291, 2), (721, 0), (787, 2)])
        self.assertEqual(held, [*range(349, 358), *range(763, 768)])

    def test_body_and_projectile_records_after_final_position_control(self):
        counts, changes = Counter(), defaultdict(list)
        for t, (_, _, actors, _, _, _) in self.final.items():
            r = self.scene.sample(t)
            self.assertEqual((word(r, FIRST), r[FIRST + 10]), (0x0201, 55), t)
            self.assertEqual(sorted(actors), [m for m in ACTORS if r[m]], t)
            for m, actual in sorted(actors.items()):
                counts[tuple(actual[:2])] += 1
                for i, (a, b) in enumerate(zip(actual, native(r, m), strict=True)):
                    if a != b:
                        changes[actual[0], i].append((t, m, a, b))
        self.assertEqual(counts, {
            (17, 0): 5, (17, 1): 208, (6, 0): 3, (6, 1): 404, (3, 0): 3, (3, 1): 401,
            (4, 0): 42, (4, 1): 290, (9, 0): 4, (9, 1): 341,
        })
        self.assertEqual(changes.pop((17, 12)), [
            (290, 0x0D58, 4, 0), (720, 0x0D58, 4, 0), (786, 0x0DD8, 4, 0),
        ])
        self.assertEqual(changes.pop((6, 12)), [
            (839, 0x0D98, 17, 0), *((t, 0x0D58, 16, 17) for t in range(905, 916)), (916, 0x0D58, 16, 0),
        ])
        self.assertEqual(changes.pop((4, 6)), [
            (397, 0x1358, 0, 1), (397, 0x13D8, 1, 0), (841, 0x1418, 1, 0),
            (841, 0x1458, 0, 1), (918, 0x13D8, 1, 0), (918, 0x1418, 0, 1),
        ])
        entries = ((397, 0x1358, 0x13D8), (840, 0x1398, 0x13D8), (841, 0x1418, 0x1458),
                   (917, 0x1318, 0x1398), (918, 0x13D8, 0x1418))
        self.assertEqual(changes.pop((4, 9)), [(t, m, 5, 4) for t, a, b in entries for m in (a, b)])
        self.assertEqual(dict(changes), {(17, 2): [(1120, 0x0D58, 217806, 216782)]})

    def test_first_patrol_step_is_independent_of_the_arc(self):
        m = 0x0D58
        for t, x, magnitude, remaining, latch in ((1119, 2128, 0, 1, 0), (1120, 2126, 2, 5, 1)):
            r = self.scene.sample(t)
            self.assertEqual((word(r, m + 5), r[m + 4], r[m + 15], r[m + 17], r[m + 19], r[m + 53]),
                             (x, 206, magnitude, 0x6D, remaining, latch))
            for run in (self.main, self.final):
                body = run[t][2][m]
                self.assertEqual((body[0], body[2], body[6], body[9]),
                                 (17, ((2128 + magnitude - LEFT) << 8) + 206, 1, remaining))

    def test_projection_reaches_the_first_lateral_spark(self):
        changed = defaultdict(list)
        for t, main in self.main.items():
            fixed = self.final[t]
            self.assertEqual(main[:2] + main[3:], fixed[:2] + fixed[3:], t)
            self.assertEqual(main[2].keys(), fixed[2].keys(), t)
            for m, a in main[2].items():
                b = fixed[2][m]
                self.assertEqual(a[:2] + a[4:], b[:2] + b[4:], (t, m))
                for i in (2, 3):
                    if a[i] != b[i]:
                        changed[a[0], i].append((t, m, a[i], b[i]))
        sparks = changed.pop((9, 3))
        self.assertEqual([(t, m, y - z) for t, m, y, z in sparks],
                         [(t, 0x1318, -64) for t in range(1042, 1121)])
        self.assertEqual([t for t, _, y, z in sparks if y >> 8 != z >> 8], [
            1045, 1047, 1052, 1057, 1062, 1067, 1069, 1074, 1079, 1084,
            1086, 1089, 1091, 1096, 1101, 1106, 1108, 1113, 1118,
        ])
        self.assertEqual({k: len(a) for k, a in changed.items()}, {(4, 2): 15, (4, 3): 21})
        self.assertEqual(changed[4, 2][0], (397, 0x1358, 184427, 184428))
        self.assertEqual(changed[4, 3][0], (397, 0x1358, 54473, 54505))


if __name__ == "__main__":
    unittest.main()
