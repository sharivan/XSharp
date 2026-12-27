"""Review the two independent X1 animation clocks in the seven original Intro captures."""
import hashlib
import json
import os
from pathlib import Path
import struct
import unittest


CAPTURES = os.environ.get('XSHARP_TEST_X1_INTRO_CAPTURES')
REFERENCES = Path(__file__).resolve().parents[2] / 'docs/parity/x1-intro'
SUFFIXES = ('-first-bee', '', '-falling-floor', '-jamminger', '-tascar', '-cars', '-vile')
SLOT = 0xBA8


def captures():
    for clip, suffix in enumerate(SUFFIXES):
        scene = memoryview((Path(CAPTURES) / str(clip) / 'scene.bin').read_bytes())
        receipt = json.loads((REFERENCES / ('frame-advance' + suffix + '.json')).read_bytes())
        if (hashlib.sha256(scene).hexdigest() != receipt['scene_sha256'].lower() or
                len(scene) != receipt['samplesIncludingInitial'] * 8192):
            raise ValueError(f'Wrong Intro capture {clip}')
        yield clip, scene


def cell(slot):
    return struct.unpack_from('<H', slot, 0x14)[0], slot[0x17], slot[0x13]


@unittest.skipUnless(CAPTURES, 'Requires all seven numbered Intro WRAM captures')
class IntroBusterClockTests(unittest.TestCase):
    def test_preparation_uses_both_the_action_and_shot_ages(self):
        seen = firing = underflows = direct = 0
        for clip, scene in captures():
            restart = 0
            for start in range(8192, len(scene), 8192):
                sample = clip, start // 8192
                slot = scene[start+SLOT:start+SLOT+128]
                previous = scene[start-8192+SLOT:start-8192+SLOT+128]
                if slot[2:4] == bytes((4, 0)) and previous[2:4] == bytes((0, 0)):
                    self.assertEqual((0xA378, 0, 80), cell(slot), sample)
                    direct += 1
                if slot[2:4] != bytes((2, 2)):
                    restart = 0
                    continue
                seen += 1
                age = 5 - slot[0x4E]
                if slot[0x6F] == 0:
                    firing += 1
                    elapsed = min(age, 16 - slot[0x50])
                    expected = ((0xA3E7, 0x31, 3 - elapsed) if elapsed < 3 else
                                (0xA3EA, 0x32, 2 - ((elapsed - 3) & 1)))
                else:
                    self.assertEqual(0x22, slot[0x6F], sample)
                    if previous[0x6F] == 0:
                        self.assertEqual((0, 255), (previous[0x50], slot[0x50]), sample)
                        underflows += 1
                        restart = age
                    expected = 0xA490, 0x51, 8 - age + restart
                self.assertEqual(expected, cell(slot), sample)
        self.assertEqual((63, 22, 1, 2), (seen, firing, underflows, direct))

    def test_idle_to_preparation_observes_the_current_firing_decision(self):
        fresh = continued = expired = initialized = 0
        for clip, scene in captures():
            for start in range(8192, len(scene), 8192):
                sample = clip, start // 8192
                current = scene[start+SLOT:start+SLOT+128]
                prior = scene[start-8192+SLOT:start-8192+SLOT+128]
                if current[2:4] != bytes((2, 0)) or prior[2] != 0:
                    continue
                if prior[3] == 0:
                    # Re-entry from the end of a teleport, recoil or walking.
                    expected = (0xA3E7, 0x31, 2) if current[0x6F] == 0 else (0xA378, 0, 80)
                    initialized += 1
                elif prior[3] == 2 and prior[0x6F] == 0:
                    if current[0x50] == 15:
                        fresh += 1
                        expected = 0xA3E7, 0x31, 2
                    elif current[0x50] == 255:
                        self.assertEqual((0, 0x22), (prior[0x50], current[0x6F]), sample)
                        expired += 1
                        expected = 0xA378, 0, 80
                    else:
                        self.assertEqual(current[0x50], prior[0x50] - 1, sample)
                        self.assertEqual(0xA3EA, cell(prior)[0], sample)
                        continued += 1
                        expected = 0xA3EA, 0x32, (prior[0x13] - 1 or 2)
                else:
                    continue
                self.assertEqual(expected, cell(current), sample)
        self.assertEqual((1, 4, 1, 3), (fresh, continued, expired, initialized))

    def test_recoil_preserves_the_selector_and_advances_only_its_own_script(self):
        script = [(4, 0x33), (1, 0x34), (1, 0x34), (2, 0x35), (2, 0x34),
                  (2, 0x35), (2, 0x34), (2, 0x35), (13, 0x34), (4, 0x33)]
        cells = [(0xA44F + 3 * i, image, ticks) for i, (duration, image) in enumerate(script)
                 for ticks in range(duration, 0, -1)]
        entries = active = exits = 0
        for clip, scene in captures():
            selector = None
            age = 0
            for start in range(8192, len(scene), 8192):
                sample = clip, start // 8192
                slot = scene[start+SLOT:start+SLOT+128]
                if slot[2:4] == bytes((0x0E, 0)):
                    self.assertIsNone(selector, sample)
                    self.assertEqual(scene[start-8192+SLOT+0x11] & 64, slot[0x11] & 64, sample)
                    selector = slot[0x6F]
                    age = 0
                    entries += 1
                elif slot[2:4] == bytes((0x0E, 2)):
                    age += int(scene[start+0xB9C] != scene[start-8192+0xB9C])
                    self.assertEqual((selector, 0), (slot[0x6F], slot[0x50]), sample)
                    self.assertEqual(slot[0x69] & 64, slot[0x11] & 64, sample)
                    self.assertEqual(cells[age-1], cell(slot), sample)
                    active += 1
                elif selector is not None:
                    self.assertEqual((30, 0, 0, selector), (age, slot[2], slot[3], slot[0x6F]), sample)
                    self.assertEqual(cells[age-1], cell(slot), sample)
                    selector = None
                    exits += 1
        self.assertEqual((7, 210, 7), (entries, active, exits))

    def test_live_firing_countdown_keeps_the_full_range_and_held_zero(self):
        seen = zeros = held = recoil = requests = full = 0
        for clip, scene in captures():
            for start in range(8192, len(scene), 8192):
                slot = scene[start+SLOT:start+SLOT+128]
                if slot[1] != 2 or slot[0x33] != 0 or slot[0x6F] != 0:
                    continue
                prior = scene[start-8192+SLOT:start-8192+SLOT+128]
                sample = clip, start // 8192
                seen += 1
                remaining = slot[0x50]
                zeros += int(remaining == 0)
                self.assertLessEqual(remaining, 16, sample)
                if scene[start+0xB9C] == scene[start-8192+0xB9C]:
                    held += 1
                    self.assertEqual((0, prior[0x50]), (prior[0x6F], remaining), sample)
                elif slot[2:4] == bytes((0x0E, 2)):
                    recoil += 1
                    self.assertEqual(0, remaining, sample)
                else:
                    # These movement requests leave before the firing tick.
                    skipped = slot[3] == 0 and slot[2] in (0, 4, 6, 8)
                    requests += int(skipped)
                    full += int(remaining == 16)
                    spent = 0 if skipped else 1
                    if remaining != 16 - spent:
                        self.assertEqual(0, prior[0x6F], sample)
                        self.assertEqual(prior[0x50] - spent, remaining, sample)
        self.assertEqual((1571, 161, 44, 120, 20, 3), (seen, zeros, held, recoil, requests, full))
