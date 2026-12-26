"""X3 USA. Spinning Blade, ordinary Frost Shield and charged Tornado Fang.

Drive the shared player and weapon passes from a stationary stage 01 setup
or the water boundary on stage 04. Supply held and pressed bits directly.
The receiver tests relocate the player beside an original placement and
run both controllers, without asserting a route to those coordinates.
"""
from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
import native_placements as placements
from test_x3_frost_scan import ARM as W, D as PLAYER, SLOTS, charged, tick
from test_x3_frost_water import charged_fall


WALK, REQUEST, FANG = 0x00DB9F, 0x00872F, 0x01BE58
RECEIVER = 0x0D18
SECOND = W + 0x40
REFERENCE = {0x34: (7, 1912, 1864, 0x3CAA18, 0xC59E),
             0x3C: (6, 856, 948, 0x01CDF5, 0xC624)}
COUNTS = (0x0A0D, 0x0A55, 0x0A9C, 0x1F35)
UPLOADS = ((0x2CFDC0, 0x2CFE20), (0x2CFE80, 0x2CFEE0), (0x2CFF40, 0x2CFFA0), (0x2CFB80, 0x2CFD00))


def _point(p, slot=W):
    return p.word(slot + 5), p.word(slot + 8)


def _signed(value):
    return value - 65536 if value & 32768 else value


def _motion(p, slot=W):
    return [*[p.word(slot + i + 1) * 256 + p.byte(slot + i) for i in (4, 7)],
            _signed(p.word(slot + 26)), -_signed(p.word(slot + 28))]


def _queue(p):
    """Committed transfer metadata only, before any DMA consumer."""
    rows = []
    for a in range(0x0500, 0x0500 + p.byte(0xA4), 8):
        if p.byte(a) != 0x80:
            raise ValueError(f"Uncommitted request at {a:04X}")
        rows.append((p.word(a + 1), p.word(a + 3), p.word(a + 5) | (p.byte(a + 7) << 16)))
    return rows


def _input(p, t, held, pressed=0):
    p.put(0x0A0F, held)
    p.put(0x0A13, pressed)
    tick(p, t)


def _idle(image, weapon):
    # Reuse the foreground and standing setup, removing its pending release.
    p = charged(image)
    p.put(PLAYER + 0x59, 0)
    p.put(PLAYER + 0x33, weapon)
    p.put(0x1FB9 + weapon, 0x5C00, 2)
    p.put(0x1FD1, 2)
    _input(p, 0, 0)
    if p.byte(PLAYER + 0x50) != 255 or p.word(0x0A09) != 0xCE45 or p.byte(W):
        raise ValueError("Unexpected idle pose before the first Shot")
    return p


def _blade(base, right=False):
    p = deepcopy(base)
    _input(p, 1, 0x40 | right, 0x40 | right)
    return p


def _ice(image, y, *, right=False, resident=0):
    p = charged_fall(image, y)
    p.put(PLAYER + 0x59, 0)
    p.put(0x1F64, resident)
    _input(p, 0, 0x40 | right, 0x40 | right)
    return p


def _quick_fang(image):
    # Independent shortened setup. The held-input test verifies the natural
    # charge path before measuring its first debit and cleanup.
    p = _idle(image, 16)
    for i, v in ((0x58, 8), (0x5B, 1), (0x8E, 1), (0x8F, 1)):
        p.put(PLAYER + i, v)
    _input(p, 1, 0x40)
    if p.word(W + 1) != 2 or p.byte(W + 10) != 23 or p.byte(W + 55) != 1:
        raise ValueError("Expected the initial two charged passes")
    return p


def _impact(image, base, actor, right, distance):
    """Supply gun and player centers relative to an actual receiver placement."""
    stage, x, y, pc, box = REFERENCE[actor]
    events = placements.decode_directory(image, placements.DIRECTORIES["X3"])[stage][2]
    if not any(e.kind == 3 and e.selector == actor and (e.x, e.y, e.parameter) == (x, y, 0) for e in events):
        raise ValueError("Expected receiver placement with subtype zero")
    p = deepcopy(base)
    sign = 1 if right else -1
    for addr, value in ((PLAYER + 5, x - sign * (distance + 15)), (PLAYER + 8, y + 9),
                        (0x1E5D, x - 128), (0x1E60, y - 112), (RECEIVER, 1),
                        (RECEIVER + 5, x), (RECEIVER + 8, y), (RECEIVER + 10, actor)):
        p.put(addr, value, 2)
    p.put(PLAYER + 17, 0x46 if right else 6)
    tick(p, 2, walker_only=True)
    if _point(p) != (x - sign * distance, y + 6) or p.byte(W + 55) != 2:
        raise ValueError("Unexpected pose or age at contact")
    p.d = RECEIVER
    p.run(pc)
    if p.word(RECEIVER + 32) != box or p.word(RECEIVER + 39) != 0x0805:
        raise ValueError("Expected a five-HP row-eight receiver")
    p.run(pc)
    if 0x04CB74 not in p.trace or p.word(RECEIVER + 39) != 0x0805 or p.byte(RECEIVER + 2):
        raise ValueError("Unexpected receiver outcome")
    return p


def _fang_row(p, t, x, y):
    px, py, vx, vy = _motion(p)
    return [t, px - x * 256, py - y * 256, vx, vy, p.byte(W + 55),
            p.byte(W + 58), int(p.byte(W + 1) == 2)]


def fang_runs(image):
    """Compare measured carrier motion after $34, holding fixed gun and facing.

    t0 is immediately after the receiver pass. Each subsequent visit advances
    only the weapon. Rows contain t, X and Y relative to the rock, VX and VY
    (1/256 pixels, positive down), age, upload count and attachment state.
    """
    base = _quick_fang(image)
    _, x, y, _, _ = REFERENCE[0x34]
    rows = {}
    for right in (False, True):
        for distance in (25, 27, 28):
            name = ("right" if right else "left") + str(distance)
            p = _impact(image, base, 0x34, right, distance)
            rows[name] = [_fang_row(p, 0, x, y)]
            for t in range(1, 14):
                tick(p, t + 2, walker_only=True)
                rows[name].append(_fang_row(p, t, x, y))
    return rows


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires the X3 USA image")
class WeaponSuccessors(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X3")

    def test_two_blades_turn_together_and_integrate_after_visibility_clears(self):
        base = _idle(self.image, 8)
        for right, x, invisible in ((False, 2481, 85), (True, 2509, 101)):
            p = _blade(base, right)
            sign = 1 if right else -1
            self.assertEqual((p.trace.count(0x01A08F), p.trace.count(0x01A0BA)), (2, 1))
            self.assertEqual((p.byte(0x09D3), p.word(0x09A2), p.word(0x09A4)), (4, 63, 63))
            self.assertEqual((p.byte(0x0A0D), p.word(0x1FC1)), (2, 0xDB00))
            for i, slot in enumerate((W, SECOND)):
                self.assertEqual((p.word(slot + 10), p.word(slot + 32), p.word(slot + 49)),
                                 (10 + 256 * i, 0xB9BC, 0xE0E4))
                self.assertEqual(p.byte(slot + 17), 6 | (64 * right) | (128 * i))
                self.assertEqual(_motion(p, slot), [x * 256, 1435 * 256, sign * 1024, 0])
            for t in range(1, invisible + 2):
                tick(p, t + 1, walker_only=True)
                self.assertEqual(p.trace.count(0x01A109), 2)
                self.assertNotIn(0x01A133, p.trace)
                self.assertEqual(p.trace.count(0x01A12D), 2 if t == 32 else 0)
                ramp = min(t, 12)
                dx = t * (1024 - 16 * (t + 1))
                dy = 8 * ramp * (ramp + 1) + (t - ramp) * 208
                for slot, vertical in ((W, 1), (SECOND, -1)):
                    self.assertEqual(_motion(p, slot), [x * 256 + sign * dx, 1435 * 256 + vertical * dy,
                                                      sign * (1024 - 32 * t), vertical * 16 * ramp])
                    self.assertEqual(p.byte(slot + 56), 30)
                    self.assertEqual(p.byte(slot + 2), 2 if t >= 32 else 0)
                    self.assertEqual(p.byte(slot + 14), 0 if t >= invisible else 129)
                    self.assertEqual(p.byte(slot + 1), 10 if t > invisible else 2)
                    if t <= invisible:
                        self.assertEqual(p.byte(slot + 23) & 127, t % 12 // 3 * 2 + int(t % 3 == 2))
            tick(p, invisible + 2, walker_only=True)
            self.assertEqual((p.word(W), p.word(SECOND), p.byte(0x0A0D)), (0, 0, 0))
            self.assertEqual((p.byte(0x09D3), p.word(0x09A2), p.word(0x09A4)), (4, 57, 57))

    def test_synthetic_full_weapon_pool_skips_sibling_only(self):
        p = _idle(self.image, 8)
        p.d = W
        for slot in SLOTS:
            p.put(slot, 1)
        for addr, value in ((W + 10, 10), (0x09EF, 49), (0x0A0D, 9), (0x09D3, 0)):
            p.put(addr, value)
        p.run(0x01A035)
        self.assertIn(0x01A0FD, p.trace)
        self.assertNotIn(0x01A0D0, p.trace)
        self.assertIn(0x01A0BA, p.trace)
        self.assertEqual((p.byte(0x0A0D), p.byte(0x09D3), p.word(0x09A2)), (9, 2, 63))
        self.assertEqual((p.word(W + 32), p.word(W + 49)), (0xB9BC, 0xE0E4))

    def test_blade_hit_burst_limit_is_checked_once_per_batch(self):
        # The first Earth Commander overlap is supplied. Only the lower
        # blade is accepted. Keep the upper one running as a control.
        base = _blade(_idle(self.image, 8))
        base.d = RECEIVER
        base.put(RECEIVER, 1)
        base.put(RECEIVER + 10, 6)
        base.run(0x02E15C)
        for offset, v in ((5, 2481), (8, 1435), (32, 0xBCD3)):
            base.put(RECEIVER + offset, v, 2)
        base.put(RECEIVER + 14, 1)
        base.run(0x04CB74)
        self.assertEqual((base.byte(W + 1), base.byte(SECOND + 1)), (6, 2))
        for count, space in ((0, 3), (9, 3), (10, 3), (9, 2), (9, 1), (9, 0)):
            p = deepcopy(base)
            p.put(0x0A82, count)
            if space < 3:
                for a in range(0x1838 + space * 32, 0x1D18, 32):
                    p.put(a, 1)
            tick(p, 2, walker_only=True)
            self.assertEqual((p.byte(W + 1), p.byte(SECOND + 1)), (10, 2))
            tries = 3 if count < 10 else 0
            made = min(tries, space)
            self.assertEqual((p.trace.count(0x02D9A8), p.trace.count(0x02D9D5)), (tries, made))
            self.assertEqual(p.byte(0x0A82), count + made)
            if made:
                parts = [p.word(a + 10) for a in range(0x1838, 0x1838 + made * 32, 32)]
                self.assertEqual(parts, [0x137, 0x237, 0x237][:made])
            params = [v for a, v in p.writes if (a & 65535) == 2]
            if count == 9:
                self.assertEqual(params[-1], 1 if made < 2 else (2 if made == 2 else 0x78))

    def test_frost_launch_material_at_stage04_pixel_boundary(self):
        for y, material, variant, first, marker in ((963, 0, 0, 70, 0x8B2F), (964, 14, 1, 72, 0x8BB4),
                                                   (980, 13, 1, 72, 0x8BB4)):
            p = _ice(self.image, y)
            self.assertEqual(_point(p), (2667, y - 4))
            self.assertIn(0x01A6C6, p.trace)
            self.assertEqual((p.word(W + 20), p.word(W + 32), p.word(W + 49)), (marker, 0xB9EA, 0xE485))
            self.assertEqual((p.byte(W + 57), p.word(W + 26), p.word(W + 28)), (variant, 0xFFF0, 0))
            self.assertEqual(_queue(p)[-1], (0x6300, 0x400, 0x2CDE20))
            self.assertEqual((p.byte(0x1F64), p.byte(W + 56), p.byte(W + 48)), (1, 1, 4))
            q = deepcopy(p)
            q.d = W
            q.run(0x04BE4F)
            self.assertEqual(q.a & 255, material)
            for t in range(1, first + 1):
                tick(p, t, walker_only=True)
                self.assertEqual(p.byte(W + 2), 0 if t < first else 2)
                if t <= 2:
                    command = (0x6500, 0x300, 0x2CE220) if t == 1 else (0x6700, 0x100, 0x2CE520)
                    self.assertEqual(_queue(p), [command])
                    self.assertEqual((p.byte(W + 56), p.byte(W + 48)), (0, 3) if t == 1 else (255, 0))
            self.assertIn(0x01A752, p.trace)
            self.assertEqual((p.word(W + 32), p.word(W + 60)),
                             (0xB9FE, 0xFD00) if variant else (0xB9F4, 0xFC00))

    def test_frost_recoil_and_cached_graphics_use_independent_gates(self):
        # Right puts the muzzle inside material $3B at the same height as
        # the left-facing water case. Residency is an explicit control.
        for resident in (0, 1, 255):
            p = _ice(self.image, 964, right=True, resident=resident)
            self.assertEqual((_point(p), p.byte(W + 57), p.word(W + 26)), ((2695, 960), 0, 16))
            self.assertEqual(p.byte(0x1F64), resident or 1)
            self.assertEqual(REQUEST in p.trace, resident == 0)
            for t in range(1, 5):
                tick(p, t, walker_only=True)
                self.assertEqual(p.byte(W + 2), 12)
                self.assertEqual(REQUEST in p.trace, not resident and t <= 2)
                self.assertEqual(p.byte(W + 48), 4 - t if resident or t == 1 else 0)
                self.assertEqual(_signed(p.word(W + 26)), 512 if t % 2 else -512)
                if t == 1:
                    self.assertIn(0x01A790, p.trace)
                    self.assertNotIn(0x01A736, p.trace)

    def test_held_shot_admits_fang_advances_twice_and_debits_before_pose_check(self):
        p = _idle(self.image, 16)
        arrivals = []
        for n in range(1, 209):
            _input(p, n, 0x40 if n <= 206 else 0, 0x40 if n == 1 else 0)
            if n == 1:
                self.assertEqual((p.byte(W + 10), p.word(0x1FC9)), (14, 0xDB00))
            if n == 141:
                self.assertEqual((p.byte(PLAYER + 0x58), p.byte(PLAYER + 0x5B), p.word(W)), (8, 1, 0))
            if n < 142:
                self.assertNotIn(FANG, p.trace)
                continue
            self.assertEqual(p.trace.count(FANG), 2 if n == 142 else 1)
            self.assertEqual([p.byte(a) for a in COUNTS], [1 if n < 208 else 0] * 4)
            if n == 142:
                self.assertEqual((p.byte(W + 10), _point(p), p.word(0x0A09)), (23, (2480, 1436), 0xCE45))
                self.assertEqual((p.byte(0x09EF), p.byte(W + 23), p.word(W + 32)), (49, 140, 0xBAEE))
                self.assertEqual(p.trace.count(WALK), 2)
                order = (0x04B7C5, 0x04B81B, 0x01BE69, 0x01BE99, 0x01BEB4, 0x01BEFE)
                self.assertEqual([a for a in p.trace if a in order], list(order))
            if n < 207:
                age = n - 141
                self.assertEqual((p.byte(W + 55), p.byte(W + 58)), (age, age // 2))
                self.assertEqual(p.word(0x1FC9), 0xDB00 if age < 64 else 0xD800)
                rows = [r for r in _queue(p) if r[0] in (0x6520, 0x6620)]
                if age % 2 == 0:
                    a, b = UPLOADS[(age // 2 - 1) % 4]
                    self.assertEqual(rows, [(0x6520, 96, a), (0x6620, 96, b)])
                    self.assertIn(0x01BF11, p.trace)
                    arrivals.append(n)
                else:
                    self.assertEqual(rows, [])
                    self.assertNotIn(0x01BF11, p.trace)
            if n == 204:
                # Deliberately change just one predicate before the next
                # isolated sustain pass. The full route continues unmodified.
                for lose_input in (True, False):
                    q = deepcopy(p)
                    q.put(0x0A0F if lose_input else 0x0A09, 0)
                    tick(q, 205, walker_only=True)
                    self.assertEqual(q.byte(W + 1), 10)
                    self.assertEqual(q.byte(W + 55), 63 if lose_input else 64)
                    self.assertEqual(q.word(0x1FC9), 0xDB00 if lose_input else 0xD800)
                    self.assertNotIn(0x01BF11, q.trace)
            if n == 207:
                self.assertEqual((p.byte(W + 1), p.byte(W + 55)), (10, 65))
                self.assertNotIn(0x01BEBA, p.trace)
            if n == 208:
                self.assertIn(0x01BF52, p.trace)
                self.assertEqual(p.word(W), 0)
        self.assertEqual(arrivals, list(range(143, 206, 2)))

    def test_reflection_sources_and_one_pixel_outside(self):
        base = _quick_fang(self.image)
        for actor, boundary in ((0x34, 27), (0x3C, 28)):
            for right in (False, True):
                for distance in (boundary - 1, boundary, boundary + 1):
                    p = _impact(self.image, base, actor, right, distance)
                    hit = distance <= boundary
                    self.assertEqual(0x04CFEF in p.trace, hit)
                    self.assertEqual((p.word(W + 1), p.byte(W + 48)), (4, 1) if hit else (2, 0))
                    self.assertEqual(p.byte(0x09D3), 2 if hit else 0)
                    if hit:
                        self.assertEqual(p.byte(0x09A2), 0x2A)
                    tick(p, 3, walker_only=True)
                    self.assertEqual(0x01BF1B in p.trace, hit)
                    self.assertEqual(0x01BEB4 in p.trace, not hit)
                    self.assertEqual(p.byte(W + 55), 2 if hit else 3)
                    self.assertEqual(p.word(W + 32), 0xBAEE)

    def test_fang_reflected_motion_preserves_the_last_rectangle_and_freezes_age(self):
        for key, rows in fang_runs(self.image).items():
            sign = -1 if key.startswith("right") else 1
            distance = int(key[-2:])
            for t, x, y, vx, vy, age, uploads, attached in rows:
                if distance == 28:
                    self.assertEqual((x, y, vx, vy, age, uploads, attached),
                                     (sign * 28 * 256, 1536, 0, 0, t + 2, 1 + t // 2, 1))
                else:
                    self.assertEqual((x, y), (sign * (distance * 256 + 768 * t),
                                              1536 - 768 * t + 32 * t * (t + 1)))
                    self.assertEqual((vx, vy), (sign * 768, 64 * t - 768) if t else (0, 0))
                    self.assertEqual((age, uploads, attached), (2, 1, 0))

    def test_reflected_visibility_exit_and_counter_cleanup(self):
        base = _quick_fang(self.image)
        for right, invisible in ((False, 45), (True, 46)):
            p = _impact(self.image, base, 0x34, right, 25)
            for t in range(1, invisible + 3):
                tick(p, t + 2, walker_only=True)
                self.assertEqual(0x01BF1F in p.trace, t == 1)
                self.assertEqual(0x01BF4A in p.trace, t <= invisible)
                self.assertEqual(0x01BF52 in p.trace, t == invisible + 2)
                self.assertEqual(p.byte(W + 14), 0 if t >= invisible else 129)
                self.assertEqual(p.word(W + 32), 0xBAEE)
                self.assertEqual([p.byte(a) for a in COUNTS], [int(t < invisible + 2)] * 4)
            self.assertEqual(p.word(W), 0)


if __name__ == "__main__":
    unittest.main()
