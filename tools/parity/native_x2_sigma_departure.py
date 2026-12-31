"""B406. Measure the rematch exit after B405 and confirm the selected campaign stage independently."""
import argparse
from typing import NamedTuple

import annotated_routines as asm
import managed_x2_sigma_departure as host
from native_probe import M, X, Probe
from native_x1_factory_chute import address, check, sites
import native_x2_sigma_hub as hub
import test_x2_crab_rematch as route


DEST = asm.ROOT / "docs/parity/cloud-reviews/b406-sigma-departure.md"
PLAYER = 0x09D8


class Row(NamedTuple):
    step: int
    wait: int
    room: int
    marker: int
    speed: int
    height: int
    camera: int
    completion: int
    request: bool
    pose: bool
    endpoint: bool


def departure(start, used):
    p = hub.copy_hub(start)
    rows, snapshots = [], {}
    check((p.byte(0x1F36), p.byte(0x1FAE), p.byte(0x60)) == (0, 3, 0), "Wrong admission after dialogue")
    for i in range(66):
        if i in (3, 4, 36, 44, 65):
            snapshots[i] = hub.copy_hub(p)
        trace = hub.scene_pass(p, used)
        check(tuple(p.byte(a) for a in (0xD2, 0x1F39, 0x1FAD, 0x1FAE, 0x1FB4, 0x1FD4, 0x1FD9))
              == (8, 1, 12, 4, 1, 0, 255), "Campaign or room changed during departure")
        rows.append(Row(p.word(PLAYER+2), p.word(PLAYER+0x8B), p.word(0xD6), p.byte(PLAYER+15),
                        p.word(PLAYER+28), 256*p.word(PLAYER+8) + p.byte(PLAYER+7),
                        p.word(0x1E60), p.byte(0x1F36), 0x08B1BB in trace, 0x08B1EC in trace, p.pc == hub.STATUS))
        check((0x08B234 in trace) == (i > 44), "Unexpected rise visits")
    return rows, snapshots, p


def one(start, pc, used, changes):
    """Invoke only the player handler at the active PC, without changing the stage scheduler."""
    p = hub.copy_hub(start)
    p.d = PLAYER
    for key, val in changes.items():
        p.put(key, val, 2 if key == PLAYER+8 else 1)
    p.run(pc, limit=2200, hooks={0x8457: lambda c: None, 0x8549: lambda c: None})
    used.update(p.executed)
    return p


def decisions(snapshots, used):
    results = {}
    for stage, variant, admitted, repeat in (
            (12, 4, 1, 0), (11, 4, 1, 0), (11, 5, 1, 0), (11, 4, 0, 0),
            (12, 4, 1, 1), (11, 4, 1, 1), (9, 4, 1, 1), (8, 4, 1, 1), (8, 4, 1, 0)):
        changes = {0x1FAD: stage, 0x1FAE: variant, 0x1F39: admitted, 0x1FD4: repeat}
        a = one(snapshots[3], 0x08B15B, used, changes)
        b = one(snapshots[4], 0x08B198, used, changes)
        c = one(snapshots[36], 0x08B1C0, used, changes)
        check((a.byte(PLAYER+3), b.byte(PLAYER+3), c.word(PLAYER+0x8B)) == (6, 8, 0), "Phase gate")
        results[stage, variant, admitted, repeat] = (a.word(PLAYER+0x8B), 0x08B1BB in b.trace, c.byte(PLAYER+3))
    return results


def edges(snapshots, used):
    # The animation marker and the post-motion top edge are different gates.
    poses = {}
    for marker in (0x7F, 0x80):
        p = one(snapshots[44], 0x08B210, used, {PLAYER+15: marker})
        poses[marker] = (p.byte(PLAYER+3), p.word(PLAYER+28))
    top = {}
    before = snapshots[65]
    for dy in (0, 3, 4, 5):
        p = one(before, 0x08B234, used, {PLAYER+8: before.word(PLAYER+8) + dy})
        top[p.word(PLAYER+8) - p.word(0x1E60)] = (p.word(PLAYER+2), p.byte(0x1F36))
    return poses, top


class Selection(NamedTuple):
    press: tuple
    exit_visits: int
    stage: int
    checkpoint: int
    cursor: int
    variant: int
    loaded: int


def select(start, used, *, variant=None, gate=1, pattern=0):
    """A new, independent map session. Reuse the measured campaign values, preserving the map gate control."""
    p = Probe(start.image, db=6)
    p.keys, p.requests = [], []
    p.run(0x801A, stop=(0x8047,), limit=4000)
    p.run(0xCE41, limit=1400)
    for a in (0x7F5E, 0x6620):
        p.put(a, 0)
    for a in (0x1FD5, 0x1FAD, 0x1FAE, 0x1FB2):
        p.put(a, start.byte(a))
    for a in range(0x1FBA, 0x1FCA, 2):
        p.put(a, start.word(a), 2)
    if variant is not None:
        p.put(0x1FAE, variant)
    p.put(0x1FD2, gate)
    for a in range(0x6000, 0x6600):
        p.put(a, pattern)
    presses, exit_visits = [], 0
    for t in range(180):
        route.drain(p)
        p.put(0x09CB, t+1)
        p.put(0x09CC, t+1)
        mode, phase = p.byte(0xD1), p.byte(0x1E59)
        press = mode == 0 and phase == 10
        if press:
            presses.append(t)
        p.put(0xAD, 16 if press else 0)
        if mode == 0 and phase == 12:
            p.d = 0x1E58
            route.run(p, 0xBFF8)
            p.d = 0
            exit_visits += 1
        else:
            route.run(p, 0x96D1 if mode == 0 else 0x96F5, limit=40000)
        used.update(p.executed)
        if p.byte(0xD1) == 4:
            return Selection(tuple(presses), exit_visits, p.byte(0x1FAD), p.byte(0x1FB4),
                             p.byte(0x1FD5), p.byte(0x1FAE), t)
    raise ValueError("Missing map handoff")


def measure(run, used):
    rows, snapshots, finish = departure(run.saves[333], used)
    branches = decisions(snapshots, used)
    poses, top = edges(snapshots, used)
    # The stage-12 research fixture has no complete profile. Verify the zero-gate control separately.
    check(finish.byte(0x1FD2) == 0, "Unexpected map gate in the research fixture")
    selection = [select(finish, used, **kwargs) for kwargs in ({}, {"pattern": 255}, {"variant": 3}, {"gate": 0})]
    return rows, branches, poses, top, selection


SITES = (
    (0x2AEFF2, 8, 8, "D=$1518. Publish the gate completion after message closure."),
    (0x2AEFF7, 8, 8, "Promote the campaign variant before the player departs."),
    (0x00993A, 8, 8, "D=0. Enter stage phase eight."),
    (0x009941, 8, 8, "Low byte of 480. The next store sets the high byte to one."),
    (0x0895DC, 8, 8, "D=$09D8. Request player action $1A for the next dispatch."),
    (0x08C664, 8, 8, "Set action and clear +$03 on this path."),
    (0x08B0AF, 8, 8, "Use the byte offset in X to dispatch the action phase."),
    (0x08B0F0, 8, 8, "The ground flag from +$5E makes Z clear and selects +$03=$04."),
    (0x08B15F, 8, 8, "Z set skips the long delay if the admission flag is clear."),
    (0x08B168, 8, 8, "Compare variant against five. Equality also selects the short path."),
    (0x08B16F, 8, 8, "Stage equality selects the short path independently of the repeat flag."),
    (0x08B175, 8, 8, "C set for other stage IDs at least nine selects the long path."),
    (0x08B17E, 8, 8, "Write delay low byte 32. Clear high byte at +$8C."),
    (0x08B18A, 8, 8, "Long path only. Write high byte one after low byte $28."),
    (0x08B1AE, 8, 8, "Recheck stage equality. Z set returns before the celebration request."),
    (0x08B1C2, 16, 8, "Decrement the entire player delay. Z clear returns."),
    (0x08B1DA, 8, 8, "Read stage again after expiry. Z set skips the pose."),
    (0x08B1EC, 8, 8, "Long control selects pose $76 after installing phase $0A."),
    (0x08B1F8, 8, 8, "Install departure phase $0C, then +$64 and selector $71."),
    (0x08B212, 8, 8, "N clear on +$0F keeps ticking the departure animation."),
    (0x08B227, 16, 8, "Set upward speed to 2,726 subpixels per visit. X speed is zero."),
    (0x08B234, 8, 8, "First motion one visit after installing speed."),
    (0x00D827, 16, 8, "Subtract camera Y from the integer position after motion."),
    (0x00D82E, 16, 8, "Compare the difference plus 64 against 352. C clear admits −64 through 287."),
    (0x08B23B, 8, 8, "C clear returns without publishing exit."),
    (0x08B23F, 8, 8, "Write $FF to the completion byte outside the bounds."),
    (0x08BA88, 8, 8, "Select action $18 and reset its phase."),
    (0x0096D1, 8, 8, "D=0. The independent stage selector needs a nonzero map gate."),
    (0x0096D6, 8, 8, "Gate zero chooses the opening stage."),
    (0x00BF93, 8, 8, "D=$1E58, DB=$06. Cursor $3F fetches the fortress sentinel."),
    (0x00BFB8, 8, 8, "The confirmed fortress entry reads the current variant."),
    (0x00BFBD, 8, 8, "C clear for variants below four."),
    (0x00BFBF, 8, 8, "Variant four selects stage five."),
    (0x00BFC4, 8, 8, "Control variant three adds nine to select stage twelve."),
    (0x00BFC6, 8, 8, "Write stage and enter phase $0C."),
    (0x00BFFA, 8, 8, "Use the exit phase byte at +$02 as a second pointer-table offset."),
    (0x00C08C, 8, 8, "Increment mode twice on exit, then clear loader phase."),
    (0x00976C, 8, 8, "Reset checkpoint. The copied override at $1FB2 is zero."),
    (0x00977E, 8, 8, "Mode four is the load boundary used here."),
)


def pointers(image, pc, count):
    return tuple((pc & 0xFF0000) | int.from_bytes(asm.read(image, pc + 2*i, 2), "little")
                 for i in range(count))


def verify(image, used):
    for pc, m, ix, _ in SITES:
        flags = (M if m == 8 else 0) | (X if ix == 8 else 0)
        check((pc, flags) in used, f"Missing executed width {m}/{ix} at {pc:06X}")
    check(asm.read(image, 0x069954, 1) == b"\xff", "Wrong fortress sentinel")
    for pc in pointers(image, 0x00BFFD, 4):
        check((pc, M | X) in used, "Unvisited map exit phase")


def describe(image):
    used = set()
    run = hub.run(hub.approach(image), "start", used)
    result = measure(run, used)
    verify(image, used)
    return result


def phases(image):
    rows = []
    for name, base, labels in (
            ("Action $1A", 0x08B0B2, ("initialize", "await ground", "choose delay", "request gate",
                                     "count down", "victory pose", "departure", "rise")),
            ("Map exit", 0x00BFFD, ("first", "second", "third", "fourth"))):
        for i, target in enumerate(pointers(image, base, len(labels))):
            rows.append(f"| {name} | {2*i:02X} | {address(base+2*i)} | {address(target)} | {labels[i]} |")
    return "\n".join(rows)


def timeline(rows):
    lines = []
    for i in (0, 1, 2, 3, 4, 5, 35, 36, 42, 43, 44, 45, 64, 65):
        r = rows[i]
        lines.append(f"| {i} | {r.step & 255:02X}/{r.step >> 8:02X} | {r.wait} | {r.room} | "
                     f"{r.marker:02X} | {r.height // 256}+{r.height % 256}/256 | {r.camera} | {r.completion:02X} |")
    return "\n".join(lines)


def controls(branches):
    return "\n".join(f"| {a:02X} | {b} | {c} | {d} | {wait} | {int(request)} | {step:02X} |"
                     for (a, b, c, d), (wait, request, step) in branches.items())


def selectors(runs):
    return "\n".join(f"| {label} | {s.variant} | {s.press[0] if s.press else 'none'} | {s.exit_visits} | "
                     f"{s.stage} | {s.checkpoint} | {s.cursor} | {s.loaded} |"
                     for label, s in zip(("Map", "Inverted buffer", "Earlier variant", "Gate zero"), runs))


def host_rows():
    lines = []
    for mode in ("normal", "short"):
        last = None
        for line in host.visits(mode):
            key, *fields = line.split()
            if key != mode or fields[1] == last:
                continue
            last = fields[1]
            lines.append(f"| {mode} | " + " | ".join(fields[:7]) + " |")
    return "\n".join(lines)


def render(image, result):
    rows, branches, poses, top, selection = result
    root = f"https://github.com/sharivan/XSharp/blob/{host.REVISION}"
    engine = root + "/XSharp/Engine"
    top_lines = "\n".join(f"| {y} | {action & 255:02X}/{action >> 8:02X} | {signal:02X} |"
                          for y, (action, signal) in top.items())
    return f"""# B406 · X2 departure after Sigma and the next fortress selection

**Stage $0C bypasses the celebration at all three decisions.** X waits 32
visits, spends eight in the departure animation and clears the top on the
21st movement. The observed positive signal becomes $FF on visit **65**.
The tested engine takes **387** visits to hide the player. Its 264 extra
wait visits and 58 pose visits account for all 322 extra visits. One
controlled change to `X2VictoryBypass` removes the celebration request
and reproduces visit 65, with the original timeout, delay and rise speed.

**Variant four and a subsequent map confirmation have separate roles.**
The stage event writes variant four immediately. The checkpoint stays one
through departure. With an open map, eight acquired weapons and a new Start
edge on the fortress, the selector resolves stage five, checkpoint zero.
Connecting those two observations still requires checking the actual
return to the map in a continuing campaign.

This follows [B405](b405-sigma-hub.md) and the
[December 31 field notes]({root}/docs/parity/cloud-reviews/status-2026-12-31.md).
Use these results for X2 USA only. They provide no evidence for X1 or X3.

## Player and room clocks

The approved X2 image runs the B405 admission, transporter, stage, message
task and Start schedule again. B405 supplies a complete eight-bit rematch
mask before transfer. Define `d=0` as `t=333`, the first positive completion.
The worker has released. Replay all 66 stage passes with no pad input,
retaining the gate, bursts, camera and player. The stage reaches the
boundary before {address(hub.STATUS)} at `d=65` and stops there.

| d | +02/+03 hex | +8B word | room $D6 word | +0F hex | player Y | camera Y after pass | $1F36 hex |
|---:|---|---:|---:|---:|---:|---:|---:|
{timeline(rows)}

D=$09D8 for X. The stage sets $D2 to eight and $D6:$D7 to 480 at d=0.
At d=1 X receives action $1A. Grounded initialization at d=2 sets phase
four. The following visit stores 32 at $0A63. The request check at d=4
does not decrement this counter. The 32 decrements occupy d=5 through
36, where selector $71 begins directly. No stage pass executes the
celebration call site {address(0x08B1BB)} or the pose selector.
This records a branch decision only. Presentation queues and audio
requests are outside the execution model.

The marker at +$0F reaches $80 during d=43. The **next** dispatch at
d=44 sees N set and installs speed $0AA6 at +$1C without moving. Isolated
entry with marker $7F holds phase {poses[127][0]:02X}. With $80 it enters
phase {poses[128][0]:02X} and writes {poses[128][1]}.
Each subsequent rise subtracts 2,726 units of 1/256 pixel at +$07..09.
The 21st motion puts Y at 719+98/256. The final pass starts with camera
Y=787 and ends with 784. The table above records the latter.

Re-entering the motion handler with the same pre-d=65 camera and
shifting only integer player Y by 0, 3, 4 or 5 pixels gives the following
post-motion values. With horizontal position in range, −64 remains
admitted and −65 clears the player action.

| Y minus camera | +02/+03 hex | $1F36 hex |
|---:|---|---:|
{top_lines}

## Three independent decisions

Use separate copies of the d=3, 4 and 36 entries with D=$09D8, DB=$06
and 8-bit A/X/Y. Call {address(0x08B15B)}, {address(0x08B198)} and
{address(0x08B1C0)}. The last starts with delay one to test expiration
for every combination. Only the four listed bytes vary. The first row
matches the actual room. The others measure branch conditions and make
no claim that the hub naturally combines those stage IDs and flags.

| $1FAD hex | $1FAE | $1F39 | $1FD4 | initial delay | celebration calls | phase after expiry hex |
|---:|---:|---:|---:|---:|---:|---:|
{controls(branches)}

The short path is selected by zero admission, variant five, stage $0C,
or a nonzero repeat flag below stage nine. Stage $0B with variant four
still takes the long path. A fix based solely on variant four would
change that control. Preserve the three tests for independently changing
context. The stage-$0C path is sufficient in the measured rematch.

## Campaign controls

Start a **separate** stage-selector session from the research fixture's
stage $0C, variant four, cursor $3F, eight weapon words at $1FBA (all
$DC00, ownership bit 14 set) and zero $1FB2 override. Supply $1FD2=1
for the open map. The research fixture itself has $1FD2=0, retained in
the final row. No continuation through the intervening system tasks is
assumed. A newly initialized map need not inherit the departed room's
checkpoint or player coordinates.

Run the native map loop with idle input until phase $0A and give it a
single Start edge. The selector reads $FF at {address(0x069954)}, indexed
from {address(0x069915)} by the saved cursor. It consumes the variant
and updates $1FAD on that same confirmation. During phase $0C call the
exit dispatcher directly with D=$1E58, leaving out independent visual
map updates. Resume mode two to reach mode four. The exit dispatch
counts and chosen stage are the evidence here. Map visit indices are local
to this controlled harness. The presentation queues are drained and the
scratch buffer at $6000..65FF is filled with zeros or $FF.

| case | variant | Start index | exit visits | stage | checkpoint | cursor | mode four index |
|---|---:|---:|---:|---:|---:|---:|---:|
{selectors(selection)}

The independently run `X2StageSelectControl` returns the same stage,
checkpoint, cursor, confirmation count and exit count on these three
distinct route inputs. The resource work is acknowledged explicitly.
The zero-gate control routes to stage zero without a confirmation. Thus
variant four alone does not select the next stage in this experiment.

## Compiled host comparison

The local .NET 9 build is [`{host.BUILD[:9]}`](https://github.com/sharivan/XSharp/tree/{host.BUILD}).
The probe verifies portable PDB identities and {len(host.SOURCES)} source documents. The
[field revision `{host.REVISION[:9]}`]({root.replace('/blob/', '/tree/')}) matches 25 of them, including
the departure, selector and campaign methods. Both versions of `Player.cs`
are pinned separately. The later file changes wall handling, landing,
door holds and X3 presentation. These measurements apply to the tested
build. A run of the later binary remains open.

`PrepareX2VictoryRoom` supplies a grounded 16-HP player on a test floor,
dummy animation boxes and no real graphics. Camera Y=16 and player Y=175
give the same 159-pixel initial gap as the unshaken room. The fixture calls
[`FinishX2Rematches`]({engine}/X2RematchProgress.cs#L52) for stage 12 with
a campaign at variant three. It writes variant four and records the level
in `CompletedStages`. No new Maverick is credited. At entry and every
subsequent neutral player tick, both campaign observations are checked.

- `normal` leaves the engine's decision in place.
- `short` sets only `player.X2VictoryBypass=true` immediately after the call.
- `calls` counts X2 celebration requests without rendering anything.
  Rise distance is measured upward in 1/256-pixel units.
  The table lists each transition. The full check compares all 456 player
  records, two callback summaries and three selector records.

| case | d | phase | delay | room timer | calls | rise distance | visible |
|---|---:|---|---:|---:|---:|---:|---|
{host_rows()}

[`SkipX2VictoryPose`]({engine}/StageProgress.cs#L159) checks the final
stage-five context, imported flags and then campaign repeats. In this
stage-12 room it returns false. [`PlayerX2Victory`]({engine}/Entities/PlayerX2Victory.cs#L90)
also consults variant five, which leaves the rematch at variant four
eligible for all three celebration decisions. The first discrepancy in
the observed timing occurs when the delay is written at d=3. Changing
only the request at d=4 would preserve both delays and the pose.

For each case the first player visit after `Gone` enters `Fade`. The test
then calls `FadingControl.DoFrame` separately and observes the campaign
callback on the 61st call. The fixture intercepts the callback before
loading a level. Its timing is a host observation only. In source, the
[ordinary campaign callback]({engine}/Games/GameManager.cs#L601)
can fall through to [reloading the current stage]({engine}/BaseEngine.cs#L3062).
The [selector]({root}/XSharp.Gameplay.X2/X2StageSelectControl.cs#L249)
itself maps the variant correctly. Verify the real manager, map entry,
persistence of the eight ownership bits and the next player admission
before marking the campaign transition complete.

## Dispatch and instruction evidence

The first table uses little-endian offsets in banks $08 and $00.
Unvisited alternatives are included for context. Phase two and the
victory pose handler of action $1A are outside the measured short path.
All instruction rows below require the stated widths on an executed
stage, selector or control trace. Offsets refer to the headerless image.

| dispatcher | index hex | pointer bus / ROM | target bus / ROM | purpose |
|---|---|---|---|---|
{phases(image)}

| bus / ROM | A / X,Y bits | decoded instruction | observed role |
|---|---|---|---|
{sites(image, SITES)}

## Reproduction

Supply the approved private X2 USA path in `XSHARP_TEST_ROM_X2` and both
pinned source revisions in Git. To replay the compiled comparison, set
`XSHARP_TEST_SIGMA_DEPARTURE_BUILD` to the trusted historical build
directory containing the test assembly, dependencies and portable symbols.
Use a temporary directory outside the checkout. Without the optional
build, the report uses the verified record formulas and the test marks
the live comparison skipped.

```sh
python tools/parity/native_x2_sigma_departure.py --write
python tools/parity/native_x2_sigma_departure.py --build "$XSHARP_TEST_SIGMA_DEPARTURE_BUILD"
python -m unittest tools/parity/test_x2_sigma_departure.py -v
```

The 461 ASCII host records, each ending in LF, have SHA-256
`{host.digest(host.expected())}`. No game, movie, savestate or presentation
asset is part of this report. These checks add bounded observations to
B406 and do not change the project-wide parity count.
"""


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--write", action="store_true")
    parser.add_argument("--build")
    args = parser.parse_args()
    if args.build:
        host.verify(args.build)
    else:
        host.check_sources()
    image = asm.load_game("X2")
    page = render(image, describe(image))
    if args.write:
        DEST.write_text(page, encoding="utf-8", newline="\n")
    check(DEST.read_text(encoding="utf-8") == page, "Regenerate B406 with --write")


if __name__ == "__main__":
    main()
