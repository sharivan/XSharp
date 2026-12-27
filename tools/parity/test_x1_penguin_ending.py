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

    def test_rejects_early_activation_and_early_movement(self):
        for i, shot in ((302, self.shot(True, 0)), (303, self.shot(True, 1)),
                        (316, self.shot(True, 13)), (327, self.shot(True, 23))):
            with self.subTest(frame=i), self.assertRaises(ValueError):
                check_snow_shooter_shots(i, self.sample(i), [shot])
