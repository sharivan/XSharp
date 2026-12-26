"""X2 USA Violen weapon and impact probes."""

import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game, read
from native_cx4_bridge import SynchronousMath, cpu
from native_cx4_preview import SquareRoot
from native_cx4_segments import data_rom, signed
from native_probe import C, Probe
from test_x2_bank29_violen import room, tick


BODY = 0x0D18
WEAPON = BODY + 64
SMALL = range(0x1818, 0x1D18, 32)


class RecallMath(SynchronousMath):
    """Record the two residual high bytes consumed at each command boundary."""

    def execute(self, p, pc):
        pair = (0x7F82, 0x7F85)
        if pc not in (0x0D, 0x15) or self.loaded != set(range(0x7F80, 0x7F89)) - set(pair):
            raise ValueError("Unexpected Violen command inputs")
        # Populate bridge inputs from the preserved register state. These are
        # explicitly modelled initial conditions, never extra host bus writes.
        for i, address in enumerate(pair):
            self.write(address, self.core.gpr[i] >> 16)
        super().execute(p, pc)


def xy(p, slot):
    return p.word(slot + 5), p.word(slot + 8)


def velocity(p, slot):
    return tuple(signed(p.word(slot + a), 16) for a in (0x1A, 0x1C))


def effect_pass(image, available):
    """Isolate the first wall with a chosen vacancy list and residual fractions."""
    p = Probe(image, db=6, d=WEAPON)
    p.put(0x09D6, 0x7666, 2)
    p.put(0x1E5D, 2560, 2)
    p.put(WEAPON + 5, 2655, 2)
    p.put(WEAPON + 8, 78, 2)
    p.put(WEAPON + 0x11, 0xF7)
    p.put(WEAPON + 0x2B, 2)
    for i, address in enumerate(SMALL):
        # Occupied high byte, inactive dispatch byte. Search reads both.
        p.put(address + 1, int(i not in available))
        p.put(address + 4, 1 + i)
        p.put(address + 7, 255 - i)
    p.run(0x29AD11, limit=3000)
    return p


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class X2Bank29Weapon(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")

    def probe(self, d=0, **registers):
        return Probe(self.image, db=6, d=d, **registers)

    def test_fortress_linear_and_arc_throws_from_room_entry(self):
        p, d, w = room(self.image, 9)
        self.assertEqual((d, w), (BODY, WEAPON))
        p.run(0xCE41, limit=1400)
        p.put(0x7F5E, 0)
        p.put(0xC3, 0x81)
        p.d = d
        math = RecallMath(self.image, SquareRoot())
        starts, impacts, returns, acknowledged = [], [], [], []
        with math.attach(p):
            for t in range(1, 1001):
                k = len(math.calls)
                trace = tick(p, t)
                if 0x29AD11 in trace:
                    impacts.append(t)
                    self.assertEqual((trace.count(0x29AD1C), trace.count(0x01F0C5), trace.count(0x01F0D2)),
                                     (5, 5, 5))
                    self.assertLess(trace.index(0x29AD11), trace.index(0x01F0C5))
                if 0x29A594 in trace or 0x29A604 in trace:
                    starts.append((t, p.byte(d + 2), p.byte(w + 2), p.byte(w + 0x33), velocity(p, w)))
                    self.assertLess(trace.index(0x29AC2C), trace.index(0x29AE4B))
                if 0x29AD74 in trace:
                    returns.append((t, velocity(p, w)))
                    self.assertEqual([c.pc for c in math.calls[k:]], [13, 21])
                if 0x29A5EE in trace or 0x29A662 in trace:
                    acknowledged.append(t)
                    self.assertEqual((p.byte(d + 2), p.byte(d + 3), p.byte(d + 0x38)), (0, 0, 64))
                if t in (257, 286, 287, 288):
                    self.assertEqual((p.byte(w + 3), p.byte(w + 0x33), xy(p, w)),
                                     (2 if t < 287 else 4, max(287 - t, 0),
                                      (2768, 165) if t < 288 else (2764, 162)))
                if t in (316, 349, 350):
                    self.assertEqual((p.byte(w + 0x2B), xy(p, w), p.byte(d + 0x38), p.word(0x09D6)),
                                     {316: (2, (2655, 78), 0xC0, 0x6E54),
                                      349: (4, (2783, 176), 128, 0x0C3E),
                                      350: (1, (2784, 173), 0xC0, 0xEA86)}[t])
                if t in (583, 853, 999):
                    self.assertLess(math.calls[-1].result[0], 8)
                    self.assertIn(0x29ACF4, trace)
                    self.assertNotIn(0x29A9B1, trace)
                if t in (886, 918, 919, 954, 955):
                    self.assertEqual((p.byte(w + 2), p.byte(w + 0x33), p.byte(w + 0x39),
                                      p.byte(w + 0x3A), p.byte(w + 0x3B)),
                                     {886: (10, 2, 0, 255, 2), 918: (10, 2, 0, 255, 2),
                                      919: (12, 3, 0, 1, 3), 954: (16, 1, 12, 255, 2),
                                      955: (12, 3, 12, 1, 3)}[t])
                if t == 954:
                    self.assertEqual((p.byte(w + 0x2B), xy(p, w)), (10, (2735, 31)))
                    self.assertIn(0x29AD03, trace)
                    self.assertNotIn(0x29AD0B, trace)
        self.assertEqual(starts, [(257, 10, 2, 30, (-1024, 768)), (586, 10, 2, 30, (-1024, -1024)),
                                  (856, 12, 10, 30, (0, 2048))])
        self.assertEqual(impacts, [316, 349, 350, 392, 401, 451, 464, 502, 512, 549, 552,
                                   619, 645, 672, 679, 706, 730, 737, 774, 780, 785, 802, 815, 845, 849,
                                   918, 945, 954, 960, 968, 974])
        self.assertEqual(returns, [(553, (-133, -1015)), (850, (-1024, -320)), (975, (-81, -1024))])
        self.assertEqual(acknowledged, [584, 854, 1000])
        self.assertEqual(p.word(0x09D6), 0x1339)

    def test_recall_distance_cutoff_and_residual_high_bytes(self):
        sources = [SquareRoot()]
        if os.environ.get("XSHARP_TEST_CX4"):
            sources.append(data_rom(os.environ["XSHARP_TEST_CX4"]))
        for source in sources:
            for dx, dy, speed, result, length in (
                    (-16, 122, (-133, -1015), (99, 103), 123),
                    (80, -35, (941, 411), (103, 98), 87),
                    (8, 0, (1024, 0), (104, 100), 8),
                    (7, 0, (1024, 0), (100, 100), 7),
                    (4, -6, (585, 877), (100, 100), 7),
                    (0, 0, (-1, 1), (100, 100), 0)):
                for u, v in ((0, 0), (255, 255), (0x12, 0x85)):
                    with self.subTest(dx=dx, dy=dy, u=u, v=v):
                        p = cpu("X2", self.image, WEAPON)
                        p.put(WEAPON + 12, BODY, 2)
                        for offset, delta in ((5, dx), (8, dy)):
                            p.put(WEAPON + offset, 100, 2)
                            p.put(BODY + offset, 100 + delta, 2)
                        math = RecallMath(self.image, source)
                        math.core.gpr[:2] = [u << 16, v << 16]
                        with math.attach(p):
                            p.run(0x29A9A0, limit=3000)
                            self.assertEqual([c.pc for c in math.calls], [13, 21])
                            first, second = math.calls
                            self.assertEqual(first.args, (u << 16 | (dx & 65535), v << 16 | (dy & 65535), 1024))
                            self.assertEqual(second.args, tuple((n & 0xFF0000) | (delta & 65535)
                                                                for n, delta in zip(first.result, (dx, dy))))
                            self.assertEqual((second.result[0], xy(p, WEAPON), velocity(p, WEAPON)),
                                             (length, result, speed))
                            self.assertEqual(p.byte(BODY + 0x38), 64 if length < 8 else 0)
                            self.assertEqual(0x29A9B1 in p.trace, length >= 8)
                            self.assertFalse({a & 65535 for a, _ in p.writes} & {0x7F82, 0x7F85})
                            # Distance command alone with independent high bytes.
                            p.put(WEAPON + 5, 100, 2)
                            p.put(WEAPON + 8, 100, 2)
                            math.core.gpr[:2] = [v << 16, u << 16]
                            p.run(0x29AD92)
                            self.assertEqual((math.calls[-1].pc, math.calls[-1].result[0], bool(p.p & C)),
                                             (21, length, length >= 8))

    def test_particles_use_both_coordinate_flags_and_first_available_slots(self):
        for flags in range(16):
            p = self.probe(WEAPON)
            p.put(WEAPON + 5, 0xFFF8, 2)
            p.put(WEAPON + 8, 7, 2)
            p.put(WEAPON + 0x11, 0x17)
            p.put(WEAPON + 0x2B, flags)
            p.run(0x29AD11)
            x = 0xFFF8 + (32 if flags & 1 else -32 if flags & 2 else 0)
            y = 7 + (32 if flags & 4 else -32 if flags & 8 else 0)
            self.assertEqual((p.m, p.ix), (8, 8))
            for slot in SMALL[:5]:
                self.assertEqual((p.word(slot), p.word(slot + 10), p.byte(slot + 0x11)), (1, 0x9D37, 0x1B))
                self.assertEqual(xy(p, slot), (x & 65535, y & 65535))
            self.assertEqual(p.word(SMALL[5]), 0)

    def test_particle_capacity_and_random_consumption_belong_to_distinct_passes(self):
        expected = ((-640, 1408), (384, 768), (512, 1152), (256, 1024), (384, 1408))
        for vacancies, final in (([], 0x7666), ([2, 38], 0x8A01), ([0, 2, 5, 23, 24, 28], 0x6E54)):
            p = effect_pass(self.image, vacancies)
            admitted = vacancies[:5]
            self.assertEqual((p.trace.count(0x29AD16), p.trace.count(0x29AD1C), p.word(0x09D6)),
                             (min(len(vacancies) + 1, 5), len(admitted), 0x7666))
            self.assertEqual([i for i, slot in enumerate(SMALL) if p.byte(slot)], admitted)
            for i in admitted:
                slot = SMALL[i]
                self.assertEqual((p.word(slot + 10), xy(p, slot)), (0x9D37, (2623, 78)))
            p.run(0x00D008, limit=5000)
            self.assertEqual((p.trace.count(0x08CB42), p.word(0x09D6)), (2 * len(admitted), final))
            for n, i in enumerate(admitted):
                slot = SMALL[i]
                self.assertEqual((p.byte(slot + 4), p.byte(slot + 7)), (1 + i, 255 - i))
                self.assertEqual((p.byte(slot + 1), p.byte(slot + 11), p.byte(slot + 0x11),
                                  p.byte(slot + 0x16), p.byte(slot + 0x1E)), (1, 32 * (i % 2), 0xFB, 0x72, 48))
                self.assertEqual(velocity(p, slot), expected[n])

    def test_linear_initial_sides_and_vertical_random_magnitudes(self):
        for facing in (0, 64):
            for player_y in (99, 100, 101):
                for seed in (0, 0x56, 0xAB, 0x100):
                    p = self.probe(WEAPON)
                    p.put(0x09D6, seed, 2)
                    p.put(0x09E0, player_y, 2)
                    p.put(WEAPON + 8, 100, 2)
                    p.put(WEAPON + 0x11, facing)
                    p.put(WEAPON + 0x16, 0x72)
                    p.run(0x29A904)
                    vx = 1024 if facing else -1024
                    vy = (1 + ((seed + ((seed * 3) >> 8)) & 3)) * (256 if player_y < 100 else -256)
                    self.assertEqual((p.byte(WEAPON + 3), p.byte(WEAPON + 0x33), velocity(p, WEAPON)),
                                     (2, 1, (vx, vy)))
                    self.assertEqual(p.trace.count(0x08CB42), 1)
                    p.run(0x29A904)
                    self.assertEqual((p.byte(WEAPON + 3), xy(p, WEAPON)), (4, (0, 100)))
                    p.put(WEAPON + 3, 0)
                    p.run(0x29A986)
                    self.assertEqual((p.byte(WEAPON + 3), velocity(p, WEAPON)[0]), (1, -vx))

    def test_arc_sector_exhaustion_and_stepping_in_both_directions(self):
        p = self.probe(WEAPON)
        p.put(WEAPON + 0x16, 0x72)
        for sector in range(32):
            p.put(WEAPON + 0x39, sector)
            p.run(0x29ADE5)
            expected = tuple(int.from_bytes(read(self.image, 0x06F324 + 4 * sector + off, 2),
                                            "little", signed=True) * 4 for off in (0, 2))
            self.assertEqual(velocity(p, WEAPON), expected)
            self.assertEqual((p.m, p.ix, p.x), (8, 8, 4 * sector))
        for facing, delta in ((0, -1), (64, 1)):
            p.put(WEAPON + 0x11, facing)
            p.run(0x29A9DD)
            self.assertEqual((p.byte(WEAPON + 0x3A), velocity(p, WEAPON)), (delta & 255, (0, 2048)))
            for index in range(1, 18):
                p.put(WEAPON + 0x33, 1)
                p.put(WEAPON + 0x3B, 2)
                p.run(0x29AA04, stop={0x29AA1C})
                self.assertEqual(p.byte(WEAPON + 0x39), min(index, 16) * delta & 31)
                self.assertEqual(0x29ADE5 in p.trace, index <= 16)
            self.assertEqual(velocity(p, WEAPON), (0, -2048))
            p.put(WEAPON + 3, 0)
            p.run(0x29AA56)
            self.assertEqual((p.byte(WEAPON + 0x3A), p.byte(WEAPON + 0x33), p.byte(WEAPON + 0x3B)),
                             (-delta & 255, 3, 3))

    def test_combined_contact_double_linear_and_single_arc_impact(self):
        for entry, linear in ((0x29A958, True), (0x29AA2C, False)):
            for space in (0, 7, 10):
                p = self.probe(WEAPON)
                p.put(WEAPON + 12, BODY, 2)
                p.put(WEAPON + 0x2B, 5)
                p.put(WEAPON + 0x39, 31)
                p.put(WEAPON + 0x1C, 768, 2)
                p.put(BODY + 0x38, 0x83)
                for slot in SMALL[space:]:
                    p.put(slot + 1, 1)
                p.run(entry, limit=6000)
                self.assertEqual([pc for pc in p.trace if pc in (0x29AD03, 0x29AD0B)],
                                 [0x29AD0B, 0x29AD03] if linear else [0x29AD03])
                self.assertEqual((p.byte(0x1E88), p.byte(0x1E89), p.byte(0x1E8A)),
                                 (3, 30, 30) if linear else (1, 30, 0))
                count = min(space, 10 if linear else 5)
                self.assertEqual((p.trace.count(0x29AD1C), p.trace.count(0x00851E), p.byte(BODY + 0x38)),
                                 (count, 2 if linear else 1, 0xC3))
                self.assertEqual((velocity(p, WEAPON)[1], p.byte(WEAPON + 0x39)),
                                 (-768, 31) if linear else (768, 14))

    def test_detached_victory_weapon_draws_only_on_odd_ticks(self):
        for clock in (0, 1, 254, 255):
            p = self.probe(WEAPON)
            p.put(0x09CC, clock)
            p.put(WEAPON + 5, 100, 2)
            p.put(WEAPON + 8, 100, 2)
            p.put(WEAPON + 0x1A, 512, 2)
            p.put(WEAPON + 0x1C, 1280, 2)
            p.put(WEAPON + 0x1E, 64, 2)
            p.run(0x29AA97)
            self.assertEqual((xy(p, WEAPON), velocity(p, WEAPON)), ((102, 95), (512, 1216)))
            self.assertEqual(0x00D859 in p.trace, bool(clock & 1))

    def test_ceiling_branch_caps_after_motion_then_waits_for_the_marker(self):
        p, d, _ = room(self.image, 9)
        # A controlled ceiling contact on the last jump phase with an odd decision.
        p.put(d + 1, 2)
        p.put(d + 2, 2)
        p.put(d + 3, 4)
        p.put(d + 0x27, 0xA0)
        p.put(d + 0x2B, 8)
        p.put(d + 0x1C, 0x0321, 2)
        p.put(d + 8, 41, 2)
        p.put(0x09D6, 1, 2)
        for t in range(55):
            p.d = d
            p.run(0xD211, limit=5000)
            self.assertEqual((p.byte(d + 2), p.byte(d + 3)),
                             (4 if t < 54 else 0, 0 if t in (0, 54) else 2 if t < 35 else 4))
            self.assertEqual(velocity(p, d)[1], 801 if t == 0 else max(-64 * t, -1280))
            self.assertEqual(0x29A4E1 in p.trace, 20 <= t <= 34)
            self.assertEqual(bool(p.byte(d + 0x2B) & 4), t >= 34)
            self.assertEqual(p.byte(0x1E8A), 30 if t >= 35 else 0)
            if t in (20, 21, 34):
                self.assertEqual(p.word(d + 8), {20: 93, 21: 98, 34: 165}[t])
            if t in (52, 53):
                self.assertEqual(p.byte(d + 0x0F), 128 if t == 53 else 0)
