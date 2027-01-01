"""BG2 register-list generation in X1 package 01, no PPU or NMI emulated here."""
import unittest

import annotated_routines as asm
import native_x1_water_scroll as wave


def initial(y=591):
    data = bytearray(131072)
    data[0x1E90:0x1E92] = y.to_bytes(2, "little")
    slot = wave.SLOT
    data[slot] = 1
    data[slot+5:slot+7] = (128).to_bytes(2, "little")
    data[slot+8:slot+10] = (352).to_bytes(2, "little")
    data[slot+10] = 0x27
    data[slot+12:slot+14] = (0xFA07).to_bytes(2, "little")
    data[0x1DA1A:0x1DA62] = bytes([85])*72
    return data


class ChannelFive(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.rom = asm.load_game("X1")

    def test_live_window_with_one_seed_and_no_state_corrections(self):
        p = wave.seed(self.rom, initial())
        for visit in range(1, 211):
            wave.update(p)
            self.assertEqual(p.word(wave.SLOT+12), visit//4)
            self.assertEqual(p.word(wave.SLOT+20), 4-visit % 4)
            self.assertEqual(p.byte(wave.SLOT+15), visit & 1)
            selected = 0xDA1A if visit & 1 else 0xDA3E
            plain = selected+34
            self.assertEqual(wave.controls(p), [(112, plain), (57, plain)] + [(144, selected)]*3
                             + [(135, selected), (1, plain)])
            self.assertEqual(p.word(0x7F0000+plain), 591)
            for j in range(17):
                index = ((visit-1)//4+j) & 15
                expected = p.byte(0x86DFA1+index) + 591
                self.assertEqual(p.word(0x7F0000+selected+2*j), expected)
            self.assertEqual(bytes(p.byte(a) for a in range(0xAAF, 0xAB6)),
                             bytes.fromhex("01 42 10 E6 0A 00 7F"))
        self.assertEqual((p.word(0x1954), p.word(0x195C)), (52, 2))

    def test_all_displayed_offsets_when_still_and_across_the_split(self):
        from hashlib import sha256
        p = wave.seed(self.rom, initial())
        result = sha256()
        for visit in range(1, 193):
            top = 591 if visit <= 64 else 591 + 4 * (visit - 64) if visit <= 128 else 847
            p.put(0x1E90, top, 2)
            wave.update(p)
            rows = []
            for count, address in wave.controls(p):
                for i in range(count & 127):
                    offset = 2 * i if count & 128 else 0
                    rows.append(p.word(0x7F0000 + address + offset) - top)
            self.assertEqual(len(rows), 225)
            result.update(bytes(rows[:224]))
        self.assertEqual(result.hexdigest(), "9f08f35241ac5bd9a6aff3ad3f00f56de1b59cb53c94d803887e2b1bb38c70e1")

    def test_split_before_and_after_each_count_limit(self):
        cases = {
            535: [112, 112]+[144]*14+[1],
            536: [112, 112, 128, 1],
            537: [112, 111, 129, 1],
            552: [112, 96, 144, 1],
            553: [112, 95, 144, 129, 1],
            647: [112, 1]+[144]*6+[143, 1],
            648: [112]+[144]*7+[1],
            649: [111]+[144]*7+[129, 1],
            759: [1]+[144]*13+[143, 1],
            760: [144]*14+[1],
            761: [144]*14+[1],
        }
        for y, expected in cases.items():
            with self.subTest(y=y):
                seed = initial(y)
                seed[0xB6B] = 0xA5
                p = wave.seed(self.rom, seed)
                p.put(0xB6B, 0xA5)
                wave.update(p)
                self.assertEqual([n for n, _ in wave.controls(p)], expected)
                self.assertEqual(p.byte(0xB6B), 0xA5)
                self.assertEqual(p.word(0x7FDA1A), y+p.byte(0x86DFA1+max(0, y-760)))
                self.assertEqual(p.word(0x7FDA3C), y)

    def test_duplicate_only_releases_the_new_slot(self):
        for y in (0x1928, 0x1CE8):
            with self.subTest(other=y):
                data = initial()
                data[y], data[y+10] = 1, 0x27
                data[0xAAF:0xAB6] = b"\xab"*7
                p = wave.seed(self.rom, data)
                wave.update(p)
                self.assertEqual(p.word(wave.SLOT), 0)
                self.assertEqual((p.byte(y), p.byte(y+10)), (1, 39))
                self.assertEqual(bytes(p.byte(a) for a in range(0xAAF, 0xAB6)), b"\xab"*7)
                self.assertEqual(wave.controls(p), [])
                self.assertIn(0x82F7CC, p.trace)

    def test_first_free_route_does_not_recheck_a_late_duplicate(self):
        p = wave.seed(self.rom, initial())
        wave.update(p)
        p.put(0x1928, 1)
        p.put(0x1932, 39)
        wave.update(p)
        self.assertNotIn(0x84A23A, p.trace)
        self.assertEqual(p.word(wave.SLOT), 0x0101)
        self.assertEqual(wave.controls(p)[0], (112, 0xDA60))

    def test_checks_both_buffers_including_the_unselected_half(self):
        data = initial()
        p = wave.seed(self.rom, data)
        wave.update(p)
        for start, end in wave.OUTPUTS:
            for i in range(start, end):
                data[i] = p.byte(0x7E0000+i)
        wave.check(p, data)
        for addr in (0x1948, 0x0AAF, 0x0B36, 0x1DA1A, 0x1DA61):
            data[addr] ^= 1
            with self.assertRaisesRegex(ValueError, f"{0x7E0000+addr:06X}"):
                wave.check(p, data)
            data[addr] ^= 1

    def test_bad_seed_and_terminator(self):
        for data in (bytearray(3), bytearray(131072)):
            with self.assertRaises(ValueError):
                wave.seed(self.rom, data)
        p = wave.seed(self.rom, initial())
        p.put(0xB37, 1)
        with self.assertRaisesRegex(ValueError, "high byte"):
            wave.controls(p)
        for i in range(0xB36, 0xB6A, 3):
            p.put(i, 1)
        with self.assertRaisesRegex(ValueError, "Missing end"):
            wave.controls(p)


if __name__ == "__main__":
    unittest.main()
