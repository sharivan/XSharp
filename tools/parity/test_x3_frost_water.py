"""X3 wet charged Frost Shield through expiry, with controlled Earth Commander overlaps.

Use the actual stage 04 foreground and arm attachment. Supply X in the water
column with a charge ready, fix the camera and omit room scripts. Extra bodies
are controlled insertions. The single-byte intervention is a counterfactual.
"""
from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
from native_probe import C, N, V, Z, Probe
from test_x3_bank01_pickups import foreground
from test_x3_frost_scan import ARM, D, SLOTS, tick


BODY = 0x0D18


def charged_fall(image, y=966):
    """Request release before the first unsupported visit in the stage 04 shaft."""
    p = foreground(image, 4, 4)
    p.d = D
    for addr, val in ((D, 0x0201), (D + 5, 2681), (D + 8, y), (0x09FA, 2681), (0x09FC, y),
                      (0x09D6, 0x8A95), (0x09F8, 0xB404), (0x0A37, 0xFA80),
                      (0x1E5D, 2560), (0x1E60, 896), (0x1FC7, 0x5C00)):
        p.put(addr, val, 2)
    for addr, val in ((0x1FD1, 4), (0x1F18, 2), (0x09F6, 64), (0x09FF, 16),
                      (0x0A03, 4), (D + 0x67, 1), (D + 0x33, 14), (0x1F53, 1)):
        p.put(addr, val)
    p.run(0x04823F)
    p.put(D + 0x59, 4)
    return p


def _armed(p, start, end):
    for t in range(start, end + 1):
        tick(p, t)
    return p


def _body(base, start, delta, *, intervene=False):
    """Give the body a real weapon scan before the third weapon pass."""
    p = deepcopy(base)
    if p.byte(BODY) or p.byte(ARM + 48) != 1:
        raise AssertionError("Expected a free body slot and an inhibited weapon")
    for off, value in ((0, 1), (5, p.word(ARM + 5)), (8, p.word(ARM + 8) + delta), (10, 6)):
        p.put(BODY + off, value, 2)
    tick(p, start + 1)
    if intervene:
        p.put(ARM + 48, 0)
    tick(p, start + 2)
    if (p.word(BODY + 32), p.byte(BODY + 39), p.word(ARM + 32)) != (0xBCD3, 5, 0xBACE):
        raise AssertionError("Unexpected pre-scan descriptors or initial HP")
    tick(p, start + 3)
    return p


def wet_contacts(image):
    """Unmodified gate. Record post-scan body HP, both centers and scan decisions.

    The body's Y falls by two pixels in these three visits. Weapon integer
    centers remain constant across the contact pass in both samples.
    """
    ready = charged_fall(image)
    for begin, end in ((0, 44), (45, 123)):
        _armed(ready, begin, end)
        for delta in (12, 34, 35):
            p = _body(ready, end, delta)
            scan = p.trace.index(0x04CB93)
            if p.trace[scan + 1] != 0x04CBB3:
                raise AssertionError("Expected the nonzero inhibitor to advance the scan")
            yield [end + 3, delta, p.byte(ARM + 2), p.word(ARM + 5), p.word(ARM + 8),
                   p.word(BODY + 5), p.word(BODY + 8), p.byte(ARM + 48),
                   int(0x04CB95 in p.trace), int(0x04CEDC in p.trace), p.byte(BODY + 39) & 127]


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires X3 USA")
class FrostWater(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X3")


    def test_only_the_wet_selector_overwrites_the_carried_speed_words(self):
        residue = (0xFFB1, 0xFE76)
        for y, expected in ((960, residue), (961, (0, 0))):
            p = charged_fall(self.image, y)
            for field, value in zip((26, 28), residue):
                p.put(ARM + field, value, 2)
            for visit in range(11):
                tick(p, visit)
                self.assertEqual((p.word(ARM + 26), p.word(ARM + 28)),
                                 residue if visit < 10 else expected)
            self.assertEqual(p.word(ARM + 8), y - 1)

    def test_arm_attachment_classifies_the_selector_visit(self):
        for y, wet in ((960, 0), (961, 1)):
            p = _armed(charged_fall(self.image, y), 0, 10)
            self.assertEqual((p.word(D + 8), p.word(ARM + 8)), (y + 6, y - 1))
            self.assertEqual((p.trace.count(0x01BBB5), p.byte(ARM + 57)), (wet, wet))
            self.assertEqual((p.word(ARM + 32), p.byte(ARM + 2)),
                             (0xBACE, 6) if wet else (0xBACA, 2))
            self.assertEqual((p.word(ARM + 26), p.word(ARM + 28)), (0, 0))
            if wet:
                self.assertEqual(p.word(ARM + 30), 240)
            _armed(p, 11, 44)
            self.assertGreater(p.word(ARM + 8), 960)
            self.assertEqual((p.byte(ARM + 2), p.byte(ARM + 48)), (8, 1) if wet else (4, 0))

    def test_classifier_preserves_carry_only_when_the_center_fails(self):
        for stage, camera, surface in ((4, 4096, 960), (11, 4095, 2096), (11, 4096, 512)):
            for delta in (-1, 0, 15, 16, 32767, 32768):
                # The two extreme cases check CMP/BMI wrap in isolation.
                center = surface + delta
                dry = delta in (-1, 32768)
                for carry in (0, C):
                    p = Probe(self.image, db=6, d=ARM, x=0x36, y=0x2A, p=V | N | Z | carry)
                    before = p.p
                    for a, v in ((ARM + 8, center), (0x1FAE, stage), (0x1E5D, camera), (0x1F53, 3)):
                        p.put(a, v, 2)
                    p.run(0x01BE34)
                    expected = carry if dry else Z if delta < 16 else Z | C
                    self.assertEqual(p.p, before & ~(C | Z) | expected)
                    self.assertEqual((p.db, p.d, p.x, p.y, p.s), (6, ARM, 0x36, 0x2A, 0x1FF))
                    self.assertEqual((p.word(0), p.trace.count(0x02DF16)), (surface, 1 if dry else 2))
                    sample = center if dry else center - 16
                    self.assertEqual((p.word(2), p.a), (sample, sample))

    def test_disabling_water_affects_rise_but_not_an_existing_float(self):
        p = _armed(charged_fall(self.image), 0, 122)
        q = deepcopy(p)
        p.put(0x1F53, 2)
        tick(p, 123)
        self.assertEqual((p.word(ARM + 1), p.trace.count(0x01BD9E), p.byte(0x0A82)), (10, 1, 4))
        self.assertNotIn(0x01BC3A, p.trace)
        tick(q, 123)
        q.put(0x1F53, 2)
        for t in range(124, 130):
            tick(q, t)
            self.assertEqual((q.word(ARM + 1), q.byte(ARM + 58)), (0x0A02, 363 - t))
            self.assertNotIn(0x01BE34, q.trace)

    def test_unmodified_weapon_skip_at_both_heights(self):
        self.assertEqual(list(wet_contacts(self.image)),
                         [[t, delta, phase, 2658, y, 2658, y + delta - 2, 1, 0, 0, 5]
                          for t, phase, y in ((47, 8, 1050), (126, 10, 975))
                          for delta in (12, 34, 35)])


    def test_enable_only_the_weapon_for_an_edge_and_an_outside_control(self):
        ready = charged_fall(self.image)
        self.assertEqual(asm.read(self.image, 0x06BACE, 4), bytes((0, 0, 16, 24)))
        self.assertEqual(asm.read(self.image, 0x06BCD3, 4), bytes((0, 0, 8, 8)))
        for begin, end in ((0, 44), (45, 123)):
            _armed(ready, begin, end)
            for delta in (12, 34, 35):
                p = _body(ready, end, delta, intervene=True)
                hit = delta <= 34
                self.assertEqual(p.word(BODY + 8) - p.word(ARM + 8), delta - 2)
                self.assertIn(0x04CB95, p.trace)
                self.assertEqual((0x04CEDC in p.trace, 0x01BCFE in p.trace), (hit, hit))
                self.assertEqual((p.byte(BODY + 39), p.byte(ARM + 1)), (128, 6) if hit else (5, 2))
                if hit:
                    self.assertLess(p.trace.index(0x04CEDC), p.trace.index(0x01BCFE))
                if hit and end == 123:
                    # Re-entry selects phase 08 again at the surface and
                    # keeps resetting the low timer. The test opened the gate.
                    for t in range(127, 132):
                        tick(p, t)
                        self.assertEqual((p.word(ARM + 1), p.word(ARM + 58)), (0x0A06, 496))
                        self.assertEqual((p.trace.count(0x01BC2F), p.trace.count(0x01BC5F)), (1, 0))
                    self.assertEqual(p.byte(BODY), 0)

    def test_clamp_precedes_acceleration_and_branches_on_negative_subtraction(self):
        ready = _armed(charged_fall(self.image), 0, 43)
        for initial, expected in ((255, 271), (256, 272), (257, 272), (65520, 0), (32768, 272)):
            p = deepcopy(ready)
            p.put(ARM + 28, initial, 2)
            tick(p, 44)
            self.assertEqual(0x01BC4E in p.trace, (256 - initial) & 0x8000 != 0)
            self.assertEqual(p.word(ARM + 28), expected)
            self.assertEqual(256 * p.word(ARM + 8) + p.byte(ARM + 7), 1051 * 256 - expected)

    def test_charge_to_bob_and_all_debris_retirements(self):
        p = charged_fall(self.image)
        after = []
        speed = 0
        y = 1051 * 256
        for t in range(447):
            tick(p, t)
            if t == 0:
                self.assertEqual(p.trace.count(0x01BAC8), 2)
                self.assertEqual((p.word(ARM + 10), p.word(0x1FC7) & 0x3FFF), (0x16, 0x1900))
            self.assertNotIn(0x04CC0E, p.trace)
            self.assertNotIn(0x01BD43, p.trace)
            self.assertEqual(sum(bool(p.byte(s)) for s in SLOTS), int(t < 446))
            if t < 363:
                phase = 0 if t < 10 else 6 if t < 43 else 8 if t < 123 else 10
                self.assertEqual((p.byte(ARM + 1), p.byte(ARM + 2), p.byte(ARM + 48)), (2, phase, 1))
                self.assertEqual(p.word(ARM + 58), 360 if t < 123 else 256 + 363 - t)
            if t == 43:
                self.assertEqual((p.word(D + 8), p.byte(D + 23), p.word(ARM + 8)), (1058, 164, 1051))
            if 44 <= t < 123:
                speed = min(speed, 256) + 16
                y -= speed
                self.assertEqual(p.byte(ARM + 44), 128)
                self.assertIn(0x02D7C2, p.trace)
            if t == 123:
                self.assertEqual(y, 975 * 256 + 144)
                self.assertNotIn(0x01BC5F, p.trace)
            if 124 <= t < 363:
                speed = (0, -32, 0, 32)[(t >> 5) & 3]
                y -= speed
                self.assertIn(0x02D812, p.trace)
                self.assertEqual(0x01BC8D in p.trace, speed < 0)
            if 43 <= t <= 363:
                self.assertEqual((p.word(ARM + 8), p.byte(ARM + 7)), divmod(y, 256))
                self.assertEqual(p.word(ARM + 28), speed & 65535)
            if t == 363:
                self.assertEqual((p.word(ARM + 58), p.byte(0x0A82)), (256, 4))
                self.assertNotIn(0x01BC80, p.trace)
            if t >= 363:
                self.assertEqual(p.word(ARM + 1), 0x000A if t < 445 else 0x010A if t == 445 else 0)
            self.assertEqual([p.byte(a) for a in (0x0A0D, 0x0A55, 0x1F35)], [int(t < 446)] * 3)
            count = p.byte(0x0A82)
            p.run(0x00DA16, stop=(0x00DA30,), limit=11000)
            if p.byte(0x0A82) != count:
                after.append((t, p.byte(0x0A82)))
        self.assertEqual(after, [(433, 2), (441, 1), (444, 0)])


if __name__ == "__main__":
    unittest.main()
