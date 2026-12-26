"""X3 USA. From a prepared pause page to player action $76 in both directions.

Grant the isolated text task at every scan, using the existing scheduler
fixture. Omit display closure and supply the next player pass directly.
Cursor resets model available output space. These are CPU visits, without
a video clock, controller translation, collision sampling or other actors.
"""
from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
from native_probe import Probe
from test_x3_vile_defeat import admit


PLAYER = 0x09D8
MENU = 0x1ED8
LOCKS = (*range(0x1F26, 0x1F2C), 0x1F45, 0x1F4F, PLAYER + 0x7C, PLAYER + 0x6E)


def prepared_page(image, start, *, ground=4, page=8, selector=0, press=0x10):
    p = Probe(image, db=6)
    p.s = p.word(0x068067)
    for slot in (0x10, 0x30, 0x60):
        p.put(0x36 + slot, p.word(0x068067 + slot // 8), 2)
    p.run(0x008016, stop=(0x008047,), limit=6000)
    for a, v in ((PLAYER, 0x0201), (PLAYER + 5, 160), (PLAYER + 8, 143),
                 (PLAYER + 32, 0xB40E if start else 0xB404), (PLAYER + 34, 160),
                 (PLAYER + 36, 143), (0x09D6, 0x8A95)):
        p.put(a, v, 2)
    for a, v in ((MENU + 1, 2), (MENU + 2, page), (MENU + 0x3D, 1), (MENU + 0x39, selector),
                 (0x0A13, press), (PLAYER + 0xB6, start), (0x1FFF, start), (0x1FD4, 0x65),
                 (PLAYER + 39, 24 if start else 11), (PLAYER + 0xBD, 13 if start else 0),
                 (0x1FD2, 28 if start else 18), (PLAYER + 43, ground), (PLAYER + 0x5E, ground),
                 (PLAYER + 0x33, 6), (PLAYER + 14, 1), (PLAYER + 30, 64)):
        p.put(a, v)
    return p


def space(p):
    for a in (0xA4, 0xA6, 0xE8, 0xEA, 0xEC):
        p.put(a, 0, 2)
    p.put(0x09D3, 0)


def page_visit(p):
    space(p)
    p.d = 0
    p.run(0x00C5CE, stop=(0x00C5DD,), limit=15000)


def player_visit(p, ground, *, direct=False):
    space(p)
    p.d = PLAYER if direct else 0
    p.put(PLAYER + 43, ground)
    p.run(0x04823F if direct else 0x048000, limit=12000)


def fast_request(image, start, ground=4):
    """Only the final countdown visit. Reuse it for independent edge cases."""
    p = prepared_page(image, start, page=12, ground=ground)
    page_visit(p)
    return p


def transfers(p):
    return [(p.byte(a), p.word(a + 1), p.word(a + 3),
             p.word(a + 5) | p.byte(a + 7) << 16)
            for a in range(0x0500, 0x0500 + p.byte(0xA4), 8)]


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires the X3 USA image")
class CharacterSwapTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X3")

    def post_and_wait(self, p, page, selector, grants):
        start = p.byte(PLAYER + 0xB6)
        page_visit(p)
        self.assertEqual((p.byte(MENU + 2), p.word(0x60), p.word(0x62), p.byte(0x1F46)),
                         (page + 2, 0x0101, 0xE624, selector))
        self.assertTrue(p.byte(0x1F5E) & 64)
        p.put(0x0A13, 0)
        calls = []

        def waiting():
            page_visit(p)
            self.assertIn(0x00CA48, p.trace)
            self.assertNotIn(0x00CA4A, p.trace)
            calls.append(p.byte(MENU + 2))

        self.assertEqual(admit(p, waiting), (0xE624, grants, 0, selector))
        self.assertEqual(calls, [page + 2] * (grants - 1))
        self.assertEqual(p.byte(0x60), 0)
        page_visit(p)
        self.assertEqual((p.byte(MENU + 2), p.byte(MENU + 0x3D)), (page + 4, 60))
        p.put(PLAYER + 0xA3, 0x9E)
        p.put(PLAYER + 3, 8)
        for remaining in reversed(range(60)):
            page_visit(p)
            self.assertEqual(p.byte(MENU + 0x3D), remaining)
            self.assertEqual(p.byte(PLAYER + 0xB6), start)
            self.assertEqual(p.byte(0x1FFF), start if remaining else start ^ 2)
            self.assertEqual(p.word(PLAYER + 2), 0x0800 if remaining else 0x0076)
            self.assertEqual(p.byte(PLAYER + 0xA3), 0x9E if remaining else 0)
        self.assertEqual(p.byte(MENU + 1), 4)
        self.assertIn(0x00CA71, p.trace)

    def test_shared_timing_through_distinct_assembly_directories(self):
        def read(addr, size):
            return int.from_bytes(asm.read(self.image, addr, size), "little")

        for assembly, base in ((0, 0x3FCB64), (0x18, 0x3FCB64), (0x4A, 0x3FCC74)):
            self.assertEqual(read(0x3F8000 + 3 * assembly, 3), base)
            for selector, target, lengths in (
                (0x7F, 0x3FCEA6, (1, 1, 1, 1, 1, 2, 255)),
                (0x7E, 0x3FCE8F, (2, 1, 1, 1, 1, 1, 255)),
            ):
                self.assertEqual(base + read(base + 2 * selector, 2), target)
                self.assertEqual(tuple(read(target + 3 * i, 1) for i in range(7)), lengths)
                self.assertEqual(tuple(read(target + 3 * i + 1, 1) for i in range(7)),
                                 (0, 0, 0, 0, 0, 0, 128))

    def test_rejection_before_posting_and_automatic_return_page(self):
        for selector, press in ((0, 0), (0, 8), (4, 16)):
            p = prepared_page(self.image, 0, selector=selector, press=press)
            page_visit(p)
            self.assertIn(0x00C9EF, p.trace)
            self.assertEqual((p.byte(MENU + 2), p.word(0x60), p.byte(0x1F5E) & 64), (8, 0, 0))
        p = prepared_page(self.image, 2, page=16, selector=4, press=0)
        self.post_and_wait(p, 16, 0x2F, 22)

    def test_confirm_both_directions_through_both_animation_end_markers(self):
        for start, grants in ((0, 17), (2, 20)):
            with self.subTest(outgoing=start):
                p = prepared_page(self.image, start)
                self.post_and_wait(p, 8, 0x2D + start // 2, grants)
                self.assert_timeline(p, start)

    def assert_timeline(self, p, start):
        d = PLAYER
        pointer = {0: 0xCEA6, 6: 0xCEB5, 7: 0xCEB8, 36: 0xCEB8,
                   37: 0xCE8F, 43: 0xCE9E, 44: 0xCEA1}
        for t in range(45):
            player_visit(p, 4)
            self.assertEqual((p.d, p.db, p.m, p.ix), (0, 6, 8, 8))
            state = 0x0276 if t < 7 else 0x0476 if t < 37 else 0x0676 if t < 44 else 0
            self.assertEqual(p.word(d + 2), state, t)
            self.assertEqual(p.byte(d + 0xB6), start if t < 7 else start ^ 2)
            self.assertEqual(p.byte(d + 0x4E), 37 - t if 7 <= t < 37 else 0)
            self.assertEqual(p.byte(d + 14), int(t < 7 or t >= 37))
            self.assertEqual(p.byte(d + 15) & 128, 128 if 7 <= t < 37 or t == 44 else 0)
            self.assertEqual(p.byte(0x1F22), 4 if t < 37 else 0)
            self.assertEqual([p.byte(a) for a in LOCKS], [int(t < 44)] * len(LOCKS), t)
            self.assertEqual(p.byte(d + 0x33), 6 if t < 37 else 0)
            self.assertEqual(p.byte(d + 0x16), 0x4A if bool(start) == (t < 37) else 0)
            self.assertEqual(p.word(d + 0x20), 0xB40E if bool(start) == (t < 37) else 0xB404)
            self.assertEqual(p.word(d + 8), 143 if t < 37 else 147 if start else 139)
            self.assertEqual(p.word(d + 36), 143 if t < 37 else p.word(d + 8) - 1)
            if t in pointer:
                self.assertEqual(p.word(d + 20), pointer[t])
            if t == 7:
                self.assertLess(p.trace.index(0x048DCC), p.trace.index(0x00872F))
                self.assertLess(p.trace.index(0x00872F), p.trace.index(0x048DDA))
                source = 0x2C8C00 if start else 0x2C8D00
                self.assertEqual(transfers(p), [
                    (128, 0x6860, 64, source + 0x20),
                    (128, 0x6960, 64, source + 0xE0),
                    (128, 0x6FB0, 128, source + 0x60),
                ])
            if t == 37:
                self.assertIn(0x048E3A, p.trace)
            if t == 44:
                self.assertIn(0x04A6EA, p.trace)
            incoming = (13, 13, 24, 0) if start else (28, 11, 28, 1)
            initial = (24, 13, 28, 0) if start else (11, 0, 18, 0)
            self.assertEqual((p.byte(d + 39), p.byte(d + 0xBD), p.byte(0x1FD2), p.byte(0x1FE1)),
                             initial if t < 7 else incoming, t)

    def test_late_identity_read_and_no_clamp_to_recomputed_maximum(self):
        p = fast_request(self.image, 2)
        for _ in range(7):
            player_visit(p, 4)
        for hearts, expected in ((0, 16), (0x80, 18), (0xA5, 24), (255, 32)):
            q = deepcopy(p)
            q.put(0x1FD4, hearts)
            q.put(PLAYER + 0xBD, 31)
            player_visit(q, 4)
            self.assertIn(0x04DBA6, q.trace)
            self.assertEqual((q.byte(PLAYER + 39), q.byte(0x1FD2)), (31, expected))
        # Intervene immediately before the outgoing end marker. The page's
        # earlier toggle is not a latched player target. Only bit 1 is read.
        p.put(0x1FFF, 0xF7)
        player_visit(p, 4)
        self.assertEqual((p.byte(PLAYER + 0xB6), p.byte(PLAYER + 39), p.byte(PLAYER + 0xBD)),
                         (2, 28, 24))
        self.assertNotIn(0x04DBA6, p.trace)

    def test_reset_preserves_the_gate_and_only_selected_slots(self):
        p = fast_request(self.image, 0)
        for addr in LOCKS:
            p.put(addr, 6)
        for a, kind in ((0x10D8, 7), (0x12D8, 7), (0x0B48, 1), (0x0B68, 4),
                        (0x0B88, 7), (0x0BA8, 3)):
            p.put(a, 0x0201, 2)
            p.put(a + 10, kind)
        p.put(0x1818, 0x0188, 2)
        p.put(0x1838, 0x0187, 2)
        player_visit(p, 4, direct=True)
        self.assertIn(0x04D4BF, p.trace)
        self.assertNotIn(0x04D565, p.trace)
        self.assertEqual(tuple(p.word(a) for a in (0x10D8, 0x12D8, 0x0B48, 0x0B68,
                                                    0x0B88, 0x0BA8, 0x1818, 0x1838)),
                         (0, 0, 0x0201, 0x0201, 0x0201, 0, 0, 0x0187))
        self.assertEqual([p.byte(a) for a in LOCKS], [7] * len(LOCKS))
        for _ in range(44):
            player_visit(p, 4, direct=True)
        self.assertEqual([p.byte(a) for a in LOCKS], [6] * (len(LOCKS) - 1) + [0])
        self.assertEqual([v for a, v in p.writes if (a & 0xFFFF) == PLAYER + 0x6E], [6, 0])

    def test_expiry_underflow_word_wrap_helmet_and_exit_from_contact(self):
        for start, before, after in ((0, 2, 0xFFFE), (2, 0xFFFC, 0)):
            p = fast_request(self.image, start, ground=0)
            p.put(0x1FD1, 1)
            for _ in range(37):
                player_visit(p, 0)
            self.assertEqual((p.byte(PLAYER + 3), p.byte(PLAYER + 0x4E)), (4, 1))
            q = deepcopy(p)
            q.put(PLAYER + 0x4E, 0)
            player_visit(q, 0)
            self.assertEqual((q.byte(PLAYER + 3), q.byte(PLAYER + 0x4E)), (4, 255))
            p.put(PLAYER + 8, before, 2)
            player_visit(p, 0)
            self.assertEqual((p.word(PLAYER + 8), p.word(PLAYER + 36)), (after, (after - 1) & 65535))
            self.assertEqual(p.byte(PLAYER + 0x16), 0x18 if start else 0x4A)
            for _ in range(6):
                player_visit(p, 0)
            self.assertEqual(p.word(PLAYER + 2), 0x0676)
            for floor, target, action in ((0, 0x04A75B, 8), (4, 0x04A6EA, 0)):
                q = deepcopy(p)
                player_visit(q, floor)
                self.assertIn(target, q.trace)
                self.assertEqual((q.word(PLAYER + 2), q.byte(PLAYER + 0x2F)), (action, action))


if __name__ == "__main__":
    unittest.main()
