"""B362. Connected CP2 combat, floor damage, successful buster route and room exit."""
import argparse
from copy import deepcopy
from dataclasses import dataclass
from io import BytesIO
from hashlib import sha256
from struct import pack, unpack
from zipfile import ZipFile

import annotated_routines as asm
from linux_movie_audit import require
import native_layouts as layouts
from native_probe import Probe
import native_x3_maoh_room as room
from native_x3_mac_room import PACKAGE, layer, read
from test_x3_boot_tail import Retired
from test_x3_maoh_exit import MaohText
from test_x3_last_window import stage_visit
from test_x3_stage01_checkpoint import scene

DEST = asm.ROOT / "docs/parity/cloud-reviews/b362-maoh-floor.md"
BODY, FIXED = 0x0D18, 0x0CC8
EXTRA = 0x7FCDC4


def controls(t, x):
    """Input only. X is read at the beginning of the current actor pass."""
    if t < 1065:
        return 0
    step = (t-1065) % 67
    limit = 6911 if t < 2601 else 6834
    left = (step < 16 and x > limit) or 2601 <= t < 2683
    direction = 0x200 if left else (0x100 if step in (16, 17) else 0)
    return direction | (0x8000 if step < 32 else 0) | (0x4000 if step in (19, 27) else 0)


def enter(image):
    """Reuse the CP2 approach. Complete the READY state change after the omitted packer."""
    p = room.begin(image)
    p.run(0x009C19)
    p.put(0x1FB2, 1)
    require(p.byte(0xD2) == 4 and p.byte(0x1F39) == 1, "READY did not select active gameplay")
    t = -1

    def grant():
        nonlocal t
        t += 1
        room.visit(p, t)

    while t < 1034:
        grant()
        for slot in (16, 32, 48):
            if p.byte(0x30+slot):
                room.run_job(p, slot, grant)
    require((p.word(0x09D6), p.word(BODY+1), p.byte(BODY+39), p.byte(0x09FF)) ==
            (0x5034, 0x0602, 32, 16), "Unexpected end of the initial energy fill")
    require(EXTRA not in p._ram and EXTRA+1 not in p._ram, "Recheck the initial extra map word")
    return p


def visit(p, t, held, previous):
    """Submit mapped input to gameplay after the two copied list readers drain."""
    p.d = 0
    if p.word(0xA4):
        p.run(0x7E2239, stop=(0x7E22CC,), limit=12000)
    if p.word(0xA6):
        p.run(0x7E244E, limit=12000)
    require(not p.word(0xA4) and not p.word(0xA6), "Pending display output")
    p.put(0xA8, held, 2)
    p.put(0xAA, held & ~previous, 2)
    p.put(0x09CC, t)
    scene(p, t)
    p.put(0x1F38, 0)


def cell(p, x, y):
    """The map writer uses a padded 32-column grid and masks the high X byte."""
    index = ((x >> 8) & 31) + 32*(y >> 8)
    grid = 0x7EE800 + index
    return grid, 0x7E2800 + p.byte(grid)*512 + 2*(y & 240) + ((x & 240) >> 3)


def grid_control(image, fg):
    spec = layouts.GAMES["X3"]

    def clear(image, db):
        p = Probe(image, db=db)
        p.put(0x7EE9A5, 0xFFFF, 2)
        p.run(0x00BE81, limit=5000)
        require(p.word(0x7EE9A5) == 0 and p.trace.count(0x00BE89) == 512, "Uncleared scene padding")
        return p

    p = layouts.run_layer(image, spec, fg, False, probe_factory=clear)
    require(p.word(0x7EE9A5) == 0 and not any(fg.map_words(0)), "Unexpected blank scene")
    return fg.layout.width, fg.layout.height, fg.layout.count, fg.layout.grid.count(0)


@dataclass(frozen=True)
class Impact:
    t: int
    leader: int
    x: int
    y: int
    grid: int
    last: int
    refreshes: int
    old: tuple
    new: tuple


def impact(p, t):
    """Check all eleven physical destinations independently of display clipping."""
    who, = [a-53 for a, value in p.writes if a in (0x0D58+53, 0x0D98+53) and value == 22]
    x, y = p.word(who+5), p.word(who+8)
    offsets = unpack("<22h", asm.read(p.image, 0x06CE1D, 44))
    require(offsets[-2:] == (0xA78, 0xC0A), "Different final offset pair")
    expected = tuple(cell(p, x+i, y+j) for i, j in zip(offsets[::2], offsets[1::2], strict=True))
    writes = [(a, b) for a, b in p.writes if 0x7E2800 <= a < 0x7EA600]
    old = tuple(p.word(0x7FCDD0+2*i) for i in range(10))
    new = tuple(p.word(0x7FCDB0+2*i) for i in range(11))
    require(writes == [(dest+j, (value >> (8*j)) & 255)
                       for (_, dest), value in zip(expected, new, strict=True) for j in range(2)],
            f"Unexpected live map writes on {t}")
    require(p.trace.count(0x04BEC0) == p.trace.count(0x00BB6C) == 11 and
            p.word(who+53) == 0x2C16 and p.byte(who+58) == 59, "Different impact pass")
    grid, last = expected[-1]
    require(p.byte(grid) == 0 and p.word(last) == new[-1] == p.word(EXTRA), "Different eleventh write")
    return Impact(t, who, x, y, grid, last, p.trace.count(0x00BBAA), old, new)


def foot_test(p, t, held, previous):
    """Compare one landing with one neighboring cell changed per copy."""
    trials = []
    for x, new in ((6896, 240), (6912, 295), (6928, 294)):
        q = deepcopy(p)
        _, a = cell(q, x, 400)
        old = q.word(a)
        q.put(a, new, 2)
        visit(q, t, held, previous)
        trials.append((a, old, new, q.word(0x09DD), q.word(0x09E0), q.byte(0x0A03) & 4))
    return tuple(trials)


def fight(p):
    """Run until the shared damage path selects the boss defeat state."""
    previous, hp, pilot = 0, 32, 16
    hits, hurts, patches, levels = [], [], [], []
    branch = feet = None
    reached = None
    for t in range(1035, 3050):
        held = controls(t, p.word(0x09DD))
        if t == 1181:
            other = deepcopy(p)
            other.put(EXTRA, 295, 2)
            visit(other, t, held, previous)
            branch = impact(other, t)
        if t == 2110:
            feet = foot_test(p, t, held, previous)
        visit(p, t, held, previous)
        previous = held
        require(not any(p.byte(a) for a in (0x40, 0x50, 0x60)) and p.word(EXTRA) == 0,
                "Additional task or changed scratch word")
        if 0x02EDBC in p.trace:
            patches.append(impact(p, t))
        x, y = p.word(0x09DD), p.word(0x09E0)
        if p.byte(0x0A03) & 4 and y != reached:
            neighbors = tuple(p.word(cell(p, x+off, 400)[1]) for off in (-16, 0, 16))
            levels.append((t, x, y, *neighbors))
            reached = y
        if pilot != p.byte(0x09FF) & 127:
            pilot = p.byte(0x09FF) & 127
            hurts.append((t, x, y, pilot))
        if hp != p.byte(BODY+39) & 127:
            hp = p.byte(BODY+39) & 127
            shots = [(a, p.word(a+5), p.word(a+8)) for a in range(0x10D8, 0x11D8, 64)
                     if p.byte(a) and p.byte(a+1) in (6, 8)]
            require(len(shots) == 1, f"Expected one consumed buster shot on {t}, found {shots}")
            hits.append((t, x, y, *shots[0], p.word(BODY+8), hp, pilot))
            if not hp:
                require(p.byte(BODY+1) == 4 and 0x04CF5C in p.trace, "Expected a native lethal hit")
                break
    else:
        raise ValueError("Maoh did not retire")
    require(EXTRA not in p._ram and EXTRA+1 not in p._ram, "Extra map source gained a writer")
    return hits, hurts, patches, levels, branch, feet


def departure_digest(rows):
    data = bytearray()
    for x, y, left, top, timer, pose, mode in rows:
        data.extend(pack("<iiiiHBBBB", x, y, left, top, timer, pose == 0x0A1A,
                         pose == 0x0C1A, pose == 0x0E1A or mode == 10, mode == 8))
    return sha256(data).hexdigest().upper()


def departure(p, now):
    """Continue the existing task in mode 08, with the Cx4 ready between visits."""
    def sample():
        def position(offset):
            return p.word(offset) * 256 + p.byte(offset - 1)
        return (position(0x09DD), position(0x09E0), p.word(0x1E5D), p.word(0x1E60),
                p.word(0xD6), p.word(0x09DA), p.byte(0xD2))

    rows = [sample()]
    initialized = False
    p.put(0x6620, 0)
    for i in range(1, 482):
        stage_visit(p, now + i)
        if i == 1:
            initialized = 0x049D12 in p.trace
        rows.append(sample())
        if p.byte(0xD2) == 10:
            return rows, initialized
    raise ValueError("Stage victory failed to hand off")


def finish(p, death):
    """Let the palette and dialogue services run with real stacks and shared WRAM."""
    t = death
    previous = None
    jobs, states, phases, windows, slots = [], [], [], [], []

    def advance():
        nonlocal t, previous
        t += 1
        require(t <= death+1450, "Exit did not publish victory")
        visit(p, t, 0, 0)
        state = (p.word(BODY+1), p.word(BODY+3), p.word(FIXED), p.byte(FIXED+2),
                 p.word(0x09DA), p.byte(0x1F36), p.word(0x1F1F))
        if state != previous:
            states.append((t, *state))
            previous = state
        count = sum(bool(p.byte(s)) for s in room.ACTORS[1:])
        if not slots or slots[-1][1] != count:
            slots.append((t, count))
        value = p.byte(0x58)
        if not phases or phases[-1][1] != value:
            phases.append((t, value))
        active = tuple((a, p.byte(a+2)) for a in range(0x1818, 0x1D18, 32)
                       if p.byte(a) and p.byte(a+10) == 0x2A)
        if not windows or active != windows[-1][1]:
            windows.append((t, active))

    while p.byte(0x1F36) == 0:
        advance()
        for slot in (16, 32, 48):
            if not p.byte(0x30+slot):
                continue
            entry, first = p.word(0x32+slot), t
            require((slot, entry) in ((32, 0x96F6), (48, 0xE624)), "Unexpected post-impact task")
            if slot == 48:
                require((p.word(0x1822), p.word(0x1842), p.word(0x1862)) == (0x2833, 0x2733, 0x052A),
                        "Check live window placement")
            task = MaohText(p, 4096 if slot == 32 else 0, advance)
            task.isolated = slot
            task.run(0x0080FB, stop=Retired(task), limit=2100000)
            require(task.s == p.word(0x36+slot) and task.pc == 0x00811B, "Unbalanced task return")
            jobs.append((first, t, entry, task.admissions))
    p.d = 0
    p.run(0x009C5D)
    end = t, p.byte(0xD2), p.word(0xD6), p.word(0x09DA), p.byte(0x09FF)
    rows, initialized = departure(p, t)
    return dict(states=states, phases=phases, jobs=jobs, slots=slots, windows=windows,
                end=(*end, rows[1][5], initialized), departure=rows)


def floor_materials(image, fg, patches):
    """Check the material and graphic references of dynamically created map IDs too."""
    ids = sorted({k for row in patches for k in (*row.old, *row.new)})
    stage = layouts.pointer_rows(image, layouts.GAMES["X3"])[0]
    rows = []
    for i in ids:
        initial = i in fg.maps
        fg.maps[i] = unpack("<4H", asm.read(image, stage[3]+8*i, 8))
        fg.materials[i] = asm.read(image, stage[4]+i, 1)[0]
        rows.append((i, fg.materials[i], initial))
    with ZipFile(PACKAGE) as archive:
        index = read(archive, "resources/index")
        path, = [r["path"] for r in index if (r["objectTile"], r["backgroundTile"], r["palette"]) == (6, 2, 6)]
        with ZipFile(BytesIO(archive.read(path))) as inner:
            records = read(inner, "tilemaps/ForegroundTilemap")["maps"]
            layouts.compare_descriptors(records, fg)
    return rows


def measure(image):
    p = enter(image)
    fg = layer(image)
    shape = grid_control(image, fg)
    result = fight(p)
    end = finish(p, result[0][-1][0])
    return shape, result, end, floor_materials(image, fg, result[2])


def render(shape, run, end, materials):
    hits, hurts, impacts, levels, alternate, feet = run
    last, left = hits[-1][0], hits[-1][-1]
    retired = next(t for t, _, _, fixed, *_ in end["states"] if fixed == 0x06FF)
    job, text = end["jobs"]
    exit_t, mode, timer, hold, health, pose, called = end["end"]
    require(called, "Unexpected player successor")

    def row(values):
        return ", ".join(map(str, values))

    changes = []
    for k in impacts:
        count = sum(a != b for a, b in zip(k.old, k.new[:10], strict=True))
        changes.append(f"| {k.t} | {k.leader:04X} | {k.x} | {row(k.old[1:4])} | {row(k.new[1:4])} | "
                       f"{count} | {k.refreshes} | {asm.label(k.last)} |")
    patch_table = "\n".join(changes)
    ground = "\n".join(f"| {t} | {x} | {y} | {x % 16} | {a} | {b} | {c} |" for t, x, y, a, b, c in levels)
    contact = "\n".join(f"| {t} | {x},{y} | {shot:04X} | {a},{b} | {boss_y} | {hp} | {hero} |"
                        for t, x, y, shot, a, b, boss_y, hp, hero in hits)
    foot_table = "\n".join(f"| {asm.label(a)} | {old} | {new} | {x} | {y} | {flag:02X} |"
                           for a, old, new, x, y, flag in feet)
    schedule = "\n".join(f"| {t} | {t-last} | {a:04X} | {b:04X} | {f:04X} | {action:02X} | "
                          f"{player:04X} | {latch:02X} |" for t, a, b, f, action, player, latch, _ in end["states"])
    return f"""# B362. Maoh's floor, buster damage and room exit

The X3 USA control connects the [checkpoint 2 approach](b362-maoh-room.md)
to {len(hits)} successful buster hits and the stage victory request. X finishes
with {left} HP. The first hold of a descending arm can change terrain.
During the second half of this fight a landing depends on the map
immediately left of X's center. The ten observed impacts also
resolve the [eleventh map write](../native-code/x3/x3-shared-02edbc.md)
against the original stage 00 layout.

## Inputs and scope

Use SHA-1 `{asm.REVISIONS["X3"]}`. Addresses, register values,
state bytes and selectors are hexadecimal. Visit numbers, map IDs,
coordinates and HP are decimal. File offsets exclude a copier header.
Times start at the same zero-based gameplay origin as the approach.
The isolated CPU schedule omits display packing and hardware timing.

* Run the final READY state change at $00:9C19, selecting $D2=04
  and incrementing $1F39. Supply command suppression $1FB2=01
  for the optional sound request at $02:E80B and subsequent
  commands. Keep the approach inputs, counters, resource grants
  and initial seed $8A95. The RNG word at the completed fill is
  $5034. The combat run leaves that state in place.
* Start a 67-visit cycle on visit 1065. Hold Jump at offsets 0–31
  and press Fire at offsets 19 and 27. At offsets 0–15 hold Left
  only if the starting X coordinate exceeds 6911, using 6834 from visit 2601 onward.
  At offsets 16 and 17 hold Right. Override direction with Left
  throughout visits 2601–2682. Release the buttons after the lethal
  hit. No hit, actor, health change or relocation is injected.
* The main run uses the two copied list readers and grants the
  scheduler between gameplay passes. For the dialogue job supply
  bit 7 of the mapped input word $0A0E on each admission. The
  separate scratch and foot tests below use copies of a single
  visit and do not feed changes back into the fight.

## Hand impacts in the live room

The first hold requires timer 60, low Y below $82 and bit 2 of
+$2B. Every observed entry has Y=383. The ten sampled cells
cover five columns at 16-pixel spacing. The lower row at Y=403
is read right to left, then the upper row at Y=387 left to right.
The displayed center X includes the adjustment from $7F:CDA2
and $7F:CDA4. The table shows the three inner lower IDs in read
order. Changes count the first ten cells. Refreshes count entries
to $00:BBAA after clipping.

| Visit | Leader | Center X | Before | After | Changes | Refreshes | Extra destination |
| ---: | --- | ---: | --- | --- | ---: | ---: | --- |
{patch_table}

The writer runs eleven times per qualifying impact, including
repeat hits with zero changes. Across {len(impacts)} entries, the probe
checks {11*len(impacts)} map writes and {sum(k.refreshes for k in impacts)}
accepted refreshes. Each write is checked against the layout
address for that coordinate. The routine leaves +$35=$16,
+$36=$2C and +$3A=$3B.

### What the extra write touches

The coordinate pairs begin at $06:CE1D, file $034E1D. The extra
pair at $06:CE45 reads the first two delay and script pairs as
+$0A78 and +$0C0A. The observations matter for the map writer,
which runs before display clipping.

```asm
02:EDBC  REP #$20         ; file $016DBC, word accumulator
02:EDBE  SEP #$10         ; byte indices, DBR=$06
02:EF1E  LDA $CE1D,Y      ; later commit loop, Y=$28 on the last pass
02:EF3A  LDA $7FCDB0,X    ; X=$14 reads the word after ten sampled IDs
02:EF3E  STA $0008        ; pass the selected map ID
02:EF41  JSL $04BEC0      ; resolve scene and write the cell
02:EF45  JSL $00BB6C      ; apply the separate refresh bounds
02:EF55  STX $35          ; after adding two
02:EF57  CPX #$16
02:EF59  BMI $EF1E        ; N=1 repeats in the observed range
04:BED1  STA $7E2800,X    ; inside the writer, M16/X16, X is the map offset
```

The [grid clear](../native-code/x3/x3-stage-variant.md) at $00:BE81
zeros both 1,024-byte grids. A second CPU probe first fills the
tested padding bytes with $FF, executes the clear and runs the
original foreground expansion. The {shape[0]}×{shape[1]} layout has
{shape[2]} scene definitions. The extra Y is $0D89. The world writer
uses its high byte 13 and the low five bits of the high X byte.
The resulting scene selectors are $7E:E9A5 and $7E:E9A6, both
in the cleared padding. They resolve to scene 0.

Scene 0 contains 256 zero map IDs and is referenced at {shape[3]}
layout positions. The extra write reaches row 8 of that shared
definition at {len(set(k.last for k in impacts))} distinct addresses.
It never reaches the two room definitions 6 and 7. The CP2 harness
does not initialize $7F:CDC4. The probe returns zero for unset
WRAM, so the extra writes keep those scene 0 IDs at zero. This
does not establish the source word after a full hardware boot.

On a copy of visit {alternate.t}, supplying the valid floor ID
{alternate.new[-1]} at $7F:CDC4 preserves the ten normal writes and
changes {asm.label(alternate.last)} to that ID. The extra refresh
remains clipped. This establishes address sharing. It does not
establish that the alternate value occurs in play or becomes visible.

## Landing and collision

Read the four descriptors for map m at $18:8000 + 8m and its
material at $14:D000 + m. The (6,2,6) package state agrees on
the material, palette, priority and flip fields for all {len(materials)}
map IDs used by these writes. Initial scene references alone
would miss {row(k for k, _, initial in materials if not initial)}.
The emitted maps with material $3B are
{row(k for k, value, _ in materials if value == 59)}.
Maps {row(k for k, value, _ in materials if value == 0)} have material zero.

The next table records changes of grounded Y when $0A03 bit 2
is set. The last three columns describe the Y=400 row at the
columns immediately left of, under and right of X's center.

| Visit | X | Y | X mod 16 | Left | Center | Right |
| ---: | ---: | ---: | ---: | ---: | ---: | ---: |
{ground}

At visits 1977 and 2110 the three IDs agree, yet the landing
heights differ. At visit 2110 X starts at (6913,383) with the
floor bit clear. The unmodified pass sets it and keeps Y=383.
For each row below start again from that same pre-visit state.
Change one map word, keep identical input and run the whole pass.

| Map address | Old ID | New ID | X | Y | $0A03 & 4 |
| --- | ---: | ---: | ---: | ---: | --- |
{foot_table}

Only removing the left support in these three trials prevents
this landing. A center-only material check misses that dependency.

## Damage and defeat

| Visit | X position | Slot | Pellet position | Body Y | Boss HP | Player HP |
| ---: | --- | --- | --- | ---: | ---: | ---: |
{contact}

The player loses one HP at visits {row(t for t, *_ in hurts)}.
The final pellet uses the second slot. The shared damage path
reaches $04:CF5C and selects body step $04 at {last}. Unlike the
[isolated defeat](../../../tools/parity/test_x3_background_defeat.py),
the setup includes the original terrain, existing effects and
linked parts. The next table uses raw little-endian words.

| Visit | Since hit | $0D19 | $0D1B | $0CC8 | $0CCA | $09DA | $1F36 |
| ---: | ---: | --- | --- | --- | --- | --- | --- |
{schedule}

* The palette task $00:96F6 runs in slot $20 on {job[0]}–{job[1]},
  with {job[3]} grants. The phase byte $58 first shows 1, 2, 3, 4,
  5 and $FF on {row(t for t, _ in end['phases'][1:])}. The eight
  linked slots become free one at a time at
  {row(t for t, _ in end['slots'][1:])}. The parent hands off
  to the fixed slot {retired-last} visits after the hit.
* The [exit control](../../../tools/parity/test_x3_maoh_exit.py)
  starts from a synthetic free effects pool. Here ID $33 records
  remain at $1818 and $1838 when the text task posts. The ID $2A
  window occupies $1858, appearing at {end['windows'][1][0]} and
  releasing at {end['windows'][-1][0]}. The $00:E624 task takes
  {text[3]} grants in slot $30, on {text[0]}–{text[1]}.
* On {exit_t} the script publishes $1F36=01. The tail at $00:9C5D
  selects $D2={mode:02X}, $D6={timer:04X} ({timer} visits).
  The raw HP byte is ${health:02X}, with {health & 127} HP in its low seven
  bits. The next stage visit calls $04:9D12 and changes $09DA
  from {hold:04X} to {pose:04X}.

## From the signal to the stage transition

The continuation calls $00:9D5F with the Cx4 ready and drains the
previous lists before each visit. The signal is visit zero. The
victory pose starts at +251. The departure starts at +309 and the
upward velocity at +317. The first displacement is one visit later.
At +{len(end["departure"])-1}, X reaches the upper retirement margin
and $D2 advances to 10 with {end["departure"][-1][4]} visits left.

The [packaged test](../../../XSharp.Tests/MaohStageTests.cs)
compares both object allocation policies. Each sample contains Q8
coordinates, integer camera position, the deadline and four flags
for victory, preparation, teleport and visibility. SHA-256 over
{len(end["departure"])} samples is `{departure_digest(end["departure"])}`.
The ensuing fade and single-level campaign callback are host checks.

## Engine checks and limits

The stage-specific controller should handle the linked arms, local
collision edits and display refresh as separate operations.
At XSharp `ce0f310a6`, `MapPatch.Write` bounds each destination
against the layout. This does not model the shared blank-scene
lookup. Its visible consequence remains unverified. Use the
observed landing and subsequent handoff as checks in mixed profiles.
The packaged X3 route controls the seed at combat entry. PPU output,
audio timing and X1/X2 equivalents are outside this comparison.

Reproduce in `tools/parity` with the pinned private image.

```sh
python -B native_x3_maoh_floor.py --write
python -B -m unittest test_x3_maoh_floor
```

Omit `--write` to compare the report. The full CPU replay runs
through {exit_t + len(end["departure"]):,} gameplay visits plus the separate controls.
"""


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--write", action="store_true")
    args = parser.parse_args()
    report = render(*measure(asm.load_game("X3")))
    if args.write:
        DEST.write_text(report, encoding="utf-8")
    else:
        require(DEST.read_text(encoding="utf-8") == report, "Regenerate the B362 floor report")


if __name__ == "__main__":
    main()
