"""Compare four X3 candidates with the X2 dispatch and exercise bounded direct entries.

All actor calls below are synthetic unless the test enters the two complete X3
slot scans. A successful direct call cannot establish an X3 gameplay event.
"""

from collections import Counter
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
from native_dispatch import DISPATCH, decode
from native_probe import N, Probe


SLOT = 0x1818
NEXT = SLOT + 0x20
DIALOGUE = 0x01ED81
CAMERA = 0x01EE34
RISE = 0x01EE55
DEPART = 0x01EFA8


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "X3 USA image required")
class UnlinkedScenes(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X3")

    def slot(self, role=0, selector=0x43):
        p = Probe(self.image, db=6, d=SLOT)
        for offset, value in ((0, 1), (5, 128), (8, 180), (10, selector + 256*role)):
            p.put(SLOT + offset, value, 2)
        p.put(0x09D6, 0xA527, 2)
        return p

    def advance(self, p, entry=RISE):
        p.run(entry, limit=3000)
        self.assertEqual((p.s, p.d, p.db, p.m, p.ix), (0x1FF, SLOT, 6, 8, 8))
        return p.byte(SLOT + 2)

    def test_both_real_scans_call_four_return_only_bridges(self):
        primary, small, *others = [decode(self.image, spec) for spec in DISPATCH["X3"]]
        self.assertEqual(primary[0x19].target, 0x01ECEC)
        self.assertEqual([(s.bridge, s.target) for s in small[0x41:0x45]], [(0x80F6C7, None)]*4)
        for pool in (primary, small, *others):
            for row in pool:
                self.assertFalse(row.target and DIALOGUE <= row.target & 0x7FFFFF <= 0x01F0C4)
        for entry, stop in ((0x80DB07, 0x80DB2B), (0x80DB2C, 0x80DB5C)):
            p = Probe(self.image, db=6)
            for i in range(4):
                base = SLOT + 32*i
                p.put(base, 0x81)
                p.put(base+10, 0x41+i)
            p.run(entry)
            self.assertEqual((p.pc, p.trace.count(0x80F6C7), p.d), (stop, 4, 0x1CF8))
            self.assertEqual([p.word(SLOT + i*32) for i in range(4)], [0x81]*4)
            self.assertFalse(any(DIALOGUE <= pc & 0x7FFFFF <= 0x01F0C4 for pc in p.trace))

    @unittest.skipUnless(all(os.environ.get("XSHARP_TEST_ROM_"+g) for g in ("X1", "X2")),
                         "X1 and X2 USA images required")
    def test_compare_legacy_targets_and_three_aligned_intervals(self):
        x1, x2 = (asm.load_game(g) for g in ("X1", "X2"))
        for game, image, first, targets in (
                ("X1", x1, None, (0x88E3DE, 0x88D852, 0x88CF4A, 0x83F781)),
                ("X2", x2, 0x2AF277, (0x2AF1C4, 0x048000, 0x2AF298, 0x2AF40D))):
            main, small = [decode(image, spec) for spec in DISPATCH[game][:2]]
            if game == "X1":
                self.assertEqual(len(main), 23)
            else:
                self.assertEqual(main[0x19].target, first)
            self.assertEqual(tuple(s.target for s in small[0x41:0x45]), targets)
        self.assertEqual(asm.read(x2, 0x06E6A2, 12), asm.read(self.image, 0x06D852, 12))
        # The X2 horizontal camera and three inventory reads are absent from
        # the equivalent X3 sequence. Exclude both before comparing opcodes.
        parts = [(DIALOGUE, DEPART, 0x2AF1C4, 420), (DEPART, 0x01F084, 0x2AF40D, 173),
                 (0x01F084, 0x01F0C5, 0x2AF4F2, 59)]
        note = asm.read_note(asm.SOURCE/"x3-shared-01ed81.json")
        count = 0
        for start, stop, other, equal in parts:
            a = asm.read(self.image, start, stop-start)
            b = asm.read(x2, other, stop-start)
            self.assertEqual(sum(x == y for x, y in zip(a, b, strict=True)), equal)
            for block in note["blocks"]:
                pc = asm.address(block["at"])
                if start <= pc < stop:
                    for ins in asm.walk(self.image, pc, block["count"], block["m"], block["x"], block["notes"]):
                        self.assertLess(ins.bus, stop)
                        self.assertEqual(ins.raw[0], b[ins.bus-start])
                        count += 1
        self.assertEqual(count, 334)
        for old_sign in (0, N):
            for inventory in ((0xFF, 0x80, 0x80), (0x80, 0x80, 0x7F)):
                for image, entry in ((x2, 0x2AF4E9), (self.image, 0x01F084)):
                    p = Probe(image, db=6, d=SLOT, a=0x56, p=old_sign)
                    for i, byte in enumerate(inventory):
                        p.put(0x1FD6+i, byte)
                    p.run(entry)
                    value = inventory[0] & inventory[1] & inventory[2]
                    self.assertEqual((p.a, p.p & N), (value, value & N) if image is x2 else (0x56, old_sign))

    def test_no_external_literal_transfers_to_the_334_aligned_starts(self):
        note = asm.read_note(asm.SOURCE/"x3-shared-01ed81.json")
        starts = {op.bus for block in note["blocks"] if asm.address(block["at"]) < 0x020000
                  for op in asm.walk(self.image, asm.address(block["at"]), block["count"],
                                     block["m"], block["x"], block["notes"])}
        self.assertEqual(len(starts), 334)
        # Byte matches are candidates, including false positives in operands.
        # Check both low and high bank mirrors. No indirect target is inferred.
        external = []
        for opcode in (0x22, 0x5C, 0x20, 0x4C):
            long = opcode in (0x22, 0x5C)
            data = self.image if long else self.image[0x8000:0x10000]
            prefix = bytes([opcode])
            at = data.find(prefix)
            while at != -1:
                offset = at if long else at + 0x8000
                if not 0xED81 <= offset < 0xF0C5:
                    value = int.from_bytes(data[at+1:at+(4 if long else 3)], "little")
                    target = (value & 0x7FFFFF) if long else (value | 0x010000)
                    if target in starts:
                        external.append((offset, target))
                at = data.find(prefix, at+1)
        self.assertEqual(external, [(0x82BB, 0x01F080)])
        # The apparent JSR starts at the immediate operand of SEP.
        sep = asm.decode(self.image, 0x0182BA, 16, 8)
        back = asm.decode(self.image, sep.bus + len(sep.raw), 8, 8)
        self.assertEqual((sep.mnemonic, sep.operand, back.mnemonic, back.operand),
                         ("SEP", "#$20", "BRA", "$01:82AE"))

    @unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "X2 USA image required")
    def test_the_second_inventory_read_reaches_request_37_only_in_x2(self):
        x2 = asm.load_game("X2")
        for game, image, entry, flag, base in (("X2", x2, 0x2AF1C4, 0x1FAF, 0x1FBB),
                                               ("X3", self.image, DIALOGUE, 0x1FB0, 0x1FBC)):
            for mask, old, x2_code, x3_code in ((0x808080, 0, 0x18, 0x18), (0x008080, 0, 0x17, 0x18),
                                                (0x808080, 0x20, 0x37, 0x17), (0x008080, 0x20, 0x17, 0x17)):
                with self.subTest(game=game, mask=mask, old=old):
                    p = Probe(image, db=6, d=SLOT)
                    p.put(SLOT, 1)
                    p.put(SLOT+10, 0x41)
                    p.put(0x09FF, 16)
                    p.put(flag, old)
                    p.put(0x1FD6, mask, 3)
                    for i in range(8):
                        p.put(base+2*i, 0x40)
                    self.advance(p, entry)
                    self.advance(p, entry)
                    self.assertEqual(p.byte(8), x2_code if game == "X2" else x3_code)
                    self.assertEqual(0x2AF235 in p.trace, game == "X2" and x2_code == 0x37)
                    self.assertNotIn(0x01EDF2, p.trace)

    def test_dialogue_request_depends_on_flags_retained_across_rts(self):
        for hp, flags, old, complete, request in (
                (16, 0, 0xC1, False, 0x18), (16, 0x80, 0x41, True, 0x18),
                (16, 0, 0x61, False, 0x13), (16, 0, 0x61, True, 0x17),
                (16, 0x10, 0x41, False, 0x13), (16, 0x90, 0x41, True, 0x17),
                (0, 0, 0x41, False, 0x13), (0x80, 0, 0x41, True, 0x17)):
            with self.subTest(hp=hp, flags=flags, old=old, complete=complete):
                p = self.slot(selector=0x41)
                p.put(0x09FF, hp)
                p.put(0x0A7D, flags)
                p.put(0x1FB0, old)
                p.put(0x1FD6, 0x808080, 3)
                for i in range(8):
                    p.put(0x1FBC+2*i, 0x40 if i != 4 or complete else 0x80)
                self.assertEqual(self.advance(p, DIALOGUE), 0)
                self.assertEqual(p.byte(SLOT+0x16), 0x9F)
                self.assertEqual(self.advance(p, DIALOGUE), 2)
                self.assertEqual(p.byte(0x1FB0), 0x20 if request == 0x18 else old)
                self.assertEqual(p.byte(0x0A7B), 0x9E if hp & 0x7F and not flags & 0x10 else 0)
                self.assertEqual([p.byte(i) for i in range(0, 9, 2)], [0x7F, 0xC4, 0x80, 0x1C, request])
                self.assertEqual(0x00A493 in p.trace, request != 0x18)
                self.assertEqual(p.trace.count(0x01F084), 2 if request == 0x17 else 1)
                self.assertIn(0x02FCC8, p.trace)
                self.assertNotIn(0x01EDF2, p.trace)

    def test_dialogue_wait_inhibit_resume_and_release(self):
        p = self.slot(selector=0x41)
        p.put(0x09DA, 2)
        self.advance(p, DIALOGUE)
        self.assertEqual(self.advance(p, DIALOGUE), 0)
        self.assertNotIn(0x04D1CA, p.trace)
        p.put(0x09DA, 0)
        for status, mode, inhibit, expected in ((0, 0, 0, 2), (0x80, 1, 0, 2), (0x80, 2, 0, 4),
                                                 (0x80, 2, 1, 4), (0x80, 0, 0, 2), (0, 0, 0, 6), (0, 0, 1, 6)):
            p.put(0x1F3F, status)
            p.put(0x1F50, mode)
            p.put(0x1F51, inhibit)
            self.assertEqual(self.advance(p, DIALOGUE), expected)
            self.assertEqual(0x01EDAE in p.trace, not inhibit)
            self.assertIn(0x01EDB2, p.trace)
        self.assertEqual(p.byte(0x0A7B), 0xB4)
        p.put(SLOT+1, 4)
        self.advance(p, DIALOGUE)
        self.assertEqual(p.word(SLOT), 0)

    def test_camera_signal_uses_the_sign_independently_of_word_wrap(self):
        for status in (0, 0x7F, 0x80, 0xFF):
            p = self.slot(selector=0x19)
            p.put(0x1F36, 0x49)
            p.put(0x1F3F, status)
            p.put(0x1E5F, 0xFFFFB0, 3)
            for before in (0xFFFF, 0, 1):
                self.advance(p, CAMERA)
                self.assertEqual((p.word(0x1E7C), p.word(0x1E60)), (before, (before+1) & 0xFFFF))
                self.assertEqual((p.byte(0x1E5F), p.byte(SLOT+1)), (0xB0, 1))
                self.assertEqual(p.byte(0x1F36), 0x49 if status & 0x80 else 0x80)


    def test_color_ramp_240_visit_burst_and_the_extra_link(self):
        for offset in range(4):
            p = self.slot()
            p.put(0xCB, 0x1F1F1F, 3)
            grants = []
            for t in range(306):
                p.put(0x09CC, t+offset)
                action = self.advance(p)
                expected = 0 if not t else 2 if t == 1 else 4 if t < 33 else 6 if t < 273 else 8 if t < 304 else 10
                self.assertEqual(action, expected)
                color = 31-min(31, max(0, t-2)) + min(31, max(0, t-273))
                self.assertEqual([p.byte(i) for i in range(0xCB, 0xCE)], [color]*3)
                self.assertEqual(p.byte(SLOT+0x1F), 2 if t == 1 else 0)
                self.assertEqual(p.byte(SLOT+16), min(240, max(0, 273-t)) if t >= 2 else 0)
                self.assertEqual((p.word(SLOT+8) << 8) + p.byte(SLOT+7), 180*256-64*max(0, t-1))
                self.assertEqual(p.byte(0x1F36), 0x80 if t >= 304 else 0)
                if t == 273:
                    self.assertEqual(p.word(0xC9), 0x3F00)
                # Model a caller that immediately retires all new children.
                # Only the status word is cleared. The ordinary requests do
                # not replace the previous link when they reuse the slot.
                for slot in (NEXT, NEXT+32):
                    if p.word(slot):
                        self.assertEqual((p.word(slot), p.byte(slot+10)), (1, 0x43))
                        subtype = p.byte(slot+11)
                        if subtype == 1:
                            self.assertEqual((p.word(slot+12), p.byte(slot+0x12)), (SLOT, 0))
                        grants.append((t, subtype))
                        p.put(slot, 0, 2)
            expected = []
            for t in range(34, 274):
                if t == 210:
                    expected.append((t, 1))
                if not (t+offset) & 3:
                    expected.append((t, 2 if 273-t >= 120 else 3))
            self.assertEqual(grants, expected)
            self.assertEqual(Counter(k for _, k in grants), {1: 1, 2: 30, 3: 30})
            self.assertEqual(p.word(NEXT+12), SLOT)

    def test_capacity_clock_collision_and_sign_of_the_subtraction(self):
        for occupied in (37, 38, 39):
            p = self.slot()
            p.put(SLOT+1, 2)
            p.put(SLOT+2, 6)
            p.put(SLOT+16, 64)
            for i in range(occupied):
                p.put(NEXT+32*i, 0x200, 2)  # Empty low byte, nonzero entire word.
            self.assertEqual(self.advance(p), 6)
            self.assertLess(p.trace.index(0x01F0A6), p.trace.index(0x01F085))
            self.assertEqual(p.trace.count(0x02D859), 2)
            self.assertEqual(p.byte(SLOT+16), 63)
            self.assertEqual(0x01F0AC in p.trace, occupied < 39)
            self.assertEqual(0x01F08B in p.trace, occupied == 37)
            children = [p.word(NEXT+32*i+10) for i in range(occupied, 39)]
            self.assertEqual(children, [0x143, 0x343][:39-occupied])
        # Above 239 is a supplied value outside the ordinary countdown.
        for timer in (0, 1, 119, 120, 121, 239, 247, 248, 255):
            p = self.slot()
            p.put(SLOT+16, timer)
            self.advance(p, 0x01F085)
            self.assertEqual(p.byte(NEXT+11), 2 if 120 <= timer <= 247 else 3)

    def test_hidden_wait_and_masked_byte_decrement(self):
        p = self.slot()
        self.advance(p)
        self.advance(p)
        p.put(0xCB, 0x21001E, 3)
        for _ in range(3):
            self.assertEqual(self.advance(p), 2)
            self.assertNotIn(0x01EE87, p.trace)
            self.assertEqual(p.word(SLOT+8), 180)
        p.put(0xCB, 0xFF)
        self.assertEqual(self.advance(p), 4)
        self.assertEqual(self.advance(p), 6)
        self.assertEqual([p.byte(i) for i in range(0xCB, 0xCE)], [0xFE, 0xFF, 0x20])
        self.assertEqual(p.byte(SLOT+16), 240)

    def test_link_copies_an_inactive_owner_then_retires_on_a_later_marker(self):
        p = self.slot(1)
        p.put(SLOT+12, NEXT, 2)
        p.put(SLOT+4, 0x70)
        p.put(SLOT+7, 0x39)
        starts = []
        for t in range(61):
            p.put(NEXT+5, 99+t, 2)
            p.put(NEXT+8, 77+t, 2)
            self.advance(p)
            if 0x01EF53 in p.trace:
                starts.append(t)
            if 1 <= t < 60:
                self.assertEqual((p.word(SLOT+5), p.word(SLOT+8)), (99+t, 77+t))
                self.assertEqual((p.byte(SLOT+4), p.byte(SLOT+7)), (0x70, 0x39))
            if t in (57, 58, 59):
                self.assertEqual((p.byte(SLOT+1), p.byte(SLOT+2)), {57: (2, 0), 58: (2, 1), 59: (4, 1)}[t])
        self.assertEqual(starts, [58])
        self.assertEqual((p.word(SLOT), p.byte(SLOT+2)), (0, 0))

    def test_rising_roles_observe_visibility_before_the_last_step(self):
        for role, speed, invisible in ((2, 4, 66), (3, 6, 44)):
            p = self.slot(role)
            self.advance(p)
            self.assertEqual(p.byte(SLOT+0x16), 0x9D)
            self.advance(p)
            self.assertEqual(p.trace.count(0x04BE35), 2)
            self.assertEqual((p.word(0x09D6), p.word(SLOT+5), p.word(SLOT+8)), (0xCDE3, 227, 224))
            self.assertEqual(p.word(SLOT+0x1C), speed*256)
            for t in range(2, invisible+2):
                self.advance(p)
                self.assertEqual(p.word(SLOT+8), (224-speed*(t-1)) & 0xFFFF)
                self.assertEqual(p.byte(SLOT+1), 2 if t <= invisible else 4)
                self.assertEqual(bool(p.byte(SLOT+14)), t < invisible)
                self.assertNotIn(0x04BE35, p.trace)
            self.assertEqual(p.word(SLOT+8), 0xFFD8)
            self.advance(p)
            self.assertEqual(p.word(SLOT), 0)

    def test_inventory_departure_and_word_only_link_copy(self):
        for packed, extra, release in ((0, 1, False), (1, 1, False), (0x10, 1, False),
                                        (0x11, 0, False), (0x11, 1, True), (0xFF, 0x80, True)):
            p = self.slot(selector=0x44)
            p.put(0x1FD1, packed)
            p.put(0x1FD4, extra)
            p.put(0x09DD, 0x0F00, 2)
            p.put(SLOT+5, 0x1000, 2)
            self.advance(p, DEPART)
            self.assertEqual(p.word(SLOT), 0 if release else 0x0201)
        for full in (False, True):
            p = self.slot(selector=0x44)
            p.put(SLOT+5, 4096, 2)
            p.put(0x09DD, 3840, 2)
            p.put(NEXT+4, 0xC1)
            p.put(NEXT+7, 0xD1)
            if full:
                for i in range(39):
                    p.put(NEXT+32*i, 1)
            self.assertEqual(self.advance(p, DEPART), 0)
            self.assertNotIn(0x02D859, p.trace)
            self.assertEqual(self.advance(p, DEPART), 0)
            p.put(0x09DD, 3839, 2)
            self.assertEqual(self.advance(p, DEPART), 2)
            self.assertEqual((p.word(SLOT+0x1A), p.word(SLOT+5)), (0xFC00, 4096))
            self.assertEqual(0x04D8C4 in p.trace, not full)
            if not full:
                self.assertEqual((p.word(NEXT+10), p.word(NEXT+12)), (0x0144, SLOT))
                self.assertEqual((p.word(NEXT+5), p.word(NEXT+8)), (4096, 180))
                self.assertEqual((p.byte(NEXT+4), p.byte(NEXT+7)), (0xC1, 0xD1))
            self.advance(p, DEPART)
            self.assertEqual(p.word(SLOT+5), 4092)
            p.put(SLOT+5, 4, 2)
            self.advance(p, DEPART)
            self.assertEqual((p.word(SLOT+5), p.byte(SLOT+1)), (0, 2))
            self.advance(p, DEPART)
            self.assertEqual((p.word(SLOT+5), p.byte(SLOT+1)), (65532, 4))
            self.advance(p, DEPART)
            self.assertEqual(p.word(SLOT), 0)
        p = self.slot(1, 0x44)
        p.put(SLOT+12, NEXT, 2)
        for x, y in ((98, 76), (99, 77)):
            p.put(NEXT+5, x, 2)
            p.put(NEXT+8, y, 2)
            self.assertEqual(self.advance(p, DEPART), 4)
            self.assertEqual((p.word(SLOT+5), p.word(SLOT+8)), (x, y))


if __name__ == "__main__":
    unittest.main()
