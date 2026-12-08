import json,os,unittest
from pathlib import Path
from extract_x1_jamminger_source import ROOT,extract,render
class JammingerSourceTests(unittest.TestCase):
 def test_revision_is_guarded(self):
  with self.assertRaisesRegex(ValueError,'Unsupported'):extract(bytes(0x80000))
 def test_runtime_tables_match_retained_source(self):
  data=json.loads((ROOT/'docs/enemies/native/jamminger-source.json').read_text(encoding='utf-8-sig'))
  self.assertEqual((ROOT/'XSharpShared/Engine/Enemies/X1/X1JammingerData.g.cs').read_text(encoding='utf-8-sig'),render(data))
  self.assertEqual(32,data['behavior']['deceleration']);self.assertEqual(160,data['behavior']['homeDistance'])
 @unittest.skipUnless(os.environ.get('XSHARP_TEST_ROM_X1'),'Provide X1 ROM')
 def test_supported_rom_regenerates_the_exact_receipt(self):
  actual=extract(Path(os.environ['XSHARP_TEST_ROM_X1']).read_bytes())
  self.assertEqual(json.loads((ROOT/'docs/enemies/native/jamminger-source.json').read_text(encoding='utf-8-sig')),actual)
if __name__=='__main__':unittest.main()
