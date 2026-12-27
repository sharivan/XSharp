"""Guard the provenance and scope of the post-capsule transfer checks."""
import unittest

from audit_x1_penguin_post_capsule import verify_timing


class PostCapsuleTimingTests(unittest.TestCase):
    def test_scheduled_replay_does_not_admit_assisted_or_inactive_timing(self):
        def report(scheduled, assisted, holds):
            return dict(transferTiming=scheduled, nativeCadenceAssistance=assisted, heldUpdates=holds,
                        timingAssistance=dict(enabled=assisted, heldUpdates=holds))

        plain = report(False, False, 0)
        timed = report(True, False, 0)
        assisted = report(False, True, 3)
        self.assertFalse(verify_timing(plain, False, 3))
        self.assertTrue(verify_timing(assisted, False, 3))
        self.assertTrue(verify_timing(timed, True, 3))
        for bad in (plain, assisted, report(True, True, 3), report(True, False, 3),
                    dict(timed, timingAssistance=assisted['timingAssistance'])):
            with self.assertRaises(ValueError):
                verify_timing(bad, True, 3)
        with self.assertRaises(ValueError):
            verify_timing(timed, False, 3)

    def test_assistance_is_counted_across_the_complete_input_stream(self):
        assisted = dict(nativeCadenceAssistance=True, heldUpdates=8, timingAssistance=dict(enabled=True, heldUpdates=8))
        self.assertTrue(verify_timing(assisted, False, 8))
        with self.assertRaises(ValueError):
            verify_timing(assisted, False, 3)


if __name__ == '__main__':
    unittest.main()
