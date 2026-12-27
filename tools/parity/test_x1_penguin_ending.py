"""The pending and active $23 projectile in Penguin Stage ending."""
import gzip
from pathlib import Path
import unittest

from audit_x1_penguin_ending import check_snow_shooter_shots

NATIVE = Path(__file__).resolve().parents[2] / 'docs/parity/penguin-stage-ending/native'


class PenguinEndingShotTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.scene = gzip.decompress((NATIVE / 'scene.bin.gz').read_bytes())

    def sample(self, i):
        return self.scene[i*8192:(i+1)*8192]

    @staticmethod
    def shot(active, steps):
        return dict(type='SnowShooterShot', Alive=active, Spawning=not active,
                    MarkedToRemove=False, Visible=active, nativeSlot=0x1428,
                    health=2, direction='LEFT', x=6750-4*steps, y=589, vx=-4, vy=0)

    def test_allocation_initialization_motion_and_departure(self):
        for i in range(301, 329):
            steps = max(0, i-303) - int(i >= 316)
            actors = [self.shot(i >= 303, steps)] if 302 <= i < 327 else []
            check_snow_shooter_shots(i, self.sample(i), actors)

        # +$05 is still present after the slot is cleared. The projectile
        # crosses the -32 margin relative to the previous gameplay camera.
        for i, relative_x in ((326, -31), (327, -35)):
            x = int.from_bytes(self.sample(i)[0x142D:0x142F], 'little')
            camera = int.from_bytes(self.sample(326)[0x1E4D:0x1E4F], 'little')
            self.assertEqual(x - camera, relative_x)

    def test_suspended_obj_pass_keeps_the_previous_weapon_words(self):
        def word(data, address):
            return int.from_bytes(data[address:address+2], 'little')

        interrupted, impacts = [], []
        for i in range(1, len(self.scene) // 8192):
            previous, current = self.sample(i-1), self.sample(i)
            held = current[0xB9B] == previous[0xB9B]
            # Rev 1 stage return and OBJ list builder. The decoder hold at
            # 72 and the already-yielded task at 527 have a different stack.
            if previous[0x30] == 3:
                self.assertTrue(held)
                self.assertEqual((0x9AA5, 0xD58D), (word(previous, 0x13A), word(previous, 0x136)))
                self.assertEqual((255, 0, 0, 0, 0), tuple(previous[p] for p in (0xB9D, 0x40, 0x90, 0xA0, 0xF4)))
                self.assertEqual((2, 1, 0), (current[0x30], current[0x31], current[0xB9D]))
                self.assertEqual((previous[0xB9E] + 1) & 255, current[0xB9E])
                self.assertEqual(previous[0xB9C], current[0xB9C])
                self.assertEqual(previous[0xBA8:0x1D08], current[0xBA8:0x1D08])
                self.assertEqual(previous[0x1E48:0x1E78], current[0x1E48:0x1E78])
                interrupted.append((i, previous[0x0C], previous[0xE4], current[0xE3]))

            # $80:D439 samples the previous integer origin before $81:A3D9
            # moves the semi-charge to contact. Repeated video samples do
            # not consume an impact tick or run the weapon pass again.
            if held:
                continue
            for p in range(0x1228, 0x1428, 64):
                if (current[p] == 0 or current[p+10] != 1 or current[p+1] != 8 or
                        current[p+2] not in (2, 4) or current[p+0x30] != 2):
                    continue
                self.assertEqual((word(previous, p+5), word(previous, p+8)),
                                 (word(current, p+0x22), word(current, p+0x24)))
                self.assertEqual((word(current, p+0x33), word(current, p+0x35)),
                                 (word(current, p+5), word(current, p+8)))
                impacts.append(i)

        self.assertEqual([(286, 1, 72, 73), (290, 8, 63, 71), (292, 7, 52, 68),
                          (316, 0, 56, 56), (371, 2, 49, 51), (382, 5, 54, 59)], interrupted)
        self.assertEqual([282, 283, 284, 285, 287, 288, 289, 291, 293, 294,
                          *range(395, 405), *range(474, 484)], impacts)

    def test_rejects_early_activation_and_early_movement(self):
        for i, shot in ((302, self.shot(True, 0)), (303, self.shot(True, 1)),
                        (316, self.shot(True, 13)), (327, self.shot(True, 23))):
            with self.subTest(frame=i), self.assertRaises(ValueError):
                check_snow_shooter_shots(i, self.sample(i), [shot])
