"""Do not weaken saved-state requirements when accepting the separate reset capture."""
from hashlib import sha1
import os
import unittest
from pathlib import Path
from tempfile import TemporaryDirectory
from unittest import TestCase, mock
from zipfile import ZipFile

import linux_movie_audit as audit
import linux_x2_power_reference as reset


class ResetReferenceTests(TestCase):
    def setUp(self):
        temp = TemporaryDirectory()
        self.addCleanup(temp.cleanup)
        self.root = Path(temp.name)
        self.movie = self.root / 'reset.bk2'
        self.rom = self.root / 'rom'
        self.rom.write_bytes(b'fake')
        self.cx4 = self.root / 'cx4'
        self.cx4.write_bytes(b'private')

    def recording(self, header='', state=None):
        with ZipFile(self.movie, 'w') as archive:
            archive.writestr('Header.txt', 'Platform SNES\nemuVersion Version 2.11\nCore BSNESv115+\n' +
                             'SHA1 ' + sha1(self.rom.read_bytes()).hexdigest() + '\n' + header)
            archive.writestr('Input Log.txt', '|.|\n' * 60)
            archive.writestr('SyncSettings.json', '{"o":{}}')
            if state:
                archive.writestr(state, b'x')

    def inspect(self):
        with mock.patch.dict(audit.REVISIONS, X2=sha1(b'fake').hexdigest()), \
                mock.patch.object(audit, 'CX4', sha1(b'private').hexdigest()):
            return audit.inspect(self.movie, self.rom, self.cx4, power_on=True)

    def test_reset_omits_the_firmware_header_but_never_the_device(self):
        self.recording()
        self.assertEqual(('X2', 60), self.inspect())
        with self.assertRaisesRegex(ValueError, 'embedded'):
            audit.inspect(self.movie, self.rom, self.cx4)
        self.cx4.write_bytes(b'wrong')
        with self.assertRaisesRegex(ValueError, 'CX4'):
            self.inspect()

    def test_conflicting_headers_and_saved_payloads_fail_closed(self):
        for header, state in [('SNES_Firmware_CX4 invalid', None), ('StartsFromSavestate True', None),
                              ('StartsFromSaveRam True', None), ('', 'Core.bin.zst'), ('', 'SaveRAM.bin'),
                              ('', 'SaveRam'), ('', 'Core.txt')]:
            with self.subTest(header=header, state=state), self.assertRaises(ValueError):
                self.recording(header, state)
                self.inspect()

    def test_expected_hash_comes_from_the_existing_receipt(self):
        row = reset.reference()
        self.assertEqual(7600, row['inputs'])
        self.assertEqual('7DF82696ECE73ACBBCCD2D1C84FFB1EA8140C3E80953A33FE907E4649117A9A2', row['scene_sha256'])
        lua = reset.script(self.root, row['inputs'])
        self.assertIn('not movie.startsfromsavestate()', lua)
        self.assertIn('movie.length()==7600', lua)
        self.assertIn('assert(first == 0', lua)
        self.assertIn('not client.isturbo()', lua)
        self.assertIn('cfg.SpeedPercent==100', lua)
        self.assertIn('not client.GetSoundOn()', lua)
        self.assertIn('movie.getreadonly()', lua)

    @unittest.skipUnless(os.getenv('XSHARP_TEST_X2_RESET_LINUX'), 'Set a private Linux X2 reset capture')
    def test_entire_recording_including_all_post_input_lag_flags(self):
        from types import SimpleNamespace
        folder = Path(os.environ['XSHARP_TEST_X2_RESET_LINUX'])
        result = reset.run(SimpleNamespace(folder=folder, capture=False, adapter=False))
        self.assertEqual((7601, 43, False), (result['samples'], result['lagAfterInput'], result['wholeSceneParity']))
        _, rows = audit.read_trace(folder / 'frames.csv', 'X2', result['samples'])
        self.assertEqual([1, 2, *range(25, 62), 681, 4938, 4954, 4960],
                         [i for i, row in enumerate(rows) if i and row[1] == "1"])
