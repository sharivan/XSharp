"""B60. Compare motion, physical OBJ slot order and visible Beetron debris.

All trials run from the private X2 USA revision, with controlled contacts and
camera coordinates. Only numerical results are saved.
"""
import argparse
from collections import Counter
from hashlib import sha256
import json
from struct import unpack
from types import SimpleNamespace

import annotated_routines as asm
from linux_movie_audit import require
from native_defeat_ink import common_page
import native_obj_order as obj
import native_object_programs as programs
from native_sprite_assemblies import parts
from native_x2_moth_parts import Allocation, game
from native_x3_object_pixels import opaque_points
import test_x2_beetron_defeat as bt
from test_x2_beetron_walls import BODY, EFFECTS, WALLS, active, origin, stage, visit, aftermath
from test_x2_slidame_contact import fork, Watch

DEST = asm.ROOT / "docs/parity/cloud-reviews/b60-beetron-pieces"
HOST = "79557df3ad0057453b814c19d0a5fc44f185ef4f"
PIECES = (0xC4, 0xC5, 0xC6, 0xC7, 0xC8, 0xCB, 0xCA)
TRIALS = ("Wall 2", "Wall 45", "Hit 17", "Hit 55", "Hit 56", "Hit 57", "Hit 57 centered")


def binding(image, selector, data):
    current = data["stages"][4]["selectors"][selector]
    rows = next(s for s in data["loadSets"] if s["address"] == current)["records"]
    source = next(row["address"] for row in rows if row["resource"] == "3F")
    require((selector, current, source) in ((0, "2A:B7E0", "2A:B7EC"), (2, "2A:B812", "2A:B81E")),
            "Different resource descriptor")
    task, batches = programs.probe_set("X2", image, data, 4, selector)
    base, bias, attr = task.word(0x7F807E), task.byte(0x7F823F), task.byte(0x7F833F)
    require((selector, base, bias, attr) in ((0, 1632, 32, 0x2B), (2, 1792, 32, 0x2D)), "Different binding")
    worker, _ = programs.streams.probe("X2", image, 0x3F, base=base)
    require(worker.x == base+3584, "Changed Beetron stream")
    vram = bytearray(common_page(image, "X2"))
    valid = bytearray(65536)
    valid[0xD000:0xE000] = bytes([1])*4096
    ranges = []
    for _, batch in batches:
        for row in batch:
            mode, target, size, offset, bank = unpack("<BHHHB", row)
            start, end = target*2, target*2+size
            require((mode, bank) == (128, 127) and end <= 65536, "Different transfer type")
            if base <= offset and offset+size <= base+3584:
                ranges.append((target, size, offset-base))
                vram[start:end] = bytes(worker.byte(0x7F0000+k) for k in range(offset, offset+size))
                valid[start:end] = bytes([1])*size
            else:
                require(end <= 0xE400 or start >= 0xF200, "Transfer overwrites Beetron")
    require(ranges == [(0x7200, 1024, 0), (0x7400, 1024, 1024), (0x7600, 1024, 2048),
                       (0x7800, 512, 3072)], "Different staging ranges")
    palette = 0x400+16*(attr & 14)
    require(bytes(task.byte(palette+k) for k in range(32)) == asm.read(image, 0x05B8C0, 32),
            "Different palette")
    return bias, attr, vram, valid


def metadata(image):
    rows = {}
    for sub in (*PIECES, 0xCC):
        address = 0x06EB38+4*(sub & 127)
        key, group, script, queue = asm.read(image, address, 4)
        pc = 0x2FE905+5*(script-17)
        ticks, flags, pose = asm.read(image, pc, 3)
        actor = obj.Submission(0, queue, 0, 0, 0x6B, group, pose, 32)
        require((key, group, ticks, flags) == (63, 50, 16, 128) and
                script == 17+sub-196 and pose == script+(12 if script >= 22 else 13),
                "Changed fragment animation")
        rows[pose] = [sub, address, script, pc, pose, obj.address("X2", image, actor), queue]
    return rows


def terminal(prefix, fatal):
    """The lethal call is preceded by fifteen ordinary buster contacts."""
    shot = bt.bullet(prefix.image)
    aligned = bt.impact_ready(bt.approach(prefix), fatal-16)
    p = bt.damage(aligned, shot, fatal-15, fatal)
    bt.place_shot(p, shot, 0, 0)
    route, _ = visit(p, fatal)
    require(0x07D1EE in route and (0x07D403 in route) == (fatal == 56)
            and (0x07D47B in route) == (fatal == 57), "Wrong terminal path")
    for tick in range(fatal+1, fatal+181):
        visit(p, tick)
    require(p.byte(BODY+51) == 1, "Expected one remaining step")
    return p


def command(p, ready):
    """Execute the CPU packer in a copy. Test all component commits with the CX4 program."""
    q = fork(ready)
    q._ram = p._ram.copy()
    slots = []
    q.trace = Watch(lambda pc: slots.append(q.x) if pc == 0xD42A else None)
    q.run(0xD25A, stop={0xD29D}, limit=20000)
    require(q.pc == 0xD29D and len(slots) == q.byte(0x6620) and q.byte(0x6626) == 16, "Changed packer")
    actors = []
    for i, d in enumerate(slots):
        a = obj.Submission(d, q.byte(d+18), q.word(d+5), q.word(d+8), q.byte(d+17),
                           q.byte(d+22), q.byte(d+23) & 127, q.byte(d+24))
        b = 0x6220+16*i
        require((q.word(b), q.word(b+2), q.byte(b+4), q.byte(b+5), q.byte(b+6),
                 q.word(b+7) | q.byte(b+9) << 16) ==
                (a.x, a.y, a.attr & 63, a.bias, a.attr & 192, obj.address("X2", p.image, a)),
                "Unexpected packet contents")
        actors.append(a)
    if not actors:
        return [], ()
    projected = obj.project("X2", p.image, actors, (q.word(0x6621), q.word(0x6623)), 16)
    n = sum(len(list(parts("X2", p.image, obj.address("X2", p.image, a)))) for a in actors)
    device = Allocation(p.image, None)
    detail = device.measure(q, SimpleNamespace(count=len(slots), parts=n), slots)
    actual = obj.unpack(bytes(device.data[:544]))
    require(sum(k for _, _, k in detail) == len(projected) and
            all(a.entry == actual[a.entry.slot] for a in projected), "Different CX4 projection")
    return actors, projected


def compare(p, ready, art, rows, age):
    bias, attr, vram, valid = art
    actors, projected = command(p, ready)
    alive = bt.fragments(p)
    expected = []
    for d in alive:
        pose = p.byte(d+23) & 127
        _, _, _, pc, _, _, queue = rows[pose]
        require((p.byte(d+22), p.word(d+20), p.byte(d+18), p.byte(d+24), p.byte(d+17) & 63) ==
                (0x32, pc & 65535, queue, bias, attr), "Unexpected live fragment binding")
        dx, dy = p.word(d+5)-p.word(0x1E5D), p.word(d+8)-p.word(0x1E60)
        if age and (EFFECTS.index(d)+age) & 1 and -32 <= dx < 288 and -16 <= dy < 240:
            expected.append((queue, d))
    submitted = [(a.queue, a.owner) for a in actors if a.owner in alive]
    require(submitted == sorted(expected), "Changed camera gate or slot phase")
    dots = opaque_points(projected, vram, valid)
    count = Counter(actors=len(submitted), cells=sum(a.owner in alive for a in projected),
                    commands=int(bool(actors)))
    seen, sample = set(), None
    for (x, y), hits in dots.items():
        front, color = hits[0]
        if front.owner in alive:
            count["dots"] += 1
            seen.add(front.owner)
        # Compare to an address-only ordering. Keep internal component order intact.
        back, other = min(hits, key=lambda item: (item[0].owner, item[0].entry.slot))
        if back.owner == front.owner or (front.owner not in alive and back.owner not in alive):
            continue
        require(front.entry.slot < back.entry.slot and front.queue < back.queue, "Expected a queue reversal")
        count["swaps"] += 1
        if color == other:
            continue
        count["index"] += 1
        if sample is None:
            sample = [age, x, y, front.owner, front.queue, front.entry.slot, color,
                      back.owner, back.queue, back.entry.slot, other]
    return count, len(seen), sample


def trial(label, p, start, ready, art, rows):
    timeline, visible = [], []
    total = Counter()
    sample = signature = identity = None
    for age in range(130):
        route, _ = visit(p, start+age)
        if age == 0:
            slots = bt.fragments(p)
            emitted = [rows[p.byte(d+23) & 127][0] for d in slots]
            require(emitted in ([], list(PIECES), [*PIECES, *([0xCC]*16)]), "Changed allocation order")
            signature = [list(origin(p)), [p.word(k) for k in (0x1E5D, 0x1E60)], len(slots)]
            identity = sha256(bytes(p.byte(d+k) for d in slots for k in range(32))).hexdigest()
            require((0x07D717 in route) == bool(slots), "Different terminal request")
            if label == "Hit 57 centered":
                p.put(0x1E5D, origin(p)[0]-128, 2)
                p.put(0x1E60, origin(p)[1]-112, 2)
        count, seen, example = compare(p, ready, art, rows, age)
        timeline.append([age, len(bt.fragments(p)), count["actors"], count["cells"], seen,
                         count["dots"], count["swaps"], count["index"]])
        total.update(count)
        sample = sample or example
        if seen:
            visible.append(age)
        if not active(p) and not p.byte(BODY):
            break
    else:
        raise ValueError("Effect pool did not empty")
    return dict(name=label, initial=signature, slotDigest=identity, end=age, totals=dict(sorted(total.items())),
                visible=[len(visible), visible[0] if visible else None, visible[-1] if visible else None],
                opening=timeline[:3], swap=sample, digest=sha256(json.dumps(timeline).encode("ascii")).hexdigest())


def study(image):
    ready, rows = game.cx.Ready(image), metadata(image)
    for pc, m, x, expected, _ in ROUTES:
        item = asm.decode(image, pc, m, x)
        require(f"{item.mnemonic} {item.operand}".strip() == expected, f"Changed code at {asm.label(pc)}")
    data = programs.catalogue("X2", image)
    programs_by_id = {selector: binding(image, selector, data) for selector in (0, 2)}
    require(programs_by_id[0][2:] == programs_by_id[2][2:], "Different tiles between stage routes")
    original = stage(image)
    cases = []
    for label in TRIALS:
        wall = label.startswith("Wall")
        art = programs_by_id[2 if label == "Wall 45" else 0]
        seed = bt.fork(original)
        seed.put(0x7F823F, art[0])
        seed.put(0x7F833F, art[1])
        if wall:
            p = aftermath(seed, WALLS[1] if label == "Wall 45" else WALLS[-1])
            start = 155
        else:
            tick = int(label.split()[1])
            p, start = terminal(seed, tick), tick+181
        cases.append(trial(label, p, start, ready, art, rows))
    words = [int.from_bytes(asm.read(image, 0x05B8C0+2*i, 2), "little") for i in (1, 15)]
    return dict(selectors=list(rows.values()), trials=cases, colors=words)


ROUTES = (
    (0x07D489, 8, 8, "JSR $D717", "Wall burst before the terrain edit"),
    (0x07D5CC, 8, 8, "JSR $D717", "Timed fall with the terminal latch set"),
    (0x01F090, 8, 16, "LDA ($0E),Y", "Descriptor in bank $06 via slot scratch"),
    (0x01F0DF, 16, 16, "TDC", "Start deriving slot parity from D"),
    (0x01F0E8, 8, 16, "STA $0B", "Replace launch selector with $00 or $20"),
    (0x01F10C, 8, 8, "JSL $00D813", "C clear permits motion"),
    (0x01F11B, 8, 8, "JML $00DB5C", "Outside the broad window, release"),
    (0x01F11F, 8, 8, "JSL $00D919", "Integrate each surviving piece"),
    (0x01F123, 8, 8, "JSL $08C673", "Run animation even if this age will be hidden"),
    (0x01F127, 8, 8, "LDA $10", "Age in small slot"),
    (0x01F129, 8, 8, "LSR A", "C holds age parity"),
    (0x01F12A, 8, 8, "LDX $0B", "Z set for even slot, C remains intact"),
    (0x01F12E, 8, 8, "BCS $01:F138", "Odd slot skips odd age"),
    (0x01F132, 8, 8, "BCC $01:F138", "Even slot skips even age"),
    (0x01F134, 8, 8, "JML $00D859", "Check tighter window for submission"),
    (0x01F138, 8, 8, "RTL", "Hidden visit returns to dispatcher"),
)


def verify(data):
    selectors = data["selectors"]
    require([s[0] for s in selectors] == [*PIECES, 0xCC] and
            [s[-1] for s in selectors] == [2, 0, 2, 0, 0, 0, 0, 0], "Changed queue assignment")
    require(data["colors"] == [0x28C5, 0x10A6], "Changed palette")
    trials = data["trials"]
    require(tuple(t["name"] for t in trials) == TRIALS, "Unexpected trial list")
    a, b, early, before, impact, far, centered = trials
    require(a["digest"] == b["digest"] and a["opening"] == b["opening"] == [
        [0, 23, 0, 0, 0, 0, 0, 0], [1, 23, 12, 18, 12, 609, 199, 196], [2, 23, 11, 20, 11, 800, 0, 0]
    ], "Changed opening phase")
    for row, bank in ((a, 0xD0), (b, 0xE0)):
        require(row["swap"] == [1, 120, 98, 0x18D8, 0, 19, bank+1, 0x1818, 2, 33, bank+15],
                "Different winner")
    require([t["initial"][2] for t in trials] == [23, 23, 7, 7, 0, 7, 7] and
            early["visible"] == [55, 1, 57] and before["visible"] == [52, 1, 56] and
            impact["totals"] == dict(actors=0, cells=0, commands=17), "Changed terminal branch")
    require(far["slotDigest"] == centered["slotDigest"] and
            far["initial"] == centered["initial"] == [[581, 2786], [192, 2640], 7] and
            far["end"] == 1 and far["visible"] == [0, None, None] and
            centered["visible"] == [70, 1, 74] and centered["end"] == 82, "Changed camera control")
    require(sum(t["end"]+1 for t in trials) == 417 and sum(t["totals"]["commands"] for t in trials) == 358,
            "Changed packer or CX4 count")
    for t in trials:
        total = t["totals"]
        require(0 <= total.get("index", 0) <= total.get("swaps", 0) and
                bool(total.get("dots")) == bool(t["visible"][0]) and
                t["visible"][0] <= total["commands"] <= t["end"]+1, "Inconsistent visibility")


def render(data):
    verify(data)
    details = []
    for t in data["trials"]:
        event, totals = t["name"], t["totals"]
        xy, cam, count = t["initial"]
        if event.endswith("centered"):
            cam = [xy[0]-128, xy[1]-112]
        show, first, last = t["visible"]
        ages = f"{show} ({first}–{last})" if show else "0"
        details.append(f"| {event} | {xy[0]},{xy[1]} | {cam[0]},{cam[1]} | {count} | {totals['actors']} | "
                       f"{totals['cells']} | {totals.get('dots', 0):,} | {ages} | {t['end']} | "
                       f"{totals.get('swaps', 0)} / {totals.get('index', 0)} |")
    selectors = []
    for sub, record, script, pc, pose, assembly, queue in data["selectors"]:
        selectors.append(f"| ${sub:02X} | {asm.label(record)} / {asm.offset(record):06X} | ${script:02X} | "
                         f"{asm.label(pc)} / {asm.offset(pc):06X} | {pose} | "
                         f"{asm.label(assembly)} / {asm.offset(assembly):06X} | {queue} |")
    code = [f"{asm.offset(pc):06X}  {asm.label(pc)}  {m:2d} {x:2d}  {op:<15}  {comment}"
            for pc, m, x, op, comment in ROUTES]
    site = f"https://github.com/sharivan/XSharp/blob/{HOST}"
    enemy = f"{site}/XSharp.Enemies.X2"
    beetron = f"{enemy}/Enemies/Functional/Beetron"
    return f"""# X2 B60 | Beetron fragment visibility after impact

The two consecutive lethal contacts have different causes for an empty image. Tick 56 cancels the
wall edit and suppresses the terminal burst. Tick 57 executes the edit first, then issues seven
more pieces at the end of the fall. All seven can miss the screen. Changing only the camera after
they initialize gives **70 visits with visible pieces**. At a wall, queue choice alone changes the
winning OBJ color index at 413 screen points across the burst.

USA X2 SHA-1 `{asm.REVISIONS['X2']}`. These are controlled CPU and CX4 executions with a
reconstructed 256 × 224 OBJ plane. The earlier [wall](../native-code/x2/x2-shared-07d47b.md)
and [fatal contact](../native-code/x2/x2-shared-07d558.md) studies establish the mechanics.
This test follows every terminal fragment from allocation through packing, clipping and overlap.

## Counts after the terminal request

Age 0 is the initialization pass. The first empty age includes all remaining small effects.
Each actor is one submitted fragment on one visit. Cells count its accepted OAM components.
Dots count coordinates whose first opaque OBJ belongs to a fragment, once per visit. Visible
counts visits with at least one such dot, with first and last ages in parentheses. Gaps are possible.
The last column compares native order with sorting the same projected objects by increasing WRAM
address. It counts owner changes involving a fragment, then changes that also select another
CGRAM index. The comparison retains internal component order.

| Trial | Origin | Camera | Born | Actors | Cells | Dots | Visible | Empty age | Owner / index |
| --- | --- | --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
{chr(10).join(details)}

- Walls use stage 04 events 2 and 45 and the strips at (384,2704) and (1776,1520).
  The [wall fixture](../../../tools/parity/test_x2_beetron_walls.py) admits the actor and both links,
  places the body at impact, runs $07:D403 and starts the edit at the same controlled tick 155.
  Both allocate seven body pieces followed by sixteen $CC pieces. Age 0 submits none of them.
  Age 1 submits 12 (18 cells, 609 dots), age 2 submits 11 (20 cells, 800 dots).
- The [damage fixture](../../../tools/parity/test_x2_beetron_defeat.py) reapplies a published
  buster record 16 times, controlling the final hit tick. The next visit initializes the fall.
  Its 180th step is age 0 here, at hit + 181. Totals exclude the earlier wall burst on tick 57.
  Tick 56 still has 17 nonempty effect commands after descent despite zero terminal fragments.
- Both tick 57 runs give the same digest for seven 32-byte slots before the camera change.
  Relative X is 389. Even the leftmost piece at −18 fails the broad test at age 1.
  Moving the camera to (453,2674) immediately after initialization preserves the allocations
  and exposes the first four submissions (10 cells, 442 dots). This is a sensitivity control.
  The actual camera path and firing cadence in a casual playthrough remain open.

## Which color wins

At age 1, OAM coordinate (120,98) on event 2 has **slot 19** from $18D8 ($CA, queue 0)
in front of slot 33 from $1818 ($C4, queue 2). With priority rotation disabled the smaller
physical OAM index wins between opaque OBJs. The result is CGRAM $D1 instead of $DF,
BGR555 ${data['colors'][0]:04X} versus ${data['colors'][1]:04X} in the initial palette.
Event 45 has the same geometry with $E1 and $EF under the alternate binding.
The first visible visit already accounts for 199 owner changes and 196 index changes per wall.
An index difference is not necessarily a color difference at every coordinate.

The CPU runs $00:D25A to $00:D29D in a copy after each enemy and small-slot pass.
The probe records $00:D42A and checks every packed $6220 + 16i entry, including its assembly
pointer. All 417 visits are counted, including 358 nonempty commands. Each nonempty command
runs the CX4 object program. Accepted components and their physical slots match the projection
after a 16-slot reservation. Per-row checks reject more than 32 OBJs or 34 tile columns from
the included actors. Each opaque point comes from the selected 4bpp tile, with flips and clipping.

## Selector path and state

Small ID $2B uses $06:EB38 + 4 × (launch selector & $7F). Its descriptor supplies resource $3F,
group $32, animation and queue. Here +$11 holds attributes, +$12 the queue, +$14 the animation
PC, +$16 the group, +$17 the image with a flag in bit 7, and +$18 the tile bias. The script
begins with duration 16 and flag $80. All rows below were seen on live slots of the controlled
passes. $C9 is absent and $CB precedes $CA. SNES bus addresses and headerless file offsets
are hexadecimal. Image and queue are decimal.

| Launch | Descriptor bus / file | Script | Start bus / file | Image | Assembly bus / file | Queue |
| --- | --- | --- | --- | ---: | --- | ---: |
{chr(10).join(selectors)}

Stage 04 entry $2A:B2DC points to $2A:B366. The controlled selectors 0 and 2 choose lists
$2A:B7E0 and $2A:B812. Their $3F records at $2A:B7EC and $2A:B81E select the same 3,584 bytes
and destination words $7200, $7400, $7600 and $7800 (1,024 / 1,024 / 1,024 / 512 bytes).
The stage loader supplies bias $20 and attributes $2B or $2D, with the same palette from
$05:B8C0 (file $02B8C0) in OBJ 5 or 6. Common effect tiles use the shared page. Each binding
is injected at $7F:823F and $7F:833F. Which list is resident at each wall during a full run
requires a separate room capture.

D is $0D18 for the body and $1818 + 32i for a small slot. DBR is $06. Decimal mode is clear.
Widths precede each selected instruction. The release gate uses camera-relative X in [−64,320)
and Y in [−64,288) before flight. The draw gate uses X in [−32,288) and Y in [−16,240)
after motion. A piece can survive offscreen, advance its animation and alternate submissions.

```asm
File    Bus       M  X  Instruction      Effect
{chr(10).join(code)}
```

## Engine handoff

At [XSharp {HOST[:10]}]({site}/XSharp.Enemies.X2/X2EnemyDebris.cs), [body emission]({beetron}.Defeat.cs#L59-L89)
and [wall emission]({beetron}.Wall.cs#L52-L80) agree on the order. The [image table]({enemy}/X2DebrisMotion.cs#L100-L107),
[flight and gates]({enemy}/X2DebrisMotion.cs#L366-L391) and [first hidden pass]({enemy}/X2EnemyDebris.cs#L143-L174)
match these controls. The open point is foreground ordering during scatter.
[Debris]({enemy}/X2EnemyDebris.cs#L38-L62) selects Beetron's sheet and named palette,
with no fragment-specific queue override. [Sprite]({site}/XSharp/Engine/Entities/Sprite.cs#L146-L184)
defaults X2 to no original queue and returns −1 for an unclassified draw group.
Check which fragment wins at (120,98) in the packaged renderer before changing the order.
The WRAM-address comparison is a counterfactual. No Windows render or z-buffer result was measured.

Scope is the included actor list and initial palettes. Other scene actors, HUD contents,
backgrounds, color math, room-wide scanline pressure, DMA timing and the final display remain
unverified. No X1 or X3 timing is inferred from this X2-only actor.

## Reproduction

```sh
python -B tools/parity/native_x2_beetron_pieces.py
python -B tools/parity/test_x2_beetron_pieces.py -v
python -B tools/parity/native_x2_beetron_pieces.py --rom --write
```

The first command checks [numeric results](b60-beetron-pieces.json) and text offline.
Set `XSHARP_TEST_ROM_X2` to the private headerless revision for the full test or regeneration.
`slotDigest` hashes initialized fragment records in ascending slot order. `digest` covers the
JSON array of age, live pieces, submissions, cells, winning pieces, dots, owner changes and
index changes for every visit. Only aggregate numbers and digests are retained.
"""


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--rom", action="store_true", help="Run all seven controlled trials")
    parser.add_argument("--write", action="store_true", help="Regenerate the report")
    args = parser.parse_args()
    receipt, report = DEST.with_suffix(".json"), DEST.with_suffix(".md")
    data = study(asm.load_game("X2")) if args.rom else json.loads(receipt.read_bytes())
    text = render(data)
    if args.write:
        if args.rom:
            receipt.write_text(json.dumps(data, indent=2, sort_keys=True)+"\n", encoding="utf-8")
        report.write_text(text, encoding="utf-8")
    else:
        require(data == json.loads(receipt.read_bytes()), "Different Beetron result")
        require(report.read_text(encoding="utf-8") == text, "Stale Beetron report")
    print("B60 X2 | 7 trials | 417 visits | 358 nonempty CX4 commands")


if __name__ == "__main__":
    main()
