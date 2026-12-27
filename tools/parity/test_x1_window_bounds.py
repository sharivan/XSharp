"""X1 type 2 ID 08 window bounds. The controller input is artificial."""
from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
import native_placements as placements
import native_x1_stage_composition as layers
from native_probe import Probe
from test_x1_bee_capacity import Reads


E, WAITING = 0x1D08, 0x7EFACA
OUTSIDE, INSIDE = 0xAE2, 0xAE4


def _unplaced(image, *, busy=False, ox=2336, oy=641):
    p = Probe(image, db=0x86)
    for offset, value in ((0, 1), (5, ox), (8, oy), (10, 8), (12, WAITING & 65535)):
        p.put(E+offset, value, 2)
    p.put(WAITING, 1)
    p.put(0x1F2C, 128 if busy else 0)
    return p


def _dispatch(p, x, y):
    p.d = 0
    layers._camera(p, x, y, x+128)
    with Reads(p, 0x86E471, 0x86E479) as reads:
        p.run(0x80D3B1, limit=9000)
    if (p.pc, p.s, p.db) != (0x80D3D1, 0x1FF, 0x86) or 0x80F61E not in p.trace:
        raise ValueError("Missing event dispatch or unexpected return")
    return reads


def _records(p):
    result = []
    for address in range(0xB22, 0xB32, 3):
        count = p.byte(address)
        if not count:
            return result
        result.append((count, p.word(address+1)))
    raise ValueError("Missing HDMA terminator")


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "Requires the approved X1 USA image")
class WindowBounds(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X1")

    def test_unplaced_setup_reads_each_bound_and_publishes_channel_seven(self):
        directory = placements.decode_directory(self.image, placements.DIRECTORIES["X1"])
        events = [event for _, _, rows in directory for event in rows if event.kind == 2]
        self.assertEqual(len(events), 417)
        self.assertNotIn(8, {event.selector for event in events})
        p = _unplaced(self.image)
        reads = _dispatch(p, 2176, 512)
        expected = [(0x87F993, 0), (0x87F9B1, 2), (0x87F9CF, 6), (0x87F9E8, 4), (0x87F9F2, 4),
                    (0x87FAA4, 0), (0x87FAA9, 2), (0x87FABE, 4), (0x87FAC3, 6)]
        self.assertEqual(reads, [(pc, 0x86E471+offset+i) for pc, offset in expected for i in (0, 1)])
        self.assertEqual([p.word(0x86E471+i) for i in (0, 2, 4, 6)], [2912, 2304, 720, 607])
        self.assertEqual((p.word(E), p.byte(E+2), p.byte(0x1F2C)), (0x201, 0, 128))
        self.assertEqual([p.byte(a) for a in (0xC0, 0xC1, 0xC7, 0xC9, 0xCA, 0xCE)],
                         [0x17, 0x13, 3, 2, 0x7F, 4])
        self.assertEqual((p.word(0xB32), p.word(0xB34)), (0, 0xFF80))
        self.assertEqual(_records(p), [(95, OUTSIDE), (113, INSIDE), (1, OUTSIDE)])
        # $2180 is an MMIO sink. Verify the write order and length independently
        # of the source and transfer request. There is no WRAM port emulation.
        self.assertEqual([layers._port(p, r) for r in (0x2183, 0x2182, 0x2181)], [[127], [208], [0]])
        self.assertEqual(layers._port(p, 0x2180), [0x17, 0x30]*1024)
        self.assertEqual((p.byte(0xA3), p.byte(0x500), p.word(0x501), p.word(0x503),
                          p.word(0x505), p.byte(0x507)), (8, 0, 0x800, 0x800, 0xD000, 0x7F))
        p.d, p.db = 0, 0x80
        p.run(0x8083D9, limit=6000)
        self.assertEqual(layers._channels(p), {7: (0x41, 0x26, 0xAD2, 0)})
        self.assertEqual([p.byte(0xAD2+i) for i in range(20)], [p.byte(0xB22+i) for i in range(20)])
        # The map request uses VMAIN=0, unlike the ordinary stage 01 upload.
        self.assertEqual([layers._port(p, r)[-1] for r in
                          (0x4300, 0x4301, 0x2115, 0x2116, 0x2117, 0x4302,
                           0x4303, 0x4304, 0x4305, 0x4306, 0x420B)],
                         [1, 0x18, 0, 0, 8, 0, 0xD0, 0x7F, 0, 8, 1])

    def test_projection_clips_the_pair_and_splits_only_counts_above_127(self):
        p = _unplaced(self.image)
        _dispatch(p, 2176, 512)
        for x, word in ((2048, None), (2049, 0xFFFF), (2304, 0xFF00),
                        (2657, 0xFF00), (2658, 0xFE00), (2911, 0x0100), (2912, None)):
            _dispatch(p, x, 512)
            if word is None:
                self.assertEqual(_records(p), [(1, OUTSIDE)])
            else:
                self.assertEqual(p.word(0xB34), word)
                self.assertEqual(_records(p), [(95, OUTSIDE), (113, INSIDE), (1, OUTSIDE)])
        for y, before, inside in ((383, [], []), (384, [127, 96], [127, 113]), (479, [127, 1], [127, 113]),
                                  (480, [127], [127, 113]), (495, [112], [127, 113]),
                                  (496, [111], [113]), (607, [], [113]), (719, [], [1]), (720, [], [])):
            _dispatch(p, 2304, y)
            self.assertEqual(_records(p), [(n, OUTSIDE) for n in before] +
                             [(n, INSIDE) for n in inside] + [(1, OUTSIDE)])
            self.assertEqual(p.byte(E), 1)

    def test_fixed_range_and_origin_must_both_retire_and_busy_rejects_setup(self):
        busy = _unplaced(self.image, busy=True)
        self.assertEqual(_dispatch(busy, 2176, 512), [])
        self.assertEqual((busy.word(E), busy.byte(WAITING), busy.byte(0x1F2C)), (0, 0, 128))
        self.assertNotIn(0x87F8F4, busy.trace)
        p = _unplaced(self.image)
        _dispatch(p, 2176, 512)
        for x, y, keep in ((1984, 512, False), (1985, 512, True), (2975, 512, True),
                           (2976, 512, False), (2304, 287, False), (2304, 288, True),
                           (2304, 783, True), (2304, 784, False)):
            k = deepcopy(p)
            _dispatch(k, x, y)
            self.assertEqual((k.byte(E), k.byte(WAITING), k.byte(0xAA1)), (int(keep),)*3)
            if not keep:
                self.assertLess(k.trace.index(0x87F991), k.trace.index(0x87F8B7))
                self.assertEqual([k.byte(a) for a in (0x1F2C, 0xC0, 0xC1, 0xC7, 0xC9, 0xCA, 0xCE)],
                                 [0, 0x13, 0, 0, 0, 0, 0])
        inside = _unplaced(self.image, ox=3008)
        _dispatch(inside, 2976, 512)
        self.assertIn(0x82806E, inside.trace)
        self.assertEqual((inside.byte(E), inside.byte(WAITING), inside.byte(0xAA1)), (1, 1, 1))


if __name__ == "__main__":
    unittest.main()
