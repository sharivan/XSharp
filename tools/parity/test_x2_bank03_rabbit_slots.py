"""X2 USA $2F camera allocations and first enemy dispatch with controlled crowds."""

import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
from native_probe import M, X, Probe
from native_placements import DIRECTORIES, decode_directory
from test_x2_bank03_rabbit import ARMOR, PILOT


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class X2RabbitSlots(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")
        events = decode_directory(cls.image, DIRECTORIES["X2"])[8][2]
        # The last pre-mounted marker is enough for both duplicate orderings.
        cls.records = {e.parameter: e for e in events if (e.kind, e.selector) == (3, 0x2F)}

    def queue(self, p, position, parameter):
        # Feed $00:DD34 one in-band WRAM row pointing to a real stage-eight event.
        # Stop at $00:DD98 before stepping to the next placement.
        link = 0x3000 + position * 5
        event = self.records[parameter]
        p.db, p.d, p.y = 0x7E, 0, 1
        p.p &= ~(M | X)
        p.put(0x14, link, 2)
        p.put(0x7E0000 + link + 1, event.y, 2)
        p.put(0x7E0000 + link + 3, event.address & 0xFFFF, 2)
        p.run(0x00DD34, stop={0x00DD98})
        self.assertIn(0x00DAE5, p.trace)
        return 0x7E0000 + link

    def dispatch(self, p):
        p.db, p.d = 6, 0
        p.p |= M | X
        p.put(0x09DD, 500, 2)
        p.run(0x00D1C1, limit=5000)

    def test_last_slot_is_held_until_dispatch_even_when_the_vehicle_is_busy(self):
        for busy in (False, True):
            with self.subTest(busy=busy):
                p = Probe(self.image, db=6)
                # High-byte-only headers reserve slots without executing those actors.
                for i in range(14):
                    p.put(PILOT + 64 * i + 1, 2)
                last = PILOT + 64 * 14
                p.put(last + 4, 128)
                p.put(last + 7, 64)
                p.put(ARMOR, int(busy))
                p.put(ARMOR + 5, 7, 2)
                placed = self.queue(p, 0, 1)
                refused = self.queue(p, 1, 0)
                self.assertEqual((p.byte(placed), p.byte(refused)), (1, 0))
                self.assertEqual((p.word(last), p.word(last + 10)), (1, 0x012F))
                self.dispatch(p)
                self.assertEqual((p.byte(placed), p.word(last), p.byte(last + 39)), (0, 0, 3))
                self.assertEqual((p.byte(last + 4), p.byte(last + 7)), (128, 64))
                self.assertEqual((p.byte(ARMOR), p.word(ARMOR + 5), p.byte(ARMOR + 4)),
                                 (1, 7 if busy else 832, 0))
                self.queue(p, 1, 0)
                self.assertEqual((p.byte(refused), p.word(last + 10)), (1, 0x002F))

    def test_pending_actors_are_visible_to_the_first_initializer_in_slot_order(self):
        for first, second, hp, vehicle_x in (
            (0, 1, 0, 832), (0x80, 1, 0, 832), (1, 0, 48, 832), (1, 0x80, 48, 832),
            (0, 0x80, 48, 0), (0x80, 0, 3, 624), (0, 0, 3, 624),
        ):
            with self.subTest(first=first, second=second):
                p = Probe(self.image, db=6)
                first_link = self.queue(p, 0, first)
                second_link = self.queue(p, 1, second)
                self.assertEqual((p.byte(first_link), p.byte(second_link)), (1, 1))
                self.dispatch(p)
                self.assertEqual((p.word(PILOT), p.byte(first_link)), (0, 0))
                self.assertEqual((p.byte(PILOT + 64), p.byte(second_link)), (int(hp > 0), int(hp > 0)))
                if hp:
                    self.assertEqual(p.byte(PILOT + 64 + 39), hp)
                self.assertEqual((p.byte(ARMOR), p.word(ARMOR + 5)), (int(vehicle_x > 0), vehicle_x))

    def test_only_other_nonzero_headers_with_this_id_block_the_pilot(self):
        for high, selector, blocked in ((2, 0x2F, True), (0, 0x2F, False), (2, 0x30, False)):
            with self.subTest(high=high, selector=selector):
                p = Probe(self.image, db=6)
                p.put(PILOT + 64 + 1, high)
                p.put(PILOT + 64 + 10, selector)
                link = self.queue(p, 0, 0)
                self.dispatch(p)
                self.assertEqual((p.byte(link), p.byte(PILOT), p.byte(ARMOR)), (int(not blocked),) * 3)

    def test_a_refused_marker_cannot_suppress_a_pilot_in_the_last_slot(self):
        p = Probe(self.image, db=6)
        for i in range(14):
            p.put(PILOT + 64 * i + 1, 2)
        last = PILOT + 14 * 64
        p.put(last + 4, 64)
        p.put(last + 7, 192)
        first = self.queue(p, 0, 0)
        refused = self.queue(p, 1, 1)
        self.assertEqual((p.byte(first), p.byte(refused)), (1, 0))
        self.dispatch(p)
        self.assertEqual((p.byte(first), p.byte(last), p.byte(last + 39)), (1, 1, 3))
        self.assertEqual((p.byte(last + 4), p.byte(last + 7)), (64, 192))
        self.assertEqual((p.word(ARMOR + 5), p.word(ARMOR + 8)), (624, 1855))
        self.assertEqual((p.byte(ARMOR + 4), p.byte(ARMOR + 7)), (0, 0))

    def test_live_pilot_blocks_a_second_pilot_but_not_the_armor_marker(self):
        p = Probe(self.image, db=6)
        first = self.queue(p, 0, 0x80)
        self.dispatch(p)
        self.assertEqual((p.byte(first), p.byte(PILOT + 39), p.byte(ARMOR)), (1, 48, 0))
        # Visit only the new initializer. The live opponent stays in place.
        for position, parameter in enumerate((0, 1), start=1):
            link = self.queue(p, position, parameter)
            self.assertEqual(p.byte(link), 1)
            p.db, p.d = 6, PILOT + 64
            p.p |= M | X
            p.run(0x039790)
            self.assertEqual((p.byte(first), p.byte(link), p.word(PILOT + 64)), (1, 0, 0))
            self.assertEqual(p.byte(ARMOR), parameter)
        self.assertEqual(p.word(ARMOR + 5), 832)

    def test_releasing_a_higher_record_before_dispatch_preserves_the_pilot(self):
        for parameter in (1, 0x80):
            with self.subTest(parameter=parameter):
                p = Probe(self.image, db=6)
                first = self.queue(p, 0, 0)
                cancelled = self.queue(p, 1, parameter)
                self.assertEqual((p.byte(first), p.byte(cancelled)), (1, 1))
                # A controlled retirement between the two routines isolates
                # when the duplicate check reads the matching header.
                p.db, p.d = 6, PILOT + 64
                p.p |= M | X
                p.run(0x00DB4B)
                self.assertEqual((p.byte(cancelled), p.word(PILOT + 64)), (0, 0))
                self.dispatch(p)
                self.assertEqual((p.byte(first), p.byte(PILOT + 39), p.byte(ARMOR)), (1, 3, 1))
