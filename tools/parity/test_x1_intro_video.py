"""Paired, read-only BizHawk image and memory regressions for the seven Intro BK2s."""
import json
import os
from pathlib import Path
import unittest

if __package__:
    from .compare_frame_advance import compare, compare_legacy
else:
    from compare_frame_advance import compare, compare_legacy


VIDEO = os.environ.get('XSHARP_TEST_X1_INTRO_VIDEO')
CAPTURES = os.environ.get('XSHARP_TEST_X1_INTRO_CAPTURES')
REFERENCES = Path(__file__).resolve().parents[2] / 'docs/parity/x1-intro'
RECEIPTS = ('frame-advance-first-bee', 'frame-advance', 'frame-advance-falling-floor',
            'frame-advance-jamminger', 'frame-advance-tascar', 'frame-advance-cars', 'frame-advance-vile')
SAMPLES = (2416, 704, 1109, 350, 1171, 490, 3108)
DOMAINS = ['WRAM:131072', 'VRAM:65536', 'CGRAM:512', 'OAM:544']
LEGACY_IMAGES = ((27, 16), (13, 7), (19, 13), (7, 3), (19, 13), (9, 4), (27, 13))


class IntroVideoTests(unittest.TestCase):
    def test_each_receipt_covers_frame_zero_and_all_four_domains(self):
        movies = set()
        self.assertEqual(len(SAMPLES), len(RECEIPTS))
        for name, count in zip(RECEIPTS, SAMPLES):
            with self.subTest(name=name):
                receipt = json.loads((REFERENCES / (name + '.json')).read_bytes())
                self.assertEqual(count, receipt['frames'] + 1)
                self.assertEqual(count, receipt['samplesIncludingInitial'])
                self.assertEqual('BSNESv115+', receipt['core'])
                self.assertEqual(DOMAINS, receipt['domains'])
                self.assertGreater(receipt['distinctImages'], 1)
                self.assertLessEqual(receipt['distinctImages'], count)
                movies.add(receipt['movie_sha256'])
        self.assertEqual(7, len(movies))
        self.assertEqual(9348, sum(SAMPLES))

    @unittest.skipUnless(VIDEO and CAPTURES, 'Requires numbered normal, stepped and original Intro captures')
    def test_full_intro_frame_advance(self):
        for clip in range(len(RECEIPTS)):
            with self.subTest(clip=clip):
                folder = Path(VIDEO) / str(clip)
                self.check_capture(clip, folder / 'normal', folder / 'stepped', Path(CAPTURES) / str(clip))

    def check_capture(self, clip, normal, stepped, legacy):
        receipt = json.loads((REFERENCES / (RECEIPTS[clip] + '.json')).read_bytes())
        result = compare(normal, stepped, receipt, legacy=legacy if 'legacy' in receipt else None)
        self.assertEqual(SAMPLES[clip], result['samplesIncludingInitial'])
        self.assertEqual(DOMAINS, result['domains'])
        # The original second-Bee receipt predates the legacy comparison.
        old = result.get('legacy') or compare_legacy(legacy, json.loads((normal / 'metadata.json').read_bytes()))
        self.assertTrue(old['sceneMatches'])
        self.assertTrue(old['traceMatches'])
        self.assertEqual(LEGACY_IMAGES[clip], (old['images'], old['images'] - old['matching']))
