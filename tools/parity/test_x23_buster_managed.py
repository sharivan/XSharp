"""B180. Optional buster receiver controls against the pinned .NET test build."""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import managed_x23_buster_contact as control


MANAGED = __name__ == "__main__" and sys.argv[1:] == ["--managed"]


def expected(game, column, profile, actor):
    source = game if profile == 0 else 1 if profile in (4, 5) else profile
    ordinary = actor == control.COMMON[game]
    common = {0: (2, 4, 6), 1: (1, 2, 4), 2: (3, 5, 8), 3: (3, 5, 8)}
    damage = 5 if column == 6 else common[0 if profile == 0 else source][(0, 1, 3).index(column)]
    if ordinary:
        loss = 9 if game == profile == 3 and column == 3 else damage
        direct = loss
    else:
        dash = 1 if game == 3 or actor == "MorphMoth" else 2
        matched = game == profile
        loss = {0: 1, 1: 1 if matched else 2, 3: 2 if matched else 3, 6: dash}[column]
        direct = damage if not matched and column in (1, 3) else loss
    if profile == 3:
        shot = "NativeX3Buster"
    elif column in (0, 6):
        shot = "BusterLemon"
    elif profile == 2:
        shot = "X2StoredBuster"
    else:
        shot = "BusterSemiCharged" if column == 1 else "BusterCharged"
    steps = 2 if profile == 3 and column in (1, 3) else int(profile == 2 and column == 3)
    timer = {"WireSponge": 59, "NeonTiger": 60}.get(actor, -1)
    return (f"X{source}", str(profile != 0), column, steps, damage, direct, 24-loss, 0, 24-loss,
            shot, "True", timer)


@unittest.skipUnless(MANAGED, "Set XSHARP_TEST_CLOCK_BUILD and run with --managed")
class ManagedBusterContact(unittest.TestCase):
    def test_first_hit_and_same_shot_retry(self):
        rows = control.commands(os.environ["XSHARP_TEST_CLOCK_BUILD"])
        self.assertEqual(len(rows), 342)
        for result, (key, _) in zip(rows, control.cases(), strict=True):
            with self.subTest(case=key):
                tag, game, column, profile, actor, source, native, *values = result.split()
                self.assertEqual(tag, "HIT")
                self.assertEqual((int(game), int(column), int(profile), actor), key)
                observed = (source, native, *map(int, values[:7]), *values[7:9], int(values[9]))
                self.assertEqual(observed, expected(*key))


if __name__ == "__main__":
    if MANAGED:
        sys.argv[1:] = []
    unittest.main()
