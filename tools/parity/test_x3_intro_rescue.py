"""X3 USA. Stage 00, from the controlled Zero approach through the return to X.

Use the t=0 and loader clocks of test_x3_intro_return. Supply the held pad,
one counter sample and drained output queues per visit. Allow the text task
its immediate bit-7 input at each scheduler admission. The combat and rescue
routes change only pad timing after their common setup. No HP or actor edits.
Separate direct controls supply the battle state or the two fixed-slot gates.
"""
from copy import deepcopy
import os
import unittest

from annotated_routines import load_game
from native_probe import C, N, V, Z, Probe
from test_x3_bank01_pickups import foreground
from test_x3_bank03_successors import geometry
from test_x3_intro_identity import run_job
from test_x3_intro_return import FIXED, PLAYER, lead
from test_x3_stage01_checkpoint import scene


MAC, HANGER, OWNER = 0x0D18, 0x0D58, 0x1578
RIGHT, LEFT, SHOT, JUMP = 0x0100, 0x0200, 0x4000, 0x8000


def wall(k):
    """From the left wall, jump twice and fire twice on the turn."""
    if k < 0 or k >= 68:
        return 0
    direction = LEFT if k < 54 else RIGHT
    jump = JUMP if 8 <= k < 28 or k >= 30 else 0
    return direction | jump | (SHOT if k in (55, 61) else 0)


def keys(t):
    if t < 259 or t >= 1790:
        return RIGHT
    if 374 <= t < 1054 and (t - 374) % 6 == 0:
        return SHOT
    return wall(t - 1280)


def visit(p, t, buttons):
    p.d = 0
    p.put(0xA8, buttons, 2)
    scene(p, t)
    p.put(0x1F38, 0)


def battle(image, dx):
    """A grounded decision or a distance jump with no competing slots."""
    p = foreground(image, 0, 0)
    p.d = MAC
    for a, v in ((MAC, 0x0201), (MAC + 2, 4), (MAC + 5, 6320), (MAC + 8, 640),
                 (MAC + 10, 0x0162), (MAC + 30, 64), (MAC + 32, 0xCF03),
                 (MAC + 39, 0x0320), (0x1E5D, 6144), (0x1E60, 512),
                 (0x09DD, 6320 + dx), (0x09E0, 679)):
        p.put(a, v, 2)
    p.put(MAC + 52, 1)
    p.put(MAC + 57, 3)
    return p


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires the X3 USA image")
class IntroRescue(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X3")

    def test_outer_aliases_and_all_sixteen_attack_draws(self):
        p = battle(self.image, -120)
        for mode in (2, 6, 8, 10):
            p.put(MAC + 1, mode)
            p.run(0x08B7B1, stop=(0x08B7FF,))
            self.assertEqual((p.pc, p.x, p.m, p.ix), (0x08B7FF, mode, 8, 8))
        # With a zero high byte and these small seeds, tripling the old
        # word leaves its high byte zero. The low byte is the draw itself.
        p.put(MAC + 1, 2)
        for seed in range(16):
            with self.subTest(seed=seed):
                p.put(0x09D6, seed, 2)
                p.put(MAC + 2, 4, 2)
                p.put(MAC + 52, 1)
                p.run(0x08B7B1, limit=1600)
                choice = (0, 8, 14, 18)[(seed // 4 + seed % 4) % 4]
                self.assertEqual(p.trace.count(0x04BE35), 1)
                self.assertEqual((p.word(MAC + 2), p.byte(MAC + 52)), (6 + 256 * choice, 0))
                self.assertEqual((p.d, p.db, p.m, p.ix), (MAC, 6, 8, 8))

    def test_jump_distance_thresholds_and_first_motion(self):
        for dx in (-128, -127, -64, -63, 0, 63, 64, 127, 128):
            with self.subTest(dx=dx):
                p = battle(self.image, dx)
                p.put(MAC + 2, 0x1206, 2)
                p.run(0x08B7B1, limit=2500)
                x, y = (1, 4) if abs(dx) < 64 else (3, 6) if abs(dx) < 128 else (5, 7)
                if dx < 0:
                    x = -x
                self.assertEqual((p.word(MAC + 2), p.byte(MAC + 17) & 64), (0x1406, 64 if dx >= 0 else 0))
                self.assertEqual((geometry(p, MAC), p.byte(MAC + 7)), ((6320 + x, 640 - y), 64))
                self.assertEqual((p.word(MAC + 26), p.word(MAC + 28)), (x * 256 & 65535, y * 256 - 64))
                self.assertLess(p.trace.index(0x02D6F8), p.trace.index(0x04C0F7))
                self.assertEqual((p.d, p.m, p.ix), (MAC, 8, 8))

    def test_ready_requires_both_ground_and_exact_player_step(self):
        for mask in (0, 4, 0xFB, 0xFF):
            for step in (7, 8, 9):
                for attr in (0x10, 0x50):
                    with self.subTest(mask=mask, step=step, attr=attr):
                        p = Probe(self.image, db=6, d=FIXED, p=C | V, x=0x37, y=0x89)
                        p.put(0x0A03, mask)
                        p.put(0x09DB, step)
                        p.put(0x09E9, attr)
                        p.run(0x03AEE2)
                        good = bool(mask & 4) and step == 8
                        self.assertEqual((p.d, p.m, p.ix, p.x, p.y), (FIXED, 8, 8, 0x37, 0x89))
                        self.assertEqual((bool(p.p & C), p.byte(0x09E9)), (good, attr | 64 if good else attr))
                        self.assertEqual(bool(p.p & Z), attr == 0x10 if good else not mask & 4)
                        negative = step < 8 if mask & 4 else bool(mask & 128)
                        self.assertEqual(p.p & (N | V), V | (N if negative else 0))

    def test_text_gate_and_marker_clock(self):
        for selector in (0, 1, 2):
            for busy in (0, 1):
                for marker in (0, 1, 128):
                    with self.subTest(selector=selector, busy=busy, marker=marker):
                        p = Probe(self.image, db=6, d=FIXED)
                        p.put(0x1F3F, 128)
                        p.put(0x1F50, selector)
                        p.put(0x1F51, busy)
                        p.put(FIXED + 1, 4)
                        p.put(FIXED + 2, 12)
                        p.put(FIXED + 15, marker)
                        p.put(FIXED + 19, 7)
                        p.run(0x03A822)
                        tick = bool(marker or (not busy and selector == 1))
                        self.assertEqual((0x04B94A in p.trace, p.byte(FIXED + 19)), (tick, 7 - tick))
                        self.assertEqual((p.byte(FIXED + 2), p.m, p.ix), (12, 8, 8))

    def last_shot(self, base):
        """Fork before t1040. Delay the last shot to straddle the countdown."""
        for trigger in (1089, 1090, 1091):
            p = deepcopy(base)
            expiry = trigger == 1090
            hit = trigger + 20
            with self.subTest(trigger=trigger):
                for t in range(1040, 1368 if expiry else hit + 2):
                    visit(p, t, SHOT if t == trigger else 0)
                    if t == hit:
                        self.assertIn(0x08BB8E, p.trace)
                        self.assertEqual((0x08B9C9 in p.trace, 0x08B9DC in p.trace), (expiry, trigger == 1091))
                        self.assertEqual((p.word(MAC), p.byte(MAC + 39)), (0x0401, 128))
                        self.assertEqual(p.word(MAC + 2), 0x0E02 if expiry else 0)
                    if t == hit + 1:
                        self.assertEqual((0x08BC30 in p.trace, p.byte(MAC + 52)),
                                         (not expiry, 255 if expiry else 179))
                    if expiry and hit < t <= 1366:
                        self.assertIn(0x08BC3E, p.trace)
                        self.assertEqual(p.byte(MAC + 52), 1366 - t)
                        self.assertEqual(p.word(MAC + 2), 0x0E04 if t == 1366 else 0x0E02)
                    if t == 1367:
                        self.assertIn(0x08BC67, p.trace)
                        self.assertEqual((p.word(MAC), p.word(MAC + 2)), (0, 0))

    def linked_hit(self, base):
        """Fork before t1170. Move the two airborne shots by one visit."""
        for start in (1170, 1171):
            p = deepcopy(base)
            with self.subTest(start=start):
                for t in range(1170, 1244):
                    visit(p, t, wall(t - start))
                    if t == start + 64:
                        self.assertEqual(p.byte(HANGER + 39), 0x82)
                    if t == 1240:
                        self.assertEqual((p.word(MAC), p.word(MAC + 2), p.byte(MAC + 52)), (0x0401, 4, 0))
                    if t == start + 70:
                        self.assertIn(0x05C67B, p.trace)
                        if t == 1240:
                            self.assertIn(0x05C682, p.trace)
                            self.assertEqual((p.byte(HANGER + 39), p.word(HANGER)), (5, 0x0201))
                        else:
                            self.assertLess(p.trace.index(0x08BC67), p.trace.index(0x05C67B))
                            self.assertEqual((p.byte(HANGER + 39), p.word(HANGER)), (128, 0x0401))
                self.assertEqual((p.word(HANGER), p.word(FIXED + 2), p.byte(OWNER + 2)),
                                 (0x0201, 2, 14) if start == 1170 else (0, 0x0404, 16))

    def test_shots_wall_kick_and_return_to_x(self):
        p = lead(self.image)
        t = 0
        jobs, hits, scatter, text_ticks = [], [], [], []
        changes = []
        last = None

        def advance():
            nonlocal t, last
            if t == 1040:
                self.last_shot(p)
            if t == 1170:
                self.linked_hit(p)
            visit(p, t, keys(t))
            if t == 373:
                self.assertEqual((p.word(PLAYER + 2), p.word(MAC + 10), p.word(HANGER + 12)),
                                 (0x0200, 0x0162, MAC))
            if 0x08BB79 in p.trace:
                hits.append((t, p.byte(MAC + 39) & 127))
                self.assertEqual((p.byte(MAC + 55), p.byte(MAC + 40)), (60, 1))
            if t == 1060:
                self.assertLess(p.trace.index(0x08BB8E), p.trace.index(0x08B9BE))
                self.assertEqual((p.word(MAC), p.word(MAC + 2), p.byte(MAC + 52)), (0x0401, 0, 50))
            if 1061 <= t <= 1240:
                self.assertEqual((0x08BC30 in p.trace, p.trace.count(0x08BC55)), (t == 1061, 1))
                self.assertEqual((p.word(MAC), p.byte(MAC + 52)), (0x0401, 1240 - t))
                self.assertEqual(p.byte(MAC + 2), 4 if t == 1240 else 2)
                if 0x04D6AE in p.trace:
                    self.assertIn(0x04D6B9, p.trace)
                    scatter.append(t)
            if t == 1241:
                self.assertIn(0x08BC67, p.trace)
                self.assertEqual((p.word(MAC), p.word(MAC + 2), p.word(MAC + 14)), (0, 0, 0))
                self.assertEqual((p.word(MAC + 10), p.byte(MAC + 39)), (0x0162, 128))
            if t == 1316:
                self.assertEqual((p.word(0x09DA), geometry(p, PLAYER), p.word(0x09F2), p.word(0x09F4)),
                                 (0x0410, (6167, 621), 0x178, 0x513))
            if t in (1344, 1350):
                self.assertIn(0x04CEDC, p.trace)
                self.assertEqual((p.byte(HANGER + 39), p.word(HANGER)),
                                 (0x82, 0x0201) if t == 1344 else (0x80, 0x0401))
            if t >= 1350:
                state = (p.word(FIXED), p.word(FIXED + 2), p.byte(OWNER + 2), p.word(PLAYER + 2))
                if last != state:
                    changes.append((t, *state))
                    last = state
            if t == 1351:
                self.assertLess(p.trace.index(0x03BCC9), p.trace.index(0x05C69A))
                self.assertEqual(p.word(HANGER), 0)
            if t in (1352, 1353):
                self.assertLess(p.trace.index(0x03AD60 if t == 1352 else 0x03AD70), p.trace.index(0x048000))
                self.assertEqual((p.byte(0x1F45), p.byte(0x1F4F)), (1, t - 1351))
            if t == 1354:
                self.assertEqual((geometry(p, FIXED), p.byte(FIXED + 7), p.word(FIXED + 28)),
                                 ((6272, 592), 64, 0xFFC0))
            if t in (1379, 1380):
                self.assertEqual((p.word(FIXED + 8), p.word(FIXED + 28)), (678 if t == 1379 else 687, 0xFA80))
            if t in (1407, 1408, 1409):
                self.assertEqual((0x03AEF2 in p.trace, 0x03ADD3 in p.trace), (t == 1408, t == 1409))
                positions = (geometry(p, PLAYER), geometry(p, FIXED))
                pair = ((6223, 679), (6272, 687))
                self.assertEqual(positions, pair[::-1] if t == 1409 else pair)
                # Fractions and velocities do not exchange with integer coordinates.
                self.assertEqual(tuple(p.byte(a) for a in (0x09DC, 0x09DF, FIXED + 4, FIXED + 7)), (228, 53, 0, 0))
                self.assertEqual((p.word(0x09F2), p.word(0x09F4), p.word(FIXED + 28)), (0x178, 0xF980, 0xFA80))
                self.assertEqual((p.byte(0x1FFF), p.byte(0x0A8E)), (0, 0) if t == 1409 else (2, 2))
            if 1410 <= t <= 1759:
                self.assertIn(0x03AE6F, p.trace)
                if 0x03AE6B in p.trace:
                    text_ticks.append(t)
                self.assertEqual(p.byte(0x1F3F), 0 if t == 1759 else 128)
            if t in (1766, 1767, 1768):
                self.assertEqual((p.byte(FIXED + 15), p.word(FIXED + 28)),
                                 (0 if t == 1766 else 128, 0x0AA6 if t == 1768 else 0xFA80))
            if 1769 <= t <= 1788:
                y = p.word(FIXED + 8) * 256 + p.byte(FIXED + 7)
                self.assertEqual(y, 679 * 256 - (t - 1768) * 0xAA6)
                self.assertEqual(p.byte(FIXED + 14), 0 if t >= 1787 else 129)
            if t in (1787, 1788):
                self.assertEqual((p.byte(0x09FF), p.byte(0x1FD2), p.byte(0x0A54), p.byte(0x1F18)),
                                 (152, 28, 1, 13) if t == 1787 else (16, 16, 0, 5))
            if t == 1788:
                order = (0x03AEC2, 0x048000, 0x03BCE8, 0x04D169)
                self.assertEqual([pc for pc in p.trace if pc in order], list(order))
                self.assertEqual((p.byte(0x0A7B), p.byte(0x1F45), p.byte(0x1F4F), p.byte(0x1F5F) & 1), (128, 0, 0, 0))
            if t == 1789:
                self.assertEqual((p.word(OWNER), p.byte(0x0A7B), p.word(0x09F2), p.word(0x09F4)), (0, 0, 0, 0))
            if t == 1791:
                self.assertEqual((geometry(p, PLAYER), p.byte(0x09DC), p.word(0x09F2)), ((6276, 687), 89, 0x375))
            t += 1

        while t < 1792:
            advance()
            for slot in (16, 32, 48):
                if p.byte(0x30 + slot):
                    start, target = t - 1, p.word(0x32 + slot)
                    task = run_job(p, slot, advance)
                    jobs.append((slot, start, target, t - 1, task.admissions))
        self.assertEqual(jobs, [(16, 258, 0xB1FC, 260, 3), (16, 261, 0xB1FC, 266, 6),
                                (48, 1501, 0xE624, 1709, 209), (16, 1788, 0xB1FC, 1790, 3)])
        self.assertEqual(hits, list(zip((394, 454, 556, 616, 694, 754, 814, 874, 940, 1000), range(29, 0, -3))))
        self.assertEqual(scatter, list(range(1063, 1240, 8)))
        self.assertEqual((len(text_ticks), text_ticks[0], text_ticks[-1]), (86, 1503, 1708))
        self.assertEqual(changes, [
            (1350, 0x04FF, 0x0002, 14, 0x0208), (1351, 0x04FF, 0x0402, 14, 0x0208),
            (1352, 0x04FF, 0x0404, 16, 0x0208), (1353, 0x04FF, 0x0406, 16, 0x0266),
            (1380, 0x04FF, 0x0408, 16, 0x0466), (1381, 0x04FF, 0x0408, 16, 0x0666),
            (1407, 0x04FF, 0x0408, 16, 0x0866), (1408, 0x04FF, 0x040A, 16, 0x0866),
            (1409, 0x04FF, 0x040C, 16, 0x0866), (1760, 0x04FF, 0x040E, 16, 0x0866),
            (1768, 0x04FF, 0x0410, 16, 0x0866), (1788, 0x0400, 0x0410, 0, 0x0866),
            (1789, 0x0400, 0x0410, 0, 0x0200), (1790, 0x0400, 0x0410, 0, 0x0002),
            (1791, 0x0400, 0x0410, 0, 0x0114)])


if __name__ == "__main__":
    unittest.main()
