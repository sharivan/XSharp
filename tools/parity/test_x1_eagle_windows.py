"""X1 stage $05, effect $2E. Test the two placements and isolated selectors.

Camera trials use the actual follow and strip scanner on selected columns.
Player coordinates are controlled samples. No display or route is simulated.
"""
from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_hdma_tables as hdma
import native_camera_preload as preload
import annotated_routines as asm
from native_probe import M
from test_x1_bank83_riders import SMALL, actor, visit
from test_x1_eagle_scroll import EagleProbe, CHANNEL, stage_rows
import test_x1_stage_admission as entry


BRIDGE = 0x80F531
PAIR_1 = {7: (0, 0x28, 0xAD2, 0), 6: (0, 0x29, 0xADD, 0)}
PAIR_2 = {5: (0, 0x26, 0xAE8, 0), 4: (0, 0x27, 0xAF3, 0)}
TABLES = ((0x87F124, 0x86E211), (0x87F12A, 0x86E21D), (0x87F130, 0x86E229),
          (0x87F136, 0x86E235), (0x87F1E4, 0x86E241), (0x87F1E9, 0x86E24D))


def _phase(p, slot=SMALL):
    visit(p, 1, slot, BRIDGE)
    if (p.pc, p.db, p.s, p.m, p.ix) != (BRIDGE + 4, 0x86, 0x1FF, 8, 8):
        raise ValueError("Unexpected window return")


def _sweep(p):
    p.d = 0
    p.run(0x80D35B, limit=10000)
    if (p.pc, p.db, p.s, p.m, p.ix) != (0x80D37F, 0x86, 0x1FF, 8, 8):
        raise ValueError("Unexpected small pass")


def _program(p, a=0xB22):
    return [v for k, v in p.writes if a <= k & 65535 < a + 11]


def _result(p, start=0xB22):
    return _program(p, start), _program(p, start + 11)


def _bytes(p, *addresses):
    return [p.byte(a) for a in addresses]


def _artificial(image, selector, left, top, x, y):
    p = EagleProbe(image)
    actor(p, SMALL, 0x2E, 0, 0)
    p.put(SMALL + 11, selector)
    entry.layers._camera(p, left, top, x)
    p.put(0xBB0, y, 2)
    return p


def _follow(image, events):
    """Apply two real camera locks, then isolate the rising strip crossing.

    Exclude unrelated columns and actor updates. Leave the terrain renderer
    disabled. This control exercises the bounds and motion under CPU follow,
    without asserting that the selected player positions are walkable.
    """
    steps, p = preload.preload(EagleProbe(image), dict(index=0, camera=(0, 1536)), events)
    if steps[4] != [(4, 0x1D18)]:
        raise ValueError("Missing initial upper-bound lock")
    p.put(0x1E48, 0)
    p.put(0xBAD, 128, 2)
    p.put(0xBB0, 1680, 2)
    p.run(0x80DDF1)
    p.p &= ~M
    p.run(0x818208, stop=(0x818220,))
    p.p |= M
    visit(p, 1, 0x1D18, 0x80F5F6)
    if (p.word(0x1D1C), p.word(0x1E68)) != (0xE8B8, 0):
        raise ValueError("Wrong top request")
    samples = ([(0, y) for y in range(1536, 735, -8)] + [(x, 736) for x in range(8, 1281, 8)] +
               [(1280, y) for y in range(735, 426, -1)])
    row_slot = SMALL + 96
    scans = []
    records = {}
    for left, top in samples:
        p.put(0xBCC, p.word(0xBB0), 2)
        p.put(0xBCA, p.word(0xBAD), 2)
        p.put(0xBAD, left + 128, 2)
        p.put(0xBB0, top + 96, 2)
        p.d = 0
        p.run(0x80DDF1)
        if (p.word(0x1E4D), p.word(0x1E50)) != (left, top):
            raise ValueError("Control left the camera band")
        if left in (448, 992) or top == 672:
            p.run(0x80DC4C, limit=5000)
            scans.append((left, top, preload.claims(p, events)))
        if left == 544:
            visit(p, 2, 0x1D28, 0x80F5F6)
            if (p.word(0x1D2C), p.word(0x1E6E)) != (0xE8A4, 799):
                raise ValueError("Wrong bottom request")
        if top <= 672:
            _phase(p, row_slot)
            left_list, right_list = _result(p)
            records[top] = left_list, right_list
            if top in (651, 650, 562, 512, 435):
                if hdma.display(p) != (PAIR_1, []):
                    raise ValueError("Missing direct channel pair")
                for a, data in ((0xAD2, left_list), (0xADD, right_list)):
                    if [p.byte(a + i) for i in range(len(data))] != data:
                        raise ValueError("Unexpected published count or value")
    return scans, records


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "X1 USA required")
class EagleWindows(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X1")
        cls.events = stage_rows(cls.image)

    def marker(self):
        p = EagleProbe(self.image)
        self.assertEqual(entry._right(p, self.events, 1632, 512, 1760), [(46, 0xE68), (47, SMALL)])
        return p

    def test_actual_follow_vertical_entry_short_and_overlong_lists(self):
        scans, rows = _follow(self.image, self.events)
        self.assertEqual(scans, [(448, 736, [(18, 0x1D28)]), (992, 736, []),
                                 (1280, 672, [(36, SMALL + 96)])])
        self.assertEqual(rows[652], ([1, 255, 0], [1, 0, 0]))
        # $01 is the negative-top fallback. Bottom zero makes the interior
        # length wrap to $FF. The would-be 127 one-byte writes cannot fit.
        self.assertEqual(rows[651], ([1, 255, 255, 128, 127, 255, 97, 255, 0],
                                     [1, 0, 255, 255, 127, 0, 97, 0, 0]))
        for data in rows[651]:
            with self.assertRaisesRegex(ValueError, "Truncated HDMA transfer"):
                hdma.direct(bytes(data).ljust(11, b"\0"), 1, lines=224)
        self.assertEqual(rows[512], ([50, 255, 89, 128, 85, 255, 0], [50, 0, 89, 255, 85, 0, 0]))
        self.assertEqual(rows[563][0][:4], [1, 255, 87, 128])
        self.assertEqual(rows[562][0][:4], [0, 255, 89, 128])
        self.assertEqual(rows[435][0][:6], [127, 255, 0, 255, 89, 128])
        for y, lines in ((650, 1), (649, 224), (563, 224), (562, 0), (561, 224),
                         (512, 224), (436, 224), (435, 127), (434, 224), (427, 224)):
            self.assertEqual([hdma.direct(bytes(data), 1, lines=224).lines for data in rows[y]], [lines] * 2)

    def test_two_placements_same_parameter_reject_later_and_restore_link(self):
        p = EagleProbe(self.image)
        self.assertEqual(entry._right(p, self.events, 992, 512, 1120), [(36, SMALL)])
        _phase(p)
        self.assertEqual(_result(p), ([0], [0]))
        self.assertEqual(entry._right(p, self.events, 1632, 512, 1760)[-1], (47, SMALL + 32))
        visit(p, 2, SMALL + 32, BRIDGE)
        self.assertIn(0x87F161, p.trace)
        self.assertNotIn(0x87F17D, p.trace)
        self.assertEqual((p.m, p.ix), (8, 16))
        self.assertEqual(_bytes(p, SMALL, SMALL + 32, preload.OCCUPANCY + 180, preload.OCCUPANCY + 235),
                         [1, 0, 1, 0])
        _phase(p)
        self.assertEqual(_result(p), ([50, 255, 89, 0, 85, 255, 0], [50, 0, 89, 255, 85, 0, 0]))
        self.assertEqual(_bytes(p, 0xC0, 0xC1, 0xC9, 0xCA), [0x13, 0x10, 0x12, 0x41])

    def test_two_channel_assignments_and_asymmetric_release(self):
        for owners, pair, moved, pc, src, bit, mask, after in (
            (0, PAIR_1, 0xAA1, 0x87F17D, 0x86E1F5, 0x40, 0x80, 0x80),
            (0x40, PAIR_2, 0xAAF, 0x87F193, 0x86E203, 0x80, 0xA0, 0x20),
            (0xC0, PAIR_2, 0xAAF, 0x87F193, 0x86E203, 0x80, 0xA0, 0x20),
        ):
            p = self.marker()
            p.put(0x1F2C, owners)
            if owners:
                p.put(0xC8, 128)
            _phase(p)
            self.assertEqual(_bytes(p, SMALL + 1, SMALL + 16, 0x1F2C, 0xC8), [2, bit, owners | bit, mask])
            self.assertEqual([(a & 65535, v) for a, v in p.writes if 0x2123 <= a & 65535 <= 0x212B],
                             [(0x2123, 0), (0x2124, 0), (0x2125, mask), (0x212A, 0), (0x212B, 0)])
            self.assertEqual([a for op, a in p.reads if op == pc], list(range(src, src + 14)))
            self.assertEqual(bytes(p.byte(moved + i) for i in range(14)), asm.read(self.image, src, 14))
            self.assertEqual(hdma.display(p), (pair, []))
            _phase(p)
            self.assertEqual(p.byte(SMALL + 1), 4)
            for x, active in ((1231, 0), (1232, 1), (2079, 1), (2080, 0)):
                q = deepcopy(p)
                q.put(0xBAD, x, 2)
                _phase(q)
                self.assertEqual(_bytes(q, SMALL, preload.OCCUPANCY + 5 * 47), [active] * 2)
                if not active:
                    self.assertEqual(_bytes(q, moved, moved + 7, 0xC0, 0xC1, 0xC9, 0xCA, 0xC8, 0x1F2C),
                                     [0, 0, 23, 0, 0, 0, after, owners & ~bit])
                    self.assertEqual(hdma.display(q), ({}, []))
            self.assertTrue({(k, a + i) for k, a in TABLES[:4] for i in range(2)} <= set(p.reads))

    def test_sky_and_first_pair_survive_the_same_publisher(self):
        p = EagleProbe(self.image)
        self.assertEqual(entry._right(p, self.events, 320, 900, 448), [(11, SMALL)])
        _sweep(p)
        entry.layers._camera(p, 1280, 672, 1408)
        p.put(0x1E6C, 673, 2)
        p.run(0x80DC4C, limit=5000)
        self.assertEqual(preload.claims(p, self.events), [(36, SMALL + 32)])
        for top in (672, 570, 512):
            p.put(0x1E50, top, 2)
            _sweep(p)
            self.assertLess(p.trace.index(0x83FACF), p.trace.index(0x87F110))
            self.assertEqual(hdma.display(p), (PAIR_1 | {3: CHANNEL}, []))
            self.assertEqual(p.byte(0xC3), 0xC8)
        p.put(0xBAD, 2080, 2)
        _sweep(p)
        self.assertEqual(hdma.display(p), ({3: CHANNEL}, []))

    def test_clipped_x_and_wrapped_y_are_separate_from_lifetime(self):
        p = self.marker()
        _phase(p)
        _phase(p)
        for left, visible in ((1152, None), (1153, (255, 255)), (1280, (128, 255)),
                              (1664, (0, 255)), (1665, (0, 254)), (1919, (0, 0)), (1920, None)):
            p.put(0x1E4D, left, 2)
            _phase(p)
            self.assertEqual(p.byte(SMALL), 1)
            if visible:
                self.assertEqual([x[3] for x in _result(p)], list(visible))
            else:
                self.assertEqual(_result(p), ([0], [0]))
        p.put(0x1E4D, 1280, 2)
        for top, prefix in ((338, [127, 255, 97, 255, 0]), (306, [0, 255, 89, 128]),
                            (305, [1, 255, 89, 128]), (0, [50, 255, 89, 128])):
            p.put(0x1E50, top, 2)
            _phase(p)
            self.assertEqual(_result(p)[0][:len(prefix)], prefix)
        self.assertTrue({(op, first + i) for op, first in TABLES for i in (0, 1)} <= set(p.reads))

    def test_artificial_supervisor_boundaries_allocate_live_children_in_the_same_pass(self):
        # A negative parameter has no known producer in the stage streams.
        p = _artificial(self.image, 0x80, 780, 930, 1024, 1008)
        _sweep(p)
        self.assertEqual(_bytes(p, SMALL + 1, SMALL + 4), [0, 0])
        p.put(0xBAD, 1023, 2)
        child = SMALL + 32
        for y, band, offset in ((1008, 2, 4), (1264, 6, 6), (1520, 10, 8)):
            p.put(0xBB0, y, 2)
            p.put(0x1E50, y - 78, 2)
            _sweep(p)
            self.assertEqual(p.word(SMALL + 12), child)
            self.assertEqual(_bytes(p, SMALL + 4, child, child + 1, child + 10, child + 11),
                             [band, 1, 2, 0x2E, offset])
            self.assertLess(p.trace.index(0x87F388), p.trace.index(0x87F148))
            _sweep(p)
            self.assertEqual(p.byte(child + 1), 4)
            p.put(0xBB0, y + 191, 2)
            _sweep(p)
            self.assertEqual(_bytes(p, SMALL + 4, child, child + 1), [band, 1, 4])
            self.assertTrue({(op, first + offset + i) for op, first in TABLES for i in (0, 1)}
                            <= set(p.reads))
            if offset != 8:
                p.put(0xBB0, y + 192, 2)
                _sweep(p)
                self.assertEqual(_bytes(p, SMALL + 4, child, child + 1), [band + 2, 0, 0])
                self.assertLess(p.trace.index(0x87F249), p.trace.index(0x828398))
                self.assertNotIn(0x828387, p.trace)
                p.put(0xBB0, y + 255, 2)
                _sweep(p)
                self.assertEqual(_bytes(p, SMALL + 4, child), [band + 2, 0])
        self.assertEqual({a for op, a in p.reads if op == 0x87F361}, set(range(0x86E259, 0x86E263)))
        p.put(0xBB0, 1007, 2)
        _sweep(p)
        self.assertEqual(_bytes(p, SMALL + 4, child), [0, 0])

    def test_artificial_full_pool_preserves_link_and_late_release_writes_only_the_seeded_slot(self):
        p = _artificial(self.image, 0x80, 780, 930, 900, 1008)
        linked = SMALL + 32
        p.put(SMALL + 12, linked, 2)
        for i in range(1, 31):
            p.put(SMALL + 32 * i, 1)
        _phase(p)
        self.assertIn(0x8282D3, p.trace)
        self.assertNotIn(0x87F37A, p.trace)
        self.assertEqual(p.word(SMALL + 12), linked)
        p.put(SMALL + 64, 0)
        _phase(p)
        self.assertNotIn(0x8282D3, p.trace)
        p.put(0xBB0, 1200, 2)
        _phase(p)
        self.assertIn(0x87F249, p.trace)
        self.assertEqual(p.byte(linked + 1), 6)
        self.assertEqual(p.byte(SMALL + 65), 0)
        # Never run the linked record. Its type was deliberately unspecified.

    def test_artificial_offsets_two_and_ten_have_no_known_stage_producer(self):
        # Isolate the two aligned rows that neither a direct placement nor
        # the supervisor above generates. No indirect child link is needed.
        for offset, left, top, x, minimum, maximum, height, edges in (
            (2, 3024, 820, 3152, 3008, 3616, 78, (196, 255)),
            (10, 800, 1000, 928, 384, 1040, 90, (116, 190)),
        ):
            p = _artificial(self.image, offset, left, top, x, top + 96)
            _phase(p)
            _phase(p)
            _phase(p)
            self.assertEqual([r[:4] for r in _result(p)],
                             [[height, 255, 57, edges[0]], [height, 0, 57, edges[1]]])
            self.assertTrue({(op, first + offset + i) for op, first in TABLES for i in (0, 1)}
                            <= set(p.reads))
            for px, active in ((minimum - 1, 0), (minimum, 1), (maximum - 1, 1), (maximum, 0)):
                q = deepcopy(p)
                q.put(0xBAD, px, 2)
                _phase(q)
                self.assertEqual(q.byte(SMALL), active)


if __name__ == "__main__":
    unittest.main()
