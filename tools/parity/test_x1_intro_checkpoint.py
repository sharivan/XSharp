"""Reservation and retirement of the Intro checkpoint in the shared event bank."""
import os
from pathlib import Path
import unittest

from x1_intro_locks import audit_checkpoint


def checkpoint(pending=True):
    return dict(type='CheckpointTriggerOnce', MarkedToRemove=False, Alive=not pending, Spawning=pending,
                cameraEventSlot=0x1D48, x=3649 << 16, y=384 << 16,
                checkpointEvent=dict(activation='PastX', target=1, Triggered=False))


class CheckpointEventTests(unittest.TestCase):
    def test_reservation_axis_and_placement_are_independent(self):
        frame = bytearray(8192)
        frame[0x1D48:0x1D58] = bytes.fromhex('0100000000410E0080010B0106FB0000')
        actor = checkpoint()
        self.assertEqual((1, True), audit_checkpoint([actor], frame))
        for changed in [checkpoint(False), dict(actor, cameraEventSlot=None),
                        dict(actor, x=actor['x'] + 65536), dict(actor, cameraEventSlot=0x1D18),
                        dict(actor, checkpointEvent=dict(actor['checkpointEvent'], activation='AtOrBeforeX')),
                        dict(actor, checkpointEvent=dict(actor['checkpointEvent'], target=2)),
                        dict(actor, checkpointEvent=dict(actor['checkpointEvent'], Triggered=True))]:
            self.assertFalse(audit_checkpoint([changed], frame)[1])
        frame[0x1D49] = 1
        self.assertEqual((1, True), audit_checkpoint([checkpoint(False)], frame))
        for offset in [0, 1, 2, 3, 5, 6, 8, 9, 10, 11, 12, 13, 14, 15]:
            frame[0x1D48+offset] ^= 2
            with self.subTest(offset=offset):
                self.assertFalse(audit_checkpoint([checkpoint(False)], frame)[1])
            frame[0x1D48+offset] ^= 2
        frame[0x1D48] = 0
        self.assertFalse(audit_checkpoint([actor], frame)[1])
        self.assertEqual((0, True), audit_checkpoint([dict(actor, MarkedToRemove=True)], frame))

    @unittest.skipUnless(os.environ.get('XSHARP_TEST_X1_INTRO_VIDEO'), 'Requires the Intro captures')
    def test_falling_floor_checkpoint_record_until_player_crosses(self):
        scene = Path(os.environ['XSHARP_TEST_X1_INTRO_VIDEO'], '2', 'normal', 'scene.bin').read_bytes()
        for sample in range(36, 119):
            frame = memoryview(scene)[sample*8192:(sample+1)*8192]
            actors = [checkpoint(sample == 37)] if 37 <= sample <= 116 else []
            with self.subTest(sample=sample):
                self.assertEqual((len(actors), True), audit_checkpoint(actors, frame))
                self.assertEqual(int(sample >= 117), frame[0x1F81])
