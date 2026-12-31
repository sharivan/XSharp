"""B343. X1 Sigma II checkpoint three to Rangda's first attack.

The only forked input is the number of neutral updates after teleport.
Keep the cartridge boundary separate. No recorded input or artwork is saved.
"""
import argparse
from functools import lru_cache
import re
import subprocess

import annotated_routines as asm
import native_x1_oam_order as oam
import native_placements as placements
from native_x1_rangda_orders import ENGINE, REVEAL, _row
from native_x1_oam_order import require
from test_x1_airport_route import (CaptureWindow, Passage, POINT, Unresolved, P, M, RIGHT, camera,
                                   fork, tick, location)
from test_x1_chameleon_axemax import BOUNDS, entry, foreground
from test_x1_fortress_victory import B, LEFT, RIGHT as EAST, NOSE

DEST = asm.ROOT / "docs/parity/cloud-reviews/b343-rangda-gate.md"
DOOR = 0x1658
CHILDREN = (EAST, LEFT, NOSE)
DELAYS = (0, 1, 2, 3, 6, 15)
ATTACKS = ("Rest", "Single", "Chase", "Split", "Volley")


class Observe(oam.Provenance):
    def __init__(self, cpu):
        super().__init__(cpu)
        self.draws = []
        self.source = None

    def append(self, pc):
        if pc == 0x809DBC:
            self.source = (self.cpu.db << 16) | (0xA780 + self.cpu.x)
        if pc == 0x849086:
            self.draws.append((self[-1], self.cpu.word(0xBA6)))
        super().append(pc)


class Gate(Passage):
    def byte(self, address):
        if address == 0x864216:
            (first, left), (last, right) = self.writes[-2:]
            require((first, last) == (0x864202, 0x864203) and self.trace[-1] in (0x80CF02, 0x80CF17),
                    "Unexpected multiplier read")
            self.put(0x4216, left * right, 2)
        return super().byte(address)

    def run(self, start, *, stop=(), hooks=None, limit=1000):
        stop = tuple(pc for pc in stop if pc != 0x80CF02)

        def release(owner):
            # Run the restore prefix to its first external read. The
            # separate caller suffix cannot depend on the checkpoint.
            require((owner.trace[-1], owner.d, owner.m, owner.ix) == (0x81E788, DOOR, 8, 8),
                    "Unexpected door release")
            q = CaptureWindow(owner, share=True)
            q.run(0x849FAD, stop=(0x849FBF,), limit=80)
            require(q.pc == 0x849FBF and q.s == owner.s and q.trace.count(0x849086) == 1
                    and not q.frames, "Unexpected restore boundary")
            self.restore = q.word(0xBA6), q.word(P+2)
            owner._ram = Unresolved(owner._ram)
            owner._ram.pop(POINT, None)

        def command(owner):
            require(owner.trace[-1] == 0x8087AA, "Unexpected command caller")
            self.commands.append(owner.a & 255)

        self.restore = None
        self.commands = []
        super().run(start, stop=stop, hooks={**(hooks or {}), 0x849FAD: release, 0x8087B0: command},
                    limit=limit)


def _ready(image, graphics):
    # Same foreground, input mapping and spawn split as begin(). Keep
    # the actual checkpoint selector and observe the job before READY.
    p = foreground(image, 10)
    for addr, value in ((0x1F81, 3), (0x1F9A, 16), (0x1F11, 6), (0x1F12, 6),
                        (0xC0, 0x17), (0xB3, 15), (0xD2, 6)):
        p.put(addr, value)
    for i, mask in enumerate(asm.read(image, 0x86EE20, 6)):
        p.put(0x7EFFC0+i, mask)
    visits = []
    for t in range(175):
        p.trace = trace = Observe(p)
        entry._ready_step(p, t)
        if t == 0:
            src = trace.source
            require(asm.read(image, src, 1) == b"\x07" and p.byte(0x1F08) == 7 and
                    p.word(0x42) == 0xB0A7 and
                    trace.index(0x809DBF) < trace.index(0x809E5C) < trace.index(0x809E5F),
                    "Checkpoint object request")
            graphics.seed(p)
        if t == 3:
            require((p.word(DOOR+10), p.word(DOOR+12), location(p, DOOR)) == (0x9107, 0xFB79, (5112, 103)),
                    "Missing second door")
        visits.extend(t for pc in trace if pc in (0x80B08B, 0x80B0A7, 0x83FE15))
    require(visits == [0] and p.word(0xD3) == 4 and not p.byte(0x1CE8), "Entry request or READY")
    q = fork(p, share=True)
    q.d = P
    q.run(0x818136, stop=BOUNDS, limit=3000)
    require(q.pc == 0x818246 and p.word(P+2) == 0x22, "Spawn setup")
    q = fork(p, share=True)
    q.p &= ~M
    q.run(0x808077, stop=(0x80807D,), limit=4)
    require((location(p, P), camera(p), p.word(0xBA6)) == ((4992, 0), (4864, 0), 0x0D37),
            "Checkpoint entry")
    return Gate(p), src


def _ink(p, src, graphics):
    points = {}
    for slot, index, piece in src.items:
        if slot not in CHILDREN:
            continue
        row = oam.stages._oam(p, index)
        part = oam.Part(slot, index, piece, row["x"], row["y"], row["size"],
                        int(row["tile"], 16), int(row["attribute"], 16))
        for xy, color in graphics.sample(part):
            points.setdefault(xy, color)
    return len(points), sum(p.word(0x300+2*v) != 0 for v in points.values()), sum(v == 207 for v in points.values())


def advance(word):
    high = (word * 3 >> 8) & 255
    return high << 8 | ((word + high) & 255)


def _command(image, draws):
    count, pair, side, repeat = draws
    right = side & 1
    value, = asm.read(image, 0x86D504 + (pair & 30) + right, 1)
    return (asm.read(image, 0x86D4F4 + (count & 15), 1)[0], "R" if right else "L", value, 2+(repeat & 3))


def _route(start, graphics, delay):
    p = fork(start)
    rows, sites, commands, samples = {}, {}, [], {}
    # u is the delay-zero clock. The physical update is u + delay.
    for u in range(199-delay, 658):
        p.trace = src = Observe(p)
        pcs = tick(p, RIGHT if 199 <= u <= 271 else 0)
        require(not ({0x80B08B, 0x80B0A7, 0x83FE15} & set(pcs)) and p.word(0x40) == 0,
                "New object load")
        require(p.byte(0x1F08) == (7 if u < 525 else 8), "Unexpected object selector")
        require((p.restore is not None) == (u == 323), "Unscheduled restore")
        if p.restore:
            restored = p.restore
        if u >= 323:
            require(POINT not in p._ram, "New checkpoint publication")
        if 424 <= u <= 524:
            require(p.byte(0x1F15) == 1 and p.word(B) == 1 and p.word(B+2) == 0 and
                    p.word(B+10) == 0x005D and p.word(B+12) == 0xFB7E and 0x88A985 not in pcs,
                    "Room should be admitted, pending the gate")
        if u == 525:
            require(pcs.index(0x81E801) < pcs.index(0x81E80E) < pcs.index(0x88A9AD) <
                    pcs.index(0x88A9BB) and not p.byte(0x1F15), "Release ordering")
        if (u-525) in REVEAL:
            _, address = REVEAL[u-525]
            require(_row(p, 0x480) == asm.read(p.image, address, 32), "Component palette")
        if u < 528:
            require(not set(CHILDREN).intersection(src.records), "Premature submission")
        elif u <= 559:
            sizes = tuple(sum(slot == parent for slot, _, _ in src.items) for parent in CHILDREN)
            require(sizes == (6, 6, 8), "Missing closed pose")
            if not delay:
                samples[u] = _ink(p, src, graphics)
        for pc in (0x81E715, 0x81E77B, 0x81E788, 0x81E7DE, 0x81E801, 0x88A9AD, 0x88A9D1,
                   0x88A9F4, 0x88AA09, 0x88AA3E, 0x88AA27, 0x88AA46, 0x88AAD0, 0x88AAEB, 0x88AE4E):
            if pc in pcs:
                sites.setdefault(pc, []).append(u)
        commands.extend((u, cmd) for cmd in p.commands)
        if u in (199, 271, 323, 423, 424, 441, 465, 524, 525, 526, 527, 528, 535, 559, 560,
                 562, 624, 625, 626, 627, 628, 656, 657):
            rows[u] = dict(player=location(p, P), action=p.word(P+2), camera=camera(p),
                           room=p.word(B), phase=p.word(B+2), door=p.word(DOOR), hp=p.byte(B+39),
                           draws=tuple(src.draws), rng=p.word(0xBA6), set=p.byte(0x1F08),
                           eyes=(p.word(EAST+2), p.word(LEFT+2)), owner=p.word(0x1F0E),
                           gate=(p.byte(EAST+48), p.byte(LEFT+48)))
        if u == 628:
            order = (p.byte(B+57), "R" if p.byte(EAST+2) else "L",
                     p.byte(EAST+2) | p.byte(LEFT+2), p.byte(B+58))
    return dict(rows=rows, sites=sites, restore=restored, commands=commands, samples=samples, order=order)


def _interpret(image, result):
    rows = result["rows"]
    count, issue = rows[627], rows[628]
    sequence = count["draws"] + issue["draws"]
    require(tuple(pc for pc, old in sequence) ==
            (0x809A96, 0x88AAD0, 0x809A96, 0x88AAEB, 0x88AAF6, 0x88AB15),
            "Unexpected room draw order")
    word = rows[626]["rng"]
    stream = []
    for pc, old in sequence:
        require(old == word, "Draw outside the observed sequence")
        word = advance(word)
        stream.append(word)
    require(count["rng"] == stream[1] and issue["rng"] == stream[-1], "Draw result")
    native = _command(image, [stream[1], *stream[3:]])
    model = _command(image, stream[1:5])
    require(native == result["order"], "ROM command disagreement")
    result.update(stream=tuple(stream), model=model)


@lru_cache(maxsize=1)
def describe(image):
    records = placements.decode_directory(image, placements.DIRECTORIES["X1"])[10][2]
    require([(r.index, r.kind, r.selector, r.parameter, r.x, r.y) for r in records[74:]] ==
            [(74, 2, 21, 119, 4896, 112), (75, 0, 7, 145, 5112, 103), (76, 3, 93, 0, 5344, 128)],
            "Door or room event")
    graphics = oam.ObjResource(image, 10, 7, 0x8F)
    p, src = _ready(image, graphics)
    for t in range(175, 199):
        pcs = tick(p, 0)
        require(not ({0x80B08B, 0x80B0A7, 0x83FE15} & set(pcs)), "Unexpected spawn task")
    require(not p.word(P+2) and location(p, P) == (4992, 111), "Waiting for control")
    routes = {}
    for delay in DELAYS:
        row = _route(p, graphics, delay)
        _interpret(image, row)
        routes[delay] = row
    return src, records[74:], routes


def check_host(image):
    def read(path):
        return subprocess.check_output(["git", "show", f"{ENGINE}:{path}.cs"], cwd=asm.ROOT, text=True)

    project = "XSharp.Bosses.X1/"
    pattern = read(project + "Controllers/RangdaPattern")
    for name, address, size in (("Counts", 0x86D4F4, 16), ("Pairs", 0x86D504, 32)):
        found = re.search(rf"{name} =>\s*\[([0-9,\s]+)\]", pattern)
        require(found and bytes(map(int, found[1].split(","))) == asm.read(image, address, size),
                "Different attack table")
    room = read(project + "RangdaRoom")
    section = room.split("case Stage.Choose:")[1].split("case Stage.Watching:")[0]
    require(section.count("Engine.RNG.NextValue()") == 4 and
            "if (rounds == 0) rounds = RangdaPattern.Rounds(Engine.RNG.NextValue());" in section and
            "int random = Engine.RNG.NextValue();" in section and
            "2 + (Engine.RNG.NextValue() & 3)" in section and
            "RangdaPattern.Attack(random, chooseRight, solo)" in section and
            "RangdaAttack { Rest, Single, Chase, Split, Volley }" in pattern and
            "Pairs[(random & 30) + (right ? 1 : 0)] >> 1" in pattern and
            "Counts[random & 15]" in pattern and "(Engine.RNG.NextValue() & 1) != 0" in section,
            "Different command control")
    require("fill - admission == 33 && battle - fill == 65" in read("tests/XSharp.LevelSmoke/RangdaSmoke")
            and "DoDelayedAction(0, Boss.Spawn)" in read("XSharp/Engine/BaseEngine")
            and "FadingControl.FadingLevel" in read(project + "RangdaPart")
            and "Value = SnesRandom.NextSeed(previous);" in read("XSharp/Engine/RNG")
            and "((high << 8) | ((seed + high) & 255))" in read("XSharpShared/Engine/SnesRandom"),
            "Different host checkpoints")


def _sites(image):
    for pc, m, x, note in (
        (0x809DBC, 8, 16, "Fetch the CP3 object selector through the stage and checkpoint row."),
        (0x809E5C, 8, 8, "Publish the object worker in slot $40 before the wait."),
        (0x81E788, 8, 8, "Restore action and draw once. Stop before the external read."),
        (0x81E78C, 8, 8, "Independent caller suffix requests traversal."),
        (0x81E7DE, 8, 8, "Enter the closing lock after camera equality."),
        (0x81E80E, 8, 8, "Clear the regular sweep restriction before the room runs."),
        (0x88A9B8, 8, 8, "Select group 8. No request to the object task here."),
        (0x88A9D1, 16, 8, "Advance to camera check after the unsigned player test."),
        (0x88A9F4, 8, 8, "Admit both eyes before the nose."),
        (0x88AA27, 16, 8, "Publish the room direct page to the gauge."),
        (0x809A96, 8, 8, "Advance the global stream on each admitted update."),
        (0x88AAD0, 8, 8, "Draw rounds. No attack draw follows this visit."),
        (0x88AAEB, 8, 16, "Use bits 1 through 4 as an even pair offset."),
        (0x88AAF6, 8, 16, "Bit zero becomes carry. Set selects right."),
        (0x88AB15, 8, 16, "Take the low two bits plus two as the repeat budget."),
        (0x88AE4E, 8, 8, "Clear the exclusion gate with V clear after BIT."),
    ):
        op = asm.decode(image, pc, m, x)
        yield (f"| {asm.label(pc)} | {asm.offset(pc):06X} | {m}/{x} | "
               f"{op.mnemonic} {op.operand} | {note} |")


def _command_name(order):
    rounds, side, value, count = order
    return f"{rounds} / {side} {ATTACKS[value//2]} × {count}"


def render(image, result):
    src, events, routes = result
    root = f"https://github.com/sharivan/XSharp/blob/{ENGINE}"
    base = root + "/XSharp/Engine"
    module = root + "/XSharp.Bosses.X1"
    rows = routes[0]["rows"]
    placements_table, approach, choices = [], [], []
    for r in events:
        placements_table.append(
            f"| {r.index} | {asm.label(r.address)} | {asm.offset(r.address):06X} | "
            f"`{r.kind:02X}/{r.selector:02X}/{r.parameter:02X}` | {r.x}, {r.y} |")
    for u, r in rows.items():
        if u > 628:
            continue
        approach.append(f"| {u} | {r['player'][0]}, {r['player'][1]} | {r['camera'][0]} | "
                        f"`{r['action']:04X}` | `{r['door']:04X}` | "
                        f"`{r['room']:04X}/{r['phase']:04X}` | {r['set']} | {r['hp']} |")
    for delay, row in routes.items():
        draws = " ".join(f"{word:04X}" for word in row["stream"])
        choices.append(f"| {delay} | {628+delay} | `{draws}` | {_command_name(row['order'])} | "
                       f"{_command_name(row['model'])} |")
    return f"""# B343. X1 Sigma II checkpoint three to the first exposed eye

The room appears in memory **101 updates before its first dispatch**.
The door admits the regular sweep on the update that finishes closing.
The room takes two further checks before it allocates any parts. Once
the gauge releases X, the round count and the eye command also run on
**separate updates**. The intervening global draw can change the eye,
attack and repeat budget.

This extends [the six elimination orders](b343-rangda-orders.md) with
the checkpoint, moving player, camera and gate. The reference is the
headerless X1 USA 1.0 image with SHA-1
`449a00631208fbcc8d58209e66d0d488674b7fb1`. All times are admitted
CPU updates. See the [tool](../../../tools/parity/native_x1_rangda_gate.py)
and [tests](../../../tools/parity/test_x1_rangda_gate.py) for the
counter and device boundaries. The host source is pinned to `79557df3a`.

## Admission and the object job

| Placement | Bus | File | Type / ID / parameter | X, Y |
| ---: | --- | --- | --- | --- |
{chr(10).join(placements_table)}

On t0 the [checkpoint lookup](../native-code/x1/x1-shared-809e36.md)
reads group 7 at `{asm.label(src)}`, file `{asm.offset(src):06X}`.
It registers the [object task](../native-code/x1/x1-service-80b087.md)
at `$80:B0A7` in slot `$40`. The first stage wait treats the job as
completed. Supply the metadata and palette writes from the independent
set 7 worker at the end of this entry call.

Placement 74 can request the same set on a crossing. CP3 starts beyond
that X and never executes the crossing request in these windows.
Placement 75 occupies `$1658` by t3. The room selects group 8 on t525.
There is no second object job request through the first exposure.
The group selector alone does not establish a reload during reveal.

## Door and controller clocks

Hold Right from t199 through t271 inclusive, then release all controls.
t0 starts the stage. t175 is the first teleport update after READY and
t198 ends with X at (4992,111). Camera top remains zero. The action is
the word at `$0BAA`. The next fields give the door and room words at
offset zero and the room word at +2. The last column gives the low HP
bits after the sweep. State words are hexadecimal.

| t | Player | Camera left | Action | Door | Room / phase | Set | HP |
| ---: | --- | ---: | --- | --- | --- | ---: | ---: |
{chr(10).join(approach)}

- The [door](../native-code/x1/x1-boss-door.md) takes X on t271 and
  requests the opening command on t313. The t323 restore prefix leaves
  player action `$0204` and seed `$2B96` before the external read.
  The independent caller suffix selects action `$1C`.
- Placement 76 occupies `$0E68` on t424. The saved marker is `$FB7E`.
  X passes the player threshold before the camera reaches 5120.
  Closing starts on t441. The room remains idle through t524 while
  `$1F15` restricts the regular sweep. On t525 the door clears the lock
  before `$88:A9AD`. The room immediately locks X again.
- The X and camera checks run on t526 and t527. OAM has **zero** child
  entries on t527. From t528 through t559 the writer accepts 6, 6 and
  8 entries for right eye, left eye and nose. For delay zero, every
  t528–534 submission covers 1,954 distinct opaque child coordinates,
  with 594 nonblack at OBJ row 4 index 15. From t535–559 all 1,954 are
  nonblack. These are pre-composition measurements from the ordinary
  writer, before line limits, BG priority, brightness and color math.
- The room writes paired palette steps on t535, t543, t551 and t559.
  Gauge owner `$1F0E=$0E68` follows on t560. The room increments HP
  on even updates t562–624. Full HP still holds X on t625. Release
  follows on t626 and the first weapon gate clears at t657.

## First decision with the scheduler running

Delay the start of Right by the listed number of neutral updates and
shift the release by the same amount. Keep every other initial condition
fixed. The issue column gives the absolute time. The six hexadecimal
words are the RNG states after the two draws on the previous update
(global and round count) and four on issue (global, pair, side, repeats).
The last two columns give rounds, side, attack and repeat count.

| Delay | Issue | Committed words | ROM | Same-visit model |
| ---: | ---: | --- | --- | --- |
{chr(10).join(choices)}

The [host tables]({module}/Controllers/RangdaPattern.cs#L8-L22) match
`$86:D4F4` (16 counts) and `$86:D504` (16 command pairs), at file
`0354F4` and `035504`. The [host chooser]({module}/RangdaRoom.cs#L155-L164)
consumes the count and the three attack draws in one call when both
eyes are active. Its [gameplay draw]({base}/BaseEngine.cs#L2582-L2589)
is outside this call. For a controlled comparison begin immediately
before the same count draw. Feed the chooser words 2–5. The original
uses words 2, 4, 5 and 6. The [host RNG]({base}/RNG.cs#L38-L44) and
[update rule]({root}/XSharpShared/Engine/SnesRandom.cs#L7-L11) suffice
because each selection masks only the low byte.

At delay 0 this changes Single to Chase. Delay 2 is a coincidental
match. Delays 6 and 15 change sides. Check the attack **and** the
committed state after the count-only update before diagnosing an
incorrect table. This comparison holds the incoming seed fixed. It
does not assume both systems reach that seed after the door.

## Handoff to the engine

The [CP3 smoke test]({root}/tests/XSharp.LevelSmoke/RangdaSmoke.cs#L17-L45)
waits for the door, requires 33 updates to fill setup and another 65
to release, then accepts either eye. The [host door]({base}/Entities/Objects/BossDoor.cs#L835-L854)
invokes [battle admission]({base}/BaseEngine.cs#L7435-L7456) at the end
of closing. Use **end of closing** as the first comparison point. The
native intervals are 35 updates to publishing the gauge and 66 more
to releasing X. Confirm the exact host marker positions before adjusting
timers. The [room]({module}/RangdaRoom.cs#L130-L164) combines the player
and camera checks and starts filling on the last reveal step. Check
the first increment in the [shared fill]({base}/Entities/Enemies/Bosses/Boss.cs#L365-L394)
against native t562. Compare the [part tint]({module}/RangdaPart.cs#L131-L138)
to the indexed result on the seven early submissions.

| Bus | File | M/X bits | Instruction | Interpretation |
| --- | --- | --- | --- | --- |
{chr(10).join(_sites(image))}

## Reproduction and limits

Run `python -B tools/parity/native_x1_rangda_gate.py --write --check-host`
with the approved private image and pinned commit. Omit `--write` to
check the report, or omit `--check-host` on a shallow checkout.
Run `python -B tools/parity/test_x1_rangda_gate.py` for the six routes.

Use [the admission hooks](../../../tools/parity/test_x1_stage_admission.py)
and [the player windows](../../../tools/parity/test_x1_sky_claw_capture.py).
As in the [airport release control](../../../tools/parity/test_x1_airport_route.py),
the independent restore prefix stops before `$84:9FBF`. Every later checkpoint read must fail until a
fresh write. No cartridge result is supplied. The [aim helper](../native-code/x1/x1-shared-80ceb0.md)
reads the unsigned product of the last two operands. Blocking command calls
are observed at the interface. No audio, DMA timing, interrupt, movie
or final picture is modeled. These are conditional CPU results for X1.
The host comparison uses source and arithmetic, without a running host.
No X2 or X3 behavior or complete gameplay parity is inferred.
"""


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--write", action="store_true")
    parser.add_argument("--check-host", action="store_true")
    options = parser.parse_args()
    image = asm.load_game("X1")
    if options.check_host:
        check_host(image)
    report = render(image, describe(image))
    if options.write:
        DEST.write_text(report, encoding="utf-8", newline="\n")
    require(DEST.read_text(encoding="utf-8") == report, "Regenerate the CP3 report with --write")


if __name__ == "__main__":
    main()
