"""Mutation checks for the retained upgrade and stage-item memory fixtures."""
from collections import Counter
from copy import deepcopy
import gzip
from pathlib import Path
import unittest

from audit_x1_penguin_pickups import overlay_scripts, verify_overlays, verify_stage


class PenguinPickupAuditTests(unittest.TestCase):
    @staticmethod
    def memory(name):
        root = Path(__file__).resolve().parents[2] / 'docs/parity'
        return gzip.decompress((root / f'penguin-stage-{name}/native/scene.bin.gz').read_bytes())

    def test_part_switch_checks_script_and_both_hologram_fractions(self):
        memory = self.memory('capsule')
        scripts = overlay_scripts()
        sample = dict(frame=1232, actors=[dict(
            type='X1ArmorCapsuleOverlayEffect', nativeSlot=0xEA8, Alive=True, Spawning=False,
            MarkedToRemove=False, x=2528.06640625, y=575.33984375, direction='RIGHT', Visible=True,
            capsuleOverlay=dict(Reward=3, Outbound=False, Phase=2, Entry=22, Remaining=1, image=7))])
        counts = Counter()
        verify_overlays(memory, 1232, sample, scripts, counts)
        self.assertEqual(counts, {'incoming': 1})
        for key, value in dict(x=2528, y=575, Visible=False, nativeSlot=0, direction='LEFT').items():
            changed = deepcopy(sample)
            changed['actors'][0][key] = value
            with self.subTest(key=key), self.assertRaises(ValueError):
                verify_overlays(memory, 1232, changed, scripts, Counter())
        for key in sample['actors'][0]['capsuleOverlay']:
            changed = deepcopy(sample)
            changed['actors'][0]['capsuleOverlay'][key] += 1
            with self.subTest(key=key), self.assertRaises(ValueError):
                verify_overlays(memory, 1232, changed, scripts, Counter())

    def test_first_supported_ammo_visit_and_persistent_stage_marker(self):
        memory = self.memory('ride-armor')
        marker = dict(nativeSlot=0x1628, type='X1StageSlotMarker', Alive=True, Spawning=False,
                      x=3008, y=640.27734375, link=0xFACF)
        ammo = dict(nativeSlot=0x1658, type='BigAmmoRecover', Alive=True, Spawning=False,
                    x=5648, y=601.546875, vx=0, vy=55 / 256, submitted=True, collected=False, frame=1)
        sample = dict(frame=345, stageSlots=[marker, ammo])
        counts = Counter()
        verify_stage(memory, 345, sample, counts)
        self.assertEqual(counts, {'X1StageSlotMarker': 1, 'BigAmmoRecover': 1})
        for key, value in dict(y=601, vy=0, frame=0, Alive=False, submitted=False, collected=True,
                               nativeSlot=0x1628, type='HeartTank').items():
            changed = deepcopy(sample)
            changed['stageSlots'][1][key] = value
            with self.subTest(key=key), self.assertRaises(ValueError):
                verify_stage(memory, 345, changed, Counter())
        for owners in ([ammo], [marker], [marker, marker, ammo], [dict(marker, link=0), ammo]):
            with self.assertRaises(ValueError):
                verify_stage(memory, 345, dict(sample, stageSlots=owners), Counter())


if __name__ == '__main__':
    unittest.main()
