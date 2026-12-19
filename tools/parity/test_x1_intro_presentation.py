"""Regression checks for the Intro draw and animation comparisons."""
import unittest

from compare_x1_intro import SIZE, audit_walking
from x1_health_drops import audit_health_drops


class IntroPresentationTests(unittest.TestCase):
    def test_walk_requires_both_a_valid_cell_and_a_matching_countdown(self):
        frame = bytearray(SIZE)
        player = dict(type='Player', walk=None)
        self.assertIsNone(audit_walking([player], frame))
        frame[0xBA9:0xBAC] = bytes((2, 4, 2))
        frame[0xBB7], frame[0xBBB], frame[0xBBF] = 2, 1, 15
        self.assertFalse(audit_walking([player], frame))
        player['walk'] = dict(index=3, ticks=1, shooting=True)
        self.assertTrue(audit_walking([player], frame))
        frame[0xBBB] += 1
        self.assertFalse(audit_walking([player], frame))
        frame[0xBBB], frame[0xBBF] = 1, 5
        self.assertFalse(audit_walking([player], frame))
        player['walk']['shooting'] = False
        self.assertTrue(audit_walking([player], frame))
        frame[0xBAB] = 0
        self.assertFalse(audit_walking([player], frame))

    def test_health_drop_has_distinct_motion_pose_and_submission_checks(self):
        frame = bytearray(SIZE)
        self.assertIsNone(audit_health_drops([], frame))
        slot = memoryview(frame)[0x1628:0x1658]
        slot[0], slot[1], slot[10], slot[14] = 1, 2, 2, 128
        slot[19:24] = bytes.fromhex('08 9a ac 12 82')
        drop = dict(type='BigHealthRecover', x=0, y=0, Spawning=False, MarkedToRemove=False,
                    sprite=dict(CurrentAnimationIndex=0, frame=0, vx=0, vy=0),
                    recovery=dict(Collected=False, draws=None))
        draw = dict(left=3, top=150, width=14, height=12, pivotX=7, pivotY=12, mirrored=False)
        self.assertEqual(dict(hpDropMotion=True, hpDropPose=True, hpDropDraw=False),
                         audit_health_drops([drop], frame))
        drop['recovery']['draws'] = [draw]
        self.assertTrue(all(audit_health_drops([drop], frame).values()))
        self.assertFalse(audit_health_drops([drop, drop], frame)['hpDropMotion'])
        slot[14] = 0
        self.assertFalse(audit_health_drops([drop], frame)['hpDropDraw'])
        drop['recovery']['draws'] = None
        self.assertTrue(all(audit_health_drops([drop], frame).values()))
        slot[19:24] = bytes.fromhex('01 9f ac 12 83')
        self.assertFalse(audit_health_drops([drop], frame)['hpDropPose'])
        drop['sprite']['CurrentAnimationIndex'] = 1
        self.assertTrue(all(audit_health_drops([drop], frame).values()))
        # The loop returns to the same image, with a fresh second tick.
        slot[19] = 2
        drop['sprite']['frame'] = 7
        self.assertTrue(all(audit_health_drops([drop], frame).values()))
        drop['MarkedToRemove'] = True
        self.assertFalse(audit_health_drops([drop], frame)['hpDropMotion'])
        slot[0] = 0
        self.assertIsNone(audit_health_drops([drop], frame))
