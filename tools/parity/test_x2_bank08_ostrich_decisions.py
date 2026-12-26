"""X2 USA Overdrive Ostrich decision probes."""

from itertools import groupby
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game, read
from native_probe import Probe
from test_x2_boss_victory import BODY, SHOT


def choose(image, seed, *, stage=7, hp=11, display=1, previous=0, repeats=0, volleys=0,
           dy=0, shape=0xCF10):
    """Enter the decision at the stage-seven event center, with selectable history."""
    p = Probe(image, db=6, d=BODY)
    p.put(0x1FAD, stage)
    p.put(0x09D6, seed, 2)
    p.put(0x09E0, 908 + dy, 2)
    p.put(BODY + 8, 908, 2)
    p.put(BODY + 14, display)
    p.put(BODY + 32, shape, 2)
    p.put(BODY + 39, hp)
    p.put(BODY + 60, repeats)
    p.put(BODY + 61, previous)
    p.put(BODY + 62, volleys)
    p.put(BODY + 3, 12)
    p.run(0x08EA62, limit=7500)
    draws = tuple(v for a, v in p.writes if a & 65535 == 0x09D6)
    return dict(action=p.byte(BODY + 2), phase=p.byte(BODY + 3), shape=p.word(BODY + 32),
                repeats=p.byte(BODY + 60), previous=p.byte(BODY + 61), volleys=p.byte(BODY + 62),
                draws=draws, seed=p.word(0x09D6), row_index=p.x, m=p.m, ix=p.ix)


def request(image, site, available):
    """Directed type-three capacity test. Keep the next family blank as a boundary sentinel."""
    p = Probe(image, db=6, d=BODY)
    for d in range(BODY, SHOT, 64):
        p.put(d, int(d != available))
    p.put(BODY + 10, 53)
    p.put(BODY + 17, 0x46)
    p.put(BODY + 5, 6234, 2)
    p.put(BODY + 8, 926, 2)
    p.put(BODY + 26, 2048, 2)
    p.put(0x1E5D, 6048, 2)
    p.put(0x1E60, 792, 2)
    p.put(0x7FCD90, 0xA5)
    if site == 0x08F271:
        p.put(BODY + 11, 4)
        p.put(BODY + 1, 4)
    else:
        p.put(BODY + 2, 6 if site == 0x08E818 else 12)
    stop = {0x08F2A2} if site == 0x08F271 else set()
    p.run(site, stop=stop, limit=1200)
    return p


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class X2Bank08OstrichDecisions(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")

    def probe(self, d=0, **registers):
        return Probe(self.image, db=6, d=d, **registers)

    def test_dispatch_discards_stale_sign_and_checks_player_before_drawing(self):
        for flags in (0, 0x80, 1, 0x81):
            for life in (0, 16, 128, 144):
                p = self.probe(BODY)
                for off, value in ((0, 1), (1, 2), (10, 53), (14, flags), (17, 0xCF), (39, 12),
                                   (51, 4), (60, 1), (61, 6), (62, 255)):
                    p.put(BODY + off, value)
                p.put(0x09FF, life)
                p.put(0x09D6, 0x0100, 2)
                p.put(0x1FAD, 7)
                p.run(0xD211, stop={0x08E98E}, limit=1500)
                self.assertEqual((0xC5, int((life & 127) == 0)), (p.byte(BODY + 17), p.byte(BODY + 48)))
                present = flags & 1
                self.assertEqual((present, bool(present)), (p.byte(BODY + 14), 0x08EA6D in p.trace))
                self.assertEqual((4, 0x0303, 0xCF06, 0, 4) if present else (12, 0x0100, 0, 1, 6),
                                 (p.word(BODY + 2), p.word(0x09D6), p.word(BODY + 32),
                                  p.byte(BODY + 60), p.byte(BODY + 61)))

    def test_masked_health_controls_both_rows_and_height_redirect_keeps_the_selected_history(self):
        for hp in (10, 11, 138, 139):
            low = (hp & 127) < 11
            for roll in range(16):
                choice = 4 if roll < 4 else 6 if roll < 8 else 8 if roll < (11 if low else 13) else 10
                for dy in (-1, 0, 1):
                    state = choose(self.image, roll, hp=hp, dy=dy, volleys=2)
                    action = 10 if choice == 8 and dy < 0 else choice
                    self.assertEqual((action, 0, 0xCF06, choice, 3 if choice == 10 else 2),
                                     tuple(state[k] for k in ("action", "phase", "shape", "previous", "volleys")))
                    self.assertEqual(((roll,), roll + 16 * low, 8, 8),
                                     tuple(state[k] for k in ("draws", "row_index", "m", "ix")))

    def test_low_health_consumes_a_draw_even_on_forced_volleys_and_preserves_shape(self):
        for stage in (7, 12):
            for timer in (128, 255, 3, 2, 1, 0):
                for roll in (3, 8, 15):
                    s = choose(self.image, roll, hp=10, stage=stage, previous=10, repeats=1, volleys=timer)
                    if timer:
                        self.assertEqual(((roll,), 10, 10, 0xCF10, 3 if timer >= 128 else timer - 1,
                                          0 if timer >= 128 else 3),
                                         tuple(s[k] for k in ("draws", "action", "previous", "shape", "volleys",
                                                              "repeats")))
                    else:
                        self.assertEqual((0xCF06, roll + 16), (s["shape"], s["row_index"]))
        outside = choose(self.image, 0x0100, display=0, previous=10, repeats=1, hp=10, volleys=255)
        self.assertEqual(((), 12, 0, 10, 1, 255, 0xCF10),
                         tuple(outside[k] for k in ("draws", "action", "phase", "previous", "repeats", "volleys",
                                                   "shape")))

    def test_repeat_limits_and_the_signed_compare_at_a_fixed_rng_state(self):
        for stage, limit in ((7, 3), (12, 4)):
            accepted = choose(self.image, 0x0100, stage=stage, previous=4, repeats=limit - 2)
            self.assertEqual(((3,), 4, limit - 1, 0x0303),
                             tuple(accepted[k] for k in ("draws", "action", "repeats", "seed")))
            rerolled = choose(self.image, 0x0100, stage=stage, previous=4, repeats=limit - 1)
            self.assertEqual(((3, 12), 8, 0, 0x090C),
                             tuple(rerolled[k] for k in ("draws", "action", "repeats", "seed")))
            # An artificial fixed point isolates the N flag at $83 / $84.
            same = choose(self.image, 1, stage=stage, previous=4, repeats=limit - 1)
            self.assertEqual(((1,) * 129, 4, limit + 128, 1),
                             tuple(same[k] for k in ("draws", "action", "repeats", "seed")))

    def test_reset_seed_stream_bounds_the_largest_uninterrupted_retry(self):
        from test_x2_banks15_29 import X2Banks15And29
        seed = 0x0D37
        seen = set()
        rolls = []
        while seed not in seen:
            seen.add(seed)
            seed, words = X2Banks15And29.draw_words(seed, 1)
            rolls.append(words[0] & 15)
        self.assertEqual((43534, 0x0D37, False), (len(rolls), seed, 1 in seen))
        for hp, offset in ((10, 16), (11, 0)):
            table = read(self.image, 0x06CF40 + offset, 16)
            # Duplicate the cycle to account for runs across the last-to-first boundary.
            maximum = max(len(list(run)) for _, run in groupby(rolls * 2, key=table.__getitem__))
            self.assertEqual(7, maximum)
            self.assertEqual(0x48EA, X2Banks15And29.draw_words(seed, 15435)[0])
            for stage, limit in ((7, 3), (12, 4)):
                s = choose(self.image, 0x48EA, hp=hp, stage=stage, previous=6, repeats=limit - 1)
                self.assertEqual(((196, 84, 4, 20, 68, 212, 134, 157), 10, 0, 0x179D),
                                 tuple(s[k] for k in ("draws", "action", "repeats", "seed")))

    def test_direct_return_alias_and_leave_step_reach_the_same_player_alignment(self):
        for action, step in ((12, 0), (12, 4), (14, 0)):
            p = self.probe(BODY)
            for off, value in ((0, 1), (1, 2), (2, action), (3, step), (10, 53), (14, 129), (17, 6),
                               (18, 4), (22, 73), (39, 24), (59, 255)):
                p.put(BODY + off, value)
            p.put(0x09DD, 6176, 2)
            p.put(0x09FF, 16)
            p.put(0x7FCD93, 775, 2)
            p.put(0x7FCD95, 0x41)
            p.put(0x1E5D, 6048, 2)
            p.put(0x1E60, 792, 2)
            p.run(0xD211, stop={0x08E98E}, limit=2000)
            self.assertEqual(action == 12, 0x08F0B8 in p.trace)
            if (action, step) == (12, 0):
                self.assertEqual((0x020C, 6176, 664, 0x0435),
                                 (p.word(BODY + 2), p.word(BODY + 5), p.word(BODY + 8), p.word(BODY + 74)))
            else:
                self.assertIn(0x08F113, p.trace)
                self.assertEqual((0x0A0A, 6176, 775, 0xFB00, 0),
                                 (p.word(BODY + 2), p.word(BODY + 5), p.word(BODY + 8), p.word(BODY + 28),
                                  p.byte(BODY + 17) & 64))

    def test_runner_requests_consume_allocator_x_at_both_edges_and_exhaustion(self):
        for site, role, opening in ((0x08E818, 4, 1), (0x08F0C3, 4, 0), (0x08F271, 2, 0)):
            for available in (BODY + 64, SHOT - 64, None):
                p = request(self.image, site, available)
                d = available or SHOT
                self.assertEqual(available is None, 0xDAFE in p.trace)
                self.assertEqual((1, 53, role, 70, opening),
                                 (p.word(d), p.byte(d + 10), p.byte(d + 11), p.byte(d + 17), p.byte(d + 51)))
                self.assertEqual((6234, 926, 2048 if role == 2 else 0),
                                 (p.word(d + 5), p.word(d + 8), p.word(d + 26)))
                self.assertEqual((8, 16 if opening else 8, d if opening else d & 255),
                                 (p.m, p.ix, p.x))
                if role == 2:
                    self.assertEqual((6, 3, 0xA5), (p.byte(BODY + 1), p.byte(BODY + 52), p.byte(0x7FCD90)))
                else:
                    self.assertEqual((0, 2), (p.byte(0x7FCD90), p.byte(BODY + 3)))
                    self.assertEqual((6234, 926) if opening else (6176, 664),
                                     (p.word(BODY + 5), p.word(BODY + 8)))


if __name__ == "__main__":
    unittest.main()
