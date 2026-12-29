"""R47–48 / B194–195. X3 USA vertical hatch, event scans and the first boss owner.

Use the stage 13 foreground and native event buffer. Start with a controlled
upward camera step for the item, then supply an airborne player, camera and
limits for contact. The regular scene walker and moving scan run in order.
No intermediate travel to the seed, NMI, devices, graphics or audio.
"""
from copy import deepcopy
from functools import lru_cache
import os
import unittest

import annotated_routines as asm
from native_placements import DIRECTORIES, decode_directory
from test_x3_bank01_pickups import foreground
from test_x3_camera_follow import EFFECTIVE, PARAMETERS, PREVIOUS, REQUEST, SCROLL, STANDARD, put, words
from test_x3_player_actions import D, available, player


HATCH = 0x1518
FIRST = 0x0D18
CAP_SLOT = FIRST + 0x40
ENEMIES = range(FIRST, 0x10D8, 0x40)


@lru_cache(maxsize=1)
def stage(image):
    p = foreground(image, 13, 13)
    p.put(0x1FAE, 13)
    p.run(0x00DD75, limit=65000)
    return p


def scan(p, x, y, previous=None):
    put(p, SCROLL, (x, y))
    put(p, PREVIOUS, previous or (x, y + 1))
    p.d = 0
    p.run(0x00DE3A, limit=25000)


def hatch_entry(image):
    """Keep the item admitted by the first moving scan. Supply contact separately."""
    p = player(image, stage=13, x=1911, y=2781, action=6, base=stage(image))
    p.s = p.word(0x068067)
    for slot in (0x10, 0x20, 0x30, 0x60):
        p.put(0x36 + slot, p.word(0x068067 + slot // 8), 2)
    p.run(0x008016, stop=(0x008047,), limit=6000)
    p.put(0x1FB2, 1)
    p.put(0x1F18, 6)
    p.put(0xD2, 4)
    p.put(0xC1, 0x1313, 2)
    scan(p, 1792, 2792)
    p.put(0x1E58, 0)
    p.put(0x1E59, 2)
    for a in (SCROLL, PREVIOUS):
        put(p, a, (1792, 2688))
    put(p, PARAMETERS, STANDARD)
    for a in (REQUEST, EFFECTIVE):
        put(p, a, (1792, 1792, 2688, 3584))
    p.put(D + 3, 2)
    p.put(D + 28, 640, 2)
    p.put(D + 51, 6)
    p.put(D + 103, 1)
    p.put(D + 55, 128)
    return p


def scene_visit(p, t):
    available(p)
    p.put(0x09CB, t)
    p.put(0x09CC, t)
    p.put(0x1F38, 0)
    p.run(0x00D957, limit=35000)
    trace, writes = set(p.trace), p.writes.copy()
    p.d = 0
    p.run(0x00DE3A, limit=25000)
    return trace, writes


def entry(p, base):
    return words(p, (base, base + 10, base + 5, base + 8, base + 12))


def actor_visit(p, slot, pc):
    p.d = slot
    p.run(pc, limit=10000)


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires the X3 USA image")
class DopplerHatch(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X3")

    def test_moving_scan_edges_and_failed_reservations(self):
        events = decode_directory(self.image, DIRECTORIES["X3"])[13][2]
        markers = (
            (17, 0x3CFB6D, 0, 0x8206, 1911, 2760, HATCH, 0xFA57),
            (21, 0x3CFB8A, 3, 0x0502, 1920, 2624, FIRST, 0xFA6B),
            (30, 0x3CFBCA, 3, 0x005E, 1984, 2576, FIRST, 0xFA98),
        )
        base = stage(self.image)
        for index, origin, kind, actor, x, y, slot, pointer in markers:
            e = events[index]
            self.assertEqual((e.address, e.kind, e.selector | e.parameter << 8, e.x, e.y),
                             (origin, kind, actor, x, y))
            for delta in (0, 1, 32, 33):
                p = deepcopy(base)
                scan(p, 1792, y + delta)
                active = delta in (1, 32)
                self.assertEqual(p.byte(0x7E0000 + pointer), int(active), (index, delta))
                if active:
                    self.assertEqual(entry(p, slot), (1, actor, x, y, pointer))
        for x, y, previous, admitted in (
            (1727, 2608, None, False), (1728, 2608, None, True),
            (2047, 2608, None, True), (2048, 2608, None, False),
            (1792, 2608, (1792, 2608), False), (1792, 2560, None, False),
            (1727, 2560, (1726, 2560), False), (1728, 2560, (1727, 2560), True),
            (1729, 2560, (1728, 2560), False),
        ):
            p = deepcopy(base)
            scan(p, x, y, previous)
            self.assertEqual(p.byte(0x7EFA98), int(admitted), (x, y, previous))
        for occupied in (False, True):
            p = deepcopy(base)
            if occupied:
                p.put(0x7EFA98, 1)
            else:
                for a in ENEMIES:
                    p.put(a, 1)
            scan(p, 1792, 2608)
            self.assertEqual((0x02D8A7 in p.trace, 0x00DF75 in p.trace, p.byte(0x7EFA98)),
                             (not occupied, False, int(occupied)))
            self.assertFalse(any(p.byte(a + 10) == 0x5E for a in ENEMIES))

    def test_contact_rectangle_and_no_player_box(self):
        base = hatch_entry(self.image)
        scene_visit(base, 0)
        self.assertEqual((base.word(HATCH + 32), base.word(D + 32)), (0xD515, 0xB404))
        for dx, dy, hit in (
            (-19, 0, False), (-18, 0, True), (18, 0, True), (19, 0, False),
            (0, -27, False), (0, -26, True), (0, 28, True), (0, 29, False),
            (0, 0, False),
        ):
            p = deepcopy(base)
            p.put(D + 5, 1911 + dx, 2)
            p.put(D + 8, 2760 + dy, 2)
            if dx == dy == 0:
                p.put(D + 32, 0, 2)
            actor_visit(p, HATCH, 0x01DCC7)
            self.assertEqual(p.word(HATCH), 0x04FF if hit else 0x0201, (dx, dy))

    def test_lift_closure_floor_and_delayed_handoff(self):
        p = hatch_entry(self.image)
        self.assertEqual(entry(p, HATCH), (1, 0x8206, 1911, 2760, 0xFA57))
        updates = []
        for t in range(193):
            trace, writes = scene_visit(p, t)
            updates.extend((t, a, v) for a, v in writes if 0x7E2800 <= a < 0x7EE800)
            camera = (2688, 2688, 2688, 2686, 2684, 2681)[t] if t < 6 else max(2560, 2690 - 2 * t)
            self.assertEqual(words(p, SCROLL), (1792, camera), t)
            self.assertEqual([p.byte(a) for a in range(0x1F25, 0x1F2B)], [int(1 <= t < 148)] * 6, t)
            self.assertEqual(p.word(0x1F1F), CAP_SLOT if t == 192 else 0, t)
            self.assertEqual(0x0593D1 in trace, t >= 148, t)
            self.assertEqual(0x02D8A7 in p.trace, t in (17, 41), t)
            if 17 <= t < 148:
                self.assertEqual(entry(p, FIRST), (1, 0x0502, 1920, 2624, 0xFA6B))
            if 41 <= t < 148:
                self.assertEqual(entry(p, CAP_SLOT), (1, 0x005E, 1984, 2576, 0xFA98))
            if 2 <= t <= 147:
                self.assertEqual((p.word(D + 2), p.word(D + 28), *words(p, REQUEST[-2:])),
                                 (0x18, 192, 2560, 2560))
                y = (p.word(D + 8) << 8) + p.byte(D + 7)
                self.assertEqual(y, 2776 * 256 + 192 - min(t - 2, 64) * 192, t)
                self.assertEqual(p.word(HATCH), 0x06FF if t < 66 else 0x08FF, t)
            if t == 1:
                self.assertTrue({0x01DD16, 0x01DD66, 0x01DD6F, 0x04D11F} <= trace)
                self.assertEqual((p.word(HATCH), p.byte(0x0A7B), p.word(D + 28)), (0x04FF, 0x98, 512))
            if t == 65:
                q = deepcopy(p)
                q.put(0x1E60, 2561, 2)
                actor_visit(q, HATCH, 0x01DCC7)
                self.assertEqual(q.word(HATCH), 0x06FF)
            if t == 66:
                self.assertTrue({0x01DDE5, 0x01DE12} <= trace)
            if t == 148:
                self.assertTrue({0x01DE37, 0x01DFD5, 0x04BED1, 0x00DCC0, 0x0593EA, 0x0593FF} <= trace)
                self.assertEqual((p.word(HATCH), p.word(D + 28), p.byte(0x0A7B)), (0x0AFF, 512, 0x9E))
                self.assertEqual((p.word(CAP_SLOT + 2), p.byte(0x1F57), p.byte(0x1F5D) & 8), (2, 31, 8))
            if t == 149:
                self.assertEqual((p.word(D + 2), p.word(D + 28)), (0x021E, 0))
            if t == 152:
                self.assertEqual((p.word(HATCH), p.byte(0x0A03) & 4, p.word(CAP_SLOT + 2)), (0x0AFF, 4, 4))
                q = deepcopy(p)
                q.put(0x0A03, 0)
                actor_visit(q, HATCH, 0x01DCC7)
                actor_visit(q, CAP_SLOT, 0x0593D1)
                self.assertEqual((q.word(HATCH), q.word(CAP_SLOT + 2)), (0x0AFF, 4))
            if t == 153:
                self.assertTrue({0x01DE76, 0x04D200, 0x04D261, 0x059479} <= trace)
                self.assertEqual([v for a, v in writes if a & 65535 == 0x0A7B], [0x80, 0xE6])
                self.assertEqual((p.word(HATCH), p.word(CAP_SLOT + 2)), (0, 0x0204))
                for x in (1858, 1857):
                    q = deepcopy(p)
                    q.put(D + 5, x, 2)
                    actor_visit(q, CAP_SLOT, 0x0593D1)
                    self.assertEqual(q.word(0x1F1F), CAP_SLOT if x < 1858 else 0)
            if t == 192:
                self.assertIn(0x059487, trace)
                self.assertEqual(p.word(CAP_SLOT + 2), 0x0404)
        self.assertEqual(updates, [(148, 0x7E3D8C + i, n) for i, n in enumerate((1, 0, 2, 0, 3, 0))])


if __name__ == "__main__":
    unittest.main()
