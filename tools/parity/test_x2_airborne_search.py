"""X2 USA ordinary player, both weapon lists, placed life and camera lock.

Join at the held airborne action with empty pools and the real stage 01
foreground. Clear consumed upload lists between visits. These are CPU
dispatches, with no NMI, refresh, HDMA, enemies or movie timing input.
"""
from hashlib import sha256
import os
from pathlib import Path
import unittest

from annotated_routines import load_game
from native_probe import M, X
from test_x2_airborne_buster_work import PLAYER, PlayerTrace, cost
from test_x2_arm_flight_work import start, empty_queues
from test_x2_bank01_pickups import flat, foreground, step
from test_x2_life_allocation import FIRST, ROW, STRIDE, record, scan


FIXTURE = Path(__file__).resolve().parents[2] / "XSharp.Tests/Fixtures/Armor/x2-airborne-search.csv"


def launch(image):
    p = foreground(image, 1)
    initial = start(image)
    # Leave the layout pointer and stage intact. The two scans use the
    # placement order built by the cartridge at $DB74 and $DB8B.
    for a in range(PLAYER, 0x1E58):
        if initial.byte(a):
            p.put(a, initial.byte(a))
    p.put(0x1FD0, initial.byte(0x1FD0))
    p.put(0x1FD1, 16)
    p.run(0xDB74, limit=4000)
    p.run(0xDB8B, limit=30000)
    for a, value in ((0x1E58, 0x201), (0x1E98, 0x201), (0x1E5D, 565), (0x1E60, 736),
                     (0x1E9D, 282), (0x1EA0, 368), (0x1E62, 2), (0x1E64, 8),
                     (0x1E68, 6000), (0x1E70, 6000), (0x1E6C, 2000), (0x1E7E, 2000),
                     (0x1E80, 96), (0x1E82, 128), (0x1E84, 128), (0x1E86, 128)):
        p.put(a, value, 2)
    p.put(0x9CC, 81)
    p.trace = PlayerTrace(p)
    return p


def clocks(p):
    return [cost(*op, following) for op, following in zip(p.trace.operations, p.trace[1:] + [0], strict=True)]


def life_handler(p):
    p.trace.clear()
    step(p)
    first, last = p.trace.index(0xF5E0), p.trace.index(0xF5E4)
    return sum(clocks(p)[first:last + 1])


def advance(p):
    p.d = 0
    p.p |= M | X
    empty_queues(p)
    p.put(0xA6, 0, 2)
    for a in range(0xE8, 0xEE):
        p.put(a, 0)
    p.trace.clear()
    p.run(0xCE75, stop={0xCF49}, limit=40000)
    assert p.pc == 0xCF49
    work = clocks(p)
    life = 0
    if 0xF5E0 in p.trace:
        life = sum(work[p.trace.index(0xF5E0):p.trace.index(0xF5E4) + 1])
    # $CF80 and PLD..RTS are separate armor work. The camera search
    # runs after the old direct page is restored, before sprite packing.
    p.d = 0
    p.p |= M | X
    search = scan(p)
    return sum(work), life, search


def rows(image):
    yield ("visit,x256,y256,cameraX,cameraY,bgX,bgY,main,life,search,"
           "qE8,qE9,qEA,qEB,qEC,qED,lifeY256,lifeVy,lifeScript,lifeTicks,lifeFrame,slotSha256")
    p = launch(image)
    for i in range(14):
        main, life, search = advance(p)
        values = [i + 1, p.word(PLAYER + 5) * 256 + p.byte(PLAYER + 4),
                  p.word(PLAYER + 8) * 256 + p.byte(PLAYER + 7),
                  *(p.word(a) for a in (0x1E5D, 0x1E60, 0x1E9D, 0x1EA0)),
                  main, life, search, *(p.byte(a) for a in range(0xE8, 0xEE)),
                  p.word(FIRST + 8) * 256 + p.byte(FIRST + 7),
                  (p.word(FIRST + 28) ^ 32768) - 32768,
                  p.word(FIRST + 20), p.byte(FIRST + 19), p.byte(FIRST + 23)]
        yield ",".join(map(str, values)) + "," + sha256(record(p, 0)).hexdigest().upper()


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Requires the X2 USA image")
class AirborneSearch(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")

    def test_airborne_updates_through_the_first_animation_change_on_support(self):
        self.assertEqual(FIXTURE.read_text(encoding="ascii").splitlines(), list(rows(self.image)))

    def test_pending_bottom_limit_has_a_cost_even_without_a_visible_correction(self):
        steady, moving = launch(self.image), launch(self.image)
        moving.put(0x1E7E, 0, 2)
        for _ in range(14):
            regular, pending = advance(steady), advance(moving)
            self.assertEqual(236, pending[0] - regular[0])
            self.assertEqual(regular[1:], pending[1:])
            self.assertEqual(steady.word(0x1E60), moving.word(0x1E60))
            self.assertEqual(moving.word(0x1E60) - 2, moving.word(0x1E6C))

    def test_stale_fraction_carries_before_the_last_descent(self):
        p = launch(self.image)
        p.put(FIRST + 7, 128)
        for _ in range(10):
            advance(p)
        for clocks_expected, fraction in ((12526, 238), (12624, 92)):
            _, life, _ = advance(p)
            self.assertEqual(clocks_expected, life)
            self.assertEqual((687, fraction, 4), (p.word(FIRST + 8), p.byte(FIRST + 7), p.byte(FIRST + 43)))
        self.assertEqual(4, p.byte(FIRST + 2))

    def test_visible_setup_and_a_ceiling_retained_from_the_last_owner(self):
        for x, y, clocks, queued in ((576, 705, 2656, 0), (576, 704, 3040, 1), (560, 704, 2492, 0)):
            with self.subTest(x=x, y=y):
                p = flat(self.image, 4, 0x80)
                p.trace = PlayerTrace(p)
                for a, value in ((5, 848), (8, 688), (12, 0xFA34)):
                    p.put(FIRST + a, value, 2)
                p.put(FIRST + 7, 128)
                p.put(FIRST + 26, 11)
                p.put(FIRST + 28, 11)
                p.put(FIRST + 43, 8)
                p.put(0x1E5D, x, 2)
                p.put(0x1E60, y, 2)
                for i, (expected, q) in enumerate(((clocks, queued), (1494, 0), (1326, 0))):
                    self.assertEqual(expected, life_handler(p))
                    self.assertEqual(q, p.byte(0xE9))
                    self.assertEqual(128, p.byte(FIRST + 7))
                    self.assertEqual((11, 11) if not i else (0, 0), (p.word(FIRST + 26), p.word(FIRST + 28)))
                self.assertNotIn(0xD919, p.trace)
                self.assertEqual(2, p.byte(FIRST + 2))

    def test_all_slope_entries_at_the_first_center_probe(self):
        cases = [(1, 133, 12496), (2, 125, 12526), (3, 131, 12430), (4, 123, 12378),
                 (5, 135, 12586), (6, 131, 12586), (7, 127, 12586), (8, 123, 12564),
                 (9, 133, 12516), (10, 129, 12516), (11, 125, 12516), (12, 121, 12494),
                 (0x3B, 120, 12342)]
        for tile, y, clocks in cases:
            with self.subTest(tile=tile):
                p = flat(self.image, 4, 0x80)
                p.trace = PlayerTrace(p)
                p.put(0x7F0001, tile)
                p.put(FIRST + 5, 133, 2)
                p.put(FIRST + 8, 136, 2)
                p.put(FIRST + 12, 0xFA34, 2)
                for a, value in ((0, 1), (17, 0x42), (0x27, 16)):
                    p.put(PLAYER + a, value)
                for a, value in ((5, 70), (8, 98), (0x20, 0xA153)):
                    p.put(PLAYER + a, value, 2)
                for _ in range(3):
                    life_handler(p)
                self.assertEqual(clocks, life_handler(p))
                self.assertEqual((y, 110, 4, tile),
                                 (p.word(FIRST + 8), p.byte(FIRST + 7), p.byte(FIRST + 43), p.byte(FIRST + 46)))
                self.assertEqual(1, p.trace.count(0x08D14E))

    def test_horizontal_scan_precedes_the_same_marker_on_the_rising_strip(self):
        for occupied in (0, 1, 15, 16):
            with self.subTest(occupied=occupied):
                p = launch(self.image)
                for slot in range(occupied):
                    p.put(FIRST + slot * STRIDE + 1, 2)
                for _ in range(6):
                    advance(p)
                self.assertEqual((574, 709, 0), (p.word(0x1E5D), p.word(0x1E60), p.byte(ROW)))
                _, life, scan_cost = advance(p)
                self.assertEqual((576, 705, 0), (p.word(0x1E5D), p.word(0x1E60), life))
                self.assertEqual(0xFA39, p.word(0x1D24))
                self.assertEqual((1, 0, 3), (p.byte(0x1D18), p.byte(0x1D22), p.byte(0x1D23)))
                self.assertEqual(occupied < 16, bool(p.byte(ROW)))
                if occupied == 16:
                    self.assertEqual(2, p.trace.count(0xDA92))
                    self.assertEqual(24884, scan_cost)
                    p.put(FIRST + 4 * STRIDE + 1, 0)
                else:
                    self.assertEqual(19664 + 174 * occupied, scan_cost)
                    self.assertEqual(0xFA34, p.word(FIRST + occupied * STRIDE + 12))
                _, life, scan_cost = advance(p)
                self.assertEqual((577, 702), (p.word(0x1E5D), p.word(0x1E60)))
                if occupied == 16:
                    self.assertEqual((0, 16716), (life, scan_cost))
                    self.assertEqual(0xFA34, p.word(FIRST + 4 * STRIDE + 12))
                else:
                    self.assertEqual((2656, 14344), (life, scan_cost))
                    self.assertNotIn(0xDA70, p.trace)
