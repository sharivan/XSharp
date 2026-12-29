"""P04. Sub-tanks, the arm shot, two trail readers per orbiter and Crablaster patrols."""
from collections import Counter, defaultdict
import os
from pathlib import Path
import unittest

import annotated_routines as asm
from native_x3_catfish_enemy_control import ACTORS, BIN, FIRST, PROGRAM, actor_fields, native, opening
from native_x3_catfish_replay import replay_tasks, vectors
from native_x3_catfish_scenes import FROST, load_scene, word
from native_x3_frost_schedule import INITIAL, from_pause
from test_x3_catfish_managed_arm import ROOT, speed
from test_x3_catfish_managed_fang_full import LEFT, buttons
from test_x3_catfish_managed_frost_earth import BEGIN, ITEM, ITEM_BYTES, SLOTS, player, point


WEAPONS = range(0x10D8, 0x1318, 64)
EFFECTS = range(0x1818, 0x1D18, 32)
END, CONTACT = 2759, 1416
CRAB = 0x0D58
ARM = 29
TRAIL = 50


def controls(image, scene, r):
    """Initialize with the CPU state at the end of pause. No later actor data enters the probe."""
    extra = [
        *(r[m + 58] for m in SLOTS), *(r[ITEM + i] for i in ITEM_BYTES),
        *(r[0x1198 + i] for i in (4, 7, 26, 27, 28, 29, 48, 58)), *(r[m + 48] for m in SLOTS),
        *(r[m + i] for m in EFFECTS for i in (0, 1, 4, 7)), *r[0x1FB7:0x1FBB], word(r, 0x09D6),
    ]
    header = opening(image, r, BEGIN, 0x1FC7, extra)
    held = set(vectors(FROST)) - {828}
    keys = []
    for t in range(BEGIN, END + 1):
        pad = scene.pad(t)
        value = buttons(pad & ~0x0400) | (8 if pad & 0x0400 else 0)
        keys.append(value | (65536 if t in held else 0))
    # Both runs retain the final Earth Commander arc projection. Only mode 3
    # reflects the X displacement of each managed patrol step.
    for mode, last in ((3, END), (1, CONTACT)):
        yield "stride " + " ".join(map(str, [*header, mode, *keys[:last - BEGIN + 1]]))


def parse(rows, t):
    def records(value):
        return [list(map(int, row.split())) for row in value.split("|") if row]

    prefix, actors, shields, items, rng, orbs, trails, tanks = next(rows).split(";")
    return (*actor_fields(prefix, actors, t), records(shields), records(items), int(rng),
            sorted(records(orbs)), sorted(records(trails)), list(map(int, tanks.split())))


def orb(r, m):
    variant = r[m + 11]
    values = [m, variant, *r[m + 1:m + 4], *point(r, m), speed(r, m + 26) >> 8, speed(r, m + 28) >> 8,
              r[m + 18], r[m + 55], r[m + 56], r[m + 48], r[m + 22]]
    # The flying core leaves the animation bytes from the previous weapon untouched.
    if variant or r[m + 2]:
        values.extend([r[m + 19], r[m + 15], r[m + 23] & 127, word(r, m + 20)])
    return values


def reader(r, m):
    x, y = word(r, m + 5), word(r, m + 8)
    if (x, y) != (0x7F00, 0x7F00):
        x -= LEFT
        y -= 896
    return [m, r[m + 11], int(bool(r[m + 14] & 128)), x, y, r[m + 18]]


@unittest.skipUnless(BIN and ROOT and os.environ.get(INITIAL) and os.environ.get("XSHARP_TEST_ROM_X3"),
                     "Requires X3 USA, Frost Shield, initial WRAM and private X3 enemy metadata")
class FrostStride(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        from managed_clock_control import run_control

        image = asm.load_game("X3")
        cls.scene = load_scene(ROOT, FROST)
        cls.pause = [cls.scene.sample(0)]
        for _, p in replay_tasks(image, cls.scene, 1, BEGIN - 1, vectors(FROST), prepare=from_pause):
            cls.pause.append(p.low())
        directory = Path(BIN).resolve(strict=True)
        inputs = [str(directory), *controls(image, cls.scene, cls.pause[-1])]
        rows = iter(run_control(directory, PROGRAM, inputs, x3_enemies=True))
        cls.walk, cls.original = (
            {t: parse(rows, t) for t in range(BEGIN, last + 1)} for last in (END, CONTACT))
        if next(rows, None) is not None:
            raise ValueError("Unexpected trailing response")

    def test_pause_headers_then_all_orbiters_and_trail_readers(self):
        for t, r in enumerate(self.pause):
            self.assertEqual([m for m in EFFECTS if word(r, m)], list(EFFECTS[:5 if t < 3 else 2]))
            self.assertEqual([word(r, m) for m in EFFECTS[2:5]], [256 if t < 3 else 0] * 3)
        orbiters, trails = Counter(), Counter()
        for t, row in self.walk.items():
            r = self.scene.sample(t)
            expected = [orb(r, m) for m in WEAPONS if r[m] and r[m + 10] == ARM]
            readers = [reader(r, m) for m in EFFECTS if r[m] and r[m + 10] == TRAIL]
            self.assertEqual(row[6], expected, t)
            self.assertEqual(row[7], readers, t)
            orbiters.update((v[0], v[1]) for v in expected)
            trails.update((v[0], v[1]) for v in readers)
        self.assertEqual(orbiters, {(0x10D8, 0): 48, (0x1118, 3): 78, (0x1158, 2): 76, (0x1198, 1): 77})
        self.assertEqual(trails, {(0x1858, 1): 51, (0x1878, 0): 50, (0x1898, 1): 49,
                                  (0x18B8, 0): 48, (0x18D8, 1): 50, (0x18F8, 0): 49})

    def test_health_reserves_and_player(self):
        base = self.scene.sample(0)
        changes, starts, pickups, count = [], [], [], 0
        for t, (_, fields, _, shields, items, rng, _, _, tanks) in self.walk.items():
            r = self.scene.sample(t)
            before = self.scene.sample(t - 1)
            expected = player(r, base)
            expected[14] = sum(r[m] != 0 and r[m + 10] == 13 for m in WEAPONS)
            self.assertEqual(fields, expected, t)
            self.assertEqual(len(shields), fields[14], t)
            self.assertEqual(rng, word(r, 0x09D6), t)
            self.assertEqual(tanks, [v & 31 for v in r[0x1FB7:0x1FBB]], t)
            if r[0x1FB7] != before[0x1FB7]:
                changes.append((t, tanks[0]))
            drops = []
            for m in range(ITEM, 0x1818, 48):
                if not r[m]:
                    continue
                self.assertEqual((m, r[m + 10]), (ITEM, 2))
                # +02=06 covers both the healing hold and the sub-tank cue.
                collected = r[m + 2] == 6 or r[m + 1] == 4
                drops.append([m, {0: 1, 2: 0}[r[m + 11]], int(bool(r[m + 1])), *point(r, m),
                              speed(r, m + 28) >> 8, int(collected)])
                if not before[m]:
                    starts.append((t, r[m + 11]))
                if r[m + 2] == 6 and before[m + 2] != 6:
                    pickups.append((t, r[m + 3]))
            self.assertEqual(items, drops, t)
            count += len(drops)
        self.assertEqual(count, 596)
        self.assertEqual(starts, [(291, 2), (721, 0), (787, 2), (1415, 0), (1570, 0), (2254, 0)])
        self.assertEqual(pickups, [(349, 2), (763, 2), (847, 0), (1489, 6), (1659, 6), (2498, 6)])
        self.assertEqual(changes, [(847, 1), (1489, 3), (1659, 5), (2498, 7)])

    def test_history_page_high_byte_reappears_on_the_next_shield(self):
        changes, count = [], 0
        for t, row in self.walk.items():
            r = self.scene.sample(t)
            slots = [m for m in WEAPONS if r[m] and r[m + 10] == 13]
            for m, shield in zip(slots, row[3], strict=True):
                expected = [13, r[m + 1], r[m + 2], *point(r, m), r[m + 58], r[m + 23] & 127, r[m + 19]]
                count += 1
                self.assertEqual(shield[:5] + shield[6:], expected[:5] + expected[6:], (t, m))
                if shield[5] != expected[5]:
                    changes.append((t, m, shield[5], expected[5]))
        self.assertEqual(count, 2849)
        self.assertEqual(changes, [(t, 0x1118, 2, 0xBA) for t in range(1426, 1496)])
        self.assertEqual(self.scene.sample(1126)[0x1118 + 58], 2)
        for t in range(1127, 1496):
            self.assertEqual(word(self.scene.sample(t), 0x1118 + 57), 0xBA00, t)
        self.assertEqual(self.walk[1496][3][1][5], 0)

    def test_bodies_rotor_defeat_and_ordinary_shots(self):
        counts, changes, phase = Counter(), defaultdict(list), {}
        for t, row in self.walk.items():
            r = self.scene.sample(t)
            self.assertEqual((word(r, FIRST), r[FIRST + 10]), (0x0201, 55), t)
            actors = row[2]
            self.assertEqual(sorted(actors), [m for m in ACTORS if r[m]], t)
            for m, actual in sorted(actors.items()):
                record = native(r, m)
                kind = r[m + 10]
                if kind == 6 and r[m + 1]:
                    if r[m + 1] == 4 and r[m + 39] == 128:
                        # +02 now selects a death step. The managed enum retains
                        # the last live movement phase in a separate field.
                        record[9:11] = [phase[m], {0: 1, 4: 3}[r[m + 2]]]
                    else:
                        phase[m] = record[9]
                if kind == 3 and r[m + 1] == 4 and r[m + 39] == 128:
                    record[9:11] = [r[m + 2], 1]
                counts[tuple(actual[:2])] += 1
                for field, (a, b) in enumerate(zip(actual, record, strict=True)):
                    if a != b:
                        changes[kind, field].append((t, m, a, b))
        self.assertEqual(counts, {
            (17, 0): 7, (17, 1): 1135, (6, 0): 5, (6, 1): 1649, (3, 0): 5, (3, 1): 1629,
            (4, 0): 148, (4, 1): 1142, (9, 0): 12, (9, 1): 1063,
        })

        def span(first, last, m, a, b):
            return [(t, m, a, b) for t in range(first, last + 1)]

        self.assertEqual(changes.pop((17, 12)), [
            (290, 0x0D58, 4, 0), (720, 0x0D58, 4, 0), (786, 0x0DD8, 4, 0),
            (1414, 0x0D58, 4, 0), (1569, 0x0DD8, 4, 0), (2253, 0x0DD8, 2, 0),
        ])
        self.assertEqual(changes.pop((6, 12)), [
            (839, 0x0D98, 17, 0), *span(905, 915, 0x0D58, 16, 17), (916, 0x0D58, 16, 0),
            *span(1594, 1695, 0x0D58, 16, 17), *span(1815, 1916, 0x0D58, 16, 15),
            *span(2036, 2042, 0x0D58, 16, 17), *span(2043, 2054, 0x0D58, 16, 0),
            *span(2055, 2059, 0x0D58, 16, 1),
        ])
        self.assertEqual(changes.pop((9, 6)), sorted([
            *span(1396, 1492, 0x13D8, 1, 0), *span(1396, 1492, 0x1418, 1, 0),
            *span(2099, 2195, 0x1318, 0, 1), *span(2099, 2162, 0x1358, 0, 1),
        ]))
        self.assertEqual(changes.pop((4, 6)), [
            (397, 0x1358, 0, 1), (397, 0x13D8, 1, 0), (841, 0x1418, 1, 0),
            (841, 0x1458, 0, 1), (918, 0x13D8, 1, 0), (918, 0x1418, 0, 1),
        ])
        entries = ((397, 0x1358, 0x13D8), (840, 0x1398, 0x13D8), (841, 0x1418, 0x1458),
                   (917, 0x1318, 0x1398), (918, 0x13D8, 0x1418))
        self.assertEqual(changes.pop((4, 9)), [
            *((t, m, 5, 4) for t, a, b in entries for m in (a, b)),
            (2059, 0x1318, 3, 2), (2059, 0x1358, 7, 6), (2059, 0x1398, 3, 2), (2059, 0x13D8, 7, 6),
        ])
        active = changes.pop((4, 2))
        self.assertEqual([(t, m, x - y) for t, m, x, y in active],
                         [(t, m, -1) for t in range(2045, 2059) for m in (0x1318, 0x1398)])
        self.assertEqual(dict(changes), {})

    def test_the_patrol_sign_alone_advances_the_hit_and_changes_the_drop(self):
        unequal = defaultdict(list)
        for t, original in self.original.items():
            reflected = self.walk[t]
            for i, (a, b) in enumerate(zip(original, reflected, strict=True)):
                if a != b:
                    unequal[i].append(t)
            if 1120 <= t <= 1395:
                a, b = (run[2][CRAB] for run in (original, reflected))
                self.assertEqual(a[2] + b[2], 2 * ((2128 - LEFT) * 256 + 206), t)
        self.assertEqual(dict(unequal), {
            2: list(range(1120, 1417)), 3: list(range(1395, 1417)),
            4: list(range(1396, 1417)), 5: list(range(1396, 1415)),
        })
        for run, x, hit, large in ((self.original, 2152, 1395, 0), (self.walk, 2104, 1414, 1)):
            body = run[hit][2][CRAB]
            self.assertEqual((body[2], body[4], body[15]), ((x - LEFT) * 256 + 206, 0, 1))
            self.assertEqual(run[hit][3][0][1], 6)
            self.assertEqual(run[hit + 1][4][0][:4], [ITEM, large, 0, (x - LEFT) * 256])
            self.assertNotIn(CRAB, run[hit + 1][2])
        self.assertEqual((self.original[1396][5], self.walk[1396][5]), (17289, 59788))
        self.assertEqual(self.original[1415][5], self.walk[1415][5])


if __name__ == "__main__":
    unittest.main()
