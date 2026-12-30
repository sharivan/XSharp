"""P04. Four Catfish placements and both enemy pools from the Tornado Fang starting state."""
from collections import Counter, defaultdict
import os
from pathlib import Path
import unittest

import annotated_routines as asm
from native_x3_catfish_enemy_control import ACTORS, BIN, FIRST, PROGRAM, native, opening, parse
from test_x3_catfish_managed_arm import ROOT, TORNADO, load_scene, speed, word
from test_x3_catfish_managed_fang_admission import SLOTS, observed
from test_x3_catfish_managed_fang_full import END, buttons


def controls(image, scene):
    """After the initial row, only P1 buttons come from the recording."""
    r = scene.sample(0)
    if (word(r, 0x09DA) != 0x0200 or r[0x0A0B] or any(word(r, m) for m in (*SLOTS, *ACTORS))
            or speed(r, 0x09F2) or speed(r, 0x09F4)
            or (word(r, 0x09DD), word(r, 0x09E0)) != (1424, 1167)
            or (word(r, FIRST), r[FIRST + 10]) != (0x0201, 55)):
        raise ValueError("Expected an idle buster and one occupied background slot")
    header = opening(image, r, 1, 0x1FC9)
    pads = [buttons(scene.pad(t)) for t in range(1, END + 1)]
    for mode in (0, 1, 2):
        yield "fang " + " ".join(map(str, [*header, mode, *pads]))


@unittest.skipUnless(BIN and ROOT and os.environ.get("XSHARP_TEST_ROM_X3"),
                     "Requires X3 USA, Tornado Fang and private X3 enemy metadata")
class CatfishEarth(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        from managed_clock_control import run_control

        cls.scene = load_scene(ROOT, TORNADO)
        directory = Path(BIN).resolve(strict=True)
        inputs = [str(directory), *controls(asm.load_game("X3"), cls.scene)]
        rows = iter(run_control(directory, PROGRAM, inputs, x3_enemies=True))
        cls.main, cls.final, cls.no_carry = (
            {t: parse(rows, t) for t in range(1, END + 1)} for _ in range(3))
        if next(rows, None) is not None:
            raise ValueError("Unexpected trailing response")

    def test_player_and_pool_occupancy_from_the_initial_state(self):
        base = self.scene.sample(0)
        counts, changes = Counter(), []
        for t, (_, fields, actors) in self.main.items():
            r = self.scene.sample(t)
            player, _ = observed(r, base)
            self.assertEqual(fields[1:], [*player[1:], r[0x09FF], r[0x0A0B]], t)
            if fields[0] != player[0]:
                changes.append((t, fields[0], player[0]))
            self.assertEqual((word(r, 0x09DD) - word(r, 0x1E5D), word(r, 0x1E60)), (128, 1024), t)
            self.assertEqual((word(r, FIRST), r[FIRST + 10]), (0x0201, 55), t)
            self.assertEqual(set(actors), {m for m in ACTORS if r[m]}, t)
            for m, actor in actors.items():
                self.assertEqual(actor[:2], [r[m + 10], int(r[m + 1] != 0)], (t, m))
                counts[tuple(actor[:2])] += 1
        self.assertEqual(changes, [(784, 15, 16), (1820, 15, 16)])
        self.assertEqual(counts, {
            (17, 0): 3, (17, 1): 526, (6, 0): 4, (6, 1): 524, (3, 0): 4, (3, 1): 520,
            (4, 0): 48, (4, 1): 348, (9, 0): 7, (9, 1): 543,
        })

    def test_fields_with_the_last_projection(self):
        changes = defaultdict(list)
        for t, (_, _, actors) in self.final.items():
            r = self.scene.sample(t)
            for m in sorted(actors):
                actor = actors[m]
                for field, (actual, expected) in enumerate(zip(actor, native(r, m), strict=True)):
                    if actual != expected:
                        changes[actor[0], field].append((t, m, actual, expected))

        def interval(lo, hi, slot, a, b):
            return [(t, slot, a, b) for t in range(lo, hi + 1)]

        # The managed angle represents a live sweep. Outside that phase,
        # +$36 can retain its old value or serve as the initial support flag.
        self.assertEqual(changes.pop((6, 12)), [
            *interval(1355, 1412, 0x0DD8, 0, 1), (1419, 0x0D98, 17, 0),
            *interval(1476, 1533, 0x0DD8, 16, 15), (1534, 0x0DD8, 16, 0),
            *interval(1712, 1770, 0x0D58, 0, 1), *interval(1834, 1879, 0x0D58, 16, 17), (1880, 0x0D58, 16, 0),
        ])
        self.assertEqual(changes.pop((17, 12)), [(1538, 0x0E18, 6, 0)])
        # Direction is separate from the lateral spark's signed velocity.
        self.assertEqual(changes.pop((9, 6)), sorted([
            *interval(1365, 1434, 0x1398, 1, 0), *interval(1365, 1461, 0x13D8, 1, 0),
            *interval(1485, 1516, 0x1318, 1, 0),
        ]))
        self.assertEqual(changes.pop((4, 9)), [
            (1535, 0x1318, 6, 5), (1535, 0x1398, 6, 5), (1536, 0x13D8, 5, 4),
            (1536, 0x1418, 5, 4), (1882, 0x1358, 5, 4), (1882, 0x1398, 5, 4),
        ])
        self.assertEqual(changes.pop((4, 6)), [
            (1536, 0x13D8, 1, 0), (1536, 0x1418, 0, 1), (1882, 0x1358, 0, 1), (1882, 0x1398, 1, 0),
        ])
        self.assertEqual(dict(changes), {})

    def test_last_projection_and_subpixel_carry_reach_the_next_reservation(self):
        patched, carry = {}, []
        for t, main in self.main.items():
            corrected = self.final[t]
            truncated = self.no_carry[t]
            for other in (main, truncated):
                self.assertEqual(other[:2], corrected[:2], t)
                self.assertEqual(other[2].keys(), corrected[2].keys(), t)
            for m in sorted(corrected[2]):
                a, b, c = (series[2][m] for series in (main, corrected, truncated))
                if a != b:
                    self.assertEqual(a[:2] + a[4:], b[:2] + b[4:], (t, m))
                    self.assertEqual(a[0], 4)
                    self.assertEqual((a[2] >> 8, a[3] >> 8), (b[2] >> 8, b[3] >> 8))
                    patched[t, m] = tuple(v & 255 for v in (*a[2:4], *b[2:4]))
                if b != c:
                    self.assertEqual(c, [*b[:2], b[2] - 1, *b[3:]], (t, m))
                    carry.append((t, m))
        self.assertEqual(patched, {
            **{(t, 0x1418): (0, 176, 25, 151) for t in (1536, 1793, 1794)},
            **{(t, 0x1358): (231, 7, 232, 7) for t in (1882, 1980, 1981)},
            **{(t, 0x1398): (96, 192, 232, 7) for t in (1882, 1980, 1981)},
        })
        self.assertEqual(carry, [(t, m) for t in (1882, 1980, 1981) for m in (0x1358, 0x1398)])
