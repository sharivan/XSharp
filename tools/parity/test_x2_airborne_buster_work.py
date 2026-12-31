"""Intrinsic X2 USA player work between $00:CEA4 and $00:CEA8.

Count the executed CPU path in the supplied revision. The ordinary fall
controls are independent of the airborne buster. There is no display
phase, refresh, DMA or audio playback in these checks.
"""

import os
import unittest

import annotated_routines as asm
from native_probe import M, X
from test_x2_bank08_charge_switch import PLAYER, arm, empty_queues


class PlayerTrace(list):
    """Keep actual operand widths, D and any indexed page carry per visit."""

    def __init__(self, cpu):
        super().__init__()
        self.cpu = cpu
        self.operations = []

    def clear(self):
        super().clear()
        self.operations.clear()

    def append(self, address):
        super().append(address)
        p = self.cpu
        item = p.executed[address, p.p & (M | X)]
        op, mode = asm.OPCODES[item.raw[0]]
        carry = False
        if mode in ('wx', 'wy', 'iy'):
            arg = int.from_bytes(item.raw[1:], 'little')
            actual = p._effective(mode, arg)
            carry = (actual & 255) < (p.x if mode == 'wx' else p.y)
        self.operations.append((item, bool(p.d & 255), carry))

    def clocks(self):
        # The probe starts at $08:9428 and stops on the outer RTL.
        return 62 + sum(cost(*operation, following) for operation, following
                        in zip(self.operations, self[1:] + [0]))


def cost(item, unaligned, carry, following):
    # All accesses on these paths are to slow ROM, stack or WRAM.
    op, mode = asm.OPCODES[item.raw[0]]
    m, x = item.m // 8, item.x // 8
    if op == 'JML' and mode == 'l':
        # $5C fetches the opcode and 24-bit destination. Unlike LDA
        # long it never reads an additional accumulator-sized operand.
        return 32
    if op in ('PHA', 'PHX', 'PHY', 'PHB', 'PHD', 'PHP', 'PLA', 'PLX', 'PLY', 'PLB', 'PLD', 'PLP'):
        size = {'X': x, 'Y': x, 'B': 1, 'D': 2, 'P': 1, 'A': m}[op[-1]]
        return (20 if op[1] == 'L' else 14) + 8 * size
    fixed = {'JSR': 62 if mode == 'J' else 46, 'JSL': 62, 'RTS': 42, 'RTL': 44,
             'JMP': 46 if mode == 'J' else 24, 'PEA': 40, 'XBA': 20, 'REP': 22, 'SEP': 22}
    if op in fixed:
        return fixed[op]
    if mode == 'r':
        return 16 + 6 * (following != item.bus + 2)
    if mode in ('m', 'x'):
        return len(item.raw) * 8
    if mode in ('i', 'a'):
        return 14
    if mode not in ('d', 'dx', 'dy', 'di', 'ix', 'iy', 'il', 'ily', 'w', 'wx', 'wy', 'l', 'lx'):
        raise AssertionError((op, mode))
    width = x if op in ('CPX', 'CPY', 'LDX', 'LDY', 'STX', 'STY') else m
    modify = op in ('ASL', 'LSR', 'ROL', 'ROR', 'INC', 'DEC', 'TSB', 'TRB')
    pointer = {'di': 2, 'ix': 2, 'iy': 2, 'il': 3, 'ily': 3}.get(mode, 0)
    idle = int(unaligned and (mode.startswith('d') or pointer > 0))
    idle += modify + (mode in ('dx', 'dy', 'ix'))
    if mode in ('wx', 'wy', 'iy'):
        idle += x == 2 or op.startswith('ST') or modify or carry
    return (len(item.raw) + pointer + width * (1 + modify)) * 8 + 6 * idle


def player(image, *, script=0xA3D1, ticks=1, charge=7, buttons=0xC100, occupied=0,
           vx=376, vy=915, facing=0x40, x=180292, y=205263, active=0):
    p = arm(image, 0)
    p.trace = PlayerTrace(p)
    p.put(0x1FD0, 0x0A)
    _, flags, frame = asm.read(image, 0x2F0000 + script, 3)
    for offset, value in ((2, 0x50), (3, 2), (15, flags), (17, facing | 2), (19, ticks),
                          (23, frame), (0x2B, 0), (0x35, active), (0x57, charge), (0x58, 2),
                          (0x69, facing), (0x7E, 1), (0x7F, 2), (0x80, 17 - charge),
                          (0x8F, 2), (0xA4, frame)):
        p.put(PLAYER + offset, value)
    for offset, value in ((20, script), (26, vx), (28, vy), (0x36, buttons)):
        p.put(PLAYER + offset, value, 2)
    p.put(PLAYER + 4, x, 3)
    p.put(PLAYER + 7, y, 3)
    for slot in range(9):
        p.put(0x10D8 + 64 * slot, (occupied >> slot) & 1)
    return p


def dispatch(p):
    p.d = 0
    p.p |= M | X
    empty_queues(p)
    p.run(0x089428, limit=16000)
    return p.trace.clocks()


@unittest.skipUnless(os.environ.get('XSHARP_TEST_ROM_X2'), 'Requires the X2 USA image')
class AirborneBusterWork(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game('X2')

    def test_long_jump_fetches_its_destination_without_reading_data(self):
        for width in (8, 16):
            jump = asm.decode(self.image, 0x01F21B, width, width)
            self.assertEqual(("JML", 4), (jump.mnemonic, len(jump.raw)))
            self.assertEqual(4 * 8, cost(jump, True, False, 0x08C92B))

    def test_blink_cost_and_stored_notice_use_independent_counters(self):
        # $BE18..BE73 including RTS. Compare each path with level zero.
        for countdown in (0, 2, 1):
            for selector in (0, 2, 4, 6):
                for level, first, second, logic, gate in (
                        (0, 0, 2, 16, 0), (4, 0, 2, 16, 60), (2, 0, 2, 16, 60),
                        (1, 2, 2, 16, 106), (1, 0, 0, 16, 152),
                        (1, 0, 2, 15, 216), (1, 0, 2, 16, 754), (1, 0, 2, 17, 216)):
                    p = player(self.image)
                    p.d = PLAYER
                    for i, value in ((0x5A, countdown), (0x5B, level), (0x82, selector),
                                     (0x8E, first), (0x8F, second)):
                        p.put(PLAYER + i, value)
                    p.put(0x9CC, logic)
                    p.run(0x08BE18)
                    copied = level != 0 and countdown == 1
                    self.assertEqual(gate == 754, 0x8549 in p.trace)
                    self.assertEqual((selector ^ 2 if copied else selector, int(copied)),
                                     (p.byte(PLAYER + 0x82), p.byte(0xA2)))
                    extra = (5500 if selector & 2 else 5502) if copied else 0
                    self.assertEqual(162 + gate + extra, p.trace.clocks() - 62)

    def test_active_arm_blocks_pause_before_health_or_input_is_read(self):
        for locked, arm_flags, health, pressed, clocks in (
                (1, 1, 26, 0x10, 96), (0, 1, 26, 0, 158), (0, 3, 0, 0x10, 158),
                (0, 2, 0, 0x10, 222), (0, 0, 26, 0, 286)):
            p = player(self.image)
            p.d = 0
            for a, v in ((0x1F4F, locked), (PLAYER + 0x7E, arm_flags),
                         (PLAYER + 39, health), (PLAYER + 0x3B, pressed)):
                p.put(a, v)
            p.run(0x9F3E)
            self.assertEqual(clocks, p.trace.clocks() - 62)

    def test_same_clock_handles_ordinary_fall_and_animation_loop(self):
        p = player(self.image, script=0xA530, ticks=4, buttons=0x100, charge=0,
                   vx=885, vy=-512, x=1377057, y=101210)
        p.put(0x1FD0, 0)
        p.put(PLAYER + 0x5C, 885, 2)
        for key, value in ((2, 8), (0x11, 0x62), (0x54, 2), (0x51, 11), (0x52, 8), (0x75, 6),
                           (0x80, 20), (0x67, 1), (0x8F, 0), (0x7E, 0), (0x58, 0)):
            p.put(PLAYER + key, value)
        dispatch(p)
        self.assertEqual([dispatch(p) for _ in range(5)], [13756, 13756, 14438, 13756, 13756])

    def test_stored_shot_is_emitted_on_the_reused_image(self):
        p = player(self.image, script=0xA3C8, ticks=2, charge=0,
                   vx=885, vy=1363, x=177660, y=213012)
        # The player graphics table belongs to the task's initial state.
        # Leaving it at zero makes $C9B8 see an empty descriptor on a miss.
        p.put(PLAYER + 0x31, 0x9609, 2)
        clocks = []
        for i in range(14):
            p.put(0x09CC, 82 + i)
            clocks.append(dispatch(p))
            self.assertEqual(p.byte(PLAYER + 0x35), int(i >= 7))
            self.assertEqual(p.byte(PLAYER + 0x57), i + 1)
            self.assertEqual(0x08B078 in p.trace, i == 7)
            self.assertEqual(p.byte(0x1F38), {1: 27, 6: 28, 8: 27}.get(i, 0))
            if i == 7:
                self.assertEqual((p.word(PLAYER + 20), p.byte(PLAYER + 19),
                                  p.byte(PLAYER + 23), p.byte(PLAYER + 0xA4)),
                                 (0xA3D4, 1, 0xE1, 0x61))
                self.assertEqual((p.byte(0x1F1E), p.byte(0x1F44)), (30, 0x84))
                self.assertEqual(p.byte(0x1F38), 0)
        self.assertEqual(clocks, [13462, 17074, 13462, 13462, 14036, 13462, 17074, 21204,
                                  17014, 13402, 13402, 13402, 13402, 13402])
        self.assertEqual(p.word(PLAYER + 20), 0xA3D7)
        self.assertEqual(p.byte(PLAYER + 19), 7)

    def test_first_free_weapon_and_exhaustion(self):
        for slot in range(10):
            p = player(self.image, occupied=(1 << slot) - 1)
            self.assertEqual(dispatch(p), 15802 if slot == 9 else 21204 + slot * 174)
            if slot < 9:
                start = 0x10D8 + 64 * slot
                self.assertEqual([p.byte(start + k) for k in (0, 10, 11, 18, 24, 60)], [1, 29, 0, 4, 8, 132])
                self.assertEqual((p.byte(PLAYER + 0x8F), p.byte(PLAYER + 0xA5)), (0, 8))
            else:
                self.assertEqual((p.byte(PLAYER + 0x8F), p.byte(PLAYER + 0xA5)), (2, 0))
                self.assertEqual((p.byte(PLAYER + 0x35), p.byte(0x1F44)), (0, 0))

    def test_velocity_facing_and_button_controls(self):
        for options, expected in ((dict(buttons=0xC200), 21190),
                                  (dict(buttons=0xC200, vx=-376, facing=0), 21200),
                                  (dict(buttons=0xC000, vx=0), 21018),
                                  (dict(buttons=0x4100), 21298),
                                  (dict(vy=-1408), 21214),
                                  (dict(vy=-1360), 21182),
                                  (dict(active=1), 21144)):
            self.assertEqual(dispatch(player(self.image, **options)), expected, options)

    def test_terminal_second_pose_precedes_the_fall_while_charged_parts_stay_active(self):
        # $08:B010..B01B leaves the last arm image in place. $98BA
        # consumes the saved fall bit at the next player dispatch.
        for buttons, vy, exit_cost, fall_cost, next_cost in (
                (0xC100, 19, 11232, 18574, 12936), (0xC200, 19, 11210, 18570, 12932),
                (0xC000, 19, 11040, 18388, 12750), (0x4100, 19, 11286, 18574, 12936),
                (0x4200, -64, 11148, 18570, 12932), (0x4000, 0, 11094, 18388, 12750)):
            for face in (0x40, 0):
                for parts in (1, 3):
                    x, y = 185556, 199173
                    dx = 376 if buttons & 256 else -376 if buttons & 512 else 0
                    speed = vy if vy < 0 or buttons & 0x8000 else 0
                    p = player(self.image, script=0xA3DA, ticks=255, charge=9, buttons=buttons, occupied=7,
                               vx=376 if face else -376, vy=vy, facing=face, x=x, y=y, active=parts)
                    for off, value in ((0x7D, parts), (0x8F, 0), (0xA5, 10), (0x50, 255), (0x80, 7), (0xA4, 98)):
                        p.put(PLAYER + off, value)
                    p.put(PLAYER + 0x20, 0xB045, 2)
                    p.put(PLAYER + 0x31, 0x9609, 2)
                    extra = 10 if not face and not dx else 0
                    expected = (exit_cost + (0 if face else 10), fall_cost + extra, next_cost + extra)
                    for age, work in enumerate(expected):
                        p.trace.clear()
                        self.assertEqual(work, dispatch(p), (buttons, face, parts, age))
                        if age == 0:
                            self.assertLess(p.trace.index(0x08B016), p.trace.index(0x08B0A9))
                            self.assertIn(0x08BA25, p.trace)
                            self.assertNotIn(0x08C673, p.trace)
                        else:
                            x += dx
                            speed -= 64
                            y -= speed
                        self.assertEqual((x, y), tuple(p.word(PLAYER + i + 1)*256 + p.byte(PLAYER + i)
                                                        for i in (4, 7)))
                        self.assertEqual((dx & 65535, speed & 65535), (p.word(PLAYER + 26), p.word(PLAYER + 28)))
                        self.assertEqual((8, 4, 0xA3DA) if age == 0 else (0x208, 0, 0xA530),
                                         (p.word(PLAYER + 2), p.byte(PLAYER + 0x87), p.word(PLAYER + 20)))
                        self.assertEqual((parts, parts, 0, 9, 2, 6 - age),
                                         tuple(p.byte(PLAYER + i) for i in (0x35, 0x7D, 0x7E, 0x57, 0x58, 0x80)))
