import unittest

if __package__:
    from .x1_intro_rescue_shot import audit_rescue_shot
else:
    from x1_intro_rescue_shot import audit_rescue_shot


class RescueShotTests(unittest.TestCase):
    def setUp(self):
        self.scene = bytearray(8192)
        self.slot = memoryview(self.scene)[0x1228:0x1268]
        self.slot[:24] = bytes.fromhex('01080400c0c61c00a4011c00e80e8100 ff6e000260ab0e00')
        self.shot = dict(phase=8, step=4, image=0, ticks=2)
        self.actor = dict(type='IntroRescueShot', MarkedToRemove=False, shotSlot=0x1228,
                          x=0x1cc6c0 << 8, y=420 << 16, Spawning=False,
                          sprite=dict(Visible=True, frame=0), rescueShot=self.shot)

    def test_transfer_does_not_hide_or_advance_the_impact(self):
        self.assertEqual((1, True), audit_rescue_shot([self.actor], self.scene))
        for field in self.shot:
            replacement = dict(self.shot)
            replacement[field] += 1
            self.assertFalse(audit_rescue_shot([dict(self.actor, rescueShot=replacement)], self.scene)[1])
        for change in (dict(x=7366 << 16), dict(y=421 << 16), dict(sprite=dict(Visible=False)),
                       dict(Spawning=True), dict(rescueShot=None), dict(shotSlot=0x1268)):
            self.assertFalse(audit_rescue_shot([dict(self.actor, **change)], self.scene)[1])

    def test_correct_controller_with_stuck_sprite_is_rejected(self):
        self.slot[23] = self.shot['image'] = 1
        self.assertEqual((1, False), audit_rescue_shot([self.actor], self.scene))
        self.actor['sprite']['frame'] = 1
        self.assertEqual((1, True), audit_rescue_shot([self.actor], self.scene))

    def test_allocation_ignores_only_stale_animation(self):
        self.slot[:24] = bytes.fromhex('01000000c0091c00a4011c00e80e0000 ff6c000158a80884')
        self.actor.update(x=0x1c09c0 << 8, Spawning=True, sprite=dict(Visible=False))
        self.shot.update(phase=0, step=0, image=0, ticks=0)
        self.assertEqual((1, True), audit_rescue_shot([self.actor], self.scene))
        self.actor['sprite']['Visible'] = True
        self.assertFalse(audit_rescue_shot([self.actor], self.scene)[1])

    def test_offscreen_slot_is_hidden_then_released(self):
        self.slot[:24] = bytes.fromhex('01080601c0731d00a4011c00e80e0000 ff6e000158ab0e06')
        self.shot.update(step=6, image=6, ticks=1)
        self.actor.update(x=0x1d73c0 << 8, sprite=dict(Visible=False, frame=6))
        self.assertEqual((1, True), audit_rescue_shot([self.actor], self.scene))
        self.assertEqual((1, False), audit_rescue_shot([], self.scene))
        self.slot[0] = 0
        self.assertEqual((0, False), audit_rescue_shot([self.actor], self.scene))
        self.actor['MarkedToRemove'] = True
        self.assertEqual((0, True), audit_rescue_shot([self.actor], self.scene))
