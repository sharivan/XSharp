"""X2 USA Disk Boy hop in the Moth approach, with X and his airborne shot.

The CPU dispatches use their own placement data, terrain, camera and queues.
The earlier decision uses the observed decision band and one controlled seed.
"""
import os
from pathlib import Path
import unittest

from annotated_routines import load_game
from native_probe import M, X
from test_x2_airborne_search import PLAYER, launch, clocks, scan, empty_queues


BODY, SHIELD = 0xD98, 0xDD8
FIXTURE = Path(__file__).resolve().parents[2] / "XSharp.Tests/Fixtures/Armor/x2-disk-boy-ascent.csv"


def reset(p):
    p.d = 0
    p.p |= M | X
    empty_queues(p)
    p.put(0xA6, 0, 2)
    for a in range(0xE8, 0xEE):
        p.put(a, 0)
    p.trace.clear()


def spawn(image):
    p = launch(image)
    p.put(BODY, 1)
    for a, value in ((5, 720), (8, 896), (12, 0xFA1B)):
        p.put(BODY + a, value, 2)
    p.put(BODY + 10, 0x49)
    p.put(PLAYER + 0x2F, 8)
    # Occupy only headers while the owner reserves its shield.
    for d in (0xD18, 0xD58):
        p.put(d + 1, 2)
    for i in range(20):
        if i == 1:
            p.put(0x9D6, 0xEE5C, 2)
        reset(p)
        p.run(0xD1C1, limit=10000)
        if i == 0:
            for d in (0xD18, 0xD58):
                p.put(d + 1, 0)
        if i == 1:
            assert p.word(0x9D6) == 0xCB27
    assert p.word(BODY + 2) == 0x0206 and p.word(BODY + 28) == 135
    assert p.byte(SHIELD + 10) == 0x4A and p.word(SHIELD + 55) == BODY
    return p


def handlers(p, costs):
    def duration(start):
        return sum(costs[p.trace.index(start):p.trace.index(start + 4) + 1])
    return duration(0xFDC7), duration(0xFDCC)


def ascent(image, clear_fractions):
    p = spawn(image)
    if clear_fractions:
        for base, count, stride in ((0x10D8, 9, 64), (0xB48, 12, 32)):
            for i in range(count):
                for offset in (4, 7):
                    p.put(base + i * stride + offset, 0)
    for i in range(14):
        reset(p)
        p.run(0xCE75, stop={0xCF49}, limit=40000)
        assert p.pc == 0xCF49
        work = clocks(p)
        assert p.byte(SHIELD + 14) == 0 and p.byte(SHIELD + 1) == 2
        assert p.word(0x780 + 2 * (p.byte(0xEA) - 1)) == BODY
        values = [i + 1, sum(work), *handlers(p, work), p.word(BODY + 8) * 256 + p.byte(BODY + 7),
                  (p.word(BODY + 28) ^ 32768) - 32768, p.byte(BODY + 2), p.byte(BODY + 3),
                  p.word(BODY + 20), p.byte(BODY + 19), p.byte(BODY + 23), p.byte(BODY + 15),
                  p.byte(BODY + 39), p.byte(BODY + 14), p.byte(BODY + 55), p.byte(0xEA)]
        yield values
        p.d = 0
        p.p |= M | X
        scan(p)


def rows(image):
    yield ("visit,main,body,shield,y256,vy,state,step,script,ticks,pose,flags,hp,visible,"
           "shieldEnable,qEA,emptyMain,emptyBody")
    for retained, empty in zip(ascent(image, False), ascent(image, True), strict=True):
        assert retained[3:] == empty[3:]
        yield ",".join(map(str, retained + empty[1:3]))


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Requires the X2 USA image")
class DiskBoyAscent(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")

    def test_hop_contact_and_hidden_shield_during_the_airborne_volley(self):
        self.assertEqual(FIXTURE.read_text().splitlines(), list(rows(self.image)))

    def test_visibility_facing_and_both_contact_axes(self):
        p = spawn(self.image)
        slots = bytes(p.byte(BODY + i) for i in range(128))
        # Body X center is 719 before mirroring, so 734 still checks Y.
        cases = (
            (0, 129, 578, 700, 696, 760, 66, 0xA153, 7918, 129),
            (64, 129, 578, 700, 696, 760, 66, 0xA153, 7950, 129),
            (0, 0, 578, 700, 696, 760, 66, 0xA153, 3592, 129),
            (0, 129, 433, 700, 696, 760, 66, 0xA153, 7918, 129),
            (0, 129, 432, 700, 696, 760, 66, 0xA153, 7370, 0),
            (0, 129, 578, 607, 696, 760, 66, 0xA153, 7534, 0),
            (0, 129, 578, 608, 696, 760, 66, 0xA153, 7918, 129),
            (0, 129, 578, 700, 735, 760, 66, 0xA153, 7972, 129),
            (0, 129, 578, 700, 734, 760, 66, 0xA153, 8714, 129),
            (0, 129, 578, 700, 734, 760, 2, 0xA153, 8682, 129),
            (64, 129, 578, 700, 734, 760, 2, 0xA153, 8714, 129),
            (0, 129, 578, 700, 734, 760, 2, 0xB045, 8664, 129),
            (64, 129, 578, 700, 735, 760, 2, 0xB045, 8696, 129),
            (0, 129, 578, 700, 719, 900, 66, 0xA153, 8714, 129),
        )
        for face, prior, cx, cy, px, py, pf, box, body, posted in cases:
            with self.subTest(px=px, cx=cx, cy=cy, body=body):
                for i, value in enumerate(slots):
                    p.put(BODY + i, value)
                p.put(BODY + 17, face)
                p.put(BODY + 14, prior)
                for a, v in ((PLAYER + 5, px), (PLAYER + 8, py), (PLAYER + 32, box), (0x1E5D, cx), (0x1E60, cy)):
                    p.put(a, v, 2)
                p.put(PLAYER + 17, pf)
                reset(p)
                p.run(0xD1C1, limit=10000)
                self.assertEqual((body, 798), handlers(p, clocks(p)))
                self.assertEqual((posted, 0), (p.byte(BODY + 14), p.byte(SHIELD + 14)))

    def test_three_probes_after_the_velocity_crossing(self):
        p = spawn(self.image)
        for face, floor, expected in ((64, 0, 20818), (64, 8, 20836), (0, 8, 20732), (0, 0, 20714)):
            p.put(BODY + 28, (-57) & 65535, 2)
            p.put(BODY + 3, 4)
            p.put(BODY + 17, face)
            p.put(BODY + 47, floor)
            p.put(BODY + 7, 66)
            p.put(BODY + 8, 848, 2)
            reset(p)
            p.run(0xD1C1, limit=10000)
            self.assertEqual((expected, 798), handlers(p, clocks(p)))
            self.assertEqual(3, p.trace.count(0x08D14E))
            self.assertEqual((11, 18, 0), tuple(p.byte(BODY + i) for i in range(41, 44)))

    def test_landing_posts_one_cue_and_reactivates_the_shield_after_recovery(self):
        for face, dx, visible, cy, pan, entry, steady in (
                (0, -255, 1, 700, 129, 15906, 7242), (0, -254, 1, 700, 129, 15866, 7242),
                (0, -1, 1, 700, 255, 16590, 7966), (0, 0, 1, 700, 0, 16572, 7966),
                (64, 0, 1, 700, 0, 16574, 7944), (64, 253, 1, 700, 126, 15850, 7220),
                (64, 254, 1, 700, 127, 15868, 7220), (0, 1, 0, 700, 0, 11468, 7912),
                (64, 1, 1, 653, 0, 16190, 2478)):
            with self.subTest(face=face, dx=dx, visible=visible, cy=cy):
                p = spawn(self.image)
                for a, v in ((5, 720), (8, 885), (28, (-1081) & 65535)):
                    p.put(BODY + a, v, 2)
                for a, v in ((3, 4), (7, 160), (17, face), (47, 0), (14, visible)):
                    p.put(BODY + a, v)
                for a, v in ((PLAYER + 5, 720 - dx), (PLAYER + 8, 790), (PLAYER + 32, 0xB045),
                             (0x1E5D, 578), (0x1E60, cy)):
                    p.put(a, v, 2)
                p.put(PLAYER + 17, 66)
                p.put(0x9D3, 30)
                retained = dx in (-255, 1) and visible
                if retained:
                    p.put(SHIELD + 14, 0x81)
                for age in range(16):
                    reset(p)
                    p.run(0xD1C1, limit=10000)
                    elapsed = entry if not age else steady + (574 if age == 4 else 0)
                    self.assertEqual((elapsed, 798), handlers(p, clocks(p)))
                    self.assertEqual(int(age == 0), p.trace.count(0x00851E))
                    self.assertEqual((9, pan, 0), (p.byte(0x9C0), p.byte(0x9C1), p.byte(0x9D3)))
                    self.assertEqual((0x606, 25, 893, 0xFB87),
                                     (p.word(BODY + 2), p.byte(BODY + 7), p.word(BODY + 8), p.word(BODY + 28)))
                    self.assertEqual((0xF2FE, 4 - age, 128) if age < 4 else (0xF301, 16 - age, 129),
                                     (p.word(BODY + 20), p.byte(BODY + 19), p.byte(BODY + 23)))
                    self.assertEqual(0x81 if cy == 700 else 0, p.byte(BODY + 14))
                    self.assertEqual(int(retained), p.byte(SHIELD + 14))
                # $8E4C enters $8D4F and $8D65 in the same visit. The shield
                # follows immediately. A previously submitted shield kept
                # bit 0 of +0E through all sixteen hidden visits.
                guard = steady - 234
                seed = p.word(0x9D6)
                for age in range(2):
                    reset(p)
                    p.run(0xD1C1, limit=10000)
                    if cy == 653:
                        front = 6890 if retained and not age else 2532
                    elif retained or age:
                        front = 7274 if face else 7296
                    else:
                        front = 2916
                    self.assertEqual((guard + (2698 if not age else 0), front), handlers(p, clocks(p)))
                    self.assertEqual((0x202, 59 - age, 1, seed),
                                     (p.word(BODY + 2), p.byte(BODY + 53), p.byte(BODY + 54), p.word(0x9D6)))
                    self.assertEqual((0xF346, 127, 128, 142),
                                     (p.word(BODY + 20), p.byte(BODY + 19), p.byte(BODY + 15), p.byte(BODY + 23)))
                    self.assertEqual((720, 893, 0xF34B, 149),
                                     (p.word(SHIELD + 5), p.word(SHIELD + 8), p.word(SHIELD + 20), p.byte(SHIELD + 23)))
                    self.assertEqual(0x81 if cy == 700 else 0, p.byte(SHIELD + 14))
                    self.assertEqual(int(age == 0), p.trace.count(0x058D4F))
                    self.assertEqual(1, p.trace.count(0x058D65))
                    self.assertNotIn(0x00851E, p.trace)
