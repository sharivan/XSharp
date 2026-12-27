"""Check the X1 foreground phase-2 history and lower limit against retained Intro WRAM."""
import hashlib
import json
import os
from pathlib import Path
import struct
import unittest


CAPTURES = os.environ.get('XSHARP_TEST_X1_INTRO_CAPTURES')
REFERENCES = Path(__file__).resolve().parents[2] / 'docs/parity/x1-intro'


def word(record, address):
    return struct.unpack_from('<H', record, address)[0]


@unittest.skipUnless(CAPTURES, 'Requires the numbered Intro WRAM captures')
class IntroVerticalFollowTests(unittest.TestCase):
    def test_saved_scroll_and_post_pulse_limits(self):
        for clip, reference in enumerate(('frame-advance-first-bee', 'frame-advance', 'frame-advance-falling-floor')):
            with self.subTest(clip=clip):
                scene = memoryview((Path(CAPTURES) / str(clip) / 'scene.bin').read_bytes())
                receipt = json.loads((REFERENCES / (reference + '.json')).read_bytes())
                self.assertEqual(receipt['scene_sha256'].lower(), hashlib.sha256(scene).hexdigest())
                self.assertEqual(receipt['samplesIncludingInitial'] * 8192, len(scene))
                checked = pulsed = widening = 0
                for start in range(8192, len(scene), 8192):
                    current = scene[start:start+8192]
                    prior = scene[start-8192:start]
                    if (prior[0x1E49] != 2 or current[0x1E49] != 2 or prior[0xB9C] == current[0xB9C]):
                        continue
                    index = start // 8192
                    self.assertEqual((word(prior, 0x1E4D), word(prior, 0x1E50)),
                                     (word(current, 0x1E6A), word(current, 0x1E6C)), index)
                    self.assertEqual(word(prior, 0xBB0), word(current, 0xBCC), index)
                    checked += 1
                    if prior[0x1E78] & 2 and prior[0x1E7A] and not prior[0x1E85] & 128:
                        pulsed += 1

                    # These Intro locks publish a new request after camera motion.
                    # The old effective value gates the target before the Y pulse.
                    limit, target = word(prior, 0x1E5C), word(prior, 0x1E6E)
                    scroll = word(current, 0x1E50)
                    player = word(current, 0xBB0)
                    step = word(current, 0x1E52)
                    if target > limit:
                        widening += 1
                    if limit != target:
                        if target < scroll:
                            limit = max(target, scroll - step)
                        else:
                            # $80:E28D on Rev 1. Preserve carry from the focus subtraction.
                            excess = player - scroll - word(current, 0x1E72)
                            adjusted = (excess + 2 + int(excess >= 0)) & 0xFFFF
                            movement = max(0, player - word(current, 0xBCC))
                            limit = target if adjusted < 4 else min(target, scroll + step + movement)
                    self.assertEqual(limit, word(current, 0x1E5C), index)
                self.assertGreater(checked, 0)
                self.assertGreater(pulsed, 0)
                if clip in (0, 1):
                    self.assertGreater(widening, 0)
