"""X1 capsule slots must resolve independently of the bytes to compare."""
import unittest

import movie_scene_actors_x1 as x1
import movie_scene_x1_capsule as capsule
import x1_port_replay as port


class CapsuleActorTests(unittest.TestCase):
    def test_six_capsule_producers_are_scoped_to_their_dispatcher(self):
        for pool, kind, code in (
            ('enemy', 'Effects.X1ArmorCapsuleHologramEffect', 0x5C),
            ('enemy', 'HUD.X1CapsulePortraitHUD', 0x5C),
            ('enemy', 'Effects.X1ArmorCapsuleOverlayEffect', 0x4E),
            ('effect', 'HUD.X1CapsuleDialogueHUD', 0x2A),
            ('effect', 'Effects.X1ArmorCapsuleParticleEffect', 0x37),
            ('effect', 'Effects.X1CapsuleCrystalEffect', 0x10)
        ):
            with self.subTest(kind=kind):
                owner = {'type': x1.CORE + kind}
                self.assertEqual(x1.dispatch(pool, owner), code)
                self.assertIsNone(x1.dispatch('effect' if pool == 'enemy' else 'enemy', owner))
                self.assertIsNone(x1.dispatch(pool, {'type': 'plugin.' + kind}))

    @staticmethod
    def observe(raw, tick, address, kind, location, image, details, direction=1):
        pool = 'effect' if kind in capsule.EFFECTS else 'enemy'
        start = tick * port.scene.SIZE + address
        slot = raw[start:start + (32 if pool == 'effect' else 64)]
        actor = dict(type=kind, position=location, visible=image is not None,
                     state=dict(alive=True, spawning=False, direction=direction),
                     animation=dict(frame=image), nativeActor=details)
        if x1.dispatch(pool, actor) != slot[10]:
            raise AssertionError(f'wrong actor at {tick} / {address:#06x}')
        return x1.measurements(pool, actor, slot)

    def test_first_dispatch_inherits_dead_animation_bytes_until_image_selection(self):
        raw = port.capture('opening')
        # The preceding owner left three ticks and a pointer at $B3A6.
        for tick, image, entry, remaining in [(2719, None, -1, 0), (2720, 1, 0, 9)]:
            fields = self.observe(raw, tick, 0xE68, capsule.CAPSULE, [0x09E0F900, 0x0270B800], image,
                                  dict(phase=2, animation=entry, entry=entry, animationRemaining=remaining))
            self.assertEqual('imageTimer' in fields, entry == 0)
            self.assertEqual('animationCursor' in fields, entry == 0)
            for key, (native, managed) in fields.items():
                self.assertEqual(native, managed, (key, tick))

    def test_world_and_hud_slots_have_independent_script_and_position_observations(self):
        raw = port.capture('capsule')
        cases = (
            (168, 0xEA8, capsule.HOLOGRAM, [165679360, 41572096], 6,
             dict(isPortrait=False, phase=2, animation=0, entry=0, animationRemaining=6,
                  blinkRemaining=2, blinkHidden=False), 'blinkRemaining'),
            (207, 0x1928, capsule.WINDOW, [162529280, 33554432], 0,
             dict(window='Opening', halfWidth=1, halfHeight=1), 'windowExtent'),
            (298, 0xEE8, capsule.PORTRAIT, [175112192, 37224448], 8,
             dict(isPortrait=True, phase=8, animation=4, entry=0, animationRemaining=3), 'portrait'),
            (975, 0x1928, capsule.PARTICLE, [165969920, 39817984], 12,
             dict(growthStage=1, phase=1, targetY=640, velocity=-1851), 'verticalVelocity'),
            (1203, 0xEA8, capsule.OVERLAY, [165679360, 37705472], 18,
             dict(reward=3, outbound=False, phase=2, entry=0, remaining=1), 'renderedImage'),
            (1421, 0x1928, capsule.CRYSTAL, [165707776, 41898240], 0,
             dict(crystal=True, entry=0, remaining=1), 'parameter'),
        )
        for tick, address, kind, pos, image, state, required in cases:
            with self.subTest(kind=kind):
                fields = self.observe(raw, tick, address, kind, pos, image, state, 4 if kind == capsule.OVERLAY else 1)
                self.assertIn(required, fields)
                for key, (native, managed) in fields.items():
                    self.assertIsNotNone(native, key)
                    self.assertEqual(native, managed, key)
                missing = self.observe(raw, tick, address, kind, pos, image, None)
                self.assertTrue(any(a != b for a, b in missing.values()))
                if 'animationCursor' in fields:
                    wrong = self.observe(raw, tick, address, kind, pos, image, dict(state, entry=255))
                    self.assertIsNone(wrong['animationCursor'][1])
                    self.assertIsNone(wrong['image'][1])
                    self.assertEqual(wrong['renderedImage'], (image, image))
