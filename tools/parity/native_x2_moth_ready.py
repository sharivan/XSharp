"""P01. Carry one X2 Moth scheduler state through READY and the first player gate."""
import argparse
from collections import Counter
from hashlib import sha1
import json
from pathlib import Path
from zipfile import ZipFile

from linux_movie_audit import require
import native_x2_moth_cx4 as cx
import native_x2_moth_receiver as receiver
from native_x3_frost_post import Trace
from native_x3_poll_clock import dma_cost

cpu, moth, live = receiver.cpu, receiver.moth, receiver.live
DEST = live.DEST / "p01-moth-ready"
FIRST, LAST = 24, 189
REGS = ("a", "x", "y", "p", "d", "db", "sp")
IDLE, BRANCH = 0x8100, 0x8103


def interrupt(start):
    """Clock relative to next V225 at LDA. Finish the first interruptible instruction."""
    require(type(start) is int and not start % 2 and -cpu.BUDGET <= start < 6, "Expected an early poll")
    # Sample just before the final bus cycle. Skip only pairs where
    # the later sample (BEQ at +48) is still strictly earlier than +6.
    pairs = max(0, (6-48-start+53)//54)
    at = start+54*pairs
    if at+24 >= 6:
        return BRANCH, at+32+94
    return IDLE, at+54+94


def state(p, pc, elapsed):
    return (pc, elapsed, p.a, p.x, p.y, p.p, p.d, p.db, p.s)


class TaskTrace(Trace):
    """Preserve the probe's nested call checks across native task switches."""

    def clear(self):
        super().clear()
        self.visits = []

    def append(self, pc):
        p = self.p
        if pc == 0x8156:
            key = p.byte(0xA0)
            require(not p.calls and key in (0, 0x40), "Unexpected task restore")
            p.calls.extend(p.saved.pop(key, (("RTS", p.s),)))
        elif pc == 0x817E:
            key = p.byte(0xA0)
            require(key not in p.saved and p.calls, "Duplicate yield or missing call")
            p.saved[key] = tuple(p.calls)
            p.calls.clear()
        elif pc == 0x8157:
            p.calls.clear()
        if pc in moth.SITES:
            self.visits.append(state(p, pc, self.elapsed))
        super().append(pc)


class Scheduler(cx.Ready):
    def __init__(self, image, low):
        require(len(low) == 8192 and low[0x9CE] == 0 and low[0x30:0x32] == b"\x02\x01",
                "Expected the first pending one-pass suspension")
        super().__init__(image)
        self.run(0x82A7, stop=(0x82B4,))
        self._ram.update({0x7E0000+j: b for j, b in enumerate(low)})
        self._ram.update({0x7E2000+j: b for j, b in enumerate(moth.asm.read(image, 0x088000, 0x5DE))})
        self.put(0x7EFFFE, 0)
        self.a, self.y, self.p = 0x0100, self.byte(self.word(0x34)+2), 0x34
        self.d, self.db = 0, 6
        self.saved = {}
        self.trace = TaskTrace(self)
        self.run(0x80F8, stop=(IDLE,), limit=6)
        require(self.pc == IDLE and not self.calls and self.s == 0x2FF, "Unexpected initial stack")

    def idle(self, pc):
        require(pc in (IDLE, BRANCH) and not self.calls and not self.byte(0x9CE), "Not waiting")
        self.run(IDLE, stop=(BRANCH,), limit=2)
        if pc == IDLE:
            self.run(BRANCH, stop=(IDLE,), limit=2)
        require(self.pc == pc and self.p & 2, "Missing stale zero flag")

    def post(self, pc, pad):
        self.idle(pc)
        self._push(pc, 24)
        self._push(self.p, 8)
        self.p |= 4
        self.put(0x4210, 0x80)
        self.put(0x4212, 0)
        self.put(0x4218, pad, 2)
        self.put(0x421A, 0, 2)
        self.put(0x2142, 0)
        self.run(moth.VECTOR, stop=(moth.RTI,), limit=3000)
        tr = self.trace
        require(self.pc == moth.RTI and tr.elapsed == 7392 and tr.dma == [(1436, 0x7E2073)] and
                self.word(0xA8) == pad and self.byte(0x9CE) == 255, "Changed READY NMI")
        channel = [(addr, value) for addr, value in self.writes if addr in (0x64305, 0x64306, 0x6420B)]
        require(channel == [(0x64305, 32), (0x64306, 2), (0x6420B, 1)], "Expected only the 544-byte upload")
        tr.visits.append(state(self, moth.RTI, tr.elapsed))
        result = tr.visits
        self._status(self._pull(8))
        require(self._pull(24) == pc and not self.calls, "Wrong interrupt return")
        self.run(pc, stop=(moth.ADMIT,), limit=5)
        require(self.pc == moth.ADMIT and tr.elapsed == (70 if pc == BRANCH else 48), "Wrong poll after RTI")
        return result, tr.elapsed

    def task(self, phase, start):
        self._ports = {0x7F5E: 0}
        self.run(moth.ADMIT, stop=(IDLE, moth.PLAYER), limit=9000)
        tr = self.trace
        require(self.pc in (IDLE, moth.PLAYER) and not tr.dma, "Unexpected main-thread exit or DMA")
        if self.pc == moth.PLAYER:
            require(moth.READY in tr and cx.ENTRY not in tr, "Early command or missing player gate")
            tr.visits.append(state(self, self.pc, tr.elapsed))
            return tr.visits, tr.elapsed, 0
        require(moth.READY not in tr and tr.count(cx.ENTRY) == tr.count(cx.RETURN) == 1, "Unexpected READY pass")
        _, _, ticks = cx.work(self)
        cost = cx.timing(start+tr.start[cx.ENTRY], phase.odd, ticks)
        at = tr.start[cx.RETURN]
        visits = [(pc, t+(cost.extra if t >= at else 0), *regs) for pc, t, *regs in tr.visits]
        return visits, tr.elapsed+cost.extra, cost.extra


def predict(image, low, phase, pc, offset, pads):
    """Advance before opening any of the later samples or expected callback clocks."""
    require(phase.display == FIRST and len(pads) == LAST-FIRST+1, "Expected 166 input words")
    p = Scheduler(image, low)
    for i, pad in enumerate(pads, FIRST):
        require(100 <= offset < 160 and not offset % 2, "Unsupported interrupt")
        handler, resume = p.post(pc, pad)
        dma = dma_cost(phase.origin+offset, [(94+1436, 8, 544)])
        start = offset+7392+dma+52+resume
        visits = [(q, offset+t+(dma if t >= 1436 else 0), *r) for q, t, *r in handler]
        main, elapsed, extra = p.task(phase, start)
        visits.extend((q, start+t, *r) for q, t, *r in main)
        schedule = [(q, cx.stamp(phase, t), *r) for q, t, *r in visits]
        stop = start+elapsed
        if p.pc == moth.PLAYER:
            require(i == LAST, "Premature player")
            yield phase, pc, schedule, dma, extra, None
            return
        low = bytes(p._ram[0x7E0000+n] for n in range(8192))
        yield phase, pc, schedule, dma, extra, low
        pc, offset = interrupt(stop-cpu.BUDGET+4*phase.odd)
        phase = phase.at(i+1)
    raise ValueError("No player call")


def bridge(seed, rows):
    """Derive the first block. Only the remaining responses and lengths are external."""
    init = dict(cycles=seed.origin, x=seed.remaining, y=seed.cursor)
    polls, sizes, modes = cpu.structure(rows)
    first, end, header, _ = receiver.Active(init).run_block(seed)
    polls[0x83EB][:seed.remaining] = first
    polls[0x83FB][0] = end
    polls[0x8447][0] = header
    transfer = cpu.Transfer(init).simulate(polls, sizes, modes)
    pc, vector, _ = transfer.interrupts[-1]
    phase = transfer.current
    return phase, pc, vector-phase.origin


def case(base, pairs, root, key):
    folder = pairs/key/"normal"
    image = (folder/"source.sfc").read_bytes()
    require(sha1(image).hexdigest() == moth.asm.REVISIONS["X2"], "Unexpected X2 ROM")
    archive = folder/"recording.bk2"
    seed = receiver.read_seed(archive, key)
    start = bridge(seed, cpu.observations(base/key/"counts.csv"))
    with ZipFile(archive) as z:
        lines = z.read("Input Log.txt").decode("utf-8-sig").splitlines()
    require(lines[:2] == ["[Input]", cx.nmi.KEY] and lines[-1] == "[/Input]", "Unexpected controller layout")
    pads = [cx.nmi.buttons(lines[i+1]) for i in range(FIRST, LAST+1)]
    memory = root/Path(live.MOVIES[key][1]).stem/"scene-memory.bin"
    with memory.open("rb") as stream:
        stream.seek((FIRST-1)*8192)
        seed_low = stream.read(8192)
    run = list(predict(image, seed_low, *start, pads))
    # Subsequent low WRAM and hook records only enter the comparison.
    expected = memory.read_bytes()
    events = moth.grouping(live.events(folder/"beam.csv", key))
    totals, sites, interrupts = Counter(), Counter(), Counter()
    selected = []
    for phase, pc, schedule, dma, extra, low in run:
        i = phase.display
        block = events[i]
        if i == LAST:
            block = block[:1+next(j for j, e in enumerate(block) if e["pc"] == moth.PLAYER)]
        else:
            require(low == expected[i*8192:(i+1)*8192], f"Different low WRAM at {key} {i}")
            totals["bytes"] += 8192
        require(len(block) == len(schedule) and block[0]["stacked"] == pc and
                block[0]["status"] == schedule[0][5], "Changed callback count or interrupt return")
        for row, ref in zip(schedule, block, strict=True):
            require(row == tuple(ref[k] for k in ("pc", "cycles", *REGS)) and phase.matches(ref),
                    f"Different callback at {key} {i} ${row[0]:06X}")
            sites[f"{row[0]:06X}"] += 1
        interrupts[f"{pc:04X}"] += 1
        times = [row[1]-phase.origin for row in schedule]
        totals.update(dict(callbacks=len(schedule), dma=dma, retries=extra, toAdmit=times[4]-times[0]))
        if i in (24, 25, 26, 53, 54, 58, 137, 138, 187, 188, 189):
            selected.append([i, f"{pc:04X}", times[0], times[4], times[-1], len(times)])
    totals["throughPlayer"] = run[-1][2][-1][1]-run[0][2][0][1]
    return dict(returns=dict(sorted(interrupts.items())), sites=dict(sorted(sites.items())),
                totals=dict(totals), selected=selected, at189=times)


def evidence(base, pairs, root):
    existing = json.loads(moth.DEST.with_suffix(".json").read_bytes())
    prior = json.loads(receiver.DEST.with_suffix(".json").read_bytes())
    moth.verify(existing)
    receiver.verify(prior)
    rows = [case(base, pairs, root, key) for key in cpu.ROUTES]
    require(len(rows) == 2 and rows[0] == rows[1], "The two entrances have different READY schedules")
    require(receiver.evidence(base, pairs, root) == prior and moth.private(pairs, root) == existing,
            "Changed original playback or receiver evidence")
    return dict(schema=1, rom=existing["rom"], cases=list(cpu.ROUTES), module=prior["module"], **rows[0])


def verify(data):
    require(set(data) == {"schema", "rom", "module", "cases", "returns", "sites", "totals", "selected", "at189"}
            and data["schema"] == 1 and data["rom"] == moth.asm.REVISIONS["X2"] and data["module"] == receiver.MODULE
            and data["cases"] == list(cpu.ROUTES), "Unknown READY receipt")
    count = LAST-FIRST
    sites = {pc: count+1 for pc in (moth.VECTOR, 0x7E2027, 0x7E2034, moth.RTI, moth.ADMIT)}
    sites.update({pc: count for pc in (cx.LIST, cx.FIRST, cx.ENTRY, cx.RETURN, 0x812B)})
    sites.update({pc: 1 for pc in (moth.READY, 0x98FB, 0xCE75, moth.PLAYER)})
    sites.update({0x811F: 6*count, 0x817C: count+15, 0x817E: count+15})
    require(data["sites"] == {f"{pc:06X}": n for pc, n in sites.items()} and
            data["returns"] == {"8100": 96, "8103": 70}, "Wrong task or interrupt counts")
    prior = json.loads(cx.DEST.with_suffix(".json").read_bytes())
    cx.verify(prior)
    elapsed = count*262*1364-4*(count//2)+16582-118
    dma = 726824
    admit = (count+1)*(7392+52+9*40)+96*48+70*70+dma
    require(data["totals"] == dict(bytes=8192*count, callbacks=sum(sites.values()), dma=dma,
            retries=prior["totals"]["extra"], toAdmit=admit, throughPlayer=elapsed), "Wrong aggregate")
    require([row[0] for row in data["selected"]] == [24, 25, 26, 53, 54, 58, 137, 138, 187, 188, 189],
            "Wrong display selection")
    phase = moth.vblank_phase(24, 2236703446)
    for i, pc, offset, start, stop, visits in data["selected"]:
        field = phase.at(i)
        require(pc in data["returns"] and type(offset) is int and not offset % 2 and 100 <= offset < 160,
                "Wrong idle return")
        dma = dma_cost(field.origin+offset, [(94+1436, 8, 544)])
        resume = 70 if pc == "8103" else 48
        u = offset+7392+dma+52+resume
        require(start == cx.stamp(field, u)-field.origin and start < stop < cpu.BUDGET and not stop % 2
                and visits == (9 if i == LAST else 18+2*int(i <= 52 and i % 2 == 0)), "Changed admission")
    require(data["selected"][0] == [24, "8103", 118, 12368, 32886, 20] and
            data["selected"][-1] == [189, "8103", 132, 12390, 16582, 9], "Changed endpoints")
    field = phase.at(LAST)
    dma = dma_cost(field.origin+132, [(94+1436, 8, 544)])
    rti = 132+7392+dma
    main = rti+52+70
    require(data["at189"] == [132, 10810, 11102]+[cx.stamp(field, t)-field.origin for t in
            (rti, main, main+740, main+740+2200, main+740+2736, main+740+3332)], "Changed first player gate")


def render(data):
    verify(data)
    table = "\n".join(f"| {i} | `${pc}` | {v:,} | {a:,} | {s:,} | {n} |"
                      for i, pc, v, a, s, n in data["selected"])
    return f"""# P01 · One scheduler state from READY to the X2 Moth player

The same execution predicts the first player call in both entrances.
At display **189** the vector arrives at V225+132. The player call
at `$00:CEA4` follows **16,582** master clocks after the V225
origin. That is **{data["totals"]["throughPlayer"]:,}** clocks from the vector at 24.
For each route, all **{data["totals"]["callbacks"]:,}** callbacks match in order,
absolute time, beam and A, X, Y, P, D, DBR and S. The stacked PC and
status also agree on all 166 deliveries.

## Inputs and limits

- Begin with the [active receiver](p01-moth-receiver.md) in the movie
  archive. The [transfer clock](p01-moth-transfer.md) still needs the
  response counts and block lengths **after** the first terminal
  header. The model uses the clock, return PC and field that result
  from this computation at the next ordinary post.
- Seed **one** 8 KiB low-WRAM image from sample 23. The initial
  scheduler convention is native mode, P = `$34` before the poll,
  A high byte 1, D zero, DBR six and Y from the suspended task's
  saved byte at `$013A`. Rebuild the two code copies and default
  control bindings from the X2 USA image. Supply the movie's pad
  words and an idle second controller. Model the same ready port,
  zero flag at `$7E:FFFE` and ignored `$70:0006` seed mirror as in
  the [separate service](p01-moth-nmi.md) and [list](p01-moth-cx4.md) checks.
- Advance through the arrival at the first player call before reading
  comparison samples. The **{data["totals"]["bytes"]:,}** byte comparisons
  per route cover all of low WRAM after each pass from 24 through 188.
  From 138 the input state differs between routes. Each prediction is
  checked against its own route. High WRAM, pixels, physical hardware
  timing and the player body are outside this comparison.

## Which instruction is interrupted

[Scheduler assembly](../native-code/x2/x2-boot-scheduler.md) uses
M8/X8 in the idle loop. All file offsets below are headerless.

| Bus | File | Instruction or transition | Rule in this interval |
| --- | --- | --- | --- |
| `$00:80F8` | `$0000F8` | `REP #$10`, `LDX #$02FF`, `TXS`, `SEP #$30` | Rebuild the scheduler stack and narrow both operands. |
| `$00:8100` | `$000100` | `LDA $09CE` | 32 clocks. Sample the pending interrupt at +24. |
| `$00:8103` | `$000103` | `BEQ $8100` | 22 clocks while Z is set. Sample at +48 from the load. |
| `$00:8105` | `$000105` | `INC $09CB` | First admitted scheduler instruction. |
| `$00:8156` | `$000156` | `RTS` | Resume the saved call stack belonging to the slot selected by `$A0`. |
| `$00:817E` | `$00017E` | `BRA $8118` | Suspend the task, preserving its nesting until the next restore. |
| `$00:812B` | `$00012B` | `STZ $09CE` | Clear the post before evaluating slot six. |

Count 1,324 usable clocks per line, removing four from odd line 240.
If the sample at +24 reaches V225+6, the return PC is `$8103`.
Otherwise test +48 for `$8100` and skip only complete 54-clock pairs.
Entry to the relocated vector costs another 94. The sole 544-byte DMA
halts after 1,436 clocks of handler work. The service consumes 7,392
CPU clocks before RTI and RTI itself takes 52. Undo the interrupt
pushes, including the saved P. In **70** cases a stale Z makes the
interrupted `BEQ` branch before loading the new post. These cases
take 70 clocks after RTI, versus 48 for the **96** returns at `$8100`.
The two costs differ by 22 even when the handler does identical work.

All 165 passes make the [CX4 submission](p01-moth-cx4.md), including
the 35 with no READY record. There are 165 yields of task zero and
15 more in slot four. The latter resumes its nested call before
finishing at 54. The test retains those call frames independently.
It also charges {data["totals"]["retries"]:,} clocks for extra CX4 polls.
A fixed cost per display would lose the next stack and beam prediction.

## Selected clocks relative to V225

The final site is `$812B` through 188 and `$CEA4` on 189.

| Display | Saved PC | Vector | Admission | Final site | Callbacks |
| ---: | --- | ---: | ---: | ---: | ---: |
{table}

## The 204 clocks before the random update

On 189 the [ordinary gate](../native-code/x2/x2-boss-victory.md)
at `$00:98D6` (file `$0018D6`) follows admission by 740 usable clocks plus one 40-clock refresh.
The unpaused path calls [the input mapper](../native-code/x2/x2-actor-pararoid-r5.md)
at `$00:E52E` (file `$00652E`). It saves the old held word and
combines directions with the six action bindings at `$7E:FFC0..FFC5`.
`$00:E56B` tests each enabled mask. The update stores the new held word
at `$0A0E` and computes the rising edges at `$0A12`.

Leaving all six masks zero skips **34 clocks per binding** at this
gate. Loading the defaults at `$00:82A7` restores 204 clocks. From
`$98D6` the intrinsic intervals are then 2,200 to `$98FB`, 2,736 to
`$CE75` and 3,332 to `$CEA4 JSL $089428`. The 204-clock difference
is a control on the native model. It does not diagnose an XSharp
error at 483. The [compiled comparison](p01-moth-cx4.md) covers
the command helpers separately. This study stops before the
player call and does not settle the later lost posts.

## Reproduction

Run `python3 -B tools/parity/native_x2_moth_ready.py` to check the
[receipt](p01-moth-ready.json) and regenerate the text in memory.
Use `--private DIR --moth-pairs PAIRS --reference-dir ROOT` with
the three private directories of the [receiver test](p01-moth-receiver.md).
Add `--write` to replace the two public files from paired evidence.
The optional replay test accepts `XSHARP_TEST_MOTH_TIMING`,
`XSHARP_TEST_MOTH_PAIRS` and `XSHARP_TEST_SCENE_DIR`. No input
word, image, memory dump, state or transfer contents are exported.
"""


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    for name in ("private", "moth-pairs", "reference-dir"):
        parser.add_argument("--"+name, type=Path)
    parser.add_argument("--write", action="store_true")
    args = parser.parse_args()
    roots = args.private, args.moth_pairs, args.reference_dir
    if any(roots) or args.write:
        require(all(roots), "Supply all three private roots")
        data = evidence(*roots)
    else:
        data = json.loads(DEST.with_suffix(".json").read_bytes())
    text = render(data)
    for suffix, content in ((".json", json.dumps(data, indent=2)+"\n"), (".md", text)):
        path = DEST.with_suffix(suffix)
        if args.write:
            path.write_text(content, encoding="utf-8", newline="\n")
        else:
            require(path.read_text(encoding="utf-8") == content, f"Stale {path.name}")
    print("Checked the Moth READY schedule and first player gate.")


if __name__ == "__main__":
    main()
