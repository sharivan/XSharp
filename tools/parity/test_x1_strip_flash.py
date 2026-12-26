"""X1 destruction helpers. Inspect CPU requests and fixed-color controls, with no media output."""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
from native_hdma_tables import display
from native_probe import N, X, Probe
from native_x1_stage_composition import _port


BOSS, BUFFER = 0xE68, 0x7FD000


def _check(condition, reason):
    if not condition:
        raise ValueError(reason)


def _strip(image, free):
    p = Probe(image, db=0x86, d=BOSS, m=16, ix=8)
    for slot in range(0x1928, 0x1D08, 32):
        p.put(slot, 0x100, 2)  # High byte alone is sufficient to occupy this pool.
    if free:
        p.put(0x1CE8, 0, 2)
    for address, value in ((0xBA6, 0x1357), (0x2C, 0x51D), (0x2E, 0x126), (0xBAD, 0x522)):
        p.put(address, value, 2)
    p.put(0xBA3, 0x1E)
    p.run(0x87BD37, stop=(0x84A46D,), limit=1500)
    return p


def _advance(data, narrow, level):
    """The second block move reads the result of the first one."""
    if narrow:
        data[:112] = data[1:113]
        data[113:224] = data[112:223]
        data[112] = 0xE0 | level
    else:
        data[:109] = data[8:117]
        data[115:224] = data[105:214]
        data[108:116] = [0xE0 | level] * 8


def _levels(data):
    # COLDATA zero has no component enables. With three initially black
    # components, the only updates in this buffer set all three to one level.
    value = 0
    updates = []
    for code in data:
        _check(not code or code & 0xE0 == 0xE0, "Unexpected partial component update")
        if code:
            value = code & 31
        updates.append(value)
    return updates


def flash_profile(image, rangda):
    """One sample per CPU visit. Transfer ordinals are zero based, independent of raster origin."""
    base, first, timer = (BOSS, 615, 0x3B) if rangda else (BOSS + 64, 544, 0x33)
    p = Probe(image, db=0x86, d=base)
    p.put(base + 2, 4)
    p.put(base + 5, 0x3012, 2)
    p.put(0xBAD, 0x3000, 2)
    p.put(BUFFER + 224, 0xA5)  # Guard the last indirect entry, outside the cleared interval.
    expected = [0] * 224
    level = 1
    rows = []
    for age in range(193):
        t = first + age
        p.put(0xB9C, t)
        # Match the established clock parity, without replaying the fight.
        # Stop at the D-Rex submission boundary. This is a color producer test.
        entry = 0x88ABE0 if rangda else (0x88BC30 if not age else 0x88BC6C)
        p.run(entry, stop=(0x8280B4,), limit=4000)
        active = age < 192
        _check((p.d, p.db, p.s, p.m, p.ix) == (base, 0x86, 0x1FF, 8, 8), "Unbalanced flash handler")
        _check((p.pc == 0x8280B4) == (active and not rangda), "Unexpected submission")
        _check((p.byte(base + 2), p.byte(base + timer)) == (6 if active else 8, 192 - age), "Bad flash timing")
        if age and t % 2 == 0:
            level = min(31, level + 1)
        _check(level == p.byte(base + 0x3D), "Bad clock gate")
        if active:
            _check((0x88AD92 in p.trace, 0x88ADB9 in p.trace) == (age <= 16, age > 16), "Wrong width")
            _advance(expected, age <= 16, level)
        actual = [p.byte(BUFFER + i) for i in range(224)]
        _check(actual == expected and p.byte(BUFFER + 224) == 0xA5, "Unexpected color footprint")
        _check((p.byte(0xAA1), p.byte(0xCA), p.byte(0x1F3F)) ==
               (int(active), 0x3F, int(not active and not rangda)), "Wrong channel or parent signal")
        _check((0x8088CD in p.trace, 0x8088A2 in p.trace) ==
               (rangda and age == 17, not rangda and age == 17), "Wrong CPU handoff")
        if age in (0, 16, 17, 191, 192):
            channels, dma = display(p)
            _check(channels == ({7: (0x40, 0x32, 0xAD2, 0x7F)} if active else {}) and not dma,
                   "Unexpected HDMA publication")
            _check(_port(p, 0x2130) == [0] and _port(p, 0x2131) == [63], "Unexpected color math selection")
            _check(_port(p, 0x2132) == ([32, 64, 128] if active else [63, 95, 159]), "Unexpected initial color")
            if active:
                _check([(p.byte(a), p.word(a + 1)) for a in (0xAD2, 0xAD5, 0xAD8)] ==
                       [(0xF0, 0xD000), (0xF0, 0xD070), (1, 0xD0E0)] and not p.byte(0xADB),
                       "Unexpected indirect list")
        levels = _levels(actual) if active else [31] * 224
        rows.append(dict(t=t, active=active, level=level, written=sum(bool(c) for c in actual),
                         lit=sum(bool(n) for n in levels), peak=max(levels), minimum=min(levels),
                         sample=tuple(levels[i] for i in (0, 95, 111, 112, 116, 119, 223)),
                         cursor=p.byte(0xBA3), request=p.word(0xB72)))
    return rows


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "Set XSHARP_TEST_ROM_X1 for X1 USA")
class StripAndFlash(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X1")

    def test_missile_publishes_both_attempts_before_the_two_failed_slot_searches(self):
        p = _strip(self.image, False)
        self.assertEqual((p.pc, p.m, p.ix, p.a, p.x, p.y, p.p, p.s), (0x87BD6F, 16, 8, 0x1D01, 8, 255, N | X, 0x1FF))
        self.assertEqual((p.trace.count(0x8282D8), p.trace.count(0x849086)), (62, 4))
        sites = (0x87BD5F, 0x87BD62, 0x8088E5, 0x87BD67, 0x8282D3)
        self.assertEqual([pc for pc in p.trace if pc in sites], list(sites) * 2)
        self.assertEqual((p.word(0xBA6), p.word(0x2C), p.word(0x2E)), (0x2774, 0x51D, 0x126))
        self.assertEqual((p.word(BOSS + 5), p.word(BOSS + 8)), (0x52A, 0x15A))
        self.assertEqual((p.word(0xB90), p.word(0xB72), p.byte(0xBA3)), (0xFE23, 0x0423, 2))
        self.assertEqual([v for a, v in p.writes if a & 65535 == 0xBA3], [0, 2])
        self.assertFalse(any(0x1928 <= a & 65535 < 0x1D08 for a, _ in p.writes))

    def test_missile_first_pair_is_visible_before_the_free_slot_device_boundary(self):
        p = _strip(self.image, True)
        self.assertEqual((p.pc, p.x, p.trace.count(0x8282D8)), (0x84A46D, 0x1CE8, 31))
        self.assertEqual((p.word(BOSS + 5), p.word(BOSS + 8), p.word(0xBA6)), (0x51E, 0x126, 0xAF40))
        self.assertEqual((p.word(0xB90), p.word(0xB72), p.byte(0xBA3)), (0xFE23, 0, 0))
        self.assertEqual(p.word(0x1CE8), 0)

    def test_rangda_burst_handoff_precedes_recenter_and_survives_ring_wrap(self):
        p = Probe(self.image, db=0x86, d=BOSS)
        p.put(0xBA3, 30)
        p.run(0x88ABE0)
        self.assertEqual((p.pc, p.m, p.ix, p.s), (0x88AC0D, 16, 8, 0x1FF))
        self.assertEqual((p.byte(BOSS + 2), p.byte(BOSS + 59)), (2, 255))
        self.assertEqual((p.word(BOSS + 5), p.word(BOSS + 8)), (0x1480, 0x80))
        self.assertEqual((p.word(0xB90), p.byte(0xBA3)), (0x02F6, 0))
        self.assertLess(p.trace.index(0x80889E), p.trace.index(0x88AC06))

    def test_wider_fill_reads_three_already_shifted_bytes_at_the_right_seam(self):
        for timer in (177, 176, 175):
            p = Probe(self.image, db=0x86, d=BOSS)
            p.put(BOSS + 2, 6)
            p.put(BOSS + 59, timer)
            p.put(BOSS + 61, 9)
            p.put(0xBA3, 30)
            for i in range(224):
                p.put(BUFFER + i, i)
            p.run(0x88ABE0, limit=3000)
            result = [p.byte(BUFFER + i) for i in range(224)]
            if timer == 177:
                self.assertEqual(result, [*range(1, 113), 0xEA, *range(112, 223)])
            else:
                self.assertEqual(result, [*range(8, 116), *([0xEA] * 8), 114, 115, 116, *range(109, 214)])
            self.assertEqual((p.byte(BOSS + 59), p.byte(BOSS + 61)), (timer - 1, 10))
            self.assertEqual((p.word(0xB90), p.byte(0xBA3)), (0x21, 0) if timer == 176 else (0, 30))

    def test_full_indirect_color_control_diverges_by_the_clock_and_later_converges(self):
        for rangda, first, peak, full in ((True, 615, 674, 688), (False, 544, 604, 618)):
            rows = flash_profile(self.image, rangda)
            self.assertEqual([r["t"] for r in rows if not r["active"]], [first + 192])
            self.assertEqual(next(r["t"] for r in rows if r["minimum"]), first + 28)
            self.assertEqual(next(r["t"] for r in rows if r["peak"] == 31), peak)
            self.assertEqual(next(r["t"] for r in rows if r["minimum"] == 31), full)
            self.assertEqual([(rows[i]["written"], rows[i]["lit"]) for i in (0, 16, 17, 28)],
                             [(1, 112), (33, 128), (51, 136), (224, 224)])
            self.assertEqual(rows[0]["sample"], (0, 0, 0, 1, 1, 1, 1))
            self.assertEqual(rows[17]["sample"], (0, 5, 10, 10, 8, 8, 1) if rangda else (0, 4, 9, 9, 8, 7, 1))
            self.assertEqual(rows[16]["cursor"], 0)
            self.assertEqual((rows[17]["request"], rows[17]["cursor"]), (0x21 if rangda else 0x0921, 2))
            self.assertEqual(rows[-1]["cursor"], 2)


if __name__ == "__main__":
    unittest.main()
