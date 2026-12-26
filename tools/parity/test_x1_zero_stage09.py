"""X1 stage $09. Compare the two placed Zero actors and the window-to-actor handoff.

The event scans and selected slots run on the pinned image. Resume records of
the separate text task are consumed after each enemy and short-effect pass.
Player entry, presentation, unrelated slots, interrupts and APU are outside
the experiment. Time starts at the first ally slot dispatch.
"""
from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
import native_camera_preload as preload
import native_dialogue_programs as dialogue
import native_placements as placements
from test_x1_bank83_riders import ACTOR, BOUNDARIES, SMALL, level, select, visit
from test_x1_intro_successors import WINDOW


ALLY = ACTOR
PORTRAIT = ALLY + 64
PLAYER = 0x0BA8
# Point, source placement, camera Y, selector and first free short slot.
ROUTES = {0: (0x859CFF, 2304, 0x17, SMALL + 32), 3: (0x859CF8, 1280, 0x18, SMALL)}
STOPS = (0x809A07, 0x809D0E, *BOUNDARIES, 0x818246, 0x81816B, 0x818526, 0x80CF02)


def setup(image, point):
    """Enter the selected loader with the foreground already available."""
    at, top, _, _ = ROUTES[point]
    events = placements.decode_directory(image, placements.DIRECTORIES["X1"])[9][2]
    row, = (r for r in events if r.address == at)
    p = level(image, 9)
    if point == 3:
        p.run(0x809C5E, stop=(0x809C63,))
    else:
        p.put(0x1F81, 0)
    p.run(0x80DB70, limit=4000)
    p.run(0x80DB87, limit=30000)
    p.run(0x80E60D, limit=2000)
    p.run(0x809C77 if point == 3 else 0x8099BA)
    p.put(0xD3, 0x040A if point == 3 else 0x0100, 2)
    p.put(0x1F9A, 16)
    p.put(0x1F11, 6)
    p.put(0x1F12, 6)
    p.put(0x1F7C, 64 if point == 3 else 0)
    if p.word(0x1E50) != top - 256 or p.word(0xD7) != top or p.byte(0x1F81) != point:
        raise ValueError("Unexpected checkpoint camera")
    for scan in range(1, 10):
        p.run(0x809976, stop=STOPS, limit=5000)
        if scan <= 8:
            if p.pc != 0x80DCF0 or p.word(0x1E50) != top - 256 + scan * 32:
                raise ValueError("Unexpected camera scan")
            if scan == 1 and (row.index, ALLY) not in preload.claims(p, events):
                raise ValueError("Zero was not claimed on the first scan")
    if (p.pc != (0x809D0E if point == 3 else 0x809A07) or p.d or p.s != 0x1FF
            or (p.word(ALLY + 5), p.word(ALLY + 8), p.byte(ALLY + 10)) != (160, top + 16, 0x33)):
        raise ValueError("Unexpected actor or loader return")
    # The test starts an independent actor pass. CP0 uses ordinary play after
    # READY. CP3 stays on the victory route. The player's own entry is omitted.
    if point == 0:
        p.put(0xD3, 4)
    p.put(0x1F26, 1)
    return p


def _task(image, host, mode):
    """Replay only the text worker and record one status per suspend unit."""
    profile = dialogue.PROFILES["X1"]
    selector = host.byte(0x1F32)
    q = dialogue.Reader(image, profile, selector, mode)
    for addr in range(0x1F32, 0x1F3E):
        q.put(addr, host.byte(addr))
    q.put(0x60, 2)
    q.put(0xA0, 0x30)
    samples = []

    def suspend(cpu, count=1):
        if cpu.trace[-1] == 0x80E817 and mode == "page":
            cpu.pulse = True
            cpu.put(profile.buttons, 0x80, 2)
        samples.extend([(cpu.byte(0x1F3C), cpu.byte(0x1F3D), cpu.byte(0x60))] * count)
        cpu.put(0xA4, 0)

    q.run(profile.task, hooks={profile.suspend: suspend,
                              profile.suspend + 12: lambda cpu: suspend(cpu, cpu.a & 255 or 256)},
          stop=(profile.end,), limit=150000)
    if q.pc != profile.end or q.byte(0x60):
        raise ValueError("Worker failed to retire")
    suspend(q)
    return samples


def _advance(p, t, slot=ALLY, *, window=False):
    if slot == ALLY:
        p.put(0xA3, 0, 2)
        p.put(0x1F25, 0)
    visit(p, t, slot, WINDOW if window else 0x80D546)
    if p.pc in BOUNDARIES:
        raise ValueError("Unexpected device boundary")


def run_scene(original, point, mode="start", *, portrait=True):
    """Return per-visit integer observations. No text, media or command streams."""
    p = deepcopy(original)
    if not portrait:
        for slot in range(PORTRAIT, ALLY + 15 * 64, 64):
            p.put(slot, 1)
    win = ROUTES[point][-1]
    samples = []
    start = None
    result = []
    for t in range(800):
        before = (p.byte(0x1F3C), p.byte(0x1F3D), p.byte(0x1F2C), p.byte(ALLY + 15))
        _advance(p, t)
        actor = dict(t=t, phase=p.byte(ALLY + 1), action=p.byte(ALLY + 2), step=p.byte(ALLY + 3),
                     timer=p.byte(ALLY + 52), marker=p.byte(ALLY + 15), frame=p.byte(ALLY + 23),
                     x=p.word(ALLY + 5), y=p.word(ALLY + 8), floor=p.byte(ALLY + 43), visible=p.byte(ALLY + 14),
                     latch=p.byte(0x1F7C), request=p.byte(0x1F23), player=p.word(0xBAA), lock=p.byte(0xC16),
                     oldProgress=before[0], oldMouth=before[1], oldWindow=before[2], oldMarker=before[3],
                     mouth=p.byte(ALLY + 59), queued=0x83F74A in p.trace, spawn=0x88A778 in p.trace,
                     walking=0x88A4F3 in p.trace, climbing=0x88A517 in p.trace, tick=0x88A49D in p.trace,
                     changed=0x88A491 in p.trace or 0x88A499 in p.trace)
        if actor["queued"]:
            actor["geometry"] = tuple(p.byte(win + k) for k in (4, 5, 7, 8, 6))
        if actor["spawn"] and portrait:
            actor["portrait"] = (p.byte(PORTRAIT + 10), p.byte(PORTRAIT + 11))
        if portrait and p.byte(PORTRAIT):
            _advance(p, t, PORTRAIT)
        if p.byte(win):
            _advance(p, t, win, window=True)
            if 0x83F5E5 in p.trace:
                if start is not None:
                    raise ValueError("Duplicate text launch")
                start = t
                samples = _task(p.image, p, mode)
                actor["worker"] = (p.byte(0x1F32), len(samples) - 1)
        if start is not None and t - start < len(samples):
            for addr, value in zip((0x1F3C, 0x1F3D, 0x60), samples[t - start], strict=True):
                p.put(addr, value)
        actor.update(progress=p.byte(0x1F3C), active=p.byte(0x60), window=p.byte(0x1F2C),
                     shortLive=p.byte(win), portraitLive=p.byte(PORTRAIT) if portrait else 0)
        result.append(actor)
        if not p.byte(ALLY):
            break
    return result, p


def zero_stage09_trace(image, point, mode="start"):
    return run_scene(setup(image, point), point, mode)[0]


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "Requires the pinned X1 cartridge")
class ZeroStage09(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        image = asm.load_game("X1")
        cls.routes = {point: setup(image, point) for point in ROUTES}

    def test_two_placements_and_prior_stage_latch(self):
        for point, original in self.routes.items():
            self.assertEqual((original.word(0xBAD), original.word(0xBB0)),
                             (128, 1280 if point == 3 else 2288))
            for init in (1, 0xC1):
                p = deepcopy(original)
                p.put(0x1F7C, init)
                _advance(p, 0)
                prior = bool(init & 0x80)
                retire = not point and prior
                self.assertEqual((p.byte(ALLY + 1), p.byte(ALLY + 2), p.byte(0x1F7C)),
                                 (4 if retire else 2, 0 if retire else 12, init if point else init | 128))
                self.assertEqual(0x88A3E5 in p.trace, not prior and not point)
                _advance(p, 1)
                if retire:
                    self.assertEqual((p.byte(ALLY), p.word(0xBAD)), (0, 128))
                else:
                    self.assertEqual((p.word(0xBAD), p.word(ALLY + 28), p.byte(ALLY + 23)), (96, 0xF800, 17))

    def test_dialogue_and_both_exit_paths_for_three_input_patterns(self):
        waits = {"start": (31, 39), "advance": (113, 119), "page": (425, 425)}
        for point, original in self.routes.items():
            _, top, selector, _ = ROUTES[point]
            for mode, pair in waits.items():
                with self.subTest(point=point, mode=mode):
                    rows, _ = run_scene(original, point, mode)
                    wait = pair[point == 3]
                    cue = 177 + wait
                    leave = cue + 91
                    self.assertEqual([r["t"] for r in rows if r["spawn"]], [27])
                    self.assertEqual([r["t"] for r in rows if r["queued"]], [87])
                    self.assertEqual(rows[27]["portrait"], (0x3C, 3))
                    self.assertEqual(rows[87]["geometry"], (128, 80, 88, 48, selector))
                    self.assertEqual(rows[177]["worker"], (selector, wait))
                    for t, row in enumerate(rows[:27]):
                        y = top + 16 + min(135, max(0, t - 1) * 8)
                        self.assertEqual((row["x"], row["y"], row["floor"] & 4), (160, y, 4 if t >= 18 else 0))
                        self.assertEqual((row["action"], row["step"]),
                                         (12, 0 if t == 0 else 2 if t <= 18 else 4) if t < 26 else (14, 0))
                    self.assertEqual([r["timer"] for r in rows[27:88]], list(range(60, -1, -1)))
                    self.assertTrue(all(r["step"] == 4 for r in rows[87:cue]))
                    self.assertEqual((rows[cue - 1]["progress"], rows[cue]["oldProgress"],
                                      rows[cue]["step"], rows[cue]["active"]), (2, 2, 6, 0))
                    self.assertEqual([r["t"] for r in rows if r["window"] & 128], list(range(87, leave - 1)))
                    self.assertEqual([r["t"] for r in rows if r["shortLive"]], list(range(87, leave)))
                    self.assertEqual([r["t"] for r in rows if r["portraitLive"]], list(range(27, cue + 1)))
                    self.assertTrue(all(r["step"] == 6 for r in rows[cue:leave]))
                    self.assertEqual(rows[leave]["oldWindow"], 0)
                    self.assertEqual(rows[leave]["step"], 10 if point else 8)
                    self.assertEqual(len(rows), leave + (31 if point else 35))
                    self.assertEqual((rows[-3]["visible"], rows[-2]["phase"], rows[-1]["phase"]),
                                     (0, 4 if point else 6, 0))
                    for row in rows[leave:-1]:
                        age = row["t"] - leave
                        if point:
                            moves = max(0, age - 7)
                            self.assertEqual((row["request"], row["y"], row["step"]),
                                             (10, top + 151 - 8 * moves, 12 if age >= 7 else 10))
                            self.assertEqual(row["climbing"], bool(moves))
                            self.assertEqual((row["player"], row["lock"]), (30, 30))
                        else:
                            lock = 0 if age == 33 else 30
                            self.assertEqual((row["request"], row["x"], row["player"], row["lock"]),
                                             (0, 160 + 4 * min(age, 32), lock, lock))
                            self.assertEqual(row["walking"], 1 <= age <= 32)
                    self.assertEqual((rows[-2]["x"], rows[-2]["y"]),
                                     (160, 1255) if point else (288, 2455))

    def test_portrait_exhaustion_preserves_victory_request_and_player_guard(self):
        rows, q = run_scene(self.routes[3], 3, portrait=False)
        self.assertEqual((len(rows), rows[177]["worker"], rows[306]["request"], rows[307]["request"]),
                         (338, (24, 39), 0, 10))
        self.assertEqual((rows[313]["marker"], rows[314]["oldMarker"], rows[314]["step"]), (128, 128, 12))
        self.assertEqual((rows[335]["y"], rows[336]["y"]), (1263, 1255))
        self.assertEqual((q.byte(0xC16), q.word(0xBAA), q.byte(0xBCF)), (30, 30, 16))
        # No player visits during the actor-only clock. Start a separate
        # controller visit from the retained lock and the posted request.
        for hp, phase, request, takes in ((16, 30, 10, True), (0, 30, 10, False),
                                          (16, 26, 10, False), (16, 30, 0x8A, False)):
            p = deepcopy(q)
            p.put(0xBCF, hp)
            p.put(0xBAA, phase)
            p.put(0x1F23, request)
            select(p, PLAYER)
            p.run(0x818258, stop=(0x81826C,))
            self.assertEqual((p.pc, p.word(0xBAA)), (0x8196E4, 26) if takes else (0x81826C, phase))
            p.d = 0
            p.run(0x809D2C, stop=(0x809D31,))
            self.assertEqual(p.pc, 0x809D31 if request & 128 else 0x809D4B)

    def test_player_lock_checks_both_bytes_and_window_exhaustion_has_no_retry(self):
        start = deepcopy(self.routes[0])
        for t in range(27):
            _advance(start, t)
        for action, step in ((0, 0), (0, 1), (0x22, 0)):
            p = deepcopy(start)
            p.put(0xBAA, action)
            p.put(0xBAB, step)
            p.put(0xC16, 0x44)
            _advance(p, 27)
            self.assertEqual(0x849FE6 in p.trace, not (action or step))
            self.assertEqual((p.byte(0xBAA), p.byte(0xBAB), p.byte(0xC16)),
                             (action, step, 0x44) if action or step else (30, 0, 30))
        p = start
        for t in range(27, 87):
            _advance(p, t)
        for slot in range(SMALL, SMALL + 31 * 32, 32):
            p.put(slot, 1)
        _advance(p, 87)
        self.assertIn(0x83F74E, p.trace)
        self.assertNotIn(0x83F750, p.trace)
        self.assertEqual((p.byte(ALLY + 3), p.byte(0x1F2C)), (4, 0))
        p.put(SMALL + 32, 0)
        for t in range(88, 188):
            _advance(p, t)
            self.assertNotIn(0x83F74A, p.trace)
            self.assertEqual((p.byte(ALLY + 3), p.byte(SMALL + 32)), (4, 0))
        # The actor only checks global progress. An artificial stale signal
        # moves the phase even when this actor never received a window.
        p.put(0x1F3C, 2)
        _advance(p, 188)
        self.assertEqual(p.byte(ALLY + 3), 6)
        _advance(p, 189)
        self.assertEqual(p.byte(ALLY + 3), 8)

    def test_old_mouth_controls_pose_and_route_is_sampled_again_at_window_retirement(self):
        p = deepcopy(self.routes[0])
        for t in range(87):
            _advance(p, t)
        p.put(0xD3, 10)
        _advance(p, 87)
        self.assertEqual(p.byte(SMALL + 32 + 6), 24)
        for old, new, progress, setter in ((0, 1, 1, 0x88A491), (1, 0, 1, 0x88A499),
                                            (1, 2, 1, 0x88A499), (1, 1, 1, None), (0, 1, 0, None)):
            p.put(ALLY + 59, old)
            p.put(0x1F3C, progress)
            p.put(0x1F3D, new)
            _advance(p, 88)
            self.assertEqual(p.byte(ALLY + 59), new)
            self.assertEqual([pc for pc in p.trace if pc in (0x88A491, 0x88A499)], [setter] if setter else [])
            self.assertEqual(0x88A49D in p.trace, bool(progress))
        p.put(0x1F3C, 2)
        _advance(p, 89)
        p.put(0xD3, 4)
        _advance(p, 90)
        self.assertEqual(p.byte(ALLY + 3), 6)
        p.put(0x1F2C, 1)
        _advance(p, 91)
        self.assertEqual((p.byte(ALLY + 3), p.word(ALLY + 26), p.byte(0x1F23)), (8, 1024, 0))


if __name__ == "__main__":
    unittest.main()
