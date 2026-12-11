import hashlib
import json
import os
from pathlib import Path
import tempfile
import unittest
import extract_x1_item_drop_source as source

ROM=Path(os.environ.get('XSHARP_TEST_ROM_X1',str(source.ROOT/'XSharp/Assets/ROMs/ShittyDash.mmx')))

class X1ItemDropSourceTests(unittest.TestCase):
    def test_unknown_revision_is_rejected(self):
        with tempfile.TemporaryDirectory() as directory:
            p=Path(directory)/'wrong.sfc';p.write_bytes(bytes(32768))
            with self.assertRaisesRegex(ValueError,'Unsupported'):source.extract_variant(p)

    def test_retained_revisions_preserve_helper_relocation_and_raw_drop_weights(self):
        data=json.loads(source.OUT.read_text())
        self.assertEqual(source.SCHEMA,data['schema'])
        self.assertEqual([source.USA,source.REV1],[v['romSha1'] for v in data['variants']])
        for variant,entry in zip(data['variants'],[0x84A37F,0x84A384]):
            by={s['name']:s for s in variant['symbols']}
            self.assertEqual(8,len(by))
            self.assertEqual(entry,int(by['Drops.Selector']['address'].replace(':',''),16))
            for row in by.values():
                raw=bytes.fromhex(row['bytes'])
                self.assertEqual(row['length'],len(raw))
                self.assertEqual(row['sha256'],hashlib.sha256(raw).hexdigest().upper())
            raw=bytes.fromhex(by['RayBit.FatalWeaponHit']['bytes'])
            self.assertEqual(bytes.fromhex('A901'),raw[4:6])
            self.assertEqual(entry,int.from_bytes(raw[7:10],'little'))
            self.assertEqual([158,32,32,16,16,2,0,0],list(bytes.fromhex(by['Drops.Weights.Standard']['bytes'])))
            self.assertEqual([62,6,98,31,219,5,117,31],list(bytes.fromhex(by['Drops.Weights.ProjectileOverflow']['bytes'])))

    @unittest.skipUnless(ROM.is_file(),'Provide the supported X1 USA1.0 source')
    def test_supported_primary_regenerates_all_retained_symbols_and_bytes(self):
        data=json.loads(source.OUT.read_text())
        self.assertEqual(data['variants'][0],source.extract_variant(ROM))

if __name__=='__main__':unittest.main()
