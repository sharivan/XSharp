"""B90. X2 USA weather-orb placement, shot feedback, capture and retirement.

The two camera crossings are separate controls for the owner and the orb.
Player position, clock, scene inputs and selected weapon are fixtures.
The slot scans, first contact and the two placement-release paths use the CPU.
"""

import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game, read
from native_placements import decode_directory, DIRECTORIES
from test_x2_croaker_weather import BODY, SHOT, SMALL, HEAD, TAIL, aim, advance, clear, fork, point, Watch
from test_x2_slidame_contact import place as player
from test_x2_solar_descent import cross, table
from test_x2_solar_flight import counterfire


RING, REFRESH = 0x7FCD90, 0x7FCDB0
ROWS = ((8, 0x29DB0C, 720, 848, 4, 0xFA2A), (22, 0x29DB76, 1456, 864, 4, 0xFA70),
        (72, 0x29DCEE, 3136, 336, 0, 0xFB6A), (82, 0x29DD3D, 4304, 336, 4, 0xFB9C))
ACTIONS = {7: 10, 8: 8, 12: 0, 14: 2, 16: 10, 17: 8, 21: 0, 23: 2}
FEEDBACK = {10: 96, 8: 128, 0: 64, 2: 32}


def markers(image):
    rows = decode_directory(image, DIRECTORIES["X2"])[2][2]
    return ([e for e in rows if (e.kind, e.selector) == (3, 32)],
            [e for e in rows if (e.kind, e.selector) == (1, 25)])


def admit(prefix, rows, index=0, *, owner=True, seed=0x0D37):
    """Cross the appropriate column once, then hold a stationary target."""
    p = fork(prefix)
    orbs, owners = rows
    event = orbs[index]
    if owner:
        cross(p, owners[index // 2])
    cross(p, event)
    x, y = event.x - 25, event.y + 6
    aim(p, event.x, event.y, x, y, seed)
    player(p, x, y)
    p.put(0x09E9, 64)
    return p


def launch(p, image, source, request=0):
    """Use a prepared firing request and leave weapon ID and origin to the game."""
    counterfire(p, image, source, request)
    p.put(0x09E9, 64)
    p.put(0x0A0F, 64)
    p.d = 0x09D8
    p.run(0x08B711, limit=5000)
    if 0x08B737 not in p.trace:
        raise AssertionError("No weapon admitted")
    return p.byte(SHOT + 10)


def ring(p):
    return tuple(p.byte(RING + j) for j in range(p.byte(TAIL) + 1))


def feedback(p, tick):
    starts, receivers = [], []

    def watch(pc):
        if pc == 0x049A00:
            starts.append((p.y, p.m, p.ix))
        if pc == 0x08DAD4:
            receivers.append((p.d, p.x, (p.db << 16) + 0xF3A4 + p.y))

    p.trace = Watch(watch)
    trace, _ = advance(p, tick)
    p.trace = list(p.trace)
    return trace, starts, receivers


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class X2WeatherOrbs(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")
        cls.base = table(cls.image)
        cls.rows = markers(cls.image)

    def ready(self, owner=True):
        p = admit(self.base, self.rows, owner=owner)
        for t in range(2):
            advance(p, t)
        return p

    def test_four_orbs_from_their_own_column_share_the_same_indication_and_clock(self):
        orbs, owners = self.rows
        self.assertEqual([(e.index, e.x, e.y) for e in owners], [(3, 128, 944), (61, 2688, 384)])
        self.assertEqual([(e.index, e.address, e.x, e.y, e.flags) for e in orbs], [r[:-1] for r in ROWS])
        for j, event in enumerate(orbs):
            with self.subTest(event=event.index):
                p = admit(self.base, self.rows, j)
                address = ROWS[j][-1]
                self.assertEqual((p.word(BODY), p.word(BODY + 10), p.word(BODY + 12)), (1, 32, address))
                self.assertEqual(point(p, BODY), (event.x, event.y))
                self.assertEqual(p.byte(0x7E0000 + address), 1)
                self.assertEqual((p.word(SMALL), p.word(SMALL + 10)), (1, 25))
                if j == 2:
                    self.assertEqual((p.word(BODY + 74), p.word(SMALL + 42)), (0x2B, 0x21))
                    self.assertEqual(point(p, BODY + 64), point(p, SMALL + 32))
                # Distinct synthetic resource-key values show both key reads,
                # the saved bits and their restoration after a surviving hit.
                p.put(0x7F823C, 0xA1)
                p.put(0x7F833C, 0x2A)
                tr, writes, reads = feedback(p, 0)
                self.assertEqual((writes, reads, tr.count(0x049A15)), ([(0, 16, 8)] * 2, [], 32))
                self.assertEqual((p.byte(BODY + 14), p.byte(BODY + 17), p.byte(BODY + 18),
                                  p.byte(BODY + 19), p.word(BODY + 20), p.byte(BODY + 22),
                                  p.byte(BODY + 24), p.byte(BODY + 51)), (129, 42, 4, 15, 0xE73F, 49, 161, 10))
                self.assertEqual((p.word(BODY + 32), p.word(BODY + 38), p.byte(BODY + 40)), (0xC8B9, 0x4000, 1))
                self.assertEqual((p.word(0x1318 + 55), p.byte(0x1318 + 10)), (SMALL, 25))
                self.assertEqual((p.byte(HEAD), ring(p), p.word(REFRESH)), (0, (0, 2) if j == 0 else (0, 4, 8), 600))
                advance(p, 1)
                self.assertEqual(launch(p, self.image, 2), 7)
                tr, writes, reads = feedback(p, 2)
                self.assertEqual(reads[0], (BODY, SHOT, 0x06F411))
                self.assertEqual(writes, [(0, 16, 8), (96, 16, 8)])
                self.assertEqual((p.byte(BODY + 39), p.byte(BODY + 57), p.byte(BODY + 17)), (191, 60, 32))
                self.assertEqual((p.word(REFRESH), ring(p)), (599, (0, 2, 4, 10) if j == 0 else (0, 4, 8, 10)))
                self.assertLess(tr.index(0x04993D), tr.index(0x00D008))
                tr, _ = advance(p, 3)
                self.assertEqual((p.word(BODY + 1), p.byte(BODY + 17)), (6, 42))
                self.assertLess(tr.index(0x018E4C), tr.index(0x0499D6))

    def test_contact_top_and_side_correction_do_not_consume_hp(self):
        ready = self.ready(owner=False)
        for dx, dy, end_dx, end_dy, flags, riding in (
                (0, -32, 0, -32, 0, 0), (0, -29, 0, -29, 0x84, 1),
                (0, -24, 0, -26, 0x84, 1), (0, -20, -6, -20, 0x81, 0),
                (0, 0, -6, 0, 0x81, 0), (-13, 0, -19, 0, 0x81, 0)):
            p = fork(ready)
            x, y = 720 + dx, 848 + dy
            player(p, x, y)
            p.put(0x09FA, x, 2)
            p.put(0x09FC, y - 2, 2)
            tr, _ = advance(p, 2)
            self.assertEqual((point(p, 0x09D8), p.byte(0x0A04), p.byte(BODY + 44)),
                             ((720 + end_dx, 848 + end_dy), flags, 0x80 | riding))
            self.assertEqual((p.byte(0x09FF), p.byte(BODY + 38), p.byte(BODY + 39)), (16, 0, 64))
            self.assertLess(tr.index(0x049920), tr.index(0x049924))
            self.assertLess(tr.index(0x049924), tr.index(0x049928))

    def test_regular_and_charged_requests_at_one_player_position(self):
        ready = self.ready()
        for request, expected in (
                (0, ((0, 2, 3), (7, 2, 1), (8, 2, 2), (9, 2, 3), (10, 3, 5),
                     (11, 2, 4), (12, 2, 20), (13, 2, 1), (14, 2, 5))),
                (4, ((3, 3, 8), (16, None, 0), (17, 2, 5), (18, 3, 6), (19, 3, 10),
                     (20, 2, 1), (21, 2, 5), (22, 2, 1), (23, 2, 1)))):
            for j, (ident, when, damage) in enumerate(expected):
                with self.subTest(source=j * 2, request=request):
                    p = fork(ready)
                    self.assertEqual(launch(p, self.image, j * 2, request), ident)
                    for t in range(2, (when or 23) + 1):
                        tr, starts, _ = feedback(p, t)
                        if t != when:
                            self.assertEqual((p.byte(BODY + 39), p.byte(BODY + 57)), (64, 0))
                            self.assertNotIn(0x04993D, tr)
                    if when is None:
                        continue
                    self.assertEqual((p.byte(0x1F2F), p.byte(BODY + 39)), (ident, 192 - damage))
                    mapped = ident in ACTIONS
                    self.assertEqual(0x04993D in tr, mapped)
                    self.assertEqual(p.byte(BODY + 57), 60 if mapped else 0)
                    self.assertEqual(p.word(REFRESH), 599 if mapped else 600 - when)
                    self.assertEqual(starts, [(0, 16, 8)] + ([(FEEDBACK[ACTIONS[ident]], 16, 8)] if mapped else []))
                    self.assertEqual(ring(p), {10: (0, 2, 4, 10), 8: (0, 2, 4, 8),
                                              2: (0, 2), 0: (0, 2, 0), None: (0, 2)}[ACTIONS.get(ident)])

    def test_last_live_decrement_precedes_default_restoration(self):
        p = self.ready(owner=False)
        launch(p, self.image, 4)
        for t in range(2, 65):
            tr, starts, _ = feedback(p, t)
            self.assertEqual(p.byte(BODY + 57), max(62 - t, 0))
            self.assertEqual(0x049915 in tr, 3 <= t <= 62)
            self.assertEqual([start[0] for start in starts], [0, 128] if t == 2 else [0] if t >= 63 else [])
            self.assertEqual(p.word(BODY + 1), 2)
        self.assertEqual((p.byte(BODY + 39), p.byte(BODY + 48)), (62, 0))

    def test_every_damage_column_at_an_identical_admitted_overlap(self):
        ready = self.ready(owner=False)
        launch(ready, self.image, 0)
        clear(ready, 2)
        ready.run(0x00CEAB, stop={0x00CEE4}, limit=14000)
        self.assertEqual((point(ready, SHOT), ready.word(SHOT + 32)), ((720, 846), 0xB5DA))
        for column in range(36):
            # Hold the buster descriptor and position fixed. This isolates the
            # response selection, including column 16 and the first rejection.
            p = fork(ready)
            p.put(SHOT + 10, column)
            p.run(0x00D1C1, limit=15000)
            self.assertEqual(p.byte(0x1F2F), column)
            self.assertEqual(0x049935 in p.trace, column < 35)
            self.assertEqual(0x07FD27 in p.trace, column in ACTIONS)
            self.assertEqual(p.byte(BODY + 57), 60 if column in ACTIONS else 0)
            if column < 35:
                damage = read(self.image, 0x06F40A + column, 1)[0]
                self.assertEqual(p.byte(BODY + 39), 192 - damage)
                self.assertEqual(p.word(BODY + 20), 0xE744 if damage > 32 else 0xE73F)
            if column in ACTIONS:
                self.assertEqual((p.word(REFRESH), ring(p)[-1]), (600, ACTIONS[column]))
            else:
                self.assertEqual((p.word(REFRESH), ring(p)), (0, (0,)))

    def test_ordinary_crystal_locks_the_local_clock_and_releases_the_placement_later(self):
        ready = self.ready(owner=False)
        launch(ready, self.image, 2)
        tr, _ = advance(ready, 2)
        self.assertEqual((ready.word(SHOT + 56), ready.word(SHOT + 1)), (BODY, 8))
        self.assertNotIn(0x018E4C, tr)
        self.assertEqual((ready.word(BODY + 1), ready.byte(BODY + 57), ring(ready)), (2, 60, (0, 4, 10)))
        for move in (False, True):
            p = fork(ready)
            for t in range(3, 22 if move else 64):
                if move and t == 4:
                    p.put(0x1E5D, 785, 2)
                tr, _ = advance(p, t)
                if move and t == 21:
                    self.assertIn(0x018DE7, tr)
                    self.assertIn(0x018DFC, tr)
                    self.assertNotIn(0x0499D6, tr)
                    self.assertEqual((p.word(SHOT), p.word(BODY), p.byte(0x1F45), p.byte(0x7EFA2A)), (0, 0, 0, 0))
                    cross(p, self.rows[0][0])
                    self.assertEqual((p.word(BODY), p.word(BODY + 10), p.byte(0x7EFA2A)), (1, 32, 1))
                    break
                self.assertIn(0x0499D6, tr)
                self.assertNotIn(0x049928, tr)
                self.assertNotIn(0x049915, tr)
                self.assertEqual((p.word(BODY + 1), p.byte(BODY + 57), p.byte(0x7EFA2A)), (6, 60, 1))
                self.assertEqual(p.byte(BODY + 14), 0 if move and t >= 4 else 129)
                self.assertEqual((p.word(SHOT + 1), p.byte(0x1F45)), (0x0208 if t < 21 else 0x0808, 1))
                self.assertEqual(point(p, BODY), (720, 848))

    def test_lethal_hit_queues_first_and_makes_ten_effect_requests_on_the_next_pass(self):
        ready = self.ready(owner=False)
        ready.put(BODY + 39, 1)
        launch(ready, self.image, 2)
        tr, _ = advance(ready, 2)
        self.assertLess(tr.index(0x07FD27), tr.index(0x049973))
        self.assertNotIn(0x01B12B, tr)
        self.assertEqual((ready.word(SHOT + 1), ready.word(BODY + 1), ready.byte(BODY + 39)), (6, 4, 128))
        self.assertEqual((ready.byte(BODY + 57), ring(ready)), (60, (0, 4, 10)))
        for available in range(11):
            p = fork(ready)
            for j in range(available, 40):
                p.put(SMALL + 32 * j + 1, 1)
            # Stop before the small walk can consume the raw subtypes.
            p.run(0x00D1C1, limit=10000)
            self.assertEqual((p.trace.count(0x01B12B), p.trace.count(0x01B134)), (10, available))
            self.assertEqual((p.trace.count(0x08CB42), p.trace.count(0x08DFF5)), (1, 1))
            self.assertEqual((p.word(BODY + 1), p.word(BODY + 20)), (0x0204, 0xE753))
            self.assertEqual([p.word(SMALL + 32 * j + 10) for j in range(available)],
                             ([0xB62B] * 5 + [0xB72B] * 5)[:available])
            self.assertEqual([point(p, SMALL + 32 * j) for j in range(available)], [(720, 848)] * available)
            p.run(0x00D1C1, limit=10000)
            self.assertNotIn(0x01B12B, p.trace)
            self.assertEqual(ring(p), ring(ready))
        p = fork(ready)
        tr, _ = advance(p, 3)
        self.assertNotIn(0x018E4C, tr)
        self.assertEqual((p.word(SHOT), p.word(BODY + 1)), (0, 0x0204))
        p.put(0x1E5D, 785, 2)
        tr, _ = advance(p, 4)
        self.assertIn(0x0499D1, tr)
        self.assertEqual((p.word(BODY), p.byte(0x7EFA2A)), (0, 1))
        cross(p, self.rows[0][0])
        self.assertEqual(p.word(BODY), 0)

    def test_full_actor_pool_and_live_range_exit_both_allow_a_later_crossing(self):
        event = self.rows[0][0]
        p = fork(self.base)
        for d in range(BODY, SHOT, 64):
            p.put(d + 1, 1)
        cross(p, event)
        self.assertEqual((p.byte(BODY), p.byte(0x7EFA2A)), (0, 0))
        p.put(BODY + 1, 0)
        cross(p, event)
        self.assertEqual((p.word(BODY), p.byte(0x7EFA2A)), (1, 1))
        p = self.ready(owner=False)
        for relative, occupied, submitted in ((-32, True, True), (-33, True, False), (-64, True, False),
                                               (-65, False, False), (287, True, True), (288, True, False),
                                               (319, True, False), (320, False, False)):
            q = fork(p)
            q.put(0x1E5D, event.x - relative, 2)
            tr, _ = advance(q, 2)
            self.assertEqual((q.byte(BODY), q.byte(BODY + 14)), (int(occupied), 129 if submitted else 0))
            self.assertEqual((0x049969 in tr, q.byte(0x7EFA2A)), (not occupied, int(occupied)))
            cross(q, event)
            self.assertEqual((q.byte(BODY), q.byte(BODY + 1), q.byte(BODY + 64)), (1, 2 if occupied else 0, 0))

    def test_zero_player_hp_suppresses_transfer_but_not_the_queue(self):
        ready = self.ready(owner=False)
        launch(ready, self.image, 4)
        for hp in (0, 0x80, 1, 0x81):
            p = fork(ready)
            p.put(0x09FF, hp)
            tr, starts, _ = feedback(p, 2)
            self.assertEqual(len(starts), 2 if hp & 127 else 0)
            self.assertEqual(tr.count(0x049A15), 32 if hp & 127 else 0)
            self.assertEqual((ring(p), p.byte(BODY + 57)), ((0, 4, 8), 60))


if __name__ == "__main__":
    unittest.main()
