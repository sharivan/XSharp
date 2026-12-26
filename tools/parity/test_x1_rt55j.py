"""X1 room $1D, RT-55J, the linked claw and the deferred capsule.

These are bounded CPU visits on the pinned image. Stage geometry and placement
come from their own directories. There is no input loop, delivery of queued
media, device simulation, interrupt or rendering. Contact and free-slot
effects that would need cartridge feedback stop at that boundary.
"""
from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
import native_placements as placements
from native_probe import M, X, Z, Probe


PLAYER = 0x0BA8
BODY = 0x0E68
WEAPON = 0x1228
CLAW = 0x1428
PIECE = 0x1628
EFFECT = 0x1928
ROOM = 0x1D08


def ignore(cpu):
    pass


def fields(cpu, actor, values, size=1):
    for off, value in values.items():
        cpu.put(actor + off, value, size)


def point(cpu, actor):
    return cpu.word(actor + 5), cpu.word(actor + 8)


def state(cpu, actor=BODY):
    return cpu.byte(actor + 1), cpu.byte(actor + 2)


def select(cpu, actor):
    # Mirror the SEP and slot selection of an ordinary dispatch.
    cpu.d = actor
    cpu.p |= M | X
    cpu.x &= 255
    cpu.y &= 255


def single(cpu, actor=BODY, *, stop=()):
    select(cpu, actor)
    cpu.run(0x80D546 if actor == BODY else 0x80D4E9, stop=stop, limit=5000)


def projectile(cpu, *, phase=0, subtype=0, damage=0):
    x, y = point(cpu, BODY)
    fields(cpu, CLAW, {0: 1, 1: phase, 10: 7, 11: subtype, 0x26: damage})
    fields(cpu, CLAW, {5: x, 8: y + 11, 12: BODY}, 2)


def weapon(cpu, dy, column):
    x, y = point(cpu, BODY)
    fields(cpu, WEAPON, {0: 1, 10: column})
    fields(cpu, WEAPON, {5: x, 8: y + dy, 32: 0xC0BC}, 2)


def effect_pool_full(cpu):
    for slot in range(EFFECT, ROOM, 32):
        cpu.put(slot, 1)


def event(cpu, *, stop=()):
    select(cpu, ROOM)
    # Observe the group-nine request, leave asset loading outside the probe.
    cpu.run(0x80F687, hooks={0x80B087: ignore}, stop=stop)


def frame(cpu, tick):
    # $80:D257 runs before $D264, $D271 and $D2AA. The actors are
    # isolated from player integration and the small-effect update loop.
    cpu.put(0xB9C, tick & 255)
    for addr in range(0xE7, 0xED):
        cpu.put(addr, 0)
    if cpu.byte(CLAW):
        single(cpu, CLAW)
    changed = False
    if cpu.byte(PIECE):
        select(cpu, PIECE)
        cpu.run(0x80D2F4, limit=8000)
        changed = 0x848011 in cpu.trace
    if cpu.byte(BODY):
        single(cpu)
    event(cpu)
    return changed


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "Set XSHARP_TEST_ROM_X1 for X1 USA")
class RT55JTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.rom = asm.load_game("X1")

    def body(self, *, phase=6, step=1, right=False, x=128, y=128, wait=60):
        cpu = Probe(self.rom, d=BODY, db=0x86)
        fields(cpu, BODY, {0: 1, 10: 9, 14: 1})
        fields(cpu, BODY, {5: x, 8: y}, 2)
        fields(cpu, PLAYER, {5: x + (32 if right else -32), 8: y}, 2)
        cpu.put(0xBCF, 16)
        # Empty synthetic terrain. Omit the player descriptor.
        cpu.put(0xB92, 0x7F0000, 3)
        cpu.put(0x7F8316, 0x6A if right else 0x2A)
        single(cpu)
        self.assertEqual((cpu.byte(BODY + 0x27), cpu.byte(BODY + 0x16)), (64, 0x16))
        fields(cpu, BODY, {1: phase, 2: step, 0x34: wait})
        return cpu

    def test_both_guard_and_body_sweeps_with_inclusive_descriptor_edges(self):
        for dy, expected in ((-40, 0), (-39, 8), (-17, 8), (-16, 4), (0, 4), (34, 4), (35, 8), (40, 0)):
            cpu = self.body()
            weapon(cpu, dy, 0)
            single(cpu)
            self.assertEqual(cpu.trace.count(0x849B03), 2)
            self.assertEqual(cpu.trace.count(0x849B43), 2)
            self.assertEqual(cpu.word(BODY + 32), 0xC701)
            self.assertEqual(cpu.byte(WEAPON + 1), expected, dy)
            self.assertEqual(cpu.byte(BODY + 0x27), 0xBF if expected == 8 else 64)
            self.assertEqual(cpu.byte(BODY + 0x3A), 30 if expected == 8 else 0)
        cpu = self.body()
        cpu.put(BODY + 0x39, 1)
        weapon(cpu, 0, 0)
        single(cpu)
        self.assertEqual(cpu.trace.count(0x849B43), 1)
        self.assertEqual((cpu.byte(BODY + 0x27), cpu.byte(BODY + 0x11)), (0xBF, 0x20))
        for i in range(30):
            single(cpu)
            self.assertEqual((cpu.byte(BODY + 0x28), cpu.byte(BODY + 0x3A)), (5, 29 - i))
            self.assertEqual(cpu.byte(BODY + 0x11), 0x2A)
        single(cpu)
        self.assertEqual(cpu.byte(BODY + 0x28), 6)

    def test_only_second_sweep_sign_drives_defeat_and_player_release(self):
        # A synthetic lethal receiver result on the guard clears HP
        # before the body sweep, which returns zero on an empty HP byte.
        for column, hp in ((27, 64), (28, 16)):
            cpu = self.body()
            cpu.put(BODY + 0x27, hp)
            weapon(cpu, 0, column)
            single(cpu)
            self.assertEqual((cpu.byte(WEAPON + 1), cpu.byte(BODY + 0x27)), (6, 0))
            self.assertEqual((state(cpu), cpu.byte(BODY + 0x37)), ((6, 1), 0))
            self.assertNotIn(0x81CC4C, cpu.trace)
        for release in (0, 1):
            cpu = self.body()
            cpu.put(BODY + 0x38, release)
            cpu.put(0xBD8, 8)
            cpu.put(0xBAA, 0x16)
            weapon(cpu, -17, 27)
            single(cpu)
            self.assertIn(0x81CC4C, cpu.trace)
            self.assertEqual((state(cpu), cpu.byte(BODY + 0x37)), ((10, 0), 1))
            self.assertEqual((cpu.byte(0xBAA), cpu.byte(0xBD8)), (8, 0) if release else (22, 8))
            self.assertEqual(cpu.byte(BODY + 0x3A), 30)

    def test_low_health_elapsed_threshold_pool_pressure_and_rng_order(self):
        for hp in (0, 15, 16, 17, 31, 32, 63):
            cpu = self.body()
            cpu.put(BODY + 0x27, hp | 128)
            due = 13 + 2 * max(0, hp - 16)
            for i in range(1, min(due, 43) + 1):
                cpu.run(0x81CF9B)
                self.assertEqual(cpu.byte(EFFECT), int(hp < 32 and i == due))
                self.assertEqual(cpu.byte(BODY + 0x35), 0 if hp >= 32 or i == due else i)
        for seed in (0x007B, 0x0081, 0x1234, 0xFFFF):
            cpu = self.body()
            cpu.put(BODY + 0x27, 16)
            cpu.put(BODY + 0x35, 12)
            cpu.put(0xBA6, seed, 2)
            cpu.run(0x81CF9B)
            first = ((seed & 255) + (3 * seed >> 8)) & 255
            hi = (3 * seed >> 8) & 255
            second = (first + (3 * (hi * 256 + first) >> 8)) & 255
            self.assertEqual(cpu.trace.count(0x849086), 2)
            self.assertEqual((cpu.word(EFFECT + 10), cpu.word(EFFECT + 0x1A)), (0x8009, BODY))
            self.assertEqual(cpu.word(EFFECT + 12), second & 128)
            self.assertEqual(point(cpu, EFFECT), (128 + (-1 if second & 128 else 1) * (second & 15),
                                                   122 - (first & 15)))
        cpu = self.body()
        effect_pool_full(cpu)
        cpu.put(BODY + 0x27, 31)
        cpu.put(BODY + 0x35, 42)
        cpu.run(0x81CF9B)
        self.assertEqual((cpu.byte(BODY + 0x35), cpu.m, cpu.ix), (0, 8, 8))
        self.assertNotIn(0x849086, cpu.trace)

    def test_lookahead_three_raw_material_checks_and_asymmetric_vertical_gate(self):
        for right in (False, True):
            for count, offset in enumerate((22, 38, 54), start=1):
                for material in (0x33, 0x34, 0x80):
                    cpu = self.body(right=right, wait=1)
                    x = 128 + (offset if right else -offset)
                    cpu.put(0x7F0001, material)
                    cpu.put(0x7E2000 + 2 * (128 + x // 16), 1, 2)
                    single(cpu)
                    blocked = material >= 0x34
                    self.assertEqual(cpu.trace.count(0x8490A0), count if blocked else 3)
                    self.assertEqual(cpu.trace.count(0x849086), int(not blocked))
                    self.assertEqual(state(cpu), (2 if blocked else 8, 0))
        for dx, dy, eligible in ((-128, 0, False), (-127, 0, True), (127, 0, True), (128, 0, False),
                                 (0, -128, False), (0, -127, True), (0, 128, True), (0, 320, True)):
            for roll in range(32):
                cpu = self.body(x=400, y=400, wait=1)
                fields(cpu, PLAYER, {5: 400 + dx, 8: 400 + dy}, 2)
                cpu.put(0xBA6, roll, 2)
                single(cpu)
                self.assertEqual(cpu.trace.count(0x849086), int(eligible))
                self.assertEqual(state(cpu), (8 if eligible and roll < 22 else 2, 0))

    def test_jump_commits_only_once_and_keeps_horizontal_rate_through_apex(self):
        for sign in (-1, 1):
            cpu = self.body(phase=2, step=0, x=400, y=400)
            cpu.put(0xBAD, 400 + sign * 80, 2)
            for visit in range(1, 65):
                single(cpu)
                self.assertEqual(cpu.word(BODY + 26), sign * 320 & 65535)
                cpu.put(0xBAD, 400 - sign * 80, 2)
                if visit < 31:
                    self.assertEqual(point(cpu, BODY), (400, 400))
                if visit == 31:
                    self.assertEqual((state(cpu), cpu.word(BODY + 28)), ((2, 4), 1512))
                if visit == 63:
                    self.assertEqual((state(cpu), cpu.word(BODY + 28)), ((4, 0), 65536 - 24))
            self.assertEqual((state(cpu), cpu.word(BODY + 28)), ((4, 2), 65536 - 48))
            self.assertEqual(cpu.word(BODY + 5) * 256 + cpu.byte(BODY + 4), 400 * 256 + sign * 34 * 320)

    def test_held_offsets_and_failed_second_request_preserve_actual_byte_order(self):
        for right in (False, True):
            for full, release in ((False, False), (True, False), (True, True)):
                cpu = self.body(phase=8, step=4, right=right)
                fields(cpu, BODY, {0x36: 128, 0x38: int(release), 0x39: 1})
                fields(cpu, PLAYER, {2: 22, 0x30: 8, 4: 73, 7: 21})
                if full:
                    for slot in range(CLAW, PIECE, 64):
                        cpu.put(slot, 1)
                for marker, dx, dy, visits in ((2, 26, -45, 7), (3, 32, -51, 11),
                                                (4, 26, -45, 3), (5, 17, 9, 2)):
                    for _ in range(visits):
                        single(cpu)
                        self.assertEqual((state(cpu), cpu.byte(BODY + 15)), ((8, 6), marker))
                        self.assertEqual(point(cpu, PLAYER), (128 + (-dx if right else dx), 128 + dy))
                        self.assertEqual((cpu.byte(0xBAC), cpu.byte(0xBAF)), (73, 21))
                        self.assertEqual(cpu.byte(BODY + 0x38), int(release))
                        self.assertFalse(any((addr & 65535) == BODY + 0x38 for addr, _ in cpu.writes))
                before = point(cpu, PLAYER)
                single(cpu)
                self.assertEqual((state(cpu), cpu.byte(BODY + 15)), ((8, 8), 0))
                self.assertEqual(cpu.byte(BODY + 0x36), int(full))
                if full:
                    self.assertIn(0x81CE8F, cpu.trace)
                    self.assertEqual(0x81CE98 in cpu.trace, not release)
                    if release:
                        self.assertEqual((point(cpu, PLAYER), state(cpu, PLAYER)), (before, (0, 8)))
                    else:
                        # Wrapped ($00 - 2) * 2 in a byte index.
                        self.assertEqual((cpu.word(0x86C70F + 252), cpu.word(0x86C717 + 252)), (0, 65535))
                        self.assertEqual((point(cpu, PLAYER), cpu.byte(0xBAA)), ((128, 127), 22))
                    single(cpu)
                    self.assertEqual((state(cpu), cpu.byte(BODY + 0x34)), ((6, 0), 60))
                    self.assertEqual(cpu.byte(0xBD8), 0 if release else 8)
                else:
                    self.assertEqual(cpu.word(CLAW + 10), 0x8007)
                    self.assertEqual((cpu.word(CLAW + 12), cpu.byte(BODY + 0x39)), (BODY, 1))
                    self.assertEqual(point(cpu, PLAYER), before)
                    single(cpu, CLAW)
                    self.assertIn(0x81AEE5, cpu.trace)
                    self.assertEqual(state(cpu, CLAW), (14, 0))
                    self.assertEqual(point(cpu, PLAYER), (164 if right else 92, 139))
                    self.assertEqual(cpu.word(CLAW + 26), 2048 if right else 65536 - 2048)
                    single(cpu, CLAW)
                    self.assertEqual(point(cpu, PLAYER), (172 if right else 84, 139))

    def test_wall_wait_player_lock_rng_and_pull_equality(self):
        for lock, seed, phase in ((8, 0, 8), (8, 1, 8), (0, 1, 8), (0, 0, 12)):
            cpu = self.body()
            projectile(cpu)
            single(cpu, CLAW)
            fields(cpu, CLAW, {1: 6, 0x37: 1, 0x38: 1})
            cpu.put(0xBA6, seed, 2)
            cpu.put(0xBD8, lock)
            single(cpu, CLAW)
            self.assertEqual(state(cpu, CLAW), (phase, 0))
            self.assertEqual(cpu.trace.count(0x849086), int(not lock))
            self.assertEqual((cpu.word(CLAW + 26), cpu.byte(CLAW + 0x37)), (0, 0))
            self.assertEqual(cpu.byte(CLAW + 0x38), 20 if phase == 12 else 0)
        for right in (False, True):
            cpu = self.body(right=right)
            sign = 1 if right else -1
            projectile(cpu)
            single(cpu, CLAW)
            fields(cpu, CLAW, {1: 12, 0x38: 20})
            anchor = cpu.word(CLAW + 0x31)
            cpu.put(CLAW + 5, anchor + 8 * sign, 2)
            for tick in range(19):
                single(cpu, CLAW)
                self.assertEqual(cpu.word(BODY + 5), 128)
            for tick, displacement in enumerate((5, 5, 8)):
                cpu.put(0xB9C, tick)
                single(cpu, CLAW)
                self.assertEqual(cpu.word(CLAW + 0x31), anchor + sign * displacement)
                self.assertEqual(cpu.word(BODY + 5), 128 + sign * displacement)
            self.assertEqual(cpu.byte(CLAW), int(right))
            self.assertEqual(cpu.byte(BODY + 0x36), int(not right))
            # The first ten effect slots are occupied by the chain.
            dust = EFFECT + 10 * 32
            self.assertEqual((cpu.word(dust + 10), point(cpu, dust)), (9, (128 + sign * 21, 160)))
            if right:
                cpu.put(0xB9C, 3)
                single(cpu, CLAW)
                self.assertTrue(cpu.byte(CLAW))
                cpu.put(0xB9C, 4)
                single(cpu, CLAW)
                self.assertEqual((cpu.byte(CLAW), cpu.byte(BODY + 0x36)), (0, 1))
                self.assertEqual(cpu.word(dust + 32 + 10), 9)

    def test_owner_death_releases_captive_and_hidden_claw_expires_after_motion(self):
        cpu = self.body()
        projectile(cpu, subtype=128)
        single(cpu, CLAW)
        cpu.put(0xBAA, 22)
        cpu.put(0xBD8, 8)
        cpu.put(BODY + 0x37, 1)
        single(cpu, CLAW)
        self.assertEqual((state(cpu, CLAW), cpu.byte(CLAW + 0x3A)), ((16, 0), 0))
        self.assertEqual((cpu.byte(0xBAA), cpu.byte(0xBD8)), (8, 0))
        x, y = point(cpu, CLAW)
        single(cpu, CLAW)
        self.assertEqual((state(cpu, CLAW), cpu.word(CLAW + 28)), ((16, 2), 960))
        self.assertEqual(cpu.word(CLAW + 5), x - 8)
        self.assertEqual(cpu.word(CLAW + 8) * 256 + cpu.byte(CLAW + 7), 256 * y - 960)
        cpu.put(CLAW + 14, 0)
        single(cpu, CLAW)
        self.assertEqual((cpu.word(CLAW), cpu.word(CLAW + 5)), (0, x - 16))
        self.assertLess(cpu.trace.index(0x8281E8), cpu.trace.index(0x8283A3))

    def test_room_pending_and_failed_requests_observe_return_stack(self):
        cpu = Probe(self.rom, d=ROOM, db=0x86)
        fields(cpu, ROOM, {0: 1, 1: 4, 4: 1, 7: 1, 10: 29})
        for slot in range(PIECE, EFFECT, 48):
            cpu.put(slot, 1)
        event(cpu)
        self.assertEqual((cpu.byte(ROOM + 1), cpu.byte(ROOM + 4), cpu.byte(ROOM + 7)), (4, 1, 1))
        for slot in range(BODY, WEAPON, 64):
            cpu.put(slot, 1)
        cpu.put(PIECE, 0)
        event(cpu)
        self.assertEqual((cpu.byte(PIECE + 10), cpu.byte(ROOM + 1)), (17, 12))
        self.assertEqual(cpu.s, 0x1FF)
        # Independent capsule request with all main slots occupied.
        fields(cpu, ROOM, {1: 8, 7: 1})
        event(cpu, stop=(0x87FC43,))
        self.assertEqual((cpu.byte(ROOM + 1), cpu.byte(ROOM + 4), cpu.byte(ROOM + 7)), (12, 6, 2))
        self.assertEqual((cpu.pc, cpu.s), (0x87FC43, 0x1FC))
        self.assertEqual((cpu.word(0x1FD), cpu.byte(0x1FF)), (0xF68A, 0x80))
        self.assertEqual(asm.decode(self.rom, cpu.pc, cpu.m, cpu.ix).mnemonic, "RTS")

    def test_room_six_pieces_real_foreground_claw_returns_and_delayed_capsule(self):
        cpu = Probe(self.rom, d=0, db=0x86)
        cpu.put(0x1F7A, 2)
        cpu.run(0x80BAD7, limit=500000)
        rows = placements.decode_directory(self.rom, placements.DIRECTORIES["X1"])[2][2]
        item, = [r for r in rows if (r.kind, r.selector) == (2, 29)]
        self.assertEqual((item.address, item.index, item.x, item.y), (0x85886D, 23, 1536, 320))
        fields(cpu, ROOM, {0: 1, 10: item.selector, 11: item.parameter})
        fields(cpu, ROOM, {5: item.x, 8: item.y}, 2)
        fields(cpu, PLAYER, {5: 1583, 8: 416}, 2)
        cpu.put(0xBCF, 16)
        cpu.put(0x1E4D, 1536, 2)
        cpu.put(0x1E50, 256, 2)
        cpu.put(0x7F8316, 0x2A)
        event(cpu)
        self.assertEqual(cpu.byte(ROOM + 1), 0)
        cpu.put(0xBAD, 1584, 2)
        settled = []
        for tick in range(1, 639):
            if tick == 363:
                # Fix the post-admission target. No player contact descriptor.
                cpu.put(0xBAD, 1664, 2)
            if frame(cpu, tick):
                settled.append((tick, point(cpu, PIECE)))
            if tick == 362:
                self.assertEqual((cpu.word(ROOM + 12), cpu.byte(ROOM + 1)), (BODY, 6))
                self.assertEqual((state(cpu), point(cpu, BODY)), ((0, 0), (1744, 224)))
            if tick == 408:
                self.assertEqual((state(cpu), point(cpu, BODY)), ((4, 4), (1744, 415)))
                self.assertEqual((cpu.byte(BODY + 7), cpu.byte(BODY + 0x2E)), (16, 0x3B))
                with self.subTest(path="second-sweep defeat"):
                    self.verify_defeat(deepcopy(cpu))
            if tick == 428:
                self.assertEqual((state(cpu), cpu.byte(BODY + 0x34)), ((6, 0), 60))
            if tick == 488:
                self.assertEqual(state(cpu), (8, 0))
            if tick == 544:
                self.assertEqual((state(cpu), cpu.word(CLAW + 10)), ((8, 4), 7))
                self.assertEqual((cpu.byte(CLAW + 0x26), point(cpu, CLAW)), (255, (1744, 426)))
                self.assertEqual(cpu.word(CLAW + 12), BODY)
            if tick == 545:
                self.assertEqual((state(cpu, CLAW), point(cpu, CLAW)), ((2, 0), (1708, 426)))
                for i in range(10):
                    link = EFFECT + 32 * i
                    self.assertEqual((cpu.word(link + 12), cpu.word(link + 26)), (CLAW, BODY))
                    self.assertEqual((cpu.byte(link + 10), cpu.byte(link + 11)), (13, i + 1))
            if tick == 551:
                self.assertEqual((cpu.word(CLAW + 5), cpu.byte(CLAW + 4)), (1675, 240))
                for armor in (0, 4):
                    with self.subTest(path="accepted capture return", armor=armor):
                        self.verify_throw(deepcopy(cpu), armor)
            if tick == 577:
                self.assertEqual((state(cpu, CLAW), point(cpu, CLAW)), ((4, 0), (1615, 426)))
                self.assertEqual((cpu.word(CLAW + 26), cpu.byte(CLAW + 0x38)), (0, 30))
            if tick == 607:
                self.assertEqual(state(cpu, CLAW), (8, 0))
        self.assertEqual((cpu.byte(CLAW), cpu.word(CLAW + 5)), (0, 1708))
        self.assertEqual((state(cpu), cpu.byte(BODY + 0x36)), ((6, 0), 1))
        self.assertEqual(settled, [(115, (1552, 432)), (169, (1552, 400)), (223, (1552, 368)),
                                   (276, (1552, 336)), (326, (1552, 304)), (375, (1552, 272))])

    def verify_defeat(self, cpu):
        cpu.put(BODY + 0x27, 1)
        weapon(cpu, -20, 0)
        frame(cpu, 409)
        self.assertEqual((state(cpu), cpu.byte(BODY + 0x37)), ((10, 0), 1))
        self.assertEqual(cpu.byte(ROOM + 1), 6)
        # A free effect record on an eligible visit reaches the device.
        free = deepcopy(cpu)
        free.put(0xB9C, 0)
        single(free, stop=(0x84A46D,))
        self.assertEqual(free.pc, 0x84A46D)
        self.assertNotIn(0x84A46D, free.trace)
        # Separately exercise natural pool failure for the 120-visit timer.
        effect_pool_full(cpu)
        for tick in range(410, 530):
            frame(cpu, tick)
            self.assertEqual(cpu.byte(BODY + 0x34), 529 - tick)
            if tick < 529:
                self.assertEqual((cpu.byte(BODY), cpu.byte(ROOM + 1)), (1, 6))
        self.assertEqual((cpu.byte(BODY), cpu.byte(ROOM + 1), cpu.byte(ROOM + 7)), (0, 8, 96))
        self.assertEqual(cpu.byte(0x1F08), 9)
        for tick in range(530, 625):
            frame(cpu, tick)
            self.assertEqual(cpu.byte(BODY), 0)
        frame(cpu, 625)
        self.assertEqual((cpu.byte(BODY), cpu.byte(BODY + 10), cpu.word(ROOM + 12)), (1, 0x4D, BODY))
        self.assertEqual(cpu.byte(ROOM + 1), 10)

    def verify_throw(self, cpu, armor):
        # Separate contract after the contact service. The actor and
        # player probes provide no emulation of the cartridge device.
        select(cpu, CLAW)
        cpu.a = 1
        cpu.p &= ~Z
        cpu.run(0x81AE31)
        self.assertEqual((cpu.byte(0xBAA), cpu.byte(0xBD8)), (0x16, 8))
        cpu.put(0x1F99, armor)
        for tick in range(552, 679):
            frame(cpu, tick)
            if tick == 569:
                self.assertEqual((cpu.byte(CLAW), cpu.byte(BODY + 0x36)), (0, 128))
                self.assertEqual((state(cpu), point(cpu, PLAYER)), ((8, 6), (1770, 370)))
            if tick == 592:
                self.assertEqual((state(cpu), cpu.word(CLAW + 10)), ((8, 8), 0x8007))
                self.assertEqual(point(cpu, PLAYER), (1761, 424))
            if tick == 593:
                self.assertEqual((state(cpu, CLAW), point(cpu, PLAYER)), ((14, 0), (1708, 426)))
            if tick == 609:
                self.assertEqual((point(cpu, CLAW), point(cpu, PLAYER)), ((1580, 426), (1580, 426)))
            if tick == 610:
                self.assertEqual((point(cpu, CLAW), point(cpu, PLAYER)), ((1576, 426), (1580, 426)))
                self.assertEqual((state(cpu, CLAW), cpu.byte(CLAW + 0x38)), ((6, 0), 30))
                self.assertEqual(cpu.byte(0xBCF) & 127, 15 if armor else 14)
                self.assertEqual((cpu.byte(0xBAA), cpu.byte(0xBCE)), (14, 2))
            if tick == 640:
                self.assertEqual(state(cpu, CLAW), (8, 0))
        self.assertEqual((cpu.byte(CLAW), state(cpu)), (0, (6, 0)))


if __name__ == "__main__":
    unittest.main()
