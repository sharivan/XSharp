"""P01. Predict the X2 USA active block from a BSNESv115+ Waterbox clock and receiver phase."""
import argparse
from collections import Counter
from dataclasses import dataclass
from hashlib import sha256
import io
import json
from pathlib import Path
from struct import unpack_from
from zipfile import ZipFile

from linux_movie_audit import require
import native_x2_moth_transfer as cpu

moth, live = cpu.moth, cpu.live
DEST = live.DEST / "p01-moth-receiver"
MODULE = "9FC01812443F81AC04521788AC5DEC33FCC17F9E3B754DC49D9A347D75F67016"
BLOCK = b"ActivatedMemoryBlock"
PAGE = 4096
HOST = 0x36F00000000
LIMIT = 0xC568
INVISIBLE = 0x210
SMP, CPU, COUNTER = 0x22D0E0, 0x5AE3F0, 0x5CE498


def pages(data, wanted):
    """Read specific dirty pages from this host layout. No fallback to a raw file offset."""
    require(data.startswith(b"ActivatedWaterboxHost_v1"), "Wrong Waterbox host version")
    pos = data.find(BLOCK, 0, 1024)
    require(pos >= 0, "Missing Waterbox memory block")
    pos += len(BLOCK)+32
    require(len(data) >= pos+16+2*LIMIT and unpack_from("<QQ", data, pos) == (HOST, LIMIT*PAGE),
            "Unexpected Waterbox address range")
    pos += 16
    status = data[pos:pos+LIMIT]
    dirty = data[pos+LIMIT:pos+2*LIMIT]
    pos += 2*LIMIT
    require(set(dirty) <= {0, 1}, "Bad dirty-page map")
    result = {}
    for page in wanted:
        require(0 <= page < INVISIBLE or INVISIBLE < page <= COUNTER//PAGE, "Unsupported page")
        require(dirty[page] and status[page] == 2, "Missing state page")
        slot = sum(dirty[:page])-int(page > INVISIBLE and dirty[INVISIBLE])
        start = pos+slot*PAGE
        require(start+PAGE <= len(data), "Missing visible page")
        result[page] = memoryview(data)[start:start+PAGE]
    return result


@dataclass(frozen=True)
class Seed:
    origin: int
    remaining: int
    cursor: int
    sequence: int
    cpu_rate: int
    receiver_rate: int
    clock: int

    @property
    def debt(self):
        # The counter is updated by stepOnce. Debit the SMP only after the
        # entire group of two-clock CPU substeps has finished.
        candidates = [n for n in range(0, 13, 2)
                      if not ((self.origin-n)*self.receiver_rate+self.clock) % self.cpu_rate]
        require(len(candidates) == 1, "No unique in-flight CPU group")
        return candidates[0]


def decode(data):
    selected = pages(data, {SMP//PAGE, CPU//PAGE, COUNTER//PAGE})

    def field(addr, size, signed=False):
        page, pos = divmod(addr, PAGE)
        return int.from_bytes(selected[page][pos:pos+size], "little", signed=signed)

    seed = Seed(field(COUNTER, 8), field(CPU+14, 2), field(CPU+16, 2), field(SMP+11, 1),
                field(CPU+0x48, 8), field(SMP+0x20, 8), field(SMP+0x28, 8, True))
    require(field(CPU+8, 3) == 0x83FA and field(CPU+0x28, 3) == 0x83F9 and field(CPU+20, 2) == 0x135,
            "Expected a saved BNE in the active transfer")
    require(field(SMP+8, 2) == 0x720 and field(SMP+0x80, 3) == 0 and field(SMP+0x84, 1) == seed.sequence
            and field(SMP+0x78, 1) == (seed.sequence+1) % 256, "Expected the pending port compare")
    require((seed.cpu_rate, seed.receiver_rate) == (21477272, 2050560) and seed.clock >= 0 and seed.debt == 2,
            "Unexpected clock convention")
    return seed


def device_phase(data, origin, ahead):
    """HitachiDSP::step adds CPU Hz at +0x82100. CPU::step debits before stepOnce."""
    addr = 0x52B878+0x82100
    page, pos = divmod(addr, PAGE)
    source = pages(data, {page})[page]
    rate, clock = unpack_from("<Qq", source, pos-8)
    require(rate == 20000000 and 0 <= ahead <= 10 and not ahead % 2 and
            not (clock+(origin+ahead)*rate) % 21477272, "Inconsistent CX4 divider")
    return clock


def cpu_page(data):
    """Use the pinned Waterbox layout. The four live thread pages end at the thread set."""
    pos = data.index(BLOCK, 0, 1024)+len(BLOCK)+32+16
    flags, dirty = data[pos:pos+LIMIT], data[pos+LIMIT:pos+2*LIMIT]
    visible = pos+2*LIMIT
    slots = [i for i in range(visible, len(data), PAGE) if data.startswith(b"GuestThreadSet", i)]
    require(len(slots) == 1 and slots[0] >= visible+4*PAGE, "Missing guest thread records")
    active = [i for i in range(0xA468, len(dirty)) if dirty[i]]
    require(active == [0xA674, 0xA680, 0xA68C, 0xA698] and all(flags[i] == 5 for i in active),
            "Unexpected guest thread stack pages")
    return data[slots[0]-4*PAGE:slots[0]-3*PAGE]


def trailing_fetch(page, debt):
    """Elapsed master clocks on this slow opcode fetch, saved after the bus read."""
    require(len(page) == PAGE and debt in (2, 4), "Unreviewed CPU substep")
    for offset, ret in ((0xEC8, 0x10EBB8), (0xF28, 0x11EB17)):
        require(int.from_bytes(page[offset:offset+8], "little") == HOST+ret,
                "Expected the trailing half of the saved opcode fetch")
    return 4+debt


def read_state(movie, key):
    return read_verified_state(movie, live.reference(key)["movie_sha256"])


def read_verified_state(movie, digest):
    """Verify the whole archive against the private scene catalogue before opening it."""
    require(sha256(movie.read_bytes()).hexdigest().upper() == digest.upper(), "Unexpected movie")
    from compression import zstd
    with ZipFile(movie) as archive:
        row = archive.getinfo("Core.bin.zst")
        require(0 < row.file_size < 2**20, "Unexpected state size")
        with zstd.ZstdFile(io.BytesIO(archive.read(row))) as stream:
            data = stream.read(2**20)
    require(len(data) < 2**20, "Unsupported state layout")
    return data


def read_seed(movie, key):
    return decode(read_state(movie, key))


def next_poll(ack, write, tick):
    """All arguments use a common integer clock. Ties select the CPU's new request."""
    candidate, period = ack+7*tick, 16*tick
    wait = max(0, (write-candidate+period-1)//period)
    return candidate+wait*period, wait


def acknowledged(strobe, ack):
    """The receiver yields to the CPU before publishing at equality."""
    return strobe > ack


@dataclass
class Receiver:
    seed: Seed
    at: int
    y: int

    @classmethod
    def start(cls, seed, debit=True):
        return cls(seed, seed.clock-(seed.debt if debit else 0)*seed.receiver_rate, seed.sequence)

    def respond(self, terminal=False):
        self.y = (self.y+1) % 256
        # $071D is suspended at the first half of the port read. A Y
        # rollover replaces the taken BNE with the pointer increment.
        self.at += self.seed.cpu_rate*((129 if terminal else 65)+4*int(not self.y))
        return self.at

    def submit(self, write):
        self.at, skipped = next_poll(self.at, write*self.seed.receiver_rate, self.seed.cpu_rate)
        return skipped


class Active(cpu.Transfer):
    """No callback clocks, attempts, branch results or transfer contents as inputs."""

    def offset(self, plus):
        self.ticks += plus
        stamp = self.stamp()-self.initial["cycles"]
        self.ticks -= plus
        return stamp

    def sample(self, pc, ack, receiver_rate):
        for attempt in range(1, 100):
            self.mark(pc)
            success = acknowledged(self.offset(26)*receiver_rate, ack)
            if pc == 0x83EB:
                # Capture Z *before* invoking a possible interrupt on CMP.
                self.step(30, 6, 0x83EE)
                if success:
                    self.quiet(16)
                else:
                    self.step(22, 6, 0x83EB)
            else:
                self.quiet(46 if success else 52)
            if success:
                return attempt
        raise ValueError("Unbounded comparison loop")

    def run_block(self, seed, debit=True):
        require(self.initial["cycles"] == seed.origin and 0 < seed.remaining < 65536
                and 0 <= seed.cursor < 0x8000, "Wrong active block")
        device = Receiver.start(seed, debit)
        self.step(22-seed.debt, 6, 0x83DF)
        polls, missed = [], Counter()
        cursor = seed.cursor
        for index in range(seed.remaining):
            self.quiet(20+48+14)
            cursor += 1
            if cursor == 0x8000:
                cursor = 0
                self.quiet(16)
                self.mark(0x83E5)
                self.quiet(24+38)
            else:
                self.quiet(22)
            self.quiet(20)
            ack = device.respond()
            polls.append(self.sample(0x83EB, ack, seed.receiver_rate))
            self.mark(0x83F0)
            self.quiet(14+22)
            self.mark(0x83F3)
            missed[device.submit(self.offset(30))] += 1
            self.quiet(36+22)
            self.mark(0x83F8)
            self.quiet(36 if index+1 < seed.remaining else 30)

        last = self.sample(0x83FB, device.respond(), seed.receiver_rate)
        require((device.y+4) % 256, "Header token would require a second increment")
        self.quiet(16+16)
        require(cursor+4 < 0x8000, "Header crosses a bank")
        start = self.ticks
        self.mark(0x8404)
        self.quiet(22+3*(48+20+14+22)+14+48)
        self.mark(0x8429)
        self.quiet(30+14+22+20+30+24+16+14+30+16+28+30)
        require(self.ticks-start == 670, "Wrong header cost")
        device.submit(self.offset(0))
        header = self.sample(0x8447, device.respond(terminal=True), seed.receiver_rate)
        self.mark(0x844C)
        self.quiet(16+22+16+40)
        self.mark(0x8456)
        self.terminal_echo = device.at
        return polls, last, header, missed


def predict(seed):
    run = Active(dict(cycles=seed.origin))
    polls, last, header, gaps = run.run_block(seed)
    control = Active(dict(cycles=seed.origin))
    unchanged, _, _, _ = control.run_block(seed, debit=False)
    bad = [i for i, (a, b) in enumerate(zip(polls, unchanged, strict=True)) if a != b]
    first = Receiver.start(seed).respond()
    require(not acknowledged(746*seed.receiver_rate, first) and acknowledged(748*seed.receiver_rate, first),
            "First receiver boundary changed")
    entries = [i for i, row in enumerate(run.events) if row[0] == cpu.VECTOR]
    require(len(entries) == 16 and all(run.events[i+1][0] == cpu.RTI and run.events[i+2][0] == 0x83EB
            and run.events[i+2][2] == 1 and run.events[i+3][0] == 0x83F0 for i in entries),
            "Expected one successful comparison after each interrupt")
    returns = Counter(f"{pc:04X}" for pc, _, _ in run.interrupts)
    require(bad and run.events[-1][0] == 0x8456, "No negative control or no terminal return")
    result = dict(remaining=seed.remaining, cpuRate=seed.cpu_rate, receiverRate=seed.receiver_rate,
                  uncharged=seed.debt, firstReady=first//seed.receiver_rate+1,
                  polls=sum(polls), histogram={str(n): v for n, v in sorted(Counter(polls).items())},
                  last=last, header=header, passes={str(n): v for n, v in sorted(gaps.items())},
                  returns=dict(sorted(returns.items())), groups=len(run.events), callbacks=sum(r[2] for r in run.events),
                  work=run.ticks, elapsed=run.events[-1][1]-seed.origin,
                  negative=[len(bad), bad[0]+1, polls[bad[0]], unchanged[bad[0]]])
    return run, result


def evidence(base, pairs, reference):
    prior = json.loads(cpu.DEST.with_suffix(".json").read_bytes())
    cpu.verify(prior)
    require(prior["module"] == MODULE, "Unrecognized core")
    seeds, results = [], []
    for key in cpu.ROUTES:
        # Both predictions are complete before importing any comparison, vector or port trace.
        seed = read_seed(base/key/"recording.bk2", key)
        seeds.append(seed)
        results.append(predict(seed))
    require(seeds[0] == seeds[1] and results[0][1] == results[1][1], "Different receiver states")
    require(cpu.evidence(base, pairs, reference) == prior, "Changed emulator, images, state or paired CPU controls")
    for (key, mode), seed, (run, _) in zip(cpu.ROUTES.items(), seeds, results, strict=True):
        initial = moth.writes(pairs/key/mode/"ports.csv")[0]
        require((seed.origin, seed.remaining, seed.cursor) == (initial["cycles"], initial["x"], initial["y"]),
                "Unexpected CPU state in the archive")
        rows = cpu.observations(base/key/"counts.csv")
        require(rows[:len(run.events)] == run.events, "A CPU comparison, branch or device write differs")
        beam = live.events(pairs/key/mode/"beam.csv", key)
        for i, (pc, entry, rti) in enumerate(run.interrupts, 1):
            saved = live.single(beam, i, cpu.VECTOR)
            require(saved["post"] and (pc, entry, rti) == (saved["stacked"], saved["cycles"],
                    live.single(beam, i, cpu.RTI)["cycles"]), "Changed interrupt boundary")
    return dict(schema=1, rom=prior["rom"], module=prior["module"], cases=list(cpu.ROUTES),
                **results[0][1])


def verify(data):
    prior = json.loads(cpu.DEST.with_suffix(".json").read_bytes())
    cpu.verify(prior)
    require(set(data) == set("schema rom module cases remaining cpuRate receiverRate uncharged firstReady polls "
                            "histogram last header passes returns groups callbacks work elapsed negative".split()),
            "Unexpected receipt fields")
    require(data["schema"] == 1 and data["rom"] == prior["rom"] and data["module"] == prior["module"] == MODULE
            and data["cases"] == list(cpu.ROUTES), "Wrong revision or core")
    require((data["cpuRate"], data["receiverRate"], data["uncharged"], data["firstReady"])
            == (21477272, 2050560, 2, 747), "Unexpected stored clock phase")
    require((data["remaining"], data["last"], data["header"], data["polls"]) == (5771, 15, 29, 71669)
            and data["histogram"] == {"1": 1, "5": 3, "6": 1, "7": 7, "8": 3, "9": 1, "10": 1, "11": 9,
                                      "12": 3235, "13": 2504, "14": 6}
            and sum(data["histogram"].values()) == data["remaining"] and
            sum(int(k)*n for k, n in data["histogram"].items()) == data["polls"], "Changed comparison counts")
    require(data["passes"] == {"1": 5755, "30": 1, "32": 13, "33": 2}
            and data["returns"] == {"83DF": 1, "83EB": 7, "83EE": 8}
            and (data["groups"], data["callbacks"]) == (23138, 89063), "Wrong preemption or observation count")
    require(data["work"] == 5247820 and data["elapsed"] == data["work"]+3964*40
            and data["negative"] == [474, 7, 12, 13], "Wrong time or phase control")


def render(data):
    verify(data)
    source = "https://github.com/TASEmulators/BizHawk/blob/2.11/waterbox"
    core = source+"/bsnescore/bsnes"
    return f"""# P01. First receiver acknowledgement from the Moth starting state

The **active block** in both X2 USA entrances now has a clock
prediction with no observed comparison counts. From the saved CPU
and receiver alone, the control predicts {data['polls']:,} comparisons
for {data['remaining']:,} remaining word stores, 15 final polls and 29
terminal header polls per entrance. It reaches `$00:8456` after
{data['elapsed']:,} master clocks. All {data['groups']:,} groups match
their first and last clocks and visit counts ({data['callbacks']:,}
individual visits). Both predictions finish before the tool opens
the callback logs. The earlier [CPU model](p01-moth-transfer.md)
uses external counts as a control. The [remaining mode changes](p01-moth-modes.md)
are now independently predicted through the first admission.

## Rule for the engine

Use a signed 64-bit accumulator relative to the saved instant. Let
`C = {data['cpuRate']:,}` be the CPU frequency and `S = {data['receiverRate']:,}`
the frequency of the receiver's half cycles. Express CPU intervals
in master clocks times S and receiver intervals in half cycles times C.
Use an integer ceiling for the skipped reads. Do not round the
receiver phase to master clocks between requests.

1. Read the absolute CPU counter `M` and signed receiver clock `K`.
   Find the even `d` from 0 through 12 for which `(M - d) * S + K`
   is divisible by C. Here the only answer is **two**. The [CPU
   substeps]({core}/sfc/cpu/timing.cpp) increment the absolute
   counter two at a time and debit the receiver only at the end of
   the group. The pending taken `BNE` at `$00:83F9` (file `$0003F9`)
   has 22 − 2 = 20 clocks left. The first interrupt, including native
   entry and the long jump, reaches `$7E:2000` at +114.
2. Set `R = K - d * S`. At this saved point the receiver PC is
   `$0720` while the read for `$071D` is suspended at its midpoint.
   The CPU request has advanced one position beyond the last echo.
   The receiver Y register still equals that echo. Check these gates
   before using this rule.
3. For a changed sequence, increment the receiver's eight-bit Y.
   Add **65 × C** to R for a normal word or **129 × C** for the
   terminal header on this route. Add **4 × C** on a Y wrap.
   Call the result A, the acknowledgement time. A CPU read at
   elapsed master clock t sees it when **t × S > A**.
4. After the next low-byte write at elapsed clock w, start with
   `Q = A + 7 * C`. Select `R = Q + 16 * C * max(0, ceil((w * S - Q) / (16 * C)))`.
   This is the first receiver read at or after publication.
   Continue at step 3. A CPU write exactly at Q is visible in that
   read. A CPU read exactly at A sees the old echo. The two
   inequalities follow from [CPU synchronization]({core}/sfc/cpu/cpu.cpp)
   and the receiver yielding **before** it [reads or writes the port]({core}/sfc/smp/io.cpp).

The absolute CPU operand at `$00:83EB` is read at instruction start
plus 26 usable clocks. `STA` at `$00:83F3` publishes the low byte at
plus 30. Add refresh stalls to the actual strobe time. The CPU can
be preempted between comparisons. Time in a held handler advances
the receiver as well. If the interrupt stacks `$00:83EE`, keep
Z from the comparison that has just finished. The branch still
uses it after RTI. If it stacks `$00:83EB`, evaluate the new read
after RTI. No handler in this block changes the request.

## Receiver paths

The [receiver accesses]({core}/sfc/smp/memory.cpp) split port reads
into two halves. The [instruction costs]({core}/processor/spc700/instructions.cpp)
give the following timing with both wait-state selectors zero.
The receiver uses its own address space. These are control
positions in the supplied state, without cartridge addresses or
transfer contents.

| Receiver PC | Control flow | Half cycles |
| --- | --- | ---: |
| `$071D` to `$0720` | Finish the comparison, then take the equality branch and read again if unchanged | 16 between equal polls |
| `$071D` through `$0727` | Remaining half, branch falls through, increment Y, branch over pointer carry, compare | 25, or 29 on wrap |
| `$072A` to `$0715` | Equality chooses the ordinary word | 8 |
| `$0715` through `$071A` | Read the second port, store indirectly, then publish Y | 32 |
| `$072A` through `$074D` | The nonsequential token selects the terminal header and the zero-length branch | 104 |
| `$071A` to `$071D` | From the completed store to the next port read midpoint | 7 |

The receiver's Y wrap adds two full cycles. It is independent of
the CPU's bank carry at `$00:83E5`. Both occur in this control.
See the [65C816 listing](../native-code/x2/x2-service-008457.md)
for M8 and X16 in the comparison loop and M16 during word stores.

## Minimal boundary tests

- At the initial phase, a hypothetical CPU read at +746 still sees
  the old echo. At +748 it sees the new one. The first integral
  clock beyond A is +{data['firstReady']}. In the actual run the
  first held interrupt delays the CPU, so the first comparison
  succeeds immediately.
- Ignore only the pending two-clock debit in R and keep the CPU
  phase intact. Comparison counts change for **474** writes. The
  first difference is write 7, with 13 attempts instead of 12.
- The CPU returns to `$83DF` once, `$83EB` seven times and `$83EE`
  eight times. The 16 handlers consume no video DMA. All 15
  interruptions inside the poll loop are followed by exactly one
  further comparison in that group. The device skips one equal
  poll on 5,755 ordinary visits. The other 16 skip 30 once, 32
  thirteen times and 33 twice.
- CPU and interrupt work totals {data['work']:,} usable clocks.
  The difference from elapsed time is 3,964 refresh stalls.

## State layout and scope

The [Waterbox reader]({source}/waterboxhost/src/memory_block/mod.rs)
writes allocation flags, dirty flags and then visible dirty pages.
Use 4 KiB pages relative to the block base. Omit `.invis` at page
`$210`. The table below is for the pinned BSNESv115+ CX4 layout.
It does not establish that another module or board uses the same
addresses.

| Page | Offset | Field |
| --- | --- | --- |
| `$22D` | `$0E8`, `$0EB` | Receiver PC and sequence counter Y |
| `$22D` | `$100`, `$108` | 64-bit receiver frequency and signed clock |
| `$5AE` | `$3FE`, `$400` | Remaining word count X and CPU source cursor Y |
| `$5AE` | `$438` | 64-bit CPU frequency |
| `$5CE` | `$498` | Absolute master counter, confirmed against both initial callbacks |

The [receipt](p01-moth-receiver.json) contains only aggregate
diagnostics and the revision and module identifiers. No receiver
RAM, input log, transfer data, savestate or frame capture is needed
for the public check. The paired controls inherit the [playback
warnings](p01-moth-transfer.json). They do not certify whole scenes.

Run `python3 -B tools/parity/native_x2_moth_receiver.py` to verify
this page. For the original controls use Python 3.14 with
`--private DIR --moth-pairs PAIRS --reference-dir ROOT`, as in
the [CPU transfer check](p01-moth-transfer.md). With all inputs,
`--write` regenerates the two public files. Keep the source inputs
and private working directories outside Git.
"""


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    for name in ("private", "moth-pairs", "reference-dir"):
        parser.add_argument("--"+name, type=Path)
    parser.add_argument("--write", action="store_true")
    opt = parser.parse_args()
    args = opt.private, opt.moth_pairs, opt.reference_dir
    path = DEST.with_suffix(".json")
    if any(args) or opt.write:
        require(all(args), "Supply both capture roots and the independent reference directory")
        data = evidence(*args)
    else:
        data = json.loads(path.read_bytes())
    page = render(data)
    for target, text in ((path, json.dumps(data, indent=2)+"\n"), (DEST.with_suffix(".md"), page)):
        if opt.write:
            target.write_text(text, encoding="utf-8", newline="\n")
        else:
            require(target.read_text(encoding="utf-8") == text, f"Stale {target.name}")
    print("Verified the first Moth receiver block through the terminal return on both routes.")


if __name__ == "__main__":
    main()
