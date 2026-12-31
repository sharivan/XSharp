"""B436. The X1 player is trapped between the base and actual stage 11 terrain."""
from copy import deepcopy
import os
import unittest

import annotated_routines as asm
from native_x1_drex_planes import B, _stage
from test_x1_fortress_victory import _scan
from test_x1_player_stagger import P, player_probe, _one


def join(p, screen_x, armor):
    """Admit the standing player once. Keep the ordinary terrain and action passes thereafter."""
    q = player_probe(p.image)
    for address in range(P, P + 0x90):
        p.put(address, q.byte(address))
    x, y = 4352 + screen_x, 512 + 159
    p.put(P, 1)
    for off, value in ((5, x), (8, y), (0x22, x), (0x24, y)):
        p.put(P + off, value, 2)
    for off, value in ((0x2B, 4), (0x69, 64 if screen_x < 128 else 0), (0x2F, 0), (0x27, 32)):
        p.put(P + off, value)
    for i, mask in enumerate(asm.read(p.image, 0x86EE20, 6)):
        p.put(0x7EFFC0 + i, mask)
    p.put(0x1F99, armor)


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "Requires X1 USA")
class DRexPin(unittest.TestCase):
    def test_prior_contact_starts_recoil_only_after_the_wall_catches_the_push(self):
        scene, _ = _stage(asm.load_game("X1"))
        t = 0
        for start, edge, limit, contact, hit, body in ((246, 30, 23, 0x81, 466, 64),
                                                       (461, 226, 232, 0xC2, 626, 190)):
            while t < start:
                _scan(scene, t)
                t += 1
            for armor, hp in ((0, 26), (4, 29)):
                with self.subTest(side=edge, armor=armor):
                    p = deepcopy(scene)
                    join(p, edge, armor)
                    recoil = (159, 159, 158, 157, 157, 157, 157, 158, 159) if armor else (
                        159, 159, 157, 155, 154, 153, 152, 152, 152, 152, 152, 152, 153, 154, 155, 157, 159)
                    for visit in range(start, hit + 52):
                        _one(p, visit)
                        x = p.word(P + 5) - 4352
                        self.assertLessEqual(23, x)
                        self.assertLessEqual(x, 232)
                        self.assertEqual(p.byte(0xBCF) & 127, 32 if visit < hit else hp)
                        self.assertEqual(0x849F2A in p.trace, visit == hit)
                        if hit <= visit < hit + len(recoil):
                            self.assertEqual(p.word(P + 8) - 512, recoil[visit - hit])
                        if hit - 1 <= visit <= hit + 5:
                            self.assertEqual((x, p.byte(0xBD4)), (limit, contact))
                        if visit == hit:
                            self.assertEqual((p.word(B + 5) - 4352, p.byte(0xC06) & 3), (body, 3))
                            self.assertEqual((p.byte(0xBCE), p.byte(0xBAA)), (6, 14))
                            self.assertIn(0x88C3A1, p.trace)
                            self.assertLess(p.trace.index(0x88C3A1), p.trace.index(0x819D5D))
                        if visit == hit + 1:
                            self.assertNotEqual(p.byte(0xC32), 0)
