"""X1 $67 after the stun projectile's ready bit, without a live player dispatch."""
import hashlib
import os
from pathlib import Path
import struct
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
import test_x1_bank83_riders as riders


BODY = riders.ACTOR


def waiting(image, x, body_x=2864):
    p = riders.level(image, 9)
    riders.actor(p, BODY, 0x67, 2864 * 256, 1422 * 256)
    p.put(0x1F7D, 1)
    p.put(0x0C32, 1)
    for word, value in ((0x1E4D, 2688), (0x1E50, 1280), (0x1E56, 2688),
                        (0x0BAD, x), (0x0BB0, 1439)):
        p.put(word, value, 2)
    for tick in range(3):
        riders.visit(p, tick)
    p.put(BODY + 4, body_x * 256 + 101, 3)
    p.put(BODY + 7, 13)
    p.put(0x0BCF, 16)
    p.put(0x0C26, 128)
    riders.visit(p, 3)
    if p.word(BODY + 2) != 22 or 0x83EEC3 not in p.trace:
        raise AssertionError(("capture entry", p.word(BODY + 2), p.pc))
    return p


def follow(p, visits):
    digest = hashlib.sha256()
    for tick in range(1, visits + 1):
        riders.visit(p, 3 + tick)
        if p.pc != 0x80FBCE:
            raise AssertionError(("slot dispatch", tick, p.pc))
        pose = 48 if 0x84A061 in p.trace else 60 if 0x84A026 in p.trace else 0
        entry = (p.byte(BODY + 2), p.byte(BODY + 3), *riders.motion(p, BODY),
                 p.byte(BODY + 23) & 127, p.byte(BODY + 19), p.byte(BODY + 51),
                 p.byte(BODY + 18), p.byte(BODY + 48), p.byte(BODY + 52),
                 p.word(0x0BAD), p.word(0x0BB0), pose, 0x83EECE in p.trace, p.byte(0x1F40))
        digest.update(struct.pack("<BBIIhh6BHH3B", *entry))
        yield tick, entry, digest


CASES = (
    (2735, 2864, 62, "B56A19EFA1CF986CD07F8E297E7D20CDB309C63742A8DA55102FE17DD6074DE3"),
    (2735, 2863, 62, "47AEBBACE94CF22ADB2CF39CCE1CE4756FA03C405ADA194588F64BC46C564BE2"),
    (2736, 2864, 367, "10755A18C77E502D25EED0175A9EC0A67B1D8CCFCCD18AE1BEA4834DEB76CF3F"),
    (2816, 2864, 367, "887FF238BB9E72362CB386DFA7E03BEFF5BCAADC0916F4C5F4516101E6AC94CA"),
    (2831, 2864, 367, "EEFD743961E646286A77456640D1A601FF33F26459825AC548146E15D732867F"),
    (2832, 2864, 367, "4681BA2AD8458A42E44C7E6C2C9E120470F567404F0968E334FF1DE209C6D072"),
)


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "Set XSHARP_TEST_ROM_X1 for USA X1")
class FortressCarry(unittest.TestCase):
    def test_direct_return_or_transport_then_wait_for_the_partner(self):
        image = asm.load_game("X1")
        for player, body, limit, expected in CASES:
            with self.subTest(player=player, body=body):
                p = waiting(image, player, body)
                for tick, row, digest in follow(p, limit):
                    self.assertEqual(16 if tick == limit else 0, row[-1])
                self.assertEqual(expected, digest.hexdigest().upper())
                self.assertEqual(16, p.byte(BODY + 3))
                for signal in (0, 1):
                    p.put(0x1F42, signal)
                    riders.visit(p, limit + 4 + signal)
                    self.assertEqual(4 if signal else 2, p.byte(BODY + 1))


if __name__ == "__main__":
    unittest.main()
