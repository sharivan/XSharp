"""X1 USA. Compare the native guard and animation clocks to the captured controller build."""
import argparse
from copy import deepcopy
from hashlib import sha256
import json
import os
from typing import NamedTuple

import annotated_routines as asm
import native_armadillo_visits as visits
import native_x1_armadillo_guard as guard
from managed_clock_control import run_control
from managed_field_symbols import source_bytes, documents, SYMBOL_CHECK
from test_x1_armadillo import room, state, BOSS as B, motion, movement

PAGE = asm.ROOT / "docs/parity/cloud-reviews/b306-armadillo-clock.md"
BUILD = "ce0f310a6cdcdf87e155493f6df2f85840e8997f"
REVISION = "8a7af9301c118ab7fd0a0ed2444e5d8aa37d093b"
REFERENCE = (visits.ENTITY, visits.CONTROLLER, "XSharp.Bosses.X1/ArmadilloAtlas.cs",
             "XSharp.Bosses.X1/Controllers/ArmadilloArt.g.cs",
             "XSharp.Bosses.X1/Controllers/ArmadilloBallArt.g.cs",
             "XSharpShared/Engine/Enemies/Native/NativeSpriteAnimation.cs")
# Check this independent copy against the pinned OnThink block before compiling it.
# Do not import arbitrary text from the reference checkout into the test program.
ANIMATION = """
        bool restart = selector != Control.Selector || ball != Control.Ball || before == Phase.Delay;
        if (restart)
            animation.Set(Control.Ball ? ArmadilloAtlas.BallScripts : ArmadilloAtlas.Scripts, Control.Selector, ArmadilloAtlas.Read);
        else if (before is not (Phase.Ready or Phase.CounterRecovery or Phase.Wait or Phase.WaitGuard or Phase.VolleyGuard)
            && !(before == Phase.Fill && Control.PoseAge == 60 && (animation.Flags & 128) != 0))
            animation.Advance(0xAF0000, ArmadilloAtlas.Read);
"""
CONTROL = r"""
using System.Text.Json;
using XSharp.Bosses.X1;
using XSharp.Enemies.Common.Native;
using Phase = XSharp.Bosses.X1.ArmoredArmadilloState;
""" + SYMBOL_CHECK + r"""
while (Console.ReadLine() is string line) {
    using var inputs = JsonDocument.Parse(line);
    var run = inputs.RootElement;
    int stage = run.GetProperty("stage").GetInt32();
    var Control = new ArmoredArmadilloControl();
    var animation = new NativeSpriteAnimation();
    foreach (var v in run.GetProperty("inputs").EnumerateArray()) {
        var before = Control.State;
        int selector = Control.Selector;
        bool ball = Control.Ball;
        int col = v[7].GetInt32();
        var input = new ArmoredArmadilloInput(v[1].GetInt32(), v[2].GetInt32(), v[3].GetInt32(),
            (ArmoredArmadilloContacts)v[4].GetInt32(), OddGameplayTick:(v[0].GetInt32() & 1)!=0, Refight:stage==11,
            Threat:v[6].GetInt32() < 0 ? null : new ArmoredArmadilloThreat(v[8].GetInt32(), v[9].GetInt32()),
            GuardRoll:(byte)Math.Max(0,v[6].GetInt32()), DecisionRoll:v[5].GetByte(),
            Weapon:col < 0 ? ArmoredArmadilloWeapon.None : Armadillo.Classify(col), FreeShotSlots:8);
        var result = Control.Step(input);
        if (Control.State != Phase.Delay) {
""" + ANIMATION + r"""
        }
        Console.WriteLine(string.Join(" ", v[0], Control.State, animation.ScriptAddress, animation.Remaining,
            animation.Flags, animation.Frame, Control.Health, result.ClaimedThreat?1:0, result.Reflected?1:0,
            result.Fired?1:0, result.Radial?1:0, Control.GuardTicks, Control.Facing, result.MoveX,
            Control.Selector, Control.Delay));
    }
}
"""


class Case(NamedTuple):
    stage: int
    fork: int
    request: int  # seed for baseline runs
    player: int
    centered: int

    @property
    def hit(self):
        if self.fork and (self.player == 80 or self.centered):
            return {0: 9, 2: 13, 8: 10, 4: 13}[self.request]
        return None


class Input(NamedTuple):
    visit: int
    x: int
    y: int
    player: int
    contacts: int
    decision: int
    guard: int
    column: int
    dx: int
    dy: int


class Row(NamedTuple):
    visit: int
    phase: str
    script: int
    remaining: int
    flags: int
    frame: int
    health: int
    claimed: int
    reflected: int
    fire: int
    fan: int
    guard: int
    facing: int
    move_x: int


class Native(NamedTuple):
    inputs: Input
    body: Row
    reload_at: int
    delay: int


class Managed(NamedTuple):
    body: Row
    selector: int
    delay: int


def cases():
    for stage in (3, 11):
        for seed in (0, 9):
            yield Case(stage, 0, seed, 0, 0)
        for fork in (425, 456):
            for player, centered in ((80, 0), (-80, 0), (-80, 1)):
                for request in (0, 2, 8, 4):
                    yield Case(stage, fork, request, player, centered)


def launch(p, n, request):
    """Read the chosen record before the claim, even if contact later chooses a different slot."""
    distances = []
    data = p._data

    def watch(name, kind, arg, pc):
        if pc == 0x83BA82:
            guard.require((name, p.m, p.ix, p.db, p.d) == ("INC", 16, 16, 0x86, B), "Slot claim registers")
            slot = p.x
            delta = p.byte(0x860000 | p.word(slot + 32))
            if delta & 128:
                delta -= 256
            if p.byte(slot + 17) & 64:
                delta = -delta
            distances.append((slot, p.word(slot + 5) + delta - p.word(B + 5), p.word(slot + 8) - p.word(B + 8)))
        return data(name, kind, arg, pc)

    p._data = watch
    try:
        guard.advance(p, n, request)
    finally:
        del p._data
    return distances


def advance(p, n, *, firing=False, request=None):
    x, y, _, _ = motion(p, B)
    previous, player = state(p), p.word(0x0BAD)
    if firing:
        distances = launch(p, n, request)
    else:
        distances = []
        guard._scan(p, n, stop=guard.STOP)
        guard.require(p.pc in (0x80D50F, 0x80D538), "Missing boss visit")
    # Use the same contact latch and RNG call order as armadillo_trace. Debris can draw first.
    contact = p.byte(B + 43) if previous == "BallRebound" else 0
    draws = []
    for address, v in p.writes:
        if address == B + 43:
            contact |= v
        elif address == 0x860BA6:
            draws.append(v & 15)
    roll = 0
    for site in (0x83B4CD, 0x83B524, 0x83B647, 0x83B6B0):
        if site in p.trace:
            draw = p.trace[:p.trace.index(site)].count(0x849086)
            guard.require(1 <= draw <= len(draws), "Decision without a draw")
            roll = draws[draw - 1]
    choice = guard.claims(p, n)
    guard.require([d[0] for d in distances] == [r[1] for r in choice], "Mismatched guard claim")
    delta = distances[0][1:] if distances else (0, 0)
    # The push helper writes only the whole pixel word before terrain correction.
    if previous in ("WaitGuard", "VolleyGuard", "Counter"):
        raw = [v for addr, v in p.writes if (addr & 65535) in (B + 5, B + 6)]
        guard.require(not raw or len(raw) >= 2, "Incomplete horizontal push")
        dx = (int.from_bytes(bytes(raw[:2]), "little") - (x >> 8)) * 256 if raw else 0
    else:
        dx = movement(p, x, 4)
    column = p.byte(0x1F1D) if 0x849E12 in p.trace else -1
    inputs = Input(n, x >> 8, y >> 8, player, int(bool(contact & 3)) | ((contact & 12) >> 1),
                   roll, choice[0][3] if choice else -1, column, *delta)
    fan = 0x83B7D7 in p.trace
    body = Row(n, state(p), p.word(B + 20), p.byte(B + 19), p.byte(B + 15), p.byte(B + 23) & 127,
               p.byte(B + 39) & 127, int(bool(choice)), int(0x83B335 in p.trace),
               int(0x83B6D2 in p.trace or fan), int(fan), p.byte(B + 59), 1 if p.byte(B + 17) & 64 else -1, dx)
    caller = next((addr for addr in (0x83B822, 0x83B60A) if addr in p.trace), 0)
    if caller:
        check = (caller, 0x83B9C8, 0x83B9D7, 0x848F07, 0x848F3E)
        order = [p.trace.index(pc) for pc in check]
        guard.require(order == sorted(order), "Unordered idle request")
    return Native(inputs, body, caller, p.byte(B + 52))


def native(image):
    starts, runs = {}, {}
    for case in cases():
        stage, fork, request, side, centered = case
        if not fork:
            p = room(image, stage, request)
            rows = []
            for n in range(1, 581):
                rows.append(advance(p, n))
                if not request and n in (425, 456):
                    guard.require(state(p) == guard.FORKS[n], "Unexpected fork")
                    starts[stage, n] = deepcopy(p)
        else:
            p = deepcopy(starts[stage, fork])
            guard.require(p.word(B + 5) - p.word(0x1E4D) == -10, "Different entrance camera")
            guard.player(p, side, 4, False)
            if centered:
                p.put(0x1E4D, p.word(B + 5) - 128, 2)
            rows = runs[Case(stage, 0, 0, 0, 0)][:fork]
            for tick in range(192):
                rows.append(advance(p, fork + tick + 1, firing=True, request=request if tick == 0 else None))
        runs[case] = rows
    return runs


def managed(runs, build):
    for path in REFERENCE:
        guard.require(source_bytes(path, revision=BUILD) == source_bytes(path, revision=REVISION),
                      "Source changed since the control build " + path)
    text = source_bytes(visits.ENTITY, revision=REVISION).decode("utf-8-sig").replace("\r\n", "\n")
    guard.require(text.count(ANIMATION.strip()) == 1 and text.count("if (Control.State == Phase.Delay) return;") == 1,
                  "Review the pinned animation block")
    records = list(documents(build, REFERENCE, revision=REVISION))
    for case in cases():
        records.append(json.dumps(dict(stage=case.stage, inputs=[row.inputs for row in runs[case]])))
    output = iter(run_control(build, CONTROL, records, x1_bosses=True))
    observed = {}
    for case in cases():
        rows = []
        for _ in runs[case]:
            raw = next(output, "").split()
            guard.require(len(raw) == 16, "Incomplete host row")
            body = Row(int(raw[0]), raw[1], *map(int, raw[2:14]))
            rows.append(Managed(body, int(raw[14]), int(raw[15])))
        observed[case] = rows
    guard.require(next(output, None) is None, "Unexpected managed rows")
    return observed


def verify_native(runs):
    guard.require(set(runs) == set(cases()), "Missing room or request")
    for case, rows in runs.items():
        _, fork, request, side, _ = case
        count = fork + 192 if fork else 580
        guard.require(len(rows) == count and all(r.inputs.visit == r.body.visit == i
                                                for i, r in enumerate(rows, 1)), "Incorrect visit order")
        if not fork:
            continue
        start = runs[Case(case.stage, 0, 0, 0, 0)]
        guard.require(rows[:fork] == start[:fork], "Fork differs before firing")
        suffix = rows[fork:]
        attempts = [(t, r.inputs.guard, r.inputs.dx, r.inputs.dy) for t, r in enumerate(suffix) if r.body.claimed]
        want = [] if request == 8 and case.hit is None else [
            (int(request == 8), 4, (side // 80) * (57 if request == 4 else 64), 0 if request == 4 else -3)]
        guard.require(attempts == want, "Check the threat center and draw")
        touches = [(t, row.inputs.column) for t, row in enumerate(suffix) if row.inputs.column >= 0]
        expected = [] if case.hit is None else [(case.hit, {0: 0, 2: 1, 8: 3, 4: 2}[request])]
        if case.hit is not None and request == 4:
            expected += [(17, 2), (20, 2)]
        guard.require(touches == expected, "Different overlap sequence")
        guard.require([t for t, r in enumerate(suffix) if r.body.reflected] == [t for t, _ in touches],
                      "Unexpected reflection")
        fans = [t for t, r in enumerate(suffix) if r.body.fan]
        if not request or case.hit is None:
            guard.require(not fans and not any(r.body.phase.startswith("Counter") for r in suffix),
                          "Unexpected radial attack")
            continue
        hit = case.hit
        guard.require(fans == [hit + 109], "Fan marker changed")
        guard.require([suffix[hit + d].body.phase for d in (0, 1, 108, 109, 138, 139, 140, 170, 171)] ==
                      ["CounterStart", "Counter", "Counter", "CounterRecovery", "CounterRecovery",
                       "WaitStart", "Wait", "Jump", "Curl"], "Counter transitions")
        dx = sum(r.body.move_x for r in suffix if r.body.phase == "Counter")
        guard.require(dx == -(side // 80) * (12 if request == 4 else 4) * 256, "Push changed")
        guard.require([r.delay for r in suffix[hit + 109:hit + 171]] == list(range(30, -1, -1)) * 2,
                      "Independent recovery and waiting counters")
        for offset, site in ((139, 0x83B822), (140, 0x83B60A)):
            row = suffix[hit + offset]
            guard.require(row.reload_at == site and row.body[2:6] == (0xCD3C, 20, 128, 11),
                          "Expected a fresh idle script on consecutive visits")


def check_pair(case, rows, controller):
    guard.require(len(rows) == len(controller), "Inconsistent controller length")
    differences = 0
    for t, (original, observed) in enumerate(zip(rows, controller, strict=True), -case.fork):
        expected = original.body
        if case.hit is not None and case.request:
            offset = t - case.hit
            if 109 <= offset <= 170:
                guard.require(observed.delay == original.delay, "Gameplay delay changed")
            if 139 <= offset <= 170:
                guard.require(observed.selector == 7, "Unexpected idle selector")
            if 140 <= offset <= 170:
                guard.require(expected.remaining == 20, "Original idle countdown changed")
                expected = expected._replace(remaining=19)
                differences += 1
        if expected != observed.body:
            changed = [k for k in Row._fields if getattr(expected, k) != getattr(observed.body, k)]
            raise ValueError(f"Recheck {case}, t={t}, fields {changed}")
    return differences


def fingerprint(values):
    return sha256(json.dumps(values, separators=(",", ":")).encode("ascii")).hexdigest()


def verify(runs, controller):
    verify_native(runs)
    guard.require(set(controller) == set(runs), "Missing host case")
    differences = sum(check_pair(key, runs[key], controller[key]) for key in cases())
    guard.require(differences == 744, "Unexpected affected visit count")
    # Count shared entry prefixes only once, even though each host starts at admission.
    totals = []
    for source in (runs, controller):
        data = [(key, source[key][key.fork:]) for key in cases()]
        guard.require(sum(len(rows) for key, rows in data) == 11536, "Incorrect unique visit count")
        totals.append(fingerprint(data))
    return tuple(totals)


def instructions(image):
    yield "| SNES | ROM | A / index bits | Instruction | Effect |"
    yield "| --- | --- | --- | --- | --- |"
    for bus, note in (
        (0x83B7A5, "Apply horizontal push before stepping the counter script."),
        (0x83B7A8, "Advance the counter while substate 2 is active."),
        (0x83B7AC, "Read the new frame latch at +$17."),
        (0x83B7AE, "N clear skips further work on an unchanged frame."),
        (0x83B80B, "Store 30 at +$34 after the fan."),
        (0x83B80D, "Clear protection before checking weapons."),
        (0x83B816, "Decrement the recovery countdown, setting Z on the last visit."),
        (0x83B818, "Z clear returns without touching the pose."),
        (0x83B81C, "Select action 4, the waiting action."),
        (0x83B81E, "Clear its substate, selecting the setup branch next time."),
        (0x83B820, "Choose request zero."),
        (0x83B822, "Request idle on the final recovery visit."),
        (0x83B600, "On the next visit prepare substate 2."),
        (0x83B602, "Write it to +$03."),
        (0x83B606, "Set the independent wait to 30."),
        (0x83B608, "Choose the same request again."),
        (0x83B60A, "Repeat idle even with the same selector."),
        (0x83B9D7, "With armor intact, read selector 7 in DB $86."),
        (0x83B9DE, "Enter the script reader with assembly $62 in X."),
        (0x848F3C, "Read the first duration through the new pointer, DB $AF."),
        (0x848F3E, "Replace +$13 even when the previous duration is nonzero."),
    ):
        ins = asm.decode(image, bus, 8, 8)
        text = (ins.mnemonic + " " + ins.operand).strip()
        yield f"| `{asm.label(bus)}` | `{asm.offset(bus):06X}` | 8/8 | `{text}` | {note} |"


def render(image, runs, controller):
    native_sha, managed_sha = verify(runs, controller)
    links = "https://github.com/sharivan/XSharp/blob/" + REVISION + "/"
    assembly = "\n".join(instructions(image))
    return f"""# B306 · Armadillo asks for idle on two consecutive visits

The first difference is **after the radial attack**. Both controllers
start the fan 109 visits after the first guarded charge in all 24
counter paths. On return to waiting, X1 reloads the idle duration with
20 twice. The compiled control steps it to 19 on the second visit.
This difference lasts for 31 visits. The pose and the next action still
agree. It cannot explain a shot that never entered the guard.

This extends [the threat and contact check](b306-armadillo-guard.md)
and [the first room visits](../native-armadillo-visits/README.md).
Both rooms use X1 USA 1.0, SHA-1 `{asm.REVISIONS["X1"]}`. Times are
decimal. Addresses, request bytes and damage columns are hexadecimal.

## Request, contact and return

Run the first boss through its original terrain on stage 03 and the
rematch on stage 0B. Start from visit 425 in Wait or 456 in Volley.
At t0 put the standing player 80 pixels from the boss, set the draw
seed to 4 and issue one request through `81:93A8`. Run the weapon,
trail and first boss passes for 192 visits, including t0. Ignore
the button hold before the request.

| Request | First claim t | Contact t / column | Fan t | First idle t | Second idle t | Jump t | Curl t |
| --- | ---: | --- | ---: | ---: | ---: | ---: | ---: |
| 00 pellet | 0 | 9 / 00 | — | — | — | — | — |
| 02 first charge | 0 | 13 / 01 | 122 | 152 | 153 | 183 | 184 |
| 08 second charge | 1 | 10 / 03 | 119 | 149 | 150 | 180 | 181 |
| 04 arm wave | 0 | 13 / 02 | 122 | 152 | 153 | 183 | 184 |

The table covers 32 cases with X on the right or with X on the left
and a recentered horizontal camera. At `83:BA82` the vertical offsets
are -3 for ordinary shots and 0 for the arm muzzle. The signed horizontal
offsets have magnitudes 64 and 57 respectively. The pellet reflects
without starting a counter. The arm request has further contacts at
t17 and t20 in column 02. The resulting horizontal push totals 12 pixels
away from the player, compared with 4 for either other charge.

For 16 additional left-side controls keep the entry camera fixed. The
boss has reached screen X = -10 and the shots miss. Moving only `$1E4D`
to place the boss at screen X = 128 restores all 16 contacts. In the
fixed-camera cases the second charge never acquires a claim. The other
three requests still get a claim at t0. These are bounded position
controls. They do not establish that the player can stand there in a run.

## Two independent clocks

Let H be the first charged overlap. D remains `$0E68` during the
boss action. The primary, action and substate bytes are +$01..+$03.
The protection field at +$37 and guard ticks at +$3B are distinct
from both countdowns below.

| Visit | Phase after update | +$34 gameplay | +$13 native duration | Managed Remaining |
| --- | --- | ---: | ---: | ---: |
| H+109 | CounterRecovery | 30 | 20 | 20 |
| H+138 | CounterRecovery | 1 | 20 | 20 |
| H+139 | WaitStart | 0 | 20 | 20 |
| H+140 | Wait | 30 | 20 | 19 |
| H+169 | Wait | 1 | 20 | 19 |
| H+170 | Jump | 0 | 20 | 19 |
| H+171 | Curl | — | 17 | 17 |

The [request helper](../native-code/x1/x1-service-83b9c8.md) maps
request 0 through `86:C95D` (ROM `03495D`). Selector 7 indexes the
relative word at `AF:CCC6` (ROM `17CCC6`) from directory `AF:CCB8`.
On both calls the cursor at +$14..+$15 becomes `AF:CD3C` (ROM
`17CD3C`). The flag byte at +$0F is $80. The low seven bits at +$17
select pose 11. Compare the high-bit change latch separately.

{assembly}

The [controller]({links}{visits.CONTROLLER}#L153-L165) asks for selector 7
again on leaving WaitStart. In the [host update]({links}{visits.ENTITY}#L184-L191)
the selector and ball flag are unchanged and the old phase is WaitStart.
This takes [Advance instead of Set]({links}{REFERENCE[-1]}#L34-L56).
Wait then holds the value. Check the request itself before comparing
the actor's rendered pose. A test for the unchanged selector alone
misses the second native write.

## Scope and reproduction

The [probe](../../../tools/parity/native_x1_armadillo_clock.py) checks
four 580-visit runs without a shot, using seeds 0 and 9 in each room.
It also checks 48 continuations from seed 0. Counting the shared prefixes
once gives 11,536 visits. The 744 duration differences are the only
differences among the 14 compared fields. Those fields are visit,
phase, script cursor, duration, flags, frame, HP, claim, reflection,
fire, radial fire, guard ticks, facing and horizontal movement request.
The two consecutive gameplay countdowns also agree in all 24 returns.

The test uses the compiled Step, Classify, atlas and animation reader.
The tested assemblies were built from `{BUILD}`. The six relevant
source documents are byte-identical at `{REVISION}`. The control
checks both revisions, the portable symbols and the isolated host
animation block. It supplies positions, terrain flags, decision draws, the
already selected native threat and the fresh overlap column. The host
has eight available shot slots. Live weapon enumeration, the complete
OnThink method, projectile placement, graphics and full scene playback
remain open. This result has no X2 or X3 implication.

With the approved X1 image in `XSHARP_TEST_ROM_X1` and a trusted
.NET 9 Release test output with portable symbols in
`XSHARP_TEST_ARMADILLO_BUILD`, run
`python -B tools/parity/native_x1_armadillo_clock.py --write` and
`python -B -m unittest discover -s tools/parity -p test_x1_armadillo_clock.py`.
The digests cover the labeled runs in generator order with shared
prefixes omitted from continuations. No private frame data is needed
in the repository.

* Native inputs, observations, idle callers and delay · `{native_sha}`
* Managed observations, selectors and delay · `{managed_sha}`
"""


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--write", action="store_true")
    parser.add_argument("--build", default=os.environ.get("XSHARP_TEST_ARMADILLO_BUILD"))
    args = parser.parse_args()
    if not args.build:
        parser.error("Specify --build with the trusted Release test directory")
    image = asm.load_game("X1")
    runs = native(image)
    page = render(image, runs, managed(runs, args.build))
    if args.write:
        PAGE.write_text(page, encoding="utf-8")
    guard.require(PAGE.read_text(encoding="utf-8") == page, "Stale Armadillo clock report")
    print("Verified 52 paths, 24 radial responses and the 31-visit idle difference.")


if __name__ == "__main__":
    main()
