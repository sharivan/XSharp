"""Check pending/initialized camera controllers and reject extra invisible locks."""
import unittest

from x1_intro_locks import audit_camera_events, audit_locks


class IntroLockTests(unittest.TestCase):
    def test_imported_line_after_a_vacant_record(self):
        frame = bytearray(8192)
        frame[0x1D08:0x1D18] = bytes.fromhex('01000000006f13f90100110000000000')
        frame[0x1D28:0x1D38] = bytes.fromhex('0102000064a0130f8001155679fb0000')
        line = dict(type='ChangeDynamicPropertyTrigger', cameraEventSlot=0x1D28, x=5024 << 16,
                    y=384 << 16, Alive=True, Spawning=False, MarkedToRemove=False)
        self.assertEqual((1, True), audit_camera_events([line], frame))
        self.assertEqual((0, True), audit_locks([line], frame))
        self.assertEqual((1, False), audit_camera_events([dict(line, cameraEventSlot=0x1D18)], frame))
        self.assertEqual((1, False), audit_camera_events([dict(line, type='CameraLockTrigger')], frame))

    def test_pending_and_initialized_share_a_marker_and_keep_their_slot(self):
        frame = bytearray(8192)
        # Occupied by a splitter, not a camera lock.
        frame[0x1D28:0x1D38] = bytes.fromhex('010202000080090080011534b1fa0000')
        actor = dict(type='CameraLockTrigger', cameraEventSlot=0x1D18, x=2528 << 16,
                     y=328 << 16, Alive=False, Spawning=True, MarkedToRemove=False)
        self.assertEqual((0, True), audit_locks([], frame))
        self.assertEqual((1, False), audit_locks([actor], frame))
        frame[0x1D18:0x1D28] = bytes.fromhex('0100000000e0090048010000bbfa0000')
        self.assertEqual((1, True), audit_locks([actor], frame))
        frame[0x1D18:0x1D28] = bytes.fromhex('0102000046e64002c0000000bbfa0000')
        self.assertEqual((1, False), audit_locks([actor], frame))
        actor.update(Alive=True, Spawning=False)
        self.assertEqual((1, True), audit_locks([actor], frame))
        for key, value in [('x', actor['x'] + 1), ('y', actor['y'] - 1), ('cameraEventSlot', 0x1D38)]:
            self.assertEqual((1, False), audit_locks([{**actor, key: value}], frame))
        self.assertEqual((1, False), audit_locks([], frame))
        self.assertEqual((2, False), audit_locks([actor, actor], frame))
        frame[0x1D18] = 0
        self.assertEqual((0, True), audit_locks([dict(actor, MarkedToRemove=True)], frame))
