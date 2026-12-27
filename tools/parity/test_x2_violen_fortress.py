"""X2 USA stage 09. Compare the body and attachment at every dispatch.

Static checkpoint geometry, the real event, the original object and particle
dispatchers and a stationary target. The controller test in X2ViolenTests.cs
generates the same 22 integer fields without reading this input.
"""
from copy import deepcopy
import hashlib
import os
from pathlib import Path
import struct
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
from native_cx4_preview import SquareRoot
from test_x2_boss_victory import clear_queues
from test_x2_bank29_weapon import RecallMath
from test_x2_bank29_violen import room, tick


def sample(body, flail, seed, trace):
    def q8(actor, i):
        return int.from_bytes(actor[i:i + 3], "little", signed=True)

    def word(actor, i):
        return int.from_bytes(actor[i:i + 2], "little", signed=True)

    fighting = body[1] == 2
    return (body[2] if fighting else 0, body[3] if fighting else 0,
            q8(body, 4), q8(body, 7), word(body, 26), word(body, 28), body[39] & 127, body[23] & 127,
            flail[2], flail[3], q8(flail, 4), q8(flail, 7), word(flail, 26), word(flail, 28),
            flail[23] & 127, seed, flail[51], flail[57], (flail[58] ^ 128) - 128, flail[59],
            body[51], trace.count(0x29AD11))


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Requires the local X2 USA image")
class ViolenFortress(unittest.TestCase):
    def test_projectile_pool_both_headings_until_retirement(self):
        p, _, _ = room(load_game("X2"), 9)
        p.run(0xCE41, limit=1400)
        p.put(0x7F5E, 0)
        p.put(0xC3, 0x81)
        h = hashlib.sha256()
        s = 0x1318
        for right in (False, True):
            for variant in range(15):
                q = deepcopy(p)
                for off, value, size in ((0, 1, 1), (10, 0x28, 1), (11, variant, 1),
                                         (52, 64 if right else 0, 1), (5, 2688, 2), (8, 112, 2),
                                         (4, 169, 1), (7, 200, 1)):
                    q.put(s + off, value, size)

                def coord(offset):
                    return (q.word(s + offset + 1) << 8) + q.byte(s + offset)

                def speed(offset):
                    return (q.word(s + offset) ^ 32768) - 32768

                for t in range(80):
                    clear_queues(q)
                    q.run(0xD15A, limit=7000)
                    if not q.byte(s):
                        break
                    h.update(struct.pack("<6i", coord(4), coord(7), speed(26), speed(28),
                                         q.byte(s + 23) & 127, int(bool(q.byte(s + 14)))))
                else:
                    self.fail((right, variant, "shot did not retire"))
                h.update(struct.pack("<i", t))
        self.assertEqual("78E23AE8161063C9739290F7270D244B512C96AD7843FC4D2A52136B8AF7FA1C",
                         h.hexdigest().upper())

    def test_attached_linear_arc_drop_and_volley(self):
        image = load_game("X2")
        for seed, x, visits, expected in (
            (0x634B, 2624, 1450, "D155A22379A5743F77A9848A67B7C30A6823AD70E645F31F95792DAE5CCAD4DD"),
            (1, 2624, 340, "47880A33036AE34D4132C1562E1E26167C645EA96DC5DBCED659148A9BAD2EAC"),
            (8, 2797, 376, "983A1C412D05B82B4AE4EB5B78D09023990FF058C0905CA6F38FC302475B8FC7"),
        ):
            with self.subTest(seed=seed):
                p, body, weapon = room(image, 9)
                p.run(0xCE41, limit=1400)
                p.put(0x7F5E, 0)
                p.put(0xC3, 0x81)
                p.d = body
                p.put(0x09D6, seed, 2)
                p.put(0x09DD, x, 2)
                h = hashlib.sha256()

                def slot(d):
                    return bytes(p.byte(d + i) for i in range(64))

                with RecallMath(image, SquareRoot()).attach(p):
                    for t in range(1, visits + 1):
                        trace = tick(p, t)
                        row = sample(slot(body), slot(weapon), p.word(0x09D6), trace)
                        h.update(struct.pack("<22i", *row))
                self.assertEqual(expected, h.hexdigest().upper())
