"""ENG-20261231-01. Trace action $0E's spark in two X3 Catfish recoils."""
import argparse
from dataclasses import dataclass
import os
from pathlib import Path

from native_x3_frost_reuse import (FROST, SLOTS, TaskProbe, coordinates, first, fp,
                                   load_scene, replay_tasks, require, vectors, word)

DEST = first.DEST.with_name("p02-frost-spark")
PLAYER = 0x09D8
BIRTHS = ((3187, 0x18F8, 0x60, 0x80), (3565, 0x18D8, 0x40, 0x90))
SITES = frozenset((
    0x0486E6, 0x0486E9, 0x0486F0, 0x0486F4, 0x04B497, 0x04B4A2, 0x04B4B0, 0x04B4B6,
    0x01F5FD, 0x01F601, 0x01F60A, 0x01F60F, 0x01F613, 0x01F61B, 0x01F61F, 0x01F627, 0x02D92A,
))
ORIGINAL = (0x18D8, 0x1918, 0x19D8, 0x19F8)
ALTERNATE = (0x18D8, 0x18F8, 0x1918, 0x19D8)
GATES = ((0x0486E6, 0x09E7, 1), (0x0486EB, 0x1FD1, 4), (0x04B497, 0x0A8E, 1))
ROWS = ((4, 0, 0), (4, 0, 1), (4, 0, 2), (4, 0, 3), (4, 128, 4))


def effects(r, kind, subtype=None):
    return tuple(m for m in SLOTS if r[m] and r[m+10] == kind and
                 (subtype is None or r[m+11] == subtype))


@dataclass(frozen=True)
class Visit:
    pc: int
    page: int
    db: int
    m: int
    ix: int
    a: int
    x: int
    flags: int
    marker: int
    equipment: int
    inhibit: int


class Trace(list):
    """Observe the real instructions. A trial inverts one WRAM bit for a single test."""

    def __init__(self, p, change):
        self.p, self.change = p, change
        self.undo = None
        self.sites = []
        self.changed = 0

    def append(self, pc):
        p = self.p
        if self.undo and pc in (0x0486EB, 0x0486F7, 0x04B4A2, 0x04B4B9, 0x01F61F, 0x01F623):
            p.put(*self.undo)
            self.undo = None
        if self.change and (self.i, pc) == self.change[:2]:
            at, mask = self.change[2:]
            self.undo = at, p.byte(at)
            p.put(at, p.byte(at) ^ mask)
            self.changed += 1
        if pc in SITES:
            self.sites.append(Visit(pc, p.d, p.db, p.m, p.ix, p.a & 255, p.x, p.p,
                                    p.byte(p.d+15), p.byte(0x1FD1), p.byte(0x0A8E)))
        super().append(pc)


class Window:
    def __init__(self, scene, change):
        self.scene, self.change = scene, change

    def __len__(self):
        return len(self.scene)

    def sample(self, i):
        return self.scene.sample(i)

    def prepare(self, image, prior):
        p = TaskProbe(image, prior)
        p.trace = self.trace = Trace(p, self.change)
        return p

    def pad(self, i):
        self.trace.i = i
        self.trace.sites.clear()
        return self.scene.pad(i)

    def check(self, p, i):
        require(self.trace.undo is None, "Bit not restored at branch exit")
        if self.change:
            require(self.trace.changed == int(i >= self.change[0]), "Missed or repeated trial")
        else:
            self.scene.check(p, i)


def run(image, scene, start, end, change=None):
    window = Window(scene, change)
    for i, p in replay_tasks(image, window, start, end, vectors(FROST), prepare=window.prepare):
        yield i, p.low(), tuple(window.trace.sites)


def select(log, pc, page):
    events = [s for s in log if (s.pc, s.page) == (pc, page)]
    require(len(events) == 1, f"Missing or duplicate {pc:06X} on {page:04X}")
    return events[0]


def clock(age):
    """Return cursor, remaining, marker and image through the clear at age 17."""
    require(0 <= age <= 17, "Outside this effect lifetime")
    j = min(age//4, 4)
    duration, marker, image = ROWS[j]
    return 0xDA15 + j*3, duration - age % 4 if age < 17 else duration, marker if age < 17 else 0, image


def check_window(image, scene, event):
    birth, m, fx, fy = event
    require(not word(scene.sample(birth-1), m), "Slot must be free at the previous wait")
    for i, r, log in run(image, scene, birth-3, birth+25):
        age = i-birth
        gate = select(log, 0x0486E6, PLAYER)
        carry = select(log, 0x0486E9, PLAYER)
        require((gate.db, gate.m, gate.ix, gate.equipment, gate.inhibit) == (6, 8, 8, 0xDA, 0)
                and gate.marker & 1 == carry.flags & 1 == int(age == 0)
                and r[PLAYER+2] == 14, f"Recoil gate at {i}")
        requests = [s for s in log if s.pc == 0x04B497]
        require(len(requests) == (age == 0), "Unexpected number of requests")
        if age < 0 or age > 17:
            continue
        require(coordinates(r, m) == [word(r, PLAYER+5), fx, word(r, PLAYER+8), fy],
                f"Unexpected integer following at {i}")
        require((word(r, m+20), r[m+19], r[m+15], r[m+23] & 127) == clock(age), f"Clock at {i}")
        require(word(r, m) == (0x0181 if age < 17 else 0), "Incorrect release")
        if age == 0:
            test = select(log, 0x0486F0, PLAYER)
            jump = select(log, 0x0486F4, PLAYER)
            alloc = select(log, 0x04B4A2, PLAYER)
            setup = select(log, 0x01F5FD, m)
            require(test.flags & 2 and jump.a == requests[0].a == 0 and alloc.flags & 2 and
                    (alloc.m, alloc.ix, alloc.x, setup.x, setup.a) == (8, 16, m, 0, 0), "Spark producer")
            require(select(log, 0x04B4B0, PLAYER).a == 0x60 and
                    select(log, 0x04B4B6, PLAYER).a == 0 and r[m+17] == 0x62 and
                    (r[m+10], r[m+11], r[m+22]) == (11, 0, 0x60), "Wrong effect")
            require(not any(s.page == m and s.pc == 0x01F601 for s in log), "Clock started too early")
            require((scene.sample(i-1)[PLAYER+15], word(r, PLAYER+20), r[PLAYER+15]) == (0, 0xCFB6, 1),
                    "Wrong player marker")
        else:
            order = [s.pc for s in log if s.page == m]
            terminal = [0x01F61F, 0x02D92A] if age == 17 else [0x01F627]
            require(order == [0x01F601, 0x01F60A, 0x01F60F, 0x01F613, 0x01F61B, *terminal],
                    f"Unexpected subtype-zero order at {i}")
            require(select(log, 0x01F61B, m).marker == (128 if age == 17 else 0), "Wrong incoming marker")
        if i == 3191:
            require(tuple(s for s in effects(r, 55) if not scene.sample(i-1)[s]) == ORIGINAL,
                    "Different second group")


def trials(image, scene):
    outcomes = []
    for gate in GATES:
        result = list(run(image, scene, 3187, 3191, (3187, *gate)))
        rows = [r for _, r, _ in result]
        require(all(not word(r, 0x18F8) for r in rows[:4]), "Unexpected interim occupant")
        before, after = rows[-2:]
        children = tuple(m for m in effects(after, 55) if not word(before, m))
        require(children == ALTERNATE, "Different alternate group")
        outcomes.append(rows)
    require(outcomes[0] == outcomes[1] == outcomes[2], "Three branch controls disagree")
    for birth, m, _, _ in BIRTHS:
        for i in (birth-1, birth+1):
            _, r, _ = next(run(image, scene, i, i, (i, *GATES[0])))
            require(effects(r, 11, 0) == ((m,) if i < birth else (m, m+32)), "Nearby marker")
        i = birth+1
        _, r, _ = next(run(image, scene, i, i, (i, 0x01F613, PLAYER+2, 2)))
        require(not word(r, m), "Wrong action did not retire spark")
        i = birth+17
        _, r, _ = next(run(image, scene, i, i, (i, 0x01F61B, m+15, 128)))
        require(word(r, m) == 0x0181 and r[m+19] == 3, "Expected another tick without terminal marker")


def verify_rom(image):
    read = lambda pc, n: fp.asm.read(image, pc, n)
    require(read(0x06D8C7, 1)[0] == 0 and read(0x06D8CA, 1)[0] == 14, "Subtype zero")
    group = int.from_bytes(read(0x3F8000+3*0x60, 3), "little")
    entry = group + int.from_bytes(read(group, 2), "little")
    require((group, entry) == (0x3FDA11, 0x3FDA15), "Unexpected spark directory")
    require(tuple(tuple(read(entry+3*j, 3)) for j in range(5)) == ROWS, "Clock entries")
    require(tuple(read(0x3FCFB6, 3)) == (1, 1, 52), "Player event")
    for pc, m, ix, op, _ in OPS:
        item = fp.asm.decode(image, pc, m, ix)
        require(item.mnemonic+" "+item.operand == op, f"Unexpected {pc:06X}")


OPS = (
    (0x0486E6, 8, 8, "LDA $0F", "updated player marker"),
    (0x0486E8, 8, 8, "LSR A", "move bit zero into C"),
    (0x0486E9, 8, 8, "BCC $04:86F7", "clear skips request"),
    (0x0486EE, 8, 8, "BIT #$04", "Z set on $DA"),
    (0x0486F4, 8, 8, "JMP $B497", "subtype zero, share tail return"),
    (0x04B497, 8, 8, "LDY $B6", "nonzero skips allocation"),
    (0x04B49E, 8, 8, "JSL $02D859", "first free leading word"),
    (0x04B4A2, 8, 16, "BNE $04:B4B9", "Z set on success"),
    (0x04B4B6, 8, 16, "STA $000B,X", "write subtype zero"),
    (0x01F5FD, 8, 8, "JML $04B967", "animation setup without a first tick"),
    (0x01F60A, 16, 8, "STA $05", "follow integer player X"),
    (0x01F60F, 16, 8, "STA $08", "follow integer player Y"),
    (0x01F616, 8, 8, "CMP $D8CA,X", "DBR $06, subtype zero requires action $0E"),
    (0x01F61B, 8, 8, "LDA $0F", "incoming effect marker"),
    (0x01F61D, 8, 8, "BPL $01:F623", "N clear permits visibility and clock"),
    (0x01F61F, 8, 8, "JML $02D928", "release before ticking"),
    (0x01F627, 8, 8, "JML $04B94A", "clock runs after visibility"),
)
MARKS = frozenset((0x048054, 0x048613, 0x0486E6, 0x0486F4, 0x048AAE, 0x048B28,
                   0x048C6D, 0x04B497, 0x02D85E, 0x04B4A2, 0x048244, 0x048059))


def visits(image, root):
    from native_x3_frost_complete import LAST

    def capture(tr, pc, rows):
        if pc == 0x048054 or rows and rows[-1][0] != 0x048059:
            rows.append((pc, tr.elapsed))

    yield from first.scan(image, root, LAST, MARKS, capture)


def cohort(records):
    from collections import Counter
    callers, recoil, turns, exceptional = Counter(), [], [], []
    count = 0
    for i, steps in records:
        count += 1
        pcs = [s[0] for s in steps]
        require(pcs[0] == 0x048054 and pcs[-1] == 0x048059, "Missing player phase")
        if 0x04B497 in pcs:
            callers[pcs[pcs.index(0x04B497)-1]] += 1
        if 0x048613 in pcs:
            recoil.append(i)
        if 0x0486E6 not in pcs:
            continue
        turns.append(i)
        a, b = pcs.index(0x0486E6), pcs.index(0x048244)
        require(a < b, "Gate past action return")
        if 0x0486F4 not in pcs:
            require(steps[b][1]-steps[a][1] == 108, "Marker clear cost")
            continue
        begin, assigned = pcs.index(0x04B497), pcs.index(0x04B4A2)
        exceptional.append((i, pcs[a:b].count(0x02D85E), steps[begin][1]-steps[a][1],
                            steps[assigned][1]-steps[begin][1], steps[b][1]-steps[assigned][1]))
    require(count == 5482 and callers == {0x048AAE: 37, 0x0486F4: 2, 0x048B28: 2},
            "Different producer calls")
    require(recoil == [i for b, *_ in BIRTHS for i in range(b-4, b+27)] and
            turns == [i for b, *_ in BIRTHS for i in range(b-3, b+26)], "Different recoil cohort")
    require(exceptional == [(3187, 8, 164, 1538, 354), (3565, 7, 164, 1364, 354)],
            "Different pool searches")
    return exceptional


def render():
    code = [f"{fp.asm.label(pc)}  {fp.asm.offset(pc):06X}  {m:2} {ix:2}  {op:15}  ; {note}"
            for pc, m, ix, op, note in OPS]
    src = "https://github.com/sharivan/XSharp/blob/2be5ebaed041f79c030de4468007b8c237e3418b/XSharp/Engine/Entities/"
    return f"""# P02 / P04 · X3 USA · the spark during damage recoil

**Test the new marker on the player. Test the previous marker on
the spark.** The small effect $0B/$00 occupies $18F8 on 3187–3203.
Blocking that single request in the native run gives the exact
four slot addresses of the [compiled second burst](p02-frost-piece-host.md)
on 3191. No change to the fragment constructor is needed to obtain
that address sequence in the trial.

## Two independent occurrences

The uninterrupted Catfish replay from pause has 5,482 player
phase calls. Of 41 entries to 04:B497, 37 come from 04:8AAE
(ground dash), two from 04:8B28 (air dash) and two from
04:86F4 (recoil). The latter are the only $0B/$00 births.

| Observation | Player action $0E | Slot | X,Y fractions retained | Effect +$0F becomes $80 | Header clears |
|---:|---|---|---|---:|---:|
| 3187 | 3183–3213 | $18F8 | $60,$80 | 3203 | 3204 |
| 3565 | 3561–3591 | $18D8 | $40,$90 | 3581 | 3582 |

In both cases the incoming player marker is zero. The player
clock advances to $3F:CFB6, a one-visit entry with marker $01.
At 04:86E6 the CPU sees this **updated** value. The body bit
of $1FD1=$DA is clear and +$B6 is zero. With D=$09D8 and
DBR=$06, the helper saves subtype zero in $0000, claims the
first free word, writes ID $0B and stores +$A2 OR +$69 = $60
at child +$11. The initialized value there is $62. Coordinates
are written by the effect pass after that reservation.

Of 62 recoil dispatches, 58 reach 04:86E6. The two outer
visits of each interval take other paths. The following costs
start at this marker read and stop before 04:8244. Include the
return only once because the call to 04:B497 is a tail jump.

| Observation | Leading words read | To 04:B497 | To 04:B4A2 | To return | Intrinsic master clocks |
|---|---:|---:|---:|---:|---:|
| 56 clear markers | 0 | — | — | — | 108 each |
| 3187 | 8 | 164 | 1,538 | 354 | 2,056 |
| 3565 | 7 | 164 | 1,364 | 354 | 1,882 |

## What keeps the slot occupied

The [shared producer and handler](../native-code/x3/x3-service-04b497.md)
dispatch subtype zero through $06:D8C7 to selector zero in group $60.
The long pointer at $3F:8120 reaches $3F:DA11, whose first word
adds four. The script starts at $3F:DA15. Each row contains duration,
flags and image ID. These IDs describe the original animation clock.

| Age from birth | Cursor | Image ID | Remaining calls | +$0F |
|---|---|---:|---|---|
| 0–3 | $DA15 | 0 | 4 to 1 | $00 |
| 4–7 | $DA18 | 1 | 4 to 1 | $00 |
| 8–11 | $DA1B | 2 | 4 to 1 | $00 |
| 12–15 | $DA1E | 3 | 4 to 1 | $00 |
| 16 | $DA21 | 4 | 4 | $80 |
| 17 | $DA21 | 4 | still 4 after release | $00 |

At birth only the initialization path runs. Each later visit copies
the current player integer X and Y first, preserving the slot's
fractions. Then $06:D8CA requires player action $0E. A set sign bit
in the incoming effect marker causes immediate release. On 3204 the
record therefore still takes X=$0778, Y=$0473 before it clears.
The same order leaves $076A,$046A on 3582. On a continuing visit
visibility precedes the clock. The terminal marker is visible to
the lifetime test **one visit after** the clock loads it.

## Controls for the engine

In three separate CPU trials alter one predicate for one test
on 3187 and immediately restore its input. Clear the player's
marker bit zero, set the body bit, or make +$B6 nonzero. Each
trial yields the same low WRAM as the other two on 3187–3191.
The recorded and alternate choices on 3191 are as follows.

| Case | First | Second | Third | Fourth |
|---|---|---|---|---|
| Recorded | $18D8 | $1918 | $19D8 | $19F8 |
| Without spark | $18D8 | $18F8 | $1918 | $19D8 |

The [first different fraction on 3166](p02-frost-reuse.md)
precedes all three trials. This result explains the later
slot choice only. At both recoils a forced marker one visit
early allocates the same slot. A marker one visit late, **in
addition to** the normal request, creates another spark in the
next slot. An action mismatch on age one removes the spark.
Clearing only the terminal sign for the release test keeps it
alive with three calls remaining.

For the pinned build, inspect the [recoil transition]({src}PlayerX3RecoilPresentation.cs#L19-L58)
together with the [dash-specific lifetime]({src}Effects/X3GroundDashSpark.cs#L54-L79).
The latter follows action $14 and retains the original position.
A recoil effect requires the separate $0E test, fresh integer
coordinates and selector zero. These measurements predict pool
occupancy. They do not establish complete rendering parity.

## Selected instructions

```text
Bus      File    M  X   Instruction
{chr(10).join(code)}
```

## Reproduce

Run `python -B native_x3_frost_spark.py` from `tools/parity`
to check this page or add `--write` to regenerate it.
Use `--rom` with `XSHARP_TEST_ROM_X3` for instruction and
pointer checks. With the private `XSHARP_TEST_X3_CAPTURES`
root, `--windows` compares the two 29-visit windows and runs
eleven isolated trials. Add `--replay` to check the entire
cohort from pause. Run `python -B -m unittest test_x3_frost_spark`
for the regression cases.
"""


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    for option in ("rom", "windows", "replay", "write"):
        parser.add_argument("--"+option, action="store_true")
    args = parser.parse_args()
    if args.rom or args.windows or args.replay:
        image = fp.asm.load_game("X3")
        verify_rom(image)
        if args.windows or args.replay:
            root = Path(os.environ["XSHARP_TEST_X3_CAPTURES"])
            scene = load_scene(root, FROST)
            for event in BIRTHS:
                check_window(image, scene, event)
            trials(image, scene)
            if args.replay:
                cohort(visits(image, root))
    fp.asm.verify({DEST.name+".md": render()}, DEST.parent, args.write)
    print("Verified the two recoil spark lifetimes and pool choices.")


if __name__ == "__main__":
    main()
