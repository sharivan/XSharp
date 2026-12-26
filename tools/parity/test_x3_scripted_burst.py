"""X3 USA. Supply three pending requests without inventing stage callers.

Run the real request setters, player dispatch and weapon sweep. A byte search
only excludes literal long calls to those addresses, not computed targets or
other producers of the same action.
"""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
from native_probe import C, N, V, Z, Probe
from test_x3_player_requests import PLAYER, scene, waiting


BUSTER, GROUND, AIR = 0x04D2E1, 0x04D2EC, 0x04D2FA
COMMANDS = ((BUSTER, 0xC0), (GROUND, 0xDC), (AIR, 0xDE))
SLOTS = range(0x10D8, 0x1318, 64)


def post(image, setter):
    """Standing X on stage 00 foreground. No stage event, stock, or Shot edge."""
    p = waiting(image, 0, 6976, 687, 6912, 512)
    p.run(setter)
    return p


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires the X3 USA image")
class X3ScriptedBurstTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X3")

    def test_absolute_setters_replace_pending_and_take_zero_from_old_bit_7(self):
        for entry, value in COMMANDS:
            for options in (0, 127, 128, 255):
                for flags in (0, C | V | Z):
                    p = Probe(self.image, d=0x0D18, db=6, a=0x53D6, x=17, y=33, p=flags)
                    p.put(0x0A7B, 0x1A9E, 2)
                    p.put(0x0A7D, 0x0400 | options, 2)
                    p.put(0x0A08, 0x0708, 2)
                    p.run(entry)
                    self.assertEqual((0x1A00 | value, 0x0400 | (options & 127),
                                      0x0708 if entry == BUSTER else 0x0780),
                                     tuple(p.word(a) for a in (0x0A7B, 0x0A7D, 0x0A08)))
                    self.assertEqual((0x5380, 17, 33, 0x0D18, 6, 8, 8), (p.a, p.x, p.y, p.d, p.db, p.m, p.ix))
                    self.assertEqual((flags & (C | V)) | N | (0 if options & 128 else Z), p.p & (C | N | V | Z))
                    self.assertEqual([(0x060A7B, value), (0x060A7D, options & 127)]
                                     + ([] if entry == BUSTER else [(0x060A08, 128)]), p.writes)

    def test_x3_no_literal_long_call_to_these_three_addresses(self):
        for entry, _ in COMMANDS:
            for bank in (4, 0x84):
                for opcode in (0x22, 0x5C):
                    signature = bytes((opcode, entry & 255, entry >> 8 & 255, bank))
                    self.assertEqual(0, self.image.count(signature))

    @unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1") and os.environ.get("XSHARP_TEST_ROM_X2"),
                         "Requires X1 and X2 USA images")
    def test_identical_x2_setters_have_distinct_live_references(self):
        x1, x2 = asm.load_game("X1"), asm.load_game("X2")
        setters = asm.read(self.image, BUSTER, 39)
        self.assertEqual(asm.read(x2, 0x08DD43, 39), setters)
        self.assertEqual((0, 1, 1), tuple(r.count(setters) for r in (x1, x2, self.image)))
        for site, target in ((0x01CBBB, 0x08DD43), (0x02B06D, 0x08DD4E), (0x02B078, 0x08DD5C)):
            self.assertEqual(bytes([0x22]) + target.to_bytes(3, "little"), asm.read(x2, site, 4))
        # X3 clears the extra stock byte after the shared initialization.
        self.assertEqual(asm.read(x2, 0x08B3C1, 18), asm.read(self.image, 0x04A02C, 18))
        self.assertEqual(bytes((0x64, 0xB7)), asm.read(self.image, 0x04A03E, 2))
        self.assertEqual(asm.read(x2, 0x08B3D3, 7), asm.read(self.image, 0x04A040, 7))
        # Shared delay and expiration through LDA #$1E. The actions differ
        # in their rooms, weapon pools and subsequent calls.
        self.assertEqual(asm.read(x2, 0x08B414, 25), asm.read(self.image, 0x04A074, 25))

    def test_action_40_initialization_selects_default_weapon_before_palette_and_reset(self):
        for character, family, data in ((0, 0, 0xCE45), (2, 0x4A, 0xD6A8)):
            p = Probe(self.image, d=PLAYER, db=6)
            p.put(PLAYER + 2, 0x40, 2)
            p.put(PLAYER + 0xB6, character)
            fields = (0x33, 0x35, 0x58, 0x59, 0x5A, 0x5B, 0x8E, 0x8F, 0xB7)
            for i in (*fields, 0x57, 0x67, 0x6F, 0x8B):
                p.put(PLAYER + i, 0x12)
            for address in (0x1F23, 0x1F45, 0x1F4F):
                p.put(address, 0xAF)
            for slot in SLOTS:
                for i in (0, 2, 4, 14):
                    p.put(slot + i, 0xCD76, 2)
            p.run(0x04823F, stop=(0x048244,), limit=6000)
            self.assertEqual((0x048244, PLAYER, 6, 8, 8), (p.pc, p.d, p.db, p.m, p.ix))
            order = [0x04A021, 0x04A02C, 0x04A030, 0x01802B, 0x01804A, 0x04B6D6, 0x01805B,
                     0x04D4C9, 0x04A062, 0x04A63C, 0x04B8F4, 0x04B967]
            self.assertEqual(order, [pc for pc in p.trace if pc in order])
            self.assertEqual([0] * len(fields), [p.byte(PLAYER + i) for i in fields])
            self.assertEqual((0x0240, 0x12, 3, 0x12, 10, 0x50, family, data),
                             (p.word(PLAYER + 2), p.byte(PLAYER + 0x57), p.byte(PLAYER + 0x67),
                              p.byte(PLAYER + 0x6F), p.byte(PLAYER + 0x8B), p.byte(PLAYER + 0xAD),
                              p.byte(PLAYER + 0x16), p.word(PLAYER + 0x31)))
            self.assertEqual([(0x1F23, 4), (0x1F45, 0), (0x1F45, 10), (0x1F4F, 10)],
                             [(a & 65535, v) for a, v in p.writes if a & 65535 in (0x1F23, 0x1F45, 0x1F4F)])
            self.assertEqual([3, 3], [v for a, v in p.writes if a & 65535 == PLAYER + 0x67])
            for slot in SLOTS:
                self.assertEqual((0, 0, 0xCD76, 0), tuple(p.word(slot + i) for i in (0, 2, 4, 14)))

    def test_199_attempts_with_no_shot_edge_do_not_mean_199_live_projectiles(self):
        p = post(self.image, BUSTER)
        self.assertEqual((0x041E, 0xC0, 0), (p.word(0x09DA), p.byte(0x0A7B), p.byte(0x0A08)))
        admitted = []
        for t in range(212):
            scene(p)
            self.assertEqual((0, 0, 0), (p.word(0xA8), p.word(0x0A0E), p.byte(0x0A7B)))
            action = 0x0240 if t < 10 else 0x0440 if t < 210 else 0x001E if t == 210 else 0x041E
            self.assertEqual(action, p.word(0x09DA), t)
            self.assertEqual(10 - t if t < 10 else max(0, 210 - t), p.byte(PLAYER + 0x8B), t)
            self.assertEqual((10, 10) if t < 210 else (0, 0), (p.byte(0x1F45), p.byte(0x1F4F)))
            self.assertEqual(int(11 <= t < 210), p.trace.count(0x04A407), t)
            self.assertEqual(int(11 <= t < 210), p.trace.count(0x04A617), t)
            live = sum(bool(p.byte(a)) for a in SLOTS)
            self.assertEqual(live, p.byte(PLAYER + 0x35))
            self.assertLessEqual(live, 3)
            if 0x04A450 in p.trace:
                admitted.append(t)
                self.assertLess(p.trace.index(0x04A450), p.trace.index(0x00DB9F))
            if t == 0:
                self.assertLess(p.trace.index(0x04823A), p.trace.index(0x04A02C))
            if t == 11:
                self.assertEqual((0x201, 6962, 683, 0), tuple(p.word(0x10D8 + i) for i in (0, 5, 8, 10)))
            if t == 26:
                self.assertEqual((2, 0), (live, p.trace.count(0x04A44A)))
            if t == 210:
                self.assertEqual((3, 4), (live, p.byte(0x1F23)))
        self.assertEqual([base + i for base in range(11, 204, 16) for i in range(3)], admitted)

    def test_failed_allocation_consumes_the_countdown_and_empty_last_pass_has_no_attempt(self):
        # Start a shortened countdown after the original initialization and delay.
        for unlock in (13, 14):
            p = post(self.image, BUSTER)
            for _ in range(11):
                scene(p)
            p.put(PLAYER + 0x8B, 4)
            for slot in SLOTS:
                p.put(slot + 1, 1)  # Header word $0100 blocks allocation but the actor sweep skips it.
            for t in range(11, 15):
                if t == unlock:
                    p.put(0x10D9, 0)
                scene(p)
                success = int(unlock == 13 and t >= 13)
                self.assertEqual((14 - t, int(t < 14), int(t == 13 and unlock == 13), success),
                                 (p.byte(PLAYER + 0x8B), p.trace.count(0x04A44A),
                                  p.trace.count(0x04A450), p.byte(PLAYER + 0x35)))
                if t == 11:
                    self.assertIn(0x04A61F, p.trace)
                if t == 14:
                    self.assertEqual((0x001E, 0, 0), (p.word(0x09DA), p.byte(0x1F45), p.byte(0x1F4F)))

    def test_adjacent_requests_select_saber_entries_with_zero_stock_and_equipment(self):
        for setter, consumer, first, marker, finish in (
                (GROUND, 0x0494EA, 0x025C, 6, 52), (AIR, 0x049B2F, 0x025E, 8, 54)):
            p = post(self.image, setter)
            self.assertEqual((0, 0, 128), (p.byte(0x1FB2), p.byte(PLAYER + 0xB7), p.byte(0x0A08)))
            for t in range(finish + 1):
                scene(p)
                self.assertEqual(0, p.word(0xA8))
                self.assertEqual(128, p.byte(0x0A08))
                if t == 0:
                    self.assertEqual((first, 0x33, 0, 0),
                                     (p.word(0x09DA), p.byte(0x09EE), p.byte(0x0A7B), p.byte(PLAYER + 0xB7)))
                    self.assertLess(p.trace.index(0x04823A), p.trace.index(consumer))
                    self.assertNotIn(0x04A881, p.trace)
                self.assertEqual(t == marker, 0x049CDC in p.trace)
                self.assertEqual(t == finish, p.byte(0x09DA) not in (0x5C, 0x5E))

    def test_current_action_can_defer_each_command_before_the_next_dispatch(self):
        for entry, value in COMMANDS:
            for current in (0x0C, 0x58, 0x1E):
                p = Probe(self.image, d=PLAYER, db=6)
                p.put(0x09DA, 0x0400 | current, 2)
                p.put(0x0A7D, 0x0681, 2)
                p.run(entry)
                p.run(0x048213, stop=(0x04823C,))
                self.assertEqual(0x04823C, p.pc)
                if current != 0x1E:
                    self.assertEqual((0x0400 | current, value), (p.word(0x09DA), p.byte(0x0A7B)))
                    p.put(0x09DA, 0x1E)
                    p.run(0x048213, stop=(0x04823C,))
                self.assertEqual((value & 127, 0, 0x0601), (p.word(0x09DA), p.byte(0x0A7B), p.word(0x0A7D)))
                self.assertIn(0x04B900, p.trace)
                self.assertNotIn(0x048238, p.trace)  # Cleared secondary override cannot replace phase zero.
