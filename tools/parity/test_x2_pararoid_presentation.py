"""X2 USA. Pararoid's floor wait and the order of the assembled robot."""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
from native_probe import X
from test_x2_bank01_handoffs import BODY, JUNK, advance, opening
from test_x2_pararoid_breakup import GUARD, SIDE, ARM, FAR_SIDE, FAR_ARM, FEET
from test_x2_pararoid_release import ARMOR, AUX
from test_x2_slidame_contact import PLAYER, fork


PARTS = (GUARD, SIDE, ARM, ARMOR, FAR_SIDE, FAR_ARM, FEET)
CAP = AUX + 64


def step(cpu, frame):
    for addr in range(0xE8, 0xEE):
        cpu.put(addr, 0)
    advance(cpu, frame)


def packed(cpu):
    """Consume all six submission lists, with a visible player between lists."""
    reader = fork(cpu)
    reader.d = 0
    reader.p &= ~X
    reader.put(PLAYER + 14, 0x81)
    order = []
    reader.run(0x00D291, stop=(0x00D29D,), hooks={0x00D42A: lambda p: order.append(p.x)})
    return tuple(order)


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class PararoidPresentation(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")

    def test_center_separates_the_two_arms_before_activation(self):
        cpu = opening(self.image)
        cpu.put(0x09DD, 2848, 2)
        step(cpu, 2194)
        self.assertEqual(cpu.word(BODY + 60), JUNK)
        self.assertEqual(cpu.byte(JUNK + 14), 0)
        self.assertEqual([cpu.word(d + 10) for d in PARTS],
                         [0x15, 0x215, 0x615, 0x414, 0x415, 0x815, 0xA15])
        self.assertEqual([cpu.byte(d + 18) for d in PARTS], [4] * 7)
        self.assertEqual([cpu.word(d + 10) for d in (AUX, CAP)], [0x614, 0xC15])
        for facing in (0, 0x40):
            cpu.put(JUNK + 17, facing)
            step(cpu, 2195)
            self.assertEqual(packed(cpu), (AUX, CAP, PLAYER, *PARTS))
            self.assertEqual([cpu.byte(d + 17) & 0x40 for d in PARTS], [facing] * 7)

    def test_settling_alternates_then_the_attachment_follows_the_center(self):
        cpu = opening(self.image)
        for frame in range(2197, 2563):
            step(cpu, frame)
            if frame < 2474:
                continue
            count = cpu.byte(BODY + 44)
            self.assertEqual(count, max(0, 2535 - frame) if frame >= 2475 else 0)
            visible = count == 0 or not cpu.byte(0x09CC) & 1
            if frame < 2536:
                self.assertEqual(packed(cpu), ((BODY,) if visible else ()) + (AUX, CAP, PLAYER, *PARTS))
                if frame >= 2475:
                    self.assertEqual((cpu.word(BODY + 5), cpu.word(BODY + 8)), (3017, 443))
            else:
                front = ((AUX,) if frame <= 2555 else ()) + ((CAP,) if frame <= 2561 else ())
                self.assertEqual(packed(cpu), (*front, PLAYER, *PARTS, BODY))
                self.assertEqual((cpu.word(BODY + 5), cpu.word(BODY + 8)), (3022, 444))
                self.assertEqual(cpu.byte(BODY + 18), 6)
                if AUX in front:
                    self.assertEqual(cpu.byte(AUX + 23) & 127, 6 + (frame >= 2541) + (frame >= 2547))
                if CAP in front:
                    self.assertEqual(cpu.byte(CAP + 23) & 127, 50 + (frame >= 2543) + (frame >= 2551))


if __name__ == "__main__":
    unittest.main()
