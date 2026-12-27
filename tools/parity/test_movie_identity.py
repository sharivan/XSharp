"""BK2 identity tests use generated headers and padded input lines only."""
import hashlib
from pathlib import Path
from tempfile import TemporaryDirectory
import unittest
from zipfile import ZipFile

from movie_identity import inspect_movie


class MovieIdentityTests(unittest.TestCase):
    def setUp(self):
        tmp = TemporaryDirectory()
        self.addCleanup(tmp.cleanup)
        self.path = Path(tmp.name, 'Not the game name.bk2')

    def movie(self, sha='C65216760BA99178100A10D98457CF11496C2097', extra='', inputs=' |1|\r\t|2|\r'):
        with ZipFile(self.path, 'w') as archive:
            archive.writestr('Header.txt', '\ufeffPlatform SNES\rCore BSNESv115+\remuVersion Version 2.11\r'
                             f'Author private\rSHA1 {sha}\r{extra}')
            archive.writestr('Input Log.txt', '\ufeff[Input]\rLogKey:|pad|\r' + inputs + '[/Input]')

    def test_identity_comes_from_revision_and_raw_archive(self):
        for sha, game in [('449a00631208fbcc8d58209e66d0d488674b7fb1', 'x1'),
                          ('c65216760ba99178100a10d98457cf11496c2097', 'x1'),
                          ('637079014421563283cded6aeaa0604597b2e33c', 'x2'),
                          ('b226f7ec59283b05c1e276e2f433893f45027cac', 'x3')]:
            with self.subTest(game=game):
                self.movie(sha, 'StartsFromSavestate True')
                self.assertEqual(inspect_movie(self.path), dict(
                    movie=self.path.name, game=game, movieSha256=hashlib.sha256(self.path.read_bytes()).hexdigest(),
                    inputs=2, core='BSNESv115+', platform='SNES', emuVersion='Version 2.11',
                    romSha1=sha.upper(), startsFromSavestate=True))

    def test_bad_or_ambiguous_identity(self):
        for change in [dict(sha='0' * 40), dict(extra='SHA1 ' + '0' * 40), dict(extra='Core Snes9x'),
                       dict(extra='StartsFromSavestate invalid'), dict(extra='  SHA1 ABC'),
                       dict(extra='Author second'), dict(extra='Malformed'), dict(inputs='')]:
            with self.subTest(change=change), self.assertRaises(ValueError):
                self.movie(**change)
                inspect_movie(self.path)

    def test_no_start_flag_and_duplicate_members(self):
        self.movie()
        self.assertFalse(inspect_movie(self.path)['startsFromSavestate'])
        with ZipFile(self.path, 'a') as archive:
            with self.assertWarns(UserWarning):
                archive.writestr('Input Log.txt', '|3|')
        with self.assertRaisesRegex(ValueError, 'Duplicate'):
            inspect_movie(self.path)


if __name__ == '__main__':
    unittest.main()
