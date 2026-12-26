"""X1 actor state transitions at the remaining bank $81 branches.

Synthetic WRAM and caller contexts run on the read-only, revision-checked
image. Presentation, requests for audiovisual work and device-specific
contact paths stop at their CPU boundaries.
"""
import math
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
import native_layouts as layouts
import native_placements as placements
from native_probe import C, M, V, X, Z, Probe


P = 0xBA8
B = 0xE68
W = 0x1228
SHOT = 0x1428
PRESENT = 0x8280B4


def ignore(cpu):
    pass


def position(cpu, actor):
    return tuple(cpu.word(actor + off + 1) * 256 + cpu.byte(actor + off) for off in (4, 7))


def put_fields(cpu, actor, fields, width=1):
    for offset, value in fields.items():
        cpu.put(actor + offset, value, width)


def state(cpu, actor=B):
    return tuple(cpu.byte(actor + n) for n in (1, 2, 3))


def octopus(image, column=None, recovery=0, extended=0):
    cpu = Probe(image, d=B, db=0x86)
    # Standing volley in its final wait. The attack executes before the sweep.
    put_fields(cpu, B, {0: 1, 1: 4, 2: 6, 3: 4, 10: 7, 12: 3, 14: 0x81, 0x11: 14,
                        0x16: 0x76, 0x26: 4, 0x27: 32, 0x2F: 255, 0x33: 14, 0x34: 30,
                        0x3A: extended, 0x3C: recovery})
    put_fields(cpu, B, {5: 128, 8: 112, 32: 0xC611 if extended else 0xC607}, 2)
    cpu.run(0x81CA35)
    cpu.put(0xBCF, 16)
    if column is not None:
        put_fields(cpu, W, {0: 1, 5: 128, 8: 112, 10: column})
        cpu.put(W + 32, 0xBFAE, 2)
    return cpu


def octopus_step(cpu, palette=ignore):
    cpu.run(0x81C429, stop=(PRESENT,), hooks={0x828000: palette}, limit=3000)


def captured_player(image, hp=32):
    cpu = octopus(image, extended=1)
    put_fields(cpu, B, {2: 2, 3: 4, 0x39: 1, 0x27: 25})
    put_fields(cpu, P, {4: 17, 5: 128, 7: 233, 8: 112, 0x27: hp})
    cpu.put(P + 32, 0xA552, 2)
    cpu.run(0x81C766)
    return cpu


def hold_step(cpu, press=0, palette=ignore):
    # Execute the player's action separately. The vortex child is absent.
    cpu.d = P
    cpu.run(0x81829C)
    cpu.d = B
    cpu.put(0xBE2, press, 2)
    octopus_step(cpu, palette)


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "Set XSHARP_TEST_ROM_X1 for the X1 USA cases")
class Bank81Actors(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.rom = asm.load_game("X1")

    def test_octopus_resistance_priority_and_defeat_across_all_weapon_columns(self):
        for row, recovery, extended in ((12, 0, 0), (5, 3, 0), (0, 0, 1), (0, 3, 1)):
            for column in range(30):
                with self.subTest(row=row, recovery=recovery, column=column):
                    cpu = octopus(self.rom, column, recovery, extended)
                    cpu.put(0xBD8, 8)
                    cpu.put(0x1F0C, 4)
                    octopus_step(cpu)
                    self.assertIn(0x81C54D, cpu.trace)
                    self.assertEqual(cpu.byte(B + 0x28), row)
                    # LaunchOctopusControl.WeaponDamage for 32 initial HP.
                    if column == 27:
                        loss = 32
                    elif extended:
                        loss = 16 if column == 28 else 0
                    elif recovery:
                        loss = 0
                    elif column in (1, 5, 6, 16, 17, 19, 20, 21, 22, 23):
                        loss = 2
                    else:
                        loss = {2: 3, 3: 3, 4: 32, 9: 3, 18: 4}.get(column, 1)
                    self.assertEqual(cpu.byte(B + 0x27), 0x80 | (32 - loss))
                    self.assertEqual(cpu.byte(W + 1) == 4, extended and column not in (27, 28))
                    if loss == 32:
                        self.assertEqual(state(cpu), (6, 0, 0))
                        self.assertEqual((cpu.byte(0xBD8), cpu.byte(0x1F0C)), (9, 5))
                        self.assertNotIn(0x849B03, cpu.trace)
                        self.assertEqual(cpu.byte(B + 0x3C), recovery)
                    else:
                        interrupted = loss and not recovery
                        self.assertEqual(state(cpu), (4, 8 if interrupted else 6, 4))
                        self.assertEqual(cpu.byte(B + 0x3C), 59 if interrupted else max(0, recovery - 1))
                        self.assertIn(0x849B03, cpu.trace)
                    self.assertEqual((cpu.pc, cpu.m, cpu.ix, cpu.d, cpu.db), (PRESENT, 8, 8, B, 0x86))

    def test_octopus_resume_snapshot_and_third_cutter_with_partial_or_full_pool(self):
        for column, cuts, free in ((13, 3, 4), (22, 2, 4), (12, 1, 4), (13, 1, 4), (22, 1, 2), (13, 1, 0)):
            with self.subTest(column=column, cuts=cuts, free=free):
                cpu = octopus(self.rom, column)
                cpu.put(B + 12, cuts)
                for addr in range(0x1928 + 32 * free, 0x1D08, 32):
                    cpu.put(addr, 1)
                octopus_step(cpu)
                lost = cuts == 1 and column in (13, 22)
                self.assertEqual(cpu.byte(B + 12), cuts - (column in (13, 22)))
                self.assertEqual((cpu.byte(B + 0x36), cpu.byte(B + 0x3D)), (int(lost), 10 if lost else 6))
                self.assertEqual(cpu.trace.count(0x8282D3), min(4, free + 1) if lost else 0)
                for i in range(free):
                    addr = 0x1928 + 32 * i
                    if lost:
                        self.assertEqual((cpu.byte(addr + 10), cpu.byte(addr + 11)), (7, 3 - i))
                        self.assertEqual(position(cpu, addr), (128 * 256, 112 * 256))
                    else:
                        self.assertFalse(cpu.byte(addr))
                saved = tuple(cpu.byte(B + n) for n in (0x2C, 0x10, 0x3E, 0x31, 0x32))
                for visit in range(2, 18):
                    octopus_step(cpu)
                    self.assertEqual(cpu.byte(B + 0x3C), 60 - visit)
                    self.assertEqual(cpu.byte(B + 0x11) & 14, 0 if visit % 4 == 0 else 14)
                    if visit < 17:
                        self.assertEqual(cpu.byte(B + 2), 8)
                self.assertEqual(state(cpu), (4, 10, 0) if lost else (4, 6, 4))
                self.assertEqual(tuple(cpu.byte(B + n) for n in (0x17, 0x0F, 0x13, 0x14, 0x15)), saved)
                self.assertEqual(cpu.byte(B + 0x34), 29)
                self.assertNotIn(0x81C997, cpu.trace)
                if lost:
                    cpu.run(0x81C429, stop=(0x8491BE,))
                    self.assertEqual((cpu.pc, cpu.byte(B + 3)), (0x8491BE, 1))
                    self.assertEqual((cpu.word(B + 28), cpu.byte(B + 30)), (0xFFD4, 44))

    def test_octopus_capture_holds_player_fractions_and_releases_after_fifteen_drains(self):
        cpu = captured_player(self.rom)
        self.assertEqual((state(cpu), state(cpu, P)[1:]), ((4, 2, 6), (0x16, 0)))
        self.assertEqual((cpu.word(B + 0x34), cpu.byte(B + 0x3B)), (481, 32))
        requests = []
        for visit in range(1, 482):
            hold_step(cpu, palette=lambda c: requests.append((c.x, c.y)))
            self.assertEqual(position(cpu, P), (32785, 37097))
            self.assertEqual(cpu.word(B + 0x34), 481 - visit)
            self.assertEqual(cpu.byte(0xBCF) & 127, 32 - visit // 32)
            self.assertEqual(cpu.byte(B + 0x27) & 127, min(32, 25 + visit // 32))
            if visit <= 480:
                self.assertEqual(cpu.byte(B + 0x3B), 32 - visit % 32)
                self.assertEqual(state(cpu, P)[1:], (0x16, int(visit % 32 != 0)))
                self.assertNotIn(0x849B03, cpu.trace)
        self.assertEqual((state(cpu), state(cpu, P)[1:]), ((4, 2, 8), (8, 0)))
        self.assertEqual((cpu.byte(B + 0x3B), cpu.byte(0xBD8)), (0, 0))
        self.assertEqual((cpu.word(B + 8), cpu.word(B + 28)), (104, 512))
        self.assertIn(0x849B03, cpu.trace)
        self.assertEqual(requests[-1], (64, 318))
        self.assertEqual(set(requests), {(64, y) for y in (318, 320, 322)})

    def test_octopus_press_mask_word_wrap_and_expiry_precedence(self):
        for press in [0, 0xFFFF] + [1 << i for i in range(16)]:
            cpu = captured_player(self.rom)
            hold_step(cpu, press)
            self.assertEqual(cpu.word(B + 0x34), 464 if press & 0xEFFF else 480)
            self.assertIn(0x81C7DA, cpu.trace)
            self.assertEqual(0x81C7CD in cpu.trace, bool(press & 0xEFFF))
        cpu = captured_player(self.rom)
        for visit in range(33):
            hold_step(cpu, (0x80 if visit & 1 else 0x8000) if visit < 27 else 0)
        self.assertEqual(cpu.word(B + 0x34), 16)
        hold_step(cpu, 0x80)
        self.assertEqual((cpu.word(B + 0x34), cpu.byte(B + 3)), (0xFFFF, 6))
        for timer, press in ((15, 0x80), (17, 0x80), (1, 0)):
            cpu = captured_player(self.rom, hp=1)
            cpu.put(B + 0x34, timer, 2)
            cpu.put(B + 0x3B, 1)
            hold_step(cpu, press)
            self.assertEqual((cpu.word(B + 0x34), cpu.word(B + 8)), (0, 104))
            self.assertEqual((cpu.byte(0xBCF), cpu.byte(0xBAA)), (1, 8))

    def test_octopus_finishing_hit_bypasses_heal_and_lift_even_with_armor(self):
        for armor in (0, 4):
            cpu = captured_player(self.rom, hp=1)
            cpu.put(0x1F99, armor)
            for _ in range(32):
                hold_step(cpu)
            self.assertIn(0x849F2A, cpu.trace)
            self.assertEqual((cpu.byte(0xBCE), cpu.byte(0xBCF), cpu.byte(0xBAA)), (2, 128, 12))
            self.assertEqual((state(cpu), cpu.word(B + 8), cpu.byte(B + 0x27)), ((4, 2, 8), 112, 153))
            self.assertEqual((cpu.word(B + 28), cpu.byte(B + 0x30)), (512, 1))

    @staticmethod
    def penguin_step(cpu, visit, requests, parity=0):
        cpu.put(0xB9C, (visit - 1 + parity) & 255)
        cpu.put(B + 0x22, cpu.word(B + 5), 2)
        cpu.put(B + 0x24, cpu.word(B + 8), 2)
        cpu.run(0x81B50C, stop=(PRESENT,), limit=3000,
                hooks={0x8087A2: lambda c: requests.append((visit, c.a & 255))})

    def test_penguin_both_placed_rooms_actual_foreground_and_timer_parity(self):
        spec = layouts.GAMES["X1"]
        rows = layouts.pointer_rows(self.rom, spec)
        streams = placements.decode_directory(self.rom, placements.DIRECTORIES["X1"])
        for stage, source, x, y, parity in ((8, 0x859CE0, 7888, 264, 0), (10, 0x85A12C, 1744, 1288, 1)):
            with self.subTest(stage=stage):
                event, = [r for r in streams[stage][2] if (r.kind, r.selector) == (3, 2)]
                self.assertEqual((event.address, event.x, event.y), (source, x, y))
                row = rows[stage]
                layer = layouts.read_layer(layouts.Footprint(self.rom), spec, row, False, descriptors=False)
                cpu = layouts.run_layer(self.rom, spec, layer, False)
                cpu.put(0xB92, row[4], 3)
                cpu.d, cpu.p, cpu.x, cpu.y = B, M | X, 0, 0
                cpu.put(0x1F7A, stage)
                cpu.put(0x1F26, 1)
                cpu.put(0x7F8261, 73)
                cpu.put(0x7F8361, 0xA7)
                put_fields(cpu, B, {0: 1, 4: 0x30, 7: 0x62, 10: event.selector, 0x30: 9, 0x35: 8, 0x39: 7})
                put_fields(cpu, B, {5: event.x, 8: event.y}, 2)
                requests = []
                for visit in range(1, 200 + parity):
                    self.penguin_step(cpu, visit, requests, parity)
                    if visit <= 60:
                        self.assertEqual(position(cpu, B), (256 * x + 0x30, 256 * y + 0x62))
                        self.assertEqual(cpu.byte(B + 0x34), 60 - visit)
                        self.assertNotEqual(cpu.pc, PRESENT)
                        self.assertEqual(cpu.byte(P + 2), 0x1E)
                    if visit == 60:
                        self.assertIn(0x81B545, cpu.trace)
                        self.assertEqual(state(cpu), (2, 0, 0))
                        self.assertEqual(tuple(cpu.byte(B + n) for n in (0x11, 0x16, 0x18, 0x33)), (0xA7, 0x67, 73, 6))
                        self.assertEqual(tuple(cpu.byte(B + n) for n in (0x30, 0x35, 0x39)), (0, 0, 0))
                        self.assertEqual((cpu.word(B + 32), cpu.byte(B + 0x26)), (0xC42D, 6))
                    if 61 <= visit <= 95:
                        fall = visit - 60
                        self.assertEqual(cpu.byte(B + 0x13), 16)
                        self.assertEqual(cpu.word(B + 28), (-64 * fall) & 0xFFFF)
                        self.assertEqual(position(cpu, B)[1], y * 256 + 0x62 + 32 * fall * (fall + 1))
                    if visit == 96:
                        self.assertEqual(state(cpu), (2, 2, 0))
                        self.assertEqual((cpu.byte(B + 0x2B), cpu.byte(B + 0x2E)), (4, 0x3B))
                        self.assertEqual((cpu.word(B + 28), cpu.byte(B + 0x13)), (0xF700, 6))
                    if visit >= 96:
                        self.assertEqual(position(cpu, B), (x * 256 + 0x30, (y + 164) * 256 + 0xE2))
                    if visit == 108:
                        self.assertEqual((state(cpu), cpu.word(0x1F0E)), ((2, 4, 0), B))
                    if visit == 135:
                        self.assertEqual(state(cpu), (2, 6, 0))
                        lever = cpu.word(B + 12)
                        self.assertEqual((cpu.byte(lever + 10), cpu.word(lever + 12)), (0x12, B))
                    if visit >= 135:
                        hp = min(32, (visit - 134 - parity) // 2)
                        self.assertEqual(cpu.byte(B + 0x27) & 127, hp)
                    if visit == 198 + parity:
                        self.assertEqual((state(cpu), cpu.byte(P + 2)), ((2, 8, 0), 0x1E))
                self.assertEqual((state(cpu), cpu.byte(P + 2)), ((4, 0, 0), 0))
                self.assertEqual(requests, [(1, 0x2E), (198 + parity, 0x1E)])

    def test_penguin_cleared_room_and_empty_descent_beyond_ten_pixels(self):
        for stage in (8, 10):
            cpu = Probe(self.rom, d=B, db=0x86)
            cpu.put(0xB92, 0x7F0000, 3)
            cpu.put(0x1F7A, stage)
            cpu.put(0x1F86 + stage * 2, 0x40)
            put_fields(cpu, B, {0: 1, 5: 42, 8: 37, 10: 2})
            requests = []
            self.penguin_step(cpu, 1, requests)
            if stage == 8:
                self.assertEqual((cpu.word(B), cpu.byte(0x1F23)), (0, 1))
                self.assertNotIn(0x849FE6, cpu.trace)
            else:
                self.assertEqual((cpu.word(B), cpu.byte(0x1F23)), (1, 0))
                self.assertNotIn(0x81B536, cpu.trace)
                for visit in range(2, 102):
                    self.penguin_step(cpu, visit, requests)
                self.assertEqual((cpu.word(B + 28), state(cpu)), ((-41 * 64) & 65535, (2, 0, 0)))
            self.assertFalse(requests)

    def stun_shot(self, dx=64, dy=0, right=True, seed=1, *, p=0):
        cpu = Probe(self.rom, d=SHOT, db=0x86, p=p)
        put_fields(cpu, SHOT, {0: 1, 4: 187, 5: 128, 7: 33, 8: 128, 10: 22, 0x11: 64 if right else 0})
        cpu.put(0xBA6, seed, 2)
        put_fields(cpu, P, {5: 128 + dx, 8: 128 + dy, 32: 0xA552}, 2)
        cpu.put(P + 0x27, 16)
        cpu.run(0x81B3D9)
        return cpu

    def test_stun_aim_reachable_pairs_and_speed_from_one_rng_call(self):
        # Eight angular samples per quadrant, far from slope cutoffs.
        pairs = {6: (472, 195), 7: (501, 99), 8: (512, 0), 9: (501, -99), 10: (472, -195)}
        reached = set()
        for angle in range(32):
            dx = round(64 * math.sin(math.pi * angle / 16))
            dy = -round(64 * math.cos(math.pi * angle / 16))
            for right in (False, True):
                if right:
                    code = max(6, min(angle, 10))
                else:
                    code = 26 if angle <= 8 else max(22, min(angle, 26))
                vx, up = pairs[code & 15]
                if not right:
                    vx, up = -vx, -up
                reached.add(code)
                for seed in range(4):
                    with self.subTest(angle=angle, right=right, seed=seed):
                        cpu = self.stun_shot(dx, dy, right, seed, p=0 if right else V)
                        self.assertEqual(cpu.trace.count(0x849086), 1)
                        self.assertEqual(cpu.byte(0), angle)
                        self.assertEqual(cpu.byte(SHOT + 23), 0xB5)
                        self.assertEqual(position(cpu, SHOT), (128 * 256 + 187, 128 * 256 + 33))
                        self.assertEqual(cpu.byte(SHOT + 14), 0)
                        self.assertEqual((cpu.word(SHOT + 32), cpu.byte(SHOT + 19)), (0xC2D1, 2))
                        scale = 2 if seed == 0 else 1
                        self.assertEqual(cpu.word(SHOT + 26), vx * scale & 65535)
                        self.assertEqual(cpu.word(SHOT + 28), up * scale & 65535)
                        self.assertEqual((cpu.d, cpu.db, cpu.m, cpu.ix), (SHOT, 0x86, 8, 8))
        self.assertEqual(reached, set(range(6, 11)) | set(range(22, 27)))

    def test_stun_inclusive_edges_before_device_boundary_and_previous_visibility(self):
        for dx in (-15, -14, -13, 0, 13, 14, 15):
            for dy in (-23, -22, -21, 0, 21, 22, 23):
                with self.subTest(dx=dx, dy=dy):
                    cpu = self.stun_shot()
                    cpu.put(SHOT + 14, 1)
                    # Movement ends at integer (130,128). The player's
                    # standing box center is one pixel above its origin.
                    put_fields(cpu, P, {5: 130 + dx, 8: 129 + dy}, 2)
                    cpu.run(0x81B3D9, stop=(PRESENT, 0x849D07))
                    self.assertIn(0x849C0E, cpu.trace)
                    accepted = abs(dx) <= 14 and abs(dy) <= 22
                    self.assertEqual(cpu.pc, 0x849D07 if accepted else PRESENT)
                    self.assertNotIn(0x849D07, cpu.trace)
                    if accepted:
                        self.assertTrue(cpu.p & C)
        cpu = self.stun_shot()
        cpu.put(P + 5, 130, 2)
        cpu.run(0x81B3D9, stop=(0x849D07,))
        self.assertNotIn(0x849C0E, cpu.trace)
        self.assertEqual((cpu.byte(SHOT + 14), cpu.word(0x960)), (0x81, SHOT))
        cpu.put(SHOT + 14, 1)
        cpu.run(0x81B3D9, stop=(0x849D07,))
        self.assertEqual(cpu.pc, 0x849D07)

    def test_stun_accepted_return_then_attachment_and_zero_hp_slot_release(self):
        # Separate return contract for a nonzero contact result at $81:B463.
        cpu = self.stun_shot()
        cpu.put(0xC2F, 0x40)
        cpu.p &= ~Z
        cpu.a = 1
        cpu.run(0x81B463)
        self.assertEqual(cpu.pc, 0x81B47D)
        self.assertEqual((cpu.byte(SHOT + 2), cpu.byte(SHOT + 19), cpu.byte(SHOT + 23)), (2, 1, 0xB7))
        self.assertEqual((cpu.word(0xBAA), cpu.byte(0xBD8), cpu.byte(0xC16), cpu.byte(0xC2F)), (46, 46, 46, 65))
        self.assertEqual(position(cpu, SHOT), (128 * 256 + 187, 128 * 256 + 33))
        put_fields(cpu, P, {4: 7, 5: 112, 7: 51, 8: 133})
        cpu.run(0x81B3D9)
        self.assertEqual(position(cpu, SHOT), (112 * 256 + 187, 133 * 256 + 33))
        self.assertEqual((cpu.byte(SHOT + 19), cpu.byte(SHOT + 23)), (2, 0xB8))
        self.assertNotIn(0x849B03, cpu.trace)
        cpu.put(0xBCF, 128)
        cpu.put(0xE8, 0)
        cpu.put(0x960, 0, 2)
        cpu.run(0x81B3D9)
        self.assertEqual((cpu.word(SHOT), cpu.word(SHOT + 2)), (0, 0))
        self.assertEqual(cpu.byte(SHOT + 19), 1)
        self.assertEqual((cpu.word(0x960), cpu.byte(SHOT + 14)), (SHOT, 0x81))

    def test_stun_lifetime_uses_prior_integer_position(self):
        for x, y, present in ((-65, 40, False), (-64, 40, True), (319, 40, True), (320, 40, False),
                              (100, -65, False), (100, -64, True), (100, 287, True), (100, 288, False)):
            cpu = self.stun_shot()
            cpu.put(0x1E4D, 256, 2)
            cpu.put(0x1E50, 256, 2)
            put_fields(cpu, SHOT, {5: 256 + x, 8: 256 + y}, 2)
            cpu.run(0x81B3D9)
            self.assertEqual(cpu.word(SHOT + 5), 256 + x + 2 * present)
            self.assertEqual(cpu.byte(SHOT), int(present))
            self.assertEqual(cpu.byte(SHOT + 14), 0)


if __name__ == "__main__":
    unittest.main()
