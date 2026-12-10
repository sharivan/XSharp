import json,os,unittest
from pathlib import Path
from extract_x1_sea_attacker_source import ROOT,extract,render
class SeaAttackerSourceTests(unittest.TestCase):
 def test_bad_revision_is_rejected(self):
  with self.assertRaisesRegex(ValueError,'Unsupported'):extract(bytes(0x80000))
 def test_retained_data_and_five_native_emitters(self):
  d=json.loads((ROOT/'docs/enemies/native/sea-attacker-source.json').read_text(encoding='utf-8-sig'))
  self.assertEqual(render(d),(ROOT/'XSharpShared/Engine/Enemies/X1/X1SeaAttackerData.g.cs').read_text(encoding='utf-8-sig'))
  self.assertEqual([1,1,0,1,1],[p['nativeSubtype'] for p in d['placements']])
  self.assertEqual([1]*5,[p['level'] for p in d['placements']])
 @unittest.skipUnless(os.environ.get('XSHARP_TEST_ROM_X1'),'Provide X1 ROM')
 def test_rom_regenerates_source(self):
  self.assertEqual(extract(Path(os.environ['XSHARP_TEST_ROM_X1']).read_bytes()),json.loads((ROOT/'docs/enemies/native/sea-attacker-source.json').read_text(encoding='utf-8-sig')))
if __name__=='__main__':unittest.main()
