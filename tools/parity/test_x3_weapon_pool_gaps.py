"""X3 USA. Uncharged Parasitic Bomb carrier selection and terrain continuations.

Supply a column-eight overlap and use the native reaction path, wrap script
and weapon walker. Target records are explicit test inputs. The comparison
does not include a player route, the captive controller or combat after lock.
"""
from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
import native_placements as placements
from native_probe import C, Probe
from test_x3_bank01_pickups import foreground


BOMB, CAPTIVE, FIRST, SECOND = 0x10D8, 0x0D18, 0x0D58, 0x0D98
SELECT, STEP, AIM = 0x019927, 0x02D78E, 0x04D323
NEAR, FAR = (144, 112), (208, 144)
BOX = {3: 0xBC9E, 6: 0xBCD3, 14: 0xBD5B}
REACTION = {3: 6, 6: 2, 14: 4}


def _attach(p, actor=6, x=128, y=112, vx=768):
    p.d = CAPTIVE
    p.put(CAPTIVE, 1)
    p.put(CAPTIVE + 10, actor)
    p.run(0x02E15C)
    for a, v in ((CAPTIVE + 5, x), (CAPTIVE + 8, y), (CAPTIVE + 32, BOX[actor]),
                 (BOMB, 0x0201), (BOMB + 5, x), (BOMB + 8, y), (BOMB + 10, 8),
                 (BOMB + 22, 6), (BOMB + 26, vx), (BOMB + 32, 0xB925), (BOMB + 49, 0xDFDC)):
        p.put(a, v, 2)
    for a, v in ((CAPTIVE + 14, 1), (BOMB + 14, 1), (BOMB + 17, 0x46 if vx > 0 else 6),
                 (0x0A0D, 1), (0x0A61, 1)):
        p.put(a, v)
    p.run(0x04CB74)
    if (0x04D00E not in p.trace or p.word(CAPTIVE + 51) != BOMB or p.word(BOMB + 56) != CAPTIVE
            or p.byte(BOMB + 3) != REACTION[actor] or p.byte(CAPTIVE + 1) != 10):
        raise ValueError(f"Unexpected Parasitic Bomb attachment to {actor}")
    return p


def _tick(p):
    p.d = 0
    for a in range(0xE8, 0xED):
        p.put(a, 0)
    p.run(0x00DB9F, limit=5000)


def _wrap(p):
    reaction = p.byte(BOMB + 3)
    for n in range(28):
        _tick(p)
        state = (p.byte(BOMB + 1), p.byte(BOMB + 2), p.byte(BOMB + 3))
        if state != ((2, reaction, 0) if n == 27 else (2 if n else 0, 0, reaction)):
            raise ValueError(f"Unexpected phase at wrap visit {n}")
    if (p.byte(BOMB + 10), p.word(BOMB + 32)) != (30, 0xB92F):
        raise ValueError("Carrier must use column 30 and its own rectangle")
    return p


def _target(p, slot, point, row=3):
    p.put(slot, 0x0201, 2)
    p.put(slot + 5, point[0], 2)
    p.put(slot + 8, point[1], 2)
    p.put(slot + 14, 1)
    p.put(slot + 40, row)


def _signed(v):
    return v - 65536 if v >= 32768 else v


def _sample(p, t):
    lock = p.word(BOMB + 58) if p.byte(BOMB + 3) else 0
    slot = {0: 0, FIRST: 1, SECOND: 2}[lock]
    return [t, *[p.word(BOMB + i + 1) * 256 + p.byte(BOMB + i) for i in (4, 7)],
            _signed(p.word(BOMB + 26)), -_signed(p.word(BOMB + 28)), slot]


CASES = ("empty", "single", "later", "farFirst", "nearFirst", "retired", "coincident")


def seek_runs(image):
    """Weapon-only visits relative to the completion of the actual wrap.

    Rows are t, X, Y, VX, VY (positive Y down, 1/256 pixels) and chosen
    target index (0 for none, 1 for $0D58, 2 for $0D98). Inactive target
    coordinates remain in memory. The enemy walker is outside this test.
    """
    base = _wrap(_attach(Probe(image, db=6)))
    result = {}
    for case in CASES:
        p = deepcopy(base)
        if case not in ("empty", "later"):
            _target(p, FIRST, NEAR if case == "nearFirst" else FAR)
        if case in ("farFirst", "nearFirst", "coincident"):
            _target(p, SECOND, NEAR if case == "farFirst" else FAR)
        result[case] = [_sample(p, 0)]
        for t in range(1, 13):
            if case == "later" and t == 5:
                _target(p, FIRST, FAR)
            if case == "retired" and t == 7:
                p.put(FIRST, 0)
                _target(p, SECOND, NEAR)
            _tick(p)
            result[case].append(_sample(p, t))
    return result



def lifetime(image, actor):
    """Carry update that enters termination, before two later cleanup visits."""
    p = _wrap(_attach(Probe(image, db=6), actor))
    for t in range(1, 256):
        _tick(p)
        if p.byte(BOMB + 1) == 10:
            if 0x0199EF not in p.trace:
                raise ValueError(f"Unrelated termination at {t}")
            return t
    raise ValueError("No timer exit")


def _blady(image, vx, dy=0):
    p = foreground(image, 3, 3)
    events = placements.decode_directory(image, placements.DIRECTORIES["X3"])[3][2]
    marker = next(e for e in events if e.kind == 3 and e.selector == 3)
    if (marker.x, marker.y, marker.parameter) != (3184, 2384, 0):
        raise ValueError("Unexpected first Blady marker")
    x, y = marker.x, marker.y + dy
    p.put(0x1E5D, x - 128, 2)
    p.put(0x1E60, y - 112, 2)
    return _wrap(_attach(p, 3, x, y, vx))


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires the X3 USA image")
class CarrierTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X3")

    def test_target_order_delayed_arrival_and_retirement(self):
        runs = seek_runs(self.image)
        for case, rows in runs.items():
            first = 13 if case == "empty" else 8 if case == "later" else 4
            self.assertEqual([row[5] for row in rows], [0] * first + [1] * (13 - first), case)
            self.assertEqual([row[1:5] for row in rows[:4]], [[32768, 28672, 0, 0]] * 4)
        self.assertEqual(runs["empty"][4:6], [[4, 32768, 28672, 46, -186, 0],
                                              [5, 32814, 28486, 46, -186, 0]])
        self.assertEqual(runs["single"][4], [4, 33682, 29128, 914, 456, 1])
        self.assertEqual(runs["nearFirst"][4], [4, 33792, 28672, 1024, 0, 1])
        for case in ("farFirst", "retired", "coincident"):
            self.assertEqual(runs[case], runs["single"], case)
        self.assertEqual(runs["later"][:8], runs["empty"][:8])

    def test_aim_reads_repurposed_slot_but_never_rescans(self):
        p = _wrap(_attach(Probe(self.image, db=6)))
        _target(p, FIRST, FAR)
        for t in range(1, 9):
            if t == 7:
                _target(p, FIRST, (30, 80))
                _target(p, SECOND, NEAR)
                p.put(FIRST + 1, 4)
            _tick(p)
            self.assertEqual(SELECT in p.trace, t == 4)
            self.assertEqual(AIM in p.trace, t in (4, 8))
            self.assertIn(STEP, p.trace)
        self.assertEqual(_sample(p, 8), [8, 35432, 30248, -992, -248, 1])

    def test_scan_filters_collected_addresses_and_charged_reservation(self):
        p = _wrap(_attach(Probe(self.image, db=6)))
        p.d = BOMB
        _target(p, CAPTIVE, NEAR)  # Explicitly eligible apart from its address.
        _target(p, FIRST, FAR)
        for offset, value in ((0, 0), (14, 0), (1, 4), (40, 8)):
            q = deepcopy(p)
            q.put(FIRST + offset, value)
            q.run(SELECT)
            self.assertEqual((q.m, q.ix, q.p & C, q.word(BOMB + 60)), (16, 16, 0, 0))
        p.put(FIRST + 40, 7)  # Actual nonzero high-bit response.
        self.assertEqual(p.byte(0x06E6F7), 128)
        p.put(FIRST + 48, 1)
        _target(p, SECOND, NEAR)
        _target(p, BOMB - 64, (129, 112))
        p.run(SELECT)
        self.assertEqual((p.m, p.ix, p.p & C, p.a, p.word(BOMB + 60)), (16, 16, 1, FIRST, 6))
        self.assertEqual([p.word(0x7FB800 + i) for i in (0, 2, 4)], [FIRST, SECOND, BOMB - 64])

        # Give the charged selector its own $11 column, idle reservation
        # table and the actual captive mode. This is an isolated JSR control.
        p.put(BOMB + 10, 17, 2)
        p.put(CAPTIVE + 1, 10)
        p.put(FIRST + 40, 3)
        for blocked, reserved, expected in ((0, 0, FIRST), (1, 0, SECOND), (0, FIRST, SECOND)):
            q = deepcopy(p)
            q.put(FIRST + 48, blocked)
            for i in range(0, 8, 2):
                q.put(0x7FB800 + i, reserved if i == 6 else 0, 2)
            q.run(0x01B025)
            self.assertEqual((q.p & C, q.word(BOMB + 12), q.word(0x7FB800)), (1, expected, expected))

    def test_synthetic_half_range_deltas_expose_txy_index(self):
        base = _wrap(_attach(Probe(self.image, db=6)))
        base.d = BOMB
        base.put(0x7FB800 + FIRST, 0xBEEF, 2)
        for dx, dy in ((32767, 1), (1, 32767), (32767, 32767), (-32768, -32768)):
            p = deepcopy(base)
            _target(p, FIRST, (128 + dx, 112 + dy))
            p.run(SELECT)
            indexed = abs(dx) >= 32767 and abs(dy) >= 32767
            self.assertEqual(0x0199DA in p.trace, indexed)
            self.assertEqual((p.p & C, p.x, p.a), (1, FIRST, 0xBEEF) if indexed else (1, 0, FIRST))
            self.assertEqual(p.word(0x7FB800), FIRST)

    def test_failed_scans_change_velocity_and_skip_the_motion_visit(self):
        p = _wrap(_attach(Probe(self.image, db=6)))
        for t in range(1, 181):
            before = _sample(p, t)
            _tick(p)
            scan = t < 180 and t % 4 == 0
            self.assertEqual(SELECT in p.trace, scan)
            self.assertEqual(STEP in p.trace, t < 180 and not scan)
            self.assertEqual(0x04B94A in p.trace, t < 180 and not scan)
            self.assertEqual(p.byte(BOMB + 55), t)
            self.assertEqual(p.byte(BOMB + 1), 10 if t == 180 else 2)
            if scan:
                angle = (t // 4) & 31
                self.assertEqual(p.byte(BOMB + 62), angle)
                self.assertEqual(_sample(p, t)[1:3], before[1:3])
                for i in (0, 2):
                    self.assertEqual(_signed(p.word(BOMB + 26 + i)),
                                     _signed(p.word(0x06E10E + 4 * angle + i)) // 2)
        self.assertIn(0x0199EF, p.trace)
        self.assertEqual((p.byte(BOMB + 2), p.byte(BOMB + 48)), (0, 1))
        for n in (1, 0):
            _tick(p)
            self.assertEqual((p.byte(BOMB + 2), p.byte(0x0A0D), p.byte(0x0A61)), (n, n, n))
        self.assertEqual(p.word(BOMB), 0)

    def test_all_32_locked_headings_with_synthetic_target_coordinates(self):
        p = _wrap(_attach(Probe(self.image, db=6)))
        p.d = BOMB
        p.put(BOMB + 3, 1)
        p.put(BOMB + 58, FIRST, 2)
        for i in range(32):
            x, up = [_signed(p.word(0x06E18E + 4 * i + j)) for j in (0, 2)]
            q = deepcopy(p)
            _target(q, FIRST, (128 + x, 112 - up))
            q.run(0x01987D, stop=(0x0198B5,))
            self.assertIn(AIM, q.trace)
            self.assertEqual((q.m, q.ix, q.x), (16, 16, i * 4))
            self.assertEqual([_signed(q.word(BOMB + j)) for j in (26, 28)], [2 * x, 2 * up])

    def test_anchor_init_and_full_auxiliary_pool_control(self):
        self.assertEqual(lifetime(self.image, 14), 241)
        self.assertEqual(lifetime(self.image, 6), 180)
        for full in (False, True):
            p = _attach(Probe(self.image, db=6))
            # Inject stale bytes before the auxiliary allocation and vary only its availability.
            p.put(BOMB + 55, 179)
            p.put(BOMB + 62, 6)
            if full:
                for a in range(0x0B48, 0x0CC8, 32):
                    p.put(a, 1)
            _wrap(p)
            self.assertEqual((p.byte(BOMB + 55), p.byte(BOMB + 62)), (179, 6) if full else (0, 0))
            _tick(p)
            self.assertEqual(0x0199EF in p.trace, full)

    def test_blady_roll_terrain_side_precedes_floor(self):
        right = _blady(self.image, 768)
        _tick(right)
        self.assertEqual((right.word(BOMB + 5), right.word(BOMB + 8), right.byte(BOMB + 43)),
                         (3186, 2386, 5))
        self.assertEqual((right.word(BOMB + 28), right.word(BOMB + 32), right.byte(BOMB + 55)),
                         (0xFFE0, BOX[3], 239))
        self.assertIn(0x0199EF, right.trace)
        self.assertNotIn(0x019914, right.trace)
        self.assertNotIn(0x019918, right.trace)
        left = _blady(self.image, -768)
        expected = {1: (3181, 2386), 20: (3124, 2392), 40: (3064, 2418), 55: (3019, 2418)}
        for t in range(1, 56):
            _tick(left)
            self.assertEqual(left.byte(BOMB + 55), 240 - t)
            self.assertEqual(left.byte(BOMB + 1), 2 if t < 55 else 10)
            self.assertEqual(left.word(BOMB + 32), 0xB92F)
            if t in expected:
                self.assertEqual((left.word(BOMB + 5), left.word(BOMB + 8)), expected[t])
            if t == 1:
                self.assertEqual((left.byte(BOMB + 43), left.word(BOMB + 28)), (4, 0))
                self.assertIn(0x019914, left.trace)
            if t == 54:
                self.assertIn(0x02D636, left.trace)
                self.assertEqual(left.byte(BOMB + 14), 0)
        self.assertIn(0x0197A4, left.trace)
        self.assertNotIn(0x02D636, left.trace)
        self.assertNotIn(0x0199EF, left.trace)

    def test_roll_air_and_decrement_wrap(self):
        base = _blady(self.image, -768, -54)
        for timer in (0, 1, 2):
            p = deepcopy(base)
            p.put(BOMB + 55, timer)
            _tick(p)
            self.assertEqual(p.byte(BOMB + 55), (timer - 1) & 255)
            self.assertEqual(0x0199EF in p.trace, timer == 1)
            self.assertEqual(0x04C0F7 in p.trace, timer != 1)
            self.assertEqual(p.byte(BOMB + 43), 0)
            self.assertEqual(p.word(BOMB + 28), 0 if timer == 1 else 0xFFE0)
            self.assertEqual(p.word(BOMB + 32), BOX[3] if timer == 1 else 0xB92F)
            changes = [(a - BOMB, v) for a, v in p.writes if a in (BOMB + 32, BOMB + 33)]
            restoration = [] if timer == 1 else [(32, 0x2F), (33, 0xB9)]
            self.assertEqual(changes, [(33, 0xBC), (32, 0x9E), *restoration])


if __name__ == "__main__":
    unittest.main()
