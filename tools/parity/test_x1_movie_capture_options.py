"""Exercise X1 capture options with a synthetic BK2 and a device-free Lua host."""
from collections import defaultdict
from contextlib import redirect_stderr, redirect_stdout
from hashlib import sha256
from io import StringIO
import json
import os
from pathlib import Path
import sys
import tempfile
from types import SimpleNamespace
import unittest
from unittest.mock import patch
import zipfile

from lupa.lua54 import LuaRuntime

if __package__:
    from . import capture_x1_ride_armor_movie as capture
    from .compare_frame_advance import compare, validate
else:
    import capture_x1_ride_armor_movie as capture
    from compare_frame_advance import compare, validate


SHA1 = "C65216760BA99178100A10D98457CF11496C2097"
FRAMES = 96  # Includes a default diagnostic image at frame 95.
DOMAINS = {'WRAM': 131072, 'VRAM': 65536, 'CGRAM': 512, 'OAM': 544}
HOST = """
local frame = 0
local paused = false
local bytes = {}
for i = 0, 8191 do bytes[i] = 0 end
local function zero() return 0 end
memory = {
    usememorydomain = function(name) assert(name == 'WRAM') end,
    read_u8 = zero, read_u16_le = zero, read_u24_le = zero, read_s16_le = zero,
    read_bytes_as_array = function()
        record(paused and 'paused sample' or 'running sample', frame)
        return bytes
    end,
    getmemorydomainlist = function() return domain_names end,
    getmemorydomainsize = function(name) return assert(domain_sizes[name]) end,
    hash_region = function(offset, size, name)
        assert(offset == 0 and size == domain_sizes[name])
        record(paused and 'paused hash' or 'running hash', frame)
        return hash_region(name, frame)
    end,
}
emu = {
    framecount = function() return frame end,
    frameadvance = function()
        assert(not paused)
        frame = frame + 1
    end,
    islagged = function() return frame == 2 end,
}
client = {
    SetSoundOn = function(enabled) assert(not enabled) end,
    pause = function() record('pause', frame); paused = true end,
    unpause = function() record('unpause', frame); paused = false end,
    ispaused = function() record('ispaused', frame); return paused end,
    isturbo = function() record('isturbo', frame); return frame == turbo_frame end,
    invisibleemulation = function(hidden) assert(hidden == false); record('visible', frame) end,
    exit = function() end,
    screenshot = function(path)
        record(paused and 'paused image' or 'running image', frame)
        save_image(path, frame)
    end,
}
"""


class FallingFloorCaptureTests(unittest.TestCase):
    @unittest.skipUnless(os.environ.get('XSHARP_TEST_X1_FALLING_FLOOR_VIDEO') and
                         os.environ.get('XSHARP_TEST_X1_INTRO_CAPTURES'),
                         'Requires the legacy, normal and stepped falling floor captures')
    def test_normal_and_stepped_images_and_memory_against_the_same_movie(self):
        folder = Path(os.environ['XSHARP_TEST_X1_FALLING_FLOOR_VIDEO'])
        legacy = Path(os.environ['XSHARP_TEST_X1_INTRO_CAPTURES']) / '2'
        receipt = Path(__file__).resolve().parents[2] / 'docs/parity/x1-intro/frame-advance-falling-floor.json'
        result = compare(folder / 'normal', folder / 'stepped', json.loads(receipt.read_bytes()), legacy=legacy)
        self.assertEqual(1109, result['samplesIncludingInitial'])
        self.assertTrue(result['legacy']['sceneMatches'])
        self.assertTrue(result['legacy']['traceMatches'])


class MovieCaptureOptionsTests(unittest.TestCase):
    def setUp(self):
        folder = tempfile.TemporaryDirectory()
        self.addCleanup(folder.cleanup)
        self.root = Path(folder.name).resolve()
        self.movie = self.root / 'input movie.bk2'
        with zipfile.ZipFile(self.movie, 'w') as movie:
            movie.writestr('Header.txt', f'Platform SNES\nCore BSNESv115+\nemuVersion Version 2.11\nSHA1 {SHA1}\n')
            movie.writestr('Input Log.txt', '[Input]\n' + '|...|\n' * FRAMES + '[/Input]\n')
        self.payload = self.root / 'placeholder'
        self.payload.write_bytes(b'synthetic input')
        self.user_config = self.root / 'config.ini'
        self.user_config.write_text(json.dumps(dict(
            PathEntries={'Paths': []}, PreferredCores={'SNES': 'Snes9x'},
            SoundEnabled=True, ClockThrottle=False, Unthrottled=True, FrameSkip=4,
            SpeedPercent=800, SpeedPercentAlternate=400, SkipLagFrame=True,
            AutoMinimizeSkipping=True, TurboSeek=True, VSyncThrottle=True,
            SuperHawkThrottle=True, SoundThrottle=True)), encoding='utf-8')
        self.images = []
        self.events = defaultdict(list)
        self.domains = DOMAINS
        self.turbo_frame = None

    def simulate(self, command, **kwargs):
        self.assertIn('--movie=' + str(self.output / 'source.bk2'), command)
        self.assertIn('--config=' + str(self.output / 'config.json'), command)
        self.assertIn('--lua=' + str(self.output / 'capture.lua'), command)

        def save_image(path, frame):
            self.assertEqual(Path(path), self.output / f'native-{frame}.png')
            self.images.append(frame)
            Path(path).write_bytes(bytes([frame]))

        lua = LuaRuntime()
        lua.globals().save_image = save_image
        lua.globals().record = lambda event, frame: self.events[event].append(frame)
        lua.globals().domain_names = lua.table_from(list(self.domains))
        lua.globals().domain_sizes = lua.table_from(self.domains)
        lua.globals().hash_region = self.hash_region
        lua.globals().turbo_frame = self.turbo_frame
        lua.execute(HOST)
        lua.execute((self.output / 'capture.lua').read_text(encoding='utf-8'))

    @staticmethod
    def hash_region(name, frame):
        return sha256(f'{name}-{frame}'.encode()).hexdigest().upper()

    def generate(self, *options):
        self.output = Path(tempfile.mkdtemp(dir=self.root))
        argv = ['capture', '--movie', str(self.movie), '--rom', str(self.payload),
                '--bizhawk', str(self.root / 'mock.exe'), '--output', str(self.output), *options]
        startup = SimpleNamespace(STARTUPINFO=lambda: SimpleNamespace(dwFlags=0), STARTF_USESHOWWINDOW=1)
        with (patch.object(sys, 'argv', argv), patch.object(capture, 'subprocess', startup),
              patch.object(capture.hashlib, 'sha1') as sha1,
              patch.object(capture, 'run_background', side_effect=self.simulate) as launch,
              redirect_stdout(StringIO())):
            self.launch = launch
            sha1.return_value.hexdigest.return_value = SHA1
            capture.main()
            launch.assert_called_once()
        self.config = json.loads((self.output / 'config.json').read_text(encoding='utf-8'))
        self.metadata = json.loads((self.output / 'metadata.json').read_text(encoding='utf-8'))
        self.assertEqual(self.metadata['frames'], FRAMES)
        self.assertEqual((self.output / 'scene.bin').stat().st_size, (FRAMES + 1) * 8192)
        self.assertEqual(self.config['PreferredCores']['SNES'], 'BSNESv115+')
        self.assertFalse(self.config['SoundEnabled'])

    def assert_visual_capture(self, *, clock=True):
        self.assertTrue(self.metadata['accurate_video'])
        self.assertEqual(self.metadata['capture_mode'], 'normal' if clock else 'frame-advance')
        self.assertIs(self.config['ClockThrottle'], clock)
        self.assertIn(0, self.events['visible'])
        self.assertEqual(self.config['SpeedPercent'], 100)
        self.assertEqual(self.config['SpeedPercentAlternate'], 100)
        self.assertEqual(self.config['FrameSkip'], 0)
        for key in ('Unthrottled', 'TurboSeek', 'AutoMinimizeSkipping', 'SkipLagFrame',
                    'SuperHawkThrottle', 'VSyncThrottle', 'SoundThrottle'):
            self.assertFalse(self.config[key], key)

    def assert_invalid_audit(self, filename, lines, reason):
        path = self.output / filename
        path.write_text('\n'.join(lines) + '\n', encoding='utf-8')
        key = 'trace_sha256' if filename == 'frames.csv' else 'memory_sha256'
        self.metadata[key] = capture.digest(path)
        (self.output / 'metadata.json').write_text(json.dumps(self.metadata), encoding='utf-8')
        with self.assertRaisesRegex(ValueError, reason):
            validate(self.output, 'normal')

    def test_audit_requires_continuous_indices_in_both_rehashed_traces(self):
        for filename in ('frames.csv', 'domains.csv'):
            self.generate('--audit-frames')
            lines = (self.output / filename).read_text(encoding='utf-8').splitlines()
            for case, values in (
                    ('missing zero', [lines[0], *lines[2:]]),
                    ('duplicate', [*lines[:4], lines[3], *lines[5:]]),
                    ('extra', [*lines, lines[-1]]),
                    ('blank', [*lines[:4], '', *lines[5:]]),
                    ('short', [*lines[:-1], str(FRAMES)]),
                    ('missing end', lines[:-1])):
                with self.subTest(filename=filename, case=case):
                    self.assert_invalid_audit(filename, values, filename)

    def test_x1_audit_requires_all_four_domains_in_capture_order(self):
        self.generate('--audit-frames')
        lines = (self.output / 'domains.csv').read_text(encoding='utf-8').splitlines()
        for columns in ((0, 1), (0, 1, 3, 2, 4), (0, 1, 2, 2, 4), (0, 1, 2, 3, 4, 4)):
            with self.subTest(columns=columns):
                values = [','.join(row.split(',')[i] for i in columns) for row in lines]
                self.assert_invalid_audit('domains.csv', values, 'domains')

    def test_audit_checks_movie_and_rom_hashes_and_trace_size(self):
        self.generate('--audit-frames')
        for key, value, reason in (('movie_sha256', 'z' * 64, 'hash'), ('rom_sha1', '1' * 39, 'hash'),
                                   ('frames', -1, 'frame count'), ('scene_bytes_per_frame', 0, 'WRAM')):
            with self.subTest(key=key):
                metadata = {**self.metadata, key: value}
                (self.output / 'metadata.json').write_text(json.dumps(metadata), encoding='utf-8')
                with self.assertRaisesRegex(ValueError, reason):
                    validate(self.output, 'normal')

    def test_rehashed_memory_trace_rejects_malformed_domain_hashes(self):
        self.generate('--audit-frames')
        lines = (self.output / 'domains.csv').read_text(encoding='utf-8').splitlines()
        for invalid in ('Z' * 64, '1234', '0' * 63 + ' '):
            with self.subTest(invalid=invalid):
                last = lines[-1].rsplit(',', 1)[0] + ',' + invalid
                self.assert_invalid_audit('domains.csv', [*lines[:-1], last], 'hash')

    def test_comparison_detects_a_repeated_image_even_if_the_metadata_matches_it(self):
        self.generate('--audit-frames')
        normal = self.output
        self.generate('--audit-frames', '--frame-advance')
        self.assertEqual(compare(normal, self.output)['samplesIncludingInitial'], FRAMES + 1)
        changed = self.output / 'native-2.png'
        changed.write_bytes((self.output / 'native-1.png').read_bytes())
        self.metadata['screen_sha256']['2'] = capture.digest(changed)
        (self.output / 'metadata.json').write_text(json.dumps(self.metadata), encoding='utf-8')
        with self.assertRaisesRegex(ValueError, 'Image differs at frame 2'):
            compare(normal, self.output)

    def test_reference_accepts_runtime_variation_but_requires_the_original_frame_sequence(self):
        self.generate('--audit-frames')
        normal = self.output
        self.generate('--audit-frames', '--frame-advance')
        receipt = compare(normal, self.output)
        receipt.update(normalSeconds=0, steppedSeconds=0)
        self.assertEqual(compare(normal, self.output, receipt)['samplesIncludingInitial'], FRAMES + 1)
        for key, value in [('orderedImageDigestSHA256', '0' * 64), ('domains', ['WRAM:131072']),
                           ('memory_sha256', '0' * 64), ('movie_sha256', '0' * 64)]:
            with self.subTest(key=key), self.assertRaisesRegex(ValueError, key):
                compare(normal, self.output, dict(receipt, **{key: value}))

    def test_legacy_images_can_lag_while_the_logic_trace_still_matches(self):
        self.generate('--audit-frames')
        normal = self.output
        self.generate('--audit-frames', '--frame-advance')
        stepped = self.output
        self.generate()
        (self.output / 'native-95.png').write_bytes((normal / 'native-93.png').read_bytes())
        receipt = compare(normal, stepped, legacy=self.output)
        self.assertEqual(receipt['legacy'], dict(images=2, matching=1, otherMatchingIndices={'95': [93]},
                                                sceneMatches=True, traceMatches=True))
        with self.assertRaisesRegex(ValueError, 'requires --legacy'):
            compare(normal, stepped, receipt)
        (self.output / 'scene.bin').write_bytes(b'changed')
        with self.assertRaisesRegex(ValueError, 'reference changed: legacy'):
            compare(normal, stepped, receipt, legacy=self.output)

    def test_default_diagnostic_images_use_normal_speed(self):
        original = self.user_config.read_bytes()
        self.generate()
        self.assert_visual_capture()
        self.assertEqual(self.images, [0, 95])
        self.assertEqual(self.user_config.read_bytes(), original)

    def test_inclusive_window_keeps_lagged_frames_and_hashes_only_requested_images(self):
        self.generate('--screenshot-window', '1', '3')
        self.assert_visual_capture()
        self.assertEqual(self.images, [0, 1, 2, 3, 95])
        self.assertEqual(self.metadata['screen_sha256'], {
            str(i): capture.digest(self.output / f'native-{i}.png') for i in (1, 2, 3)})

    def test_frame_advance_pauses_each_sample_and_never_runs_unthrottled(self):
        self.generate('--frame-advance')
        self.assert_visual_capture(clock=False)
        frames = list(range(FRAMES + 1))
        self.assertEqual(self.events['pause'], frames)
        self.assertEqual(self.events['unpause'], frames[:-1])
        self.assertEqual(self.events['paused sample'], frames)
        self.assertEqual(self.events['paused image'], [0, 95])
        self.assertEqual(set(self.events['ispaused']), set(frames))
        self.assertEqual(set(self.events['isturbo']), set(frames))

    def test_frame_advance_aborts_before_sampling_a_turbo_frame(self):
        self.turbo_frame = 2
        with self.assertRaisesRegex(RuntimeError, 'Expected paused capture'):
            self.generate('--frame-advance')
        self.assertEqual(self.events['paused sample'], [0, 1])

    def assert_audit(self):
        frames = list(range(FRAMES + 1))
        self.assertEqual(self.images, frames)
        self.assertEqual(self.metadata['screen_sha256'], {
            str(i): capture.digest(self.output / f'native-{i}.png') for i in frames})
        trace = self.output / 'domains.csv'
        self.assertEqual(self.metadata['memory_sha256'], capture.digest(trace))
        header, *rows = trace.read_text(encoding='utf-8').splitlines()
        self.assertEqual(header.split(','), ['frame', *(f'{k}:{v}' for k, v in self.domains.items())])
        self.assertEqual(len(rows), len(frames))
        for i, row in enumerate(rows):
            self.assertEqual(row.split(','), [str(i), *(self.hash_region(k, i) for k in self.domains)])

    def test_audit_frames_at_normal_speed_covers_all_images_and_available_domains(self):
        self.generate('--audit-frames')
        self.assert_visual_capture()
        self.assert_audit()

    def test_audit_frames_with_frame_advance_works_with_only_wram(self):
        self.domains = {'WRAM': DOMAINS['WRAM']}
        self.generate('--frame-advance', '--audit-frames')
        self.assert_visual_capture(clock=False)
        self.assert_audit()
        self.assertEqual(self.events['paused hash'], self.images)
        self.assertEqual(self.events['paused image'], self.images)
        # Generic captures can still be inspected, but a partial BSNES run cannot certify X1.
        with self.assertRaisesRegex(ValueError, 'domains'):
            validate(self.output, 'frame-advance')
        self.metadata['core'] = 'other'
        (self.output / 'metadata.json').write_text(json.dumps(self.metadata), encoding='utf-8')
        self.assertEqual(validate(self.output, 'frame-advance')[1], ['frame', 'WRAM:131072'])

    def test_audit_frames_requires_wram(self):
        self.domains = {'VRAM': DOMAINS['VRAM']}
        with self.assertRaisesRegex(RuntimeError, 'WRAM'):
            self.generate('--audit-frames')

    def test_logic_only_omits_all_images_including_frame_zero(self):
        self.generate('--logic-only')
        self.assertFalse(self.config['ClockThrottle'])
        self.assertTrue(self.config['Unthrottled'])
        self.assertFalse(self.metadata['accurate_video'])
        self.assertEqual(self.metadata['capture_mode'], 'logic-only')
        self.assertNotIn('screen_sha256', self.metadata)
        self.assertEqual(self.images, [])

    def test_conflicting_options_rejected_before_launch(self):
        for options in (('--logic-only', '--screenshot-window', '1', '3'),
                        ('--logic-only', '--frame-advance'), ('--logic-only', '--audit-frames'),
                        ('--audit-frames', '--screenshot-window', '1', '3')):
            with self.subTest(options=options):
                with redirect_stderr(StringIO()) as error, self.assertRaises(SystemExit) as failure:
                    self.generate(*options)
                self.assertEqual(failure.exception.code, 2)
                self.assertIn(options[0], error.getvalue().splitlines()[-1])
                self.launch.assert_not_called()

    def test_rejects_zero_reversed_and_out_of_movie_intervals_before_launch(self):
        for option in ('--screenshot-window', '--position-write-window', '--rng-window'):
            for first, last in ((0, 1), (3, 2), (1, FRAMES + 1)):
                with self.subTest(option=option, first=first, last=last):
                    with self.assertRaisesRegex(ValueError, 'interval must be within the movie'):
                        self.generate(option, str(first), str(last))
                    self.launch.assert_not_called()


if __name__ == '__main__':
    unittest.main()
