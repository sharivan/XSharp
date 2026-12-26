"""X1 checkpoint entry, stage 01 water, stage 06 ladder motion and window admission.

The camera preloads real source rows. Later cases control the camera and
player independently. Only CPU-side task, controller and register effects
are measured. No game image, video, actor asset or device output is copied.
"""
from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
import native_camera_preload as preload
import native_placements as placements
import native_x1_stage_composition as layers
from native_probe import C, N, V, Z, Probe
from test_x1_bank81_effects import foreground
from test_x1_bank81_successors import P, player_probe


SMALL, EVENT, ACTOR = layers.EFFECT, layers.EVENT, layers.ACTOR
STOP = (0x849FBF, 0x84A46D, 0x80CF02, 0x818246, 0x818526)


def _check(test, reason):
    if not test:
        raise ValueError(reason)


def _omit(p):
    """Graphics upload and frame services outside these admission cases."""


def _wait(p):
    # End the concurrent resource jobs at the first scheduler wait.
    if p.trace[-1] == 0x809E5F:
        _check((p.word(0x40), p.word(0x42)) == (0x101, 0xB0A7), "Missing object job")
        p.put(0x40, 0, 2)
    if p.trace[-1] == 0x809E6A:
        _check((p.word(0x50), p.word(0x52)) == (0x101, 0xB44C), "Missing tile job")
        p.put(0x50, 0, 2)


def _clear_lists(p):
    for a in (0xA3, 0xA5, 0xA6, 0x1F25, *range(0xE8, 0xEE)):
        p.put(a, 0)


def _ready_step(p, t):
    # The foreground is populated by the checked level reader. There is no
    # background rendering, interrupt emulation or external media transfer.
    hooks = dict.fromkeys((0x808A45, 0x80BAD7, 0x80B301, 0x80B584, 0x80B58D), _omit)
    hooks[0x808100] = _wait
    if t >= 9:
        _clear_lists(p)
    p.run(0x809976, hooks=hooks, stop=(0x8087B0, *STOP), limit=35000)
    _check(p.pc not in STOP and (p.pc == 0x8087B0) == (t == 9), f"Unexpected entry stop at {t}")
    _check((p.d, p.db, p.m, p.ix, p.s) == (0, 0x86, 8, 8, 0x1FF), f"Bad stage state at {t}")


def admission(image, stage, point=0):
    """Return through the first real effect scan. t0 is the preload's entry visit."""
    if stage not in (1, 6) or point not in (0, 1, 2):
        raise ValueError("Expected X1 stage 01 or 06 and one of its three checkpoints")
    p = foreground(image, stage)
    events = placements.decode_directory(image, placements.DIRECTORIES["X1"])[stage][2]
    for address, value in ((0x1F81, point), (0x1F9A, 16), (0x1F11, 6), (0x1F12, 6),
                           (0xC0, 0x17), (0xB3, 15), (0xD2, 6)):
        p.put(address, value)
    rows = []
    for t in range(12):
        _ready_step(p, t)
        claims = preload.claims(p, events) if 1 <= t <= 8 else []
        rows.append(dict(t=t, claims=claims, camera=(p.word(0x1E4D), p.word(0x1E50)), ready=p.word(0x1CE8),
                         player=(p.word(0xBAD), p.word(0xBB0)), state=p.word(0xD3), bg3=p.word(0xBE),
                         controls=layers._controls(p), scans=p.trace.count(0x80DCF1), at=p.pc,
                         small=p.trace.count(0x80D35B), logical=p.trace.count(0x80D3B1)))
    return p, rows


def _publish(p):
    # Run the same register publisher as the stage composition report.
    # Leave DMA modes unrestricted since these cases also include HUD jobs.
    saved = p.a, p.x, p.y, p.d, p.db, p.p
    p.d, p.db = 0, 0x80
    p.run(0x8083D9, limit=9000)
    p.a, p.x, p.y, p.d, p.db, p.p = saved


def _right(p, events, left, top, player):
    """Single controlled horizontal camera step, no vertical crossing."""
    layers._camera(p, left, top, player)
    p.put(0xBB0, top + 143, 2)  # Stage 06 standing Y at these two corridor heights.
    p.put(0x1E6A, left - 1, 2)
    p.d = 0
    p.run(0x80DC4C, limit=5000)
    return preload.claims(p, events)


def _dispatch(p, left, top, player):
    """The ordinary actor, small-effect and event sweeps in their native order."""
    layers._camera(p, left, top, player)
    p.put(0xBB0, top + 143, 2)  # Stage 06 standing Y at these two corridor heights.
    _clear_lists(p)
    p.d = 0
    p.put(0xBCF, 16)
    p.put(0x1F19, 1)  # Keep the selected camera. Skip player terrain and camera movement.
    p.run(0x80D267, stop=(0x80D2AD, *STOP), limit=70000)
    _check(p.pc == 0x80D2AD and p.s == 0x1FF, "Unexpected scan exit")
    return tuple(a for a in p.trace if a in (0x87FDC7, 0x87F5FF, 0x87A45F, 0x87A6A1, 0x87A740, 0x87A74D))


def corridor(image):
    """Return the first 14 visits after the initial Hotarion's right-edge claim."""
    p, _ = admission(image, 6)
    for t in range(12, 175):
        _ready_step(p, t)
    _check((p.byte(0x1CE8), p.word(0xD3)) == (0, 4), "Missing READY release")
    events = placements.decode_directory(image, placements.DIRECTORIES["X1"])[6][2]
    _check(_right(p, events, 32, 768, 160) == [(2, EVENT + 16)], "Event 2 not admitted")
    _check(_dispatch(p, 32, 768, 160) == (0x87FDC7,), "Wrong first lighting pass")
    _dispatch(p, 175, 768, 303)
    _check(p.word(SMALL + 32) == 0, "Early light")
    _dispatch(p, 176, 768, 304)
    _check((p.word(EVENT + 18), p.byte(SMALL + 42), p.byte(0xCA)) == (SMALL + 32, 0x3A, 0),
           "Wrong first lighting request")
    _check(_dispatch(p, 176, 768, 304) == (0x87F5FF, 0x87FDC7), "Wrong producer order")
    _dispatch(p, 1127, 512, 1255)
    _check((p.byte(SMALL + 33), p.byte(0xCA)) == (2, 0xAF), "Premature first ramp")
    for age in range(1, 48):
        _dispatch(p, 1128, 512, 1256)
        _check([p.byte(i) for i in (0xCB, 0xCC, 0xCD)] == [min(22, (age - 1) // 2)] * 3,
               f"Wrong lighting level at {age}")
    _check((p.byte(SMALL + 33), p.byte(SMALL + 63)) == (2, 23), "Ramp has not clamped")
    _check(_right(p, events, 1248, 512, 1376) == [(24, ACTOR)], "Event 24 not admitted")
    rows = []
    for age in range(1, 15):
        calls = _dispatch(p, 1248, 512, 1376)
        p.d = 0
        p.run(0x80D585, limit=4000)
        _publish(p)
        hdma = layers._port(p, 0x420C)
        _check(hdma == [p.byte(0xC3)], "HDMA mask not submitted")
        edge = layers._edges(p) if hdma[0] else []
        rows.append(dict(age=age, bodyX=p.word(ACTOR + 5) - 1248, relativeY=p.word(ACTOR + 8) - 512,
                         phase=p.byte(ACTOR + 2), owner=p.byte(0x1F2C), hp=p.byte(ACTOR + 39),
                         controls=layers._controls(p), calls=calls, hdma=hdma[0],
                         fixed=layers._port(p, 0x2132), row56=tuple(pair[56] for _, pair in edge)))
    return rows


def _resting(image, x, y, stage=6):
    """Isolated, active player on a real floor. Keep the usual mapped controller flags."""
    p = foreground(image, stage)
    base = player_probe(image)
    for i in range(P, P + 0x90):
        p.put(i, base.byte(i))
    for offset, value in ((5, x), (8, y), (0x22, x), (0x24, y)):
        p.put(P + offset, value, 2)
    p.put(P + 0x2B, 4)
    p.put(P + 0x69, 64)
    p.put(P + 0x2F, 0)
    for i, mask in enumerate(asm.read(image, 0x86EE20, 6)):
        p.put(0x7EFFC0 + i, mask)
    return p


def _climb(p, raw):
    x, y = p.word(P + 5), p.word(P + 8)
    p.put(P + 0x22, x, 2)
    p.put(P + 0x24, y, 2)
    p.put(0x1E4D, max(0, x - 128), 2)
    p.put(0x1E50, max(0, y - 112), 2)
    # As at $81:813C, isolate the contact snapshot consumed by the action.
    p.put(P + 0x5E, p.byte(P + 0x2B) | p.byte(P + 0x2C))
    p.put(P + 0x2C, 0)
    p.d = 0
    p.put(0xA7, raw, 2)
    p.run(0x80E559)
    p.d = P
    p.run(0x818258, stop=STOP, limit=7000)
    _check(p.pc not in STOP, "Unexpected device boundary")
    result = p.pc, p.trace.count(0x82825D)
    p.d = 0
    p.run(0x80D274, stop=(0x80D285, *STOP), limit=5000)
    _check(p.pc == 0x80D285, "Bad player pass")
    return result


def ladder(image, x):
    """Sample each ladder from its own steady position, with no enemy interference."""
    y = {376: 911, 568: 783, 664: 655, 776: 783}[x]
    p = _resting(image, x, y)
    rows = []
    for age in range(1, 51 if x == 664 else 72):
        pc, moves = _climb(p, 0x0400 if x == 664 else 0x8800)
        rows.append(dict(age=age, action=p.byte(P + 2), sub=p.byte(P + 3), x=p.word(P + 5), y=p.word(P + 8),
                         fraction=p.byte(P + 7), vy=p.word(P + 28), timer=p.byte(P + 78), marker=p.byte(P + 15),
                         terrainGate=p.byte(P + 100), moves=moves, pc=pc))
    return rows


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "Requires the approved X1 USA image")
class StageAdmission(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X1")
        cls.events = placements.decode_directory(cls.image, placements.DIRECTORIES["X1"])[6][2]

    def test_water_from_camera_strip_to_first_ready_pass_at_all_three_checkpoints(self):
        cases = (((16, 287), (144, 256), 2, 5, 0x1968, 111),
                 ((4032, 287), (4160, 256), 29, 4, 0x1948, 111),
                 ((7168, 512), (7296, 512), 63, 4, 0x1928, 256))
        for point, (camera, player, row, time, slot, scroll) in enumerate(cases):
            p, rows = admission(self.image, 1, point)
            self.assertIn((row, slot), rows[time]["claims"])
            self.assertEqual([r["scans"] for r in rows], [0] + [10] * 8 + [0] * 3)
            self.assertEqual((rows[8]["camera"], rows[9]["player"]), (camera, player))
            self.assertEqual([r["ready"] for r in rows], [0] * 10 + [1, 257])
            self.assertEqual([r["controls"] for r in rows[:11]], [["17", "00", "00", "00"]] * 11)
            self.assertEqual((rows[11]["controls"], rows[11]["bg3"]), (["17", "13", "02", "7F"], scroll))
            self.assertEqual((rows[11]["small"], rows[11]["logical"]), (1, 0))
            self.assertEqual((p.trace.count(0x82F033), p.trace.count(0x82FCA9)), (1, 1))
            self.assertEqual((p.word(slot), p.word(0x302)), (0, 0x5565))
            self.assertEqual((p.byte(EVENT + point * 16), p.byte(EVENT + point * 16 + 10)), (1, 16))
            _publish(p)
            self.assertEqual(layers._port(p, 0x2112), [scroll & 255, scroll >> 8])
            self.assertEqual([layers._port(p, a) for a in (0x212C, 0x212D, 0x2130, 0x2131)],
                             [[23], [19], [2], [127]])

    def test_ready_processes_only_the_small_pass_after_the_initial_water_call(self):
        p, _ = admission(self.image, 1)
        # An artificial camera displacement exposes the order without waiting
        # for any movement by the player or changing the admitted source row.
        p.put(0x1E50, 328, 2)
        _ready_step(p, 12)
        self.assertIn(0x80D35B, p.trace)
        self.assertNotIn(0x82FCA9, p.trace)
        self.assertEqual(p.word(0xBE), 111)
        p.run(0x80D3B1, limit=3000)
        self.assertEqual((p.trace.count(0x82FCA9), p.word(0xBE)), (1, 152))

    def test_stage_six_fallback_link_exists_only_in_the_middle_preload(self):
        for point in range(3):
            p, rows = admission(self.image, 6, point)
            self.assertEqual((p.word(0xBE), layers._controls(p)), (0, ["17", "00", "00", "00"]))
            self.assertEqual([r["t"] for r in rows if (45, 0x1D28) in r["claims"]], [5] if point == 1 else [])
            self.assertNotIn(0x87FDC7, p.trace)
            if point == 1:
                self.assertEqual((p.word(0x1D32), p.word(0x1D34)), (0x0121, 0xFAE3))
                p.run(0x80D3B1, limit=3000)
                self.assertIn(0x87FDC7, p.trace)
                self.assertIn(0x87FEAC, p.trace)
                self.assertEqual((p.word(0x1D2A), p.word(SMALL + 42)), (SMALL + 32, 0x043A))

    def test_horizontal_scans_accept_the_lower_camera_edge_and_reject_the_upper_limit(self):
        before = preload.build(self.image, 6, self.events)
        for n, left in ((2, 32), (24, 1248), (25, 1344), (86, 6368), (87, 6528)):
            e = self.events[n]
            self.assertEqual(e.column * 32, left + 256)
            for dy in (-33, -32, 255, 256):
                p = deepcopy(before)
                self.assertEqual(_right(p, self.events, left - 1, e.y - dy, left + 127), [])
                admitted = _right(p, self.events, left, e.y - dy, left + 128)
                self.assertEqual(n in dict(admitted), -32 <= dy < 256)
                self.assertEqual(_right(p, self.events, left, e.y - dy, left + 128), [])

    def test_hotarion_reservation_can_block_and_rearm_the_newly_admitted_slot(self):
        p = preload.build(self.image, 6, self.events)
        self.assertEqual(_right(p, self.events, 1248, 512, 1376), [(24, ACTOR)])
        p.put(0x1F2C, 0xC0)
        self.assertEqual(_dispatch(p, 1248, 512, 1376), (0x87A45F,))
        self.assertIn(0x87A4E8, p.trace)
        self.assertEqual((p.word(ACTOR), p.byte(0x7EFA7A), p.byte(0x1F2C)), (0, 0, 0xC0))
        p.put(0x1F2C, 64)
        self.assertEqual(_right(p, self.events, 1248, 512, 1376), [(24, ACTOR)])
        self.assertEqual(_dispatch(p, 1248, 512, 1376), (0x87A45F, 0x87A6A1))
        self.assertEqual((p.byte(ACTOR + 45), p.byte(0x7EFA7A), p.byte(0x1F2C)), (128, 1, 0xC0))

    def test_camera_admission_then_delayed_window_and_subtraction_in_a_fixed_view(self):
        rows = corridor(self.image)
        for r in rows:
            t = r["age"]
            handler = 0x87A6A1 if t < 12 else 0x87A740 if t == 12 else 0x87A74D
            self.assertEqual(r["calls"], (0x87A45F, handler, 0x87F5FF, 0x87FDC7))
            self.assertEqual((r["bodyX"], r["relativeY"], r["hp"], r["owner"]), (284 - 6 * t, 56, 2, 64))
            self.assertEqual(r["phase"], 0 if t < 11 else 2 if t == 11 else 4)
            self.assertEqual(r["hdma"], 0 if t < 11 else 0xC0)
            self.assertEqual(r["controls"], ["17", "00", "00" if t < 12 else "20", "AF"])
            self.assertEqual(r["fixed"], [54, 86, 150])
            self.assertEqual(r["row56"], () if t < 11 else ((230 if t < 14 else 224, 255),))


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "Requires the approved X1 USA image")
class StageLadders(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X1")

    def test_two_short_bridges_reset_action_phase_and_preserve_arithmetic_flags(self):
        for entry, action in ((0x8196EE, 38), (0x819700, 42)):
            for flags in (N | Z, C | V | N):
                p = Probe(self.image, db=0x86, d=P, m=16, ix=16, a=0xA511, x=0xAB31, y=0x1234, p=flags)
                p.put(P + 2, 0x96FFFF, 3)
                p.run(entry)
                self.assertEqual((p.word(P + 2), p.byte(P + 4)), (action, 0x96))
                self.assertEqual((p.a, p.x, p.y, p.m, p.ix), (0xA500 | action, 0x31, 0x34, 8, 8))
                self.assertEqual(p.p & (C | V | N | Z), flags & (C | V))

    def test_mapped_opposites_select_down_but_up_at_the_top_overrides_jump(self):
        for y, raw, action, move, vy, gate in (
                (846, 0x0C00, 42, 376, -376, 1), (846, 0x8C00, 8, 0, -376, 0),
                (815, 0x0C00, 38, 0, -376, 1), (815, 0x8C00, 38, 0, -376, 1),
                (815, 0x8800, 38, 0, 376, 1)):
            p = _resting(self.image, 376, y)
            p.put(P + 2, 42)
            _, calls = _climb(p, raw)
            self.assertEqual((p.byte(P + 55), p.byte(P + 59)), (raw >> 8, raw >> 8))
            self.assertEqual((p.word(P + 28), p.byte(P + 2)), (vy & 65535, action))
            self.assertEqual((p.byte(P + 100), calls), (gate, int(move != 0)))
            self.assertEqual(p.word(P + 8) * 256 + p.byte(P + 7), y * 256 + move)

    def test_stage_five_rung_with_a_full_block_below_exits_to_idle(self):
        for x, y in ((6264, 248), (6088, 312)):
            p = _resting(self.image, x, y, stage=5)
            p.d = P
            p.put(P + 2, 42)
            p.put(P + 55, 4)
            p.run(0x818DE1, stop=STOP, limit=3000)
            self.assertEqual(p.trace.count(0x819D70), 2)
            self.assertIn(0x818E5E, p.trace)
            self.assertEqual((p.word(P + 2), p.byte(P + 100), p.word(P + 8)), (0, 0, y))
            self.assertNotIn(0x82825D, p.trace)

    def test_both_firing_requests_can_turn_before_the_capacity_check_rejects(self):
        for held, fresh, queued, facing in ((1, 64, 0, 64), (2, 0, 1, 0)):
            p = _resting(self.image, 376, 846)
            p.d = P
            p.put(P + 2, 42)
            p.put(P + 0x69, facing ^ 64)
            for offset, value in ((0x37, held), (0x3B, fresh), (0x59, queued), (0x35, 3), (0x67, 3)):
                p.put(P + offset, value)
            p.run(0x818DE1, stop=STOP, limit=3000)
            self.assertEqual(p.pc, 0x818E74)
            self.assertEqual([pc for pc in p.trace if pc in (0x819576, 0x81942B, 0x819441, 0x82833E)],
                             [0x819576, 0x81942B, 0x819441])
            self.assertEqual((p.byte(P + 0x69), p.byte(P + 0x35)), (facing, 3))

    def test_jump_and_hold_up_on_three_short_ladders(self):
        for x, y in ((376, 911), (568, 783), (776, 783)):
            rows = ladder(self.image, x)
            self.assertEqual([(r["age"], r["action"], r["sub"]) for i, r in enumerate(rows)
                              if not i or (r["action"], r["sub"]) != (rows[i-1]["action"], rows[i-1]["sub"])],
                             [(1, 6, 0), (2, 6, 2), (16, 36, 0), (17, 36, 1), (24, 42, 0), (25, 42, 1),
                              (57, 38, 0), (58, 38, 1), (71, 0, 0)])
            self.assertEqual([r["y"] for r in rows[14:24]], [y - 49] * 10)
            self.assertEqual((rows[23]["marker"], rows[23]["timer"]), (128, 42))
            self.assertEqual([r["y"] * 256 + r["fraction"] for r in rows[24:56]],
                             [(y - 49) * 256 + 182 - 376 * i for i in range(1, 33)])
            self.assertEqual([r["terrainGate"] for r in rows], [0] * 24 + [1] * 46 + [0])
            self.assertEqual([r["timer"] for r in rows[57:62]], [3, 2, 1, 0, 0])
            self.assertEqual([r["y"] for r in rows[57:62]], list(range(y - 120, y - 129, -2)))
            self.assertEqual([r["vy"] for r in rows[57:62]], [512] * 4 + [0])
            self.assertEqual([r["marker"] for r in rows[68:]], [0, 128, 128])
            self.assertEqual({(r["x"], r["y"], r["fraction"]) for r in rows[61:]}, {(x, y - 128, 182)})

    def test_down_from_the_top_applies_both_the_integer_shift_and_velocity(self):
        rows = ladder(self.image, 664)
        self.assertEqual([r["y"] for r in rows[:10]], [655] * 10)
        self.assertEqual((rows[9]["marker"], rows[10]["action"], rows[10]["sub"]), (128, 42, 1))
        self.assertEqual([r["y"] * 256 + r["fraction"] for r in rows[10:49]],
                         [(655 + 24) * 256 + 376 * i for i in range(1, 40)])
        self.assertEqual((rows[49]["action"], rows[49]["terrainGate"], rows[49]["y"], rows[49]["moves"]),
                         (8, 0, 736, 0))

    def test_mount_uses_the_successful_horizontal_probe_and_keeps_fraction(self):
        before = _resting(self.image, 376, 862)
        for at, offset, found in ((359, 248, False), (360, 8, True), (367, 8, True), (368, 0, True),
                                  (383, 0, True), (384, 248, True), (391, 248, True), (392, 248, False)):
            p = deepcopy(before)
            p.d = P
            p.put(P + 4, 0xA9)
            p.put(P + 5, at, 2)
            p.run(0x819FB1)
            self.assertEqual((p.byte(P + 134), bool(p.p & 2)), (offset, found))
            if found:
                p.put(P + 2, 0x24)
                p.put(P + 121, 0xABCD, 2)
                p.run(0x818D29, limit=1500)
                self.assertEqual((p.byte(P + 4), p.word(P + 5), p.word(P + 121)), (0xA9, 376, 0))

    def test_ladder_direction_priority_jump_and_shot_timer_block(self):
        before = _resting(self.image, 376, 846)
        before.d = P
        before.put(P + 2, 0x2A)
        before.run(0x818DE1, limit=3000)
        self.assertEqual(before.byte(P + 0x64), 1)
        for held, edge, clock, delta, vy, action in (
                (0, 0, 255, 0, 0, 42), (8, 0, 255, -376, 376, 42), (4, 0, 255, 376, -376, 42),
                (12, 0, 255, 376, -376, 42), (8, 0, 1, 0, 376, 42), (4, 128, 255, 0, -376, 8)):
            p = deepcopy(before)
            p.put(P + 0x37, held)
            p.put(P + 0x3B, edge)
            p.put(P + 0x50, clock)
            p.run(0x818DE1, limit=3000)
            self.assertEqual(p.word(P + 8) * 256 + p.byte(P + 7), 846 * 256 + delta)
            self.assertEqual((p.word(P + 28), p.byte(P + 2)), (vy & 65535, action))
            self.assertEqual((p.byte(P + 0x64), p.trace.count(0x82825D)), (int(action == 42), int(delta != 0)))
            self.assertEqual(p.byte(P + 0x50), clock if clock == 255 else clock - 1)


if __name__ == "__main__":
    unittest.main()
