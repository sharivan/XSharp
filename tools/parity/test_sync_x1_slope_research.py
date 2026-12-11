from pathlib import Path
import tempfile
import unittest
from sync_x1_slope_research import sync


class X1SlopeResearchSyncTests(unittest.TestCase):
    def test_unrecognized_destination_is_rejected_before_writing(self):
        with tempfile.TemporaryDirectory() as directory:
            p=Path(directory)
            with self.assertRaisesRegex(ValueError,'checkout'):sync(p,True)
            self.assertEqual([],list(p.iterdir()))

    def test_check_reports_missing_metadata_without_publishing_it(self):
        with tempfile.TemporaryDirectory() as directory:
            p=Path(directory);(p/'HunterBaseStudio.sln').touch();(p/'.git').mkdir()
            with self.assertRaisesRegex(ValueError,'differs'):sync(p)
            self.assertFalse((p/'src').exists())

    def test_apply_copies_only_the_catalog_and_check_rejects_a_changed_copy(self):
        with tempfile.TemporaryDirectory() as directory:
            p=Path(directory);(p/'HunterBaseStudio.sln').touch();(p/'.git').mkdir()
            untouched=p/'user.txt';untouched.write_bytes(b'user source')
            sync(p,True);sync(p)
            self.assertEqual(b'user source',untouched.read_bytes())
            target=p/'src/HunterBaseStudio.Games.Mmx1/Research/mmx1-slope-contact.json'
            target.write_bytes(b'changed')
            with self.assertRaisesRegex(ValueError,'differs'):sync(p)
