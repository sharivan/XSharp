"""Stage 05, A15. Glass contact and the linked guard's two clocks.

Use the original strip scanner, foreground, regular actor and buster
entries. These are selected slot visits with controlled player and camera
samples. Work queues are consumed between calls. No movement of the player,
camera, shots in flight, effects or external devices is simulated.
"""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
from native_x1_cave import _map_writes, _cell
from test_x1_bank82_successors import select
from test_x1_bank83_riders import level
from test_x1_bank83_weapons import visit
from test_x1_eagle_scroll import entry, stage_rows
from test_x1_sky_claw_capture import P, location, fork
from test_x1_cave_path import Passage


C, G, W, SMALL = 0x0E68, 0x0EA8, 0x1228, 0x1928
STOP = (*entry.STOP, 0x849D07, 0x8087A2)
ENDPOINTS = (
    (39, 1416, 0x7E5870, (10, 14, 14, 20, 14, 20)),
    (46, 1912, 0x7E5C6E, (43, 45, 45, 48, 45, 48)),
)


def initial(image):
    p = level(image, 5)
    p.put(0x1F80, 5)
    p.put(P+32, 0xA552, 2)
    p.put(0xBA6, 0x0D37, 2)
    p.run(0x80DB70, limit=5000)
    p.run(0x80DB87, limit=30000)
    p.run(0x80E60D, limit=2000)
    return Passage(p)


def claim(p, rows, index):
    left = 32*(rows[index].column-8)
    select(p, 0)
    groups = entry._right(p, rows, left, 512, left+128)
    slot = next(s for i, s in groups if i == index)
    if (p.word(slot), p.word(slot+10), p.word(slot+12), location(p, slot)) != (
            1, 0x41 + (rows[index].parameter << 8), 0xFA02 + 5*index,
            (rows[index].x, rows[index].y)):
        raise ValueError("Wrong glass placement")
    return slot


def send(p, slot, clock=0):
    entry._clear_lists(p)
    select(p, slot)
    p.put(0xB9C, clock & 255)
    p.effect = None
    end = {0x41: 0x80FB10, 0x29: 0x80FA98}[p.byte(slot+10)]
    p.run(0x80D546, stop=(*STOP, end), limit=40000)
    if p.pc != end or p.s != 0x1FF or p.frames:
        raise ValueError(f"Unexpected actor boundary {p.pc:06X}")


def pellet(p, x, y, direction=1):
    if p.byte(W):
        raise ValueError("Weapon slot occupied")
    p.put(W, 1)
    p.put(P+5, x-direction*16, 2)
    p.put(P+8, y+3, 2)
    p.put(P+17, 64 if direction > 0 else 0)
    p.put(P+39, 16)
    p.put(0x0BDD, 1)
    visit(p, stop=STOP)
    if (p.word(W), p.word(W+32), location(p, W)) != (0x201, 0xBE1D, (x, y)):
        raise ValueError("Wrong pellet")


def panel(p, address):
    return tuple((p.word(a), _cell(p, a)["collision"]) for a in range(address, address+192, 32))


def fill(p):
    for s in range(SMALL, 0x1D08, 32):
        p.put(s, 1)


def marker(p, index):
    return p.byte(0x7EFA02 + 5*index)


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "Requires the approved X1 USA image")
class GlassContact(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        image = load_game("X1")
        cls.rows = stage_rows(image)
        cls.start = initial(image)

    def test_fresh_pellets_on_both_sides(self):
        for side, (index, x, address, opened) in enumerate(ENDPOINTS):
            p = fork(self.start)
            slot = claim(p, self.rows, index)
            send(p, slot)
            self.assertEqual((p.word(slot), p.byte(slot+39), p.word(slot+32)), (0x201, 2, 0xD1D0))
            untouched = panel(p, address)
            neighbors = (panel(p, address-2), panel(p, address+2))
            for dx, dy, yes, full in (
                (-13, 0, False, False), (13, 0, False, False), (-12, 0, True, False),
                (12, 0, True, False), (-12, 0, True, True), (12, 0, True, True),
                (-12, -52, True, False), (12, 52, True, False),
                (-12, -53, False, False), (12, 53, False, False),
            ):
                with self.subTest(index=index, dx=dx, dy=dy, full=full):
                    q = fork(p)
                    if full:
                        fill(q)
                    pellet(q, x+dx, 608+dy, 1 if dx < 0 else -1)
                    send(q, slot)
                    self.assertEqual(marker(q, index), 1)
                    self.assertEqual((panel(q, address-2), panel(q, address+2)), neighbors)
                    self.assertLess(q.trace.index(0x87B571), q.trace.index(0x87B575))
                    if not yes:
                        self.assertEqual((q.word(slot), q.byte(slot+39), q.word(W)), (0x201, 2, 0x201))
                        self.assertEqual((q.word(0x1F3F), _map_writes(q), panel(q, address)),
                                         (0, [], untouched))
                        continue
                    self.assertEqual((q.word(slot), q.byte(slot+39), q.word(W)), (0, 0x81, 0x801))
                    self.assertEqual(q.word(0x1F3F), 1 << (8*side))
                    self.assertEqual(_map_writes(q), [f"{address+i*32:06X}" for i in range(6)])
                    self.assertEqual(panel(q, address), tuple((n, "00") for n in opened))
                    self.assertEqual(0x87B6AB in q.trace, not full)
                    order = (0x87B575, 0x87B590, 0x87B596, 0x87B6A5, 0x87B59B, 0x87B59E)
                    calls = list(map(q.trace.index, order))
                    self.assertEqual(calls, sorted(calls))

    def test_endpoint_shatter_requests_sound_only_after_allocating_the_effect(self):
        from test_x1_effect_tables import BODY, FIRST, EffectProbe
        image = load_game("X1")
        for side, x in enumerate((1416, 1912)):
            for free in (0, 1, 31):
                p = EffectProbe(image, BODY, free=free, x=x, y=608)
                p.a = side
                entry.layers._camera(p, 1792, 512, x)
                p.run(0x87B69F, limit=1000)
                self.assertEqual((p.word(BODY + 5), p.word(BODY + 8)), (x, 608))
                self.assertEqual((p.trace.count(0x8088A2), p.byte(0xBA3)), (1, 2) if free else (0, 0))
                if not free:
                    self.assertFalse(p.ordinals())
                    continue
                self.assertEqual((p.byte(0xB72), p.byte(0xB73)), (0x1B, 127 if not side else 0))
                self.assertEqual((p.word(FIRST + 10), p.byte(FIRST + 17)), (0x1310, 0x30 + 64 * side))
                self.assertEqual((p.word(FIRST + 5), p.word(FIRST + 8)), (1912, 604))
                for t, pose in enumerate((6, 6, 7, 7, 8, 8, 9, 9, 9)):
                    p.visit(t)
                    self.assertEqual((p.byte(FIRST + 22), p.byte(FIRST + 23) & 127), (0x7E, pose))
                    self.assertEqual(p.queued(), (FIRST,) if t else ())
                p.visit(9)
                self.assertEqual((p.ordinals(), p.byte(0xBA3)), ((), 2))

    def test_no_guard_slot_and_no_retry(self):
        p = fork(self.start)
        slot = claim(p, self.rows, 44)
        for i in range(G, W, 64):
            p.put(i, 1)
        send(p, slot)
        self.assertEqual((p.word(slot), p.word(slot+51)), (0x101, 0))
        self.assertIn(0x828321, p.trace)
        p.put(G, 0)
        for left in (1520, 72, 1512):
            entry.layers._camera(p, left, 512, left+128)
            send(p, slot)
            self.assertEqual((p.word(slot), p.word(slot+2), p.word(slot+51), p.byte(G)), (0x101, 0, 0, 0))
            self.assertNotIn(0x828321, p.trace)
            self.assertNotIn(0x82806E, p.trace)
            self.assertNotIn(0x87B7E3, p.trace)
            self.assertEqual(_map_writes(p), [])

    def test_camera_rearms_endpoints_and_the_linked_center(self):
        for index in (39, 44, 46):
            with self.subTest(index=index):
                p = fork(self.start)
                slot = claim(p, self.rows, index)
                send(p, slot)
                self.assertEqual(marker(p, index), 1)
                entry.layers._camera(p, 72, 512, 200)
                send(p, slot)
                self.assertIn(0x828387, p.trace)
                self.assertEqual((marker(p, index), p.word(slot), p.word(0x1F3F)), (0, 0, 0))
                if index == 44:
                    self.assertIn(0x87B7F4, p.trace)
                    self.assertEqual((p.word(G), p.word(slot+51)), (0, 0))
                self.assertEqual(_map_writes(p), [])

    def test_identity_loss_without_changing_health(self):
        p = fork(self.start)
        slot = claim(p, self.rows, 44)
        send(p, slot)
        entry.layers._camera(p, 1510, 490, 1580)
        p.put(P+8, 634, 2)
        send(p, G)
        self.assertEqual(p.byte(G+39), 16)
        send(p, slot)
        self.assertEqual((p.word(slot+2), p.word(slot+51)), (0, G))
        # Controlled single-byte change, separate from the complete kill.
        p.put(G+10, 0x28)
        send(p, slot)
        self.assertIn(0x87B7E1, p.trace)
        self.assertIn(0x87B7E3, p.trace)
        self.assertEqual((p.word(slot+2), p.word(slot+51), p.byte(G+39)), (0x204, 0, 16))

    def test_guard_dies_on_sixteenth_contact_and_the_two_sides_retire_early(self):
        p = fork(self.start)
        self.assertEqual(claim(p, self.rows, 44), C)
        send(p, C)
        self.assertEqual((p.word(C+51), p.word(G+10), location(p, G)), (G, 0x8029, (1664, 626)))
        entry.layers._camera(p, 1510, 490, 1580)
        p.put(P+8, 634, 2)
        for t in range(156):
            if p.byte(W):
                visit(p, stop=STOP)
            hit = t % 10 == 4
            if hit:
                pellet(p, p.word(G+5)-15, p.word(G+8))
            send(p, C, t)
            if t == 155:
                self.assertIn(0x87B7E3, p.trace)
                self.assertEqual((p.word(C+2), p.word(C+51), p.byte(C+16)), (0x204, 0, 7))
                self.assertEqual((p.byte(C+53), p.byte(C+54), p.byte(C+55)), (0, 6, 0))
                self.assertEqual((p.word(W), p.byte(0xBDD)), (0, 0))
                break
            self.assertEqual((p.word(C+2), p.word(C+51)), (0, G))
            send(p, G, t)
            if hit:
                self.assertIn(0x82D9F5, p.trace)
                self.assertEqual(p.byte(G+39), 0x8F-t//10)
                self.assertEqual(p.word(W), 0x601 if t == 154 else 0x801)
            if t == 154:
                self.assertIn(0x82DA01, p.trace)
                self.assertEqual((p.word(G), p.byte(G+39)), (0, 0x80))
        for index, x, address, opened in ENDPOINTS:
            with self.subTest(index=index):
                self._collapse(fork(p), index, x, address, opened)

    def _collapse(self, p, index, x, address, opened):
        slot = claim(p, self.rows, index)
        self.assertEqual(slot, G)
        send(p, slot)
        left = index == 39
        entry.layers._camera(p, 1376 if left else 1632, 512, 1552 if left else 1680)
        p.put(P+8, 655, 2)
        if not left:
            fill(p)
        untouched = panel(p, address)
        self.assertEqual({collision for _, collision in untouched}, {"3B"})
        for t in range(1, 56):
            send(p, C, t+155)
            edits = _map_writes(p)
            count = (0 if t < 7 or (t-7) % 6 else 12 if t in (7, 55) else 24)
            self.assertEqual(len(edits), count, t)
            self.assertEqual(p.word(0x1F3F), 0 if t < 48 else 0x0101)
            self.assertEqual(p.byte(C+55), min(t//6, 8))
            if t == 48:
                self.assertLess(p.trace.index(0x87B6F5), p.trace.index(0x87B702))
                self.assertEqual((p.word(C+2), p.byte(C+53), p.byte(C+16)), (0x400, 6, 1))
            if t < 55:
                self.assertEqual(panel(p, address), untouched)
                self.assertEqual(p.byte(C+53), max(0, (t-7)//6))
            if t in (47, 48):
                q = fork(p)
                sign = 1 if left else -1
                pellet(q, x-sign*12, 608, sign)
                send(q, slot, t+155)
                self.assertEqual(q.word(slot), 0)
                self.assertEqual(0x87B575 in q.trace, t == 47)
                self.assertEqual(q.word(W), 0x801 if t == 47 else 0x201)
                self.assertEqual(len(_map_writes(q)), 6 if t == 47 else 0)
                self.assertEqual(panel(q, address), tuple((n, "00") for n in opened) if t == 47 else untouched)
                if t == 47:
                    self.assertEqual(q.word(0x1F3F), 1 if left else 0x100)
                    send(q, C, t+156)
                    self.assertEqual(q.word(0x1F3F), 0x101)
                    self.assertEqual(0x87B6F5 in q.trace, not left)
                    self.assertEqual(0x87B702 in q.trace, left)
                    self.assertEqual(_map_writes(q), [])
            if t <= 48:
                self.assertEqual((p.word(slot), p.byte(slot+39)), (0x201, 2))
                send(p, slot, t+155)
                self.assertEqual(p.word(slot), 0x201 if t < 48 else 0)
                self.assertEqual(_map_writes(p), [])
        self.assertEqual((p.word(C), p.byte(C+53), p.word(0x1F3F)), (0, 8, 0x101))
        self.assertEqual(panel(p, address), tuple((n, "00") for n in opened))
        self.assertEqual(edits, [f"{base+i*32:06X}" for _, _, base, _ in ENDPOINTS for i in range(6)])


if __name__ == "__main__":
    unittest.main()
