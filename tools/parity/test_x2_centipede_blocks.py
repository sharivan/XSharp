"""X2 USA Centipede solid receivers, kick boundaries and alarm palette banks."""

from hashlib import sha256
import os
from pathlib import Path
from struct import pack
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game, read
from native_probe import Probe
from test_x2_bank02_actors import foreground, place, placements, point
from test_x2_bank08_spikes import prepare
from test_x2_slidame_contact import PLAYER, fork
from test_x2_slidame_defeat import signed
from test_x2_slidame_kick import falling, update

BODY = 0x0D18


def drop(p, x, y, facing_right=False):
    falling(p, x, int(facing_right))
    p.put(PLAYER + 8, y, 2)
    p.put(PLAYER + 0x24, y, 2)
    p.put(0x1E68, p.word(0x1E5D) + 256, 2)
    p.put(0x1E6C, p.word(0x1E60) + 224, 2)


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class CentipedeBlocks(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")
        cls.stage = foreground(cls.image, 5)
        cls.entries = placements.decode_directory(cls.image, placements.DIRECTORIES["X2"])[5][2]

    def actor(self, index, camera_x, camera_y, gfx_record):
        p = fork(self.stage)
        marker = self.entries[index]
        p.d = BODY
        place(p, BODY, marker)
        p.put(0x1E5D, camera_x, 2)
        p.put(0x1E60, camera_y, 2)
        gfx = read(self.image, gfx_record, 1)[0]
        slot = read(self.image, gfx_record + 5, 1)[0] >> 4
        # $00:DA22 consumes the loaded attributes. Seed just the palette
        # bits from this stage bank. No active VRAM loader is simulated.
        p.put(0x7F8300 + gfx, slot << 1)
        if marker.selector == 0x37:
            self.assertEqual(gfx, 0x59)
            p.run(0x03A658)
            self.assertEqual((p.byte(BODY + 0x16), p.byte(BODY + 0x17)), (0x53, 0x83))
        else:
            self.assertEqual((marker.selector, gfx), (0x39, 0x5F))
            p.run(0x2AC819, limit=5000)
            self.assertEqual((p.byte(BODY + 0x16), p.byte(BODY + 0x17)), (0x5A, 0x80))
        return p

    def test_second_suspended_probe_runs_after_the_narrow_receiver(self):
        stage = self.actor(103, 6223, 1216, 0x2AB922)
        self.assertEqual(stage.byte(BODY + 0x11) & 14, 12)
        # A later resource change does not recolor the submitted block.
        active = fork(stage)
        active.put(0x7F8359, 14)
        active.run(0x03A686, stop={0x03A6A9}, limit=4000)
        self.assertEqual((active.byte(BODY + 0x11), active.byte(BODY + 0x33)), (12, 12))
        for dx, dy, push_x, push_y, flags in (
            (30, -30, 0, 0, 0), (30, -29, 0, 0, 0xC0),
            (30, 31, 0, 0, 0xC0), (30, 32, 0, 0, 0),
            (22, 0, 0, 0, 0xC2), (21, 0, 1, 0, 0xC2),
            (0, -29, 0, 0, 0x84), (0, 31, 0, 1, 8), (0, 0, -6, 0, 0x81),
        ):
            with self.subTest(dx=dx, dy=dy):
                p = fork(stage)
                x, y = point(p, BODY)
                p.put(BODY + 0x22, x, 2)
                p.put(BODY + 0x24, y, 2)
                prepare(p, x + dx, y + dy, x + dx, y + dy, False, False)
                p.put(PLAYER, 1)
                p.put(PLAYER + 1, 2)
                p.put(0x1F57, 1)
                p.run(0x03A6C6)
                self.assertEqual(point(p, PLAYER), (x + dx + push_x, y + dy + push_y))
                self.assertEqual(p.byte(PLAYER + 0x2C), flags)
                self.assertEqual(p.word(BODY + 0x20), 0xD022)
                self.assertEqual(p.byte(BODY + 3), 1)
                p.put(0x1F57, 0)
                p.run(0x03A6C6)
                self.assertNotIn(0x03A82C, p.trace)
                self.assertEqual(p.byte(BODY + 2), 2)

    def test_alarm_launch_keeps_the_fraction_through_both_surface_corrections(self):
        for index, ceiling, visits, floor in (
            (10, 288, 41, 431), (13, 288, 41, 431), (19, 288, 41, 431), (23, 288, 41, 431),
            (27, 336, 41, 479), (28, 384, 33, 463), (103, 1328, 41, 1471), (104, 1328, 41, 1471),
        ):
            with self.subTest(index=index):
                e = self.entries[index]
                record = 0x2AB88A if index <= 27 else 0x2AB8EF if index == 28 else 0x2AB922
                p = self.actor(index, e.x - 128, e.y - 112, record)
                p.put(0x1F57, 1)
                p.run(0x03A6C6)
                p.put(0x1F57, 0)
                p.run(0x03A6C6)
                for tick in range(1, visits + 1):
                    x, y = point(p, BODY)
                    p.put(BODY + 0x22, x, 2)
                    p.put(BODY + 0x24, y, 2)
                    p.run(0x03A703, limit=4000)
                    self.assertEqual(p.byte(BODY + 3), int(tick == visits))
                    if tick == 1:
                        self.assertEqual((p.word(BODY + 8), p.byte(BODY + 7)), (ceiling, 64))
                        self.assertEqual((p.byte(BODY + 0x2B), p.word(BODY + 0x1C)), (8, 448))
                    if tick == 8:
                        self.assertEqual((p.word(BODY + 8), p.byte(BODY + 7), p.word(BODY + 0x1C)), (ceiling, 0, 0))
                self.assertEqual((p.word(BODY + 8), p.byte(BODY + 7)), (floor, 64))
                self.assertEqual((p.byte(BODY + 0x2B), p.word(BODY + 0x20)), (4, 0xD02C))
                for _ in range(37):
                    p.run(0x03A72D)
                self.assertEqual((p.byte(BODY + 2), p.byte(BODY + 0x17)), (4, 0x8B))

    def test_clear_airborne_flag_extends_each_floor_probe(self):
        for column in (6, 7, 8):
            p = Probe(self.image, d=BODY, db=6)
            p.put(0x09C2, 0x7F0000, 3)
            p.put(0x7F0001, 0x3B)
            p.put(0x7E2800 + 10 * 32 + column * 2, 1, 2)
            p.put(BODY, 1)
            p.put(BODY + 10, 0x37)
            p.put(BODY + 5, 120, 2)
            p.put(BODY + 8, 136, 2)
            p.run(0x03A658)
            p.run(0x03A6EB)
            for tick in range(1, 18):
                x, y = point(p, BODY)
                p.put(BODY + 0x22, x, 2)
                p.put(BODY + 0x24, y, 2)
                p.run(0x03A703, limit=4000)
                self.assertEqual(p.byte(BODY + 3), int(tick == 17))
            self.assertEqual((y, p.word(BODY + 8), p.byte(BODY + 7)), (138, 143, 64))

    def test_blecker_entrance_kick_one_pixel_apart(self):
        stage = self.actor(28, 1512, 256, 0x2AB8EF)
        self.assertEqual(point(stage, BODY), (1598, 382))
        self.assertEqual(stage.byte(BODY + 0x11) & 14, 14)
        for x, flags, phase, seventh, sixteenth in (
            (1628, 0xC0, 16, (1629, 385), (1638, 353)),
            (1629, 0, 8, (1629, 399), (1629, 428)),
        ):
            p = fork(stage)
            drop(p, x, 390)
            update(p, False, False)
            self.assertIn(0x03A82C, p.trace)
            self.assertEqual(p.byte(PLAYER + 0x2C), flags)
            update(p, True, True)
            self.assertEqual(p.byte(PLAYER + 2), phase)
            for count, expected in ((6, seventh), (9, sixteenth)):
                for _ in range(count):
                    update(p, True, False)
                self.assertEqual(point(p, PLAYER), expected)

    def test_four_kicks_reach_the_upper_walkway(self):
        p = self.actor(28, 1512, 256, 0x2AB8EF)
        drop(p, 1628, 390)
        checkpoints = {
            1: (1628, 390, 16), 28: (1654, 336, 16), 55: (1628, 283, 16),
            82: (1654, 230, 16), 125: (1600, 175, 4),
        }
        positions = sha256()
        states = sha256()
        previous = 0
        for tick in range(126):
            # One neutral visit. Alternate towards the opposite wall after
            # each kick. Continue left past the fourth kick onto the ledge.
            held = 0 if tick == 0 else (1 if tick < 81 and tick // 27 % 2 == 0 else 2)
            if tick not in (0, 27, 54, 81):
                held |= 0x80
            for addr in (0x9D3, 0xA4, *range(0xE8, 0xEE)):
                p.put(addr, 0)
            p.put(PLAYER + 0x37, held)
            p.put(PLAYER + 0x3B, held & ~previous)
            previous = held
            p.run(0x00CE73, limit=50000)
            positions.update(pack("<ii", *point(p, PLAYER)))
            x, y = point(p, PLAYER)
            # Native vertical velocity is positive up, unlike world coordinates.
            states.update(pack("<5i", x * 256 + p.byte(PLAYER + 4), y * 256 + p.byte(PLAYER + 7),
                               signed(p.word(PLAYER + 0x1A)), -signed(p.word(PLAYER + 0x1C)), p.byte(PLAYER + 2)))
            if tick in checkpoints:
                self.assertEqual((*point(p, PLAYER), p.byte(PLAYER + 2)), checkpoints[tick])
        self.assertEqual(positions.hexdigest().upper(), "865D224CA011FA70AB9254055A12BB8A53E73110E4DEFB34598FE3E9000CA751")
        self.assertEqual(states.hexdigest().upper(), "5DAE048F4D4F165026F61B22AC697411C91D5BFEBF8866C3F489718A3B00E717")

    def test_barrier_attackers_force_high_priority_before_the_first_draw(self):
        # The loader supplies palette bits. $03:A86A then unconditionally
        # sets $30 independently of palette and placement direction.
        for index in (5, 8, 9, 12, 22):
            event = self.entries[index]
            self.assertEqual(event.selector, 0x3A)
            for direction in (0, 0x40):
                p = fork(self.stage)
                place(p, BODY, event)
                p.put(BODY + 11, direction)
                p.put(0x1E5D, event.x - 128, 2)
                p.put(0x1E60, event.y - 112, 2)
                p.put(0x09DD, event.x - 40, 2)
                p.put(0x09E0, event.y + 40, 2)
                p.put(0x09FF, 16)
                for tick in range(4):
                    p.d = BODY
                    p.run(0x00D211, limit=12000)
                    self.assertEqual(0x03A86E in p.trace, tick == 0)
                    self.assertEqual(p.byte(BODY + 0x11) & 0x70, 0x30 | direction)

    def test_installer_sides_do_not_extend_to_an_extra_sprite_probe(self):
        stage = self.actor(34, 1688, 312, 0x2AB8E9)
        self.assertEqual(point(stage, BODY), (1816, 424))
        self.assertEqual(stage.byte(BODY + 0x11) & 14, 8)
        for dx, flags in ((-34, 0), (-33, 0), (-32, 0x81), (32, 0xC2), (33, 0), (34, 0)):
            p = fork(stage)
            drop(p, 1816 + dx, 424, dx > 0)
            update(p, False, False)
            self.assertIn(0x2AC88C, p.trace)
            self.assertEqual(p.byte(PLAYER + 0x2C), flags)
            update(p, True, True)
            self.assertEqual(p.byte(PLAYER + 2), 16 if flags else 8)

    def test_installer_attribute_at_the_route_origin(self):
        for marker, record, origin, palette in ((38, 0x2AB8FC, (2584, 392), 5), (106, 0x2AB91C, (6568, 1320), 4)):
            stage = self.actor(marker, origin[0] - 128, origin[1] - 112, record)
            self.assertEqual(point(stage, BODY), origin)
            self.assertEqual(stage.byte(BODY + 0x11) & 14, palette * 2)
            self.assertEqual(stage.word(BODY + 0x20), 0xD164)


if __name__ == "__main__":
    unittest.main()
