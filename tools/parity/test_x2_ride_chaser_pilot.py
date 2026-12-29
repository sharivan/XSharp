"""X2 USA mounted X and the three fixed armor followers."""

from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
from test_x2_bank02_vehicle import VEHICLE, dispatch, placed
from test_x2_crab_rematch import drain


PLAYER = 0x09D8
FOLLOWERS = (0x0AE8, 0x0B08, 0x0B28)


def start(cpu, equipment):
    cpu.d = PLAYER
    cpu.put(PLAYER, 0x0201, 2)
    cpu.put(0x1FD0, equipment)
    cpu.run(0x0895C8)


def mounted(cpu, tick, held=0, pressed=0):
    cpu.d = 0
    drain(cpu)
    cpu.put(0x09CC, tick)
    cpu.put(0x0A0E, held, 2)
    cpu.put(0x0A12, pressed, 2)
    cpu.run(0x00CE92, stop={0x00CEA8}, limit=12000)


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class RideChaserPilot(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.starts = {}
        for event, p in placed(load_game("X2")):
            dispatch(p, 0)
            dispatch(p, 1)
            cls.starts[event.index] = p

    def check_followers(self, p, mask):
        for i, slot in enumerate(FOLLOWERS):
            self.assertEqual(p.byte(slot), int(bool(mask & (2 << i))))
            if not p.byte(slot):
                continue
            copy = deepcopy(p)
            copy.d = slot
            copy.run(0x0182FA)
            self.assertEqual(copy.byte(slot + 22), 0x5D + i)
            for n in (14, 17, 23):
                self.assertEqual(copy.byte(slot + n), p.byte(PLAYER + n))
            for n in (5, 8):
                self.assertEqual(copy.word(slot + n), p.word(PLAYER + n))

    def test_every_equipment_mask_uses_the_same_boarding_pose(self):
        for mask in range(16):
            p = deepcopy(self.starts[15])
            start(p, mask)
            mounted(p, 2)
            self.assertEqual(p.byte(PLAYER + 22), 0x18 if mask & 1 else 0)
            self.assertEqual((p.byte(PLAYER + 23) & 127, p.byte(PLAYER + 19)), (104, 7))
            self.check_followers(p, mask)

    def test_turn_rebinds_before_the_hull_and_only_the_slope_restarts_the_lean(self):
        self.assertEqual(sorted(self.starts), [15, 68])
        for event, state in self.starts.items():
            p = deepcopy(state)
            start(p, 15)
            # Camera control stays fixed. The two original placements reach
            # different ground descriptors as the hull finishes its turn.
            for t in range(2, 78):
                mounted(p, t, held=0x0200 if t >= 20 else 0)
                self.assertEqual(p.byte(VEHICLE + 18), 4)
                self.assertEqual(p.byte(PLAYER + 17) & 64, 64 if t < 46 else 0)
                self.assertEqual(p.byte(VEHICLE + 51), 64 if t < 70 else 0)
                self.assertEqual(0x08B3AC in p.trace, t in (2, 23) or t == 70 and event == 68)
                if t < 23:
                    image, remaining = 104, 8 - (t - 1) % 8
                elif t < 70 or event == 15:
                    until, image = next((end, pose) for end, pose in (
                        (29, 104), (37, 107), (46, 108), (52, 108), (60, 107), (69, 104), (78, 104)) if end > t)
                    remaining = until - t
                else:
                    image, remaining = 104 if t < 77 else 106, 8 - (t - 69) % 8
                self.assertEqual((p.byte(PLAYER + 23) & 127, p.byte(PLAYER + 19)), (image, remaining))
                if t in (22, 23, 29, 37, 45, 46, 52, 60, 69, 70, 77):
                    self.check_followers(p, 15)

    def test_jump_restarts_the_reverse_sequence_independently_of_a_shot(self):
        for fire in (0, 0x4000):
            p = deepcopy(self.starts[15])
            start(p, 15)
            for t in range(2, 41):
                mounted(p, t, pressed=0x8000 | fire if t == 22 else 0)
                if t < 22:
                    continue
                self.assertEqual(p.byte(PLAYER + 0x7B), 0x7F)
                self.assertEqual(p.byte(PLAYER + 23) & 127, 105 if t < 29 else 106 if t < 37 else 104)
                self.assertEqual(p.byte(PLAYER + 19), 8 - (t - 21) % 8)


if __name__ == "__main__":
    unittest.main()
