"""X1 weapon visits. No player movement, interrupts, resource delivery or rendering.

Tick zero initializes a slot. The first movement or formation wait is tick one.
The CPU still decodes the original transfer requests. Each weapon pass starts
with an empty request queue. No graphics or other media are emitted.
"""
from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
from native_probe import M, X, Probe


PLAYER = 0x0BA8
WEAPON = 0x1228
TRAIL = 0x0C98


def weapon(image, selector, right, *, x=128, y=112, pose=0):
    p = Probe(image, db=0x86, d=WEAPON)
    p.put(WEAPON, 1)
    p.put(WEAPON + 10, selector)
    p.put(WEAPON + 60, 2 * pose)
    p.put(PLAYER + 5, x, 2)
    p.put(PLAYER + 8, y, 2)
    p.put(PLAYER + 17, 64 if right else 0)
    p.put(PLAYER + 39, 16)
    p.put(PLAYER + 32, 0xA552, 2)
    p.put(0x0BDD, 1)
    return p


def visit(p, *, sweep=False, trails=False, stop=()):
    p.d = WEAPON
    p.p |= M | X
    p.x &= 255
    p.y &= 255
    if not trails:
        p.put(0x00A3, 0)
        p.put(0x1F25, 0)
    p.run(0x80D450 if trails else 0x80D3F3 if sweep else 0x80D439, stop=stop, limit=16000)


def signed(n):
    return (n ^ 0x8000) - 0x8000


def snapshot(p, tick):
    return dict(tick=tick, x=256 * signed(p.word(WEAPON + 5)) + p.byte(WEAPON + 4),
                y=256 * signed(p.word(WEAPON + 8)) + p.byte(WEAPON + 7),
                vx=signed(p.word(WEAPON + 26)), vy=-signed(p.word(WEAPON + 28)),
                phase=p.byte(WEAPON + 2), timer=p.byte(WEAPON + 55), alive=int(bool(p.byte(WEAPON))))


def ordinary_cutter_trace(image, right):
    """Controller comparison with player overlap starting at movement 17."""
    p = weapon(image, 13, right)
    trace = []
    for tick in range(19):
        if tick == 17:
            p.put(PLAYER + 5, 128 + (76 if right else -76), 2)
        visit(p)
        trace.append(dict(snapshot(p, tick), heading=p.byte(WEAPON + 56),
                          refund=p.byte(0x1F94), probe=int(0x8284C0 in p.trace)))
        if not p.byte(WEAPON):
            break
    return trace


def sled(image, right):
    p = weapon(image, 23, right, x=112 if right else 144, y=83)
    p.put(0x0C25, 1)
    p.put(PLAYER + 32, 0, 2)  # Isolate ground motion from the rider corrections.
    p.put(0x0B92, 0x7F0000, 3)
    p.put(0x7F0001, 0x34)
    # All scene-grid entries select scene zero, including leftward X wrap.
    for column in range(16):
        p.put(0x7E2000 + 2 * (96 + column), 1, 2)
    return p


def sled_trace(image, right):
    """Pose zero at (128,80), solid row Y=96. Include 66 ground movements."""
    p = sled(image, right)
    trace = []
    for tick in range(154):
        visit(p)
        trace.append(dict(snapshot(p, tick), accel=p.byte(WEAPON + 31),
                          floor=int(bool(p.byte(WEAPON + 43) & 4))))
        if not p.byte(WEAPON):
            break
    return trace


def charged_cutter_trace(image, right):
    """Primary charged blade and child. Weapon pass precedes trail pass.

    Stop at the first movement using the final straight velocity. The trail
    does not present at setup, so its untouched position is not a sample yet.
    """
    p = weapon(image, 22, right)
    trace = []
    for tick in range(40):
        visit(p, sweep=True)
        row = dict(snapshot(p, tick), heading=p.byte(WEAPON + 56), image=p.byte(WEAPON + 23) & 127)
        visit(p, trails=True)
        row.update(trailX=signed(p.word(TRAIL + 5)) * 256, trailY=signed(p.word(TRAIL + 8)) * 256,
                   trailImage=p.byte(TRAIL + 23) & 127, trailVisible=int(bool(p.byte(TRAIL + 14) & 128)))
        trace.append(row)
    return trace


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "Set XSHARP_TEST_ROM_X1 for X1 USA")
class WeaponVisits(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X1")

    def test_charged_launch_order_history_and_first_motion_scan(self):
        p = weapon(self.image, 22, True)
        p.put(WEAPON + 4, 154)
        p.put(WEAPON + 7, 28)
        visit(p, sweep=True)
        self.assertEqual((p.byte(0x0BDD), p.byte(0x0C25)), (4, 4))
        self.assertEqual((p.byte(WEAPON + 4), p.byte(WEAPON + 7)), (154, 28))
        self.assertEqual((p.trace.count(0x848FCA), p.byte(0xA3)), (2, 32))
        self.assertEqual(asm.read(self.image, 0x86C01C, 4), bytes((0, 0, 16, 16)))
        for i, (offset, vx, vy) in enumerate(((0, 2048, 0), (24, 0, -2048), (16, -2048, 0), (8, 0, 2048))):
            d = WEAPON + 64 * i
            child = TRAIL + 32 * i
            self.assertEqual((p.byte(d + 1), p.byte(d + 10), p.byte(d + 11)), (2, 22, offset))
            self.assertEqual((p.byte(d + 55), p.byte(d + 56)), (10, (offset + 8) & 31))
            self.assertEqual((signed(p.word(d + 26)), -signed(p.word(d + 28))), (vx, vy))
            self.assertEqual((p.word(d + 32), p.word(d + 49)), (0xC01C, 0xADA7))
            for x, y in ((5, 8), (40, 58), (42, 60), (45, 62)):
                self.assertEqual((p.word(d + x), p.word(d + y)), (128, 112))
            self.assertEqual((p.byte(child + 10), p.byte(child + 17), p.word(child + 12)), (3, 0x46, d))
        visit(p, sweep=True)
        # $A307 reads the current direct page for every occupied $16 candidate.
        self.assertEqual((p.trace.count(0x83A307), p.trace.count(0x83A31A)), (12, 3))
        self.assertEqual([p.byte(WEAPON + 64 * i + 11) for i in range(4)], [0] * 4)
        self.assertEqual((p.trace.count(0x848FCA), p.byte(0xA3)), (8, 128))
        visit(p, sweep=True)
        self.assertNotIn(0x83A307, p.trace)

    def test_a_new_sibling_before_the_lead_waits_one_pass(self):
        p = weapon(self.image, 22, True)
        p.put(WEAPON, 0)
        p.put(WEAPON + 64, 1)
        p.put(WEAPON + 64 + 10, 22)
        visit(p, sweep=True)
        self.assertEqual((p.byte(0x0BDD), p.byte(0x0C25), p.trace.count(0x8282ED)), (4, 3, 3))
        self.assertEqual((p.byte(WEAPON + 1), p.byte(WEAPON + 11)), (0, 24))
        visit(p, sweep=True)
        self.assertEqual((p.byte(0x0C25), p.trace.count(0x8282ED)), (4, 1))
        self.assertEqual([p.word(TRAIL + 32 * i + 12) for i in range(4)], [0x1268, 0x12A8, 0x12E8, WEAPON])
        self.assertEqual([p.byte(WEAPON + 64 * i + 55) for i in range(4)], [10, 9, 9, 9])

    def test_weapon_and_child_pools_exhaust_independently(self):
        for free in range(4):
            with self.subTest(free=free):
                p = weapon(self.image, 22, True)
                for d in range(WEAPON + 64 * (1 + free), 0x1428, 64):
                    p.put(d, 1)
                for d in range(TRAIL, 0x0E18, 32):
                    p.put(d, 1)
                visit(p)  # Only the lead has entered its handler.
                self.assertEqual((p.byte(0x0BDD), p.byte(0x0C25)), (1 + free, 1))
                self.assertEqual(p.trace.count(0x82833E), min(3, free + 1))
                self.assertIn(0x8282ED, p.trace)
                self.assertNotIn(0x83A2B2, p.trace)
                self.assertTrue(p.byte(WEAPON + 14) & 128)
                self.assertEqual((p.m, p.ix), (8, 8))
        p = weapon(self.image, 22, False)
        p.put(TRAIL + 1, 1)
        visit(p)
        self.assertEqual((p.byte(TRAIL), p.word(TRAIL + 32 + 12)), (0, WEAPON))

    def test_scheduler_gate_changes_the_trail_pass_after_weapon_dispatch(self):
        for restricted in (0, 1):
            p = weapon(self.image, 22, True)
            p.put(0x1F13, restricted)
            p.run(0x80D23D, stop=(0x80D24D,), limit=16000)
            self.assertEqual(p.pc, 0x80D24D)
            self.assertEqual(p.trace.count(0x83A29C), 4)
            self.assertEqual(p.trace.count(0x8782CC), 0 if restricted else 4)
            self.assertEqual((p.byte(0x1F31), p.word(TRAIL)), (0, 1) if restricted else (4, 513))
            if not restricted:
                self.assertLess(max(i for i, pc in enumerate(p.trace) if pc == 0x83A29C), p.trace.index(0x8782CC))

    def test_retention_window_extends_beyond_presentation(self):
        seed = weapon(self.image, 22, True)
        visit(seed)
        for x, y in [(x, 0) for x in (-65, -64, -33, -32, 287, 288, 319, 320)] + [
                (0, y) for y in (-65, -64, -17, -16, 239, 240, 287, 288)]:
            p = deepcopy(seed)
            p.put(WEAPON + 5, (x - 8) & 65535, 2)
            p.put(WEAPON + 8, y & 65535, 2)
            visit(p)
            self.assertEqual(bool(p.byte(WEAPON)), -64 <= x < 320 and -64 <= y < 288)
            self.assertEqual(bool(p.byte(WEAPON + 14)), -32 <= x < 288 and -16 <= y < 240)

    def test_charged_history_precedes_trail_marker_advance(self):
        for right in (False, True):
            sign = 1 if right else -1
            rows = charged_cutter_trace(self.image, right)
            self.assertEqual(len(rows), 40)
            for tick, row in enumerate(rows):
                self.assertEqual((row["alive"], row["trailVisible"]), (1, int(bool(tick))))
                self.assertEqual((row["image"], row["trailImage"]), (tick % 8, 8 + tick % 8))
                turns = max(0, min(tick - 10, 28))
                self.assertEqual(row["heading"], ((8 if right else 24) + turns) & 31)
                self.assertEqual((row["phase"], row["timer"]), (0, 10 - tick) if tick < 10 else
                                 (2, 38 - tick) if tick < 38 else (4, 0))
                if not tick:
                    continue
                for axis, speed, trail in (("x", "vx", "trailX"), ("y", "vy", "trailY")):
                    self.assertEqual(row[axis] - rows[tick - 1][axis], row[speed])
                    sample = max(0, tick - (3 if tick & 1 else 1))
                    self.assertEqual(row[trail], rows[sample][axis] & ~255)
            self.assertEqual(rows[2]["trailX"], (128 + 8 * sign) * 256)
            self.assertEqual(rows[3]["trailX"], 128 * 256)
            for row in rows[38:]:
                self.assertEqual((row["vx"], row["vy"]), (1444 * sign, -1444 * sign))

    def test_child_checks_occupancy_even_after_owner_type_changes(self):
        p = weapon(self.image, 22, True)
        for _ in range(2):
            visit(p, sweep=True)
            visit(p, trails=True)
        self.assertEqual(p.byte(0x1F31), 4)
        p.put(WEAPON + 10, 13)
        p.put(WEAPON + 11, 3)
        for offset, value in ((45, 88), (62, 90), (40, 128), (58, 100)):
            p.put(WEAPON + offset, value, 2)
        for expected in ((128, 100), (88, 90)):
            visit(p, trails=True)
            self.assertEqual(p.byte(TRAIL + 11), 3)
            self.assertEqual((p.word(TRAIL + 5), p.word(TRAIL + 8)), expected)
        p.put(WEAPON, 0)
        visit(p, trails=True)
        self.assertEqual((p.word(TRAIL), p.byte(0x1F31)), (0, 3))
        self.assertEqual(p.trace.count(0x878321), 1)

    def test_charged_resume_cull_and_explicit_release(self):
        seed = weapon(self.image, 22, True)
        visit(seed)
        for mode, x, alive in ((2, 311, 1), (2, 312, 0), (4, 128, 0), (8, 128, 0), (6, 128, 1)):
            p = deepcopy(seed)
            p.put(WEAPON + 1, mode)
            p.put(WEAPON + 5, x, 2)
            p.put(WEAPON + 48, 9)
            visit(p)
            self.assertEqual(p.word(WEAPON + 5), x if mode in (4, 8) else x + 8)
            self.assertEqual((p.byte(WEAPON), p.byte(0x0BDD), p.byte(0x0C25)), (alive, 3 + alive, alive))
            self.assertEqual(0x83A31E in p.trace, bool(alive))
            if mode == 6:
                self.assertEqual((p.byte(WEAPON + 1), p.byte(WEAPON + 48)), (2, 0))

    def test_ordinary_overlap_on_17_only_reaches_catch_on_18(self):
        for right in (False, True):
            sign = 1 if right else -1
            rows = ordinary_cutter_trace(self.image, right)
            self.assertEqual(len(rows), 19)
            self.assertTrue(all(not r["probe"] and r["alive"] for r in rows[:18]))
            self.assertEqual((rows[17]["phase"], rows[17]["heading"], rows[17]["timer"]),
                             (2, 7 if right else 25, 2))
            for tick in (17, 18):
                self.assertEqual(rows[tick]["x"], 128 * 256 + 1152 * sign * tick)
            release = rows[-1]
            self.assertEqual((release["probe"], release["alive"], release["refund"]), (1, 0, 129))
            self.assertEqual(release["y"], (112 + 0x2001) * 256)

    def test_ordinary_steering_hp_cargo_and_refund_gates(self):
        seed = weapon(self.image, 13, True)
        for _ in range(19):
            visit(seed)
        self.assertEqual((seed.word(WEAPON + 5), seed.word(WEAPON + 8), seed.byte(WEAPON + 56)), (209, 112, 7))
        for x, y, heading in ((217, 110, 8), (201, 114, 6)):
            p = deepcopy(seed)
            p.put(PLAYER + 5, x, 2)
            p.put(PLAYER + 8, y, 2)
            visit(p)
            self.assertEqual((p.byte(WEAPON + 56), p.byte(0x1F94)), (heading, 129))
        for hp, cargo, debit_flag in ((0, 0, 0), (1, 1, 0), (1, 0, 1), (1, 0, 0)):
            p = deepcopy(seed)
            p.put(PLAYER + 5, 209, 2)
            p.put(PLAYER + 39, hp)
            p.put(WEAPON + 58, cargo)
            p.put(WEAPON + 57, debit_flag)
            visit(p)
            catch = hp and not cargo
            self.assertEqual(0x8284C0 in p.trace, bool(catch))
            self.assertEqual(p.byte(WEAPON), int(not catch))
            self.assertEqual(p.byte(0x1F94), 129 if catch and not debit_flag else 0)

    def test_sled_all_34_gun_pairs_both_directions(self):
        self.assertEqual(asm.read(self.image, 0x86C020, 4), bytes((0, 1, 19, 10)))
        for pose in range(34):
            dx, dy = asm.read(self.image, 0x86BE39 + 2 * pose, 2)
            dy = (dy ^ 128) - 128
            for right in (False, True):
                p = weapon(self.image, 23, right, pose=pose)
                p.put(WEAPON + 4, 37)
                p.put(WEAPON + 7, 68)
                visit(p)
                self.assertEqual((p.word(WEAPON + 5), p.word(WEAPON + 8)),
                                 (128 + (dx if right else -dx), 112 + dy))
                self.assertEqual((p.byte(WEAPON + 4), p.byte(WEAPON + 7)), (37, 68))
                self.assertEqual((p.word(WEAPON + 32), p.word(WEAPON + 49)), (0xC020, 0xB049))
                self.assertEqual((p.byte(WEAPON + 55), p.byte(WEAPON + 1)), (1, 2))
        p.put(WEAPON + 1, 6)
        p.put(WEAPON + 48, 3)
        visit(p)
        self.assertIn(0x83A429, p.trace)
        self.assertEqual((p.byte(WEAPON + 1), p.byte(WEAPON + 48)), (2, 0))

    def test_sled_ground_cap_equality_is_directional(self):
        for right in (False, True):
            sign = 1 if right else -1
            rows = sled_trace(self.image, right)
            self.assertEqual(len(rows), 154)
            self.assertEqual([r["phase"] for r in rows], [0] * 50 + [2] * 7 + [4] * 30 + [6] * 67)
            self.assertEqual((rows[56]["y"], rows[56]["vy"]), (85 * 256 + 64, 384))
            self.assertEqual((rows[57]["y"], rows[57]["vy"], rows[57]["timer"]), (86 * 256, 0, 30))
            for tick, row in enumerate(rows[87:], 87):
                step = tick - 87
                displacement = sign * min(16 * step, 1024)
                if step == 65 and not right:
                    displacement -= 16
                self.assertEqual((row["floor"], row["y"], row["vx"]),
                                 (1, 86 * 256, sign * min(16 * step, 1024)))
                self.assertEqual(row["x"] - rows[tick - 1]["x"], displacement)
                self.assertEqual(row["accel"], 16 if step < (64 if right else 65) else 0)

    def test_sled_rearms_on_relanding_at_speed(self):
        for right in (False, True):
            sign = 1 if right else -1
            p = sled(self.image, right)
            for _ in range(154):
                visit(p)
            for i, (phase, vy, accel) in enumerate(((8, 0, 0), (8, 64, 0), (8, 128, 0),
                                                     (6, 0, 16), (6, 0, 0))):
                p.put(0x7F0001, 0 if i == 0 else 0x34)
                x = snapshot(p, i)["x"]
                visit(p)
                row = snapshot(p, i)
                self.assertEqual((row["phase"], row["vy"], p.byte(WEAPON + 31)), (phase, vy, accel))
                self.assertEqual((row["x"] - x, row["vx"]), (sign * (1040 if i == 4 else 1024), sign * 1024))


if __name__ == "__main__":
    unittest.main()
