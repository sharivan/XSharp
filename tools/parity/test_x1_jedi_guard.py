"""B353. Double scan, eligibility, charged shots, timers and compiled intake."""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_x1_jedi_guard as probe


BUILD = os.environ.get("XSHARP_TEST_JEDI_BUILD")
W = probe.W


class Receiver(unittest.TestCase):
    def test_recorded_callbacks(self):
        damage = probe.host()
        self.assertEqual(len(probe.managed.SOURCES), 31)
        self.assertEqual(len(damage), 8)
        self.assertEqual(damage[2], (4, 4, 3))
        self.assertEqual(damage[12], (6, 6, 6))
        self.assertEqual(damage[29], (1, 1, 1))

    @unittest.skipUnless(BUILD, "Set XSHARP_TEST_JEDI_BUILD to rerun the .NET receiver")
    def test_compiled_callbacks(self):
        self.assertEqual(probe.host(BUILD), probe.host())


def rows(out):
    return tuple(c.row for c in out.claims)


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "Set XSHARP_TEST_ROM_X1 to the approved X1 image")
class Guard(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = probe.asm.load_game("X1")
        cls.data = probe.describe(cls.image)

    def test_center_window_both_endpoints(self):
        self.assertEqual(self.data.window,
                         [(70, 18, 159, 1)] + [(u, 0, 32, 2) for u in range(71, 130)] + [(130, 18, 159, 1)])

    def test_inclusive_edges_and_two_pixel_overhang(self):
        self.assertEqual(len(self.data.geometry), 112)
        self.assertEqual(len(self.data.vertical), 42)
        for column, shot in probe.WEAPONS.items():
            w = shot.width
            h = shot.height
            alive = 160 - shot.damage
            for side in (-1, 1):
                for edge, expected in ((-14-w, ()), (-13-w, (0,)), (7+w, (0,)), (8+w, (18,)),
                                       (19+w, (18,)), (20+w, ())):
                    self.assertEqual(rows(self.data.geometry[71, side, column, edge]), expected)
                self.assertEqual(self.data.geometry[130, side, column, 0].hp, alive)
            for y, expected in ((-22-h, ((), 32)), (-21-h, ((18,), alive)), (-20-h, ((18,), alive)),
                                (-19-h, ((0,), 32)), (29+h, ((0,), 32)), (30+h, ((), 32))):
                self.assertEqual(self.data.vertical[column, y], expected)

    def test_facing_tracks_player_including_equality(self):
        self.assertEqual(len(self.data.turning), 6)
        self.assertEqual(self.data.turning[-1, 167], (73, 152, 0, 0, 32))
        self.assertEqual(self.data.turning[1, 167], (72, 187, 0, 18, 159))
        for x in (168, 169):
            self.assertEqual(self.data.turning[-1, x], (72, 148, 64, 18, 159))
            self.assertEqual(self.data.turning[1, x], (73, 183, 64, 0, 32))

    def test_player_hp_suppresses_only_the_body(self):
        for hp in (0, 1, 128, 129):
            active = hp & 127
            shield, body = self.data.hp[71, hp], self.data.hp[130, hp]
            self.assertEqual((len(shield.checks), len(body.checks)), (1+active, active))
            self.assertEqual((rows(shield), shield.hp), ((0,), 32))
            self.assertEqual((rows(body), body.hp), ((18,), 159) if active else ((), 32))

    def test_restarts_scan_and_limits_claims(self):
        pairs = self.data.pairs
        self.assertEqual(len(pairs), 8)
        pellet, rear, spark, special = (0, 0), (0, 12), (21, 0), (4, 0)
        for key, out in pairs.items():
            self.assertEqual(rows(out), (0, 18))
            slots = (W+64, W) if key[0] == rear else (W, W+64)
            self.assertEqual(tuple(c.slot for c in out.claims), slots)
        self.assertEqual((pairs[pellet, spark].hp, pairs[spark, pellet].hp), (157, 159))
        self.assertEqual(pairs[pellet, (12, 0), spark].weapons, ((4, 1), (8, 1), (2, 0)))
        lethal = pairs[pellet, special]
        self.assertEqual((lethal.hp, lethal.phase, lethal.timer, lethal.weapons), (128, 12, 0, ((4, 1), (6, 0))))
        self.assertEqual((pairs[special, pellet].hp, pairs[special, pellet].phase), (159, 10))

    def test_last_zero_damage_visit_still_claims(self):
        self.assertEqual(len(self.data.cooldown), 60)
        for u, claims, hp, timer, weapon in self.data.cooldown:
            row = 5 if u < 190 else 18
            self.assertEqual(claims, (probe.Claim(W, 0, row, 0xD787),))
            self.assertEqual((hp, timer), (159, 189-u) if u < 190 else (158, 59))
            self.assertEqual(weapon, (8, 1))

    def test_mapped_launch_first_claim_versus_loss(self):
        self.assertEqual(len(self.data.flights), 28)
        for side in (-1, 1):
            for start, first, damage in ((71, (73, 73, 71, 73, 73, 72), (0, 0, 1, 0, 0, 3)),
                                         (130, (133, 134, 130, 132, 134, 132), (1, 1, 1, 1, 2, 3))):
                for column, u, loss in zip((0, 1, 2, 3, 12, 21), first, damage, strict=True):
                    run = self.data.flights[start, side, column, False]
                    self.assertEqual((run[0].u, 32 - (run[-1].hp & 127)), (u, loss))

    def test_muzzle_survives_first_gate_and_changes_which_attack_lands(self):
        for side in (-1, 1):
            full = self.data.flights[71, side, 2, False]
            self.assertEqual([v.u for v in full], [71, 72, 73, 78, 81, 84])
            for v, row in zip(full[:3], (18, 5, 5), strict=True):
                self.assertEqual(v.claims, (probe.Claim(W+64, 29, 0, 0xD7A5), probe.Claim(W+64, 29, row, 0xD787)))
                self.assertEqual((v.routine, v.gate, v.hp), (8, 0, 159))
            self.assertEqual([(rows(v), v.hp) for v in full[3:]], [((0,), 31)] * 3)
            limited = self.data.flights[71, side, 2, True]
            self.assertEqual([(v.u, rows(v), v.hp) for v in limited],
                             [(78, (0,), 32), (81, (0,), 32), (84, (0,), 32)])
            exposed = self.data.flights[130, side, 2, False]
            no_muzzle = self.data.flights[130, side, 2, True]
            self.assertEqual([v.u for v in exposed], [130, 131, 132, 138, 141, 144])
            self.assertEqual([v.u for v in no_muzzle], [138, 141, 144])
            for run, selector in ((exposed, 29), (no_muzzle, 2)):
                self.assertEqual(run[0].claims[0].selector, selector)
                self.assertEqual([rows(v) for v in run], [(18,)] + [(5,)]*(len(run)-1))

    def test_spark_splits_or_resumes_past_guard(self):
        for side in (-1, 1):
            split = self.data.flights[71, side, 12, False]
            self.assertEqual([(v.u, v.claims[0].slot, rows(v)) for v in split],
                             [(73, W, (0,)), (81, W+64, (0,)), (82, W+128, (0,))])
            wave = self.data.flights[71, side, 21, False]
            self.assertEqual([v.u for v in wave], list(range(72, 89)))
            for v in wave:
                self.assertEqual(v.checks, ((0, 0xD7A5), (18, 0xD787)))
                self.assertEqual(v.claims[0].slot, W)
            for v in wave[:-1]:
                self.assertEqual((rows(v), v.routine, v.gate, v.hp), ((0,), 4, 1, 32))
            last = wave[-1]
            self.assertEqual((wave[-2].x, last.x, last.y), (168-16*side, 168-24*side, 173))
            self.assertEqual((rows(last), last.routine, last.gate, last.hp), ((18,), 8, 1, 157))
            exposed = self.data.flights[130, side, 21, False]
            self.assertEqual([v.u for v in exposed], [132, *range(142, 148)])
            self.assertEqual([rows(v) for v in exposed], [(18,)] + [(5,)]*6)

    def test_regeneration(self):
        self.assertEqual(probe.DEST.read_text(encoding="utf-8"), probe.render(self.image, self.data))


if __name__ == "__main__":
    unittest.main()
