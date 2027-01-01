"""Checks for the linked X2 shield's last active and pending release visits."""
import unittest

from movie_scene_actors import ActorComparison
from test_movie_scene_actors import managed


class ShieldReleaseTests(unittest.TestCase):
    def observe(self, routine, draw, mode, visible):
        ram = bytearray(8192)
        shield = memoryview(ram)[0xDD8:0xE18]
        shield[:2] = bytes((1, routine))
        shield[10] = 0x4A
        shield[14] = 128 if draw else 0
        actor = managed('XSharp.Enemies.X2.DiskBoyShield', 0xDD8, visible=visible,
                        nativeActor=dict(controller=dict(mode=mode)))
        audit = ActorComparison('x2')
        audit.observe(0, {'shield': actor}, ram)
        return audit.report()['pools']['enemy']['metrics']

    def test_culled_shield_and_pending_release_have_distinct_routines(self):
        metrics = self.observe(2, False, 2, False)
        self.assertEqual(metrics['routine']['equal'], 1)
        self.assertEqual(metrics['drawRequested']['equal'], 1)
        metrics = self.observe(2, False, 4, False)
        self.assertEqual(metrics['routine']['different'], 1)
        self.assertEqual(metrics['drawRequested']['equal'], 1)

    def test_release_also_checks_the_draw_bit(self):
        metrics = self.observe(4, False, 4, True)
        self.assertEqual(metrics['routine']['equal'], 1)
        self.assertEqual(metrics['drawRequested']['different'], 1)
        metrics = self.observe(4, False, None, False)
        self.assertEqual(metrics['routine']['unavailable'], 1)
        self.assertEqual(metrics['drawRequested']['equal'], 1)
