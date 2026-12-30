"""P04 and B90. Follow the two Wire Sponge scheduler clocks from their archived wait loops."""

import argparse
from collections import Counter
from copy import copy
import json
from pathlib import Path

from linux_movie_audit import require
import native_x2_field_seed as seed

game, slope, moth, rx, reach = seed.game, seed.slope, seed.moth, seed.rx, seed.reach
BASIC, GAP = "Basic Movements", "Gap Jumps"
LENGTH = {BASIC: 6842, GAP: 4186}
FIRST = {BASIC: 2006, GAP: 2185}
DEST = Path(__file__).resolve().parents[2] / "docs/parity/cloud-reviews/p04-wire-weather"
WEATHER = frozenset((0x07F771, 0x07FD27, 0x07FD2E))
OWNER, TIMER = 0x1878, 0x7FCDB0
ACTORS = range(0x0D18, 0x10D8, 64)


def reference(name):
    table = json.loads((moth.live.DEST / "linux-wram.json").read_bytes())
    row, = [r for r in table["recordings"] if r["game"] == "X2" and r["inputs"] == LENGTH[name]]
    require(row["samples"] == row["inputs"]+1 and row["lowWramReference"] == (name == GAP) and
            table["core"] == "BSNESv115+" and not row["lagAfterInput"], "Different Wire Sponge recording")
    return dict(movie=name+".bk2", inputs=row["inputs"], movie_sha256=row["movieSha256"],
                scene_sha256=row["lowWramSha256"])



class ClimateTrace(reach.ReachingTrace):
    def append(self, pc):
        if pc in WEATHER:
            self.p.weather[pc] += 1
        super().append(pc)


class Climate(reach.Reaching):
    map_stage = 2

    def __init__(self, image, low, high, registers):
        super().__init__(image, low, high, registers)
        self.weather = Counter()
        self.trace = ClimateTrace(self, None)


def pending(name, pc_mar, debt, page):
    """Distinguish the two halves of the displacement read of the taken BEQ at $00:8103."""
    require(pc_mar == (0x8105, 0x8104), "Expected the BEQ displacement read")
    if name == GAP:
        seed.verify_stack(page, ((0xEE8, 0x10E977), (0xF18, 0x33DE5)))
        require(debt == 2, "Different first-half debt")
        elapsed = 8+debt
    else:
        seed.verify_stack(page, ((0xEE8, 0x10EE17), (0xF18, 0x33DE5)))
        require(name == BASIC and debt == 4, "Different second-half debt")
        elapsed = 8+4+debt
    if 16-elapsed >= 6:
        return game.ready.IDLE, 22-elapsed+94
    return game.ready.BRANCH, 22-elapsed+32+94


def begin(image, root, name, *, task=Climate):
    row = reference(name)
    archive = slope.directory(root, row) / "recording.bk2"
    data = rx.read_verified_state(archive, row["movie_sha256"])
    p, phase, pc_mar, debt, page = seed.restore(task, image, data, (0x8400, 0xB400), extra=((0x1CD90, 0x1CDB2),))
    pc, offset = pending(name, pc_mar, debt, page)
    expected = (0x100, 255, 0, 6) if name == GAP else (0x200, 255, 1, 0)
    require((p.a, p.x, p.y, p.byte(0x1F18)) == expected, "Unexpected task or load set")
    if name == BASIC:
        require((p.word(0x74), p.word(0x76), p.word(0x23C), p.word(0x23E)) == (0x238, 0x23F, 0x8615, 0x864F),
                "Missing nested task-four calls")
        p.saved[0x40] = (("RTS", 0x23D), ("RTS", 0x23B))
    return p, phase, pc, offset, slope.pads(archive, row["inputs"])


def after(row):
    require(row.command and not row.edge, "Suspended visit")
    return game.ready.interrupt(row.end-game.hold.WINDOW+4*row.phase.odd)


def fork(p):
    """Copy writable state while the scheduler is between visits."""
    require(not p.calls and not p.scan and p.s == 0x2FF, "Busy task during control")
    other = copy(p)
    for key, value in vars(p).items():
        if isinstance(value, (list, dict, set)) and key not in ("trace", "_instructions"):
            setattr(other, key, copy(value))
    other.trace = type(p.trace)(other, None)
    return other


def climate_seed(p):
    return [p.word(TIMER), *(p.byte(a) for a in range(0x7FCDA0, 0x7FCDA4)),
            p.byte(OWNER+16), p.byte(0x1F53)]


def weather_clock(p, phase, pc, delay, pads, samples):
    """Change just the refresh budget before first service. Track costs and first byte difference."""
    evidence = dict(initial=climate_seed(p), cases=[])
    for cleared in (False, True):
        other = fork(p)
        if cleared:
            other.put(TIMER, 0, 2)
        fields = list(game.advance(other, phase, pc, delay, pads[:8]))
        records = []
        if not cleared:
            baseline = fields
            require(all(item.low == samples[item.phase.display] for item in fields), "Different first eight fields")
        for row, expected in zip(fields, baseline, strict=True):
            changes = [i for i, (a, b) in enumerate(zip(row.low, expected.low, strict=True)) if a != b]
            work = row.command
            require(work and not row.edge and row.kind == "poll", "Unexpected startup exit")
            records.append([row.phase.display, row.pc, row.end, changes, work.entry, work.ticks,
                            work.cost.page_reads, work.cost.command_reads])
        evidence["cases"].append(dict(cleared=cleared, rows=records, after=climate_seed(other),
                                      counts={f"{pc:06X}": n for pc, n in other.weather.items()}))
    return evidence


def natural(samples):
    """Use the sample counter to distinguish an ordinary visit from a repeated display."""
    regions, phases, applied, holds, orbs = [], [], [], [], []
    active = live = visits = 0
    frozen = []
    previous = samples[0]
    for i, row in enumerate(samples):
        require((row[OWNER], row[OWNER+1], row[OWNER+10], row[OWNER+11]) ==
                (1, 2, 0x19, row[OWNER+3]), "Unexpected owner")
        if i:
            tick = (row[0x09CB]-previous[0x09CB]) % 256
            delta = (row[0x09CC]-previous[0x09CC]) % 256
            require(tick in (0, 1) and delta <= tick, "Counter skipped a visit")
            if not tick:
                holds.append(i)
                require(row[OWNER:OWNER+32] == previous[OWNER:OWNER+32] and row[0x1F53] == previous[0x1F53],
                        "Owner changed on a hold")
            elif not delta:
                frozen.append(i)
            visits += tick
        for offset, changes in ((OWNER+16, regions), (OWNER+3, phases), (0x1F53, applied)):
            if not changes or changes[-1][1] != row[offset]:
                changes.append([i, row[offset], *slope.positions(row)[:2], row[OWNER+2], row[0x09CC]])
        occupied = [d for d in ACTORS if row[d] and row[d+10] == 0x20]
        if not occupied:
            active = 0
        else:
            d, = occupied
            require((row[d], row[d+11], slope.word(row, d+12), slope.word(row, d+5), slope.word(row, d+8)) ==
                    (1, 0, 0xFA2A, 720, 848), "Unexpected pedestal or subtype")
            if not active:
                require(row[d+1] == 0, "Orb already initialized")
                active = d
                orbs.append([i, i, d, *slope.positions(row), row[d+39], row[d+57], slope.word(row, d+32)])
            else:
                require((d, row[d+1], row[d+39], row[d+57], slope.word(row, d+32)) ==
                        (active, 2, 64, 0, 0xC8B9), "Changed orb or hit response")
                orbs[-1][1] = i
                live += 1
        previous = row
    require(frozen == list(range(1, len(frozen)+1)), "Repeated logic clock after startup")
    return dict(samples=len(samples), visits=visits, holds=holds, still_logic=len(frozen),
                orbs=orbs, initialized=live, regions=regions, phases=phases, applied=applied)


def evidence(image, root):
    data = {}
    for name in LENGTH:
        p, phase, pc, delay, pads = begin(image, root, name)
        row = reference(name)
        samples = slope.frames(root, row)
        require(samples[0] == game.low_wram(p), "Different initial state")
        data[name] = dict(reference=row, observed=natural(samples),
                          start=[phase.origin, pc, delay], control=weather_clock(p, phase, pc, delay, pads, samples))
    verify(data)
    return data


def verify(data):
    """Pin the branch controls separately from the two observed low-memory series."""
    require(set(data) == set(LENGTH), "Missing Wire Sponge route")
    for name, case in data.items():
        is_basic = name == BASIC
        obs, control = case["observed"], case["control"]
        if is_basic:
            start, initial, still = [2584063080, 0x8103, 132], [579, 0, 0, 0, 0, 3, 1], 142
            holds = [2006, 2567, 2577, 2587, 2606, 2819, 2845]
            lives = [[1889, 1982, 0x0D98], [2125, 2244, 0x0D98],
                     [2387, 2587, 0x0D98], [2713, 2843, 0x0D58]]
            regions = [[0, 3, 128], [1890, 6, 577], [1954, 3, 575], [2126, 6, 578], [2215, 3, 576],
                       [2388, 6, 577], [2556, 3, 576], [2714, 6, 578], [2799, 3, 576]]
            applications = [0, 1891, 2008, 2127, 2264, 2389, 2608, 2715, 2850]
            phases = [0, 1890, 1891, 1938, 1958, 2007, 2008, 2126, 2127, 2175, 2215, 2263, 2264,
                      2388, 2389, 2435, 2556, 2607, 2608, 2714, 2715, 2763, 2799, 2849, 2850]
            require([row[3:7] for row in obs["orbs"]] == [[576, 927, 448, 784]]*4 and
                    [row[7:] for row in obs["orbs"]] == [[0, 0, 0], [64, 0, 0xC8B9], [64, 0, 0xC8B9],
                                                         [3, 255, 0xC4E7]], "Different reservation state")
            first = [[51744, 46100, 1255, 16, 16], [51736, 46638, 1255, 9, 16]]
            changes = [6]
        else:
            start, initial, still = [3987081996, 0x8100, 106], [171, 13, 13, 0, 0, 24, 1], 0
            holds, lives, regions, applications, phases = [2185], [], [[0, 24, 5417]], [0], [0]
            first = [[121998, 114450, 2683, 5, 51], [123316, 114988, 2683, 15, 51]]
            changes = list(range(2, 8))
        require(case["reference"] == reference(name) and case["start"] == start and control["initial"] == initial,
                "Different archive or queue")
        require((obs["samples"], obs["visits"], obs["holds"], obs["still_logic"]) ==
                (LENGTH[name]+1, LENGTH[name]-len(holds), holds, still), "Different admissions")
        require([r[:3] for r in obs["orbs"]] == lives and
                sum(end-begin for begin, end, d in lives) == obs["initialized"], "Different orb lifetime")
        require([r[:3] for r in obs["regions"]] == regions and [r[0] for r in obs["phases"]] == phases and
                [r[1] for r in obs["phases"]] == [4]+[0, 2, 4, 6, 0, 4]*len(lives) and
                [r[:2] for r in obs["applied"]] == [[t, 1-i%2] for i, t in enumerate(applications)],
                "Different transition or application")
        baseline, cleared = control["cases"]
        for index, result in enumerate((baseline, cleared)):
            expected = changes if index else []
            rows = result["rows"]
            require(result["cleared"] == bool(index) and
                    result["after"] == [593 if index else initial[0]-8, *initial[1:]] and
                    result["counts"] == ({"07F771": 8, "07FD27": 1, "07FD2E": 1} if index else {"07F771": 8}),
                    "Unexpected refresh branch")
            require([r[0] for r in rows] == list(range(1, 9)) and rows[0][1] == start[1] and
                    [rows[0][2], *rows[0][4:]] == first[index], "Different early cost")
            for tick, pc, end, diff, entry, ticks, page, command in rows:
                require(diff == ([0x02FD] if tick in expected else []) and pc in (0x8100, 0x8103) and
                        end > entry > 0 and ticks > 0 and page > 0 and command > 0, "Changed first divergence")
        for base, altered in zip(baseline["rows"], cleared["rows"], strict=True):
            require((base[1] != altered[1]) == bool(altered[3]) and base[5] == altered[5],
                    "Different resume PC or workload")


def render(data):
    verify(data)
    return """# P04 and B90 · Weather visits on the Wire Sponge recordings

**Basic Movements** passes the first pedestal four times. Every initialized
sample has 64 HP, damage timer zero and the same collision descriptor. The
automatic owner changes the applied weather eight times. **Gap Jumps** stays
in region 24 with no orb and no change of applied weather. Neither recording
establishes a weapon contact. See the [independent contact and queue
controls](../native-weather/commands.md) for that branch.

## Reading the owner and the pedestal

Use sample zero for the imported state. The low-memory comparison below uses
the checked Linux BSNESv115+ runs. The [recording catalog](linux-wram.json)
also has a historical low-memory reference for Gap Jumps. Basic Movements
has only the Linux series in this check. Each transition is identified by
its first sample after the corresponding controller input.

| Basic Movements samples occupied | Slot | New region 6 at X | Light 0 | Return to region 3 at X | Light 1 |
| --- | --- | --- | ---: | --- | ---: |
| 1889–1982 | `$0D98` | 1890 at 577 | 1891 | 1954 at 575 | 2008 |
| 2125–2244 | `$0D98` | 2126 at 578 | 2127 | 2215 at 576 | 2264 |
| 2387–2587 | `$0D98` | 2388 at 577 | 2389 | 2556 at 576 | 2608 |
| 2713–2843 | `$0D58` | 2714 at 578 | 2715 | 2799 at 576 | 2850 |

The type 3 ID `$20` actor points to marker 8 at `$7E:FA2A`, origin
(720,848). Each reservation has player (576,927), camera (448,784) and
mode zero. Old fields can survive until initialization. The four HP bytes
are 0, 64, 64 and 3, and the last feedback timer still reads 255. At the
next sample each record has mode 2 and descriptor `$C8B9`. These values
hold for all 542 initialized samples. The [placement control](../native-weather/admission.md)
tests a separate actor factory.

The ID `$19` owner stays in `$1878` in both recordings. Read the region
at offset 16, action at 2, phase at 3 and applied light at `$1F53`.
On the first return, action 2 and phase 6 persist across display 2006.
Action and phase both clear on 2007. Light 1 first appears on 2008.

## Which clock advances the transition

| Recording | Inputs | Changes of `$09CB` | Early visits without a change of `$09CC` | Repeated displays |
| --- | ---: | ---: | ---: | --- |
| Basic Movements | 6,842 | 6,835 | 142 | 2006, 2567, 2577, 2587, 2606, 2819, 2845 |
| Gap Jumps | 4,186 | 4,185 | 0 | 2185 |

In the [compiled control](../../../tools/parity/test_x2_wire_weather_managed.py)
at `ec8ed7b1`, import the steady low state with
`X2WeatherTransition.Restore`. Call `X2WeatherSelection.TrySelect` with
the final integer player position of each sample. All four low random
outcomes agree along both routes. Run `Advance` only on a change of
`$09CB`, passing the observed `$09CC`. All 11,028 comparisons agree on
region, candidate, applied light, action, phase, transition, hold, toggle
and row timer. The queue budget is unavailable from low memory until
the first region change. From that point the reported timing control
agrees with the independent arithmetic rule of reloading 600 on a region
change or expiry and decrementing once per visit elsewhere. Gap Jumps
never supplies this synchronization point.

In a second control, advance on every display and add one synthetic
logic tick for each missed visit. Basic Movements first leaves action 2
and phase 6 one sample early at 2006. Returns to light 1 now occur on
2007, 2263, 2603 and 2847. Applied light differs on ten displays. Gap
Jumps has no observable change in those fields. These are isolated
component calls with the recorded positions and counters. They do not
establish how the engine schedules those calls or draws a pedestal.

## A high-memory difference before the first crossing

The [CPU control](../../../tools/parity/native_x2_wire_seed.py) independently
executes the first eight inputs using the archived state and local X2 USA
image. The paused branch at `$00:8103` has PC `$8105` and memory address
`$8104` on both routes. The active stack return and remaining clock debt
distinguish the two halves of the displacement read. The first vector
arrives at +132 clocks with return `$8103` on Basic Movements and at +106
with return `$8100` on Gap Jumps. All 131,072 compared bytes agree.

Repeat from the same state after setting only the refresh word
`$7F:CDB0` to zero. The automatic visit now takes `$07:FD27` once,
keeps both queue indices unchanged and reloads 600. It ends the eighth
visit at 593. Both first commands reach `$7E:2680` 538 usable master
clocks later with the same DSP workload. The page and command status
reads account for the different net effects. Entry and end are measured
from the field boundary with refresh stalls removed.

| First visit | Imported timer | Entry before → after | Reads before → after | End before → after | First low difference |
| --- | ---: | --- | --- | --- | --- |
| Basic Movements | 579 | 46100 → 46638 | 16+16 → 9+16 | 51744 → 51736 | 6, `$02FD` |
| Gap Jumps | 171 | 114450 → 114988 | 5+51 → 15+51 | 121998 → 123316 | 2, `$02FD` |

The only changed low byte in these eight-input controls is the saved
return PC low byte. It differs at 6 on Basic Movements and 2–7 on Gap
Jumps. A stable light and matching actor state cannot establish which
clock phase should enter the next interrupt.

## Reproduce

Run `python tools/parity/test_x2_wire_seed.py` for the public guards.
Set `XSHARP_TEST_ROM_X2` and `XSHARP_TEST_SCENE_DIR` to rerun the cold
starts and inspect the full low-memory series. Run
`python tools/parity/test_x2_wire_weather_managed.py` with the same
scene directory and `XSHARP_TEST_CLOCK_BUILD` pointing to the compiled
.NET 9 assemblies for the managed comparison. The [receipt](p04-wire-weather.json)
contains the clocks, addresses and state changes. It excludes recording
inputs, game data and transfer contents.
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
