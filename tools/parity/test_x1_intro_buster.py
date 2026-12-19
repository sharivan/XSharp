"""Check X1 semi-charge crops against native OBJ parts and normal-speed video."""
import csv
import hashlib
import os
from pathlib import Path
import unittest

from test_x1_intro_opening_pixels import READ_PNG, ROOT, VIDEO, first_movie, rgb5
from x1_intro_buster import CELLS, PARTS, audit_busters, expected_draws

ROM = os.environ.get('XSHARP_TEST_ROM_X1_REV1')


class IntroBusterTests(unittest.TestCase):
    def test_slot_reuse_and_duplicate_owners(self):
        frame = bytearray(8192)
        frame[0x1228] = 1
        frame[0x1236] = 0x81
        shot = dict(type='BusterLemon', x=0, y=0, MarkedToRemove=False, shotSlot=0x1228,
                    sprite=dict(Visible=True, vx=0, vy=0))
        self.assertTrue(audit_busters([shot], frame, {})[4])
        self.assertFalse(audit_busters([shot, shot], frame, {})[4])
        self.assertFalse(audit_busters([dict(shot, shotSlot=0x1268)], frame, {})[4])
        self.assertFalse(audit_busters([dict(shot, MarkedToRemove=True)], frame, {})[4])

    def test_contact_preserves_flight_until_the_hit_script_starts(self):
        frame = bytearray(8192)
        slot = memoryview(frame)[0x1228:0x1268]
        slot[0], slot[1], slot[10], slot[14], slot[17] = 1, 8, 1, 129, 64
        slot[20:24] = bytes((0x52, 0xAB, 14, 4))
        camera = dict(camera_x=0, camera_y=0)
        keys = ('left', 'top', 'width', 'height', 'pivotX', 'pivotY', 'mirrored')
        sprite = dict(Visible=True, vx=0, vy=0, busterDraws=[dict(zip(keys, (*CELLS[4], False)))])
        shot = dict(type='BusterSemiCharged', x=0, y=0, MarkedToRemove=False, shotSlot=0x1228,
                    CurrentStateID=1, sprite=sprite)
        self.assertEqual((1, 1), audit_busters([shot], frame, camera)[-2:])
        slot[20], slot[23] = 0x60, 0
        self.assertEqual((1, 0), audit_busters([shot], frame, camera)[-2:])
        shot['CurrentStateID'] = 2
        self.assertEqual((1, 0), audit_busters([shot], frame, camera)[-2:])
        sprite['busterDraws'] = [dict(zip(keys, (*CELLS[7], False)))]
        self.assertEqual((1, 1), audit_busters([shot], frame, camera)[-2:])

    def test_column_255_rejects_only_the_panels_starting_there(self):
        self.assertEqual([(303, 276, 7, 8, 3, 4, False)], expected_draws(6, 251, 91, False))
        self.assertEqual([(*CELLS[6], False)], expected_draws(6, 250, 91, False))

    @unittest.skipUnless(ROM, 'Set XSHARP_TEST_ROM_X1_REV1')
    def test_semi_assembly(self):
        data = Path(ROM).read_bytes()
        data = data[len(data) % 32768:]

        def offset(address):
            return (address >> 16 & 127) * 32768 + (address & 32767)

        for i, parts in enumerate(PARTS):
            p = offset(0x8D8606 + i * 3)
            start = offset(int.from_bytes(data[p:p+3], 'little'))
            result = []
            for j in range(data[start]):
                a = start + 1 + j * 4
                x, y, tile, flags = data[a:a+4]
                size = 16 if flags & 32 else 8
                result.append((-(x - 256) - size, (y + 128) % 256 - 128, size))
            self.assertEqual(parts, tuple(result))

    @unittest.skipUnless(VIDEO, 'Set XSHARP_TEST_X1_INTRO_VIDEO')
    def test_unobstructed_muzzle_flight_and_hit_pixels(self):
        source, reference, hashes = first_movie(Path(VIDEO))
        trace = (source / 'frames.csv').read_bytes()
        scene = (source / 'scene.bin').read_bytes()
        self.assertEqual(reference['trace_sha256'], hashlib.sha256(trace).hexdigest().upper())
        self.assertEqual(reference['scene_sha256'], hashlib.sha256(scene).hexdigest().upper())
        rows = list(csv.DictReader(trace.decode('utf-8-sig').splitlines()))
        width, _, atlas = READ_PNG(ROOT / 'XSharp/Assets/Sprites/X/Weapons.png')
        for image, tick in enumerate((920, 922, 924, 926, 930, 931, 932, 1190, 1192)):
            with self.subTest(image=image):
                s = scene[tick*8192:(tick+1)*8192]
                shot, = (s[k:k+64] for k in range(0x1228, 0x1428, 64) if s[k] and s[k+10] == 1)
                self.assertEqual(image, (shot[23] & 127) + (7 if shot[20] >= 0x60 else 0))
                self.assertTrue(shot[17] & 64)
                self.assertNotEqual(rows[tick]['logic_counter'], rows[tick+1]['logic_counter'])
                path = source / f'native-{tick+1}.png'
                self.assertEqual(hashes[str(tick+1)], hashlib.sha256(path.read_bytes()).hexdigest().upper())
                stride, _, screen = READ_PNG(path)
                left, top, w, h, px, py = CELLS[image]
                x = int.from_bytes(shot[5:7], 'little') - int(rows[tick]['camera_x']) - px
                y = int.from_bytes(shot[8:10], 'little') - int(rows[tick]['camera_y']) - py
                opaque = 0
                for v in range(h):
                    for u in range(w):
                        color = atlas[(top+v)*width+left+u]
                        if color[3]:
                            opaque += 1
                            self.assertEqual(rgb5(color), rgb5(screen[(y+v)*stride+x+u]), (tick, u, v))
                self.assertEqual((160, 404, 187, 189, 388, 266, 371, 160, 404)[image], opaque)


if __name__ == '__main__':
    unittest.main()
