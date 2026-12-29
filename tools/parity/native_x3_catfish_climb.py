"""P04. Predict Catfish's armor climb, two dialogue window channels and both kinds of interruption."""
import argparse
from copy import deepcopy
from dataclasses import replace
import json
from pathlib import Path
from unittest.mock import patch

from linux_movie_audit import require
import native_x3_catfish_cpu as cpu
import native_x3_catfish_window as window
from native_x3_catfish_tasks import INTERRUPTS
from native_x3_catfish_scenes import CLIMB, word

live = cpu.live
DEST = live.DEST / "p04-catfish-climb"
DETAIL = "ACREAD"
FIRST, LAST = 968, 972
FIXED = (0x7E2000, 0x7E2042, 0x8108, 0x812E, 0x8131, 0x9987, 0x9C54, 0xDD59,
         0x817F, 0x038DAE, 0x7E26C8, 0x7E26F4)


def fork(state):
    # Service installs a fresh trace. Deepcopying the old live list would execute its append hook.
    return deepcopy(state, {id(state[0].trace): []})


def predict(archive):
    """Save a local copy of the computed CPU just before the first dialogue HDMA."""
    states = []

    def before(p, phase, pc, offset, pending):
        if phase.display == FIRST:
            states.append(fork((p, phase, pc, offset, pending)))

    main = cpu.replay(cpu.fp.asm.load_game("X3"), archive, "AC", before_step=before)
    state, = states
    return main, state


def select(state, pads):
    """Sample every seventeenth instruction of the predicted task, plus fixed boundaries."""
    p, phase, pc, offset, pending = fork(state)
    require(phase.display == FIRST and not pending, "Need the first dialogue request")
    cpu.carry.advance(p, phase, pc, offset, pads[FIRST-1], pending, sites=cpu.SITES)
    sites = tuple(sorted(set(p.trace[::17]).union(FIXED)))
    require(len(p.trace) == 4718 and len(sites) == 260, "Different detail slice")
    live.MOVIES[DETAIL] = ("X3", CLIMB+".bk2", ((FIRST, LAST),))
    live.SITES[DETAIL] = sites
    return frozenset(sites)


def run_detail(state, pads, sites):
    p, phase, pc, offset, pending = fork(state)
    visits = []
    for i in range(FIRST, LAST+1):
        s, pending = cpu.carry.advance(p, phase.at(i), pc, offset, pads[i-1], pending, sites=sites)
        d = s.display
        require(not pending and s.hdma_mask == 192, "No dialogue window")
        visits.append(replace(d, rows=[r for r in d.rows if r[0] in sites]))
        pc, offset = d.following
    return visits


def early_idle(op, n, fallback):
    if op.mnemonic == "JSR" and n == 46:
        return (8, 8, 6, 8, 8, 8)
    return CYCLES(op, n, fallback)


CYCLES = window.cycles


def detail(state, archive, folder, root):
    pads = cpu.origin.inputs(archive, scene=CLIMB)
    sites = select(state, pads)
    expected = run_detail(state, pads, sites)
    with patch.object(window, "cycles", early_idle):
        alternative = run_detail(state, pads, sites)
    require((folder/"read.lua").read_text(encoding="utf-8") == live.script(folder.resolve(), DETAIL, "normal"),
            "Unexpected detail callback filter")
    proof = live.validate(folder, DETAIL, "normal", (root/CLIMB/"scene-memory.bin").read_bytes())
    require(proof["module"].upper() == cpu.rx.MODULE, "Different core for the detail control")
    stream = iter(proof["events"])
    cpu.origin.compare_callbacks(expected, stream)
    require(next(stream, None) is None, "Unexpected extra detailed callback")
    rows = []
    for a, b in zip(expected, alternative, strict=True):
        require(a.low == b.low, "Negative timing control changed low WRAM")
        errors = [(i, cpu.carry.point(r[0]), s[1]-r[1]) for i, (r, s) in enumerate(zip(a.rows, b.rows, strict=True))
                  if r[1] != s[1]]
        require(all(r[0] == s[0] for r, s in zip(a.rows, b.rows, strict=True)), "Different control path")
        rows.append([a.phase.display, len(a.rows), a.stops, a.hdma, len(errors),
                     list(errors[0]) if errors else None, next((d for _, pc, d in errors if pc == "009C54"), 0)])
    return rows


def capture_detail(movie, folder, image, firmware, emulator, timeout):
    folder = folder.resolve()
    require(not folder.exists() and not any((p/".git").exists() for p in (folder, *folder.parents)),
            "Choose a fresh private folder outside Git")
    expect, _, digest = cpu.scenes.SCENES[CLIMB]
    require(live.digest(movie).lower() == digest and live.audit.inspect(movie, image, firmware) == ("X3", expect-1),
            "Unexpected private input")
    _, state = predict(movie)
    select(state, cpu.origin.inputs(movie, scene=CLIMB))
    live.audit.capture(folder, emulator, movie, image, firmware, "X3", "normal", timeout,
                       x11_shm=False, script_text=live.script(folder, DETAIL, "normal"))
    print(DETAIL, live.audit.playback_checks(folder, "normal", "X3"))


def summarize(main, details):
    low, start, steps = main
    data = cpu.describe(*main, "AC")
    held, windows, support = [], [], []
    changed, pointers, phases = [], [], []
    stage = None
    previous = low
    for i, step in enumerate(steps, 1):
        d = step.display
        if step.posted:
            row = cpu.carry.decision(steps[i-2], step)
            vector, = (r for r in d.rows if r[0] == cpu.fp.POST)
            row["registers"] = [vector[j] for j in (2, 3, 4, 6, 7, 8)]
            held.append(row)
        record = d.low[0x1858:0x1878]
        token = [*record[:3], d.low[0x60], d.low[0x8D1]] if record[0] and record[10] == 42 else None
        if stage != token:
            phases.append([i, *(token or [0]*5), *record[26:28]])
            stage = token
        if step.hdma_mask:
            shadow, pointer = window.verify_lists(previous, d.low)
            if shadow:
                changed.append(i)
            if pointer:
                pointers.append(i)
            second = word(previous, 0x8DB)
            require(step.hdma_mask == 192 and word(previous, 0x8D4) == 0x902 and second in (0x909, 0x90B),
                    "Changed channel set at the interrupt")
            if not windows or windows[-1][2] != second or windows[-1][1]+1 != i:
                windows.append([i, i, second, 0, 0])
            w = windows[-1]
            w[1], w[3], w[4] = i, w[3]+d.stops, w[4]+d.hdma
        else:
            require(not (d.stops or d.hdma), "Spurious HDMA")
        if d.low[0xD18] and d.low[0xD22] == 0x37 and d.low[0xD44] & 1:
            support.append(i)
        require((d.low[0x9CC]-previous[0x9CC]) & 255 == int(not step.posted),
                f"Unexpected logic advance at {i}")
        previous = d.low
    return dict(data, held=held, windows=windows, support=support, detail=details, phases=phases,
                earlyTable=len(changed), earlyPointer=pointers,
                shortRuns=[d.phase.display for s in steps if (d := s.display).stops and d.stops != 225],
                dmaClocks=sum(s.display.dma for s in steps))


def evidence(pair, root, folder):
    archive = root/CLIMB/"source.bk2"
    main, state = predict(archive)
    count = cpu.compare(*main, pair, root, "AC")
    data = summarize(main, detail(state, archive, folder, root))
    require(count == 3*data["transfers"]+2*(data["inputs"]-data["pending"]), "Different port count")
    return data


def verify(data):
    require((data["schema"], data["case"], data["game"], data["route"], data["inputs"]) ==
            (1, "P04", "X3 USA", "AC", 1363), "Wrong clip")
    require(data["initial"] == ["008106", "008105", 2] and data["first"] == ["008106", 108] and
            data["origin"] == 4971982692 and data["next"] == ["008106", 134], "Changed initial or final poll")
    require(data["lowBytes"] == 1364*8192 and data["images"] == len(cpu.capture.screens("AC")) == 38 and
            data["pending"] == 8 and data["vectors"].get("008103") == 614 and data["vectors"].get("008106") == 735,
            "Incomplete observations or different wait")
    regular = (0x8108, 0x812E, 0x8131, 0x9987, 0x998C, 0x9C54, 0xDD59, 0x038DAE,
               0x038DEC, 0x038DF0, 0x7E26C8, 0x7E26F4)
    counts = dict.fromkeys(regular, 1355)
    counts.update(dict.fromkeys(cpu.origin.NMI, 1363))
    counts.update({0x8148: 5, 0x8159: 1538, 0x817F: 1532, 0x8189: 574, 0x819E: 6, 0x81A0: 6,
                   0xB1FC: 1, 0xB730: 3, 0xB816: 3})
    require(data["sites"] == {cpu.carry.point(pc): n for pc, n in counts.items()} and
            sum(counts.values()) == data["callbacks"] == 25380, "Different CPU visits")
    require(data["strobeSites"] == {"7E2076": 1355, "7E2096": 364, "7E20B9": 347, "7E21F5": 2,
                                   "7E2270": 628, "7E22BF": 213, "7E249A": 1578} and
            data["transfers"] == 4487 and data["payload"] == 1273770 and data["dmaClocks"] == 10304976,
            "Different general DMA")
    require(data["loader"] == {"00B1FC": [528], "00B730": [528, 531, 536], "00B816": [529, 534, 538]} and
            not data["meter"] and data["support"] == list(range(769, 780)), "Changed actor or loader span")
    held = data["held"]
    cpu.verify_workers(data, held=held)
    require([w["resumeToBit"] for w in data["workers"]] == [254, 1502, 1912, 1314, 1168, 2032],
            "Different worker handoff")
    require([row["display"] for row in held] == sorted(INTERRUPTS[CLIMB]) and
            [row["waits"] for row in held] == [0, 0, 43, 43, 43, 44, 44, 45] and
            [row["entry"] for row in held] == [9792, 5742, 150, 108, 134, 120, 120, 128],
            "Changed blocking inputs")
    base = cpu.boot.moth.vblank_phase(1, data["origin"])
    for row in held:
        i = row["display"]
        ref = INTERRUPTS[CLIMB][i]
        phase = base.at(i)
        require((row["saved"], row["registers"], row["status"]) ==
                (cpu.carry.point(ref.pc), [ref.a, ref.x, ref.y, 0, 6, ref.stack], ref.status),
                "Wrong saved state")
        first, left, right = row["sample"]
        last, start, test, end = row["interrupt"]
        require(left < 0 <= right and start < test < end and test >= 6 and
                (first == last and left == start and right == end or start >= right) and
                cpu.origin.stamp(phase, end+94) == phase.origin+row["entry"], "Wrong interrupt sample")
        length, waits = cpu.clk.held(phase, end)
        require(row["atH0"] == row["atVector"] == 255 and row["player"] == row["transferBytes"] == 0 and
                waits == row["waits"] and cpu.origin.stamp(phase, length+end-52) == phase.origin+row["returnTime"],
                "Unexpected held handler")
    require(data["shortRuns"] == [968, 1274] and data["windows"] ==
            [[968, 984, 0x90B, 3681, 121908], [985, 1257, 0x909, 61425, 2027900],
             [1258, 1274, 0x90B, 3681, 122004]], "Different HDMA window span")
    require(data["detail"] == [
        [968, 1846, 81, 2738, 929, [553, "00DD12", -2], 22],
        [969, 1906, 225, 7452, 0, None, 0],
        [970, 1903, 225, 7444, 161, [712, "00B8AC", -4], 0],
        [971, 1904, 225, 7384, 88, [724, "00DB0C", -4], 0],
        [972, 1844, 225, 7498, 0, None, 0]], "Different detail timing or negative control")
    require(data["phases"] == [
        [965, 1, 0, 2, 0, 0, 0, 0], [966, 1, 0, 4, 0, 0, 0, 0], [967, 1, 1, 0, 0, 1, 0, 0],
        [1056, 1, 1, 2, 2, 1, 88, 48], [1224, 1, 1, 2, 0, 1, 88, 48], [1225, 1, 1, 4, 0, 1, 88, 48],
        [1274, 1, 1, 6, 0, 0, 39, 0], [1275, 0, 0, 0, 0, 0, 39, 0]
    ] and data["earlyTable"] == 136 and data["earlyPointer"] == [984, 1257], "Changed window ordering")


def holds(data):
    result = ["| Input | At H0 | Last instruction | Test | Return | P | S | Auto waits | Entry | RTI |",
              "|---:|---|---|---:|---|---|---|---:|---:|---:|"]
    for r in data["held"]:
        pc, _, test, _ = r["interrupt"]
        result.append(f"| {r['display']} | ${r['sample'][0]} | ${pc} | {test:,} | ${r['saved']} | "
                      f"${r['status']:02X} | ${r['registers'][-1]:04X} | {r['waits']} | "
                      f"{r['entry']:,} | {r['returnTime']:,} |")
    return "\n".join(result)


def window_rows(data):
    lines = ["| Inputs | WH1 list | Halts | Clocks |", "|---|---|---:|---:|"]
    for a, b, second, halts, clocks in data["windows"]:
        lines.append(f"| {a}–{b} | ${second:04X} | {halts:,} | {clocks:,} |")
    return "\n".join(lines)


def render(data):
    verify(data)
    return f"""# P04 · X3 USA · Catfish climb to the armor capsule

**1,355 player calls for 1,363 inputs.** Eight interrupts catch
an incomplete player task. Six more interrupt the staging worker
after it cleared the scheduler post. Those six admit a player.
The remaining 1,349 return to the wait loop. The dialogue window
costs time but never loses an update on this recording.

This extends the [measured interruptions](p04-catfish-interrupts.md)
and [local decoder checks](../native-x3-catfish-workers/README.md)
to a continuous CPU prediction. The only replay inputs are the
accepted USA image, the embedded state and the P1 log. No saved PC
from a later sample, timer, transfer size or device read count
is supplied.

## Which task has the post

As in [Heart Tank](p04-catfish-heart.md) the saved PC is $008106.
Six clocks remain on the high operand at $008105 and eight on
the read of $09CE. The last-cycle test at H6 vectors on this LDA.
The first $7E:2000 callback is at V225 H108. There are 614 idle
returns to $00:8103 and 735 to $00:8106. The following tables
use the input that **enters** the interrupt. Do not subtract one
except when selecting the preceding memory sample.

### Eight blocked updates

The test column counts available CPU clocks from V225 H0.
Entry and RTI are relative master clocks including refresh.
S is the stack pointer on entry. $09CE is $FF both at H0 and
on entry in every row. The held path reads the new pad, suppresses
general DMA and returns into the old task. Its STZ at $00:812E
then clears that post. Do not dispatch $00:8108 again on these
inputs. The next logic advance belongs to the next input.

{holds(data)}

* On **155 and 161**, $4200 still inhibits NMI during CX4 work.
  The command loop crosses H0 at $7E:26E9 or $7E:26E5. Sampling
  precedes the reenabling write itself. RTL at $7E:26F4 accepts,
  returning to $03:8DF0 with byte A and indexes, DBR=$06, D=0,
  X=1 and A=$00B1. Automatic input polling is already complete.
* The other six interrupt sprite submission, with byte A, word
  indexes, D=0 and DBR=$06. On **237**, $03:8FCB runs from −42
  to +14. Its test at +6 is just sufficient. On **239**, the
  first instruction finishes at +8 with a test below threshold.
  The saved address is $03:8F67. Check the live registers and
  the [slot audit](p04-catfish-interrupts.md) before identifying
  the actor from X. At **249**, $03:8F20 returns to $03:8F70.
  The next PC need not be the next linear address.

### Six staging interruptions

The loader begins at $00:B1FC on 528. Entries at $B730 occur
on 528, 531 and 536. Exits at $B816 occur on 529, 534 and 538.
All six negative tests of $09CE follow a new post. The other 568
read zero. On 530, 535 and 539 the last descriptor is still $60,
but the interrupted PC is in the idle loop. Compare the
[conditional stack save](p04-catfish-heart.md#pass-the-post-between-stacks).
Here both rightmost columns exclude refresh and the cost of RTI.

{cpu.table(data)}

The [Gravity Well platform](../native-x3-gravity-deck/README.md)
still supports the player at $0D18+$2C bit 0 over 769–779, from
the same continuous run. Those visits precede window setup.

## Two channels in the capsule dialogue

The [dialogue controller](../native-code/x3/x3-pool-f527-2a.md)
uses a 32-byte record at $1858 (selector $2A). Center X=128 and
Y=80, with half-extents at +$1A and +$1B. D points to the record.
Offsets below are observed after executing the named input.
All bank $02 file addresses are $010000 plus the low 15 bits.

| Input | +01/+02 | Half-extents | Action |
|---:|---|---|---|
| 965 | 00/02 | 0,0 | Enter setup |
| 966 | 00/04 | 0,0 | Preserve 32 bytes from $0300 in $7F:BC00 |
| 967 | 01/00 | 0,0 | Enable both descriptors and build the first lists |
| 968–1055 | 01/00 | 1,1 through 88,48 | Increment until each extent reaches its own limit |
| 1056 | 01/02 | 88,48 | Comparison-only visit starts the message task, $0060=2 |
| 1224 | 01/02 | 88,48 | Task clears $0060 after the window's turn |
| 1225 | 01/04 | 88,48 | Select closing, no decrement yet |
| 1226–1273 | 01/04 | 87,47 through 40,0 | Decrement both and generate new lists |
| 1274 | 01/06 | 39,0 | Only one extent changes, queue free, disable both descriptors |
| 1275 | free | 39,0 | Restore $0300 and release the slot, stale extents remain |

```asm
; D=$1858. Installation at $02:FACD, file $017ACD.
FACD  PHB             ; preserve DBR=$06
FACE  REP #$30        ; word A and indexes
FAD0  LDX #$DAD8      ; $06:DAD8, file $035AD8
FAD3  LDY #$08D1
FAD6  LDA #$000D      ; count minus one
FAD9  MVN $06,$00     ; two seven-byte records, DBR becomes zero
FADC  SEP #$30
FADE  PLB
FADF  JSR $FBDD       ; build the staging lists at $0952
; $02:FC38 finishes the first list with byte X still counting bytes
FC38  STZ $0952,X
FC3B  INX             ; count the terminator
FC3C  REP #$21        ; word A and clear carry, keep byte X
FC3E  TXA
FC3F  ADC #$0902      ; address after the first active list
FC42  STA $08DB       ; channel 6 pointer for the next interrupt
FC45  SEP #$20
```

At $7E:2316 (ROM $08:8316, file $040316) the NMI publishes
$C0 to $420C. The block move at $7E:2326 then copies the previous
80-byte shadow from $0952 to $0902. The check compares every byte
of all 307 copies. Using the new shadow too soon changes
**{data["earlyTable"]}** comparisons. It would switch the second
pointer one visit early at 984 and 1257. On 1274 the interrupt
still uses both channels even though the controller clears the two
enable bytes later in that pass.

Both channels use direct mode zero. Channel 7 writes WH0 ($2126).
Channel 6 writes WH1 ($2127). For half-height h, form counts
80−h, 2h, 144−h, with a zero terminator. Split a count of 128 or
more after 127 lines. Outside the rectangle write $FF on the left
and zero on the right. Inside it use 128−width and 128+width.
Zero width makes the left byte $80 negative, so $02:FC11 substitutes
zero. At h=16 the final run is 127+1 and the right stream starts
at $090B. At h=17 the last count fits in 127 and it starts at $0909.

{window_rows(data)}

At 968 and 1274 the middle count is zero. Both streams stop
after 80 lines even though later counts are still present in memory.
This gives 81 halts including initialization. The other 305
displays each have 225. Total **68,787 halts and 2,271,812 CPU
clocks**. Setup occupies 24 bus clocks before alignment. Each
line requests eight plus eight per live channel plus eight per
channel transferring its data byte. Account for the CPU bus cycle
and both alignments before charging the halt.

## Timing test within JSR

The check selects every seventeenth instruction in the predicted
task at 968, adds fixed observation sites and removes duplicates.
A separate muted normal playback covers those 260 addresses on
968–972. All 9,403 visits agree on PC, clock, beam and registers.
For a slow absolute JSR the steps are 8,8,8,6,8,8. Moving the idle
step one place earlier preserves the 46-clock sum and all five
low-memory results. It changes **1,178 callback times**.

| Input | Visits | Wrong times | First affected PC | Error in clocks |
|---:|---:|---:|---|---:|
| 968 | 1,846 | 929 | $00:DD12 | −2 |
| 969 | 1,906 | 0 | | |
| 970 | 1,903 | 161 | $00:B8AC | −4 |
| 971 | 1,904 | 88 | $00:DB0C | −4 |
| 972 | 1,844 | 0 | | |

On 968 the error is already **+22** clocks at the player entry.
The five total HDMA costs alone cannot distinguish the two orders.

## What to compare in XSharp

The [managed control](../../../tools/parity/test_x3_catfish_window_managed.py)
uses the window controller and `X3CapsuleDialogueCanvas` at `999a448e`.
It begins with the font request at 965, supplies the text-task gate
from the preceding observation and performs one ordinary advance per
visit. The phase and both extents agree on **311 of 311** visits.
The test uses a blank local canvas and checks that every nonzero
pixel belongs to a single filled rectangle. It compares that rectangle
with the rows decoded from the two active streams, including both
horizontal edges. The glyphs and the underlying scene are absent.

* Rendering the returned mask immediately gives **136** differences.
  At 968 this draws X=127–129 and Y=79–80 while the active window
  is still empty. Retaining the preceding mask for display gives
  **zero** differences through removal. `X3CapsuleDialogueHUD.Advance`
  stores the current geometry. Check which simulation visit feeds
  `Render` before introducing a delay in the renderer.
* Giving the controller the new $0060 instead makes it select closing
  on 1224. This yields 51 state differences. Even with the previous
  mask there are then 48 different rectangles. The first is on 1226,
  X=41–215 and Y=33–126 instead of X=40–216 and Y=32–127.
  Keep the two sequencing decisions separate.

This comparison isolates the ordinary noncontinuation path with no
resource delay. It does not reconstruct the managed text task,
certify a one-frame visual bug on Windows or establish how other
games schedule a window.

## Verification and limits

[Public counts](p04-catfish-climb.json) include {data["callbacks"]:,}
CPU visits in the main trace, {data["transfers"]:,} general DMA
starts carrying {data["payload"]:,} bytes and {data["lowBytes"]:,}
low-WRAM byte comparisons including the origin. Two muted BizHawk
2.11 BSNESv115+ replays agree at {data["images"]} image checkpoints
and on all 16,171 port observations. The detail run overlaps the
main trace. Each recorded one Waterbox hash warning and two X11
BadMatch warnings. Timing agreement does not prove the game's
pixel composition, all memory or an unconstrained XSharp run.

Follow the [private prerequisites](p04-catfish-heart.md#evidence-and-reproduction)
for the climb. The detail command predicts the slice before
recording. Select fresh folders outside Git. For the optional .NET
check point `XSHARP_TEST_X3_WALL_MANAGED` at the trusted .NET 9
test output at `999a448e`.

```sh
for mode in normal paused-a
do
  python -B tools/parity/linux_x3_catfish_full.py --key AC --mode "$mode" \\
    --base "$XSHARP_TEST_X3_CATFISH_END" --movie "$CLIMB_MOVIE" \\
    --emulator "$BIZHAWK" --image "$XSHARP_TEST_ROM_X3" --firmware "$CX4"
done
python -B tools/parity/native_x3_catfish_climb.py --capture-detail \\
  --detail "$XSHARP_TEST_X3_CATFISH_DETAIL" --movie "$CLIMB_MOVIE" \\
  --emulator "$BIZHAWK" --image "$XSHARP_TEST_ROM_X3" --firmware "$CX4"
python -B tools/parity/native_x3_catfish_climb.py --write \\
  --pair "$XSHARP_TEST_X3_CATFISH_END" --reference-dir "$XSHARP_TEST_X3_CAPTURES" \\
  --detail "$XSHARP_TEST_X3_CATFISH_DETAIL"
python -B tools/parity/test_x3_catfish_climb.py
python -B tools/parity/test_x3_catfish_window_managed.py
```

With no arguments the generator checks both public reports offline.
"""


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    for name in ("pair", "reference-dir", "detail", "movie", "image", "firmware", "emulator"):
        parser.add_argument("--"+name, type=Path)
    parser.add_argument("--capture-detail", action="store_true")
    parser.add_argument("--write", action="store_true")
    args = parser.parse_args()
    recording = (args.movie, args.image, args.firmware, args.emulator)
    if args.capture_detail:
        require(args.detail and all(recording) and not (args.pair or args.reference_dir or args.write),
                "Need a new private detail directory and all emulator inputs")
        capture_detail(args.movie, args.detail, args.image, args.firmware, args.emulator, 2700)
        return
    require(not any(recording), "Use --capture-detail with the emulator inputs")
    if args.write or args.pair or args.reference_dir or args.detail:
        require(args.pair and args.reference_dir and args.detail, "All private roots are required")
        data = evidence(args.pair, args.reference_dir, args.detail)
    else:
        data = json.loads(DEST.with_suffix(".json").read_bytes())
    page = render(data)
    for suffix, text in ((".json", json.dumps(data, indent=2)+"\n"), (".md", page)):
        path = DEST.with_suffix(suffix)
        if args.write:
            path.write_text(text, encoding="utf-8", newline="\n")
        else:
            require(path.read_text(encoding="utf-8") == text, f"Stale {path.name}")
    print("Verified P04 Catfish climb, including both window channels and the JSR control.")


if __name__ == "__main__":
    main()
