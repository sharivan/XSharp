"""X3 USA weapon bridges and forced cleanup of Blast Hornet projectile $21.

Supply the switch to restricted weapon service independently of a live
freeze. The Hornet cases use real producers and a supplied primary state.
No room script, effect display, sound driver or assets are involved.
"""
from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
from native_probe import Probe
import test_x3_bank01_successors as weapons
import test_x3_hornet_tracker as hornet


W, B, S = weapons.W, hornet.BODY, hornet.SHOT
ROLES = {"volley": (0, 0x39A1DA, 32, -15), "bee": (2, 0x39A1A1, 16, 20),
         "tracker": (4, 0x39A211, 8, -24)}
CASES = {f"hornet_{name}_{side}": (name, side != "left", side == "early")
         for name in ROLES for side in ("left", "right", "early")}
CLEANUP = (0x08A1DA, 0x08A1E1, 0x08A4F1, 0x08A506, 0x04D6E0, 0x018000,
           0x04D6AF, 0x02D859, 0x08A50A, 0x02D933)


def launched(image, name, right):
    """Exercise a single successful reservation after choosing a producer."""
    role, entry, dx, dy = ROLES[name]
    p = Probe(image, d=B, db=6)
    for a, v in ((B, 0x0201), (B + 5, 92), (B + 8, 125), (0x09D8, 0x0201),
                 (0x09DD, 114), (0x09E0, 108), (0x09F8, 0xB404)):
        p.put(a, v, 2)
    for a, v in ((B + 2, 8), (B + 10, 0x53), (B + 17, 64 * right),
                 (B + 22, 0x52), (B + 39, 17), (B + 59, 4), (0x09FF, 16)):
        p.put(a, v)
    p.put(0x1F54, 0x020802, 3)
    p.run(entry)
    if 0x02D8DE not in p.trace or 0x39A26E not in p.trace:
        raise AssertionError("Expected the common Hornet producer")
    if [p.word(S + a) for a in (0, 5, 8, 56)] != [1, 92 + (dx if right else -dx), 125 + dy, B]:
        raise AssertionError("Unexpected launch coordinates or owner")
    if (p.byte(S + 10), p.byte(S + 55)) != (0x21, role):
        raise AssertionError("Unexpected projectile role")
    return p


def hornet_cleanup_runs(image):
    """Project two projectile scans, with one reserved projectile per case.

    Columns are t, X, Y, removed, current command, effect present, effect X/Y,
    number of bee returns, tracker expiry and tracker lock. Effect coordinates
    are zero if absent. The two callbacks are bits in B+$3F and B+$3B is
    measured relative to the post-allocation value for bees.
    """
    result = {}
    for key, (name, right, early) in CASES.items():
        p = launched(image, name, right)
        prior = p.byte(B + 59)
        rows = result[key] = []
        for t in (1, 2):
            if t == 2 or early:
                p.put(0x1F54, 4)
            hornet.advance(p, t)
            if t == 1:
                if 0x08A112 not in p.trace or 0x08A1DA in p.trace:
                    raise AssertionError("Initialization bypasses the owner test")
            elif tuple(pc for pc in p.trace if pc in CLEANUP) != CLEANUP:
                raise AssertionError("The cleanup must attempt the effect before clearing the slot")
            command = [v for a, v in p.writes if a == 0x0609A2]
            effect = int(p.word(0x1818) != 0)
            rows.append([t, p.word(S + 5), p.word(S + 8), int(not p.word(S)),
                         command[0] if command else 0, effect, p.word(0x181D), p.word(0x1820),
                         (p.byte(B + 59) - prior) & 127, (p.byte(B + 63) >> 6) & 1, p.byte(B + 63) >> 7])
    return result


def weapon_scan(p, *, restricted, target=None):
    p.d = 0
    p.put(0x1F25, int(restricted))
    p.run(0x00DBC1 if restricted else 0x00DB9F, stop=(target,) if target else (), limit=5200)


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires X3 USA")
class DispatchBoundaries(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X3")

    def test_weapon_table_return_addresses_and_position_snapshot(self):
        # Reuse ordinary Blade and the existing abbreviated charged Fang setup.
        for p, selector, wrapper, target in (
                (weapons._blade(weapons._idle(self.image, 8)), 10, 0x00F826, 0x01A035),
                (weapons._quick_fang(self.image), 23, 0x00F867, 0x01BE58)):
            self.assertEqual((p.byte(W + 10), p.word(0x00F7A8 + selector * 2)), (selector, wrapper))
            self.assertEqual(p.trace.count(wrapper), p.trace.count(target))
            self.assertGreater(p.trace.count(wrapper), 0)
            xy = p.word(W + 5), p.word(W + 8)
            for restricted in (False, True):
                q = deepcopy(p)
                q.put(W, 0x81 if restricted else 1)
                q.put(W + 34, 0xABCD, 2)
                q.put(W + 36, 0x5678, 2)
                entry = deepcopy(q)
                weapon_scan(entry, restricted=restricted, target=target)
                self.assertEqual((entry.pc, entry.d, entry.m, entry.ix, entry.db), (target, W, 8, 8, 6))
                self.assertEqual((entry.x, entry.byte(W + 14)), (selector * 2, 1))
                self.assertEqual((entry.s, entry.word(entry.s + 1), entry.byte(entry.s + 3),
                                  entry.word(entry.s + 4)),
                                 (0x01FA, wrapper + 3, 0, 0xDBD1 if restricted else 0xDBAD))
                self.assertEqual((entry.word(W + 34), entry.word(W + 36)),
                                 (0xABCD, 0x5678) if restricted else xy)
                weapon_scan(q, restricted=restricted)
                self.assertEqual(q.s, 0x01FF)
                wrapper_end = q.trace.index(wrapper + 4)
                self.assertEqual(q.trace[wrapper_end + 1], 0x00DBD2 if restricted else 0x00DBAE)
                self.assertEqual(q.trace.count(wrapper), q.trace.count(target))
            for submitted in (False, True):
                q = deepcopy(p)
                q.put(W + 14, 0x81 if submitted else 1)
                q.put(W + 64, 0)
                weapon_scan(q, restricted=True)
                self.assertNotIn(wrapper, q.trace)
                self.assertEqual(q.trace.count(0x00DBD8), int(submitted))
                self.assertEqual((q.word(W + 5), q.word(W + 8)), xy)

    def test_first_blade_sees_normal_dispatch_before_the_scan_changes_mode(self):
        pair = weapons._blade(weapons._idle(self.image, 8))
        for status in (1, 0x81):
            p = deepcopy(pair)
            p.put(0x1F25, 1)
            p.put(W + 64, status)
            p.run(0x00DB9F, limit=5200)
            self.assertEqual(p.trace.count(0x00DBEF), 1)
            self.assertEqual(p.trace.count(0x00F826), 1 + int(status == 0x81))
            self.assertEqual(p.trace.count(0x00DBD8), int(status == 1))
            self.assertEqual((p.word(W + 5), p.word(W + 69)), (2477, 2481 if status == 1 else 2477))

    def test_all_three_hornet_roles_force_the_same_effect_without_a_return(self):
        runs = hornet_cleanup_runs(self.image)
        for key, (name, right, early) in CASES.items():
            x, y = {"volley": ((60, 110), (124, 110)), "bee": ((66, 142), (109, 144)),
                    "tracker": ((84, 101), (100, 101))}[name][int(right)]
            self.assertEqual(runs[key], [[1, x, y, 0, 0, 0, 0, 0, 0, 0, 0],
                                         [2, x, y, 1, 0x23, 1, x, y, 0, 0, 0]])
            if early:
                self.assertEqual(runs[key], runs[f"hornet_{name}_right"])

    def test_tracker_forced_cleanup_with_last_or_no_small_effect_slot(self):
        initial = launched(self.image, "tracker", True)
        hornet.advance(initial, 1)
        for used in (0, 39, 40):
            p = deepcopy(initial)
            # The 40 word headers are occupancy controls. No effect pass runs.
            for slot in range(0x1818, 0x1818 + used * 32, 32):
                p.put(slot + 1, 1)
            p.put(0x1F54, 4)
            p.put(0x09D3, 0x1E)
            p.put(S + 44, 0xFEFE, 2)
            hornet.advance(p, 2)
            self.assertEqual(tuple(pc for pc in p.trace if pc in CLEANUP), CLEANUP)
            self.assertEqual((p.word(0x09C0), p.byte(0x09D3)), (0xF923, 0))
            self.assertEqual([p.word(S + k) for k in (0, 2, 14, 44)], [0, 0, 0, 0])
            self.assertEqual((p.byte(S + 55), p.word(S + 56)), (6, B))
            self.assertEqual(0x02D870 in p.trace, used == 40)
            self.assertEqual(0x04D6B9 in p.trace, used != 40)
            if used != 40:
                a = 0x1818 + used * 32
                self.assertEqual([p.word(a + k) for k in (0, 5, 8, 10)], [1, 100, 101, 0x0502])
                self.assertEqual((p.byte(a + 22), p.byte(a + 24)), (8, 0))
            hornet.advance(p, 3)
            self.assertNotIn(0x08A506, p.trace)
            self.assertEqual((p.byte(B + 63), p.byte(0x09D3)), (0, 0))


if __name__ == "__main__":
    unittest.main()
