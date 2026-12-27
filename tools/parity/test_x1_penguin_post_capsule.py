"""Guard the provenance and scope of the post-capsule transfer checks."""
import unittest

from audit_x1_penguin_post_capsule import verify_sample_slot, verify_timing


class PostCapsuleTimingTests(unittest.TestCase):
    def test_jamminger_image_stays_unmirrored_during_rightward_flight(self):
        address = 0x0E68
        memory = bytearray(8192)
        slot = memoryview(memory)[address:address+64]
        slot[0], slot[1], slot[10], slot[14], slot[17], slot[27] = 1, 2, 0x36, 128, 0x29, 3
        actor = dict(nativeSlot=address, type='Jamminger', Alive=True, Spawning=False, MarkedToRemove=False,
                     x=0, y=0, vx=3, vy=0, health=0, Visible=True, direction='LEFT',
                     jamminger=dict(phase=2, subphase=0, timer=0, image=0, cursor=0, remaining=0))
        sample = dict(frame=0, actors=[actor])
        verify_sample_slot(memory, sample, 0, address)
        actor['direction'] = 'RIGHT'
        with self.assertRaisesRegex(ValueError, 'direction'):
            verify_sample_slot(memory, sample, 0, address)

    def test_full_charge_impact_is_checked_after_the_receiver_has_moved(self):
        address = 0x1228
        memory = bytearray(8192)
        slot = memoryview(memory)[address:address+64]
        slot[0], slot[1], slot[10], slot[14], slot[17], slot[27] = 1, 8, 3, 129, 0x66, 8
        slot[5:7], slot[8:10] = (3338).to_bytes(2, 'little'), (636).to_bytes(2, 'little')
        actor = dict(nativeSlot=address, type='X1FullCharge', Alive=True, Spawning=False, MarkedToRemove=False,
                     x=3338, y=636, vx=8, vy=0, Visible=True, direction='RIGHT')
        sample = dict(frame=0, actors=[actor])
        verify_sample_slot(memory, sample, 0, address)
        actor['x'] = 3337
        with self.assertRaisesRegex(ValueError, 'x = 3337'):
            verify_sample_slot(memory, sample, 0, address)
        actor.update(x=3338, Visible=False)
        with self.assertRaisesRegex(ValueError, 'Visible'):
            verify_sample_slot(memory, sample, 0, address)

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
