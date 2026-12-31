"""Measure the first intact Garakuta Robot layer on the X2 USA stage foreground."""
from hashlib import sha256
import os
from struct import pack
import unittest

from annotated_routines import load_game
from test_x2_disk_boy_guard import BODY, PLAYER, clocks, pair, reset


# Motion, draw/receiver bits, animation, OBJ attributes, velocity and gravity.
GARAKUTA = (4, 5, 6, 7, 8, 9, 14, 15, 17, 19, 20, 21, 23, 26, 27, 28, 29, 30)


@unittest.skipUnless(os.getenv("XSHARP_TEST_ROM_X2"), "Supply the X2 USA image")
class GarakutaWork(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")

    def test_camera_rejection_then_placement_release(self):
        for x, y, decision in ((2401, 336, 514), (2210, 481, 662), (2210, 128, 662), (2016, 336, 514)):
            for link in (0, 0xFB22):
                with self.subTest(x=x, y=y, link=link):
                    cpu = pair(self.image, camera=(x, y))
                    cpu.put(BODY+10, 0x16)
                    cpu.put(BODY+1, 2)
                    cpu.put(BODY+5, 2336, 2)
                    cpu.put(BODY+8, 416, 2)
                    cpu.put(BODY+12, link, 2)
                    for state, cost in ((4, decision), (0, 764 if link else 616)):
                        reset(cpu)
                        cpu.d = BODY
                        cpu.run(0x07A3D5, limit=10000)
                        self.assertEqual((cpu.byte(BODY+1), sum(clocks(cpu))), (state, cost))

    def test_fractions_landing_and_pursuit_turns(self):
        cases = (
            (2230, 128, 32, False, "9cf6549873d5181373acc91bd6faf79cad12bd3301b6fa55e6d3300d6a6fb278"),
            (2455, 128, 32, False, "d7a293ae6b8afb24a0375a0b0a685ef418cbfdb2a1badffb5c2a03b317497276"),
            (2230, 0, 0, False, "0c5e1e758d0625e008aa9d055ec47ab890f60a782e5dbacc65f55b92de16c946"),
            (2455, 0, 0, False, "8f9242ff586febafcf7434f76961480629168193285c465c6ca9c658d54cd998"),
            (2230, 255, 230, True, "d3fdb777fe4f402ba45c5cffbef4a2159ba54dba5abde08aaf39568007e3975f"),
            (2455, 255, 230, True, "02b49b49b4d6a8b08fad8a0221d770df4d40bcaab358d4521d8c08b7fc5c7614"),
        )
        for px, fx, fy, change, expected in cases:
            with self.subTest(player=px, x=fx, y=fy, turn=change):
                cpu = pair(self.image, player_x=px, camera=(2200, 336))
                cpu.put(BODY+4, fx)
                cpu.put(BODY+5, 2336, 2)
                cpu.put(BODY+7, fy)
                cpu.put(BODY+8, 416, 2)
                cpu.put(BODY+10, 0x16)
                cpu.put(PLAYER+8, 350, 2)
                cpu.put(0x7F8300 + cpu.byte(0x06A34E + 2*0x15), 0x2D)
                trace = sha256()
                for counter in range(186, 211):
                    if change and counter == 190:
                        cpu.put(PLAYER+5, 2455 if px == 2230 else 2230, 2)
                    reset(cpu)
                    cpu.put(0x09CC, counter)
                    cpu.put(0x1F2E, 0)
                    # $D1C1 preserves contact eligibility and saves both
                    # integer coordinates before the long handler.
                    cpu.put(BODY+14, cpu.byte(BODY+14) & 1)
                    cpu.put(BODY+34, cpu.word(BODY+5), 2)
                    cpu.put(BODY+36, cpu.word(BODY+8), 2)
                    cpu.d = BODY
                    cpu.run(0x07A3D5, limit=10000)
                    trace.update(pack("<H", 62 + sum(clocks(cpu)) + 42))
                    trace.update(bytes(cpu.byte(BODY+i) for i in GARAKUTA))
                self.assertEqual(trace.hexdigest(), expected)


if __name__ == "__main__":
    unittest.main()
