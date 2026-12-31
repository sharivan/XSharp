"""X2 USA airborne Speed Burner. Dispatch the rising release and carry the
$10D8 owner through the last invisible visit and the following removal.

The probes use the local program, no movie or screen output. The receiver
checks isolate the two different gates at $08:D764 and $08:D7B9.
"""
from hashlib import sha256
import os
import struct
import unittest

from annotated_routines import load_game
from native_probe import M, X
from test_x2_airborne_buster_work import PLAYER, PlayerTrace, cost, dispatch, player
from test_x2_arm_flight_work import WEAPON, flight
from test_x2_charged_reploid_clock import weapon_search
from test_x2_reploid_entrance_work import BODY, clocks, spawn


def launch(image, right, timer, phase):
    face = 64 if right else 0
    stock = 1 if phase == 8 else 2
    p = player(image, script=0xA51D, ticks=3, charge=150 if phase == 8 else 201,
               buttons=0x8180 if right else 0x8280, vx=885 if right else -885, vy=19,
               facing=face, x=0x018C9C, y=0x03390F)
    # Mid-jump with the special weapon selected. The input relinquishes
    # shoot while retaining jump and dash. Neither wall nor ground is hit.
    for offset, value in ((2, 6), (0x0E, 1), (0x10, 255), (0x11, face | 0x22), (0x16, 0x18),
                          (0x17, 0x99), (0x27, 26), (0x2A, 8), (0x2F, 8), (0x33, 0x10),
                          (0x4E, 3), (0x50, 0xFF), (0x52, 31), (0x55, 16), (0x58, phase),
                          (0x5A, timer), (0x5B, 1), (0x65, 4), (0x66, 4), (0x67, 1),
                          (0x6F, 0x49), (0x78, 4), (0x7E, 0x40), (0x80, 17), (0x81, 2),
                          (0x82, 6), (0x8E, stock), (0x8F, stock), (0xA4, 25), (0xA5, 1)):
        p.put(PLAYER + offset, value)
    p.put(PLAYER + 0x31, 0x9609, 2)
    p.put(PLAYER + 0x5C, 885, 2)
    p.put(0x1FC9, 0x5C)
    p.put(0x1FD0, 0x6B)
    p.put(0x1F23, 0)
    p.put(0x1E5D, 265, 2)
    p.put(0x1E60, 760, 2)
    p.put(0x1818, 1)
    return p


def visit(p, index, right):
    p.put(0x09CC, index)
    p.put(PLAYER + 0x36, (0x100 if right else 0x200) | (0x8080 if index < 3 else 0), 2)
    p.put(PLAYER + 0x3A, 0, 2)
    p.trace.clear()
    earlier = dispatch(p)
    flight(p)
    # $F9CC is the long call for this pool, not the $F9DB arm-shot case.
    start = p.trace.index(0xF9CC)
    last = p.trace.index(0xF9D0, start)
    carrier = sum(cost(*p.trace.operations[i], p.trace[i + 1]) for i in range(start, last + 1))
    return earlier, carrier


def record(p, earlier, carrier):
    def point(offset, count):
        return bytes(p.byte(PLAYER + offset + i) for i in range(count))

    def slot(offset):
        return p.byte(WEAPON + offset)

    active = slot(0) != 0 and slot(1) != 10
    size = p.byte(0xA4)
    # Two intrinsic durations, unsigned 24-bit XY extended to four
    # bytes, motion, animation, weapon state and the exact DMA list.
    return (struct.pack('<II', earlier, carrier) + point(4, 3) + b'\0' + point(7, 3) + b'\0'
            + point(26, 4) + point(0x5C, 2) + point(0x20, 2) + point(0x14, 2) + point(2, 2)
            + point(0x13, 1) + point(0x0F, 1) + point(0x17, 1) + point(0xA4, 1) + point(0x52, 1)
            + point(0x7D, 1) + point(0x35, 1) + point(0x57, 2) + point(0x82, 1) + point(0x8E, 2)
            + bytes((slot(23) & 127 if active else 255, active and slot(48) == 0,
                     bool(p.byte(0xA1)), p.byte(0xA2), p.byte(0x1F38), size))
            + bytes(p.byte(0x500 + i) for i in range(size)))


def player_miss(image, gate, visible):
    p = spawn(image)
    p.d = BODY
    p.p |= M | X
    for offset, value in ((14, int(visible)), (17, 0x2B), (39, 8)):
        p.put(BODY + offset, value)
    p.put(BODY + 32, 0xC2FE, 2)
    p.put(PLAYER + 0x8A, gate)
    p.put(PLAYER + 5, 420, 2)
    p.put(PLAYER + 8, 823, 2)
    p.put(PLAYER + 32, 0xB045, 2)
    p.trace = PlayerTrace(p)
    p.run(0x01BF5E, stop={0x01BF62}, limit=500)
    return sum(clocks(p)), p.trace.count(0x08D865), p.trace.count(0x08D764)


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Requires X2 USA")
class AirborneBurner(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game('X2')

    def test_release_visits_each_occupied_slot_before_allocating(self):
        for index in range(9):
            with self.subTest(index=index):
                p = launch(self.image, True, 1, 8)
                for earlier in range(index):
                    p.put(WEAPON + 64 * earlier, 1)
                self.assertEqual(dispatch(p), 30094 + index * 174)
                self.assertEqual(p.byte(WEAPON + 64 * index), 1)
                self.assertEqual(p.byte(PLAYER + 0x35), 1)

    def test_release_both_facings_and_both_charge_states(self):
        cases = (
            (True, 1, 8, "92936E48DF2D874E688CC6B142E3DBBA0D054874C3174845936758212865DFB8"),
            (True, 2, 10, "4F5C88F1719EA3FD66736A82BABBCD7F2B9479AB027F12131BCF6F7C7E50BD42"),
            (False, 1, 8, "6A376A488102913D6BD873D694703EBFABECA6010E685E200FC8FC79764E0EBA"),
            (False, 2, 10, "A173AF7A4DEEE9952E2D20E1F4F621A1754301A89DFFC9105C9A4DB5A6B9EF9A"),
        )
        for right, timer, phase, expected in cases:
            with self.subTest(right=right, timer=timer):
                p = launch(self.image, right, timer, phase)
                states = bytearray()
                for index in range(27):
                    cycles = visit(p, index, right)
                    states.extend(record(p, *cycles))
                    self.assertEqual(p.byte(PLAYER + 0x8A), 128 if 1 <= index <= 25 else 0)
                    self.assertEqual(p.byte(WEAPON), int(index < 26))
                    if index < 26:
                        self.assertEqual(p.byte(WEAPON + 48), index % 2 if index < 25 else 10)
                self.assertEqual(sha256(states).hexdigest().upper(), expected)

    def test_released_reploid_checks_the_player_gate_independently(self):
        for gate in (0, 1, 128, 255):
            self.assertEqual((264, 0, 0), player_miss(self.image, gate, False))
            self.assertEqual((414, 0, 1) if gate else (2796, 1, 1), player_miss(self.image, gate, True))

    def test_ba39_can_miss_horizontally_or_vertically(self):
        for x, right, duration in ((699, True, 4604), (625, False, 4518),
                                   (677, True, 5328), (666, False, 5296)):
            for mask in (0, 1, 10):
                with self.subTest(x=x, mask=mask):
                    result = weapon_search(self.image, False, x, 799, 0xBA39, 0, right, 0, mask)
                    self.assertEqual((2240 if mask else duration, 8, 2, int(mask == 0)), result)


if __name__ == '__main__':
    unittest.main()
