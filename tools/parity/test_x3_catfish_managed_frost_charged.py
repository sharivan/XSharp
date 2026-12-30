"""P02 and P04. The X3 charged Frost Shield, its detached child and the two player hits."""
from collections import Counter, defaultdict
import os
from pathlib import Path
import unittest

import annotated_routines as asm
from native_x3_catfish_enemy_control import ACTORS, BIN, PROGRAM
from native_x3_catfish_replay import replay_tasks, vectors
from native_x3_catfish_scenes import FROST, load_scene, word
from native_x3_frost_detached_damage import BODY, FIRST, HELD, ICE, ITEM, LAST, outcome
from native_x3_frost_schedule import INITIAL, from_pause
from test_x3_catfish_managed_arm import ROOT, speed
from test_x3_catfish_managed_fang_full import buttons
from test_x3_catfish_managed_frost_earth import BEGIN, player, point
from test_x3_catfish_managed_frost_stride import END, WEAPONS, controls, parse


LIMIT = 3277
ORIGINAL, CHILD, LATE, BOTH = "charged-control", "charged-child", "charged-late", "charged"
GUN = ((2760, 2760), (2842, 3182), (3508, 3508), (3514, 3592), (3819, 3819),
       (3962, 3970), (3977, 4150), (4573, 4992), (5294, 5408))


def visits(*periods):
    return [t for a, b in periods for t in range(a, b + 1)]


def variants(image, scene, start):
    # Reuse the exact earlier startup, marker, arm and patrol inputs up to
    # the last ordinary observation. The remaining inputs are still just
    # controller edges and the previously measured hold schedule.
    tag, _, prefix = next(controls(image, scene, start)).partition(" ")
    if tag != "stride":
        raise ValueError("Expected the walking control")
    held = set(vectors(FROST))
    tail = []
    for t in range(END + 1, LAST + 1):
        pad = scene.pad(t)
        keys = buttons(pad & ~0x0400) | (8 if pad & 0x0400 else 0)
        tail.append(str(keys | (65536 if t in held else 0)))
    for label in (ORIGINAL, CHILD, LATE, BOTH):
        limit = LAST if label == BOTH else LIMIT
        yield label, limit, " ".join((label, prefix, *tail[:limit - END]))


def drops(r):
    return [[m, {0: 1, 2: 0}[r[m + 11]], int(bool(r[m + 1])), *point(r, m), speed(r, m + 28) >> 8,
             int(r[m + 2] == 6)]
            for m in range(ITEM, 0x1818, 48) if r[m]]


def occupancy(r):
    return {m: [r[m + 10], int(r[m + 1] != 0)] for m in ACTORS if r[m]}


def stock(r, base):
    fields = player(r, base)
    fields[14] = sum(r[m] != 0 and r[m + 10] in (13, 22, 33) for m in WEAPONS)
    return fields


def differences(left, right):
    result = defaultdict(list)
    for t in range(BEGIN, LIMIT + 1):
        for i, (a, b) in enumerate(zip(left[t], right[t], strict=True)):
            if a != b:
                result[i].append(t)
    return dict(result)


@unittest.skipUnless(BIN and ROOT and os.environ.get(INITIAL) and os.environ.get("XSHARP_TEST_ROM_X3"),
                     "Requires X3 USA, Frost Shield, initial WRAM and private X3 enemy metadata")
class FrostCharged(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        from managed_clock_control import run_control

        image = asm.load_game("X3")
        cls.scene = load_scene(ROOT, FROST)
        for _, p in replay_tasks(image, cls.scene, 1, BEGIN - 1, vectors(FROST), prepare=from_pause):
            start = p.low()
        directory = Path(BIN).resolve(strict=True)
        records = list(variants(image, cls.scene, start))
        cls.runs = {}
        for pair in (records[:2], records[2:]):
            packet = [str(directory), *(line for _, _, line in pair)]
            rows = iter(run_control(directory, PROGRAM, packet, x3_enemies=True))
            for label, last, _ in pair:
                cls.runs[label] = {t: parse(rows, t) for t in range(BEGIN, last + 1)}
            if next(rows, None) is not None:
                raise ValueError("Unexpected trailing response")
        cls.full = cls.runs[BOTH]

    def test_late_pass_and_first_child_visit_separately_and_together(self):
        for a, b in ((ORIGINAL, LATE), (CHILD, BOTH)):
            early, late = self.runs[a], self.runs[b]
            delta = differences(early, late)
            self.assertEqual(delta.pop(1), [3276, 3277])
            self.assertEqual(delta.pop(5), [2837, 2903, 2973, 3018, 3139, 3191])
            self.assertEqual(delta.pop(8), visits((2923, 2923), (3041, 3165)))
            self.assertEqual({k: len(v) for k, v in delta.items()}, {2: 103, 3: 91, 4: 110})
            self.assertEqual([delta[k][0] for k in (2, 3, 4)], [2836, 2836, 2837])
            self.assertEqual((early[2836][2][BODY][4], late[2836][2][BODY][4], late[2837][2][BODY][4]),
                             (0, 12, 0))
            self.assertEqual((early[2923][8][0], late[2923][8][0]), (11, 9))
            self.assertEqual((early[3041][8][0], late[3041][8][0]), (12, 13))
        for a, b, end in ((ORIGINAL, CHILD, 3276), (LATE, BOTH, 3275)):
            delayed, same = self.runs[a], self.runs[b]
            self.assertEqual(differences(delayed, same), {1: [3166], 3: visits((3166, end))})
            self.assertEqual((delayed[3166][1][14], same[3166][1][14]), (1, 2))
            self.assertEqual((delayed[3167][3][1][5], same[3167][3][1][5]), (180, 179))

    def test_motion_recoil_protection_and_shot_timer(self):
        changed, hurting, immune, hp, reserve = defaultdict(list), [], [], [], []
        base = self.scene.sample(0)
        for t, (_, fields, _, shields, _, _, _, _, meters) in self.full.items():
            r, prior = self.scene.sample(t), self.scene.sample(t - 1)
            expected = stock(r, base)
            for i, (a, b) in enumerate(zip(fields, expected, strict=True)):
                if a != b:
                    changed[i].append(t)
            self.assertEqual(fields[14], len(shields), t)
            self.assertEqual(meters[:5], [*(v & 31 for v in r[0x1FB7:0x1FBB]), r[0x0A43]], t)
            if meters[4]:
                immune.append(t)
            if meters[5]:
                hurting.append(t)
            if r[0x09FF] != prior[0x09FF]:
                hp.append((t, fields[15]))
            if r[0x1FB7] != prior[0x1FB7]:
                reserve.append((t, meters[0]))
        self.assertEqual(hurting, visits((3182, 3212), (3561, 3590)))
        self.assertEqual([t for t in hurting if self.scene.sample(t)[0x09DA] != 14], [3182])
        self.assertEqual(immune, visits((3213, 3272), (3591, 3650)))
        self.assertEqual(hp, [(353, 20), (357, 21), (767, 22), (3182, 20), (3560, 17),
                              (3966, 18), (3970, 19), (4039, 20), (4043, 21), (4367, 22)])
        self.assertEqual(reserve, [(847, 1), (1489, 3), (1659, 5), (2498, 7), (2863, 9),
                                   (2924, 11), (3041, 13), (3166, 14)])
        self.assertEqual(changed.pop(0), visits(*GUN))
        self.assertEqual(changed.pop(1), [3182])
        self.assertEqual(changed.pop(2), [3182])
        self.assertEqual(self.full[3182][1][1:3], [-35328, -131072])
        self.assertEqual(stock(self.scene.sample(3182), base)[1:3], [0, -152320])
        self.assertEqual(changed.pop(14), visits((5057, 5108), (5463, 5470)))
        self.assertEqual({i: (len(v), v[0]) for i, v in changed.items()}, {
            5: (414, 5058), 6: (212, 5058), 7: (156, 5078), 8: (106, 5078),
            9: (106, 5078), 10: (88, 5198), 11: (88, 5198)})

    def test_shield_state_launch_position_and_weapon_column(self):
        totals, differences = Counter(), defaultdict(list)
        extra = []
        for t, row in self.full.items():
            r, shields = self.scene.sample(t), row[3]
            slots = [m for m in WEAPONS if r[m] and r[m + 10] in (13, 22, 33)]
            for shield in shields:
                totals[shield[0]] += 1
                if shield[0] == 33:
                    # ID selected by INativeWeaponAttack, result of TryReceiver02
                    # and the same receiver's cell at the native child column.
                    self.assertEqual(shield[8:], [22, 15, 9], t)
            if len(shields) != len(slots):
                self.assertFalse(slots, t)
                self.assertEqual([a[0] for a in shields], [22, 33] if t < 5200 else [22])
                extra.append(t)
                continue
            for m, shield in zip(slots, shields, strict=True):
                timer = r[m + 58] if r[m + 10] == 13 else word(r, m + 58)
                expected = [r[m + 10], r[m + 1], r[m + 2], *point(r, m), timer, r[m + 23] & 127, r[m + 19]]
                for i, (a, b) in enumerate(zip(shield[:8], expected, strict=True)):
                    if a != b:
                        differences[m, i].append((t, a - b))
        self.assertEqual(totals, {13: 3014, 22: 1739, 33: 243})
        self.assertEqual(extra, visits((5057, 5108), (5463, 5470)))
        self.assertEqual(differences.pop((ICE, 5)), [(t, 2 - 186) for t in range(1426, 1496)])
        self.assertEqual(differences.pop((HELD, 1)), [(t, -4) for t in visits((2837, 3165), (3935, 4116))])
        self.assertEqual(differences.pop((ICE, 3)), [(t, 4 << 8) for t in range(3166, 3276)])
        self.assertEqual(differences.pop((HELD, 2)), [(5056, -1), (5462, -1)])
        self.assertEqual(differences.pop((ICE, 2)), [(5056, -1)])
        self.assertEqual({k: (len(v), v[0]) for k, v in differences.items()}, {
            (HELD, 3): (33, (3146, -256)), (HELD, 4): (31, (3146, -256))})

    def test_rotor_exit_enemy_pool_and_health_drop_order(self):
        active, rng, item_count = [], [], []
        total = Counter()
        for t, row in self.full.items():
            r = self.scene.sample(t)
            actual = {m: v[:2] for m, v in row[2].items()}
            expected = occupancy(r)
            total.update(managed=len(actual), original=len(expected), items=len(row[4]))
            if actual != expected:
                active.append(t)
            if row[5] != word(r, 0x09D6):
                rng.append(t)
            original = drops(r)
            if len(row[4]) != len(original):
                self.assertFalse(original, t)
                self.assertEqual(row[4][0][:2], [ITEM, 0], t)
                item_count.append(t)
            else:
                self.assertEqual(row[4], original, t)
        self.assertEqual(total, dict(managed=13478, original=13625, items=914))
        self.assertEqual(active, visits((2972, 2974), (4466, 4466), (5033, 5121)))
        self.assertEqual(rng, list(range(FIRST, LAST + 1)))
        self.assertEqual(item_count, visits((5033, 5129)))
        rotor = self.full[2972][2]
        native = occupancy(self.scene.sample(2972))
        self.assertEqual((rotor[0x1318][:2], native.get(0x1318)), ([3, 1], None))
        for m in (0x1418, 0x1458):
            self.assertEqual((rotor.get(m), native[m]), (None, [4, 0]))
        self.assertEqual((self.full[5032][2][BODY][4], self.scene.sample(5032)[BODY + 39] & 127), (0, 3))
        self.assertEqual((self.full[5032][5], word(self.scene.sample(5032), 0x09D6)), (0x9786, 0x18CD))
        # The incoming Earth Commander takes the earlier free body slot.
        self.assertEqual(self.full[5059][2][BODY][:2], [6, 0])
        self.assertEqual(occupancy(self.scene.sample(5059))[BODY + 64], [6, 0])

    def test_one_damage_column_explains_all_remaining_rng_words_and_the_earlier_body_slot(self):
        _, shifted = outcome(ROOT, change_column=True)
        base, residual = self.scene.sample(0), defaultdict(list)
        for t, r in enumerate(shifted, FIRST):
            _, fields, actors, shields, items, rng, _, _, meters = self.full[t]
            self.assertEqual(rng, word(r, 0x09D6), t)
            self.assertEqual({m: v[:2] for m, v in actors.items()}, occupancy(r), t)
            self.assertEqual(items, drops(r), t)
            self.assertEqual(meters[:4], [v & 31 for v in r[0x1FB7:0x1FBB]], t)
            for i, (a, b) in enumerate(zip(fields, stock(r, base), strict=True)):
                if a != b:
                    residual[i].append(t)
            slots = [m for m in WEAPONS if r[m] and r[m + 10] in (13, 22, 33)]
            if t == 5108:
                self.assertFalse(slots)
                self.assertEqual([v[:3] for v in shields], [[22, 10, 1], [33, 10, 1]])
                continue
            for m, record in zip(slots, shields, strict=True):
                expected = [r[m + 10], r[m + 1], r[m + 2], *point(r, m), word(r, m + 58), r[m + 23] & 127, r[m + 19]]
                for i, (a, b) in enumerate(zip(record[:8], expected, strict=True)):
                    if a != b:
                        residual[m, i].append(t)
        self.assertEqual(residual.pop(14), [5108])
        self.assertEqual(residual.pop(5), visits((5109, 5471)))
        self.assertEqual(residual.pop(0), visits((5294, 5408)))
        self.assertEqual(residual.pop(6), [5109, 5129, 5189, 5249])
        self.assertEqual(residual.pop(7), [5129, 5189, 5249])
        self.assertEqual(residual.pop(10), [5249])
        self.assertEqual(residual.pop(11), [5249])
        self.assertEqual(residual.pop((HELD, 2)), [5107])
        self.assertEqual(residual.pop((ICE, 2)), [5107])
        for index in (3, 4):
            self.assertEqual(residual.pop((HELD, index)), [5295, 5339])
        self.assertEqual({k: len(v) for k, v in residual.items()}, {8: 164, 9: 304})
        self.assertEqual((self.full[5294][1][5], shifted[5294 - FIRST][0x0A2F], self.scene.sample(5294)[0x0A2F]),
                         (183, 184, 201))
