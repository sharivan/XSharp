"""Recheck old frame-300 illustrations without using them to align input or WRAM."""
import json
import os
from pathlib import Path
import unittest

if __package__:
    from .compare_frame_advance import compare, digest
else:
    from compare_frame_advance import compare, digest


VIDEO = os.environ.get('XSHARP_TEST_X1_HISTORICAL_VIDEO')
ROOT = Path(__file__).resolve().parents[2] / 'docs/parity'
CLIPS = {'iceless': 'native-300.png', 'penguin-stage-begin': 'native/frame-300.png'}


class HistoricalVideoTests(unittest.TestCase):
    def test_original_movie_and_frame_evidence(self):
        for name, path in CLIPS.items():
            with self.subTest(clip=name):
                old = json.loads((ROOT / name / 'native/metadata.json').read_bytes())
                receipt = json.loads((ROOT / name / 'frame-advance.json').read_bytes())
                for key in ('movie_sha256', 'rom_sha1', 'core', 'frames', 'scene_sha256', 'trace_sha256'):
                    self.assertEqual(old[key], receipt[key], key)
                self.assertEqual(old['frames'] + 1, receipt['samplesIncludingInitial'])
                self.assertEqual(['WRAM:131072', 'VRAM:65536', 'CGRAM:512', 'OAM:544'], receipt['domains'])
                self.assertEqual(digest(ROOT / name / path), receipt['archivedImageSha256'])
                self.assertEqual(300 in receipt['archivedImageMatches'],
                                 receipt['archivedImageSha256'] == receipt['normalImage300Sha256'])

    @unittest.skipUnless(VIDEO, 'Requires XSHARP_TEST_X1_HISTORICAL_VIDEO with both playback modes')
    def test_complete_playback_and_illustration_indices(self):
        for name, path in CLIPS.items():
            with self.subTest(clip=name):
                folder = Path(VIDEO) / name
                receipt = json.loads((ROOT / name / 'frame-advance.json').read_bytes())
                result = compare(folder / 'normal', folder / 'stepped', receipt)
                repeats, video = {'iceless': (254, 23), 'penguin-stage-begin': (182, 10)}[name]
                self.assertEqual(repeats, result['repeatedImages'])
                self.assertEqual(repeats, result['repeatedWithMemoryChange'])
                self.assertEqual(video, result['repeatedWithVideoMemoryChange'])
                video = json.loads((folder / 'normal/metadata.json').read_bytes())['screen_sha256']
                self.assertEqual(video['300'], receipt['normalImage300Sha256'])
                archived = digest(ROOT / name / path)
                self.assertEqual(sorted(int(i) for i, sha in video.items() if sha == archived),
                                 receipt['archivedImageMatches'])
