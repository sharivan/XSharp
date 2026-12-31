"""P02. Disjoint player costs from the outer X3 phase dispatch to the post-action return."""
import argparse
from collections import Counter, defaultdict
from hashlib import sha256
import json
import os
from pathlib import Path

import native_x3_frost_shoulders as first
import native_x3_frost_complete as full
from native_x3_frost_carry import fp, require

DEST = first.DEST.with_name("p02-frost-actions")
BEGIN, SELECT, AFTER, END = 0x048054, 0x048241, 0x048244, 0x048059
SNAP = (BEGIN, SELECT, AFTER, END)
FIELDS = (1, 2, 3, 0x0E, 0x11, 0x13, 0x17, 0x27, 0x33, 0x56, 0x58, 0x5A, 0x5B,
          0x6B, 0x6E, 0x73, 0x7E, 0xA3, 0xAC)
MOTIONS = (0x02D6F8, 0x02D719, 0x02D736, 0x02D753, 0x02D76C,
           0x02D77F, 0x02D78E, 0x02D7C2, 0x02D7F3, 0x02D812)
PALETTE, TICK = 0x04AF13, 0x04B94A


def observe(tr, pc, rows):
    if pc == BEGIN:
        require(not rows, "Duplicate player phase")
    elif not rows or rows[-1][0] == END:
        return
    snapshot = ()
    if pc in SNAP:
        p = tr.p
        require((p.d, p.db, p.m, p.ix) == (first.PLAYER, 6, 8, 8), "Unexpected phase context")
        snapshot = (p.s, p.x, p.p, *[p.byte(p.d+j) for j in FIELDS])
    rows.append((pc, tr.elapsed, snapshot))


def visits(image, root):
    yield from first.scan(image, root, full.LAST, range(1 << 24), observe)


def field(snapshot, offset):
    return snapshot[3+FIELDS.index(offset)]


def pointer(image, base, index):
    require(0 <= index < 256 and not index & 1, "Not an aligned phase or action")
    return (base & 0xFF0000) + int.from_bytes(fp.asm.read(image, base+index, 2), "little")


def split(image, i, steps):
    require([pc for pc, _, r in steps if r] == list(SNAP) and
            steps[0][0] == BEGIN and steps[-1][0] == END, "Missing or repeated phase boundary")
    marks = {pc: (n, t, r) for n, (pc, t, r) in enumerate(steps) if r}
    start, pick, after, end = (marks[pc][2] for pc in SNAP)
    require([row[0] for row in (start, pick, after, end)] == [0x130, 0x12E, 0x12E, 0x130]
            and all(len(row) == 3+len(FIELDS) and row[2] & 0x38 == 0x30
                    for row in (start, pick, after, end)), "Incorrect phase stack or status")
    outer = field(start, 1)
    action = field(pick, 2)
    target = pointer(image, 0x04824B, action)
    select = marks[SELECT][0]
    require(outer == 2 and steps[1][0] == 0x048056 and
            pointer(image, 0x0480BF, outer) == steps[2][0] == 0x0481D0 and
            steps[2][1] - steps[0][1] == 92 and steps[select-1][0] == 0x04823F and
            pick[1] == action and steps[select+1][0] == target and
            steps[select+1][1] - steps[select][1] == 62, "Wrong indirect call or duration")
    t0 = steps[0][1]
    t1 = steps[select+1][1]
    t2 = marks[AFTER][1]
    t3 = steps[-1][1]
    # Frame layout: target, call site, start time, exclusive time, expected return opcode.
    frames = [[BEGIN, 0, t0, 0, None]]
    calls = []
    totals = [0, 0, 0]
    tracked = [0, 0, 0]
    for j in range(len(steps)-1):
        pc, t, _ = steps[j]
        next_pc, stop, _ = steps[j+1]
        op = fp.asm.read(image, pc, 1)[0]
        require(0 < stop-t <= 256, "Missing or nonintrinsic instruction clock")
        frames[-1][3] += stop-t
        if op in (0x20, 0x22, 0xFC):
            frames.append([next_pc, pc, stop, 0, 0x6B if op == 0x22 else 0x60])
        elif op in (0x60, 0x6B):
            require(len(frames) > 1, "Unbalanced call")
            dest, site, begin, own, ret = frames.pop()
            require(ret == op and next_pc == site + (4 if op == 0x6B else 3), "Unexpected service return")
            cost = stop-begin
            calls.append((len(frames), site, dest, cost, own))
            if dest == PALETTE or dest == TICK or dest in MOTIONS:
                part = 0 if dest == PALETTE else 1 if dest in MOTIONS else 2
                require((part == 0 and t0 <= begin < stop <= t1 or
                         part > 0 and t1 <= begin < stop <= t2) and
                        not any(a[0] in (PALETTE, TICK, *MOTIONS) for a in frames),
                        "Nested or misplaced display service")
                totals[part] += cost
                tracked[part] += 1
    require(len(frames) == 1 and frames[0][3] == 92 and
            sum(row[-1] for row in calls)+92 == t3-t0, "Phase work is incomplete")
    require(len(calls) > 1 and calls[-1][:4] == (1, 0x048056, 0x0481D0, t3-t0-92)
            and [r[2:4] for r in calls if r[1] == SELECT] == [(target, t2-t1)]
            and tracked[0] == 1, "Unexpected outer phase or selected action")
    # The two JSR opcodes belong to the prefix. The nested service times start on callee entry.
    palette, motion, tick = totals
    parts = [t1-t0-palette, palette, t2-t1-motion-tick, motion, tick, t3-t2]
    require(min(parts) >= 0 and sum(parts) == t3-t0, "Phase budget mismatch")
    return [i, *(field(row, k) for row in (start, pick, after, end) for k in (2, 3)), target,
            *parts, *tracked, field(start, 0xA3), field(pick, 0xA3), field(end, 0xA3)], calls


def dispatches(image, root):
    """Include the adjacent boundaries, preserving the same timing origin for all four regions."""
    from native_x3_frost_residual import ENTRY, NEXT
    bounds = []

    def capture(tr, pc, rows):
        if pc == ENTRY:
            bounds.clear()
        if pc in (ENTRY, 0x04804B, BEGIN, END, NEXT):
            bounds.append((pc, tr.elapsed))
        observe(tr, pc, rows)

    for i, rows in first.scan(image, root, full.LAST, range(1 << 24), capture):
        require([pc for pc, t in bounds] == [ENTRY, 0x04804B, BEGIN, END, NEXT],
                f"Unexpected dispatch boundaries on {i}")
        a, b, c, d, e = [t for pc, t in bounds]
        require(c == rows[0][1] and d == rows[-1][1], "Spans from different calls")
        yield i, rows, (b-a, c-b, e-d)


def digest(rows):
    return sha256(json.dumps(rows, separators=(",", ":")).encode()).hexdigest()


def profile(image, records):
    """Reduce uninterrupted CPU visits. Parent rows contain nested calls, so add exclusive costs only."""
    from native_x3_frost_spark import cohort, MARKS
    services = defaultdict(list)
    classes, breakdown = defaultdict(list), defaultdict(list)
    clean, reduced, gates, examples = Counter(), [], [], []
    for i, steps, outer in records:
        row, calls = split(image, i, steps)
        after = next(j for j, s in enumerate(steps) if s[0] == AFTER)
        require([s[0] for s in steps[after:]] ==
                [AFTER, 0x048246, 0x048248, 0x04A600, 0x04A602, 0x04A604, END],
                "New cleanup path")
        clean[field(steps[after][2], 0xAC), field(steps[-1][2], 0xAC)] += 1
        gates.append((i, [(pc, t) for pc, t, _ in steps if pc in MARKS]))
        for depth, site, dest, clocks, own in calls:
            if depth == 2 and site != SELECT:
                services[site, dest].append([clocks, own])
            if dest in (PALETTE, TICK, *MOTIONS):
                breakdown[dest].append(clocks)
        if i in (350, 733, 789, 828):
            examples.append([i, [list(call) for call in calls]])
        row.extend(outer)
        reduced.append(row)
        classes[row[3], row[9]].append(row)
    groups = []
    for (action, pc), rows in sorted(classes.items()):
        groups.append([action, pc, len(rows), rows[0][0], rows[-1][0],
                       *[sum(row[k] for row in rows) for k in range(10, 19)]])
    picks = (13, 350, 732, 733, 735, 789, 828, 996, 997, 1120, 3187, 3191, 3565, 5515)
    result = dict(
        schema=1, case="P02", game="X3", romSha1=fp.asm.REVISIONS["X3"],
        visits=len(reduced), sequence=digest(reduced),
        totals=[sum(row[k] for row in reduced) for k in (*range(10, 19), 22, 23, 24)],
        groups=groups, cleanup=[[*key, n] for key, n in sorted(clean.items())],
        prepass=hist(row[22] for row in reduced),
        pending=hist(row[19] for row in reduced),
        changes=[sum(r[k:k+2] != r[k+2:k+4] for r in reduced) for k in (1, 3, 5)],
        redirects=[[*key, n] for key, n in sorted(Counter((r[1], r[3]) for r in reduced if r[1] != r[3]).items())],
        services=[[*key, len(cases), sum(a for a, b in cases), sum(b for a, b in cases)]
                  for key, cases in sorted(services.items())],
        helpers=[[pc, hist(times)] for pc, times in sorted(breakdown.items())],
        calls=examples, examples=[row for row in reduced if row[0] in picks],
        recoil=[list(v) for v in cohort(gates)],
    )
    base = json.loads(full.DEST.with_suffix(".json").read_bytes())
    require([r[0] for r in reduced] == [t for t in range(13, full.LAST+1) if t not in base["held"]],
            "Dispatch first or last visit changed")
    require(not any(r[20] or r[21] or r[15] != 172 for r in reduced), "Pending request or cleanup changed")
    return result


def hist(values):
    return [[v, n] for v, n in sorted(Counter(values).items())]


def verify(d, image=None):
    def saved(name):
        return json.loads(DEST.with_name("p02-frost-"+name+".json").read_bytes())

    require((d["schema"], d["case"], d["game"], d["romSha1"], d["visits"]) ==
            (1, "P02", "X3", fp.asm.REVISIONS["X3"], 5482), "Wrong study or revision")
    expected = [16652384, 5890608, 11033324, 1732914, 2091462, 942904, 5482, 3168, 5245,
                58188760, 4990992, 18912716]
    t = d["totals"]
    require(t == expected and t[10] == sum(saved("switches")["totals"]) and
            t[11] == sum(saved("tail")["totals"]), "Inconsistent adjacent spans")
    require([sum(r[j] for r in d["groups"]) for j in (2, *range(5, 14))] == [5482, *t[:9]] and
            len(d["groups"]) == 13 and all(r[10] == r[2]*172 and r[2] == r[11] for r in d["groups"]),
            "Action profile no longer partitions the calls")
    require(sum(t[:6]) == 38343596 and sum(t[:6]+t[9:]) == 120436064, "Non-disjoint totals")
    require(d["cleanup"] == [[0, 0, 3614], [32, 0, 1868]] and d["changes"] == [58, 413, 0],
            "Unexpected action or transient flags")
    require(len(d["prepass"]) == 8 and sum(n for v, n in d["prepass"]) == 5482 and
            sum(v*n for v, n in d["prepass"]) == t[9], "Prepass distribution")
    require(d["pending"] == [[0, 5470], [132, 1], [134, 1], [142, 2], [148, 3], [152, 5]]
            and sum(n for a, b, n in d["redirects"]) == 58 and [4, 20, 41] in d["redirects"],
            "Dispatch preparation")
    require([n for _, _, n, _, _ in d["services"]] == [5482]*5+[12, 12, 5482] and
            all(0 < own <= amount for _, _, _, amount, own in d["services"]), "Helper counts")
    require([pc for pc, _ in d["helpers"]] == sorted((PALETTE, 0x02D6F8, 0x02D7F3, TICK)),
            "Unexpected service")
    for j, keys in enumerate(((PALETTE,), MOTIONS, (TICK,))):
        pairs = [row for pc, rows in d["helpers"] if pc in keys for row in rows]
        require((sum(v*n for v, n in pairs), sum(n for v, n in pairs)) ==
                (t[(1, 3, 4)[j]], t[j+6]), "Call charge or frequency changed")
    examples = {row[0]: row for row in d["examples"]}
    require(examples[733][10:16] == [3242, 6102, 2096, 374, 806, 172] and
            examples[350][9:16] == [0x049364, 3412, 162, 42, 0, 0, 172], "Control path changed")
    for prior in saved("residual")["visits"]:
        row = examples[prior["display"]]
        total = sum(row[10:16]+row[22:])
        require(len(row) == 25 and row[22] == prior["prepass"] + sum(prior["terrain"]) and
                row[23] == prior["shoulders"] and [row[11], row[13], row[14]] == prior["credited"][:3] and
                total == prior["dispatch"] and row[10]+row[12]+row[15]+row[24]-sum(prior["credited"][3:]) ==
                prior["playerRemainder"], "Does not reproduce the earlier dispatch")
    require(d["recoil"] == [[3187, 8, 164, 1538, 354], [3565, 7, 164, 1364, 354]]
            and examples[3187][12] - examples[3565][12] == 174, "Recoil search changed")
    require(d["sequence"] == "080141607ff6790ef4d5f117f1eb0668923a63bc0dff47ca6df64970debd00a4",
            "Changed visit evidence")
    for i, calls in d["calls"]:
        by_target = {dest: (cost, own) for _, _, dest, cost, own in calls}
        require(sum(c[-1] for c in calls)+92 == sum(examples[i][10:16]), "Nested work counted twice")
        if i == 733:
            require([by_target[pc] for pc in (0x0483E3, 0x04A62A, 0x04AF8E, 0x04B862)] ==
                    [(3276, 904), (188, 188), (900, 314), (478, 104)], "Walking components")
            require(by_target[0x04AB61] == (7486, 976) and by_target[PALETTE] == (6102, 526),
                    "Palette duplicated")
        if i in (789, 828):
            require(by_target[0x04B42F] == ((256, 256) if i == 789 else (320, 320)),
                    "Unexpected dust charge")
    if image is not None:
        require(pointer(image, 0x0480BF, 2) == 0x0481D0, "Outer pointer")
        for action, dest, *_ in d["groups"]:
            require(pointer(image, 0x04824B, action) == dest, "Different action pointer")
        require(fp.asm.decode(image, 0x049364, 8, 8).mnemonic == "RTS", "Different short path")


def render(data):
    verify(data)
    groups, examples, services = [], [], []
    for a, pc, n, lo, hi, *v in data["groups"]:
        groups.append(f"| {a:02X} | {fp.asm.label(pc)} | {fp.asm.offset(pc):06X} | {n:,} | "
                      f"{v[0]:,} | {v[1]:,} | {v[2]:,} | {v[3]:,} | {v[4]:,} | {v[5]:,} |")
    for row in data["examples"]:
        examples.append(f"| {row[0]} | {row[1]:02X}/{row[2]:02X} → {row[3]:02X}/{row[4]:02X} | "
                        + " | ".join(f"{n:,}" for n in row[10:16])+
                        f" | {sum(row[10:16]):,} | {sum(row[10:16]+row[22:]):,} |")
    for site, dest, n, total, own in data["services"]:
        services.append(f"| {fp.asm.label(site)} | {fp.asm.label(dest)} | {n:,} | {total:,} | {own:,} |")
    return f"""# P02 · X3 USA · accounting for the player action

**On 733 the remaining 5,510 master clocks split into 3,242 for
preparation, 2,096 for the walking action and 172 for cleanup.**
Those amounts exclude the palette, movement and animation helpers.
Together with the [three weapon calls](p02-frost-switches.md)
and the [post-action work](p02-frost-tail.md), they reconcile the
[earlier gap](p02-frost-residual.md) of 8,824 exactly.

| Region on 733 | Measured | Charged at the earlier boundary | Balance |
|---|---:|---:|---:|
| Before 04:804B, including terrain | 10,634 | 10,634 | 0 |
| 04:804B to 04:8054 | 770 | 0 | 770 |
| 04:8054 to 04:8059 | 12,792 | 6,102 + 374 + 806 | 5,510 |
| 04:8059 to 00:D98F | 5,900 | 230 + 3,126 | 2,544 |
| Player dispatch | 30,096 | 21,272 | 8,824 |

This is an instruction-level decomposition of the original USA
dispatch, using the earlier controller's service boundaries.
For a newer engine, compare the existing charges before adding
anything. It does not measure the current implementation's error.

## Reproduce 733 from the individual calls

* Of the 3,242, the caller spends 670 around the direct services,
  including both indexed JSR instructions. The six preparation
  callees in order contribute 342, 1,384, 234, 158, 206 and 248.
  In particular, 04:AB61 costs 7,486 inclusive. Remove 6,102 for
  04:AF13 once. That leaves 976 plus its helpers of 266 and 142.
* At 04:83E3 the full selected action costs 3,276. The action
  itself contributes 904. Add 188 at 04:A62A, 900 at 04:AF8E,
  and only the 104 around 02:D7F3 in 04:B862. The 900 includes
  the 586 at 04:CAFB, which already includes 320 at 04:CAD9.
  This gives 2,096. The two other charges are 374 for movement
  and 806 for 04:B94A.
* A useful control is 789 versus 828. The dash action's exclusive
  instructions cost 940 both times. The three extra terms are
  254 at 04:B563, 104 at 04:B862 and 256 or 320 at 04:B42F.
  The last term explains the entire 64-clock difference between
  the two action columns below. The palette, tick and final pose
  work also change independently.
* On 3187 and 3565 the two [recoil sparks](p02-frost-spark.md)
  explain the 174-clock difference. The first search visits one
  more slot. All other columns agree.

## Two levels of dispatch

The [player states](../native-code/x3/x3-player-states.md)
execute with D=$09D8, DBR=$06 and byte A and indices at all
four measured boundaries. X is an unscaled **byte offset**.
The indirect JSR reads a word in program bank $04. Use the value
of +$02 **after** preparation. It may differ from the action
entering the player phase.

```asm
; bus      file    M  X
04:8054   020054  8  8  LDX $01          ; phase 02 on all 5,482 calls
04:8056   020056  8  8  JSR ($80BF,X)    ; word at 04:80C1 leads to 04:81D0
04:823F   02023F  8  8  LDX $02          ; action after the pending request
04:8241   020241  8  8  JSR ($824B,X)    ; callee entry is 62 clocks later
04:8244   020244  8  8  LDA #$29         ; start 172-clock cleanup
04:8246   020246  8  8  TRB $AC          ; clear bits 5, 3 and 0
04:8248   020248  8  8  JMP $A600        ; no additional return address
04:A600   022600  8  8  LDA $B8          ; zero in the measured cohort
04:A602   022602  8  8  BNE $04:A605     ; not taken here
04:A604   022604  8  8  RTS              ; back to 04:8059
```

S is $0130 at 04:8054, $012E at 04:8241 and 04:8244, and
$0130 again at 04:8059. The outer LDX and JSR take 92 clocks.
Preparation changes the action on 58 visits, including 41 from
$04 to $14. Twelve visits start with bit 7 of +$A3 set. All
pending requests have cleared by selection. Action or substate
changes on 413 visits inside the selected body and on none in
cleanup. The TRB sees +$AC=$20 on 1,868 visits and zero on
3,614. The exit value is zero in both cases. The 37 selections
of $18 immediately execute RTS at 04:9364, costing 42 clocks.

## Measured costs by selected action

The sums cover 5,482 dispatches in 5,515 input observations. The
first twelve and 21 later held observations lack a player call.
The six cost columns are disjoint. Preparation ends on entry to
the selected body and excludes palette work. Body excludes the
measured movement and animation helpers. Each helper charge
starts on callee entry and includes its return. The caller owns
the call instruction. Cleanup is measured until 04:8059.

| Action | Target | File | Calls | Preparation | Palette | Body | Movement | Tick | Cleanup |
|---|---|---|---:|---:|---:|---:|---:|---:|---:|
{chr(10).join(groups)}
| All | | | 5,482 | 16,652,384 | 5,890,608 | 11,033,324 | 1,732,914 | 2,091,462 | 942,904 |

The phase contributes **38,343,596**. The other three intervals
contribute 58,188,760 before 04:804B, 4,990,992 for the three
weapon calls and 18,912,716 after 04:8059. Together these total
**120,436,064** intrinsic master clocks. They cover the player
dispatch only. DMA, interrupts and other actors are separate.

## Preparation services

These inclusive times overlap the six columns above. Own time
removes every nested JSR and JSL callee. The instructions that
make those calls stay with their owner.

| Call site | Callee | Visits | Inclusive | Own |
|---|---|---:|---:|---:|
{chr(10).join(services)}

## Comparison points

The first pair is incoming action/substate, then the pair at
04:8241. Full player includes the other three intervals.

| Observation | Input → selected | Preparation | Palette | Body | Movement | Tick | Cleanup | Phase | Full player |
|---:|---|---:|---:|---:|---:|---:|---:|---:|---:|
{chr(10).join(examples)}

## Verification

The [aggregate data](p02-frost-actions.json) include the counts
by service, call trees for four visits and a SHA-256 of the
normalized numeric rows. In each call tree the fields are depth,
call site, target, inclusive clocks and own clocks. No recording
or input stream is stored. The reducer pairs each JSR, indexed
JSR and JSL with the correct RTS or RTL and verifies the actual
continuation. It rejects omitted instructions, unknown paths
through the cleanup and overlapping helper intervals.

Run `python -B native_x3_frost_actions.py` from `tools/parity`.
Use `--rom` with `XSHARP_TEST_ROM_X3` for the two levels of
pointers. Add `--replay` with `XSHARP_TEST_X3_CAPTURES` to
rebuild from the private pause state and recorded inputs. Add
`--write` to the replay to regenerate both files. Run
`python -B -m unittest test_x3_frost_actions` for the controls.
"""


def documents(data):
    return {DEST.name+".json": json.dumps(data, indent=2)+"\n", DEST.name+".md": render(data)}


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    for name in ("rom", "replay", "write"):
        parser.add_argument("--"+name, action="store_true")
    args = parser.parse_args()
    if args.write and not args.replay:
        parser.error("Regenerate with --replay --write")
    image = fp.asm.load_game("X3") if args.rom or args.replay else None
    if args.replay:
        data = profile(image, dispatches(image, Path(os.environ["XSHARP_TEST_X3_CAPTURES"])))
    else:
        data = json.loads(DEST.with_suffix(".json").read_bytes())
    verify(data, image)
    fp.asm.verify(documents(data), DEST.parent, args.write)
    print("Checked 13 actions and 5,482 complete player dispatches.")


if __name__ == "__main__":
    main()
