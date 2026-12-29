"""B57, B59 and B60. X2 USA Beetron wall sequence on the three real strips.

Drive the two stage 04 camera markers, one player terrain sample, and the
ordinary enemy and small-slot passes. The camera and player stay fixed after
the sampled contact. No player AI, interrupt, display or sound output.
"""

from collections import namedtuple
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
import native_layouts as layouts
import native_placements as placements
from test_x2_bank01_pickups import foreground
from test_x2_bank08_spikes import prepare
from test_x2_boss_victory import clear_queues
from test_x2_croaker_weather import clear
from test_x2_slidame_contact import fork, place, Watch
from test_x2_solar_descent import cross
from test_x2_solar_slots import EFFECTS


BODY = 0x0D18
LINKS = EFFECTS[:2]
PLAYER = 0x09D8
Wall = namedtuple("Wall", "event x y foot first_hurt impact cells")
WALLS = (
    Wall(45, 1776, 1264, 22, 143, 149, (0x43FE, 0x4C1E, 0x4C3E, 0x4C5E, 0x4C7E, 0x4C9E)),
    Wall(45, 1776, 1520, 6, 143, 149, (0x4DFE, 0x5C1E, 0x5C3E, 0x5C5E, 0x5C7E, 0x5C9E)),
    Wall(2, 384, 2704, 6, 150, 154, (0x7F30, 0x7F50, 0x7F70, 0x7F90, 0x7FB0, 0x7FD0)),
)
BURST = ((0xC4, -18, 5), (0xC5, 9, -7), (0xC6, 0, 8), (0xC7, 42, 0),
         (0xC8, 48, 0), (0xCB, -8, -24), (0xCA, -16, -8))


def stage(image):
    p = foreground(image, 4)
    p.put(0x09C5, layouts.pointer_rows(image, layouts.GAMES["X2"])[4][3], 3)
    p.run(0x00CE41, limit=1400)
    p.put(0x7F5E, 0)
    p.put(0x1FAD, 4)
    p.run(0x00DB74, limit=7000)
    p.run(0x00DB8B, limit=30000)
    p.put(0x09D6, 0x0D37, 2)
    return p


def origin(p, d=BODY):
    return p.word(d + 5), p.word(d + 8)


def state(p):
    return tuple(p.byte(BODY + i) for i in range(4))


def active(p):
    return tuple(slot for slot in EFFECTS if p.byte(slot))


def admit(prefix, wall):
    p = fork(prefix)
    event = placements.decode_directory(p.image, placements.DIRECTORIES["X2"])[4][2][wall.event]
    cross(p, event)
    if (event.kind, event.selector, event.parameter, p.byte(BODY + 10), origin(p)) != (
            3, 0x22, 0, 0x22, (event.x, event.y)):
        raise AssertionError("Missed the Beetron camera marker")
    x, y = wall.x - 7, wall.y + 48
    place(p, x, y)
    for addr, value in ((0x1E5D, wall.x - 192), (0x1E60, wall.y - 64), (0x09FA, x), (0x09FC, y)):
        p.put(addr, value, 2)
    p.put(0x09E9, 0x40)
    return p


def sweep(p, x, y):
    """Advance the player one pixel right. The CPU selects the contacted material."""
    prepare(p, x, y, x - 1, y, 0, 0)
    p.d = 0
    p.run(0x00CF10, stop={0x00CF21}, limit=4000)
    return p.byte(0x0A03), p.byte(0x0A05), *origin(p, PLAYER), p.byte(0x09FF)


def visit(p, t, capture=None, *, small=True):
    clear(p, t)
    clear_queues(p)
    p.d = 0
    if capture:
        p.trace = Watch(capture)
    p.run(0x00D1C1, limit=20000)
    route, writes = p.trace[:], p.writes[:]
    if small:
        p.d = 0
        p.run(0x00D008, limit=55000)
        route.extend(p.trace)
        writes.extend(p.writes)
    if capture:
        p.trace = list(p.trace)
    return route, writes


def wake(prefix, wall=WALLS[-1]):
    p = admit(prefix, wall)
    for t in range(3):
        visit(p, t)
    if sweep(p, wall.x - 6, wall.y + 48)[:2] != (1, 0x33):
        raise AssertionError("Player must reach the wall")
    visit(p, 3)
    p.put(0x0A03, 0)
    p.put(0x0A05, 0)
    return p


def aftermath(prefix, wall=WALLS[-1]):
    """Isolate the wall branch at contact. Both links really exist before $D403."""
    p = wake(prefix, wall)
    p.put(BODY + 5, wall.x - 53, 2)
    p.put(BODY + 8, wall.y + 43, 2)
    p.d = BODY
    p.run(0x07D403)
    return p


def maps(p, wall):
    return tuple(p.word(0x7E0000 + addr) for addr in wall.cells)


def materials(p, wall):
    table = p.word(0x09C2) + (p.byte(0x09C4) << 16)
    return tuple(p.byte(table + i) & 63 for i in maps(p, wall))


def changed(wall):
    return 1, 2, 3, 4, 5, wall.foot


def original(wall):
    return 216, 282, 283, 282, 283, 284 if wall.foot == 22 else 126


def created(p):
    return [(p.byte(d + 10), p.byte(d + 11), *origin(p, d)) for d in active(p)]


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class BeetronWalls(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.prefix = stage(load_game("X2"))

    def test_camera_entry_contacts_and_partner_capacity(self):
        for wall in WALLS:
            p = admit(self.prefix, wall)
            self.assertEqual(maps(p, wall), original(wall))
            self.assertEqual(materials(p, wall), (59, 51, 51, 51, 51, 59))
            selectors = []

            def capture(pc):
                if pc == 0x03EAD0:
                    selectors.append((p.d, p.db, p.y, p.m, p.ix))

            for t in range(3):
                visit(p, t, capture)
                self.assertEqual(active(p), LINKS[:t])
                self.assertEqual(state(p), (1, 0, 2 if t < 2 else 4, 0))
                self.assertEqual((p.byte(BODY + 39), p.byte(BODY + 38)), (48, 4))
            self.assertEqual(selectors, [(LINKS[i], 6, 0x44 + 4 * i, 8, 8) for i in range(2)])
            self.assertEqual((p.word(BODY + 54), p.word(BODY + 56)), LINKS)
            self.assertEqual((p.word(0x1F5E), p.word(0x1F60)), origin(p))
            for dx, dy, expected in ((-7, 48, (0, 0)), (-6, 8, (1, 59)), (-6, 48, (1, 51))):
                q = fork(p)
                self.assertEqual(sweep(q, wall.x + dx, wall.y + dy), (*expected, wall.x - 7, wall.y + dy, 16))
                trace, _ = visit(q, 3)
                release = expected == (1, 51)
                self.assertEqual(0x07D17F in trace, release)
                self.assertEqual([q.byte(d + 3) for d in LINKS], [int(release)] * 2)
                self.assertEqual(state(q), (1, 2, 0, 0) if release else (1, 0, 4, 0))
                self.assertEqual(origin(q)[1], wall.y - 96 if release else origin(p)[1])
        p = admit(self.prefix, WALLS[-1])
        visit(p, 0)
        for slot in EFFECTS:
            p.put(slot, 1)
        for t, freed, n in ((1, None, 0), (2, LINKS[0], 1), (3, None, 1), (4, LINKS[1], 2)):
            if freed:
                p.put(freed, 0)
            route, _ = visit(p, t, small=False)
            self.assertEqual((route.count(0x00DA97), p.byte(BODY + 52)), (1, n))
            self.assertEqual(tuple(p.word(BODY + 54 + 2 * i) for i in range(n)), LINKS[:n])
            self.assertEqual(state(p), (1, 0, 4 if n == 2 else 2, 0))

    def test_real_marker_to_charge_impact_edit_and_release(self):
        for wall in WALLS:
            with self.subTest(wall=wall):
                self._flight(wall)

    def _flight(self, wall):
        p = wake(self.prefix, wall)
        start = 280 if wall.event == 2 else 1688
        self.assertEqual(origin(p), (start, wall.y - 96))
        animations, commands, gates, hurt = [], [], [], []
        for t in range(4, wall.impact + 1):
            def capture(pc):
                if pc == 0x08C690:
                    animations.append((t, p.d, p.a & 255))
                if pc == 0x00851E:
                    commands.append((t, p.a & 255))
                if pc == 0x07D344:
                    gates.append((t, p.byte(BODY + 15) & 128))

            route, writes = visit(p, t, capture)
            hurt.extend((t, v) for a, v in writes if a & 0xFFFF == 0x09FF)
            self.assertEqual(maps(p, wall), original(wall))
            self.assertEqual(0x07D382 in route, t >= 122)
            if t < 98:
                self.assertEqual(state(p), (1, 2, 0, 0))
            elif t < 122:
                self.assertEqual(origin(p), (start, wall.y + 43))
                self.assertEqual(state(p), (1, 2, 4, 0 if t == 98 else 2 if t <= 120 else 4))
                self.assertEqual(p.word(BODY + 26), 0)
            else:
                n = t - 121
                self.assertEqual((p.byte(BODY + 51), p.word(BODY + 26)), (120 - n, 24 * n))
                self.assertEqual(p.byte(BODY + 4), (12 * n * (n + 1)) & 255)
                if t < wall.impact:
                    self.assertEqual(origin(p)[0], start + (12 * n * (n + 1) >> 8))
            self.assertEqual(active(p), LINKS if t < wall.impact else ())
        self.assertEqual(hurt, [(wall.first_hurt, 12), (wall.first_hurt, 0x8C)])
        self.assertEqual(gates, [(t, 128 if t == 121 else 0) for t in range(100, 122)])
        self.assertEqual([a for a in animations if a[0] >= 98], [
            (99, BODY, 3), (99, LINKS[0], 9), (99, LINKS[1], 15),
            (121, BODY, 5), (121, LINKS[1], 14), (wall.impact, BODY, 6)])
        self.assertEqual(commands, [(wall.impact, 0x22)])
        self.assertEqual(state(p), (1, 2, 6, 0))
        self.assertEqual(origin(p), (wall.x - 53, wall.y + 43))
        self.assertEqual((p.byte(BODY + 43), p.byte(BODY + 45)), (1, 0x33))
        self.assertEqual((p.word(BODY + 54), p.word(BODY + 56)), (0, 0))
        self.assertEqual([pc for pc in route if pc in (0x07D3A2, 0x08DF87, 0x07D403, 0x07D47B)],
                         [0x07D3A2, 0x08DF87, 0x07D403])
        self._opening(p, wall)

    def _opening(self, p, wall):
        edits, updates, rows, commands, scene, motion = [], [], [], [], [], []

        def capture(pc):
            if pc == 0x07D738:
                rows.append((p.db, p.x, p.y, p.m, p.ix))
            if pc == 0x2AA8C4:
                edits.append((p.db, p.d, p.m, p.ix, p.word(0), p.word(2), p.x + 0x2800, p.a, maps(p, wall)))
            if pc == 0x2AAA43:
                updates.append((p.word(0x1FE0), p.word(0xA6)))
            if pc == 0x07D4B9:
                scene.append((p.db, p.x, p.m, p.ix))
            if pc == 0x00851E:
                commands.append((p.a & 255, p.word(0), p.word(2)))
            if pc == 0x00D008:
                motion.extend(created(p))

        route, _ = visit(p, wall.impact + 1, capture)
        transitions = [pc for pc in route if pc in (0x07D717, 0x00DA97, 0x2AA8C4, 0x2AA95A,
                                                      0x07D4B9, 0x08E0F0, 0x00851E, 0x00D008)]
        self.assertEqual(transitions, [0x07D717] + [0x00DA97] * 7 + [0x2AA8C4] * 6
                         + [0x2AA95A, 0x07D4B9] + [0x00DA97] * 16 + [0x08E0F0, 0x00851E, 0x00DA97, 0x00D008])
        self.assertEqual(rows, [(6, EFFECTS[i], 5 * i, 8, 16) for i in range(7)])
        self.assertEqual(scene, [(6, WALLS.index(wall) * 4, 16, 16)])
        after = changed(wall)
        self.assertEqual(edits, [
            (4, 0, 16, 16, wall.x, wall.y + 16 * i, wall.cells[i], after[i], after[:i] + original(wall)[i:])
            for i in range(6)])
        self.assertEqual(updates, [(6, 0)] if wall.event == 2 else [(5, 0), (1, 48)])
        self.assertEqual(p.word(0xA6), 56 if wall.event == 2 else 64)
        self.assertEqual(commands, [(0x23, wall.x + 8, wall.y + 88)])
        self.assertEqual(state(p), (1, 4, 4, 0))
        self.assertEqual(active(p), EFFECTS[:24])
        self.assertEqual(maps(p, wall), after)
        self.assertEqual(materials(p, wall), (59, 0, 0, 0, 0, 59))
        self.assertEqual(p.word(BODY + 32), 0xC93C)
        x, y = origin(p)
        self.assertEqual(motion[:7], [(43, v, x + dx, y + dy) for v, dx, dy in BURST])
        self.assertEqual(motion[-1], (2, 5, x, y))
        for i, (kind, v, x0, y0) in enumerate(motion[7:23]):
            self.assertEqual((kind, v, y0), (43, 0xCC, wall.y + 24 + 4 * i))
            self.assertIn(x0, range(wall.x, wall.x + 16))
        for dy, blocked in ((8, 1), (24, 1), (40, 0), (56, 0), (72, 1), (88, 1)):
            self.assertEqual(sweep(fork(p), wall.x - 6, wall.y + dy),
                             (blocked, 59 * blocked, wall.x - 6 - blocked, wall.y + dy, 16))
        route, _ = visit(p, wall.impact + 2)
        self.assertIn(0x00DB4B, route)
        self.assertEqual(state(p), (0, 0, 0, 0))
        self.assertEqual(active(p), EFFECTS[:24])
        self.assertEqual(maps(p, wall), after)

    def test_first_seven_then_column_then_explosion_with_limited_space(self):
        base = aftermath(self.prefix)
        wall = WALLS[-1]
        full = fork(base)
        visit(full, 155, small=False)
        for vacancies in (0, 1, 6, 7, 8, 22, 23, 24, 25, 40):
            p = fork(base)
            for slot in EFFECTS[vacancies:]:
                p.put(slot, 1)
            commands = []

            def capture(pc):
                if pc == 0x00851E:
                    commands.append((p.a & 255, p.word(0), p.word(2)))

            trace, _ = visit(p, 155, capture, small=False)
            col = min(16, max(0, vacancies - 7))
            self.assertEqual((trace.count(0x00DA97), trace.count(0x08CB42)), (24, col))
            self.assertEqual(commands, [(0x23, 392, 2728 + col * 4)])
            self.assertEqual(maps(p, wall), changed(wall))
            self.assertEqual(state(p), (1, 4, 4, 0))
            self.assertEqual([d for d in EFFECTS[:vacancies] if p.byte(d)], list(EFFECTS[:min(24, vacancies)]))
            self.assertEqual(created(p)[:min(24, vacancies)], created(full)[:vacancies])
            self.assertEqual(0x08E0C9 in trace, vacancies >= 24)
            self.assertEqual(p.word(0x09D6), {0: 0x0D37, 1: 0x275E, 15: 0x9D09, 16: 0xD7E0}[col])

    def test_fixed_band_edges_and_camera_rejection_control(self):
        # Hold D at the post-impact action. Only the Y band varies.
        base = aftermath(self.prefix)
        for y, index in ((1407, 0), (1408, 1), (1663, 1), (1664, 2)):
            p = fork(base)
            p.put(BODY + 8, y, 2)
            p.run(0x07D47B, limit=18000)
            self.assertEqual(p.byte(BODY + 58), index)
            for k, wall in enumerate(WALLS):
                self.assertEqual(maps(p, wall), (changed if k == index else original)(wall))
            if index != 2:
                self.assertEqual((p.trace.count(0x2AA8C4), p.word(0xA6)), (6, 0))
        # The caller checks shared spawn coordinates before the action.
        for addr, value in ((0x1F5E, 331), (0x1F60, 2747)):
            for delta in (-768, -767, 767, 768):
                p = fork(base)
                p.put(addr, value + delta, 2)
                trace, _ = visit(p, 155, small=False)
                self.assertEqual(0x07D47B in trace, abs(delta) < 768)
                self.assertEqual(0x07D20D in trace, abs(delta) >= 768)
                self.assertEqual(maps(p, WALLS[-1]), (changed if abs(delta) < 768 else original)(WALLS[-1]))

    def test_material_is_resolved_again_on_each_pass(self):
        # A real open strip no longer triggers a waiting second body.
        wall = WALLS[-1]
        p = aftermath(self.prefix)
        visit(p, 155, small=False)
        q = admit(self.prefix, wall)
        for at in wall.cells:
            q.put(0x7E0000 + at, p.word(0x7E0000 + at), 2)
        for t in range(3):
            visit(q, t)
        self.assertEqual(sweep(q, 378, 2752), (0, 0, 378, 2752, 16))
        visit(q, 3)
        self.assertEqual(state(q), (1, 0, 4, 0))


if __name__ == "__main__":
    unittest.main()
