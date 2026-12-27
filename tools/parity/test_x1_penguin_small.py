"""Check small-effect guards against the independent Rev 1 memory fixture."""
from collections import Counter
from copy import deepcopy
import gzip
from pathlib import Path
import unittest

from audit_x1_penguin_small import verify_effects


class SmallEffectAuditTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        native = Path(__file__).resolve().parents[2] / 'docs/parity/penguin-stage-capsule/native/scene.bin.gz'
        cls.memory = gzip.decompress(native.read_bytes())

    def test_four_particle_burst_uses_distinct_records_and_exact_fractional_motion(self):
        # A real actor sample from the input-only stage replay. All four
        # launches share the phase and target but not the position or speed.
        launches = [(0x1928, 2532.5, 607.57421875, 7.23046875), (0x1948, 2535, 603.19140625, 3.19140625),
                    (0x1968, 2513, 605.08203125, 5.08203125), (0x1988, 2543, 608.76171875, 8.76171875)]
        rows = [dict(type='X1ArmorCapsuleParticleEffect', nativeSlot=slot, Alive=True, Spawning=False,
                     MarkedToRemove=False, x=x, y=y, vx=0, vy=vy, direction='LEFT', Visible=True,
                     capsuleParticle=dict(GrowthStage=1, Phase=1, TargetY=640, image=12))
                for slot, x, y, vy in launches]

        def verify(sprites):
            counts = Counter()
            verify_effects(self.memory, 975, {'frame': 975, 'actors': sprites}, counts)
            self.assertEqual(counts, {'X1ArmorCapsuleParticleEffect': 4})

        verify(rows)
        for change in (dict(vy=-7.23046875), dict(y=607.578125), dict(x=2532),
                       dict(nativeSlot=0x1948), dict(nativeSlot=-1), dict(Visible=False)):
            with self.subTest(change=change), self.assertRaises(ValueError):
                verify([dict(rows[0], **change), *rows[1:]])
        for key in ('GrowthStage', 'Phase', 'TargetY', 'image'):
            changed = deepcopy(rows)
            changed[3]['capsuleParticle'][key] += 1
            with self.subTest(key=key), self.assertRaises(ValueError):
                verify(changed)
        with self.assertRaises(ValueError):
            verify(rows[1:])
        with self.assertRaises(ValueError):
            verify([*rows, dict(rows[0], nativeSlot=0x19A8)])

    def test_hidden_crystal_still_owns_its_slot_and_script(self):
        actor = dict(type='X1CapsuleCrystalEffect', nativeSlot=0x1928, Alive=True, Spawning=False,
                     MarkedToRemove=False, x=2528.5, y=639.31640625, direction='RIGHT', Visible=False,
                     crystal=dict(Entry=0, Remaining=2, image=0))
        sample = dict(frame=1420, actors=[actor])
        verify_effects(self.memory, 1420, sample, Counter())
        for key in ('Entry', 'Remaining', 'image'):
            changed = deepcopy(sample)
            changed['actors'][0]['crystal'][key] += 1
            with self.subTest(key=key), self.assertRaises(ValueError):
                verify_effects(self.memory, 1420, changed, Counter())
        actor['MarkedToRemove'] = True
        with self.assertRaises(ValueError):
            verify_effects(self.memory, 1420, sample, Counter())


if __name__ == '__main__':
    unittest.main()
