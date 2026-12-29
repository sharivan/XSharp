"""Join X3 CPU work to explicit Linux callbacks. Times are SNES master clocks."""
import csv
from hashlib import sha256

from linux_field_interrupts import DEST, at, audit, elapsed, reference, require, selected, single

WORK = DEST.parent / "native-x3-frost-post/work.csv"
VECTOR, MAIN, ACK = 0x7E2000, 0x9987, 0x812E
INIT, FINISH, RETURN = 0x7E26D8, 0x7E26E5, 0x7E26F4
POINTS = (MAIN, 0x9C54, 0xDD59, 0x038DAE, 0x038DEC, 0x7E26C8, INIT, FINISH, RETURN)
COSTS = ("prefix", "events", "meters", "lists")
HOLDS = {734: 0x038DF0, 784: 0x038FA7, 788: 0x038FDF, 790: 0x038DF0,
         2911: 0x00817F, 4012: 0x00817F}


def work():
    with WORK.open(encoding="utf-8", newline="") as source:
        lines = list(csv.DictReader(source))
    indexed = {int(r["sample"]): {k: int(x, 16 if k == "pc" else 10) for k, x in r.items()} for r in lines}
    require(len(indexed) == len(lines) == 35, "Missing or duplicate CPU comparison")
    return indexed


def work_digest():
    return sha256(WORK.read_text(encoding="utf-8").encode("utf-8")).hexdigest()


def refresh(a, b):
    """Use beam position, independent of modeled instruction costs. At most one wrap."""
    require(elapsed(a, b) < 262 * 1364, "More than one field between endpoints")
    require(all(e["h"] < 133 or e["h"] > 145 for e in (a, b)), "Ambiguous DRAM refresh")
    result = (b["v"]-a["v"]) % 262 + int(b["h"] > 145) - int(a["h"] > 145)
    require(result >= 0, "Negative refresh count")
    return result


def position(e):
    return [e["frame"], e["v"], e["h"]]


def segment(block, following, cpu):
    """Associate polls with this command, even when they cross emu.framecount()."""
    frame = cpu["sample"]
    nmi = single(block, frame, VECTOR)
    begin = single(block, frame, MAIN)
    require(nmi["stacked"] == cpu["pc"] and nmi["post"] == 0, "Different entry to task zero")
    span = block[block.index(begin):] + following
    end = next((i for i, e in enumerate(span) if e["pc"] == RETURN), None)
    require(end is not None, "Missing command return")
    span = span[:end+1]
    ordered, polls = [], {INIT: [], FINISH: []}
    for event in span:
        pc = event["pc"]
        if pc in polls:
            polls[pc].append(event)
            if len(polls[pc]) > 1:
                require(ordered[-1]["pc"] == pc, "Interleaved CX4 polling loops")
                continue
        ordered.append(event)
    require(tuple(e["pc"] for e in ordered) == POINTS, "Different command or interrupt path")
    require(all(e["post"] == 255 and e["meters"] == 0 for e in ordered), "Unexpected post or meter")
    require(all(e["p"] & 0x30 == (0x20 if e["pc"] == 0x038DAE else 0x30) for e in span),
            "Unexpected accumulator or index width")
    # The successful read is already included in the ready-device CPU path.
    counts = [len(polls[k]) for k in (INIT, FINISH)]
    costs = [cpu[k] for k in COSTS] + [280, 178, 126+78*(counts[0]-1), 142+78*(counts[1]-1)]
    stalls, times = [], []
    for a, b, cost in zip(ordered, ordered[1:], costs):
        stalls.append(refresh(a, b))
        times.append(elapsed(a, b))
        require(times[-1] == cost+40*stalls[-1], f"Clock residual on {frame} at {a['pc']:06X}")
    for group in polls.values():
        require(all(elapsed(a, b) in (78, 118) for a, b in zip(group, group[1:])),
                "Different busy-poll cadence")
    require(ordered[2]["a6"] == ordered[4]["a6"], "Tile requests changed during meter/list work")
    # The handler column counts the 62-clock vector entry and 32-clock JML.
    # They precede the first callback. The residual is observed, not attributed.
    lead = elapsed(nmi, begin)
    pauses = refresh(nmi, begin)
    remain = lead + 94 - cpu["handler"] - cpu["resume"] - 8*cpu["payload"] - 40*pauses
    require(0 <= remain <= 40*cpu["transfers"], "Review NMI overhead and DMA model")
    return dict(sample=frame, enter=position(begin), first=position(ordered[-2]), end=position(ordered[-1]),
                lead=lead, leadRefresh=pauses, residual=remain, reads=counts,
                spill=[sum(e["frame"] != frame for e in group) for group in polls.values()],
                elapsed=times, refresh=stalls)


def measurements(rows, memory):
    blocks = {i: [] for i in selected("P02")}
    for event in rows:
        blocks[event["frame"]].append(event)
    boundaries = []
    for i, block in blocks.items():
        nmi = single(block, i, VECTOR)
        held = i in HOLDS
        require(nmi["post"] == 255*held and len(at(block, i, MAIN)) == int(not held),
                f"Post and fresh task disagree at {i}")
        # Task and logic counters are sampled before the current NMI body.
        prior = memory[(i-1)*8192:i*8192]
        current = memory[i*8192:(i+1)*8192]
        for name, index in (("passes", 0x9CB), ("logic", 0x9CC), ("nmi", 0x9CF)):
            require(nmi[name] == prior[index] and
                    current[index] == (prior[index]+int(name == "nmi" or not held)) % 256,
                    f"Different {name} at {i}")
        require(nmi["db"] == 6 and nmi["d"] == 0, "Unexpected bank or direct page")
        if not held and i != 828:
            require(nmi["stacked"] in (0x8103, 0x8106), "Different scheduler wait")
            continue
        pc = HOLDS.get(i, 0x8131)
        require(nmi["stacked"] == pc, f"Different saved PC at {i}")
        if held:
            ack = single(block, i, ACK)
            require(ack["post"] == 255 and elapsed(nmi, ack) > 0 and current[0x9CE] == 0,
                    "No late acknowledgement")
            require(single(blocks[i+1], i+1, VECTOR)["post"] == 0, "No recovery after the hold")
            if pc in (0x038DF0, 0x817F):
                continuation = single(block, i, pc)
                require(continuation["sp"] == nmi["sp"]+4 and continuation["p"] == nmi["status"]
                        and nmi["cycles"] < continuation["cycles"] < ack["cycles"],
                        "Invalid interrupt return")
            if pc == 0x038DF0:
                require(elapsed(single(block, i, RETURN), nmi) == 138, "Different RTL to vector path")
            if i == 788:
                require(nmi["x"] == 0x10D8 and not at(blocks[i-1], i-1, 0x038DEC)
                        and len(at(block, i, 0x038DEC)) == 1, "Different list owner")
        else:
            require(elapsed(single(blocks[i-1], i-1, ACK), nmi) == 126,
                    "Different timing across the acknowledgement")
        boundaries.append(dict(sample=i, saved=pc, post=nmi["post"], v=nmi["v"], h=nmi["h"],
                               sp=nmi["sp"], p=nmi["status"], x=nmi["x"], task=nmi["task"],
                               wait=nmi["wait"], descriptors=nmi["a4"], tiles=nmi["a6"]))
    paths = [segment(blocks[i], blocks.get(i+1, []), row) for i, row in work().items()]
    return boundaries, paths


def summary(rows, proof, memory):
    boundaries, paths = measurements(rows, memory)
    return dict(schema=1, case="P02", rom=audit.REVISIONS["X3"], movie=reference("P02")["movie_sha256"],
                scene=reference("P02")["scene_sha256"], cpu=work_digest(),
                evidence=proof, boundaries=boundaries, paths=paths)


def validate_receipt(data):
    entries = work()
    ref = reference("P02")
    require(data["case"] == "P02" and data["schema"] == 1 and data["rom"] == audit.REVISIONS["X3"]
            and data["movie"] == ref["movie_sha256"] and data["scene"] == ref["scene_sha256"]
            and data["cpu"] == work_digest(), "Unrecognized P02 inputs")
    proof = data["evidence"]
    require((proof["samples"], proof["images"], proof["callbacks"]) == (4016, len(selected("P02")), 6271)
            and proof["domains"] == ["WRAM", "VRAM", "CGRAM", "OAM", "APURAM"], "Invalid playback coverage")
    require([row["sample"] for row in data["paths"]] == list(entries), "Missing work span")
    require([row["sample"] for row in data["boundaries"]] == sorted([*HOLDS, 828]), "Missing boundary")
    for row in data["boundaries"]:
        i = row["sample"]
        require(row["post"] == 255*int(i in HOLDS) and row["saved"] == HOLDS.get(i, 0x8131),
                "Invalid saved address or post")
    for row in data["paths"]:
        i, calls = row["sample"], row["reads"]
        cpu = entries[i]
        require(row["lead"] == (cpu["handler"] - 94 + cpu["resume"] + 8*cpu["payload"]
                + 40*row["leadRefresh"] + row["residual"]), "Invalid lead duration")
        require(len(calls) == len(row["spill"]) == 2 and
                all(0 <= b <= a and a for a, b in zip(calls, row["spill"])), "Impossible poll count")
        net = [cpu[k] for k in COSTS] + [280, 178, 126+78*(calls[0]-1), 142+78*(calls[1]-1)]
        require(len(row["refresh"]) == 8 and all(0 <= n < 262 for n in row["refresh"])
                and [a+40*b for a, b in zip(net, row["refresh"])] == row["elapsed"], "Invalid clock split")
        require(row["enter"][0] == i and row["first"][0] == i+int(calls[1] == row["spill"][1])
                and row["end"][0] == i+int(bool(row["spill"][1])), "Wrong display attribution")
    return entries


def render(data):
    entries = validate_receipt(data)
    proof = data["evidence"]
    paths = {r["sample"]: r for r in data["paths"]}
    receipts = []
    for b in data["boundaries"]:
        pc = b["saved"]
        receipts.append(f"| {b['sample']} | ${pc >> 16:02X}:{pc & 65535:04X} | {b['v']} / {b['h']} "
                        f"| ${b['sp']:04X} | ${b['p']:02X} | ${b['x']:04X} | ${b['post']:02X} "
                        f"| {b['task']} / {b['wait']} | {b['descriptors']} / {b['tiles']} |")
    calls = []
    def pair(values):
        return " / ".join(str(x) for x in values)

    for i in (722, 733, 789, 827, 2910, 4011):
        r = paths[i]
        cpu = entries[i]
        calls.append(f"| {i} | {r['lead']:,} | {cpu['payload']:,} | {r['residual']} | {pair(r['reads'])} "
                     f"| {pair(r['spill'])} | {sum(r['elapsed'][:-1]):,} | {sum(r['elapsed']):,} | "
                     f"{pair(r['end'])} |")
    path = paths[733]
    parts = []
    names = ("Task to event scan", "Event scan", "Meters", "Sprite lists", "To CX4 entry",
             "Setup", "First loop to second", "Second loop to RTL")
    for a, b, label, wall, pauses in zip(POINTS, POINTS[1:], names, path["elapsed"], path["refresh"]):
        parts.append(f"| {label} | ${a:06X} → ${b:06X} | {wall-40*pauses:,} | {pauses} | {wall:,} |")
    return f"""# P02 · X3 Frost Shield and the first delayed task

The original interrupts **at the return to $03:8DF0** on display 734.
The CPU has completed command zero and has yet to acknowledge the task.
The next fresh call to $00:9987 is at 735. Two Linux replays establish
the interrupt position independently of the [task model](../native-x3-frost-post/README.md).
They also distinguish two later holds at $00:817F from the advance at
$00:8131. This resolves the source side of the [Windows question](https://github.com/sharivan/XSharp/blob/999a448e642383ac27becbd99b747a622864db12/docs/parity/x3-frost-shield-boundary.md).

## Reading the interrupt frame

The callback at $7E:2000 runs after the vector jump. In native mode the
stack at S+1 holds the interrupted P, followed at S+2 by the little-endian
PC and program bank. M and X are bits 5 and 4 of that saved P.
DBR is $06 and D is zero here. The beam columns are the register values
V and H reported by BSNESv115+, in scanlines and dots. Durations below
are differences of the master-clock counter. The final columns show
$09CE, bytes $30 and $31, then the descriptor and tile cursors $A4 and
$A6. See the [numerical receipt](p02-frost-interrupt.json).

| Display | Saved bank and PC | V / H | S after stacking | P | X | Post | Task / wait | Cursors |
| ---: | --- | --- | --- | --- | --- | --- | --- | --- |
{chr(10).join(receipts)}

All six entries with $FF increment $09CF while $09CB and $09CC hold.
No second $00:9987 starts there. The late visit to $00:812E consumes
the old post. Each following display accepts a new task.

* At 734 and 790, $7E:26F4 precedes the vector callback by **138 clocks**.
  The interrupted return to $03:8DF0 resumes with the recorded flags
  and S restored, followed by $00:817F and $00:812E.
* At 784 the observation window starts inside the list. At 788, X is
  $10D8 and the interrupt splits the list begun at 787. Its end at
  $03:8DEC follows the interrupt. The list cases are excluded from the
  uninterrupted timing comparisons below.
* At 2911 and 4012 the list and command have already returned. Task
  $02 and wait $01 by themselves also occur at 828. Only at 828 has
  the clear already executed. The prior callback at $00:812E precedes
  the vector by 126 clocks, with $09CE now zero.

## The path to the first hold

At 733 the NMI saves $00:8103 at V225 H30. The callback at $00:9987
comes 12,782 clocks later at V234 H157. The elapsed time includes
7,538 − 94 clocks of handler work, 562 to resume, 4,352 for 544 DMA
bytes, ten DRAM refreshes of 40 and 24 clocks of residual overhead.
The 94 clocks for native vector entry and JML precede the first callback.

| Interval | Start → next callback | Excluding refresh | Refresh count | Elapsed |
| --- | --- | ---: | ---: | ---: |
{chr(10).join(parts)}

Starting at $00:9987, the first read at $7E:26E5 takes **335,022**
clocks to reach. Its ready-device counterpart takes 324,832. The
difference is 245 refreshes and five additional reads at $7E:26D8.
Of the 135 reads at $7E:26E5, 118 occur at 733 and 17 at 734. The
command reaches $7E:26F4 at V226 H28, with the NMI already pending.

The earlier controlled corridor used word $0202 at $1F22. The measured
$0000 sends both meters through their longer paths. Their added 13,076
clocks and the 8,464 additional clocks before the event scan account
for the 21,540-clock increase over that control with both devices ready.
[CPU controls and actor costs](../native-x3-frost-post/README.md) separate
the two changes. The 1,920 DMA bytes on the next admitted task at 735
belong to its own handler.

## Address map for the debugger

File offsets use the headerless USA image. The two relocated blocks
come from different banks. See the [command loop](../native-code/x3/x3-service-7e26a0.md),
[list caller](../native-code/x3/x3-shared-00dd55.md) and
[scheduler](../native-code/x3/x3-boot-scheduler.md) for complete instructions.

| File | ROM → execution | Operation and observed widths |
| --- | --- | --- |
| $040000 | $08:8000 → $7E:2000 | Native NMI body. Read interrupted widths from the saved P. |
| $018DEC | $03:8DEC | JSL $7E26A0 requests command zero with byte indexes X=1 and Y=0. |
| $0057A8, $0057B5 | $00:D7A8, $00:D7B5 → $7E:26D8, $7E:26E5 | LDA $007F5E, mask bit 6 and branch while set. M8 and X8. |
| $0057C4 | $00:D7C4 → $7E:26F4 | RTL leaves the return address $03:8DF0. |
| $018DF0 | $03:8DF0 | JSL $04DA7E processes the next records. M8 and X8. |
| $00017F | $00:817F | SEP #$30 enters with M16 and X8 at the two late holds. |
| $00012E | $00:812E | STZ $09CE clears the byte. The next instruction at $00:8131 reads task status. |

## Wider check

Reads count callbacks at $7E:26D8 and $7E:26E5, including the successful
one in each loop. Spill gives the number in the following display.
Lead is the first vector callback to $00:9987. Residual retains the
unassigned lead time after the handler, resume, payload and refreshes.
First poll and RTL measure from $00:9987 to $7E:26E5 and $7E:26F4.

| Task | Lead | DMA bytes | Residual | Reads | Spill | First poll | RTL | RTL display / V / H |
| ---: | ---: | ---: | ---: | --- | --- | ---: | ---: | --- |
{chr(10).join(calls)}

Across all 35 rows of [CPU work](../native-x3-frost-post/work.csv),
each of the eight intervals agrees exactly after counting refreshes
from the beam endpoints and charging 78 clocks per additional read.
A repeated read takes either 78 or 118 clocks. These are **observed**
read counts. A [separate forecast](p02-frost-clock.md) now predicts
both loops and the next interrupt from the incoming CPU phase.
The full scene still needs to reach those conditions from input zero.

The [HP transactions](../native-x3-frost-items/README.md) are a separate
case. At 765 two countdown visits remain before the award. Action $18
stops charge progress while item and blink work continue.

## Reproduction and limits

Normal playback and individual advances used the same read-only movie,
USA revision, CX4 firmware and muted BizHawk 2.11 under separate Xvfb
displays. Both match all {proof['samples']:,} low-WRAM samples through
4015 against the registered independent trace. All {proof['callbacks']:,}
callbacks match, as do the encoded screenshots, decoded pixels and
WRAM, VRAM, CGRAM, OAM and APURAM hashes on {proof['images']} displays
(719–736, 784–791, 824–830, 2907–2914 and 4008–4015). The receipt records
the emulator and module digests and the Waterbox memory-block and X11
BadMatch warnings per process. An earlier incomplete trial was excluded.

Run `python3 -B tools/parity/linux_field_interrupts.py --case P02` to
check the public receipt and formatting. To recheck private observations,
supply `--private DIR --wram FILE`. DIR contains `normal` and `paused-a`
and FILE is the registered Frost Shield scene-memory file. To generate
a fresh pair in a new directory outside Git, also supply `--capture
--emulator EXE --movie BK2 --rom SFC --cx4 FIRMWARE`. Add `--write` only
after review. Use the controls linked above for the independent CPU replay.

No managed replay is implied. The next comparison needs the Windows
entry beam, active owners, meter selectors, DMA sequence and command
status timeline from the start. Compare $09CE and the saved PC before
testing downstream position, projectile and camera differences.
"""
