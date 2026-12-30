"""P01/G08. Locate the first blocked Moth camera interrupt from prior CPU state."""

import argparse
from base64 import b64encode
from hashlib import sha1
import json
from pathlib import Path
from zipfile import ZipFile

from linux_movie_audit import require
import linux_x2_moth_entry as moth
from managed_clock_control import run_control
import native_layouts as layouts
from native_probe import I, M, Probe, X
import native_x2_moth_cx4 as cx
import native_x2_moth_nmi as nmi
from native_x3_frost_post import Trace
from native_x3_poll_clock import USABLE
from test_x2_bank01_pickups import foreground
from test_x2_slidame_contact import fork


DEST = moth.live.DEST / "p01-moth-hold"
PLAYER = 0x09D8
BINDINGS = (64, 128, 32, 8, 4, 1)
SITES = (moth.ADMIT, moth.READY, 0x98FB, 0xCE75, 0xCEA4, 0xCEA8, 0xCF49, 0xCF4E)
WINDOW = 262*USABLE
# Visit 55, XSharp.Tests/Fixtures/Armor/x2-moth-approach-entry-main.csv at nmi.BUILD.
# Only the phase control uses these numbers. They do not seed the native replay.
CONTROL_PLAYER, CONTROL_MAIN = 21204, 298236


class MothTask(Probe):
    """Rebuild both layer directories, event links, bindings and helper code in private memory."""

    map_stage = 1

    def __init__(self, image, low):
        require(len(low) == 8192 and low[0x1FAD] == self.map_stage, "Unexpected X2 stage")
        super().__init__(image, db=6)
        self.calls = []
        self.run(0x801A, stop=(0x8047,), limit=4000)
        self.run(0x82A7, stop=(0x82B4,))
        self.run(0xCE41, limit=2000)
        self._ram.update(foreground(image, self.map_stage)._ram)
        spec = layouts.GAMES["X2"]
        row = layouts.pointer_rows(image, spec)[self.map_stage]
        layer = layouts.read_layer(layouts.Footprint(image), spec, row, True, descriptors=False)
        for i, value in enumerate(layer.layout.grid):
            y, x = divmod(i, layer.layout.width)
            self.put(0x7EEC00+32*y+x, value)
        for i, value in enumerate(layer.expanded()):
            self.put(0x7EA600+i, value)
        self.put(0x09C5, row[3], 3)
        self.put(0x09C8, row[8], 3)
        self.put(0x1FEC, row[3] >> 16)
        self.run(0xDB74, limit=4000)
        self.run(0xDB8B, limit=35000)
        self._ram.update({0x7E0000+i: v for i, v in enumerate(low)})
        self._ram.update({0x7E2000+i: v for i, v in enumerate(moth.asm.read(image, 0x088000, 0x5DE))})
        for a in (0x7F5E, 0x6620, 0x4212, 0x2142, 0x7EFFFE):
            self.put(a, 0)
        self.put(0x4210, 128)
        self.put(0x421A, 0, 2)
        require(tuple(self.byte(0x7EFFC0+i) for i in range(6)) == BINDINGS, "Nondefault bindings")
        # $DD34 reads the occupied byte of each five-byte event. Recover
        # active links from the preceding slot headers before scanning.
        for start, width, count in ((0x0D18, 64, 15), (0x1518, 48, 16),
                                    (0x1818, 32, 40), (0x1D18, 16, 16)):
            for slot in range(start, start+width*count, width):
                link = self.word(slot+12)
                if self.byte(slot) and 0xFA02 <= link <= 0xFE00 and (link-0xFA02) % 5 == 0:
                    self.put(0x7E0000+link, 1)
        self.trace = Trace(self)

    def _call_stack(self):
        return self.calls

    def _write(self, addr, value, bits):
        if addr == 0x700006:
            return
        super()._write(addr, value, bits)
        if 0x066220 <= addr <= 0x066629 or 0x066B00 <= addr < 0x066B80:
            self.put(addr, value, bits//8)

    def part(self, pc, end, limit=50000):
        self.run(pc, stop=(end,), limit=limit)
        require(self.pc == end and not self.trace.dma, f"Unexpected path from {pc:06X}")
        return self.trace.elapsed


def from_vector(p, vector, low, pad):
    """Start at an ordinary NMI. Consume queue lengths, saved registers and the new pad only."""
    kind, _, tiles, _ = nmi.requests(low, vector)
    require(kind != "held" and vector["stacked"] in (0x8100, 0x8103), "Need the waiting scheduler")
    before, result = nmi.service(p.image, vector, low, pad, tiles)
    p._ram.update({k: v for k, v in before._ram.items() if 0x7E0000 <= k < 0x7E2000})
    for k in ("db", "d", "a", "x", "y"):
        setattr(p, k, getattr(before, k))
    p.s = before.s+4
    p._status(vector["status"])
    p.calls.clear()
    rti = vector["cycles"]-moth.vblank_phase(vector["frame"], vector["cycles"]).origin+result.cpu+result.dma
    now = rti+52+p.part(vector["stacked"], moth.ADMIT, 8)
    times = {moth.RTI: rti, moth.ADMIT: now}
    now += p.part(moth.ADMIT, 0x8156)
    require(not p.calls, "Pending scheduler call")
    p.calls.append(("RTS", p.s))
    times[0xCEA4] = now+p.part(0x8156, 0xCEA4)
    for pc in SITES[1:4]:
        times[pc] = now+p.trace.start[pc]
    return times


def arm(p, delta):
    """Change just the named offsets at $CEA4. Execution stops at the same return site."""
    q = fork(p)
    q.trace = Trace(q)
    for off, value in delta.items():
        q.put(PLAYER+off, value)
    total = q.part(0xCEA4, 0xCEA8, 4000)
    tr = q.trace
    require(tr.count(0x08C530) == tr.count(0x08BE1A) == tr.count(0x08BE5C) == 1,
            "Unexpected direction or stock path")
    # Time from the branch itself to the common successor. Retain branch-taken costs.
    spans = [tr.start[end]-tr.start[pc] for pc, end in (
        (0x08C530, 0x089602), (0x08BE1A, 0x08BE58), (0x08BE5C, 0x08BE73))]
    hits = [f"{pc:06X}" for pc in (0x08C53B, 0x08C558, 0x08C55C, 0x08BE1C, 0x08BE30,
                                   0x08BE46, 0x08BE5E) if pc in tr]
    return q, dict(cycles=total, spans=spans, hits=hits)


class Camera(Trace):
    """Stop immediately after the first eligible CPU poll in the camera scan."""

    def __init__(self, p, until):
        self.until = until
        super().__init__(p)

    def clear(self):
        super().clear()
        self.accepted = False
        self.last = None

    def append(self, pc):
        before = self.elapsed
        super().append(pc)
        if self.elapsed >= self.until:
            # The observed edge has only one candidate instruction. Check
            # the last-cycle cost before accepting its interrupt sample.
            op = self.p.executed[pc, self.p.p & (M | X)]
            require(op.mnemonic == "LDY" and op.x == 16 and self.elapsed-before == 24,
                    "Another sampling instruction")
            self.accepted = self.elapsed-8 >= self.until
            self.last = before

    def __contains__(self, pc):
        return self.accepted or pc == cx.LIST


def hold(p, phase, cf49, pad):
    """Run the saved CPU through the interrupt, restoring it before the next instruction."""
    edge = WINDOW-4*phase.odd
    p.trace = tr = Camera(p, edge+6-cf49)
    p.run(0xCF49, stop=tr, limit=10000)
    require(tr.accepted and not tr.dma and p.byte(0x09CE) == 255, "Camera did not hold the post")
    pc = p.pc
    vector = cf49+tr.elapsed-edge+94
    info = dict(before=cf49+tr.last-edge, after=vector-94, pc=f"{pc:06X}", vector=vector,
                column=p.word(0) >> 5, passCount=tr.count(0xDCD6))
    cf4e = cf49+tr.start[0xCF4E]
    p._push(pc, 24)
    p._push(p.p, 8)
    p.p |= I
    p.put(0x4218, pad, 2)
    p.trace = Trace(p)
    new = phase.at(phase.display+1)
    ready = ((new.origin+130+255)//256)*256+33*128
    read = p.byte

    def busy(addr):
        if p._address(addr) == 0x4212:
            return int(cx.stamp(new, vector+p.trace.elapsed-4) < ready)
        return read(addr)

    p.byte = busy
    try:
        rti = vector+p.part(moth.VECTOR, moth.RTI, 2000)
    finally:
        del p.byte
    p._status(p._pull(8))
    require(p._pull(24) == pc and p.byte(0x09CE) == 255, "Held NMI changed the continuation")
    listed = rti+52+p.part(pc, cx.LIST)
    info.update(rti=rti, listed=listed, divider=new.origin % 256)
    return cf4e, info


PROGRAM = """
using XSharp.Engine.Parity;
using XSharp.Gameplay.X2;
using System.Text.Json;

var low = Convert.FromBase64String(Console.ReadLine()!);
var game = X2NormalGameplayClock.FromInitialState(new(1364, 0, 1), new(), new(), low, [64,128,32,8,4,1]);
var occupied = 0UL;
ushort weapons = 0;
for (int i = 0; i < 40; i++)
    if ((low[0x1818+32*i] | low[0x1819+32*i]) != 0) occupied |= 1UL << i;
for (int i = 0; i < 9; i++)
    if ((low[0x10D8+64*i] | low[0x10D9+64*i]) != 0) weapons |= (ushort)(1 << i);
var input = new X2PlayerDispatchInput(0xC100, 0, (byte)(low[0x9CC]+1), occupied, 23539, false, weapons);
foreach (bool prior in new[] { false, true })
foreach (byte timer in new byte[] { 0, 1 })
{
    var task = game.Player;
    if (prior)
        task = task with { Timers = task.Timers with { Sequence = 2, SequenceTime = 9 } };
    task = task with { Arm = task.Arm with { PaletteTimer5B = timer } };
    try
    {
        var work = X2PlayerDispatchWorkPlanner.MeasureNormal(task, input, (_, _) => 0);
        Console.WriteLine(JsonSerializer.Serialize(new int[] {
            work.IntrinsicMasterCycles, work.Player.Timers.Sequence, work.Player.Timers.SequenceTime }));
    }
    catch (NotSupportedException e) when (timer == 1 && e.Message.StartsWith("Expected the dry airborne second arm shot"))
    {
        Console.WriteLine("null");
    }
}
"""


def managed(assemblies, low):
    """Import only the player, counter, upgrade byte and occupancy words for the dry dispatch."""
    row = bytearray(8192)
    row[PLAYER:PLAYER+0xA6] = low[PLAYER:PLAYER+0xA6]
    for a in (0x09CC, 0x1FD0):
        row[a] = low[a]
    for start, step, count in ((0x10D8, 64, 9), (0x1818, 32, 40)):
        for a in range(start, start+step*count, step):
            row[a:a+2] = low[a:a+2]
    raw = run_control(assemblies, PROGRAM, [b64encode(row).decode()], x2_gameplay=True)
    return [json.loads(line) for line in raw]


def state(p):
    return [p.byte(PLAYER+k) for k in (0x7F, 0x80, 0x5A, 0x5B, 0x82, 0x8E, 0x8F)]


def compare(block, phase, times):
    for pc, offset in times.items():
        r = moth.live.single(block, phase.display, pc)
        require(phase.matches(r) and r["cycles"] == cx.stamp(phase, offset),
                f"Arrival differs at {pc:06X} on {phase.display}")


def replay(image, low, vector, pad, next_pad):
    """Use a single preceding sample and the entry vector. No later callback is an input."""
    p = MothTask(image, low)
    phase = moth.vblank_phase(vector["frame"], vector["cycles"])
    times = from_vector(p, vector, low, pad)
    before = state(p)
    q, actual = arm(p, {})
    times[0xCEA8] = times[0xCEA4]+actual["cycles"]
    visit = dict(before=before, after=state(q), player=actual)
    if next_pad is not None:
        require(q.word(0x09D6) == 23539 and q.word(PLAYER+0x36) == 0xC100 and
                nmi.word(low, PLAYER+0x36) == 0xC100, "Changed attack input")
        prior = {0x7F: 2, 0x80: 9}
        visit["forks"] = {name: arm(p, delta)[1] for name, delta in (
            ("control", {**prior, 0x5B: 0}), ("direction", {0x5B: 0}),
            ("palette", prior), ("delayed", {0x5A: 2}), ("alternate", {0x82: 6}))}
        times[0xCF49] = times[0xCEA8]+q.part(0xCEA8, 0xCF49)
        times[0xCF4E], visit["hold"] = hold(q, phase, times[0xCF49], next_pad)
    visit["times"] = {f"{pc:06X}": t for pc, t in times.items()}
    return visit


def evidence(base, reference, assemblies):
    baseline = json.loads(moth.DEST.with_suffix(".json").read_bytes())
    moth.verify(baseline)
    require(moth.private(base, reference) == baseline, "Original paired Moth evidence changed")
    folder = base/"MN"/"normal"
    image = (folder/"source.sfc").read_bytes()
    require(sha1(image).hexdigest() == moth.asm.REVISIONS["X2"], "Unexpected X2 image")
    memory = (reference/Path(moth.live.MOVIES["MN"][1]).stem/"scene-memory.bin").read_bytes()
    with ZipFile(folder/"recording.bk2") as archive:
        log = archive.read("Input Log.txt").decode("utf-8-sig").splitlines()
    require(log[:2] == ["[Input]", nmi.KEY] and log[-1] == "[/Input]", "Unknown input layout")
    events = moth.grouping(moth.live.events(folder/"beam.csv", "MN"))
    data = dict(schema=1, rom=moth.asm.REVISIONS["X2"], reference=nmi.BUILD, case="MN")
    for i in (482, 483):
        low = memory[(i-1)*8192:i*8192]
        vector = moth.live.single(events[i], i, moth.VECTOR)
        phase = moth.vblank_phase(i, vector["cycles"])
        row = replay(image, low, vector, nmi.buttons(log[i+1]), nmi.buttons(log[i+2]) if i == 483 else None)
        compare(events[i], phase, {int(pc, 16): t for pc, t in row["times"].items()})
        data[str(i)] = row
    answer = data["483"]["hold"]
    compare(events[484], phase.at(484), {moth.VECTOR: answer["vector"], moth.RTI: answer["rti"],
                                        cx.LIST: answer["listed"]})
    held = moth.live.single(events[484], 484, moth.VECTOR)
    require(int(answer["pc"], 16) == held["stacked"] and held["post"] == 255 and
            not any(r["pc"] == moth.ADMIT for r in events[484]), "Continuation or post changed")
    data["managed"] = managed(assemblies, low)
    return data


def verify(data):
    require((data["schema"], data["rom"], data["reference"], data["case"]) ==
            (1, moth.asm.REVISIONS["X2"], nmi.BUILD, "MN"), "Unexpected build or capture")
    older, now = data["482"], data["483"]
    require(older["before"] == [2, 1, 2, 1, 4, 0, 2] and
            older["after"] == now["before"] == [0, 0, 1, 1, 4, 0, 2] and
            now["after"] == [2, 20, 0, 0, 6, 0, 0], "Unexpected arm state")
    for row, start in ((older, 17636), (now, 25898)):
        t = row["times"]
        player = row["player"]["cycles"]
        clocks = [t[f"{pc:06X}"] for pc in (moth.RTI, *SITES[:6])]
        require(clocks[0] == start and [b-a for a, b in zip(clocks, clocks[1:])] ==
                [122, 740, 2200, 536, 596, player], "Unexpected admission")
    direction, timer, stock = "08C53B", "08BE1C", "08BE5E"
    palette = [timer, "08BE30", stock]

    def check(row, total, spans, hits):
        require(row == dict(cycles=total, spans=spans, hits=hits), "Changed native path")

    check(older["player"], 17314, [262, 82, 178], ["08C558", "08C55C", timer, stock])
    check(now["player"], 27058, [374, 5584, 178], [direction, *palette])
    forks = now["forks"]
    require(set(forks) == {"control", "direction", "palette", "delayed", "alternate"}, "Missing control")
    check(forks["control"], CONTROL_PLAYER, [238, 22, 22], ["08C558"])
    check(forks["direction"], 21340, [374, 22, 22], [direction])
    check(forks["palette"], 26922, [238, 5584, 178], ["08C558", *palette])
    check(forks["delayed"], 21556, [374, 82, 178], [direction, timer, stock])
    check(forks["alternate"], 27056, [374, 5582, 178], [direction, timer, "08BE46", stock])
    base = CONTROL_PLAYER-sum(forks["control"]["spans"])
    require(all(x["cycles"]-sum(x["spans"]) == base for x in (now["player"], *forks.values())),
            "Delta exceeds the measured branches")
    require(data["managed"] == [[21340, 2, 20], None, [CONTROL_PLAYER, 2, 8], None],
            "Compiled arm coverage changed")
    t, h = now["times"], now["hold"]
    cf49 = t["00CF49"]
    require(cf49 == t["00CEA8"]+276436 == t["00CE75"]+CONTROL_MAIN+27058-CONTROL_PLAYER and
            t["00CF4E"] == cf49+2276, "Unexpected player-to-camera work")
    before = cf49+13292-(WINDOW-4)
    require(h == dict(before=before, after=before+24, vector=before+24+94, pc="00DD18",
                      column=25, passCount=9, rti=5264, listed=8958, divider=104) and
            before < 6 <= h["after"]-8 and h["rti"]-h["vector"] == 5152 and
            h["listed"] == h["rti"]+52+16958-13316, "First interrupt sample or return changed")


def render(data):
    verify(data)
    rows = data["483"]["forks"] | {"recording": data["483"]["player"]}
    changes = {
        "control": "Sequence 2, time 9, +$5B zero",
        "direction": "Only +$5B zero",
        "palette": "Only sequence 2, time 9",
        "delayed": "Only +$5A set to 2",
        "alternate": "Only +$82 set to 6",
        "recording": "No changes",
    }
    table = "\n".join(f"| {changes[key]} | {a:,} | {b:,} | {c:,} | {row['cycles']:,} |"
                      for key, row in rows.items() for a, b, c in (row["spans"],))
    return f"""# P01 and G08 · First blocked Moth camera scan

The first blocked display on the Neons route (MN) interrupts the ninth
column call. The CPU finishes `$00:DD15`, stacks `$00:DD18` and enters
the vector at line 225 H112 on display 484. The same gameplay task
continues at column `$19` and reaches `$D25A` without a new admission.

## Why the controlled approach reached the HUD first

The comparison uses visit 55 of `x2-moth-approach-entry-main.csv` at
`{data["reference"]}`. Display 483 spends 27,058
usable master clocks from `$CEA4` to `$CEA8`. The controlled player
spends 21,204. Two independent differences explain all 5,854 clocks.

1. The direction sequence expires on display 482. With player direct
   page `$09D8`, `$08:C558` decrements +$80 from 1 to 0 and
   `$08:C55C` clears +$7F. On 483 the first different successor of
   `$08:C530` is `$08:C53B`. The right input restarts sequence 2 at
   20. The control starts at 2/9 and goes to 2/8. This adds 136 clocks.
2. The stored shot still has +$5B = 1 and +$5A = 1. `$08:BE1A`
   falls through. The countdown expires and +$82 = 4 selects the
   `$08:BE30` call. This adds 5,562 clocks. At `$08:BE5C` the stock
   check adds another 156 with +$8E/+$8F = 0/2. The dispatch later
   consumes the stock and clears both timers. Changing only +$5A to
   2 defers the call. Selecting +$82 = 6 takes `$08:BE46` instead.

Each row forks the same original CPU at `$CEA4`. The three columns
measure exclusive spans from `$08:C530` to `$08:9602`, `$08:BE1A`
to `$08:BE58` and `$08:BE5C` to `$08:BE73`. The remaining work
is identical at 20,922 clocks. The [receipt](p01-moth-hold.json)
lists player state in +$7F, +$80, +$5A, +$5B, +$82, +$8E, +$8F order.

| Change from MN 483 | Direction | Timer | Stock | Player |
| --- | ---: | ---: | ---: | ---: |
{table}

The compiled `X2PlayerDispatchWorkPlanner.MeasureNormal` agrees on
21,204 and 21,340 with +$5B cleared, including both successor timers.
With +$5B set, both sequence states hit the explicit unsupported case
in `MeasureAirborneArm`. The test uses the dry, non-water branch,
the imported player and actual slot occupancy. It provides a concrete
input for extending the optional planner. It makes no claim about
which path a host selects.

## From the vector to the held continuation

Times below count usable master clocks from line 225 of the named
display. The normal handler includes DMA. DRAM refresh is excluded.

| Display | Arrival | Usable clocks |
| ---: | --- | ---: |
| 483 | RTI, then admission at `$8105` | 25,898 and 26,020 |
| 483 | `$CE75`, `$CEA4`, `$CEA8` | 29,496, 30,092 and 57,150 |
| 483 | `$CF49`, then `$CF4E` | 333,586 and 335,862 |
| 484 | Held vector, then RTI | 112 and 5,264 |
| 484 | `$D25A` | 8,958 |

The actual `$CE75` to `$CF49` interval is 304,090. The control is
298,236. The remaining 34 clocks of phase difference come from eight
by RTI, 22 for the extra taken `$8103` branch, and four on the odd
short line. The six bindings are active in both cases. The resulting
5,888 clocks of phase difference place `$CF49` at line 214 H1306.

The odd field ends at 346,884 usable clocks. The 16-bit LDY at
`$DD15` starts six clocks before this edge. It samples ten clocks
after the edge, past the H6 threshold. Its last eight clocks finish
at H18. Vector entry takes 94 clocks. The blocked handler waits for
the controller for 42 retries and spends 5,152 clocks before RTI. The
line origin is 104 modulo 256 for that divider. Returning takes
52 more. The remaining scan and HUD call take 3,642 before `$D25A`.

## Reproduction and limits

Run `python3 -B tools/parity/native_x2_moth_hold.py` to check the
published arithmetic. To repeat the two native visits and compiled
forks, add `--moth-pairs PAIRS --reference-dir ROOT --assembly-dir BIN`
as in the [NMI study](p01-moth-nmi.md). Add `--write` to regenerate.

This local test starts each of 482 and 483 from its entry vector,
preceding low WRAM and the controller log. It reconstructs the event
directory and occupied links, uses transfer lengths for the ordinary
NMI, ignores the seed mirror at `$70:0006` and uses the next controller
sample during the held NMI. All later callback clocks and the stacked
camera PC are assertions. The camera probe accepts only the measured
LDY sampling window. It does not establish an earlier vector phase,
predict a different camera column or test rendering.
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
    print("Checked the first blocked Moth camera scan and player forks.")


if __name__ == "__main__":
    main()
