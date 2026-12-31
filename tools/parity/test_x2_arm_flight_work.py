"""X2 USA $08:9428 and both weapon dispatchers on the stored airborne shot.

Observe only admitted calls. The constant test viewport keeps the orbits
in range while the player and both pools run unassisted. There is no NMI.
"""

from hashlib import sha256
import os
from pathlib import Path
import struct
import unittest

from annotated_routines import load_game
from native_probe import M, X
from test_x2_airborne_buster_work import PLAYER, cost, dispatch, player
from test_x2_bank08_charge_switch import empty_queues


WEAPON, EFFECT = 0x10D8, 0x0B48
FIXTURE = Path(__file__).resolve().parents[2] / "XSharp.Tests/Fixtures/Armor/x2-airborne-volley.csv"


def start(image, *, left=False):
    p = player(image, script=0xA3C8, ticks=2, charge=0, vx=-885 if left else 885,
               vy=1363, x=177660, y=213012, facing=0 if left else 64,
               buttons=0xC200 if left else 0xC100)
    p.put(PLAYER + 0x31, 0x9609, 2)
    p.put(0x1E5D, 576, 2)
    p.put(0x1E60, 705, 2)
    for base, count, stride in ((WEAPON, 9, 64), (EFFECT, 12, 32)):
        for i in range(count):
            p.put(base + i * stride + 4, 128 + 2 * i)
            p.put(base + i * stride + 7, 64 + i)
    return p


def flight(p):
    p.d = 0
    p.p |= M | X
    p.trace.clear()
    for i in range(6):
        p.put(0xE8 + i, 0)
    # Keep the player's transfers in $0500 and append the projectiles.
    p.run(0xCEAB, stop={0xCECA}, limit=10000)
    assert p.pc == 0xCECA
    active = None
    charges = []
    for (item, direct, carry), pc, following in zip(p.trace.operations, p.trace, p.trace[1:] + [0]):
        if pc in (0xF9DB, 0xFA19):
            assert active is None
            active = 0
        if active is not None:
            active += cost(item, direct, carry, following)
            if pc in (0xF9DF, 0xFA1D):
                charges.append(active)
                active = None
    assert active is None
    return charges


def visits(p, count=14):
    for i in range(count):
        p.put(0x09CC, 82 + i)
        clocks = dispatch(p)
        before = (p.byte(PLAYER + 0x35), p.byte(PLAYER + 0x7D), p.byte(0x1F38))
        costs = flight(p)
        yield i, clocks, before, costs


def slots(p, start, stride, count):
    return [start + j * stride for j in range(count) if p.byte(start + j * stride)]


def samples(image):
    yield "side,visit,address,cost,x256,y256,vx,vy,variant,link,selector,remaining,frame,flags,queue,index"
    for side in (1, -1):
        p = start(image, left=side < 0)
        for visit, _, _, charges in visits(p, 17):
            order = {p.word(0x700 + q * 64 + k * 2): (q, k)
                     for q in range(6) for k in range(p.byte(0xE8 + q))}
            active = slots(p, WEAPON, 64, 9) + slots(p, EFFECT, 32, 12)
            for a, clocks in zip(active, charges, strict=True):
                x = p.word(a + 5) * 256 + p.byte(a + 4)
                y = p.word(a + 8) * 256 + p.byte(a + 7)
                # $0B48 uses +1A for a ring address, never for velocity.
                vx, vy = (p.word(a + 26), p.word(a + 28)) if a >= WEAPON else (0, 0)
                row = (side, visit, a, clocks, x, y, vx, vy, p.byte(a + 11), p.word(a + 12),
                       p.byte(a + 18), p.byte(a + 19), p.byte(a + 23), p.byte(a + 17),
                       *order.get(a, (-1, -1)))
                yield ",".join(map(str, row))


def drain(image, left, vertical):
    """Follow both pools through the last $C402. No player writes after setup."""
    p = start(image, left=left)
    p.put(PLAYER + 0x50, 255)
    for visit, _, _, _ in visits(p, 32):
        if visit >= 7:
            p.put(0x1E5D, p.word(WEAPON + 5) - 128, 2)
    if vertical:
        p.put(0x1E60, p.word(WEAPON + 8) + 17, 2)
    else:
        p.put(0x1E5D, p.word(WEAPON + 5) + (38 if left else -279), 2)

    receipt = sha256()
    for i in range(72):
        # Read owners first so a release still accounts for the handler.
        actors = slots(p, WEAPON, 64, 9) + slots(p, EFFECT, 32, 12)
        if not actors:
            return i, receipt.hexdigest().upper()
        empty_queues(p)
        charges = flight(p)
        order = {p.word(0x700 + q * 64 + k * 2): (q, k)
                 for q in range(6) for k in range(p.byte(0xE8 + q))}
        mask = sum(1 << ((a - WEAPON) // 64) for a in slots(p, WEAPON, 64, 9))
        receipt.update(struct.pack('<5i', i, mask, p.byte(PLAYER + 0x35), p.byte(PLAYER + 0x7D), len(actors)))
        for a, cycles in zip(actors, charges, strict=True):
            receipt.update(struct.pack('<5i', a, cycles, int(bool(p.byte(a))), *order.get(a, (-1, -1))))
            if not p.byte(a):
                continue
            x = p.word(a + 5) * 256 + p.byte(a + 4)
            y = p.word(a + 8) * 256 + p.byte(a + 7)
            vx, vy = (p.word(a + 26), p.word(a + 28)) if a >= WEAPON else (0, 0)
            receipt.update(struct.pack('<10i', x, y, vx, vy, p.byte(a + 11), p.word(a + 12),
                                       p.byte(a + 18), p.byte(a + 19), p.byte(a + 23), p.byte(a + 17)))
    raise AssertionError("Satellite failed to drain")


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Requires the X2 USA image")
class ArmFlight(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")

    def test_followers_read_integers_and_priorities_from_each_satellite_history(self):
        self.assertEqual(FIXTURE.read_text(encoding="ascii").splitlines(), list(samples(self.image)))

    def test_player_to_weapon_handoff_and_queue_order(self):
        p = start(self.image)
        results = []
        for i, clocks, before, costs in visits(p):
            a = p.byte(PLAYER + 0x35)
            charged = p.byte(PLAYER + 0x7D)
            if i < 7:
                self.assertEqual((a, charged, costs), (0, 0, []))
                continue
            self.assertEqual((1, 0) if i == 7 else (3, 3), before[:2])
            self.assertEqual((a, charged, p.byte(PLAYER + 0x57)), (3, 3, 8))
            if i == 7:
                self.assertEqual((0x2AC1E2, 3), (p.trace[p.trace.index(0xF9DB) + 1], p.trace.count(0x2AC1E2)))
                self.assertEqual(2, p.trace.count(0x2AC4DF))
                self.assertEqual(6, p.trace.count(0x018539))
                self.assertEqual(0x9C58, p.word(WEAPON + 0x31))
                self.assertEqual([0x6300, 0x6400, 0x6340, 0x6440], [p.word(0x501 + 8*j) for j in range(4)])
                self.assertEqual([0x8BC0, 0x8C40, 0x8AC0, 0x8B40], [p.word(0x505 + 8*j) for j in range(4)])
            results.append((clocks, p.trace.clocks() - 62, p.byte(0x1F38) - before[2], p.byte(0xEA)))
        self.assertEqual(results, [(21204, 79868, 16, 1), (16548, 26404, 0, 1),
                                   (12936, 30888, 8, 2), (12936, 31984, 8, 3),
                                   (12936, 29692, 0, 4), (12936, 33080, 8, 4),
                                   (12936, 33188, 8, 4)])

    def test_three_core_clock_edges_after_an_airborne_launch(self):
        for sign, origin, costs in ((1, 218240, (6534, 3070, 6458)), (-1, 137088, (6628, 3132, 6520))):
            p = start(self.image, left=sign < 0)
            p.put(PLAYER + 0x50, 255)
            for visit, _, _, handlers in visits(p, 34):
                if visit < 7:
                    continue
                x = p.word(WEAPON + 5) * 256 + p.byte(WEAPON + 4)
                p.put(0x1E5D, (x >> 8) - 128, 2)
                if visit < 31:
                    continue
                self.assertEqual(origin + (visit - 31) * sign * 2112, x)
                self.assertEqual(sign * 2048 & 65535, p.word(WEAPON + 26))
                self.assertEqual(costs[visit-31], handlers[0])
                self.assertEqual(3, p.byte(PLAYER + 0x7D))

    def test_core_moves_before_the_asymmetric_velocity_limit(self):
        for sign in (1, -1):
            for magnitude in (1983, 1984, 1985, 2048):
                p = start(self.image, left=sign < 0)
                for _ in visits(p, 12):
                    pass
                p.put(WEAPON + 26, sign * magnitude & 65535, 2)
                p.put(WEAPON + 19, 2)
                origin = p.word(WEAPON + 5) * 256 + p.byte(WEAPON + 4)
                empty_queues(p)
                clocks = flight(p)[0]
                moved = magnitude + 64
                if sign > 0:
                    self.assertEqual(3070 if moved > 2048 else 3038, clocks)
                    self.assertEqual(moved > 2048, 0x2AC2B8 in p.trace)
                else:
                    self.assertEqual(3132 if moved >= 2048 else 3078, clocks)
                    self.assertEqual(moved >= 2048, 0x2AC2A7 in p.trace)
                self.assertEqual(origin + sign * moved, p.word(WEAPON + 5) * 256 + p.byte(WEAPON + 4))
                self.assertEqual(sign * min(2048, moved) & 65535, p.word(WEAPON + 26))

    def test_word_occupancy_truncates_only_the_remaining_allocations(self):
        for weapons, effects, costs, trails in (
                (2, 0, [9618, 21192, 25796], 6),
                (0x1FC, 0, [9840, 21192], 3),
                (0x1FE, 0, [8806], 0),
                (0, 3, [9270, 22236, 26840], 6),
                (0, 0xFFC, [9270, 22368, 23680], 2),
                (0, 0xFFF, [9270, 20642, 23680], 0),
                (0, 0xAAA, [9270, 21714, 27884], 6)):
            with self.subTest(weapons=weapons, effects=effects):
                p = start(self.image)
                for i in range(9):
                    if weapons & 1 << i:
                        p.put(WEAPON + 64 * i + 1, 2)
                for i in range(12):
                    if effects & 1 << i:
                        p.put(EFFECT + 32 * i + 1, 2)
                current = list(visits(p, 8))[-1]
                self.assertEqual(costs + [2682] * trails, current[-1])
                self.assertEqual(len(costs), p.byte(PLAYER + 0x35))
                self.assertEqual(len(costs), p.byte(PLAYER + 0x7D))

    def test_hit_and_reflection_release_one_reader_per_following_slot_visit(self):
        for routine in (8, 4):
            p = start(self.image)
            list(visits(p, 13))
            child = WEAPON + 64
            self.assertEqual(p.byte(child + 0x3D), 40)
            p.put(child + 1, routine)
            for age in range(6):
                empty_queues(p)
                flight(p)
                self.assertEqual(p.byte(child + 1), 10)
                self.assertEqual(p.byte(child + 0x3D),
                                 40 + 8 * ((routine == 4) + max(0, age - 1)))
                self.assertEqual(slots(p, EFFECT, 32, 6), [
                    EFFECT + i * 32 for i in range(6) if i >= 3 or age < 5 - i])

    def test_camera_exit_keeps_satellite_occupancy_until_its_own_deadline(self):
        for left, vertical, length, digest in (
            (False, False, 37, "B88A7C799CDD6D78739FC54FA905F8C7A5D1DCEAD3F58DB8D65871C59252AC67"),
            (False, True, 56, "D1D0B5DB8E1C7BE1F8491E3C81DEBEBF3055CD140F7569761D96DFB29BF1B9B6"),
            (True, False, 36, "69EA8AD18E191F4E40984FB6D6976B43FBB160FC29AB819EE88FAC3796186749"),
            (True, True, 53, "6B644307E7E27E6731134E0E2BE2BCF65FF2F937FF1F40744FFA935A14BF2498"),
        ):
            with self.subTest(left=left, vertical=vertical):
                self.assertEqual(drain(self.image, left, vertical), (length, digest))

    def test_the_count_at_7d_controls_the_early_return_at_bbd9(self):
        for charged, active in ((0, 1), (0, 3), (1, 1), (2, 2), (3, 3)):
            p = player(self.image, script=0xA3D4, ticks=1, charge=8, active=active)
            p.put(PLAYER + 0x31, 0x9609, 2)
            p.put(PLAYER + 0xA5, 8)
            p.put(PLAYER + 0x8F, 0)
            p.put(PLAYER + 0x7D, charged)
            self.assertEqual(dispatch(p), 16548 if charged else 17014)
            self.assertEqual(p.byte(PLAYER + 0x57), 8 if charged else 9)
            self.assertEqual(0x08BC26 in p.trace, not charged)
