"""P04. Predict X3 USA Catfish scheduler visits from a suspended LDA $09CE."""
import argparse
from collections import Counter
from hashlib import sha1
import json
from pathlib import Path

from linux_movie_audit import require
import linux_x3_catfish_full as capture
import native_x3_frost_carry as carry
import native_x3_frost_complete as complete
from native_x3_catfish_workers import WORKERS
from native_x3_frost_origin import WRAM, boot, clk, fp, live, rx, scenes, TaskProbe
from native_x3_frost_carry import origin

SITES = frozenset(capture.SITES)
WAIT = fp.WAIT
DEST = live.DEST / "p04-catfish-heart"


def access(pc, mar, debt, stack):
    """First half of a slow read on the archived BSNESv115+ build."""
    require(pc == mar+1 and WAIT <= mar <= WAIT+2 and debt in (2, 4) and len(stack) == rx.PAGE,
            "Expected the saved absolute read")
    slot = 0xEC8 if mar == WAIT else 0xED8
    caller = (0xEF8, 0x35681) if mar == WAIT else (0xF08, 0x313B4 if mar == WAIT+1 else 0x313D4)
    for offset, address in ((slot, 0x10E977), caller, (0xF28, 0x11EB17)):
        require(int.from_bytes(stack[offset:offset+8], "little") == rx.HOST+address,
                "Different suspended read or fetch")
    # Three program bytes then the read from WRAM. lastCycle samples before that final read.
    left = 32-8*(mar-WAIT)-debt
    require(left-8 >= 6, "LDA cannot see the NMI at the last-cycle test")
    return left+94


def restore_event_links(p, data):
    """Retired pickups can remain linked without a live low-WRAM slot."""
    first, start = 0xF800, 0xFA02
    end = p.word(0x7EFA00)
    require(p.word(0x7EF800) == start and start < end <= start + 1024 and (end-start) % 5 == 0,
            "Invalid placement directory")
    pages = rx.pages(data, set(range((WRAM+first)//rx.PAGE, (WRAM+end-1)//rx.PAGE+1)))

    def read(address):
        page, index = divmod(WRAM+address, rx.PAGE)
        return pages[page][index]

    # The ROM still supplies all columns and placements. A different
    # directory cannot lend its owner flags to this scene.
    require(all(read(at) == p.byte(0x7E0000+at) for at in range(first, end)
                if at < start or (at-start) % 5), "Changed saved placement directory")
    for at in range(start, end, 5):
        p.put(0x7E0000+at, read(at))


def restore(image, data):
    require(sha1(image).hexdigest() == fp.asm.REVISIONS["X3"], "Unexpected USA revision")
    pages = {p//rx.PAGE for p in (rx.COUNTER, rx.CPU, rx.SMP, WRAM+0xFFFE)}
    pages.update(range(WRAM//rx.PAGE, (WRAM+scenes.SIZE-1)//rx.PAGE+1))
    blocks = rx.pages(data, pages)

    def read(address, n=1, *, signed=False):
        page, at = divmod(address, rx.PAGE)
        require(at+n <= rx.PAGE, "Split register")
        return int.from_bytes(blocks[page][at:at+n], "little", signed=signed)

    cpu = rx.CPU
    clock = read(rx.COUNTER, 8)
    phase = boot.moth.vblank_phase(1, clock)
    seed = rx.Seed(clock, 1, 0, 0, read(cpu+0x48, 8), read(rx.SMP+0x20, 8), read(rx.SMP+0x28, 8, signed=True))
    require(clock == phase.origin and (seed.cpu_rate, seed.receiver_rate) == (clk.CPU_HZ, 2050560),
            "Unexpected initial device clocks")
    pc, mar = read(cpu+8, 3), read(cpu+0x28, 3)
    offset = access(pc, mar, seed.debt, rx.cpu_page(data))
    rx.device_phase(data, clock, 4-seed.debt)
    status = [read(cpu+25+i) for i in range(8)]
    require(max(status) == 1 and not read(cpu+33), "Expected native status bits")
    initial = bytes(read(WRAM+i) for i in range(scenes.SIZE))
    p = TaskProbe(image, initial, y=read(cpu+16, 2))
    restore_event_links(p, data)
    require(boot.state(p) == (read(cpu+12, 2), read(cpu+14, 2), read(cpu+16, 2),
                              sum(b << i for i, b in enumerate(status)), read(cpu+22, 2),
                              read(cpu+24), read(cpu+20, 2)), "Unexpected initial registers")
    p.put(0x7EFFFE, read(WRAM+0xFFFE))
    require(not p.byte(0x09CE) and p.byte(0x7EFFFE) == read(rx.SMP+0x86), "Changed pending post or receiver")
    boot.check_high(data, {k: p.byte(k) for at, count in ((0x7E2000, 0x622), (0x7E26A0, 0x55), (0x7FD000, 2))
                           for k in range(at, at+count)})
    # The suspended instruction has yet to load the post. Account only for its residual time.
    p.run(WAIT, stop=(WAIT+3,), limit=1)
    require(p.pc == WAIT+3 and p.low() == initial, "Changed scheduler wait")
    return p, phase, offset, (pc, mar, seed.debt)


def replay(image, archive, key, *, before_step=None):
    """Only the accepted image, the embedded state and the P1 input log drive the prediction."""
    name = capture.KEYS[key]
    data = rx.read_verified_state(archive, scenes.SCENES[name][2])
    p, phase, offset, start = restore(image, data)
    low, pc, steps, pending = p.low(), WAIT+3, [], []
    for i, pad in enumerate(origin.inputs(archive, scene=name), 1):
        if before_step is not None:
            before_step(p, phase.at(i), pc, offset, pending)
        step, pending = carry.advance(p, phase.at(i), pc, offset, pad, pending, sites=SITES)
        steps.append(step)
        pc, offset = step.display.following
    require(pc in carry.IDLE and not pending, "Unfinished terminal visit")
    return low, start, steps


def compare(low, start, steps, pair, root, key, *, task_switches=()):
    name = capture.KEYS[key]
    reference = scenes.load_scene(root, name)
    require(len(steps)+1 == len(reference) and reference.sample(0) == low, "Different input count or origin")
    for i, s in enumerate(steps, 1):
        require(s.display.phase.display == i and s.display.low == reference.sample(i),
                f"{key} low-WRAM difference at {i}")
    events = capture.paired(pair, key, root)
    stream = iter(events)
    origin.compare_callbacks([s.display for s in steps], stream)
    require(next(stream, None) is None, "Unexpected callback after the terminal visit")
    require([(r["frame"], r["post"]) for r in events if r["pc"] == fp.POST] ==
            [(i, s.posted) for i, s in enumerate(steps, 1)], "Different pending posts")
    if key in ("HC", "NC", "AC"):
        worker_posts(events, steps, {i for i, s in enumerate(steps, 1) if s.posted})
    return complete.ports(pair/key/"normal/ports.csv", steps, initial_pc=start[0], task_switches=task_switches)


def worker_posts(events, steps, held=()):
    """Check private post and owner observations independently of CPU register equivalence."""
    active = [s.display.phase.display for s in steps if s.display.vector not in carry.IDLE
              and s.display.phase.display not in held]
    idle = [r for r in events if r["pc"] == fp.POST and r["current"] == 96 and r["stacked"] in carry.IDLE]
    finished = [r["frame"]+1 for r in events if r["pc"] == 0xB816]
    require([r["frame"] for r in idle] == finished, "Different owner after retirement")
    for pc, value in ((0x8108, 255), (0x812E, 255), (0x8131, 0)):
        # If H0 interrupts the player task, the previous pass acknowledges after RTI.
        # A worker interruption occurs after STZ and allows a fresh dispatch at this input.
        shift = int(pc != 0x8108)
        require([(r["frame"], r["post"]) for r in events if r["pc"] == pc] ==
                [(i, value) for i in range(1, len(steps)+1) if i+shift not in held],
                "Unexpected dispatch or acknowledgement")
    for pc, post in ((0x8189, 255), (0x819E, 255), (0x81A0, 255), (0x8159, 0)):
        rows = [r for r in events if r["pc"] == pc and
                (pc != 0x8159 or r["current"] == 96) and (pc != 0x8189 or r["post"])]
        require([(r["frame"], r["current"], r["post"]) for r in rows] == [(i, 96, post) for i in active],
                "Different slot or post at worker handoff")
    require(all(r["current"] == 96 and r["sp"] == 0x2BA for r in events if r["pc"] == 0x8189),
            "Wrong polling context")


def handoff(previous, current):
    """Locate the negative test AFTER RTI. A BIT from the preceding interval can be stale."""
    from native_x2_moth_gameplay import elapsed
    d = current.display
    row = carry.decision(previous, current)
    v, = (r for r in d.rows if r[0] == fp.POST)
    row["registers"] = [v[j] for j in (2, 3, 4, 6, 7, 8)]
    rti = next(i for i, r in enumerate(d.rows) if r[0] == origin.NMI[-1])
    path = d.rows[rti:rti+5]
    require([r[0] for r in path] == [0x7E2042, 0x8189, 0x819E, 0x81A0, 0x8108],
            f"Unexpected continuation at {d.phase.display}")
    _, bit, save, jump, dispatch = path
    require((bit[5] & 48, *bit[6:]) == (32, 0, 6, 0x2BA) and
            (save[2], save[3], save[5] & 48, *save[6:]) == (0x2B5, 96, 16, 0, 6, 0x2B5) and
            save[2:] == jump[2:] and dispatch[8] == 0x2FF, "Worker stack or width changed")
    positions = [elapsed(d.phase, r[1]) for r in path]
    costs = [b-a for a, b in zip(positions, positions[1:])]
    require(costs[1:] == [280, 38, 154], "Unexpected conditional suspension cost")
    row["resumeToBit"] = costs[0]-52
    row["toDispatch"] = positions[-1]-positions[0]-52
    return row


def describe(low, start, steps, key):
    point = carry.point
    visits = Counter(point(r[0]) for s in steps for r in s.display.rows)
    writes = Counter(point(r[0]) for s in steps for r in s.transfers)
    returns = Counter(point(s.display.vector) for s in steps)
    first = steps[0].display
    last, offset = steps[-1].display.following
    slots = {point(pc): [s.display.phase.display for s in steps for r in s.display.rows if r[0] == pc]
             for pc in (0xB1FC, 0xB730, 0xB816)}
    meter = Counter(s.display.phase.display for s in steps for r in s.display.rows if r[0] == 0x01EA26)
    workers = [handoff(a, b) for a, b in zip(steps, steps[1:]) if a.acceptance and not b.posted]
    held = {i for i, s in enumerate(steps, 1) if s.posted}
    require((not held or key == "AC" and 1 not in held and all(i-1 not in held for i in held))
            and all(sum(r[0] == complete.PLAYER for r in s.display.rows) == int(i not in held) and
                    sum(r[0] == complete.ACK for r in s.display.rows) == int(i+1 not in held)
                    for i, s in enumerate(steps, 1)), "Changed player calls or post acknowledgements")
    return dict(schema=1, case="P04", game="X3 USA", route=key, inputs=len(steps),
                origin=first.phase.origin, initial=[point(start[0]), point(start[1]), start[2]],
                first=[point(first.vector), first.rows[0][1]-first.phase.origin],
                next=[point(last), offset], lowBytes=len(low)*(len(steps)+1),
                images=len(capture.screens(key)), pending=sum(bool(s.posted) for s in steps),
                callbacks=visits.total(), sites=dict(sorted(visits.items())), vectors=dict(sorted(returns.items())),
                transfers=writes.total(), strobeSites=dict(sorted(writes.items())),
                payload=sum(sum(s.display.sizes) for s in steps), loader=slots,
                meter=[[i, n] for i, n in sorted(meter.items())], workers=workers)


def evidence(pair, root, key="HC"):
    archive = root/capture.KEYS[key]/"source.bk2"
    prediction = replay(fp.asm.load_game("X3"), archive, key)
    count = compare(*prediction, pair, root, key)
    result = describe(*prediction, key)
    require(count == 3*result["transfers"]+2*(result["inputs"]-result["pending"]),
            "Unexpected number of port callbacks")
    return result


def verify_workers(data, *, held=()):
    """Use the independent earlier windows only as cross-checks on the completed result."""
    known = WORKERS[capture.KEYS[data["route"]]]
    workers = data["workers"]
    require([w["display"] for w in workers] == sorted(known), "Changed interrupted displays")
    expected = Counter()
    base = boot.moth.vblank_phase(1, data["origin"])
    for w in workers:
        v = known[w["display"]]
        require((w["saved"], w["registers"], w["status"]) ==
                (carry.point(v.pc), [v.a, v.x, v.y, 0, v.db, v.stack], v.status),
                "Different saved PC, registers, stack or P")
        expected[w["saved"]] += 1
        cross, left, right = w["sample"]
        pc, start, test, finish = w["interrupt"]
        if v.sample_pc is not None:
            # The old low-memory check may stop after a register-only operation.
            require(carry.point(v.sample_pc) in (cross, pc), "Changed low-memory stop")
        require(left < 0 <= right and (pc == cross and left == start and finish in (right, right+2) or
                                      start >= right) and start < test < finish and test >= 6,
                "Invalid crossing or acceptance")
        phase = base.at(w["display"])
        require(origin.stamp(phase, finish+94) == phase.origin+w["entry"] and
                w["entry"] < w["returnTime"] and (w["atH0"], w["atVector"], w["waits"], w["player"]) ==
                (0, 0, 0, 1) and w["transferBytes"] > 0 and w["resumeToBit"] >= 0 and
                w["toDispatch"] == w["resumeToBit"]+472, "Different admission or timing")
    observed = Counter(data["vectors"])
    for pc in carry.IDLE:
        observed.pop(carry.point(pc), None)
    expected.update(row["saved"] for row in held)
    require(observed == expected, "Different active returns")


def verify(data):
    require((data["schema"], data["case"], data["game"], data["route"], data["inputs"]) ==
            (1, "P04", "X3 USA", "HC", 481), "Wrong evidence")
    require(data["initial"] == ["008106", "008105", 2] and data["first"] == ["008106", 108] and
            data["origin"] == 4800089648 and data["next"] == ["008106", 108], "Changed LDA or last boundary")
    require(data["lowBytes"] == 482*scenes.SIZE and data["images"] == len(capture.screens("HC")) == 36 and
            data["pending"] == 0 and data["vectors"].get("008103") == 203 and
            data["vectors"].get("008106") == 267, "Different coverage or pending task")
    regular = (0x7E2000, 0x7E2027, 0x7E2034, 0x7E2042, 0x8108, 0x9987, 0x9C54, 0xDD59, 0x038DAE,
               0x038DEC, 0x7E26C8, 0x7E26F4, 0x038DF0, 0x998C, 0x812E, 0x8131)
    expected = dict.fromkeys(regular, 481)
    expected.update({0x8148: 4, 0x8159: 512, 0x817F: 501, 0x8189: 967, 0x819E: 11, 0x81A0: 11,
                     0xB1FC: 1, 0xB730: 3, 0xB816: 3, 0x01EA26: 56})
    require(data["sites"] == {carry.point(k): n for k, n in expected.items()} and
            sum(expected.values()) == data["callbacks"] == 9765, "Different callback totals")
    require(data["strobeSites"] == {"7E2076": 481, "7E2096": 141, "7E20B9": 172,
                                   "7E2270": 183, "7E249A": 382} and
            data["transfers"] == 1359 and data["payload"] == 440224, "Different DMA")
    require(data["loader"] == {"00B1FC": [305], "00B730": [305, 316, 320], "00B816": [311, 318, 323]}
            and data["meter"] == [[i, 7] for i in range(195, 203)], "Different loader or meter")
    verify_workers(data)
    rows = data["workers"]
    require([w["resumeToBit"] for w in rows] == [3142, 280, 944, 728, 1398, 468, 578, 378, 532, 2218, 3038]
            and rows[0]["interrupt"] == ["00B779", -10, 20, 28] and
            rows[5]["sample"] == ["00B7BD", -22, 10] and rows[5]["interrupt"] == ["00B7BF", 10, 34, 42]
            and rows[-2]["sample"] == ["008189", -24, 8] and rows[-2]["interrupt"] == ["00818C", 8, 16, 24],
            "Changed shift, old test, or residual work")


def table(data):
    lines = ["| Input | H0 PC | Last PC | Test | Return PC | P | Entry | After RTI to BIT | To dispatch |",
             "|---:|---|---|---:|---|---|---:|---:|---:|"]
    for w in data["workers"]:
        pc, _, test, _ = w["interrupt"]
        lines.append(f"| {w['display']} | ${w['sample'][0][2:]} | ${pc[2:]} | {test} | ${w['saved'][2:]} | "
                     f"${w['status']:02X} | {w['entry']} | {w['resumeToBit']:,} | {w['toDispatch']:,} |")
    return "\n".join(lines)


def render(data):
    verify(data)
    return f"""# P04 · X3 USA · Catfish Heart Tank

All **481 inputs** admit the player once at $00:9C54. The staging
worker is still active at 11 interrupts. Suspending the player there
would lose 11 updates. The earlier [worker checks](../native-x3-catfish-workers/README.md)
entered from local memory and selected return PCs. This calculation
predicts the PCs and the time of each interrupt from the original
saved instruction through the last input.

## Start at the unfinished read

Use the [same CPU and bus model as Frost Shield](p02-frost-complete.md).
The archive has CPU PC $008106 and MAR $008105. It is two clocks
into the high address operand of `LDA $09CE` at $00:8103, file $000103.
The slow opcode and low operand have already used 16 clocks. The
suspended read leaves six and the data read eight. The last-cycle
test at H6 accepts the NMI. Stack $8106 and allow 94 more clocks
to reach $7E:2000 at H108. Restarting the instruction for its full 32
clocks would shift this visit by 18. The archived CPU call chain,
device rates, phase and mirror of the RAM code are checked on restore.

The remaining idle interrupts stack either $8103 or $8106. Totals
including the first are 203 and 267. The [loader](../native-code/x3/x3-service-00b1dc.md)
starts at $B1FC on 305. Its staging task starts at $B730 on 305,
316 and 320 and reaches $B816 on 311, 318 and 323. Entry S=$02BF,
D=0, DBR=$06, M8/X8. The last jump retires it with M8/X16.
For bank $00 use the low 15 bits of the address as the file offset.
The [Heart Tank loop](../native-code/x3/x3-life-cycle.md) at
$01:EA26, file $00EA26, executes seven times per input on 195–202.
It toggles bit 2 at DBR:$6003+X with X decreasing from $18 to zero
by four. These 56 visits precede all three worker launches.

## Which instruction accepts

H0 is V225 at the start of the named input. H0 PC is the operation
straddling or ending at the sampling boundary. Last PC is the one
whose final-cycle test accepts NMI. P belongs to the interrupted task.
Entry is the clock of $7E:2000 relative to H0. Both last columns count
CPU clocks from the end of the 52-clock RTI, excluding refresh, to
the next negative test and to $00:8108 respectively.

{table(data)}

* **306.** $00:B779 `ASL $FD` uses M8, word indexes and D=0.
  The 38-clock operation runs from −10 to +28. It samples at +20
  before the eight-clock write. Carry receives the old high bit.
  Check $B77B, P=$27 and vector entry at +122.
* **311.** $B7BD `SBC $04` finishes at +10 with a new word in A.
  $B7BF `STA $FB` is the first operation that changes the remaining
  count in WRAM. The [earlier comparison](../native-x3-catfish-workers/README.md)
  could stop just before the store because the subtraction only
  affects the CPU. For timing, keep the subtraction crossing H0
  and accept at +34 during the store.
* **322.** $8189 `BIT $09CE` runs from −24 to +8. Its test at
  H0 is six clocks early. The byte is still zero. The untaken BMI
  accepts at +16, so RTI returns to $818E with P=$26. Execute
  RTS with the old $B764 still on the stack. The new post becomes
  actionable at the next test 2,218 clocks after RTI.

## Pass the post between stacks

In all 11 cases $09CE is zero at H0 and at vector entry. The preceding
pass cleared it at $812E before dispatching descriptor $60. The NMI
can transfer data, read P1 and set $09CE to $FF. After RTI the
[staging loop](../native-code/x3/x3-resource-worker.md) continues.
Of 967 tests at $8189, 956 read zero. Each of the other 11 suspends
the worker exactly once.

```asm
; Bank $00, D=0, DBR=$06. The caller entered with word indexes.
8187  SEP #$20       ; byte A, retain the word X and Y
8189  BIT $09CE      ; N follows bit 7, S=$02BA
818C  BMI $818F      ; negative post requests suspension
818E  RTS            ; otherwise return to the waiting decoder
818F  PHX            ; two bytes
8190  PHY            ; two bytes
8191  PHP            ; saved P has X clear, S=$02B5
8192  REP #$20       ; word A
8194  SEP #$10       ; byte indexes only after both saves
8196  LDX $A0        ; current offset $60
8198  LDA #$0102     ; status two and count one
819B  STA $30,X      ; $90..91
819D  TSC            ; A receives the saved S
819E  STA $34,X      ; write $02B5 at $94..95
81A0  JMP $80FB      ; reset S to $02FF and reuse the pending post
```

This path uses two more stack bytes than the byte-index example in
the [shared service](../native-code/x3/x3-shared-00816e.md).
Allow 280 clocks from BIT to $819E, 38 to $81A0 and 154 to $8108.
The [X2 Moth decoder](p01-moth-full.md) also takes 318 then 154
from its negative test, with different PCs. In X3 the new pass
runs slot zero, visits the player and acknowledges the post. For
the final slot, status above one goes to $814B without decrementing
the count. Restore the task stack, P, Y and X. At $8159 S=$02BA
and $09CE is zero again. Testing only the last selected slot gives
three false interruptions on this route. In those cases $A0=$60
survives retirement but the interrupt returns to the idle loop.

## Evidence and reproduction

The [aggregate checks](p04-catfish-heart.json) cover {data["callbacks"]:,}
PC, clock and register comparisons, {data["transfers"]:,} DMA starts
({data["payload"]:,} bytes), the two HDMA controls per input and
{data["lowBytes"]:,} low-WRAM byte comparisons including the origin.
The calculation takes only the accepted USA ROM, embedded state
and input log. It reads the observation streams afterwards. Two
muted BizHawk 2.11 BSNESv115+ runs agree at {data["images"]} image
checkpoints. Each emitted one Waterbox hash warning and two X11
BadMatch warnings. The memory stream also agrees with the earlier
independent extraction. Images compare the two emulator modes only.
Free XSharp behavior, exact pixels against the engine, and untouched
high-memory regions remain open.

Use Python 3.14, Pillow and a fresh private folder outside Git.
Set `XSHARP_TEST_ROM_X3` to the accepted image. The reference root
must include the private Heart Tank directory with `source.bk2`
and `scene-memory.bin`. Keep the emulator, firmware, captures,
screens, logs and states private.

```sh
for mode in normal paused-a
do
  python -B tools/parity/linux_x3_catfish_full.py --key HC --mode "$mode" \\
    --base "$XSHARP_TEST_X3_CATFISH_END" --movie "$HEART_MOVIE" \\
    --emulator "$BIZHAWK" --image "$XSHARP_TEST_ROM_X3" --firmware "$CX4"
done
python -B tools/parity/native_x3_catfish_cpu.py --write \\
  --pair "$XSHARP_TEST_X3_CATFISH_END" --reference-dir "$XSHARP_TEST_X3_CAPTURES"
python -B tools/parity/test_x3_catfish_cpu.py
```

Without arguments the generator checks the published files offline.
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
    print("Verified P04 Catfish Heart Tank through the last input.")


if __name__ == "__main__":
    main()
