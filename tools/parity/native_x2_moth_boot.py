"""P01. Rebuild the first X2 Moth task suspension from the two original movie states."""
import argparse
from collections import Counter
from dataclasses import dataclass
import json
from pathlib import Path
from zipfile import ZipFile

from linux_movie_audit import require
from native_probe import I, Probe
import native_x2_moth_modes as modes
from native_x3_catfish_scenes import KEY, buttons
from native_x3_frost_post import Trace
from native_x3_poll_clock import beam, held

rx, moth, live = modes.rx, modes.moth, modes.live
DEST = live.DEST / "p01-moth-boot"
REGS = ("a", "x", "y", "p", "d", "db", "sp")
LAST = 23
LOW = 8192


def state(p):
    return p.a, p.x, p.y, p.p, p.d, p.db, p.s


def check_high(data, expected):
    """Check only explicitly rebuilt addresses. No high-memory defaults for absent pages."""
    require(expected and all(0x7E2000 <= k <= 0x7FFFFF for k in expected), "Expected high WRAM")
    base = modes.WRAM-0x7E0000
    selected = rx.pages(data, {(base+k)//rx.PAGE for k in expected})
    require(all(selected[(base+k)//rx.PAGE][(base+k)%rx.PAGE] == value for k, value in expected.items()),
            "Different initial high-WRAM control")


def restore(image, data, seed):
    """Use archived CPU and low WRAM, checking the NMI copy and handshake separately."""
    first, start = divmod(modes.WRAM, rx.PAGE)
    last = (modes.WRAM+LOW-1)//rx.PAGE
    pages = rx.pages(data, set(range(first, last+1)))
    window = b"".join(pages[k] for k in range(first, last+1))
    low = window[start:start+LOW]
    cpu = window[rx.CPU-first*rx.PAGE:][:34]
    flags = cpu[25:33]
    require(len(low) == LOW and len(cpu) == 34 and not cpu[33] and max(flags) == 1,
            "Unexpected register layout")
    status = sum(value << index for index, value in enumerate(flags))
    a, x, y, _, sp, d = (int.from_bytes(cpu[i:i+2], "little") for i in range(12, 24, 2))
    require((status, x, y, sp, d, cpu[24]) == (0x65, seed.remaining, seed.cursor, 0x135, 0, 6),
            "Unexpected suspended transfer registers")
    p = Worker(image, db=cpu[24], p=status, d=d, s=sp, m=8, ix=16, a=a, x=x, y=y)
    # decode_start has validated all three interleaved return words.
    p.calls = [("RTS", n) for n in (0x13B, 0x138, 0x135)]
    p._ram.update({0x7E0000+i: v for i, v in enumerate(low)})
    p._ram.update({0x7E2000+i: v for i, v in enumerate(moth.asm.read(image, 0x088000, 0x5DE))})
    p.put(0x7EFFFE, 1)
    check_high(data, {k: v for k, v in p._ram.items() if k >= 0x7E2000})
    page, offset = divmod(rx.SMP+0x86, rx.PAGE)
    echo = rx.pages(data, {page})[page][offset]
    require(echo == p.byte(0x7EFFFE), "Initial acknowledgement mismatch")
    p.put(0x2142, echo)
    p.put(0x4210, 128)
    p.put(0x421A, 0, 2)
    return p, low


class Worker(Probe):
    def __init__(self, *args, **kwargs):
        super().__init__(*args, **kwargs)
        self.calls = []
        self.reads = self.wait = 0

    def _call_stack(self):
        return self.calls

    def _write(self, addr, value, bits):
        # Consume only the separately predicted handshake. Never log port data.
        if self._address(addr) not in (0x2140, 0x2141, 0x2142, 0x2143):
            super()._write(addr, value, bits)

    def byte(self, addr):
        if addr & 65535 == 0x4212 and self._address(addr) == 0x4212:
            self.reads += 1
            return int(self.reads <= self.wait)
        return super().byte(addr)


class Service(Trace):
    def clear(self):
        super().clear()
        self.samples = []

    def append(self, pc):
        if pc in moth.SITES:
            self.samples.append((pc, *state(self.p)))
        super().append(pc)


class Stream(list):
    """Consume the independently calculated CPU groups before executing each instruction."""

    def __init__(self, p, run):
        super().__init__()
        self.p = p
        self.groups = run.events
        self.pos = self.index = 0
        self.echo = run.seed.sequence
        self.samples = []

    def consume(self, pc):
        site, _, count, _ = self.groups[self.pos]
        require(site == pc, f"Different CPU group {self.pos}")
        self.index += 1
        if self.index == count:
            self.index = 0
            self.pos += 1
        return self.groups[self.pos][0]

    def append(self, pc):
        p = self.p
        if pc in (0x817E, 0x8157):
            p.calls.clear()
        if pc in moth.SITES:
            self.samples.append((pc, *state(p)))
        if pc in modes.cpu.SITES:
            following = self.consume(pc)
            if pc in (0x83EB, 0x8447, 0x83C5, 0x83FB):
                # These interposed interrupts land on unsuccessful polls.
                # Leave the old echo in place through the saved branch.
                if following not in (pc, moth.VECTOR, 0x83BB):
                    self.echo = p.a & 255
                p.put(0x2140, self.echo)
                p.put(0x2141, 0xBB)
        super().append(pc)


@dataclass
class Boundary:
    trace: Stream
    target: int

    def __contains__(self, pc):
        return pc == self.target and self.trace.groups[self.trace.pos][0] == moth.VECTOR


def service(p, phase, interrupt, pad):
    pc, vector, rti = interrupt
    clocks, attempts = held(phase, vector-phase.origin-94)
    require(p.byte(0x09CE) and beam(phase, vector-phase.origin+clocks-94-52)[2] == rti,
            "Unexpected held interval")
    p.wait, p.reads = attempts, 0
    p._push(pc, 24)
    p._push(p.p, 8)
    p.p |= I
    p.put(0x4218, pad, 2)
    p.trace = tr = Service(p)
    p.run(moth.VECTOR, stop=(moth.RTI,), limit=1000)
    require(p.pc == moth.RTI and tr.elapsed == clocks-94-52 and not tr.dma and
            p.reads == p.wait+1 and p.word(0xA8) == pad, "Unexpected held NMI")
    tr.samples.append((moth.RTI, *state(p)))
    p._status(p._pull(8))
    require(p._pull(24) == pc, "Unexpected return from NMI")
    return tr.samples


def replay(image, archive, key):
    data = rx.read_state(archive, key)
    start = modes.decode_start(image, data)
    seed = start.seed
    run = modes.Transfer(dict(cycles=seed.origin, x=seed.remaining, y=seed.cursor)).advance(start)
    p, low = restore(image, data, seed)
    with ZipFile(archive) as z:
        lines = z.read("Input Log.txt").decode("utf-8-sig").splitlines()
    require(lines[:2] == ["[Input]", KEY] and lines[-1] == "[/Input]", "Unexpected pad format")
    stream = Stream(p, run)
    samples, memory = [], [low]
    phase = moth.vblank_phase(1, seed.origin)
    for i, interrupt in enumerate(run.interrupts[:LAST], 1):
        pc, vector, rti = interrupt
        require((i == 1 and pc == 0x83DF) or p.pc == pc, "Interrupted instruction mismatch")
        stream.consume(moth.VECTOR)
        row = service(p, phase.at(i), interrupt, buttons(lines[i+1]))
        stream.consume(moth.RTI)
        p.trace = stream
        stream.samples.clear()
        target = run.interrupts[i][0] if i < LAST else 0x8100
        p.run(pc, stop=Boundary(stream, target), limit=500000)
        require(p.pc == target, "Missed next vector")
        samples.append((interrupt, row+stream.samples))
        memory.append(bytes(p._ram[0x7E0000+k] for k in range(LOW)))
    require(len(samples) == LAST and not p.calls and p.s == 0x2FF and p.byte(0x09CE) == 0 and
            stream.pos == len(run.events)-3 and not stream.index and
            [r[0] for r in run.events[-3:]] == [moth.VECTOR, moth.RTI, moth.ADMIT],
            "Unexpected READY handoff")
    require(p.byte(0x7EFFFE) == 1 and p.word(0x34)+2 < LOW, "Unexpected saved state")
    # State after the final $80F8..$80FF, including the hidden high part of A.
    require(state(p) == waiting(image, memory[-1]), "Changed scheduler handoff")
    return run.entrance(), samples, memory


def waiting(image, low):
    p = Probe(image, db=6, a=0x100, y=low[int.from_bytes(low[0x34:0x36], "little")+2], p=0x34)
    p._ram.update({0x7E0000+i: v for i, v in enumerate(low)})
    p.run(0x80F8, stop=(0x8100,), limit=6)
    require(p.pc == 0x8100 and not p.writes, "Unexpected scheduler entry")
    return state(p)


def bootstrap(image, archive, key):
    start, _, memory = replay(image, archive, key)
    return start, memory[-1]


def describe(start, samples, memory):
    phase, pc, offset = start
    require(len(memory) == LAST+1 and all(len(low) == LOW for low in memory), "Missing low WRAM")
    counters, stacks, resumes, waits = (Counter() for _ in range(4))
    for i, ((ret, vector, rti), row) in enumerate(samples, 1):
        current = phase.at(i)
        clocks, retries = held(current, vector-current.origin-94)
        require(beam(current, vector-current.origin+clocks-94-52)[2] == rti and
                [s[0] for s in row[:4]] == [moth.VECTOR, 0x7E2027, 0x7E2034, moth.RTI], "Bad NMI path")
        require(memory[i-1][0x9CE] == 255 and row[0][4] & 2 == 0, "Lost post or unexpected Z")
        waits[retries] += 1
        counters.update(f"{pc:06X}" for pc, *_ in row)
        stacks[f"{row[0][-1]:04X}"] += 1
        resumes[f"{ret:04X}"] += 1

    def distance(left, right):
        return sum(a != b for a, b in zip(left, right, strict=True))

    return dict(schema=1, rom=moth.asm.REVISIONS["X2"], module=rx.MODULE, cases=list(moth.CLIPS),
                lowBytes=sum(map(len, memory)), changes=[distance(a, b) for a, b in zip(memory, memory[1:])],
                ends=distance(memory[0], memory[-1]), sites=dict(sorted(counters.items())),
                returns=dict(sorted(resumes.items())), stacks=dict(sorted(stacks.items())),
                retries=[list(it) for it in sorted(waits.items())],
                nextVector=[phase.display, phase.odd, f"{pc:04X}", offset])


def compare(key, calculation, pairs, root):
    start, samples, memory = calculation
    path = root/Path(live.MOVIES[key][1]).stem/"scene-memory.bin"
    with path.open("rb") as stream:
        require(b"".join(memory) == stream.read((LAST+1)*LOW), "Different low-WRAM transition")
    for mode in live.MODES:
        events = moth.grouping(live.events(pairs/key/mode/"beam.csv", key))
        for i, ((pc, vector, end), row) in enumerate(samples, 1):
            block = events[i]
            actual = live.single(block, i, moth.VECTOR)
            rti = live.single(block, i, moth.RTI)
            require((pc, vector, end) == (actual["stacked"], actual["cycles"], rti["cycles"]) and
                    actual["status"] == row[0][4] and len(row) == len(block), "Changed interrupt")
            for expected, ref in zip(row, block, strict=True):
                require(expected == tuple(ref[k] for k in ("pc", *REGS)) and start[0].at(i).matches(ref),
                        f"Different registers at {key} {i} ${expected[0]:06X}")
    return describe(*calculation)


def evidence(pairs, root):
    calculations = {}
    for key in moth.CLIPS:
        folder = pairs/key/"normal"
        calculations[key] = replay((folder/"source.sfc").read_bytes(), folder/"recording.bk2", key)
    # Import all observations only after finishing both predictions.
    require(calculations["MN"] == calculations["MB"], "Different bootstrap predictions")
    rows = [compare(key, calculation, pairs, root) for key, calculation in calculations.items()]
    require(rows[0] == rows[1], "Different bootstrap checks")
    return rows[0]


def verify(data):
    expected = {"schema", "rom", "module", "cases", "lowBytes", "changes", "ends", "sites",
                "returns", "stacks", "retries", "nextVector"}
    require(set(data) == expected and data["schema"] == 1 and data["rom"] == moth.asm.REVISIONS["X2"]
            and data["module"] == rx.MODULE and data["cases"] == list(moth.CLIPS), "Wrong archive profile")
    require(data["lowBytes"] == (LAST+1)*LOW and data["ends"] == 24 and
            data["changes"] == [9, 8, 7, 7, 8, 7, 7, 9, 8, 8, 7, 8, 8, 8, 8, 11, 11, 15, 10, 8, 7, 7, 13],
            "Changed low-WRAM transition")
    sites = {f"{pc:06X}": LAST for pc in (moth.VECTOR, 0x7E2027, 0x7E2034, moth.RTI)}
    sites.update({"00837B": 2, "008429": 6, "00817C": 1, "00817E": 1, "00811F": 6, "00812B": 1})
    require(data["sites"] == sites and sum(sites.values()) == 109 and
            data["stacks"] == {"0131": 17, "0137": 6} and
            data["returns"] == {"83DF": 1, "83EB": 11, "83EE": 10, "83CA": 1}, "Changed task stack")
    require(data["retries"] == [[42, 2], [43, 6], [44, 7], [45, 6], [46, 2]] and
            data["nextVector"] == [24, False, "8103", 118], "Changed auto-read or suspension")


def render(data):
    verify(data)
    return f"""# P01 · The first 23 blocked posts in both X2 Moth recordings

The [bootstrap replay](../../../tools/parity/native_x2_moth_boot.py)
reaches the ordinary interrupt at **display 24, V225+118** from the
saved state and controller log in either recording. It reconstructs
the low 8 KiB that the [READY task](p01-moth-ready.md) needs.
The observation at 23 is now an independent check.

## Starting registers and stack

Use the [pinned Waterbox layout](p01-moth-receiver.md) and the
[processor register order](https://github.com/TASEmulators/BizHawk/blob/2.11/waterbox/bsnescore/bsnes/processor/wdc65816/wdc65816.hpp).
All addresses in the first two columns below are relative to the host
memory block. Read dirty pages in their serialized order, omitting the
invisible page. Offsets differ from raw offsets into the archive.

| Base | Displacement | Use |
| --- | --- | --- |
| `$5AE3F0` | `+$0C, +$0E, +$10` | A including its hidden high byte, X and Y, little endian |
| same | `+$14, +$16, +$18` | S, D and DBR |
| same | `+$19..+$20` | Eight booleans in C, Z, I, D, X, M, V, N order |
| same | `+$21` | Emulation off |
| `$5AE46C` | `+$0000..+$1FFF` | Low WRAM, crossing pages `$5AE` through `$5B0` |

Both controls begin at the same pending branch with P = `$65`,
S = `$0135`, D zero, DBR six and 16-bit indexes. The suspended
[loader](../native-code/x2/x2-service-008457.md) has three RTS
frames. Words at `$0136`, `$0139` and `$013C` return to `$8498`,
`$8475` and `$963E` after the increment. The two intervening bytes
hold the descriptor cursor and primary selection. Do not pop them
as part of a return. The last loader call is a tail jump.

## Interrupts and the transition to READY

1. Predict the [mode and header clocks](p01-moth-modes.md) first.
   Use the calculated comparisons to step the CPU and preserve the
   unsuccessful Z before an interrupted branch. The returns are
   `$83DF` once, `$83EB` eleven times, `$83EE` ten times and `$83CA`
   once. At `$83CA` the preceding SEP has already narrowed A.
2. Use the verified copy from `$08:8000` (file `$040000`) at
   `$7E:2000`. Push PBR, PC and P before entering the service.
   At vector entry S is `$0131` on 17 visits and `$0137` on six.
   The previous post remains set, so these services do not run DMA.
   The observed auto-read loop takes 42 through 46 retries with
   respective frequencies 2, 6, 7, 6 and 2. At 22 and 23 the return
   falls before the end of its scanline but **after** that line's
   refresh. Adding only completed lines misses 40 clocks.
3. Restore P and the 24-bit PC. At the final yield the
   [scheduler](../native-code/x2/x2-boot-scheduler.md) scans six
   descriptors and clears `$09CE` at `$00:812B` (file `$00012B`).
   At `$8100` the live registers must agree with a fresh run from
   `$80F8` using the saved Y byte at `[$34]+2`. Keep S = `$02FF`,
   A high byte 1 and the handshake shadow `$7E:FFFE` equal to one.
   The next interrupt stacks `$8103` after the load. RTI restores the
   stale zero flag, so the branch and a second load precede admission.

## Evidence and limits

Per entrance, both playback modes agree with all **109** PC and register
sets, the 23 stacked PCs and status bytes, the vector and RTI clocks
and the beam positions. The comparison covers **{data["lowBytes"]:,}**
low-WRAM bytes over samples 0 through 23. Of these, 8,192 check the
archived starting state. The other 188,416 test predicted states.
Across adjacent samples {sum(data["changes"])} byte positions change in total.
Only {data["ends"]} positions differ between the endpoints. Checking just the
endpoints would miss most stack activity.

The [receipt](p01-moth-boot.json) contains aggregate checks only.
No queue contents are required as observed input. Device writes are
discarded, and only the timing and acknowledgment path is modeled.
This test does not compare pixels, all high WRAM or a managed engine.
The [gameplay test](p01-moth-gameplay.md) continues across the two
later Neons interruptions.

Run `python3 -B tools/parity/native_x2_moth_boot.py` to verify the
published receipt and page. For the private test on Python 3.14,
supply `--moth-pairs PAIRS --reference-dir ROOT` as in the
[entry study](p01-moth-entry.md). Add `--write` to regenerate.
Keep both archives, the image and every trace outside Git.
"""


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--moth-pairs", type=Path)
    parser.add_argument("--reference-dir", type=Path)
    parser.add_argument("--write", action="store_true")
    args = parser.parse_args()
    roots = args.moth_pairs, args.reference_dir
    if any(roots) or args.write:
        require(all(roots), "Both private roots are needed")
        data = evidence(*roots)
    else:
        data = json.loads(DEST.with_suffix(".json").read_bytes())
    page = render(data)
    for suffix, text in ((".json", json.dumps(data, indent=2)+"\n"), (".md", page)):
        path = DEST.with_suffix(suffix)
        if args.write:
            path.write_text(text, encoding="utf-8", newline="\n")
        else:
            require(path.read_text(encoding="utf-8") == text, f"Stale {path.name}")
    print("Checked both X2 Moth bootstrap paths through the first ordinary vector.")


if __name__ == "__main__":
    main()
