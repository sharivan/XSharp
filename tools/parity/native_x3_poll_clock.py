"""Independent X3 USA page/command timing from an admitted task, before looking at any status reads."""
import argparse
from dataclasses import dataclass
from hashlib import sha256
import json
from pathlib import Path

import linux_field_interrupts as live
import native_x3_interrupts as frost
from linux_movie_audit import require

FIELD = 262
NTSC = FIELD * 1364
CPU_HZ = 21477272
CX4_HZ = 20000000
REFRESH = 40
USABLE = 1364 - REFRESH
STROBE = 36
RETRY = 78


@dataclass(frozen=True)
class Phase:
    display: int
    origin: int
    odd: bool

    def at(self, display):
        n = display-self.display
        return Phase(display, self.origin+n*NTSC-4*((n+int(self.odd))//2), (n+int(self.odd))%2 == 1)

    def clock(self, event):
        """Unwrap at V225. Observations start at VBlank and can span scanline zero."""
        distance = event["frame"] - self.display
        require(distance >= 0, "Event before the anchor")
        line = (event["v"] - 225) % FIELD
        previous_short = (distance + int(self.odd)) // 2
        odd = (distance + int(self.odd)) % 2 == 1
        previous_short += int(odd and line > 15)
        origin = self.origin + distance * NTSC + line * 1364 - 4 * previous_short
        return event["cycles"] - origin, odd

    def matches(self, event):
        h, odd = self.clock(event)
        short = event["v"] == 240 and odd
        if h % 2 or h < 0 or h >= 1364 - 4 * short:
            return False
        # Dots 323 and 327 occupy six master clocks on ordinary scanlines.
        dot = h // 4 if short else (h - 2 * (h > 1292) - 2 * (h > 1310)) // 4
        return event["h"] == dot


def phase(events):
    """Determine field parity and the half-dot from setup callbacks only."""
    first = events[0]
    require(first["pc"] == 0x7E2000 and first["v"] == 225 and first["h"] < 320,
            "Need an early VBlank anchor")
    early = events[:3]
    require([e["pc"] for e in early] == [0x7E2000, 0x9987, 0x9C54] and
            all(e["frame"] == first["frame"] for e in early), "Need the first three setup callbacks")
    choices = []
    for odd in (False, True):
        for half in (0, 2):
            candidate = Phase(first["frame"], first["cycles"] - first["h"] * 4 - half, odd)
            if all(candidate.matches(e) for e in early):
                choices.append(candidate)
    require(len(choices) == 1, "Inconclusive field phase")
    return choices[0]


def overrun(offset):
    """Distance to the end of the current CPU step at a synchronization boundary."""
    r = offset % RETRY
    return (-r) % 4 if r <= 72 else RETRY-r


def elapsed_ticks(start, end):
    """Synchronization advances until the signed device clock becomes nonnegative."""
    require(0 <= start <= end, "Inverted device window")
    return (-start*CX4_HZ)//CPU_HZ - (-end*CX4_HZ)//CPU_HZ


def retirement(h, ticks, *, origin=None):
    """Count whole scanlines to completion of a resident command after page selection."""
    require(90 <= h <= 166 and h % 2 == 0, "Unexpected phase after page selection")
    require(ticks > 0, "Missing device work")
    if origin is not None:
        require(isinstance(origin, int) and origin >= 0 and origin % 2 == 0, "Invalid absolute page line")
        start = origin + overrun(126-h)
    for lines in range(1, 32):
        debit = 1364 * lines + overrun(USABLE*lines-h) - overrun(126-h)
        available, remainder = divmod(debit * CX4_HZ, CPU_HZ)
        # Equality still leaves the core waiting. The optional absolute
        # line resolves the only fractional case that can change the result.
        if origin is not None:
            available = elapsed_ticks(start, start+debit)
            remainder = 0
        if available > ticks:
            return lines, debit
        require(not (available == ticks and remainder), "Undetermined CX4 divider phase")
    raise ValueError("Command outside the measured timing range")


def reads(distance):
    """First strobe at or after the visible completion, counting that read."""
    return 1 + max(0, (distance - STROBE + RETRY - 1) // RETRY)


def predict(v, h, odd, prefix, events, meters, lists, device):
    """No movie index, measured elapsed time or held-task flag enters the calculation."""
    require(225 <= v < FIELD and 0 <= h < 1364 and h % 2 == 0, "Expected an admitted task in VBlank")
    require(h < 530 or h >= 578, "Ambiguous refresh at task entry")
    to_page = prefix + events + meters + lists + 280 + 178
    phase = h - REFRESH * (h >= 578)
    # All compared tasks cross line zero and reach the command before
    # the next short-line opportunity. H here counts usable CPU time.
    phase += to_page + 4 * (odd and v <= 240)
    lines, page = divmod(phase, USABLE)
    require(262 <= v+lines < 262+240, "Unexpected command scanline")
    npage = reads(USABLE-page)
    trigger = page + 126 + (npage - 1)*RETRY - USABLE
    lines_busy, debit = retirement(trigger, device)
    ncommand = reads(lines_busy*USABLE-trigger)
    return dict(reads=[npage, ncommand], pageV=v+lines-FIELD, page=page,
                trigger=trigger, sync=lines_busy, debit=debit)


def dma_cost(vector, transfers):
    """The vector callback follows 94 clocks of entry. Forty-clock stalls preserve phase mod 8."""
    elapsed = 0
    before = 94
    for delay, halt, size in transfers:
        require(delay > before and halt in (6, 8) and 0 < size < 65536, "Unexpected DMA activation")
        before = delay
        gate = (vector - 94 + delay + elapsed) % 8
        active = (8-gate) + 16 + 8*size
        elapsed += active + halt - active % halt
    return elapsed


def beam(start, usable):
    """Location after usable CPU work counted from the beginning of V225."""
    require(0 <= usable < 32*USABLE, "Outside the modeled vertical blank")
    short = int(start.odd and usable >= 16*USABLE-4)
    line, h = divmod(usable + 4*short, USABLE)
    origin = start.origin + line*1364 - 4*short
    h += REFRESH * (h >= 538 - (origin % 8))
    return line+225, h, origin+h


def wait(start):
    """From $00:8103 until a native-mode NMI is sampled before the last CPU cycle."""
    require(start < 6, "An earlier scheduler instruction could have taken the edge")
    # An empty wait alternates a 32-clock LDA with a 22-clock taken BEQ.
    start += 54 * max(0, (6-start)//54-1)
    for _ in range(3):
        if start+24 >= 6:
            return 0x8106, start+32
        if start+48 >= 6:
            return 0x8103, start+54
        start += 54
    raise ValueError("Missed scheduler edge")


def acceptance(rtl):
    """Offsets exclude refresh. Reject an edge in an unmodeled portion of the common return."""
    if rtl+44-8 >= 6:
        require(rtl < 15*USABLE, "Mask outlasted VBlank")
        return 0x038DF0, rtl+44
    if rtl+1220-8 >= 6:
        require(rtl+1182-6 < 6, "Earlier command consumer or yield edge")
        return 0x817F, rtl+1220
    if rtl+2532-8 >= 6:
        require(rtl+2500-6 < 6, "Earlier task-scan edge")
        return 0x8131, rtl+2532
    return wait(rtl+2532+184)


def held(start, when):
    """Inhibited transfer path for ordinary valid pads, $09D1 = $1F63 = 0."""
    # First 256-clock divider tick at or after H130, then 33 half-periods.
    ready = ((start.origin+130+255)//256)*256 + 33*128
    check = when+94+536+616+212+26
    retries = 0
    while beam(start, check)[2] < ready:
        check += 66
        retries += 1
    require(retries <= 64, "Unexpected auto-read stall")
    return check-when + (60-26) + (138+302+302+42) + 172 + 52, retries


def forecast(start, vector, work, transfers):
    """Predict through the next accepted work item, including a possible intervening lost post."""
    require(94 <= vector-start.origin < 220, "Expected an early vector callback")
    require(len(transfers) == work["transfers"] and sum(x[2] for x in transfers) == work["payload"],
            "Transfer schedule disagrees with CPU work")
    dma = dma_cost(vector, transfers)
    entry = vector-start.origin - 94 + work["handler"] + dma + work["resume"]
    v, h, main = beam(start, entry)
    cpu = [work[k] for k in frost.COSTS]
    cmd = predict(v, h, start.odd, *cpu, work["device"])
    body = sum(cpu)+584+RETRY*(sum(cmd["reads"])-2)+142
    capacity = FIELD*USABLE-4*int(start.odd)
    rtl = entry + body - capacity
    target = start.at(start.display+1)
    pc, accepted = acceptance(rtl)
    following = beam(target, accepted+94)[2]
    result = dict(dma=dma, v=v, h=h, main=main, rtl=rtl, pc=pc, accepted=accepted,
                  vector=following, reads=cmd["reads"], sync=cmd["sync"], debit=cmd["debit"])
    if pc in (0x038DF0, 0x817F):
        cost, retries = held(target, accepted)
        ready = rtl+2532+184+cost - (FIELD*USABLE - 4*int(target.odd))
        resumed, tick = wait(ready)
        result.update(busy=retries, blocked=cost, resume=beam(target, accepted+cost)[2],
                      recoveryPc=resumed, recovery=beam(target.at(target.display+1), tick+94)[2])
    return result


# The two middle spans are separate because their intervening command was
# interrupted while the sprite list was still being assembled.
SPANS = ((719, 735), (785, 786), (789, 789), (825, 830), (2908, 2913), (4009, 4014))
COLUMNS = ("cycles", "stacked", "post")
SOURCE = live.DEST / "p02-frost-interrupt.json"
DEST = live.DEST / "p02-frost-clock"


def reference():
    data = json.loads(SOURCE.read_bytes())
    return data, frost.validate_receipt(data)


def compare_step(start, vector, work, transfers, measured, actual):
    """These checks take place after both the busy and interrupt predictions."""
    result = forecast(start, vector, work, transfers)
    require(result["reads"] == measured["reads"], "Incorrect poll counts")
    require(result["dma"] - work["payload"]*8 == measured["residual"], "Incorrect DMA overhead")
    require(result["main"] == vector + measured["lead"], "Incorrect task clock")
    frame, line, h = measured["enter"]
    require(result["v"] == line and start.matches(dict(frame=frame, v=line, h=h, cycles=result["main"])),
            "Incorrect entry beam")
    if actual is not None:
        post = int("busy" in result)*255
        require([result["vector"], result["pc"], post] == actual, f"Incorrect next NMI at {frame+1}")
    return result


def compute(receipt):
    source, work = reference()
    require(receipt["schema"] == 1 and receipt["calibration"] == source["evidence"]["callbacks"],
            "Unexpected callback count")
    origin = phase(receipt["anchors"])
    require(receipt["vectors"][str(origin.display)][0] == receipt["anchors"][0]["cycles"],
            "Calibration and initial vector disagree")
    measured = {row["sample"]: row for row in source["paths"]}
    outputs = {}
    require(set(receipt["vectors"]) == {str(i) for i in live.selected("P02")}, "Missing vector")
    require(set(receipt["returns"]) == {str(i) for i, pc in frost.HOLDS.items()
            if pc in (0x817F, 0x038DF0)}, "Unexpected return set")
    for i, (instant, saved, post) in receipt["vectors"].items():
        expected = frost.HOLDS.get(int(i))
        require(instant > origin.at(int(i)).origin and post == (255 if expected else 0) and
                (saved == expected if expected else saved in (0x8103, 0x8106, 0x8131)), "Invalid waiting task")
    require(set(receipt["transfers"]) == {str(i) for i in work}, "Missing DMA row")
    for begin, last in SPANS:
        vector, pc, post = receipt["vectors"][str(begin)]
        require(not post, "Task cannot enter while posted")
        i = begin
        while i <= last:
            row = work[i]
            require(pc == row["pc"], "Unexpected entry PC")
            transfers = receipt["transfers"][str(i)]
            following = receipt["vectors"].get(str(i+1))
            result = compare_step(origin.at(i), vector, row, transfers, measured[i], following)
            outputs[i] = result
            if "busy" in result:
                require(result["resume"] == receipt["returns"][str(i+1)], "Incorrect blocked RTI clock")
                pc, vector = result["recoveryPc"], result["recovery"]
                i += 2
                require(receipt["vectors"][str(i)] == [vector, pc, 0], "Wrong post recovery")
            else:
                pc, vector = result["pc"], result["vector"]
                i += 1
    require(list(outputs) == list(work) and sum(str(i+1) in receipt["vectors"] for i in outputs) == 34,
            "Unverified work interval")
    return outputs


def replay(image, memory, receipt):
    """Execute the reviewed image with the clock choosing each next return."""
    from native_x3_frost_post import FrostPost, POLL
    source, work = reference()
    origin = phase(receipt["anchors"])
    require(sha256(memory).hexdigest().upper() == source["scene"].upper(), "Wrong source data")
    inputs = ((0x4100,), (0x4180,), (0x4180,), (0x4100, 0x4100, 0x4180),
              (0x0280,), (0x0180, 0x0180, 0x0180, 0x0100))

    def snapshot(j):
        return memory[j*8192:(j+1)*8192]

    def match(j):
        require(probe.low() == snapshot(j), f"Different low WRAM at observation {j}")
        verified.append(j)

    def pad(j):
        return buttons[min(j-begin, len(buttons)-1)]

    verified = []
    transfers = {}
    for (begin, last), buttons in zip(SPANS, inputs, strict=True):
        probe = FrostPost(image, snapshot(begin-1))
        vector, pc, post = receipt["vectors"][str(begin)]
        require(not post, "Unexpected initial admission")
        i = begin
        while i <= last:
            observed = probe.normal(pad(i), pc)
            row = work[i]
            require(pc == row["pc"] and all(getattr(observed, key) == row[key] for key in
                    ("handler", "resume", *frost.COSTS, "payload", "submissions", "components", "device")),
                    f"CPU paths disagree at {i}")
            requests = [list(t) for t in observed.transfers]
            transfers[str(i)] = requests
            effect = forecast(origin.at(i), vector, row, requests)
            pc, vector = effect["pc"], effect["vector"]
            if pc in (0x817F, 0x8131):
                probe.run(POLL, stop=(0x817F,))
                require(probe.trace.elapsed == 1362, "Different path to the saved task")
                match(i)
            if "busy" in effect:
                if pc == 0x038DF0:
                    match(i)
                require(probe.byte(0x9D1) == probe.byte(0x1F63) == 0, "Different blocked handler")
                probe.finish(pc, pad(i+1))
                match(i+1)
                pc, vector = effect["recoveryPc"], effect["recovery"]
                i += 2
            elif pc == 0x8131:
                probe.run(0x817F, stop=(pc,))
                require(probe.trace.elapsed == 1312, "Different end of task scan")
                i += 1
            else:
                probe.finish()
                clocks = probe.trace.start
                require([clocks[k] for k in (0x7E26F4, 0x038DF0, 0x817F, 0x812E, 0x8131)] ==
                        [142, 186, 1362, 2642, 2674] and probe.trace.elapsed == 2858,
                        f"Different CPU return path at {i}")
                match(i)
                i += 1
    require(len(set(verified)) == 39, "Incomplete CPU comparison")
    return transfers


def evidence(rows, memory, image):
    clock = phase(rows)
    require(all(clock.matches(e) for e in rows), "Counter and displayed beam disagree")
    receipt = dict(schema=1, calibration=len(rows),
                   anchors=[{k: e[k] for k in ("frame", "pc", "v", "h", "cycles")} for e in rows[:3]],
                   vectors={str(e["frame"]): [e[k] for k in COLUMNS] for e in rows if e["pc"] == 0x7E2000},
                   returns={str(i): live.single(rows, i, pc)["cycles"] for i, pc in frost.HOLDS.items()
                            if pc in (0x817F, 0x038DF0)})
    receipt["transfers"] = replay(image, memory, receipt)
    compute(receipt)
    return receipt

def render(data):
    outputs = compute(data)
    origin = phase(data["anchors"])
    n = sum(map(len, data["transfers"].values()))
    count = sum(t[2] for group in data["transfers"].values() for t in group)
    work = frost.work()
    lines = []
    for i in (722, 733, 789, 827, 828, 2910, 4011):
        result = outputs[i]
        pc = result["pc"]
        a, b = result["reads"]
        lines.append(f"| {i} | {result['dma']:,} | {result['v']} / {result['h']} | {work[i]['device']:,} "
                     f"| {a} / {b} | {result['rtl']:+,} | ${pc >> 16:02X}:{pc & 65535:04X} "
                     f"| {result['accepted']:,} |")
    holds = []
    for i, row in outputs.items():
        if "busy" in row:
            holds.append(f"| {i+1} | {row['busy']} | {row['blocked']:,} | ${row['recoveryPc']:06X} "
                         f"| {row['recovery']:,} |")
    return f"""# P02 · Predicting the Frost Shield post on X3 USA

The clock predicts the **734 hold** starting with the earlier state at
718 and the first NMI at 719. It carries the scheduler through 735.
The [earlier comparison](p02-frost-interrupt.md) supplied the observed
CX4 read counts. This check computes them from CPU work, device cycles
and the phase of the machine. The next PC and interrupt time are outputs.

| Check | Result |
| --- | ---: |
| CPU transfers and payload, in bytes | {n} / {count:,} |
| Predicted admissions at $00:9987 and pairs of busy loops | {len(outputs)} / {len(outputs)} |
| Next NMI callback time, saved PC and $09CE | 34 / 34 available |
| Held returns through RTI and the following vector | {len(holds)} / {len(holds)} |
| Consecutive low-WRAM observations, all 8,192 bytes | 39 / 39 |

The predictions use six starting observations immediately before the
spans 719–735, 785–786, 789–790, 825–830, 2908–2913 and 4009–4014.
Each supplies the previous low WRAM, first interrupt time and saved
scheduler PC. Input words are controls for each span. For all later
calls in a span the clock selects the next PC and time. The new CPU
state carries the pad history, counters, owner records and stack.
The ordinary task ending on 830 has no following callback in this window.
The list interruption on 787–788 still separates two spans. The
[earlier CPU probe](../native-x3-frost-post/README.md) checks that case
by supplying the interruption explicitly.

## Values for the Windows comparison

All times in this table use master clocks, except for the device column.
H is the **horizontal master clock**, whereas the callback table uses
dots. RTL is the offset of $7E:26F4 relative to the next V225 H0 with
refresh time removed. The last column gives the interrupt acceptance
offset on the same scale, before the 94-clock vector path.

| Task | DMA | Entry V / H | CX4 cycles | Page / command reads | RTL | Saved PC | Accepted |
| ---: | ---: | --- | ---: | --- | ---: | --- | ---: |
{chr(10).join(lines)}

The scheduler sees the two early holds while leaving the masked
command and the two late holds immediately after storing the task stack
pointer. At 827 the final clear completes at H16 on the next V225. The
NMI accepts the next post at $00:8131. A shared assumption that every
saved task incurs an extra display would break that control.

## From VBlank to the command

1. The first three callbacks on 719 are $7E:2000, $00:9987 and $00:9C54.
   Each reported dot admits two possible CPU phases. Trying both field
   parities and both starting half-dots leaves V225 H0 at counter
   {origin.origin:,} on an odd field. The four-clock reduction on
   scanline 240 disambiguates the crossing. The same origin predicts
   the beam registers at all {data['calibration']:,} paired callbacks.
   The first three serve as calibration.
2. The [CPU probe](../../../tools/parity/native_x3_frost_post.py)
   records each transfer after the opcode fetch following STA $420B.
   The [receipt](p02-frost-clock.json) records triples of intrinsic
   clocks from interrupt acceptance, halted CPU cycle length and byte
   count. For one enabled channel add 8 minus the activation phase
   modulo eight, 16 setup clocks, eight per byte and the time to the
   **next** halted-cycle boundary. The phase includes previous DMA.
   Forty-clock DRAM stalls preserve the phase modulo eight.
3. The [task costs](../native-x3-frost-post/work.csv) give the CPU work
   through the list end. The two further intervals of 280 and 178 reach
   the first status read. Both pages are assumed resident. A status
   strobe occurs 36 clocks after the long LDA starts. A busy iteration
   repeats every 78 intrinsic clocks. The ready read counts once.
4. The BSNESv115+ model synchronizes the device at line boundaries.
   Use 1,324 usable CPU clocks per ordinary line and 1,364 for the
   20 MHz device against a 21,477,272 Hz master. Debit the full CPU
   step crossing the line. There are eighteen four-clock steps and
   a final six-clock idle in the polling loop. If the divider phase
   could change completion, the verifier stops.

At 828 the command begins at H158. A simple six-line calculation
would allow 8,184 master clocks for 7,620 device cycles. Correcting
both step crossings leaves 8,182, at most 7,620 device ticks.
The core still needs the next synchronization. The predicted count
is 118 reads. Removing the step correction would give 101.

## From the command to the following task

The successful poll takes 142 intrinsic clocks through re-enabling NMI.
The common path from the RTL at $7E:26F4 to $03:8DF0 takes 44. It reaches
$00:817F after 1,220, $00:812E after 2,500 and $00:8131 after 2,532.
After another 184 clocks, the empty scheduler wait alternates the 32-clock
load and the 22-clock taken branch. The model samples the V225 H6 edge
before the final cycle. It rejects a possible interruption in an
unexamined part of the return path.

A blocked handler uses the inhibited display route. The CPU polls $4212
until the first 256-clock divider tick at or after H130 plus 33 half
periods of 128 clocks. Each busy iteration adds 66. The following
values include native vectoring and RTI, excluding DRAM refresh.

| Held display | $4212 retries | Handler clocks | Next saved PC | Next $7E:2000 counter |
| ---: | ---: | ---: | --- | ---: |
{chr(10).join(holds)}

## Reproducing the check

Run `python3 -B tools/parity/native_x3_poll_clock.py` to recompute the
predictions using only published measurements and CPU transfer metadata.
The same command with `--private DIR --wram FILE` checks the original
pair of [Linux captures](p02-frost-interrupt.md#reproduction-and-limits)
and re-executes the CPU work. Only that mode accepts `--write`.

This tests the timing assumptions of the Windows
[device clock](https://github.com/sharivan/XSharp/blob/999a448e642383ac27becbd99b747a622864db12/XSharpShared/Engine/Parity/Cx4DeviceTiming.cs)
and [task return](https://github.com/sharivan/XSharp/blob/999a448e642383ac27becbd99b747a622864db12/XSharpShared/Engine/Parity/X3TaskReturnClock.cs)
against original observations. Windows still needs to reach the same
initial phases and state through its own execution. Cache misses, HDMA,
other return paths and continuous execution from the first input have
not been established.
"""


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--private", type=Path)
    parser.add_argument("--wram", type=Path)
    parser.add_argument("--write", action="store_true")
    args = parser.parse_args()
    receipt, report = (DEST.with_suffix(ext) for ext in (".json", ".md"))
    if args.private is None:
        require(not args.write and args.wram is None, "Supply both private captures to rewrite evidence")
        data = json.loads(receipt.read_bytes())
    else:
        require(args.wram is not None, "Supply the independent low-WRAM trace")
        normal, paused = (args.private/mode for mode in live.MODES)
        rows, proof = live.paired("P02", normal, paused, args.wram)
        source, _ = reference()
        memory = args.wram.read_bytes()
        require(frost.summary(rows, proof, memory) == source, "Different paired observations")
        data = evidence(rows, memory, (normal/"source.sfc").read_bytes())
    for path, value in ((receipt, json.dumps(data, indent=2)+"\n"), (report, render(data))):
        if args.write:
            path.write_text(value, encoding="utf-8", newline="\n")
        require(path.read_text(encoding="utf-8") == value, f"Stale {path.name}")
    print("Checked 35 device predictions, 34 following vectors and four recoveries.")


if __name__ == "__main__":
    main()
