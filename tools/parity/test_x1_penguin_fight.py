"""Regression boundaries from the retained X1 Rev 1 Penguin Fight capture."""
import gzip
from pathlib import Path
import unittest

from audit_x1_penguin_fight import check_boss_slot, DefeatEffects, FIGHT_EXIT

NATIVE = Path(__file__).resolve().parents[2] / 'docs/parity/penguin-fight/native'


class PenguinDefeatTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.scene = gzip.decompress((NATIVE / 'scene.bin.gz').read_bytes())

    def slot(self, i):
        offset = i * 8192 + 0x0E68
        return self.scene[offset:offset+64]

    @staticmethod
    def body(visible):
        return dict(type='ChillPenguin', Alive=True, Spawning=False, MarkedToRemove=False,
                    nativeSlot=0x0E68, health=0, Visible=visible, direction='LEFT',
                    x=7837 + 16/256, y=428 + 53/256, vx=128/256, vy=543/256,
                    penguin=dict(state='DYING', animation='Dying', animationFrame=0))

    def test_lethal_hit_through_hidden_wait_and_teleport_exit(self):
        self.assertEqual(FIGHT_EXIT, 3147)
        self.assertEqual(self.slot(2171)[1], 4)
        for i in range(2172, FIGHT_EXIT + 1):
            slot = self.slot(i)
            if i < 2676:
                self.assertEqual(slot[19], 16)
                self.assertEqual(slot[23], 0x8B)
            actors = [self.body(i < 2546)] if i < 2676 else []
            check_boss_slot(i, slot, actors)

    def test_rejects_reset_velocity_or_missing_hidden_body(self):
        for i in (2172, 2173, 2232, 2233, 2545, 2546, 2675):
            body = self.body(i < 2546)
            for change in ({'vx': 0}, {'vy': 0}, {'y': body['y'] + 1/256},
                           {'Visible': not body['Visible']}, {'nativeSlot': 0x0EA8},
                           {'direction': 'RIGHT'}, {'MarkedToRemove': True}):
                with self.subTest(frame=i, change=change), self.assertRaises(ValueError):
                    check_boss_slot(i, self.slot(i), [body | change])
        with self.assertRaises(ValueError):
            check_boss_slot(2675, self.slot(2675), [])
        with self.assertRaises(ValueError):
            check_boss_slot(2676, self.slot(2676), [self.body(False)])

    def test_first_smoke_and_burst_check_drift_cursor_and_slot_ownership(self):
        first = self.scene[2233*8192:2234*8192]
        second = self.scene[2234*8192:2235*8192]
        smoke = dict(type='X1BossSmoke', Alive=True, Spawning=False, MarkedToRemove=False,
                     Visible=True, nativeSlot=0x1928, actorFrame=0, x=7822+201/256, y=424+165/256,
                     vx=186/256, vy=-2, smoke=dict(Image=3, Remaining=5, Cursor=0xAE40))
        burst = dict(type='X1SmallExplosionEffect', Alive=True, Spawning=False, MarkedToRemove=False,
                     Visible=True, nativeSlot=0x1948, actorFrame=0, x=7836+244/256, y=417+180/256)
        moved = smoke | dict(actorFrame=1, x=7823+131/256, y=422+165/256, vx=180/256,
                            smoke=dict(Image=3, Remaining=4, Cursor=0xAE40))
        later = burst | dict(actorFrame=1)
        effects = DefeatEffects()
        effects.check(2233, first, [smoke, burst])
        effects.check(2234, second, [moved, later])
        self.assertEqual((effects.samples, effects.exact_positions), (4, 4))
        for change in ({'actorFrame': 0}, {'nativeSlot': 0x1948}, {'Visible': False},
                       {'vx': 186/256}, {'x': moved['x'] - 1/256}, {'y': moved['y'] + 1/256},
                       {'smoke': smoke['smoke']}):
            effects = DefeatEffects()
            effects.check(2233, first, [smoke, burst])
            with self.subTest(change=change), self.assertRaises(ValueError):
                effects.check(2234, second, [moved | change, later])
        with self.assertRaises(ValueError):
            DefeatEffects().check(2233, first, [smoke])
