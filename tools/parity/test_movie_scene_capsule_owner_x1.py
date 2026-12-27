"""A capsule command, a drawn pose and a movement state can have different owners."""
import unittest

from compare_movie_scene import x1_controller_fields


class X1CapsuleOwnerTests(unittest.TestCase):
    @staticmethod
    def sample(state, step, phase, sub, dispatch, raw='STAND', occupied=True):
        memory = bytearray(8192)
        slot = 0x0E68 + 64 * 4
        memory[slot:slot+4] = bytes([int(occupied), 2, phase, sub])
        memory[slot+10] = 0x4D
        if phase == 6:
            memory[0x0E68:0x0E6A] = bytes([1, 2])
            memory[0x0E72] = 0x5C
        x = {'controllerName': raw, 'x1': {'capsuleDispatch': dispatch}}
        return x1_controller_fields(state, step, x, data=memory)

    def test_capsule_body_and_actual_owner_are_independent(self):
        for state, step, phase, sub, dispatch, raw, expected in (
                (0x1E, 0, 4, 0, 'Queued', 'FALL', 'CAPSULE_WAIT_REQUEST'),
                (0x1E, 0, 8, 2, 'Pending', 'WALK', 'CAPSULE_WAIT_REQUEST'),
                (0x1E, 4, 6, 1, 'Grounded', 'STAND', 'CAPSULE_WAIT'),
                (0x1E, 4, 8, 4, 'Grounded', 'STAND', 'CAPSULE_WAIT'),
                (0x38, 0, 8, 12, 'CelebrationRequest', 'STAND', 'CAPSULE_CELEBRATION_REQUEST'),
                (0x38, 1, 8, 12, 'Celebration', 'STAND', 'CAPSULE_CELEBRATION'),
                (0, 0, 8, 12, 'IdleInitialization', 'STAND', 'STAND')):
            result = self.sample(state, step, phase, sub, dispatch, raw)
            self.assertEqual(((expected,), expected), result['controllerFamily'])
            self.assertEqual(((expected,), raw), result['rawStateFamily'])

    def test_an_outgoing_image_or_stale_body_cannot_claim_the_controller(self):
        for phase, sub, active in ((2, 1, True), (8, 14, True), (4, 0, False)):
            self.assertEqual({}, self.sample(0x1E, 4, phase, sub, 'Grounded', occupied=active))
        none = self.sample(0x1E, 4, 6, 1, None)
        self.assertEqual((('CAPSULE_WAIT',), 'STAND'), none['controllerFamily'])
        wrong = self.sample(0x38, 1, 8, 12, 'Grounded')
        self.assertEqual((('CAPSULE_CELEBRATION',), 'CAPSULE_WAIT'), wrong['controllerFamily'])
        late = self.sample(0, 0, 6, 1, 'Grounded')
        self.assertEqual((('STAND',), 'CAPSULE_WAIT'), late['controllerFamily'])
        with self.assertRaisesRegex(ValueError, 'X1 capsule'):
            self.sample(0x1E, 4, 6, 1, True)

    def test_legacy_trace_has_no_effective_owner_and_still_reports_raw_state(self):
        memory = bytearray(8192)
        memory[0x0E68:0x0E6C] = bytes([1, 2, 4, 0])
        memory[0x0E72] = 0x4D
        x = {'controllerName': 'STAND', 'x1': {'capsule': {'image': 0, 'ticks': 80}}}
        old = x1_controller_fields(0x1E, 4, x, data=memory)
        self.assertEqual((('CAPSULE_WAIT',), None), old['controllerFamily'])
        self.assertEqual((('CAPSULE_WAIT',), 'STAND'), old['rawStateFamily'])
        x['x1']['capsuleDispatch'] = 'Grounded'
        del x['controllerName']
        current = x1_controller_fields(0x1E, 4, x, data=memory)
        self.assertEqual((('CAPSULE_WAIT',), 'CAPSULE_WAIT'), current['controllerFamily'])
        self.assertEqual((('CAPSULE_WAIT',), None), current['rawStateFamily'])

    def test_open_body_alone_does_not_imply_dialogue_control(self):
        # After the message, the open body can persist until inner contact.
        memory = bytearray(8192)
        memory[0x0E68:0x0E6C] = bytes([1, 2, 6, 1])
        memory[0x0E72] = 0x4D
        x = {'controllerName': 'STAND', 'x1': {'capsuleDispatch': 'Grounded'}}
        for lifecycle, portrait in ((0, 0), (2, 1), (4, 0)):
            memory[0x0EA8:0x0EAA] = bytes([1, lifecycle])
            memory[0x0EB2:0x0EB4] = bytes([0x5C, portrait])
            self.assertEqual({}, x1_controller_fields(0x1E, 4, x, data=memory))
