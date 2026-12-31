"""P02 timing between the three pre-dispatch JSRs in the X3 USA player."""
import argparse
from collections import Counter
import json
import os
from pathlib import Path

import native_x3_frost_carry as carry
from native_x3_frost_carry import origin, fp, scenes, require
from native_probe import Probe

DEST = carry.DEST.with_name("p02-frost-shoulders")
PLAYER = 0x09D8
SITES = (0x04804B, 0x04804E, 0x048051, 0x048054)
# Caller, following instruction. These are disjoint subsets of the first JSR.
NESTED = ((0x04B003, 0x04B006), (0x04B04D, 0x04B050), (0x04B061, 0x04B065),
          (0x04B06E, 0x04B071), (0x04B082, 0x04B086), (0x04B088, 0x04B08B))
MARKS = frozenset(SITES).union(*(set(span) for span in NESTED))
DP = (0x02, 0x33, 0x35, 0x36, 0x3A, 0x58, 0x5B, 0x6E, 0x7E, 0xAA, 0xAB, 0xB6)
GLOBAL = (0x1F36, 0x1F45)


def register_sample(p):
    require((p.d, p.db, p.m, p.ix) == (PLAYER, 6, 8, 8), "Unexpected player or widths")
    return (p.s, p.a, p.x, p.y, p.p, *(p.byte(PLAYER+j) for j in DP), *(p.byte(j) for j in GLOBAL))


def observe(tr, pc, rows):
    if pc == SITES[0]:
        require(not rows, "Multiple shoulder calls in this visit")
    if pc == SITES[0] or (rows and rows[-1][0] != SITES[-1]):
        row = [pc, tr.elapsed, len(tr), register_sample(tr.p) if pc in SITES else None]
        rows.append(row)


def scan(image, root, last, marks, record):
    # Only the archive drives execution. The pinned independent samples are comparisons.
    archive = root/scenes.FROST/"source.bk2"
    reference = scenes.load_scene(root, scenes.FROST)
    p, phase, offset = origin.restore(image, origin.rx.read_state(archive, "P02"))
    pads = origin.inputs(archive)
    require(1 <= last <= len(pads) and reference.sample(0) == p.low(), "Invalid prefix or initial memory")
    rows = []

    class Timed(carry.Drive):
        def append(self, pc):
            if pc in marks:
                record(self, pc, rows)
            super().append(pc)

    pc, pending = fp.WAIT, []
    for i in range(1, last+1):
        rows.clear()
        step, pending = carry.advance(p, phase.at(i), pc, offset, pads[i-1], pending, driver=Timed)
        d = step.display
        require(d.low == reference.sample(i), f"Different low WRAM at display {i}")
        require(sum(at == 0x9C54 for at, *_ in d.rows) == bool(rows), f"Unexpected player count at {i}")
        if rows:
            yield i, tuple(rows)
        pc, offset = d.following
    require(not pending and pc in carry.IDLE, "Prediction stopped with a pending span")


def visits(image, root, last, *, marks=MARKS):
    for i, rows in scan(image, root, last, marks, observe):
        require([r[0] for r in rows if r[0] in SITES] == list(SITES), f"Split selector at {i}")
        yield i, rows


def selector(fields):
    """Intrinsic clocks including JSR and RTS. Leave actual changes to the traced list loaders."""
    action, _, active, _, pressed, _, _, lock, state, other, timer, zero, global_lock, block = fields
    for taken, path, clocks in (
            (timer, "+AB", 178), (zero, "+B6", 192), (global_lock, "1F36", 240),
            (lock, "+6E", 286), (active, "+35", 332), (other, "+AA", 378),
            (state & 1, "+7E.0", 438), (block, "1F45", 486),
            (action == 0x18, "action 18", 548), (action == 0x42, "action 42", 580)):
        if taken:
            return path, clocks
    if pressed & 0x30:
        return "edge", None
    return "no edge", 748


def charges(fields):
    action, weapon, active, _, _, charge = fields[:6]
    if action == 0x2C:
        return 158, 156
    # Do not estimate a live charge handler beyond the observed exit.
    if weapon == 4:
        require(not charge, "Long cursor path needs its own review")
        return 266, 218
    if weapon == 0x10:
        if active:
            return 220, 264
        require(not charge, "Long Fang path needs its own review")
        return 220, 310
    return 220, 218


def summarize_visit(display, rows):
    """Reduce a continuous trace to disjoint inclusive call costs and fields needed for the route."""
    boundary = [row for row in rows if row[0] in SITES]
    require([row[0] for row in boundary] == list(SITES) and len(rows) >= 4 and
            rows[0] == boundary[0] and rows[-1] == boundary[-1], "Incomplete call boundaries")
    require(all(x[1] < y[1] and x[2] < y[2] for x, y in zip(rows, rows[1:])), "Unordered instructions")
    samples = [r[3] for r in boundary]
    require(all(len(r) == 5 + len(DP) + len(GLOBAL) and r[0] == samples[0][0] and
                r[4] & 0x38 == 0x30 for r in samples), "Unexpected stack, widths or arithmetic")
    fields, selected = samples[0][5:], samples[1][5:]
    path, known = selector(fields)
    costs = [b[1]-a[1] for a, b in zip(boundary, boundary[1:])]
    require(tuple(costs[1:]) == charges(selected), "Different post-selection work")
    require(all(r[5:] == selected for r in samples[2:]), "Later check changed the sampled fields")
    result = dict(display=display, path=path, costs=costs, before=fields[1], after=selected[1])
    if known is not None:
        expected = list(fields)
        if path == "+AB":
            expected[10] -= 1
        require(len(rows) == 4 and costs[0] == known and list(selected) == expected,
                "Wrong rejection path or outgoing state")
        return result
    require(fields[4] & 0x30 == 0x20 and fields[3] & 0x30 == 0x20, "Unreviewed shoulder direction")
    # A backwards scan can visit B006 repeatedly. Only the first visit returns from B0A5.
    sequence = [r[0] for r in rows[1:-3]]
    loop = sequence.count(0x04B006)
    require(loop > 0 and sequence == [0x04B003] + [0x04B006] * loop +
            [pc for pair in NESTED[1:] for pc in pair], "Unexpected nested call sequence")
    first = {}
    for pc, at, *_ in rows:
        first.setdefault(pc, at)
    nested = [first[end] - first[begin] for begin, end in NESTED]
    remainder = costs[0] - sum(nested)
    require(all(t > 0 for t in nested) and remainder > 0 and fields[1] != selected[1],
            "Invalid selection accounting")
    result.update(nested=nested, other=remainder, scan=loop)
    return result


def report(iterator, last):
    totals, paths, rows, changes, windows = [0, 0, 0], Counter(), [], [], []
    for display, samples in iterator:
        record = summarize_visit(display, samples)
        rows.append(display)
        costs = record["costs"]
        totals = [x+y for x, y in zip(totals, costs)]
        paths[record["path"], *costs] += 1
        if "nested" in record:
            changes.append(record)
        if display in (732, 733, 735, 789, 828):
            samples = [r for r in samples if r[0] in SITES]
            fields = samples[0][-1][5:]
            windows.append(dict(display=display, costs=costs, path=record["path"], action=fields[0],
                                weapon=fields[1], active=fields[2], hold=fields[7], timer=fields[10],
                                index=samples[0][-1][2], y=samples[0][-1][3],
                                status=[s[-1][4] for s in samples], a=[s[-1][1] for s in samples],
                                instructions=[b[2]-a[2] for a, b in zip(samples, samples[1:])]))
    require(rows == sorted(set(rows)) and all(1 <= i <= last for i in rows), "Invalid visit order")
    return dict(schema=1, game="X3", case="P02", romSha1=fp.asm.REVISIONS["X3"], last=last,
                visits=len(rows), skipped=sorted(set(range(1, last+1))-set(rows)), totals=totals,
                paths=[dict(path=p, costs=cost, count=n) for (p, *cost), n in sorted(paths.items())],
                switches=changes, examples=windows)


def verify(data):
    audit = json.loads(carry.DEST.with_suffix(".json").read_bytes())
    carry.verify(audit)
    skipped = list(range(1, 13)) + [r["display"] for r in audit["edges"] if r["atVector"]]
    require((data["schema"], data["game"], data["case"], data["romSha1"]) ==
            (1, "X3", "P02", fp.asm.REVISIONS["X3"]), "Wrong source of clock evidence")
    require(data["last"] == audit["last"] == 835 and data["visits"] == audit["sites"]["009C54"] == 809
            and data["skipped"] == skipped and data["last"] == data["visits"] + len(skipped),
            "Different admission or duplicate visit")
    expected = [("+35", 332, 218, 569), ("+6E", 286, 218, 14), ("edge", 22120, 218, 1),
                ("edge", 25990, 310, 1), ("no edge", 748, 218, 203), ("no edge", 748, 310, 21)]
    require(data["paths"] == [dict(path=label, costs=[a, 220, b], count=n) for label, a, b, n in expected]
            and sum(p["count"] for p in data["paths"]) == data["visits"], "Wrong branch counts")
    totals = [sum(p["costs"][j]*p["count"] for p in data["paths"]) for j in range(3)]
    require(data["totals"] == totals == [408574, 177980, 178386], "Work counted twice or dropped")
    changes = [dict(display=i, before=before, after=after, path="edge", costs=[total, 220, fang],
                    nested=[156, 6302, queue, 264, 5102, 5622], scan=scan, other=outside)
               for i, before, after, total, fang, queue, scan, outside in
               [(90, 0, 16, 25990, 310, 6256, 3, 2288), (112, 16, 14, 22120, 218, 2872, 1, 1802)]]
    require(data["switches"] == changes and
            all(sum(c["nested"])+c["other"] == c["costs"][0] for c in changes), "Nested call mismatch")
    controls = [dict(display=i, costs=[332, 220, 218], path="+35", action=4 if i < 789 else 20,
                     weapon=14, active=n, hold=0, timer=0, index=64, y=0, status=[54, 52, 53, 180],
                     a=[0, n, 14, 14], instructions=[12, 8, 8]) for i, n in
                [(732, 2), (733, 2), (735, 2), (789, 2), (828, 1)]]
    require(data["examples"] == controls, "Different activity, flags or costs at a boundary")


def render(data):
    verify(data)
    path_rows = []
    for row in data["paths"]:
        t, u, v = row["costs"]
        path_rows.append(f'| {row["path"]} | {row["count"]} | {t:,} | {u:,} | {v:,} | {t+u+v:,} |')
    total, example = sum(data["totals"]), sum(data["examples"][1]["costs"])
    first, second = data["switches"]
    return f"""# P02 · Three X3 calls after the player prepass

**At display 733 the three calls cost {example} master clocks.** The
[implementation register](https://github.com/sharivan/XSharp/blob/654638a98a8a6a4031a8850a92b484a1a6c2c5a3/docs/parity/x3-frost-shield-boundary.md#the-player-prepass-before-shoulder-selection)
leaves 8,824 clocks after the player prepass. Removing this disjoint
window once would leave {8824-example:,}. Stop before `04:8054` (file
`020054`). Its phase index and the indexed call at `04:8056` still
need separate accounting. This is a prediction for that revision.

## What to sample

On the X3 USA [Frost Shield replay](p02-frost-carry.md) through
display {data['last']}, {data['visits']} player inputs reach all three
calls. The first twelve displays have no such visit. Fourteen further
displays lose it to the pending request, including 734. The request
on 828 clears in time and the player runs. Each display's low 8 KiB
of WRAM is checked after the independent calculation.

Use D=`$09D8`, DBR=`$06`, binary M8/X8 on all four boundaries.
The selectors are bytes. The 16-bit addresses below are local to
program bank $04. The caller pays for each JSR and the callee's RTS
inside the measured interval. Refresh and DMA time are separate.
The DP low byte adds six clocks to each direct page read here.

```asm
804B  JSR $AFBF        ; file 02004B. Callee 022FBF. 46 clocks for JSR.
AFBF  LDA $AB          ; lockout first. A nonzero timer decrements and exits.
AFC1  BEQ $AFC6        ; taken with no timer
AFC6  LDA $B6          ; then character, global gate, +6E, active count
AFC8  BNE $AFBE
AFCA  LDA $1F36
AFCD  BNE $AFBE
AFCF  LDA $6E
AFD1  BNE $AFBE
AFD3  LDA $35          ; 2 at 733. The selector never reads the edge here.
AFD5  BNE $AFBE
AFBE  RTS              ; file 022FBE. 42 clocks. A=02, P=34.
804E  JSR $B753        ; file 02004E. Callee 023753. Cursor eligibility.
B753  LDA $09DA        ; 32 clocks, absolute action
B756  CMP #$2C
B758  BEQ $B7B5
B75A  LDA $33
B75C  CMP #$04
B75E  BNE $B7B5        ; raw selection 0E sets C
B7B5  RTS
8051  JSR $B7C5        ; file 020051. Callee 0237C5. Fang eligibility.
B7C5  LDA $02          ; 30 clocks, same action through D
B7C7  CMP #$2C
B7C9  BEQ $B828
B7CB  LDA $33
B7CD  CMP #$10
B7CF  BNE $B828        ; 0E minus 10 sets N and clears C
B828  RTS
```

At 732, 733 and 735, X=$40 and Y=$00. From the three calls to
the next LDX, A reads `00 → 02 → 0E → 0E`, P reads
`36 → 34 → 35 → B4`. Stack depth is unchanged at each return.
The split is 12, 8 and 8 instructions. The 332 clocks include 46
for JSR, four direct reads at 30, one absolute read at 32, two
taken branches at 22, three fall-throughs at 16 and 42 for RTS.
At 789 the action is $14. At 828 the active count is one. Both
still take the same timing path. See the [register samples](p02-frost-shoulders.json).

## Distinct paths

| First decision | Visits | $804B | $804E | $8051 | Per visit |
| --- | ---: | ---: | ---: | ---: | ---: |
{chr(10).join(path_rows)}

The three sums are {data['totals'][0]:,}, {data['totals'][1]:,} and
{data['totals'][2]:,} clocks, or **{total:,}** in the checked prefix.
Use the weapon **after** the [shoulder selector](../native-code/x3/x3-shared-04afbf.md)
in the [cursor](../native-code/x3/x3-pool-f7a8-11.md) and
[Fang](../native-code/x3/x3-shared-04b7c5.md) calls. From 90
through 111 the new selection $10 reaches the +$35 and +$58 tests
in Fang. Both bytes are zero, adding 92 clocks. When the selection
changes on 112, the new $0E skips those checks immediately.

### The two descending changes

Both have the $20 edge at +$3A and only $20 of mask $30 held at
+$36. On 90 the [backward scan](../native-code/x3/x3-hyper-charge.md)
visits `04:B006` three times, wrapping from zero to $14 and reaching
$10. On 112 it moves directly from $10 to $0E. The availability
test at `04:B014` uses bit 6 of `$1FBA,X` through V.

| Inside $804B | 90 | 112 |
| --- | ---: | ---: |
| $B003 to $B006, outgoing selection | 156 | 156 |
| $B04D to $B050, [cancel charge](../native-code/x3/x3-service-04ad76.md) | 6,302 | 6,302 |
| $B061 to $B065, [transfer list](../native-code/x3/x3-service-00872f.md) | 6,256 | 2,872 |
| $B06E to $B071, blink and stock | 264 | 264 |
| $B082 to $B086, palette request | 5,102 | 5,102 |
| $B088 to $B08B, [palette update](../native-code/x3/x3-service-04b6d6.md) | 5,622 | 5,622 |
| Other work including the scan | {first['other']:,} | {second['other']:,} |
| Inclusive total | {first['costs'][0]:,} | {second['costs'][0]:,} |

The six nested intervals end at the first return to the listed
instruction. Do not charge the repeated scan visits to $B0A5.
The transfer list explains 3,384 clocks of the 3,870 difference.
The two extra scan iterations explain 486. When comparing to the
engine, remove already credited inner calls before adding this
window. In particular, identify palette work by caller.

## Reproduction and limits

Use the same Python environment as the Frost Shield replay. Set
`XSHARP_TEST_ROM_X3` to the unmodified USA revision (SHA-1
`{data['romSha1']}`) and `XSHARP_TEST_X3_CAPTURES` to the
private scene export root. Run
`python -B tools/parity/native_x3_frost_shoulders.py --replay`.
Add `--write` to update the public counts and this report. With
no switches the command verifies the saved metrics offline.

The selector model also tests lockout and vetoes on synthetic
states. The two real changes include their observed transfer lists.
Their costs are specific to those states. A later charge, a different
inventory or the full scene requires separate evidence.
"""


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--replay", action="store_true", help="run the private movie from its saved state")
    parser.add_argument("--write", action="store_true", help="write measured counts and report")
    args = parser.parse_args()
    if args.write and not args.replay:
        parser.error("--write requires --replay")
    if args.replay:
        data = report(visits(fp.asm.load_game("X3"), Path(os.environ["XSHARP_TEST_X3_CAPTURES"]), carry.LAST),
                      carry.LAST)
    else:
        data = json.loads(DEST.with_suffix(".json").read_bytes())
    files = {DEST.name+".md": render(data), DEST.name+".json": json.dumps(data, indent=2)+"\n"}
    fp.asm.verify(files, DEST.parent, args.write)
    print(data["visits"], "visits,", sum(data["totals"]), "master clocks")


if __name__ == "__main__":
    main()
