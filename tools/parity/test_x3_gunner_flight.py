"""X3 USA Head Gunner. Horizontal flight, aim and trail allocation.

Original stage 5 terrain under a fixed camera. Run the scheduler's projectile
and actor segment. The inactive player supplies only an aim point. Effect
records retain writes until the next controlled intervention. The separate
angle, dispatch and capacity tests enter the named routines directly.
"""
from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
import native_placements as placements
from native_probe import Probe, C, V, N
from test_x3_bank01_pickups import foreground


BODY, SHOT, EFFECT = 0x0D18, 0x1318, 0x1818
EFFECTS = range(EFFECT, 0x1D18, 32)


def gunner(image, reinforced, base=None):
    p = deepcopy(base) if base is not None else foreground(image, 5, 5)
    events = placements.decode_directory(image, placements.DIRECTORIES["X3"])[5][2]
    event, = [e for e in events if e.index == 57]
    if (event.kind, event.selector, event.parameter, event.x, event.y) != (3, 0x18, 0, 1664, 2480):
        raise ValueError("Unexpected Head Gunner placement")
    for a, v in ((BODY, 1), (BODY + 5, event.x), (BODY + 8, event.y),
                 (BODY + 10, event.selector), (0x1E5D, 1456), (0x1E60, 2336),
                 (0x09DD, 1500), (0x09E0, 2479), (0x09F8, 0xB404), (0x09FF, 16)):
        p.put(a, v, 2)
    p.put(0x1FBE, 0 if reinforced else 64)
    return p


def visit(p, tick):
    p.d = 0
    for a in (0x09CB, 0x09CC):
        p.put(a, tick)
    for a in (0xA4, 0xE8, 0xE9, 0xEA, 0xEB, 0xEC, 0xED, 0x09D3, 0x1F38):
        p.put(a, 0)
    p.run(0x00D9B1, stop=(0x00D9D8,), limit=20000)


def aim_point(angle):
    """Choose a representative 1/4 major-axis ratio, rotating clockwise from up."""
    x, y = [(0, -80), (20, -80), (40, -80), (60, -80),
            (80, -80), (80, -60), (80, -40), (80, -20)][angle % 8]
    for _ in range(angle // 8):
        x, y = -y, x
    return 128 + x, 112 + y


def steer(p, angle, vx, vy, *, prior=0, wait=1):
    x, y = aim_point(angle)
    for a, v in ((SHOT + 5, 128), (SHOT + 8, 112), (0x09DD, x), (0x09E0, y),
                 (SHOT + 26, vx), (SHOT + 28, vy), (SHOT + 55, 256 + prior)):
        p.put(a, v, 2)
    p.put(SHOT + 52, wait)
    p.run(0x04F6EF, stop=(0x04F72E,))


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires the X3 USA image")
class GunnerFlight(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X3")
        cls.base = foreground(cls.image, 5, 5)

    def test_factory_owns_vertical_clear_and_retains_both_fractions(self):
        for right in (0, 1):
            for low in (0, 1):
                for reinforced in (0, 1):
                    p = Probe(self.image, db=6, d=BODY)
                    p.put(BODY + 5, 900, 2)
                    p.put(BODY + 8, 600, 2)
                    for a, v in ((17, right << 6), (54, low), (56, reinforced)):
                        p.put(BODY + a, v)
                    p.put(SHOT + 28, 0x7AAA, 2)
                    p.put(SHOT + 4, 199)
                    p.put(SHOT + 7, 203)
                    p.run(0x07C64B)
                    self.assertIn(0x07C697, p.trace)
                    self.assertEqual((p.word(SHOT), p.word(SHOT + 10), p.word(SHOT + 28)), (1, 11, 0))
                    self.assertEqual(p.byte(SHOT + 56), reinforced)
                    p.d = 0
                    p.run(0x00DC59)
                    sign = 1 if right else -1
                    self.assertIn(0x04F66F, p.trace)
                    self.assertIn(0x04F685 if right else 0x04F68D, p.trace)
                    self.assertNotIn(0x02D6F8, p.trace)
                    self.assertEqual((p.word(SHOT), p.byte(SHOT + 4), p.byte(SHOT + 7)), (0x201, 199, 203))
                    self.assertEqual((p.word(SHOT + 5), p.word(SHOT + 8)),
                                     (900 + sign * (15 if low else 12), 596 if low else 592))
                    self.assertEqual((p.word(SHOT + 26), p.word(SHOT + 28), p.word(SHOT + 30)),
                                     ((sign * (624 + reinforced * 256)) & 65535, 0, 0))
                    self.assertEqual((p.word(SHOT + 32), p.byte(SHOT + 52), p.byte(SHOT + 57),
                                      p.byte(SHOT + 58)), (0xD231, 10, 5, 48))

    def test_two_flights_on_the_original_stage_five_wall(self):
        for reinforced, crash, residue in ((True, 74, (80, 116)), (False, 80, (176, 0))):
            p = gunner(self.image, reinforced, self.base)
            smoke = []
            for tick in range(crash + 2):
                visit(p, tick)
                if tick == 0:
                    self.assertEqual((p.word(BODY + 8), p.byte(BODY + 56)), (2472, int(reinforced)))
                if tick < 60:
                    self.assertEqual(p.word(SHOT), 0)
                if tick == 60:
                    self.assertLess(p.trace.index(0x00DC59), p.trace.index(0x07C64B))
                    self.assertNotIn(0x04F62B, p.trace)
                    self.assertEqual((p.word(SHOT), p.word(SHOT + 5), p.word(SHOT + 8)), (1, 1652, 2464))
                if tick == 61:
                    self.assertIn(0x04F66F, p.trace)
                    self.assertNotIn(0x02D6F8, p.trace)
                if 62 <= tick < crash:
                    i = tick - 61
                    self.assertEqual(p.word(SHOT + 5) * 256 + p.byte(SHOT + 4),
                                     1652 * 256 - i * (880 if reinforced else 624))
                    self.assertEqual(p.byte(SHOT + 58), 48 - i)
                    follows = reinforced and i >= 10
                    self.assertEqual(0x04D308 in p.trace, follows)
                    self.assertEqual(p.word(SHOT + 28), 0xFF84 if follows else 0)
                    self.assertEqual(p.byte(SHOT + 55), i - 9 if follows else 0)
                    self.assertEqual(p.word(SHOT + 8) * 256 + p.byte(SHOT + 7),
                                     2464 * 256 + (max(0, i - 10) * 124 if reinforced else 0))
                    self.assertEqual(0x04F768 in p.trace, i % 5 == 0)
                    if i % 5 == 0:
                        slot = EFFECTS[len(smoke)]
                        smoke.append((tick, p.word(slot + 5), p.word(slot + 8)))
                        self.assertEqual(p.word(slot + 28), 80)
                if tick == crash:
                    self.assertIn(0x04F6E9, p.trace)
                    self.assertNotIn(0x04F6EF, p.trace)
                    self.assertNotIn(0x04F739, p.trace)
                    self.assertEqual((p.word(SHOT), p.byte(SHOT + 43), p.word(SHOT + 5)), (0x401, 2, 1608))
                    self.assertEqual(p.word(SHOT + 8), 2465 if reinforced else 2464)
                    self.assertEqual(p.byte(SHOT + 58), 48 - (tick - 62))
            self.assertEqual(smoke, [(66, 1644, 2464), (71, 1627, 2464)] if reinforced else
                             [(66, 1649, 2464), (71, 1637, 2464), (76, 1625, 2464)])
            self.assertLess(p.trace.index(0x04D6E0), p.trace.index(0x02D933))
            self.assertEqual(p.word(SHOT), 0)
            self.assertEqual((p.byte(SHOT + 4), p.byte(SHOT + 7)), residue)
            if not reinforced:
                for tick in range(crash + 2, 110):
                    visit(p, tick)
                self.assertEqual((p.word(SHOT), p.word(SHOT + 5), p.word(SHOT + 8)), (0x201, 1649, 2468))
                self.assertEqual((p.byte(SHOT + 4), p.byte(SHOT + 7)), residue)


    def test_all_32_headings_and_the_vertical_sign_latch(self):
        p = Probe(self.image, db=6, d=SHOT)
        speeds = (0, 124, 228, 307, 361, 409, 457, 496, 512)
        for angle in range(32):
            vertical = speeds[abs((angle & 15) - 8)] * (-1 if 8 < angle < 24 else 1)
            for vx in (-880, 880):
                forward = angle not in (0, 16) and (angle > 16) == (vx < 0)
                for prior, vy in ((0, 0), (1, -222), (1, 0), (1, 222)):
                    steer(p, angle, vx, vy, prior=prior)
                    change = forward and (prior == 0 or (vertical < 0) == (vy < 0))
                    if angle in (0, 16):
                        self.assertEqual(p.a & 255, angle)
                        self.assertNotIn(0x04F70C, p.trace)
                    else:
                        self.assertEqual(p.x, 4 * angle)
                        self.assertIn(0x04F70C, p.trace)
                    self.assertEqual(0x04F725 in p.trace, change)
                    self.assertEqual(p.word(SHOT + 26), vx & 65535)
                    self.assertEqual(p.word(SHOT + 28), (vertical if change else vy) & 65535)
                    self.assertEqual(p.word(SHOT + 55), 256 + prior + int(change))
                    self.assertEqual((p.byte(SHOT + 52), p.m, p.ix, p.db, p.d, p.s),
                                     (1, 8, 8, 6, SHOT, 0x1FF))
        # Expiry increments +$34 back to one, even if the aim was rejected.
        steer(p, 24, 880, 0)
        self.assertEqual((p.byte(SHOT + 52), p.byte(SHOT + 55)), (1, 0))
        steer(p, 24, -880, 0, wait=0)
        self.assertEqual(p.byte(SHOT + 52), 255)
        self.assertNotIn(0x04D308, p.trace)
        # Synthetic overflow proves INC is a word operation spanning +$38.
        steer(p, 24, -880, 0, prior=255)
        self.assertEqual(p.word(SHOT + 55), 0x0200)

    @unittest.skipUnless(all(os.environ.get("XSHARP_TEST_ROM_" + g) for g in ("X1", "X2")),
                         "Requires all three USA images")
    def test_three_aim_readers_agree_on_bins_seams_and_word_wrap(self):
        specs = (("X1", 0x84A07C, 0x0BAD, 0x86BB5A), ("X2", 0x08DD6A, 0x09DD, 0x06B04F),
                 ("X3", 0x04D308, 0x09DD, 0x06B42C))
        samples = [(128, 112, 0)]
        for angle in range(32):
            samples.append((*aim_point(angle), angle))
        # Exact odd-eighth ratios stay in the lower sector. One more
        # horizontal pixel advances the bin when the major axis is 80.
        for i in range(4):
            samples.extend(((138 + 20 * i, 32, i), (139 + 20 * i, 32, i + 1)))
        for dx, dy, value in ((-32768, -32768, 16), (8192, -8193, 0), (-8191, -8192, 28),
                              (65535, 1, 20), (1, 65535, 4), (32767, 32767, 12)):
            samples.append(((128 + dx) & 65535, (112 + dy) & 65535, value))
        reference = None
        for game, entry, target, table in specs:
            image = asm.load_game(game)
            p = Probe(image, db=table >> 16, d=SHOT, p=C | N | V)
            status = p.p
            p.put(SHOT + 5, 128, 2)
            p.put(SHOT + 8, 112, 2)
            observed = []
            for x, y, angle in samples:
                p.put(target, x, 2)
                p.put(target + 3, y, 2)
                p.run(entry)
                self.assertEqual((p.word(0), p.word(2), p.word(4), p.word(6)), (128, 112, x, y))
                self.assertEqual((p.d, p.db, p.s, p.p), (SHOT, table >> 16, 0x1FF, status))
                self.assertEqual(p.a & 255, angle)
                self.assertEqual(p.byte(table + p.x), angle)
                observed.append((p.x, p.a & 255))
            if reference is None:
                reference = observed
            self.assertEqual(observed, reference)

    def test_effect_slots_preserve_fractions_and_wrap_the_integer_offset(self):
        for right, start, expected in ((False, 65530, 4), (True, 5, 65530)):
            p = Probe(self.image, d=SHOT, db=6, x=5, y=7, p=C | N | V)
            status = p.p
            last = EFFECTS[-1]
            for slot in EFFECTS[:-1]:
                p.put(slot, 0x0100, 2)
            p.put(SHOT + 5, start, 2)
            p.put(SHOT + 8, 1640, 2)
            p.put(SHOT + 17, 64 if right else 0)
            p.put(last + 4, 195)
            p.put(last + 7, 237)
            p.run(0x04F768)
            self.assertEqual(p.trace.count(0x02D85E), 40)
            self.assertEqual((p.d, p.db, p.p, p.s), (SHOT, 6, status, 0x1FF))
            self.assertEqual((p.word(last), p.word(last + 2), p.byte(last + 10)), (0x101, 16, 16))
            self.assertEqual((p.word(last + 5), p.word(last + 8)), (expected, 1640))
            self.assertEqual((p.byte(last + 4), p.byte(last + 7)), (195, 237))
            self.assertEqual((p.word(last + 26), p.word(last + 28)), (0, 80))
            self.assertEqual((p.byte(last + 17), p.byte(last + 18), p.byte(last + 22)), (36, 2, 23))
            self.assertIn(0x04B967, p.trace)
            for slot in EFFECTS[:-1]:
                self.assertEqual(p.word(slot), 0x100)

    def test_failed_smoke_request_still_reloads_five(self):
        p = Probe(self.image, d=SHOT, db=6)
        p.put(SHOT + 57, 1)
        for slot in EFFECTS:
            p.put(slot, 1)
        p.run(0x04F72C, stop=(0x04F739,))
        self.assertEqual(p.trace.count(0x02D85E), 40)
        self.assertIn(0x04F76F, p.trace)
        self.assertNotIn(0x04F771, p.trace)
        self.assertFalse(any(EFFECT <= (a & 65535) < EFFECTS.stop for a, _ in p.writes))
        self.assertEqual(p.byte(SHOT + 57), 5)
        p.put(EFFECT, 0)
        for t in range(1, 6):
            p.run(0x04F72C, stop=(0x04F739,))
            self.assertEqual(p.byte(SHOT + 57), 5 - t if t < 5 else 5)
            self.assertEqual(0x04F771 in p.trace, t == 5)
            self.assertEqual(p.byte(EFFECT), int(t == 5))

    def test_alternate_dispatch_offsets_under_supplied_modes(self):
        # Enter after normal horizontal setup. Source of modes 6/8/10 in
        # this actor is unproven. Mode 6's external service requires +$33.
        base = gunner(self.image, True, self.base)
        for tick in range(62):
            visit(base, tick)
        for mode, timer, tag, address, value in (
                (6, 2, 1, 0x04F6D5, 1), (6, 0, 1, 0x04F6D5, 255),
                (6, 1, 1, 0x02DB3F, 30), (6, 2, 129, 0x02DB3F, 30),
                (8, 0, 0, 0x04F6D5, 0), (10, 1, 1, 0x02DDF6, 0)):
            p = deepcopy(base)
            p.d = 0
            for off, v in ((1, mode), (48, timer), (51, tag)):
                p.put(SHOT + off, v)
            p.run(0x00DC59, limit=2000)
            self.assertIn(address, p.trace)
            self.assertEqual(p.byte(SHOT + 48), value)
            self.assertEqual(p.byte(SHOT + 1), 2 if mode == 8 else mode)
            self.assertEqual((p.word(SHOT + 5), p.byte(SHOT + 58)),
                             (1648, 47) if address == 0x04F6D5 else (1652, 48))


if __name__ == "__main__":
    unittest.main()
