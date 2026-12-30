"""P01 and G08. Predict the X2 USA Moth READY command from CPU work and resident page timing."""

import argparse
from collections import Counter
from dataclasses import dataclass
import json
from pathlib import Path

from linux_movie_audit import require
import linux_x2_moth_entry as moth
import native_x2_moth_nmi as nmi
from native_probe import Probe
from native_x3_frost_post import Trace, command_cost
from native_x3_poll_clock import REFRESH, RETRY, USABLE, reads, retirement

DEST = moth.live.DEST / "p01-moth-cx4"
LIST, FIRST, ENTRY, RETURN = 0xD25A, 0xD36D, 0x7E2680, 0xD2AA


@dataclass(frozen=True)
class Cost:
    page: int
    trigger: int
    page_reads: int
    command_reads: int
    lines: int
    debit: int

    @property
    def extra(self):
        return RETRY * (self.page_reads+self.command_reads-2)

    @property
    def intrinsic(self):
        return 708 + self.extra


def timing(offset, odd, ticks):
    """From entry at $7E:2680. Offset counts usable clocks since this field's V225.

    One short-line opportunity has passed. Require resident pages, an idle
    device at entry, and no DMA or interrupt between the two status loops.
    """
    require(type(odd) is bool and type(offset) is int and offset % 2 == 0 and
            16*USABLE <= offset+4*odd < (262+15)*USABLE, "Expected post-V240 entry")
    require(type(ticks) is int and ticks > 0, "Missing command work")
    line, page = divmod(offset+4*odd+396, USABLE)
    np = reads(USABLE-page)
    trigger = page+126+(np-1)*RETRY-USABLE
    lines, debit = retirement(trigger, ticks)
    require(line+1+lines < 262+15, "Command overlaps the next short-line opportunity")
    nc = reads(lines*USABLE-trigger)
    return Cost(page, trigger, np, nc, lines, debit)


def work(p):
    """Current submissions, component visits and HG51B ticks. Mirror the host writes first."""
    count = p.byte(0x6620)
    require(count <= 1 and (FIRST not in p.trace or p.trace.count(0xD42A) == count),
            "Expected zero or one READY submission")
    require(all(a in p._ports for a in range(0x6620, 0x662A)), "Incomplete command header")
    if count:
        require(all(a in p._ports for a in range(0x6220, 0x6227)), "Incomplete submission")
    parts, ticks = command_cost(p)
    require(bool(parts) == bool(count), "Unexpected command work for this READY list")
    return count, parts, ticks


def stamp(phase, usable):
    """Clock after usable CPU work, covering V225 through the wrap to line zero."""
    require(0 <= usable < (262+15)*USABLE, "Outside the measured field")
    short = int(phase.odd and usable >= 16*USABLE-4)
    lines, h = divmod(usable+4*short, USABLE)
    origin = phase.origin+lines*1364-4*short
    return origin+h+REFRESH*(h >= 538-origin % 8)


class Ready(Probe):
    """Isolate one admitted READY update. Only the CPU submission window is reflected."""

    def __init__(self, image):
        super().__init__(image, db=6)
        self.calls = []
        self.run(0xCE41, limit=1500)
        self.put(0x7F5E, 0)
        self.trace = Trace(self)

    def _call_stack(self):
        return self.calls

    def _write(self, addr, value, bits):
        if addr == 0x700006:
            return
        super()._write(addr, value, bits)
        if 0x066220 <= addr <= 0x066629:
            self.put(addr, value, bits//8)

    def update(self, admit, previous):
        """Feed the admitted register set and post-NMI low WRAM, no output time."""
        self.calls.clear()
        self._ram.update({k: v for k, v in previous._ram.items() if 0x7E0000 <= k < 0x7E2000})
        self._ports = {0x7F5E: 0}
        for k in ("db", "d", "p", "x", "y", "a", "s"):
            setattr(self, k, admit["sp" if k == "s" else k])
        self.run(moth.ADMIT, stop=(0x8156,), limit=30000)
        require(self.pc == 0x8156 and not self.calls and not self.trace.dma, "Unexpected scheduler prefix")
        prefix = self.trace.elapsed
        self.calls.append(("RTS", self.s))
        self.run(0x8156, stop=(RETURN, moth.READY), limit=30000)
        require(self.pc == RETURN and not self.trace.dma, "Unexpected READY continuation")
        tr = self.trace
        count, parts, device = work(self)
        a, b, c = [prefix+tr.start[pc] for pc in (LIST, FIRST, ENTRY)]
        require(b-a == 10396 and c-b == 1478+1996*count, "Unexpected READY queue cost")
        require((prefix+tr.start[0x7E26B8]-c, prefix+tr.start[0x7E26C5]-c, prefix+tr.elapsed-c)
                == (396, 522, 708), "Different zero-retry path")
        return (a, b, c), (count, parts, device)


PROGRAM = """
using XSharp.Engine.Parity;
using XSharp.Gameplay.X2;
using System.Text.Json;

byte[]? image = null;
string? line;
while ((line = Console.ReadLine()) != null)
{
    var row = JsonSerializer.Deserialize<Input>(line)!;
    image ??= File.ReadAllBytes(row.Path);
    var clock = new SnesNtscCpuClock(row.Origin, 0, 225, row.Odd);
    clock.AdvanceCpuWork(row.Offset);
    var work = X2Cx4SpriteWork.Measure(image, row.CameraY, row.Reserved, row.Records);
    int cost = X2SpriteCommandWorkPlanner.ListsToCommandMasterCycles(false, row.Records.Length);
    clock.AdvanceCpuWork(cost);
    long entry = clock.MasterCycles;
    var result = X2SpriteCommandClock.Run(clock, work, true, true);
    Console.WriteLine(JsonSerializer.Serialize(new long[] {
        work.Examined, work.DeviceCycles, cost, entry, result.PageReads, result.CommandReads,
        result.NmiCount, clock.MasterCycles }));
}
record Input(string Path, long Origin, bool Odd, long Offset, ushort CameraY,
    int Reserved, X2Cx4SpriteRecord[] Records);
"""


def managed(p, image_path, phase, offset):
    """Only metadata needed by the compiled list and timing controls."""
    records = []
    for idx in range(6):
        for j in range(p.byte(0xE8+idx)):
            slot = p.word(0x700+64*idx+2*j)
            records.append(dict(Group=p.byte(slot+22), Frame=p.byte(slot+23), Flags=p.byte(slot+17), Y=p.word(slot+8)))
    require(len(records) == p.byte(0x6620), "A fixed or player slot has appeared")
    return json.dumps(dict(Path=str(image_path.resolve()), Origin=phase.origin, Odd=phase.odd, Offset=offset,
                           CameraY=p.word(0x1E60), Reserved=p.byte(0xE4), Records=records))


def predict(p, phase, admit, previous):
    """Only the $8105 register set, beam and RAM at admission enter this interval."""
    h, odd = phase.clock(admit)
    require(admit["pc"] == moth.ADMIT and phase.matches(admit) and 225 <= admit["v"] < 240 and
            (h < 530 or h >= 578), "Unexpected READY admission")
    start = (admit["v"]-225)*USABLE+h-REFRESH*(h >= 578)
    require(stamp(phase, start) == admit["cycles"], "Counter at admission changed")
    times, row = p.update(admit, previous)
    a, b, c = [start+t for t in times]
    cost = timing(c, odd, row[2])
    return (a, b, c, c+cost.intrinsic), row, cost


def case(base, reference, key, records, expected):
    from hashlib import sha1
    folder = base/key/"normal"
    image_path = folder/"source.sfc"
    image = image_path.read_bytes()
    require(sha1(image).hexdigest() == moth.asm.REVISIONS["X2"], "Unexpected X2 image")
    memory = (reference/Path(moth.live.MOVIES[key][1]).stem/"scene-memory.bin").read_bytes()
    events = moth.grouping(moth.live.events(folder/"beam.csv", key))
    work_rows, waits, phases = Counter(), Counter(), Counter()
    selected = []
    p = Ready(image)
    totals = Counter()
    for i in range(24, 189):
        block = events[i]
        vector, rti, admit = [moth.live.single(block, i, pc) for pc in (moth.VECTOR, moth.RTI, moth.ADMIT)]
        phase = moth.vblank_phase(i, vector["cycles"])
        low = memory[(i-1)*8192:i*8192]
        before, _ = nmi.service(image, vector, low, rti["held"], [])
        times, row, cost = predict(p, phase, admit, before)
        a, b, c, d = times
        clocks = [stamp(phase, t) for t in times]
        records.append(managed(p, image_path, phase, b))
        expected.append([row[1], row[2], c-b, clocks[2], cost.page_reads, cost.command_reads, 0, clocks[3]])
        for pc, when in zip((LIST, FIRST, ENTRY, RETURN), clocks):
            target = moth.live.single(block, i, pc)
            require(target["cycles"] == when and phase.matches(target), f"{key} {i} timing at {pc:06X} differs")
        work_rows[row] += 1
        waits[cost.page_reads, cost.command_reads] += 1
        phases[cost.page, row[2]] += 1
        totals.update(dict(components=row[1], device=row[2], lists=c-b, wrapper=d-c, extra=cost.extra,
                           refresh=clocks[3]-clocks[0]-(d-a), elapsed=clocks[3]-clocks[0]))
        if i in (24, 25, 26, 57, 58, 59, 63, 90, 96, 187, 188):
            selected.append([i, row[1], cost.page, cost.trigger, cost.page_reads, cost.command_reads, d-c])
    return dict(work=[[*key, n] for key, n in sorted(work_rows.items())],
                waits=[[*key, n] for key, n in sorted(waits.items())],
                phases=[[*key, n] for key, n in sorted(phases.items())],
                totals=dict(totals), selected=selected)


def evidence(base, reference, assemblies):
    from managed_clock_control import run_control
    baseline = json.loads(moth.DEST.with_suffix(".json").read_bytes())
    moth.verify(baseline)
    require(moth.private(base, reference) == baseline, "Original Moth playback evidence changed")
    records, expected = [], []
    rows = [case(base, reference, key, records, expected) for key in moth.CLIPS]
    require(len(rows) == 2 and rows[0] == rows[1], "Moth READY workloads differ between the two movies")
    output = run_control(assemblies, PROGRAM, records, x2_gameplay=True)
    require([json.loads(row) for row in output] == expected, "Compiled lists, work or status polls differ")
    return dict(schema=1, rom=moth.asm.REVISIONS["X2"], reference=nmi.BUILD, cases=list(moth.CLIPS),
                first=24, last=188, **rows[0])


def verify(data):
    require(set(data) == {"schema", "rom", "reference", "cases", "first", "last", "work", "phases",
                          "waits", "totals", "selected"} and data["schema"] == 1 and
            data["rom"] == moth.asm.REVISIONS["X2"] and data["reference"] == nmi.BUILD and
            data["cases"] == ["MN", "MB"] and (data["first"], data["last"]) == (24, 188),
            "Unexpected Moth interval or build")
    require(data["work"] == [[0, 0, 1255, 35], [1, 1, 1452, 51], [1, 3, 1658, 4], [1, 5, 1873, 4],
                             [1, 7, 2079, 4], [1, 9, 2294, 2], [1, 10, 2397, 2], [1, 11, 2500, 63]],
            "Changed component or command totals")
    ticks = {parts: device for _, parts, device, _ in data["work"]}
    work_rows, waits = Counter(), Counter()
    states = {}
    totals = Counter()
    require(len(data["phases"]) == 83 and sorted(data["phases"]) == data["phases"], "Unexpected phase classes")
    for page, device, n in data["phases"]:
        require(type(page) is int and 0 <= page < USABLE and not page % 2 and
                type(n) is int and n > 0 and device in ticks.values() and (page, device) not in states,
                "Unknown work or duplicate phase")
        task = timing(17*USABLE+page-396, False, device)
        states[page, device] = task
        work_rows[device] += n
        waits[task.page_reads, task.command_reads] += n
        totals.update(dict(device=device*n, wrapper=task.intrinsic*n, extra=task.extra*n))
    require(work_rows == Counter({device: n for _, _, device, n in data["work"]}) and
            data["waits"] == [[*k, n] for k, n in sorted(waits.items())], "Status or device counts differ")
    require([row[0] for row in data["selected"]] == [24, 25, 26, 57, 58, 59, 63, 90, 96, 187, 188],
            "Selected visits changed")
    for i, parts, page, trigger, np, nc, duration in data["selected"]:
        require(parts in ticks and (page, ticks[parts]) in states and bool(parts) == (58 <= i <= 187),
                "Unexpected example")
        task = states[page, ticks[parts]]
        require((trigger, np, nc, duration) ==
                (task.trigger, task.page_reads, task.command_reads, task.intrinsic), "Changed poll example")
    totals.update(dict(components=sum(k*n for _, k, _, n in data["work"]),
                       lists=sum((1478+1996*count)*n for count, _, _, n in data["work"]),
                       refresh=2041*REFRESH))
    totals["elapsed"] = 165*10396+totals["lists"]+totals["wrapper"]+totals["refresh"]
    require(data["totals"] == dict(totals) and totals["elapsed"] == 2918456 and totals["extra"] == 501306,
            "Changed CPU cost, device work or refresh count")


def render(data):
    verify(data)
    rows = "\n".join(f"| {i} | {count} | {page} | {trigger} | {np} | {nc} | {duration:,} |"
                     for i, count, page, trigger, np, nc, duration in data["selected"])
    work_table = "\n".join(f"| {n} | {k} | {ticks:,} | {visits} | {1+n} |"
                           for n, k, ticks, visits in data["work"])
    return f"""# P01 and G08 · X2 Moth READY display work

**The two entrances have the same READY work and status waits.** From the
admission callback at `$00:8105`, both routes predict all four subsequent
callback clocks on each display from 24 through 188. The 330 calls
include **70 empty lists** and **260 single records**. Even an empty list
consumes 1,255 device cycles. Its CPU wait depends on the beam phase.

## First difference in the stage diagnostic

In XSharp `{data['reference'][:8]}`,
`X2StageEntryScheduler.cs` lines 244–253 finish the placement or task
visit and sleep. The comments identify the missing display interval.
Already at display 24, the original executes 10,396 intrinsic clocks
from `$D25A` through arrival at `$D36D`, then 1,478 through arrival at
`$7E:2680` and another 3,048 through arrival at `$D2AA`. The sum is
**14,922** before refresh. This interval can consume idle time within
a field. Skipping it in the diagnostic does not by itself establish
a wrong admission or a different player entry.

The separate managed helpers can account for this work. From the
predicted list entry and current submission metadata, the compiled
`X2SpriteCommandWorkPlanner.ListsToCommandMasterCycles`,
`X2Cx4SpriteWork.Measure` and `X2SpriteCommandClock.Run` agree on all
330 list costs, command costs, entry/return clocks and status totals.
Both pages are treated as resident. These calls isolate the helpers
from the stage scheduler.

## Work before the device call

The [CPU list routine](../native-code/x2/x2-service-00d25a.md) reaches
the first list in 10,396 clocks throughout this sample. Its six lists
and the intervening fixed and player gates cost 1,478 plus 1,996 per
queued record. The latter consists of 280 for the list loop and 1,716
in the packer. READY at `$1CF8` is the only submission, from 58 through
187 inclusive. At 188 the effect has retired and the
[stage gate](p01-moth-entry.md) enables the following task.

**Within a visit**, reflect the CPU writes at `$06:6220..6629` back into
the private command window, including the increment at `$D430`.
`$D28E` clears `$6620` before each new scan. This probe discards the
window between visits. The current count and records suffice.
Omitting the write reflection would make a nonempty command look empty.
The previous low WRAM and the beam phase remain independent inputs.

The device probe executes HG51B command zero. It counts one tick per
instruction, three additional ticks per external read, two per taken
jump and one per taken skip. These are **per entrance** totals.

| Submissions | Components examined | Device ticks | Visits | Synchronizations after command |
|---:|---:|---:|---:|---:|
{work_table}

## From status reads to return

At `$7E:2680`, count 396 intrinsic clocks to the first page poll.
The input device is idle. For this interval the odd-field short line
has already passed. Add four on odd fields when reducing the elapsed
usable clocks since V225 modulo 1,324. The page strobe is 36 clocks
after the start of its load, with retries every 78 clocks. The first
strobe on or beyond the next line observes the resident page.

From the successful page load, the command post follows 126 clocks later.
Use [the scanline model](p02-frost-clock.md) to debit complete CPU steps
at both device synchronization boundaries. The device receives time
at 20 MHz against a master frequency of 21,477,272 Hz. The second loop
uses the same 36-clock strobe and 78-clock retry. Each column below
counts the successful read. The wrapper costs
`708 + 78 × (page reads + command reads − 2)` intrinsic clocks.
The page and trigger coordinates count usable clocks within their lines.

| Display | Components | Page | Trigger | Page reads | Command reads | Wrapper |
|---:|---:|---:|---:|---:|---:|---:|
{rows}

Compare 58 and 59. The same one-component command costs 624 fewer CPU
clocks on 59. On 188 the page read succeeds immediately because its
strobe is already across the line boundary. A fixed READY wait cannot
predict both changes.

The [aggregate](p01-moth-cx4.json) gives 83 pairs of page phase and
device cost with their frequencies, shared by both entrances.
Per entrance, `$D25A` through `$D2AA` takes **2,918,456 master clocks**,
including 501,306 retry clocks and 81,640 clocks of DRAM refresh.
This is the sum of those isolated intervals across 165 displays.

## Reproduction and limits

Run `python3 -B tools/parity/native_x2_moth_cx4.py` to verify the public
arithmetic and this page. For the paired replay, supply
`--moth-pairs PAIRS --reference-dir ROOT --assembly-dir BIN` as in the
[NMI study](p01-moth-nmi.md). Add `--write` to regenerate the aggregate
and this report. Keep the inputs and compiled assemblies private.

The replay uses the preceding 8 KiB WRAM sample, the vector and pad
state to rerun the handler, and the admission registers and beam to
start the CPU task. It intercepts the seed mirror at `$70:0006`.
The four later callback clocks are checked only after prediction.
The capture does not observe each status read individually. Their
split is a model prediction checked against the compiled helpers and
the observed total interval. This experiment does not derive admission
from reset, measure the hardware cache contents, or predict pixels.
"""


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    for name in ("moth-pairs", "reference-dir", "assembly-dir"):
        parser.add_argument("--"+name, type=Path)
    parser.add_argument("--write", action="store_true")
    args = parser.parse_args()
    roots = (args.moth_pairs, args.reference_dir, args.assembly_dir)
    if any(roots) or args.write:
        require(all(roots), "Supply the two private roots and assembly directory")
        data = evidence(*roots)
    else:
        data = json.loads(DEST.with_suffix(".json").read_bytes())
    page = render(data)
    for path, text in ((DEST.with_suffix(".json"), json.dumps(data, indent=2)+"\n"), (DEST.with_suffix(".md"), page)):
        if args.write:
            path.write_text(text, encoding="utf-8", newline="\n")
        else:
            require(path.read_text(encoding="utf-8") == text, f"Stale {path.name}")
    print("Checked 330 Moth READY list and command intervals.")


if __name__ == "__main__":
    main()
