import json,os,unittest
from pathlib import Path
from extract_x1_flammingle_source import ROOT,extract,render
class FlammingleSourceTests(unittest.TestCase):
 def test_unsupported_revision_is_rejected(self):
  with self.assertRaisesRegex(ValueError,'Unsupported'):extract(bytes(0x80000))
 def test_retained_data_matches_runtime_tables(self):
  data=json.loads((ROOT/'docs/enemies/native/flammingle-source.json').read_text(encoding='utf-8-sig'))
  self.assertEqual(render(data),(ROOT/'XSharpShared/Engine/Enemies/X1/X1FlammingleData.g.cs').read_text(encoding='utf-8-sig'))
  self.assertEqual(120,data['behavior']['wait']);self.assertEqual(4,data['behavior']['projectileHealth'])
 @unittest.skipUnless(os.environ.get('XSHARP_TEST_ROM_X1'),'Provide X1 ROM')
 def test_rom_regenerates_the_exact_receipt(self):
  actual=extract(Path(os.environ['XSHARP_TEST_ROM_X1']).read_bytes())
  self.assertEqual(json.loads((ROOT/'docs/enemies/native/flammingle-source.json').read_text(encoding='utf-8-sig')),actual)
if __name__=='__main__':unittest.main()
