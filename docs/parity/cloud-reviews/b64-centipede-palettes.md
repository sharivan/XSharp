# B64 · Which Centipede blocks use purple in X2?

**The breakable Installer uses OBJ 5.** Its ordinary counterpart
uses OBJ 4. Compare the first body of event 38 at (2584,392) with
the first body of 34 at (1816,424). Both have pose zero and 18
submitted pieces. They select different base colors **before**
any red alarm addition.

The two suspended enemies at (6320,1328) and (6382,1328) are
[Bleckers](../native-code/x2/x2-actor-blecker.md). Both use OBJ 6.
Their 15 nontransparent entries equal those of the earlier Bleckers
on OBJ 7. Neither the change of bank number nor one actor being on
the left supplies a purple variant. A second close pair at (6568,1320)
and (6616,1320) consists of ordinary Installers. Both start on OBJ 4.
Without coordinates or a matching capture, the report alone cannot
identify which pair was pictured.

## Original resource task

The [test](../../../tools/parity/test_x2_centipede_palettes.py)
starts each relevant load set independently on the USA image.
It runs $00:AD38 including the original decompression work and
drains the pending queue at each poll. It compares both resource
keys and all 128 bytes of the upper object palette buffer with the
[object-program reader](../../../tools/parity/native_object_programs.py).
This exercises the CPU writes. The test does not perform physical
VRAM or CGRAM DMA.

| Set in stage 05 | Polls | $59 tile / attributes | $5F tile / attributes |
|---|---:|---|---|
| 0 | 12 | $60 / $2F | Absent |
| 5 | 7 | $60 / $2F | $00 / $29 |
| 6 | 5 | Absent | $00 / $29 |
| 8 | 9 | $20 / $2D | $00 / $29 |
| 12 | 9 | $20 / $2D | $00 / $29 |
| 13 | 10 | $60 / $2F | Absent |

The indices here are decimal. The [event list](../native-placements/x2.md)
and the packaged stage agree on all 18 block placements and nine
object-tile triggers. The horizontal boundary at (1640,288) selects
5 forward and 13 backward. The vertical one at (5952,1472) selects 8
forward and 2 backward. Neither direction on any of those nine
triggers selects 12. It is a directory control sharing $2A:B91C
with set 8. Tile and attribute publications use $7F:8200+key and
$7F:8300+key. On key $59, program $E2 supplies the same colors in
both destinations. Key $5F uses $FC at $2A:B8E9, $2A:B8FC and
$2A:B91C. Between banks 4 and 5 only the four nontransparent
indices 2 through 5 change. A black or transparent index zero
plays no part in this comparison.

## From selector to OAM

The following excerpts use width columns for A and X/Y. Headerless
file offsets include $00525A for $00:D25A, $01A658 for $03:A658,
$035182 for $06:D182, $1538E9 for $2A:B8E9 and $154819 for
$2A:C819. DBR is $06 at actor dispatch, D is the current slot.

```asm
03:A658   8   8   JSL $00DA22     ; Initialize the actor from the loaded key.
03:A65C   8   8   LDA $11
03:A65E   8   8   STA $33         ; Latch the attributes on the Blecker.
03:A68C   8   8   LDA $33
03:A68E   8   8   TSB $11         ; Restore set bits before dispatch.
03:A6A5   8   8   LDA #$0E
03:A6A7   8   8   TRB $11         ; A positive weapon result clears palette bits.
2A:C837  16  16   LDA $D182,X     ; Near offset from twice the route number.
2A:C843  16  16   LDA $D184,X     ; Y from the header at that offset.
2A:C846  16  16   BPL $2A:C84A    ; N clear means solid.
2A:C848  16  16   INC $36         ; Breakable. The next byte is zero here.
2A:C866   8   8   AND #$F1
2A:C868   8   8   ORA #$0A        ; Select row 5 without changing tile page.
2A:C86A   8   8   STA $11
2A:CA99   8  16   STA $11         ; Repeat on replacement from a later header.
2A:C9D8   8   8   STA $11         ; Also on the installed $80 receiver.
00:D446   8  16   LDA $11,X       ; This pass uses D=0, X=actor address.
00:D448   8  16   AND #$3F
00:D44A   8  16   STA $6224,Y     ; Command +4 holds palette, priority and page.
```

The [packet builder](../native-code/x2/x2-service-00d25a.md)
and the HG51B routine execute on the submitted actor. Each
checked packet contains one slot. The test compares the command
attributes and tile, requires every component to survive clipping
in the centered control and checks bits 1–3 of **every resulting
OAM attribute**. No frame data is exported.

The two Blecker records are at $29:E8A4 and $29:E8AC (file
$14E8A4 and $14E8AC). The later pair of Installers is at $29:E8BC
and $29:E8C4 (file $14E8BC and $14E8C4). Both Installer markers
supply Y=1304. Their route headers move them to 1320. The positive
breakable control is $29:E6BF (file $14E6BF).

### Suspended and falling Bleckers

Events 10, 13, 19, 23, 27 and 28 were checked with sets 0, 5 and 13.
Events 103 and 104 use set 8. After initialization the probe
changes the resource attribute entry to the opposite value.
The slot still emits fourteen pieces on the original row while
suspended, on the alarm latch and on the following release even
with $1F57 clear. The phase/substate pairs are 0/0, 0/1 and 2/0.

An isolated positive return at $08:D79A (A=1, N=Z=0) produces
a temporary row 0. On the next visit the saved +$33 restores
the original row. This tests the flash branch without supplying
a weapon trajectory. The spotlight's [fixed red component](https://github.com/sharivan/XSharp/blob/999a448e642383ac27becbd99b747a622864db12/docs/levels/x2-centipede-alarm.md)
is a separate operation on upper OBJ rows.

### Moving blocks, replacements and installed receivers

For every [Installer](../native-code/x2/x2-actor-installer.md),
hold player X at the $06:D16E threshold to test waiting with
the alarm off and on. In a separate run set player X one pixel
past it, Y=40, center the camera on each current body before
its visit and set the alarm once every three visits. Update 0
is the first call after initialization. These controlled visits
are local to each route. They do not imply the listed cameras
or player coordinates occur in a continuous stage run.

| Event | Set | Initial body | Threshold | First OBJ 5 | Last update | Installed OBJ 5 centers |
|---:|---:|---|---:|---:|---:|---|
| 34 | 5 | 1816,424 | 1760 | 252 | 292 | 2024,376 |
| 36 | 6 | 2120,328 | 2072 | 200 | 234 | 2216,328 |
| 37 | 6 | 2312,280 | 2320 | — | 111 | — |
| 38 | 6 | 2584,392 | 2408 | At initialization | 173 | 2424,392 and 2376,392 |
| 39 | 6 | 2744,296 | 2696 | 40 | 103 | 2792,392 |
| 40 | 6 | 2648,296 | 2696 | — | 83 | — |
| 41 | 6 | 2968,296 | 2912 | — | 382 | — |
| 106 | 8 | 6568,1320 | 6480 | — | 123 | — |
| 107 | 8 | 6616,1320 | 6656 | — | 124 | — |
| 110 | 8 | 7080,1464 | 7004 | — | 93 | — |

The ten routes cover 1,728 updates including the retirement
calls. Each bank used by each route is checked on pose 0 and
locking poses 3–7. Marker 38 at X=2424 produces a first body
160 pixels farther right. A camera centered at that marker
omits the body on initialization. Centering on the actual body
admits it. Markers 39 and 40 share an origin, load different
route headers and diverge in palette on update 40.

The breakable route at 38 keeps row 5 on replacement at 77.
The other three changes to row 5 go through $2A:CA99. All
five installed receivers enter with subtype $80 and use
$2A:C9D8. They each emit eighteen components on row 5.

## Evidence for the implementation

At [999a448e](https://github.com/sharivan/XSharp/tree/999a448e642383ac27becbd99b747a622864db12),
the [compiled control](../../../tools/parity/test_x2_centipede_art_control.py)
checks the symbols against the reference and verifies that both
embedded PNG/JSON pairs match that revision. It exercises the packaged
actor fixtures without a graphics device. All 591 visible Installer
observations use the same base key, `Installer.Data.Key`. The 13
listed source files, the four art inputs and the level package are
unchanged at [ec8ed7b1](https://github.com/sharivan/XSharp/tree/ec8ed7b1f05dcf0276c00523dfdbc5686c5e08a7).
This comparison covers those files only. The compiled run used
`999a448e`.

| Pattern | Visits counted from spawn | Reported OBJ | Base key | Poses |
|---|---|---:|---|---|
| 0 | 0–252 | 4 | Installer | 0 and 3–7 |
| 0 | 253–292 | 5 | Installer | 0 and 3–7 |
| 3 | 0–173 | 5 | Installer | 0 and 3–7 |
| 7 | 0–123 | 4 | Installer | 0 and 3–7 |

The CPU table above starts with the first update **after** spawn.
Its 252 therefore corresponds to managed observation 253 in the
pattern 0 comparison. Both members of the shaft pair report
Blecker, pose 3 and OBJ 6 in the compiled fixture.

The [sheet loader](https://github.com/sharivan/XSharp/blob/999a448e642383ac27becbd99b747a622864db12/XSharp.Enemies.Common/EnemyDefinition.cs#L159-L175)
builds one palette from the definition. The [actor](https://github.com/sharivan/XSharp/blob/999a448e642383ac27becbd99b747a622864db12/XSharp.Enemies.X2/Enemies/Functional/Installer.cs#L29-L34)
reports the correct OBJ row. The [stage color pass](https://github.com/sharivan/XSharp/blob/999a448e642383ac27becbd99b747a622864db12/XSharp/Engine/SnesColorComposition.cs#L200-L224)
groups rows 4–7 together. That grouping controls eligibility for color
math and cannot select different base colors between 4 and 5.

The private asset comparison reads the reference images in memory
and checks all 18 Blecker and 11 Installer poses. It expands each
five-bit channel by shifting left three, as in the reference data.

- Every opaque Blecker color occurs in the loaded row shared by
  banks 6 and 7. Every opaque Installer color occurs in bank 4.
- In Installer pose 0, **1,356 of 2,268 opaque pixels** use colors
  absent from bank 5. Each maps uniquely to one of the four differing
  indices. The original bank 4 components at those indices differ
  by at most one five-bit step. At the same indices in bank 5,
  1,088 pixels would have both red and blue greater than green.
- The same bank distinction affects 1,135, 658, 396, 668 and
  1,151 pixels on locking poses 3, 4, 5, 6 and 7 respectively.

For a local regression, inspect the pre-alarm color source selected
for a solid and a breakable body at pose 0, then repeat across the
replacement at event 34 and the installed receiver from 38. Check
the four differing entries before applying the common red addition.
Changing just the reported OBJ number would leave the common source
key untouched. The checks do not sample a desktop framebuffer or
establish whether a later backend remaps the indices.

## Reproduction

Run `python tools/parity/test_x2_centipede_palettes.py` from XSharp
for the package checks. Set `XSHARP_TEST_ROM_X2` to the private
USA image for the CPU and HG51B runs. Also set
`XSHARP_TEST_BLOCK_ART=1` for the source color comparison with
Pillow and Git revision `999a448e` present.

For `python tools/parity/test_x2_centipede_art_control.py` set
`XSHARP_TEST_CLOCK_BUILD` to the corresponding .NET 9 test output
with dependencies, embedded X2 enemy resources and portable symbols.
The original test checkout needs `05.xlevel` in its Sandbox path
relative to the compiled caller file. These tests do not write
to the level package or the ROM. With both Git objects available,
set `XSHARP_TEST_FIELD_SOURCE=1` to repeat the 18-file comparison.
