"""X3 USA current motors. Stage 04 placements, Frog volley geometry and trigger timing.

The checkpoint and left/right column tests cover admission separately.
The battle starts with a supplied vehicle and pilot on the original floor,
loads the two marker columns, then fixes the camera and runs both pools.
No contact, weapon, aim, damage, target or countdown is injected.
"""
from copy import deepcopy
import json
import os
from pathlib import Path
import sys
import unittest
from zipfile import ZipFile

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
from test_x3_bank01_pickups import foreground
from test_x3_frog_motion import wet_frog
import test_x3_stage01_checkpoint as checkpoint
from test_x3_vehicle_controls import DASH, SHOT


UPPER, LOWER = 0x0D58, 0x0D18
OWNER, EVENT = 0x1D18, 0x1D48
COLUMNS = ("visit", "xQ8", "yQ8", "shotPhase", "hp", "targetPhase", "targetStep", "signal", "wait", "link")
ROUTES = (("_left", 3887), ("", 3888), ("_right", 3889))
WINDOWS = (("upper", 14, 45, UPPER, 0x1118, 1), ("lower", 46, 61, LOWER, 0x1158, 2))


def cross(p, left, previous, top):
    p.d = 0
    for a, value in ((0x1E5D, left), (0x1E7A, previous), (0x1E60, top), (0x1E7C, top)):
        p.put(a, value, 2)
    p.run(0x00DE3A, limit=4800)


def group(p, from_right):
    """Marker 42. Isolate its event calls while retaining all regular enemy slots."""
    p.d = 0
    p.run(0x00DD75, limit=58000)
    cross(p, 2463 if from_right else 2176, 2464 if from_right else 2175, 528)
    if (p.word(OWNER), p.word(OWNER + 10), p.word(OWNER + 12)) != (1, 0x030C, 0xFAD4):
        raise ValueError("Expected the group controller at marker 42")
    for _ in range(3):
        p.run(0x00DCC0, limit=8000)
        p.d = OWNER
        p.run(0x03C7B3)


def armed(base, x):
    p = wet_frog(base, x, 1183)
    if p.byte(0x0A7B) != 0xAC:
        raise ValueError("Expected the original boarding request")
    # Resume player processing with that request. Map the two buttons and Dash.
    p.d = 0x09D8
    for a, value in ((0x09D8, 0x0201), (0x09FA, x), (0x09FC, 1183),
                     (0x0A37, 0xFA80), (0x7EFFC0, 0x8040)):
        p.put(a, value, 2)
    for a, value in ((0x09F6, 64), (0x1F24, 0), (0x0A03, 4), (0xD2, 4), (0x7EFFC2, 0x20)):
        p.put(a, value)
    p.run(0x04A63C)
    p.a = 80
    p.run(0x04B8F4)
    group(p, True)
    cross(p, 3072, 3071, 1040)
    if (p.word(EVENT), p.word(EVENT + 10), p.word(EVENT + 12)) != (1, 14, 0xFB6A):
        raise ValueError("Expected the current at marker 72")
    p.d = EVENT
    p.run(0x39BB61)
    if (p.word(OWNER), p.word(EVENT), p.word(UPPER + 10), p.word(LOWER + 10)) != (513, 513, 0x111A, 0x121A):
        raise ValueError("Expected both initialized motors and the active current")
    p.put(0x1E5D, 3776, 2)
    p.put(0x1E60, 1024, 2)
    p.put(0x1F2B, 1)
    return p


def visit(p, t, buttons):
    """Freeze camera controllers and assume drained queues between actor passes."""
    p.d = 0
    p.put(0x09CB, t)
    p.put(0x09CC, t - 1)
    p.put(0xA8, buttons, 2)
    p.run(0x00E49E)
    p.put(0xA4, 0, 2)
    p.put(0xA6, 0, 2)
    for a in (0x09D3, *range(0xE8, 0xEE)):
        p.put(a, 0)
    p.run(0x00D96E, stop=(0x00DA30,), limit=35000)
    if (p.pc, p.m, p.ix, p.db) != (0x00DA30, 8, 8, 6):
        raise ValueError("Unexpected event scan exit")


def run_pair(p, x):
    """Run all shots and both receivers. Project only the two far shots to comparison rows."""
    histories = {name: [] for name, *_ in WINDOWS}
    milestones = []
    for t in range(1, 63):
        visit(p, t, DASH if t == 1 else SHOT if t in (14, 46) else 0)
        if t == 1 and p.byte(0x09DA) != 0x2C:
            raise AssertionError("Boarding request was not consumed")
        if t in (14, 46):
            ux, uy = (x + 19, 1152) if t == 14 else (x + 64, 1163)
            slot = 0x1118 if t == 14 else 0x1158
            if ((p.word(0x0CCD), p.word(0x0CD0)) != (ux, uy) or p.trace.count(0x03A323) != 2 or
                    p.word(slot - 64 + 10) != 0x124 or p.word(slot + 10) != 0x24 or
                    p.word(slot + 5) != ux + 28 or p.word(slot + 8) != uy - 2):
                raise AssertionError("Expected a fresh near and far volley")
        for name, first, last, target, slot, bit in WINDOWS:
            if first <= t <= last:
                histories[name].append([
                    t, p.word(slot + 5) * 256 + p.byte(slot + 4), p.word(slot + 8) * 256 + p.byte(slot + 7),
                    p.byte(slot + 1), p.byte(target + 39) & 127, p.byte(target + 1), p.byte(target + 2),
                    int(bool(p.byte(0x1FE0) & bit)), p.byte(target + 54), p.byte(0x7EFB6A)])
        if 0x07BA49 in p.trace:
            ordered = [0x00DB9F, 0x00DCC0, 0x04CEDC, 0x04CF0E, 0x07BA49, 0x00DB07, 0x39BB61]
            if ([pc for pc in p.trace if pc in ordered] != ordered or p.byte(0x1F2F) != 36 or
                    p.word(p.word(0x1F30) + 32) != 0xBBF2):
                raise AssertionError("Expected the original weapon damage path before the current pass")
            milestones.append((t, "hit", p.word(0x1F30), p.byte(0x1FE0)))
        if 0x07BA80 in p.trace:
            if p.trace.index(0x07BA80) >= p.trace.index(0x39BB61):
                raise AssertionError("The new destruction bit must precede the event pass")
            milestones.append((t, "signal", p.byte(0x1FE0), p.word(EVENT)))
        if 0x07BA9F in p.trace:
            if 0x02C411 not in p.trace:
                raise AssertionError("Expected the foreground request")
            milestones.append((t, "patch", p.word(0xA6), p.byte(0x1FE0)))
    return histories, milestones


def current_motor_windows(image):
    base = foreground(image, 4, 4)
    result = {}
    for suffix, x in ROUTES:
        windows, _ = run_pair(armed(base, x), x)
        result.update({name + suffix: rows for name, rows in windows.items()})
    return result


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires X3 USA")
class CurrentMotors(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X3")
        cls.base = foreground(cls.image, 4, 4)

    def test_the_checkpoint_retains_the_group_at_the_inclusive_lower_bound(self):
        p = checkpoint.load_stage(self.image, 1, stage=4)
        p.put(0x7EFFC0, 0x8040, 2)
        p.put(0x7EFFC2, 0x20)
        checkpoint.ready(p)
        for t in range(3):
            p.put(0xA8, 0x0100, 2)
            checkpoint.scene(p, t)
            self.assertEqual((p.word(0x1E5D), p.word(0x1E60)), (2304, 512))
            self.assertEqual((p.word(OWNER + 16 + 10), p.word(OWNER + 16 + 12)), (0x030C, 0xFAD4))
            self.assertEqual((p.word(LOWER), p.word(UPPER)), ((1, 0), (513, 1), (513, 513))[t])
            self.assertIn(0x03C81A if t == 2 else 0x03C83D, p.trace)
        self.assertEqual((p.word(LOWER + 8), p.word(UPPER + 8)), (1184, 1120))
        self.assertEqual(p.word(OWNER + 16), 0x0201)

    def test_isolated_column_direction_changes_the_first_range_test(self):
        for right in (False, True):
            p = deepcopy(self.base)
            group(p, right)
            self.assertEqual(p.word(OWNER), 0x0201 if right else 0x0401)
            for slot, row, y in ((LOWER, 18, 1184), (UPPER, 17, 1120)):
                self.assertEqual((p.word(slot), p.byte(slot + 11), p.word(slot + 5), p.word(slot + 8)),
                                 (0x0201, row, 4048, y))
                self.assertEqual((p.word(slot + 52), p.word(slot + 58), p.word(slot + 60)),
                                 (0xBE51 + row * 16, 0xBDED, 0))
                self.assertEqual((p.byte(slot + 39), p.byte(slot + 40)), (15, 12))
            p.d = OWNER
            p.run(0x03C7B3)
            expected = 0x0201 if right else 0
            self.assertEqual((p.word(OWNER), p.word(LOWER), p.word(UPPER)), (expected,) * 3)
            self.assertEqual(p.byte(0x7EFAD4), int(right))

    def test_both_frog_shots_hit_with_the_original_centers_and_have_independent_delays(self):
        for suffix, x in ROUTES:
            history, milestones = run_pair(armed(self.base, x), x)
            hit = 41 - (x - 3888)
            self.assertEqual(milestones, [
                (hit, "hit", 0x1118, 0), (hit + 1, "signal", 1, 513), (hit + 5, "patch", 104, 1),
                (57, "hit", 0x1158, 1), (58, "signal", 3, 0), (62, "patch", 104, 3)])
            for name, t, target_y, dx in (("upper", hit, 1120, 25), ("lower", 57, 1184, 24 - x + 3888)):
                rows = {r[0]: r for r in history[name]}
                self.assertEqual(rows[t - 1][3:8], [2, 15, 2, 0, 0])
                self.assertGreater(4048 - rows[t - 1][1] // 256, 25)
                self.assertEqual(4048 - rows[t][1] // 256, dx)
                self.assertLessEqual(abs(target_y - rows[t][2] // 256), 37)
                self.assertEqual(rows[t][3:9], [6, 0, 4, 0, 0, 0])
                for k in range(1, min(5, max(rows) - t + 1)):
                    self.assertEqual(rows[t + k][3:9], [0, 0, 4, 1, 1, 5 - k])
            self.assertEqual((history["lower"][11][-1], history["lower"][12][-1]), (1, 0))

    def test_omitting_either_pulse_leaves_the_other_half_active(self):
        start = armed(self.base, 3888)
        for pulses, expected in (((), 0), ((14,), 1), ((46,), 2)):
            p = deepcopy(start)
            for t in range(1, 63):
                visit(p, t, DASH if t == 1 else SHOT if t in pulses else 0)
                self.assertNotIn(0x39BB78, p.trace)
                self.assertIn(0x39BBF2, p.trace)
            self.assertEqual((p.byte(0x1FE0), p.word(EVENT), p.byte(0x7EFB6A)), (expected, 513, 1))
            self.assertEqual((bool(p.word(UPPER)), bool(p.word(LOWER))), (14 not in pulses, 46 not in pulses))

    def test_the_two_damage_boxes_match_the_exported_motor_boundaries_and_rule(self):
        p = self.base
        self.assertEqual([p.byte(0x06BDED + i) for i in range(4)], [0, 0, 16, 32])
        self.assertEqual([p.byte(0x06BBF2 + i) for i in range(4)], [0, 0, 9, 5])
        damage = 0x06E4A5 + p.word(0x06E4A5 + 2 * 12) + 36
        self.assertEqual((damage, p.byte(damage)), (0x06E9F5, 16))
        with ZipFile(asm.ROOT / "XSharp.LevelSandbox/Assets/Levels/X3/04.xlevel") as archive:
            entities = json.loads(archive.read("entities/entities.json"))
        for label, y, bit in (("upper", 1120, 1), ("lower", 1184, 2)):
            name = label + "_current"
            motor, = [e for e in entities if e["Properties"].get("targetname") == name + "_motor"]
            props = motor["Properties"]
            self.assertEqual((int(props["origin"]["x"]), int(props["origin"]["y"])), (4048, y))
            self.assertEqual((props["Bounds"]["mins"], props["Bounds"]["maxs"]),
                             (dict(x="-16", y="-32"), dict(x="16", y="32")))
            self.assertEqual((props["StartingHealth"], props["DestructionMask"], props["SpawnWithGroup"]), (15, bit, True))
            self.assertIn("ride_armor:frog", props["AcceptedWeapons"].split(","))
            self.assertIn("ride_armor:frog=16", props["WeaponDamage"].split(";"))
            calls = [out for out in motor["Outputs"] if out["output"] == "OnBreak"]
            self.assertEqual([(o["target"], o["input"]) for o in calls], [(name, "Disable"), (name + "_motor_patch", "Apply")])
            self.assertAlmostEqual(float(calls[1]["delay"]) * 60, 4)


if __name__ == "__main__":
    unittest.main()
