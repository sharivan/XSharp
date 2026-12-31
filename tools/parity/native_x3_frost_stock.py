"""P02. Two stocked weapon switches with different resource and charge paths."""
import argparse
import json
import os
from pathlib import Path

import native_x3_frost_shoulders as first
from native_x3_frost_carry import origin, fp, scenes, require
from native_x3_frost_residual import regs
from native_probe import Probe

DEST = first.DEST.with_name("p02-frost-stock")
SELECT, CURSOR, FANG, PHASE = first.SITES
PLAYER = first.PLAYER
DISPLAYS = (995, 996, 997, 998)
LAST = 1000
DP = (0x02, 0x11, 0x33, 0x35, 0x36, 0x37, 0x3A, 0x57, 0x58, 0x59, 0x5A, 0x5B,
      0x67, 0x82, 0x8E, 0x8F, 0xAA, 0xAB, 0xB6, 0xB7, 0xC4)
GLOBAL = (0x1F23, 0x1F38, 0x1F71, 0x1FCA, 0x09CC)


def traces(image, root):
    """Use only the initial state and pad stream for forward execution."""
    archive = root/scenes.FROST/"source.bk2"
    reference = scenes.load_scene(root, scenes.FROST)
    p, phase, offset = origin.restore(image, origin.rx.read_state(archive, "P02"))
    pads = origin.inputs(archive)
    require(p.low() == reference.sample(0), "Different initial state")
    events, snapshots = [], []

    class Watch(first.carry.Drive):
        def append(self, pc):
            if pc in first.SITES:
                snapshots.append((pc, self.p.low()))
            if snapshots and (snapshots[-1][0] != PHASE or pc == PHASE):
                events.append((pc, self.elapsed, regs(self.p)))
            super().append(pc)

    pc, pending = fp.WAIT, []
    for i in range(1, LAST+1):
        events.clear()
        snapshots.clear()
        driver = Watch if i in DISPLAYS else first.carry.Drive
        step, pending = first.carry.advance(p, phase.at(i), pc, offset, pads[i-1], pending, driver=driver)
        require(step.display.low == reference.sample(i), f"Different low memory at {i}")
        if i in DISPLAYS:
            require(tuple(x[0] for x in snapshots) == first.SITES and events[0][0] == SELECT,
                    "Missing weapon check")
            start = events[0][1]
            rows = [(site, t-start, r) for site, t, r in events]
            yield i, rows, dict(snapshots)
        pc, offset = step.display.following
    require(not pending and pc in first.carry.IDLE, "Pending work at the end of the control")


def isolated(image, low, initial, *, start=SELECT, stop=(PHASE,)):
    """Recover each call boundary from the CPU, including the caller's real stack."""
    events, snapshots = [], {}

    def sample(p, pc, elapsed):
        if pc in first.SITES:
            require(pc not in snapshots, "Repeated weapon call")
            snapshots[pc] = bytes(p.byte(j) for j in range(8192))
        events.append((pc, elapsed, regs(p)))

    class Timed(fp.Trace):
        def append(self, pc):
            sample(self.p, pc, self.elapsed)
            super().append(pc)

    d, db, a, x, y, flags, s = initial
    require((d, db, flags & 0x38) == (PLAYER, 6, 0x30) and len(low) == 8192,
            "Unexpected switch context")
    p = Probe(image, d=d, db=db, a=a, x=x, y=y, p=flags, s=s)
    p._ram.update(enumerate(low, 0x7E0000))
    p.trace = Timed(p)
    p.run(start, stop=stop, limit=5000)
    require(p.pc in stop, "Unexpected switch return")
    sample(p, p.pc, p.trace.elapsed)
    return events, snapshots


def charge(mem):
    # Byte order is that of SnesBusterChargeControl.State.
    return [mem[PLAYER+j] for j in (0x57, 0x58, 0x5B, 0x5A, 0x82, 0x8E, 0x8F, 0xB7)]


def summarize(i, rows, snapshots):
    sites, times, registers = zip(*rows)
    require(tuple(snapshots) == first.SITES and sites[0] == SELECT and sites[-1] == PHASE and
            times[0] == 0 and all(a < b for a, b in zip(times, times[1:])), "Broken clock boundaries")

    def index(site):
        require(sites.count(site) == 1, f"Expected one call at {site:06X}")
        return sites.index(site)

    def elapsed(source, end):
        if source not in sites:
            require(end not in sites, "Return without its call")
            return 0
        a, b = index(source), index(end)
        require(a < b, "Call out of order")
        return times[b] - times[a]

    stops = list(map(index, first.SITES))
    values = [registers[j] for j in stops]
    require(all((d, db, x, y, status & 0x38, stack) == (PLAYER, 6, 64, 0, 0x30, 0x130)
                for d, db, _, x, y, status, stack in values), "Unexpected call registers")
    before, selected = snapshots[SELECT], snapshots[CURSOR]
    require(all(len(mem) == 8192 for mem in snapshots.values()), "Missing WRAM")
    changes = [j for j in DP if before[PLAYER+j] != selected[PLAYER+j]]
    require(all(charge(mem) == charge(selected) and mem[PLAYER+0x33] == selected[PLAYER+0x33]
                for mem in list(snapshots.values())[2:]), "Later charge or selection change")
    pairs = list(zip(stops, stops[1:]))
    costs = [times[b]-times[a] for a, b in pairs]
    result = dict(display=i, held=before[PLAYER+0x36], edge=before[PLAYER+0x3A],
                  weapon=[before[PLAYER+0x33], selected[PLAYER+0x33]],
                  before=charge(before), after=charge(selected), dpChanges=changes,
                  globals=[[mem[j] for j in GLOBAL] for mem in (before, selected)],
                  instructions=[b-a for a, b in pairs], costs=costs,
                  a=[r[2] for r in values], flags=[r[5] for r in values])
    if before[PLAYER+0x3A] & 0x30:
        special = selected[PLAYER+0x33] != 0
        entry = (0x04B031, 0x04B034) if special else (0x04B021, 0x04B024)
        require((0x04B031 in sites) == special and (0x04B021 in sites) != special and
                0x04B003 not in sites and 0x04B04D not in sites, "Wrong weapon switch route")
        parts = [elapsed(*entry), elapsed(0x04B061, 0x04B065),
                 *(elapsed(*pair) for pair in first.NESTED[3:])]
        result.update(nested=parts, other=costs[0]-sum(parts))
        if special:
            # BIT loads V from the high byte, not from the six-bit energy count.
            accept = registers[index(0x04B043)]
            require(accept[3] == 16 and accept[5] & 0x40 and sites[index(0x04B043)+1] == 0x04B045
                    and sites[index(0x04B04B)+1] == 0x04B058 and 0x04B0D1 in sites,
                    "Unverified ownership or nonzero stock branch")
            empty = index(0x04B7FB)
            require(registers[empty][2] & 255 == 0 and registers[empty][5] & 2 and
                    sites[empty+1] == 0x04B828 and 0x04B80C not in sites, "Unexpected Fang allocation")
        else:
            require(sites[index(0x04AFFB)+1] == 0x04B021 and 0x04B0ED in sites and
                    0x04B045 not in sites, "Unexpected return to Buster")
    return result


def controls(image, snapshots, rows):
    """Vary only RAM local to the isolated call. Do not feed results into the next display."""
    initial = rows[0][2]
    changes = [("both", {0x36: 0x30, 0x3A: 0x30}), ("first-clear", {0x8E: 0})]
    result = []
    for label, updates in changes:
        mem = bytearray(snapshots[SELECT])
        for j, value in updates.items():
            mem[PLAYER+j] = value
        visits, images = isolated(image, mem, initial)
        sites = [pc for pc, _, _ in visits]
        require((0x04B04D in sites) == (label == "first-clear") and
                (0x04B021 in sites) == (label == "both"), "Wrong control branch")
        times = [t for pc, t, _ in visits if pc in first.SITES]
        result.append(dict(name=label, before=charge(mem), after=charge(images[PHASE]),
                           costs=[b-a for a, b in zip(times, times[1:])]))
    entry = next(r for pc, _, r in rows if pc == FANG)
    gates = []
    for value in (0, 0x40, 0x80, 0xC0, 1, 0x41, 0x81, 0xC1, 0xFF):
        mem = bytearray(snapshots[FANG])
        mem[0x1FCA] = value
        visits, _ = isolated(image, mem, entry, start=FANG, stop=(PHASE, 0x04B80A))
        pc, cost, final = visits[-1]
        gates.append([value, f"{pc:06X}", cost, final[5]])
    return result, gates


def native(image, records):
    visits, alternatives, gates = [], None, None
    for i, rows, snapshots in records:
        probe, replay = isolated(image, snapshots[SELECT], rows[0][2])
        require(probe == rows and replay == snapshots, f"Isolated switch mismatch on {i}")
        visits.append(summarize(i, rows, snapshots))
        if i == 996:
            alternatives, gates = controls(image, snapshots, rows)
    require([x["display"] for x in visits] == list(DISPLAYS), "Missing adjacent displays")
    return dict(schema=1, game="X3", case="P02", romSha1=fp.asm.REVISIONS["X3"],
                visits=visits, variants=alternatives, energy=gates)


def comparison(data, build):
    from managed_x3_frost_stock import managed
    a, b = data["visits"][1:3]
    c, d = data["variants"]
    return managed(build, [(a["before"], True), (b["before"], False),
                           (c["before"], False), (d["before"], True)])


def verify(data):
    from managed_x3_frost_stock import BUILD, COMPARE
    require((data["schema"], data["game"], data["case"], data["romSha1"], data["build"], data["comparison"])
            == (1, "X3", "P02", fp.asm.REVISIONS["X3"], BUILD, COMPARE), "Different revision")
    checks = data["visits"]
    require([r["display"] for r in checks] == list(DISPLAYS), "Unexpected switch order")
    for n, item in enumerate(checks):
        require([item["held"], item["edge"], *item["weapon"]] ==
                [[0, 0, 14, 14], [16, 16, 14, 16], [48, 32, 16, 0], [48, 0, 0, 0]][n],
                "Changed shoulder inputs or selected weapon")
        require(item["dpChanges"] == [[], [0x11, 0x33, 0x67, 0x82], [0x33, 0x82], []][n],
                "Unexpected player writes")
        before, after = [(12, 12), (14, 12), (12, 4), (6, 6)][n]
        require([item["before"], item["after"]] ==
                [[201, 10, 1, 1+n%2, selector, 2, 2, 0] for selector in (before, after)],
                "Charge, timer or stock changed")
        require(item["globals"] == [[4*int(n == 3), 0, 0, 64, 226+n],
                                    [4*int(n >= 2), 32*int(n == 1), 0, 64, 226+n]], "Wrong global state")
        require(item["instructions"] == [[32, 8, 8], [681, 8, 26], [448, 8, 8], [32, 8, 8]][n] and
                item["costs"] == [[748, 220, 218], [19104, 220, 628], [12546, 220, 218], [748, 220, 218]][n],
                "Changed instruction path or cost")
        require(item["a"] == [[0, 0, 14, 14], [0, 3088, 3088, 3072], [0, 3072, 3072, 3072], [0, 0, 0, 0]][n]
                and item["flags"] == [[54, 54, 53, 180], [54, 52, 53, 119], [54, 52, 180, 180],
                                      [54, 54, 180, 180]][n], "Unexpected accumulator or flags")
        if n in (1, 2):
            require(item["nested"] == ([156, 6256, 264, 5102, 5622] if n == 1 else [156, 0, 428, 5102, 5676])
                    and item["other"] > 0 and sum(item["nested"])+item["other"] == item["costs"][0],
                    "Wrong disjoint switch costs")
        else:
            require("nested" not in item and "other" not in item, "Spurious switch on an idle edge")
    require(data["energy"] == [[v, "048054", 628, 119] for v in (0, 64, 128, 192)] +
            [[v, "04B80A", 680, 244] for v in (1, 65, 129, 193, 255)], "Unexpected Fang gate")
    require(data["variants"] == [
        dict(name="both", before=checks[1]["before"], after=[201, 10, 1, 2, 4, 2, 2, 0], costs=[12546, 220, 218]),
        dict(name="first-clear", before=[201, 10, 1, 2, 14, 0, 2, 0],
             after=[201, 10, 0, 0, 12, 0, 0, 0], costs=[25520, 220, 372])], "Different altered control")
    require(data["managed"] == [checks[1]["after"], checks[2]["after"],
                                [201, 10, 1, 2, 6, 2, 2, 0], [201, 10, 1, 2, 12, 0, 2, 0]],
            "Changed held-charge helper")


def report(image, root, build):
    from managed_x3_frost_stock import BUILD, COMPARE
    data = native(image, traces(image, root))
    data.update(build=BUILD, comparison=COMPARE, managed=comparison(data, build))
    verify(data)
    return data


def render(data):
    verify(data)
    rows = []
    for v in data["visits"]:
        to_hex = lambda field: " → ".join(f"{b:02X}" for b in field)
        first_cost, cursor, fang = v["costs"]
        rows.append(f'| {v["display"]} | {v["held"]:02X}/{v["edge"]:02X} | {to_hex(v["weapon"])} | '
                    f'{to_hex([v["before"][4], v["after"][4]])} | {first_cost:,} | {cursor} | {fang} | '
                    f'{sum(v["costs"]):,} |')
    repo = "https://github.com/sharivan/XSharp/blob/" + data["comparison"]
    return f"""# P02 · Frost Shield to Tornado Fang and back to Buster

**Selecting Fang on 996 succeeds with zero whole units.** The
charge handler then rejects the drill. On 997 the second shoulder
joins the first and returns X directly to the Buster. Holding both
on 998 does nothing. The compiled charge transfer agrees on both
recorded changes. Two altered controls distinguish the policies.

These four player calls extend the [earlier switch measurements](p02-frost-shoulders.md).
Use intrinsic master clocks from `04:804B` up to, but excluding,
`04:8054`. Each cost includes its own JSR and RTS. The selected slot,
shoulder bytes and next palette selector are hexadecimal.

| Display | Held/edge | +33 | +82 | Select | Cursor | Fang | Total |
| ---: | --- | --- | --- | ---: | ---: | ---: | ---: |
{chr(10).join(rows)}

## One selection, two uses of $1FCA

X3 USA enters all four calls with D=$09D8, DBR=$06, S=$0130,
A=$0000, X=$40, Y=0 and P=$36. M and X are set and decimal mode
is clear. The low byte at +$36 holds the shoulders. A fresh edge
at +$3A is necessary even on the two-button route. The first and
second stock bytes at +$8E and +$8F are both 2, counter +$57 is
$C9, phase +$58 is $0A, and +$5B is 1. Check +$82 before the next
blink. The visit after 997 already has $06 instead of $04.

```asm
; Bus       File    M/X   Operation            Role
04:AFF1   022FF1   8/8   BIT #$30           ; Test the fresh edge
04:AFFB   022FFB   8/8   BEQ $B021          ; Both held on 997
04:B021   023021   8/8   JSR $B0A5          ; Reconcile the outgoing weapon
04:B024   023024   8/8   STZ $33            ; Buster, skip the extra list
04:B031   023031   8/8   JSR $B0A5          ; Forward scan on 996
04:B040   023040   8/8   BIT $1FBA,X        ; X=$10, $40 sets V at $1FCA
04:B043   023043   8/8   BVC $B034          ; V=1 accepts this entry
04:B04B   02304B   8/8   BNE $B058          ; +$8E=2 bypasses cancellation
04:B061   023061   8/8   JSL $00872F        ; Y=$4E for Fang
04:B06E   02306E   8/8   JSR $B0C5          ; Common palette and stock check
04:B088   023088  16/16  JSR $B6D6          ; Returns with short widths
04:B7F6   0237F6   8/8   LDA $1FCA          ; Reached after +$35 and +$C4 pass
04:B7F9   0237F9   8/8   AND #$3F           ; Whole units only
04:B7FB   0237FB   8/8   BEQ $B828          ; Zero, before allocation
```

On 996 the [selector](../native-code/x3/x3-shared-04afbf.md) accepts
the ownership bit. The [Fang check](../native-code/x3/x3-shared-04b7c5.md)
sees +$37=$42, $1F71=0 and no active drill. It returns with
A=$0C00, P=$77. In isolated copies of that call, high bytes
$00, $40, $80 and $C0 each take 628 clocks to return. With $01,
$41, $81, $C1 or $FF the probe stops after 680 clocks at `04:B80A`,
before the slot search. No successful spawn is assumed.

## Count the nested calls once

| Included in selection | 996 | 997 |
| --- | ---: | ---: |
| Outgoing cleanup, $B031 or $B021 | 156 | 156 |
| Transfer list at $B061 | 6,256 | 0 |
| Stock and next selector at $B06E | 264 | 428 |
| Palette request at $B082 | 5,102 | 5,102 |
| Palette update at $B088 | 5,622 | 5,676 |
| Other work | 1,704 | 1,184 |

On 996 the list advances $1F38 from 0 to $20. The next visit
enters with zero again. On 997 $1F23 becomes 4. The
[common helper](../native-code/x3/x3-service-04b6d6.md) uses
$1FB2=$00 and $1FD1=$DA. It sets +$82 to $04 at `04:B0ED`.
The two calls preserve both stock bytes. The earlier switches on
90 and 112 instead pay for the [cancellation](../native-code/x3/x3-service-04ad76.md).

## Two variants of 996

The [compiled helper]({repo}/XSharp/Engine/Players/SnesBusterChargeControl.cs#L60-L99)
takes the same eight input bytes through the
[held-charge path]({repo}/XSharp/Engine/Entities/PlayerWeaponChargeSwitch.cs#L99-L108).
It receives a previous special, arms enabled and saber disabled.
The ROM and host agree on the unmodified switches. The following
private copies alter only the listed bytes before `04:804B`.

* Set both +$36 and +$3A to $30 on 996. The Buster path now
  receives the earlier +$82=$0E. X3 overwrites it with $04.
  The helper retains bit 1 and yields $06. Check the selector
  before any blink tick or comparison with visible colors.
* Clear only +$8E. The path through `04:B04D` raises selection
  from 19,104 to 25,520 clocks. The ROM keeps counter $C9 and
  phase $0A but clears +$5B, +$5A and +$8F. The helper retains
  1, 2 and 2. Fang now returns in 372 clocks. This constructed
  state has a lone second marker. Natural reachability is open.

Both comparisons stop at the helper. They do not establish a
rendered difference, player input timing in the complete engine,
or an equivalent policy in X1 or X2.

## Reproduction

[Measurements](p02-frost-stock.json) include the caller A and P at
all four boundaries. `dpChanges` lists differences in the sampled
fields only. Global entries are $1F23, $1F38, $1F71, $1FCA and
$09CC. Charge arrays are +$57, +$58, +$5B, +$5A, +$82, +$8E,
+$8F and +$B7. Managed rows are 996, 997, both and first-clear.

Run `python -B tools/parity/native_x3_frost_stock.py` to check the
saved report. To regenerate, set `XSHARP_TEST_ROM_X3`,
`XSHARP_TEST_X3_CAPTURES` and `XSHARP_TEST_X3_STOCK_BUILD` and add
`--replay --write`. The private test directory needs the Release
assemblies and portable PDBs for `{data["build"]}`. Five sources
are also checked against `{data["comparison"]}`.

The replay advances 1,000 displays from the private initial state,
checking all 8,192 low bytes at each display. It independently
repeats the four selected intervals and compares each instruction,
timestamp, registers and the four low-memory snapshots. Variants
never feed back into forward execution.
"""


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--replay", action="store_true")
    parser.add_argument("--write", action="store_true")
    args = parser.parse_args()
    if args.write and not args.replay:
        parser.error("--write requires --replay")
    if args.replay:
        data = report(fp.asm.load_game("X3"), Path(os.environ["XSHARP_TEST_X3_CAPTURES"]),
                      os.environ["XSHARP_TEST_X3_STOCK_BUILD"])
    else:
        data = json.loads(DEST.with_suffix(".json").read_bytes())
    fp.asm.verify({DEST.name+".md": render(data), DEST.name+".json": json.dumps(data, indent=2)+"\n"},
                  DEST.parent, args.write)
    print("Four visits, two altered transfers and nine energy checks verified.")


if __name__ == "__main__":
    main()
