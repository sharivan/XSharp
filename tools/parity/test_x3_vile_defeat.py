"""X3 USA. Vile's two armor handoffs, the finishing column and the fortress exit.

The fixed rooms and player targets match the controller scenarios. Count CPU
visits from each lethal hit independently. The armor case supplies black
palette ranges and admits every resource job. The pilot case follows both
window and resource jobs, using the independently verified status schedule
for slot $20. There is no full-room or PPU simulation.
"""
from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
import native_placements as placements
from test_x3_bank01_pickups import foreground
from test_x3_banks3c_3f import PALETTE_PHASES
from test_x3_boot_tail import Retired
from test_x3_boss_defeat import BODY, pack_first, player_visit
from test_x3_doppler_defeat import actor_pass
from test_x3_maoh_exit import MaohText


PILOT = BODY + 64
ROOMS = {9: (31, 0x49, 2048, 50), 14: (90, 0x63, 4864, 120)}


def room(image, stage):
    index, selector, x, target = ROOMS[stage]
    marker = placements.decode_directory(image, placements.DIRECTORIES["X3"])[stage][2][index]
    if (marker.kind, marker.selector, marker.parameter, marker.x, marker.y) != (3, selector, 0, x + 160, 640):
        raise ValueError("Unexpected Vile armor marker")
    p = foreground(image, stage, stage)
    p.s = p.word(0x068067)
    for slot in (0x10, 0x30, 0x60):
        p.put(0x36 + slot, p.word(0x068067 + slot // 8), 2)
    p.run(0x008016, stop=(0x008047,), limit=6000)
    for a, v in ((BODY, 1), (BODY + 10, selector), (BODY + 5, marker.x), (BODY + 8, marker.y),
                 (0x09D8, 0x0201), (0x09DD, x + target), (0x09E0, 687), (0x09F8, 0xB404),
                 (0x1E5D, x), (0x1E60, 512), (0xC1, 0x1313)):
        p.put(a, v, 2)
    for a, v in ((0x09FF, 16), (0x1FB2, 0x11), (0xD2, 4), (0x0A03, 4), (0x09F6, 64), (0x1F18, 6)):
        p.put(a, v)
    return p


def overlap(p, slot, column, *, clock=0, hp=1):
    """Set the weapon column on a single centered pellet rectangle."""
    if p.byte(0x0A7B) & 128:
        player_visit(p)
    for a in range(0x10D8, 0x1118, 2):
        p.put(a, 0, 2)
    for a, v in ((0x10D8, 0x0201), (0x10DD, p.word(slot + 5)), (0x10E0, p.word(slot + 8)),
                 (0x10F2, 0x0600), (0x10F8, 0xB7FB)):
        p.put(a, v, 2)
    for a, v in ((slot + 39, hp), (0x10E2, column), (0x10E9, 0x44)):
        p.put(a, v)
    actor_pass(p, clock)


def next_visit(p, tick):
    p.d = 0
    if p.word(0xA4) or p.word(0xA6):
        p.run(0x7E2239, stop=(0x7E22CC,), limit=10000)
    request = None
    if p.byte(0x0A7B) & 128:
        request = p.byte(0x0A7B), player_visit(p)
    actor_pass(p, tick)
    return request


def admit(p, visit):
    """Let the active resource or text job start after the current owner pass."""
    slot = 0x10 if p.byte(0x40) else 0x30
    job = p.word(0x32 + slot)
    if (slot, job) not in ((0x10, 0xB1FC), (0x30, 0xE624)):
        raise ValueError("Unexpected Vile job")

    def sync():
        # The scheduler increments the counter after the grant.
        p.put(0x09CB, p.byte(0x09CB) - 1)

    def between():
        visit()
        sync()

    q = MaohText(p, 0, between)
    q.isolated = slot
    sync()
    q.run(0x0080FB, stop=Retired(q), limit=250000)
    if q.s != p.word(0x36 + slot):
        raise ValueError("Wrong stack on retirement")
    return job, q.admissions, p.byte(0x1F18), p.byte(0x1F46)


def vile_armor_handoff(image, stage, *, snapshot=None):
    """Return rows from t=0 armor hit until the last pilot fill visit inclusive.

    Run the stage-9 repeat entrance with the player at (50,175), or stage-14
    entrance with (120,175) and the initial effect pool reserved so that its
    introductory text is omitted. The first combat action receives a lethal
    pellet. Clock zero is supplied at that hit and both clocks advance together.
    Keep armor effects allocated without advancing them. Only the body, rider,
    control requests and resource jobs are relevant here.

    Each row holds room-relative x,y in 1/256 pixels, nonnegative downwards
    for y. Pilot marks the visual change to group $77. Fighting marks the
    first completed refill. Wreck is the active $49 countdown. An optional
    snapshot callback receives the final CPU for follow-up contact cases.
    """
    p = room(image, stage)
    pilot = PILOT if stage == 9 else BODY
    if stage == 14:
        for a in range(0x1818, 0x1D18, 32):
            p.put(a + 1, 1)
    for intro in range(1, 301):
        next_visit(p, intro)
        if stage == 14 and 0x05AC1E in p.trace:
            if 0x02FCCE in p.trace:
                raise AssertionError("Expected blocked introductory text")
            for a in range(0x1818, 0x1D18, 32):
                p.put(a + 1, 0)
        if p.byte(BODY + 1) == 2:
            break
    else:
        raise AssertionError("Missing armor combat")
    overlap(p, BODY, 0)
    if 0x04CF5C not in p.trace or p.word(BODY) != 0x0401:
        raise AssertionError("Missing armor hit")
    p.put(0x10D8, 0, 2)
    result = dict(rows=[], jobs=[], controls=[], events=[], arrival=intro, blocking=[], armor_smoke=[],
                  color_steps=[], color_samples=[], widths=[])
    t = 0

    def observe():
        group = p.byte(pilot + 22)
        fighting = p.word(pilot + 10) == 0x0261 and p.byte(pilot + 1) == 2
        x = 256 * (p.word(pilot + 5) - p.word(0x1E5D)) + p.byte(pilot + 4)
        y = 256 * (p.word(pilot + 8) - 512) + p.byte(pilot + 7)
        result["rows"].append(dict(tick=t, x=x, y=y, pilot=group == 0x77, fighting=fighting,
                                   fill=(p.byte(pilot + 39) & 127) if p.word(pilot + 10) == 0x0261 else 0,
                                   wreck=p.byte(BODY + 57) if stage == 9 and p.byte(BODY) else 0,
                                   group=group, pose=p.byte(pilot + 23) & 127))
        if 0x05A3C7 in p.trace and p.byte(pilot + 43) & 7:
            result["blocking"].append((t, p.byte(pilot + 43), p.word(pilot + 26)))
        if 0x04D6AE in p.trace:
            result["armor_smoke"].append(t)
        if stage == 14:
            if 0x02E224 in p.trace:
                result["color_steps"].append((t, p.byte(0x1F57)))
            if t in (1, 311, 312, 320, 321, 328, 568, 576):
                # Two row edge samples, the command target and the first two
                # colors of the second palette. Keep values internal to the test.
                samples = (0x320, 0x3FE, 0x7FC960, 0x480, 0x482, 0x7FCAC0, 0x7FCAC2)
                result["color_samples"].append((t, *(p.word(a) for a in samples)))
            if t <= 2:
                for ins in p.executed.values():
                    if ins.bus in (0x05AF51, 0x05AF56, 0x05AF7B):
                        result["widths"].append((t, ins.bus, ins.m, ins.x))
        for pc in (0x0795EA, 0x05A35A, 0x05A398, 0x05A3D3, 0x05A3F2, 0x07970C, 0x05A433, 0x05A440,
                   0x05AC9D, 0x05AF16, 0x05AF73, 0x05AFC2, 0x05AFE2, 0x05B010, 0x05A494, 0x05A4FA):
            if pc in p.trace:
                result["events"].append((t, pc))

    def visit():
        nonlocal t
        t += 1
        request = next_visit(p, t)
        if request:
            result["controls"].append((t, *request))
        observe()
        if t > 800:
            raise AssertionError("Unfinished pilot handoff")

    observe()
    while not result["rows"][-1]["fighting"]:
        visit()
        if p.byte(0x40):
            result["jobs"].append((t, *admit(p, visit)))
    if snapshot:
        snapshot(p)
    return result


def pilot_result(p, column, *, clock=0, withdrawal_start=None):
    """Count from the next, independently supplied pilot hit until removal.

    Keep all three paths distinct. Release the two slot-$20 status bytes on
    their measured schedule, without replaying the color worker here. Run
    effect records, text and the final stage-9 set, including the map edits.
    """
    slot = PILOT if p.byte(0x1FAE) == 9 else BODY
    overlap(p, slot, column, clock=clock)
    if 0x04CF5C not in p.trace or p.byte(slot + 1) != 4:
        raise AssertionError("Missing lethal pilot contact")
    order = [pc for pc in p.trace if pc in (0x04B967, 0x04CB74, 0x04CF5C, 0x02D636, 0x04B94A)]
    result = dict(order=order, steps=[], controls=[], jobs=[], window=[], opening=[], sequence=[],
                  moving=[], bursts=[], submissions=[], flags=[], retreat=[], rows=[])
    result["first"] = (p.byte(0x1F2F), p.byte(slot + 60), p.word(slot + 20),
                       p.byte(slot + 15), p.byte(slot + 19), pack_first(p))
    t = 0
    previous = 0
    phases = dict(PALETTE_PHASES)

    def visit():
        nonlocal t, previous
        t += 1
        if "posted" in result and t - result["posted"] in phases:
            phase = phases[t - result["posted"]]
            p.put(0x58, phase)
            if phase == 255:
                p.put(0x50, 0)
        request = next_visit(p, t + clock)
        if request:
            result["controls"].append((t, *request))
        phase = p.byte(slot + 58)
        if phase != previous:
            result["steps"].append((t, phase, p.byte(slot + 57)))
            previous = phase
        if p.byte(0xEC):
            if p.byte(0xEC) != 1 or p.word(0x800) != slot:
                raise AssertionError("Unexpected pilot submission")
            result["submissions"].append(t)
        if withdrawal_start and 0x05A9B2 in p.trace:
            withdrawal_start(deepcopy(p))
        if 0x05A9CB in p.trace:
            result["retreat"].append((t, p.word(slot + 8) - 512, p.byte(slot + 57), p.word(slot + 59)))
        if 0x05A965 in p.trace or 0x05AA0B in p.trace:
            result["flags"].append((t, p.byte(0x1FD8)))
        if 0x05AAD1 in p.trace:
            cells = [a for a, v in p.writes if 0x7E2800 <= a < 0x7EE800 and not a & 1]
            result["opening"].append((t, [(a, p.word(a)) for a in cells], p.word(0xA6)))
        if 0x01804A in p.trace:
            result["rows"].append((t, p.word(0x440)))
        for pc in (0x3FE1E5, 0x3FE2BA, 0x3FE23D, 0x3FE25F, 0x3FE28B):
            if pc in p.trace:
                result["sequence"].append((t, pc))
        if 0x3FE21B in p.trace:
            result["posted"] = t
            if (p.word(0x50), p.word(0x52)) != (0x0101, 0x96F6):
                raise AssertionError("Wrong death job")
        if 0x3FE303 in p.trace:
            result["moving"].append(t)
            if len(result["moving"]) == 1 and 0x3FE30E not in p.trace:
                raise AssertionError("First moving smoke not allocated")
        if 0x3FE38F in p.trace:
            result["bursts"].append(t)
        if t == 1:
            result["second"] = (p.word(0x1F1F), p.word(slot + 20), p.byte(slot + 15),
                                p.byte(slot + 19), pack_first(p))
        p.d = 0
        p.run(0x00DA16, stop=(0x00DA23,), limit=30000)
        for pc in (0x02FB10, 0x02FB21, 0x02FB52, 0x02FB9D):
            if pc in p.trace:
                result["window"].append((t, pc))
        if t > 1200:
            raise ValueError("Unfinished pilot outcome")

    while p.byte(slot):
        visit()
        if p.byte(0x40) or p.byte(0x60):
            result["jobs"].append((t, *admit(p, visit)))
    result["end"] = (t, p.byte(0x1FD8), p.byte(0x1FAF), p.byte(0x1F36), p.byte(0x0A7B))
    p.d = 0
    p.run(0x009C5D)
    result["player"] = (t + 1, player_visit(p), t + 2, player_visit(p), 0x049D12 in p.trace)
    return result


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires the X3 USA image")
class X3VileDefeatTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X3")

    def check_fill(self, result, start, group_start):
        rows = result["rows"]
        self.assertEqual(len(rows), start + 67)
        self.assertEqual(result["controls"], [(1, 0x9E, 0x041E)])
        for t, r in enumerate(rows):
            with self.subTest(fill=t):
                self.assertEqual((r["tick"], r["pilot"], r["fighting"]), (t, t >= group_start, t == start + 66))
                self.assertEqual(r["fill"], min(32, max(0, (t - start) // 2)))

    def check_column(self, state, slot):
        before = state.word(slot + 60)
        for column in (0x00, 0x09, 0x0A, 0x0B, 0x12, 0x13, 0x14, 0x1B, 0x1C):
            with self.subTest(slot=slot, column=column):
                p = deepcopy(state)
                overlap(p, slot, column)
                self.assertEqual(p.byte(0x1F2F), column)
                if column in (9, 0x1B):
                    self.assertIn(0x04CF19, p.trace)
                    self.assertNotIn(0x05A553, p.trace)
                    self.assertEqual((p.word(slot), p.byte(slot + 39), p.word(slot + 60)), (0x201, 1, before))
                    continue
                lethal = column in (0x0A, 0x0B, 0x13, 0x14, 0x1C)
                self.assertIn(0x05A56E if lethal else 0x05A56A, p.trace)
                self.assertEqual((p.word(slot), p.byte(slot + 39), p.word(slot + 60)),
                                 (0x401, 128, before + 1 if lethal else before & 0xFF00))
                self.assertEqual((p.byte(slot + 58), p.word(slot + 26), p.word(slot + 28)), (0, 0, 0))
                next_visit(p, 1)
                next_visit(p, 2)
                self.assertIn(0x05A922 if slot == BODY or lethal else 0x05A90C, p.trace)
        p = deepcopy(state)
        overlap(p, slot, 0, hp=2)
        self.assertIn(0x05A53F, p.trace)
        self.assertEqual((p.word(slot), p.byte(slot + 39), p.byte(slot + 55), p.word(slot + 60)),
                         (0x201, 0x81, 60, before))

    def check_images(self, result, column, latch):
        self.assertEqual(result["order"], [0x04B967, 0x04CB74, 0x04CF5C, 0x02D636, 0x04B94A])
        self.assertEqual(result["first"], (column, latch, 0xBF09, 0, 19, 0x10E73E))
        self.assertEqual(result["second"], (0, 0xBEFC, 128, 255, 0x10E73E))

    def check_destroyed(self, result, stage):
        self.check_images(result, 0x0A if stage == 9 else 0, 0x19 if stage == 9 else 0)
        steps = [(1, 2, 30), (31, 4, 0), (250, 6, 0), (251, 8, 0), (894, 10, 30)]
        jobs = [(122, 0xE624, 78, 7 if stage == 9 else 8, 0x1B)]
        if stage == 9:
            steps.append((924, 12, 255))
            jobs.append((924, 0xB1FC, 11, 3, 0x1B))
        self.assertEqual(result["steps"], steps)
        self.assertEqual(result["jobs"], jobs)
        self.assertEqual(result["window"], [(122, 0x02FB10), (200, 0x02FB21), (249, 0x02FB52), (250, 0x02FB9D)])
        self.assertEqual(result["controls"], [(1, 0x9E, 0x041E), (253, 0x98, 0x18), (313, 0x9E, 0x041E)])
        self.assertEqual(result["sequence"], [(252, 0x3FE1E5), (312, 0x3FE2BA), (802, 0x3FE23D),
                                              (834, 0x3FE25F), (894, 0x3FE28B)])
        self.assertEqual(result["posted"], 313)
        self.assertEqual(result["submissions"], list(range(1, 802)))
        self.assertEqual(result["moving"], list(range(316, 557, 4)))
        self.assertEqual(result["bursts"], [*range(314, 378, 16), *range(378, 476, 14),
                                            *range(476, 560, 12), *range(560, 801, 10)])
        self.assertEqual(result["retreat"], [])

    def check_gate(self, result, start, flags):
        self.assertEqual(result["opening"], [(start, [(0x7E3E80, 0x13C), (0x7E3E60, 0x12C), (0x7E3E40, 0x11C),
                                                      (0x7E3C9E, 0), (0x7E3C7E, 0), (0x7E3C5E, 0)], 96)])
        self.assertEqual(result["end"], (start + 11, flags, 0, 0, 0x80))
        self.assertEqual(result["player"], (start + 12, 0x200, start + 13, 0x200, False))

    def check_withdrawal(self, state):
        start = []
        r = pilot_result(deepcopy(state), 0, withdrawal_start=start.append)
        self.check_images(r, 0, 0)
        self.assertEqual(r["steps"], [(1, 2, 30), (31, 4, 79), (110, 6, 0),
                                      (111, 8, 1), (150, 10, 32), (151, 12, 255)])
        self.assertEqual(r["jobs"], [(151, 0xB1FC, 11, 3, 0)])
        self.assertEqual(r["flags"], [(151, 0x20)])
        self.assertEqual(r["controls"], [(1, 0x9E, 0x041E)])
        self.assertEqual([r[k] for k in ("window", "rows", "moving", "bursts", "sequence")], [[]] * 5)
        self.assertNotIn("posted", r)
        self.assertEqual(r["retreat"][:2], [(112, 166, 2, 1), (113, 170, 2, 3)])
        self.assertEqual(r["retreat"][-2:], [(149, 384, 32, 217), (150, -50, 32, 217)])
        self.check_gate(r, 151, 32)
        shifted = pilot_result(deepcopy(state), 0, clock=1)
        self.assertEqual(shifted["retreat"][:2], [(112, 169, 1, 2), (113, 165, 1, 2)])
        self.assertEqual(shifted["retreat"][-1], (157, -54, 32, 221))
        self.check_gate(shifted, 158, 32)
        # Isolate only the oscillator from the t=111 snapshot. Distance high
        # aliases the latch that the dispatcher reads on every visit.
        self.assertEqual(len(start), 1)
        self.assertEqual((start[0].word(PILOT + 59), start[0].byte(PILOT + 58)), (1, 8))
        for phase, (stop, distance) in enumerate(((150, 217), (157, 221), (156, 220), (155, 220),
                                                  (154, 219), (153, 219), (152, 218), (151, 218))):
            with self.subTest(shift=phase):
                p = deepcopy(start[0])
                for t in range(112, stop + 1):
                    next_visit(p, t + phase)
                    self.assertIn(0x05A9CB, p.trace)
                    self.assertEqual(p.byte(PILOT + 58), 8 if t < stop else 10)
                    self.assertEqual(p.byte(PILOT + 60), 0)
                self.assertEqual((p.word(PILOT + 59), p.word(PILOT + 8) - 512), (distance, 167 - distance))

    def check_terrain_and_window_pressure(self, state):
        p = deepcopy(state)
        overlap(p, PILOT, 0x0A)
        # Controlled airborne flag on an otherwise grounded lethal hit.
        p.put(PILOT + 47, 1)
        p.put(PILOT + 8, 648, 2)
        for t in range(1, 17):
            next_visit(p, t)
            self.assertIn(0x05A8CE, p.trace)
            self.assertEqual((p.byte(PILOT + 47), p.byte(PILOT + 58)), (1, 0) if t < 16 else (0, 2))
        self.assertEqual((p.word(PILOT + 8), p.byte(PILOT + 43), p.byte(PILOT + 57)), (679, 4, 30))
        p = deepcopy(state)
        overlap(p, PILOT, 0x0A)
        for a in range(0x1818, 0x1D18, 32):
            p.put(a + 1, 1)
        for t in range(1, 35):
            next_visit(p, t)
            self.assertEqual(0x02FCB1 in p.trace, t == 31)
            self.assertEqual(p.byte(0x1F3F), 0)
            if t == 31:
                p.put(0x1818, 0, 2)
            if t >= 31:
                self.assertEqual(p.byte(PILOT + 58), min(8, 4 + 2 * (t - 31)))
        self.assertEqual((p.word(0x1818), p.byte(0x1FD8)), (0, 0x10))
        self.assertIn(0x3FE1E5, p.trace)

    def test_fortress_rider_side_and_floor_contacts_then_refill_and_pilot_routes(self):
        captured = []
        h = vile_armor_handoff(self.image, 9, snapshot=captured.append)
        self.assertEqual(h["arrival"], 249)
        self.assertEqual(h["events"], [(0, 0x0795EA), (0, 0x05A35A), (1, 0x05A398), (49, 0x05A3D3),
                                       (54, 0x05A3F2), (96, 0x07970C), (114, 0x05A433), (122, 0x05A440),
                                       (123, 0x05A494), (189, 0x05A4FA)])
        self.assertEqual(h["armor_smoke"], list(range(8, 96, 8)))
        self.assertEqual(h["jobs"], [(114, 0xB1FC, 8, 7, 0)])
        self.assertEqual(h["blocking"], [(t, 1, 256) for t in range(31, 49)] + [(49, 5, 256)])
        self.check_fill(h, 123, 123)
        for t, r in enumerate(h["rows"]):
            k = max(0, t - 1)
            y = 160 * 256 - 1536 * k + 32 * k * (k + 1) if t < 49 else 167 * 256
            group = 0x75 if t < 54 else 0x76 if t < 123 else 0x77
            pose = 47 if t < 49 else 48 if t == 49 else 49 if t < 52 else 50 if t < 54 else 0
            self.assertEqual((r["x"], r["y"], r["group"], r["pose"], r["wreck"]),
                             (min(221, 192 + k) * 256, y, group, pose, max(0, 96 - t)), t)
        state = captured[0]
        self.assertEqual((state.word(PILOT + 60), state.word(0x1F1F)), (BODY, PILOT))
        self.check_column(state, PILOT)
        self.check_terrain_and_window_pressure(state)
        self.check_withdrawal(state)
        result = pilot_result(state, 0x0A)
        self.check_destroyed(result, 9)
        self.assertEqual(result["flags"], [(251, 0x10), (924, 0x30)])
        self.assertEqual(result["rows"], [(924, 0x3DF2)])
        self.check_gate(result, 924, 48)

    def test_second_doppler_armor_two_color_gates_and_pilot_victory(self):
        captured = []
        h = vile_armor_handoff(self.image, 14, snapshot=captured.append)
        self.assertEqual(h["arrival"], 131)
        self.assertEqual(h["events"], [(0, 0x05AC9D), (1, 0x05AF16), (313, 0x05AF73), (321, 0x05AFC2),
                                       (577, 0x05AFE2), (607, 0x05B010), (608, 0x05A494), (674, 0x05A4FA)])
        self.assertEqual(h["armor_smoke"], list(range(8, 313, 8)))
        self.assertEqual(h["jobs"], [(313, 0xB1FC, 8, 8, 0)])
        self.assertEqual(h["blocking"], [])
        self.assertEqual(h["widths"], [(1, 0x05AF51, 8, 16), (1, 0x05AF7B, 8, 16),
                                       (2, 0x05AF56, 8, 8), (2, 0x05AF7B, 8, 8)])
        self.assertEqual(h["color_steps"], [(t, 3 if t in (312, 576) else 0)
                                             for t in (*range(64, 313, 8), *range(328, 577, 8))])
        white = 0x7FFF
        self.assertEqual(h["color_samples"], [
            (1, 0, 0, white, 0, 0, white, white),
            (311, white, white, white, white, white, white, white),
            (312, white, white, white, white, white, white, white),
            (320, white, white, white, 0x4A0D, 0x34E6, white, white),
            (321, white, white, 0, 0x4A0D, white, 0x4A0D, 0x34E6),
            (328, 0x7BDE, 0x7BDE, 0, 0x4A0D, 0x7BDE, 0x4A0D, 0x34E6),
            (568, 0, 0, 0, 0x4A0D, 0x34E6, 0x4A0D, 0x34E6),
            (576, 0, 0, 0, 0x4A0D, 0x34E6, 0x4A0D, 0x34E6)])
        self.check_fill(h, 608, 321)
        for t, r in enumerate(h["rows"]):
            self.assertEqual((r["x"], r["y"], r["group"], r["pose"], r["wreck"]),
                             (192 * 256, (152 if t < 321 else 168) * 256, 0x9C if t < 321 else 0x77, 0, 0), t)
        state = captured[0]
        self.assertEqual((state.word(BODY + 60), state.word(0x1F1F)), (0, BODY))
        self.check_column(state, BODY)
        result = pilot_result(state, 0)
        self.check_destroyed(result, 14)
        self.assertEqual([result[k] for k in ("flags", "rows", "opening")], [[], [], []])
        self.assertEqual(result["end"], (924, 0, 2, 1, 0))
        self.assertEqual(result["player"], (925, 0x1A, 926, 0x041A, True))

    def test_releasing_all_headers_after_the_single_failed_rider_request_leaves_a_wreck_only(self):
        p = room(self.image, 9)
        p.d = BODY
        p.run(0x079474)
        for a in range(PILOT, 0x10D8, 64):
            p.put(a + 1, 1)
        one = deepcopy(p)
        one.put(0x1099, 0)
        one.run(0x079474)
        self.assertEqual(one.trace.count(0x02D8AC), 15)
        self.assertEqual((one.word(0x1098), one.word(0x10A2), one.word(0x10D4)), (1, 0x61, BODY))
        p.run(0x079474)
        self.assertEqual(p.trace.count(0x02D8AC), 15)
        self.assertNotIn(0x079764, p.trace)
        self.assertEqual((p.word(BODY + 1), p.word(0x1098), p.word(0x1F1F)), (0x0400, 0x0100, BODY))
        for a in range(PILOT, 0x10D8, 64):
            p.put(a + 1, 0)
        for t in range(3, 250):
            next_visit(p, t)
            self.assertNotIn(0x07975C, p.trace)
        self.assertEqual((p.word(BODY), p.word(PILOT)), (0x0201, 0))
        overlap(p, BODY, 0)
        self.assertIn(0x0795EA, p.trace)
        for t in range(1, 98):
            next_visit(p, t)
            self.assertEqual(0x07970C in p.trace, t == 96)
        self.assertFalse(any(p.word(a) for a in range(BODY, 0x10D8, 64)))
        self.assertEqual((p.word(0x1F1F), p.byte(0x1F5F), p.word(0x09DA), p.byte(0x0A7B)), (BODY, 1, 0x041E, 0))
