import unittest

if __package__:
    from .x1_traffic_presentation import audit_traffic_presentation
else:
    from x1_traffic_presentation import audit_traffic_presentation


class TrafficPresentationTests(unittest.TestCase):
    def setUp(self):
        self.frame = bytearray(8192)
        self.slot = memoryview(self.frame)[0x1988:0x19A8]
        self.slot[:] = bytes.fromhex('01010000c008020057010980000081000024ff0540ae17830000ba0000027800')
        self.actor = dict(type='X1BossSmoke', effectSlot=3, Spawning=False, MarkedToRemove=False,
                          x=0x208C0 << 8, y=0x15700 << 8, sprite=dict(Visible=True, frame=0),
                          smoke=dict(Image=3, Remaining=5, Cursor=0xAE40, Flags=0, Mirrored=False))

    def test_first_moving_tick_compares_control_and_draw(self):
        self.assertEqual((1, 1, []), audit_traffic_presentation([self.actor], self.frame))
        for obj in (self.actor['smoke'], self.actor['sprite']):
            for field in obj:
                with self.subTest(field=field):
                    original = obj[field]
                    obj[field] = original ^ 1
                    self.assertTrue(audit_traffic_presentation([self.actor], self.frame)[2])
                    obj[field] = original
        self.slot[17] |= 64
        self.actor['smoke']['Mirrored'] = True
        self.assertEqual((1, 1, []), audit_traffic_presentation([self.actor], self.frame))

    def test_uninitialized_upload_hold_checks_position_and_identity_only(self):
        self.slot[1] = 0
        self.slot[22] = 0x4A
        self.actor.update(Spawning=True, smoke=None)
        self.assertEqual((1, 0, []), audit_traffic_presentation([self.actor], self.frame))
        for bad in ([], [self.actor, self.actor], [dict(self.actor, x=0)], [dict(self.actor, Spawning=False)]):
            self.assertTrue(audit_traffic_presentation(bad, self.frame)[2])

    def test_missing_native_assembly_is_rejected(self):
        self.slot[22] = 0
        with self.assertRaisesRegex(ValueError, 'Unknown smoke or armor trail'):
            audit_traffic_presentation([self.actor], self.frame)

    def test_terminal_dust_is_distinct_from_a_pending_removal(self):
        self.slot[11] = self.slot[14] = 0
        self.slot[15] = 128
        self.slot[19:24] = bytes.fromhex('0252ae179f')
        self.actor.update(type='RideArmorDust', sprite=dict(Visible=False, frame=5),
                          smoke=dict(Image=31, Remaining=2, Cursor=0xAE52, Flags=128, Mirrored=False))
        self.assertEqual((1, 0, []), audit_traffic_presentation([self.actor], self.frame))
        self.slot[0] = 0
        self.assertTrue(audit_traffic_presentation([self.actor], self.frame)[2])
        self.actor['MarkedToRemove'] = True
        self.assertEqual((0, 0, []), audit_traffic_presentation([self.actor], self.frame))

    def test_landing_keeps_its_slot_before_dust_and_jump_follows_the_armor(self):
        for kind, selector, assembly, image, timer, cursor in ((16, 11, 74, 29, 4, 0xC3D1),
                                                               (44, 12, 79, 34, 2, 0xC3E5)):
            self.slot[10:12] = bytes([kind, selector])
            self.slot[14] = 0
            self.slot[19:24] = bytes([timer, cursor & 255, cursor >> 8, assembly, image | 128])
            self.actor.update(type='IntroArmorTrail', sprite=dict(Visible=False, frame=image),
                              armorTrail=dict(Jump=kind == 44, Image=image, Remaining=timer, Cursor=cursor, Flags=0))
            self.assertEqual((1, 0, []), audit_traffic_presentation([self.actor], self.frame))
            self.actor['armorTrail']['Jump'] = kind != 44
            self.assertTrue(audit_traffic_presentation([self.actor], self.frame)[2])
