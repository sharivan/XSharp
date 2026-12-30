"""P01. Reconstruct the first 24 X2 USA NMI entries from the CPU loop and external poll counts."""
import argparse
import csv
import json
from collections import Counter
from dataclasses import dataclass, field
from pathlib import Path

import linux_x2_moth_entry as moth

from linux_movie_audit import require
from linux_x2_moth_entry import vblank_phase, VECTOR, RTI, ADMIT
from native_x3_poll_clock import held, dma_cost, USABLE

live = moth.live
DEST = live.DEST / "p01-moth-transfer"
BUDGET = 262*USABLE
# One normal and one individually stepped route, each independently tied to its longer pair.
ROUTES = {"MN": "normal", "MB": "paused-a"}
for key in ROUTES:
    live.MOVIES[key+"T"] = ("X2", live.MOVIES[key][1], ((1, 24),))
    live.SITES[key+"T"] = moth.SITES


def structure(rows):
    """Keep wait counts and block lengths. Drop timestamps and interrupt positions."""
    polls, sizes, ready = {pc: [] for pc in (0x83EB, 0x83FB, 0x8447)}, [], []
    attempts = writes = 0
    last = None
    pc = None
    for pc, _, count, _ in rows:
        require(count > 0, "Empty CPU observation")
        if pc == ADMIT:
            break
        if pc in polls:
            require(last in (None, pc), "Unexpected second poll loop")
            last = pc
            attempts += count
        elif pc in (0x83F0, 0x8404, 0x844C) and attempts:
            require(last == {0x83F0: 0x83EB, 0x8404: 0x83FB, 0x844C: 0x8447}[pc], "Wrong wait exit")
            polls[last].append(attempts)
            last = None
            attempts = 0
        elif pc == 0x837B:
            ready.append(0)
        elif pc == 0x83C5:
            require(ready, "Readiness outside the calling sequence")
            ready[-1] += count
        if pc == 0x83F8:
            writes += count
        elif pc == 0x83D0:
            sizes.append(0)
        elif pc == 0x83FB and writes:
            if sizes:
                sizes[-1] = writes
            writes = 0
    require(pc == ADMIT and not attempts and not writes and len(sizes) == 3 and all(sizes)
            and len(ready) == 2 and all(ready), "Unexpected loader structure")
    return polls, sizes, ready


@dataclass
class Transfer:
    """Count CPU work with DRAM refresh removed. Only the next NMI can interrupt a short step."""
    initial: dict
    ticks: int = 0
    events: list = field(default_factory=list)
    interrupts: list = field(default_factory=list)
    retries: Counter = field(default_factory=Counter)

    def __post_init__(self):
        self.phase = vblank_phase(1, self.initial["cycles"])
        self.boundary = 0
        self.current = self.phase

    def stamp(self):
        # A just-serviced edge already belongs to the preceding V225 interval.
        elapsed = self.ticks-self.boundary
        phase = self.phase
        if elapsed < 0:
            phase = self.current
            elapsed += BUDGET-4*int(phase.odd)
        short = int(phase.odd and elapsed >= 16*USABLE-4)
        lines, h = divmod(elapsed+4*short, USABLE)
        origin = phase.origin+lines*1364-4*short
        return origin+h+40*int(h >= 538-origin%8)

    def mark(self, pc):
        time = self.stamp()
        if self.events and self.events[-1][0] == pc:
            self.events[-1][1] = time
            self.events[-1][2] += 1
        else:
            self.events.append([pc, time, 1, time])

    def quiet(self, cost):
        self.ticks += cost
        require(self.ticks <= self.boundary+6, "Unexpected interrupt in a closed instruction range")

    def step(self, cost, last, next_pc):
        self.ticks += cost
        if self.ticks-last < self.boundary+6:
            return
        offset = self.ticks-self.boundary
        require(6 <= offset < 60, "Unsupported late interrupt")
        if next_pc not in (0x83DF, 0x83EB, 0x83EE, 0x83CA, 0x8100, 0x8103):
            raise ValueError(f"Unexpected edge before ${next_pc:04X}")
        self.ticks += 94
        self.mark(VECTOR)
        normal = next_pc in (0x8100, 0x8103)
        if normal:
            require(len(self.interrupts) == 23, "Early normal post")
            dma = dma_cost(self.stamp(), [(94+1436, 8, 544)])
            self.ticks += 1436+dma+5956
        else:
            clocks, attempts = held(self.phase, offset)
            self.retries[attempts] += 1
            self.ticks += clocks-94-52
        self.mark(RTI)
        self.interrupts.append((next_pc, self.events[-2][1], self.events[-1][1]))
        self.ticks += 52
        self.current = self.phase
        self.boundary += BUDGET-4*int(self.phase.odd)
        self.phase = self.phase.at(self.phase.display+1)

    def data(self, count, y, waits, primed):
        require(0 < count <= 65535 and 0 <= y < 0x8000, "Invalid remaining work")
        for k in range(count):
            if not k and primed:
                self.mark(0x83D0)
                self.quiet(48+14+22+20+16+22+22)
                y += 1
            else:
                self.quiet(20+48+14)
                y += 1
                if y == 0x8000:
                    y = 0
                    self.quiet(16)
                    self.mark(0x83E5)
                    self.quiet(24+38)
                else:
                    self.quiet(22)
                self.quiet(20)
                attempts = next(waits, 0)
                require(0 < attempts <= 65535, "Missing data poll")
                for attempt in range(attempts):
                    self.mark(0x83EB)
                    self.step(30, 6, 0x83EE)
                    if attempt+1 < attempts:
                        self.step(22, 6, 0x83EB)
                    else:
                        self.quiet(16)
                self.mark(0x83F0)
                self.quiet(14+22)
            self.mark(0x83F3)
            self.quiet(36+22)
            self.mark(0x83F8)
            self.quiet(14+(22 if k+1 < count else 16))
        return y

    def enter_mode(self):
        self.mark(0x837B)
        self.quiet(24+22+24+32+14+32+14+48+24+14+24+32+22+40+14+16+24)
        self.mark(0x83A0)
        self.quiet(14+16+24+32*(38+14+22)-6+32+32+40)
        self.mark(0x83B6)
        self.quiet(30+16)

    def mode(self, attempts):
        self.enter_mode()
        for k in range(attempts):
            self.mark(0x83BB)
            self.quiet(24+30+22+24)
            self.mark(0x83C5)
            self.step(36, 6, 0x83C8)
            self.step(22, 6, 0x83CA)
            self.quiet(22 if k+1 < attempts else 16)
        self.mark(0x83CC)
        self.quiet(16+22)

    def wait(self, pc, count):
        for j in range(count):
            self.mark(pc)
            self.quiet(30+(22 if j+1 < count else 16))

    def submit_header(self):
        self.mark(0x8404)
        self.quiet(22+3*(48+20+14+22)+14+48)
        self.mark(0x8429)
        self.quiet(30+14+22+20+30+24+16+14+30+16+28+30)

    def header(self, attempts, terminal):
        self.submit_header()
        self.wait(0x8447, attempts)
        self.mark(0x844C)
        if terminal:
            self.quiet(16+22+16+40)
            self.mark(0x8456)
        else:
            self.quiet(22)

    def schedule(self):
        # RTS to $963E, JSR $815F, publish a one-scan suspension.
        self.quiet(42+46+22*3+22+22+24+22+24+38+14+38)
        self.mark(0x817C)
        self.quiet(22)
        self.mark(0x817E)
        self.quiet(22+14+14+16+14+16)
        for k in range(6):
            self.mark(0x811F)
            self.quiet(16+16+22+30+16+16+16+22+14+14+16+14+16 if k < 5 else 22)
        self.mark(0x812B)
        self.quiet(32+30+16+16+16+24+22+24+14+22)
        require(len(self.interrupts) == 23, "Unexpected number of held posts")
        while len(self.interrupts) < 24:
            self.step(32, 8, 0x8103)
            # BEQ still sees the restored Z. It takes the branch even if LDA was interrupted.
            during_load = len(self.interrupts) == 24
            self.step(22, 6, 0x8100)
            if during_load:
                break
        self.quiet(32+16)
        self.mark(ADMIT)

    def simulate(self, polls, sizes, ready):
        waits, ends, heads = (iter(polls[k]) for k in (0x83EB, 0x83FB, 0x8447))
        require(len(polls[0x83EB]) == self.initial["x"] + sum(sizes) - len(sizes)
                and len(polls[0x83FB]) == 4 and len(polls[0x8447]) == 6, "Inconsistent count and wait totals")
        # Conditional entry at the BNE operand. The residual is independently checked at the first vector.
        self.step(20, 6, 0x83DF)
        self.data(self.initial['x'], self.initial['y'], waits, False)
        self.wait(0x83FB, next(ends))
        self.quiet(16+16)
        self.header(next(heads), True)
        for index, group in enumerate((sizes[:2], sizes[2:])):
            # First advance to the next dependency. Then return through $849C to the head.
            self.quiet(42+28+14+22+32+16)
            self.quiet(16+22+16+46 if not index else 22+42+28+40+16+24)
            self.mode(ready[index])
            for count in group:
                self.header(next(heads), False)
                # No observed bank rollover on these later runs. The cursor value has no other timing effect.
                self.data(count, 0, waits, True)
                self.wait(0x83FB, next(ends))
                self.quiet(16+16)
            self.header(next(heads), True)
        self.schedule()
        require(all(next(it, None) is None for it in (waits, ends, heads)), "Spare waits")
        return self



SITES = (0x83F8, 0x83EB, 0x83E5, 0x83FB, 0x83B6, 0x83BB, 0x83C5, 0x83CC, 0x83D0, 0x8404, 0x8447, 0x844C, 0x8456,
         0x83F0, 0x83F3, 0x817C, 0x817E, 0x8105, 0x811F, 0x812B,
         0x837B, 0x8429, 0x83A0, 0x7E2000, 0x7E2042)
CLOCKS = r"""
local times=assert(io.open(out.."counts.csv","w"))
times:write("pc,cycles,count,first\n")
local last,first,count,stamp=nil,nil,0,nil
local function output()
 if last~=nil then times:write(string.format("%d,%d,%d,%d\n",last,stamp,count,first)) end
end
local function attach(pc)
 local id=event.on_bus_exec(function()
  if pc~=last then
   output()
   count=0
   last=pc
   first=emu.totalexecutedcycles()
  end
  count=count+1
  stamp=emu.totalexecutedcycles()
 end,pc,"CPU clock","System Bus")
 assert(id and #id>1)
 ids[#ids+1]=id
end
for _,site in ipairs({@POINTS@}) do attach(site) end
"""

def script(folder, key, mode):
    text = live.script(folder, key+"T", mode)
    extra = CLOCKS.replace("@POINTS@", ",".join(hex(n) for n in SITES))
    for before, after in (("local function sample(i)", extra+"local function sample(i)"),
                          ("records:close()", "output()\ntimes:close()\nrecords:close()")):
        require(text.count(before) == 1, "Review the shared field instrumentation")
        text = text.replace(before, after)
    return text


def capture(base, emulator, movies, rom, cx4):
    base.mkdir(mode=0o700, parents=True, exist_ok=False)
    for key, mode in ROUTES.items():
        folder = base/key
        movie = movies/live.MOVIES[key][1]
        ref = live.reference(key)
        require(live.digest(movie).upper() == ref["movie_sha256"] and
                live.audit.inspect(movie, rom, cx4) == ("X2", ref["inputs"]), "Different movie or game")
        live.audit.capture(folder, emulator, movie, rom, cx4, "X2", mode, 900,
                           script_text=script(folder, key, mode))


def observations(path):
    with path.open("r", encoding="ascii", newline="") as stream:
        reader = csv.reader(stream)
        require(next(reader, None) == ["pc", "cycles", "count", "first"], "Wrong clock columns")
        rows = [list(map(int, row)) for row in reader]
    previous = -1
    for pc, end, count, first in rows:
        require(pc in SITES and previous < first <= end and 1 <= count <= 65535
                and (first == end) == (count == 1), "Unexpected grouped CPU observation")
        previous = end
    return rows


def analyze(initial, rows, events):
    polls, sizes, ready = structure(rows)
    p = Transfer(initial).simulate(polls, sizes, ready)
    require(p.events[-1][0] == ADMIT and rows[:len(p.events)] == p.events,
            "Predicted CPU callbacks differ before admission")
    pcs = Counter()
    for frame, (pc, vector, rti) in enumerate(p.interrupts, 1):
        first = live.single(events, frame, VECTOR)
        last = live.single(events, frame, RTI)
        require((first["stacked"], first["cycles"], last["cycles"]) == (pc, vector, rti)
                and bool(first["post"]) == (frame < 24), f"Wrong handler at {frame}")
        pcs[f"{pc:04X}"] += 1
    require(live.single(events, 24, ADMIT)["cycles"] == p.events[-1][1], "Different first admission")
    return dict(groups=len(p.events), callbacks=sum(e[2] for e in p.events),
                polls={f"{k:04X}": sum(v) for k, v in polls.items()}, modes=sum(ready), written=sum(sizes)+initial["x"],
                controllers={str(k): v for k, v in sorted(p.retries.items())}, returns=dict(sorted(pcs.items())),
                through=p.phase.display-1, elapsed=p.events[-1][1]-initial["cycles"], work=p.ticks)


def evidence(base, pairs, root):
    existing = json.loads(moth.DEST.with_suffix(".json").read_bytes())
    moth.verify(existing)
    groups, collected, warnings = {}, {}, {}
    for key, mode in ROUTES.items():
        folder = base/key
        wram = (root/Path(live.MOVIES[key][1]).stem/"scene-memory.bin").read_bytes()
        run = live.validate(folder, key+"T", mode, wram)
        warnings[key] = run["warnings"]
        pair = pairs/key/mode
        baseline = live.validate(pair, key, mode, wram, checkpoints=moth.SCREENS)
        require(all(run[k] == baseline[k] == existing["cases"][key]["proof"][k] for k in ("module", "emulator"))
                and [r for r in baseline["events"] if r["frame"] <= 24] == run["events"],
                "Additional callbacks changed the longer replay")
        ports = moth.writes(pair/"ports.csv")
        moth.clock(ports[0], baseline["events"], ports[1:])
        rows = observations(folder/"counts.csv")
        groups[key] = analyze(ports[0], rows, run["events"])
        collected[key] = (run["events"], run["states"], run["domains"], run["screens"], rows)
    require(collected["MN"] == collected["MB"] and groups["MN"] == groups["MB"], "Early route discrepancy")
    proof = existing["cases"]["MN"]["proof"]
    return dict(schema=1, rom=existing["rom"], emulator=proof["emulator"], module=proof["module"],
                warnings=warnings, pairs=len(collected["MN"][3]), **groups["MN"])


def verify(data):
    existing = json.loads(moth.DEST.with_suffix(".json").read_bytes())
    moth.verify(existing)
    require(data["schema"] == 1 and data["rom"] == existing["rom"], "Different revision")
    for key in ROUTES:
        proof = existing["cases"][key]["proof"]
        require(all(data[k] == proof[k] for k in ("module", "emulator")), "Different core build")
        require(data["warnings"][key] == proof["warnings"][live.MODES.index(ROUTES[key])],
                "Review the warnings from this playback")
    require(data["pairs"] == data["through"] == 24 and data["groups"] == 34983
            and data["callbacks"] == 129498, "Missing callback groups")
    require(data["polls"] == {"83EB": 102606, "83FB": 60, "8447": 137}
            and data["modes"] == 906 and data["written"] == 8265, "Changed transfer structure")
    require(data["returns"] == {"8103": 1, "83CA": 1, "83DF": 1, "83EB": 11, "83EE": 10}
            and sum(data["returns"].values()) == data["through"], "Interrupted instruction changed")
    require(data["controllers"] == {"42": 2, "43": 6, "44": 7, "45": 6, "46": 2}
            and sum(data["controllers"].values()) == data["through"]-1, "Different controller waits")
    require(data["work"] == 7990384 and data["elapsed"] == data["work"]+40*(23*262+9),
            "Different first admission clock")


def render(data):
    verify(data)
    return f"""# P01 · From the active X2 Moth transfer to the first admitted task

Start from the [initial CPU and beam state](p01-moth-entry.md). Keep
the pending post through **23** interrupts. At the next one the CPU
stacks `$00:8103`, executes a normal handler with one 544-byte transfer
and reaches `$00:8105`. Both Moth entrances give the same result.

The test supplies the remaining branch time, lengths and the number of
poll attempts for each external comparison. It computes interrupt
positions and times separately. The supplied attempt counts still
depend on device response, including any time the CPU spent inside an
interrupt. The separate [receiver model](p01-moth-receiver.md)
now predicts those responses directly from the saved state through
the first terminal header. The [two remaining mode changes](p01-moth-modes.md)
extend the independent prediction to admission. The supplied counts
remain a separate cross-check here.

## Inputs to the clock

- The first callback places the entry 114 master clocks after the
  starting observation. The native interrupt and long jump take 94.
  The residual **20** clocks of the already executing `BNE` are thus
  a measured entrance condition. The first vector is a calibration
  check. The 23 following vector times and all 24 RTIs are comparisons.
- The clock reads the initial X count and Y cursor. For later blocks it
  takes lengths and per-comparison attempt counts from grouped CPU
  visits. It discards absolute hook times and interrupt markers from
  that input. A poll interrupted between `CMP` and `BNE` contributes
  to one logical comparison even if it spans two display samples.
- The additional hooks group consecutive calls by PC and retain only
  the first and last clocks and the number of visits per group. They
  never read the transfer data. Ordinary state, register and image
  checks run separately. All **{data['groups']:,} groups** up to and
  including the first admission agree in both captures. These represent
  {data['callbacks']:,} hook invocations per route. Interior timestamps
  of repeated instructions are not individual comparisons.

## Instruction and clock rules

[Transfer control](../native-code/x2/x2-service-008457.md) runs with
direct page zero and DBR six. In bank zero the LoROM offset for these
sites is the low word minus `$8000`. The table gives intrinsic master
clocks before refresh or interruption.

| PC | File | Execution rule | Clocks |
| --- | --- | --- | ---: |
| `$00:83DF` | `$0003DF` | `XBA`, long indexed read, `INY`, taken `BPL`, `XBA`. A8 and X16. A cursor wrap resets Y and increments the bank byte. | 124, or 180 at rollover |
| `$00:83EB` | `$0003EB` | `CMP $2140` tests the sequence. `BNE` repeats while Z is clear. | 52 on a retry, 46 on success |
| `$00:83F0` | `$0003F0` | `INC A`, `REP #$20`, word store at `$83F3` and `SEP #$20`. X stays 16 bits. | 94 |
| `$00:83F8` | `$0003F8` | `DEX` and `BNE`. At zero compare the last sequence at `$83FB`. | 36 taken, 30 at zero |
| `$00:83BB` | `$0003BB` | Submit mode, widen A, compare at `$83C5`, narrow A, retry on mismatch. | 180 on a retry |
| `$00:8404` | `$000404` | Count and destination, with the header token on the stack. The observed headers do not straddle a bank. | 670 to `$8447` |
| `$00:844C` | `$00044C` | `BVS` selects a nonempty block with a primed first write. The other path narrows both widths and returns. | 22 to `$83D0`, 94 to `$8456` |

There is one cursor rollover in the initial block. The full path has
{data['written']:,} word stores, {data['polls']['83EB']:,} sequence
comparisons, {data['polls']['83FB']} final comparisons,
{data['polls']['8447']} header comparisons and {data['modes']}
readiness comparisons. Polling at a fixed cost per store loses both
the return PC and the phase.

## Interrupts and handoff

The model uses 1,324 available clocks per ordinary line and removes
four on scanline 240 of each odd field. It restores 40 master clocks
for each crossed refresh at H = 538 minus the line origin modulo eight. Test the
pending interrupt **before the last CPU cycle** from H6. For a
taken branch the final cycle costs six. The readiness compare can
also be interrupted after `SEP` at `$00:83CA`.

The held handler samples the auto-read flag at a fixed instruction
offset. The first divider edge is the first multiple of 256 at or
after H130. Ready follows 33 half-periods of 128 clocks later.
Each failed check adds 66 clocks. Counts range from 42 through 46
retries over the 23 held posts. Those waits follow the absolute
beam without controller timestamps.

The dependent return at `$00:8498` advances to the next entry, then
returns through `$00:849C` to the head. The last return reaches the
[task yield](../native-code/x2/x2-life-cycle.md) at `$00:963E`.
The [scheduler](../native-code/x2/x2-boot-scheduler.md) saves a
one-scan suspension, advances past five empty slots and tests the
sixth descriptor at `$00:811F`. `STZ $09CE` at `$00:812B` clears
the old post. The idle loop alternates a 32-clock load with a
22-clock taken branch. At 24 the interrupted branch still uses the
old Z flag. It takes a further load and untaken branch to admit work.

The total from the starting sample to the first `INC $09CB` is
**{data['elapsed']:,} master clocks**. CPU, handler and DMA work
account for {data['work']:,}. The other {data['elapsed']-data['work']:,}
are 6,035 refresh stalls. The following [READY setup and repeated
passes](p01-moth-entry.md) are now timed [through player entry](p01-moth-ready.md). This control is specific to X2 USA. The [Frost Shield
clock](p02-frost-clock.md) shares the ordinary inhibited-handler
timing model in X3. The games have different scheduler addresses.

## Reproduction

Run `python3 -B tools/parity/native_x2_moth_transfer.py` for the
[aggregate check](p01-moth-transfer.json). To repeat the clock
comparison provide `--private DIR --moth-pairs PAIRS --reference-dir
ROOT`. PAIRS and ROOT are the private input directories from the
[longer Moth control](p01-moth-entry.md). DIR holds `MN` in normal
mode and `MB` individually advanced. The common beam and RAM rows
must also agree with the longer controls. The two additional runs
agree on 24 image pairs, all domains and the grouped callbacks.

To make the two short runs in a new directory, also supply
`--capture --emulator EXE --movies FOLDER --rom SFC --cx4 FIRMWARE`.
Use `--write` only with the complete evidence to regenerate both
public files. The receipt includes the playback warnings and build
identifiers. Keep all captures and input files outside Git.
"""


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    for name in ("private", "moth-pairs", "reference-dir", "emulator", "movies", "rom", "cx4"):
        parser.add_argument("--"+name, type=Path)
    parser.add_argument("--write", action="store_true")
    parser.add_argument("--capture", action="store_true")
    opt = parser.parse_args()
    path = DEST.with_suffix(".json")
    if not opt.private:
        require(not (opt.write or opt.capture or opt.moth_pairs or opt.reference_dir),
                "Require both private directories and the references for regeneration")
        data = json.loads(path.read_bytes())
    else:
        base = opt.private.resolve()
        require(not any((p/".git").exists() for p in (base, *base.parents)), "Use a private directory")
        require(opt.moth_pairs and opt.reference_dir, "Supply the longer pair and reference directory")
        if opt.capture:
            require(all((opt.emulator, opt.movies, opt.rom, opt.cx4)), "Incomplete capture options")
            capture(base, opt.emulator, opt.movies, opt.rom, opt.cx4)
        data = evidence(base, opt.moth_pairs, opt.reference_dir)
    for target, text in ((path, json.dumps(data, indent=2)+"\n"), (DEST.with_suffix(".md"), render(data))):
        if opt.write:
            target.write_text(text, encoding="utf-8", newline="\n")
        else:
            require(target.read_text(encoding="utf-8") == text, f"Stale {target.name}")
    print("Checked both Moth routes through the first normal admission.")


if __name__ == "__main__":
    main()
