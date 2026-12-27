"""X1 dialogue ownership and the first submitted portrait pose."""
import unittest

from test_movie_scene_actors_x1 import entity, observe, record


PORTRAIT = 'XSharp.Enemies.X1.IntroDialoguePortrait'


class PortraitMovieSceneTests(unittest.TestCase):
    def test_waiting_speaker_does_not_use_the_previous_image(self):
        actor = entity(PORTRAIT, details=dict(speaker=1, phase=0))
        slot = record(0x3C, parameter=1)
        slot[19:24] = bytes.fromhex('04 6b b2 7a 1f')
        actor['animation'] = dict(frame=0)
        pool = observe(0xEE8, slot, actor)['pools']['enemy']
        self.assertEqual(1, pool['matchedHidden'])
        fields = pool['metrics']
        self.assertEqual({'position', 'lifecycle', 'visible', 'speaker', 'phase'}, set(fields))
        self.assertTrue(all(v['equal'] == 1 for v in fields.values()))
        actor['nativeActor'].update(speaker=2, phase=1)
        fields = observe(0xEE8, slot, actor)['pools']['enemy']['metrics']
        for field in ('speaker', 'phase'):
            self.assertEqual(1, fields[field]['different'])
        actor['nativeActor'] = None
        fields = observe(0xEE8, slot, actor)['pools']['enemy']['metrics']
        self.assertEqual(1, fields['speaker']['unavailable'])
        self.assertEqual(1, fields['phase']['unavailable'])

    def test_controller_clock_and_actual_sprite_are_independent(self):
        for speaker, phase, image, remaining, cursor, flags in (
                (1, 1, 4, 8, 0xD84D, 128), (0, 2, 0, 8, 0xD825, 0),
                (0, 4, 3, 8, 0xD820, 128), (2, 1, 5, 6, 0xD857, 0)):
            with self.subTest(speaker=speaker, phase=phase):
                script = dict(image=image, remaining=remaining, cursor=cursor, flags=flags)
                actor = entity(PORTRAIT, details=dict(speaker=speaker, phase=phase, script=script), visible=True)
                actor['animation'] = dict(frame=image)
                slot = record(0x3C, parameter=speaker)
                slot[2], slot[14], slot[15], slot[19], slot[23] = phase, 128, flags, remaining, image
                slot[20:22] = cursor.to_bytes(2, 'little')
                fields = observe(0xEE8, slot, actor)['pools']['enemy']['metrics']
                for field in ('speaker', 'phase', 'image', 'controllerImage', 'visible', 'imageTimer',
                              'animationCursor', 'animationFlags'):
                    self.assertEqual(1, fields[field]['equal'], field)
                actor['animation']['frame'] ^= 1
                fields = observe(0xEE8, slot, actor)['pools']['enemy']['metrics']
                self.assertEqual(1, fields['image']['different'])
                self.assertEqual(1, fields['controllerImage']['equal'])
                actor['animation']['frame'] = image
                script.update(image=image ^ 1, remaining=remaining ^ 1, cursor=cursor ^ 1, flags=flags ^ 128)
                fields = observe(0xEE8, slot, actor)['pools']['enemy']['metrics']
                self.assertEqual(1, fields['image']['equal'])
                for field in ('controllerImage', 'imageTimer', 'animationCursor', 'animationFlags'):
                    self.assertEqual(1, fields[field]['different'], field)
