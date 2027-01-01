"""Charged Speed Burner's weapon slot keeps its own contact and image clocks."""
import unittest

from movie_scene_actors import ActorComparison
from test_movie_scene_actors import managed


class BurnerAuraTests(unittest.TestCase):
    def setUp(self):
        self.ram = bytearray(8192)
        self.slot = memoryview(self.ram)[0x10D8:0x1118]
        self.slot[:2] = bytes((1, 2))
        self.slot[4:11] = bytes((0x40, 120, 0, 0x10, 86, 0, 0x17))
        self.slot[14:16] = bytes((0x81, 0x82))
        self.slot[17] = 0x66
        self.slot[19:24] = bytes((3, 0xFB, 0xBB, 0x26, 2))
        self.slot[48] = 1
        self.control = dict(routine=2, contactGate=1, animationRemaining=3, animationFrame=2,
                            animationFlags=0x82, animationScript=0xBBFB)
        self.aura = managed('XSharp.Engine.Entities.Weapons.X2SpeedBurnerWeapon', visible=True,
                            ownedSlots=[0x10D8], nativeActor=dict(pool='weapon', dispatch=0x17,
                                                                  facingRight=True, controller=self.control))
        self.aura['position'] = [(120 * 256 + 0x40) * 256, (86 * 256 + 0x10) * 256]

    def observe(self):
        audit = ActorComparison('x2')
        audit.observe(0, {'aura': self.aura}, self.ram)
        return audit.report()['pools']['weapon']

    def test_charge_clocks_and_position_do_not_come_from_the_player(self):
        pool = self.observe()
        self.assertEqual(pool['matched'], 1)
        fields = pool['metrics']
        self.assertEqual(set(fields), {'routine', 'position', 'facingRight', 'contactGate', 'drawRequested',
                                       'animationRemaining', 'animationFrame', 'animationFlags', 'animationScript'})
        self.assertTrue(all(m['equal'] == 1 for m in fields.values()))
        self.slot[8] -= 1
        self.slot[19] += 1
        self.slot[48] |= 0x10
        fields = self.observe()['metrics']
        for key in ('position', 'animationRemaining', 'contactGate'):
            self.assertEqual(fields[key]['different'], 1)

    def test_hidden_exit_keeps_the_previous_animation(self):
        self.slot[1] = self.slot[48] = 10
        self.slot[14] = 1
        self.control.update(routine=10, contactGate=10)
        self.aura['visible'] = False
        fields = self.observe()['metrics']
        self.assertEqual(fields['drawRequested']['equal'], 1)
        self.assertEqual(fields['animationFrame']['equal'], 1)
        self.assertEqual(fields['contactGate']['equal'], 1)

    def test_ordinary_fire_is_not_a_charged_aura(self):
        self.aura['nativeActor']['dispatch'] = 0x0E
        self.assertEqual(self.observe()['unmappedSelector'], 1)
