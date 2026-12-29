"""Controlled CPU counterparts to Rt55JControlTests.

The player is stationary and has no contact descriptor. Each branch changes
one stimulus after the room's own admission. The digests cover initialized
body and claw visits. They do not cover the player, links or video output.
"""
from copy import deepcopy
import hashlib
import os
from pathlib import Path
import struct
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from test_x1_rt55j import BODY, CLAW, ROOM, PLAYER, Probe, Z, asm, effect_pool_full, fields, frame, select, weapon


def record(cpu, address, visit):
    """Little-endian words in the same order as Rt55JControlTests.Record."""
    return struct.pack("<14H", visit, cpu.byte(address + 10), cpu.byte(address + 1), cpu.byte(address + 2),
                       cpu.word(address + 5), cpu.byte(address + 4), cpu.word(address + 8), cpu.byte(address + 7),
                       cpu.word(address + 26), cpu.word(address + 28), cpu.byte(address + 19),
                       cpu.byte(address + 23) & 127, cpu.byte(address + 15), cpu.word(address + 20))


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "Set XSHARP_TEST_ROM_X1 for X1 USA")
class MotionTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cpu = Probe(asm.load_game("X1"), d=0, db=0x86)
        cpu.put(0x1F7A, 2)
        cpu.run(0x80BAD7, limit=500000)
        fields(cpu, ROOM, {0: 1, 10: 29})
        fields(cpu, ROOM, {5: 1536, 8: 320}, 2)
        fields(cpu, PLAYER, {5: 1584, 8: 416}, 2)
        cpu.put(0xBCF, 16)
        cpu.put(0x1E4D, 1536, 2)
        cpu.put(0x1E50, 256, 2)
        cpu.put(0x7F8316, 42)
        for tick in range(1, 363):
            frame(cpu, tick)
        cpu.put(0xBAD, 1664, 2)
        cls.start = cpu

    def verify(self, branch, last, count, expected):
        cpu = deepcopy(self.start)
        data = bytearray()
        for tick in range(363, last + 1):
            if tick == 409:
                if branch == "jump":
                    cpu.put(0xBA6, 31, 2)
                elif branch == "defeat":
                    cpu.put(BODY + 0x27, 1)
                    weapon(cpu, -20, 0)
                    effect_pool_full(cpu)
            if tick == 552 and branch == "throw":
                # Enter immediately after the contact service has accepted.
                select(cpu, CLAW)
                cpu.a = 1
                cpu.p &= ~Z
                cpu.run(0x81AE31)
            frame(cpu, tick)
            for address in (BODY, CLAW):
                if cpu.byte(address) and cpu.byte(address + 1):
                    data.extend(record(cpu, address, tick))
        self.assertEqual(len(data), count * 28)
        self.assertEqual(hashlib.sha256(data).hexdigest().upper(), expected)

    def test_return(self):
        self.verify("return", 638, 369, "7DEA995B92474B1CD675045CF8C73AB882302414B6D9FB477329E79D4457AA0F")

    def test_jump(self):
        self.verify("jump", 602, 240, "C8AFA59CA09D19B8F5AA4E3F4CC7266F6190F0672B18CBF64F9059FB1DF7CD78")

    def test_throw(self):
        self.verify("throw", 610, 290, "FF0BBD333B869119A170E5A024219DB08FD9AE1067E5837203095C9C22E9A3C0")

    def test_defeat(self):
        self.verify("defeat", 528, 166, "79A9218A07493570A560DF8A37DFC009D3BC4C9A79B69681577A1F722C9A5E36")


if __name__ == "__main__":
    unittest.main()
