import unittest

from x1_highway_effects import ImportedBeeImpactAudit, audit_highway_effects, audit_bee_impacts, audit_impact_debris, audit_bee_bursts


class ImportedBeeImpactTests(unittest.TestCase):
    def setUp(self):
        # The last invisible deck impact crosses into the falling floor snapshot.
        self.frame = memoryview(bytearray(8192))
        self.z = self.frame[0x1948:0x1968]
        self.z[:] = bytes.fromhex('01010000c0140d885002220400fa000000340005aeae179800002812c0017800')
        self.audit = ImportedBeeImpactAudit(self.frame)
        self.z[19] = 4
        self.fx = dict(Imported=True, Debris=False, Variant=4, Sheet=0x17, Image=24, Timer=4,
                       Visible=False, Attributes=0x34, Palette=0, Cursor=0xAEAE, AnimationFlags=0,
                       Gravity=0x78)
        self.actor = dict(type='HighwayCollapseEffect', effectSlot=1, Spawning=False,
                          MarkedToRemove=False, x=0x0D14C0 << 8, y=0x025088 << 8, highwayEffect=self.fx,
                          sprite=dict(vx=0x1228 << 8, vy=0x01C0 << 8))

    def test_live_reservations_require_the_slot_and_catch_extras(self):
        self.fx['Imported'] = False
        self.assertTrue(all(audit_bee_impacts([self.actor], self.frame).values()))
        self.assertFalse(audit_bee_impacts([], self.frame)['beeImpactLifetime'])
        self.assertFalse(audit_bee_impacts([self.actor, self.actor], self.frame)['beeImpactLifetime'])
        self.z[0] = 0
        self.assertFalse(audit_bee_impacts([self.actor], self.frame)['beeImpactLifetime'])
        self.assertIsNone(audit_bee_impacts([], self.frame))

    def test_debris_that_retires_on_birth_must_still_write_its_final_motion(self):
        import base64
        previous = bytes(self.frame)
        self.frame[0xB9C] = 1
        self.z[:] = bytes.fromhex('00000000c02d0d485202250500000000002800018ebe368600000002b8004800')
        part = dict(type='HighwayImpactDebris', MarkedToRemove=True, effectSlot=1,
                    highwayImpactDebris=dict(Kind=0x25, Variant=5))
        data = bytearray(31 * 12)
        data[12:24] = bytes.fromhex('01c02d0d4852020002b80048')
        for offset in range(12):
            with self.subTest(offset=offset):
                sample = dict(entities=[part], releasedEffects=base64.b64encode(data))
                self.assertTrue(audit_impact_debris(sample, self.frame, previous)['impactDebrisRetirement'])
                data[offset + 12] ^= 1
                sample['releasedEffects'] = base64.b64encode(data)
                self.assertFalse(audit_impact_debris(sample, self.frame, previous)['impactDebrisRetirement'])
                data[offset + 12] ^= 1
        for actors in ([], [part, part], [dict(part, effectSlot=2)],
                       [dict(part, highwayImpactDebris=dict(Kind=0x24, Variant=5))],
                       [dict(part, highwayImpactDebris=dict(Kind=0x25, Variant=4))]):
            sample = dict(entities=actors, releasedEffects=base64.b64encode(data))
            self.assertFalse(audit_impact_debris(sample, self.frame, previous)['impactDebrisRetirement'])
        sample = dict(entities=[part], releasedEffects=base64.b64encode(data))
        self.assertIsNone(audit_impact_debris(sample, self.frame, self.frame))
        self.assertFalse(audit_impact_debris(sample, previous, self.frame)['impactDebrisRetirement'])

    def test_late_burst_after_wreck_retired_is_detected(self):
        self.z[0], self.z[10], self.z[11] = 1, 0x22, 4
        burst = dict(type='X1SmallExplosionEffect', effectSlot=0, MarkedToRemove=False,
                     x=0, y=0, sprite=dict(Visible=False))
        self.assertIsNone(audit_bee_bursts([], self.frame))
        self.assertFalse(audit_bee_bursts([burst], self.frame)['beeBurstSlotMotion'])

    def test_invisible_effect_keeps_animation_and_unused_velocity(self):
        self.assertEqual(self.audit([self.actor], self.frame), dict(
            importedBeeImpactLifetime=True, importedBeeImpactMotion=True,
            importedBeeImpactAnimation=True, importedBeeImpactRetention=True))
        for obj, keys, metric in [
                (self.actor, ('effectSlot', 'Spawning'), 'Lifetime'),
                (self.fx, ('Variant', 'Debris'), 'Lifetime'),
                (self.actor, ('x', 'y'), 'Motion'),
                (self.actor['sprite'], ('vx', 'vy'), 'Retention'),
                (self.fx, ('Gravity',), 'Retention'),
                (self.fx, ('Sheet', 'Image', 'Timer', 'Visible', 'Attributes', 'Palette',
                           'Cursor', 'AnimationFlags'), 'Animation')]:
            for key in keys:
                with self.subTest(key=key):
                    before = obj[key]
                    obj[key] = before + 1
                    self.assertFalse(self.audit([self.actor], self.frame)['importedBeeImpact' + metric])
                    obj[key] = before
        self.z[24] = self.fx['Palette'] = 7
        self.z[27] = 0xFF
        self.actor['sprite']['vx'] = -216 << 8
        self.assertTrue(all(self.audit([self.actor], self.frame).values()))

    def test_missing_early_removal_duplicate_and_late_retirement(self):
        for actual in ([], [dict(self.actor, MarkedToRemove=True)], [self.actor, self.actor]):
            self.assertFalse(self.audit(actual, self.frame)['importedBeeImpactLifetime'])
        self.z[0] = self.z[1] = 0  # $82:8398 leaves kind, selector and coordinates intact.
        for _ in range(2):
            self.assertEqual(self.audit([self.actor], self.frame), dict(importedBeeImpactLifetime=False))
        self.assertIsNone(self.audit([], self.frame))

    def test_first_vacant_frame_counts_once_and_same_slot_reuse_does_not_count(self):
        self.z[0] = self.z[1] = 0
        self.actor['MarkedToRemove'] = True
        self.assertEqual(self.audit([self.actor], self.frame), dict(importedBeeImpactLifetime=True))
        self.z[0] = self.z[1] = 1
        self.actor['MarkedToRemove'] = self.fx['Imported'] = False
        self.assertIsNone(self.audit([self.actor], self.frame))

    def test_new_emission_cannot_substitute_for_an_import_or_extend_its_lifetime(self):
        self.fx['Imported'] = False
        self.assertFalse(self.audit([self.actor], self.frame)['importedBeeImpactLifetime'])
        self.z[10] = 0x23  # New debris in exactly the same slot with the same variant.
        self.fx['Debris'] = True
        self.assertEqual(self.audit([self.actor], self.frame), dict(importedBeeImpactLifetime=True))
        self.assertIsNone(self.audit([self.actor], self.frame))

    def test_skip_continuous_replay_and_impacts_absent_from_snapshot(self):
        self.assertIsNone(ImportedBeeImpactAudit(None)([self.actor], self.frame))
        audit = ImportedBeeImpactAudit(bytearray(8192))
        self.fx['Imported'] = False
        self.assertIsNone(audit([self.actor], self.frame))

    def test_other_imported_effects_belong_to_their_own_audits(self):
        for kind, variant in [(0x22, 2), (0x23, 4)]:
            self.z[10], self.z[11] = kind, variant
            self.fx.update(Variant=variant, Debris=kind == 0x23)
            audit = ImportedBeeImpactAudit(self.frame)
            self.assertIsNone(audit([self.actor], self.frame))


class HighwayEffectsTests(unittest.TestCase):
    def setUp(self):
        # Falling floor frame 347. $1928 is stationary with inherited speed.
        # $1948 draws immediately and $1968 skips its first draw.
        self.scene = bytearray(8192)
        self.scene[0x1928:0x1988] = bytes.fromhex(
            '0101000000900f20820122020bfb81000034000262ae17880000000000072000'
            '01010000c07f0fd06f01230400fa8180002e0007aabe3782400000ffb8024800'
            '01010000e0810f777301230500fa0080002e0007afbe37834000e001c9023700')

        def effect(slot, variant, x, y, vx, vy, image, gravity, cursor):
            return dict(type='HighwayCollapseEffect', effectSlot=slot, Spawning=False,
                        MarkedToRemove=False, x=x * 256, y=y * 256,
                        sprite=dict(vx=vx * 256, vy=vy * 256),
                        highwayEffect=dict(Debris=slot != 0, Variant=variant, Image=image,
                                           Timer=7 if slot else 2, Visible=slot != 2, Gravity=gravity,
                                           Cursor=cursor, AnimationFlags=128 if slot else 0))

        self.dust = effect(0, 2, 1019904, 98848, 0, 0, 8, 0, 0xAE62)
        self.left = effect(1, 4, 1015744, 94160, -256, 696, 2, 72, 0xBEAA)
        self.right = effect(2, 5, 1016288, 95095, 480, 713, 3, 55, 0xBEAF)
        self.actors = [self.right, self.dust, self.left]

    def score(self):
        return audit_highway_effects(self.actors, memoryview(self.scene))

    def test_each_slot_including_invisible_debris_requires_exact_motion_and_clock(self):
        self.assertEqual(self.score(), dict(highwayEffectMotion=True, highwayDebrisVelocity=True,
                                           highwayEffectAnimation=True))
        for actor in self.actors:
            detail = actor['highwayEffect']
            for obj, keys, metric in [
                    (actor, ('effectSlot', 'x', 'y'), 'highwayEffectMotion'),
                    (detail, ('Variant',), 'highwayEffectMotion'),
                    (detail, ('Image', 'Timer', 'Cursor', 'AnimationFlags'), 'highwayEffectAnimation')]:
                for key in keys:
                    with self.subTest(slot=actor['effectSlot'], key=key):
                        obj[key] += 1
                        self.assertFalse(self.score()[metric])
                        obj[key] -= 1
            detail['Visible'] = not detail['Visible']
            self.assertFalse(self.score()['highwayEffectAnimation'])
            detail['Visible'] = not detail['Visible']
        self.scene[0x1968 + 14] = 1
        self.assertTrue(self.score()['highwayEffectAnimation'])
        self.scene[0x1968 + 14] = 0x81
        self.assertFalse(self.score()['highwayEffectAnimation'])

    def test_debris_uses_signed_speed_and_gravity_but_stationary_dust_does_not_integrate(self):
        for obj, key in [(self.right['sprite'], 'vy'), (self.left['sprite'], 'vx'),
                         (self.left['highwayEffect'], 'Gravity')]:
            obj[key] += 1
            self.assertFalse(self.score()['highwayDebrisVelocity'])
            obj[key] -= 1
        self.assertTrue(all(self.score().values()))

    def test_birth_compares_reservation_but_skips_previous_owners_animation(self):
        self.scene[0x1929] = 0
        self.assertFalse(self.score()['highwayEffectMotion'])
        self.dust['Spawning'] = True
        self.dust['highwayEffect']['Image'] = 31
        self.assertTrue(all(self.score().values()))

    def test_extra_or_retiring_effects_cannot_hide_roster_errors(self):
        self.actors.append(self.right)
        self.assertFalse(self.score()['highwayEffectMotion'])
        self.actors.pop()
        self.right['MarkedToRemove'] = True
        self.assertFalse(self.score()['highwayEffectMotion'])
        self.scene[0x1968] = 0
        self.assertTrue(all(self.score().values()))
        self.actors.clear()
        self.assertFalse(self.score()['highwayEffectMotion'])
        self.scene[0x1928] = self.scene[0x1948] = 0
        self.assertIsNone(self.score())
        self.actors.append(self.left)
        self.assertFalse(self.score()['highwayEffectMotion'])

    def test_bee_blader_deck_impacts_and_other_effect_slots_are_out_of_scope(self):
        self.scene[0x1948 + 10] = 0x21
        self.scene[0x1968 + 10] = 0x25
        self.actors = [self.dust, dict(type='HighwayCar')]
        for variant in (3, 4):
            self.scene[0x1928 + 11] = variant
            self.dust['highwayEffect']['Variant'] = variant
            self.assertIsNone(self.score())


if __name__ == '__main__':
    unittest.main()
