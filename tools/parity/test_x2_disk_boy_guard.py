"""X2 USA guard, shield, queue order and viewport controls from a fresh enemy pass."""
import os
import unittest

from annotated_routines import load_game
from test_x2_airborne_search import PLAYER, launch, clocks
from test_x2_disk_boy_ascent import BODY, SHIELD, reset
from test_x2_moth_approach import intervals


def pair(image, occupied=3, player_x=578, camera=(449, 760)):
    p = launch(image)
    for address in range(0xD18, 0x10D8):
        p.put(address, 0)
    p.put(BODY, 1)
    for offset, value in ((5, 720), (8, 896), (12, 0xFA1B)):
        p.put(BODY + offset, value, 2)
    p.put(BODY + 10, 0x49)
    p.put(PLAYER + 5, player_x, 2)
    p.put(PLAYER + 8, 927, 2)
    p.put(PLAYER + 0x2F, 0)
    p.put(PLAYER + 0x20, 0xA153, 2)
    p.put(PLAYER + 17, 0x40)
    p.put(0x1E5D, camera[0], 2)
    p.put(0x1E60, camera[1], 2)
    # $00:DA22 resolves the second byte of the ID entry. A live load
    # keeps the palette lookup on the resident path.
    p.put(0x7F8300 + p.byte(0x06A34E + 2 * (0x49 - 1)), 47)
    for index in range(occupied):
        slot = 0xD18 + 64 * index
        if slot != BODY:
            p.put(slot + 1, 2)
    for slot in range(0x10D8, 0x1318, 64):
        p.put(slot, 0)
    return p


def visit(p):
    reset(p)
    p.run(0xD1C1, limit=24000)
    costs = clocks(p)
    return intervals(p, costs, 0xFDC7), intervals(p, costs, 0xFDCC)


@unittest.skipUnless(os.getenv("XSHARP_TEST_ROM_X2"), "Supply the X2 USA image")
class DiskBoyGuard(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")

    def test_first_vacancy_includes_either_header_byte_and_deferred_children(self):
        for occupied, first, work in ((0, 0, 4038), (1, 1, 4212), (2, 3, 4560), (3, 3, 4560),
                                      (7, 7, 5256), (14, 14, 6474), (15, -1, 4240)):
            with self.subTest(occupied=occupied):
                p = pair(self.image, occupied)
                self.assertEqual(visit(p), ([work], [1966] if first >= 3 else []))
                self.assertEqual(p.byte(BODY + 1), 4 if first < 0 else 2)
                if first >= 0:
                    child = 0xD18 + 64 * first
                    self.assertEqual(p.byte(child + 10), 0x4A)
                    self.assertEqual(p.word(child + 55), BODY)
                    self.assertEqual(p.byte(child + 1), 2 if first >= 3 else 0)

    def test_far_action_decrements_the_timer_before_the_first_draw(self):
        for x in (578, 592, 848, 862):
            with self.subTest(player=x):
                p = pair(self.image, player_x=x)
                right = x > 720
                self.assertEqual(visit(p), ([4560], [1966]))
                for n in range(1, 60):
                    work = ((4696 if right else 4728, 2916) if n == 1 else
                            (7040, 7328) if right else (6954, 7242))
                    self.assertEqual(visit(p), ([work[0]], [work[1]]))
                    self.assertEqual((p.word(BODY + 2), p.byte(BODY + 53)), (0x202, 60 - n))
                    self.assertEqual((p.byte(BODY + 23), p.byte(SHIELD + 23)), (142, 149))
                    self.assertEqual((p.byte(0xE9), p.byte(0xEA)), (1, 1))
                    self.assertEqual((p.word(0x740), p.word(0x780)), (SHIELD, BODY))

    def test_culling_controls_contact_work_on_the_following_pass(self):
        for camera, now, later in (((432, 760), (4180, 2368), (2080, 2368)),
                                   ((433, 760), (4728, 2916), (6954, 7242)),
                                   ((449, 656), (4344, 2532), (2244, 2532)),
                                   ((449, 657), (4728, 2916), (6954, 7242))):
            with self.subTest(camera=camera):
                p = pair(self.image, camera=camera)
                visit(p)
                for body, shield in (now, later):
                    self.assertEqual(visit(p), ([body], [shield]))

    def test_a_hop_does_not_integrate_in_the_selection_pass(self):
        # Exercise the intact guard and the fresh decision through the
        # registered body call. The outer task clears $1F1E on its own.
        for band, left, right, expired_left, expired_right in (
            (1, 5364, 5332, 10118, 10172),
            (2, 5456, 5424, 10210, 10264),
            (3, 5424, 5392, 10178, 10232),
        ):
            for waiting in (False, True):
                for x in (593, 847):
                    with self.subTest(band=band, waiting=waiting, x=x):
                        initial = (578 if x < 720 else 862) if waiting else x
                        p = pair(self.image, player_x=initial)
                        visit(p)
                        if waiting:
                            visit(p)
                            p.put(BODY+53, 1)
                        reset(p)
                        p.put(PLAYER+5, x, 2)
                        p.put(0x1F1E, int(band == 1))
                        p.put(0x0A07, 8 if band == 2 else 0)
                        p.put(0x09D6, 0x550D, 2)
                        p.d = BODY
                        p.run(0x058C1F, limit=5500)
                        expected = (expired_left, expired_right) if waiting else (left, right)
                        self.assertEqual(expected[x > 720], 62 + sum(clocks(p)) + 42)
                        self.assertEqual((band, 0xFF0C), (p.byte(BODY+52), p.word(0x09D6)))
                        self.assertEqual((0x0206, 896, 0x0507, 132, 0),
                                         (p.word(BODY+2), p.word(BODY+8), p.word(BODY+28),
                                          p.byte(BODY+23), p.byte(BODY+55)))
                        p.trace.clear()
                        p.d = SHIELD
                        p.run(0x058E83, limit=500)
                        self.assertEqual(798, 62 + sum(clocks(p)) + 42)
                        self.assertEqual((149, 0, 1), (p.byte(SHIELD+23), p.byte(0xE9), p.byte(0xEA)))


if __name__ == "__main__":
    unittest.main()
