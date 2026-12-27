"""Source costs and the vacant-X1-armor OAM boundary, USA Rev 1."""
import gzip
import hashlib
import json
import os
from pathlib import Path
import unittest

import annotated_routines as asm
import audit_x1_arrival_decode as decode
from test_x1_penguin_main_work import controller_costs, path_cost

ROM = os.getenv('XSHARP_TEST_ROM_X1_REV1')


def vehicle_costs(rom):
    """Count the reviewed paths without looking at a capture or executing code."""
    cost = path_cost(rom)
    tick = cost(0x848EEA, 0x848EF0, take=(0x8EF0,)) + cost(0x848F4F, 0x848F51)
    reload = cost(0x848EEA, 0x848EFF, take=(0x8EFF,)) + cost(0x848F38, 0x848F51, m=16)
    submit = (cost(0x8280B4, 0x8280D2, take=(0x80D2,)) +
              cost(0x8280D9, 0x8280E7, m=16, skip=(0x80E5,), take=(0x80E3,)) +
              cost(0x828135, 0x828149))
    reject = cost(0x8280B4, 0x8280C3, take=(0x80C3,)) + cost(0x8280D4, 0x8280D8, m=16)
    integrate = cost(0x82820B, 0x82823D, m=16)

    # Small $2C follows the fixed vehicle slot. Small $30 toggles bit zero
    # of +0B each update. Count a continuing visible visit for each.
    effect = cost(0x80D351, 0x80D359) + tick + submit
    hit = (effect + cost(0x80F511, 0x80F515) + cost(0x83F9F4, 0x83F9F6, take=(0xF9F6,)) +
           cost(0x83FA16, 0x83FA28, take=(0xFA28,)) + cost(0x83FA2E, 0x83FA32))
    load = (effect + cost(0x80F525, 0x80F529) + cost(0x88EA3A, 0x88EA3C, take=(0xEA3C,)) +
            cost(0x88EA4A, 0x88EA64, take=(0xEA64,)) + cost(0x88EA6A, 0x88EA6A) +
            cost(0x8281E8, 0x8281F9) + integrate)

    # Normal actor dispatch and the empty eight-slot weapon scan.
    dispatch = cost(0x80D4F6, 0x80D4F6) + cost(0x80D530, 0x80D544)
    scan = (cost(0x849B43, 0x849B55) + 8 * cost(0x849B58, 0x849B5D, x=16, take=(0x9B5D,)) +
            8 * cost(0x849B6D, 0x849B77, x=16, take=(0x9B77,)) - 6 +
            cost(0x849B79, 0x849B7D, m=16, x=16))
    no_scan = cost(0x849B43, 0x849B53, take=(0x9B53,)) + cost(0x849B79, 0x849B7D, x=16)

    # Igloo temporarily writes $3A into its own ID. The 15-slot pass has
    # five active slots, two matching IDs and one match after self rejection.
    census = (cost(0x84A1D5, 0x84A1DA) +
              15 * cost(0x84A1DD, 0x84A1E0, m=16, x=16, take=(0xA1E0,)) +
              15 * cost(0x84A1FC, 0x84A205, m=16, x=16, take=(0xA205,)) - 6 +
              cost(0x84A207, 0x84A209, m=16, x=16) +
              5 * (cost(0x84A1E2, 0x84A1EB, m=16, x=16, take=(0xA1EB,)) - 6) +
              2 * (cost(0x84A1ED, 0x84A1F8, m=16, x=16, take=(0xA1F8,)) - 6) +
              cost(0x84A1FA, 0x84A1FB, m=16, x=16) - 6)
    igloo = (dispatch + cost(0x80FB64, 0x80FB68) + census + cost(0x87E354, 0x87E365, take=(0xE365,)) +
             cost(0x87E37B, 0x87E385) + cost(0x87E38C, 0x87E38C) +
             cost(0x87E3E3, 0x87E3E7, take=(0xE3E7,)) + cost(0x87E3F9, 0x87E414, m=16, take=(0xE414,)) +
             cost(0x87E443, 0x87E445))

    # Extract the same horizontally rejected contact-box path as the
    # Jamminger audit, excluding the active-weapon loop around it.
    box = controller_costs(rom)[5] - cost(0x849B5F, 0x849B68, x=16, take=(0x9B68,)) + 6
    contact = cost(0x849B03, 0x849B23, take=(0x9B23,)) + cost(0x849B3E, 0x849B42, x=16)
    tombot = (dispatch + cost(0x80FAD3, 0x80FAD7) + scan + contact + box + submit + reload +
              cost(0x83E404, 0x83E411, take=(0xE411,)) + cost(0x83E42D, 0x83E43D, take=(0xE43D,)) +
              cost(0x83E443, 0x83E443))
    rise = (cost(0x83E514, 0x83E519) + cost(0x83E53B, 0x83E53D, take=(0xE53D,)) +
            cost(0x83E554, 0x83E569, take=(0xE569,)) + cost(0x83E56F, 0x83E575, m=16, take=(0xE575,)) +
            cost(0x83E57E, 0x83E584, take=(0xE584,)) + cost(0x83E591, 0x83E5A0, take=(0xE5A0,)) +
            cost(0x83E5A6, 0x83E5B2, m=16) + cost(0x83E5B9, 0x83E5BF) +
            cost(0x8281B2, 0x8281CD) + integrate)
    turn = cost(0x83E631, 0x83E639, take=(0xE639,)) + cost(0x83E65E, 0x83E662) + cost(0x82820A, 0x82823D)
    return hit, load, igloo + submit + scan, igloo + reject + no_scan, tombot + rise, tombot + turn


def capture():
    folder = asm.ROOT / 'docs/parity/penguin-stage-ride-armor/native'
    meta = json.loads((folder / 'metadata.json').read_bytes())
    data = gzip.decompress((folder / 'scene.bin.gz').read_bytes())
    if (meta['rom_sha1'] != decode.SHA1 or meta['core'] != 'BSNESv115+' or
            hashlib.sha256(data).hexdigest().upper() != meta['scene_sha256']):
        raise ValueError('Expected the pinned Rev 1 ride capture')
    return [memoryview(data)[i:i + decode.STRIDE] for i in range(0, len(data), decode.STRIDE)]


class VehicleMainTests(unittest.TestCase):
    @unittest.skipUnless(ROM, 'Provide X1 USA Rev 1')
    def test_controller_paths(self):
        rom = decode.read_rom(Path(ROM).read_bytes())
        self.assertEqual((1544, 2450, 6738, 4968, 8152, 7042), vehicle_costs(rom))

    @unittest.skipUnless(ROM, 'Provide X1 USA Rev 1')
    def test_assemblies_and_vertical_clipping(self):
        rom = decode.read_rom(Path(ROM).read_bytes())

        def pointer(address):
            return int.from_bytes(asm.read(rom, address, 3), 'little')

        def rows(group, image):
            head = pointer(pointer(0x8D8000 + group * 3) + image * 3)
            count = asm.read(rom, head, 1)[0]
            return [int.from_bytes(asm.read(rom, head + 2 + 4 * i, 1), 'little', signed=True) for i in range(count)]

        self.assertEqual([41, 36, 39, 38], [len(rows(0x4A, i)) for i in (12, 26, 27, 28)])
        self.assertEqual(8, sum(-15 <= 224 + y < 224 for y in rows(0x4A, 26)))
        self.assertEqual([18, 20, 22, 22, 20, 12, 12, 12, 7, 10, 10, 9, 5, 10, 10, 10, 4, 10, 10, 9, 5, 3, 3, 6],
                         [len(rows(0x64, i)) for i in range(24)])
        self.assertEqual([6, 6, 6, 6, 4], [len(rows(0x4F, i)) for i in range(35, 40)])
        self.assertEqual([4, 4, 4, 1], [len(rows(0x5F, i)) for i in (0x19, 0x21, 0x22, 0x2B)])

    def test_cursor_and_stage_returns(self):
        rows = capture()
        found = []
        for i in range(1, len(rows)):
            a, b = rows[i - 1], rows[i]
            if a[0xB9C] != b[0xB9C]:
                continue
            self.assertEqual((3, 0, 0, 0, 0, 255), tuple(a[k] for k in (0x30, 0x40, 0x90, 0xA0, 0xF4, 0xB9D)))
            self.assertEqual((2, 0), (b[0x30], b[0xB9D]))
            self.assertEqual((a[0xB9E] + 1) & 255, b[0xB9E])
            self.assertEqual(a[0xBA8:0x1D08], b[0xBA8:0x1D08])
            self.assertEqual(0x9AA5, decode.word(a, 0x13A))
            self.assertEqual(0xD717, decode.word(a, 0x132))
            pointer = int.from_bytes(a[0x1C:0x1F], 'little')
            found.append((i, pointer, a[0x0C], a[0xE4], b[0xE3]))
        self.assertEqual([(145, 0x8D9BB4, 9, 53, 62), (151, 0x8D9BB4, 7, 89, 96),
                          (156, 0x8D9BB4, 0, 97, 97), (177, 0x8D9BB4, 10, 74, 84),
                          (188, 0x8D8210, 2, 45, 51)], found)
        self.assertEqual(0x80D657, int.from_bytes(rows[156][0x133:0x136], 'little'))
        self.assertEqual(0x80D7C6, int.from_bytes(rows[188][0x12F:0x132], 'little'))

    def test_player_tail_calibration(self):
        prev, a, b = capture()[186:189]
        self.assertEqual((0xD6A5, 0xD58A), (decode.word(a, 0x134), decode.word(a, 0x136)))
        self.assertEqual((0x19, 0x5F, 0x19, 32), (a[0xBBF] & 127, a[0xC8E], a[0xC8F] & 127, prev[0x1F25]))
        self.assertEqual((26, 224, 64), (a[0xE2F] & 127, decode.word(a, 0xE20) - decode.word(a, 0x1E50), a[0xE3E]))
        self.assertEqual([4, 4, 4, 0x57, 0x3A], [a[p + 10] for p in range(0xE68, 0x1228, 64) if a[p]])
        self.assertEqual([0x30, 0x30], [a[p + 10] for p in range(0x1928, 0x1D08, 32) if a[p]])
        self.assertEqual((8, 11, 22, 21), (a[0xF69], a[0xF7F] & 127, a[0x193F] & 127, a[0x195F] & 127))
        changes = sum(decode.word(prev, p) >> shift != decode.word(a, p) >> shift
                      for p in (0x1E4D, 0x1E50) for shift in (3, 4))
        self.assertEqual(4, changes)
        fixed = changes * 22500 + prev[0x1F25] * 256 + 10 * 2000
        controllers = 3 * 8000 + 5000 + 7000 + 2 * 2500
        # Five lists after excluding X: legs, body, Tombot and both fragments.
        oam = 5 * 1800 + (4 + 8 + 9 + 3 + 3) * 1640 + 28 * 1100
        remaining = (b[0xE3] - a[0xE4]) * 1640
        self.assertEqual(34068, 267500 + remaining - fixed - controllers - oam)

    def test_damage_effect_lifetime(self):
        seen = []
        for a in capture():
            for p in range(0x1928, 0x1D08, 32):
                # Selector $0C follows the same parent on jump entry.
                if (a[p] and a[p + 10] == 0x2C and a[p + 11] == 0x0D and
                        decode.word(a, p + 12) == 0xE18 and a[p + 14] & 128):
                    cooldown = a[0xE3E]
                    cell = min(9, (120 - cooldown) // 2)
                    self.assertEqual((0x4F, 35 + cell % 5), (a[p + 22], a[p + 23] & 127))
                    seen.append(cooldown)
        self.assertEqual(set(range(100, 120)), set(seen))


if __name__ == '__main__':
    unittest.main()
