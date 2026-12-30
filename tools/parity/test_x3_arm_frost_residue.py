"""P04. Carry an X3 arm history page through slot release and an ordinary ice shot."""
from copy import deepcopy
from functools import cache
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
from native_probe import M, X
from test_x3_arm_exit import CORE, D, END, SLOTS, gate, launch, tick
from test_x3_bank01_successors import _idle
from test_x3_frost_scan import tick as full_tick


SECOND = CORE + 64
PAGES = {SECOND: 0xBA00, SECOND + 64: 0xB900, SECOND + 128: 0xB800}


def slot_offsets(p, slot):
    return [(a - slot, v) for address, v in p.writes if slot <= (a := address & 65535) < slot + 64]


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires X3 USA")
class OrbTimer(unittest.TestCase):
    @staticmethod
    @cache
    def volley():
        # Keep the acquisition and release writes even when the caller only
        # needs the final state. All three children retire on different passes.
        p = launch(asm.load_game("X3"))
        events = {}
        for t in range(1120, 1206):
            gate(p, False, False)
            tick(p, t)
            if t == 1127 or t in END.values():
                events[t] = deepcopy(p)
        return events

    def test_variant_selects_a_history_word_and_clears_all_32_records(self):
        p = self.volley()[1127]
        self.assertEqual((p.db, p.m, p.ix), (6, 8, 8))
        for at in (0x01C2C3, 0x01C2C9, 0x01C2CB, 0x01C2CE, 0x01C2D0):
            self.assertEqual(p.trace.count(at), 3)
            self.assertIn((at, X), p.executed)
        self.assertIn((0x01C2D2, M | X), p.executed)
        for at in (0x01C534, 0x01C53F, 0x01C543, 0x01C547):
            self.assertEqual(p.trace.count(at), 3 * 32)
            self.assertIn((at, 0), p.executed)
        for slot, page in PAGES.items():
            self.assertEqual((p.byte(slot + 10), p.byte(slot + 11), p.word(slot + 57)),
                             (29, (page >> 8) - 0xB7, page))
            stores = [(i, v) for i, v in slot_offsets(p, slot) if i in (0x39, 0x3A)]
            self.assertEqual(stores, [(0x39, 0), (0x3A, page >> 8)])
            start = 0x7F0000 | page
            written = [a for a, _ in p.writes if start <= a < start + 256]
            self.assertEqual(sorted(written), list(range(start, start + 256)))
            for address in range(start, start + 256, 8):
                self.assertEqual([p.word(address + k) for k in (0, 2, 4, 6)], [0x7F00, 0x7F00, 0, 0])

    def test_drain_preserves_the_word_in_each_released_slot(self):
        for slot, page in PAGES.items():
            p = self.volley()[END[slot]]
            self.assertIn(0x01C3BA, p.trace)
            for at in (0x02D935, 0x02D937, 0x02D939, 0x02D93B):
                self.assertIn((at, X), p.executed)
            offsets = slot_offsets(p, slot)
            self.assertEqual(offsets[-8:], [(i, 0) for i in (0, 1, 2, 3, 14, 15, 44, 45)])
            self.assertFalse(any(i in (57, 58) for i, _ in offsets))
            self.assertEqual((p.word(slot), p.word(slot + 57)), (0, page))
            self.assertEqual(self.volley()[1205].word(slot + 57), page)

    def prepare(self, old):
        # Turn to face left and equip ordinary dry Frost. Its first shot takes
        # the former core slot. Swap complete free records for the two controls.
        old_state = self.volley()[1205]
        p = _idle(old_state.image, 14)
        for slot in SLOTS:
            for i in range(64):
                p.put(slot + i, old_state.byte(slot + i))
        if old != SECOND:
            for i in range(64):
                a, b = p.byte(SECOND + i), p.byte(old + i)
                p.put(SECOND + i, b)
                p.put(old + i, a)
        p.put(D + 0x11, 0x22)
        p.put(0x1F64, 1)
        for t in range(1206, 1226):
            self.shot(p, t, t == 1206)
        self.assertEqual((p.byte(CORE + 10), p.word(CORE + 1), p.word(SECOND)), (13, 2, 0))
        return p

    @staticmethod
    def shot(p, t, press=False):
        p.put(0x1F1E, 0)
        for a in (0x0A0F, 0x0A13):
            p.put(a, 64 if press else 0)
        full_tick(p, t)
        return p.trace

    def test_all_three_variants_leave_the_page_high_byte_on_reallocation(self):
        for old, page in PAGES.items():
            p = self.prepare(old)
            weapons = self.shot(p, 1226, True)
            self.assertIn(0x04A450, weapons)
            self.assertIn(0x01A6AC, weapons)
            self.assertIn((0x01A6AC, M | X), p.executed)
            self.assertIn((0x01A6AE, M | X), p.executed)
            self.assertEqual((p.word(SECOND + 1), p.word(SECOND + 10)), (2, 13))
            self.assertEqual(p.word(SECOND + 57), page)
            writes = [(i, v) for i, v in slot_offsets(p, SECOND) if 57 <= i <= 59]
            self.assertEqual(writes, [(57, 0), (59, 0)])

    def test_timer_alone_diverges_for_70_visits_then_both_steer_at_eight(self):
        p = self.prepare(SECOND)
        q = deepcopy(p)
        timer = SECOND + 58
        q.put(timer, 2)
        for age in range(79):
            original = self.shot(p, 1226 + age, not age)
            control = self.shot(q, 1226 + age, not age)
            self.assertEqual(original, control, age)
            self.assertEqual(p.writes, q.writes, age)
            for field in ("d", "db", "p", "s", "a", "x", "y"):
                self.assertEqual(getattr(p, field), getattr(q, field), (age, field))
            left, right = dict(p._ram), dict(q._ram)
            left.pop(0x7E0000 | timer)
            right.pop(0x7E0000 | timer)
            self.assertEqual(left, right, age)
            self.assertEqual((p.word(SECOND + 1), p.byte(SECOND + 10)), (2 if age < 70 else 0x202, 13))
            expected = ((0xBA, 2) if age < 70 else ((age - 70) & 7,) * 2)
            self.assertEqual((p.byte(timer), q.byte(timer)), expected, age)
            stores = [v for i, v in slot_offsets(p, SECOND) if i == 58]
            if age < 70:
                self.assertFalse(stores)
            elif age == 70:
                self.assertEqual(stores, [0])
                for at in (0x01A74D, 0x01A752, 0x01A754, 0x01A756, 0x01A758):
                    self.assertIn((at, M | X), p.executed)
            elif age == 78:
                self.assertEqual(stores, [8, 0])
                for at in (0x01A7BF, 0x01A7C5, 0x01A7C7, 0x01A7C9):
                    self.assertIn((at, M | X), p.executed)
            else:
                self.assertEqual(stores, [age - 70])
