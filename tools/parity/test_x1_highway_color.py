import os
from pathlib import Path
import unittest

from compare_x1_intro import audit_highway_light
from audit_x1_highway_color import advance, audit, audit_video, check_image, check_sample, read_anchors


ROM = os.environ.get('XSHARP_TEST_ROM_X1_REV1')
CAPTURES = os.environ.get('XSHARP_TEST_X1_INTRO_CAPTURES')
VIDEO = os.environ.get('XSHARP_TEST_X1_JAMMINGER_VIDEO')


class HighwayColorCaptureTests(unittest.TestCase):
    @unittest.skipUnless(ROM and CAPTURES, 'Requires X1 USA Rev 1 and the seven Intro captures')
    def test_color_controller_covers_each_movie_and_survives_boundaries(self):
        clips = audit(Path(ROM).read_bytes(), Path(CAPTURES))
        self.assertEqual(list(range(7)), [clip['clip'] for clip in clips])
        keys = ('samples', 'live', 'updates', 'changes', 'dialogueOverride')
        self.assertEqual([9348, 9092, 8610, 184, 1932], [sum(c[key] for c in clips) for key in keys])

    @unittest.skipUnless(VIDEO and CAPTURES, 'Requires normal and stepped Jamminger captures')
    def test_color_changes_are_presented_on_the_following_image(self):
        result = audit_video(Path(VIDEO), Path(CAPTURES))
        self.assertEqual([55, 105], result['images'])
        self.assertEqual([55, 64, 72, 80, 88, 96, 104], result['registerUpdates'])
        self.assertEqual([56, 65, 73, 81, 89, 97, 105], result['firstPresentations'])


class HighwayColorTests(unittest.TestCase):
    def setUp(self):
        self.anchors = (367, 623, 879, 4975, 5487, 5743, 5999)
        self.frame = bytearray(8192)
        self.frame[0xBCF] = 6
        self.slot = memoryview(self.frame)[0x1D08:0x1D18]
        self.slot[:] = bytes.fromhex('01 00 00 00 00 6F 13 05 00 00 11 00 00 00 00 00')

    def test_replay_checks_logical_lifetime_and_invisible_scratch_state(self):
        light = dict(Phase=0, Level=0, Left=4975, Gap=5, Wait=0, Parameter=0)
        actor = dict(type='HighwayLight', Alive=True, MarkedToRemove=False, highwayLight=light, cameraEventSlot=0x1D08)
        self.assertEqual((False, False), audit_highway_light([dict(actor, cameraEventSlot=0x1D18)], self.frame))
        self.assertEqual((True, True), audit_highway_light([actor], self.frame))
        self.assertEqual((False, False), audit_highway_light([], self.frame))
        self.assertEqual((False, False), audit_highway_light([actor, actor], self.frame))
        light['Gap'] += 1
        self.assertEqual((True, False), audit_highway_light([actor], self.frame))
        self.slot[:] = bytes(16)
        self.assertEqual((False, False), audit_highway_light([actor], self.frame))
        actor['MarkedToRemove'] = True
        self.assertIsNone(audit_highway_light([actor], self.frame))

    def test_revision_checked_before_using_the_table(self):
        with self.assertRaises(ValueError):
            read_anchors(bytes(0x180000))

    def test_nearest_anchor_floor_division_and_clamp(self):
        for left, expected in [(0, 0), (75, 0), (76, 1), (291, 1), (292, 0),
                               (367, 0), (495, 5), (2000, 7), (5999, 0), (6300, 0)]:
            with self.subTest(left=left):
                record = advance(self.slot, left, self.anchors)
                self.assertEqual((expected, expected), (record[4], record[11]))

    def test_exact_anchor_does_not_overwrite_the_right_distance(self):
        # TAScar 0..4. The camera visits $156F exactly before crossing it.
        record = bytes(self.slot)
        for x, words in [(5484, '6F 13 03 00'), (5485, '6F 13 02 00'),
                         (5487, '6F 13 02 00'), (5488, '6F 15 FF 00')]:
            record = advance(record, x, self.anchors)
            self.assertEqual(bytes.fromhex(words), record[5:9])
        self.assertEqual(bytes.fromhex('6F 17 FF 00'), advance(record, 6001, self.anchors)[5:9])

    def test_change_clears_left_word_and_hold_does_not_recalculate(self):
        changed = advance(self.slot, 5604, self.anchors)
        self.assertEqual(bytes.fromhex('04 00 00 8B 00'), changed[4:9])
        self.slot[:] = changed
        self.frame[0x1E4D:0x1E4F] = (5604).to_bytes(2, 'little')
        self.frame[0xCB:0xCE] = bytes((4, 4, 2))
        check_sample(self.frame, changed, self.anchors, held=True)
        with self.assertRaisesRegex(ValueError, 'record'):
            check_sample(self.frame, changed, self.anchors, held=False)
        self.slot[:] = advance(changed, 5604, self.anchors)
        check_sample(self.frame, changed, self.anchors, held=False)
        self.frame[0xCD] = 4
        with self.assertRaisesRegex(ValueError, 'COLDATA'):
            check_sample(self.frame, changed, self.anchors, held=False)

    def test_missing_and_duplicate_invisible_actors_fail(self):
        record = bytes(self.slot)
        self.slot[0] = 0
        with self.assertRaises(ValueError):
            check_sample(self.frame, record, self.anchors, held=True)
        self.slot[:] = record
        self.frame[0x1D18:0x1D28] = record
        with self.assertRaises(ValueError):
            check_sample(self.frame, record, self.anchors, held=True)

    def test_unsupported_death_branch_is_not_reported_as_verified(self):
        self.frame[0xBCF] = 0x80
        with self.assertRaisesRegex(ValueError, 'death'):
            check_sample(self.frame, bytes(self.slot), self.anchors, held=False)

    def test_dialogue_takes_over_fixed_color_without_changing_the_stage_record(self):
        self.frame[0x1F31] = 1
        for c6, c9, channels in [(0x22, 0x80, '3F 5F 9F'), (0, 0, '20 40 80')]:
            self.frame[0xC6], self.frame[0xC9] = c6, c9
            self.frame[0xCB:0xCE] = bytes.fromhex(channels)
            check_sample(self.frame, bytes(self.slot), self.anchors, held=True)
            self.frame[0xCB] ^= 1
            with self.assertRaisesRegex(ValueError, 'COLDATA'):
                check_sample(self.frame, bytes(self.slot), self.anchors, held=True)


class HighwayImageTests(unittest.TestCase):
    def setUp(self):
        self.start = bytes(8192)
        self.state = bytearray(8192)
        self.state[0x1E4D], self.state[0x1E8D] = 2, 1
        self.state[0xCB:0xCE] = bytes((7, 7, 3))
        self.reference = [(0, 0, 0, 255)] * (256 * 224)
        self.reference[180 * 256 + 80] = (90, 140, 82, 255)
        self.reference[180 * 256 + 137] = (41, 66, 49, 255)
        self.reference[118 * 256 + 216] = (82, 57, 74, 255)
        self.image = [(0, 0, 0, 255)] * (256 * 224)
        self.image[180 * 256 + 78] = (33, 82, 57, 255)
        self.image[180 * 256 + 135] = (0, 8, 24, 255)
        self.image[118 * 256 + 215] = (82, 57, 74, 255)

    def test_foreground_subtracts_with_saturation_and_background_scrolls_independently(self):
        check_image(self.reference, self.image, self.start, self.state)
        self.state[0x1E8D] = 2
        with self.assertRaisesRegex(ValueError, 'BG2'):
            check_image(self.reference, self.image, self.start, self.state)

    def test_same_frame_color_and_low_bit_damage_are_detected(self):
        early = self.state.copy()
        early[0xCB:0xCE] = bytes((6, 6, 3))
        with self.assertRaisesRegex(ValueError, 'BG1'):
            check_image(self.reference, self.image, self.start, early)
        self.image[180 * 256 + 78] = (32, 82, 57, 255)
        with self.assertRaisesRegex(ValueError, 'BG1'):
            check_image(self.reference, self.image, self.start, self.state)

    def test_uniform_subtraction_or_offscreen_sampling_fails(self):
        self.image[118 * 256 + 215] = (24, 0, 49, 255)
        with self.assertRaisesRegex(ValueError, 'BG2'):
            check_image(self.reference, self.image, self.start, self.state)
        self.state[0x1E4D] = 81
        with self.assertRaisesRegex(ValueError, 'outside'):
            check_image(self.reference, self.image, self.start, self.state)


if __name__ == '__main__':
    unittest.main()
