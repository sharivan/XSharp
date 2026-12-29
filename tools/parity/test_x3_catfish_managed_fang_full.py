"""P04. One Tornado Fang run with shoulder selection, two markers and a return visit."""
from collections import Counter, defaultdict
import os
from pathlib import Path
import unittest

import annotated_routines as asm
from native_probe import Probe
from native_x3_frost_post import catfish
from test_x3_catfish_managed_arm import ROOT, TORNADO, keys, load_scene, speed, stock, word
from test_x3_catfish_managed_crablaster import (
    BIN, BODY, PROGRAM, SECOND, THIRD, events, native_bodies, native_children, parse,
)
from test_x3_catfish_managed_fang_admission import RETAINED, SLOTS, observed
from test_x3_crablaster_charged import markers


END, EARLY_END = 2035, 1870
LEFT = 1280


def grid(image, r):
    """Query 72 columns of foreground including the upper spark paths."""
    p = Probe(image, db=6, d=0x09D8)
    p._ram.update(catfish(image))
    p._ram.update({0x7E0000 + k: v for k, v in enumerate(r)})
    for y in range(96, 321, 16):
        delta_y = y - 256
        dy = max(-128, delta_y)
        p.put(0x09E0, word(r, 0x09E0) + delta_y - dy, 2)
        p.put(0x0A02, dy)
        for x in range(16, 1153, 16):
            delta_x = x - 144
            dx = max(-128, min(112, delta_x))
            p.put(0x09DD, word(r, 0x09DD) + delta_x - dx, 2)
            p.put(0x0A01, dx)
            p.run(0x04BE53)
            yield p.a & 63


def buttons(value):
    return keys(value & ~48) | (256 if value & 32 else 0) | (512 if value & 16 else 0)


def entry(image, scene):
    r = scene.sample(0)
    if (word(r, 0x09DA) != 0x0200 or r[0x0A0B] or any(word(r, m) for m in SLOTS)
            or speed(r, 0x09F2) or speed(r, 0x09F4)
            or (word(r, 0x09DD), word(r, 0x09E0)) != (1424, 1167)):
        raise ValueError("Expected an idle buster, three free slots and the Catfish starting position")
    # The earlier occupants are outside this test. Only vacant-slot fractions
    # are imported. The two ROM records and camera scanner supply positions.
    prior = []
    for t, address in ((1298, BODY), (1363, SECOND), (1731, THIRD)):
        row = scene.sample(t)
        if row[address]:
            raise ValueError("Reserved body slot was already active")
        prior.append((row[address + 4], row[address + 7]))
    if prior != [(0, 64), (0, 0), (107, 217)]:
        raise ValueError("Unexpected body fractions")
    first, second = markers(image)
    cells = list(grid(image, r))
    if Counter(cells) != {0: 590, 59: 490}:
        raise ValueError("Unexpected Catfish foreground")
    return [
        1, r[0x09CC], word(r, 0x09DD) & 15, r[0x09DC], word(r, 0x09E0) & 15, r[0x09DF],
        r[0x09E9] & 64, r[0x0A27], word(r, 0x1FC9) & 16383, 0, *stock(r),
        *(r[m + i] for m in SLOTS for i in RETAINED), 144, r[0x09FF],
        first.x - LEFT, prior[0][1], second.x - LEFT, prior[1][1], *prior[2], *cells,
    ]


def controls(image, scene):
    first = entry(image, scene)
    rows = list(events(scene, 1, END, buttons))
    for mode, last in ((0, END), (3, EARLY_END)):
        yield " ".join(map(str, [*first, mode, *(value for row in rows[:last] for value in row)]))


@unittest.skipUnless(BIN and ROOT and os.environ.get("XSHARP_TEST_ROM_X3"),
                     "Requires X3 USA, Tornado Fang and a local build with Crablaster metadata")
class FullDrill(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        from managed_clock_control import run_control

        scene = cls.scene = load_scene(ROOT, TORNADO)
        directory = Path(BIN).resolve(strict=True)
        records = [str(directory), *controls(asm.load_game("X3"), scene)]
        rows = iter(run_control(directory, PROGRAM, records, x3_enemies=True))
        cls.main, cls.early = (
            {t: parse(rows, t, full=True) for t in range(1, n + 1)} for n in (END, EARLY_END))
        if next(rows, None) is not None:
            raise ValueError("Unexpected trailing response")

    def test_player_and_weapon_changes_without_restarting(self):
        counts, diff = Counter(), defaultdict(list)
        base = self.scene.sample(0)
        for t, (_, fields, shots, _, _) in self.main.items():
            row = self.scene.sample(t)
            self.assertEqual((word(row, 0x09DD) - word(row, 0x1E5D), word(row, 0x1E60)), (128, 1024), t)
            player, expected = observed(row, base)
            self.assertEqual(fields[1:], [*player[1:], row[0x09FF], row[0x0A0B]], t)
            self.assertEqual(fields[-1], 16 if 134 <= t < 1949 else 0, t)
            if fields[0] != player[0]:
                diff["timer"].append((t, fields[0], player[0]))
            for actual, wanted in zip(shots, expected, strict=True):
                counts[wanted[0]] += 1
                if wanted[0] == 14:
                    self.assertEqual(actual, wanted, t)
                else:
                    for i, (x, y) in enumerate(zip(actual, wanted, strict=True)):
                        if x != y:
                            diff[i].append(t)
        self.assertEqual(counts, {14: 1152, 23: 484})
        self.assertEqual(dict(diff), {
            "timer": [(784, 15, 16), (1820, 15, 16)],
            2: [*range(788, 827), 854, 891, 1046, 1057, 1126, 1176, 1179, *range(1824, 1845)],
            3: [854, 891, 1046, 1126, 1176, 1179, *range(1839, 1845)],
            6: [1046, 1126], 11: list(range(1046, 1203)),
        })

    def test_two_markers_one_return_and_seven_children(self):
        lives, children = defaultdict(list), Counter()
        for t, (_, _, _, actors, shots) in self.main.items():
            row = self.scene.sample(t)
            expected = native_bodies(row, LEFT)
            if t == 1538:
                self.assertEqual((actors[SECOND][3], expected[SECOND][3]), (6, 0))
                expected[SECOND][3] = 6
            self.assertEqual(actors, expected, t)
            self.assertEqual(shots, native_children(row, LEFT), t)
            for m in actors:
                lives[m].append(t)
            children.update(shots.keys())
        self.assertEqual(dict(lives), {
            BODY: list(range(1300, 1516)), SECOND: list(range(1365, 1539)), THIRD: list(range(1733, 1869)),
        })
        self.assertEqual(children, {
            0x1398: 167, 0x13D8: 97, 0x1498: 97, 0x14D8: 80, 0x1318: 32, 0x1358: 70,
        })

    def test_existing_charged_drill_belongs_after_the_receiver(self):
        changed = []
        for t, early in self.early.items():
            main = self.main[t]
            self.assertEqual(early[:3], main[:3], t)
            self.assertEqual(early[4], main[4], t)
            if early[3] != main[3]:
                changed.append(t)
        self.assertEqual(changed, list(range(1850, 1869)))
        for data, hit, death in ((self.main, 1851, 1868), (self.early, 1850, 1867)):
            self.assertEqual(data[hit - 1][3][THIRD][:2], [12, 0])
            self.assertEqual(data[hit][3][THIRD][:2], [6, 16])
            self.assertEqual(data[death - 1][3][THIRD][:2], [6, 0])
            self.assertEqual(data[death][3][THIRD][0], 0)
            self.assertEqual(data[death][3][THIRD][11], 1)
            self.assertNotIn(THIRD, data[death + 1][3])
