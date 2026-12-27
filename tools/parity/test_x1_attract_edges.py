"""X1 demo setup, first device boundary and terminal handoff. No frame-count assumption."""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
import native_attract_inputs as attract
import test_x1_stage_admission as stage_entry
from native_probe import Probe


BYTES = dict(task=0x30, loader=0x40, map=0x50, light=0x70, level=0xB3, family=0x38,
             index=0x39, init=0x3A, phase=0x3B, sub=0x3C, video=0xB9B, logic=0xB9C,
             stage=0x1F7A, cp=0x1F81, skip=0x1F82, player=0xBA8, action=0xBAA, step=0xBAB,
             hp=0xBCF, state=0x18400, counter=0x18401, gate=0x1F24, result=0x1F23,
             exit=0x1F0B, passFlag=0x1E08, oldStage=0x1840B, oldCp=0x1840C, savedClock=0x1840A,
             selector=0xFFC6, trial=0xFFC7, ext80=0x1F80, guard=0x1F9A, flags=0xBB6, facing=0xBB9,
             hud=0x1F11, hudNext=0x1F12, faceMask=0xC11, status=0xBA9, readerMode=0x1F26)
WORDS = dict(x=0xBAD, y=0xBB0, seed=0xBA6, buttons=0xBDE, before=0xBE0, rise=0xBE2,
             cursor=0x18408, oldSeed=0x18402, savedY=0xD7, left=0x1E4D, top=0x1E50,
             previousTop=0x1E6C, vx=0xBC2, vy=0xBC4, remaining=0x1840D, task60=0x60, task70=0x70,
             scrollX=0xB4)

FIELDS = {name: (0x7E0000+offset, width) for width, table in ((1, BYTES), (2, WORDS))
          for name, offset in table.items()}
DEVICE = 0x818246
STOP = (*stage_entry.STOP, 0x808100, 0x8087A2, 0x8087B0, 0x80C43A, 0x849D07, 0x81816B)


def _require(ok, message):
    if not ok:
        raise ValueError(message)


def _sample(p):
    return {key: (p.byte if width == 1 else p.word)(addr) for key, (addr, width) in FIELDS.items()}


def _apply(p, fields):
    for name, (addr, width) in FIELDS.items():
        if name not in fields:
            continue
        value = int(fields[name])
        _require(0 <= value < 1 << (8*width), f"Out-of-range {name}")
        p.put(addr, value, width)


def _outer(p, pc, *, hooks=None, stops=STOP):
    p.run(pc, hooks=hooks or {}, stop=stops, limit=80000)
    _require((p.m, p.ix, p.d, p.db, p.s) == (8, 8, 0, 0x86, 0x1FF), "Unexpected outer state")


def _entry(image, seed, trial, selector, clock, fill):
    meta = attract.catalogue("X1", image)
    _require(trial in (0, 1), "Expected a two-way title counter")
    p = stage_entry.foreground(image, meta["stage"])
    # Explicit pre-copy controls. Bytes below the destination retain their old
    # values until the reset (state) or the first read (count and saved seed).
    _apply(p, dict(seed=seed, trial=trial, selector=selector, init=0x16, savedY=1, index=4, task=1,
                   logic=clock, state=fill, counter=fill, oldSeed=fill * 257))
    p.put(0xB3, 128)
    # End the prior title fade and omit graphics uploads. The normal MVN, state
    # dispatch and subsequent state and palette reset code run from the image.
    hooks = dict.fromkeys((0x808995, 0x80B301), stage_entry._omit)
    _outer(p, 0x808CB1, hooks=hooks)
    _require(p.pc == 0x808CC8 and p.trace.count(0x809038) == meta["moved"], "Title copy did not finish")
    trace = {"copied": _sample(p)}
    _outer(p, 0x809074)
    _require(p.pc == 0x808100 and 0x808A45 in p.trace, "Demo setup did not yield")
    trace["reset"] = _sample(p)
    # Use the reviewed foreground. Allow each background task to finish on its
    # first wait. No physical VRAM transfer or independent scheduler is inferred.
    hooks = dict.fromkeys((0x80BAD7, 0x80B301, 0x80B584, 0x80B58D), stage_entry._omit)
    waits = []

    def complete(cpu):
        waits.append(cpu.trace[-1])
        stage_entry._wait(cpu)

    hooks[0x808100] = complete
    _outer(p, 0x809074, hooks=hooks)
    _require(p.pc == 0x8090DA and 0x809DB4 in p.trace and 0x80DB87 in p.trace, "Missing level load")
    trace["loader"] = _sample(p)
    for step in range(1, 9):
        _outer(p, 0x809074, hooks=hooks)
        _require(p.pc == 0x80DCF0 and 0x80DC4C in p.trace, "Expected a camera preload step")
        trace[f"preload{step}"] = _sample(p)
    _outer(p, 0x809074, hooks=hooks)
    _require(p.pc == 0x808146 and 0x8089BD in p.trace, "Light task did not start")
    _require(p.word(0x72) == 0x89C9, "Unexpected light worker")
    trace["armed"] = _sample(p)
    return p, trace, waits


def entrance_trace(image, seed, *, trial=0, selector=0, clock=0, fill=0):
    """Read controller state and execute the real player prefix up to the device access."""
    p, trace, waits = _entry(image, seed, trial, selector, clock, fill)
    _require(waits == [0x809E08, 0x809E14, 0x809E59, 0x809E5F, 0x809E6A], "Unexpected wait sites")
    stage_entry._clear_lists(p)
    # Seed immediately before the first read so a measured value can be supplied.
    _apply(p, dict(seed=seed))
    _outer(p, 0x809074, stops=(*STOP, 0x809112))
    _require(p.pc == 0x809112 and 0x80E2D2 in p.trace, "No first demo input")
    trace["decoded"] = _sample(p)
    p.run(0x809112, stop=STOP, limit=80000)
    _require(p.pc == DEVICE and 0x80D203 in p.trace and p.d == 0x0BA8, "Wrong player boundary")
    _require((p.word(0x1F11), p.byte(0xC11)) == (0x0400, 0x40), "Unexpected gauge or orientation")
    trace["firstBoundary"] = _sample(p)
    return trace


def first_hud(image, boundary):
    """Two independent publishers with the observed orientation and new gauges.

    These cases start at their own instructions, in a fresh machine. No path
    through $81:8246 or $81:816B is assumed or executed.
    """
    p = Probe(image, db=0x86, d=0xBA8)
    _apply(p, boundary)
    _require((p.byte(0xC11), p.word(0x1F11)) == (0x40, 0x0400), "Expected the first player state")
    p.run(0x81818F, stop=(0x818197,))
    _require(p.pc == 0x818197 and 0x818195 in p.trace, "Orientation store missing")
    return remainder(image, _sample(p), gauges=(0, 4))


def remainder(image, observed, *, gauges=(2, 6)):
    """Isolated HUD and exit decision using supplied state after gameplay and camera."""
    p = Probe(image, db=0x86)
    _apply(p, observed)
    _require(gauges in ((0, 4), (2, 6)), "Expected new or active gauges")
    p.put(0x1F11, gauges[0])
    p.put(0x1F12, gauges[1])
    _require((p.byte(0x39), p.byte(0x3B)) == (6, 2), "Expected active demo state at $80:9126")
    _outer(p, 0x809126)
    _require(p.pc in (0x809148, 0x808100), "Unexpected demo decision")
    return _sample(p)


def _next_nmi(image, current):
    # Separate prefix only. Stop before the first device read and carry just
    # the pass flag forward. No scheduler or interrupt return is inferred.
    q = Probe(image, db=0x86)
    q.put(0x1E08, current)
    q.run(0x808168, stop=(0x80817D,))
    _require(0x808177 in q.trace and q.byte(0x1E08) == 0, "Missing NMI clear")
    return q.byte(0x1E08)


def finish_trace(image, seed, *, clock=None, hp=32, result=0, brightness=15,
                 last_seed=None, cp=0, task60=1, task70=1):
    """Fast-forward only the reader position. The two gameplay callbacks are omitted here."""
    _require(0 <= brightness <= 15, "Expected brightness 0..15")
    meta = attract.catalogue("X1", image)
    p = attract.load(image, meta, 0)
    # Use active HP and inactive boss gauges, as after the opening HUD.
    p.put(0x1F11, 2)
    p.put(0x1F12, 6)
    _apply(p, dict(seed=seed, index=6, init=2, phase=2, sub=1, hp=hp, result=result,
                   task60=task60, task70=task70, passFlag=1))
    _outer(p, 0x80E2D2)
    # The setup installs the first count and restores the recorded logic clock.
    # There is no need to repeat the full-stream test in native_attract_inputs.
    before = (meta["clock"]+meta["visits"]-2) & 255 if clock is None else clock
    end = meta["pairBytes"] - 2
    keys, duration = attract.unpack(p.byte(0x7F8440 + end), p.byte(0x7F8441 + end))
    _require(duration > 1, "Expected a repeated input at the terminal cursor")
    _apply(p, dict(cursor=end, counter=1, logic=before, cp=cp,
                   seed=seed ^ 0xFFFF if last_seed is None else last_seed,
                   buttons=keys, before=keys, rise=0))
    p.put(0xB3, brightness)
    trace = {"lastActive": _sample(p)}
    p.put(0x1E08, _next_nmi(image, p.byte(0x1E08)))
    _outer(p, 0x809074, stops=(*STOP, 0x809112))
    _require(p.pc == 0x809112 and 0x80E484 in p.trace, "Missing seed restore")
    trace["restored"] = _sample(p)
    hooks = dict.fromkeys((0x80D203, 0x80DC4C), stage_entry._omit)
    _outer(p, 0x809112, hooks=hooks)
    _require(p.pc == 0x809148 and 0x849086 in p.trace and 0x809131 not in p.trace,
             "The last input did not take priority")
    trace["terminal"] = _sample(p)
    levels = []

    def delay(cpu):
        levels.append(cpu.byte(0xB3))
        if len(levels) == 1:
            trace["leaving"] = _sample(cpu)

    p.put(0x1E08, _next_nmi(image, p.byte(0x1E08)))
    hooks[0x80810C] = delay
    _outer(p, 0x809074, hooks=hooks)
    _require(p.pc == 0x808100 and 0x80917C in p.trace and 0x809195 in p.trace and 0x809190 not in p.trace,
             "Missing exit path")
    _require(levels == list(range(brightness-1, -1, -1)) and p.byte(0xB3) == 128, "Unexpected fade")
    trace["exit"] = _sample(p)
    return trace


def light_trace(image, armed):
    """One $70 task per visit, starting from the new $89C9 light request.

    The prepared level and slot come from the loader. Reload the independent
    stack from the same table as $80:8066. Probe stops before task returns, so
    check each saved continuation and consume the two-byte return explicitly.
    """
    p = Probe(image, db=0x86)
    _apply(p, armed)
    _require((p.word(0x70), p.byte(0xB3)) == (0x0101, 0x80), "Expected a new light request")
    p.put(0x72, 0x89C9, 2)
    p.put(0x76, p.word(0x86806F), 2)
    trace = []

    def resume(pc):
        _require(p.word(p.s + 1) + 1 == (pc & 0xFFFF), "Unexpected light task continuation")
        p.s += 2
        p.run(pc, stop=(0x8080B9, 0x808994))

    for _ in range(32):
        p.x = 0x40
        p.run(0x8080AB, stop=(0x8080B9, 0x8080F7))
        if p.pc == 0x8080F7:
            resume(0x808992)
        if p.pc == 0x808994:
            resume(0x8089CC)
        _require(p.pc == 0x8080B9, "Light task did not yield")
        row = _sample(p)
        trace.append({k: row[k] for k in ("light", "level", "task70")})
        if p.byte(0x70) == 0:
            return trace
    raise ValueError("Unexpected light task duration")


def fade_trace(image, terminal):
    """Return the first 31 foreground task visits after a normal demo end.

    The two gameplay callbacks are excluded as in finish_trace. On each tick
    consume exactly the continuation left by the previous sleep, stopping when
    the worker changes from two ticks per step to its one-tick final wait.
    """
    p = Probe(image, db=0x86)
    _apply(p, terminal)
    _require((p.byte(0x3B), p.byte(0xB3)) == (4, 15), "Expected the full-bright exit")
    p.put(0x1E08, _next_nmi(image, p.byte(0x1E08)))
    p.s = p.word(0x868067)
    p.put(0xA0, 0)
    p.put(0x30, 3)
    hooks = dict.fromkeys((0x80D203, 0x80DC4C), stage_entry._omit)
    p.run(0x809074, stop=(0x8080B9, *stage_entry.STOP), hooks=hooks, limit=20000)
    _require(0x809195 in p.trace and 0x80810C in p.trace, "No terminal sleep")
    trace = []
    for i in range(31):
        if i:
            p.x = 0
            p.run(0x8080AB, stop=(0x8080B9, 0x8080F7))
            if p.pc == 0x8080F7:
                _require(p.word(p.s + 1) + 1 == 0x89B4, "Unexpected fade continuation")
                p.s += 2
                p.run(0x8089B4, stop=(0x8080B9,))
        _require(p.pc == 0x8080B9, "Unexpected scheduler branch")
        trace.append(dict(level=p.byte(0xB3), task=p.byte(0x30), delay=p.byte(0x31)))
    _require(0x808100 in p.trace, "Expected one final wait")
    return trace


def _claim(p, rows, row, previous, left, x, y, top, slot=0x1D08):
    stage_entry.layers._camera(p, left, top, x)
    p.put(0xBB0, y, 2)
    p.put(0x1E6A, previous, 2)
    p.d = 0
    p.run(0x80DC4C, stop=STOP, limit=5000)
    claims = stage_entry.preload.claims(p, rows)
    _require(claims == [(row.index, slot)], "Unexpected isolated event admission")
    _require(p.word(slot + 12) == (stage_entry.preload.OCCUPANCY + 5*row.index) & 0xFFFF,
             "Missing reservation link")
    return _status(p, slot)


def _status(p, slot):
    return dict(cp=p.byte(0x1F81), slot=p.byte(slot), init=p.byte(slot + 1), axis=p.byte(slot + 2),
                claim=p.byte(0x7E0000 | p.word(slot + 12)), x=p.word(0xBAD), y=p.word(0xBB0),
                left=p.word(0x1E4D), checked=int(0x81FF1C in p.trace),
                written=int(0x81FF4E in p.trace), released=int(0x828394 in p.trace))


def _marker_pass(p, left, x, y, top=1280, slot=0x1D08):
    stage_entry.layers._camera(p, left, top, x)
    p.put(0xBB0, y, 2)
    p.d = 0
    # Normal event pass, before the right-edge scanner of that same visit.
    p.run(0x80D3B1, stop=STOP, limit=3000)
    _require(0x81FF12 in p.trace, "No active marker")
    return _status(p, slot)


def checkpoint_trace(image):
    """Recreate the two admissions and the retreat using isolated event slots.

    Only the indicated camera and player positions are sampled. No intermediate
    motion, total slot pressure or claims by unrelated placements are inferred.
    """
    rows = stage_entry.placements.decode_directory(image, stage_entry.placements.DIRECTORIES["X1"])[3][2]
    p = stage_entry.preload.build(image, 3, rows)
    trace = {}
    marker = rows[152]
    _require((marker.address, marker.kind, marker.selector, marker.parameter, marker.x, marker.y) ==
             (0x858E9F, 2, 11, 1, 8016, 1392), "Unexpected stage-three marker")
    # The two preceding columns each occupy one event slot. Their controllers
    # run in the real event loop. Other route events are deliberately absent.
    for left, index, slot in ((7680, 148, 0x1D08), (7712, 151, 0x1D18)):
        _claim(p, rows, rows[index], left - 1, left, left + 128, 1359, 1280, slot=slot)
    trace[13716] = _claim(p, rows, marker, 7739, 7745, 7873, 1359, 1280, slot=0x1D28)
    trace[13717] = _marker_pass(p, 7751, 7879, 1356, slot=0x1D28)
    trace[14006] = _marker_pass(p, 7698, 7826, 1318, slot=0x1D28)
    trace[14007] = _marker_pass(p, 7695, 7823, 1320, slot=0x1D28)
    trace[14602] = _claim(p, rows, marker, 7742, 7744, 7872, 1330, 1280, slot=0x1D28)
    trace[14603] = _marker_pass(p, 7745, 7873, 1331, slot=0x1D28)
    trace[14677] = _marker_pass(p, 7886, 8014, 1359, slot=0x1D28)
    trace[14678] = _marker_pass(p, 7890, 8018, 1359, slot=0x1D28)
    return trace


def _health_hold(image, small, action):
    """Isolated post-contact item. Stop at the device boundary during release."""
    p = Probe(image, db=0x86, d=0x1628)
    for offset, value in ((0, 1), (1, 2), (2, 6), (10, 2), (11, int(small))):
        p.put(0x1628 + offset, value)
    _apply(p, dict(action=action, step=2, hp=30, guard=32, hud=2, hudNext=6))
    trace = {}
    for t in range(12275, 12285):
        p.run(0x82E33B, stop=STOP, limit=1600)
        _require(0x82E4CE in p.trace, "Health drop dispatch missing")
        if t == 12284:
            _require(p.pc == 0x849FBF and 0x849FB3 in p.trace, "Restore did not reach the device")
        else:
            _require(p.pc == 0x82E340 and (0x82E565 in p.trace or 0x82E59A in p.trace),
                     "Unexpected hold state")
        trace[t] = p.byte(0xC16), p.byte(0x1F18), p.byte(0xBCF) & 127
    return trace


def rapid_trace(image, *, hold=True, small=True, active=0, action=4):
    """202 visits around the continuous Fire Wave hold in the first demo.

    Frame labels refer to the private Snes9x sample. The action argument is the
    state saved by the pickup, not a fixed action for every player pass. Only
    pre-allocation input synthesis, charging and post-contact HP are included.
    """
    meta = attract.catalogue("X1", image)
    p = attract.load(image, meta, 0)
    p.put(0xBA6, 21231, 2)
    _outer(p, 0x80E2D2)
    p.d = 0xBA8
    p.run(0x81819E, stop=(0x8181BB,))
    _require((p.byte(0xC20), p.byte(0x1F99)) == (4, 255), "Unexpected setup")
    p.d = 0
    # Advance to the already selected pair immediately before the hold.
    start = 824
    held, duration = attract.unpack(p.byte(0x7F8440 + start), p.byte(0x7F8441 + start))
    _require(duration == 5 and not held & 0x4000, "Unexpected start of the interval")
    p.put(0xBDB, 8)
    p.put(0xBDD, active)
    _apply(p, dict(cursor=start, counter=duration, logic=72, buttons=held, before=held, rise=0,
                   flags=1, hp=30, phase=2, sub=1, init=2, index=6))
    trace = []
    cues = _health_hold(image, small, action) if hold else {}
    for t in range(12184, 12386):
        p.d = 0
        p.run(0x809074, stop=(0x809112, *STOP))
        _require(p.pc == 0x809112 and 0x80E2D2 in p.trace, "Missed the controller read")
        raw = p.word(0xBE2)
        p.d = 0xBA8
        p.run(0x818151, stop=(0x818154,))
        issued = int(0x819FF7 in p.trace)
        p.run(0x8197C8, stop=STOP, limit=2500)
        _require(p.pc not in STOP and p.s == 0x1FF, "Unexpected charge exit")
        # Charge precedes the item pass. The first nonzero pause therefore
        # affects the next visit, including the visit that releases the hold.
        if t in cues:
            pause, route, hp = cues[t]
            p.put(0xC16, pause)
            p.put(0x1F18, route)
            p.put(0xBCF, hp)
        row = _sample(p)
        trace.append(dict(frame=t, raw=raw, issue=issued, weapon=p.byte(0xBDB),
                          weaponMode=p.byte(0xC03), repeatCount=p.byte(0xC20),
                          block=p.byte(0xC25), ticks=p.byte(0xBFF), pause=p.byte(0xC16),
                          route=p.byte(0x1F18), currentHi=p.byte(0xBDF),
                          previousHi=p.byte(0xBE1), riseHi=p.byte(0xBE3),
                          **{k: row[k] for k in ("logic", "buttons", "before", "rise",
                                                 "cursor", "counter", "hp")}))
    return trace


def _values(row, fields):
    return tuple(row[k] for k in fields.split())


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "Requires the approved X1 USA image")
class AttractEdges(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X1")
        cls.setup = entrance_trace(cls.image, 21231, clock=97, fill=85)
        cls.power = rapid_trace(cls.image)

    def test_preexisting_state_below_the_copy_has_two_different_reset_sites(self):
        copied = self.setup["copied"]
        self.assertEqual(_values(copied, "stage oldStage oldCp index init trial selector"),
                         (3, 3, 0, 6, 0, 1, 0))
        self.assertEqual(_values(copied, "cursor remaining state counter oldSeed savedClock logic seed"),
                         (1818, 1818, 85, 85, 0x5555, 18, 97, 21231))
        reset = self.setup["reset"]
        self.assertEqual(_values(reset, "init phase cp guard state counter oldSeed"),
                         (2, 0, 0, 10, 0, 85, 0x5555))
        self.assertEqual(_values(self.setup["loader"], "sub hp savedY top previousTop hud hudNext"),
                         (1, 160, 256, 0, 65504, 0, 4))
        for i in range(1, 9):
            self.assertEqual(_values(self.setup[f"preload{i}"], "top previousTop phase counter oldSeed logic"),
                             (32*i, 65504, 0, 85, 0x5555, 97))
        self.assertEqual(_values(self.setup["armed"], "top previousTop phase task70 level"),
                         (256, 256, 2, 257, 128))

    def test_setup_read_overrides_the_clock_and_seeds_the_first_two_random_calls(self):
        row = self.setup["decoded"]
        self.assertEqual(_values(row, "logic oldSeed seed state counter cursor guard passFlag readerMode"),
                         (18, 21231, 26125, 2, 19, 0, 32, 1, 0))
        player = self.setup["firstBoundary"]
        self.assertEqual(_values(player, "status action flags facing faceMask x y seed hp"),
                         (2, 34, 1, 34, 64, 128, 256, 38613, 160))
        hud = first_hud(self.image, player)
        self.assertEqual(_values(hud, "phase hp facing hud hudNext logic seed"),
                         (2, 32, 98, 2, 6, 18, 38613))
        second = entrance_trace(self.image, 0x1234, trial=1, selector=2, clock=255, fill=0xA9)
        self.assertEqual(_values(second["firstBoundary"], "trial selector oldSeed seed logic"),
                         (0, 2, 0x1234, 38613, 18))

    def test_first_light_worker_uses_one_tick_at_each_alternate_visit(self):
        states = light_trace(self.image, self.setup["armed"])
        self.assertEqual([_values(row, "level task70") for row in states],
                         [(level, count) for level in range(2, 16) for count in (514, 258)] + [(15, 0)])

    def test_hit_and_health_flags_are_checked_after_hud_publication(self):
        row = first_hud(self.image, self.setup["firstBoundary"])
        self.assertEqual(remainder(self.image, row)["phase"], 2)
        poisoned = dict(row, hp=0x80, buttons=0x4134, before=0xAA56, rise=0x810A)
        result = remainder(self.image, poisoned)
        self.assertEqual(_values(result, "phase hp buttons before rise"), (4, 0, 0x4100, 0xAA00, 0x8100))
        with self.assertRaisesRegex(ValueError, "Expected active demo"):
            remainder(self.image, result)

    def test_fire_wave_and_pickup_recover_all_93_extra_edges(self):
        self.assertEqual(len(self.power), 202)
        self.assertEqual([row["frame"] for row in self.power if row["issue"]], list(range(12191, 12376, 2)))
        for row in self.power:
            self.assertEqual(row["rise"] ^ row["raw"], row["issue"] << 14)
            self.assertEqual(row["raw"], row["buttons"] & ~row["before"])
            self.assertEqual(row["logic"], (row["frame"]-12111) & 255)
            self.assertEqual(row["hp"], 30 + (row["frame"] >= 12279) + (row["frame"] >= 12283))
            self.assertEqual((row["route"], row["pause"]),
                             (1, 4) if 12275 <= row["frame"] <= 12283 else (0, 0))
        changes = [(r["frame"], r["weaponMode"]) for old, r in zip(self.power, self.power[1:])
                   if old["weaponMode"] != r["weaponMode"]]
        self.assertEqual(changes, [(12218, 3), (12297, 2), (12375, 1)])
        self.assertEqual([r["ticks"] for r in self.power if 12275 <= r["frame"] <= 12284], [92]*10)
        self.assertEqual([r["repeatCount"] for r in self.power if 12275 <= r["frame"] <= 12284],
                         [2, 1]*5)

    def test_activation_has_no_projectile_count_gate_and_item_size_is_ambiguous(self):
        self.assertEqual(rapid_trace(self.image, active=3), self.power)
        self.assertEqual(rapid_trace(self.image, small=False), self.power)

    def test_without_the_nonzero_saved_action_the_last_five_edges_disappear(self):
        no_hold = rapid_trace(self.image, hold=False)
        standing = rapid_trace(self.image, action=0)
        for other in (no_hold, standing):
            self.assertEqual([r["frame"] for r in other if r["issue"]], list(range(12191, 12366, 2)))
            self.assertEqual(next(r["frame"] for r in other if r["weaponMode"] == 1), 12366)
            self.assertEqual([r["raw"] for r in other], [r["raw"] for r in self.power])
        self.assertEqual((no_hold[-1]["hp"], standing[-1]["hp"]), (30, 32))

    def test_camera_retreat_rearms_the_same_placement_before_the_second_approach(self):
        visits = checkpoint_trace(self.image)
        self.assertEqual([v["claim"] for v in visits.values()], [1, 1, 1, 0, 1, 1, 1, 0])
        self.assertEqual([v["init"] for v in visits.values()], [0, 1, 1, 0, 0, 1, 1, 0])
        self.assertEqual([t for t, v in visits.items() if v["checked"]], [13717, 14603])
        self.assertEqual([t for t, v in visits.items() if v["released"]], [14007, 14678])
        self.assertEqual([t for t, v in visits.items() if v["written"]], [14678])
        self.assertEqual([t for t, v in visits.items() if v["cp"]], [14678])

    def test_strict_player_and_camera_boundaries_for_both_stage_three_markers(self):
        rows = stage_entry.placements.decode_directory(self.image, stage_entry.placements.DIRECTORIES["X1"])[3][2]
        for index, cp, top, left, x, y in ((152, 0, 1280, 7744, 8016, 1359),
                                          (110, 1, 2560, 4608, 4864, 2666)):
            def admit():
                p = stage_entry.preload.build(self.image, 3, rows)
                p.put(0x1F81, cp)
                _claim(p, rows, rows[index], left - 1, left, left + 128, y, top)
                return p

            p = admit()
            for dx in (-1, 0, 1):
                sample = _marker_pass(p, x + dx - 128, x + dx, y, top)
                self.assertEqual(_values(sample, "cp claim axis"), (cp + (dx > 0), int(dx <= 0), 0))
            q = admit()
            self.assertEqual(_marker_pass(q, x - 319, x - 191, y, top)["claim"], 1)
            self.assertEqual(_values(_marker_pass(q, x - 320, x - 192, y, top), "cp released"), (cp, 1))

    def test_last_input_restores_rng_before_the_caller_and_clears_phase_on_next_visit(self):
        trace = finish_trace(self.image, 21231, cp=1, hp=31, last_seed=60292, task60=0, task70=0)
        fields = "logic seed counter cursor state phase passFlag level cp oldCp"
        self.assertEqual([_values(v, fields) for v in trace.values()], [
            (32, 60292, 1, 1816, 2, 2, 1, 15, 1, 0),
            (33, 21231, 0, 1818, 4, 2, 1, 15, 1, 0),
            (33, 63719, 0, 1818, 4, 4, 1, 15, 1, 0),
            (34, 63719, 0, 1818, 4, 0, 0, 14, 1, 0),
            (34, 63719, 0, 1818, 4, 0, 0, 128, 1, 0)])
        self.assertEqual(_values(trace["leaving"], "index init sub hp buttons before rise"), (0, 0, 0, 31, 0, 0, 0))

    def test_twice_per_brightness_step_until_the_final_black_wait(self):
        terminal = finish_trace(self.image, 21231, hp=31, cp=1, task60=0, task70=0)["terminal"]
        visits = fade_trace(self.image, terminal)
        self.assertEqual([_values(v, "level task delay") for v in visits],
                         [(level, 2, delay) for level in range(14, -1, -1) for delay in (2, 1)]
                         + [(128, 2, 1)])

    def test_end_has_priority_over_result_and_clears_both_synthetic_tasks(self):
        trace = finish_trace(self.image, 0x1234, clock=255, hp=0, result=0x80, brightness=0)
        self.assertNotIn("leaving", trace)
        self.assertEqual(_values(trace["terminal"], "logic phase seed task60 task70"), (0, 4, 0x366A, 1, 1))
        self.assertEqual(_values(trace["exit"], "logic phase task60 task70 level"), (1, 0, 0, 0, 128))


if __name__ == "__main__":
    unittest.main()
