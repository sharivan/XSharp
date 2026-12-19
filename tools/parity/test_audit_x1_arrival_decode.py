import csv
import os
import unittest
from pathlib import Path

import audit_x1_arrival_decode as decode


# id, groups, literal count, literals through the last poll, DMA tiles per upload tick
QUEUE = [
    (0x6F, 84, 480, 303, (0,)),
    (0x70, 64, 284, 140, (0,)),
    (0x71, 164, 984, 801, (0,)),
    (0x49, 768, 3398, 3254, (64, 0, 64, 0, 64)),
    (0x50, 248, 1154, 1005, (62,)),
    (0x26, 132, 565, 417, (33,)),
    (0x51, 1056, 5175, 5019, (0,)),
]
CAPTURES = os.getenv('XSHARP_TEST_X1_INTRO_CAPTURES') or os.getenv('XSHARP_TEST_X1_INTRO')
ROM = os.getenv('XSHARP_TEST_ROM_X1_REV1')


class ArrivalDecodeTests(unittest.TestCase):
    def test_wrong_revision(self):
        with self.assertRaisesRegex(ValueError, 'revision'):
            decode.read_rom(bytes(0x180000))

    def test_literal_count_includes_polled_group(self):
        # With 33 groups the first poll follows *two* groups (remaining 32).
        stream = bytes([3, 0, 0xff, 0xff, 0x80, 0, 0xff]) + bytes([0, 1]) * 31
        self.assertEqual((3, 3), decode.literal_counts(stream, 0, 33))
        self.assertEqual((2, 0), decode.literal_counts(stream, 0, 1))

    @unittest.skipUnless(ROM, 'Provide X1 Rev 1 ROM')
    def test_car_pages_include_every_intermediate_poll(self):
        rom = decode.read_rom(Path(ROM).read_bytes())
        jobs = list(decode.queue(rom, group=7))
        self.assertEqual([(0x1D, 784, 3335, (64, 0, 64, 0, 64, 0, 4)), (0x26, 132, 565, (33,))],
                         [(j.key, j.groups, j.literals, j.transfers) for j in jobs])
        expected = [[87, 259, 364, 506, 618, 794, 926, 1083, 1180, 1320, 1452, 1587,
                     1726, 1821, 1951, 2087, 2227, 2376, 2504, 2646, 2810, 2924, 3071, 3203],
                    [12, 126, 288, 417]]
        for job, prefixes in zip(jobs, expected):
            descriptor = 0x376F7 + 5 * job.key
            source = (rom[descriptor + 4] & 127) * 0x8000 + (decode.word(rom, descriptor + 2) & 0x7FFF)
            self.assertEqual(prefixes, [decode.literal_counts(rom, source, count)[0]
                                        for count in range(job.groups % 32 + 1, job.groups + 1, 32)])

    def test_upload_waits_for_threshold_and_separator(self):
        self.assertEqual((64, 0, 64, 0, 64),
                         decode.uploads(bytes.fromhex('80 60 ff 80 64 ff 80 e8'), 0))
        self.assertEqual((63, 1), decode.uploads(bytes.fromhex('02 00 7c 01 02 80'), 0))
        self.assertEqual((0,), decode.uploads(bytes(1), 0))

    def test_decompression_tail_depends_on_previous_dma(self):
        job = decode.Job(*QUEUE[5])
        self.assertEqual((1, False), job.decode(0))
        self.assertEqual((2, True), job.decode(62))
        # If the boundary moves before the last poll, the task yields.
        self.assertEqual((2, False), job.decode(62, budget=200000))

    def test_queue_predicts_recorded_handoff(self):
        plan = list(decode.schedule(decode.Job(*row) for row in QUEUE))
        path = Path(__file__).resolve().parents[2] / 'docs/parity/x1-intro/handoff.csv'
        with path.open() as stream:
            rows = [r for r in csv.DictReader(stream) if r['clip'] == '6']
        start = next(i for i, r in enumerate(rows) if r['step'] == '8')
        end = next(i for i, r in enumerate(rows) if r['step'] == '10')
        self.assertEqual(end - start, len(plan))
        self.assertEqual([rows[i]['clock'] == rows[i-1]['clock'] for i in range(start, end)],
                         [tick.hold for tick in plan])
        self.assertEqual(33, sum(not tick.hold for tick in plan))

    @unittest.skipUnless(ROM and CAPTURES, 'Provide X1 Rev 1 ROM and Intro captures')
    def test_budget_scope_across_all_intro_graphics_requests(self):
        rows = list(decode.survey(decode.read_rom(Path(ROM).read_bytes()), Path(CAPTURES)))
        self.assertEqual(list(range(1, 9)), [r['group'] for r in rows])
        self.assertEqual([19, 11, 11, 23, 21, 23, 29, 34], [r['observed'] for r in rows])
        self.assertEqual([(0, 494), (0, 1882), (4, 714), (4, 726), (6, 199)],
                         [(r['clip'], f) for r in rows for f in r['tails']])
        self.assertEqual([713], rows[6]['other'])
        self.assertEqual(rows[7]['tails'], rows[7]['predictedTails'])

    @unittest.skipUnless(ROM and CAPTURES, 'Provide X1 Rev 1 ROM and Intro captures')
    def test_real_queue_and_video_boundaries(self):
        jobs = list(decode.queue(decode.read_rom(Path(ROM).read_bytes())))
        self.assertEqual([decode.Job(*row) for row in QUEUE], jobs)
        result = decode.check(Path(CAPTURES) / '6', list(decode.schedule(jobs)))
        self.assertEqual((177, 211, [199]), result)


if __name__ == '__main__':
    unittest.main()
