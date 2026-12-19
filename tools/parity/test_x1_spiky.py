import unittest
from copy import deepcopy

from x1_spiky import audit_spiky


class SpikyTests(unittest.TestCase):
    def setUp(self):
        # Falling floor clip, 226. +$34 still holds the previous occupant's
        # timer even though +$3B says there is no death countdown.
        self.frame = memoryview(bytearray(0x2000))
        self.z = self.frame[0x0E68:0x0EA8]
        self.z[:] = bytes.fromhex(
            '01 02 00 00 c0 60 0f 58 56 01 15 00 10 fb 81 00'
            ' 00 29 04 03 8d b3 22 80 60 00 80 fe 00 fc 00 00'
            ' 2b ca 60 0f 56 01 02 02 03 0d 13 00 00 00 00 ff'
            ' 00 00 1b 08 1e 01 80 01 05 06 19 00 00 00 00 00')
        self.actor = dict(type='Spiky', Alive=True, Spawning=False, MarkedToRemove=False,
                          x=0x0F60C0 << 8, y=0x015658 << 8, CurrentStateID=0, phase=2,
                          sprite=dict(hp=2 << 16, vx=-384 << 8, vy=-1024 << 8,
                                      Visible=True, frame=0, CurrentAnimationIndex=0),
                          spiky=dict(Phase=2, Subphase=0, SlopePhase=0, Grade=5, Contact=0,
                                     Below=0, Side=0, Airborne=255, Gravity=0, DeathCounter=0,
                                     Horizontal=-384, Upward=-1024, Right=False, Visible=True,
                                     Alive=True, Destruction=False, SuppressDrop=False,
                                     Animation=dict(Frame=0, ScriptAddress=0xB38D, Flags=0, Remaining=3)))

    def test_pending_birth_has_placement_but_no_controller_yet(self):
        self.z[1] = self.z[14] = self.z[39] = 0
        self.z[28:30] = bytes.fromhex('60 fe')
        self.z[0x3D] = 1
        self.assertEqual((1, False), audit_spiky([self.actor], self.frame))
        self.actor.update(Spawning=True, Alive=False, spiky=None)
        self.assertEqual((1, True), audit_spiky([self.actor], self.frame))
        self.actor['y'] -= 0x58 << 8
        self.assertEqual((1, False), audit_spiky([self.actor], self.frame))

    def test_first_dispatch_checks_host_and_controller_independently(self):
        self.assertEqual((1, True), audit_spiky([self.actor], self.frame))
        control = self.actor['spiky']
        for obj, keys in [(self.actor, ['x', 'y', 'phase', 'CurrentStateID', 'Alive', 'Spawning']),
                          (self.actor['sprite'], self.actor['sprite']),
                          (control, control.keys() - {'Animation'}),
                          (control['Animation'], control['Animation'])]:
            for key in keys:
                with self.subTest(field=key):
                    previous = obj[key]
                    obj[key] = not previous if isinstance(previous, bool) else previous + 1
                    self.assertEqual((1, False), audit_spiky([self.actor], self.frame))
                    obj[key] = previous
        self.z[0x38] = 0
        self.assertEqual((1, False), audit_spiky([self.actor], self.frame))

    def test_fatal_hit_keeps_the_exposed_wheel_until_the_next_dispatch(self):
        # Falling floor 231. The shell broke one update earlier.
        self.z[:] = bytes.fromhex(
            '01 04 00 00 45 59 0f 58 5c 01 15 00 10 fb 81 01'
            ' 00 29 04 02 a6 b3 22 80 60 00 85 fe 00 fc 00 05'
            ' 35 ca 5a 0f 5c 01 02 80 03 00 13 04 00 00 35 00'
            ' 00 00 1b 08 01 01 80 01 05 06 19 01 00 00 00 00')
        self.actor.update(phase=4, CurrentStateID=2, x=0x0F5945 << 8, y=0x015C58 << 8)
        self.actor['sprite'].update(hp=0, vx=-379 << 8, CurrentAnimationIndex=2)
        self.actor['spiky'].update(Phase=4, Contact=4, Below=0x35, Airborne=0,
                                   DeathCounter=1, Horizontal=-379)
        self.actor['spiky']['Animation'].update(ScriptAddress=0xB3A6, Remaining=2, Flags=1)
        self.assertEqual((1, True), audit_spiky([self.actor], self.frame))
        self.z[0x3B] = 0
        self.assertEqual((1, False), audit_spiky([self.actor], self.frame))
        self.z[0] = 0
        self.assertEqual((0, False), audit_spiky([self.actor], self.frame))
        self.actor['MarkedToRemove'] = True
        self.assertEqual((0, True), audit_spiky([self.actor], self.frame))

    def test_hidden_and_duplicate_actors_still_count_in_the_enemy_bank_only(self):
        self.frame[0x1228:0x1268] = self.z
        self.frame[0x11E8:0x1228] = self.z
        self.z[14] = 0
        hidden = deepcopy(self.actor)
        hidden['sprite']['Visible'] = hidden['spiky']['Visible'] = False
        self.assertEqual((2, False), audit_spiky([self.actor], self.frame))
        self.assertEqual((2, True), audit_spiky([self.actor, hidden], self.frame))
        self.assertEqual((2, False), audit_spiky([hidden, hidden], self.frame))
        self.assertEqual((2, False), audit_spiky([hidden, self.actor, hidden], self.frame))
