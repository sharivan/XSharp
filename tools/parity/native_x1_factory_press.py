"""B308. Separate the press submission coordinate, OBJ origin, terrain and player carry."""
import argparse
import json

import annotated_routines as asm
from managed_field_symbols import source_bytes
import native_x1_oam_order as oam
from native_x1_factory_chute import (CHILD, P, PRESS as B, REVISION, Factory, address, check, cycle,
                                      fork, position, preload, select, sites)
from native_x1_stage_composition import _camera

DEST = asm.ROOT / "docs/parity/cloud-reviews/b308-factory-press.md"
ROWS = (56, 58, 59, 61)
CONTROL = "XSharp.Enemies.X1/Enemies/Functional/Compressor.cs"
MOTION = "XSharp.Enemies.X1/Enemies/Functional/CompressorMotion.cs"
GEOMETRY = "XSharp.Enemies.X1/Assets/Enemies/Compressor.json"
SHEET = "XSharp/Engine/Graphics/SpriteSheet.cs"
DRAW = "XSharp/Engine/Graphics/Animation.cs"
ENEMY = "XSharp.Enemies.Common/EnemyDefinition.cs"
SPRITE = "XSharp/Engine/Entities/Sprite.cs"
ENTITY = "XSharp/Engine/Entities/Entity.cs"
TEST = "XSharp.Tests/CompressorIntegrationTests.cs"
DRAW_SHIFT = 48


def ready(scene, index):
    p = fork(scene.raw)
    e = scene.rows[index]
    scene.admit(p, index)
    _camera(p, e.x - 128, 256, e.x - 64)
    p.put(P + 8, 386, 2)
    p.put(P + 32, 0xA552, 2)
    p.put(P + 39, 16)
    p.put(0x1F19, 1)
    cycle(p, 0)
    check((position(p, B), p.byte(B + 1), p.word(B + 51), p.word(B + 32), p.byte(B + 22)) ==
          ((e.x, e.y - 17), 2, 246, 0xD156, 0x58), "Initial press")
    return p


def terrain(scene):
    # Ask the original point lookup for the material at each 16-pixel cell.
    p = fork(scene.raw)
    grid = {}
    for y in (256, 400, 432, 480):
        for x in range(4320, 5408, 16):
            select(p, B)
            p.put(B + 5, x, 2)
            p.put(B + 8, y, 2)
            p.put(B + 0x29, 0)
            p.run(0x8490A0)
            grid[x, y] = p.a & 255
    result = {}
    for index in ROWS:
        x = scene.rows[index].x
        mid = x & ~15
        floor, = [y for y in (400, 432) if grid[mid, y] in (0x37, 0x38)]
        check(grid[mid, 480] == 0x33, "Expected hot material")
        spans = []
        for y in (256, floor):
            start = end = mid
            while grid[start - 16, y] == grid[mid, y]:
                start -= 16
            while grid[end + 16, y] == grid[mid, y]:
                end += 16
            spans.append((start, end + 16))
        a, b = spans[0]
        check(grid[mid, 256] == 0 and grid[a - 16, 256] == grid[b, 256] == 0x3B
              and a <= x - 13 and x + 13 <= b, "Unexpected shaft gap")
        result[index] = (*spans, floor, grid[mid, floor])
    return result


def draw(p, *, centered=False):
    """Consume the actual pointer queue. Observe the later Y read, never the artwork."""
    q = fork(p)
    x, y = position(q, B)
    if centered:
        q.put(0x1E50, y - 128, 2)
    left, top = q.word(0x1E4D), q.word(0x1E50)
    reads = []
    original = q.byte

    def watch(a):
        v = original(a)
        if q.trace and q.trace[-1] == 0x80D6D9 and q.x == B:
            reads.append((a & 65535, v, q.m, q.ix))
        return v

    q.byte = watch
    packed = oam.pack(q)
    check(reads == [(B + 8, y & 255, 16, 16), (B + 9, y >> 8, 16, 16)], f"OBJ Y source {reads}")
    check(packed.queues[3] == (B,) and packed.consumed.count(B) == 1 and q.byte(B + 25) == 0,
          "Unexpected queue or signed Y correction")
    parts = packed.parts(B)
    check(parts and not packed.capacity, "Missing press")
    ys = [part.y - (256 if part.y >= 240 else 0) + top - y for part in parts]
    rect = (min(part.x for part in parts) + left - x, min(ys),
            max(part.x + part.size for part in parts) + left - x,
            max(oy + part.size for oy, part in zip(ys, parts)))
    check(rect[3] == 64, "Unexpected lower edge")
    if centered:
        check(not packed.clipped, "Uncropped control lost pieces")
    return len(parts), rect


def edges(p):
    out = []
    for top in (310, 311, 358, 359):
        q = fork(p)
        q.put(0x1E50, top, 2)
        cycle(q, 1)
        check((0x83E200 in q.trace, 0x828387 in q.trace) == (top <= 358, top == 359),
              "Unexpected restoration path")
        out.append((top, q.byte(0xEA), q.byte(B), q.byte(preload.OCCUPANCY + 5 * 56), q.word(B + 8)))
    return out


def rider(src, t, dx=25, dy=19):
    p = fork(src)
    x, y = position(p, B)
    for off, value in ((5, x + dx), (8, y + dy)):
        p.put(P + off, value, 2)
        p.put(P + off + 29, value, 2)
    p.put(P + 44, 0)
    cycle(p, t)
    if 0x83E353 in p.trace:
        check(p.trace.index(0x83E353) < p.trace.index(0x82C70E) < p.trace.index(0x83E357), "Carry order")
    return (p.byte(P + 44), p.word(P + 5) - x - dx, p.word(P + 8) - y - dy,
            p.word(B + 5) - x, p.word(B + 8) - y, p.trace.count(0x82C70E))


def solo(scene, index, strip):
    p = ready(scene, index)
    x = scene.rows[index].x
    transitions, poses, carry = [], {}, {}
    idle = draw(p)
    impact = rise = None
    for t in range(1, 180):
        if t == 1:
            p.put(P + 5, x - 31, 2)
        if t == 2:
            p.put(P + 5, x - 64, 2)
        if index == 56 and t in (22, 40, 43, 44, 87):
            carry[t] = rider(p, t)
        prev = p.byte(B + 1)
        cycle(p, t)
        pos = position(p, B)
        frame = p.byte(B + 23) & 127
        if prev != p.byte(B + 1):
            transitions.append((t, p.byte(B + 1), *pos, p.byte(B + 7)))
        stores = [value for a, value in p.writes if (a & 65535) == B + 8]
        check(stores[-2:] == [(pos[1] + 48) & 255, pos[1] & 255]
              and p.trace.index(0x83E1E3) < p.trace.index(0x83E1E7)
              < p.trace.index(0x83E1EB) < p.trace.index(0x83E200), "Shift and restore")
        if frame not in poses:
            poses[frame] = draw(p, centered=True)
        if 0x83E37B in p.trace:
            check(impact is None and 0x83E38D not in p.trace and p.byte(B + 53) == 44
                  and p.byte(B + 46) == strip[-1], "Solo impact")
            impact = t, pos[1], draw(p)
        if impact and rise is None and pos[1] < impact[1]:
            rise = t
        if p.byte(B + 1) == 2:
            break
    check([row[1] for row in transitions] == [4, 6, 8, 2] and impact and rise == impact[0] + 44,
          "Wrong cycle")
    check(impact[1] + 65 == strip[2] and len(poses) == 5, "Wrong terrain or pose")
    return dict(transitions=transitions, idle=idle, impact=impact, rise=rise, poses=poses, carry=carry)


def paired(scene, emitter, t):
    """Change only the child's eligibility field. Keep the same moving plate and upper rider."""
    p = scene.prepare(emitter, 0)
    for tick in range(1, t):
        cycle(p, tick)
    x, y = position(p, B)
    check((p.byte(B + 1), p.byte(CHILD + 48), p.byte(CHILD + 57)) == (6, 0, 1), "Pre-impact")
    results = []
    for gate in (0, 1):
        q = fork(p)
        q.put(CHILD + 48, gate)
        q.put(P + 5, x + (-25 if emitter == 60 else 25), 2)
        q.put(P + 8, y + 19, 2)
        cycle(q, t)
        check(q.byte(P + 44) == 4 and q.trace.count(0x82C70E) == 1 and q.byte(B + 1) == 8
              and (0x83E38D in q.trace) == (gate == 0), "Paired rider or support gate")
        check(q.trace.index(0x83E353) < q.trace.index(0x83E357) < q.trace.index(0x83E37B),
              "Postpass before overlap")
        end = q.word(B + 8)
        bottom = end + draw(q)[1][3]
        results.append((q.word(P + 8) - y - 19, end, bottom))
    check(results[0][0] == results[1][0] and results[1][1] - results[0][1] == 6, "Impact difference")
    return emitter, t, y, *results


def describe(scene):
    strips = terrain(scene)
    runs = {i: solo(scene, i, strips[i]) for i in ROWS}
    p = ready(scene, 56)
    contacts = {(x, y): rider(p, 1, x, y) for x, y in (
        (25, 18), (25, 19), (25, 25), (25, 26), (36, 19), (37, 19), (19, 19), (20, 19),
        (0, -87), (0, -80), (25, 79))}
    pairs = [paired(scene, i, t) for i, t in ((55, 235), (57, 198), (60, 188))]
    return strips, runs, contacts, edges(p), pairs


def check_host(scene, result):
    scene.check_host()
    geometry = json.loads(source_bytes(GEOMETRY, revision=REVISION))
    check(geometry["RomSha1"].lower() == asm.REVISIONS["X1"] and geometry["EventId"] == 57, "Wrong art")
    host = {}
    for i, frame in enumerate(geometry["Frames"]):
        x, y = frame["OriginX"], frame["OriginY"]
        host[i] = (-x, -y, frame["Width"] - x, frame["Height"] - y)
    for run in result[1].values():
        check(host == {frame: data[1] for frame, data in run["poses"].items()}, "Host frame bounds")
    evidence = {
        CONTROL: {50: "CurrentAnimation.Offset = (0, 48)", 55: "CurrentAnimation.Offset = (0, 48)",
                  63: "PressureActorPresent, Resolve", 87: "new Box(-30, 32, 60, 32)"},
        MOTION: {37: "placement - (0, 17)", 81: "Origin = result.Origin", 85: "Mode = 8"},
        ENEMY: {196: 'Add("Original", Enumerable.Range', 212: "AddFrame(frame.OriginX, frame.OriginY"},
        SHEET: {108: "top + originOffsetY + OriginOffset.Y"},
        ENTITY: {195: "PixelOrigin => Origin.RoundToFloor()"},
        SPRITE: {2250: "animation.Render(target)"},
        DRAW: {164: "Sprite.PixelOrigin + Offset", 332: "presentationOrigin ?? DrawOrigin",
               333: "origin + srcBox", 384: "drawBox.LeftTop"},
        TEST: {25: "new Vector(0, 48)", 46: "new Vector(0, 48)"},
    }
    for path, anchors in evidence.items():
        lines = source_bytes(path, revision=REVISION).decode("utf-8-sig").splitlines()
        for n, marker in anchors.items():
            check(marker in lines[n-1], f"Host anchor {path}:{n}")


def render(scene, result):
    strips, runs, contacts, gates, pairs = result
    root = f"https://github.com/sharivan/XSharp/blob/{REVISION}"
    locations, measured, contacts_by_tick, pair_table = [], [], [], []
    for index, run in runs.items():
        row = scene.rows[index]
        gap, belt, level, material = strips[index]
        locations.append(f"| {index} | {address(row.address)} | {row.x} | {gap[0]}–{gap[1]} | "
                         f"{row.x - sum(gap)//2:+} | {belt[0]}–{belt[1]} | {level} | `{material:02X}` |")
        t, y, (n, rect) = run["impact"]
        last = run["transitions"][-1]
        bottom = y + rect[3]
        measured.append(f"| {index} | {t} | {y} | {n} | {bottom} | {bottom + DRAW_SHIFT} | "
                        f"{run['rise']} | {last[0]} | {last[3]} + {last[4]}/256 |")
    for t, (flags, px, py, bx, by, calls) in runs[56]["carry"].items():
        contacts_by_tick.append(f"| {t} | {flags} | {calls} | {px},{py} | {bx},{by} |")
    for emitter, t, y, enabled, excluded in pairs:
        pair_table.append(f"| {emitter} | {t} | {y} | {enabled[0]} | {enabled[1]} | {excluded[1]} | "
                          f"{enabled[2]} | {excluded[2]} |")
    poses = [f"| {i} | {count} | {bounds[1]} | {bounds[3]} | {bounds[3]+DRAW_SHIFT} |"
             for i, (count, bounds) in sorted(runs[56]["poses"].items())]
    edge_rows = [f"| {top} | {queued} | {active} | {marker} | {y} |" for top, queued, active, marker, y in gates]
    contact_rows = [f"| {x},{y} | {flags} | {px},{py} |"
                    for (x, y), (flags, px, py, _, _, _) in contacts.items()]
    instructions = sites(scene.image, (
        (0x83E233, 16, 8, "Subtract 17 from placement Y with carry set."),
        (0x83E1E0, 16, 8, "Add 48 only for the submission and retention gates."),
        (0x83E1E7, 8, 8, "The queue stores a slot pointer."),
        (0x83E1EB, 8, 8, "Carry set retires the record."),
        (0x83E1FD, 16, 8, "A retained record removes the temporary shift."),
        (0x83E200, 16, 8, "Restore logical Y before the object list writer runs."),
        (0x80D6D9, 16, 16, "DBR $8D, the low WRAM mirror. X is the queued slot."),
        (0x80D6DB, 16, 16, "Add signed slot +$19. All sampled press values are zero."),
        (0x80D6DE, 16, 16, "Subtract camera Y from the restored coordinate."),
        (0x83E3EE, 8, 8, "Column contact, descriptor $86:D160."),
        (0x83E3FF, 8, 8, "Plate contact, descriptor $86:D156."),
        (0x83E353, 8, 8, "During descent only the final shape can grant carry."),
        (0x83E357, 8, 8, "Resolve foreground terrain after moving the rider."),
        (0x83E37B, 8, 8, "Z set skips the adjustment. The first eligible ID must be $2A."),
        (0x83E38A, 16, 8, "Subtract six from post-terrain logical Y."),
    ))
    return f"""# B308 · The factory press queues an address and restores Y before drawing

**Remove the extra 48-pixel draw offset on the ordinary Compressor path.**
The original adds 48 while checking visibility and lifetime, then restores
Y. The object writer later reads the restored coordinate through the
queued address. The five packaged frame bounds already match the native
pieces relative to this logical origin. Keep the original placement,
shaft, plate and visibility math separate from the drawing change.

There is a second issue. An eligible `$2A` under a descending press
moves its final position up **six** pixels, after the terrain correction.
This only affects some impacts. It cannot explain an idle displacement.

This extends [R161]({root}/docs/parity/cloud-reviews/field-reports-2026-12-29.md#r161-factory-press-alignment-b308),
the [press controller](../native-code/x1/x1-actor-compressor.md)
and [B307 paired runs](b307-factory-chute.md). X1 USA 1.0, SHA-1
`{asm.REVISIONS['X1']}`. Address pairs give SNES bus and headerless ROM
offset. Positions and visit counts are decimal. Terrain spans and piece
bounds use **exclusive** right and bottom edges. The player collision
helper counts touching edges inclusively.

## Scene anchors

The level package retains all four type 3, ID `39`, parameter zero
placements at Y 263. Each starts with Y 246 and a centered plate at
Y 294. The collision column extends from Y 172 to 280 and has half-width
13. The plate covers Y 278 to 310 with half-width 30. The original
material lookup at {address(0x8490A0)} locates each 32-pixel ceiling gap
inside material `3B` at Y 256. It also separates the two belt heights.
At Y 480 all four centers have material `33`.

| Row | Bus / offset | Anchor X | Ceiling gap X | X from gap center | Belt X | Belt Y | Code |
| ---: | --- | ---: | --- | ---: | --- | ---: | --- |
{chr(10).join(locations)}

Rows 56 and 58 fit the left belt and the adjacent raised belt described
in R161. The reverse belt under row 59 and the far press at row 61
serve as controls. Keep the two-pixel source asymmetry of the inner
pair. The 26-pixel shaft fits both gaps. This is a geometry match
without a registration of the original screenshots.

## Submission and object assembly

For each placement take a controlled right-edge crossing and hold a
camera at (anchor X − 128, 256). The ordinary pass initializes at t0.
For one visit t1 move the player from 64 to 31 pixels left of the press,
at Y 386. Return to 64 pixels left on t2. No `$2A` is active in these
cycles. The 20 tremor visits end at t21 two pixels left of home. The
first downward movement is t22. Its final X is the original anchor.

The native writer at {address(0x80D585)} consumes `$0E68` in queue 3.
The observed word read at {address(0x80D6D9)} matches the retained
actor's logical Y. At rest the visible subset has {runs[56]['idle'][0]}
pieces and ends at Y 310. Recenter only the writer's camera Y after
queueing to expose all pieces of each pose. Their outer X bounds are
−32 to +32. Every placement produces the same five vertical bounds.

| Pose | Pieces | Top relative to Y | Native bottom | Projected host bottom |
| ---: | ---: | ---: | ---: | ---: |
{chr(10).join(poses)}

A separate idle control moves only camera Y on the next visit of row
56. At 310 the shifted Y 294 is 16 pixels above the view. At 311
submission stops. The wider lifetime reaches 64 pixels above the
view. On release the inactive record retains the shifted integer Y,
and the source occupancy clears.

| Camera Y | Queued | Active | Source occupied | Stored Y |
| ---: | ---: | ---: | ---: | ---: |
{chr(10).join(edge_rows)}

## Floor and object support

Without another actor, every impact leaves the native bottom one pixel
above the belt. The first return movement follows 44 visits later.
The host projection holds the same logical Y and evaluates its default
draw formula at that Y. At row 56, for instance, the extra offset takes
the bottom from 431 to 479, just before the hot strip.

| Row | Impact t | Logical Y | Pieces at impact | Native bottom | Projected host bottom | Rise t | Wait again t | Wait Y |
| ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | --- |
{chr(10).join(measured)}

Now take the [B307](b307-factory-chute.md) shooter runs at the last
descending visit. Here t0 is the **chute birth**. Put a standing rider
25 pixels to the opposite side from the incoming child, 19 below
the press origin. Both branches have the same player and child. In
the control set only child `+$30` to one to exclude it from the
first-overlap scan. The moving press grants identical rider displacement
in both branches.

| Chute | t | Previous Y | Rider ΔY | Press Y eligible | Press Y excluded | Native bottom eligible | Native bottom excluded |
| ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
{chr(10).join(pair_table)}

## Solid surfaces

These single-visit probes branch from the row 56 idle pose. Player
descriptor `$86:A552`, 16 HP, initial actor contact zero. The column
runs first. At ΔX 19 both shapes set flags but at 20 only the plate
does. In the plate band, 36 is still a horizontal contact and 37
misses. Values below are relative to the logical origin before dispatch.

| ΔX,ΔY | Player `+$2C` | Player push X,Y |
| --- | ---: | --- |
{chr(10).join(contact_rows)}

A second set starts at ΔX 25 and ΔY 19 for each listed solo visit.
At t43 the player receives the integrated nine-pixel step before terrain
reduces the final step to seven. The ascent has no such transfer.

| t | Player flags | Carry calls | Player ΔX,ΔY | Press ΔX,ΔY |
| ---: | ---: | ---: | --- | --- |
{chr(10).join(contacts_by_tick)}

## XSharp handoff at `{REVISION[:9]}`

- [Compressor]({root}/{CONTROL}#L47-L64) sets `CurrentAnimation.Offset`
  to (0,48) both at spawn and on think. [EnemyDefinition]({root}/{ENEMY}#L196-L214)
  sends the frame origins to [SpriteSheet]({root}/{SHEET}#L103-L110).
  The [five frame bounds]({root}/{GEOMETRY}) without that offset equal
  the native rectangles above.
- The [ordinary sprite path]({root}/{SPRITE}#L2248-L2251) calls
  [Animation]({root}/{DRAW}#L325-L334). Its default
  [DrawOrigin]({root}/{DRAW}#L164) adds the offset to the
  [floored sprite position]({root}/{ENTITY}#L195). At pose zero
  `height − originY = 168 − 104 = 64`. Adding 48 again gives 112.
  The [integration test]({root}/{TEST}#L13-L46) currently asserts
  the extra offset twice. Replace those assertions with actual frame
  edges at idle and impact. Preserve the plate center offset of 48.
- [CompressorMotion]({root}/{MOTION}#L75-L91) assigns resolved terrain Y
  and starts holding. That block has no conditional six-pixel correction.
  The [pressure input]({root}/{CONTROL}#L61-L64) addresses the earlier
  wait condition. It cannot substitute for the separate overlap test at
  impact. Check the rider transfer against the integrated position
  before applying either correction.

## CPU checkpoints

D is the active regular slot for controller calls. DBR is `$86` there.
The object writer uses a separate index and data bank. All listed sites
are decoded directly from the private image.

| Bus / offset | M/X bits | Instruction | Interpretation |
| --- | --- | --- | --- |
{instructions}

## Reproduce and verify

Run `python -B tools/parity/native_x1_factory_press.py --write --check-host`
with `XSHARP_TEST_ROM_X1` and the pinned revision available. Omit `--write`
to compare [generated output](../../../tools/parity/native_x1_factory_press.py).
Without historical Git objects omit `--check-host`. Run
`python -B -m unittest discover -s tools/parity -p test_x1_factory_press.py`
for the [regressions](../../../tools/parity/test_x1_factory_press.py).

The ROM trials use the original map, queue, actor and CPU object writer.
They measure geometry before pixel opacity, scanline limits, background
priority or video scaling. The historical comparison uses source and
frame metadata only. Validate the normal drawing path and any presentation
overrides on the running host. Player tests supply isolated starting
positions. No complete stage, X2 or X3 parity claim follows.
"""


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--write", action="store_true")
    parser.add_argument("--check-host", action="store_true")
    args = parser.parse_args()
    scene = Factory(asm.load_game("X1"))
    result = describe(scene)
    if args.check_host:
        check_host(scene, result)
    report = render(scene, result)
    if args.write:
        DEST.write_text(report, encoding="utf-8", newline="\n")
    check(DEST.read_text(encoding="utf-8") == report, "Regenerate B308 with --write")


if __name__ == "__main__":
    main()
