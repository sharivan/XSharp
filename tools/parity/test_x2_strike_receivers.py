"""X2 USA B51. Strike Chain against placed targets through the late weapon pass.

Use a prepared falling-player request and the native gun offset. The scheduler
slice includes the weapon, projectile, field and enemy passes. Player physics,
new admissions, background services and the later effect pools are excluded.
"""
import os
from pathlib import Path
import sys
from typing import NamedTuple
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
from native_probe import C, M, X
from test_x2_bank02_actors import BODY, foreground, place, placements, point
from test_x2_slidame_contact import fork, Watch
from test_x2_solar_flight import clear, counterfire, PLAYER, WEAPON
from test_x2_solar_light import admit

W = WEAPON
MOUNT = BODY + 64


class Contact(NamedTuple):
    age: int
    receiver: int
    tip: int
    row: int
    address: int
    debit: int
    hp: int
    phase: int


class Pass(NamedTuple):
    weapon: int
    hits: list
    effects: list
    x: int
    y: int
    main: int
    phase: int
    saved: int
    player: tuple
    energy: int
    pulls: int
    drops: int
    material: int


def _fire(p, image, charged, right):
    """The falling fire gate sets scratch $00 to four before the allocation helper."""
    counterfire(p, image, 12, 4 if charged else 0)
    p.d = PLAYER
    p.put(PLAYER + 17, 64 if right else 0)
    p.put(PLAYER + 59, 0 if charged else 64)
    p.put(PLAYER + 2, 8)
    p.put(PLAYER + 3, 1)
    p.run(0x0898CD, stop={0x0898DC}, limit=5000)
    actual = (p.byte(W + 10), p.byte(0x1F44), p.byte(W + 60), p.word(0x1FC4))
    if 0x08B737 not in p.trace or actual != (21 if charged else 12, 8, 8, 0xDB80):
        raise AssertionError(actual)


def _scan(p, tick, age):
    clear(p, tick)
    hits, effects = [], []

    def observe(pc):
        if pc == 0x08DAD4:
            if (p.db, p.x, p.m, p.ix) != (6, W, 8, 16):
                raise AssertionError("Unexpected damage lookup")
            address = (p.db << 16) + 0xF3A4 + p.y
            hits.append(Contact(age, p.d, p.word(W + 5), p.byte(p.d + 40), address,
                                p.byte(address), p.byte(p.d + 39), p.byte(W + 2)))
        if pc == 0x08DB38:
            effects.append((p.byte(p.d + 39), p.byte(W + 1), p.byte(W + 2), p.byte(W + 48)))

    p.trace = Watch(observe)
    p.run(0x00CEAB, stop={0x00CF10}, limit=38000)
    p.trace = list(p.trace)
    if hits and not (p.trace.index(0x08DAD4) < p.trace.index(0x08DB7D if hits[0].debit == 128 else 0x08DB02)
                     < p.trace.index(0x00CEF1)):
        raise AssertionError("Damage did not precede the late pass")
    return Pass(p.byte(W + 10), hits, effects, *point(p, W), p.byte(W + 1), p.byte(W + 2),
                p.byte(W + 63), point(p, PLAYER), p.word(0x1FC4),
                p.trace.count(0x0199B7) + p.trace.count(0x01A824), p.trace.count(0x01A866), p.byte(W + 45))


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Requires the approved X2 USA image")
class StrikeReceivers(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")
        cls.stages = placements.decode_directory(cls.image, placements.DIRECTORIES["X2"])
        cls.terrain = {}

    def _prefix(self, stage, index, dx, dy, ticks, other=()):
        if stage not in self.terrain:
            base = foreground(self.image, stage)
            base.run(0x00CE41, limit=1400)
            base.put(0x7F5E, 0)
            self.terrain[stage] = base
        events = self.stages[stage][2]
        p = fork(self.terrain[stage])
        target = events[index]
        admit(p, target, target.x + dx, target.y + dy)
        if other:
            p.put(0x1E5D, 1792, 2)
            p.put(0x1E60, 1120, 2)
            for n, j in enumerate(other, 1):
                place(p, BODY + 64 * n, events[j])
        for t in range(ticks):
            _scan(p, t, t - ticks)
            if other and not t:
                # $00:DAE5 widens X across each allocator return.
                for pc in (0x07DE48, 0x07DE74):
                    self.assertIn((pc, M), p.executed)
                for pc in (0x07DE67, 0x07DE93):
                    self.assertIn((pc, 0), p.executed)
                self.assertIn((0x07DE98, M | X), p.executed)
        return p

    def _run(self, initial, charged, right=False, ticks=4, controls=None):
        p = fork(initial)
        _fire(p, self.image, charged, right)
        rows = []
        for age in range(60):
            if controls is not None and age == controls:
                self._gates(p, ticks + age, age)
            result = _scan(p, ticks + age, age)
            rows.append(result)
            for hit, effect in zip(result.hits, result.effects, strict=True):
                left = max(0, hit.hp - hit.debit)
                self.assertEqual(effect, (128 | left, 8, 0, 1) if left else (128, 6, hit.phase, 0))
                self.assertEqual(result.drops, int(charged and not left))
                self.assertEqual(result.energy, rows[-2].energy - (16 if charged else 128))
                if charged:
                    self.assertEqual((result.main, result.saved, p.byte(W + 48)), (2, result.phase, 0))
            if not p.byte(W):
                self.assertEqual((rows[-2].main, result.main), (10, 0))
                return p, rows
        self.fail("Weapon remained active")

    def _gates(self, p, tick, age):
        # Isolate the receiver and weapon gates on the same proven overlap.
        for addr, value, branch in ((BODY + 48, 1, 0x08D7A6), (BODY + 14, 0, 0x08D7AA),
                                    (BODY + 39, 128, 0x08D7A2), (W + 48, 1, 0x08D7B9)):
            q = fork(p)
            q.put(addr, value)
            row = _scan(q, tick, age)
            self.assertIn(branch, q.trace)
            self.assertEqual((row.hits, row.energy), ([], 0xDB80))
        q = fork(p)
        q.put(BODY + 40, 0)  # Reflection table, same HP and active flags.
        special = _scan(q, tick, age)
        self.assertEqual((special.hits[0].address, special.hits[0].debit,
                          special.effects, special.main, special.energy),
                         (0x06F462, 128, [(4, 4, 0, 1)], 10, 0xDB00))
        self.assertNotIn(0x08DB02, q.trace)
        q = fork(p)
        q.put(BODY + 39, 6)  # Same row and shape, one point left after an ordinary hit.
        row = _scan(q, tick, age)
        self.assertEqual((row.effects, row.main, row.phase, row.x), ([(129, 8, 0, 1)], 10, 0, row.hits[0].tip))

    def _damage(self, rows, slot, row, hp, ages, tips, phases):
        charged = rows[0].weapon == 21
        address, debit = {3: ((0x06F4D4, 5), (0x06F4DD, 1)),
                          1: ((0x06F416, 20), (0x06F41F, 5))}[row][charged]
        self.assertEqual([hit for visit in rows for hit in visit.hits],
                         [Contact(age, slot, tip, row, address, debit, hp - i * debit, phase)
                          for i, (age, tip, phase) in enumerate(zip(ages, tips, phases, strict=True))])

    def test_carrier_motion_bounds_and_index_width_after_reservation(self):
        p = self._prefix(9, 75, 56, 6, 4, (74, 84, 78))
        carrier = BODY + 3 * 64
        x, y = point(p, carrier)
        for dx, dy in ((-65, 0), (-64, 0), (319, 0), (320, 0),
                       (0, -257), (0, -256), (0, 479), (0, 480)):
            q = fork(p)
            q.d = carrier
            q.put(0x1E5D, x - dx, 2)
            q.put(0x1E60, y - dy, 2)
            q.run(0x07DEA0)
            outside = not (-64 <= dx < 320 and -256 <= dy < 480)
            self.assertEqual((bool(q.p & C), 0x07DEB1 in q.trace), (outside, -64 <= dx < 320))
            if outside:
                q.run(0x00D211, limit=5000)
                self.assertIn(0x07DCA6, q.trace)
                self.assertEqual(q.word(carrier), 0)
        for t in range(4, 12):
            _scan(p, t, t - 4)
            for pc in (0x07DDF1, 0x07DCBB, 0x07DDF2, 0x07DCC2):
                self.assertIn((pc, M if t == 8 else M | X), p.executed)
            self.assertEqual(p.trace.count(0x07DDC9), 3 if t == 8 else 0)
            self.assertEqual((p.word(carrier + 28), p.word(carrier + 8) * 256 + p.byte(carrier + 7)),
                             (t * 4, 1296 * 256 - 2 * t * (t + 1)))
        for s, parent, cx, cy in ((0x1818, BODY + 64, 1848, 1199), (0x1838, BODY + 128, 1960, 1167),
                                 (0x1858, carrier, 1912, 1295)):
            self.assertEqual((p.word(s), p.word(s + 10), p.word(s + 12), *point(p, s)),
                             (128, 0x1610, parent, cx, cy))
            self.assertEqual(p.word(parent + 8), cy - 1)

        # Continue only the unarmed parent. Equality at speed 256 still uses the first phase.
        for t in range(12, 66):
            clear(p, t)
            p.d = carrier
            p.run(0x00D211, limit=5000)
            self.assertEqual((p.word(carrier + 28), p.word(carrier + 8) * 256 + p.byte(carrier + 7)),
                             (min(t * 4, 256), 1296 * 256 - 2 * t * (t + 1)))
            self.assertEqual((p.byte(carrier + 2), 0x07DCE3 in p.trace), (2, True) if t == 65 else (0, False))
        self.assertEqual((p.word(carrier + 0x33), p.byte(carrier + 7)), (16, 124))

    def test_ch1_geometry_two_mounts_and_the_wall_overlapping_the_pull(self):
        # A conditional match to the report. These are moving carriers.
        matches, count = [], 0
        for stage in range(13):
            enemies = [e for e in self.stages[stage][2] if e.kind == 3]
            for e in enemies:
                if e.selector != 45:
                    continue
                count += 1
                above = [m.index for m in enemies if m.selector == 44 and m.parameter & 192
                         and 0 < m.x - e.x < 256 and 0 < e.y - m.y < 224]
                if e.parameter & 64 and len(above) >= 2:
                    matches.append((stage, e.index, above))
        self.assertEqual((count, matches), (32, [(9, 75, [74, 84])]))
        p = self._prefix(9, 75, 56, 6, 4, (74, 84, 78))
        self.assertEqual([(*point(p, s), p.word(s + 10), p.byte(s + 39)) for s in range(BODY, BODY + 384, 64)],
                         [(1831, 1312, 0x412D, 4), (1848, 1199, 0x402C, 4), (1960, 1167, 0x802C, 4),
                          (1912, 1295, 0x002C, 4), (1862, 1199, 0xC02D, 4), (1946, 1167, 0x802D, 4)])
        self.assertEqual((p.word(BODY + 4 * 64 + 12), p.word(BODY + 5 * 64 + 12)), (BODY + 64, BODY + 128))
        for charged in (False, True):
            q, rows = self._run(p, charged)
            self.assertEqual((len(rows), rows[0].x, rows[0].y, q.word(BODY)), (25, 1863, 1310, 0))
            if charged:
                self._damage(rows, BODY, 3, 4, range(15, 19), (1845, 1839, 1836, 1836), (2, 2, 2, 6))
                start, x, velocity = 17, 1836, 6
            else:
                self._damage(rows, BODY, 3, 4, (7,), (1847,), (2,))
                self.assertEqual((rows[7].main, rows[7].phase, rows[7].x, rows[8].x), (2, 2, 1847, 1843))
                start, x, velocity = 13, 1831, 4
            self.assertEqual((rows[start - 1].material, rows[start - 1].phase), (59, 2))
            self.assertEqual([(r.x, r.player, r.pulls) for r in rows[start:23]],
                             [(x, (1888 - step * velocity, 1318), int(step > 0)) for step in range(23 - start)])
            self.assertEqual((rows[23].main, rows[23].pulls, rows[23].player), (10, 0, rows[22].player))

    def test_wall_return_gates_moving_mounts_and_refleczer(self):
        p = self._prefix(9, 75, 91, 6, 4)
        _, rows = self._run(p, False, controls=16)
        self._damage(rows, BODY, 3, 4, (16,), (1846,), (2,))
        self.assertEqual((rows[19].phase, rows[19].x, rows[35].x, rows[35].player),
                         (4, 1838, 1902, (1923, 1318)))
        for index, sign in ((74, -1), (84, 1)):
            p = self._prefix(9, index, -88 * sign, 6, 4)
            before = p.word(BODY + 8)
            for charged in (False, True):
                q, rows = self._run(p, charged, sign > 0)
                self.assertEqual((q.byte(BODY), q.byte(MOUNT)), (1, 0))
                self.assertNotEqual(q.word(BODY + 8), before)
                if charged:
                    self._damage(rows, MOUNT, 3, 4, range(17, 21),
                                 [1904 + sign * (23 + i * 6) for i in range(4)], (2,) * 4)
                else:
                    self._damage(rows, MOUNT, 3, 4, (12,), (1904 + sign * 29,), (2,))
        p = self._prefix(6, 14, 88, 6, 4)
        _, normal = self._run(p, False)
        _, charged = self._run(p, True)
        self._damage(normal, BODY, 3, 5, (16,), (1425,), (2,))
        self._damage(charged, BODY, 3, 5, range(20, 25), (1429, 1423, 1420, 1420, 1420), (2, 2, 2, 6, 6))

    def test_charged_return_crosses_the_live_sole_solar(self):
        p = self._prefix(2, 10, 71, -30, 5)
        q, rows = self._run(p, True, ticks=5)
        self._damage(rows, BODY, 3, 8, range(36, 43), range(884, 925, 6), (4,) * 7)
        self.assertEqual((len(rows), rows[29].phase, rows[29].x, rows[47].x), (49, 4, 848, 956))
        self.assertEqual((q.byte(BODY + 39), q.byte(BODY), rows[-1].energy), (1, 1, 0xDB10))
        self.assertEqual(sum(r.drops for r in rows), 0)

    def test_row_one_tiranos_and_the_weather_switch(self):
        p = self._prefix(8, 8, -96, 23, 16)
        _, normal = self._run(p, False, True, 16)
        _, charged = self._run(p, True, True, 16)
        self._damage(normal, BODY, 1, 10, (12,), (461,), (2,))
        self._damage(charged, BODY, 1, 10, (16, 17), (449, 455), (2, 2))
        p = self._prefix(2, 8, -65, 8, 5)
        q, normal = self._run(p, False, True, 5)
        self._damage(normal, BODY, 1, 64, (9,), (704,), (2,))
        self.assertEqual((normal[9].main, q.byte(BODY + 39) & 127), (10, 44))
        _, charged = self._run(p, True, True, 5)
        self._damage(charged, BODY, 1, 64, [*range(15, 23), *range(37, 42)],
                     [*range(698, 741, 6), *range(740, 715, -6)], (2,) * 8 + (4,) * 5)
        self.assertEqual((charged[29].x, charged[41].phase, charged[42].phase, charged[-1].energy),
                         (782, 4, 8, 0xDAB0))


if __name__ == "__main__":
    unittest.main()
