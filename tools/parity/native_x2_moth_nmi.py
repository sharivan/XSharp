"""P01. Compare original X2 USA NMI instructions, BSNES DMA strobes and compiled XSharp planners."""
import argparse
from base64 import b64encode
from collections import Counter
from dataclasses import dataclass
from hashlib import sha256
import json
from pathlib import Path
from zipfile import ZipFile

import annotated_routines as asm
import linux_x2_moth_entry as moth
from linux_movie_audit import require
from managed_clock_control import run_control
from native_probe import Probe, M, X
from native_x3_catfish_scenes import KEY, buttons, word
from native_x3_frost_post import Trace
from native_x3_poll_clock import beam, dma_cost

live = moth.live
DEST = live.DEST / "p01-moth-nmi"
BUILD = "999a448e642383ac27becbd99b747a622864db12"
PROGRAM = """
using XSharp.Engine.Parity;
using XSharp.Gameplay.X2;
using System.Text.Json;

string? line;
while ((line = Console.ReadLine()) is not null)
{
    var row = JsonSerializer.Deserialize<Seed>(line)!;
    var clock = new SnesNtscCpuClock(row.Cycles, row.H, 225, row.Odd);
    // Only the short, ready work class is observed. No device payload is needed.
    var state = new X2NmiAudioState(row.Pending, true, 0);
    var result = row.Held ? X2BlockedNmiWorkPlanner.Run(clock) :
        X2NormalNmiWorkPlanner.Run(clock, row.General, row.Sizes, row.Full, state);
    Console.WriteLine(JsonSerializer.Serialize(new long[] { row.Id, result.DmaTransfers,
        result.CpuMasterCycles, result.DmaMasterCycles, clock.MasterCycles }));
}
record Seed(int Id, long Cycles, int H, bool Odd, bool Held, ushort[] General, byte[] Sizes,
            bool Full, bool Pending);
"""


def requests(low, vector):
    """Use the preceding low WRAM and the *header lengths* at vector entry. No DMA callbacks."""
    require(len(low) == 8192 and low[0x9CE] == vector["post"] and not any(low[a] for a in
            (0x9D0, 0x9D1, 0x1F63)), "Unsupported service gates")
    if low[0x9CE]:
        return "held", [], [], False
    require(all(low[0xA0+i] == vector[f"a{i}"] for i in range(1, 6)) and
            not low[0xA3] and not low[0xA5] and not low[0xA4] % 8, "Unsupported cursors")
    slots = low[0xA4]
    digest = sha256(low[0x500:0x500+slots]).hexdigest().upper() if slots else "-"
    require(digest == vector["descriptors"], "General descriptors changed before delivery")
    general = [word(low, 0x503+i) for i in range(0, slots, 8)]
    tiles = [] if vector["lengths"] == "-" else [int(n) for n in vector["lengths"].split("/")]
    require(all(general) and all(0 < n < 256 for n in tiles) and
            sum(4+n for n in tiles) == vector["a6"] == word(low, 0xA6) < 0x800, "Malformed request")
    read = low[0x9D4]
    pending = low[0x9D3] != read
    require(not pending or (read < 32 and not read % 2 and low[0x9A2+read] < 0xF0),
            "Another pending work class")
    kind = "full" if low[0xA1] else "partial" if low[0xA2] else "ordinary"
    return kind, general, tiles, pending


@dataclass(frozen=True)
class Result:
    cpu: int
    dma: int
    end: int
    instructions: int
    schedule: tuple
    strobes: tuple

    def planner(self, index):
        return [index, len(self.schedule), self.cpu, self.dma, self.end]


def service(image, vector, low, pad, tiles):
    """Execute the relocated code from the vector callback until just before RTI."""
    start = vector["cycles"]
    phase = moth.vblank_phase(vector["frame"], start)
    offset = start-phase.origin
    require(94 <= offset < 220, "Late delivery")
    p = Probe(image, db=vector["db"], d=vector["d"], a=vector["a"], x=vector["x"], y=vector["y"],
              p=vector["p"], s=vector["sp"], m=8 if vector["p"] & M else 16, ix=8 if vector["p"] & X else 16)
    p._ram.update({0x7E0000+i: v for i, v in enumerate(low)})
    p._ram.update({0x7E2000+i: v for i, v in enumerate(asm.read(image, 0x088000, 0x5DE))})
    p.put(0x4210, 0x80)
    p.put(0x4218, pad, 2)
    p.put(0x421A, 0, 2)
    p.put(0x2142, 0)
    p.put(0x7EFFFE, 0)
    cursor = 0
    for length in tiles:
        p.put(0x7EF003+cursor, length)
        cursor += length+4
    p.trace = Trace(p)
    read = p.byte
    ready = ((phase.origin+130+255)//256)*256+33*128

    def port(addr):
        if p._address(addr) == 0x4212:
            # The read strobe is four clocks before the end of LDA. Even
            # excluding DMA, all admitted paths reach this read after ready.
            at = beam(phase, offset+p.trace.elapsed-4)[2]
            require(not p.trace.dma or at >= ready, "Busy read needs earlier DMA costs")
            return int(at < ready)
        return read(addr)

    p.byte = port
    p.run(moth.VECTOR, stop=(moth.RTI,), limit=3000)
    require(p.pc == moth.RTI and p.byte(0x9CE) == 255 and p.word(0xA8) == pad, "Wrong post or pad")
    require(all(getattr(p, k) == vector["sp" if k == "s" else k] for k in ("a", "x", "y", "db", "d", "s")),
            "Damaged caller")
    writes = iter(p.trace.dma)
    schedule, strobes = [], []
    length = 0
    for addr, value in p.writes:
        if addr == 0x064305:
            length = value
        elif addr == 0x064306:
            length |= value << 8
        elif addr == 0x06420B:
            delay, site = next(writes)
            require(value == 1 and length and site+3 in moth.DMA, "Unknown DMA path")
            # Writes are seen before the six-clock bus cycle. The subsequent
            # opcode fetch costs eight more clocks before the DMA can halt.
            at = beam(phase, offset+delay-14+dma_cost(start, schedule))[2]
            strobes.append((moth.DMA[site+3], length, at))
            schedule.append((delay+94, 6 if p.byte(site+3) == 0x8A else 8, length))
            length = 0
    require(len(schedule) == len(p.trace.dma), "Lost DMA write")
    dma = dma_cost(start, schedule)
    end = beam(phase, offset+p.trace.elapsed+dma)[2]
    return p, Result(p.trace.elapsed, dma, end, len(p.trace), tuple(schedule), tuple(strobes))


def control(image, vector, low, pad, tiles, actual):
    """Drop only the partial flag as a counterfactual. The full flag always wins."""
    copy = bytearray(low)
    copy[0xA2] = 0
    _, other = service(image, vector, copy, pad, tiles)
    transfers = actual.schedule
    require(transfers[1][0]-transfers[0][0] == 374 and transfers[1][1:] == (8, 96)
            and actual.cpu-other.cpu == 276 and other.schedule == (transfers[0],) +
            tuple((t-276, h, n) for t, h, n in transfers[2:]), "Partial path changed")
    return other


def cases(base, reference, key, records, expected):
    folder = base/key/"normal"
    image = (folder/"source.sfc").read_bytes()
    memory = (reference/Path(live.MOVIES[key][1]).stem/"scene-memory.bin").read_bytes()
    with ZipFile(folder/"recording.bk2") as archive:
        rows = archive.read("Input Log.txt").decode("utf-8-sig").splitlines()
    require(rows[:2] == ["[Input]", KEY] and rows[-1] == "[/Input]", "Unknown input layout")
    events = live.events(folder/"beam.csv", key)
    ports = moth.writes(folder/"ports.csv")
    anchor = moth.clock(ports[0], events, ports[1:])
    uploads = moth.transfer_rows(ports[1:])
    counts, totals, errors, gaps = Counter(), Counter(), Counter(), Counter()
    first, near = None, []
    for i, block in moth.grouping(events).items():
        vector, rti = (live.single(block, i, pc) for pc in (moth.VECTOR, moth.RTI))
        low = memory[(i-1)*8192:i*8192]
        pad = buttons(rows[i+1])
        kind, general, tiles, pending = requests(low, vector)
        counts[kind] += 1
        p, actual = service(image, vector, low, pad, tiles)
        require(actual.end == rti["cycles"] and list(actual.strobes) == uploads[i] and
                all(getattr(p, k) == rti["sp" if k == "s" else k] for k in ("a", "x", "y", "db", "d", "s", "p"))
                and all(p.word(a) == rti[k] for a, k in ((0xA8, "held"), (0xAA, "old"), (0xAC, "edge"))),
                f"{key} {i} original service differs")
        require((p.byte(0xA1), p.byte(0xA2)) == ((low[0xA1], low[0xA2]) if kind == "held" else (0, 0)),
                "Wrong palette consumption")
        if pending:
            require(p.byte(0x9D4) == (low[0x9D4]+2) & 30, "Ready device did not consume one entry")
        totals.update(dict(instructions=actual.instructions, transfers=len(actual.schedule), cpu=actual.cpu,
                           dma=actual.dma, pending=int(pending), both=int(kind == "full" and bool(low[0xA2]))))
        target = actual
        if kind == "partial":
            target = control(image, vector, low, pad, tiles, actual)
            errors[target.end-actual.end] += 1
            gaps[actual.strobes[1][2]-actual.strobes[0][2]] += 1
            if first is None:
                first = [i, target.end-actual.end]
        h, odd = anchor.clock(vector)
        index = len(records)+1
        records.append(json.dumps(dict(Id=index, Cycles=vector["cycles"], H=h, Odd=odd, Held=kind == "held",
                                       General=general, Sizes=b64encode(bytes(tiles)).decode("ascii"),
                                       Full=kind == "full", Pending=pending)))
        expected.append(target.planner(index))
        if key == "MN" and i in (479, 480, 482, 483, 484, 485, 490, 491, 492):
            near.append([i, kind, low[0xA1], low[0xA2], len(actual.schedule), target.end-actual.end])
    return dict(paths=dict(counts), totals=dict(totals), first=first, matched=moth.END-sum(errors.values()),
                errors={str(k): n for k, n in sorted(errors.items())},
                gaps={str(k): n for k, n in sorted(gaps.items())}, near=near)


def evidence(base, reference, assemblies):
    baseline = json.loads(moth.DEST.with_suffix(".json").read_bytes())
    moth.verify(baseline)
    require(moth.private(base, reference) == baseline, "Earlier Moth observations changed")
    records, expected = [], []
    results = {key: cases(base, reference, key, records, expected) for key in moth.CLIPS}
    output = run_control(assemblies, PROGRAM, records, x2_gameplay=True)
    require([json.loads(line) for line in output] == expected, "The compiled planner differs from the tested model")
    return dict(schema=1, rom=baseline["rom"], reference=BUILD, cases=results)


def verify(data):
    prior = json.loads(moth.DEST.with_suffix(".json").read_bytes())
    moth.verify(prior)
    require(set(data) == {"schema", "rom", "reference", "cases"} and data["schema"] == 1 and
            data["reference"] == BUILD and data["rom"] == prior["rom"] and set(data["cases"]) == set(moth.CLIPS),
            "Different control build or input set")
    for key, held, pending, both, first, cpu, dma, instructions, gap, net in (
        ("MN", 25, 21, 13, [215, -1108], 4201508, 2957746, 169834, 100, -137556),
        ("MB", 23, 29, 8, [190, -1056], 4263966, 3129030, 172285, 66, -97520),
    ):
        row = data["cases"][key]
        source = prior["cases"][key]["dma"]
        require(set(row) == {"paths", "totals", "first", "matched", "errors", "gaps", "near"},
                "Unexpected receipt fields")
        full, partial = (source[k][0] for k in ("full", "partial"))
        require(row["paths"] == dict(held=held, full=full, partial=partial, ordinary=moth.END-held-full-partial)
                and source["oam"][0]+held == moth.END, "Changed admission")
        require(row["totals"] == dict(instructions=instructions, transfers=sum(c for c, _ in source.values()),
                                      cpu=cpu, dma=dma, pending=pending, both=both), "Changed service work")
        errors = row["errors"]
        require(row["first"] == first and row["matched"] == moth.END-partial and str(first[1]) in errors and
                sum(errors.values()) == partial and sum(int(k)*n for k, n in errors.items()) == net and
                all(-1130 <= int(k) <= -1056 and not int(k) % 2 and isinstance(n, int) and n > 0
                    for k, n in errors.items()) and row["gaps"] == {"4910": gap, "4918": partial-gap},
                "Unexpected partial service distances")
    require(not data["cases"]["MB"]["near"] and data["cases"]["MN"]["near"] == [
        [479, "ordinary", 0, 0, 1, 0], [480, "full", 1, 1, 10, 0], [482, "partial", 0, 1, 6, -1076],
        [483, "ordinary", 0, 0, 7, 0], [484, "held", 0, 2, 0, 0], [485, "partial", 0, 2, 14, -1104],
        [490, "ordinary", 0, 0, 5, 0], [491, "held", 0, 0, 0, 0], [492, "ordinary", 0, 0, 11, 0]],
        "Changed priority near the two missed posts")


def render(data):
    verify(data)
    left, right = (data["cases"][k] for k in ("MN", "MB"))
    stats = []
    for k in ("held", "ordinary", "full", "partial"):
        stats.append(f"| {k.capitalize()} | {left['paths'][k]} | {right['paths'][k]} |")
    for k, label in (("both", "Full with both flags set"), ("pending", "Short ready work"),
                     ("instructions", "Executed instructions"), ("transfers", "Channel-zero starts"),
                     ("cpu", "CPU work"), ("dma", "DMA work")):
        stats.append(f"| {label} | {left['totals'][k]:,} | {right['totals'][k]:,} |")
    stats.append(f"| Managed RTI clocks equal | {left['matched']} | {right['matched']} |")
    near = [f"| {i} | {path} | {a} | {b} | {n} | {delta:,} |" for i, path, a, b, n, delta in left["near"]]
    return f"""# P01. X2 Moth interrupts and the partial palette transfer

Both [paired entrances](p01-moth-entry.md) cover displays 1 through
495. Replaying the original 65C816 handler from each observed vector
predicts **990 of 990** RTI clocks and **2,680 of 2,680** writes to
`$420B` with the correct transfer type, length and master clock.
This is a separate run for each vector. It tests work **after** the
admission decision. Predicting the decision needs the preceding task.

The compiled [normal planner](https://github.com/sharivan/XSharp/blob/{BUILD}/XSharp.Gameplay.X2/X2NormalNmiWorkPlanner.cs)
and its blocked counterpart agree with **778** RTI clocks.
Their first misses are at 215 in neons (1,108 master clocks early)
and 190 in burner (1,056 early). In each of the 212 differing
handlers the normal planner omits a 96-byte palette transfer.
Clearing only `$A2` in a separate execution of those 212 handlers
reproduces the compiled transfer count, CPU work, DMA work and
end clock in every case. The historical planner is experimental.
The [Windows update](engine-feedback.md#eng-20261229-03) confirms
the local change `074001af` already includes this path and still
observes the first unpaced difference at 484. The figures below
measure only the published planner.

| Observation | Neons | Burner |
| --- | ---: | ---: |
{chr(10).join(stats)}

## Apply the gate before testing palette flags

The [annotated listing](../native-code/x2/x2-service-7e2043.md)
maps ROM `$08:8043` (file `$040043`) to `$7E:2043`. The ordinary
display path tests `$09CE | $09D0` at `$7E:2303`. When the post is
already set, skip video transfers and keep both palette flags. The
pad service still runs. With admission, initialize OAM first. At
`$7E:2079` (ROM `$08:8079`, file `$040079`), A is 8 bits, X and Y
are 16 bits, D is zero and DBR is six. A nonzero `$A1` transfers 512
bytes and clears both flags. Only when `$A1` is zero can `$A2` select
the 96 bytes starting at `$0420`. Either 1 or 2 requests the same
work here. No observed invocation uses fixed fill or inline uploads.

| Runtime | Instruction or group | CPU master clocks |
| --- | --- | ---: |
| `$7E:2076` | `STZ $4304` clears the source bank after OAM | 30 |
| `$7E:2079` | `LDA $A1` and taken `BEQ` when Z is set | 46 |
| `$7E:209A` | `LDA $A2` and untaken `BEQ` for a partial request | 40 |
| `$7E:209E` | Two byte load/store pairs set the index and destination | 92 |
| `$7E:20A8` | Two word load/store pairs set source and count | 120 |
| `$7E:20B4` | `LDA #$01` and `STA $420B` start channel zero | 46 |
| `$7E:20B9` | `STZ $A2` after the transfer | 24 |

The first six rows total **374**. In the planner's convention the
next opcode fetch is already counted at both DMA boundaries. Use
an eight-clock halted cycle and 96 bytes. Subtract **98** from the
following ordinary path, since it already contains 30 + 46 + 46
clocks and only the 24-clock clear remains. The resulting CPU
difference is **276**. Full upload retains its own 312 and 28.
Recompute bus alignment and DRAM refresh for later transfers.
The elapsed deficit ranges from 1,056 to 1,130. A constant addition
would miss subsequent alignment. OAM and partial write callbacks
are 4,910 clocks apart on 166 visits and 4,918 on 46.

## Neons near the two held posts

The last column is the managed RTI clock minus the observed RTI
clock when each calculation starts from that vector. The transfer
count includes OAM. No residual is carried to the next display.

| Display | Service | `$A1` | `$A2` | Starts | Difference |
| ---: | --- | ---: | ---: | ---: | ---: |
{chr(10).join(near)}

At 483 and 490 the whole service agrees. At 484 the earlier task
is still active, so the request survives until 485. A direct charge
at 484 would invert the dependency. The clock difference at 482
alone does not prove that it caused the later loss. Compare the
[interrupted tasks](p01-moth-interrupt.md) separately.

## Bounds and reproduction

The [control](https://github.com/sharivan/XSharp/blob/research/snes-trilogy-native-routines/tools/parity/native_x2_moth_nmi.py) reads
the earlier low WRAM, controller input for this display, absolute
entry clock, CPU registers and tile header lengths. It checks the
general descriptor hash at entry and reads the size words at
`$0503 + 8i`. Each tile consumes its size plus four bytes. No
transfer payload is required. The short command class assumes a
ready device, checked against the read cursor on all 50 admitted
calls with pending work. There is no prediction of peripheral
readiness outside this sample. The auto-read poll uses the first
divider edge at or after H130 plus 33 half-periods of 128 clocks.

CPU work starts at `$7E:2000` and stops before `RTI` at `$7E:2042`.
The CPU comparison includes A, X, Y, D, DBR, S, P and three pad
words. A write callback precedes the six-clock I/O cycle. The
following opcode costs another eight clocks before DMA. A following
`TXA` halts on its six-clock internal cycle for the general queue.
The [X3 clock control](p02-frost-clock.md) shares the bus arithmetic.
No X1 or X3 service equivalence is assumed.

Run `python3 -B tools/parity/native_x2_moth_nmi.py` to check the
[summary](p01-moth-nmi.json) and this page. For the full check
supply `--moth-pairs PAIRS --reference-dir ROOT --assembly-dir BIN`.
Use the private PAIRS and ROOT from the [entry study](p01-moth-entry.md)
and the .NET 9 output containing XSharpShared, XSharp and
XSharp.Gameplay.X2 from `{BUILD}`. The command checks both
playback modes and the producer run before comparing the compiled
planners. Use `--write` with all inputs to regenerate the summary
and page. Keep inputs, assemblies and captures outside Git.
"""


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    for name in ("moth-pairs", "reference-dir", "assembly-dir"):
        parser.add_argument("--"+name, type=Path)
    parser.add_argument("--write", action="store_true")
    opt = parser.parse_args()
    path = DEST.with_suffix(".json")
    args = (opt.moth_pairs, opt.reference_dir, opt.assembly_dir)
    if any(args) or opt.write:
        require(all(args), "Supply both private roots and the assembly directory")
        data = evidence(*args)
    else:
        data = json.loads(path.read_bytes())
    page = render(data)
    for target, text in ((path, json.dumps(data, indent=2)+"\n"), (DEST.with_suffix(".md"), page)):
        if opt.write:
            target.write_text(text, encoding="utf-8", newline="\n")
        else:
            require(target.read_text(encoding="utf-8") == text, f"Stale {target.name}")
    print("Checked 990 Moth interrupts and 2,680 channel-zero starts.")


if __name__ == "__main__":
    main()
