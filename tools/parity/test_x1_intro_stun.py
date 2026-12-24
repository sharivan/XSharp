import unittest

if __package__:
    from .x1_intro_stun import audit_stun
else:
    from x1_intro_stun import audit_stun


def shot(slot, x, y, *, spawning=False, attached=False, visible=True, cell=0):
    return dict(type='IntroStunShot', MarkedToRemove=False, Spawning=spawning,
                stunSlot=slot, stunAttached=attached, x=x << 8, y=y << 8,
                sprite=dict(Visible=visible, CurrentAnimationIndex=int(attached), frame=cell))


class StunTests(unittest.TestCase):
    def setUp(self):
        self.scene = bytearray(8192)
        self.first = memoryview(self.scene)[0x1428:0x1440]
        self.second = memoryview(self.scene)[0x1468:0x1480]

    def test_both_rounds_are_hidden_during_allocation_and_initialization(self):
        # Vile clip, first 24 bytes of each $16 slot. Allocation still
        # contains the previous occupant's animation data.
        for frame, slot, native, actor in (
                (692, self.first, '01000000286d1d9880011600680e00000100000878b32180',
                 shot(0x1428, 0x1D6D28, 0x18098, spawning=True, visible=False)),
                (693, self.first, '01010000286d1d9880011600680e00000129000255c752b5',
                 shot(0x1428, 0x1D6D28, 0x18098, visible=False)),
                (792, self.second, '0100000028fa1c5880011600a80e00000000000878b32180',
                 shot(0x1468, 0x1CFA28, 0x18058, spawning=True, visible=False)),
                (793, self.second, '0101000028fa1c5880011600a80e00000029000255c752b5',
                 shot(0x1468, 0x1CFA28, 0x18058, visible=False))):
            with self.subTest(frame=frame):
                self.first[0] = 0
                slot[:] = bytes.fromhex(native)
                self.assertEqual((1, True), audit_stun([actor], self.scene))
                self.assertEqual((1, False), audit_stun([dict(actor, sprite=dict(Visible=True))], self.scene))
                self.assertEqual((1, False), audit_stun([dict(actor, Spawning=not actor['Spawning'])], self.scene))
                self.assertEqual((1, False), audit_stun([], self.scene))

    def test_first_movement_and_attachment_are_distinct(self):
        for frame, native, actor in (
                (694, '01010000336b1dfb80011600680e81000129000155c752b5',
                 shot(0x1428, 0x1D6B33, 0x180FB)),
                (780, '01010000e5c21c3da2011600680e81800129000158c752b6',
                 shot(0x1428, 0x1CC2E5, 0x1A23D, cell=1)),
                (781, '01010200f0c01ca0a2011600680e8100012900015dc752b7',
                 shot(0x1428, 0x1CC0F0, 0x1A2A0, attached=True))):
            with self.subTest(frame=frame):
                self.first[:] = bytes.fromhex(native)
                self.assertEqual((1, True), audit_stun([actor], self.scene))
                for change in (dict(x=actor['x'] + 1), dict(y=actor['y'] - 1), dict(sprite=dict(Visible=False)),
                               dict(stunAttached=not actor['stunAttached']), dict(stunSlot=None)):
                    self.assertEqual((1, False), audit_stun([dict(actor, **change)], self.scene))

    def test_attached_and_flying_shots_keep_separate_slots(self):
        # 794. Both are drawn, but only the first is attached.
        self.first[:] = bytes.fromhex('01010200f0ac1ca0aa011600680e81000129000260c752b8')
        self.second[:] = bytes.fromhex('0101000050f81c1b81011600a80e81000029000155c752b5')
        first = shot(0x1428, 0x1CACF0, 0x1AAA0, attached=True, cell=1)
        second = shot(0x1468, 0x1CF850, 0x1811B)
        self.assertEqual((2, True), audit_stun([second, first], self.scene))
        self.assertEqual((2, False), audit_stun([first, first], self.scene))
        for key, wrong in (('frame', 0), ('CurrentAnimationIndex', 0)):
            mismatch = dict(first, sprite=dict(first['sprite'], **{key: wrong}))
            self.assertEqual((2, False), audit_stun([mismatch, second], self.scene))
        swapped = [dict(first, stunSlot=0x1468), dict(second, stunSlot=0x1428)]
        self.assertEqual((2, False), audit_stun(swapped, self.scene))

    def test_offscreen_round_stays_allocated_until_release(self):
        last = shot(0x1468, 0x1BE1E8, 0x1F420, visible=False)
        for frame, native, actor in (
                (927, '0101000018031c6ae6011600a80e81800029000258c752b6',
                 shot(0x1468, 0x1C0318, 0x1E66A, cell=1)),
                (928, '0101000040011c2de7011600a80e00800029000158c752b6',
                 shot(0x1468, 0x1C0140, 0x1E72D, visible=False, cell=1)),
                (945, '01010000e8e11b20f4011600a80e00000029000255c752b5', last)):
            with self.subTest(frame=frame):
                self.second[:] = bytes.fromhex(native)
                self.assertEqual((1, True), audit_stun([actor], self.scene))
                self.assertEqual((1, False), audit_stun([], self.scene))
        self.second[:] = bytes.fromhex('00000000e8e11b20f4011600a80e00000029000255c752b5')
        self.assertEqual((0, False), audit_stun([last], self.scene))
        self.assertEqual((0, True), audit_stun([dict(last, MarkedToRemove=True)], self.scene))

    def test_attached_round_released_on_rescue(self):
        # 1547 and 1548. The inactive slot still contains the same ID and coordinates.
        self.first[:] = bytes.fromhex('01010200f0a21ca0a1011600680e81800129000163c752b9')
        first = shot(0x1428, 0x1CA2F0, 0x1A1A0, attached=True, cell=2)
        self.assertEqual((1, True), audit_stun([first], self.scene))
        self.first[:] = bytes.fromhex('00000000f0a21ca0a1011600680e00000129000163c752b9')
        self.assertEqual((0, False), audit_stun([first], self.scene))
        self.assertEqual((0, True), audit_stun([], self.scene))

    def test_only_active_enemy_shots_are_compared(self):
        self.first[:] = bytes.fromhex('01010000336b1dfb80011600680e81000129000155c752b5')
        self.scene[0x1228:0x1240] = self.first
        self.first[10] = 0x0B
        self.assertEqual((0, True), audit_stun([dict(type='BombBeenBomb')], self.scene))
        self.first[10] = 0x16
        self.first[2] = 4
        with self.assertRaises(ValueError):
            audit_stun([], self.scene)
