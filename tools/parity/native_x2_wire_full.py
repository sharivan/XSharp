"""P04. Continue the two X2 Wire Sponge clocks to the last recorded controller word."""

import argparse
from collections import Counter
import json
from pathlib import Path

from linux_movie_audit import require
import native_x2_moth_capsule as capsule
import native_x2_moth_full as full
import native_x2_wire_basic as basic
import native_x2_wire_seed as seed

game, moth, slope = seed.game, seed.moth, seed.slope
NAMES = seed.GAP, seed.BASIC
DEST = Path(__file__).resolve().parents[2] / "docs/parity/cloud-reviews/p04-wire-full"
TASKS = frozenset((0x8145, 0x8156, 0x8157, 0x817E, 0x8186, 0x819D, 0xAD38, 0xAD74, 0xAE88))
READ = 0x01E52E


class Trace(capsule.GigaTrace):
    moves = basic.BasicTrace.moves
    final_cycle = staticmethod(basic.BasicTrace.final_cycle)

    def append(self, pc):
        p = self.p
        if pc in TASKS:
            if pc == full.RESTART and full.fresh_stack(p):
                p.replaced.append(p.display)
            p.workers.append((p.display, pc, p.byte(0xA0), p.s, p.byte(0x09CE)))
        elif pc in seed.WEATHER:
            p.weather[pc] += 1
        elif pc == READ:
            addr = 0x066003+p.x
            require((p.db, p.m, p.ix) == (6, 8, 8) and addr in full.HUD, "Unexpected HUD flag read")
            p.reads.append((p.display, p.x, p.byte(addr)))
        super().append(pc)


class Wire(basic.Basic):
    def __init__(self, image, low, high, registers):
        super().__init__(image, low, high, registers)
        self.workers, self.reads = [], []
        self.weather, self.hud = Counter(), Counter()
        self.trace = Trace(self, None)

    def _write(self, addr, value, bits):
        super()._write(addr, value, bits)
        if addr in full.HUD:
            pc = self.trace[-1]
            require(bits == 8 and pc in (full.INITIALIZE, full.TOGGLE, full.RESTORE), "Unknown HUD flag writer")
            self.put(addr, value)
            self.hud[self.display, pc] += 1

    def command(self, phase, start):
        reserved = self.byte(0x6626)
        require(reserved >= len(full.HUD) and self.word(0x6627) == 4*reserved, "Command overlaps HUD")
        return super().command(phase, start)


def replay(image, root, name, *, progress=None):
    """No later memory or callback data is supplied to the predictor."""
    p, phase, pc, offset, pads = seed.begin(image, root, name, task=Wire)
    expected = slope.frames(root, seed.reference(name))
    require(game.low_wram(p) == expected[0] and len(expected) == len(pads)+1, "Invalid initial state")
    rows = []
    for row in game.advance(p, phase, pc, offset, pads):
        n = row.phase.display
        require(n == len(rows)+1, "Missing display")
        if row.low != expected[n]:
            addr = next(a for a, b in enumerate(row.low) if expected[n][a] != b)
            raise AssertionError(f"{name} first low WRAM difference at {n}, address ${addr:04X}")
        rows.append(row)
        if progress is not None:
            progress(row)
    require(len(rows) == seed.LENGTH[name], "Early termination")
    return p, rows


def intervals(numbers):
    """Inclusive runs in increasing field order."""
    runs = []
    for i in numbers:
        if not runs or runs[-1][-1]+1 != i:
            runs.append([i, i])
        else:
            runs[-1][-1] = i
    return runs


def vector(row):
    hit, = [event for event in row.schedule if event[0] == moth.VECTOR]
    return hit[1]-row.phase.origin, hit[6]


def transitions(rows):
    """Separate the arrival of the vector, admission of task zero and timing of the next command."""
    counts, skips, held, late, windows = Counter(), [], [], [], []
    for i, row in enumerate(rows, 1):
        phase, low = row.phase, row.low
        require(phase.display == i and len(low) == slope.LOW, "Missing field")
        sites = Counter(pc for pc, *_ in row.schedule)
        at = {pc: game.elapsed(phase, t) for pc, t, *_ in row.schedule if pc in (moth.VECTOR, moth.RTI)}
        require(sites[moth.VECTOR] == sites[moth.RTI] == 1 and
                at[moth.RTI]-at[moth.VECTOR] == row.service+row.dma, "Incomplete NMI")
        tick, player = sites[moth.ADMIT], sites[moth.PLAYER]
        require(0 <= player == sites[0xCEA8] <= tick <= 1, "Unexpected player call count")
        if i > 1:
            prev = rows[i-2]
            require(bool(prev.edge) == (row.kind != "poll"), "Unexpected interrupt path")
            require((low[0x09CB]-prev.low[0x09CB]) % 256 == tick and
                    (low[0x09CC]-prev.low[0x09CC]) % 256 == player, f"Clock mismatch at field {i}")
        if tick and not player:
            late.append(i)
        if not tick:
            held.append(i)
        if row.command is None:
            skips.append(i)
        if row.edge:
            require(i < len(rows), "Final field suspended")
            following = rows[i]
            arrival, direct = vector(following)
            require(arrival == basic.cx.stamp(following.phase, row.edge[-1]+94)-following.phase.origin,
                    "Unexpected vector delay")
            require(low[0x09CE] == (255 if following.kind == "blocked" else 0), "Unexpected pending post")
            windows.append([i, *row.edge, following.pc, arrival, direct])
        require(bool(row.strobes) == (row.kind != "blocked"), "Unexpected transfer gate")
        counts.update(dict(admissions=tick, players=player, cpu=row.service, dma=row.dma,
                           entries=sites[basic.cx.ENTRY], returns=sites[basic.cx.RETURN]))
    require(counts["entries"] == counts["returns"] == len(rows)-len(skips), "Incomplete commands")
    return dict(counts=dict(counts), kinds=dict(Counter(r.kind for r in rows)), startup=intervals(late),
                holds=held, missing=skips, edges=windows)


def dispatch(p, rows):
    """A resumed decoder can hand the post back to task zero on the very same display."""
    jobs = Counter()
    yields, waits = [], []
    for i, pc, task, stack, post in p.workers:
        jobs[f"{pc:04X}/{task:02X}"] += 1
        if pc == 0x819D:
            require((task, stack, post) == (0x60, 0x02B5, 255), "Unexpected transfer yield")
            yields.append(i)
    for row in rows:
        if row.kind != "retained":
            continue
        at = {}
        for site, t, *_ in row.schedule:
            if site in (moth.RTI, 0x8186, moth.ADMIT):
                at.setdefault(site, game.elapsed(row.phase, t))
        if row.phase.display in yields:
            require(at[moth.ADMIT]-at[0x8186] == 472, "Bad yield")
            waits.append(at[0x8186]-at[moth.RTI]-52)
        else:
            require(0x8186 not in at and moth.ADMIT not in at, "Unexpected retained delivery")
    require(len(yields) == len(waits) and all(t >= 0 for t in waits), "Missing decoder handoff")
    return dict(replaced=p.replaced, calls=dict(sorted(jobs.items())), yields=intervals(yields),
                delay=[] if not waits else [min(waits), max(waits), sum(waits)])


def costs(p, rows):
    commands = [r.command for r in rows if r.command]
    modes = Counter()
    payload = 0
    for r in rows:
        for kind, size, _ in r.strobes:
            modes[kind] += 1
            payload += size
    scans = p.windows
    require(all(n == 225 and 0 <= active <= total for i, n, total, active in scans), "Invalid weather HDMA")
    return dict(transfers=dict(sorted(modes.items())), payload=payload,
                ticks=sum(c.ticks for c in commands), parts=sum(c.parts for c in commands),
                retry=sum(c.cost.page_reads+c.cost.command_reads-2 for c in commands),
                scroll=intervals(i for i, *_ in scans), hdma=sum(x[2] for x in scans),
                active=sum(x[3] for x in scans), full=[i for i, _, total, active in scans if total == active],
                climate={f"{pc:06X}": p.weather[pc] for pc in sorted(seed.WEATHER)})


def pickup(rows):
    """Keep the seven gate bytes, actual admissions and HP changes as separate observations."""
    changes = []
    prior = None
    for t in range(3704, 3796):
        r = rows[t-1]
        low = r.low
        at = {pc: game.elapsed(r.phase, time) for pc, time, *_ in r.schedule if pc in (0xCE75, moth.PLAYER)}
        require(at[moth.PLAYER]-at[0xCE75] == (458 if 3706 <= t <= 3794 else 596), "Changed player gate")
        require(low[0x1F25:0x1F2C] == bytes([int(3705 <= t <= 3793)])*7 and low[0x09E6] == 1,
                "Different pickup flags")
        status = [low[0x1518], low[0x151B], low[0x1F25], low[0x1F4F], low[0x09FF], low[0x1FD1]]
        pos = basic.state(r)[:2]
        if status != prior:
            changes.append([t, *status, *pos])
            prior = status
        if 3706 <= t <= 3794:
            require(pos == basic.state(rows[3704])[:2], "Changed position inside pickup")
    return changes


def hud(p):
    initialize, toggle, restore = ([i for i, at in p.hud if at == pc]
                                   for pc in (full.INITIALIZE, full.TOGGLE, full.RESTORE))
    require(all(n == len(full.HUD) for n in p.hud.values()), "Partial CPU flag update")
    require([(i, x) for i, x, _ in p.reads] == [(i, x) for i in toggle for x in range(24, -1, -4)],
            "Missing CPU flag read")
    return dict(initialized=intervals(initialize), reads=len(p.reads), toggle=toggle, restore=restore)


def summary(name, p, rows):
    active = Counter(r.low[d+10] for r in rows for d in seed.ACTORS if r.low[d])
    first = rows[0]
    return dict(inputs=len(rows), compared=(len(rows)+1)*slope.LOW,
                start=[first.phase.origin, first.pc, vector(first)[0]], end=rows[-1].phase.origin,
                actors={f"{n:02X}": active[n] for n in sorted(active)}, task=transitions(rows),
                worker=dispatch(p, rows), cost=costs(p, rows), hud=hud(p),
                heart=pickup(rows) if name == seed.BASIC else [])


def evidence(image, root):
    result = {}
    for name in NAMES:
        p, rows = replay(image, root, name)
        result[name] = summary(name, p, rows)
        del p, rows
    verify(result)
    return result


def verify(data):
    """Check the final summaries against the independent low-memory census and earlier split controls."""
    archive = json.loads(seed.DEST.with_suffix(".json").read_bytes())
    require(set(data) == set(NAMES), "Expected both recordings")
    for name, case in data.items():
        gap = name == seed.GAP
        n = seed.LENGTH[name]
        old = archive[name]
        known = old["observed"]
        require(case["start"] == old["start"] and case["inputs"] == n and
                case["compared"] == (n+1)*slope.LOW, "Different recording")
        phase = moth.vblank_phase(1, case["start"][0])
        require(case["end"] == phase.at(n).origin, "Different field phase")
        task, worker, cost = case["task"], case["worker"], case["cost"]
        counts = task["counts"]
        require(task["holds"] == known["holds"] and task["startup"] == ([] if gap else [[1, 142]]) and
                counts["admissions"] == counts["entries"] == counts["returns"] == known["visits"] and
                counts["players"] == known["visits"]-known["still_logic"] and
                worker["calls"]["8156/00"] == counts["admissions"], "Changed player or command admission")
        require(task["kinds"] == ({"poll": 4134, "retained": 52} if gap else {"poll": 6835, "blocked": 7})
                and len(task["edges"]) == n-task["kinds"]["poll"], "Different interrupt mix")
        earlier = "p04-wire-gap.json" if gap else "p04-wire-basic.json"
        baseline = json.loads(seed.DEST.with_name(earlier).read_bytes())["playback"]
        prefix, previous = [], 0
        for edge in task["edges"]:
            i, site, begin, sample, end, pc, arrival, direct = edge
            following = phase.at(i+1)
            clock = basic.cx.stamp(following, end+94)
            require(previous < i < n and begin < sample < end and clock-following.origin == arrival,
                    "Invalid suspension")
            previous = i
            if i < baseline["inputs"]:
                prefix.append([*edge[:6], arrival if gap else clock, "retained" if gap else "blocked"])
        require(prefix == baseline["edges"], "Different early instruction boundaries")
        require(cost["transfers"]["oam"] == task["kinds"]["poll"] + task["kinds"].get("retained", 0) and
                cost["climate"]["07F771"] == known["visits"]-(0 if gap else 89) and
                cost["climate"]["07FD27"] == cost["climate"]["07FD2E"] == (7 if gap else 17),
                "Changed transfer or weather count")
        require(case["actors"] == ({"09": 386, "2B": 4186, "5B": 1177} if gap else
                                   {"17": 1275, "18": 1316, "20": 546}), "Different type-three occupancy")
        if gap:
            yielded = [n+1 for n, *_ in task["edges"] if n+1 != 2185]
            require(worker["replaced"] == [2184] and worker["calls"]["8186/60"] == 4872 and
                    worker["calls"]["819D/60"] == worker["calls"]["8156/60"] == len(yielded) == 51 and
                    worker["yields"] == intervals(yielded) and worker["delay"] == [22, 3798, 68518] and
                    task["missing"] == [2185], "Different retained handoff")
            require(not (cost["scroll"] or case["heart"] or case["hud"]["reads"]) and
                    case["hud"]["initialized"] == [[1, 2184], [2186, 4186]], "Unexpected Gap pickup")
        else:
            require([e[0]+1 for e in task["edges"]] == known["holds"] and not worker["yields"] and
                    task["missing"] == [2005, 2566, 2576, 2586, 2606, 2819, 2844],
                    "Different blocked command split")
            require(cost["scroll"] == [[1892, 2007], [2128, 2263], [2390, 2607], [2716, 2849]] and
                    cost["full"] == [e[0] for e in task["edges"]] and
                    [cost["hdma"], cost["active"]] == [9049880, 5788054], "Unexpected scroll windows")
            require([e[1] for e in task["edges"]] ==
                    [0xD484, 0xD456, 0xD485, 0xD9DF, 0x811A, 0x7E26D4, 0xD485] and
                    task["edges"][3][-1] == 0x1898 and task["edges"][5][5:7] == [0xD2AA, 7126],
                    "Unexpected interruption or masked return")
            require(case["hud"]["toggle"] == list(range(3786, 3794)) and
                    case["hud"]["reads"] == 56 and case["hud"]["restore"] == [3794] and
                    [row[0] for row in case["heart"]] == [3704, 3705, 3785, 3789, 3793, 3794, 3795],
                    "Missing heart gate")


def render(data):
    verify(data)
    totals, costs_table = [], []
    for key in NAMES:
        c = data[key]
        task, cost = c["task"], c["cost"]
        count = task["counts"]
        totals.append(f'| {key} | {c["inputs"]:,} | {c["compared"]:,} | {count["admissions"]:,} | '
                      f'{count["players"]:,} | {count["entries"]:,} | {len(task["edges"])} |')
        costs_table.append(f'| {key} | {cost["ticks"]:,} | {cost["retry"]:,} | {cost["parts"]:,} | '
                           f'{sum(cost["transfers"].values()):,} | {cost["payload"]:,} |')
    basic_data = data[seed.BASIC]
    skips = set(basic_data["task"]["missing"])
    splits = []
    for i, site, begin, sample, end, pc, offset, direct in basic_data["task"]["edges"]:
        command = i+1 if i in skips else i
        splits.append(f"| {i} | `${site:06X}` | {begin:+d} | {sample:+d} | `${pc:06X}` | {offset:,} | {command} |")
    return f"""# P04 · Full X2 Wire Sponge runs from archived state

**Only one of the 52 interrupted fields in Gap Jumps costs a player visit.**
In Basic Movements all seven do. Five of those seven also defer the
CX4 command. The other two reach the command in the original field
and resume after the interrupt without a new player visit.

| Recording | Inputs | Low bytes checked | Task-zero visits | Player visits | Commands | Interruptions outside idle |
|---|---:|---:|---:|---:|---:|---:|
{chr(10).join(totals)}

The [CPU replay](../../../tools/parity/native_x2_wire_full.py) restores
the [two archived wait loops](p04-wire-weather.md), including the last
fetch half and clock debt. It uses the pinned X2 USA image, controller
words and saved state. The 8,192 low WRAM bytes of sample zero and each
subsequent sample agree with the independently recorded series. No later
position, hold index, phase, register or DMA value enters the prediction.
Absolute arrival clocks and inner instruction counts below are model
outputs. Low-memory agreement does not independently verify every clock.

## Gap Jumps

All 4,186 vectors transfer OAM. 4,134 arrive during idle and 52 during
task work with the previous post clear. On 51 of those 52 the resumed
decoder reaches $00:8186 between 22 and 3,798 usable clocks after RTI
completes. Slot six yields at $00:819D with S=$02B5 and $09CE=$FF.
The first $00:8186 to $00:8105 interval is 472 usable clocks in every
one of these 51 cases. The resumed work and player can share a field.

The exception remains [2185](p04-wire-gap.md). The fresh producer at
2184 replaces a suspended task. On 2185 the decoder returns without a
new checkpoint, task zero, player or command. The ten further non-idle
vectors after the earlier 2,186-input control all lead to player visits.
The last arrives on 2203. No additional skipped display is needed to
explain this native route.

## Basic Movements

The first 142 task-zero visits advance $09CB without the main player pass.
The seven later interrupted tasks still have $09CE=$FF at the boundary.
Their following vectors suppress transfers. On those seven displays
both $09CB and $09CC stay fixed. The [first column test](p04-wire-basic.md)
identifies why the first split occurs. Keep the input schedule running
across all seven splits.

The table names the instruction interrupted on field *i*. Start and
sample are usable clocks relative to the boundary. Return PC and vector
delay belong to *i+1*. The delay includes refresh and interrupt entry.
The last column locates the command associated with the admitted
work on *i*.

| Field i | Site | Start | Sample | Return PC | Vector delay | Command field |
|---:|---|---:|---:|---|---:|---:|
{chr(10).join(splits)}

The [submission loop](../native-code/x2/x2-service-00d25a.md)
accounts for four interruptions. At 2586 a Y store at $00:D9DF runs
with D=$1898. All five of these reach the command on the resumed field.
At 2605 the [slot scan](../native-code/x2/x2-boot-scheduler.md)
already reached $00:811A. At 2818 the command runs through the boundary
with NMI masked. The interrupt becomes eligible at $7E:26D4. Its
completion at +6,832 usable clocks plus 94 clocks of vector entry and
five 40-clock refresh intervals gives +7,126. The stacked return is
$00:D2AA. Treating this as another interrupted submission would move
the command to the wrong field.

Scroll HDMA runs on 1892–2007, 2128–2263, 2390–2607 and 2716–2849.
Both channels remain active through 225 requests per field including
initialization. These 604 fields consume 9,049,880 clocks, of which
5,788,054 precede the return to idle or the interrupt. All seven splits
occur with the full field's HDMA cost charged to active work. Gap Jumps
has no such fields.

## Heart acquisition and the weather owner

The item at $1518 sets the seven gates on 3705. Position stays
(6559,210265) in 1/256 px through 3794. There are still 89 consecutive
player calls at $00:CEA4 on 3706–3794. The interval from $00:CE75
is 458 clocks there and 596 on the adjacent controls. Current and
maximum HP rise from 16 to 17 on 3789, then to 18 on 3793. The gate
clears on 3794 and motion resumes on 3795. This is the
[Heart Tank path](p01-moth-workers.md), distinct from ordinary health
refills.

As in [Moth](p01-moth-full.md), retain the seven CPU-owned HUD flags
through the intervening commands. Each $01:E52E loop on 3786–3793
reads them in descending order. The control checks all 56 addresses,
every $01:E533 toggle and the $01:E541 restoration on 3794. The
[short-slot gate](b90-wire-heart.md) omits the owner timer read on
those 89 restricted visits. Thus $07:F771 runs 6,746 times on Basic
Movements and 4,185 times on Gap Jumps. Neither recording has an
occupied type-three $1A Sole Solar slot in the predicted fields.
The [stem](b91-solar-attachments.md) and [rider](b92-solar-contact.md)
trials use separate controlled starts.

## Work totals and reproduction

| Recording | CX4 ticks | Extra polls | OBJ parts | DMA strobes | Bytes transferred |
|---|---:|---:|---:|---:|---:|
{chr(10).join(costs_table)}

Extra polls exclude the first page and command reads at each issue.
DMA sizes exclude HDMA. The [receipt](p04-wire-full.json) records counts
and all 59 boundary cases. Each edge row contains the field, instruction
address, start, sample, end, return PC, vector delay and direct page
at vector entry. The run does not check transferred contents or rendering.
Neither an assisted engine replay nor a new XSharp build is used here.

Run `python tools/parity/test_x2_wire_full.py` for the public checks.
Set `XSHARP_TEST_ROM_X2` and `XSHARP_TEST_SCENE_DIR` to the local image and
verified scene directory, plus `XSHARP_TEST_WIRE_FULL=1` for the long CPU test.
Regenerate with the image configured and the scene directory as argument.

```sh
python tools/parity/native_x2_wire_full.py "$XSHARP_TEST_SCENE_DIR"
```
"""


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("scenes", type=Path)
    args = parser.parse_args()
    data = evidence(moth.asm.load_game("X2"), args.scenes)
    DEST.with_suffix(".json").write_text(json.dumps(data, indent=2)+"\n", encoding="utf-8")
    DEST.with_suffix(".md").write_text(render(data), encoding="utf-8")


if __name__ == "__main__":
    main()
