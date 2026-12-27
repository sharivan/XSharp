"""Connect X3 stage 01 column and hanger placements to their actual contact reads."""
import argparse
from collections import Counter
from copy import deepcopy
import json

import annotated_routines as asm
import native_actor_headers as header
import native_contact_watch as watch
from native_kurageil_ports import visit
from native_x23_contact_boxes import READERS, consumer
from test_x3_bank01_pickups import foreground
from test_x3_drill_shaft import arm


DEST = asm.ROOT/"docs/parity/native-column-contacts"
ACTOR = header.PROFILES["X3"]
BODY = ACTOR.slot
POINTS = {
    "center": (0, 0), "right": (28, 0), "past_right": (29, 0), "left": (-28, 0), "past_left": (-29, 0),
    "top": (0, -13), "above": (0, -14), "bottom": (0, 13), "below": (0, 14),
    "corner": (-28, 13), "outside": (28, -14),
}
TERRAIN = {0x04C196: 6, 0x04C19A: 8, 0x04C19F: 5, 0x04C1B8: 5, 0x04C1C3: 7, 0x04C1CF: 5, 0x04C1DA: 7}
BOX = {pc: offsets for pc, (index, offsets) in READERS["X3"].reads.items() if index == "X"}
POSITIONS = {61: (0x4C, 0, 3744, 1876), 107: (0x4B, 128, 6656, 2216),
             108: (0x4B, 1, 6792, 2264), 110: (0x4B, 2, 7000, 2216), 112: (0x4B, 4, 7208, 2216)}


def require(condition, reason):
    if not condition:
        raise ValueError(reason)


def prepare(image):
    """Admission starts after allocation. Use the original object task metadata."""
    rows = header.placements.decode_directory(image, header.placements.DIRECTORIES["X3"])[1][2]
    table = header.programs.catalogue("X3", image)
    contexts = header._contexts(table, 1)
    tasks = {i: header._loaded("X3", image, table, 1, i, contexts[i]) for i in (0, 2, 5, 6, 7, 11)}
    require(tasks[6][0x7F8349] == 47 and 0x7F8302 not in tasks[6], "Different Hangerter metadata")
    return image, rows, tasks, foreground(image, 1, 1)


def admit(inputs, index, *, task=None, prior=None, progress=0):
    image, events, tasks, world = inputs
    event = events[index]
    require((event.selector, event.parameter, event.x, event.y) == POSITIONS[index], "Different placement")
    p = header._admit(image, ACTOR, event.selector, 1, event)
    p.observed.update((*BOX, *TERRAIN, 0x04CF3D))
    if task is None:
        task = 6 if index == 61 else 7
    for key in (prior, task):
        if key is not None:
            for address, value in tasks[key].items():
                p.put(address, value)
    left, top = (3624, 1752) if index == 61 else (event.x-128, 2048)
    if index != 61:
        # Reuse the stage's verified foreground buffers without changing the event record.
        for a, value in world._ram.items():
            require(a not in p._ram or p._ram[a] == value, "Foreground would replace an event byte")
            p.put(a, value)
    for a, v in ((0x09D8, 0x0201), (0x09DA, 0x0200), (0x09F8, 0xB404), (0x09FF, 16),
                 (0x09DD, event.x+100), (0x09E0, event.y if index == 61 else 2208),
                 (0x1E5D, left), (0x1E60, top), (0x1FB2, 1), (0xD2, 4)):
        p.put(a, v, 2)
    p.put(0x7FCD90, progress)
    return p


def walk(p, n, reads):
    p.accesses.clear()
    visit(p, n)
    require((p.pc, p.s, p.d, p.db, p.m, p.ix) == (0x00D9D8, 0x1FF, 0x1098, 6, 8, 8),
            "Actor scan exited with a different slot, stack or register width")
    # The surviving hit clears part of the display flags. Test whether the
    # general recovery helper or a read from the wrapped key is involved.
    require(0x02DEA3 not in p.trace and 0x02DEC7 not in p.trace, "Check the wrapped recovery key")
    for pc, address, d, db, m, x in p.accesses:
        if pc not in BOX and pc not in TERRAIN and pc != 0x04CF3D:
            continue
        require(db == 6 and x == 16 and address >> 16 == 6, "Different descriptor bank or index")
        if pc in BOX:
            require(m == len(BOX[pc])*8 and d == 0, "Different box width or direct page")
            candidates = [base for base in (0x06CC78, 0x06CC82, 0x06CC8C) if address-base in BOX[pc]]
            require(len(candidates) == 1, "Unrecognized actor descriptor")
        elif pc in TERRAIN:
            require(d == 0 and m == 8 and address == 0x06CC78+TERRAIN[pc], "Different terrain input")
        else:
            require(m == 8 and d == BODY and address in (0x06E511, 0x06E55D), "Different damage column")
        reads[pc, address] += 1


def contact(p, name, reads):
    """Two separate ID-zero slots. Only the actor pool gets a turn."""
    dx, dy = POINTS[name]
    frames = []
    for n in range(1, 5):
        if n in (3, 4):
            p.put(0x10D8+(n-3)*64, 0, 2)
        if n in (1, 3):
            slot = 0x10D8 if n == 1 else 0x1118
            arm(p, BODY, 0, slot)
            p.put(slot+5, p.word(BODY+5)+dx, 2)
            p.put(slot+8, p.word(BODY+8)+3+dy, 2)
        walk(p, n, reads)
        require(0x04CB31 not in p.trace, "Unexpected player damage pass")
        frames.append([n, p.byte(BODY+39) & 127, p.byte(BODY+1), p.byte(0x0CCB), p.byte(BODY),
                       int(0x04CF3D in p.trace), int(0x02D636 in p.trace), int(0x04B94A in p.trace), p.byte(BODY+17)])
    return frames


def hanger(inputs, prior, reads, names=POINTS):
    p = admit(inputs, 61, prior=prior)
    saved = p.byte(0x7F8302)
    walk(p, 0, reads)
    require(0x05C62D in p.trace and p.word(BODY+32) == 0xCC8C and p.byte(BODY+14) == 0
            and p.byte(BODY+16) == p.byte(BODY+17) == 47 and p.byte(BODY+39) == 5,
            "Different ordinary Hangerter setup")
    require((p.byte(0x0CC8), p.word(0x0CCA), p.word(0x0CCD), p.word(0x0CD0)) == (1, 44, 3744, 1908),
            "Different suspended vehicle")
    return saved, {k: contact(deepcopy(p), k, reads) for k in names}



def column(inputs, index, task, reads):
    p = admit(inputs, index, task=task)
    count = 5 if index == 108 else 4
    height = POSITIONS[index][3]
    slots = tuple(BODY+64*n for n in range(1, count+1))
    changes = []
    prior = None
    hits, shakes, resets, effects = [], [], [], []
    for t in range(197):
        if 3 <= t <= 5:
            p.put(0x10D8+(t-3)*64, 0, 2)
        if 2 <= t <= 4:
            arm(p, BODY, 0, 0x10D8+(t-2)*64)
        walk(p, t, reads)
        if t == 0:
            require(p.trace.count(0x05C5BB) == count and 0x05C3E8 in p.trace, "Missing column pointers")
            for n, d in enumerate(slots, 1):
                require((p.word(d+5), p.word(d+8), p.word(d+0x20), p.word(d+0x38)) ==
                        (POSITIONS[index][2], height-48*n, 0xCC78, BODY), "Child or parent link moved")
        if t == 11:
            require(0x05C509 in p.trace and p.trace.count(0x05C538) == count, "Missed child poll")
        if t == 12:
            require(0x05C3C9 in p.trace, "Missing falling descriptor")
        if t < 19:
            require({(p.byte(d), p.byte(d+1), p.byte(d+2), p.byte(d+3)) for d in slots} ==
                    {(1, 4 if t == 18 else 2, 4 if t >= 11 else 6, 3)}, "Child transition moved")
        else:
            require(not any(p.byte(d) for d in slots), "Child still active")
        require(p.word(BODY+32) == (0xCC82 if t < 11 else 0xCC78), "Parent descriptor moved")
        if 0x04CF3D in p.trace:
            hits.append([t, p.byte(BODY+39) & 127])
        if 0x04D5A2 in p.trace:
            shakes.append([t, p.word(BODY+8), p.byte(BODY+7), p.byte(BODY+43)])
        if 0x05C510 in p.trace:
            resets.append([t, p.word(BODY+8), p.byte(BODY+7), p.byte(BODY+53)])
        if 0x05C4E1 in p.trace:
            effects.append([t, p.trace.count(0x05C4E1)])
        state = tuple(p.byte(BODY+k) for k in (1, 2, 3, 0x27, 0x3A)) + (p.byte(0x7FCD90),)
        if state != prior or t in (18, 19, 43, 88):
            changes.append([t, *state, p.word(BODY+8), p.byte(BODY+7), p.word(BODY+28), p.byte(BODY+53)])
        prior = state
    return dict(children=count, hits=hits, shake=shakes, reset=resets, requests=effects, transitions=changes)



def markers(inputs, reads):
    trials = []
    for task in (7, 11):
        for index in (107, 108, 110, 112):
            mask = POSITIONS[index][1]
            for progress in (0x87, 0x87 ^ mask):
                p = admit(inputs, index, task=task, progress=progress)
                walk(p, 0, reads)
                state = [p.byte(BODY), p.byte(BODY+3), p.word(BODY+32), p.word(BODY+8),
                         p.byte(BODY+53), p.byte(0x7FCD90), p.trace.count(0x05C5BB)]
                if index == 107:
                    expected = [0, 0, 0, 2216, 0, 0, 0]
                elif progress & mask:
                    expected = [1, 0, 0xCC78, 2024, 30, progress, 0]
                else:
                    expected = [1, 1, 0xCC82, POSITIONS[index][3], 0, progress, 4 + int(index == 108)]
                require(state == expected, "Changed column marker selection")
                trials.append([task, index, progress, *state])
    return trials



def edge_probes(inputs, reads):
    """Clone the same natural pre-impact state for every integer edge control."""
    samples = {}
    for phase, progress, last, w, h in (("parent", 0, 2, 28, 228), ("fall", 2, 32, 22, 24)):
        seed = admit(inputs, 110, progress=progress)
        for t in range(last):
            walk(seed, t, reads)
        cases = [[0, 0]]
        for sx in (-1, 1):
            cases += [[sx*w, 0], [sx*(w+1), 0], [0, sx*h], [0, sx*(h+1)]]
            for sy in (-1, 1):
                cases += [[sx*w, sy*h], [sx*(w+1), sy*h], [sx*w, sy*(h+1)]]
        result = []
        for dx, dy in cases:
            p = deepcopy(seed)
            arm(p, BODY, 0, 0x10D8)
            p.put(0x10DD, p.word(BODY+5)+dx, 2)
            p.put(0x10E0, p.word(BODY+8)+dy, 2)
            walk(p, last, reads)
            require((p.word(BODY+8), p.byte(BODY+7)) == ((2024, 192) if progress else (2216, 0)),
                    "Changed column at the time of contact")
            require((0x04CF3D in p.trace) == (abs(dx) <= w and abs(dy) <= h), "Changed ID-zero response")
            result.append([dx, dy, p.byte(BODY+39) & 127])
        samples[phase] = result
    return samples


def ranges(image, accesses):
    """Match effective reads as well as the operand widths in the canonical disassembly."""
    out = []
    opcodes = consumer("X3", image)
    for start in (0x06CC78, 0x06CC82, 0x06CC8C):
        counts = {}
        for pc, offsets in BOX.items():
            values = {accesses[pc, start+off] for off in offsets}
            require(len(values) == 1, "Missing half of an effective word read")
            counts[f"{pc:06X}"] = values.pop()
        READERS["X3"].counts(dict(index="X", reads=counts))
        out.append(READERS["X3"].receipt(image, "X", start, opcodes))
    terrain = watch.instructions(image, "X3", "x3-service-04c0f7", set(TERRAIN))
    require(all(accesses[pc, 0x06CC78+offset] > 0 for pc, offset in TERRAIN.items()), "Missing floor probe")
    group = dict(at="060005", uses=["04C19F", "04C196", "04C1C3", "04C19A"], firstIndex=0xCC78, count=1, stride=4)
    a, ops, span = asm.table_footprint(image, group, terrain)
    require(a == 0x06CC7D and [width for _, width in ops] == [1]*4, "Changed terrain stride")
    out.insert(1, dict(span, fileOffset=f"{asm.offset(a):06X}", kind="terrain"))
    return out


def collect(image):
    from native_lookup import route
    placements = {}
    for index in POSITIONS:
        r = route("X3", image, 1, index)
        placements[str(index)] = {k: r[k] for k in ("record", "values", "word", "bridge", "target")}
    inputs = prepare(image)
    reads = Counter()
    saved, contact_cases = hanger(inputs, None, reads)
    memory = [saved]
    for prior in (0, 2, 5, 11):
        value, control = hanger(inputs, prior, reads, ("center",))
        require(control["center"] == contact_cases["center"], "Prior object task changed the ordinary release")
        memory.append(value)
    probes = markers(inputs, reads)
    columns = {str(i): column(inputs, i, 7, reads) for i in (108, 110, 112)}
    require(column(inputs, 110, 11, reads) == columns["110"], "Stage task changed the second column")
    edges = edge_probes(inputs, reads)
    return dict(edges=edges, game="X3", romSha1=asm.REVISIONS["X3"], ranges=ranges(image, reads), placements=placements,
                priorKey=memory, hangerter=contact_cases, markers=probes, columns=columns,
                accessCounts=[[asm.label(pc), asm.label(a), n] for (pc, a), n in sorted(reads.items())])


def validate(data):
    require(data["game"] == "X3" and data["romSha1"] == asm.REVISIONS["X3"], "Wrong image")
    require(data["priorKey"] == [0, 41, 45, 43, 43], "Unexpected prior metadata")
    require(data["hangerter"].keys() == POINTS.keys(), "Missing pellet comparison")
    for name, (dx, dy) in POINTS.items():
        regular = [1, 5, 2, 0, 1, 0, 1, 1, 47]
        expected = [regular, [2, 2, 2, 0, 1, 1, 1, 1, 33],
                    [3, 0, 4, 0, 1, 1, 0, 0, 47], [4, 0, 0, 4, 0, 0, 0, 0, 47]]
        if abs(dx) > 28 or abs(dy) > 13:
            expected = [[n]+regular[1:] for n in range(1, 5)]
        require(data["hangerter"][name] == expected, f"Changed release timing or edge at {name}")
    require(set(data["edges"]) == {"parent", "fall"}, "Missing edge controls")
    for role, (w, h) in (("parent", (28, 228)), ("fall", (22, 24))):
        probes = data["edges"][role]
        require(len(probes) == len({(x, y) for x, y, _ in probes}) == 21 and
                {(x, y) for x, y, hp in probes if hp == 5} == {(x, y) for x in (-w, 0, w) for y in (-h, 0, h)}
                and all(hp == 8 for x, y, hp in probes if abs(x) > w or abs(y) > h), "Changed boundary")
    require(set(data["columns"]) == {"108", "110", "112"}, "Expected the three stage columns")
    for i, trial in data["columns"].items():
        miss = i == "108"
        require(trial["hits"] == [[2, 5], [3, 2], [4, 0]], "Unexpected initial damage")
        require(trial["reset"] == ([[89, 2020, 64, 60], [196, 2020, 128, 60]] if miss else
                                   [[88, 2020, 0, 60], [194, 2020, 0, 60]]), "Unexpected fall reset")
        require(trial["shake"] == ([] if miss else [[81, 2215, 0, 4], [187, 2215, 0, 4]]), "Changed impact")
        requests = [[n, 1] for n in range(5, 11)] + [[n, 5 if miss else 4] for n in range(12, 18)]
        if not miss:
            requests += [[start+n, 1] for start in (82, 188) for n in range(6)]
        require(trial["requests"] == requests, "Different effect requests")
        at = {r[0]: r[1:] for r in trial["transitions"]}
        bit = POSITIONS[int(i)][1]
        require(at[11][:6] == [0, 4, 0, 0, 255, bit] and at[12] == [2, 0, 0, 8, 255, bit, 2024, 0, 0, 30]
                and at[42][1] == 2 and at[42][6:] == [2024, 0, 0, 0] and at[43][6:] == [2024, 64, 65472, 0],
                "Different handoff to falling role")



def describe(data):
    rows = []
    for index, event in data["placements"].items():
        addr = asm.address(event["record"].replace(":", ""))
        row = event["values"]
        rows.append(f'| {index} | `{event["record"]}` | `{asm.offset(addr):06X}` | '
                    f'{row["id"]:02X}/{row["subtype"]:02X} | ({row["x"]},{row["y"]}) | '
                    f'`{event["word"]}` → `{event["bridge"]}` → `{event["target"]}` |')
    counts = {(pc, a): count for pc, a, count in data["accessCounts"]}
    return """# X3 Blast Hornet stage · Columns and Hangerter

On the USA image the three linked columns choose two distinct fall paths.
One column passes below the camera, retaining its vertical fraction.
Two strike the stage and request a shake. The adjacent Hangerter uses
only a weapon scan. Its first update following initialization cannot
take a hit until the previous draw submission has been recorded.

## Reaching the actors

The [probe](../../../tools/parity/native_column_contacts.py) checks
the full stage 01 stream against `X3/01.xlevel` before following the
five zero-based records. Type 3 reads `$80:FA2F + 2×ID` at `$80:DD24`.
The two directory words are at file offsets `007AC5` and `007AC7`.
The bridges at `007C7E` and `007C83` enter the
[column](../native-code/x3/x3-actor-4b.md) at `02C378` and
[Hangerter](../native-code/x3/x3-actor-hangerter.md) at `02C5C9`.

| Index | SNES | File | ID/subtype | Position | Word → bridge → actor |
|---:|---|---|---|---|---|
""" + "\n".join(rows) + """

The trial enters admission with the first enemy slot available. This
assumes the camera and duplicate gates already passed. It runs the
regular actor scan from `$00:D9CB` (file `0059CB`) with slot `$0D18`
first. The scan stops at `$00:D9D8` with stack `$01FF`, D=`$1098`,
DBR=6 and byte A and indexes. Visit zero includes initialization.
The stage foreground comes from the original level data for the columns.
Their camera stays at (event X−128,2048). The player starts 100 pixels
to the right at Y=2208. The Hangerter camera stays at (3624,1752)
and X starts at (3844,1876). Only the actor pool gets a turn. Player,
weapon and effect movement, input, streaming and rendering are outside
this test. Each supplied pellet is a separate ID-zero slot with
descriptor `$06:B7FB`. Extremely distant placements test comparator
edges independently of projectile culling.

## Exactly which fields were read?

The first four bytes are signed center shifts followed by unsigned
half-extents. At [`$04:CC92`](../native-code/x3/x3-buster-hit.md)
(file `024C92`) Y takes the peer pointer and X takes the receiver
pointer. The comparator switches D to zero with DBR=6 and 16-bit
indexes. Byte loads at `$04:CC9C` and `$04:CCA7` read offsets 2 and 3.
Word `$04:CCCE` reads 0–1 for X. Word `$04:CD24` reads 1–2 only on
the continuing Y path. The game masks the low byte for each center.
The inclusive subtraction retains carry at equality.

| Pointer | File | Uses | Shift | Half-extents | X / Y word loads |
|---|---|---|---|---|---:|
""" + "\n".join(
        f'| `06:{addr:04X}` | `{asm.offset(0x060000+addr):06X}` | {role} | {shift} | {size} | '
        f'{counts["04:CCCE", f"06:{addr:04X}"]} / {counts["04:CD24", f"06:{addr+1:04X}"]} |'
        for addr, role, shift, size in (
            (0xCC78, "Falling body and children", "(0,0)", "(18,20)"),
            (0xCC82, "Stationary parent", "(0,0)", "(24,224)"),
            (0xCC8C, "Ordinary Hangerter", "(0,3)", "(24,9)"))
    ) + f"""

These counts include repeated actor calls and independent controls.
A word counts once even though both effective addresses are checked.
The [floor service](../native-code/x3/x3-service-04c0f7.md) reads
`$06:CC7D` (file `034C7D`) as a separate (0,0,22,24) tuple. At
`$04:C194` (file `024194`), `LDY $20,X` loads `$CC78`. With D=0
and byte A, `LDA $0006,Y` and `ADC $0008,Y` give the foot Y.
`LDA $0005,Y` gives the center X. Facing bit 6 can mirror this offset.
A failed center test allows `SBC $0007,Y` on the left. A second miss
allows `ADC $0007,Y` on the right. Of {counts["04:C19F", "06:CC7D"]}
center reads, {counts["04:C1C3", "06:CC7F"]} reach the left and
{counts["04:C1DA", "06:CC7F"]} the right. All six immediate successes
correspond to the two impacts in each of three runs.

Only those four separate four-byte ranges carry physical receipts.
Fourteen other bytes between `$06:CC78` and `$06:CC95` remain outside
this measurement. Shape agreement with a neighbor would not establish
a reader. At `$04:CF3D` (file `024F3D`) a successful pellet takes
three HP from either body, using `$06:E511` (file `036511`) for the
column and `$06:E55D` (file `03655D`) for Hangerter.

## Column sequence

- Task 7 supplies the object metadata. Task 11 repeats the complete
  second column. Sixteen entry controls test masks with and without
  the corresponding bit. The `$80` marker at index 107 clears the
  entire `$7F:CD90`. A set low bit skips child creation.
- At t0 `$05:C3E8` writes `$CC82` to +`$20`. The stationary parent
  gives each child `$CC78` at `$05:C5BB` and its own address in
  +`$38`. Children occupy consecutive 64-byte slots 48 pixels apart
  vertically. The later slots reach role 3 on that same scan.
- Fresh pellets at t2, t3 and t4 reduce the parent's eight HP to
  five, two and zero. The sign bit in +`$27` marks a hit. Action
  4 requests effects on t5–10. At t11 the parent sets +`$3A` to
  `$FF`, merges the progress bit, installs `$CC78` and clears its
  phase. Children see that signal in the same pass, request effects
  on t12–17, select phase 4 on t18 and free their slots on t19.
  The requests count calls independently of allocation success.
- The parent restarts as role zero on t12 with eight HP, Y=2024
  and a 30-visit wait. At t42 it enters action 2. First integration
  on t43 sets Y=2024.25 and signed upward velocity to −64/256.
  `$05:C489` branches on N after comparing camera top + 240 with
  integer Y before integration. `$05:C49D` calls terrain only
  when the updated position has crossed the camera top.
- At X=6792 the body reaches Y=2294.25 on t88. `$05:C510` restarts
  at Y=2020.25 on t89, preserving +`$07`. Action 2 resumes on t149.
  The next restart is Y=2020.50 on t196. Neither calls the shake.
- At X=7000 and 7208 the ground sets +`$2B` to 4 at Y=2215 on
  t81 and t187. `$05:C4BB` calls `$04:D5A2` with A=`$20`, X=2
  and Y=1. Action 4 sets +`$35` to 28 but the six requests count
  in +`$36`. Restarts on t88 and t194 have no fraction. Both
  routes reload +`$35` with 60 and place the integer Y 28 pixels
  above the camera.
- Twenty-one edge controls per role at index 110 confirm inclusive
  (28,228) for the stationary parent and (22,24) for the falling
  body with an 8×8 pellet. At t32 in the pre-cleared trial the
  fall changes the fraction from 64 to 192 during that same scan.

## Hangerter sequence

Task 6 writes 47 to `$7F:8349` and leaves `$7F:8302` alone.
With no prior task or after 0, 2, 5 and 11 the latter byte holds
0, 41, 45, 43 and 43. All five center trials give the same result.
`$05:C65B` uses `TSB $11` with the saved flags at +`$10`. Neither
the general recovery path at `$02:DEA3` nor its wrapped lookup at
`$02:DEC7` executes in these trials.

The ordinary actor creates a suspended vehicle at (3744,1908).
`$05:C62D` points to `$CC8C`. A pellet present on t1 waits because
the old submission is zero. The scan reads three damage on t2.
`$05:C667` clears mask `$0E` from the flags, taking `$2F` to `$21`.
A replacement at t3 sees the flags restored to `$2F`, takes the last
two HP and selects pending phase 4. Submission and animation both
stop there. Only the next visit writes 4 to `$0CCB` and clears the
slot. The 11 positions measure a ±28 by ±13 inclusive boundary
relative to the shifted center. See the
[controller comparison](../native-hangerter-contact/README.md).

## Data and reproduction

In [observed.json](observed.json), `transitions` lists selected
visits with phase, action, role, raw HP, child signal, stage bits,
integer Y, fraction, unsigned velocity word and wait. `requests`
counts calls by visit. `markers` records task, index, input bits,
allocation, role, pointer, Y, wait, resulting bits and child count.
`edges` gives dx, dy and remaining HP. `hangerter` gives visit, HP,
phase, release byte, allocation, damage read, submission call,
animation call and flags. Timing uses actor visits throughout.

The stage export includes both IDs. Among the X3 enemy definitions
in `3f93d11e` only `Hangerter.json` covers one of these two IDs.
This check leaves other dispatch paths and a full-room comparison open.
X1 and X2 have separate actor tables. No equivalent behavior in those
games is inferred here.

With `XSHARP_TEST_ROM_X3` set to the pinned private USA image run
`python tools/parity/native_column_contacts.py`. Add `--write` to
regenerate the report and `python tools/parity/test_x3_column_contacts.py`
to check the transitions and the four measured ranges.
"""


def documents(data):
    validate(data)
    return {"README.md": describe(data), "observed.json": json.dumps(data, indent=2)+"\n"}


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--write", action="store_true")
    args = parser.parse_args()
    asm.verify(documents(collect(asm.load_game("X3"))), DEST, args.write)
    print("Checked X3 stage 01, the three column falls and the Hangerter release")


if __name__ == "__main__":
    main()
