"""P02 and B167. A surviving receiver and the outgoing detached Frost Shield."""

from collections import defaultdict
from dataclasses import dataclass
from pathlib import Path
import unittest

import annotated_routines as asm
from native_x3_b167_child import instrument
from native_x3_catfish_replay import replay_tasks, vectors
from native_x3_catfish_scenes import FROST, load_scene, word
from native_x3_frost_detached_damage import BODY, FIRST, HELD, ICE, LAST
from native_x3_frost_schedule import from_pause
from test_x3_b167_frost_managed import AVAILABLE, B2
from test_x3_catfish_managed_arm import ROOT, speed
from test_x3_catfish_managed_frost_charged import BEGIN, BOTH, WEAPONS, drops, occupancy, stock, variants, visits
from test_x3_catfish_managed_frost_earth import point
from test_x3_catfish_managed_frost_rotor import CONTROL
from test_x3_catfish_managed_frost_stride import parse


@dataclass
class Run:
    rows: dict
    contacts: list
    effects: dict
    fragments: list


def record(line):
    kind, *values = line.split()
    return kind, *map(int, values)


def read_trial(lines, trial):
    result = Run({}, [], {}, [])
    for t in range(BEGIN, LAST + 1):
        line = next(lines)
        while line[0] in "@!#%&~":
            kind, index, observed, *values = record(line)
            if (index, observed) != (trial, t):
                raise ValueError("Wrong detached-child trial or visit")
            if kind == "&":
                if t in result.effects:
                    raise ValueError("Duplicate fragment count")
                result.effects[t] = tuple(values)
            elif kind == "~":
                result.fragments.append((t, *values))
            else:
                result.contacts.append((kind, t, *values))
            line = next(lines)
        if t >= FIRST - 1:
            prefix, older = line.rsplit(";", 1)
            if older:
                raise ValueError("Unexpected rotor intervention on the final detached hit")
            result.rows[t] = parse(iter([prefix]), t)
    return result


@unittest.skipUnless(AVAILABLE, "Requires private X3 USA, Frost recording, initial WRAM and b278f85d Earth projection")
class DetachedChild(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        from managed_clock_control import run_control

        image = asm.load_game("X3")
        cls.scene = load_scene(ROOT, FROST)
        for _, p in replay_tasks(image, cls.scene, 1, BEGIN - 1, vectors(FROST), prepare=from_pause):
            start = p.low()
        packet, = (s for name, end, s in variants(image, cls.scene, start) if name == BOTH and end == LAST)
        directory = Path(B2).resolve(strict=True)
        records = [str(directory)] + [CONTROL + " " + packet.partition(" ")[2]] * 5
        lines = iter(run_control(directory, "#define X3_B167\n" + instrument(), records, x3_enemies=True))
        cls.direct = [record(next(lines)) for _ in range(6)]
        cls.runs = [read_trial(lines, n) for n in range(1, 6)]
        if next(lines, None) is not None:
            raise ValueError("Extra detached-child trial")

    def test_contact_maps_the_two_live_phases_differently(self):
        # child, lethal, routine, phase, can damage again
        self.assertEqual(self.direct[:4], [
            ("=", 0, 0, 8, 0, 0), ("=", 0, 1, 6, 4, 1),
            ("=", 1, 0, 6, 12, 0), ("=", 1, 1, 6, 12, 0),
        ])
        # Mode 8 calls Remove(false) on both inputs. The real CPU clears
        # the phase in its receiver. The flight trial alters only the mode.
        self.assertEqual(self.direct[4:], [("+", phase, 10, 0, 1, 0, 17, 23) for phase in (0, 12)])

    def test_one_receiver_debit_then_no_more_hits(self):
        for n, run in enumerate(self.runs, 1):
            hp = 3 if n in (2, 4, 5) else 0
            self.assertEqual(run.contacts, [
                ("@", 5032, BODY, 12, 15, 9, ICE, 22, 5, 1, 2, 12),
                ("!", 5032, BODY, ICE, 22, 1, hp, 15, 0, 0, 6),
                ("#", 5032, BODY, hp, int(not hp), 0, 0, 0, 6, 12),
                ("%", 5032, 8 if n >= 3 else 6, 12, 125, 653, 280),
            ], n)
            self.assertEqual(run.rows[5032][2][BODY][4], hp)
            self.assertEqual(run.rows[5032][3][1][:3], [33, 10, 0])
            self.assertEqual(run.rows[5032][3][1][8:], [22, 15, 9])
            self.assertEqual(run.effects[5031], (4, 0))
            self.assertEqual(run.effects[5032], (3, 1) if n >= 3 else (7, 0))
            self.assertEqual(run.effects[5033], (3, 0) if n >= 3 else (7, 0))

    def test_hp_selects_the_item_and_owner_slot(self):
        for n, run in enumerate(self.runs[:4], 1):
            pool, items = [], []
            survives = n in (2, 4)
            for t in range(FIRST, LAST + 1):
                r, row = self.scene.sample(t), run.rows[t]
                if {m: a[:2] for m, a in row[2].items()} != occupancy(r):
                    pool.append(t)
                if row[4] != drops(r):
                    items.append(t)
            self.assertEqual(pool, [] if survives else visits((5033, 5121)))
            self.assertEqual(items, [] if survives else visits((5033, 5129)))
            self.assertEqual(run.rows[5059][2][BODY + (64 if survives else 0)][:2], [6, 0])
            if survives:
                self.assertEqual(run.rows[5059][2][BODY][4], 3)

    def test_two_independent_rng_changes_and_later_charge(self):
        for n, run in enumerate(self.runs[:4], 1):
            rows = run.rows
            wrong = [t for t in range(FIRST, LAST + 1) if rows[t][5] != word(self.scene.sample(t), 0x09D6)]
            self.assertEqual(wrong, [] if n == 4 else list(range(FIRST + (n == 3), LAST + 1)))
            self.assertEqual(rows[5032][5], 0x9786 if n <= 2 else 0x18CD)
            self.assertEqual(rows[LAST][5], (0xA69B, 0x0830, 0x7B5E, 0x387B)[n - 1])
            empty = next(t for t in range(FIRST, 5294) if not rows[t][3])
            self.assertEqual(empty, 5109 if n <= 2 else 5057)
            self.assertEqual(rows[empty][1][5], 201)
            self.assertEqual(rows[empty + 1][1][5], 0)
            self.assertEqual(rows[5294][1][5], 183 if n <= 2 else 201)
            last = next(t for t in range(5385, LAST + 1) if not rows[t][3])
            self.assertEqual(last, (5471, 5471, 5467, 5463)[n - 1])

    def test_both_changes_restore_slots_and_charge_but_leave_two_attachment_offsets(self):
        base, residual = self.scene.sample(0), defaultdict(list)
        for t in range(FIRST, LAST + 1):
            r, row = self.scene.sample(t), self.runs[3].rows[t]
            for i, (a, b) in enumerate(zip(row[1], stock(r, base), strict=True)):
                if a != b:
                    residual[i].append(t)
            slots = [m for m in WEAPONS if r[m] and r[m + 10] in (13, 22, 33)]
            for m, shot in zip(slots, row[3], strict=True):
                expected = [r[m + 10], r[m + 1], r[m + 2], *point(r, m), word(r, m + 58),
                            r[m + 23] & 127, r[m + 19]]
                for i, (a, b) in enumerate(zip(shot[:8], expected, strict=True)):
                    if a != b:
                        residual[m, i].append((t, a - b))
        self.assertEqual(residual, {
            0: visits((5294, 5408)),
            (HELD, 3): [(5295, 3072), (5339, -3840)],
            (HELD, 4): [(5295, 512), (5339, -768)],
        })

    def test_last_piece_has_a_different_slot_fraction_even_with_the_later_camera(self):
        normal, late = self.runs[-2:]
        self.assertEqual(late.rows, normal.rows)
        self.assertEqual(late.effects, normal.effects)
        mismatch = [t for t in range(FIRST, LAST + 1) if late.effects[t][0] != self.scene.sample(t)[0x0A82]]
        self.assertEqual(mismatch, [5451])
        self.assertEqual(len(late.fragments), 8)
        delta = {0x1858: (128, 0), 0x1878: (0, -64), 0x1898: (0, -80), 0x18B8: (128, 224)}
        for t, old, new, m, x, y, vx, vy in late.fragments:
            r = self.scene.sample(min(t, 5450))
            self.assertEqual((old, new), (134, 134))
            self.assertEqual((x - point(r, m)[0], y - point(r, m)[1]), delta[m])
            self.assertEqual((vx, vy), (speed(r, m + 26) >> 8, -(speed(r, m + 28) >> 8)))
        self.assertEqual(late.fragments[-1], (5451, 134, 134, 0x18B8, 17984, 67984, -640, 1712))
        self.assertEqual((point(self.scene.sample(5450), 0x18B8)[0] >> 8) - 134, -65)
        self.assertEqual((17984 >> 8) - 134, -64)
        self.assertEqual([self.scene.sample(t)[0x18B8] != 0 for t in (5450, 5451)], [True, False])


if __name__ == "__main__":
    unittest.main()
