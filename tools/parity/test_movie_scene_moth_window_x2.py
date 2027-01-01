"""X2 enemy initialization, camera culling and the retained Disk Boy pose."""
import unittest

from movie_scene_actors import ActorComparison
from test_movie_scene_actors import managed


class MothEnemyWindowTests(unittest.TestCase):
    def observe(self, kind, selector, routine=2):
        ram = bytearray(8192)
        slot = memoryview(ram)[0xD18:0xD58]
        slot[:2] = bytes((1, routine))
        slot[10] = selector
        slot[19:24] = bytes((1, 0x0E, 0xF3, 0x7D, 0x8C))
        animation = dict(scriptAddress=0xF30E, remaining=1, flags=0, frame=12)
        control = dict(state=0, step=0, mode=routine, animation=animation)
        body = managed('XSharp.Enemies.X2.' + kind, 0xD18, visible=True,
                       nativeActor=dict(controller=control))
        audit = ActorComparison('x2')
        audit.observe(0, {'body': body}, ram)
        return audit.report()['pools']['enemy']['metrics']

    def test_draw_bit_is_measurable_on_all_three_bodies(self):
        for kind, selector in (('DiskBoy08', 0x49), ('HangedReploid', 0x11), ('GarakutaRobot', 0x16)):
            with self.subTest(kind=kind):
                fields = self.observe(kind, selector)
                self.assertEqual(fields['drawRequested']['different'], 1)

    def test_captured_body_still_selects_the_crystal_cell_when_culled(self):
        fields = self.observe('DiskBoy08', 0x49, 6)
        self.assertEqual(fields['drawRequested']['different'], 1)
        for key in ('action', 'step', 'animationFrame', 'animationFlags', 'animationScript', 'animationRemaining'):
            self.assertEqual(fields[key]['equal'], 1)
