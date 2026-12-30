"""X3 USA Buffalo turbine, enemy lift before the final player terrain pass."""
import os
import unittest

import annotated_routines as asm
from test_x3_bank01_pickups import foreground
from test_x3_camera_follow import EFFECTIVE, PARAMETERS, REQUEST, SCROLL, STANDARD, put
from test_x3_player_actions import D, available, player


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires the X3 USA image")
class BuffaloTurbineTests(unittest.TestCase):
    def test_lift_resolves_the_head_before_the_upper_camera_guard(self):
        image = asm.load_game("X3")
        p = player(image, 8, x=4408, y=575, stage=2, base=foreground(image, 2, 2))
        put(p, SCROLL, (4280, 512))
        put(p, PARAMETERS, STANDARD)
        for pair in (REQUEST, EFFECTIVE):
            put(p, pair, (3840, 5120, 512, 768))
        slot = 0x0D18
        p.put(slot, 1)
        p.put(slot + 10, 0x24)
        p.put(slot + 5, 4096, 2)
        p.put(slot + 8, 864, 2)
        turns = []
        for tick in range(36):
            available(p)
            p.put(0x09CB, tick)
            p.run(0x00D957, limit=40000)
            if tick:
                self.assertLess(p.trace.index(0x07E2FE), p.trace.index(0x04B58A))
                self.assertTrue(p.byte(D + 60) & 1)
            turns.append((p.word(D + 8), p.byte(D + 7), -p.word(D + 28) & 0xFFFF,
                          p.byte(D + 43) & 8, 0x04C48B in p.trace))
        self.assertEqual(turns[10:13], [(531, 128, 704, 0, False),
                                         (530, 128, 768, 8, True),
                                         (530, 192, 832, 8, True)])
        self.assertTrue(all(y == 530 for y, *_ in turns[11:]))
        self.assertEqual(turns[35], (530, 192, 1472, 8, True))
