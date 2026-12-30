"""P02. Predict X3 USA task holds and NMI return sites from the Frost Shield archive."""
import argparse
from collections import Counter
import csv
from dataclasses import dataclass
import json
from pathlib import Path

from linux_movie_audit import require
from native_probe import M, X
import native_x3_frost_origin as origin
from native_x3_frost_origin import boot, clk, fp, live, scenes, stamp
import linux_x3_frost_capture as capture

DEST = live.DEST / "p02-frost-carry"
LAST = 835
IDLE = (fp.WAIT, fp.WAIT+3)


def final_cycle(op, mode, cost):
    """Length of the cycle after lastCycle and whether its idle can turn into a read."""
    if (op, mode, cost) in (("CMP", "w", 30), ("CMP", "w", 36)):
        # Byte and word reads from the fast control ports, final bus step six clocks.
        return 6, False
    if (mode == "i" or (op, mode) == ("INC", "a")) and cost == 14:
        return 6, True
    if op in ("SEP", "REP", "RTS", "XBA"):
        return 6, False
    if mode == "r" and cost in (16, 22):
        return (6 if cost == 22 else 8), False
    if (op, mode, cost) == ("PEA", "w", 40):
        # $00:B7D8 pushes the high byte first. Sample before the low stack write.
        return 8, False
    if (op, mode, cost) in (("ASL", "d", 38), ("BIT", "w", 32)):
        # X3 Catfish $B779 ends with the byte write. $8189 ends with the post read.
        return 8, False
    if op in ("LDX", "LDY", "LDA", "STA", "STZ", "RTL", "AND", "CMP", "PLX", "PLY", "ADC",
              "SBC", "PHX", "PHA", "PLP", "CPX", "CPY", "ORA", "EOR", "JSL", "JSR", "INC", "DEC"):
        return 8, False
    raise ValueError(f"Unreviewed interrupt candidate {op} {mode} {cost}")


def sample_edge(op, mode, start, end):
    """All positions relative to V225 H0 in CPU clocks, before refresh."""
    if end < 6:
        return None
    last, implied = final_cycle(op, mode, end-start)
    if end-last < 6:
        return None
    return end-last, end+2*implied


class Drive(origin.Task):
    def __init__(self, p, scan):
        super().__init__(p, scan)
        self.edge = fp.FIELD - 4*scan.phase.odd
        self.accepted = self.sample = self.crossing = None
        self.masked = False

    def append(self, pc):
        start = self.scan.at
        super().append(pc)
        end = self.scan.at
        # Last-cycle sampling precedes the store to $4200. The re-enabling
        # write itself cannot accept a pending NMI in the masked loop.
        previous = self.masked
        if pc in (0x7E26C4, 0x7E26F1):
            self.masked = not bool(self.p.a & 128)
            require(self.masked == (pc == 0x7E26C4), "Unexpected NMITIMEN shadow")
        if end < self.edge:
            return
        if self.sample is None:
            self.sample = self.p.low()
            self.crossing = (pc, start-self.edge, end-self.edge)
        if previous or end < self.edge+6:
            return
        op = self.p.executed[pc, self.p.p & (M | X)]
        mode = fp.asm.OPCODES[op.raw[0]][1]
        accepted = sample_edge(op.mnemonic, mode, start-self.edge, end-self.edge)
        if accepted:
            point, finish = accepted
            self.accepted = (pc, start-self.edge, point, finish)
            self.scan.at = self.edge+finish


@dataclass
class Until:
    trace: Drive

    def __contains__(self, pc):
        return self.trace.accepted is not None or pc == fp.WAIT


@dataclass
class Step:
    display: origin.Display
    posted: int
    retries: int
    transfers: list
    crossing: tuple | None
    acceptance: tuple | None
    hdma_mask: int = 0


def strobes(p, phase, offset, queue):
    """The bus callback precedes a six-clock write and the next eight-clock fetch."""
    result = []
    for i, ((delay, halt, size), (_, pc)) in enumerate(zip(queue, p.trace.dma, strict=True)):
        dma = clk.dma_cost(phase.origin+offset, queue[:i])
        result.append((pc+3, size, stamp(phase, offset+delay-94-14+dma)))
    return result


def service(p, phase, pc, offset, pad, posted):
    """Run the actual NMI handler. Sample automatic pad-read busy at each CPU strobe."""
    before = p.byte
    available = ((phase.origin+130+255)//256)*256+33*128
    waits = []

    def read(addr):
        if p._address(addr) == 0x4212:
            bit = int(stamp(phase, offset+p.trace.elapsed-4) < available)
            waits.append(bit)
            return bit
        return before(addr)

    if posted:
        p.byte = read
    try:
        rows, after, queue, enabled, dma = origin.service(p, phase, pc, offset, pad)
    finally:
        if posted:
            del p.byte
    require(bool(queue) != bool(posted) and p.byte(0x09CE) == 255 and p.word(0xA8) == pad,
            "Changed transfer or pad gate")
    if posted:
        require(not enabled and waits == [1]*sum(waits)+[0] and
                (after-offset+94, sum(waits)) == clk.held(phase, offset-94), "Changed held service")
    transfers = strobes(p, phase, offset, queue)
    return rows, after, transfers, enabled, dma, sum(waits)


def split(rows, boundary):
    """A masked command can fetch its RTL in the new display before vectoring."""
    index = next((i for i, row in enumerate(rows) if row[1] >= boundary), len(rows))
    require(all(row[1] >= boundary for row in rows[index:]), "Reordered callback")
    return rows[:index], rows[index:]


def advance(p, phase, pc, offset, pad, carry, *, sites=None, driver=Drive):
    waiting = pc in IDLE
    if waiting and phase.display > 1:
        origin.idle(p, pc)
    require(p.pc == pc, "Unexpected interrupted instruction")
    status, posted = p.p, p.byte(0x09CE)
    rows, after, transfers, enabled, dma, retries = service(p, phase, pc, offset, pad, posted)
    if waiting:
        p.run(pc, stop=(0x8108,))
        after += p.trace.elapsed
    entry = 0x8108 if waiting else pc
    scan = origin.Scan(p, phase, after, enabled)
    p.trace = task = driver(p, scan)
    if sites is not None:
        task.sites = sites
    stop = Until(task)
    p.run(entry, stop=stop, limit=90000)
    if not task.accepted and p.pc == fp.WAIT and p.byte(0x09CE):
        # A saved task resumed after the previous post had been cleared.
        p.run(fp.WAIT, stop=(fp.WAIT+3,), limit=2)
        p.run(fp.WAIT+3, stop=stop, limit=90000)
    require(not task.dma and not task.masked, "Unreviewed task transfer or interrupt mask")
    this, following = split(task.rows, phase.at(phase.display+1).origin)
    if task.accepted:
        next_pc, delay = p.pc, scan.at-task.edge
        require(task.sample and not enabled and next_pc not in IDLE, "Unexpected crossing")
    else:
        require(p.pc == fp.WAIT and not following and not task.sample, "Missing accepted edge")
        next_pc, delay = scan.finish()
    row = origin.Display(phase, pc, status, carry+rows+this, [n for _, n, _ in transfers], dma, scan.total,
                         scan.index, task.commands, task.sample or p.low(), (next_pc, delay+94))
    return Step(row, posted, retries, transfers, task.crossing, task.accepted, enabled), following


def replay(image, archive, last=LAST):
    """No scene observations, elapsed timings, interrupt PCs or DMA lengths as inputs."""
    p, phase, offset = origin.restore(image, origin.rx.read_state(archive, "P02"))
    pads = origin.inputs(archive)
    require(1 <= last <= len(pads), "Invalid prediction span")
    low, pc, steps, carry = p.low(), fp.WAIT, [], []
    for i in range(1, last+1):
        step, carry = advance(p, phase.at(i), pc, offset, pads[i-1], carry)
        steps.append(step)
        pc, offset = step.display.following
    require(not carry and pc in IDLE, "Incomplete final field")
    return low, steps


def actual_transfers(path, end, *, initial_pc=0x8107):
    with path.open(encoding="ascii", newline="") as stream:
        reader = csv.DictReader(stream)
        require(reader.fieldnames == capture.entry.WRITTEN, "Unexpected DMA columns")
        initial = next(reader)
        require((initial["frame"], initial["bus"], initial["pc"]) == ("0", "0", str(initial_pc)),
                "Missing starting CPU")
        previous = int(initial["cycles"])
        low = size = None
        for row in reader:
            i, bus, value, pc, tick = (int(row[key]) for key in ("frame", "bus", "value", "pc", "cycles"))
            if i > end:
                break
            require(1 <= i <= end and tick > previous and 0 <= value < 256, "Invalid DMA record")
            previous = tick
            if bus == 0x064305:
                require(low is None and size is None, "Overwritten DMA size")
                low = value
            elif bus == 0x064306:
                require(low is not None, "Missing DMA size")
                size, low = low+256*value, None
            elif bus == 0x06420B:
                require(value == 1 and size, "Unconfigured DMA")
                yield i, pc, size, tick
                size = None
            else:
                require(bus == 0x06420C and value in (0, 128, 192), "Unexpected DMA port")
        require(low is None and size is None, "Partial final length")


def compare(low, steps, pair, root):
    displays = [step.display for step in steps]
    reference = scenes.load_scene(root, scenes.FROST)
    require(low == reference.sample(0), "Initial memory changed")
    for d in displays:
        require(d.low == reference.sample(d.phase.display), f"Different memory at {d.phase.display}")
    transfers = [(step.display.phase.display, *item) for step in steps for item in step.transfers]
    for mode in live.MODES:
        origin.compare(displays, origin.prefix(pair/mode/"beam.csv", len(steps)))
        for actual, predicted in zip(actual_transfers(pair/mode/"ports.csv", len(steps)), transfers, strict=True):
            require(actual == predicted, f"Different DMA strobe {actual} versus {predicted}")
    selected = [capture.checkpoints(pair/mode, mode, reference, len(steps)) for mode in live.MODES]
    require(selected[0] == selected[1], "Different playback modes")
    return len(selected[0][2])


def point(pc):
    return f"{pc:06X}"


def decision(previous, current):
    d = current.display
    first, left, right = previous.crossing
    last, start, test, accepted = previous.acceptance
    nmi, = (r for r in d.rows if r[0] == fp.POST)
    rti, = (r for r in d.rows if r[0] == origin.NMI[-1])
    return dict(display=d.phase.display, sample=[point(first), left, right],
                interrupt=[point(last), start, test, accepted], saved=point(d.vector),
                atH0=previous.display.low[0x9CE], atVector=current.posted, waits=current.retries,
                entry=nmi[1]-d.phase.origin, returnTime=rti[1]-d.phase.origin, status=d.status,
                transferBytes=sum(d.sizes), player=sum(row[0] == 0x9C54 for row in d.rows))


def detail(step):
    d = step.display
    return dict(display=d.phase.display, vector=point(d.vector), posted=step.posted, sizes=d.sizes,
                dma=d.dma, commands=d.tasks, calls=[[point(row[0]), row[1]-d.phase.origin] for row in d.rows])


def describe(low, steps, checkpoints):
    visits = Counter(point(r[0]) for s in steps for r in s.display.rows)
    writes = Counter(point(r[0]) for s in steps for r in s.transfers)
    edges = [decision(a, b) for a, b in zip(steps, steps[1:]) if a.acceptance]
    following, offset = steps[-1].display.following
    return dict(schema=1, case="P02", game="X3 USA", last=len(steps), origin=steps[0].display.phase.origin, lowBytes=len(low)*(len(steps)+1),
                checkpoints=checkpoints, callbacks=visits.total(), sites=dict(sorted(visits.items())),
                transfers=writes.total(), strobeSites=dict(sorted(writes.items())),
                payload=sum(sum(s.display.sizes) for s in steps), next=[point(following), offset],
                edges=edges, primary=[detail(steps[i-1]) for i in (733, 734, 735, 827, 828, 829)])


def check_overlap(data):
    """Only after prediction, compare the earlier independent, disjoint callback windows."""
    path = live.DEST / "p02-frost-list-interrupts.json"
    old = json.loads(path.read_bytes())["frost"]
    rows = [r for r in old["decisions"] if r["display"] <= data["last"]]
    require(len(rows) == len(data["edges"]), "Missing preemption")
    base = boot.moth.vblank_phase(1, data["origin"])
    for ref, row in zip(rows, data["edges"], strict=True):
        phase = base.at(ref["display"])
        require((row["display"], row["saved"], row["atVector"], row["status"], row["entry"],
                 row["returnTime"], row["waits"]) ==
                (ref["display"], point(ref["pc"]), ref["post"], ref["status"], ref["cycles"]-phase.origin,
                 ref["rti"]-phase.origin, ref.get("retries", 0)), "Earlier NMI windows disagree")
        if ref["post"]:
            require(ref["accepted"] == row["interrupt"][3], "Different start of entry")
        require(stamp(phase, row["interrupt"][3]+94) == ref["cycles"], "Changed refresh or acceptance")


def evidence(pair, root):
    low, steps = replay(fp.asm.load_game("X3"), root/scenes.FROST/"source.bk2")
    count = compare(low, steps, pair, root)
    data = describe(low, steps, count)
    check_overlap(data)
    return data


def verify(data):
    require((data["schema"], data["game"], data["case"], data["last"], data["lowBytes"]) ==
            (1, "X3 USA", "P02", LAST, 8192*(1+LAST)), "Different prediction span")
    require(data["checkpoints"] == sum(i <= LAST for i in capture.SCREENS), "Changed screenshot set")
    expected = (835, 835, 835, 835, 821, 821, 821, 819, 0, 1, 1, 1, 811, 810, 809, 812, 812, 812, 812, 812, 812)
    require(data["sites"] == {point(k): n for k, n in zip(origin.SITES, expected, strict=True) if n} and
            data["callbacks"] == sum(expected) == 13927, "Changed task schedule")
    require(data["strobeSites"] == {"7E2076": 821, "7E2096": 204, "7E20B9": 35, "7E2270": 488, "7E249A": 498}
            and data["transfers"] == sum(data["strobeSites"].values()) == 2046 and
            data["payload"] == 792544, "Changed DMA schedule")
    require(data["next"] == ["008106", 126], "Wrong next ordinary wait")
    check_overlap(data)
    for row in data["edges"]:
        site, begin, end = row["sample"]
        pc, start, test, accepted = row["interrupt"]
        require(begin < 0 <= end and begin <= start < test < accepted and test >= 6
                and accepted-test in (6, 8) and row["atH0"] == 255, "Invalid sampling point")
        require((site == pc and begin == start) or end <= start, "Broken instruction ordering")
        require((row["player"], row["transferBytes"] > 0) == (int(not row["atVector"]), not row["atVector"]),
                "Post and service disagree")
    first, *_, clear = data["edges"]
    require(first["sample"] == ["7E26E5", -32, 8] and first["interrupt"] == ["7E26F4", 1436, 1472, 1480]
            and clear["sample"] == ["00812E", -16, 16] and clear["interrupt"] == ["00812E", -16, 8, 16],
            "Changed masked or acknowledged interrupt")
    before, held, after, prior, active, following = data["primary"]
    require([r["display"] for r in data["primary"]] == [733, 734, 735, 827, 828, 829], "Different controls")
    require(before["commands"] == [[8899, 6, 135]] and before["sizes"] == [544] and before["dma"] == 4376 and
            held["commands"] == held["sizes"] == [] and not held["dma"] and
            after["sizes"] == [544, 96, 512, 512, 64, 64, 64, 64] and after["commands"] == [[8901, 17, 135]],
            "Changed command or deferred transfer")
    require(held["calls"] == [["7E26F4", 1476], ["7E2000", 1614], ["7E2027", 2806], ["7E2034", 2908],
                              ["7E2042", 5434], ["038DF0", 5486], ["00998C", 6386], ["00817F", 6702],
                              ["00812E", 8022], ["008131", 8054]], "Changed held post")
    require([r["posted"] for r in data["primary"]] == [0, 255, 0, 0, 0, 0] and
            [sum(k == "009C54" for k, t in r["calls"]) for r in data["primary"]] == [1, 0, 1, 1, 1, 1] and
            [sum(k == "008131" for k, t in r["calls"]) for r in (prior, active, following)] == [0, 2, 1],
            "Different clear or player admission")
    for item in data["primary"]:
        times = [value for _, value in item["calls"]]
        require(times and times[0] > 0 and all(a < b for a, b in zip(times, times[1:])), "Unordered sites")


def render(data):
    verify(data)
    before, held, after, prior, active, following = data["primary"]
    calls = []
    for row in (before, held, after, prior, active, following):
        def positions(site):
            return " / ".join(f"{n:,}" for pc, n in row["calls"] if pc == site) or "—"

        calls.append(f'| {row["display"]} | ${row["vector"]} | {positions("7E2000")} | '
                     f'{positions("7E2042")} | {positions("008108")} | {positions("009C54")} | '
                     f'{positions("008131")} | {sum(row["sizes"]):,} |')
    edges = []
    for row in data["edges"]:
        hit, a, b = row["sample"]
        last, _, test, accepted = row["interrupt"]
        waits = row["waits"] if row["atVector"] else "—"
        edges.append(f'| {row["display"]} | ${hit} | {a:+}…{b:+} | ${last} | {test:,} | {accepted:,} | '
                     f'${row["saved"]} | {waits} | {row["player"]} |')
    return f"""# P02 · X3 USA · Why display 734 skips the player and 828 keeps it

The original saved state leads to **14 held requests before display
835**. The first one is at 734. Display 828 begins with the same
pending byte at H0, yet admits another player update. The difference
comes from when the interrupted instruction writes to memory.

The [predictor](../../../tools/parity/native_x3_frost_carry.py) starts
with the [suspended opcode and active HDMA](p02-frost-origin.md).
All interrupt PCs, pending bits, transfer lengths, device costs, waits
and callbacks through 835 are outputs of that run. The recording
supplies only its initial state and P1 controls. It does not supply
a later memory sample, a starting point near 733 or a measured budget.

## What to compare in XSharp

Compare in execution order. Times are elapsed master clocks from that
display's V225 H0, with refresh. Admission is $00:8108, player is
$00:9C54 and inspection is $00:8131, immediately after the acknowledge
store or on returning to the same instruction. A dash means no call.

| Display | Saved PC | NMI | RTI | Admission | Player | Inspection | DMA bytes |
|---:|---|---:|---:|---:|---:|---:|---:|
{chr(10).join(calls)}

1. At 733 the normal service starts at +122. It transfers 544 bytes
   with 4,376 clocks of DMA. The task takes the player path. Its
   [sprite submission](../native-code/x3/x3-shared-00dd55.md) costs
   8,899 CX4 ticks. Page and command polls require 6 and 135 reads
   including the successful ones.
2. H0 interrupts the status read with eight usable clocks to go.
   NMI is masked. The [wrapper](../native-code/x3/x3-service-7e26a0.md)
   restores the control byte, then returns. The CPU samples before the
   last eight clocks of RTL, completes the instruction and stacks
   $03:8DF0. That leaves $09CE at $FF. The vector starts 1,480 + 94
   usable clocks after H0, plus one refresh. Controller history
   advances after 20 busy retries even though the handler skips DMA.
3. RTI restores P=$B5 and S=$0134. The first instruction after it
   is the consumer at +5,486. Run the remaining task and acknowledge
   the post at +8,054. There is no player call on 734. At 735 expect
   eight transfers of 544, 96, 512, 512 and four times 64 bytes.
   The next command costs 8,901 ticks with 17 and 135 reads.
4. At 828, `STZ $09CE` started 16 clocks before H0. Memory at H0
   still has $FF. The S-CPU samples the edge at +8, finishes the
   store at +16 and stacks $00:8131. That handler sees zero. The
   resumed task inspects the newly posted request, later clears it
   and reaches the same instruction again. Counting every nonzero
   H0 sample as an update loss misclassifies this case.

## CPU sites and boundary checks

File offsets use the headerless USA LoROM. The active code in bank
$7E comes from the corresponding source in bank zero.

| File | SNES source → execution | Decoded instruction | Check |
|---|---|---|---|
| $005794 | $00:D794 → $7E:26C4 | `STA $004200` | Keep automatic pad read, mask NMI before submission. |
| $0057B5 | $00:D7B5 → $7E:26E5 | `LDA $007F5E` | Read status in M8. Bit 6 controls another 78-clock retry. |
| $0057C1 | $00:D7C1 → $7E:26F1 | `STA $4200` | DB=$06. The final write restores the shadow after this instruction's interrupt test. |
| $0057C4 | $00:D7C4 → $7E:26F4 | `RTL` | Pop PC and bank in 44 clocks. The pending interrupt stacks the restored target. |
| $018DF0 | $03:8DF0 | `JSL $04DA7E` | Run after RTI with M8 and X8. |
| $00012E | $00:812E | `STZ $09CE` | With M8, clear only the request byte. |
| $000131 | $00:8131 | `LDA $30,X` | Re-enter with P=$37, S=$0138 and X=$60 at 828. |

The table uses usable CPU time from the new V225 H0. The first interval
describes the instruction in progress when BizHawk samples memory. The
test column marks interrupt sampling before the final bus cycle. The
accepted column marks the end of that cycle. The NMI callback follows
94 clocks later plus intervening refresh. Busy counts cover the held
path only. Compare the [previous disjoint measurements](p02-frost-list-interrupts.md)
for instruction widths, actor owners and per-vector registers.

| Display | At H0 | Interval | Last instruction | Test | Accepted | Saved PC | Busy | Player calls |
|---:|---|---:|---|---:|---:|---|---:|---:|
{chr(10).join(edges)}

The list builder accounts for nine holds and the masked command for
five. Across the 15 in-task vectors, the first instruction crossing
the display edge and the last instruction before entry can differ.
Preserve the CPU stack, widths, live slot, poll and instruction in
flight. A callback after H0 may belong to the new display even if the
CPU has yet to enter NMI.

## Divider phase shared with X2

The Linux 2.11 module's HitachiDSP starts at guest offset $52B878.
Its 64-bit frequency and signed clock are at $5AD970 and $5AD978.
`HitachiDSP::step` at module +$192950 credits each device step by
21,477,272. The [CPU clock](https://github.com/TASEmulators/BizHawk/blob/2.11/waterbox/bsnescore/bsnes/sfc/cpu/timing.cpp)
charges the device **before** its two-clock substeps. At the saved
opcode the device has already been charged to two clocks beyond H0.
Adding 20,000,000 times that advanced counter to its signed clock
gives a multiple of 21,477,272. The secondary CPU debit is later.

For absolute positions A and B, count device steps as
`ceil(B × 20000000 / 21477272) − ceil(A × 20000000 / 21477272)`.
Use the page retirement line plus the current CPU step's unfinished
part for A. Use the corresponding command line with its own step
correction for B. The count must strictly exceed the submitted work.
This also resolves fractional cases in X2. As an adjacent control,
with a trigger at 138 and 8,889 ticks, page line origin 3,617,066,332
gives seven lines and 9,546 debited master clocks. A shift of just two master clocks
to 3,617,066,334 gives eight lines. Without a known origin the conservative
[clock calculator](../../../tools/parity/native_x3_poll_clock.py)
continues to reject ambiguous cases. X1 uses a different cartridge.

## Evidence and remaining work

- {data["callbacks"]:,} execution callbacks per mode match in order
  with exact PC, master time, beam, A, X, Y, P, D, DB and S.
  Check the saved PC and P separately at every vector. The next
  ordinary wait predicts $00:8106 at +126 on 836.
- {data["transfers"]:,} DMA starts and {data["payload"]:,} payload
  bytes agree in length, strobe site and time. The check never exports
  a transfer body. All {data["lowBytes"]:,} low-WRAM bytes agree across
  836 observations including the embedded state.
- The two muted Linux BizHawk sessions agree on the memory domains
  and {data["checkpoints"]} selected native images within this prefix.
  These checks are internal to the original. Waterbox and X11 warnings
  remain recorded in private logs. A later display, a different ROM
  revision or a Windows render needs its own check.
- XSharp's [managed timing controls](p02-frost-engine.md) exercise
  narrower paths. Compare the full CPU budget, including earlier
  owner work and the transfer queue, before interpreting a difference
  as a missed weapon tick. Neither this calculation nor the image
  repeatability checks establish full engine parity.

Use `python -B tools/parity/native_x3_frost_carry.py` to check the
[receipt](p02-frost-carry.json), the two windows and the earlier
independent observations. With Python 3.14 and the private folders
from the [origin study](p02-frost-origin.md), add `--pair PAIR
--reference-dir ROOT`. Add `--write` to regenerate. The optional
[continuous regression](../../../tools/parity/test_x3_frost_carry.py)
uses `XSHARP_TEST_ROM_X3`, `XSHARP_TEST_X3_FROST_PAIR` and
`XSHARP_TEST_X3_CAPTURES`. All raw material stays outside Git.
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
    print("Checked the X3 USA task through 835 and its next vector.")


if __name__ == "__main__":
    main()
