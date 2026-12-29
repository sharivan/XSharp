"""P02. Predict X3 USA Frost Shield from the saved instruction through the last input."""
import argparse
from collections import Counter
import csv
import json
from pathlib import Path

from linux_movie_audit import require
import native_x3_frost_carry as carry
from native_x3_frost_carry import capture, fp, live, origin, scenes

DEST = live.DEST / "p02-frost-complete"
LAST = capture.LAST
HEALTH = live.DEST.parent / "x23-movies/health-recovery.csv"
PLAYER = 0x009C54
DISPATCH = 0x008108
ACK = 0x008131


def compare_final(displays, rows):
    """EOF belongs exactly after the last input. The shorter prefix checks still need a vector."""
    require(len(displays) == LAST and displays[-1].phase.display == LAST, "Incomplete movie")
    stream = iter(rows)
    origin.compare_callbacks(displays, stream)
    require(next(stream, None) is None, "Unexpected callback after final display")


def ports(path, steps, *, initial_pc=fp.WAIT+4, task_switches=()):
    """Verify all DMA strobes, NMI channel masks and any additional task-side HDMA writes."""
    with path.open(encoding="ascii", newline="") as stream:
        reader = csv.DictReader(stream)
        require(reader.fieldnames == capture.entry.WRITTEN, "Unexpected transfer columns")
        initial = next(reader, None)
        require(initial and int(initial["cycles"]) == steps[0].display.phase.origin and
                (initial["frame"], initial["bus"], initial["pc"]) == ("0", "0", str(initial_pc)),
                "Missing transfer origin")
        last = int(initial["cycles"])
        switches = []
        for row in reader:
            event = {key: int(value) for key, value in row.items()}
            i = event["frame"]
            require(1 <= i <= len(steps) and event["cycles"] > last and
                    steps[i-1].display.phase.matches(event), "Invalid transfer position")
            last = event["cycles"]
            if event["bus"] == 0x06420C:
                switches.append((i, event["pc"], event["value"], event["cycles"]))
    expected, index = [], 0
    for step in steps:
        d = step.display
        if not step.posted:
            require(bool(step.hdma_mask) == bool(d.stops), "Unserviced HDMA channel")
            expected.extend([(d.phase.display, 0x7E20BE, 0, None),
                             (d.phase.display, 0x7E2319, step.hdma_mask, None)])
        index += len(step.transfers)
    expected.extend(task_switches)
    expected.sort(key=lambda row: row[0])
    require(len(expected) == len(switches) and all(a[:3] == b[:3] and (a[3] is None or a[3] == b[3])
            for a, b in zip(expected, switches)), "Missing or unexpected HDMA control")
    starts = ((s.display.phase.display, *t) for s in steps for t in s.transfers)
    for observed, predicted in zip(carry.actual_transfers(path, len(steps), initial_pc=initial_pc),
                                   starts, strict=True):
        require(observed == predicted, f"Changed DMA at display {predicted[0]}")
    require(reader.line_num == 2+index*3+len(switches), "Unexpected port log length")
    return reader.line_num-2


def compare(low, steps, pair, root):
    """Compare the completed prediction against two playback modes and an earlier WRAM stream."""
    reference = scenes.load_scene(root, scenes.FROST)
    require(low == reference.sample(0), "Initial low WRAM mismatch")
    for i, step in enumerate(steps, 1):
        require(step.display.phase.display == i and step.display.low == reference.sample(i),
                f"Different low WRAM at {i}")
    folders = [pair/mode for mode in live.MODES]
    for folder, mode in zip(folders, live.MODES, strict=True):
        require((folder/"read.lua").read_text(encoding="utf-8") == capture.script(folder.resolve(), mode),
                "Expected full read-only script")
    events, proof = live.paired(capture.CASE, *folders, root/scenes.FROST/"scene-memory.bin",
                                checkpoints=capture.SCREENS)
    require(proof["module"].upper() == origin.rx.MODULE and proof["samples"] == LAST+1 and
            proof["images"] == len(capture.SCREENS), "Different core or private sample count")
    compare_final([s.display for s in steps], events)
    require([(e["frame"], e["post"]) for e in events if e["pc"] == fp.POST] ==
            [(i, s.posted) for i, s in enumerate(steps, 1)], "Different pending byte at the vector")
    paths = [folder/"ports.csv" for folder in folders]
    require(live.digest(paths[0]) == live.digest(paths[1]), "Mode-dependent port observations")
    return ports(paths[0], steps)


def pickups(samples, players):
    """Recover action windows independently from the seven gate bytes in the preceding sample."""
    windows, active, actions, gates = [], [], set(), set()
    for i, state in enumerate(samples):
        require(state[0x1F25:0x1F2C] == bytes([state[0x1F25]])*7 and state[0x1F25] in (0, 1)
                and state[0x1F4F] == state[0x1F25]*127, f"Changed gate at {i}")
        if state[0x1F25]:
            gates.add(i)
        if state[0x9DA] == 0x18:
            require(i in players and state[0x9DB] == 0, f"Invalid recovery visit at {i}")
            actions.add(i)
            active.append(i)
        elif active:
            windows.append((active[0]-1, i))
            active = []
    require(not active and actions == {i+1 for i in gates}, "Item gate is one observation ahead of action")
    checks, result = [], []
    for start, free in windows:
        first, last = samples[start], samples[free-1]
        require(first[0xA7B] == 0x98 and last[0xA7B] == (0x80 | first[0x9DA]) and
                start in players and free in players, "Different request or suppressed boundary")
        awards, blink = [], []
        for i in range(start, free+1):
            state = samples[i]
            hp = state[0x9FF] & 127
            checks.append((start, i, hp, state[0x1FD2], state[0x153F], state[0x1F25], state[0x1F35]))
            if start < i < free:
                previous = samples[i-1]
                require(previous[0xA2F:0xA31] == state[0xA2F:0xA31], "Charge elapsed during HP hold")
                if previous[0xA33]:
                    require(state[0xA32] == (previous[0xA32]-1 or 2), "Wrong blink countdown")
                    blink.append(state[0xA32])
                if hp > (previous[0x9FF] & 127):
                    awards.append(i)
        result.append(dict(contact=start, free=free, hp=[first[0x9FF] & 127, last[0x9FF] & 127],
                           awards=awards, restore=last[0xA7B], blink=blink, late=first[0x1F35]))
    with HEALTH.open(encoding="ascii", newline="") as source:
        reader = csv.reader(source)
        require(next(reader) == "start frame hp capacity remaining gate late".split()
                and [tuple(map(int, row)) for row in reader] == checks, "Different HP transaction")
    return result, len(actions)



def decisions(low, steps):
    """Account for each player visit using the post seen by the native service."""
    players, idle, held = set(), Counter(), []
    samples = [low]+[s.display.low for s in steps]
    for i, step in enumerate(steps, 1):
        d = step.display
        sites = Counter(r[0] for r in d.rows)
        require(sites[DISPATCH] == int(not step.posted) and
                sites[PLAYER] == int(i >= 13 and not step.posted), f"Unexpected player call at {i}")
        before, after = samples[i-1], samples[i]
        require(((after[0x9CB]-before[0x9CB]) % 256, (after[0x9CC]-before[0x9CC]) % 256) ==
                (sites[DISPATCH], sites[PLAYER]), f"Different task or logic advance at {i}")
        if sites[PLAYER]:
            players.add(i)
        if d.vector in carry.IDLE:
            require(not step.posted, "Held ordinary wait")
            idle[carry.point(d.vector)] += 1
        if step.posted:
            require(step.posted == before[0x9CE] == 255 and after[0x9CE] == 0 and
                    all(before[k:k+n] == after[k:k+n] for k, n in
                        ((0x9CB, 2), (0x9D6, 2), (0x9DC, 6), (0xA2F, 5), (0x1E5D, 2), (0x1E60, 2))),
                    f"Changed player, charge, counters or camera on held display {i}")
            require(sites[ACK] == 1 and not step.transfers, "Missing old task acknowledgement")
            held.append(i)
        # Callback $8131 follows STZ. At the one acknowledged crossing this callback
        # is delayed until after RTI, then appears again for a newly admitted update.
        require(sites[ACK] == 1-int(bool(step.acceptance))+int(d.vector == ACK),
                f"Changed acknowledgement at {i}")
    health, count = pickups(samples, players)
    return dict(idle=dict(sorted(idle.items())), held=held, visits=len(players), hpVisits=count, items=health,
                retries=sum(step.retries for step in steps), dmaClocks=sum(s.display.dma for s in steps),
                hdmaStops=sum(s.display.stops for s in steps),
                commands=sum(len(s.display.tasks) for s in steps),
                doubleCommands=[i for i, s in enumerate(steps, 1) if len(s.display.tasks) > 1])


def report(low, steps, pair, root):
    writes = compare(low, steps, pair, root)
    data = carry.describe(low, steps, len(capture.SCREENS))
    old = json.loads(carry.DEST.with_suffix(".json").read_bytes())
    require(carry.describe(low, steps[:carry.LAST], sum(i <= carry.LAST for i in capture.SCREENS)) == old,
            "Changed previously verified prefix")
    del data["primary"], data["next"]
    return dict(data, writes=writes, terminal=endpoint(steps[-1].display), **decisions(low, steps))


def endpoint(display):
    chosen = (fp.POST, origin.NMI[-1], DISPATCH, PLAYER, ACK)
    keys = {carry.point(pc): tick-display.phase.origin for pc, tick, *_ in display.rows if pc in chosen}
    require(len(keys) == len(chosen) and display.phase.display == LAST, "Missing terminal controls")
    return dict(vector=carry.point(display.vector), times=keys, dma=sum(display.sizes))


def evidence(pair, root):
    low, steps = carry.replay(fp.asm.load_game("X3"), root/scenes.FROST/"source.bk2", LAST)
    return report(low, steps, pair, root)



def verify_edges(data):
    carry.check_overlap(data)
    old = json.loads(carry.DEST.with_suffix(".json").read_bytes())
    carry.verify(old)
    edges = data["edges"]
    require(old["origin"] == data["origin"] and edges[:len(old["edges"])] == old["edges"],
            "Different preemption in the initial span")
    late = [(2905, "7E26EB", -8, 14, "7E26F4", 1482, 1518, 1526),
            (2911, "00817D", -8, 30, "00817D", -8, 22, 30),
            (2917, "7E26E9", -10, 6, "7E26F4", 5474, 5510, 5518),
            (3985, "038FA1", -38, 8, "038FA4", 8, 30, 38),
            (4012, "00817C", -6, 8, "00817D", 8, 38, 46),
            (4337, "038FB7", -42, 6, "038FBB", 6, 30, 38),
            (4355, "7E26E5", -20, 20, "7E26F4", 2774, 2810, 2818)]
    require([(r["display"], *r["sample"], *r["interrupt"]) for r in edges if r["display"] > carry.LAST]
            == late, "Different late sampling or acceptance")
    require(data["held"] == [r["display"] for r in edges if r["atVector"]] and
            len(data["held"]) == 21 and [r["display"] for r in edges if not r["atVector"]] == [828] and
            sum(r["waits"] for r in edges) == data["retries"] == 607, "Different held service")
    for r in edges:
        require(r["atH0"] == 255 and (r["player"], r["transferBytes"]) ==
                ((0, 0) if r["atVector"] else (1, 2144)), "Post and player or DMA disagree")


def verify_items(data):
    with HEALTH.open(encoding="ascii", newline="") as source:
        rows = [tuple(map(int, row.values())) for row in csv.DictReader(source)]
    require(len(rows) == 47 and len(data["items"]) == 5, "Different transaction count")
    held = set()
    for item, restore, blink in zip(data["items"], (0x94, 0x94, 0x94, 0x86, 0x84),
                                    ([], [2, 1, 2, 1, 2], [], [], [1, 2, 1, 2, 1]), strict=True):
        start, free = item["contact"], item["free"]
        run = [x for x in rows if x[0] == start]
        require(len(run) >= 3 and [x[1] for x in run] == list(range(start, free+1)) and
                [x[5] for x in run] == [1]*(free-start-1)+[0, 0], "Unexpected gate interval")
        awards = [b[1] for a, b in zip(run, run[1:]) if b[2] > a[2]]
        require(item == dict(contact=start, free=free, hp=[run[0][2], run[-1][2]], awards=awards,
                             restore=restore, blink=blink, late=run[0][6]), "Changed recovery sequence")
        held.update(range(start+1, free))
    require(len(held) == data["hpVisits"] == 37 and not held.intersection(data["held"]),
            "Wrong HP visit classification")


def verify(data):
    require((data["schema"], data["game"], data["case"], data["last"], data["lowBytes"]) ==
            (1, "X3 USA", "P02", 5515, 8192*(1+LAST)) and data["checkpoints"] == len(capture.SCREENS) == 51,
            "Wrong span or sample count")
    expected = (5515, 5515, 5515, 5515, 5494, 5494, 5494, 5492, 0, 1, 1, 1, 5484, 5483, 5482,
                5485, 5485, 5485, 5485, 5485, 5485)
    require(data["sites"] == {carry.point(k): n for k, n in zip(origin.SITES, expected, strict=True) if n} and
            data["callbacks"] == sum(expected) == 93396, "Different callback totals")
    require(data["strobeSites"] == {"7E2076": 5494, "7E2096": 1375, "7E20B9": 601, "7E2270": 2820,
                                     "7E249A": 2522} and data["transfers"] == sum(data["strobeSites"].values()) and
            data["payload"] == 5059104 and data["writes"] == 3*data["transfers"]+2*data["sites"]["008108"]
            and data["dmaClocks"] == 40800436 and data["hdmaStops"] == 678, "Different DMA budget")
    require(data["idle"] == {"008103": 2485, "008106": 3008} and
            len(data["edges"])+sum(data["idle"].values()) == LAST and
            data["visits"] == data["sites"]["009C54"] == LAST-12-len(data["held"]) and
            data["commands"] == data["sites"]["7E26C8"] and data["doubleCommands"] == [3],
            "Changed task or command count")
    require("next" not in data and data["terminal"] == dict(
        vector="008103", times={"7E2000": 120, "7E2042": 12256, "008108": 12356, "009C54": 93378,
                                "008131": 125474}, dma=544), "Unexpected terminal field")
    verify_edges(data)
    verify_items(data)



def render(data):
    verify(data)
    edges = []
    for row in data["edges"]:
        if row["display"] <= carry.LAST:
            continue
        hit, a, b = row["sample"]
        last, _, poll, accepted = row["interrupt"]
        edges.append(f'| {row["display"]} | ${hit} | {a:+}…{b:+} | ${last} | {poll:,} | {accepted:,} | '
                     f'${row["saved"]} | {row["waits"]} | {row["entry"]:,} | {row["returnTime"]:,} |')
    health = []
    for item in data["items"]:
        start, free = item["contact"], item["free"]
        awards = ", ".join(map(str, item["awards"]))
        blink = " ".join(map(str, item["blink"])) or "—"
        health.append(f'| {start} | {start}–{free-2} | {start+1}–{free-1} | {awards} | '
                      f'${item["restore"]:02X} | {free} | {blink} |')
    return f"""# P02 · X3 USA · Frost Shield through the last input

All **{data["last"]:,} inputs** now run from the [suspended opcode](p02-frost-origin.md)
with the original program and P1 log. The calculation reproduces all
**{data["visits"]:,} player calls**. Frame zero is the saved state. A
display number here names the input that advances to that sample.

## Compare the three clocks in the engine

1. Count the 5,515 visits to the interrupt handler at $7E:2000.
   The first 12 pass through the pause exit before player dispatch.
   These advance $09CB only. Two command sequences on display 3
   are expected.
2. Look for 5,494 admissions at $00:8108. In 21 other displays the
   prior task finishes with $09CE still set at vector entry.
   The handler reads the pad and restores control to the interrupted
   instruction. There is no new DMA start or player call. The task
   then clears the post. The two counters, RNG, player position,
   integer camera X and Y and $0A2F–33 all retain their values.
3. Compare $09CC against calls to $00:9C54. Within those 5,482
   calls there are 37 admissions in HP recovery, each with a real
   player visit. The other {data["visits"]-data["hpVisits"]:,} calls
   include all remaining player states. Stopping the whole player
   when the charge stops would also stop the blink timer.

The [earlier run through 835](p02-frost-carry.md) reproduces exactly
as a prefix. A pending $09CE at V225 H0 alone would reject 22 passes.
On 828 the `STZ $09CE` already in progress at $00:812E finishes
at +16 and the stacked PC is $00:8131. That address is seen twice
on 828. The first visit resumes the old task. The second follows the
new one. Display 734 still loses its player pass. Of the ordinary
waits, 2,485 interrupt $00:8103 and 3,008 interrupt $00:8106.

## The seven later holds

Each row below has $FF at H0 and at the vector. The span of the
instruction crossing H0, its successor's interrupt test if needed
and acceptance use CPU clocks relative to V225 H0 without refresh.
The vector and RTI columns include elapsed refresh. The RTI column
marks the opcode callback, 52 usable clocks before the restored PC.

| Display | At H0 | Span | Accepting instruction | Test | Accept | Saved PC | Busy reads | Vector | RTI |
| ---: | --- | ---: | --- | ---: | ---: | --- | ---: | ---: | ---: |
{chr(10).join(edges)}

At 2911 and 4012, the saved `SEP #$30` has **yet to run**. The
task was saved with P=$14, A16 and X8. There is still work between
that save and the store clearing the pending byte. On 3985, `PHX`
at $03:8FA4 saves the slot before the next instruction. On 4337
the return targets `PLX`. X still holds the directory index.
Use the [interrupted frame table](p02-frost-list-interrupts.md)
for all 22 file offsets, register widths, stack owners and return
instructions. In this run 11 holds interrupt the sprite lists, eight
return from a masked command and two resume the saved task. The
handler has {data["retries"]:,} busy retries across the held displays.

## Comparing a charge pause with HP recovery

Use the **previous** sample's seven flags at $1F25–2B to select
the next recovery visit in this recording. On contact the item
writes $98 to $0A7B after player dispatch. On release the player
still takes the no-motion $18 handler at $04:9364. The item then
clears the flags and publishes the request in the restore column.
Reading the flags after the item runs gives the right count but
misclassifies both endpoints of every transaction.

| Contact | Flags set after update | Action $18 | HP awards | Restore | First free visit | Active blink countdown |
| ---: | ---: | ---: | --- | --- | ---: | --- |
{chr(10).join(health)}

Thus on 765 HP is still 21 and the countdown is two. The award on
767 fills the last point and leaves seven in the pickup. The last
$18 visit is 768. During 764–768 and 4364–4368 the blink countdown
continues in opposite initial phases. All five windows preserve
$0A2F–30. The [isolated item checks](../native-x3-frost-items/README.md)
explain the order of the two weapon paths. All 47 rows in the
[HP table](../x23-movies/health-recovery.csv) agree in the continuous
calculation, including the free visit after each transaction.

## Evidence and limits

- The [predictor](../../../tools/parity/native_x3_frost_complete.py)
  computes every interrupt and transfer before reading evidence from
  later displays. The [aggregate checks](p02-frost-complete.json)
  cover {data["lowBytes"]:,} byte comparisons over 5,516 observations
  of the same 8 KiB of low WRAM. This measures repeated execution.
  It adds no new ROM bytes to the coverage ledger.
- Two muted Linux BizHawk 2.11 sessions used Lua 5.4, Xvfb, the
  recorded BSNESv115+ core and CX4 firmware. One ran at 100% and one
  advanced individually. All {data["callbacks"]:,} execution callbacks
  per run agree with prediction on PC, time, V/H, A, X, Y, P, D,
  DBR and S. The vector also checks the saved PC, P and pending byte.
- The two modes agree on all {data["writes"]:,} monitored writes.
  The calculation checks the sites, strobe times and sizes of
  {data["transfers"]:,} DMA starts totaling {data["payload"]:,} bytes,
  plus the HDMA control values and order. The budget includes
  {data["dmaClocks"]:,} DMA clocks and {data["hdmaStops"]} HDMA stops.
  Transfer contents stay private.
- At {data["checkpoints"]} checkpoints the modes agree on five memory
  domains and the native image. Both runs logged Waterbox and X11
  warnings. The comparison covers selected images. Rendering every
  display and checking all XSharp actors are separate tasks.
- On 5515 expect $00:8103 on the stack, NMI at +120, RTI at +12,256,
  admission at +12,356, player at +93,378 and acknowledgement at
  +125,474. The recording ends there. The verifier requires EOF
  and makes no claim about a subsequent vector.

For the managed comparison start with [the clock test](p02-frost-engine.md).
The original has now been checked without supplying measured interrupts
on this route. A full independent run in the engine is still pending.
Other recordings require their own starting CPU state, transfer sources
and device checks.

## Regeneration

Check the aggregate without private files with
`python -B tools/parity/native_x3_frost_complete.py`. For a new run,
use the [private capture instructions](p02-frost-origin.md) with
[the current collector](../../../tools/parity/linux_x3_frost_capture.py)
through input 5515, once in each mode. Set `XSHARP_TEST_ROM_X3` to
the reviewed image, `XSHARP_TEST_X3_CAPTURES` to the parent of the
private Frost Shield folder and `XSHARP_TEST_X3_FROST_END` to the
parent of `normal` and `paused-a`. Earlier prefix runs lack the
terminal control. With Python 3.14 and Pillow run the following.

```sh
python -B tools/parity/native_x3_frost_complete.py \\
  --pair "$XSHARP_TEST_X3_FROST_END" --reference-dir "$XSHARP_TEST_X3_CAPTURES" --write
python -B tools/parity/test_x3_frost_complete.py
```

Only the Markdown and aggregate JSON are regenerated. Keep all
recordings, ROMs, memory logs, port records and native images outside Git.
"""


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--pair", type=Path)
    parser.add_argument("--reference-dir", type=Path)
    parser.add_argument("--write", action="store_true")
    args = parser.parse_args()
    if args.pair or args.reference_dir or args.write:
        require(args.pair and args.reference_dir, "Both private roots are needed")
        data = evidence(args.pair, args.reference_dir)
    else:
        data = json.loads(DEST.with_suffix(".json").read_bytes())
    page = render(data)
    for suffix, text in ((".json", json.dumps(data, indent=2)+"\n"), (".md", page)):
        path = DEST.with_suffix(suffix)
        if args.write:
            path.write_text(text, encoding="utf-8", newline="\n")
        else:
            require(path.read_text(encoding="utf-8") == text, f"Stale {path.name}")
    print("Verified P02 through input 5515, including the terminal observation.")


if __name__ == "__main__":
    main()
