"""X2 USA Overdrive Ostrich facing, aim and landing probes."""

import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game, read
from native_probe import Probe
from test_x2_bank07_08_crab_ostrich import charge
from test_x2_bank08_ostrich_hop import _dispatch
from test_x2_boss_victory import BODY, SHOT, receiver


PROJECTILES = tuple(range(0x1318, 0x1518, 64))


def volley_decision(image, *, right=True):
    """Stage-seven event, empty projectile pool, no active weapon, decision at t0."""
    p = receiver(image, 7, hp=24, dx=78)
    charge(p, 0, right)
    p.put(SHOT, 0, 2)
    p.put(0x09D6, 13, 2)
    p.put(0x09E0, 978, 2)
    return p


def volley_samples(image, turn):
    """Drive only the body. Cross once after its facing decision. Hold new input through release."""
    p = volley_decision(image)
    rows = []
    for t in range(220):
        # Starting at 256 keeps the same low byte at $09CC and avoids
        # the Crystal Hunter and player overrides in the hop experiment.
        dx = min(96, 3 * max(t - 1, 0) - 4) * (1 if turn else -1)
        p.put(0x09DD, 6184 + dx, 2)
        row = _dispatch(p, 256 + t)
        row.update(t=t, script=p.word(BODY + 20), remaining=p.byte(BODY + 19), trace=tuple(p.trace),
                   header=tuple(p.word(d) for d in PROJECTILES),
                   shots=tuple((p.word(d + 10), p.word(d + 5), p.word(d + 8), p.byte(d + 17))
                               for d in PROJECTILES if p.byte(d)))
        rows.append(row)
        if row["after"]["action"] == 0:
            return rows
    raise AssertionError("Volley did not return to the decision table")


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class X2OstrichVolley(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")

    def probe(self, d=0, **registers):
        return Probe(self.image, db=6, d=d, **registers)

    def test_initial_facing_uses_integer_x_even_at_ties_and_sets_velocity_without_advancing(self):
        for phase, entry in ((0, 0xEEBD), (2, 0xEEEE), (10, 0xEF8C)):
            self.assertEqual(int.from_bytes(read(self.image, 0x08EEAF + phase, 2), "little"), entry)
        for right in (False, True):
            for dx in (-1, 0, 1):
                with self.subTest(right=right, dx=dx):
                    p = self.probe(BODY)
                    p.put(BODY + 4, 255 if dx else 0)
                    p.put(0x09DC, 0 if dx else 255)
                    p.put(BODY + 5, 6184, 2)
                    p.put(0x09DD, 6184 + dx, 2)
                    p.put(BODY + 17, 0x66 if right else 0x26)
                    p.put(BODY + 22, 0x49)
                    for off in (26, 28, 30, 32):
                        p.put(BODY + off, 0x1234, 2)
                    p.run(0x08EEAA)
                    self.assertEqual(p.pc, 0x08EEED)
                    self.assertEqual((p.m, p.ix, p.d, p.db), (8, 8, BODY, 6))
                    self.assertEqual(tuple(p.word(BODY + off) for off in (26, 28, 30, 32)),
                                     (0, 1805, 64, 0xCF06))
                    turn = (dx > 0) != right
                    self.assertEqual((p.byte(BODY + 3), p.word(BODY + 20), p.byte(BODY + 19)),
                                     (2, 0xCD72, 6) if turn else (4, 0xCD80, 16))
                    self.assertEqual([pc for pc in p.trace if pc in (0x08C690, 0x08F625, 0x08C673)],
                                     [0x08C690, 0x08F625] + [0x08C690] * turn)

    def test_crossing_the_player_after_initialization_changes_aim_but_not_the_blade_side(self):
        for turn in (False, True):
            with self.subTest(turn=turn):
                rows = volley_samples(self.image, turn)
                launch, land, sign = (58, 152, 1) if turn else (40, 138, -1)
                self.assertEqual(len(rows), land + 62)
                self.assertIn(0x08EA62, rows[0]["trace"])
                self.assertEqual((rows[0]["draws"], rows[0]["after"]["action"]), ((13,), 10))
                self.assertFalse(any(r["weapon"] or r["touch"] for r in rows))
                self.assertEqual([r["t"] for r in rows if r["division"]], [launch])
                self.assertEqual(rows[launch]["division"], [(24576, 48, 512)])
                self.assertEqual(rows[1]["after"]["player_x"], 6184 - 4 * sign)
                self.assertEqual(rows[launch]["after"]["player_x"], 6184 + 96 * sign)
                if turn:
                    self.assertTrue(all(rows[t]["after"]["right"] for t in range(20)))
                    self.assertEqual((rows[19]["after"]["flags"], rows[20]["script"],
                                      rows[20]["remaining"]), (128, 0xCD80, 15))
                    self.assertEqual([pc for pc in rows[20]["trace"] if pc in (0x08C690, 0x08EF00, 0x08C673)],
                                     [0x08C690, 0x08EF00, 0x08C673])
                self.assertEqual([(r["t"], r["after"]["phase"]) for r in rows
                                  if r["before"]["phase"] != r["after"]["phase"]],
                                 ([(1, 2), (20, 4)] if turn else [(1, 4)]) +
                                 [(launch, 6), (launch + 29, 8), (launch + 66, 10), (land, 12), (land + 61, 0)])
                self.assertEqual({r["after"]["right"] for r in rows[20:]}, {not turn})
                hold = rows[launch + 29:launch + 67]
                self.assertEqual({tuple(r["after"][k] for k in ("vx", "vy", "x256", "y256")) for r in hold},
                                 {(512 * sign, -51, 256 * (6184 + 58 * sign), 207943)})
                release = launch + 50
                self.assertEqual([r["t"] for r in rows if 0x08F594 in r["trace"]], [release])
                self.assertEqual(rows[release]["trace"].count(0x00DB1C), 5)
                self.assertEqual(rows[release]["header"], (1,) * 5 + (0,) * 3)
                self.assertEqual(rows[release]["shots"],
                                 tuple((0x0217 + n * 4096, 6184 + 55 * sign, 800, 0x26 if turn else 0x66)
                                       for n in range(5)))

                for r in rows[launch + 67:land + 1]:
                    self.assertEqual([pc for pc in r["trace"] if pc in (
                        0xD98D, 0x08CD5E, 0x08EF9A, 0x08C690, 0x851E, 0x08C673)],
                        [0xD98D, 0x08CD5E] +
                        ([0x08EF9A, 0x08C690, 0x851E] if r["t"] == land else []) + [0x08C673])
                self.assertEqual((rows[land]["script"], rows[land]["remaining"]), (0xCDAF, 3))
                self.assertEqual(tuple(rows[land]["after"][k] for k in ("land", "x256", "y256", "vx", "vy")),
                                 (4, 1612288, 235099, 512, -1843) if turn else (4, 1551872, 243879, -512, -2099))


if __name__ == "__main__":
    unittest.main()
