"""B209/B210. Project each horizontal Wire Sponge hook and link through retirement.

The stage and rematch rooms use the normal X2 scheduler with controlled player
positions and roll. The optional private run retains only a numerical ledger.
"""
import argparse
import csv
from dataclasses import replace
from hashlib import sha256
from io import StringIO
from struct import unpack
from types import SimpleNamespace

import annotated_routines as asm
from linux_movie_audit import require
import native_obj_order as obj
import native_object_programs as programs
from native_sprite_assemblies import parts, pointer
from native_x2_moth_parts import Allocation, game
from native_x3_object_pixels import opaque_points
from test_x2_bank03_wire import BODY, HOOK, LINK, COUNT, SIGNAL
from test_x2_bank03_wire_order import _room, scheduled_visit
from test_x2_slidame_contact import fork, Watch

DEST = asm.ROOT / "docs/parity/cloud-reviews/b209-b210-sponge-cable"
TRACES = asm.ROOT / "docs/parity/native-wire-handoff"
HOST = "79557df3ad0057453b814c19d0a5fc44f185ef4f"
LINKS = tuple(LINK+32*i for i in range(10))
ROOMS = ((2, 107, 6144, 0, 270, 21), (12, 19, 768, 1024, 262, 18))
FIELDS = ("stage", "right", "n", "pose", "signal", "extension", "tipX", "mainLive",
          *(f"x{i}" for i in range(10)), "liveLinks", "visibleLinks", "cells", "tipDots", "linkDots",
          "underTip", "underBody", "holesUpper", "holesLower", "ahead", "delayedHoles",
          "managedHoles", "managedAhead", "managedChanges")


def archive():
    tables = []
    for file, digest in (
        ("scheduled.csv", "cc967115949fd78f4b2f380799711f8d3cfbe79e07d6b62c2b0222273833828f"),
        ("managed.csv", "0ee371e03c58c82c4cb15d2e54d1f9b835143b57698a81015863f759d664ed47"),
    ):
        source = (TRACES / file).read_text(encoding="utf-8")
        require(sha256(source.encode()).hexdigest() == digest, "Archive changed, recheck the comparison")
        rows = list(csv.reader(source.splitlines()))
        values = rows[1:] if file == "scheduled.csv" else [r[1:] for r in rows if r[0] == "wire-scheduled"]
        require([int(r[0]) for r in values] == list(range(43)), "Missing scheduled guard visit")
        tables.append([list(map(int, r[1:])) for r in values])
    return tables


def resources(image):
    data = programs.catalogue("X2", image)
    staging = bytearray(9248)
    for key, start, size in ((0x46, 0, 1632), (0x45, 1632, 7616)):
        worker, _ = programs.streams.probe("X2", image, key, base=start)
        require(worker.x == start+size, "Unexpected sponge output size")
        staging[start:start+size] = bytes(worker.byte(0x7F0000+i) for i in range(start, start+size))
    pages = []
    for stage, selector, table in ((2, 7, "2A:B6FC"), (12, 3, "2A:BEEC")):
        require(data["stages"][stage]["selectors"][selector] == table, "Wrong boss load list")
        task, batches = programs.probe_set("X2", image, data, stage, selector)
        binding = {a: task.byte(a) for a in (0x7F8245, 0x7F8246, 0x7F8345, 0x7F8346)}
        require(list(binding.values()) == [0, 72, 41, 40], "Expected body on OBJ page two")
        vram, valid = bytearray(65536), bytearray(65536)
        for _, batch in batches:
            for row in batch:
                mode, target, size, offset, bank = unpack("<BHHHB", row)
                addr = 2*target
                require((mode, bank) == (128, 127) and addr+size <= 65536 and offset+size <= len(staging)
                        and not any(valid[addr:addr+size]), "Unexpected scatter")
                vram[addr:addr+size] = staging[offset:offset+size]
                valid[addr:addr+size] = bytes([1])*size
        require(sum(valid) == 9248 and all(valid[0xE000:0xFDC0]), "Missing tiles")
        pages.append((binding, vram, valid))
    require(pages[0] == pages[1], "Different stage and rematch graphics")
    for pose, addr in ((5, 0x0F9F71), (9, 0x0FA10D), (10, 0x0FA15E), (11, 0x0FA1B3), (46, 0x0FAFF6), (62, 0x0FB60E)):
        require(pointer(image, 0x0D8000+3*62) == 0x0D94EE and
                pointer(image, 0x0D94EE+3*pose) == addr, "Sprite table moved")
    return pages[0]


def packed(p, ready, camera, right):
    q = fork(ready)
    q._ram = p._ram.copy()
    slots = []
    q.trace = Watch(lambda pc: slots.append(q.x) if pc == 0xD42A else None)
    q.run(0xD25A, stop={0xD29D}, limit=20000)
    require(q.pc == 0xD29D and len(slots) == q.byte(0x6620) and q.byte(0x6626) == 24 and
            (q.word(0x6621), q.word(0x6623)) == camera, "Different display header")
    body, head, links = None, None, []
    actors = []
    for i, d in enumerate(slots):
        a = obj.Submission(d, q.byte(d+18), q.word(d+5), q.word(d+8), q.byte(d+17),
                           q.byte(d+22), q.byte(d+23) & 127, q.byte(d+24))
        addr = 0x6220+16*i
        require((a.group, a.bias, a.attr, a.queue) == (62, 0, 0x29+64*right,
                                                        0 if d == HOOK else 4 if d == BODY else 8),
                "Wrong queue or facing")
        require((q.word(addr), q.word(addr+2), q.byte(addr+4), q.byte(addr+5), q.byte(addr+6),
                 q.word(addr+7) | q.byte(addr+9) << 16) ==
                (a.x, a.y, a.attr & 63, a.bias, a.attr & 192, obj.address("X2", p.image, a)),
                "Different CX4 record")
        if d == BODY:
            body = a
        elif d == HOOK:
            head = a
        else:
            require(d in LINKS and a.pose == 62, "Unexpected actor")
            links.append(a)
        actors.append(a)
    require(body and actors == ([head] if head else [])+[body]+links and
            all(a.owner < b.owner for a, b in zip(links, links[1:])), "Wrong actor order")
    if head:
        require(head.pose == 46 and head.y == body.y-7 and all(a.y == head.y for a in links),
                "Changed vertical attachment")
    projected = obj.project("X2", p.image, actors, camera, 24)
    n = sum(len(list(parts("X2", p.image, obj.address("X2", p.image, a)))) for a in actors)
    device = Allocation(p.image, None)
    detail = device.measure(q, SimpleNamespace(count=len(slots), parts=n), slots)
    actual = obj.unpack(bytes(device.data[:544]))
    require(sum(k for _, _, k in detail) == len(projected) == n and
            all(a.entry == actual[a.entry.slot] for a in projected), "Different physical entries")
    return body, head, links, projected


def measure(dots, head, camera, right):
    """Measure visible columns on the two central scanlines. Normalize toward the hand."""
    tip = [set(), set()]
    rope = [set(), set()]
    hand = [set(), set()]
    visible = tip_dots = link_dots = under_tip = under_body = 0
    colors = {}
    for (x, y), hits in dots.items():
        part, index = hits[0]
        colors[x, y] = index
        d = part.owner
        if d == HOOK:
            tip_dots += 1
        if d in LINKS:
            visible |= 1 << LINKS.index(d)
            link_dots += 1
        elif any(other.owner in LINKS for other, _ in hits):
            under_tip += int(d == HOOK)
            under_body += int(d == BODY)
        if not head:
            continue
        row = y+camera[1]-head.y+1
        if row in (0, 1):
            u = head.x-camera[0]-1-x if right else x+camera[0]-head.x
            (tip if d == HOOK else hand if d == BODY else rope)[row].add(u)
    holes, ahead = [0, 0], 0
    if head:
        for i in range(2):
            require(tip[i] and hand[i] and max(tip[i]) == 7, "Missing tip or hand")
            holes[i] = sum(u not in rope[i] for u in range(8, min(hand[i])))
        require(min(tip[1]) == -8, "Wrong outer edge of tip")
        if rope[1]:
            ahead = max(0, min(tip[1])-min(rope[1]))
    return [visible, tip_dots, link_dots, under_tip, under_body, *holes, ahead], colors


def trial(prefix, ready, room, right, art, traces):
    stage, _, left, top, release, turn = room
    p = fork(prefix)
    camera = left, top
    x = p.word(BODY+5)
    if right:
        x = 2*left+256-x
        p.put(BODY+5, x, 2)
    p.put(0x09DD, x+(58 if right else -58), 2)
    p.put(0x09D6, 11, 2)
    previous = []
    for tick in range(1, 144+2*turn+2):
        trace = scheduled_visit(p, release+tick)
        n = tick-144
        if n < 0:
            continue
        require(0x03EE3D not in trace and 0x03EE4F not in trace, "Unexpected ordinal wait")
        if n == turn:
            require(0x03D7FD in trace and (0x03D7F5 in trace) == (stage == 12) and
                    trace.count(0x03EE30) == 10, "Different reversal")
        if n == turn+1:
            require(trace.count(0x03EE60) == trace.count(0x03EE7A) == 10, "First return changed")
        if n == 2*turn-1:
            require(trace.index(0x03D85A) < trace.index(0x04A258) < trace.index(0x03EE7E)
                    < trace.index(0x03EDB2), "Last link submission order")
        if n == 2*turn:
            require(trace.index(0x03D864) < trace.index(0x03D70E) < trace.index(0x03D869),
                    "Last hook submission order")
        body, head, links, projected = packed(p, ready, camera, right)
        require(body.x == x and body.y-top == (166 if stage == 2 else 150), "Moved body")
        positions = {a.owner: a.x-left for a in links}
        live = sum(1 << i for i, d in enumerate(LINKS) if p.byte(d))
        signal, extension = p.byte(SIGNAL), p.byte(COUNT)
        if stage == 2 and not right and n <= 42:
            current = [p.word(d+5)-left if p.byte(d) else -1 for d in (HOOK, *LINKS)]
            require([current[0], extension, signal, *current[1:]] == traces[0][n], "Left trace changed")
        scores, colors = measure(opaque_points(projected, *art), head, camera, right)
        visible, tip, cable, under_tip, under_body, upper, lower, ahead = scores

        def control(replaced):
            result = obj.project("X2", p.image, [head, body, *replaced], camera, 24)
            return measure(opaque_points(result, *art), head, camera, right)

        delayed = holes = over = changes = -1
        if 2 <= n <= turn:
            tests, _ = control(previous)
            delayed = tests[-2]
        previous = links
        if stage == 2 and not right and 1 <= n <= 40:
            hx, count, flag, *fixed = traces[1][n]
            require((hx, count, flag) == (head.x-left, extension, signal), "Changed managed hook")
            alternate = [replace(links[0], owner=d, x=value+left)
                         for d, value in zip(LINKS, fixed, strict=True) if value >= 0]
            tests, adjusted = control(alternate)
            holes, over = tests[-2:]
            if n == 23:
                require([x for x in range(63, 181) if (x, 159) not in adjusted] == list(range(162, 168)),
                        "First managed gap moved")
            if n == 24:
                require(min(x for x, y in adjusted if y == 159) == 49, "First overshoot moved")
            changes = sum(colors.get(pt) != adjusted.get(pt) for pt in colors.keys() | adjusted.keys())
        values = [stage, right, n, body.pose, signal, extension, head.x-left if head else -1,
                  int(bool(p.byte(HOOK))), *(positions.get(d, -1) for d in LINKS), live, visible,
                  len(projected), tip, cable, under_tip, under_body, upper, lower, ahead, delayed, holes,
                  over, changes]
        yield dict(zip(FIELDS, values, strict=True))


def study(image):
    for pc, m, x, text, _ in INSTRUCTIONS:
        op = asm.decode(image, pc, m, x)
        require(f"{op.mnemonic} {op.operand}".strip() == text, f"Changed code at {asm.label(pc)}")
    ready, traces = game.cx.Ready(image), archive()
    binding, *art = resources(image)
    rows = []
    for room in ROOMS:
        stage, index, left, top, release, _ = room
        p = _room(image, stage, index, left, top)
        for addr, value in binding.items():
            p.put(addr, value)
        for t in range(release+1):
            if t == 1:
                p.put(0x40, 0)
            scheduled_visit(p, t)
        for right in range(2):
            rows.extend(trial(p, ready, room, right, art, traces))
    return rows


def ledger(rows):
    out = StringIO()
    writer = csv.DictWriter(out, fieldnames=FIELDS, lineterminator="\n")
    writer.writeheader()
    writer.writerows(rows)
    return out.getvalue()


def read():
    records = csv.DictReader(DEST.with_suffix(".csv").read_text(encoding="utf-8").splitlines())
    require(tuple(records.fieldnames) == FIELDS, "Changed cable columns")
    return [{k: int(v) for k, v in row.items()} for row in records]


INSTRUCTIONS = (
    (0x03D7EB, 8, 8, "DEC $3C", "Count down 20 tests after launch"),
    (0x03D7ED, 8, 8, "BEQ $03:D7FD", "Zero reverses before the map probe"),
    (0x03D7F5, 8, 8, "JSL $08CB5C", "Probe 16 pixels ahead in this cast"),
    (0x03D803, 8, 8, "STA $7FCD91", "Signal 1, reverse velocity and hold position"),
    (0x03EE30, 8, 8, "STA $01", "Link phase 6, table word at $03:EDC0"),
    (0x03EE70, 16, 16, "CMP #$0012", "Absolute distance to body before this step"),
    (0x03EE75, 8, 8, "BMI $03:EE83", "N set retires below 18 in these rooms"),
    (0x03EE7A, 8, 8, "JSL $00D9E3", "Move 7 pixels toward the body"),
    (0x03EE7E, 8, 8, "JSL $00D859", "Queue the moved link"),
    (0x03EDB2, 8, 8, "JSR $EE83", "Owner left action 6, clear after dispatch"),
    (0x03D84F, 16, 16, "CMP #$0022", "Test head distance against 34 before motion"),
    (0x03D85A, 8, 8, "STA $7FCD91", "Signal 2 when close enough"),
    (0x03D864, 8, 8, "JSL $00D859", "Queue the head even on completion"),
    (0x03D70E, 8, 8, "JMP $D869", "Owner left action 6, release after queueing"),
    (0x00D42A, 8, 16, "LDA #$00", "X identifies the saved actor address"),
)


def verify(rows):
    expected = [(stage, right, n) for stage, *_, turn in ROOMS for right in (0, 1)
                for n in range(2*turn+2)]
    require([(r["stage"], r["right"], r["n"]) for r in rows] == expected, "Missing cable visit")
    for stage, *_, turn in ROOMS:
        pair = [[r for r in rows if r["stage"] == stage and r["right"] == side] for side in (0, 1)]
        for side in pair:
            for r in side:
                n = r["n"]
                require(r["holesLower"] == r["holesUpper"] == r["ahead"] == 0, "Native cable discontinuity")
                require(r["delayedHoles"] == (-1 if not 2 <= n <= turn else 7 if 2 < n < turn else 0),
                        "Different delayed control")
                require((r["tipX"] >= 0) == (1 <= n <= 2*turn) and
                        r["tipDots"] == (122 if 1 <= n <= 2*turn else 0), "Different tip submission")
            last = side[2*turn-1]
            require(last["signal"] == 2 and last["liveLinks"] == last["visibleLinks"] == 0 and
                    last["x9"] >= 0 and last["underBody"] == 54 and side[2*turn]["mainLive"] == 0 and
                    side[2*turn]["x9"] == -1, "Different retirement ordering")
            require(side[1]["visibleLinks"] == 1 and side[1]["linkDots"] == 1 and
                    side[1]["underTip"] == 24 and side[1]["underBody"] == 29, "Different opening overlap")
        for left, right in zip(*pair, strict=True):
            for k in ("tipX", *(f"x{i}" for i in range(10))):
                require(left[k] == right[k] == -1 or min(left[k], right[k]) >= 0 and left[k]+right[k] == 256,
                        "Broken mirror position")
            for k in ("liveLinks", "visibleLinks", "underTip", "underBody", "linkDots", "pose", "cells"):
                require(left[k] == right[k], "Broken mirror coverage")
    controls = [r for r in rows if r["managedHoles"] >= 0]
    require([(r["stage"], r["right"], r["n"]) for r in controls] == [(2, 0, n) for n in range(1, 41)] and
            [r["n"] for r in controls if r["managedHoles"]] == list(range(23, 38)) and
            [r["n"] for r in controls if r["managedAhead"]] == list(range(24, 41)) and
            sum(r["managedChanges"] for r in controls) == 3883, "Managed projection changed")
    require(sum(r["cells"] for r in rows) == 6412 and sum(r["linkDots"] for r in rows) == 33348,
            "Different OAM totals")


def render(rows):
    verify(rows)
    windows = []
    for i in range(10):
        line = [str(i), f"${LINKS[i]:04X}"]
        for stage, *_ in ROOMS:
            room = [r for r in rows if r["stage"] == stage and not r["right"]]
            shown = [r["n"] for r in room if r["visibleLinks"] & (1 << i)]
            live = max(r["n"] for r in room if r["liveLinks"] & (1 << i))
            packed_at = max(r["n"] for r in room if r[f"x{i}"] >= 0)
            line.extend([f"{min(shown)}–{max(shown)}" if shown else "none", f"{live} / {packed_at}"])
        windows.append("| "+" | ".join(line)+" |")
    sample = []
    for r in rows:
        if r["managedHoles"] < 0 or r["n"] not in (1, 2, 3, 20, 21, 22, 23, 24, 28, 32, 37, 38, 40):
            continue
        values = [r[k] for k in ("n", "tipX", "x9", "linkDots", "managedHoles", "managedAhead", "managedChanges")]
        sample.append("| "+" | ".join(map(str, values))+" |")
    code = [f"{asm.offset(pc):06X}  {asm.label(pc)}  {m:2d} {x:2d}  {op:<15}  {note}"
            for pc, m, x, op, note in INSTRUCTIONS]
    base = f"https://github.com/sharivan/XSharp/blob/{HOST}/XSharp.Bosses.X2"
    host = base+"/Controllers/WireSpongeHook.cs"
    return f"""# X2 B209 and B210 | Wire Sponge's horizontal guard cast

**The two center rows stay connected in all 156 native submissions with a tip.** Both
directions pass in the stage and rematch rooms. A different result appears when the
[recorded managed link positions](../native-wire-handoff/managed.csv) replace the native
ones during return. The first gap opens on visit 23. On 24, cable pixels extend past
the metal tip. During extension, the paired controller positions agree.

This [per-visit ledger](b209-b210-sponge-cable.csv) adds OAM packing and visible edges to
the [controller comparison](../native-wire-handoff/README.md). Visits start with cast marker
n=0. The stage is $02, the rematch is $0C. Results apply to X2 USA SHA-1
`{asm.REVISIONS['X2']}`, with fixed room cameras, controlled player placement and roll.

## B209 · Outgoing edge

In the left stage cast at n=3, tip X is 160 and link 9 is at 175. On the lower center
row, the tip ends at 167 and link 9 starts at 168. At n=20, tip X is 41 and link 9
is at 56. The same boundary is 48 / 49. The 15-pixel center separation leaves no
blank column. The right cast mirrors the coordinates around X=128. At n=1 all ten
links coincide and the body and tip hide 29 and 24 distinct link coordinates.
The remaining single link dot belongs to link 0.

A timing control holds **only the links** at the previous visit while the tip and body
advance. A seven-column hole opens at n=3–20 in the stage and n=3–17 in the rematch,
in both directions. At n=3 on the left the delayed first cable pixel is 175.
These 66 positive controls show what to check in the client's update and presentation
order. They do not establish that the client actually delays links. Check pose 46
and pose 62 with the same source visit before adjusting atlas origins.

## B210 · Return and stale links

Use the [projectile-first comparison](../native-wire-handoff/scheduled.csv).
The stage hook turns on n=21 with the timer at zero. The rematch hook probes terrain
and turns on n=18. The turn visit reverses velocity without motion. All ten slots
advance seven pixels on the **next** visit, including links waiting at the hand.
Link 1 in the rematch overlaps an earlier slot until release and never wins a dot.

The table uses one left stage cast. Native dots count visible cable coordinates across
all rows. The last three columns are an experiment with the archived C# link X values
and retirements, using the same native tip, body, masks and OBJ order. Holes count blank
columns between tip and body on the lower center row. Ahead measures the distance past
the tip's outer edge to the farthest visible link pixel on that row. Changes count
screen coordinates with a different winning CGRAM index or opacity across all rows.

| n | Tip X | Link 9 X | Native dots | C# holes | C# ahead | Changes |
| ---: | ---: | ---: | ---: | ---: | ---: | ---: |
{chr(10).join(sample)}

The substitution changes 3,883 coordinates across n=22–40. It opens 256 blank columns
summed over n=23–37 and produces overshoot on n=24–40, peaking at 103 pixels.
At n=23 the first blank run is X=162–167 inclusive. At n=24 the tip starts at X=54
and a stale link still reaches X=49. The full native projection has zero overshoot.

## Submission, visibility and retirement

The intervals below cover visits with at least one winning dot for each link. Live means
the final nonzero activation byte after the three scans. Packed means the final submission
consumed by the CX4. Both directions have identical intervals, overlap counts and slot masks.

| Index | WRAM | Stage visible | Last live / packed | Rematch visible | Last live / packed |
| ---: | --- | --- | --- | --- | --- |
{chr(10).join(windows)}

In the stage, link 9 last wins a dot at n=39. The body hides all 54 of its coordinates
at n=40 and 41. On 41 the link queued its moved position before the post-dispatch
owner test cleared the slot. On 42 the hook does the same and its 122 opaque points
still win. On 43 no horizontal hook is packed. The main slot is occupied again.
Rematch visits 33–37 follow the same sequence. Counting active WRAM records alone
loses the final submissions. Keeping an old link image on screen after its last
winning visit also disagrees with the original.

## Instructions and data

The scheduler visits the main projectile, owner and small objects in that order.
The [hook](../native-code/x2/x2-pool-fa37-10.md) uses D=$1318, owner pointer +$38,
timer +$3C and horizontal velocity +$1A. The [link](../native-code/x2/x2-pool-f653-1f.md)
uses D=$1818+32i, owner +$02, index +$0C and velocity +$1A. Owner D=$0D18 has action
+$02. The shared extension is $7F:CD90 and signal is $7F:CD91. DBR is $06 in the
actor passes. M and X give widths before the instruction. File offsets are hexadecimal
in the headerless revision.

```asm
File    Bus       M  X  Instruction      Meaning
{chr(10).join(code)}
```

The [four-word link dispatch](../native-code/x2/x2-shared-03ee4f.md) routes phase 6
straight to $03:EE60. Neither $03:EE3D nor $03:EE4F runs here. At n=41 in the stage
the observed order is $03:D85A, $04:A258, $03:EE7E, $03:EDB2. At n=42 it is
$03:D864, $03:D70E, $03:D869. Use the same order six visits earlier in the rematch.

## Renderer and reproduction

The [room fixture](../../../tools/parity/test_x2_bank03_wire_order.py) starts at stage
event 107 or rematch event 19. It supplies the first loader completion, holds the camera
at (6144,0) or (768,1024), and intercepts sound requests. At owner release, the player
stands 58 pixels toward the throw in X and the selection roll is 11. Left casts use
original body locations (208,166) and (192,150) on screen. Right controls move only
the body's X to 48 or 64 before placing the player. The native terrain remains intact.

The resource lists at $2A:B6FC and $2A:BEEC agree. The worker decodes resources $46
and $45, scattering 1,632 and 7,616 bytes. Group $3E resolves through $0D:94EE.
Body poses 10/11 point to $0F:A15E / $0F:A1B3. The tip at $0F:AFF6 uses four components
and each link at $0F:B60E uses two. The [packer](../native-code/x2/x2-service-00d25a.md)
reserves 24 slots. On the first full visit queue 0 places the tip in slots 24–27,
queue 4 places the body in 28–48 and queue 8 places the links in 49–68. A smaller
physical OAM slot wins opaque OBJ overlap with priority rotation off. The real CX4
routine and the projection agree on all 6,412 accepted entries in 164 commands.
The two rows tested are tip Y−1 and tip Y. Outer texture rows can have transparent
pixels. A scanline limit violation among the included actors fails the run.

At [XSharp {HOST[:10]}]({host}#L541-L581), `Reverse` selects `Anchored`, which waits
for an ordinal before switching to `Returning`. The recorded controller inputs predate
the added displacement helper. The guard branch agrees with that source and no weapon
displacement is applied in this control. Check immediate retraction and the
[owner gate]({host}#L440-L461) separately from the [presentation path]({base}/WireSpongeShot.cs#L167-L193).
The [atlas]({base}/WireSpongeAtlas.cs#L78-L95) gives the horizontal tip a width of 16
and hotspot X=8, the link a width of 15 and hotspot X=7. The managed substitution
tests X positions only. A Windows presentation capture, the exact reported screenshots,
other scene actors, HUD, BG mixing, palette changes and transfer timing remain open.
This probe covers the guard cast. The pull, overhead cast, X1 and X3 are outside it.

```sh
python -B tools/parity/native_x2_sponge_cable.py
python -B tools/parity/test_x2_sponge_cable.py -v
python -B tools/parity/native_x2_sponge_cable.py --rom --write
```

The first command checks the CSV and text offline. The full test and regeneration use
the private `XSHARP_TEST_ROM_X2`. In the CSV, X values are packed screen coordinates,
−1 indicates absence or an inapplicable control. `mainLive` describes occupancy of $1318.
Link masks use bit i for link i. `underTip` and `underBody` count distinct coordinates with
at least one covered link. `delayedHoles` and the managed fields are projections.
No sprites, images, ROM bytes, movies or states are exported.
"""


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--rom", action="store_true", help="Run the four detailed guard casts")
    parser.add_argument("--write", action="store_true", help="Regenerate the report")
    args = parser.parse_args()
    rows = study(asm.load_game("X2")) if args.rom else read()
    text = render(rows)
    report = DEST.with_suffix(".md")
    if args.write:
        if args.rom:
            DEST.with_suffix(".csv").write_text(ledger(rows), encoding="utf-8")
        report.write_text(text, encoding="utf-8")
    else:
        require(rows == read(), "Different cable ledger")
        require(report.read_text(encoding="utf-8") == text, "Stale cable report")
    print("B209/B210 X2 | 164 commands | 156 tips | 312 continuous center rows")


if __name__ == "__main__":
    main()
