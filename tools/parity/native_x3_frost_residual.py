"""P02. Match the gaps in the X3 player dispatch to the actual 65C816 paths."""
import argparse
import json
import os
from pathlib import Path

import native_x3_frost_shoulders as shoulders
import native_x3_frost_carry as carry
from native_x3_frost_carry import origin, fp, scenes, require
from native_probe import Probe

DISPLAYS = (732, 733, 735, 789, 828)
ENTRY, RETURN, NEXT = 0x048000, 0x0480BE, 0x00D98F
DEST = carry.DEST.with_name("p02-frost-residual")


def regs(p):
    return p.d, p.db, p.a, p.x, p.y, p.p, p.s


def traces(image, root):
    """Drive the first 835 displays continuously, then replay just the selected calls."""
    archive = root/scenes.FROST/"source.bk2"
    reference = scenes.load_scene(root, scenes.FROST)
    p, phase, offset = origin.restore(image, origin.rx.read_state(archive, "P02"))
    pads = origin.inputs(archive)
    require(p.low() == reference.sample(0), "Initial memory changed")
    events = []
    images = []

    class Watch(carry.Drive):
        def append(self, pc):
            if pc in (ENTRY, NEXT):
                images.append(self.p.low())
            if len(images) == 1 or pc == NEXT:
                events.append((pc, self.elapsed, regs(self.p)))
            super().append(pc)

    pc, pending = fp.WAIT, []
    for i in range(1, carry.LAST+1):
        events.clear()
        images.clear()
        driver = Watch if i in DISPLAYS else carry.Drive
        step, pending = carry.advance(p, phase.at(i), pc, offset, pads[i-1], pending, driver=driver)
        require(step.display.low == reference.sample(i), f"Low memory mismatch at display {i}")
        if i in DISPLAYS:
            require(len(images) == 2 and events[0][0] == ENTRY and events[-2][0] == RETURN and
                    events[-1][0] == NEXT, f"Incomplete player dispatch at {i}")
            base = events[0][1]
            observed = [(site, t-base, r) for site, t, r in events]
            measured, after = isolated(image, images[0], observed[0][2])
            require(measured == observed, f"Timing or register mismatch at {i}")
            require(after == images[1], f"Different player writes at {i}")
            yield i, observed, images[0], after
        pc, offset = step.display.following
    require(not pending and pc in carry.IDLE, "Incomplete interrupt at end of prefix")


def isolated(image, before, initial):
    """Start with the actual incoming registers, low memory and ROM-derived stage 05 map."""
    rows = []

    class Trace(fp.Trace):
        def append(self, pc):
            rows.append((pc, self.elapsed, regs(self.p)))
            super().append(pc)

    d, db, a, x, y, flags, s = initial
    require(d == 0 and db == 6 and flags & 0x38 == 0x30, "Unexpected caller state")
    p = Probe(image, d=d, db=db, a=a, x=x, y=y, p=flags, s=s)
    p._ram.update(fp.catfish(image))
    p._ram.update(enumerate(before, 0x7E0000))
    p.trace = Trace(p)
    p.run(ENTRY, limit=4096)
    require(p.pc == RETURN and p.s == s and p.d == d and p.p == flags and p.db == db,
            "Player return changed the caller context")
    # Probe stops at the outer RTL before popping the return address.
    require(p.word(s+1) + 1 == NEXT and p.byte(s+3) == 0, "Wrong scheduler return address")
    p.s += 3
    rows.append((NEXT, p.trace.elapsed, regs(p)))
    return rows, bytes(p.byte(i) for i in range(8192))


def dust(image, count, clock, blocked=0, previous=0):
    """Stop before the water probe on the open path. Charge neither it nor its callers twice."""
    p = Probe(image, d=0x09D8, db=6, p=0x34, x=1, s=0x12C)
    for address, value in ((p.d+0x70, blocked), (p.d+0xAE, previous), (p.d+0x75, count), (0x09CC, clock)):
        p.put(address, value)
    p.trace = fp.Trace(p)
    p.run(0x048A5D, stop=(0x048A60, 0x04B448))
    require(p.byte(p.d+0x75) == count and p.m == p.ix == 8 and len(p.writes) == 2,
            "Expected only a JSR stack push")
    return p.pc, p.trace.elapsed, 0x04B441 in p.trace, p.p


def split(image, i, events, before, after):
    """Partition on instruction indices, never by searching for a convenient duration."""
    pcs, times, states = zip(*events)
    require(pcs[0] == ENTRY and pcs[-2:] == (RETURN, NEXT) and times[0] == 0 and
            all(a < b for a, b in zip(times, times[1:])), "Discontinuous dispatch")

    def loc(site):
        require(pcs.count(site) == 1, f"Expected one visit to {fp.asm.label(site)}")
        return pcs.index(site)

    def duration(first, stop):
        x, y = loc(first), loc(stop)
        require(x < y, "Reversed interval")
        return times[y] - times[x]

    def pointer(pc, table, offset, target):
        index = loc(pc)
        d, db, _, x, _, p, _ = states[index]
        require((d, db, x, p & 0x38) == (0x09D8, 6, offset, 0x30), "Unexpected dispatcher context")
        require(int.from_bytes(fp.asm.read(image, table+offset, 2), "little") == target & 65535 and
                pcs[index+1] == target, "Wrong program bank pointer or destination")

    phase, action, sub = before[0x09D9:0x09DC]
    require(phase == 2 and (action, sub) in ((4, 2), (20, 1)) and
            before[0x09D9:0x09DC] == after[0x09D9:0x09DC], "Unexpected player transition")
    pointer(0x048056, 0x0480BF, phase, 0x0481D0)
    pointer(0x048241, 0x04824B, action, 0x0483E3 if action == 4 else 0x048A29)
    if action == 4:
        pointer(0x0483E5, 0x0483E8, sub, 0x048401)
    else:
        require(pcs[loc(0x048A2B)+1] == 0x048A5D and states[loc(0x048A2B)][3] == 1,
                "Unexpected dash entry")

    terrain = []
    for start in (j for j, pc in enumerate(pcs) if pc == 0x04BE53):
        stop = pcs.index(0x04BEBF, start)+1
        require(start < stop < loc(0x04804B), "Terrain lookup outside the prepass")
        terrain.append(times[stop]-times[start])
    require(len(terrain) == 3, "Incomplete terrain prepass")
    prepass = duration(ENTRY, 0x04804B) - sum(terrain)
    selector = duration(0x04804B, 0x048054)
    # Stops are exclusive. The JSL at 809E belongs to the request.
    known = [duration(0x04AF13, 0x04AB6A), duration(0x02D7F3, 0x04B866),
             duration(0x04B94A, 0x04B8FF)]
    if 0x04809E in pcs:
        require(pcs[loc(0x04809E)+1] == 0x04BCA2 and pcs[loc(0x0480A2)-1] == 0x04BD4E,
                "Unreviewed pose transfer")
        known += [duration(0x048090, 0x04BCA2), duration(0x04BCA2, 0x0480A2)]
    else:
        require(0x04BCA2 not in pcs, "Orphan pose transfer")
        known += [duration(0x048090, 0x0480A2), 0]
    remainder = [duration(a, b) for a, b in zip(
        (0x048054, 0x04AB6A, 0x04B866, 0x04B8FF, 0x0480A2),
        (0x04AF13, 0x02D7F3, 0x04B94A, 0x048090, NEXT))]
    require(times[-1] == sum(terrain) + prepass + selector + sum(known) + sum(remainder),
            "Coverage gap or double-counted work")
    pieces = [duration(0x048054, 0x048204), duration(0x048204, 0x048207),
              duration(0x048207, 0x04AF13), duration(0x04AB6A, 0x048241),
              duration(0x048241, 0x02D7F3), duration(0x04B8FF, 0x048059),
              duration(0x048059, 0x048090)]
    require([sum(pieces[:3]), sum(pieces[3:5]), sum(pieces[5:])] ==
            [remainder[0], remainder[1], remainder[3]], "Incomplete split")
    dust_cost = 0
    if action == 20:
        dust_cost = duration(0x048A5D, 0x048A60)
        page = 0x09D8
        stop, measured, clock, _ = dust(image, before[page+0x75], before[0x09CC],
                                       before[page+0x70], before[page+0xAE])
        require(stop == 0x048A60 and measured == dust_cost and clock == (0x04B441 in pcs) and
                before[page+0x75] == after[page+0x75], "Wrong dash dust exit")
    return dict(display=i, instructions=len(events)-1, dispatch=times[-1], phase=phase, action=action,
                substate=sub, terrain=terrain, prepass=prepass, shoulders=selector, credited=known,
                spans=remainder, parts=pieces, playerRemainder=sum(remainder),
                clock=before[0x09CC], dustCount=before[0x0A4D], dustClocks=dust_cost)


def report(image, traces):
    return dict(schema=1, case="P02", game="X3", romSha1=fp.asm.REVISIONS["X3"],
                visits=[split(image, *row) for row in traces])


def verify(data):
    admitted = json.loads(shoulders.DEST.with_suffix(".json").read_bytes())
    shoulders.verify(admitted)
    require((data["schema"], data["game"], data["case"], data["romSha1"]) ==
            (1, "X3", "P02", admitted["romSha1"]), "Wrong revision or case")
    samples = admitted["examples"]
    require(tuple(r["display"] for r in data["visits"]) == DISPLAYS and len(samples) == len(DISPLAYS),
            "Different control visits")
    expected = ((743, 20460, 233, 6, 0, [222, 374, 232, 174, 0]),
                (1087, 30096, 234, 6, 0, [6102, 374, 806, 230, 3126]),
                (743, 20460, 235, 6, 0, [222, 374, 232, 174, 0]),
                (723, 19918, 27, 6, 302, [222, 374, 232, 174, 0]),
                (907, 24884, 59, 0, 366, [268, 374, 806, 230, 4226]))
    for r, s, row in zip(data["visits"], samples, expected, strict=True):
        n, total, tick, count, effect, credited = row
        require(r["display"] == s["display"] and r["shoulders"] == sum(s["costs"]) and
                (r["phase"], r["action"], r["substate"]) == (2, s["action"], 1 if effect else 2),
                "Wrong selector, action or substate")
        require((r["instructions"], r["dispatch"], r["clock"], r["dustCount"], r["dustClocks"]) ==
                (n, total, tick, count, effect), "Unexpected instruction count, clock or dust gate")
        require(r["credited"] == credited and r["prepass"] == 3798 and r["terrain"] == [2268, 2268, 2300],
                "Changed existing service boundary")
        action = effect + 908 if effect else 1796
        require(r["parts"] == [250, 388, 592, 1950, action, 214, 2074] and
                r["spans"] == [1230, 1950+action, 364 if effect else 320, 2288, 470],
                "Changed unassigned span")
        require(sum(r["spans"]) == r["playerRemainder"] and
                total == sum(r["terrain"])+r["prepass"]+sum(credited)+r["shoulders"]+r["playerRemainder"],
                "Duplicated or missing player work")


def render(data):
    verify(data)
    rows, totals = [], []
    for r in data["visits"]:
        a, b, c, d, e = r["credited"]
        rows.append(f'| {r["display"]} | {a:,} | {b} | {c} | {d} | {e:,} | {r["playerRemainder"]:,} |')
        totals.append(f'| {r["display"]} | {r["instructions"]:,} | {r["clock"]:02X} | '
                      f'{r["action"]:02X}/{r["substate"]:02X} | {r["dispatch"]:,} | '
                      f'{r["playerRemainder"]+r["shoulders"]:,} |')
    u, v, w = (data["visits"][k] for k in (1, 3, 4))
    cuts = [
        ("04:8054", "04:AF13", "Phase, input and first charge calls"),
        ("04:AB6A", "02:D7F3", "Remaining input checks and first part of action"),
        ("04:B866", "04:B94A", "Movement return through animation call"),
        ("04:B8FF", "04:8090", "Action return, postprocessing and pose gate"),
        ("04:80A2", "00:D98F", "Record pose, update attributes and return")]
    table = [f"| `{a}` | `{b}` | {desc} | {u['spans'][j]:,} | {v['spans'][j]:,} | {w['spans'][j]:,} |"
             for j, (a, b, desc) in enumerate(cuts)]
    rev = "654638a98a8a6a4031a8850a92b484a1a6c2c5a3"
    base = "https://github.com/sharivan/XSharp/blob/" + rev + "/"
    source = base+"tools/parity/x3_task_work.py"
    return f"""# P02 · Where the 8,824 clocks go on display 733

**The entire 8,824 fits inside the player.** In this Frost Shield
control the [three calls at $804B](p02-frost-shoulders.md) take 770.
Five further spans account for **{u['playerRemainder']:,}**. The same
split holds on 732 and 735. The 9,636 extra clocks in the full player
dispatch on 733 already belong to tracked display services. Check
those services once before adding the missing work.

This uses the [implementation boundaries at `{rev[:9]}`]({base}docs/parity/x3-frost-shield-boundary.md#the-player-prepass-before-shoulder-selection)
and X3 USA CPU observations. It predicts which intervals to model.
It does not measure a patched engine or certify frame parity.

## Cut at instruction entry

Start at `04:8000` (file `020000`). Stop before `00:D98F`
(file `00598F`), including the RTL at `04:80BE`. The scheduler
pays for the outer JSL at `00:D98B`. Count intrinsic master clocks
only. The final column combines the shoulder calls and the five
remaining spans. All action and logic bytes below are hexadecimal.

| Display | Instructions | $09CC | +02/+03 | Full dispatch | Player work outside prior services |
| ---: | ---: | ---: | --- | ---: | ---: |
{chr(10).join(totals)}

On every row three terrain lookups consume 2,268, 2,268 and 2,300
clocks. Each starts at `04:BE53` and includes the RTS at `04:BEBF`.
The [rest of the prepass]({source}#L1052-L1112) contributes 3,798.
Together they account for the 10,634 clocks before `04:804B`.
The [remaining service boundaries]({source}#L47-L178) give these costs.

| Display | Palette | Motion | Animation | Pose request | Transfer | Five spans |
| ---: | ---: | ---: | ---: | ---: | ---: | ---: |
{chr(10).join(rows)}

On 733 the full sum is 10,634 + 770 + 6,102 + 374 + 806 + 230
+ 3,126 + 8,054 = **30,096**. From 732 to 733 the palette adds
5,880, animation 574 and the request plus transfer 3,182. None of
that changes the five spans.

| Start | Stop before | Work | 732, 733, 735 | 789 | 828 |
| --- | --- | --- | ---: | ---: | ---: |
{chr(10).join(table)}

Keep the JSR at `04:AB67` in the first span. Charge the body of
`04:AF13` including its RTS to palette. Keep the JSL at `04:B862`
in the second span. Motion starts at `02:D7F3` and ends with RTL
at `02:D809`. The third span includes the JSL at `04:B8FB`.
Animation starts at `04:B94A` and includes RTL at `04:B9B1`.
For a pose change the request **includes** the JSL at `04:809E`.
The transfer then runs from `04:BCA2` through RTL at `04:BD4E`.
Without a change, the request ends just before `04:80A2`.

## Why walking and dashing differ

The [player](../native-code/x3/x3-player-states.md) enters with D zero,
DBR $06, S=$0133 and P=$36 in these controls. It saves P and D, sets
D to $09D8 and uses binary M8/X8 at the two [word dispatches](../native-code/x3/x3-shared-04823f.md).
Both use **unscaled byte offsets**. Each indirect JSR costs 62 clocks.

```asm
04:8054  LDX $01           ; file 020054. Phase 02
04:8056  JSR ($80BF,X)     ; 04:80C1 -> 04:81D0, file 0201D0
04:823F  LDX $02           ; file 02023F. Walking 04 or grounded dash 14
04:8241  JSR ($824B,X)     ; 04:824F -> 83E3 or 04:825F -> 8A29
04:83E3  LDX $03           ; walking step 02
04:83E5  JMP ($83E8,X)     ; 04:83EA -> 04:8401
04:8A29  LDX $03           ; dash step 01
04:8A2B  BNE $8A5D         ; continue an existing dash
04:8A5D  JSR $B42F         ; file 020A5D. Try the dust effect before input
```

Within the first span, the offsets to `04:8204` and `04:8207`
split 1,230 into 250, 388 and 592. The second span always spends
1,950 before `04:8241`. From that call to motion, walking costs
1,796. Dashing costs 908 plus [the dust call](../native-code/x3/x3-pool-f527-31.md).
The third span costs 44 more on dash. The fourth splits into 214
through the return to `04:8059` and 2,074 from there to `04:8090`.
The final 470 include the previous table and pose writes at +$B3
and +$A4, the +$11 attribute merge, PLD, PLP and RTL.

### Six requests suppress the clock check

```asm
04:B43B  LDA $75           ; file 02343B. Successful dust requests
04:B43D  CMP #$06
04:B43F  BCS $B47B         ; unsigned. 789 takes the branch with six
04:B441  LDA $09CC         ; 828 reads 3B with count zero
04:B444  BIT #$03
04:B446  BNE $B47B         ; low pair nonzero skips water and allocation
04:B47B  SEP #$30
04:B47D  RTS
```

The two earlier bit-zero checks at +$70 and +$AE are clear. At
789 the call takes 302 clocks. At 828 it takes 366. The extra
load and BIT take 32 + 16. The untaken BCS costs six less and
the new taken BNE adds 22, a net increase of 64. With count five
and both low clock bits clear, the control instead reaches
`04:B448` at 296 clocks, **before** water, terrain or allocation.

The reported 20,052 clocks at 789 concern the entire visit.
The unassigned player share here is 8,282 including the three
selector calls. Keep the other 11,770 separate. The timing tables
cover five real dispatches. Display 734 has no player update.

## Reproduction

[Numeric receipt](p02-frost-residual.json). Run
`python -B tools/parity/native_x3_frost_residual.py` for offline
validation. Set `XSHARP_TEST_ROM_X3` to X3 USA SHA-1
`{data['romSha1']}` and `XSHARP_TEST_X3_CAPTURES` to the private
scene export root. Add `--replay` to replay the first 835 displays
from the archived CPU state, or `--replay --write` to regenerate.
A second probe starts each selected player call with its observed
registers and low WRAM and rebuilds the stage map from the cartridge.
The instruction address, intrinsic elapsed clocks and D, DBR, A,
X, Y, P and S must agree before every instruction. The probes
also compare all 8,192 low bytes on return. Neither probe uses an
expected duration to decide which instructions execute.
"""


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--replay", action="store_true")
    parser.add_argument("--write", action="store_true")
    args = parser.parse_args()
    if args.write and not args.replay:
        parser.error("--write requires --replay")
    if args.replay:
        image = fp.asm.load_game("X3")
        data = report(image, traces(image, Path(os.environ["XSHARP_TEST_X3_CAPTURES"])))
    else:
        data = json.loads(DEST.with_suffix(".json").read_bytes())
    fp.asm.verify({DEST.name+".md": render(data), DEST.name+".json": json.dumps(data, indent=2)+"\n"},
                  DEST.parent, args.write)
    print(len(data["visits"]), "dispatches and five intervals checked")


if __name__ == "__main__":
    main()
