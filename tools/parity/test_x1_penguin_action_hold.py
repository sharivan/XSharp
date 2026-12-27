"""The native action $18 has more than one writer. Check retained owners and the charge gate."""
import gzip
import hashlib
import json
import os
from pathlib import Path
import unittest

import audit_x1_arrival_decode as decode
import compare_movie_scene as compare


ROOT = Path(decode.__file__).resolve().parents[2]
ROM = os.getenv('XSHARP_TEST_ROM_X1_REV1')


class X1ActionHoldTests(unittest.TestCase):
    @unittest.skipUnless(ROM, 'Provide the X1 USA Rev 1 image')
    def test_charge_precedes_the_action_dispatch_and_the_input_lock(self):
        rom = decode.read_rom(Path(ROM).read_bytes())

        def offset(address):
            return ((address >> 16) & 127) * 0x8000 + (address & 0x7FFF)

        def word(address):
            return decode.word(rom, offset(address))

        def call(address):
            i = offset(address)
            self.assertEqual(0x22, rom[i])
            return int.from_bytes(rom[i+1:i+4], 'little')

        self.assertEqual(0x97D2, word(0x818296))
        self.assertEqual(0x82A6, word(0x8182A4))
        self.assertEqual(0x7DA5, word(0x8197D2))
        self.assertEqual(0x5AC6, word(0x81980B))
        self.assertEqual(0x0249, word(0x819837))
        self.assertEqual(0x8285, word(0x819839))
        self.assertEqual(0x6EA5, word(0x81983B))
        self.assertEqual(0x58A6, word(0x81983F))
        # Both the opening door and the first restricted boss visit save +$6A.
        self.assertEqual(0x849F8A, call(0x81E725))
        self.assertEqual(0x84A677, call(0x81BB57))
        self.assertEqual([0xA696, 0xA6D5], [word(a) for a in (0x84A67C, 0x84A67E)])
        self.assertEqual(0x849F8A, call(0x84A6C6))
        self.assertEqual([0x0C12, 0x0C16], [word(a) for a in (0x849F92, 0x849F95)])
        self.assertEqual(0x18A9, word(0x849F97))
        self.assertEqual(0x0BAA, word(0x849F9A))
        self.assertEqual(0x849FB2, call(0x81E798))
        self.assertEqual(0x849FCE, call(0x81E79C))
        self.assertEqual(0x849FB2, call(0x84A762))
        self.assertEqual(0x849FEB, call(0x84A76D))

    def scene(self, name):
        folder = ROOT / 'docs/parity' / name / 'native'
        meta = json.loads((folder / 'metadata.json').read_bytes())
        raw = gzip.decompress((folder / 'scene.bin.gz').read_bytes())
        self.assertEqual((decode.SHA1, 'BSNESv115+'), (meta['rom_sha1'], meta['core']))
        self.assertEqual(meta['scene_sha256'], hashlib.sha256(raw).hexdigest().upper())
        self.assertEqual((meta['frames'] + 1) * decode.STRIDE, len(raw))
        return memoryview(raw)

    @staticmethod
    def project(data, action, previous, heart=False):
        x = dict(controllerName=action, x1=dict(heartHold=heart, savedControllerName=previous))
        row = dict(camera=None, player=dict(position=[0, 0], health=0, state=dict(alive=True, player=x)),
                   other=dict(level=dict(stage=8), timing={}, rng=0))
        return compare.measurements('x1', data, row)

    def test_the_two_doors_and_defeat_report_distinct_active_and_saved_actions(self):
        fight = self.scene('penguin-fight')
        ending = self.scene('penguin-stage-ending')
        for raw, first, end, action, prior in (
                (ending, 556, 608, 'DOOR_HOLD', 'FALL'), (fight, 84, 136, 'DOOR_HOLD', 'DASH'),
                (fight, 2173, 2233, 'BOSS_HOLD', 'LAND')):
            for frame in range(first, end):
                data = raw[frame * decode.STRIDE:(frame + 1) * decode.STRIDE]
                self.assertEqual((0x18, 2), tuple(data[0xBAA:0xBAC]))
                self.assertEqual(bytes([1]) * 6, data[0x1F13:0x1F19])
                self.assertEqual(data[0xC12], data[0xC16])
                metrics = self.project(data, action, prior)
                for field in ('controllerFamily', 'rawStateFamily'):
                    self.assertEqual(((action,), action), metrics[field])
                expected, actual = metrics['x1SavedControllerFamily']
                self.assertIn(prior, expected)
                self.assertEqual(prior, actual)
            # The owner comes from WRAM, even when the managed controller
            # supplies a different family and erases the saved action.
            wrong = self.project(data, 'HEART_HOLD', None, heart=True)
            self.assertEqual(((action,), 'HEART_HOLD'), wrong['controllerFamily'])
            self.assertIsNone(wrong['x1SavedControllerFamily'][1])
            release = raw[end * decode.STRIDE:(end + 1) * decode.STRIDE]
            self.assertNotIn('x1SavedControllerFamily', self.project(release, prior, None))

    def test_dormant_and_differently_dispatched_records_do_not_claim_the_heart(self):
        data = bytearray(8192)
        data[0xBA9:0xBAC] = bytes([2, 0x18, 2])
        data[0x1F13:0x1F19] = bytes([1]) * 6
        data[0xC12] = 8
        data[0x1628] = 1
        data[0x1629] = 4
        data[0x1632] = 7
        data[0x0E68] = 255
        data[0x0E69] = 6
        data[0x0E6B] = 4
        data[0x0E72] = 2
        heart = self.project(data, 'HEART_HOLD', 'FALL', heart=True)
        self.assertEqual((('HEART_HOLD',), 'HEART_HOLD'), heart['rawStateFamily'])
        self.assertEqual((('FALL',), 'FALL'), heart['x1SavedControllerFamily'])


if __name__ == '__main__':
    unittest.main()
