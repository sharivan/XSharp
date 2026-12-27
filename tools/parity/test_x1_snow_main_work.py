"""Independent checks of the X1 snow controllers' scroll and interrupted OBJ lists."""
import gzip
import hashlib
import json
import unittest

from annotated_routines import ROOT
from audit_x1_arrival_decode import SHA1, STRIDE, word


def address(text):
    return int(text.replace(':', ''), 16)


def pointer(row, offset):
    return int.from_bytes(row[offset:offset+3], 'little')


class SnowMainWorkTests(unittest.TestCase):
    @staticmethod
    def capture(stage):
        native = ROOT / 'docs/parity' / stage / 'native'
        meta = json.loads((native / 'metadata.json').read_bytes())
        data = gzip.decompress((native / 'scene.bin.gz').read_bytes())
        if (meta['rom_sha1'] != SHA1 or meta['core'] != 'BSNESv115+' or
                hashlib.sha256(data).hexdigest().upper() != meta['scene_sha256'] or
                len(data) != (meta['frames'] + 1) * STRIDE):
            raise ValueError('Expected a pinned Rev 1 Penguin capture')
        return [memoryview(data)[i:i+STRIDE] for i in range(0, len(data), STRIDE)]

    @classmethod
    def setUpClass(cls):
        cls.rows = cls.capture('penguin-stage-ending')
        cls.tables = json.loads((ROOT / 'docs/parity/native-sprite-assemblies/x1.json').read_bytes())['frameLists']

    def test_interrupted_queue_owners(self):
        # Rev 1 $80:D637 returns from the $09E0 queue. $D64E is the
        # following $0A20 queue. The byte at $0E indexes pointers, not parts.
        queues = {0xD637: (0x9E0, 0xEA), 0xD64E: (0xA20, 0xEB)}
        owners = []
        for i, (a, b) in enumerate(zip(self.rows, self.rows[1:]), 1):
            if a[0x30] != 3:
                continue
            base, count = queues[word(a, 0x134)]
            self.assertLess(a[0x0E], a[count])
            slot = word(a, base + 2 * a[0x0E])
            self.assertEqual(4 if base == 0x9E0 else 6, a[slot + 0x12])
            group, image = a[slot + 0x16], a[slot + 0x17] & 127
            table = self.tables[group]
            self.assertEqual(address(table['table']), pointer(a, 0x1C))
            self.assertEqual(image, a[0x14])
            # The worker reads a one-byte header and advances its base
            # pointer by four bytes per visited part, including rejects.
            start = address(table['pointers'][image])
            delta = pointer(a, 0x18) - start
            self.assertEqual(0, delta % 4)
            parts = delta // 4 + a[0x0C]
            owners.append((i, slot, a[slot + 10], image, parts, a[0x0C], b[0xE3] - a[0xE4]))
        self.assertEqual([
            (286, 0x1028, 0x53, 0, 10, 1, 1),
            (290, 0x1028, 0x53, 0, 10, 8, 8),
            (292, 0x0FE8, 0x53, 5, 12, 7, 16),
            (316, 0x1428, 0x23, 10, 1, 0, 0),
            (371, 0x1028, 0x54, 1, 6, 2, 2),
            (382, 0x1028, 0x54, 1, 6, 5, 5)
        ], owners)

    @staticmethod
    def occupied(row):
        return any(row[p] and row[p+1] and row[p+10] in (0x53, 0x54) for p in range(0xE68, 0x1228, 64))

    @staticmethod
    def scroll_length(a, b):
        # $80:B5E6 and $80:B5F4. Reconstruct the transfer queue
        # independently of the native background origin and byte count.
        length = 0
        for shift in (0, 1):
            x = word(b, 0x1E4D) >> shift
            y = word(b, 0x1E50) >> shift
            if (word(a, 0x1E4D) >> (3 + shift)) != x >> 3:
                length += 136
            if (word(a, 0x1E50) >> (3 + shift)) != y >> 3:
                length += 168 if x & 240 == 240 else 160
        return length

    def test_scroll_records_and_yield(self):
        visits = 0
        yielded = []
        for i, (a, b) in enumerate(zip(self.rows, self.rows[1:]), 1):
            if a[0xB9C] == b[0xB9C] or not self.occupied(b):
                continue
            visits += 1
            for axis in (0x1E4D, 0x1E50):
                self.assertEqual((word(b, axis) >> 1) & 255, b[axis + 64])
            self.assertEqual(self.scroll_length(a, b), word(b, 0xA5), i)
            if b[0xB9D] == 255 and b[0x30] == 2:
                yielded.append((i + 1, word(b, 0x13A), b[0xE4]))
        self.assertEqual(382, visits)
        self.assertEqual([(527, 0x9C21, 0)], yielded)

    def test_other_penguin_references(self):
        expected = {'fight': 32, 'stage-begin': 143, 'stage-capsule': 70,
                    'stage-cave': 445, 'stage-post-capsule': 276, 'stage-ride-armor': 221}
        for stage, count in expected.items():
            with self.subTest(stage=stage):
                rows = self.capture('penguin-' + stage)
                self.assertFalse(any(self.occupied(row) for row in rows))
                checked = 0
                for i, (a, b) in enumerate(zip(rows, rows[1:]), 1):
                    if a[0xB9C] == b[0xB9C]:
                        continue
                    length = self.scroll_length(a, b)
                    if length:
                        self.assertEqual(length, word(b, 0xA5), i)
                        checked += 1
                self.assertEqual(count, checked)

    def test_impact_does_not_own_the_last_piece(self):
        previous, current, after = self.rows[284:287]
        self.assertEqual((328, 272), (word(previous, 0xA5), word(current, 0xA5)))
        self.assertEqual((0, 32), (previous[0x1F25], current[0x1F25]))
        self.assertEqual((0x24, 0x5F, 0x24), (current[0xBBF] & 127, current[0xC8E], current[0xC8F] & 127))
        self.assertEqual([4, 4, 4, 0x57, 0x57, 0x57, 0x53, 0x53, 0x54],
                         [current[p + 10] for p in range(0xE68, 0x1228, 64) if current[p]])
        self.assertEqual([0x1228, 0x1268, 0x12A8, 0x1068, 0x1948, 0x1968],
                         [word(current, 0x960 + 2 * i) for i in range(current[0xE8])])
        self.assertEqual([0x0FE8, 0x1028], [word(current, 0x9E0 + 2 * i) for i in range(current[0xEA])])
        self.assertEqual(0, previous[0x12A8])
        self.assertEqual([(1, 2), (6, 0), (0, 0)],
                         [(current[p + 10], current[p + 0x30]) for p in range(0x1228, 0x12E8, 64)])
        self.assertEqual((4, 0), (current[0x0FFF] & 127, current[0x103F] & 127))
        self.assertNotEqual(word(previous, 0x106D), word(current, 0x106D))
        self.assertEqual(4, current[0x1093] & 4)
        # Sixteen fixed pieces plus X and nine further submissions.
        self.assertEqual(after[0xE3], 16 + 12 + 15 + 10 + 6 + 2 + 6 + 1 + 1 + 4)
        self.assertEqual(1, after[0xE3] - current[0xE4])


if __name__ == '__main__':
    unittest.main()
