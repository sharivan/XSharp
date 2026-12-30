"""Bounded X3 USA palette, script-tick and pose-transfer timing controls."""
from itertools import product
import os
import unittest

from native_probe import Probe
from test_x2_airborne_buster_work import PlayerTrace, cost
from test_x3_task_resume import asm


def run(p, start):
    p.trace = PlayerTrace(p)
    p.run(start, limit=3000)
    return sum(cost(*op, after) for op, after in zip(p.trace.operations, p.trace[1:] + [p.pc]))


@unittest.skipUnless(os.path.isfile(os.environ.get("XSHARP_TEST_ROM_X3", "")), "Requires X3 USA")
class X3ActorDisplayWork(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X3")

    def blink(self, *, level=2, timer=1, next_pair=2, weapon=6, zero=0, chips=0, first=0, second=0,
              saber=0, health=32, logic=1):
        p = Probe(self.image, d=0x09D8, db=6)
        for offset, value in ((0x5B, level), (0x5A, timer), (0x82, next_pair), (0x33, weapon), (0xB6, zero),
                              (0x8E, first), (0x8F, second), (0xB7, saber), (0x27, health)):
            p.put(p.d + offset, value)
        p.put(0x1FD7, chips)
        p.put(0x09CC, logic)
        clocks = run(p, 0x04AF13)
        self.assertEqual(0x04AF66, p.trace[-1])
        self.assertEqual(0x09D8, p.d)
        copies = p.trace.count(0x01805B) + p.trace.count(0x01804A)
        self.assertEqual((copies * 16, copies), (p.trace.count(0x0180A2), p.trace.count(0x018083)))
        return clocks, p.byte(0x0A32), p.byte(0x0A5A), p.byte(0x09D3), copies

    def test_all_charge_pairs_and_weapon_selections(self):
        for pair in range(0, 16, 4):
            self.assertEqual((5724, 2, pair+2, 0, 1), self.blink(next_pair=pair, chips=255))
            for weapon, chips in product(range(0, 20, 2), (0xE0, 0xF0)):
                clocks = {0: 6156, 18: 6182}.get(weapon, 6102)
                override = int(weapon in (0, 18) and chips == 0xF0)
                self.assertEqual((clocks + override * 5044, 2, pair, 0, 1 + override),
                                 self.blink(next_pair=pair+2, weapon=weapon, chips=chips))
            self.assertEqual((5896, 2, pair, 0, 1), self.blink(next_pair=pair+2, zero=1, weapon=0, chips=255))

    def test_disabled_wrap_and_stored_attack_notification_gates(self):
        self.assertEqual((162, 1, 2, 0, 0), self.blink(level=0))
        self.assertEqual((222, 255, 2, 0, 0), self.blink(timer=0))
        self.assertEqual((222, 1, 2, 0, 0), self.blink(timer=2))
        for first, second, saber, health, logic, clocks, command in (
            (1, 1, 1, 32, 0, 268, 0), (0, 0, 0, 32, 0, 344, 0), (0, 1, 0, 128, 0, 408, 0),
            (0, 0, 1, 32, 1, 472, 0), (0, 1, 0, 1, 15, 472, 0),
            (0, 0, 1, 32, 16, 1010, 2), (0, 1, 0, 1, 0, 1010, 2),
        ):
            self.assertEqual((clocks, 1, 2, command, 0), self.blink(level=1, timer=2, first=first, second=second,
                                                                  saber=saber, health=health, logic=logic))

    def test_frame_timer_relative_word_and_low_byte_carry(self):
        for page, timer, loop, low in product((0xD00, 0xD18), (0, 1, 2), (0, 128), (0, 251, 252, 254, 255)):
            p = Probe(self.image, d=page, db=6)
            pointer = 0x1500 + low
            p.put(page + 0x0F, loop)
            p.put(page + 0x13, timer)
            p.put(page + 0x14, pointer, 2)
            p.put(page + 0x17, 44)
            # The synthetic table uses the low WRAM mirror in DB $3F.
            target = pointer if loop else pointer + 3
            if loop:
                p.put(pointer + 3, 0xFFFD, 2)
            p.put(target, 0x610206, 3)
            clocks = run(p, 0x04B94A)
            after = p.byte(page + 0x13), p.word(page + 0x14), p.byte(page + 0x0F), p.byte(page + 0x17)
            if timer != 1:
                self.assertEqual((232 if page & 255 else 226, ((timer-1) & 255, pointer, loop, 44)), (clocks, after))
            else:
                base = {(0, 0): 740, (0, 128): 836, (24, 0): 806, (24, 128): 914}[page & 255, loop]
                extra = {254: 6, 255: 12}.get(target & 255, 0)
                self.assertEqual((base + extra, (6, target, 2, 0xE1)), (clocks, after))

    def test_empty_pose_and_transfer_records(self):
        for page, entry in product((0xD00, 0xD18), (0x04BCA2, 0x04BC95)):
            times = (232, 944, 2026, 3126, 4226) if page & 255 else (226, 908, 1984, 3078, 4172)
            for count, clocks, units in zip(range(-1, 4), times, (250, 250, 252, 255, 2)):
                p = Probe(self.image, d=page, db=6)
                p.put(page + 0x17, 5 if count < 0 else 0x85)
                p.put(page + 0x31, 0x1400, 2)
                p.put(0x140A, 0x100, 2)
                p.put(0x1F38, 250)
                p.put(0xA4, 8)
                for i in range(count):
                    p.put(0x1500 + 6*i, 5+i)
                    p.put(0x1504 + 6*i, 0x8000 if i == count-1 else 0x11, 2)
                self.assertEqual(clocks + 38 * (entry == 0x04BC95), run(p, entry))
                self.assertEqual((5, 8 + 8 * max(0, count), units),
                                 (p.byte(page + 0x17), p.byte(0xA4), p.byte(0x1F38)))


if __name__ == "__main__":
    unittest.main()
