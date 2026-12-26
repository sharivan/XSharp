"""X1 landing paths, Intro passenger and stage 09 actor $67.

The Intro checks use the existing movie fixtures and native terrain. Each
gameplay clock contributes its last observation. Device transfers, the ship
after allocation, player control and presentation run outside these probes.
"""
from copy import deepcopy
import csv
from itertools import groupby
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
import native_layouts as layouts
import native_placements as placements
from native_probe import Probe
from test_x1_bank81_effects import foreground
from test_x1_bank82_successors import motion, select


VEHICLE = 0x0E18
ACTOR = 0x0E68
WEAPON = 0x1228
SMALL = 0x1928
BRIDGE = 0x80D546
PLAYER_LOCK = (0x0BAA, 0x0BAB, 0x0BD8, 0x0C16)
BOUNDARIES = (0x84A46D, 0x849D07)


def visit(cpu, clock, slot=ACTOR, entry=BRIDGE, requests=None):
    def observe(q):
        if requests is not None:
            requests.append((clock, q.a & 255))

    cpu.put(0x0B9C, clock & 255)
    select(cpu, slot)
    cpu.run(entry, stop=BOUNDARIES, hooks={0x8087A2: observe}, limit=6000)


def actor(cpu, slot, kind, x256, y256):
    cpu.put(slot, 1)
    cpu.put(slot + 10, kind)
    cpu.put(slot + 4, x256, 3)
    cpu.put(slot + 7, y256, 3)


def level(image, stage):
    p = foreground(image, stage)
    p.put(0x0B95, layouts.pointer_rows(image, layouts.GAMES["X1"])[stage][3], 3)
    p.put(0x0BCF, 16)
    p.put(0x0C32, 1)
    return p


def fixture(name):
    with (asm.ROOT / "docs/parity/x1-intro" / (name + ".csv")).open(newline="") as stream:
        rows = csv.reader(stream)
        next(rows)
        return [tuple(map(int, row)) for row in rows]


def updates(rows):
    for _, samples in groupby(rows, lambda row: row[1]):
        yield list(samples)[-1]


def control(cpu):
    return tuple(cpu.byte(i) for i in PLAYER_LOCK)


def vehicle(image, held=0, pressed=0, flags=64):
    p = Probe(image, db=0x86)
    actor(p, VEHICLE, flags, 128 * 256, 112 * 256)
    for i, value in ((1, 2), (2, 10), (17, 64), (18, 2), (19, 20), (22, 74),
                     (30, 64), (39, 16), (44, 64), (51, 64)):
        p.put(VEHICLE + i, value)
    p.put(0x0BDE, held, 2)
    p.put(0x0BE2, pressed, 2)
    p.put(0x0BAB, 3)
    return p


def passenger(image):
    p = Probe(image, db=0x86)
    actor(p, ACTOR, 0x32, 128 * 256, 112 * 256)
    p.put(0x0BCF, 16)
    p.put(0x0C32, 1)
    visit(p, 0)
    p.put(ACTOR + 2, 0x16)
    return p


def blast(image, *, free=1, dx=0, dy=0, kind=0x1C, old=0, hp=127):
    # A standing pose before contact, with body descriptor $86:CF3B.
    p = passenger(image)
    visit(p, 1)
    for i in range(31):
        p.put(SMALL + i * 32, int(i >= free), 2)
    p.put(ACTOR + 16, old)
    p.put(ACTOR + 39, hp)
    actor(p, WEAPON, kind, (128 + dx) * 256, (112 + dy) * 256)
    p.put(WEAPON + 17, 64)
    p.put(WEAPON + 32, 0xC046, 2)
    visit(p, 2)
    return p


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "Set XSHARP_TEST_ROM_X1 for X1 USA")
class Bank83RidersTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X1")
        cls.fort = level(cls.image, 9)
        events = placements.decode_directory(cls.image, placements.DIRECTORIES["X1"])[9][2]
        cls.placement, = [r for r in events if (r.kind, r.selector) == (3, 0x67)]

    def fortress(self, flag=0, free=14, effects=31):
        p = deepcopy(self.fort)
        r = self.placement
        self.assertEqual((48, 2864, 1422), (r.index, r.x, r.y))
        actor(p, ACTOR, r.selector, r.x * 256, r.y * 256)
        for i, value in ((0x0BAD, r.x - 56), (0x0BB0, r.y),
                         (0x1E4D, r.x - 128), (0x1E50, r.y - 16)):
            p.put(i, value, 2)
        p.put(0x1F7D, flag)
        for i in range(free + 1, 15):
            p.put(ACTOR + 64 * i, 1)
        for i in range(effects, 31):
            p.put(SMALL + 32 * i, 1)
        return p

    def test_three_landing_paths_consume_the_marker_on_the_next_visit(self):
        fort = self.fortress()
        visit(fort, 0)
        fort.put(ACTOR + 2, 0x12)
        samples = []
        for p, slot, entry, head, next_action in (
                (vehicle(self.image), VEHICLE, 0x838000, 0x8382FF, 2),
                (passenger(self.image), ACTOR, BRIDGE, 0x83D3B7, 4),
                (fort, ACTOR, BRIDGE, 0x83EC22, 0)):
            with self.subTest(head=hex(head)):
                action = p.byte(slot + 2)
                series = []
                for tick in range(1, 16):
                    visit(p, tick, slot, entry)
                    if tick == 1:
                        self.assertIn(head, p.trace)
                        self.assertEqual([10, 2, 1, 1], [p.byte(i) for i in (0x1E7A, 0x1E83, 0x1E7F, 0x1E81)])
                        self.assertEqual(0x39, p.byte(0x0B72))
                    else:
                        self.assertNotIn(0x84A33C, p.trace)
                    self.assertEqual(tick < 15, 0x848EEA in p.trace)
                    self.assertEqual((action, 1) if tick < 15 else (next_action, 0),
                                     (p.byte(slot + 2), p.byte(slot + 3)))
                    series.append(tuple(p.byte(slot + i) for i in (19, 15, 23)))
                self.assertEqual((2, 128, 141), series[-2])
                self.assertEqual(series[-2], series[-1])
                self.assertTrue(all(marker == 0 for _, marker, _ in series[:13]))
                samples.append(series)
        self.assertEqual(samples[0], samples[1])
        self.assertEqual(samples[0], samples[2])

    def test_vehicle_entry_sets_floor_then_prioritizes_exit_over_punch(self):
        for held, pressed, flags, action, velocity in (
                (0, 0, 64, 10, 0), (0x800, 0xC000, 64, 22, 0),
                (0x800, 0x8000, 66, 22, 0), (0, 0x4000, 64, 6, 0),
                (0, 0x4000, 66, 10, 0), (0x100, 0, 64, 10, 376),
                (0x200, 0, 64, 10, -376)):
            with self.subTest(held=held, pressed=pressed, flags=flags):
                p = vehicle(self.image, held, pressed, flags)
                visit(p, 1, VEHICLE, 0x838000)
                self.assertEqual(4, p.byte(VEHICLE + 43) & 4)
                self.assertEqual((4, 0), (p.byte(0x0C23), p.byte(0x0BAB)))
                self.assertEqual(action, p.byte(VEHICLE + 2))
                self.assertEqual((32768 + velocity, 28672, velocity, 0), motion(p, VEHICLE))
                self.assertEqual(action == 22, 0x838318 not in p.trace)
        p = vehicle(self.image)
        visit(p, 1, VEHICLE, 0x838000)
        p.put(VEHICLE + 43, 0)
        visit(p, 2, VEHICLE, 0x838000)
        self.assertEqual(24, p.byte(VEHICLE + 2))
        self.assertNotIn(0x8382FF, p.trace)

    def test_first_rescue_hit_inclusive_extremes_and_latch(self):
        for dx, dy, hit in ((-33, 0, False), (-32, -47, True), (22, 43, True), (23, 0, False),
                            (0, -48, False), (0, 44, False)):
            with self.subTest(dx=dx, dy=dy):
                p = blast(self.image, dx=dx, dy=dy)
                self.assertEqual(hit, 0x83CFE1 in p.trace)
                self.assertEqual(hit, 0x849B03 not in p.trace)
                self.assertEqual(0x1C if hit else 0x16, p.byte(ACTOR + 2))
                self.assertEqual(0xEF if hit else 127, p.byte(ACTOR + 39))
                if hit:
                    self.assertEqual((46, 0, 46, 46), control(p))
                    self.assertEqual(1, p.byte(0x0C2F) & 1)
                    self.assertEqual(0x0700 if dx < 0 else 0xF900, p.word(ACTOR + 54))
        for kind, old, hp in ((1, 0, 0xFD), (0x1C, 0x40, 0xEF)):
            p = blast(self.image, kind=kind, old=old)
            self.assertEqual((22, 1, hp, 4), tuple(p.byte(ACTOR + i) for i in (2, 3, 39, 50)))
            self.assertEqual(0x0D2C, p.word(SMALL + 10))
            self.assertNotIn(0x83CFE1, p.trace)
        p = blast(self.image, hp=16)
        self.assertEqual((48, 64), (p.byte(ACTOR + 39), p.byte(ACTOR + 59)))
        self.assertEqual(28, p.byte(ACTOR + 2))

    def test_debris_slot_before_burst_and_recall(self):
        for free in (0, 1, 2):
            with self.subTest(free=free):
                p = blast(self.image, free=free)
                self.assertLess(p.trace.index(0x83D7AC), p.trace.index(0x83D7ED))
                self.assertEqual(64, p.byte(ACTOR + 16))
                if free:
                    self.assertEqual([0x142B, 128, 112, 0xFF00, 0x0300, 48, 444],
                                     [p.word(SMALL + i) for i in (10, 5, 8, 26, 28, 30, 12)])
                    self.assertEqual(0x30, p.byte(SMALL + 17))
                if free == 2:
                    # The successful burst request is a device boundary.
                    self.assertEqual(0x84A46D, p.pc)
                    self.assertEqual((109, 100, 0x0508), (p.word(0), p.word(2), p.word(4)))
                    self.assertEqual(0, p.byte(0x1F3B))
                    self.assertNotIn(0x83CFEB, p.trace)
                else:
                    self.assertEqual((28, 0), (p.byte(ACTOR + 2), p.byte(ACTOR + 3)))
                    self.assertEqual(1, p.byte(0x1F3B))
                    self.assertIn(0x84A04D, p.trace)
                    self.assertIn(0x8491BE, p.trace)

    def test_passenger_then_clamp_compare_all_417_updates(self):
        p = level(self.image, 0)
        s = ACTOR + 64
        rows = fixture("passenger")
        self.assertEqual(427, len(rows))
        # The ship is stationary after the two allocation calls. Its spawn
        # coordinate does not overwrite the passenger slot fractions.
        actor(p, ACTOR, 0x1A, 7490 * 256, 320 * 256)
        p.put(s + 4, 244)
        p.put(s + 7, 38)
        for i, value in ((0x0BAD, 7348), (0x0BB0, 414), (0x1E4D, 7240), (0x1E50, 256)):
            p.put(i, value, 2)
        for i in (0x0BAA, 0x0BD8, 0x0C16):
            p.put(i, 30)
        p.put(0x1F26, 1)
        visit(p, 48, ACTOR, 0x889750)
        visit(p, 48, ACTOR, 0x889773)
        self.assertEqual((SMALL, s, 0x2D), (p.word(s + 12), p.word(ACTOR + 59), p.byte(SMALL + 10)))
        self.assertEqual(rows[0][4:6], motion(p, s)[:2])
        visit(p, 48, s)
        visit(p, 48, SMALL, 0x80F52C)

        requests = []
        count = 0
        for row in updates(rows[1:]):
            count += 1
            frame, clock = row[:2]
            before = motion(p, s)[1]
            visit(p, clock, s, requests=requests)
            x, y, _, up = motion(p, s)
            sample = (p.byte(s + 2), p.byte(s + 3), x, y, up, p.byte(s + 23) & 127, p.byte(s + 19),
                      int(bool(p.byte(s + 43) & 4)), int(bool(p.byte(0x0BAA))))
            self.assertEqual(row[2:], sample, f"Passenger frame {frame}")
            if frame in (361, 362):
                self.assertIn(0x83D68E, p.trace)
                self.assertEqual((1408 if frame == 361 else 1472, -1408), (y - before, up))
            if frame == 377:
                self.assertNotIn(0x83D68E, p.trace)
                self.assertEqual(before, y)
            if frame == 392:
                self.assertEqual(176, p.byte(s + 52))
                self.assertIn(0x848EEA, p.trace)
            if frame == 568:
                self.assertEqual(60, p.byte(s + 52))
                self.assertEqual(0x02F6, p.word(0x0B76))
            if p.byte(SMALL):
                visit(p, clock, SMALL, 0x80F52C)
        self.assertEqual(417, count)
        self.assertEqual([(209, 0x24)], requests)
        self.assertEqual((0, 0, 0, 0), control(p))

    def test_passenger_release_without_device_request_and_empty_timer(self):
        p = passenger(self.image)
        p.put(ACTOR + 2, 36)
        p.put(ACTOR + 3, 8)
        for i in PLAYER_LOCK:
            p.put(i, 1)
        requests = []
        visit(p, 1, requests=requests)
        self.assertEqual(255, p.byte(ACTOR + 52))
        self.assertEqual((1, 1, 1, 1), control(p))
        p.put(ACTOR + 52, 1)
        visit(p, 2, requests=requests)
        self.assertEqual([], requests)
        self.assertEqual((4, 0), (p.byte(ACTOR + 2), p.byte(ACTOR + 3)))
        self.assertEqual((0, 0, 0, 0), control(p))

    def test_rescue_weapon_then_armor_then_ally_to_boarding(self):
        rows = fixture("rescue")
        self.assertEqual(714, len(rows))
        first = rows[0]
        camera = {r[0]: r[4] for r in fixture("encounter-camera") if 1674 <= r[0] <= 1698}
        self.assertEqual((7203, 7251), (camera[1674], camera[1698]))
        p = level(self.image, 0)
        armor, ally = ACTOR + 64, ACTOR + 128
        p.put(0x1E4D, 7203, 2)
        p.put(0x1E50, 256, 2)
        p.put(0x1F26, 1)
        for i in (0x0BAA, 0x0BD8, 0x0C16):
            p.put(i, 48)
        actor(p, ACTOR, 0x1A, 7490 * 256, 320 * 256)
        actor(p, armor, 0x32, *first[4:6])
        visit(p, 105, armor)
        # Start just before the end of the Intro panel. The next action
        # allocates the ally. The first shot inherits its slot fraction too.
        p.put(ally + 4, 64)
        p.put(ally + 7, 240)
        p.put(WEAPON + 4, 192)
        for i, value in ((2, 26), (3, 8), (39, 125), (23, 160), (19, 6), (43, 4)):
            p.put(armor + i, value)
        p.put(armor + 26, first[6] & 65535, 2)
        p.put(armor + 28, first[7] & 65535, 2)
        # Exercise the exhausted effect case throughout the impact. The
        # carrier's later return is the one external clamp allocation.
        for i in range(31):
            p.put(SMALL + i * 32, 1)
        count = 0
        requests, launches = [], []
        for row in updates(rows):
            count += 1
            frame, clock = row[:2]
            p.put(0x00A3, 0)
            p.put(0x1F25, 0)
            # Supply the player's observed position to the ally crossing test.
            p.put(0x0BAC, row[10], 3)
            p.put(0x0BAF, row[11], 3)
            if frame in camera:
                p.put(0x1E4D, camera[frame], 2)
            if p.byte(WEAPON):
                visit(p, clock, WEAPON, 0x80D439)
                if frame in (1505, 1508, 1510, 1512):
                    self.assertEqual({1505: 0xC03A, 1508: 0xC03E, 1510: 0xC042, 1512: 0xC046}[frame],
                                     p.word(WEAPON + 32))
                if frame in (1514, 1515):
                    self.assertEqual(frame == 1515, 0x81A663 in p.trace)
                if frame == 1548:
                    self.assertIn(0x84A28B, p.trace)
                    self.assertEqual(0x0208, p.word(WEAPON + 1))
                if frame == 1565:
                    self.assertEqual(128, p.byte(ally + 59))
                    self.assertIn(0x81A6D3, p.trace)
                if frame == 1979:
                    self.assertEqual((1, 0x0608, 0), (p.byte(WEAPON), p.word(WEAPON + 1), p.byte(WEAPON + 14)))
                if frame in (1575, 1980):
                    self.assertEqual(0, p.byte(WEAPON))
                    self.assertIn(0x81A6FB, p.trace)
            if frame == 1834:
                p.put(SMALL, 0, 2)
                visit(p, clock, ACTOR, 0x889750)
                p.put(armor + 12, p.word(0), 2)
            visit(p, clock, armor, requests=requests)
            self.assertNotIn(p.pc, BOUNDARIES)
            sample = (p.byte(armor + 2), p.byte(armor + 3), *motion(p, armor),
                      p.byte(armor + 23) & 127, p.byte(armor + 19))
            self.assertEqual(row[2:10], sample, f"Armor frame {frame}")
            self.assertEqual(frame == 1547, 0x83CFE1 in p.trace)
            if frame in (1546, 1547, 1548):
                self.assertEqual({1546: 125, 1547: 237, 1548: 109}[frame], p.byte(armor + 39))
            if frame == 1547:
                self.assertEqual((46, 0, 46, 46), control(p))
                self.assertEqual(1792, p.word(armor + 54))
            if frame == 1936:
                self.assertIn(0x83D561, p.trace)
                self.assertEqual(109, p.byte(armor + 39))
                self.assertEqual(0xC1, p.byte(ally + 59))
            visit(p, clock, ally, requests=requests)
            if 0x88A744 in p.trace:
                launches.append(frame)
                self.assertEqual(ally, p.word(WEAPON + 12))
            if frame == 1674:
                self.assertEqual((7251, 7251), (p.word(0x1E5E), p.word(0x1E60)))
            self.assertEqual(row[13:17], (p.byte(ally + 2), p.byte(ally + 3), *motion(p, ally)[:2]),
                             f"Ally frame {frame}")
            if frame >= 1504:
                # Compare the slot through retirement, including retained
                # coordinates while inactive between the two requests.
                self.assertEqual(row[19:21], motion(p, WEAPON)[:2], f"Weapon frame {frame}")
            if frame >= 1834 and p.byte(SMALL):
                visit(p, clock, SMALL, 0x80F52C)
        self.assertEqual((698, [1504, 1935], [(96, 0x25)]), (count, launches, requests))
        self.assertEqual(4, p.byte(armor + 1))

    def test_exhausted_first_request_has_no_impact_acknowledgment(self):
        p = level(self.image, 0)
        for address, value in ((0x1E4D, 7203), (0x1E50, 256), (0x0BAD, 7330), (0x0BB0, 417)):
            p.put(address, value, 2)
        actor(p, ACTOR, 0x33, 7155 * 256 + 64, 431 * 256 + 240)
        for i in range(8):
            p.put(WEAPON + i * 64, 1)
        attempts = []
        for age in range(301):
            visit(p, age)
            if 0x88A744 in p.trace:
                attempts.append(age)
                self.assertNotIn(0x88A74A, p.trace)
            if age == 201:
                self.assertEqual(1, p.byte(ACTOR + 59))
                p.put(WEAPON, 0, 2)
            if age == 223:
                self.assertEqual((10, 0, 0), tuple(p.byte(ACTOR + i) for i in (2, 3, 59)))
            if age >= 224:
                self.assertIn(0x88A717, p.trace)
                self.assertEqual((10, 2, 0), tuple(p.byte(ACTOR + i) for i in (2, 3, 59)))
        self.assertEqual([201], attempts)

    def test_second_signal_precedes_the_weapon_reservation(self):
        p = passenger(self.image)
        ally = ACTOR + 64
        actor(p, ally, 0x33, 128 * 256, 112 * 256)
        visit(p, 0, ally)
        visit(p, 1, ally, 0x88A567)
        p.put(ally + 59, 64)
        p.put(ally + 15, 64)
        for i in range(8):
            p.put(WEAPON + i * 64, 1)
        visit(p, 2, ally, 0x88A567)
        self.assertLess(p.trace.index(0x88A59C), p.trace.index(0x82833E))
        self.assertNotIn(0x88A74A, p.trace)
        self.assertEqual(65, p.byte(ally + 59))
        p.put(ACTOR + 2, 28)
        p.put(ACTOR + 3, 4)
        visit(p, 3, ACTOR, 0x83D513)
        self.assertEqual((30, 0), (p.byte(ACTOR + 2), p.byte(ACTOR + 3)))
        self.assertEqual(ally, p.word(0))
        self.assertEqual(0x32, p.byte(ACTOR + 10))

    def test_ally_holds_through_zero_and_crosses_strictly_beyond_player_plus_32(self):
        p = Probe(self.image, db=0x86)
        actor(p, ACTOR, 0x33, 128 * 256, 112 * 256)
        visit(p, 0)
        visit(p, 1, ACTOR, 0x88A708)
        self.assertEqual(2, p.byte(ACTOR + 3))
        p.put(ACTOR + 59, 128)
        visit(p, 2, ACTOR, 0x88A708)
        self.assertEqual((4, 60), (p.byte(ACTOR + 3), p.byte(ACTOR + 52)))
        p.put(ACTOR + 2, 10)
        for tick in range(3, 63):
            visit(p, tick, ACTOR, 0x88A708)
            self.assertEqual(10, p.byte(ACTOR + 2))
        self.assertEqual(0, p.byte(ACTOR + 52))
        visit(p, 63, ACTOR, 0x88A708)
        self.assertEqual((2, 0, 255), tuple(p.byte(ACTOR + i) for i in (2, 3, 52)))
        p.put(0x0BAD, 100, 2)
        visit(p, 64, ACTOR, 0x88A5AC)
        self.assertEqual((132, 2), (p.word(ACTOR + 5), p.byte(ACTOR + 3)))
        visit(p, 65, ACTOR, 0x88A5AC)
        self.assertEqual((136, 4, 40, 40),
                         (p.word(ACTOR + 5), p.byte(ACTOR + 3), p.word(0x1E5E), p.word(0x1E60)))
        for tick in range(66, 126):
            visit(p, tick, ACTOR, 0x88A5AC)
        self.assertEqual((0, 0, 192), tuple(p.byte(ACTOR + i) for i in (2, 3, 59)))

    def test_weapon_impact_purges_enemy_shots_only_on_primary_eight(self):
        for primary in (4, 8):
            p = Probe(self.image, db=0x86)
            actor(p, WEAPON, 28, 128 * 256 + 7, 112 * 256 + 29)
            p.put(WEAPON + 17, 64)
            visit(p, 0, WEAPON, 0x80D439)
            p.put(WEAPON + 1, primary)
            p.put(WEAPON + 51, 120, 2)
            p.put(WEAPON + 53, 100, 2)
            for base in range(0x1428, 0x1628, 64):
                for offset in (0, 2, 14, 44):
                    p.put(base + offset, 0x8181, 2)
            visit(p, 1, WEAPON, 0x80D439)
            self.assertEqual((120 * 256 + 7, 100 * 256 + 29), motion(p, WEAPON)[:2])
            for base in range(0x1428, 0x1628, 64):
                expected = 0 if primary == 8 else 0x8181
                self.assertEqual([expected] * 3 + [0x8181], [p.word(base + i) for i in (0, 2, 14, 44)])
            self.assertEqual(1, p.byte(WEAPON + 48))
            if primary == 4:
                for clock in range(2, 45):
                    visit(p, clock, WEAPON, 0x80D439)
                    if not p.byte(WEAPON):
                        break
                self.assertEqual(0, p.byte(WEAPON))
                self.assertNotIn(0x81A6D3, p.trace)

    def test_fortress_waits_for_camera_and_window_sign_then_releases(self):
        p = self.fortress()
        requests = []
        visit(p, 1)
        self.assertIn(0x83E813, p.trace)
        self.assertEqual((2, 26, 0, 6, 127, 4), tuple(p.byte(ACTOR + i) for i in (1, 2, 3, 38, 39, 48)))
        self.assertEqual((0xCF3B, 64), (p.word(ACTOR + 32), p.word(ACTOR + 30)))
        self.assertEqual((0x0A80, 0x0A80), (p.word(0x1E5E), p.word(0x1E60)))
        self.assertEqual((30, 0, 0, 30), control(p))
        self.assertEqual(0x0866, p.word(ACTOR + 64 + 10))
        p.put(0x1E56, p.word(0x1E4D) - 1, 2)
        visit(p, 2)
        self.assertEqual((0, 26), (p.byte(ACTOR + 3), p.byte(0x1F49)))
        self.assertIn(0x849B03, p.trace)
        p.put(0x1E56, p.word(0x1E4D), 2)
        p.put(0x1F2C, 5)
        p.put(0x0C2F, 1)
        visit(p, 3)
        self.assertIn(0x83E925, p.trace)
        self.assertIn(0x83E8B8, p.trace)
        self.assertNotIn(0x849B03, p.trace)
        self.assertIn(0x8491BE, p.trace)
        self.assertEqual((2, 0, 0x85), (p.byte(ACTOR + 3), p.byte(0x1F49), p.byte(0x1F2C)))
        self.assertEqual([0x2A, 128, 80, 17, 88, 48], [p.byte(SMALL + i) for i in (10, 4, 5, 6, 7, 8)])
        self.assertEqual((0x073C, 0x043C), (p.word(ACTOR + 138), p.word(ACTOR + 202)))
        visit(p, 4, requests=requests)
        self.assertEqual([], requests)
        self.assertEqual(26, p.byte(ACTOR + 2))
        p.put(0x1F2C, 5)
        visit(p, 5, requests=requests)
        self.assertIn(0x83E939, p.trace)
        self.assertLess(p.trace.index(0x849FFE), p.trace.index(0x83E941))
        self.assertEqual([(5, 30)], requests)
        self.assertEqual((0, 0, 0), tuple(p.byte(ACTOR + i) for i in (2, 3, 48)))
        self.assertEqual((1, 1), (p.byte(0x1F7D), p.byte(0x1F81)))
        self.assertEqual((0, 0, 0, 0), control(p))

    def test_fortress_competing_actor_and_effect_reservations(self):
        for free, effects in ((0, 0), (0, 1), (1, 0), (2, 1), (3, 0)):
            with self.subTest(free=free, effects=effects):
                p = self.fortress(free=free, effects=effects)
                visit(p, 1)
                p.put(0x1E56, p.word(0x1E4D), 2)
                visit(p, 2)
                self.assertEqual([0x0866, 0x073C, 0x043C][:free] + [0] * (3 - free),
                                 [p.word(ACTOR + 64 * i + 10) for i in range(1, 4)])
                self.assertEqual(128 * effects, p.byte(0x1F2C))
                self.assertEqual(64, p.byte(0x0C11))
                visit(p, 3)
                self.assertEqual(26 if effects else 0, p.byte(ACTOR + 2))
                self.assertNotIn(0x83EF00, p.trace)

    def test_fortress_resume_and_already_resolved_states(self):
        for flag in (1, 2, 3):
            p = self.fortress(flag)
            visit(p, 1)
            self.assertEqual(flag == 1, bool(p.byte(ACTOR)))
            self.assertEqual(flag == 2, 0x88D808 in p.trace)
            self.assertEqual(0 if flag == 3 else 0x0866, p.word(ACTOR + 74))
            if flag == 1:
                p.put(0x1E56, p.word(0x1E4D), 2)
                visit(p, 2)
                self.assertEqual(2, p.byte(ACTOR + 3))
                self.assertNotIn(0x83F74A, p.trace)
                self.assertNotIn(0x83EF00, p.trace)
                visit(p, 3)
                self.assertEqual(0, p.byte(ACTOR + 2))


if __name__ == "__main__":
    unittest.main()
