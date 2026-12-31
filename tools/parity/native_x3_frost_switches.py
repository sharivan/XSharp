"""Reconcile all three weapon calls on the 5,515 displays of the private P02 input."""
import argparse
from collections import Counter
from hashlib import sha256
import json
import os
from pathlib import Path

import native_x3_frost_shoulders as first
import native_x3_frost_stock as stock
import native_x3_frost_complete as full
from native_x3_frost_carry import require, fp

DEST = first.DEST.with_name("p02-frost-switches")
FORWARD = (0x04B031, 0x04B034)
BUSTER = (0x04B021, 0x04B024)
MARKS = first.MARKS.union(FORWARD, BUSTER)


def segment(rows):
    """Anchor each instruction to the first JSR. Keep all four sets of flags and sampled fields."""
    require(rows and rows[0][0] == first.SITES[0] and rows[-1][0] == first.SITES[-1],
            "Missing selector interval")
    base, ix = rows[0][1:3]
    require(all(t < u and a < b for (_, t, a, _), (_, u, b, _) in zip(rows, rows[1:])),
            "Out-of-order stops")
    return [[pc, t-base, j-ix, r] for pc, t, j, r in rows]


def gates(fields):
    """These are simultaneous conditions. Only the first branch reached consumes the call."""
    action, _, active, _, _, _, _, hold, state, other, timer, zero, global_hold, block = fields
    values = (timer, zero, global_hold, hold, active, other, state & 1, block, action == 24, action == 66)
    keys = ("+AB", "+B6", "1F36", "+6E", "+35", "+AA", "+7E.0", "1F45", "action 18", "action 42")
    return [k for k, v in zip(keys, values) if v]


def stocked(i, rows, reference):
    """Require the full measured boundary registers and disjoint calls of the two charged controls."""
    stops = [r for r in rows if r[0] in first.SITES]
    require([s[0] for s in stops] == list(first.SITES), "Missing charged switch")
    v = [s[3] for s in stops]
    incoming, selected = v[0][5:], v[1][5:]
    special = selected[1] != 0
    start = (FORWARD, first.NESTED[2]) if special else (BUSTER,)
    pairs = start + first.NESTED[3:]
    expected = [pc for pair in pairs for pc in pair]
    require([r[0] for r in rows[1:-3]] == expected, "Changed path through stored charge")
    times = {pc: t for pc, t, _, _ in rows}
    parts = [times[b]-times[a] for a, b in pairs]
    if not special:
        parts.insert(1, 0)
    costs = [b[1]-a[1] for a, b in zip(stops, stops[1:])]
    require(i == reference["display"] and parts == reference["nested"] and costs == reference["costs"]
            and costs[0]-sum(parts) == reference["other"] and
            [b[2]-a[2] for a, b in zip(stops, stops[1:])] == reference["instructions"] and
            [r[1] for r in v] == reference["a"] and [r[4] for r in v] == reference["flags"] and
            all(tuple(r[:1]+r[2:4]) == (304, 64, 0) for r in v), "Changed stock boundary")
    require([incoming[1], selected[1]] == reference["weapon"] and
            (incoming[3], incoming[4]) == (reference["held"], reference["edge"]) and
            tuple(incoming) == (4, incoming[1], 0, incoming[3], incoming[4], 10, 1, 0, 64, 0, 0, 0, 0, 0)
            and all(tuple(r[5:]) == (*incoming[:1], selected[1], *incoming[2:]) for r in v[1:]),
            "Changed weapon fields")
    return dict(display=i, before=incoming[1], after=selected[1], costs=costs, path="edge")


def digest(row):
    return sha256(json.dumps(row, separators=(",", ":")).encode("ascii")).hexdigest()


def report(iterator):
    complete = json.loads(full.DEST.with_suffix(".json").read_bytes())
    full.verify(complete)
    short = json.loads(first.DEST.with_suffix(".json").read_bytes())
    first.verify(short)
    pair = json.loads(stock.DEST.with_suffix(".json").read_bytes())
    stock.verify(pair)
    hold = set(complete["held"])
    expected = [i for i in range(13, full.LAST+1) if i not in hold]
    paths, combinations, firsts, lasts = Counter(), Counter(), {}, {}
    switches, blocked, display_ids, sample, slices = [], [], [], [], []
    totals, partial = [0, 0, 0], [0, 0, 0]
    previous = 0
    for i, raw in iterator:
        rows = segment(raw)
        fields = rows[0][3][5:]
        require(previous == fields[1], f"Lost selected weapon on {i}")
        actual = gates(fields)
        if not actual and fields[4] & 48 and fields[5]:
            item = stocked(i, rows, pair["visits"][1 if fields[1] == 14 else 2])
        else:
            item = first.summarize_visit(i, rows)
        path, costs = item["path"], item["costs"]
        require(not actual or path == actual[0], "Wrong precedence")
        previous = item["after"]
        if fields[4] & 48:
            if actual:
                require(item["before"] == item["after"], "Rejected edge changed weapon")
                blocked.append([i, fields[2], fields[9], fields[3] & 48, fields[4] & 48])
            else:
                require(path == "edge", "Missing weapon change")
                switches.append([i, fields[3] & 48, fields[4] & 48, fields[1], previous, *costs])
        if i in (1205, 1206, 1219):
            require((fields[2], fields[3] & 48, fields[4] & 48) ==
                    {1205: (1, 32, 0), 1206: (0, 32, 0), 1219: (0, 32, 32)}[i], "Different last orbiter")
        combinations[tuple(actual)] += 1
        key = (path, *costs)
        paths[key] += 1
        firsts.setdefault(key, i)
        lasts[key] = i
        display_ids.append(i)
        totals = [a+b for a, b in zip(totals, costs)]
        partial = [a+b for a, b in zip(partial, costs)]
        sample.append([i, rows])
        if i == first.carry.LAST:
            require(totals == short["totals"] and len(display_ids) == short["visits"], "Earlier prefix changed")
        if i == full.LAST or i % 250 == 0:
            slices.append([sample[0][0], i, len(sample), *partial, digest(sample)])
            sample.clear()
            partial = [0, 0, 0]
    require(display_ids == expected and not sample, "Player admissions differ from the complete replay")
    return dict(schema=1, case="P02", game="X3", romSha1=fp.asm.REVISIONS["X3"],
                displays=full.LAST, visits=len(display_ids), held=sorted(hold), totals=totals,
                paths=[[*key, count, firsts[key], lasts[key]] for key, count in sorted(paths.items())],
                conditions=[[*key, count] for key, count in sorted(combinations.items())],
                switches=switches, blocked=blocked, windows=slices)


def verify(data):
    complete = json.loads(full.DEST.with_suffix(".json").read_bytes())
    full.verify(complete)
    require((data["schema"], data["case"], data["game"], data["romSha1"], data["displays"],
             data["visits"], data["held"]) ==
            (1, "P02", "X3", fp.asm.REVISIONS["X3"], full.LAST, complete["visits"], complete["held"]),
            "Different source or player coverage")
    paths = data["paths"]
    require(paths == [
        ["+35", 332, 220, 218, 3819, 169, 5463], ["+6E", 286, 220, 218, 37, 350, 4368],
        ["+7E.0", 438, 220, 218, 7, 1121, 1127], ["+AA", 378, 220, 218, 86, 2614, 4395],
        ["edge", 12546, 220, 218, 1, 997, 997], ["edge", 19104, 220, 628, 1, 996, 996],
        ["edge", 22120, 220, 218, 2, 112, 1255], ["edge", 25990, 220, 310, 2, 90, 1219],
        ["no edge", 748, 220, 218, 1471, 13, 5515], ["no edge", 748, 220, 310, 56, 91, 1254]],
        "Wrong switch route or branch count")
    require(sum(v[4] for v in paths) == data["visits"] and
            [sum(v[4]*v[j] for v in paths) for j in (1, 2, 3)] ==
            data["totals"] == [2584130, 1206040, 1200822], "Incorrect call totals")
    require(data["conditions"] == [
        [1533], ["+35", 2632], ["+35", "+AA", 1173], ["+35", "+AA", "+7E.0", 9],
        ["+35", "+AA", "action 18", 3], ["+35", "action 18", 2], ["+6E", "+35", 2],
        ["+6E", "+35", "+AA", 3], ["+6E", "+35", "+AA", "action 18", 16],
        ["+6E", "+35", "action 18", 16], ["+7E.0", 7], ["+AA", 86]],
        "Blocked conditions changed")
    winners = Counter()
    for *reasons, n in data["conditions"]:
        winners[reasons[0] if reasons else "open"] += n
    routes = Counter()
    for key, _, _, _, n, _, _ in paths:
        routes["open" if key in ("edge", "no edge") else key] += n
    require(winners == routes, "Overlapping early exits counted more than once")
    require(data["blocked"] == [[1153, 4, 6, 32, 32], [1177, 3, 3, 32, 32], [1198, 3, 0, 32, 32]],
            "Wrong rejected edges")
    require(data["switches"] == [
        [90, 32, 32, 0, 16, 25990, 220, 310], [112, 32, 32, 16, 14, 22120, 220, 218],
        [996, 16, 16, 14, 16, 19104, 220, 628], [997, 48, 32, 16, 0, 12546, 220, 218],
        [1219, 32, 32, 0, 16, 25990, 220, 310], [1255, 32, 32, 16, 14, 22120, 220, 218]],
        "Wrong accepted edges")
    windows = data["windows"]
    require(digest(windows) == "e8bfb78add659d8ba2ceda043cd37f1289710aff448ff5fd6344a43d8052ddd7",
            "Changed window fingerprint")
    visits = [i for start, end, n, *_ in windows for i in range(start, end+1) if i not in data["held"]]
    require(visits == [i for i in range(13, full.LAST+1) if i not in data["held"]] and
            all(n == hi-lo+1-sum(lo <= j <= hi for j in data["held"]) for lo, hi, n, *_ in windows)
            and [sum(w[j] for w in windows) for j in (3, 4, 5)] == data["totals"],
            "Window coverage or totals changed")


def render(data):
    verify(data)
    detail = []
    for label, a, b, c, count, start, end in data["paths"]:
        detail.append(f"| {label} | {a:,} | {b} | {c} | {count:,} | {start} | {end} | {(a+b+c)*count:,} |")
    windows = [f"| {j} | {k} | {n} | {a:,} | {b:,} | {c:,} | {a+b+c:,} |"
               for j, k, n, a, b, c, _ in data["windows"]]
    return f"""# P02 · The three X3 weapon calls across all 5,515 displays

The [Frost Shield replay](p02-frost-complete.md) enters the player
5,482 times. The calls from `04:804B` up to `04:8054` consume
**4,990,992 intrinsic master clocks**. The selector accounts for
2,584,130, the cursor check 1,206,040 and the drill check 1,200,822.
These costs sit after the [prepass](https://github.com/sharivan/XSharp/blob/654638a98a8a6a4031a8850a92b484a1a6c2c5a3/docs/parity/x3-frost-shield-boundary.md#the-player-prepass-before-shoulder-selection).
Each cost includes the JSR, all nested work and the final RTS.
Count the nested calls only once. The phase dispatch starts at
`04:8054` and has a separate cost.

The first 12 displays precede admission. There are 21 later held
displays and no extra visit at a deferred interrupt. Display 828
contains one visit. Reusing 1,186 clocks for every visit would add
1,510,660 clocks overall while undercounting every actual change.

## Six accepted changes and three blocked edges

* On 90 and 1219 the scan goes from Buster to Fang. On 112 and
  1255 it steps down to Frost Shield. The two pairs reproduce the
  [same two paths](p02-frost-shoulders.md), including each transfer.
* On 996 and 997 the [charged switches](p02-frost-stock.md) use
  the forward and two-button paths. No other visit uses either one.
* On 1153, 1177 and 1198 the recorded L edges arrive with active
  counts 4, 3 and 3. The first two also have +$AA values 6 and 3.
  All three stop at `04:AFD5` with 332 clocks for selection.
  On 1205 the count is still 1 at that branch. On 1206 the count is
  zero, but the unchanged L button supplies no edge. The
  [earlier injected edge](../native-x3-catfish-arm-exit/README.md)
  establishes availability on 1206. The next recorded change is 1219.

## Which guard pays

D=$09D8, DBR=$06 and M8/X8 at these calls. Follow the
[branches in order](../native-code/x3/x3-shared-04afbf.md).
Use raw bytes at entry, before processing weapon slots. The first
and last displays below are endpoints of observations, not continuous
spans. Costs in the last column include all three calls.

| First exit or path | $804B | $804E | $8051 | Visits | First | Last | Clocks |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
{chr(10).join(detail)}

* All 37 visits with +$6E set also have +$35 set. Moving the count
  check before +$6E would add 46 clocks on each of them.
* After +$6E, exactly 1,185 visits have both +$35 and +$AA set.
  The count wins. Testing +$AA first here would add 54,510 clocks.
  The +$AA exit itself occurs 86 times.
* The low bit of +$7E appears 16 times. It wins on 1121–1127,
  then loses to the earlier count on nine visits. The action
  $18 comparison never wins. Earlier checks reject all 37 visits
  that have this action at entry.
* There are 1,533 visits without any of those gates. Six switch,
  1,527 have no new shoulder edge. On 56 of the latter the
  selection is $10 and Fang costs 310 instead of 218.

## Reconciliation windows

These totals can be compared to an engine trace without publishing
the movie. The [machine-readable report](p02-frost-switches.json)
includes a SHA-256 for each window over display numbers, relative
instruction indices, elapsed clocks and sampled registers and
fields. Each window ends on a multiple of 250 or the last display.
The prefix through 835 also has to match the original 809 calls.

| First | Last | Visits | Selection | Cursor | Fang | Total |
| ---: | ---: | ---: | ---: | ---: | ---: | ---: |
{chr(10).join(windows)}

This is a measured X3 clock reference for one recording. A portable
engine model must still check the callers and the rest of the player
dispatch. The [five disjoint spans](p02-frost-residual.md) only
cover their selected states. The X2 [Burner switch costs](p01-burner-recovery.md)
use a separate selector and table.

## Reproduction

Run `python -B tools/parity/native_x3_frost_switches.py` for the
offline checks. With `XSHARP_TEST_ROM_X3` and
`XSHARP_TEST_X3_CAPTURES` set, add `--replay --write`.
The predictor starts from the private movie state, uses the pad
stream and compares low WRAM on every display. The six recorded
changes are keyed by the branch and actual fields. The expected
outputs only validate the resulting trace.
"""


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--replay", action="store_true")
    parser.add_argument("--write", action="store_true")
    args = parser.parse_args()
    if args.write and not args.replay:
        parser.error("--write requires --replay")
    if args.replay:
        data = report(first.visits(fp.asm.load_game("X3"), Path(os.environ["XSHARP_TEST_X3_CAPTURES"]),
                                   full.LAST, marks=MARKS))
    else:
        data = json.loads(DEST.with_suffix(".json").read_bytes())
    fp.asm.verify({DEST.name+".md": render(data), DEST.name+".json": json.dumps(data, indent=2)+"\n"},
                  DEST.parent, args.write)
    print("Verified 5,482 player visits, six accepted shoulder changes and three blocked edges.")


if __name__ == "__main__":
    main()
