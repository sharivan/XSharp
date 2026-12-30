"""$11 hanging support and falling body. Time the real $08:D79A weapon call."""
import os
import unittest

from annotated_routines import load_game
from native_probe import Probe
from test_x2_airborne_buster_work import PlayerTrace
from test_x2_airborne_search import clocks


def weapon_search(image, support, x, y, desc, vx, right, slot, mask, *, visible=True, hp=None):
    """$01:C2A5 through the return of $08:D79A for one $11 contact."""
    d = 0x0D58
    w = 0x10D8 + slot * 64
    p = Probe(image, db=6, d=d, ix=16)
    p.trace = PlayerTrace(p)
    for offset, value in ((0, 1), (1, 2), (10, 0x11), (14, 1), (17, 0x2B),
                          (39, 1 if support else 8), (40, 2)):
        p.put(d + offset, value)
    if hp is not None:
        p.put(d + 39, hp)
    p.put(w + 48, mask)
    p.put(d + 32, 0xC2E0 if support else 0xC2FE, 2)
    p.put(d + 5, 662, 2)
    p.put(d + 8, 864 if support else 866, 2)
    for offset, value in ((0, 1), (1, 2), (10, 3), (14, 0x81 if visible else 0),
                          (17, 0x66 if right else 0x26)):
        p.put(w + offset, value)
    for offset, value in ((5, x), (8, y), (26, vx), (32, desc)):
        p.put(w + offset, value & 65535, 2)
    p.run(0x01C2A5, stop={0x01C2A9}, limit=2000)
    return sum(clocks(p)), p.byte(d + 39), p.byte(w + 1), p.trace.count(0x08D865)


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Requires X2 USA")
class X2ChargedReploidContact(unittest.TestCase):
    def test_probe_cost_and_first_impact(self):
        image = load_game("X2")
        # Each row checks cycles, receiver HP with the hit bit, weapon
        # routine and the number of $D865 checks, including $E191's repeat.
        for support, descriptor, rows in (
            (True, 0xB688, (
                (658, 836, 0, True, 0, 0, (9452, 128, 6, 2)),
                (658, 836, 0, False, 1, 0, (10104, 128, 6, 2)),
                (658, 836, 2048, True, 8, 0, (10978, 128, 6, 2)),
                (658, 836, -2048, False, 0, 0, (9876, 128, 6, 2)),
                (658, 836, 0, True, 0, 2, (2240, 1, 2, 0)),
                (662, 836, 0, True, 0, 0, (9646, 128, 6, 2)),
                (640, 836, 0, True, 0, 0, (9966, 128, 6, 2)),
                (639, 836, 0, True, 0, 0, (4568, 1, 2, 1)),
                (666, 855, 0, True, 0, 0, (5418, 1, 2, 1)),
                (666, 854, 0, True, 0, 0, (10512, 128, 6, 2)),
            )),
            (False, 0xB68C, (
                (664, 836, 2048, True, 0, 0, (10224, 128, 6, 2)),
                (664, 836, -2048, False, 0, 0, (10260, 128, 6, 2)),
                (664, 836, 0, True, 0, 0, (10400, 128, 6, 2)),
                (664, 836, 2048, True, 0, 4, (2240, 8, 2, 0)),
                (650, 877, 2048, True, 1, 0, (10022, 128, 6, 2)),
                (632, 871, 2048, True, 0, 0, (4550, 8, 2, 1)),
                (664, 832, 2048, True, 0, 0, (10224, 128, 6, 2)),
                (664, 831, 2048, True, 0, 0, (5274, 8, 2, 1)),
            )),
        ):
            for x, y, vx, right, slot, mask, expected in rows:
                with self.subTest(support=support, x=x, y=y, vx=vx, right=right, slot=slot, mask=mask):
                    self.assertEqual(expected, weapon_search(image, support, x, y, descriptor, vx, right, slot, mask))

    def test_visibility_does_not_mask_a_weapon_and_nonlethal_contacts_do_not_pierce(self):
        image = load_game("X2")
        for visible in (True, False):
            for hp, expected in ((1, (9362, 128, 6, 2)), (8, (9378, 128, 6, 2)), (9, (10420, 129, 8, 2))):
                self.assertEqual(expected, weapon_search(image, True, 658, 836, 0xB688, 2048, True, 0, 0,
                                                         visible=visible, hp=hp))
