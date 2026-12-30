"""P04 and B99. Isolate the X3 walk frame and duration at the health-recovery resume boundary."""
from collections import Counter
import os
from pathlib import Path
import unittest

import annotated_routines as asm
from test_x3_catfish_managed_health import BIN, FROST, PROGRAM, ROOT, keys, load_scene, position, prepare, speed, stock
from test_x3_pickup_walk import cycle, pose


def record(mask, values):
    return " ".join(map(str, [mask, *values]))


def observed(row):
    return tuple(map(int, row[20:22]))


@unittest.skipUnless(BIN and ROOT and os.environ.get("XSHARP_TEST_ROM_X3"),
                     "Requires X3 USA, the Frost Shield recording and a local .NET control")
class WalkResumption(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        from managed_clock_control import run_control

        scene = cls.scene = load_scene(ROOT, FROST)
        times, start, text = prepare(scene, range(4364, 4369))
        if start != 4342 or len(times) != 136:
            raise AssertionError("Unexpected walk window")
        cls.times = times + list(range(4480, 4488))
        values = list(map(int, text.split())) + [keys(scene.pad(t)) for t in cls.times[len(times):]]
        directory = Path(BIN).expanduser().resolve(strict=True)
        records = [str(directory)] + [record(mask, values) for mask in range(4)]

        # Keep the near-idle entry and held left/charge input. Vary the contact
        # visit and start at 14/22 so each award can consume its whole budget.
        cls.phases = [pose(p) for _, p in cycle(asm.load_game("X3"), False)]
        lengths = {}
        for amount in (2, 8):
            for elapsed in range(1, len(cls.phases) + 1):
                head = values[:27]
                head[7], head[18], head[25] = 14, amount, elapsed
                length = elapsed + 4 * amount + 4
                lengths[amount, elapsed] = length
                for mask in (0, 3):
                    records.append(record(mask, head + [values[27]] * length))
        rows = iter(run_control(directory, "#define X3_PICKUP_WALK\n" + PROGRAM, records))

        def take(count):
            return [next(rows).split() for _ in range(count)]

        cls.samples = [take(len(cls.times)) for _ in range(4)]
        cls.matrix = {case: (take(count), take(count)) for case, count in lengths.items()}
        if next(rows, None) is not None:
            raise AssertionError("Unexpected output after the last walk")

    def test_both_fields_are_needed_at_4369_and_dash_cancels_the_offset(self):
        prior = self.scene.sample(4342)
        for mask, sample in enumerate(self.samples):
            differences = []
            for t, row in zip(self.times, sample, strict=True):
                tag = mask, t
                r = self.scene.sample(t)
                self.assertEqual(row[5], str(t == 4369), tag)
                self.assertEqual(list(map(int, row[6:20])), [
                    r[0x09FF] & 127, r[0x1FD2], *stock(r), speed(r, 0x09F2), -speed(r, 0x09F4),
                    position(r, 0x09DD) - position(prior, 0x09DD), position(r, 0x09E0) - position(prior, 0x09E0),
                ], tag)
                if t == 4343:
                    self.assertEqual(observed(row), (255, 255))  # Request only, no active walk yet.
                elif observed(row) != (r[0x09EF] & 127, r[0x09EB]):
                    differences.append(t)
            self.assertEqual(differences, list(range(4369, 4480)) if mask != 3 else [], mask)
        for t, expected in (
            (4368, [(10, 1)] * 4), (4369, [(11, 3), (4, 2), (10, 2), (3, 1)]),
            (4479, [(3, 2), (6, 2), (12, 2), (6, 3)]), (4480, [(54, 1)] * 4),
        ):
            self.assertEqual([observed(rows[self.times.index(t)]) for rows in self.samples], expected)

    def test_two_full_awards_at_each_of_26_contact_phases(self):
        changed = Counter()
        matched = []
        count = 0
        for (amount, elapsed), (baseline, restart) in self.matrix.items():
            held = 4 * amount + 1
            release = elapsed + held
            for t, (a, b) in enumerate(zip(baseline, restart, strict=True)):
                tag = amount, elapsed, t
                count += 2
                self.assertEqual(a[:20] + a[22:], b[:20] + b[22:], tag)
                self.assertEqual(a[1:6], list(map(str, [
                    False, elapsed < t <= release, elapsed <= t < release, t == release, t == release + 1,
                ])), tag)
                self.assertEqual((int(a[6]), int(a[7])), (14 + min(amount, max(0, t - elapsed) // 4), 22), tag)
                if t == 0:
                    self.assertEqual((observed(a), observed(b)), ((255, 255), (255, 255)))
                    continue
                elapsed_motion = t - min(held, max(0, t - elapsed))
                self.assertEqual(int(a[18]), -376 * 256 * elapsed_motion, tag)
                self.assertEqual(observed(a), self.phases[(elapsed_motion - 1) % 26], tag)
                expected = self.phases[t - release - 1] if t > release else observed(a)
                self.assertEqual(observed(b), expected, tag)
                if t == release + 1 and observed(a) == observed(b):
                    matched.append((amount, elapsed))
                for k in (20, 21):
                    if a[k] != b[k]:
                        changed[k] += 1
        self.assertEqual(count, 3900)
        self.assertEqual(matched, [(2, 26), (8, 26)])
        self.assertEqual(changed, {20: 96, 21: 64})
