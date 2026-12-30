"""P01. Predict the entire interrupted X2 Moth transfer from the saved state and header lengths."""
import argparse
from dataclasses import dataclass
from hashlib import sha1
import json
from pathlib import Path

from linux_movie_audit import require
import native_x2_moth_receiver as rx

cpu, moth, live = rx.cpu, rx.moth, rx.live
DEST = live.DEST / "p01-moth-modes"
WRAM, RECEIVER = 0x5AE46C, 0x5CE628


@dataclass(frozen=True)
class Start:
    seed: rx.Seed
    groups: tuple
    first_pulse: int
    period: int


def count_headers(image, selector):
    """Use only the three-byte directory pointer and two-byte counts. Jump over every body."""
    require(0 < selector < 255, "Empty or terminating selector")
    entry = moth.asm.read(image, 0x098000+3*selector, 3)
    at = (9+entry[2])*32768+(int.from_bytes(entry[:2], "little") & 0x7FFF)
    sizes = []
    for _ in range(3):
        require(at+4 <= len(image) and (at & 0x7FFF)+4 < 32768, "Unreviewed header boundary")
        length = int.from_bytes(image[at:at+2], "little")
        if not length:
            return tuple(sizes)
        require(at+4+length <= len(image) and (at & 0x7FFF)+4+length < 32768, "Unreviewed block boundary")
        sizes.append(length)
        at += 4+length
    raise ValueError("Expected the terminal count after one or two blocks")


def decode_start(image, data):
    require(sha1(image).hexdigest() == moth.asm.REVISIONS["X2"], "Wrong X2 revision")
    seed = rx.decode(data)
    pages = rx.pages(data, {rx.SMP//4096, WRAM//4096, RECEIVER//4096})

    def field(address, length=1):
        key, i = divmod(address, rx.PAGE)
        require(i+length <= rx.PAGE, "Timing field spans pages")
        return int.from_bytes(pages[key][i:i+length], "little")

    require([field(WRAM+n, 2) for n in (0x136, 0x139, 0x13C)] == [0x8497, 0x8474, 0x963D],
            "Changed dependent, head or scheduler return")
    require(field(WRAM+0x10, 2) == 0x8000 and field(WRAM+2) == 0xF9, "Wrong active request")
    end = field(WRAM+0x12)*32768+seed.cursor+seed.remaining
    require(end+4 <= len(image) and image[end:end+2] == bytes(2), "Active block is no longer terminal")
    # PLY at $8498, INY at $8499, then the byte at DBR:$8088,Y.
    index = field(WRAM+0x138)
    require(index < 254, "Wrapping descriptor cursor")
    other, terminator = moth.asm.read(image, 0x068088+index+1, 2)
    require(terminator == 255, "More than one dependent remains")
    head = field(WRAM+0x13B)
    require((other, head) == (0x5A, 0x12), "Different Moth selections")
    groups = (count_headers(image, other), count_headers(image, head))
    require(tuple(map(len, groups)) == (2, 1), "Unexpected block groups")

    # Only control registers, call stack, timer and reset mask. In particular
    # port 1 already holds the high half of the ready word on the CPU side.
    sp = field(rx.SMP+13)
    require(sp <= 250 and field(RECEIVER+257+sp, 2) == 0x47B and field(RECEIVER+260+sp, 2) == 0x2FC and
            field(RECEIVER+259+sp) == 0xF9 and field(RECEIVER+0xC3) == 0 and field(rx.SMP+0x85) == 0xBB,
            "Changed receiver return, reset mask or high echo")
    require(field(rx.SMP+0x7C, 4) == 0x01000100, "Unexpected receiver gates")
    stage, level, counter, _, line, enabled, target = (field(rx.SMP+0x8C+i) for i in range(7))
    require(stage < 128 and level == line < 2 and enabled == 1 and counter < target == 64,
            "Wrong timer-zero phase")
    first = (target-counter)*256-level*128-stage
    return Start(seed, groups, first, target*256)


def reset_cycles():
    """Full receiver cycles, entry at $056C through RET, zero mask at $C3."""
    write = 4+4+2+5+2+3+2+4+5+5+5
    pair = 2+2+8+write+2+2+3+write
    reset = 2+5+8*(3+3+2+8+pair+6+2+4+4)-2+5+5+5
    direct = 2+80*(4+2+4)-2+5
    clear = 8+reset+2+4+2+80*(6+2+2+4)-2+2+8+2+2*direct
    return 8+clear+5+2+8*(7+2+4+4+4)-2+5+5+5


def first_sample(origin, written, step):
    require(step > 0, "Expected a positive polling period")
    count = max(0, (written-origin+step-1)//step)
    return origin+count*step, count


def mode_clock(start, previous, written, primary):
    """All times share the original receiver model's integer clock. No CPU poll input."""
    seed = start.seed
    c = seed.cpu_rate
    elapsed, remainder = divmod(previous-(seed.clock-seed.debt*seed.receiver_rate), c)
    require(not remainder and elapsed > 0, "Unaligned terminal echo")
    # Timer zero was drained 20 half cycles before the echo. The low
    # four bits must remain clear at every $02FC on the short path.
    pulse = first_sample(start.first_pulse, elapsed-20, start.period)[0]
    epilogue = 5+2+5+3*2+3+5+4+5+5
    loop = 4+2+3+4+4+8
    idle = loop+4+4+2+2+4+5
    first = previous+(2*(epilogue+loop)+7)*c
    require(written > first-7*c, "Request before idle loop")
    second, empty = first_sample(first+8*c, written, 2*idle*c)
    require(pulse > elapsed+2*(epilogue+empty*idle+4)+2, "Timer zero interrupts the idle loop")
    # If the write straddles LDA and CMP, retry from $046A directly.
    sample, retries = first_sample(second-8*c, written, 24*c)
    require(retries <= 1, "Unexpected mode race")
    dispatch = 4+2+2+2+4+4+8+2+2+3+2+2+2+6
    low = sample+(1+2*(dispatch+8*primary+8+reset_cycles()+2+5))*c
    return low, low+14*c, empty, retries


def first_header(high, write, tick):
    read, _ = first_sample(high+7*tick, write, 20*tick)
    return read+73*tick


class Transfer(rx.Active):
    def change_mode(self, primary):
        s = self.seed
        self.quiet(42+28+14+22+32+16)
        self.quiet(22+42+28+40+16+24 if primary else 16+22+16+46)
        self.enter_mode()
        w = self.offset(24+30)*s.receiver_rate
        low, high, empty, retry = mode_clock(self.start, self.device.at, w, primary)
        for count in range(1, 1025):
            self.mark(0x83BB)
            self.quiet(24+30+22+24)
            self.mark(0x83C5)
            first = self.offset(26)*s.receiver_rate
            second = self.offset(32)*s.receiver_rate
            ok = rx.acknowledged(first, low)
            self.step(36, 6, 0x83C8)
            self.step(22, 6, 0x83CA)
            self.quiet(16 if ok else 22)
            if ok:
                break
        else:
            raise ValueError("Unbounded mode handshake")
        # The old high echo is still observable until overwritten by
        # the identical value. Waiting for two *fresh* bytes is too late.
        require(second <= high, "No longer testing a retained high byte")
        self.changes.append([empty, retry, count, (high-self.device.at)//s.cpu_rate, (high-second)//s.receiver_rate])
        self.device.at = high
        self.mark(0x83CC)
        self.quiet(16+22)

    def header_clock(self, first=False, terminal=False):
        self.submit_header()
        s = self.seed
        if first:
            written = self.offset(0)*s.receiver_rate
            self.device.at = first_header(self.device.at, written, s.cpu_rate)
            elapsed = self.device.at-written
            # Observations are even master clocks. Test a hypothetical
            # strobe either side of the exact publication, without rounding it.
            old = 2*(elapsed//(2*s.receiver_rate))
            self.boundaries.append([old, old+2])
        else:
            self.device.submit(self.offset(0))
            self.device.respond(terminal)
            if not terminal:
                self.device.at += 20*s.cpu_rate
        self.headers.append(self.sample(0x8447, self.device.at, s.receiver_rate))
        self.mark(0x844C)
        if terminal:
            self.quiet(16+22+16+40)
            self.mark(0x8456)
        else:
            self.quiet(22)

    def block(self, size):
        s = self.seed
        require((size+3) % 256, "Header token requires a second increment")
        self.mark(0x83D0)
        self.quiet(48+14+22+20+16+22+22)
        for k in range(size):
            self.mark(0x83F3)
            write = self.offset(30)
            if not k:
                self.device.y = 0
                read, _ = first_sample(self.device.at+15*s.cpu_rate, write*s.receiver_rate, 16*s.cpu_rate)
                self.device.at = read+49*s.cpu_rate
            else:
                self.device.submit(write)
                self.device.respond()
            self.quiet(36+22)
            self.mark(0x83F8)
            self.quiet(36 if k+1 < size else 30)
            if k+1 == size:
                self.ends.append(self.sample(0x83FB, self.device.at, s.receiver_rate))
                self.quiet(16+16)
                break
            self.quiet(20+48+14+22+20)
            self.polls.append(self.sample(0x83EB, self.device.at, s.receiver_rate))
            self.mark(0x83F0)
            self.quiet(14+22)

    def advance(self, start):
        self.start, self.seed = start, start.seed
        self.polls, last, head, _ = self.run_block(self.seed)
        self.boundaries = []
        self.ends, self.headers, self.changes = [last], [head], []
        self.device = rx.Receiver(self.seed, self.terminal_echo, 0)
        for index, group in enumerate(start.groups):
            self.change_mode(index == 1)
            for j, size in enumerate(group):
                self.header_clock(first=j == 0)
                self.block(size)
            self.header_clock(terminal=True)
        self.schedule()
        return self

    def entrance(self):
        pc, v, _ = self.interrupts[-1]
        return self.current, pc, v-self.current.origin


def simulate(image, archive, key):
    start = decode_start(image, rx.read_state(archive, key))
    seed = start.seed
    return Transfer(dict(cycles=seed.origin, x=seed.remaining, y=seed.cursor)).advance(start)


def schedule(image, archive, key):
    return simulate(image, archive, key).entrance()


def describe(run):
    phase, pc, offset = run.entrance()
    return dict(schema=1, rom=moth.asm.REVISIONS["X2"], module=rx.MODULE, cases=list(cpu.ROUTES),
                counts=[list(group) for group in run.start.groups],
                reset=reset_cycles(), modes=run.changes, last=run.ends, headers=run.headers,
                words=run.seed.remaining+sum(map(sum, run.start.groups)),
                polls=sum(run.polls), groups=len(run.events), callbacks=sum(row[2] for row in run.events),
                work=run.ticks, elapsed=run.events[-1][1]-run.seed.origin,
                first=[phase.display, phase.odd, f"{pc:04X}", offset, run.events[-1][1]-phase.origin])


def evidence(base, pairs, root):
    runs = {}
    for key in cpu.ROUTES:
        archive = base/key/"recording.bk2"
        image = (base/key/"source.sfc").read_bytes()
        runs[key] = simulate(image, archive, key)
    # All four blocks and the first admission have already been predicted.
    previous = json.loads(rx.DEST.with_suffix(".json").read_bytes())
    rx.verify(previous)
    require(rx.evidence(base, pairs, root) == previous, "Earlier paired controls changed")
    for key, run in runs.items():
        require(run.boundaries == [[768, 770], [932, 934]], "First header strobe moved")
        rows = cpu.observations(base/key/"counts.csv")
        require(rows[:len(run.events)] == run.events, "Different transfer group")
        polls, sizes, ready = cpu.structure(rows)
        require(polls == {0x83EB: run.polls, 0x83FB: run.ends, 0x8447: run.headers}
                and ready == [row[2] for row in run.changes]
                and sizes == [n for group in run.start.groups for n in group], "Wrong comparison, size or mode")
        events = live.events(pairs/key/cpu.ROUTES[key]/"beam.csv", key)
        for i, (pc, vector, rti) in enumerate(run.interrupts, 1):
            observed = live.single(events, i, moth.VECTOR)
            require((pc, vector, rti) == (observed["stacked"], observed["cycles"],
                    live.single(events, i, moth.RTI)["cycles"]), "Unexpected interrupt phase")
    require(len(runs) == 2 and describe(runs["MN"]) == describe(runs["MB"]), "The entrances differ")
    return describe(runs["MN"])


def verify(data):
    require(set(data) == {"schema", "rom", "module", "cases", "counts", "reset", "modes", "last", "headers",
                          "words", "polls", "groups", "callbacks", "work", "elapsed", "first"}
            and data["schema"] == 1 and data["cases"] == list(cpu.ROUTES)
            and data["rom"] == moth.asm.REVISIONS["X2"] and data["module"] == rx.MODULE,
            "Unexpected receipt")
    before = json.loads(rx.DEST.with_suffix(".json").read_bytes())
    measured = json.loads(cpu.DEST.with_suffix(".json").read_bytes())
    rx.verify(before)
    cpu.verify(measured)
    require(data["counts"] == [[12, 548], [1934]] and data["reset"] == reset_cycles() == 4036 and
            data["words"] == before["remaining"]+sum(map(sum, data["counts"])) == measured["written"],
            "Different reset or directory counts")
    require(data["modes"] == [[3, 0, 468, 8620, 53], [3, 0, 438, 8636, 47]]
            and sum(row[2] for row in data["modes"]) == measured["modes"]
            and data["headers"] == [before["header"], 15, 18, 29, 18, 28]
            and data["last"] == [before["last"], 14, 16, 15], "Mode or header timing changed")
    require(dict(zip(("83EB", "83FB", "8447"), (data["polls"], sum(data["last"]), sum(data["headers"]))))
            == measured["polls"] and all(data[k] == measured[k] for k in ("groups", "callbacks", "work", "elapsed"))
            and data["first"] == [24, False, "8103", 118, 12368], "Different transfer or scheduler join")


def render(data):
    verify(data)
    return f"""# P01 · Both X2 Moth mode changes through the first admission

The initial archive and the X2 USA image suffice to predict the
transfer schedule in **both** Moth entrances. This includes the
[active block](p01-moth-receiver.md), two further requests,
{data["words"]:,} word stores in all, 23 held posts and the first
ordinary service. The CPU stacks `$8103` at display 24. It reaches
the vector at V225+118 and `$8105` at V225+12,368. From the initial
sample that is **{data["elapsed"]:,} master clocks**.

All {data["groups"]:,} groups agree with the paired controls per
entrance, representing {data["callbacks"]:,} callbacks. The observations
contain the first and last clock and the count in each group. Both
predictions finish before importing any observed lengths, attempts,
interrupts or beam positions. The [older conditional clock](p01-moth-transfer.md)
still tests CPU and interrupt costs separately. The [READY clock](p01-moth-ready.md)
takes its entrance from this prediction and the [bootstrap
execution](p01-moth-boot.md), including the calculated RAM at 23.

## Why the last mode comparison succeeds

The returned **high byte already equals `$BB`** in the saved state.
The receiver clears the incoming ports at `$047D`. That operation
does not clear the CPU-facing echo. The high byte stays valid
throughout the transfer. The receiver publishes the low ready byte
at `$06FA` and rewrites the same high byte at `$06FF` 14 half cycles
later. The intervening CPU compare succeeds in **both** cases.

`$00:83BB` (file `$0003BB`) loads the mode in A8 with X16, DBR six
and D zero. Its `STA $2140` publishes at +54 usable clocks from
the load. `REP #$20` and `LDA #$BBAA` take A to 16 bits.
`$00:83C5 CMP $2140` reads at +26 and +32 from that opcode.
Convert both times to master clocks **including** refresh. Compare
the first strobe to the low publication. Preserve Z through `SEP`,
the possible interrupt returning to `$83CA` and the branch. A failed
attempt adds 180 usable clocks before interruptions. The final
branch is six clocks shorter.

| Mode | Empty receiver scans | Half cycles to high rewrite | CPU compares | High rewrite still ahead at CPU high read |
| --- | ---: | ---: | ---: | ---: |
| Dependent `$F9` | 3 | 8,620 | 468 | 53–54 master clocks |
| Primary `$FA` | 3 | 8,636 | 438 | 47–48 master clocks |

Requiring two newly written bytes delays each success by one attempt
at its observed entrance. The high rewrite still matters as the
starting point of the receiver's next polling loop.

## Deriving the request sizes

Read the [loader stack and header instructions](../native-code/x2/x2-service-008457.md)
with little-endian words. In this Waterbox layout WRAM starts at
`$5AE46C` relative to the activated block. Check the saved return
words at `$0136`, `$0139` and `$013C` for `$8497`, `$8474`
and `$963D`. The first count after the active block is zero.

1. `$00:8498 PLY` restores the byte at `$0138`. Increment it as
   `$8499` does, then read the next selector via `$06:8088,Y`.
   The following byte is the terminator. Use the head saved at
   `$013B` after returning to `$8475`.
2. `$00:8388` addresses a three-byte directory record at
   `$09:8000 + 3n`. The low word masked by `$7FFF` is an offset,
   the third byte selects the bank relative to nine. Read just
   the first two bytes of each four-byte header as a count.
   Advance by four plus that count. These later blocks have no
   bank crossing. Reject a different path.
3. The dependent selection `$5A` has counts 12 and 548, then zero.
   The primary selection `$12` has 1,934, then zero. Neither destination
   fields nor body contents enter the model.

## Receiver timing rule

Use the integer scale of the [saved clock](p01-moth-receiver.md).
A half cycle costs C units and one master clock costs S. A denotes
the preceding terminal echo in those units. W denotes the mode
write in elapsed master clocks multiplied by S. Reads at equality
see the CPU write, while the CPU must read **after** a receiver
publication. Use the [BSNESv115+ I/O direction](https://github.com/TASEmulators/BizHawk/blob/2.11/waterbox/bsnescore/bsnes/sfc/smp/io.cpp)
and [SPC700 operation times](https://github.com/TASEmulators/BizHawk/blob/2.11/waterbox/bsnescore/bsnes/processor/spc700/instructions.cpp).
Receiver PCs are in its own address space.

- `$0750` returns to `$047B` and then `$02FC`. The first load
  midpoint at `$046A` is `A + 137 C`. The confirming comparison
  follows eight half cycles later. An idle round takes 92 half
  cycles. Take the first pair whose second read is at or after W.
  If only the second sees the write, retry the load at +24 from
  the first. In both recordings the first matching pair is stable.
- The short path requires a quiet timer zero. Its saved divider starts
  at receiver object offset `$8C` with a 128-step half period. The
  counter advances on falling edges. The target is 64 and the
  interval is 16,384 half cycles. At `$0747` the output is drained
  20 half cycles before the echo. The test checks for a crossing
  through the last `$02FC` read and rejects the busy path.
- The dispatch at `$048D` and `$0549` routes `$F9` directly to
  `$06F5`. For `$FA` the call at `$05A6` adds eight full cycles.
  The reset mask at `$C3` is zero. The timing below counts **full**
  receiver cycles, including calls and returns where indicated.

| Receiver range | Work | Full cycles |
| --- | --- | ---: |
| `$0D73` to RET | One register helper | 41 |
| `$0443` through the tail call | Two register helpers | 101 |
| `$0651` to RET | Eight passes with the zero mask | 1,084 |
| `$059E` to RET | One 80-entry clear | 805 |
| `$0588` through return | Includes `$0651`, one indexed clear and two direct clears | 3,840 |
| `$056C` through return | Includes `$0588` and eight mask tests | {data["reset"]:,} |

From the matching `$046A` midpoint, finish the half read, spend 45
full cycles on the dispatch, add the optional eight, then eight for
the call, 4,036 in reset and seven through the low publication.
The first pair starts 413 half cycles after A. The resulting low
publication is at `A + 8,606 C` or `A + 8,622 C`.

## After readiness

| Receiver polling site | First midpoint after publication (half cycles) | Period | To echo |
| --- | ---: | ---: | ---: |
| `$0702`, first header after the high rewrite | 7 | 20 | 73 |
| `$070B`, first sequence after a nonempty header | 15 | 16 | 49 |
| `$071D`, next sequence | 7 | 16 | 65 |
| `$071D`, further nonempty header | 7 | 16 | 85 |
| `$071D`, terminal header | 7 | 16 | 129 |

The first row starts from the high rewrite H. Take the smallest
`R = H + 7 C + n × 20 C` at or after the `$8444` publication,
with nonnegative n. The echo is `R + 73 C`. Relative to that
publication, hypothetical CPU reads give the following boundaries
in elapsed master clocks. The actual last strobes include refresh.

| Selection | Still old | New echo | Last actual read | Attempts at `$8447` |
| --- | ---: | ---: | ---: | ---: |
| `$5A` | +768 | +770 | +794 | 15 |
| `$12` | +932 | +934 | +950 | 18 |

In the polling table, add four half cycles on Y rollover at `$0725` for
the last three rows. The CPU primes the first store at `$83D0`
without a preceding `$83EB` comparison. Across all blocks, the
`$83EB` total is **{data["polls"]:,}**. The final polls at `$83FB`
take 15, 14, 16 and 15 comparisons. The six header counts are
29, 15, 18, 29, 18 and 28. Interrupts advance the receiver clock
even during the second mode wait.

## Reproduction and limits

Run `python3 -B tools/parity/native_x2_moth_modes.py` to check the
[aggregate](p01-moth-modes.json) and the report. Supply the three
private directories from the [transfer study](p01-moth-transfer.md)
with `--private DIR --moth-pairs PAIRS --reference-dir ROOT`. Add
`--write` to regenerate. The test module `test_x2_moth_modes` uses
`XSHARP_TEST_MOTH_TIMING`, `XSHARP_TEST_MOTH_PAIRS` and
`XSHARP_TEST_SCENE_DIR`. The aggregate contains timings and counts.
The private comparison inherits the paired capture warnings.
This covers the pinned X2 USA state and BSNESv115+ layout. Other
modes, timer activity, cache contents, a cold start, X1 and X3
require independent controls.
"""


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    for name in ("private", "moth-pairs", "reference-dir"):
        parser.add_argument("--"+name, type=Path)
    parser.add_argument("--write", action="store_true")
    args = parser.parse_args()
    roots = (args.private, args.moth_pairs, args.reference_dir)
    if args.write or any(roots):
        require(all(roots), "Supply the three private roots")
        data = evidence(*roots)
    else:
        data = json.loads(DEST.with_suffix(".json").read_bytes())
    page = render(data)
    for suffix, content in ((".md", page), (".json", json.dumps(data, indent=2)+"\n")):
        path = DEST.with_suffix(suffix)
        if args.write:
            path.write_text(content, encoding="utf-8", newline="\n")
        else:
            require(path.read_text(encoding="utf-8") == content, f"Stale {path.name}")
    print("Checked both changes of mode through the first Moth admission.")


if __name__ == "__main__":
    main()
