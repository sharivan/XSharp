"""X2 USA B37/B38. Raw Jump on the pinch and a return up the lower ladder.

Use the three open-floor controls of XSharp 999a448e. The player is live from
the first scheduler pass. The camera starts at the marker offset. A 256-pixel
focus interval keeps the supplied view stable, checked on each pass. The other
controls vary camera focus, field range flags or the ladder speed bits.
"""
from dataclasses import dataclass
import os
from pathlib import Path
import sys
import unittest
from unittest.mock import patch

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
from native_probe import M, X
from test_x2_slidame_contact import PLAYER as P, Watch, fork
from test_x2_slidame_exit import CLOCK, encounter
from test_x2_slidame_kick import falling
from test_x2_slidame_pressure import BODY, FIELDS, markers, point


JUMP, UP, DOWN, LEFT, RIGHT = 0x8000, 0x0800, 0x0400, 0x0200, 0x0100


@dataclass(frozen=True)
class Approach:
    layout: int
    marker: int
    dx: int
    dy: int
    first: int
    crush: int
    walk: int
    descend: int
    parked: int
    ladder: int
    fraction: int
    cell: int
    rewrite: int


# Visit zero includes the first actor dispatch. walk and descend are
# inclusive starts. Each descent input lasts exactly 44 scheduler visits.
CASES = (
    Approach(0, 56,   0, 63, 289, 290,   6,  47, 315, 6584, 240, 0x7E4FF6, 210),
    Approach(1, 55, -40, 15, 259, 339,   6,  53, 364, 1432, 192, 0x7E8972, 323),
    Approach(2, 40, -40, 31, 280, 360, 241, 253, 385,  872, 208, 0x7E692C, 345),
)


def _cell(p, x, y):
    page = p.byte(0x7EE800 + 32 * (y >> 8) + (x >> 8))
    return 0x7E2800 + 512 * page + 32 * (y >> 4 & 15) + 2 * (x >> 4 & 15)


def _material(p, x, y):
    table = p.word(0x09C2) | p.byte(0x09C4) << 16
    return p.byte(table + p.word(_cell(p, x, y))) & 63


def _start(image, placements, case):
    stage, marker = pair = placements[case.layout]
    if (stage, marker.index, marker.selector) != (9 if case.layout else 0, case.marker, 4):
        raise ValueError("Changed Slidame placement")
    p = encounter(image, pair)
    p.run(0x0082A7, stop=(0x0082B4,))  # Install all six default button assignments.
    x, y = marker.x + case.dx, marker.y + case.dy
    if any(_material(p, u, v) for u in range((x - 6) & ~15, x + 7, 16)
           for v in range((y - 18) & ~15, y + 17, 16)):
        raise ValueError("Initial standing probes intersect nonempty cells")
    falling(p, x, 0)
    p.put(P + 8, y, 2)
    p.put(P + 0x24, y, 2)
    p.put(P + 0x2F, 8)
    p.put(0x1E68, marker.x + 128, 2)
    p.put(0x1E6C, marker.y + 112, 2)
    p.put(0x1E60, marker.y - 112, 2)
    p.put(0x1E82, 256, 2)
    p.put(0x1E86, 256, 2)
    return p, marker


def _visit(p, case, t, pad=0, *, camera_step=0, follow_y=False):
    for a in (0x09D3, 0xA4, 0xA5, 0xA6, 0xA7, *range(0xE8, 0xEE), 0x1F38):
        p.put(a, 0)
    p.put(0x09CC, (t + CLOCK[case.layout]) & 255)
    previous = p.word(P + 0x36)
    p.put(0xA8, pad, 2)
    p.run(0x00E52E)
    if (p.word(P + 0x36), p.word(P + 0x38), p.word(P + 0x3A)) != (pad, previous, pad & ~previous):
        raise ValueError(f"Unexpected held or fresh buttons at {t}")
    previous_camera = p.word(0x1E5D), p.word(0x1E60)
    p.run(0x00CE73, limit=90000)
    x, y = previous_camera
    dy = max(-8, min(8, p.word(P + 8) - y)) if follow_y else camera_step
    if (p.word(0x1E5D), p.word(0x1E60)) != (x + camera_step, y + dy):
        raise ValueError(f"Unexpected camera movement on visit {t} at marker {case.marker}")
    if (p.pc, p.s, p.db) != (0x00CF4E, 0x1FF, 6):
        raise ValueError(f"Scheduler failed to return at {t}")


def _state(p):
    return (*point(p, P), p.byte(P + 4), p.byte(P + 7), p.word(P + 2),
            (p.word(P + 28) ^ 32768) - 32768, p.byte(P + 39))


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Requires the approved X2 USA image")
class SlidameApproach(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")
        cls.placements = markers(cls.image)

    def test_camera_focus_limits_are_part_of_the_fixture(self):
        for case in CASES:
            with self.subTest(marker=case.marker):
                p, m = _start(self.image, self.placements, case)
                self.assertEqual((p.word(0x1E5D), p.word(0x1E60)), (m.x - 128, m.y - 112))
                q = fork(p)
                q.put(0x1E82, 0, 2)
                q.put(0x1E86, 0, 2)
                for t in range(2):
                    _visit(p, case, t)
                    _visit(q, case, t, camera_step=t * 8)
                    self.assertEqual(_state(p), _state(q))
                    self.assertEqual(0x00DE41 in p.trace, t == 1)
                    self.assertEqual(0x00DE41 in q.trace, t == 1)

    def test_late_ground_jump_and_the_next_player_dispatch(self):
        for case in CASES:
            with self.subTest(marker=case.marker):
                p, m = _start(self.image, self.placements, case)
                y = m.y + case.dy
                for t in range(case.crush):
                    _visit(p, case, t)
                    self.assertEqual((p.word(P + 8), p.byte(P + 39)), (y, 16), t)
                    side = 0xC2 if case.layout else 0x81
                    self.assertEqual(p.byte(P + 44), side if t >= case.first else 0, t)
                    if t == case.first and case.layout:
                        q = fork(p)
                        _visit(q, case, t + 1, LEFT | JUMP)
                        self.assertEqual((q.word(P + 2), q.word(P + 28)), (6, 1363))
                        _visit(q, case, t + 2, LEFT | JUMP)
                        self.assertEqual((q.word(P + 8), q.byte(P + 7), q.word(P + 28)), (y - 5, 109, 1299))
                for buttons in (0, JUMP, JUMP | LEFT, JUMP | RIGHT):
                    self._pinch(fork(p), case, buttons, m.x, y)

    def _pinch(self, p, case, buttons, x, y):
        t = case.crush
        _visit(p, case, t, buttons)
        vy = 1363 if buttons else 0
        self.assertEqual(_state(p), (x, y, 0, 128, 6 if buttons else 0x200, vy, 128))
        self.assertEqual((p.byte(P + 44), p.byte(P + 38), p.byte(0x0A7B)), (0x83, 50, 0x8C))
        self.assertEqual([(a & 65535, v) for a, v in p.writes if a & 65535 in (0x09FF, 0x0A7B)],
                         [(0x0A7B, 0x8E), (0x09FF, 222), (0x09FF, 0), (0x0A7B, 0x8C), (0x09FF, 128)])
        self.assertEqual(0x08B9C8 in p.trace, bool(buttons))
        if buttons:
            self.assertLess(p.trace.index(0x08B9DD), p.trace.index(0x01D822))
        self.assertLess(p.trace.index(0x01D822), p.trace.index(0x01ADEF))
        self.assertIn((0x01ADEF, M | X), p.executed)
        for age, key in enumerate((JUMP, 0, JUMP), 1):
            _visit(p, case, t + age, key)
            self.assertNotIn(0x08B9C8, p.trace)
            self.assertEqual(_state(p), (x, y, 0, 128, 0x20C, vy, 128))
            self.assertEqual((p.byte(0x0A7B), p.byte(P + 0x8B)), (0, 31 - age))
            self.assertEqual([p.byte(a) for a in range(0x1F25, 0x1F2C)], [1] * 6 + [9])
            if age == 1:
                self.assertLess(p.trace.index(0x08962D), p.trace.index(0x08A63F))
                self.assertIn(0x08A651, p.trace)

    def test_during_closure_and_back_up_the_ladder_from_below(self):
        for case in CASES:
            with self.subTest(marker=case.marker):
                p, m = _start(self.image, self.placements, case)
                top = m.y + case.dy + 17
                self.assertEqual(_cell(p, case.ladder, top - 1), case.cell)
                self.assertEqual([_material(p, case.ladder, top + dy) for dy in (-1, 0, 16)], [0, 19, 18])
                changed = []
                for t in range(case.parked + 1):
                    pad = 0
                    if case.walk <= t < case.descend:
                        pad = RIGHT
                    elif case.descend <= t < case.descend + 44:
                        pad = DOWN
                    before = p.word(case.cell)
                    if t == case.rewrite:
                        writes = []

                        def observe(pc):
                            if pc == 0x2AA8C4 and 0x7E2800 + p.x == case.cell:
                                writes.append((p.m, p.ix, p.a))

                        with patch.object(p, "trace", Watch(observe)):
                            _visit(p, case, t, pad)
                        self.assertEqual(writes, [(16, 16, p.word(case.cell))])
                    else:
                        _visit(p, case, t, pad)
                    if before != p.word(case.cell):
                        changed.append((t, before, p.word(case.cell)))
                    self.assertEqual(p.byte(P + 39), 16, t)
                    if t == case.descend + 1:
                        self.assertIn(0x08971A, p.trace)
                        self.assertEqual(p.word(P + 2), 0x28)
                    if t == case.descend + 44:
                        self._early_climb(fork(p), case, t, top)
                    if t >= case.descend + 44:
                        self.assertEqual(_state(p), (case.ladder, top + 55, case.fraction, 248, 0x12A, 0, 16), t)
                    self.assertEqual(p.byte(BODY + 1) == 10, t == case.parked)
                self.assertEqual(changed, [(case.rewrite, 137, 12) if case.layout else (case.rewrite, 0, 4)])
                self.assertEqual(sum(bool(p.byte(s)) for s in FIELDS), 6 + 2 * case.layout)
                self.assertEqual([_material(p, case.ladder, top + dy) for dy in (-1, 0, 16)], [59, 19, 18])
                self._climb(p, case, top)

    def _early_climb(self, p, case, t, top):
        if case.layout == 2:
            self._camera_ascent(p, case, t)
            return
        # The other ladders enter the top transition before their columns close.
        for age in range(1, 30):
            _visit(p, case, t + age, UP)
        self.assertIn(0x08B375, p.trace)
        self.assertEqual(_state(p), (case.ladder, top + 14, case.fraction, 216, 0x26, 376, 16))
        _visit(p, case, t + 30, UP)
        self.assertEqual(_state(p), (case.ladder, top - 9, case.fraction, 216, 0x126, 512, 16))
        self.assertNotIn(0x01ADEF, p.trace)

    def _camera_ascent(self, shared, case, t):
        # Change only the bottom focus target after the same 298 live visits.
        # Y follow occurs after field contact and range refresh on each call.
        field = FIELDS[4]
        self.assertEqual((field, t), (0x15D8, 297))
        for follow in (False, True):
            p = fork(shared)
            if follow:
                p.put(0x1E82, 0, 2)
            for tick in range(298, 323):
                _visit(p, case, tick, UP, follow_y=follow)
            self.assertEqual(_state(p), (872, 2995, 208, 64, 0x12A, 376, 16))
            self.assertEqual(point(p, field), (860, 2911))
            self.assertEqual((p.byte(field + 14), p.word(0x1E60)), (0, 2995) if follow else (129, 2816))
            # Independent one-byte controls. Bit seven alone cannot enable the resolver.
            for flag in (0, 1, 0x80, 0x81):
                q = fork(p)
                q.put(field + 14, flag)
                _visit(q, case, 323, UP, follow_y=follow)
                hit = bool(flag & 1)
                self.assertEqual(_state(q), (876 if hit else 872, 2993, 208, 200, 0x12A, 376,
                                             128 if hit else 16))
                self.assertEqual((q.byte(P + 44), q.byte(0x0A7B)), (0xC2, 0x8C) if hit else (0, 0))
                self.assertEqual(q.byte(field + 14), 0 if follow else 0x81)
            for tick in range(323, 328 if follow else 324):
                events = []

                def inspect(pc):
                    if p.d == field and pc in (0x00CFFF, 0x01D784, 0x01D786, 0x01D78A,
                                               0x00D84F, 0x00D856, 0x00D882):
                        events.append((pc, p.byte(field + 14), p.a & (255 if p.m == 8 else 65535)))
                    if pc in (0x01ADEF, 0x00DE41):
                        events.append((pc, p.byte(field + 14), 0))

                with patch.object(p, "trace", Watch(inspect)):
                    _visit(p, case, tick, UP, follow_y=follow)
                    top = 0x08B375 in p.trace
                    require_pair = 0x01ADCD in p.trace
                hit = not follow or tick == 327
                kept = int(hit)
                prior = 129 if hit else 0
                self.assertEqual(events[:2], [(0x00CFFF, prior, 128), (0x01D784, kept, kept)])
                rest = [0x01D786, 0x01D78A] if hit else []
                rest += [0x00D84F, 0x00D856 if follow and tick < 326 else 0x00D882]
                if hit:
                    rest.append(0x01ADEF)
                self.assertEqual([pc for pc, _, _ in events[2:]], rest + [0x00DE41])
                y_test = [65532, 65534, 65535, 1, 1][tick - 323] if follow else 175
                self.assertEqual(next(a for pc, _, a in events if pc == 0x00D84F), y_test)
                self.assertEqual(top, tick == 326)
                self.assertEqual(p.byte(P + 39), 128 if hit else 16)
                if hit:
                    self.assertFalse(require_pair)
                    self.assertEqual((p.byte(P + 44), p.byte(0x0A7B)), (0xCA if follow else 0xC2, 0x8C))
                    self.assertEqual(_state(p), (876, 2967, 208, 216, 0x126, 512, 128) if follow else
                                     (876, 2993, 208, 200, 0x12A, 376, 128))
                elif tick == 326:
                    self.assertEqual(_state(p), (872, 2990, 208, 216, 0x26, 376, 16))
                    self.assertEqual((p.byte(field + 14), p.word(0x1E60)), (0x81, 2990))

    def _climb(self, p, case, top):
        # Separate inventory-bit control. Leave the main ascent untouched.
        q = fork(p)
        self.assertEqual(q.byte(0x1FD0), 0)
        q.put(0x1FD0, 10)
        _visit(q, case, case.parked + 1, UP)
        self.assertIn(0x08B35E, q.trace)
        self.assertEqual(_state(q), (case.ladder, top + 53, case.fraction, 8, 0x12A, 752, 16))
        # Hold Up after parking. Capture the actual three CPU probe results.
        for age in range(1, 27):
            samples = []

            def watch(pc):
                if pc in (0x08B337, 0x08B367, 0x08B38A):
                    samples.append((pc, p.a & 255, p.byte(P + 42)))

            with patch.object(p, "trace", Watch(watch)):
                _visit(p, case, case.parked + age, UP)
                assigned = 0x08B34D in p.trace
            y = (top + 55) * 256 + 248 - min(age, 24) * 376
            self.assertEqual(_state(p), (case.ladder, y >> 8, case.fraction, y & 255,
                                         0x12A, 376 if age <= 24 else 0, 16))
            self.assertEqual(assigned, age <= 24)
            if age >= 24:
                self.assertEqual(samples, [(0x08B337, 19 if age == 24 else 59, 234),
                                           (0x08B367, 18, 0), (0x08B38A, 18, 16)])
                self.assertIn((0x08B337, M | X), p.executed)
        for key in (DOWN, JUMP, UP | JUMP):
            q = fork(p)
            _visit(q, case, case.parked + 27, key)
            if key == DOWN:
                self.assertEqual(_state(q), (case.ladder, top + 22, case.fraction, 48, 0x12A, -376, 16))
                continue
            self.assertIn(0x08B380, q.trace)
            self.assertEqual(_state(q), (case.ladder, top + 20, case.fraction, 184, 8, 0, 16))
            _visit(q, case, case.parked + 28, key)
            action = 0x24 if key & UP else 0x208
            self.assertEqual(_state(q), (case.ladder, top + 20, case.fraction, 248, action, -64, 16))


if __name__ == "__main__":
    unittest.main()
