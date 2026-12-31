"""B450. X3 USA Zero after the Intro handoff and with an injected weapon inventory."""
import os
import unittest

import annotated_routines as asm
from test_x3_character_swap import MENU, PLAYER, page_visit, prepared_page
from test_x3_intro_identity import PAUSES, handoff_start, intro_passes
from test_x3_player_actions import player, visit


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires X3 USA")
class ZeroEquipment(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X3")

    def test_the_intro_handoff_admits_start_but_disables_the_partner_page(self):
        p = handoff_start(self.image)
        intro_passes(p, PAUSES)
        self.assertEqual(tuple(p.byte(a) for a in (0x1FAE, 0x0A8E, 0x1F4F, 0x0A56, 0x09FF, 0x0A0B)),
                         (0, 2, 0, 0, 28, 0))
        self.assertTrue(p.byte(0x1FFF) & 2)
        self.assertFalse(any(p.byte(0x1FBC + 2 * i) & 64 for i in range(9)))
        p.put(0x0A13, 16)
        p.run(0x00A2FA, stop=(0x00A348,))
        self.assertIn(0x00A370, p.trace)
        self.assertEqual(p.byte(0x09D3), 2)
        p.run(0x00CBB2, stop=(0x00CBFD,))
        self.assertEqual((p.byte(0x1F11), p.y), (4, 0x96))

    def test_ordinary_and_injected_inventories_on_the_equipment_page(self):
        for active in (0, 2):
            for owned in (False, True):
                p = prepared_page(self.image, active, page=0, press=4)
                p.put(0x1F11, 4)
                p.put(0x0A0B, 0)
                p.put(0x1FD1, 15)
                if owned:
                    for i in range(8):
                        p.put(0x1FBC + i * 2, 0x5C)
                page_visit(p)
                self.assertEqual([p.byte(a + 1) for a in range(0x1818, 0x1878, 32)],
                                 [0, 0, 0] if active else [1, 1, 1])
                self.assertEqual(tuple(p.byte(0x1878 + i) for i in (5, 8, 11, 17, 22, 23)),
                                 (208, 49, 5 if active else 1, 0x22, 0x4A if active else 0x18, 128))
                # Injecting X's inventory lets the original cursor move. On
                # return $00:D632 suppresses that offset for either Zero flag.
                self.assertEqual(p.byte(MENU + 10), 2 if owned else 0)
                if owned:
                    self.assertEqual(0x04B6E5 in p.trace, bool(active))
                    row = bytes(p.byte(0x420 + i) for i in range(32))
                    self.assertEqual(row == asm.read(self.image, 0x0CB580, 32), bool(active))
                p.d = MENU
                p.run(0x00D632, stop=(0x00D64B, 0x00D651))
                self.assertEqual(p.byte(MENU + 10), 2 if owned and not active else 0)
                self.assertEqual(p.pc, 0x00D651 if owned and not active else 0x00D64B)

    def test_reserve_activation_checks_the_active_pilot(self):
        for active in (0, 2):
            p = prepared_page(self.image, active, page=2, press=64)
            p.put(0x1F11, 4)
            p.put(0x0A0B, 0)
            p.put(MENU + 10, 22)
            p.put(0x1FB7, 0x8E)
            page_visit(p)
            self.assertIn(0x00C8A3, p.trace)
            self.assertEqual(0x00C8B2 in p.trace, not active)
            self.assertEqual(p.byte(MENU + 0x34), 0 if active else 2)

    def test_lr_selection_and_fire_at_the_same_time(self):
        for active in (0, 2):
            for key, selection, shot in ((0, 0, 0), (16, 2, 7), (32, 16, 14), (48, 0, 0)):
                p = player(self.image, stage=0)
                for i in range(8):
                    p.put(0x1FBC + i * 2, 0x5C)
                p.put(PLAYER + 0x67, 3)
                p.put(0x0A8E, active)
                p.put(0x1FFF, active)
                visit(p, 4)
                for a in (0x0A12, 0x0A0E):
                    p.put(a, key | 0x4000, 2)
                visit(p, 4)
                self.assertIn(0x04AFC6, p.trace)
                self.assertEqual(0x04AFCA in p.trace, not active)
                self.assertEqual(p.byte(0x0A0B), 0 if active else selection)
                self.assertEqual((p.byte(0x10D8), p.byte(0x10E2), p.byte(0x10E3)),
                                 (1, 0 if active else shot, active))
                amounts = [p.byte(0x1FBC + i * 2) & 31 for i in range(8)]
                self.assertEqual(amounts, [27 if not active and selection == 2 * i else 28 for i in range(1, 9)])
