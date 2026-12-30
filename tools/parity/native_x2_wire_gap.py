"""P04. Predict the two Gap Jumps decoder requests and the missed admission."""

import argparse
from collections import Counter
import csv
import gzip
from hashlib import sha256
import json
from pathlib import Path

from linux_movie_audit import require
import native_x2_moth_full as full
import native_x2_wire_seed as wire
import normalize_x2_decode_cpu_trace as normalize

game, moth, slope, cx = wire.game, wire.moth, wire.slope, wire.reach.cx
DEST = Path(__file__).resolve().parents[2] / "docs/parity/cloud-reviews/p04-wire-gap"
BASE = moth.asm.ROOT / "XSharp.Tests/Fixtures/X2"
FIRST, SECOND, HOLD = 1833, 2184, 2185
WATCH = frozenset((moth.VECTOR, 0x8186, 0x819D, moth.ADMIT, moth.PLAYER, 0xB342, 0x8157, 0x8125))
LATE = 1566, 1568
STOP = HOLD+1


def stamp(phase, usable):
    """Recover the scanline and horizontal dot from the independently predicted CPU offset."""
    cycles = cx.stamp(phase, usable)
    short = phase.odd and usable >= 16*1324-4
    lines, h = divmod(cycles-phase.origin+4*short, 1364)
    v = (225+lines) % 262
    dot = (h-2*(h > 1292)-2*(h > 1310))//4
    return cycles, v, dot


class GapTrace(wire.ClimateTrace):
    def append(self, pc):
        p = self.p
        if pc == full.RESTART and full.fresh_stack(p):
            p.replaced.append(p.display)
        if self.edge is not None and p.display in (FIRST, FIRST+1, SECOND, HOLD) and (
                0xB25E <= pc <= 0xB342 or 0x8184 <= pc <= 0x818B or pc == 0x8156):
            signal = p.byte(0x09CE)
            # The fixture stops on a yielding checkpoint. The following
            # BIT/BMI pair lies outside the span until the task returns.
            if p.byte(0xA0) == full.DECODER and not (signal and pc in (0x8186, 0x8189)):
                phase = p.origin.at(p.display)
                usable = game.hold.WINDOW-4*phase.odd+self.elapsed-self.edge
                require(p.scan is None, "Unexpected decoder HDMA")
                cycles, v, dot = stamp(phase, usable)
                p.decoded.append(dict(pc=f"{pc:06X}", P=p.p, X=p.x, Y=p.y, cycles=cycles,
                                      V=v, H=dot, frame=p.display, signal=signal))
        if pc in (0x819D, 0x8157, 0x8125, moth.ADMIT, moth.PLAYER):
            p.served.append([p.display, pc, p.byte(0xA0), p.s, p.byte(0x09CE)])
        super().append(pc)


class Gap(wire.Climate):
    def __init__(self, image, low, high, registers):
        super().__init__(image, low, high, registers)
        self.decoded, self.served, self.replaced = [], [], []
        self.delay = 0
        self.trace = GapTrace(self, None)

    def execute(self, phase, start, target):
        if phase.display == SECOND and target == game.ready.IDLE:
            require(self.pc == cx.RETURN and not self.scan, "Unexpected post-command segment")
            self.after_command = start
            start += self.delay
        return super().execute(phase, start, target)


def readings(image, rows):
    archive = json.loads((BASE/"snes-ntsc-refresh-gap-source.json").read_bytes())
    require(archive["movie_sha256"] == normalize.MOVIE_SHA256 and archive["rom_sha1"] == normalize.ROM_SHA1,
            "Different decoder recording")
    predictions, setup = normalize.normalize(image, rows)
    with (BASE/"graphics-decode-cpu-gap.csv").open(encoding="utf-8") as stream:
        expected = [{k: int(v) for k, v in item.items()} for item in csv.DictReader(stream)]
    require(predictions == expected, "Different decoder CPU costs")
    cycles, spans = normalize.refresh_observations(image, rows)
    contents = gzip.decompress((BASE/"snes-ntsc-refresh-gap.csv.gz").read_bytes())
    require(sha256(contents).hexdigest().upper() == archive["fixture_sha256"], "Different clock observations")
    observed = [{k: int(v) for k, v in item.items()} for item in csv.DictReader(contents.decode().splitlines())]
    require(cycles == observed and spans == archive["continuous_spans"], "Different decoder clocks")
    cross = [item for item in predictions if item["start_frame"] != item["end_frame"]]
    exits = [item for item in predictions if item["returning_from_scheduler"]]
    require(len(cross) == 2 and len(exits) == 1, "Expected two interruptions and one scheduler yield")
    handoff = [[int(r["pc"], 16), r["cycles"], r["X"], r["signal"]] for r in rows
               if r["pc"] == "008156" or r["pc"] == "008184" and r["signal"]]
    return dict(handoff=handoff, checkpoints=len(predictions), setup=setup, records=len(rows), clocks=len(cycles), spans=spans,
                totals=[sum(r[key] for r in cycles) for key in ("intrinsic_master_cycles", "elapsed_master_cycles")],
                first=predictions[0], split=cross, resumed=exits[0])


def player(low):
    """Both positions and signed velocities in 1/256 pixels. Positive vertical speed points up."""
    def value(addr, n):
        return int.from_bytes(low[addr:addr+n], "little", signed=True)
    return [value(0x09DC, 3), value(0x09DF, 3), value(0x09F2, 2), value(0x09F4, 2),
            *slope.positions(low)[2:], slope.word(low, 0x09D6), low[0x09CB], low[0x09CC], low[0x09CE]]


def fork(p, previous, control, delay):
    """Change only the arrival time of the already completed command at $D2AA."""
    require(previous.phase.display == SECOND-1 and delay in (0, *LATE), "Unreviewed timing control")
    other = wire.fork(p)
    other.delay = delay
    other.extra_sites = (WATCH | {0x8184})-set(moth.SITES)
    rows = list(game.advance(other, previous.phase.at(SECOND), *wire.after(previous), control))
    before, held, after = rows
    edge = held.phase.origin
    checks = [at-edge for pc, at, *_ in before.schedule if pc == 0x8184]
    require(len(checks) == 64 and before.edge and not held.edge and not after.edge, "Unexpected split")
    sites = [[pc, at-edge] for pc, at, *_ in held.schedule if pc in WATCH]
    posts = [[pc, slot, signal] for i, pc, slot, sp, signal in other.served if i == HOLD]
    return dict(delay=delay, after_command=other.after_command, checkpoint=checks[-1], poll=list(before.edge),
                resume=held.pc, sites=sites, posts=posts, players=[player(r.low) for r in rows],
                ends=[r.end for r in rows]), rows


def historical():
    names = ("gap-jumps-native-controller-autonomous", "gap-jumps-graphics-load-set-cadence-diagnostic")
    result = []
    for name in names:
        row = json.loads((moth.asm.ROOT / f"docs/parity/{name}.json").read_bytes())
        require(row["movieSha256"] == normalize.MOVIE_SHA256 and row["romSha1"] == normalize.ROM_SHA1 and
                row["movieInputFrames"] == wire.LENGTH[wire.GAP], "Different engine comparison")
        errors = row["firstDifferences"]
        result.append(dict(source=name, build=row["engineBuild"], exact=row["exactFrames"],
                           samples=row["comparedStates"], first=row["firstDifference"],
                           skipped=row["timingAssistance"]["skippedDisplayFrames"],
                           delta=[errors[0][k] for k in ("dx", "dy", "dvx", "dvy")] if errors else []))
    return result


def schedule_summary(rows, initial, observed):
    """Check the whole low sample and the task ownership of each new post."""
    require(initial == observed[0] and len(rows) < len(observed), "Different starting state or movie length")
    visits, kinds = Counter(), Counter()
    edges, missed, selected = [], [], []
    previous = initial
    for i, row in enumerate(rows, 1):
        phase = row.phase
        require(phase.display == i and row.low == observed[i], f"Different low memory at {i}")
        calls = Counter(site for site, *_ in row.schedule)
        visits.update(calls)
        kinds[row.kind] += 1
        tick = (row.low[0x09CB]-previous[0x09CB]) % 256
        require(tick == (row.low[0x09CC]-previous[0x09CC]) % 256 == calls[moth.ADMIT] == calls[moth.PLAYER]
                and tick in (0, 1) and calls[moth.VECTOR] == 1, f"Unexpected admission at {i}")
        if not tick:
            missed.append(i)
        if row.edge:
            require(i < len(rows), "Last trial still suspended")
            following = rows[i]
            offset, = [at-following.phase.origin for pc, at, *_ in following.schedule if pc == moth.VECTOR]
            require(offset == 94+row.edge[-1], "Different vector arrival")
            edges.append([i, *row.edge, following.pc, offset, following.kind])
        if i in (FIRST, FIRST+1, FIRST+2, SECOND-1, SECOND, HOLD, HOLD+1):
            sites = [[pc, t-phase.origin] for pc, t, *_ in row.schedule
                     if pc in (moth.VECTOR, moth.ADMIT, moth.PLAYER, 0x8125, 0x812B)
                     or i == FIRST+1 and pc == 0x8186]
            selected.append(dict(sample=i, pc=row.pc, end=row.end, player=player(row.low), sites=sites))
        previous = row.low
    return dict(inputs=len(rows), compared=(1+len(rows))*slope.LOW, missed=missed, kinds=dict(kinds),
                admissions=visits[moth.ADMIT], players=visits[moth.PLAYER], completions=visits[0x8125],
                checkpoints=visits[0x8186], edges=edges, selected=selected)


def replay(image, root, end):
    """Advance one continuous trajectory, with three independent controls at the second request."""
    require(STOP <= end <= wire.LENGTH[wire.GAP], "Unexpected recording extent")
    p, phase, pc, offset, pads = wire.begin(image, root, wire.GAP, task=Gap)
    initial = game.low_wram(p)
    p.origin = phase
    rows = []
    for row in game.advance(p, phase, pc, offset, pads[:end]):
        rows.append(row)
        if row.phase.display == SECOND-1:
            trials = [fork(p, row, pads[SECOND-1:HOLD+1], n) for n in (0, *LATE)]
    # The extra sites in the instrumented control are passive. Check
    # timestamps and registers at all sites shared with the original.
    for baseline, watched in zip(rows[SECOND-1:HOLD+1], trials[0][1], strict=True):
        require(baseline.low == watched.low and baseline.edge == watched.edge and
                baseline.schedule == tuple(ev for ev in watched.schedule if ev[0] in moth.SITES),
                "Instrumented task differs")
    return p, initial, rows, [r for r, _ in trials]


def evidence(image, root):
    p, initial, rows, trials = replay(image, root, STOP)
    # Recorded clocks, reference memory and historical XSharp comparisons
    # enter here, after the final instruction and all three timing controls.
    reference = wire.reference(wire.GAP)
    data = dict(reference=reference, replaced=p.replaced, controls=trials,
                decoded=readings(image, p.decoded), engine=historical(),
                playback=schedule_summary(rows, initial, slope.frames(root, reference)))
    verify(data)
    return data


def verify(data):
    require(data["reference"] == wire.reference(wire.GAP) and data["replaced"] == [SECOND],
            "Different producer restart")
    playback, decoded = data["playback"], data["decoded"]
    require(playback["inputs"] == STOP and playback["compared"] == 17915904 and
            playback["kinds"] == {"poll": 2144, "retained": 42} and playback["missed"] == [HOLD] and
            playback["admissions"] == playback["players"] == 2185 and playback["completions"] == 10 and
            playback["checkpoints"] == 3752, "Different task counts")
    edges = playback["edges"]
    require(len(edges) == 42 and len({r[0] for r in edges}) == 42 and
            all(r[3] >= 6 and r[4]+94 == r[6] and r[7] == "retained" for r in edges) and
            edges[19] == [FIRST, 0xB2DE, 8, 16, 24, 0xB2DF, 118, "retained"] and
            edges[-1] == [SECOND, 0xB2DA, 12, 42, 50, 0xB2DD, 144, "retained"], "Different NMI")
    require([v["sample"] for v in playback["selected"]] == [1833, 1834, 1835, 2183, 2184, 2185, 2186] and
            playback["selected"][1]["sites"][:5] == [[moth.VECTOR, 118], [0x8186, 19958], [moth.ADMIT, 20430],
                                                     [moth.PLAYER, 24622], [0x812B, 148276]],
            "First decoder did not keep the post")
    require((decoded["checkpoints"], decoded["records"], decoded["clocks"]) == (128, 12004, 11999) and
            decoded["totals"] == [321158, 330878] and
            decoded["handoff"] == [[0x8184, 4642153812, 320, 255], [0x8156, 4642282512, 320, 0]] and
            [[r["start_cycle"], r["physical_origin"], r["start_scanline"]] for r in decoded["spans"]] ==
            [[4641982264, 60, 113], [4642282512, 64, 71], [4767405438, 764, 104]], "Different decoder clock")
    require([[r["request"], r["checkpoint"], r["remaining"], r["cpu_master_cycles"], r["elapsed_master_cycles"]]
             for r in decoded["split"]] == [[0, 58, 32, 3058, 21172], [1, 63, 0, 3116, 21180]] and
            decoded["resumed"]["checkpoint"] == 59 and decoded["resumed"]["returning_from_scheduler"] == 1 and
            [r["cpu_master_cycles"] for r in decoded["setup"]] == [768, 768] and
            [r["elapsed_master_cycles"] for r in decoded["setup"]] == [808, 808], "Different decoder splits")
    baseline, bit, sep = data["controls"]
    require([r["delay"] for r in data["controls"]] == [0, *LATE] and
            [r["after_command"] for r in data["controls"]] == [182884]*3 and
            [r["checkpoint"] for r in data["controls"]] == [-1618, -12, -10] and
            [r["poll"] for r in data["controls"]] ==
            [[0xB2DA, 12, 42, 50], [0x8186, 10, 34, 42], [0x8184, -10, 6, 12]] and
            [r["resume"] for r in data["controls"]] == [0xB2DD, 0x8189, 0x8186], "Different polling point")
    clear = [[0x8157, 96, 255], [0x8125, 96, 255]]
    require(baseline["posts"] == bit["posts"] == clear and
            sep["posts"] == [[0x819D, 96, 255], [moth.ADMIT, 96, 255], [moth.PLAYER, 0, 255],
                             [0x8157, 96, 0], [0x8125, 96, 0]], "Different post lifetime")
    require(baseline["sites"] == [[moth.VECTOR, 144], [0xB342, 19562], [0x8157, 19610], [0x8125, 19870]] and
            bit["sites"] == [[0x8186, 10], [moth.VECTOR, 136], [0xB342, 21208], [0x8157, 21256], [0x8125, 21476]] and
            sep["sites"] == [[moth.VECTOR, 106], [0x8186, 18004], [0x819D, 18362], [moth.ADMIT, 18516],
                             [moth.PLAYER, 22708], [0xB342, 140824], [0x8157, 140872], [0x8125, 141132]],
            "Different task order")
    states = baseline["players"]
    require(states == bit["players"] == [r["player"] for r in playback["selected"][-3:]] and
            states[0] == states[1] == [1380597, 103898, 885, -768, 5264, 280, 9873, 16, 102, 0] and
            states[2] == [1381482, 104730, 885, -832, 5268, 280, 22877, 17, 103, 0] and
            sep["players"][:2] == [states[0], states[2]], "Different held position or RNG")
    autonomous, assisted = data["engine"]
    delta = [a-b for a, b in zip(sep["players"][1][:4], states[1][:4], strict=True)]
    require(data["engine"] == historical() and autonomous["delta"] == delta and
            autonomous["first"] == autonomous["exact"] == HOLD and not autonomous["skipped"] and
            assisted["first"] is None and assisted["skipped"] == [HOLD] and assisted["exact"] == 4187,
            "Different XSharp comparison")


def render(data):
    verify(data)
    return """# P04 · Why Gap Jumps loses display 2185

The interrupt arrives **inside the last decoder group**. The NMI runs,
posts a fresh `$FF` to `$09CE` and returns to `$00:B2DD`. The task
finishes before another checkpoint can observe that post. The scheduler
clears it at `$00:8125` and waits. There is no `$00:8105` admission or
`$00:CEA4` player visit on 2185. Both return on 2186.

The [CPU replay](../../../tools/parity/native_x2_wire_gap.py) starts
with the [archived wait loop](p04-wire-weather.md) and consumes the
first 2,186 controller inputs. It compares all 17,915,904 low-memory
bytes including state zero. There are 2,144 ordinary waits and 42
interrupts that resume a task after the prior post cleared. Of those
42, only 2185 loses the player visit. The validator reads later memory
and clock fixtures after prediction. No display list controls admission.

## Two requests, two outcomes

Both requests reach the same [worker](../native-code/x2/x2-resource-worker.md).
Checkpoint numbers start at zero. Work counts CPU master clocks. Elapsed
includes refresh and interrupt service.

| Inputs | Checkpoint interrupted | Work | Elapsed | Destination bytes left at its end | Next checkpoint |
| --- | ---: | ---: | ---: | ---: | --- |
| 1833–1834 | 58 | 3058 | 21172 | 32 | 59 resumes through `$8156` |
| 2184–2185 | 63 | 3116 | 21180 | 0 | No further poll |

At 1834, the vector starts 118 physical clocks after V225. The saved
return is `$B2DF`. The next `$8186` tests the new post at +19958.
Admission follows at +20430, the player at +24622 and the last-slot
clear at +148276. The destination index is 320 both when the task
yields and when `$8156` resumes it. Only the post changes, from
255 to zero.

On 2184 a new producer start at `$8145` takes the fresh stack at
`$017F` and discards the old continuation. The last `$8184` begins
1,618 physical clocks before the next V225, or 1,578 CPU clocks after
removing one refresh. The following `BIT` reads zero. At +12 the
store at `$B2DA` starts. It accepts NMI at +42 and finishes at +50.
On 2185 the vector enters at +144, the terminal instruction at
`$B342` starts at +19562 and slot six retires at `$8157` at +19610.
The fresh post is still 255 on entry to `$8125` at +19870.

The two requests independently reproduce all 128 records in the
[decoder fixture](../../../XSharp.Tests/Fixtures/X2/graphics-decode-cpu-gap.csv)
and all 11,999 ordinary instruction intervals in the
[refresh fixture](../../../XSharp.Tests/Fixtures/X2/snes-ntsc-refresh-gap.csv.gz).
Their three continuous spans start at absolute clocks 4641982264,
4642282512 and 4767405438. The short intervals total 321,158 intrinsic
and 330,878 elapsed clocks. The difference accounts for 243 refreshes.
The long interruptions are included separately in the checkpoint totals.

## A two-clock control

Fork the CPU after display 2183. Keep every register, input, workload
and queue. Insert a synthetic delay once at `$D2AA`, after the command
has returned on 2184. The zero-delay fork agrees with the continuous
trajectory on low memory, interrupt decisions and each shared callback.
Times below are physical master clocks relative to V225 of 2185.

| Added CPU clocks | Last `$8184` | Instruction accepting NMI | Return | Player |
| ---: | ---: | --- | --- | --- |
| 0 | −1618 | `$B2DA` at +42 | `$B2DD` | Absent |
| 1566 | −12 | `$8186` at +34 | `$8189` | Absent |
| 1568 | −10 | `$8184` at +6 | `$8186` | +22708 |

The 22-clock `SEP` samples before its last six clocks. At −12 it
samples at +4, two clocks too soon. The following `BIT` sees zero
before NMI, and `BMI` uses that result after return. At −10 the
sample reaches +6. The interrupt runs first and `BIT` reads 255
at +18004. Slot six yields at +18362 through `$819D`, leaving the
post for the admission at +18516. The additional delay thus restores
a player visit in this controlled case.

## First XSharp difference

Positions and signed velocities use 1/256 pixel units. Positive
vertical velocity points upward. The following values belong to the
native trajectory and its single synthetic timing change.

| 2185 | X | Y | VX | VY | Camera X | RNG | Logic |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| Recorded hold | 1380597 | 103898 | 885 | −768 | 5264 | 9873 | 102 |
| +1568 clocks | 1381482 | 104730 | 885 | −832 | 5268 | 22877 | 103 |

The controlled step reaches the position, velocity, camera and RNG
that the unmodified route reaches on 2186. Its motion delta is
(+885,+832,0,−64), exactly the first difference in the archived
[one-step-per-input comparison](../gap-jumps-native-controller-autonomous.json).
The [assisted comparison](../gap-jumps-graphics-load-set-cadence-diagnostic.json)
skips only 2185 and reports 4,187 exact motion samples. These are
historical XSharp runs. The control isolates the effect of one admission
and leaves the cause of the managed scheduling decision, other actors
and displayed output open.

## Reproduce

Run `python tools/parity/test_x2_wire_gap.py` for the public arithmetic,
fixture and [receipt](p04-wire-gap.json) checks. Set
`XSHARP_TEST_ROM_X2` and `XSHARP_TEST_SCENE_DIR` to replay the private
USA image and Gap Jumps recording. The replay retains instruction
timestamps in memory only for the comparison. The receipt contains
state and timing summaries.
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
