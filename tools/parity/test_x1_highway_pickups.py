import unittest

from compare_x1_intro import audit_highway_recovery, audit_small_explosions


class HighwayPickupTests(unittest.TestCase):
    def setUp(self):
        self.frame = memoryview(bytearray(8192))
        self.z = self.frame[0x1628:0x1658]
        self.z[0], self.z[10] = 1, 1
        self.z[28:30] = bytes.fromhex('00 FB')
        self.drop = dict(type='BigAmmoRecover', MarkedToRemove=False, Spawning=True, x=0, y=0,
                         sprite=dict(vx=0, vy=-1280 << 8, frame=None),
                         recovery=dict(Collected=False, draws=None))
        self.crop = dict(left=81, top=148, width=14, height=14, pivotX=7, pivotY=14, mirrored=False)

    def test_uninitialized_speed_and_missing_or_extra_items(self):
        self.assertEqual((True, True), audit_highway_recovery([self.drop], self.frame))
        self.assertEqual((True, False), audit_highway_recovery([], self.frame))
        self.assertEqual((True, False), audit_highway_recovery([self.drop] * 2, self.frame))
        self.drop['sprite']['vy'] = 0
        self.assertEqual((True, False), audit_highway_recovery([self.drop], self.frame))
        self.z[0] = 0
        self.drop['type'] = 'BigHealthRecover'
        self.drop['recovery'] = None
        self.assertEqual((True, False), audit_highway_recovery([self.drop], self.frame))
        self.drop['MarkedToRemove'] = True
        self.assertEqual((False, True), audit_highway_recovery([self.drop], self.frame))

    def test_launch_skips_draw_but_pickup_keeps_last_pose(self):
        self.z[1], self.z[23] = 2, 0x81
        self.z[19:22] = bytes.fromhex('02 19 A8')
        self.drop['Spawning'] = False
        self.drop['sprite']['frame'] = 0
        self.assertEqual((True, True), audit_highway_recovery([self.drop], self.frame))
        self.drop['recovery']['draws'] = [self.crop]
        self.assertEqual((True, False), audit_highway_recovery([self.drop], self.frame))
        self.z[1], self.z[14] = 4, 0x81
        self.assertEqual((True, False), audit_highway_recovery([self.drop], self.frame))
        self.drop['recovery']['Collected'] = True
        self.assertEqual((True, True), audit_highway_recovery([self.drop], self.frame))
        self.crop['left'] += 16
        self.assertEqual((True, False), audit_highway_recovery([self.drop], self.frame))
        self.crop['left'] -= 16
        self.drop['sprite']['frame'] = 1
        self.assertEqual((True, False), audit_highway_recovery([self.drop], self.frame))

    def test_explosion_inherits_slot_fraction_and_visibility(self):
        z = self.frame[0x1928:0x1948]
        z[0], z[7], z[10], z[11], z[14] = 1, 0x20, 2, 5, 0x80
        z[19:22] = bytes.fromhex('01 5D A8')
        burst = dict(type='X1SmallExplosionEffect', MarkedToRemove=False, effectSlot=0, x=0,
                     y=0x20 << 8, FrameCounter=0, sprite=dict(Visible=True, frame=1))
        self.assertEqual((True, True), audit_small_explosions([burst], self.frame, visibility=True))
        burst['y'] = 0x9C << 8
        self.assertEqual((True, False), audit_small_explosions([burst], self.frame, visibility=True))
        burst['y'] = 0x20 << 8
        burst['sprite']['Visible'] = False
        self.assertEqual((True, False), audit_small_explosions([burst], self.frame, visibility=True))
