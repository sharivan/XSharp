"""B99. Compare the same two walk counters on X2 against a continued row."""
from collections import Counter
import os
from pathlib import Path
import unittest

from annotated_routines import load_game
from managed_clock_control import run_control
from test_x2_health_managed import PROGRAM


def program():
    """Reuse the existing equipped fixture and vary the pickup tick and reset mask."""
    code = PROGRAM
    for old, new in (
        ("engine.HealthCapacity = 16;", "engine.HealthCapacity = 22;"),
        ("Direction.RIGHT", "Direction.LEFT"),
        ("Keys.RIGHT", "Keys.LEFT"),
        ("bool charge = fields.Length > 4;", """
    bool charge = false, released = false;
    int phase = int.Parse(fields[4]), mask = int.Parse(fields[5]);"""),
        ("int t = -10", "int t = 1 - phase"),
        ("if (block) player.PushKeys(buttons);", """
        if (t > 0 && !block && !released)
        {
            released = true;
            if ((mask & 1) != 0)
                typeof(Player).GetField("x1WalkGunFrame", instance)!.SetValue(player, (byte)0);
            if ((mask & 2) != 0)
                typeof(Player).GetField("x1WalkGunRemaining", instance)!.SetValue(player, (byte)0);
        }
        if (block) player.PushKeys(buttons);"""),
    ):
        if old not in code:
            raise ValueError(f"Fixture changed at {old}")
        code = code.replace(old, new)
    return code


def runs(directory):
    cases = [(phase, amount, 5 * amount) for amount in (2, 8) for phase in range(1, 27)]
    records = [str(directory)]
    for phase, amount, free in cases:
        records.extend(f"x2 14 {amount} {free+1} {phase} {mask}" for mask in range(4))
    rows = iter(run_control(directory, program(), records))
    for phase, amount, free in cases:
        values = [[next(rows).split() for _ in range(1 - phase, free+2)] for _ in range(4)]
        yield phase, amount, free, values
    if next(rows, None):
        raise ValueError("Unexpected output after the last walk")


def observed(row):
    return int(row[10]), int(row[11])


@unittest.skipUnless(os.getenv("XSHARP_TEST_CLOCK_BUILD") and os.getenv("XSHARP_TEST_ROM_X2"),
                     "Supply the pinned X2 image, the local 999a448e test build and .NET 9")
class ManagedWalkRecovery(unittest.TestCase):
    def test_each_contact_phase_on_the_first_two_free_visits(self):
        from test_x2_health_walk import cell, cycle

        phases = [cell(p) for _, p in cycle(load_game("X2"), False)]
        directory = Path(os.environ["XSHARP_TEST_CLOCK_BUILD"]).resolve(strict=True)
        differences = Counter()
        matched = []
        for phase, amount, free, cases in runs(directory):
            for t, rows in enumerate(zip(*cases, strict=True), 1 - phase):
                tag = phase, amount, t
                a = rows[0]
                self.assertEqual(a[:6], list(map(str, [
                    "x2", amount, t, "WALK", 0 < t < free, 0 <= t < free,
                ])), tag)
                moves = phase + min(t, 0) + max(t - free + 1, 0)
                self.assertEqual(list(map(int, a[7:10])), [
                    14 + min(amount, max(0, t // 5)), -376 * 256 * moves, 0,
                ], tag)
                self.assertEqual(observed(a), phases[(moves - 1) % 26], tag)
                for other in rows[1:]:
                    self.assertEqual(a[:10] + a[12:], other[:10] + other[12:], tag)
                    if t < free:
                        self.assertEqual(observed(a), observed(other), tag)
                if t >= free:
                    self.assertEqual(observed(rows[3]), phases[t - free], tag)
                if t == free:
                    pairs = [observed(row) for row in rows]
                    if phase == 19:
                        self.assertEqual(pairs, [(11, 3), (4, 2), (10, 2), (3, 1)], tag)
                    if pairs[0] == pairs[3]:
                        matched.append((amount, phase))
                    for mask in (1, 2, 3):
                        if pairs[mask] != pairs[0]:
                            differences[mask] += 1
        self.assertEqual(matched, [(2, 26), (8, 26)])
        self.assertEqual(differences, {1: 48, 2: 32, 3: 50})


if __name__ == "__main__":
    unittest.main()
