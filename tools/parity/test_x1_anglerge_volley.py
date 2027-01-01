"""B291. Anglerge hostile $0F, normalized relative to the two ocean markers."""
import hashlib
import os
from pathlib import Path
import struct
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from test_x1_anglerge import MARKERS, _run, actor, asm, choose, select


def volley(image, index, seed):
    p = choose(image, index, -88, 1 if index == 19 else 0)
    actor(p, 102)
    p.put(0xBA6, seed, 2)
    actor(p, 103)
    data = bytearray()
    for slot in range(0x1428, 0x1528, 64):
        if p.byte(slot + 10) != 15:
            raise AssertionError("expected four missiles")
        for t in range(1, 501):
            select(p, slot)
            _run(p, t + 103, 0x80D4E9, 0x80F843)
            if not p.byte(slot):
                break
            record = 0x860000 + p.word(slot + 32)
            x = (p.word(slot + 5) - MARKERS[index][0]) * 256 + p.byte(slot + 4)
            y = p.word(slot + 8) * 256 + p.byte(slot + 7)
            region = (p.byte(record + i) for i in range(4))
            data.extend(struct.pack("<BHBBiiBBBB", p.byte(slot + 11), t, p.byte(slot + 2),
                                    p.byte(slot + 23) & 127, x, y, *region))
        else:
            raise AssertionError("missile never retired")
    return len(data) // 17, hashlib.sha256(data).hexdigest().upper()


@unittest.skipUnless(os.getenv("XSHARP_TEST_ROM_X1"), "Requires X1 USA 1.0")
class AnglergeVolley(unittest.TestCase):
    def test_both_markers_match_managed_trace_fixtures(self):
        image = asm.load_game("X1")
        fixtures = (Path(__file__).resolve().parents[2] / "XSharp.Tests" / "X1AnglergeTests.cs").read_text()
        for index in MARKERS:
            for seed in (0, 2, 5, 7):
                with self.subTest(index=index, seed=seed):
                    n, digest = volley(image, index, seed)
                    self.assertIn(f'[InlineData({index}, {seed}, {n}, "{digest}")]', fixtures)
