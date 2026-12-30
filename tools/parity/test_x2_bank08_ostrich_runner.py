"""X2 USA Overdrive Ostrich runner and body handoff probes."""

from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
from native_probe import M, X, Probe
from test_x2_boss_victory import BODY, clear_queues, stage_fixture


SETUP, DELAY, RUN, TRANSFER, ANTICIPATION, JUMP, WAIT, FINISHED = range(1, 9)
CAMERA = (6048, 792)
MAIL = 0x7FCD90
COLUMNS = ("visit mode x y256 vx up right group frame remaining marker timer scale visible "
           "trailTicks trailVisible dust command signal fall bodyX bodyY bodyUp").split()


def signed(value):
    return (value ^ 32768) - 32768


def runner_start(image, body=BODY, *, returning=None, initial_hole=False, audio=False):
    """The room has just become ready. A numeric returning argument supplies a left or right exit X."""
    event, base = stage_fixture(image, 7)
    if (event.index, event.selector, event.x, event.y) != (99, 53, 6184, 908):
        raise ValueError("Unexpected stage-seven body")
    p = deepcopy(base)
    p.run(0xCE41, limit=1400)
    p.put(0x7F5E, 0)
    # Three 480-byte Cx4 result windows. Zeroes stand in for device output.
    for address in range(0x6000, 0x65A0):
        p.put(address, 0)
    p.put(0x1E5D, CAMERA[0], 2)
    p.put(0x1E60, CAMERA[1], 2)
    p.put(0x09DD, event.x if returning is None else 6176, 2)
    p.put(0x09E0, event.y, 2)
    p.put(0x09FF, 16)
    p.put(0x09D9, 2)
    p.put(0x0A03, 4)
    p.put(0x1F39, int(audio))
    p.put(body, 1)
    p.put(body + 10, event.selector)
    p.put(body + 5, event.x if returning is None else returning, 2)
    p.put(body + 8, event.y, 2)
    if returning is None:
        p.put(body + 2, 2)
    else:
        for off, value in ((1, 2), (2, 12), (17, 6), (18, 4), (22, 73), (39, 24), (59, 255)):
            p.put(body + off, value)
    if initial_hole:
        if body != BODY:
            raise ValueError("The slot-order control starts with the primary body")
        p.put(BODY + 65, 1)
    return p


def runner_turn(p, t):
    """Ordinary ascending type-three scan. The two command calls stop at their CPU arguments."""
    p.d = 0
    p.p |= M | X
    clear_queues(p)
    p.put(0x1F38, 0)
    p.put(0x09CC, t)
    commands = []

    def request(c):
        commands.append(c.a & 255)

    p.run(0xCEE4, stop={0xCEF1}, hooks={0x849D: request, 0x8457: request}, limit=9000)
    return tuple(commands)


def runner_row(p, t, body, runner, jumper, commands):
    r = p.byte(runner)
    j = p.byte(jumper)
    if j:
        mode = {0: TRANSFER, 2: ANTICIPATION, 4: JUMP, 6: WAIT}[p.byte(jumper + 1)]
    elif r:
        mode = {0: SETUP, 2: DELAY, 4: RUN}[p.byte(runner + 1)]
    elif p.byte(MAIL):
        mode = FINISHED
    else:
        raise ValueError("No active role or pending handoff")
    d = jumper if mode >= ANTICIPATION else runner
    trail = p.byte(runner + 52) if r and p.byte(runner + 1) == 6 else 0
    timer = p.byte(runner + 52) if mode == DELAY else p.byte(jumper + 55) if mode >= ANTICIPATION else 0
    transfer = 0x08F459 in p.trace
    writes = {a & 65535: v for a, v in p.writes if a >> 16 == 6 and 0x7F80 <= a & 65535 < 0x7F98}
    row = dict(visit=t, mode=mode, x=p.word(d + 5), y256=p.word(d + 8) * 256 + p.byte(d + 7),
               vx=signed(p.word(d + 26)), up=signed(p.word(d + 28)), right=int(bool(p.byte(d + 17) & 64)),
               group=p.byte(d + 22), frame=p.byte(d + 23) & 127, remaining=p.byte(d + 19), marker=p.byte(d + 15),
               timer=timer, scale=p.word(jumper + 51) if mode >= ANTICIPATION else 0,
               visible=p.byte(d + 14) >> 7, trailTicks=trail, trailVisible=int(bool(trail and p.byte(runner + 14) & 128)),
               dust=int(0x08F556 in p.trace), command=115 if 0x08F331 in p.trace else 0,
               signal=int(0x08F3E2 in p.trace), fall=int(0x08E851 in p.trace), bodyX=p.word(body + 5),
               bodyY=p.word(body + 8), bodyUp=signed(p.word(body + 28)))
    row.update(bodyAction=p.byte(body + 2), bodyStep=p.byte(body + 3), bodyRight=bool(p.byte(body + 17) & 64),
               mail=tuple(p.word(MAIL + i) for i in (1, 3, 5)), ready=p.byte(MAIL),
               addresses=(body, runner, jumper), runnerX=p.word(runner + 5), track=p.word(MAIL + 8),
               role4=0x08F160 in p.trace, role2=0x08F2C9 in p.trace, captured=0x08F38A in p.trace,
               consumed=0x08E851 in p.trace or 0x08F113 in p.trace, commands=commands,
               upload=p.trace.count(0x7E2689), transform=p.trace.count(0x7E2680),
               slice=tuple(writes.get(0x7F80 + i, -1) for i in range(24)) if transfer else (),
               staged=0x08F472 in p.trace, copy=0x08E3B0 in p.trace)
    return row


def runner_samples(image, body=BODY, *, returning=None, initial_hole=False, camera=None, audio=False):
    """Count t0 from the creation request and stop at the primary actor's actual read."""
    p = runner_start(image, body, returning=returning, initial_hole=initial_hole, audio=audio)
    places = [d for d in range(BODY, BODY + 192, 64) if d != body]
    runner, jumper = places[::-1] if initial_hole else places
    rows = []
    for t in range(350):
        if initial_hole and t == 1:
            p.put(BODY + 65, 0)
        if camera and t in camera:
            x, y = camera[t]
            p.put(0x1E5D, x, 2)
            p.put(0x1E60, y, 2)
        commands = runner_turn(p, t)
        row = runner_row(p, t, body, runner, jumper, commands)
        rows.append(row)
        if row["consumed"]:
            return rows
    raise ValueError("Missing primary handoff")


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class X2Bank08OstrichRunner(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")

    def probe(self, d=0, **registers):
        return Probe(self.image, db=6, d=d, **registers)

    def test_ready_opening_projects_the_two_actors_and_consumes_the_wait_signal_one_visit_later(self):
        rows = runner_samples(self.image)
        self.assertEqual(174, len(rows))
        self.assertEqual((94,), rows[0]["commands"])
        self.assertEqual((BODY, BODY + 64, BODY + 128), rows[0]["addresses"])
        self.assertEqual((5920, 920, 5920, 926 * 256, 2048),
                         tuple(rows[0][k] for k in ("bodyX", "bodyY", "x", "y256", "vx")))
        self.assertEqual((6058, 6232, 6234), tuple(rows[t]["x"] for t in (1, 88, 89)))
        self.assertEqual((25, 4), (rows[88]["frame"], rows[88]["remaining"]))
        self.assertEqual([3, 2, 1, 0], [rows[t]["trailTicks"] for t in range(89, 93)])
        self.assertEqual([1, 1, 1, 0], [rows[t]["trailVisible"] for t in range(89, 93)])
        self.assertEqual([0, 0, 0, 1], [rows[t]["visible"] for t in range(89, 93)])
        self.assertEqual([2, 1, 0, 0], [rows[t]["timer"] for t in range(89, 93)])
        self.assertEqual([0, 89, 111, 142, 172, 173],
                         [next(r["visit"] for r in rows if r[key])
                          for key in ("role4", "role2", "command", "captured", "signal", "fall")])
        self.assertEqual(list(range(4, 89, 4)), [r["visit"] for r in rows if r["dust"]])
        self.assertEqual([RUN] * 89 + [ANTICIPATION] * 22 + [JUMP] * 31 + [WAIT] * 30 + [FINISHED] * 2,
                         [r["mode"] for r in rows])
        self.assertEqual((2, 128, 1, 0), tuple(rows[110][k] for k in ("frame", "marker", "remaining", "command")))
        self.assertEqual((3, 128, 15, 115), tuple(rows[111][k] for k in ("frame", "marker", "remaining", "command")))
        for t in range(112, 142):
            i = t - 111
            self.assertEqual((6226, 1536 - 16 * i, 926 * 256 - 1536 * i + 8 * i * (i + 1),
                              max(4096, 10752 - 384 * i), int(t < 141)),
                             tuple(rows[t][k] for k in ("x", "up", "y256", "scale", "visible")))
        self.assertEqual((6226, 775, 0x0441), rows[142]["mail"])
        self.assertEqual(list(range(30, 0, -1)), [r["timer"] for r in rows if r["mode"] == WAIT])
        self.assertFalse(any(r["ready"] for r in rows[:172]))
        self.assertEqual((5920, 920, 1), tuple(rows[172][k] for k in ("bodyX", "bodyY", "ready")))
        self.assertEqual((6226, 775, -768, True, 4),
                         tuple(rows[173][k] for k in ("bodyX", "bodyY", "bodyUp", "bodyRight", "bodyStep")))
        self.assertEqual(list(range(90, 142)), [r["visit"] for r in rows if r["slice"]])
        self.assertEqual(list(range(92, 142, 3)), [r["visit"] for r in rows if r["staged"]])
        for r in rows:
            active = 90 <= r["visit"] <= 141
            self.assertEqual((int(active), int(active), active), (r["upload"], r["transform"], r["copy"]))
            if active:
                # Request registers only. No Cx4 output or graphic data enters the comparison.
                low, high = r["scale"] & 255, r["scale"] >> 8
                self.assertEqual((0, 0, 0, 20, 0, 0, 36, 0, 0, 40, 0, 0, 72, 0, 0, low, high, 0,
                                  low, high, 0, 24 * (r["visit"] % 3), 24, 0), r["slice"])

    def test_earlier_slots_delay_creation_or_advance_the_mailbox_read(self):
        for body, hole, first, second, read in (
                (BODY + 64, False, 1, 90, 174), (BODY + 128, False, 1, 90, 173), (BODY, True, 0, 90, 174)):
            rows = runner_samples(self.image, body, initial_hole=hole, audio=True)
            self.assertEqual((94, 39), rows[0]["commands"])
            self.assertEqual([first, second, 112, 143, 173, read],
                             [next(r["visit"] for r in rows if r[key])
                              for key in ("role4", "role2", "command", "captured", "signal", "consumed")])
            self.assertEqual((6226, 775, -768), tuple(rows[read][k] for k in ("bodyX", "bodyY", "bodyUp")))
            if hole:
                self.assertEqual(TRANSFER, rows[89]["mode"])
            else:
                self.assertEqual(SETUP, rows[0]["mode"])

    def test_each_visible_projection_uses_the_queue_behind_x(self):
        for returning in (None, 6000, 6368):
            with self.subTest(returning=returning):
                p = runner_start(self.image, returning=returning)
                runner, jumper = BODY + 64, BODY + 128
                seen = set()
                for t in range(330):
                    commands = runner_turn(p, t)
                    for d in (runner, jumper):
                        if p.byte(d) and p.byte(d + 14) & 128:
                            self.assertEqual(4, p.byte(d + 18), (t, d))
                            seen.add(d)
                    if runner_row(p, t, BODY, runner, jumper, commands)["consumed"]:
                        break
                self.assertEqual({runner, jumper}, seen)

    def test_return_runner_uses_directional_crossing_and_reloads_current_player_x(self):
        for x, right, transfer, crossing, projection in ((6000, 1, 179, 6176, 6168), (6368, 0, 180, 6174, 6182)):
            rows = runner_samples(self.image, returning=x)
            self.assertEqual((DELAY, 119, right), tuple(rows[0][k] for k in ("mode", "timer", "right")))
            self.assertEqual((DELAY, 1), tuple(rows[118][k] for k in ("mode", "timer")))
            self.assertEqual((RUN, 0), tuple(rows[119][k] for k in ("mode", "timer")))
            self.assertEqual(crossing + (-2 if right else 2), rows[transfer - 1]["x"])
            self.assertEqual((True, crossing), (rows[transfer]["role2"], rows[transfer]["runnerX"]))
            self.assertEqual(projection, rows[transfer + 1]["x"])
            self.assertEqual((1, 2), tuple(rows[transfer + 83][k] for k in ("signal", "bodyStep")))
            self.assertEqual((12, 4), tuple(rows[transfer + 84][k] for k in ("bodyAction", "bodyStep")))
            self.assertEqual((transfer + 85, 6176, 775, -1280, False, 10, 10),
                             tuple(rows[-1][k] for k in ("visit", "bodyX", "bodyY", "bodyUp", "bodyRight",
                                                       "bodyAction", "bodyStep")))

    def test_three_controller_slices_are_copied_before_nine_queue_records_are_appended(self):
        p = self.probe(BODY)
        p.run(0xCE41, limit=1400)
        p.put(0x7F5E, 0)
        p.put(0xA4, 8)
        p.put(0x1F38, 2)
        for i in range(1440):
            p.put(0x6000 + i, 1 + i // 480)  # synthetic result identifiers only
        for i in range(3):
            p.put(BODY + 51, 0x2A00 - 0x180 * i, 2)
            p.run(0x08F3EF, limit=1500)
            base = 0x7FC040 + 480 * i
            self.assertEqual([(base + j, 1 + i) for j in range(480)],
                             [(a, v) for a, v in p.writes if 0x7FC040 <= a < 0x7FC5E0])
            self.assertEqual((BODY, 6, 8, 8, (i + 1) % 3), (p.d, p.db, p.m, p.ix, p.byte(BODY + 62)))
            self.assertEqual((8, 2) if i < 2 else (80, 47), (p.byte(0xA4), p.byte(0x1F38)))
        for j in range(9):
            at = 0x508 + 8 * j
            self.assertEqual((128, 0x7000 + 256 * j, 160, 0xC040 + 160 * j, 127),
                             (p.byte(at), p.word(at + 1), p.word(at + 3), p.word(at + 5), p.byte(at + 7)))

    def test_runner_sign_extension_stops_at_the_jump_projection(self):
        p = runner_start(self.image)
        result = []
        for t in range(92):
            left = {1: 6080, 2: 6080, 90: 6052, 91: 6408}.get(t, 6048)
            p.put(0x1E5D, left, 2)
            runner_turn(p, t)
            if t in (1, 2, 3, 90, 91):
                result.append(p.word(BODY + (64 if t < 90 else 128) + 5))
        self.assertEqual([6074, 6076, 6062, 6228, 22790], result)


if __name__ == "__main__":
    unittest.main()
