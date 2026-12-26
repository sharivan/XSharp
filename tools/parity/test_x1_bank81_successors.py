"""X1 player entry, jump requests, dash reservations and wall-kick timing.

The WRAM geometry is synthetic. The routines and control tables come from
the verified read-only image. Device-dependent cartridge operations are
boundaries. No hardware feedback, media, execution patches or ROM writes.
"""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
from native_probe import C, N, V, Z, Probe


P = 0xBA8


def position(cpu):
    return tuple(cpu.word(P + off + 1) * 256 + cpu.byte(P + off) for off in (4, 7))


def velocity(cpu):
    return cpu.word(P + 26), cpu.word(P + 28)


def player_probe(image, action=0, sub=0, **registers):
    cpu = Probe(image, d=P, db=0x86, **registers)
    for off, value in ((1, 2), (2, action), (3, sub), (0x6F, 0x22), (0x50, 255), (0x27, 16),
                       (0x11, 0x22), (0x1E, 0x40), (0x2F, 8)):
        cpu.put(P + off, value)
    for off, value in ((0x20, 0xA552), (0x31, 0xA597), (5, 512), (8, 336), (0x5C, 376), (0x5F, 0xFA80)):
        cpu.put(P + off, value, 2)
    # The ordinary tile lookup resolves page zero and map zero unless
    # a case supplies cells. Use a private WRAM material table.
    cpu.put(0xB92, 0x7F0000, 3)
    return cpu


def wall_fixture(image):
    # Match ReserveStrictX1WallDash in CommandDashTests. With x=230,
    # the right side probe reaches x=245 while headroom ends at x=237.
    cpu = player_probe(image, 8, 2, a=0x26)
    cpu.run(0x848F07)
    cpu.put(P + 5, 230, 2)
    cpu.put(P + 8, 250, 2)
    cpu.put(P + 0x1C, 0xFF00, 2)
    cpu.put(0x1F99, 8)
    cpu.put(0x7F0001, 0x34)
    for y in range(208, 321, 16):
        cpu.put(0x7E2000 + ((y & 240) << 1) + 30, 1, 2)
    for i, mask in enumerate(asm.read(image, 0x86EE20, 6)):
        cpu.put(0x7EFFC0 + i, mask)
    return cpu


def player_input(cpu, raw):
    # Map inputs and derive edges with the cartridge routines. Each
    # invocation has the D of its own caller, omitting the rest of
    # the scheduler, per-player outer wrapper and contact pass.
    cpu.d = 0
    cpu.put(0xA7, raw, 2)
    cpu.run(0x80E559)
    cpu.d = P
    cpu.run(0x818258, limit=4000)


def wall_kick_trace(image, delay, held):
    """Return each native action update from the Dash press through kick age 14.

    One row for the initial Dash, delay intervening rows, then fourteen Jump
    rows. Positions are absolute subpixels. Rates use screen coordinates.
    """
    if type(delay) is not int or delay not in (3, 4):
        raise ValueError("This fixture covers three or four intervening updates")
    cpu = wall_fixture(image)
    dash = 128 if held else 0
    rows = []
    for raw in [128] + [dash] * delay + [dash | 0x8000] * 14:
        player_input(cpu, raw)
        x, y = position(cpu)
        vx, vy = velocity(cpu)
        rows.append(dict(x=x, y=y, vx=(vx ^ 0x8000) - 0x8000, vy=0x8000 - (vy ^ 0x8000),
                         remaining=cpu.byte(P + 0x56)))
    return rows


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "Set XSHARP_TEST_ROM_X1 for the X1 USA cases")
class X1PlayerSuccessors(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.rom = asm.load_game("X1")

    def player(self, action=0, sub=0, **registers):
        return player_probe(self.rom, action, sub, **registers)

    def test_8167_clear_transient_contact_and_copy_sample_before_cartridge_bus(self):
        for current, previous in ((0, 85), (5, 255), (255, 5)):
            cpu = self.player()
            cpu.put(P + 0x2B, 4)
            cpu.put(P + 0x2C, 0x83)
            cpu.put(P + 0x5E, 0x87)
            cpu.put(P + 0x65, current)
            cpu.put(P + 0x66, previous)
            cpu.run(0x818165, stop=(0x81816B,))
            self.assertEqual(cpu.trace, [0x818165, 0x818167, 0x818169])
            self.assertEqual((cpu.word(P + 0x2B), cpu.byte(P + 0x5E), cpu.byte(P + 0x66)), (4, 0x87, current))
            self.assertEqual((cpu.a, cpu.p & (Z | N)), (current, Z if not current else current & N))

    def test_8185_breath_uses_requested_facing_before_publication_and_restores_outer_frame(self):
        for facing in (0, 64):
            for pending in (False, True):
                cpu = self.player(s=0x1FC)
                # Independent suffix fixture. The player wrapper saved P and
                # D before entering byte mode. Stop at the outer RTL.
                cpu.put(0x1FD, 0x0523, 2)
                cpu.put(0x1FF, C | V | N)
                for off, value in ((0x11, (facing ^ 64) | 0xA2), (0x69, facing), (0x71, 59), (0x70, 1),
                                   (0x7E, 0x1F), (0x19, 0xEE), (0x17, 128 if pending else 0), (0x10, 255)):
                    cpu.put(P + off, value)
                cpu.run(0x81817F, stop=(0x818199,))
                self.assertLess(cpu.trace.index(0x819B71), cpu.trace.index(0x818185))
                self.assertEqual((cpu.pc, cpu.s, cpu.d, cpu.p, cpu.db), (0x818199, 0x1FF, 0x0523, C | V | N, 0x86))
                self.assertEqual((cpu.byte(P + 0x19), cpu.byte(P + 0x7E), cpu.byte(P + 0x11)), (0, 0x17, facing | 0x22))
                self.assertEqual((cpu.byte(P + 0x71), cpu.word(0x1932)), (0, 0x030C))
                self.assertEqual((cpu.word(0x192D), cpu.word(0x1930)), (519, 330) if facing else (505, 331))
                self.assertEqual((cpu.byte(0xA3), cpu.byte(0x1F25)), (16, 32) if pending else (0, 0))

    def test_8185_no_free_slot_consumes_breath_wait(self):
        cpu = self.player()
        cpu.put(P + 0x71, 59)
        cpu.put(P + 0x70, 1)
        for slot in range(0x1928, 0x1D08, 32):
            cpu.put(slot + 1, 1)
        cpu.run(0x81817F, stop=(0x818197,))
        self.assertIn(0x818185, cpu.trace)
        self.assertNotIn(0x819B87, cpu.trace)
        self.assertEqual(cpu.byte(P + 0x71), 0)
        cpu.run(0x81817F, stop=(0x818197,))
        self.assertNotIn(0x8282D3, cpu.trace)
        self.assertEqual(cpu.byte(P + 0x71), 1)

    def test_81d4_stage_flags_8220_thresholds_8239_rng_and_checkpoint_reselection(self):
        def word(index):
            return int.from_bytes(asm.read(self.rom, 0x86A780 + index, 2), "little")

        tested = 0
        for stage in range(13):
            for point, index in enumerate(range(word(stage * 2), word(stage * 2 + 2), 2)):
                special = stage == 0 and point == 3
                cpu = Probe(self.rom, db=0x86, d=0xDA8, m=16, ix=16)
                cpu.put(0x1F7A, stage)
                cpu.put(0x1F81, point)
                cpu.put(0x1F7F, int(special))
                cpu.put(0xBA6, 0x1234, 2)
                for off in (4, 7, 0x30, 0x5A, 0x5B, 0x79, 0x7A, 0x7F, 0x80, 0x82, 0x88, 0x89, 0x8A):
                    cpu.put(P + off, 0x7F)
                cpu.run(0x81812E, stop=(0x818242,), limit=2000)
                tested += 1
                self.assertTrue({0x8181D4, 0x818220, 0x818239, 0x80E689} <= set(cpu.trace))
                self.assertEqual((cpu.d, cpu.s, cpu.db, cpu.m, cpu.ix), (P, 0x1FA, 0x86, 8, 8))
                self.assertEqual((cpu.byte(P + 1), cpu.byte(P + 2), cpu.byte(P + 0x69)), (2, 68, 0) if special else (2, 34, 64))
                self.assertEqual(cpu.byte(P + 0x11), 0x32 if stage == 1 else 0x22)
                record = word(index)
                x, y = word(record + 3), word(record + 5)
                self.assertEqual(position(cpu), (x * 256, y * 256))
                self.assertEqual((cpu.word(P + 0x22), cpu.word(P + 0x24), cpu.byte(P + 0x64)), (x, y, word(record + 28) & 255))
                self.assertEqual(tuple(cpu.word(addr) for addr in range(0x1E70, 0x1E78, 2)), (96, 128, 128, 128))
                self.assertEqual((cpu.word(P + 0x20), cpu.word(P + 0x31), cpu.word(P + 0x5F)), (0xA552, 0xA597, 0xFA80))
                self.assertEqual((cpu.byte(P + 0x67), cpu.byte(P + 0x2F), cpu.byte(P + 0x66)), (3, 8, 255))
                self.assertEqual(sum(cpu.byte(P + off) for off in (0x30, 0x5A, 0x5B, 0x79, 0x7A, 0x7F, 0x80, 0x82, 0x88, 0x89, 0x8A)), 0)
                self.assertEqual((cpu.pc, cpu.x, cpu.word(0xBA6)), (0x818242, 0x6A, 0x366A))
        self.assertEqual(tested, 44)

    def test_83c4_pre_walk_jump_is_stationary_through_9602(self):
        for dash, magnitude in ((0, 376), (1, 885)):
            for shooting in (0, 64):
                cpu = self.player(2, 2)
                cpu.put(P + 0x55, dash)
                cpu.put(P + 0x37, 129 | shooting)
                cpu.put(P + 0x3B, 128 | shooting)
                old = position(cpu)
                # Keep the firing dependency isolated when the edge is present.
                cpu.run(0x8183B5, hooks={0x81942B: lambda p: None})
                self.assertIn(0x8183C4, cpu.trace)
                self.assertEqual(0x8183C1 in cpu.trace, bool(shooting))
                self.assertEqual(0x819602 in cpu.trace, not dash)
                self.assertEqual((cpu.word(P + 2), cpu.word(P + 0x5C), velocity(cpu)), (6, magnitude, (0, 1363)))
                self.assertEqual((position(cpu), cpu.byte(P + 0x1E)), (old, 64))
                cpu.put(P + 0x3B, 0)
                cpu.run(0x818481)
                self.assertEqual((cpu.word(P + 2), velocity(cpu)), (0x0206, (magnitude, 1299)))
                self.assertEqual(position(cpu), (old[0] + magnitude, old[1] - 1299))

    def test_8438_full_walk_uses_exact_magnitude_and_current_direction_on_button_visit(self):
        for speed, expected in ((375, 1299), (376, 1299), (408, 1417), (409, 1299), (455, 1299), (456, 1505)):
            for direction in (-1, 0, 1):
                cpu = self.player(4, 2)
                cpu.put(P + 0x1A, -speed & 65535, 2)
                cpu.put(P + 0x37, 128 | {0: 0, -1: 2, 1: 1}[direction])
                cpu.put(P + 0x3B, 128)
                old = position(cpu)
                cpu.run(0x818258)
                self.assertTrue({0x818438, 0x818440, 0x818481, 0x828174} <= set(cpu.trace))
                self.assertEqual((cpu.word(P + 2), cpu.word(P + 0x5C)), (0x0206, speed))
                self.assertEqual(velocity(cpu), (direction * speed & 65535, expected))
                self.assertEqual(position(cpu), (old[0] + direction * speed, old[1] - expected))
                self.assertEqual((cpu.word(P + 20), cpu.byte(P + 19)), (0xA3BE, 3))

    def test_83c4_and_8438_headroom_rejection_reaches_support_checks(self):
        for action, entry, continuation in ((2, 0x8183B5, 0x8183D3), (4, 0x818425, 0x818446)):
            cpu = self.player(action, 2)
            cpu.put(P + 0x3B, 128)
            cpu.put(0x7F0000, 0x34)
            cpu.run(entry)
            self.assertIn(0x849958, cpu.trace)
            self.assertIn(continuation, cpu.trace)
            self.assertNotIn(0x8195E2, cpu.trace)
            self.assertEqual(cpu.word(P + 2), 8)

    def test_85ad_four_column_controller_contact_permits_a_jump_after_no_wall(self):
        for x in (0x1650, 0x1700):
            cpu = self.player(8, 2)
            cpu.d = 0x1928
            cpu.put(0x1F7A, 1)
            cpu.put(P + 5, x, 2)
            cpu.put(P + 8, 0x238, 2)
            cpu.put(P + 0x1C, 0xFF40, 2)
            cpu.put(P + 0x22, x - 2, 2)
            cpu.put(P + 0x37, 128)
            cpu.put(P + 0x3B, 128)
            cpu.run(0x81F567)
            contact = x == 0x1650
            self.assertEqual((0x81F5CF in cpu.trace, cpu.byte(P + 0x3C)), (contact, int(contact)))
            if contact:
                self.assertEqual((cpu.word(P + 5), cpu.word(P + 8), cpu.word(P + 0x1C)), (x - 1, 0x237, 0))
            old = position(cpu)
            cpu.d = P
            cpu.run(0x81856D, limit=2500)
            self.assertTrue({0x849958, 0x849A24, 0x8185AD} <= set(cpu.trace))
            if contact:
                self.assertEqual((cpu.word(P + 2), velocity(cpu), position(cpu)), (6, (0, 1363), old))
            else:
                self.assertEqual((cpu.word(P + 2), velocity(cpu)), (0x0208, (0, 0xFF00)))
                self.assertEqual(position(cpu), (old[0], old[1] + 256))

    def action(self, cpu, raw):
        player_input(cpu, raw)
        self.assertEqual(cpu.word(P + 0x36), raw)
        self.assertEqual((cpu.m, cpu.ix, cpu.s, cpu.db, cpu.d), (8, 8, 0x1FF, 0x86, P))

    def check_dash(self, delay, held, speed):
        cpu = wall_fixture(self.rom)
        self.action(cpu, 128)
        self.assertIn(0x8197B9, cpu.trace)
        self.assertEqual((cpu.byte(P + 0x56), cpu.word(P + 2)), (10, 0x0208))
        dash = 128 if held else 0
        for _ in range(delay):
            self.action(cpu, dash)
            self.assertEqual(cpu.word(P + 0x3A), 0)
        old_x, old_y = position(cpu)
        for age in range(1, 15):
            self.action(cpu, dash | 0x8000)
            self.assertEqual(cpu.word(P + 0x3A), 0x8000 if age == 1 else 0)
            self.assertEqual(cpu.byte(P + 0x56), max(10 - delay - age, 0))
            if age == 1:
                self.assertEqual(cpu.word(P + 2), 0x10)
                self.assertTrue({0x849958, 0x849A24, 0x819687} <= set(cpu.trace))
            if age == 2:
                self.assertIn(0x81873C, cpu.trace)
                self.assertEqual((cpu.word(0x1932), cpu.word(0x192D), cpu.word(0x1930)), (0xE10, 244, (old_y >> 8) + 18))
                self.assertEqual((cpu.word(P + 20), cpu.byte(P + 19)), (0xA495, 3))
            if 2 <= age <= 5:
                self.assertEqual((cpu.word(P + 2), cpu.byte(P + 0x4E)), (0x0210, 5 - age))
            if age == 6:
                self.assertIn(0x81877F, cpu.trace)
                self.assertEqual((cpu.word(P + 2), cpu.byte(P + 0x4E), cpu.word(P + 0x5C)), (0x0410, 8, speed))
                self.assertEqual((cpu.byte(P + 0x55), velocity(cpu)), (16 if speed == 885 else 0, (-speed & 65535, 1363)))
            if 7 <= age <= 14:
                self.assertIn(0x8187FC, cpu.trace)
                self.assertEqual(cpu.byte(P + 0x4E), 14 - age)
            steps = min(max(age - 6, 0), 7)
            rise = 1363 * steps - 32 * steps * (steps + 1)
            self.assertEqual(position(cpu), (old_x - speed * steps, old_y - rise))
            self.assertEqual(0x828174 in cpu.trace, 7 <= age <= 13)
        self.assertEqual((cpu.word(P + 2), cpu.word(P + 20), cpu.byte(P + 19)), (0x0206, 0xA3C4, 4))

    def test_873c_delay_3_dash_held(self):
        self.check_dash(3, True, 885)

    def test_873c_delay_4_dash_held(self):
        self.check_dash(4, True, 376)

    def test_873c_delay_3_dash_released(self):
        self.check_dash(3, False, 885)

    def test_873c_delay_4_dash_released(self):
        self.check_dash(4, False, 376)

    def test_873c_trace_uses_screen_rates_and_includes_the_initial_dash_update(self):
        for delay, y, speed in ((3, 65664, 885), (4, 66240, 376)):
            released = wall_kick_trace(self.rom, delay, False)
            self.assertEqual(wall_kick_trace(self.rom, delay, True), released)
            self.assertEqual(len(released), 1 + delay + 14)
            self.assertEqual(released[0], dict(x=58880, y=64320, vx=0, vy=320, remaining=10))
            self.assertEqual(released[delay + 6], dict(x=58880, y=y, vx=-speed, vy=-1363, remaining=4 - delay))
            self.assertEqual(released[delay + 7], dict(x=58880 - speed, y=y - 1299, vx=-speed, vy=-1299, remaining=0))
            self.assertEqual(released[-1], released[-2])

    def test_87fc_release_on_expiry_prepares_fall_without_motion(self):
        cpu = wall_fixture(self.rom)
        for _ in range(13):
            self.action(cpu, 0x8000)
        old = position(cpu), velocity(cpu)
        self.action(cpu, 0)
        self.assertTrue({0x8187FC, 0x818818, 0x819658} <= set(cpu.trace))
        self.assertEqual(cpu.word(P + 2), 8)
        self.assertEqual((position(cpu), velocity(cpu)), old)

    def test_87fc_blocked_head_and_no_wall_consume_one_tick_but_a_new_kick_does_not(self):
        for mode in ("blocked", "absent", "present", "supplied"):
            cpu = wall_fixture(self.rom)
            for age in range(1, 7):
                self.action(cpu, 0x8000 if age == 1 else 0)
            old = position(cpu)
            if mode == "blocked":
                cpu.put(0x7F0000, 0x34)
            if mode == "absent":
                cpu.put(0x7F0001, 0)
            if mode == "supplied":
                cpu.put(P + 0x2C, 0xC0)
            self.action(cpu, 0x8000)
            if mode in ("present", "supplied"):
                self.assertNotIn(0x8187FC, cpu.trace)
                self.assertEqual((cpu.word(P + 2), cpu.byte(P + 0x4E), position(cpu)), (16, 8, old))
                self.assertEqual(0x849958 in cpu.trace, mode == "present")
            else:
                self.assertIn(0x8187FC, cpu.trace)
                self.assertEqual(0x849A24 in cpu.trace, mode == "absent")
                self.assertEqual((cpu.word(P + 2), cpu.byte(P + 0x4E)), (0x0410, 7))
                self.assertEqual(position(cpu), (old[0] - 376, old[1] - 1299))


if __name__ == "__main__":
    unittest.main()
