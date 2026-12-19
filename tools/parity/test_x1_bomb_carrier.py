import unittest

from x1_bomb_carrier import audit_bomb_carrier


class BombCarrierTests(unittest.TestCase):
    def setUp(self):
        self.memory = bytearray(8192)
        # Falling floor sample 752. The bay is open, the body is
        # hidden and it still owns one more live drop interval.
        z = memoryview(self.memory)[0xE68:0xEA8]
        z[:11] = bytes.fromhex('01 06 01 00 05 40 11 58 10 01 19')
        z[26:28] = bytes.fromhex('C0 FE')
        z[39], z[23] = 2, 135
        z[0x35], z[0x37], z[0x38] = 8, 0x81, 90
        self.carrier = dict(type='BombBeen', MarkedToRemove=False, Spawning=False,
                            x=0x11400500, y=0x1105800,
                            sprite=dict(vx=-320 << 8, vy=0, hp=2 << 16, Visible=False),
                            bombCarrier=dict(phase=6, salvo=1, remaining=8, history=0x81, left=False, image=7))

    def check_fields(self, motion, state, image):
        self.assertEqual(audit_bomb_carrier([self.carrier], self.memory),
                         dict(bombCarrierMotion=motion, bombCarrierState=state, bombCarrierImage=image))

    def test_hidden_and_stationary_carrier(self):
        self.check_fields(True, True, True)
        self.carrier['sprite']['Visible'] = True
        self.check_fields(True, True, False)
        self.carrier['sprite']['vx'] = 0
        self.check_fields(False, False, False)

    def test_attack_direction_and_timer_belong_to_each_carrier(self):
        self.carrier['bombCarrier']['left'] = True
        self.check_fields(True, False, False)
        self.carrier['bombCarrier']['left'] = False
        self.carrier['bombCarrier']['remaining'] = 90
        self.check_fields(True, False, False)

    def test_pending_slot_is_checked_by_the_placement_audit(self):
        self.memory[0xE69] = 0
        self.check_fields(False, False, False)
        self.carrier['Spawning'] = True
        self.assertIsNone(audit_bomb_carrier([self.carrier], self.memory))
