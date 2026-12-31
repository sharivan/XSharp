"""X1 Armored Armadillo, event $14. Visit counts start at one for stage entry.

The room fixtures use the original foreground, stage placement and terrain
helpers. They hold player and camera fixed, disable direct body contact, and
leave the allocated effect slots occupied. Device delivery, rendering and
concurrent actor updates are outside the probe.
"""
from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
import native_layouts as layouts
import native_placements as placements
from native_probe import Probe
from test_x1_bank81_effects import foreground
from test_x1_bank82_successors import motion, select


BOSS = 0x0E68
WEAPON = 0x1228
SHOT = 0x1428
EFFECT = 0x1928


def room(image, stage, seed=0):
    p = foreground(image, stage)
    p.put(0x0B95, layouts.pointer_rows(image, layouts.GAMES["X1"])[stage][3], 3)
    events = placements.decode_directory(image, placements.DIRECTORIES["X1"])[stage][2]
    event, = [r for r in events if (r.kind, r.selector) == (3, 20)]
    p.put(BOSS, 1)
    p.put(BOSS + 10, 20)
    for address, value in ((BOSS + 5, event.x), (BOSS + 8, event.y), (0x0BAD, event.x - 56),
                           (0x0BB0, event.y), (0x1E4D, event.x - 128), (0x1E50, event.y - 16), (0x0BA6, seed)):
        p.put(address, value, 2)
    p.put(0x0BCF, 16)
    p.put(0x0C32, 1)
    return p


def visit(p, tick=0, entry=0x80D546):
    select(p, BOSS)
    p.put(0x0B9C, tick & 255)
    p.run(entry, limit=30000)


def state(p):
    primary, action, sub = (p.byte(BOSS + offset) for offset in (1, 2, 3))
    if not p.byte(BOSS):
        return "Retired"
    if primary == 0:
        return "Delay" if action else "Admission"
    if primary == 2:
        return ("Drop", "Rebound", "Settle", "Fill", "Ready")[action // 2]
    return {0: ("Jump", "Curl", "BallDrop", "BallRebound", "Roll", "Ricochet", "Open", "Land"),
            2: ("VolleyStart", "Volley", "VolleyGuard"),
            4: ("WaitStart", "Wait", "WaitGuard"),
            6: ("CounterStart", "Counter", "CounterRecovery")}[action][sub // 2]


def movement(p, prior, offset):
    # The integrators write the fraction and both integer bytes before
    # terrain can change either integer byte. No other movement in this path.
    writes = [value for addr, value in p.writes if BOSS + offset <= addr <= BOSS + offset + 2]
    if len(writes) < 3:
        return 0
    if not any(addr == BOSS + offset for addr, _ in p.writes):
        return 0
    return int.from_bytes(bytes(writes[:3]), "little") - prior


def armadillo_trace(image, stage=3, seed=0, visits=480):
    """No weapon input. X is rightward, screen Y is downward. Rates and
    attempted movement use upward Y as in ArmoredArmadilloControl. All use
    1/256 pixels. The first gameplay tick is odd. Contacts are translated to
    ArmoredArmadilloContacts and preserve floor before $83:B5DA clears it.
    """
    p = room(image, stage, seed)
    rows = []
    for tick in range(1, visits + 1):
        old_x, old_y, _, _ = motion(p, BOSS)
        old_state = state(p)
        visit(p, tick)
        x, y, vx, vy = motion(p, BOSS)
        contact = p.byte(BOSS + 43) if old_state == "BallRebound" else 0
        rolls = []
        for addr, value in p.writes:
            if addr == BOSS + 43:
                contact |= value
            if addr == 0x860BA6:
                rolls.append(value & 15)
        decision = 0
        for site in (0x83B4CD, 0x83B524, 0x83B647, 0x83B6B0):
            if site in p.trace:
                decision = rolls[p.trace[:p.trace.index(site)].count(0x849086) - 1]
        shake_x = p.byte(0x1E79) if 0x84A311 in p.trace else 0
        shake_y = p.byte(0x1E7A) if 0x84A333 in p.trace else 0
        # Identify the chosen ±16 displacement even if the effect pool is full.
        dx = dy = 0
        if 0x83B4C4 in p.trace:
            dx = -16 if 0x83B4B6 in p.trace else 16
        if 0x83B595 in p.trace:
            dx = -16 if 0x83B587 in p.trace else 16
        if 0x83B53A in p.trace or 0x83B56C in p.trace:
            dy = -16 if 0x83B55E in p.trace else 16
        rows.append(dict(visit=tick, state=state(p), x=x, y=y, vx=vx, vy=vy,
                         moveX=movement(p, old_x, 4), moveY=-movement(p, old_y, 7),
                         contacts=int(bool(contact & 3)) | ((contact & 12) >> 1),
                         probeTerrain=int(0x8491BE in p.trace), health=p.byte(BOSS + 39) & 127,
                         shotsLeft=p.byte(BOSS + 54), fired=int(0x83B6D2 in p.trace or 0x83B7D7 in p.trace),
                         decisionRoll=decision, draws=len(rolls), shakeX=shake_x, shakeY=shake_y,
                         impact=int(bool(dx or dy)), impactX=dx, impactY=dy))
    return rows


def ready(image, action=4, sub=2, *, seed=4, right=False, exposed=False):
    p = Probe(image, db=0x86, d=BOSS)
    for offset, value in ((0, 1), (1, 4), (2, action), (3, sub), (5, 128), (8, 112), (10, 20),
                          (14, 0x81), (17, 64 if right else 0), (30, 64), (38, 6), (39, 32),
                          (40, 11), (50, 1), (51, int(exposed)), (52, 30)):
        p.put(BOSS + offset, value)
    p.put(BOSS + 32, 0xC94F, 2)
    p.put(0x0BAD, 184 if right else 72)
    p.put(0x0BB0, 112)
    p.put(0x0BCF, 16)
    p.put(0x0C32, 1)
    p.put(0x0BA6, seed, 2)
    return p


def threat(p, slot, dx, dy=0):
    base = WEAPON + 64 * slot
    p.put(base, 1)
    p.put(base + 5, 128 + dx, 2)
    p.put(base + 8, 112 + dy, 2)
    p.put(base + 10, 1)
    p.put(base + 32, 0xBFAE, 2)


def reserve(p, base, free, count, stride):
    for index in range(count):
        p.put(base + stride * index, 0 if index in free else 0x100, 2)


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "Set XSHARP_TEST_ROM_X1 for X1 USA")
class ArmadilloVisits(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X1")
        cls.before_roll_impact = room(cls.image, 3)
        for tick in range(1, 360):
            visit(cls.before_roll_impact, tick)

    def test_both_placements_agree_through_the_first_volley(self):
        traces = [armadillo_trace(self.image, stage=stage) for stage in (3, 11)]
        for a, b in zip(*traces, strict=True):
            self.assertEqual((a["x"] - b["x"], a["y"] - b["y"]), (4864 * 256, 2048 * 256))
            self.assertEqual(dict(a, x=0, y=0), dict(b, x=0, y=0))
        rows = traces[0]
        changes = [(row["visit"], row["state"]) for i, row in enumerate(rows)
                   if i == 0 or row["state"] != rows[i - 1]["state"]]
        self.assertEqual(changes, [(1, "Delay"), (60, "Drop"), (95, "Rebound"), (127, "Settle"),
                                   (152, "Fill"), (275, "Ready"), (285, "Jump"), (286, "Curl"),
                                   (328, "BallDrop"), (329, "BallRebound"), (330, "Roll"),
                                   (360, "Open"), (399, "Land"), (424, "WaitStart"),
                                   (425, "Wait"), (455, "VolleyStart"), (456, "Volley")])
        self.assertEqual([r["health"] for r in rows], [min(32, max(0, (i - 211) // 2)) for i in range(1, 481)])
        self.assertEqual([(r["visit"], r["shakeY"]) for r in rows if r["shakeY"]], [(1, 60), (127, 8)])
        self.assertEqual(rows[59]["draws"], 36)
        self.assertEqual((rows[94]["moveY"], rows[94]["vy"]), (-2240, 1120))
        self.assertEqual((rows[329]["moveY"], rows[329]["contacts"], rows[329]["probeTerrain"]), (1402, 2, 0))
        self.assertEqual((rows[359]["impactX"], rows[359]["shakeX"], rows[359]["moveX"]), (-16, 0, -1536))
        self.assertEqual((rows[398]["contacts"], rows[398]["y"]), (2, 695706))
        self.assertEqual([(r["visit"], r["shotsLeft"]) for r in rows if r["fired"]], [(480, 3)])

    def test_clear_bit_retires_stage_actor_but_not_rematch(self):
        for stage in (3, 11):
            p = room(self.image, stage)
            p.put(0x1F86 + 2 * 3, 0x40)
            visit(p, 1)
            self.assertEqual(state(p), "Retired" if stage == 3 else "Delay")
            self.assertEqual((p.byte(0x1F23), p.byte(0x0BAA)), (1, 0) if stage == 3 else (0, 30))

    def test_delay_map_program_and_fill_marker_with_reversed_parity(self):
        p = room(self.image, 3)
        for tick in range(1, 287):
            visit(p, tick - 1)
            if tick == 60:
                self.assertEqual(p.trace.count(0x83BB38), 4)
                self.assertEqual(p.trace.count(0x848000), 1)
                self.assertEqual([p.byte(EFFECT + 32 * i + 10) for i in range(20)], ([43] * 4 + [34]) * 4)
                self.assertEqual(sum(0x7E2000 <= address < 0x7EA600 for address, _ in p.writes), 4)
            if tick == 152:
                self.assertEqual((p.word(0x1F0E), p.byte(BOSS + 39)), (BOSS, 0))
            if tick == 212:
                self.assertTrue(p.byte(BOSS + 15) & 128)
            if 212 <= tick <= 276:
                fill = max(0, (tick - 212) // 2)
                self.assertEqual(p.byte(BOSS + 39), (0x80 | fill) if fill else 0)
                self.assertEqual(0x83B2A4 in p.trace, tick >= 214 and tick % 2 == 0)
                if 0x83B2A4 in p.trace:
                    self.assertLess(p.trace.index(0x8088CD), p.trace.index(0x83B2AA))
                    self.assertEqual(p.word(0x0B72 + (2 * (fill - 1) % 32)), 12)
        self.assertEqual((state(p), p.word(BOSS + 49), p.byte(0x0BAA)), ("Jump", 0x100, 0))

    def test_rock_pool_pressure_changes_roll_decision_before_ricochet(self):
        for free, draws, nibble in ((0, 2, 15), (1, 4, 11), (4, 10, 4), (5, 10, 4)):
            p = deepcopy(self.before_roll_impact)
            reserve(p, EFFECT, range(free), 31, 32)
            p.put(0x0BA6, 0x0123, 2)
            p.put(0x1E78, 0)
            visit(p, 360)
            self.assertLess(p.trace.index(0x83BB38), p.trace.index(0x83B4C9))
            self.assertEqual((p.trace.count(0x849086), p.byte(0x0BA6) & 15), (draws, nibble))
            if nibble < 6:
                self.assertEqual((state(p), p.byte(0x1E78), *motion(p, BOSS)[2:]), ("Open", 0, 256, 1286))
                self.assertNotIn(0x84A311, p.trace)
                # Point back into the same wall on the first open visit.
                p.put(BOSS + 26, -256, 2)
                visit(p, 361)
                self.assertIn(0x83B5C6, p.trace)
                self.assertEqual((p.word(BOSS + 32), motion(p, BOSS)[2]), (0xC94F, 256))
            else:
                self.assertEqual((state(p), p.byte(0x1E78), *motion(p, BOSS)[2:]), ("Ricochet", 1, 1083, 1083))

    def test_rock_burst_uses_six_subtypes_for_three_poses(self):
        readers = {0x83BB62: (0x86C9D8, 8), 0x83BB79: (0x86C9EB, 16), 0x83BB8E: (0x86CA0B, 16),
                   0x83F95A: (0x86E025, 8), 0x83F977: (0x86E026, 8),
                   0x83F9AE: (0x86E027, 8), 0x83F972: (0x86E028, 8)}
        seen = {pc: set() for pc in readers}
        for seed in (*range(16), 0x123):
            p = deepcopy(self.before_roll_impact)
            p.put(0x0BA6, seed, 2)
            # Four earlier bursts remain in this actor-only fixture.
            first_slot = next(slot for slot in range(EFFECT, 0x1D08, 32) if not p.word(slot))
            self.assertEqual(first_slot, 0x1BA8)
            data, inputs = p._data, []

            def observe(name, mode, arg, pc):
                if pc in readers:
                    base, width = readers[pc]
                    self.assertEqual((name, p.db, p.m, p.ix), ("LDA", 0x86, width, 16))
                    self.assertEqual(p._effective(mode, arg), base + p.y)
                    seen[pc].add(p.y)
                    inputs.append((pc, p.y, p.p & 1))
                return data(name, mode, arg, pc)

            p._data = observe
            visit(p, 360)
            self.assertIn(0x83B4C4, p.trace)
            self.assertEqual(len(inputs), 12)
            self.assertEqual(p.trace.count(0x849086), 10)
            self.assertEqual(p.word(first_slot + 128 + 10), 0x0022)
            first = inputs[0][1] - 3
            self.assertIn(first, range(16))
            for i in range(4):
                slot = first_slot + i * 32
                (a, variant, _), (b, dx, carry), (c, dy, _) = inputs[3*i:3*i+3]
                self.assertEqual((a, b, c), (0x83BB62, 0x83BB79, 0x83BB8E))
                self.assertEqual((variant, carry), (first + 3 - i, (3 - i) & 1))
                subtype = 0x24 + variant % 6
                self.assertEqual((p.byte(slot+10), p.byte(slot+11)), (0x2B, subtype))
                vx, vy = p.word(0x86C9EB + dx), p.word(0x86CA0B + dy)
                speed = (-vx & 0xFFFF if carry else vx, vy)
                self.assertEqual((p.word(slot+26), p.word(slot+28)), speed)
                inputs_before = len(inputs)
                select(p, slot)
                p.run(0x80F522)
                self.assertEqual([k for _, k, _ in inputs[inputs_before:]], [4 * subtype] * 4)
                self.assertEqual((p.byte(slot+11), p.byte(slot+18), p.byte(slot+22)), (32*(i & 1), 0, 0x63))
                self.assertEqual((p.word(slot+26), p.word(slot+28)), speed)
                self.assertEqual(p.trace.count(0x849086), 0)
                table = 0xAF0000 | p.word(0xAFA000 + 3*0x63)
                self.assertEqual(table, 0xAFCE13)
                relative = p.word(table + 2 * (4 + variant % 3))
                self.assertEqual(p.word(slot + 20), (table + relative) & 0xFFFF)
            del p._data
        for pc in readers:
            expected = (range(19) if pc == 0x83BB62 else range(0, 32, 2)
                        if pc in (0x83BB79, 0x83BB8E) else range(144, 168, 4))
            self.assertEqual(seen[pc], set(expected), f"{pc:06X}")

    def test_ricochet_axes_and_floor_draw_before_rock_effects(self):
        p = deepcopy(self.before_roll_impact)
        p.put(0x0BA6, 9, 2)
        axes = []
        for tick in range(360, 422):
            p.put(0x1E78, 0)
            visit(p, tick)
            if p.byte(BOSS + 43):
                axes.append((tick, p.byte(BOSS + 43), p.byte(0x1E78), *motion(p, BOSS)[2:]))
        self.assertEqual(axes, [(360, 2, 1, 1083, 1083), (391, 8, 2, 1083, -1083), (406, 1, 1, -1083, -1083)])
        for seed, first in ((0x0100, 3), (0x0123, 6)):
            q = deepcopy(p)
            q.put(0x1E78, 0)
            q.put(0x0BA6, seed, 2)
            reserve(q, EFFECT, range(5), 31, 32)
            visit(q, 422)
            rolls = [v & 15 for a, v in q.writes if a == 0x860BA6]
            self.assertEqual((len(rolls), rolls[0]), (10, first))
            self.assertLess(q.trace.index(0x83B520), q.trace.index(0x83BB38))
            self.assertEqual((state(q), q.byte(0x1E78), *motion(q, BOSS)[2:]),
                             ("Open", 0, -256, 1286) if first < 6 else ("Ricochet", 2, -1083, 1083))

    def test_all_wait_bands_both_signs_and_forced_alternate(self):
        for gap, jumps in ((79, (5,)), (80, (1, 4, 11, 14)), (127, (1, 4, 11, 14)),
                           (128, (1, 2, 6, 8, 11, 12)), (256, (1, 2, 6, 8, 11, 12))):
            for sign in (-1, 1):
                for roll in range(16):
                    p = ready(self.image, seed=roll)
                    p.put(BOSS + 5, 512, 2)
                    p.put(0x0BAD, 512 + gap * sign, 2)
                    p.put(BOSS + 52, 1)
                    visit(p, entry=0x83B5F5)
                    jump = roll in jumps
                    self.assertEqual(state(p), "Jump" if jump else "VolleyStart")
                    self.assertEqual((p.byte(BOSS + 49), p.byte(BOSS + 50)), (0, 2) if jump else (2, 1))
                    self.assertEqual(p.trace.count(0x849086), 1)
                    if jump:
                        p.put(BOSS + 2, 4)
                        p.put(BOSS + 3, 2)
                        visit(p, entry=0x83B5F5)
                        self.assertEqual((state(p), p.word(BOSS + 49)), ("VolleyStart", 0x102))
                        self.assertNotIn(0x849086, p.trace)

    def test_first_claim_and_first_overlap_can_be_different(self):
        for seed in (3, 4):
            p = ready(self.image, seed=seed)
            threat(p, 0, 75)
            threat(p, 1, 0)
            visit(p)
            self.assertEqual((p.byte(WEAPON + 44), p.byte(WEAPON + 64 + 44)), (1, 0))
            self.assertEqual((p.byte(0x1F1D), p.word(0x1F1E)), (1, WEAPON + 64))
            self.assertEqual((p.byte(BOSS + 39), p.byte(BOSS + 52)), (0x9F, 29) if seed == 3 else (32, 30))
            self.assertEqual((p.byte(BOSS + 2), p.byte(BOSS + 3)), (8, 0) if seed == 3 else (6, 0))
            if seed == 4:
                self.assertEqual((p.byte(BOSS + 59), p.byte(BOSS + 60)), (1, 2))
                p.put(WEAPON, 0)
                p.put(WEAPON + 64, 0)
                visit(p)
                self.assertEqual((state(p), p.byte(BOSS + 55)), ("Counter", 128))

    def test_guard_window_strict_edges_and_wait_countdown(self):
        for dx, dy in ((79, 35), (-79, -35), (80, 0), (-80, 0), (0, 36), (0, -36)):
            p = ready(self.image)
            threat(p, 0, dx, dy)
            p.put(BOSS + 52, 1)
            visit(p, entry=0x83B5F5)
            eligible = abs(dx) < 80 and abs(dy) < 36
            self.assertEqual(p.byte(WEAPON + 44), int(eligible))
            if eligible:
                for i in range(1, 31):
                    visit(p, i, 0x83B5F5)
                    self.assertEqual((p.byte(BOSS + 52), p.byte(BOSS + 59)), (0, 30 - i))
                    self.assertEqual(0x83B69C in p.trace, i < 30)
                self.assertEqual((state(p), p.byte(BOSS + 55)), ("Wait", 0))
                visit(p, entry=0x83B5F5)
                self.assertEqual(state(p), "VolleyStart")

    def test_volley_counts_and_armed_and_exposed_script_markers(self):
        for seed in range(16):
            p = ready(self.image, 2, 0, seed=seed)
            visit(p, entry=0x83B69D)
            self.assertEqual(p.byte(BOSS + 54), 5 if seed == 15 else (4, 5, 4, 3)[seed & 3])
        for lost in (False, True):
            p = ready(self.image, 2, 0, seed=3, exposed=lost)
            reserve(p, SHOT, (), 8, 64)
            fires = []
            turns = []
            for tick in range(109):
                visit(p, tick, 0x83B69D)
                if 0x83B6D2 in p.trace:
                    fires.append((tick, p.byte(BOSS + 54)))
                    self.assertNotIn(0x8282D3, p.trace)
                    self.assertEqual(p.byte(0x0B72 + 2 * (len(fires) - 1)), 0x33)
                if 0x83B733 in p.trace:
                    turns.append(tick)
            self.assertEqual((fires, turns), ([(24, 2), (64, 1), (104, 0)], [28, 68, 108]))
            self.assertEqual(state(p), "WaitStart")

    def test_last_turn_can_enter_guard_even_after_choosing_wait(self):
        p = ready(self.image, 2, 0, seed=3)
        for tick in range(108):
            visit(p, tick, 0x83B69D)
        threat(p, 0, 75)
        p.put(0x0BA6, 4, 2)
        visit(p, 108, 0x83B69D)
        self.assertLess(p.trace.index(0x83B73D), p.trace.index(0x83B748))
        self.assertEqual((state(p), p.byte(BOSS + 54), p.byte(BOSS + 59)), ("VolleyGuard", 0, 30))

    def test_straight_shot_and_optional_effect_use_distinct_pools(self):
        for right in (False, True):
            for flash in (False, True):
                p = ready(self.image, 2, 0, seed=0, right=right)
                reserve(p, SHOT, (2,), 8, 64)
                reserve(p, EFFECT, (30,) if flash else (), 31, 32)
                slot = SHOT + 2 * 64
                p.put(slot + 4, 91)
                p.put(slot + 7, 123)
                for tick in range(25):
                    visit(p, tick, 0x83B69D)
                sign = 1 if right else -1
                self.assertEqual((p.word(slot + 10), p.byte(slot + 17)), (4, 64 if right else 0))
                self.assertEqual((p.word(slot + 5), p.word(slot + 8)), (128 + 15 * sign, 98))
                self.assertEqual((p.byte(0x0B72), p.trace.count(0x8282D3)), (0x33, 1))
                if flash:
                    last = EFFECT + 30 * 32
                    self.assertEqual((p.word(last + 10), p.word(last + 5), p.word(last + 8)), (0x0F10, 128, 112))
                select(p, slot)
                p.run(0x80F808)
                self.assertEqual(motion(p, slot), ((128 + 18 * sign) * 256 + 91, 98 * 256 + 123, sign * 768, 0))
                self.assertEqual((p.word(slot + 32), p.byte(slot + 38)), (0xC959, 4))

    def test_counter_marker_cadence_and_player_hp_gate(self):
        for hp in (0x80, 0x81):
            p = ready(self.image, 6, 0)
            p.put(0x0BCF, hp)
            loads = []
            for tick in range(139):
                visit(p, tick, 0x83B784)
                if 0x828000 in p.trace:
                    loads.append(tick)
                if tick < 108:
                    self.assertNotIn(0x828358, p.trace)
                elif tick == 108:
                    self.assertEqual((state(p), p.byte(BOSS + 55), p.byte(BOSS + 52)),
                                     ("CounterRecovery", 0, 30))
            self.assertEqual(loads, [1] + list(range(4, 89, 4)) + [108] if hp & 127 else [])
            self.assertEqual((state(p), p.word(SHOT + 10)), ("WaitStart", 0x804))
            self.assertEqual((p.byte(0x0B72), p.byte(0x0B74)), (0x4E, 2))

    def test_counter_all_pool_capacities_and_first_projectile_steps(self):
        seed = ready(self.image, 6, 0)
        for tick in range(108):
            visit(seed, tick, 0x83B784)
        vectors = [(-1444, 1444), (-2048, 0), (-1444, -1444), (0, -2048),
                   (1444, -1444), (2048, 0), (1444, 1444), (0, 2048)]
        for capacity in range(9):
            p = deepcopy(seed)
            free = sorted((0, 3, 7, 5, 1, 2, 6, 4)[:capacity])
            reserve(p, SHOT, free, 8, 64)
            visit(p, 108, 0x83B784)
            self.assertEqual(p.trace.count(0x828358), min(capacity + 1, 8))
            self.assertEqual((state(p), p.byte(BOSS + 61), p.byte(0x0B74)), ("CounterRecovery", 8 - capacity, 2))
            for i, index in enumerate(free):
                slot = SHOT + 64 * index
                self.assertEqual((p.byte(slot + 10), p.byte(slot + 11)), (4, 8 - i))
                select(p, slot)
                p.run(0x80F808)
                vx, vy = vectors[i]
                self.assertEqual(motion(p, slot), (128 * 256 + vx, 112 * 256 - vy, vx, vy))
                self.assertEqual((p.word(slot + 32), p.byte(slot + 38)), (0xC959, 6))


if __name__ == "__main__":
    unittest.main()
