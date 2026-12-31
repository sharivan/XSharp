# X3 B355, diagonal trails and effects from falling aircraft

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
| $07:FD20 / $03FD20 | `SEP #$30` | Enter the byte-wide $09CB gate. Only low three bits zero proceed. |
| $07:FD29 / $03FD29 | `JSL $04BE35` | Draw the selector even if no small slot is free. |
| $07:FD6B / $03FD6B | `JSL $02D859` | A successful reservation permits a second draw for X. |
| $07:BBFF / $03BBFF | `LDX $38` | Read the plane row at $06:BFD1,X. Its first byte times eight selects $06:C011. |
| $07:C40F / $03C40F | `LDA #$FFC1` | Begin the carrier's own bias and mask constants. |
| $04:D701 / $025701 | `BIT #$0F` | On zero draw once and call the CPU command producer. |
| $04:D716 / $025716 | `BIT $0008` | A separate $09CC test against three admits the X and Y draws. |
| $04:D74B / $02574B | `LDA #$0508` | Prepare group $08 and subtype $05 before the shared ID $02 reservation. |
| $00:DB07 / $005B07 | `REP #$20` | Start the forty-record walk at $1818 with stride $20. |
| $02:F26B / $01726B | `STZ $0B` | Consume the transient diagonal selector after loading it. |
| $02:F414 / $017414 | `JSL $02D58A` | Check the outer bounds before each subsequent movement. |
| $01:F342 / $00F342 | `LDA $0E` | A previously excluded secondary effect can now retire. |
| $02:D636 / $015636 | `REP #$20` | Apply the narrower queue bounds to the current integer position. |

Each slot stores activity at +$00, setup state at +$01, world X/Y at +$05/+08,
ID/subtype at +$0A/+0B, visibility at +$0E, attribute and queue selector at
+$11/+12, and group, pose and tile bias at +$16..18. Signed 8.8 velocities
are at +$1A/+1C. The horizontal word is added to X and the vertical word
is subtracted from Y. A stationary effect can inherit old velocity words
without using them.

## Assembly and OBJ checks

Read 24-bit pointers from $0D:8000 (file $068000) plus three times the group.
The resulting tables are $0D:B504 / $06B504 for $A8 and
$0D:8564 / $068564 for $08. Index by three times the low seven pose bits.
Each target starts with a count followed by four-byte part descriptors.
The measured diagonal attribute $2B yields OBJ palette 5, priority 2.
The stationary $24 yields palette 2, priority 2. Queue position can still
decide an overlap between sprites of equal priority.

| Group | Pose | Assembly bus / file | Parts before clipping | Side lengths |
| --- | ---: | --- | ---: | --- |
| $A8 | 4 | $11:8D27 / $088D27 | 1 | 8 |
| $A8 | 5 | $11:8E3B / $088E3B | 1 | 8 |
| $A8 | 6 | $12:9AD5 / $091AD5 | 5 | 8 |
| $A8 | 7 | $12:9AEA / $091AEA | 3 | 8 |
| $A8 | 8 | $12:9AF7 / $091AF7 | 1 | 8 |
| $08 | 5 | $0D:D5A3 / $06D5A3 | 4 | 8 |
| $08 | 6 | $0D:D5B4 / $06D5B4 | 4 | 16 |
| $08 | 7 | $0D:D5C5 / $06D5C5 | 5 | 8, 16 |
| $08 | 8 | $0D:D5DA / $06D5DA | 4 | 16 |
| $08 | 9 | $0D:D5EB / $06D5EB | 4 | 16 |
| $08 | 10 | $0D:D5FC / $06D5FC | 4 | 16 |
| $08 | 11 | $0D:D60D / $06D60D | 6 | 8, 16 |
| $08 | 13 | $0D:D626 / $06D626 | 2 | 16 |

## Diagonal particles

The scene calls $07:FD20 870 times. The inclusive intervals are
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
| $0314 | 1583–1659 | 77 | -31, -31 | $3F, $3F | 5 | 19 |
| $0114 | 1657–1701 | 45 | -15, -15 | $1F, $1F | 3 | 11 |
| $0214 | 1717–1781 | 65 | -15, -15 | $1F, $1F | 4 | 16 |
| $0317 | 2210–2356 | 147 | -63, 0 | $7F, $2F | 10 | 37 |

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
| $26 | 15 | 11 | 11 | 1295–2241 | 363 | 331 | 264 | 5341 | 683 | 833 | 44 |
| $27 | 27 | 19 | 19 | 1287–2187 | 851 | 756 | 648 | 9793 | 1239 | 1158 | 0 |
| $28 | 30 | 25 | 25 | 1327–2161 | 284 | 1369 | 253 | 24012 | 2961 | 75 | 0 |
| $29 | 14 | 10 | 10 | 1456–2214 | 259 | 736 | 209 | 10488 | 932 | 1229 | 0 |
| $2A | 22 | 15 | 15 | 1303–2216 | 462 | 452 | 360 | 7575 | 978 | 821 | 0 |
| $0314 | 19 | 18 | 12 | 1587–1664 | 339 | 1076 | 229 | 90590 | 0 | 7331 | 0 |
| $0114 | 11 | 9 | 9 | 1659–1712 | 198 | 697 | 177 | 59029 | 0 | 13383 | 0 |
| $0214 | 16 | 15 | 15 | 1719–1796 | 330 | 1271 | 311 | 120011 | 0 | 21211 | 0 |
| $0317 | 37 | 37 | 37 | 2211–2376 | 814 | 3367 | 814 | 354218 | 0 | 25858 | 0 |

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
753,000 opaque effect samples, 681,057 are visible.
Earlier objects cover 71,899. High BG1 cells cover the other 44.
The comparison checks the resulting display color in all three cases.

### Two different display limits

* The HUD reserves 16 slots. At 2215 and 2223 the packet would emit
  113 and 117 parts without the reservation. Only 112 fit.
  The trailing diagonal from $1898 would use zero-based packet positions
  112 and 116 at (71,116) and (135,173). Both disappear before DMA.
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

The independent CPU replay makes 4591 isolated $00:DB07 passes over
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
continuously. The second pauses after each advance. Compare all 2419 displayed images
from 0 through 2418 and the corresponding WRAM, VRAM, CGRAM, OAM and
APURAM hashes. From 1200 compare the original states and callback order
after removing only the added BG3 register observations. The paused run
must retain the same command CSV, trail CSV, memory buffers and pixels.

| SHA-256 input | Digest |
| --- | --- |
| Concatenated RGB | `8bfc95a151f0f6b03a6ea19615aeb199823f43e4fc7ae32cedf476313fa06bb2` |
| Low WRAM, 8192 bytes per sample | `e7fe057abc29de35607ee9aa982b322449c0710eb4e7f309d4160a2d04d0bc70` |
| Additional execution callbacks CSV | `93d7903c899f073c21b4233ba1fd3f06865c1e50e105a9e015168436437c6d84` |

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
