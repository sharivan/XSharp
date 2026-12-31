"""P02. The X3 player's post-action work from $04:8059 through the scheduler return."""
import argparse
from collections import Counter
import json
import os
from pathlib import Path

import native_x3_frost_shoulders as first
import native_x3_frost_complete as full
import native_x3_frost_residual as dispatch
from native_x3_frost_carry import fp, require
from native_probe import Probe

DEST = first.DEST.with_name("p02-frost-tail")
PLAYER = first.PLAYER
BEGIN, END = 0x048059, dispatch.NEXT
STOPS = frozenset((*range(0x048059, 0x0480BF), END, 0x04BCA2))
DP = (1, 2, 3, 4, 5, 6, 7, 8, 9, 0x11, 0x17, 0x19, 0x22, 0x23, 0x24, 0x25,
      0x27, 0x2C, 0x31, 0x32, 0x65, 0x66, 0x69, 0x6E, 0x70, 0x71, 0x74, 0x7E,
      0x9C, 0x9D, 0x9E, 0x9F, 0xA2, 0xA4, 0xA7, 0xA8, 0xB3, 0xB4, 0xB5)
GLOBALS = (0x0CD3, 0x1F40, 0x1F41, 0xA4, 0x1F38)
FIELDS = (0x048059, 0x04805C, 0x04806E, 0x048074, 0x04807A, 0x048088, 0x04808B,
          0x048090, 0x04809E, 0x0480A2, 0x0480BC, END)


def observe(tr, pc, rows):
    if pc == BEGIN:
        require(not rows, "Second player return")
    if pc != BEGIN and (not rows or rows[-1][0] == END):
        return
    p = tr.p
    values = ()
    if pc in FIELDS:
        values = (*[p.byte(PLAYER+x) for x in DP], *[p.byte(x) for x in GLOBALS])
    rows.append((pc, tr.elapsed, len(tr), dispatch.regs(p), values))


def visits(image, root):
    yield from first.scan(image, root, full.LAST, STOPS, observe)


def brief(values):
    require(len(values) == len(DP)+len(GLOBALS), "Incomplete post-action boundaries")
    return dict(zip(DP, values[:len(DP)])), dict(zip(GLOBALS, values[len(DP):]))


def word(fields, j):
    return fields[j] | fields[j+1] << 8


def drift(action, inhibit):
    """From $805C through the last displacement. All four velocities must be idle on the long path."""
    if inhibit:
        return 52
    return {0x6E: 114, 0x70: 146, 0x72: 178}.get(action, 1460)


def prelude(f, g):
    """Work up to the ordinary pose selector. Restrict coverage to the measured short exits."""
    require(not word(g, 0x1F40) and not f[0x70], "Water or bubble needs another path")
    require(not (g[0x0CD3] & 64), "Forced pose call skips the ordinary comparison")
    cost = drift(f[2], f[0x6E])
    if cost == 1460:
        require(not word(f, 0xA7) and not word(f, 0xB4), "Nonzero displacement needs another path")
    return 194 + cost + 210 + 162 + 48


def load_pose(image, table, pose):
    """Six-byte records in bank 05. Only the first length can mean an empty transfer."""
    require(0x8000 <= table <= 0xFFFE and 0 <= pose < 128, "Pose directory out of bounds")
    index = table + pose*2
    require(index <= 0xFFFE, "Crossing directory")
    first = table + int.from_bytes(fp.asm.read(image, 0x050000+index, 2), "little")
    require(first <= 0xFFFF, "Wrapped transfer list")
    if not fp.asm.read(image, 0x050000+first, 1)[0]:
        return 0, 0
    units = 0
    for j, at in enumerate(range(first, 0xFFFB, 6), 1):
        row = fp.asm.read(image, 0x050000+at, 6)
        units += row[0] >> 1
        if row[5] & 128:
            return j, units
    raise ValueError("Unterminated pose transfer")


def evaluate(image, inputs):
    """Predict two disjoint services from the true inputs to $04:8090."""
    table, saved, pose, old, cursor, units = inputs
    require(0x8000 <= table <= 0xFFFF and all(type(v) is int and 0 <= v <= 255 for v in inputs[1:]),
            "Invalid pose fields")
    new_table = table & 255 != saved
    change = new_table or pose & 127 != old
    gate = 144 if new_table else 230 if change else 174
    body = 0
    if change:
        body = 232
        if pose & 128:
            pose &= 127
            count, amount = load_pose(image, table, pose)
            body += 712 + (1100*count-18 if count else 0)
            cursor, units = (cursor+8*count) & 255, (units+amount) & 255
    return [int(change), gate, body, pose, cursor, units]


def reduce_one(image, i, rows):
    require(rows[0][0] == BEGIN and rows[-1][0] == END and
            all(y[1] > x[1] and y[2] > x[2] for x, y in zip(rows, rows[1:])), "Missing ordered post-action return")
    stops = {pc: (t, index, r, values) for pc, t, index, r, values in rows}
    require(set(stops) <= STOPS and len(stops) == len(rows), "Unexpected repeated return instruction")
    require(all(k in stops for k in FIELDS if k not in (0x04806E, 0x048074, 0x04809E)), "Missing pose boundary")
    def duration(a, b):
        return stops[b][0] - stops[a][0]

    def get(pc):
        return brief(stops[pc][3])

    for pc, (t, index, regs, _) in stops.items():
        if pc == END:
            continue
        d, db, _, _, _, flags, stack = regs
        expected_width = 0x10 if 0x04807C <= pc <= 0x048080 else 0x30
        depth = {0x04BCA2: 0x12D, 0x0480BD: 0x132, 0x0480BE: 0x133}.get(pc, 0x130)
        require((db, flags & 0x38, stack) == (6, expected_width, depth) and
                d == (0 if pc in (0x0480BD, 0x0480BE) else PLAYER), "Different post-action width, stack or D")
    d, db, _, _, _, p, s = stops[END][2]
    require((d, db, p, s) == (0, 6, 0x36, 0x136), "Different scheduler return")
    a, g = get(BEGIN)
    cost = prelude(a, g)
    require(duration(BEGIN, 0x048090) == cost and duration(0x0480A2, END) == 470, f"Caller drift at {i}")
    play = drift(a[2], a[0x6E]) == 1460
    require(all((pc in stops) == play for pc in (0x04806E, 0x048071, 0x048074, 0x048077)), "Wrong ice call set")
    require([duration(x, y) for x, y in ((BEGIN, 0x04805C), (0x04805C, 0x04807A),
                                         (0x04807A, 0x048088), (0x048088, 0x04808B), (0x04808B, 0x048090))]
            == [194, drift(a[2], a[0x6E]), 210, 162, 48], "Incorrect local timing")
    if play:
        require([duration(k, k+3) for k in range(0x04806E, 0x04807A, 3)] == [192, 400, 322, 374],
                "Heterogeneous drift call")
    selected, global_before = get(0x048090)
    finished, global_after = get(0x0480A2)
    fields, later = get(END)
    saved = [word(selected, 0x31), selected[0xB3], selected[0x17], selected[0xA4],
             global_before[0xA4], global_before[0x1F38]]
    change = 0x04809E in stops
    require(change == (0x04BCA2 in stops), "Transfer entered without the caller")
    if change:
        require(duration(0x04809E, 0x04BCA2) == 62, "Caller must own the JSL")
    boundary = 0x04BCA2 if change else 0x0480A2
    actual = [int(change), duration(0x048090, boundary), duration(boundary, 0x0480A2),
              finished[0x17], global_after[0xA4], global_after[0x1F38]]
    require(actual == evaluate(image, saved), f"Request or transfer mismatch at {i}")
    require((fields[0xB3], fields[0xA4]) == (finished[0x31], finished[0x17] & 127), "Missing pose update")
    require(not any(fields[j] for j in (0x19, 0x2C, 0x9C, 0x9D, 0x9E, 0x9F)) and
            fields[0x7E] == finished[0x7E] & 0xF7 and fields[0x66] == a[0x65] and
            fields[0x11] == (finished[0x11] & 15) | finished[0xA2] | finished[0x69] and
            later == global_after, "Different cleanup fields")
    return saved, actual, cost, duration(BEGIN, END)


def isolated(image, *, action=0, inhibit=0, water=0, y=128, previous_y=128,
             bubble=0, hp=32, timer=0, slope=0, floor=0, oldx=128, x=128, force=0):
    """Stop at the next service when the ordinary model does not apply."""
    p = Probe(image, d=PLAYER, db=6, p=0x34, x=0, y=0, s=0x130)
    p.put(0x1F40, water, 2)
    p.put(0x0CD3, force)
    for j, v in ((2, action), (0x6E, inhibit), (0x70, bubble), (0x27, hp), (0x71, timer)):
        p.put(PLAYER+j, v)
    for j, v in ((8, y), (0x24, previous_y), (5, x), (0x22, oldx),
                 (0xA7, slope & 65535), (0xB4, floor & 65535)):
        p.put(PLAYER+j, v, 2)
    p.trace = fp.Trace(p)
    p.run(BEGIN, stop=(0x048090, 0x04809E, 0x04B305, 0x04B390))
    return [f"{p.pc:06X}", p.trace.elapsed, p.word(PLAYER+0xA7), p.word(PLAYER+0xB4),
            p.byte(PLAYER+0x71), p.byte(PLAYER+0x74)]


PROBES = [
    {}, {"inhibit": 1}, {"action": 0x6E}, {"action": 0x70}, {"action": 0x72},
    {"water": 1}, {"water": 128}, {"water": 128, "previous_y": 129}, {"water": 128, "y": 129},
    {"bubble": 1, "hp": 0}, {"bubble": 1}, {"bubble": 1, "timer": 59}, {"bubble": 1, "timer": 255},
    {"force": 64}, {"force": 128}, {"slope": -10, "floor": -32}, {"slope": 7, "floor": 32},
    {"slope": 32, "floor": -32}, {"slope": 32, "floor": 32, "oldx": 127},
]


def report(image, iterator, build):
    from managed_x3_frost_tail import managed, BUILD, COMPARE
    base = json.loads(full.DEST.with_suffix(".json").read_bytes())
    full.verify(base)
    expected = [i for i in range(13, full.LAST+1) if i not in base["held"]]
    observed, cases, outcomes, checks = [], [], [], []
    categories, first_at, last_at = Counter(), {}, {}
    high, empty, breakpoints, section, active = 0, [], [], [], []
    totals = [0]*4
    for i, rows in iterator:
        inputs, outputs, early, entire = reduce_one(image, i, rows)
        table, prior, pose, saved, cursor, units = inputs
        requested, gate, transfer, new_pose, cursor_after, units_after = outputs
        require(table == 0xCE45 and prior == 0x45 and
                entire == early+gate+transfer+470, "Unexplained player work")
        if not requested and pose & 128:
            high += 1
        if transfer == 944:
            empty.append(i)
        if early == 666:
            if not active or active[-1][1]+1 != i:
                active.append([i, i])
            else:
                active[-1][1] = i
        observed.append(i)
        cases.append(inputs)
        outcomes.append(outputs)
        category = (early, gate, transfer, entire)
        categories[category] += 1
        first_at.setdefault(category, i)
        last_at[category] = i
        local = [early, gate, transfer, 470]
        totals = [a+b for a, b in zip(totals, local)]
        section.append(local)
        if i % 250 == 0 or i == full.LAST:
            breakpoints.append([i, len(section), *map(sum, zip(*section))])
            section.clear()
        if i in (13, 47, 51, 90, 105, 350, 733, 789, 828):
            checks.append([i, inputs, outputs, early, entire])
    require(observed == expected and not section, "Different player admissions")
    require(managed(image, build, cases) == outcomes, "Compiled request or transfer mismatch")
    return dict(schema=1, game="X3", case="P02", romSha1=fp.asm.REVISIONS["X3"],
                build=BUILD, compare=COMPARE, visits=len(observed), totals=totals, managedMatches=len(outcomes),
                paths=[[*k, n, first_at[k], last_at[k]] for k, n in sorted(categories.items())],
                highWithoutRequest=high, empty=empty, inhibit=active, checks=checks, windows=breakpoints,
                controls=[[args, isolated(image, **args)] for args in PROBES])


def verify(data):
    from managed_x3_frost_tail import BUILD, COMPARE
    base = json.loads(full.DEST.with_suffix(".json").read_bytes())
    full.verify(base)
    require((data["game"], data["case"], data["schema"], data["romSha1"], data["build"], data["compare"]) ==
            ("X3", "P02", 1, fp.asm.REVISIONS["X3"], BUILD, COMPARE), "Different replay or host source")
    require(data["visits"] == data["managedMatches"] == base["visits"] == 5482, "Incomplete pose controls")
    paths = data["paths"]
    require([v[:5] for v in paths] == [
        [666, 174, 0, 1310, 37], [2074, 174, 0, 2718, 4336], [2074, 230, 944, 3718, 11],
        [2074, 230, 3126, 5900, 589], [2074, 230, 4226, 7000, 509]],
        "Unexpected player path")
    expected = [i for i in range(13, full.LAST+1) if i not in base["held"]]
    require(sum(r[4] for r in paths) == len(expected) and
            all(r[5] in expected and r[6] in expected and r[5] <= r[6] for r in paths), "Invalid path count or range")
    require(data["empty"] == [51, 67, 1221, 1889, 2060, 2124, 2234, 2298, 2314, 2601, 5493]
            and data["inhibit"] == [[350, 358], [764, 768], [3963, 3971], [4036, 4044], [4364, 4368]]
            and data["highWithoutRequest"] == 1295, "Unexpected exceptional spans")
    short = {i for a, b in data["inhibit"] for i in range(a, b+1)}
    require(len(short) == 37 and short <= set(expected) and set(data["empty"]) <= set(expected)-short,
            "Inconsistent dry spans")
    require(data["totals"] == [11317572, 1015972, 4002632, 2576540] and
            [sum(row[j]*row[4] for row in paths) for j in range(3)] == data["totals"][:3] and
            sum(row[3]*row[4] for row in paths) == sum(data["totals"]) == 18912716, "Wrong tail totals")
    limits = [*range(250, full.LAST, 250), full.LAST]
    require([r[0] for r in data["windows"]] == limits, "Different window boundaries")
    counted = Counter()
    for lo, (hi, n, start, gate, transfer, cleanup) in zip([0]+limits[:-1], data["windows"], strict=True):
        display = {i for i in expected if lo < i <= hi}
        inhibited = len(display & short)
        empty = len(display.intersection(data["empty"]))
        changed, extra = divmod(gate-174*n, 56)
        three, rest = divmod(transfer-944*empty-3126*(changed-empty), 1100)
        two = changed-empty-three
        same = n-changed-inhibited
        require(len(display) == n and start == 2074*n-1408*inhibited and cleanup == n*470
                and extra == rest == 0 and min(three, two, same) >= 0, "Invalid timing window")
        counted.update(dict(enumerate((inhibited, same, empty, two, three))))
    require([counted[j] for j in range(5)] == [r[4] for r in paths], "Wrong window charges")
    require([t[0] for t in data["checks"]] == [13, 47, 51, 90, 105, 350, 733, 789, 828], "Missing pose examples")
    for i, inputs, outputs, start, elapsed in data["checks"]:
        table, prior, pose, saved, cursor, units = inputs
        requested, gate, body, result, after_cursor, after_units = outputs
        require((table, prior) == (0xCE45, 0x45) and requested == int(pose & 127 != saved) and
                (start, gate, body, elapsed) in {tuple(r[:4]) for r in paths} and
                (start == 666) == (i in short) and (body == 944) == (i in data["empty"]) and
                gate == (230 if requested else 174) and result == (pose & 127 if requested else pose),
                "Different request inputs")
        rows = {0: 0, 944: 0, 3126: 2, 4226: 3}[body]
        require(after_cursor == (cursor+8*rows) & 255 and (rows or units == after_units), "Wrong queue cursor")
    require([v[0] for v in data["controls"]] == PROBES and
            [v[1][1] for v in data["controls"]] ==
            [2074, 666, 728, 760, 792, 2182, 2188, 300, 340, 2120, 2226, 2108, 2226,
             2080, 2074, 2370, 2402, 2332, 2318], "Different isolated calls")


def verify_rom(image, data):
    verify(data)
    for i, inputs, outputs, *_ in data["checks"]:
        require(evaluate(image, inputs) == outputs, f"Unexpected descriptor at display {i}")
    for args, saved in data["controls"]:
        require(isolated(image, **args) == saved, f"Alternative path changed {args}")


def render(data):
    verify(data)
    spans = ", ".join(f"{a}–{b}" for a, b in data["inhibit"])
    empty = ", ".join(map(str, data["empty"]))
    examples = []
    for i, inp, out, early, entire in data["checks"]:
        examples.append(f"| {i} | `{inp[2]:02X}` | `{inp[3]:02X}` | {early:,} | {out[1]} | {out[2]:,} | "
                        f"`{out[3]:02X}` | {out[4]} | {out[5]} | {entire:,} |")
    host = "https://github.com/sharivan/XSharp/blob/"+data["compare"]+"/XSharpShared/Engine/Parity/"
    return f"""# P02 · X3 USA · Player work after the action returns

**For display 733 charge 2,074 before the pose comparison and
470 after it.** The [request gate]({host}X3ActorDispatchClock.cs)
and [transfer service]({host}X3ActorDisplayClock.cs) already account
for 230 and 3,126. The full return therefore costs 5,900 master
clocks. Charging all 5,900 as extra work would duplicate 3,356.
Of the [8,054 previously unassigned clocks](p02-frost-residual.md)
on that display, these two outer sections account for 2,544.
The remaining 5,510 are inside the phase dispatch.

[Intervals and controls](p02-frost-tail.json) ·
[Native generator](../../../tools/parity/native_x3_frost_tail.py) ·
[Compiled control](../../../tools/parity/managed_x3_frost_tail.py) ·
[Tests](../../../tools/parity/test_x3_frost_tail.py)

## What belongs to the caller

The interval is half-open, from `04:8059` / file `020059` to
`00:D98F` / file `00598F`. It includes the final RTL. Values
are intrinsic master clocks, excluding interrupt time, refresh
and DMA. D=$09D8, DBR=$06, S=$0130 and binary M8/X8 at the
start of all 5,482 calls. The word clears at `04:807C` and
`04:807E` use M16/X8. The [failed allocation control](../native-code/x3/x3-shared-049c1e.md#04807a)
uses X16 in the same instructions. That path is outside this sample.

| Entry | Next boundary | Clocks | Executed work |
| --- | --- | ---: | --- |
| `04:8059` | `04:805C` | 194 | JSR $B180. With $1F40 zero the coordinate crossing check exits immediately. |
| `04:805C` | `04:807A` | 1,460 or 52 | Check +$6E and action +$02. The long path decays slope, adds it to X, decays the flat term, then applies it. |
| `04:807A` | `04:8088` | 210 | Clear the +$9C and +$9E words and byte +$2C. Copy +$65 to +$66. |
| `04:8088` | `04:808B` | 162 | JSR $B380 exits on zero +$70. |
| `04:808B` | `04:8090` | 48 | BIT $0CD3 leaves V clear. BVS falls through. |
| `04:8090` | `04:BCA2` or `04:80A2` | 230 or 174 | Gate owns the 62-clock JSL if taken. |
| `04:BCA2` | `04:80A2` | 944, 3,126 or 4,226 | Transfer through RTL. This interval exists only when called. |
| `04:80A2` | `00:D98F` | 470 | Save the pose pair, update attributes and restore the caller. |

The four displacement calls are `JSR $B876 / $B892 / $B8AC / $B8DE`
at `04:806E / 8071 / 8074 / 8077`. They cost 192, 400, 322 and
374 respectively with both signed terms zero. The comparisons
before them cost 172. An active +$6E bypasses all four on
**37 visits**, at {spans}. The 666-clock prefix applies to those
visits. Its saving is 1,408 per call.

## Keep three different tests separate

1. At `04:808B`, bit 6 of $0CD3 forces the call at `04:809E`,
   bypassing both comparisons. No such override occurs here.
2. [The ordinary gate](../native-code/x3/x3-service-04a63c.md#048088)
   compares the **low** byte of +$31 with +$B3. When equal, it
   compares (+$17 & $7F) with +$A4. The recorded table is always
   $CE45 and the saved byte always $45. **1,295 visits** still
   have bit 7 of +$17 set while both comparisons agree. None
   request a transfer. Display 789 is one example.
3. Only after entry does [the service](../native-code/x3/x3-service-04bca2.md#04bca2)
   test bit 7. A clear bit would cost 232 for the short exit.
   Every recorded request has the bit set. Resolve the relative
   word at `05:CE45 + 2 × pose`, using file `02CE45` as base.
   Zero first length means an empty transfer. Otherwise consume
   six-byte records until byte five has bit 7 set. Each record
   adds eight to absolute $00A4 and half its first byte, rounded
   down, to $1F38. Both counters wrap as bytes.

The empty calls are {empty}. They clear bit 7 and leave the queue
counters unchanged. Display 51 exercises this branch. For a
nonempty list of n records, the body costs 944 + 1,100n − 18.

```asm
04:80A2   8/8  LDA $31     ; Save table low at +$B3.
04:80A6   8/8  LDA $17     ; Mask off bit 7 before saving at player +$A4.
04:80AE   8/8  TRB $7E     ; Clear bit 3. The next STZ clears +$19.
04:80B2   8/8  LDA $11     ; Keep low nibble, OR +$A2 and +$69 into the byte.
04:80BC   8/8  PLD         ; D becomes zero. S becomes $0132.
04:80BD   8/8  PLP         ; P becomes $36. S becomes $0133.
04:80BE   8/8  RTL         ; Return to $00:D98F with S=$0136.
```

Player +$A4 is a **cache** at $0A7C. Absolute $00A4 is the
**queue cursor**. Confusing them can still pass a static pose test.

## Recorded examples and the full comparison

| Display | +$17 | Prior +$A4 | Prefix | Gate | Body | Final +$17 | Cursor | Units | Including return |
| ---: | --- | --- | ---: | ---: | ---: | --- | ---: | ---: | ---: |
{chr(10).join(examples)}

Of 5,482 visits, 4,373 skip the request, 11 transfer empty lists,
589 transfer two records and 509 transfer three. The compiled
control matched the request flag, both service times, final pose
and both queue counters on **all 5,482**. The four symbol-checked
sources in `{data['build'][:9]}` match `{data['compare'][:9]}`.
This comparison supplies the true boundary inputs from the
[continuous player replay](p02-frost-complete.md). It does not
test an integrated actor schedule.

| Item | Master clocks over the recording |
| --- | ---: |
| Before comparison | 11,317,572 |
| Managed request including JSL | 1,015,972 |
| Managed transfer through RTL | 4,002,632 |
| Cleanup and caller return | 2,576,540 |
| Total | 18,912,716 |

The caller owns 13,894,112 of the total. Each JSON window lists
its inclusive final display, visits and the four component sums
in table order. Each path lists prefix, gate, body, entire return,
occurrences, first and last display. Each example lists display,
six inputs (table, saved low byte, pose, saved pose, cursor, units),
six outputs (request, gate, body, pose, cursor, units), prefix and
entire return.

## Counterexamples outside the recording

* The 512 isolated action and inhibit combinations include actions
  $6E, $70 and $72. Without +$6E their prefixes cost 728, 760 and
  792. A nonzero +$6E takes precedence in all 256 combinations.
* With signed +$A7=−10 and +$B4=−32, the prefix costs 2,370 and
  leaves −2 and zero. With 32 and 32 and a one-pixel lead over
  the previous X, it costs 2,318 and leaves 24 and zero.
* In the [water controls](../native-code/x3/x3-pool-f527-0c.md),
  moving from Y128 to Y129 across line 128 reaches `04:B305`
  with +$74=32. The reverse crossing leaves it zero. With +$70
  set and positive HP, +$71 goes from 59 to 60 before `04:B390`.
  A value of 255 wraps to zero. These probes stop at the next
  service before attempting to allocate any effects.
* Forcing $0CD3=$40 reaches `04:809E` after 2,080 clocks before
  the JSL. Do not apply the ordinary request charge to that case.

## Reproduction

From `tools/parity` use the commands below. The ordinary check
uses the saved data. For `--rom` set `XSHARP_TEST_ROM_X3`.
For a full fresh run also set `XSHARP_TEST_X3_CAPTURES` to the
private scene root and `XSHARP_TEST_X3_STOCK_BUILD` to the trusted
.NET 9 Release output with portable symbols. Use `--write` with
`--replay` to regenerate both files. Only aggregate counters and
the listed boundary fields are published.

```sh
python -B native_x3_frost_tail.py
python -B native_x3_frost_tail.py --rom
python -B -m unittest test_x3_frost_tail
python -B native_x3_frost_tail.py --replay
```
"""


def documents(data):
    return {DEST.name+".md": render(data), DEST.name+".json": json.dumps(data, indent=2)+"\n"}


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--replay", action="store_true")
    parser.add_argument("--rom", action="store_true")
    parser.add_argument("--write", action="store_true")
    args = parser.parse_args()
    if args.write and not args.replay:
        parser.error("Regenerate with --replay --write")
    if args.replay:
        image = fp.asm.load_game("X3")
        live = visits(image, Path(os.environ["XSHARP_TEST_X3_CAPTURES"]))
        data = report(image, live, os.environ["XSHARP_TEST_X3_STOCK_BUILD"])
    else:
        data = json.loads(DEST.with_suffix(".json").read_bytes())
    if args.rom or args.replay:
        verify_rom(image if args.replay else fp.asm.load_game("X3"), data)
    fp.asm.verify(documents(data), DEST.parent, args.write)
    print("Verified the 5,482 post-action calls, including 1,109 transfer requests.")


if __name__ == "__main__":
    main()
