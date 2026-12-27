"""Read the ally's owned dispatch even when its sprite is hidden."""
import unittest

from test_movie_scene_actors_x1 import entity, observe, record


class AllyCueMovieSceneTests(unittest.TestCase):
    def test_only_active_waits_and_speech_clocks_are_scored(self):
        for action, step, wait, speech in (
                (0, 0, None, None), (0, 1, None, None), (10, 4, 60, None),
                (2, 2, None, None), (2, 4, 60, None), (6, 2, 128, None),
                (6, 4, 60, None), (6, 6, None, None), (6, 8, None, 6),
                (6, 10, None, 3), (6, 12, None, None), (8, 4, None, None)):
            with self.subTest(action=action, step=step):
                details = dict(action=action, step=step, wait=wait, speechRemaining=speech)
                actor = entity('XSharp.NPCs.X1.Zero', details=details)
                native = record(0x33)
                native[2], native[3], native[0x34], native[19] = action, step, wait or 14, speech or 18
                fields = observe(0xEE8, native, actor)['pools']['enemy']['metrics']
                self.assertEqual(1, fields['action']['equal'])
                self.assertEqual(1, fields['step']['equal'])
                self.assertEqual(wait is not None, 'allyWait' in fields)
                self.assertEqual(speech is not None, 'speechRemaining' in fields)
                if wait is not None:
                    self.assertEqual(1, fields['allyWait']['equal'])
                if speech is not None:
                    self.assertEqual(1, fields['speechRemaining']['equal'])
                details.update(action=action ^ 2, step=step ^ 1, wait=None, speechRemaining=None)
                fields = observe(0xEE8, native, actor)['pools']['enemy']['metrics']
                self.assertEqual(1, fields['action']['different'])
                self.assertEqual(1, fields['step']['different'])
                if wait is not None:
                    self.assertEqual(1, fields['allyWait']['unavailable'])
                if speech is not None:
                    self.assertEqual(1, fields['speechRemaining']['unavailable'])
