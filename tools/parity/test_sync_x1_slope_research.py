from pathlib import Path
import tempfile
import unittest
from sync_x1_slope_research import sync


class X1SlopeResearchSyncTests(unittest.TestCase):
    def test_basic_buster_catalog_preserves_the_previous_three_packets(self):
        with tempfile.TemporaryDirectory() as directory:
            p=Path(directory);(p/'HunterBaseStudio.sln').touch();(p/'.git').mkdir()
            for catalog in ('slopes','item-drops','axemax'):sync(p,True,catalog)
            research=p/'src/HunterBaseStudio.Games.Mmx1/Research'
            previous={f.name:f.read_bytes() for f in research.glob('*.json')}
            sync(p,True,'basic-buster');sync(p,False,'basic-buster')
            self.assertTrue((research/'mmx1-basic-buster.json').is_file())
            for name,raw in previous.items():self.assertEqual(raw,(research/name).read_bytes())

    def test_axemax_catalog_preserves_the_other_two_research_packets(self):
        with tempfile.TemporaryDirectory() as directory:
            p=Path(directory);(p/'HunterBaseStudio.sln').touch();(p/'.git').mkdir()
            for catalog in ('slopes','item-drops'):sync(p,True,catalog)
            research=p/'src/HunterBaseStudio.Games.Mmx1/Research'
            previous={f.name:f.read_bytes() for f in research.glob('*.json')}
            sync(p,True,'axemax');sync(p,False,'axemax')
            self.assertTrue((research/'mmx1-axemax.json').is_file())
            for name,raw in previous.items():self.assertEqual(raw,(research/name).read_bytes())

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

    def test_item_drop_catalog_is_explicit_and_preserves_the_slope_catalog(self):
        with tempfile.TemporaryDirectory() as directory:
            p=Path(directory);(p/'HunterBaseStudio.sln').touch();(p/'.git').mkdir()
            sync(p,True);slope=p/'src/HunterBaseStudio.Games.Mmx1/Research/mmx1-slope-contact.json'
            before=slope.read_bytes()
            sync(p,True,'item-drops');sync(p,False,'item-drops')
            self.assertEqual(before,slope.read_bytes())
            self.assertTrue((slope.parent/'mmx1-item-drops.json').is_file())
            with self.assertRaisesRegex(ValueError,'catalog'):sync(p,True,'unknown')
