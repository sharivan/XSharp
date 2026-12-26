"""X3 USA. Reward rows, literal callers, and first-free allocation.

The standalone roll inputs span every possible first byte of the subtraction
loop. This is an exhaustive classifier test, not a probability model. Row 9
and the sixth result (ID 5) have separate, explicitly synthetic controls.
"""
import os
from pathlib import Path
import re
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
from native_probe import Probe


OWNER, POOL = 0x0D18, range(0x1518, 0x1818, 48)
ROLL, WEIGHTS, SELECT = 0x04D5E5, 0x06B473, 0x06BC26
# X holds a weapon column for the indexed callers. The constant at site-2
# is the default reached only for selector zero at those sites.
INDEXED = {
    0x078702: 2, 0x0789A5: 2, 0x07A785: 4, 0x07B80E: 5, 0x07C187: 3,
    0x07C595: 0, 0x07D568: 4, 0x07D9C1: 5, 0x07E7D9: 2, 0x07F31B: 2, 0x3CAD06: 4,
}
FIXED = {
    0x04F8A1: 0, 0x07A279: 2, 0x07A458: 10, 0x07AFE7: 10, 0x07C8C1: 6,
    0x07CFF1: 2, 0x07D123: 0, 0x07DCC8: 0, 0x07DFC0: 0, 0x07EB0E: 0,
    0x399502: 1, 0x3CA62F: 1, 0x3CC387: 1, 0x3DFBE5: 1,
}
# Keys are selection results, not actor IDs. ID 4 has no sub-ID write.
ITEMS = {0: (0, None), 1: (2, 2), 2: (2, 0), 3: (1, 1), 4: (1, 0), 5: (4, None)}
COUNTS = (
    (191, 40, 0, 24, 0, 1), (0, 60, 85, 50, 45, 16), (190, 42, 24, 0, 0, 0),
    (220, 0, 0, 24, 12, 0), (128, 88, 40, 0, 0, 0), (178, 0, 0, 48, 30, 0),
    (160, 0, 0, 0, 0, 96), (0, 128, 128, 0, 0, 0), (0, 0, 0, 128, 128, 0),
    (255, 1, 0, 0, 0, 0),  # Synthetic index. No producer among the 25 identified calls.
    (190, 33, 0, 33, 0, 0),
)


def selected_rows(image):
    """Execute just the checked argument blocks with M8/X8, DBR $06."""
    rows = {}
    p = Probe(image, db=6, d=OWNER)
    for site in (*FIXED, *INDEXED):
        choices = []
        for i in range(38 if site in INDEXED else 1):
            p.s = 0x1FF
            p.put(0x1F2F, i)
            p.run(site - (21 if site in INDEXED else 2), stop=(ROLL,))
            if p.pc != ROLL or p.trace[-1] != site or (p.m, p.ix, p.db) != (8, 8, 6):
                raise ValueError(f"Unexpected drop row path at {site:06X}")
            choices.append(p.a & 255)
        rows[site] = tuple(choices)
    return rows


def _owner(image, available, *, draws=0):
    """Give slots different fractions from the actor. Nonzero high bytes also block."""
    p = Probe(image, db=6, d=OWNER)
    p.put(OWNER + 4, (118 << 8) | 0x3A, 3)
    p.put(OWNER + 7, (72 << 8) | 0x7F, 3)
    p.put(0x09D6, draws, 2)
    for i, s in enumerate(POOL):
        if i < available:
            p.put(s, 0x100 if i & 1 else 1, 2)
        p.put(s + 4, 0xA7)
        p.put(s + 7, 0x3D)
        p.put(s + 11, 0x6F)
    return p


def classify(image, row, *, busy=0):
    """One result per roll as (byte, item class, slot, X and Y in 1/256 pixels).

    The probe object reuses its decode cache. Restore the vacant header and
    sentinels before each pass. A seed with low byte zero and high byte
    171 * input makes the next byte the input because 3 * 171 = 513.
    """
    if busy not in (0, 15, 16):
        raise ValueError("Expected empty pool, last slot only or full pool")
    p = _owner(image, busy)
    blocked = busy == 16
    s = POOL[0 if blocked else busy]
    reverse = {record: key for key, record in ITEMS.items()}
    for roll in range(256):
        if not blocked:
            for i in (0, 5, 8):
                p.put(s + i, 0, 2)
            p.put(s + 10, 0x6F00, 2)
        p.put(0x09D6, (171 * roll & 255) << 8, 2)
        p.a = row
        p.run(ROLL)
        if (p.d, p.db, p.m, p.ix) != (OWNER, 6, 8, 8):
            raise ValueError("Reward path changed direct page, bank or widths")
        if p.trace.count(0x04BE35) != 1 or p.word(0x09D6) != 257 * roll:
            raise ValueError("Each roll must commit the prepared seed exactly once")
        if 0x04D622 in p.trace or 0x04D66F in p.trace:
            raise ValueError("Outcome six unexpectedly reachable")
        if blocked:
            if any(0x1518 <= (a & 65535) < 0x1818 for a, _ in p.writes):
                raise ValueError("Full pool received a write")
            yield roll, 0, 0, 0, 0
            continue
        if not p.byte(s):
            if 0x02D83F in p.trace:
                raise ValueError("Empty result tried to allocate")
            yield roll, 0, 0, 0, 0
            continue
        ident, parameter = p.byte(s + 10), p.byte(s + 11)
        if ident == 4:
            if parameter != 0x6F:
                raise ValueError("Extra life replaced the old subtype")
            parameter = None
        if p.word(s) != 1 or p.trace.count(0x02D83F) != 1:
            raise ValueError("Expected exactly one fresh admission")
        yield (roll, reverse[ident, parameter], s, 256 * p.word(s + 5) + p.byte(s + 4),
               256 * p.word(s + 8) + p.byte(s + 7))


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires X3 USA")
class X3DropRowTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X3")

    def test_direct_callers_and_selector_overrides_never_request_the_synthetic_row_9(self):
        calls = set()
        for op in (0x22, 0x5C):
            for bank in (4, 0x84):
                word = bytes((op, 0xE5, 0xD5, bank))
                for match in re.finditer(re.escape(word), self.image):
                    self.assertEqual((op, bank), (0x22, 4))
                    i = match.start()
                    calls.add((i // 0x8000 << 16) + 0x8000 + i % 0x8000)
        self.assertEqual(calls, FIXED.keys() | INDEXED.keys())
        values = selected_rows(self.image)
        for site, expected in FIXED.items():
            self.assertEqual((expected,), values[site])
        for site, default in INDEXED.items():
            self.assertEqual(tuple(7 if i in (13, 22, 33) else 8 if i in (7, 16) else default
                                   for i in range(38)), values[site])
        self.assertEqual({0, 1, 2, 3, 4, 5, 6, 7, 8, 10}, {r for seq in values.values() for r in seq})
        self.assertEqual(bytes(1 if i in (13, 22, 33) else 2 if i in (7, 16) else 0 for i in range(38)),
                         asm.read(self.image, SELECT, 38))

    def test_all_byte_inputs_match_the_reachable_weight_prefixes(self):
        for row, expected in enumerate(COUNTS):
            with self.subTest(row=row):
                prefix = 1 + max(i for i, weight in enumerate(expected) if weight)
                self.assertEqual(256, sum(expected))
                self.assertEqual(bytes(expected[:prefix]), asm.read(self.image, WEIGHTS + row * 8, prefix))
                samples = list(classify(self.image, row))
                self.assertEqual(list(range(256)), [sample[0] for sample in samples])
                self.assertEqual([k for k, count in enumerate(expected) for _ in range(count)],
                                 [sample[1] for sample in samples])
                for _, result, address, x, y in samples:
                    self.assertEqual((0x1518, 118 * 256 + 0xA7, 72 * 256 + 0x3D) if result else
                                     (0, 0, 0), (address, x, y))

    def test_always_item_row_still_draws_once_when_every_slot_is_busy(self):
        self.assertEqual([(i, 0, 0, 0, 0) for i in range(256)], list(classify(self.image, 1, busy=16)))

    def test_all_five_item_classes_find_the_last_word_vacancy(self):
        self.assertEqual([(i, k, POOL[-1], x, y) for i, k, _, x, y in classify(self.image, 1)],
                         list(classify(self.image, 1, busy=15)))
        for roll, kind in ((0, 1), (60, 2), (145, 3), (195, 4), (240, 5)):
            p = _owner(self.image, 15, draws=(171 * roll & 255) << 8)
            p.a = 1
            p.run(ROLL)
            s = POOL[-1]
            self.assertEqual((16, 1, 118, 72, 0xA7, 0x3D), (p.trace.count(0x02D844), p.word(s),
                             p.word(s + 5), p.word(s + 8), p.byte(s + 4), p.byte(s + 7)))
            ident, parameter = ITEMS[kind]
            self.assertEqual((ident, 0x6F if parameter is None else parameter),
                             (p.byte(s + 10), p.byte(s + 11)))

    def test_synthetic_sixth_result_creates_zero_mask_not_a_placed_sub_tank(self):
        for vacancy in (0, 15, 16):
            p = _owner(self.image, vacancy)
            p.x = 12
            p.run(0x04D5FA)
            self.assertEqual([0x04D5FA, 0x04D622, 0x04D66F, 0x02D83F], p.trace[:4])
            self.assertEqual((8, 8, OWNER, 6, 0), (p.m, p.ix, p.d, p.db, p.trace.count(0x04BE35)))
            if vacancy == 16:
                self.assertNotIn(0x04D675, p.trace)
                continue
            s = POOL[vacancy]
            self.assertEqual((1, 5, 118, 72, 0xA7, 0x3D), (p.word(s), p.word(s + 10),
                             p.word(s + 5), p.word(s + 8), p.byte(s + 4), p.byte(s + 7)))
            p.d = s
            p.put(0x1FD1, 0xFF)
            p.run(0x01DAD2, stop=(0x01DAE8, 0x01DAED))
            self.assertEqual(0x01DAED, p.pc)
            p.put(s + 11, 0x10)
            p.run(0x01DAD2, stop=(0x01DAE8, 0x01DAED))
            self.assertEqual(0x01DAE8, p.pc)

    def test_carrier_effects_precede_the_fifth_draw_then_release_depends_on_placement(self):
        for phase in (0, 2):
            for placement in (0, 4):
                for weapon, path, item in ((0, 0x3CAD04, 0x0202), (7, 0x3CACFC, 1), (13, 0x3CAD00, 2)):
                    p = _owner(self.image, 0, draws=0x1273)
                    for i, value in ((0, 0x0401), (2, phase), (10, 0x35 + (placement << 8)),
                                     (12, 0xFA08), (62, 0x1818)):
                        p.put(OWNER + i, value, 2)
                    p.put(0x7EFA08, 0x80)
                    p.put(0x1F2F, weapon)
                    p.run(0x3CAB43, limit=5200)
                    self.assertEqual((0x3CAB48, 8, 8 if placement == 4 else 16, OWNER, 6),
                                     (p.pc, p.m, p.ix, p.d, p.db))
                    self.assertEqual((0, 0, 0x80 if placement == 4 else 0),
                                     (p.word(OWNER), p.word(OWNER + 62), p.byte(0x7EFA08)))
                    self.assertEqual(placement != 4, 0x02D917 in p.trace)
                    if phase:
                        self.assertNotIn(ROLL, p.trace)
                        self.assertEqual((0x1273, 0), (p.word(0x09D6), p.word(POOL[0])))
                        continue
                    order = [0x02D96D] * 4 + [0x04D6E0, path, ROLL, 0x02D928]
                    self.assertEqual(order, [pc for pc in p.trace if pc in order])
                    self.assertEqual((5, 0x829A, item),
                                     (p.trace.count(0x04BE35), p.word(0x09D6), p.word(POOL[0] + 10)))
