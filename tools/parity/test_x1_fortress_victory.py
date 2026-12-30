"""X1 Rangda Bangda and D-Rex. Count admitted actor scans from event initialization.

Build the ordinary foreground, supply the player and camera, and launch real
pellets at the last HP of each target. The small pool is saturated. A separate
free-slot control stops at the first external cartridge access. No input,
interrupts, device responses, music or display output are simulated.
"""
from copy import deepcopy
from functools import lru_cache
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
import native_layouts as layouts
import native_map_programs as maps
import native_placements as placements
from test_x1_bank81_effects import foreground
from test_x1_bank82_successors import select
from test_x1_bank83_weapons import visit as weapon_visit


P, B, W, S = 0x0BA8, 0x0E68, 0x1228, 0x1928
REGULAR = range(B, W, 64)
RIGHT, LEFT, NOSE = REGULAR[1:4]
SMALL = range(S, 0x1D08, 32)
STOP = 0x80D2A0
FRONTIERS = (0x849FBF, 0x84A46D, 0x80CF02)
# Stage, event, address, ID, placement X/Y, initial camera X/Y and RNG.
CASES = {
    10: (76, 0x85A2B3, 0x5D, 5344, 128, 5120, 0, 0x1239),
    11: (88, 0x85A565, 0x62, 4576, 640, 4352, 512, 0x1234),
}
# Scan, target slot, launch coordinates, descriptor.
RANGDA_SHOTS = {133: (RIGHT, 5304, 83, 0xD537), 166: (LEFT, 5192, 83, 0xD537),
                315: (NOSE, 5248, 144, 0xD55B)}
REX_SHOT = (RIGHT, 4543, 635, 0xD59D)


def _require(condition, message):
    if not condition:
        raise ValueError(message)


def _fields(p, base, offsets):
    return tuple(p.byte(base + off) for off in offsets)


def _slot(p, s):
    return _fields(p, s, (0, 1, 2, 3, 39))


def _reserve(p, slots):
    # Nonzero word blocks allocation. Zero low byte avoids unrelated execution.
    for s in slots:
        p.put(s, 0x100, 2)


def _room(image, stage, *, owner=B):
    index, address, actor, x, y, cx, cy, seed = CASES[stage]
    event = placements.decode_directory(image, placements.DIRECTORIES["X1"])[stage][2][index]
    _require((event.address, event.kind, event.selector, event.parameter, event.x, event.y, event.flags)
             == (address, 3, actor, 0, x, y, 4), "Unexpected fortress event")
    p = foreground(image, stage)
    p.put(0xB95, layouts.pointer_rows(image, layouts.GAMES["X1"])[stage][3], 3)
    for addr, value in ((owner, 1), (owner + 10, event.selector), (0xBCF, 16), (0xC32, 1), (0xBAA, 6),
                        (0xC0C, 4), (0x1F19, int(stage == 10))):
        p.put(addr, value)
    for addr, value in ((owner + 5, x), (owner + 8, y), (0x1E4D, cx), (0x1E50, cy),
                        (0x1E56, cx), (0x1E58, cx), (0x1E5A, cy), (0x1E5C, cy),
                        (0xBAD, cx + 80), (0xBB0, cy + (128 if stage == 10 else 176)),
                        (0xBA6, seed), (0xBC8, 0xA552)):
        p.put(addr, value, 2)
    _reserve(p, SMALL)
    if stage == 10:
        _reserve(p, REGULAR[6:])
    return p


def _scan(p, t, *, end=STOP, with_multiplier=False):
    """Regular scan, camera services when enabled, small scan. No weapon pass here."""
    commands = []
    select(p, 0)
    p.put(0xB9C, t)
    for addr in (0xA3, 0xA5, 0xA6, 0x1F25, 0xBD4, *range(0xE8, 0xEE)):
        p.put(addr, 0)
    # The wrapper restores status and D. Record only the low selector at its JSR.
    limits = tuple(edge for edge in FRONTIERS if edge != 0x80CF02) if with_multiplier else FRONTIERS
    p.run(0x80D267, stop=(end, *limits, STOP), limit=30000,
          hooks={0x8087B0: lambda q: commands.append(q.a & 255)})
    _require(p.pc == end, f"Unexpected stop {p.pc:06X} at {t}")
    if p.pc == STOP:
        _require((p.s, p.db, p.m, p.ix) == (0x1FF, 0x86, 8, 8), "Unbalanced actor scans")
    return tuple(commands)


def _launch(p, slot, x, y, shape, *, hp=1, dx=0):
    """Fresh pellet and controlled target HP. The launcher uses player origin +16,-3."""
    _require(p.word(slot + 32) == shape, "Wrong receiver box")
    for i in range(W, W + 64):
        p.put(i, 0)
    p.put(W, 1)
    p.put(0xBAD, x - 16 + dx, 2)
    p.put(0xBB0, y + 3, 2)
    p.put(0xBB9, 64)
    p.put(0xBDD, 1)
    p.put(0xBCF, 16)
    p.put(slot + 39, hp)
    weapon_visit(p)
    _require((p.word(W + 5), p.word(W + 8), p.word(W + 32)) == (x + dx, y, 0xBE1D), "Bad launch")


def _record(p, stage, t, commands):
    slot = B if stage == 10 else RIGHT
    return dict(t=t, age=t - (315 if stage == 10 else 246),
                room=_slot(p, B), right=_slot(p, RIGHT), left=_slot(p, LEFT), nose=_slot(p, NOSE),
                suppressed=tuple(p.byte(s + 48) for s in (RIGHT, LEFT, NOSE)), noseY=p.word(NOSE + 8),
                signals=_fields(p, 0x1F3F, range(4)), lock=_fields(p, 0x1F13, (0, 1, 4)),
                ownerTimer=p.byte(B + (59 if stage == 10 else 51)), childTimer=p.byte(RIGHT + 51),
                ramp=p.byte(slot + 61), fade=_fields(p, 0xCB, range(3)), player=p.byte(0xBAA),
                gauge=p.word(0x1F0E), playerHold=p.byte(0xBD8), request=p.byte(0x1F23), progress=p.byte(0x1F7B),
                background=(p.byte(0x1E89), p.byte(0x1F27), p.word(0x1E8D), p.word(0x1E90)),
                draws=p.trace.count(0x849086), rng=p.word(0xBA6), commands=commands,
                bursts=p.trace.count(0x84A4C6), attempts=p.trace.count(0x84A462),
                shake=p.trace.count(0x84A333), hit=0x849E10 in p.trace, mapCall=0x848000 in p.trace,
                flashCue=(0x88AC92 if stage == 10 else 0x88BC83) in p.trace)


@lru_cache(maxsize=2)
def _run(image, stage):
    p = _room(image, stage)
    shots = RANGDA_SHOTS if stage == 10 else {246: REX_SHOT}
    snapshots = ((1, 2, 101, 132, 135, 136, 165, 168, 169, 180, 314, 316, 317, 359, 807)
                 if stage == 10 else (33, 34, 245, 246, 288, 544, 736))
    rows, saves = [], {}
    for t in range(900):
        if t in shots:
            _launch(p, *shots[t])
        commands = _scan(p, t)
        rows.append(_record(p, stage, t, commands))
        if t in snapshots:
            saves[t] = deepcopy(p)
        if p.byte(0x1F23):
            return rows, saves, p
    raise ValueError("No victory request")


def fortress_victory(image, stage):
    """Stage 10 or 11. t=0 is the first regular scan. age=0 is the last impact."""
    return deepcopy(_run(image, stage)[0])


def _spikes(p):
    scene = p.byte(0x7EE800 + 20)
    addr = layouts.GAMES["X1"].map_base + 512 * scene + 2 * (13 * 16 + 5)
    return tuple(p.word(addr + 2 * i) for i in range(6))


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "Requires the X1 USA image")
class FortressVictory(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X1")
        cls.rangda, cls.room_states, cls.room_end = _run(cls.image, 10)
        cls.rex, cls.rex_states, cls.rex_end = _run(cls.image, 11)

    def test_rangda_waits_for_two_separate_dispatches_and_a_matching_camera_word(self):
        p = _room(self.image, 10)
        _scan(p, 0)
        p.put(0xBAD, 5119, 2)
        _scan(p, 1)
        self.assertEqual(p.byte(B + 2), 2)
        p.put(0xBAD, 5120, 2)
        _scan(p, 2)
        self.assertEqual((p.byte(B + 2), p.byte(RIGHT)), (4, 0))
        p.put(0x1E56, 5121, 2)
        _scan(p, 3)
        self.assertEqual((p.byte(B + 2), p.byte(RIGHT)), (4, 0))
        p.put(0x1E56, 5120, 2)
        p.put(0xBAD, 5119, 2)
        p.put(0x1E5A, 64, 2)
        _scan(p, 4)
        self.assertEqual(_fields(p, B, (2, 59)), (6, 8))
        self.assertEqual([p.word(B + i) for i in (51, 53, 55)], [LEFT, RIGHT, NOSE])
        self.assertEqual([p.word(s + 10) for s in REGULAR[1:4]], [0x15E, 0x5E, 0x5F])

    def test_rangda_does_not_retry_missing_parts_or_validate_gauge_pointers(self):
        for capacity in range(4):
            p = deepcopy(self.room_states[1])
            _reserve(p, REGULAR[1 + capacity:])
            _scan(p, 2)
            self.assertEqual(p.trace.count(0x828321), (2, 3, 3, 3)[capacity])
            self.assertEqual([p.word(B + off) for off in (53, 51, 55)],
                             list(REGULAR[1:capacity + 1]) + [0] * (3 - capacity))
            for s in REGULAR[1 + capacity:]:
                p.put(s, 0, 2)
            _scan(p, 3)
            self.assertNotIn(0x828321, p.trace)
            # Isolate the first gauge recomputation after release. Empty links
            # read low WRAM $0027 and are counted separately for each pointer.
            p.put(B + 1, 2)
            p.put(B + 2, 0)
            p.put(B + 3, 0)
            p.put(0x27, 5)
            _scan(p, 102)
            self.assertIn(0x88AD66, p.trace)
            self.assertEqual(p.byte(B + 39), 128 + (15, 20, 25, 32)[capacity])

    def test_rangda_health_and_issue_order(self):
        r = self.rangda
        self.assertEqual([(v["t"], v["commands"]) for v in r if v["commands"]], [(0, (35,)), (101, (36,))])
        self.assertEqual([r[t]["room"][2] for t in (2, 33, 34, 35, 100, 101)], [6, 6, 8, 10, 10, 0])
        self.assertEqual([r[t]["room"][4] for t in range(37, 101, 2)], list(range(129, 161)))
        self.assertEqual([(r[t]["draws"], r[t]["rng"]) for t in (102, 103, 136)],
                         [(1, 0x366F), (3, 0xBDB8), (2, 0xAD9E)])
        self.assertEqual([v["t"] for v in r if v["hit"]], list(RANGDA_SHOTS))
        for key, impact, flag in (("right", 133, 1), ("left", 166, 0), ("nose", 315, 2)):
            self.assertEqual(r[impact][key][1], 4)
            self.assertEqual(r[impact][key][4], 128)
            self.assertEqual(r[impact]["signals"][flag], 1)
            self.assertEqual(r[impact + 1][key][0], 0)
            self.assertEqual(r[impact + 1]["signals"][flag], 128)

    def test_last_hit_retires_parts_only_after_the_next_scan(self):
        for t, signal, release in ((133, 1, 0x88B133), (166, 0, 0x88B133), (315, 2, 0x88B3DA)):
            p = deepcopy(self.room_states[t - 1])
            shot = RANGDA_SHOTS[t]
            _launch(p, *shot)
            _scan(p, t)
            self.assertNotIn(release, p.trace)
            self.assertEqual((p.byte(shot[0]), p.byte(0x1F3F + signal)), (1, 1))
            _scan(p, t + 1)
            self.assertIn(release, p.trace)
            self.assertEqual((p.byte(shot[0]), p.byte(0x1F3F + signal)), (0, 128))

    def test_drex_lock_and_first_even_ramp_tick(self):
        p = deepcopy(self.rex_states[246])
        _scan(p, 247)
        self.assertIn(0x88B72C, p.trace)
        self.assertEqual((p.byte(RIGHT + 51), p.byte(0x1F13), p.byte(0x1F14)), (40, 1, 1))
        p = deepcopy(self.rex_states[544])
        self.assertEqual(p.byte(RIGHT + 61), 1)
        for t in range(545, 562):
            _scan(p, t)
            self.assertIn(0x88BC6C, p.trace)
            self.assertEqual((p.byte(RIGHT + 51), p.byte(RIGHT + 61)), (736 - t, 1 + (t - 544) // 2))
            self.assertEqual(0x88BC83 in p.trace, t == 561)

    def test_eye_obj_rows_correspond_to_the_fired_and_moving_lanes(self):
        import native_object_programs as programs
        from native_x1_torpedo_contacts import multiplier

        sets = programs.catalogue("X1", self.image)
        obj, _ = programs.probe_set("X1", self.image, sets, 10, 8)
        self.assertEqual(asm.read(self.image, 0x86A5E4 + 2 * 0x5D, 2), bytes((0x9B, 0x8F)))
        flags = obj.byte(0x7F838F)
        self.assertEqual(flags, 0x29)
        # Darkest iris color in the green, blue and red rows, BGR555.
        self.assertEqual([obj.word(0x402 + row * 32) for row in (4, 5, 6)], [0x0DA3, 0x3526, 0x0492])

        for command, row, shots, moving in ((2, 4, 1, False), (4, 5, 0, True),
                                             (6, 6, 2, True), (8, 6, 3, False)):
            # Start from the two live eyes after the gauge. Override the
            # command producer only. The selected eye and all bullets run.
            p = deepcopy(self.room_states[101])
            p.put(B, 0, 2)
            p.put(RIGHT + 2, command)
            p.put(RIGHT + 3, 0)
            p.put(RIGHT + 0x3A, 2)
            p.put(RIGHT + 0x3B, flags & 0xEF)
            multiplier(p)
            start = p.word(RIGHT + 5), p.word(RIGHT + 8)
            for t in range(49):
                _scan(p, 102 + t, with_multiplier=True)
                self.assertEqual((p.byte(RIGHT + 17) >> 1) & 7, row)
                self.assertEqual(p.byte(RIGHT + 23) & 127, 1 if t < 8 else 2)
                slots = sum(bool(p.byte(s)) and p.byte(s + 10) == 0x26 for s in range(0x1428, 0x1628, 64))
                self.assertEqual(slots, 0 if t < 44 else shots)
            self.assertEqual((p.word(RIGHT + 5), p.word(RIGHT + 8)) != start, moving)

    def test_rangda_opening_exposure_and_nose_overshoot(self):
        rows = self.rangda
        for i, start, end in ((0, 103, 132), (1, 136, 165), (2, 235, 314)):
            self.assertTrue(all(r["suppressed"][i] == 1 for r in rows[start:end]))
            self.assertEqual(rows[end]["suppressed"][i], 0)
        self.assertEqual([(rows[t]["noseY"], rows[t]["nose"][2:4], rows[t]["draws"])
                          for t in (312, 313, 314)], [(144, (2, 4), 0), (144, (4, 0), 0), (144, (4, 1), 1)])

    def test_reduced_issue_writes_a_retired_eye_before_wall_reuse(self):
        p = self.room_states[136]
        self.assertEqual((p.word(RIGHT), p.byte(RIGHT + 2), p.byte(LEFT + 2)), (0, 8, 8))
        self.assertEqual((p.byte(RIGHT + 58), p.byte(LEFT + 58)), (4, 4))
        self.assertIn(0x88AB4F, p.trace)
        p = self.room_states[169]
        self.assertEqual([p.word(s + 10) for s in (RIGHT, LEFT)], [0x160, 0x60])
        r = self.rangda
        self.assertEqual([(r[t]["right"][0], r[t]["left"][0], r[t]["nose"][2], r[t]["signals"][3])
                          for t in range(233, 237)], [(1, 1, 0, 0), (0, 1, 0, 128),
                                                     (0, 1, 2, 128), (0, 0, 2, 128)])
        self.assertEqual([v["t"] for v in r if v["mapCall"]], [233, 235, 317])

    def test_wall_clamp_equality_and_independent_wide_contact(self):
        # First state setup at 170. At scan 181 the east and west walls
        # reach X=5355 and 5139 before the player check.
        for east, edge in ((True, 5339), (False, 5155)):
            for dx in (-1, 0, 1):
                for floor in (0, 4):
                    for y in (103, 216):
                        p = deepcopy(self.room_states[180])
                        p.put(0xBAC, 73)
                        p.put(0xBAD, edge + dx, 2)
                        p.put(0xBB0, y, 2)
                        p.put(0xBD3, floor)
                        _scan(p, 181)
                        limited = dx >= 0 if east else dx <= 0
                        adjustment = 0 if floor else 1 if east else -1
                        low = (1 if east else 2) if limited else 0
                        high = (128 if east else 192) if y == 103 else 0
                        self.assertEqual((0x88B65B if east else 0x88B632) in p.trace, limited)
                        self.assertEqual((p.byte(0xBAC), p.word(0xBAD), p.byte(0xBD4)),
                                         (73, edge + (adjustment if limited else dx), high | low))
                        self.assertEqual((p.word(RIGHT + 32), p.word(LEFT + 32)), (0xD575, 0xD575))

    def test_rangda_reused_pointer_receives_the_reduced_eye_command(self):
        p = deepcopy(self.room_states[135])
        # An inert occupant isolates the control writes before the rest of
        # the actor scan. The room does not recheck the pointed-to ID.
        p.put(RIGHT, 1, 2)
        p.put(RIGHT + 10, 0x60)
        p.put(RIGHT + 3, 0x55)
        p.put(RIGHT + 39, 5)
        select(p, 0)
        p.run(0x80D500, stop=(0x80D50F,), limit=5000)
        self.assertEqual((p.pc, p.byte(RIGHT + 10)), (0x80D50F, 0x60))
        self.assertEqual(_fields(p, RIGHT, (2, 3, 58)), (8, 0, 4))
        self.assertEqual(p.byte(B + 39), 128 + 10 + 5 + 12)
        self.assertIn(0x88AB4F, p.trace)

    def test_rangda_single_wall_can_release_the_nose(self):
        for count in (0, 1):
            p = deepcopy(self.room_states[168])
            _reserve(p, [a for a in REGULAR if not p.byte(a)][count:])
            _scan(p, 169)
            self.assertEqual((p.trace.count(0x828321), p.byte(RIGHT)), (count + 1, count))
            if count:
                self.assertEqual(p.word(RIGHT + 10), 0x160)
            for t in range(170, 236):
                _scan(p, t)
            self.assertEqual((p.byte(0x1F42), p.byte(NOSE + 2)), (128, 2) if count else (0, 0))

    def test_rangda_gate_needs_the_exact_and_result_and_live_player(self):
        for masks, hp, success in (((128, 128, 128), 0, False), ((128, 128, 128), 128, False),
                                   ((128, 128, 128), 129, True), ((129, 129, 129), 16, False),
                                   ((128, 129, 129), 16, True), ((128, 128, 1), 16, False)):
            p = deepcopy(self.room_states[316])
            for i, value in enumerate(masks):
                p.put(0x1F3F + i, value)
            p.put(0xBCF, hp)
            _scan(p, 317)
            self.assertEqual(0x88AA7C in p.trace, success)
            self.assertEqual(0x88AD66 in p.trace, not success)
            self.assertEqual(_spikes(p), (4 if success else 3,) * 6)
        address = maps.directory(self.image, "X1")[1][10][2][2]
        layer, _, segments = maps.program(self.image, address)
        self.assertEqual((address, layer, len(segments)), (0x84BA8E, 1, 1))
        _, _, x, y, _, count = segments[0]
        self.assertEqual((x, y, count), (5200, 208, 6))
        self.assertEqual((_spikes(self.room_states[316]), _spikes(self.room_states[317])), ((3,) * 6, (4,) * 6))

    def test_rangda_pause_and_burst_clock(self):
        r = self.rangda
        self.assertEqual((r[317]["playerHold"], r[317]["player"], r[317]["room"][2:4]), (4, 0, (4, 0)))
        self.assertTrue(all(v["lock"] == (1, 1, 1) and v["player"] == 24 for v in r[318:358]))
        self.assertEqual([v["ownerTimer"] for v in r[318:359]], list(range(40, -1, -1)))
        self.assertEqual((r[358]["player"], r[358]["room"][1:3], r[358]["lock"]), (30, (4, 0), (0, 0, 0)))
        self.assertEqual([v["t"] for v in r if v["bursts"]], list(range(360, 615)))
        self.assertEqual([v["t"] for v in r if v["attempts"] and v["t"] >= 360], list(range(360, 613, 4)))
        self.assertEqual([v["t"] for v in r if v["shake"]], list(range(384, 609, 32)))
        self.assertEqual(sum(v["draws"] for v in r[360:615]), 3 * 64)
        self.assertEqual(r[614]["rng"], 0x0743)
        self.assertEqual([v["t"] for v in r if v["flashCue"]], [632])

    def test_drex_two_background_requests_then_asymmetric_arming(self):
        r = self.rex
        for first, x in ((0, 722), (17, 978)):
            self.assertEqual([r[t]["background"] for t in range(first, first + 17)],
                             [(6 if k < 16 else 0, 6 if k < 16 else 0, x, 408 - k * 16) for k in range(17)])
        p = self.rex_states[34]
        self.assertEqual((p.word(B + 53), p.word(RIGHT + 55), p.byte(RIGHT + 10)), (RIGHT, B, 0x61))
        self.assertEqual((p.word(RIGHT + 5), p.word(RIGHT + 8)), (4544, 488))
        self.assertEqual([(v["t"], v["commands"]) for v in r if v["commands"]], [(35, (35,)), (242, (36,))])
        self.assertEqual((r[35]["ownerTimer"], r[35]["childTimer"]), (40, 60))
        self.assertEqual((r[75]["room"][2], r[75]["right"][2]), (2, 0))
        self.assertEqual((r[95]["right"][2], r[242]["room"][4], r[242]["player"]), (2, 32, 0))
        p = self.rex_states[245]
        self.assertEqual((p.word(B + 8), p.word(RIGHT + 8), p.word(0x1F0E)), (665, 639, B))

    def test_drex_lethal_hit_can_precede_the_gauge_pointer_change(self):
        p = deepcopy(self.rex_states[245])
        for t in range(246, 265):
            _scan(p, t)
            self.assertEqual(p.word(0x1F0E), B if t < 264 else RIGHT)
        self.assertIn(0x88B866, p.trace)
        self.assertEqual(p.byte(RIGHT + 2), 4)
        self.assertEqual(self.rex[264]["gauge"], B)
        self.assertEqual(self.rex[264]["right"][2], 16)
        self.assertTrue(all(v["gauge"] == B for v in self.rex[246:737]))
        _launch(p, *REX_SHOT)
        _scan(p, 265)
        self.assertEqual((p.word(0x1F0E), p.byte(RIGHT + 2)), (RIGHT, 16))

    def test_drex_exhaustion_exposes_the_raw_link_read(self):
        p = deepcopy(self.rex_states[33])
        _reserve(p, REGULAR[1:])
        _scan(p, 34)
        self.assertEqual((p.byte(B + 1), p.word(B + 53)), (2, 0))
        self.assertIn(0x88C314, p.trace)
        self.assertNotIn(0x88C31E, p.trace)
        for s in REGULAR[1:]:
            p.put(s, 0, 2)
        # A zero link makes +$02 an absolute read of shared scratch $0002.
        # A stale nonzero link is a separate synthetic comparator control.
        for link, value, phase in ((0, 0, 2), (0, 16, 4), (0x1000, 16, 4)):
            q = deepcopy(p)
            q.put(B + 53, link, 2)
            q.put(link + 2, value)
            _scan(q, 35)
            self.assertIn(0x88C3AA, q.trace)
            self.assertNotIn(0x828321, q.trace)
            self.assertEqual((q.byte(B + 1), q.byte(RIGHT)), (phase, 0))

    def test_drex_leading_child_advances_owner_on_the_hit_scan(self):
        p = _room(self.image, 11, owner=RIGHT)
        for t in range(246):
            _scan(p, t)
            if t in (34, 35):
                self.assertEqual((p.byte(B + 10), p.byte(B + 1)), (0x61, 0 if t == 34 else 2))
        self.assertEqual((p.word(B + 55), p.word(RIGHT + 53)), (RIGHT, B))
        _launch(p, B, *REX_SHOT[1:])
        _scan(p, 246)
        self.assertLess(p.trace.index(0x88B6F7), p.trace.index(0x88C3AA))
        self.assertEqual((p.byte(B + 2), p.byte(RIGHT + 1)), (16, 4))
        self.assertEqual((self.rex[246]["room"][1], self.rex[247]["room"][1]), (2, 4))

    def test_impact_controls_and_player_health_gate(self):
        for t, shot in (*RANGDA_SHOTS.items(), (246, REX_SHOT)):
            base = (self.rex_states if t == 246 else self.room_states)[t - 1]
            for hp, dx in ((2, 0), (1, -48)):
                p = deepcopy(base)
                _launch(p, *shot, hp=hp, dx=dx)
                _scan(p, t)
                self.assertEqual(0x849E10 in p.trace, not dx)
                self.assertEqual(_fields(p, shot[0], (1, 39)), (2, 1 if dx else 129))
                if t == 246 and not dx:
                    self.assertEqual(_fields(p, RIGHT, (40, 53, 60)), (5, 60, 4))
        for hp in (0, 128, 129):
            p = deepcopy(self.rex_states[245])
            _launch(p, *REX_SHOT)
            p.put(0xBCF, hp)
            _scan(p, 246)
            self.assertEqual(0x88B6D3 in p.trace, hp == 128)
            self.assertEqual(0x88B6ED in p.trace, hp == 129)
            self.assertEqual(p.byte(RIGHT + 2), 16 if hp == 129 else 2)

    def test_drex_overlapping_bursts_and_delayed_owner_release(self):
        r = self.rex
        self.assertEqual([(r[t]["right"][1:4], r[t]["childTimer"], r[t]["player"])
                          for t in (246, 247, 287, 288, 543, 544)],
                         [((2, 16, 0), 18, 0), ((2, 16, 1), 40, 24), ((4, 0, 1), 0, 30),
                          ((4, 2, 1), 255, 30), ((4, 4, 1), 0, 30), ((4, 6, 1), 192, 30)])
        self.assertEqual((r[247]["lock"], r[287]["lock"], r[287]["signals"][3]), ((1, 1, 0), (0, 0, 0), 1))
        for v in r[246:]:
            t = v["t"]
            child, parent = 289 <= t <= 543, 297 <= t <= 551
            self.assertEqual(v["bursts"], child + parent)
            self.assertEqual(v["attempts"], (child and t % 4 == 0) + (parent and t % 8 == 0))
            self.assertEqual(v["draws"], v["attempts"] * 3)
            self.assertEqual(v["shake"], (child + parent) * (t % 32 == 0))
        self.assertEqual([v["t"] for v in r if v["flashCue"]], [561])
        self.assertEqual([(r[t]["room"][0], r[t]["signals"][0]) for t in (735, 736, 737)],
                         [(1, 0), (1, 1), (0, 1)])
        self.assertEqual(self.rex_end.byte(0xC0), 0x15)

    def test_first_free_effect_stops_before_cartridge_access(self):
        for before, start, t in ((self.room_states[359], 360, 360), (self.rex_states[288], 289, 292)):
            p = deepcopy(before)
            p.put(S, 0, 2)
            for k in range(start, t + 1):
                _scan(p, k, end=0x84A46D if k == t else STOP)
            self.assertEqual((p.pc, p.x, p.trace.count(0x849086)), (0x84A46D, S, 3))
            self.assertEqual(p.word(S), 0)

    def test_flash_and_even_clock_fade_from_both_encounters(self):
        for rows, state, end in ((self.rangda, self.room_states[807], 807), (self.rex, self.rex_states[736], 736)):
            self.assertEqual(rows[end - 192]["ramp"], 1)
            self.assertEqual(rows[end]["ramp"], 31)
            self.assertEqual(rows[end]["fade"], (31, 31, 31))
            for parity, length in ((0, 61), (1, 62)):
                p = deepcopy(state)
                for t in range(length):
                    _scan(p, parity + t)
                    self.assertEqual(p.byte(0x1F23), int(t == length - 1))
                self.assertEqual(_fields(p, 0xCB, range(3)), (0, 0, 0))

    def test_first_player_handoff_and_distinct_retirement(self):
        for stage, rows, state, age in ((10, self.rangda, self.room_end, 553), (11, self.rex, self.rex_end, 552)):
            self.assertTrue(all(v["request"] == 0 and v["progress"] == 0 for v in rows[:-1]))
            self.assertEqual((rows[-1]["age"], rows[-1]["request"], rows[-1]["progress"]), (age, 1, stage - 8))
            self.assertEqual(rows[-1]["player"], 30)
            p = deepcopy(state)
            select(p, P)
            p.run(0x818258)
            self.assertEqual((p.pc, p.byte(0xBAA), p.byte(0xBAB), p.byte(0x1F23)), (0x8196E4, 26, 0, 1))
            _scan(p, len(rows))
            self.assertEqual((p.byte(B), p.byte(RIGHT)), (int(stage == 10), 0))


if __name__ == "__main__":
    unittest.main()
