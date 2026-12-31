"""Regenerate B355 X3 small-pool timing, ownership and displayed samples."""

import argparse
from pathlib import Path

import native_x3_aircraft_trails as study
from native_sprite_assemblies import TABLES, parts, pointer
from native_x3_aircraft_trails import asm


DEST = asm.ROOT/"docs/parity/cloud-reviews/b355-aircraft-trails.md"
DIGITS = (38, 39, 40, 41, 42)
SOURCES = (0x0314, 0x0114, 0x0214, 0x0317)


def location(bus):
    return f"${asm.label(bus)} / ${asm.offset(bus):06X}"


def geometry(image):
    rows = []
    for group, attr, poses in ((0xA8, 0x2B, range(4, 9)), (8, 0x24, (5, 6, 7, 8, 9, 10, 11, 13))):
        table = pointer(image, TABLES["X3"].root+3*group)
        for pose in poses:
            address = pointer(image, table+3*pose)
            pieces = tuple(parts("X3", image, address))
            flags = {((f & 0xCE) | attr) & 63 for _, _, _, f, _ in pieces}
            study.require(flags == {attr}, f"Unexpected palette or priority {group}/{pose}")
            sizes = ", ".join(map(str, sorted({p[-1] for p in pieces})))
            rows.append(f"| ${group:02X} | {pose} | {location(address)} | {len(pieces)} | {sizes} |")
    return "\n".join(rows)


def static(image):
    return f"""# X3 B355, diagonal trails and effects from falling aircraft

For the X3 USA image with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`.
Addresses pair the SNES bus with the file offset after removing any copier header.
Times and counts use decimal. This extends the [opening flight](b355-aircraft.md)
with a source for each effect, from its initial reservation to its release.
The 13 pilot impacts use another producer. Nothing here assumes a corresponding
scene in X1 or X2.

## Routine boundaries and execution order

The [diagonal producer](../native-code/x3/x3-shared-07fd20.md) has D = $09D8
in the flight path. DBR is $06 in the replay. The call from $04:97C6 arrives
with M8 and either index width. The caller resumes at $04:97CA with M8/X8.
The [planes](../native-code/x3/x3-actor-14.md) and
[carrier](../native-code/x3/x3-actor-17.md) select their own D and pass
M16/X8 to the shared service. Binary arithmetic applies throughout.

| Bus / file | Decoded operation | Effect |
| --- | --- | --- |
| {location(0x07FD20)} | `SEP #$30` | Enter the byte-wide $09CB gate. Only low three bits zero proceed. |
| {location(0x07FD29)} | `JSL $04BE35` | Draw the selector even if no small slot is free. |
| {location(0x07FD6B)} | `JSL $02D859` | A successful reservation permits a second draw for X. |
| {location(0x07BBFF)} | `LDX $38` | Read the plane row at $06:BFD1,X. Its first byte times eight selects $06:C011. |
| {location(0x07C40F)} | `LDA #$FFC1` | Begin the carrier's own bias and mask constants. |
| {location(0x04D701)} | `BIT #$0F` | On zero draw once and call the CPU command producer. |
| {location(0x04D716)} | `BIT $0008` | A separate $09CC test against three admits the X and Y draws. |
| {location(0x04D74B)} | `LDA #$0508` | Prepare group $08 and subtype $05 before the shared ID $02 reservation. |
| {location(0x00DB07)} | `REP #$20` | Start the forty-record walk at $1818 with stride $20. |
| {location(0x02F26B)} | `STZ $0B` | Consume the transient diagonal selector after loading it. |
| {location(0x02F414)} | `JSL $02D58A` | Check the outer bounds before each subsequent movement. |
| {location(0x01F342)} | `LDA $0E` | A previously excluded secondary effect can now retire. |
| {location(0x02D636)} | `REP #$20` | Apply the narrower queue bounds to the current integer position. |

Each slot stores activity at +$00, setup state at +$01, world X/Y at +$05/+08,
ID/subtype at +$0A/+0B, visibility at +$0E, attribute and queue selector at
+$11/+12, and group, pose and tile bias at +$16..18. Signed 8.8 velocities
are at +$1A/+1C. The horizontal word is added to X and the vertical word
is subtracted from Y. A stationary effect can inherit old velocity words
without using them.

## Assembly and OBJ checks

Read 24-bit pointers from $0D:8000 (file $068000) plus three times the group.
The resulting tables are {location(0x0DB504)} for $A8 and
{location(0x0D8564)} for $08. Index by three times the low seven pose bits.
Each target starts with a count followed by four-byte part descriptors.
The measured diagonal attribute $2B yields OBJ palette 5, priority 2.
The stationary $24 yields palette 2, priority 2. Queue position can still
decide an overlap between sprites of equal priority.

| Group | Pose | Assembly bus / file | Parts before clipping | Side lengths |
| --- | ---: | --- | ---: | --- |
{geometry(image)}

"""

def table(lives, keys):
    rows = []
    for key in keys:
        subset = [q for q in lives if q.label == key]
        sent = [q for q in subset if q.submissions]
        seen = [q for q in sent if q.pixels]
        start = min(q.first for q in sent)
        end = max(q.first+q.submissions-1 for q in sent)
        label = f"${key:02X}" if key in DIGITS else f"${key:04X}"
        rows.append(f"| {label} | {len(subset)} | {len(sent)} | {len(seen)} | {start}–{end} | "
                    f"{sum(q.submissions for q in sent)} | {sum(q.pieces for q in sent)} | "
                    f"{sum(q.exposed for q in sent)} | {sum(q.pixels for q in sent)} | "
                    f"{sum(q.mixed for q in sent)} | {sum(q.masked for q in sent)} | "
                    f"{sum(q.covered for q in sent)} |")
    return "\n".join(rows)


def render(image, results):
    lives, counts, times, proof = results
    rings = sum(1+q.last-q.start for q in lives)
    services = []
    for src in SOURCES:
        x, y, mx, my = study.LUT[src]
        visits = times[src]
        services.append(f"| ${src:04X} | {visits[0]}–{visits[-1]} | {len(visits)} | "
                        f"{x}, {y} | ${mx:02X}, ${my:02X} | {counts[src, 'command']} | "
                        f"{sum(q.label == src for q in lives)} |")
    body = "\n".join(services)
    return static(image)+f"""## Diagonal particles

The scene calls $07:FD20 {len(times[0])} times. The inclusive intervals are
1220 alone, 1281–1745 and 1806–2209. Testing $09CB modulo eight at
those calls admits 108 attempts. All succeed here. The first draw selects
one of five entries via the low nibble and $06:D0E8. The second draw adds
its low byte to the X start. The two base positions are relative to the
camera at production. The speed table is $06:D0D4, stride four.

| Transient +$0B | Base X,Y | Change X,Y per move | Pose | Queue |
| --- | ---: | ---: | ---: | ---: |
| $26 | −128,−16 | +8,+8 | 4 | 4 |
| $27 | −128,−16 | +6,+6 | 5 | 8 |
| $28 | +128,+224 | −18,−18 | 6 | 0 |
| $29 | +128,+224 | −8,−8 | 7 | 4 |
| $2A | +128,+224 | −6,−6 | 8 | 8 |

The initial $02:F263 dispatch clears the transient byte and initializes the
sequence without advancing or queuing. Group $A8 uses lookup $CB in
$7F:8200 and $7F:8300. The tile bias is $F0 on every observed birth.
There are 2711 further calls to $02:F414. Apply the outer test first,
−64 ≤ X < 320 and −64 ≤ Y < 288, relative to the updated camera.
The post-move queue bounds are −32 ≤ X < 288 and −32 ≤ Y < 256.
Both tests operate on signed relative positions with 16-bit wrapping.

At 1285, $1838 starts at world (787,240), with a production camera of
(712,256). At 1286 its first move reaches (793,246), now relative to
(716,256). The next DMA displays the command at 1287, anchor (77,−10).
Across the 80 records that reach a queue, the first display follows the
birth by 2, 3, 4, 5 or 6 frames in 65, 8, 1, 4 and 2 cases respectively.
The other 28 records still consume allocation and RNG work.

## Falling planes and carrier

The live secondary service runs after each parent's movement. Scratch
$0000,$0002 hold signed biases, $0004,$0006 hold masks, and $0008 holds
three. Apply each bias and masked draw to the parent's integer coordinates.
The optional command draws first, before the two coordinate draws.
Mask $2F permits Y displacements 0–15 and 32–47 for the carrier.

| Parent +$0A word | CPU visits | Count | X,Y bias | X,Y mask | Command calls | Births |
| --- | --- | ---: | ---: | --- | ---: | ---: |
{body}

Plane $0014 does not reach this service. At 1658 two different falling
planes pass the same $09CC test. Parent $0314 at $0D18 gets $1838 at
(1405,560) and misses the queue. Parent $0114 at $0D98 then gets $18F8
at (1689,439) and submits for 22 displays starting at 1659. The two
reservations must see the same frame's earlier claims. At 2210 the
carrier reuses parent address $0D18 and begins a separate group of
37 effects. Parent address alone cannot identify the source.

$01:F31C initializes the stationary child. With $1F5D bit zero clear,
the attribute is ($09E9 & $30) | $04. Queue zero can receive it immediately.
The complete pose order is 5 once, 6 twice, 5 three times, 7 through 10
three times each, then 11 and 13 twice each. The next visit releases it.
Out of 83 births, 75 give all 22 submissions and four give none. The
four partial sequences start at 1642, 1646, 1650 and 1654 and contribute
10, 4, 14 and 3 submissions. Loss of visibility clears +$0E, then the
following visit frees the slot.

## From reservations to displayed pixels

The first column identifies the transient selector or the parent word.
Queued and seen count distinct births with at least one submission or at
least one visible point. The span covers linked displays including clips.
Parts count projected OAM entries. Exposures count owner/display pairs
with at least one matching foreground point. Pixels count all such points
over time. Half-add counts points with a contributing BG3 pixel. Masked
counts opaque samples blocked by an earlier OBJ. BG1H counts the samples
hidden by a high-priority foreground cell after resolving OBJ order.

| Source | Births | Queued | Seen | Display span | Submissions | Parts | Exposures | Pixels | Half-add | Masked | BG1H |
| --- | ---: | ---: | ---: | --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
{table(lives, DIGITS)}
{table(lives, SOURCES)}

The two families account for 2219 and 1681 submissions. Each assignment
is linked to the later $03:8F70 owner, the complete CX4 packet and the next
OAM DMA. For each affected line, evaluate the first 32 objects and fetch
up to 34 tiles in reverse slot order before testing transparency. The first
opaque OBJ at a point wins the OBJ plane. BG1 and BG2 high-priority cells
can still cover the winning priority-2 sprite. Both maps use the preceding
scroll mirrors at $B5–BC and the visible scanline starts at Y+1.

Through 2206, use $2111/$2112 and the BG3 map to resolve the sub-screen
half-addition. Of the two effect palettes, only OBJ row 5 is eligible.
From 2207 onward the sub-screen contribution is disabled. Across the
{sum(q.pixels+q.masked+q.covered+q.cut for q in lives):,} opaque effect samples, {sum(q.pixels for q in lives):,} are visible.
Earlier objects cover {sum(q.masked for q in lives):,}. High BG1 cells cover the other {sum(q.covered for q in lives)}.
The comparison checks the resulting display color in all three cases.

### Two different display limits

* The HUD reserves 16 slots. At 2215 and 2223 the packet would emit
  {proof['omitted'][0][2]} and {proof['omitted'][1][2]} parts without the reservation. Only 112 fit.
  The trailing diagonal from $1898 would use zero-based packet positions
  {proof['omitted'][0][3]} and {proof['omitted'][1][3]} at (71,116) and (135,173). Both disappear before DMA.
  The adjacent displays still contain the effect. This accounts for the
  two missing parts in the [flight check](../x3-intro-flight.md#trails-and-falling-aircraft).
* The lower-right diagonal from $1898 at 2236–2238 remains in OAM.
  BG1 high priority hides 20, 22 and 2 samples. The first covered
  points (240,214), (247,216) and (255,218) select CGRAM indices
  119, 115 and 115. Two samples remain visible at 2236.
* At 2360, lines 150–152 request 36, 35 and 35 tiles. Fetch drops
  both tiles of slot 22 on line 150 and the right half of slot 17 on
  the next two lines. Both slots belong to $0CC8. Seven changed
  points reveal slots 23, 62 or 63. The eighth at (135,150) reveals
  BG2 low priority. The $1818 and $18B8 effects on these lines keep
  all their fetched tiles and contribute 68 and 590 visible points
  across the display. No effect pair is excluded from the comparison.

## Evidence boundaries and engine handoff

The independent CPU replay makes {rings} isolated $00:DB07 passes over
191 lifetimes. It starts from the observed RNG, owner, camera, prior small
slots and previous occupancy, plus claims already made during this frame.
Only the selected child runs in the lifetime replay. The complete observed
queue is checked separately. Compare each 32-byte record after every visit,
including release. There is one same-frame reuse. At 2332 the $0502 at
$1838 releases its record and the allocator returns it again to $00:DF3F.
Check the retiring ID and coordinates at $02:D8C1, then the retained tail
and replacement $2833 at the display boundary. The final snapshot alone
would hide this release.

The [managed flight tests](../x3-intro-flight.md#trails-and-falling-aircraft)
cover the two independent producers added in `9906b93b`, separate from
the thirteen shots. The isolated full-pool tests consume one draw for
the diagonal attempt and two or three for a falling producer. There was
no such failure in the observed flight. The hardware comparison above
uses the original source and recorded state. It does not establish
the final XSharp draw order, crash debris or an entire matching movie.

## Reproduction

Use the original private neutral run from [B355–359](b355-aircraft.md).
Both additional cold starts use the same Start pulses at
636 and 720, and otherwise neutral input. Linux BizHawk 2.11, BSNESv115+,
CX4, Xvfb, muted sound, 100% speed and zero skip. One run advances
continuously. The second pauses after each advance. Compare all {proof['frames']} displayed images
from 0 through 2418 and the corresponding WRAM, VRAM, CGRAM, OAM and
APURAM hashes. From 1200 compare the original states and callback order
after removing only the added BG3 register observations. The paused run
must retain the same command CSV, trail CSV, memory buffers and pixels.

| SHA-256 input | Digest |
| --- | --- |
| Concatenated RGB | `{proof['rgb']}` |
| Low WRAM, 8192 bytes per sample | `{proof['low']}` |
| Additional execution callbacks CSV | `{proof['events']}` |

Keep all captures outside Git. From `tools/parity` use a private base
directory with new `trails` and `paused` children.

```sh
python -B linux_x3_aircraft.py "$XSHARP_TEST_X3_AIRCRAFT/normal" "$EMU" "$XSHARP_TEST_ROM_X3" "$CX4"
python -B linux_x3_aircraft_trails.py "$XSHARP_TEST_X3_AIRCRAFT/trails" "$EMU" "$XSHARP_TEST_ROM_X3" "$CX4"
python -B linux_x3_aircraft_trails.py "$XSHARP_TEST_X3_AIRCRAFT/paused" "$EMU" "$XSHARP_TEST_ROM_X3" "$CX4" --paused
python -B x3_aircraft_trails_review.py "$XSHARP_TEST_X3_AIRCRAFT" --write
python -B -m unittest test_x3_aircraft_trails
```

Omit the first command when reusing the original run. The generator
compares the report by default. The private comparison with the paused
run can also use a separate directory set in `XSHARP_TEST_X3_AIRCRAFT_PAUSED`.
The regression checks the original pair even if no paused capture is available.
"""


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("folder", type=Path)
    parser.add_argument("--write", action="store_true")
    args = parser.parse_args()
    image = asm.load_game("X3")
    report = render(image, study.collect(args.folder, image))
    if args.write:
        DEST.write_text(report, encoding="utf-8", newline="\n")
    elif DEST.read_text(encoding="utf-8") != report:
        raise SystemExit("Different B355 trajectory or report")


if __name__ == "__main__":
    main()
