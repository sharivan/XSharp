# B195 · What each Kaiser display control changes

ENG-20261229-16, X3 USA. **Display 6873** is the first
presentation where applying the armor tint to the original
tile colors would visibly change the hull. All 3,537 visible
BG2 points on that display are affected. **Display 6743**
already distinguishes the resource input, horizontal position
and priority of the last link. The four checks can therefore
fail separately.

This uses the [early wall control](b195-kaiser-exit.md), which
shortens each fight by changing the boss HP to one after its
first accepted hit. `t` counts command producers after lethal
Kaiser contact. The interval starts with the first displayed
defeat palette and ends at the last enabled BG2 display.
It includes every t153–642 and every physical display
6743–7331. The next display retains the four records but
disables BG2. No Windows image is assumed here.

## At the same screen coordinates

Each comparison changes only the fields listed. The reference
is the recorded BSNESv115+ screen. Test each color at RGB5
precision, keeping the vertical sampling convention, physical
OAM order, remaining backgrounds, screen mask and CGRAM of
that display. Keep index zero transparent.

| Change | Affected visits | Different points on first presentations | Affected displays | Different points with holds |
| --- | ---: | ---: | ---: | ---: |
| Horizontal offset alone | 369 | 1,829,058 | 468 | 2,584,219 |
| Last link at OBJ3 | 357 | 57,439 | 456 | 73,574 |
| Builder input under tile tint | 235 | 907,993 | 334 | 1,287,788 |
| Actor tint on original input | 268 | 1,047,947 | 332 | 1,305,835 |
| Builder input and actor tint | 357 | 1,408,575 | 456 | 1,808,543 |
| Camera, priority and both color controls | 369 | 2,354,953 | 468 | 3,128,489 |

The first-presentation column uses 490 admitted lists
and 5,997,275 samples. Including holds gives 589
displays and 7,210,954 samples. Counts for different
controls can overlap. The joint row recomputes the winners
and colors. Adding the other rows gives a different answer.

* **Camera.** The live BG2 offset words are `$FFA1,$F400`.
  Foreground (1792,2560) gives scroll (801,−512), or (33,0)
  on the single page. The compiled combat camera, given the
  observed low bytes, returns (161,0). Replacing the effective
  scroll with those values moves the hull 128 pixels. The
  two projections each contain 5,822 opaque points and are
  disjoint. Both include the one-line vertical lookup offset.
* **Priority.** `$0D58,$0D98,$0DD8,$0E18` submit attributes
  `$39,$39,$39,$29` after masking the top bits. Keep the first
  opaque OBJ in slot order, then try priority three instead of
  two only for the last link, type `$44/02`. That link is the
  first opaque OBJ at 448,687 points. High BG2 covers
  96,049 of them, high BG1 covers 0.
  Of the covered points, 22,475 have
  equal colors. On 6743, at (55,96), high BG2 index 90 wins
  over slot 76. Raising the link changes that color.
* **Input.** Read the builder source `$0C:E40E` (file
  `$06640E`) or the observed target `$0C:E4E8` (file
  `$0664E8`). With the compiled background tint applied to
  both, only visits 153–223, 226–233, 236–243, 246–315, 318–325, 328–335, 338–399 have visible
  mismatches. On 6743, (129,65) has BG2 index 95. The
  horizontal control selects index 37 there instead.
* **Selector.** Apply the compiled armor tint to the observed
  input. The physical palette matches the managed tile and
  armor controls independently on all 15 opaque entries of
  both rows. Replacing one with the other affects visible
  points on visits 248–315, 318–325, 328–335, 338–521. At (129,65)
  on 6873 both the original source and the alternate tint
  address local index 15. The resulting colors differ.
* **Input and selector.** Applying the compiled hull tint to
  the builder input changes 1,808,543 visible points.
  The source row alone has ceased to matter by visit 400.
  The tint path still matters until 521.

## First presentation of selected lists

Covered counts link points hidden by BG2. Each other control
column counts changed colors. Hull counts the visible BG2
points in the reference image.

| t | Display | Hull | Covered | Link raised | Camera | Input | Selector | Both colors | Joint |
| ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| 153 | 6743 | 4,471 | 185 | 159 | 8,451 | 4,471 | 0 | 4,471 | 8,360 |
| 223 | 6844 | 4,157 | 185 | 159 | 8,137 | 4,157 | 0 | 4,157 | 7,984 |
| 224 | 6846 | 4,165 | 185 | 0 | 316 | 0 | 0 | 0 | 316 |
| 247 | 6871 | 3,960 | 185 | 159 | 7,940 | 3,960 | 0 | 3,960 | 7,787 |
| 248 | 6873 | 3,537 | 185 | 185 | 7,543 | 3,537 | 3,537 | 3,537 | 7,541 |
| 308 | 6963 | 4,152 | 180 | 180 | 7,821 | 4,152 | 4,152 | 4,152 | 8,002 |
| 316 | 6972 | 4,083 | 137 | 0 | 387 | 0 | 0 | 0 | 387 |
| 318 | 6974 | 3,800 | 149 | 149 | 7,503 | 3,800 | 3,800 | 3,800 | 7,684 |
| 400 | 7089 | 3,983 | 178 | 178 | 526 | 0 | 3,983 | 3,983 | 4,532 |
| 521 | 7210 | 3,541 | 161 | 161 | 161 | 0 | 3,541 | 3,541 | 4,167 |
| 522 | 7211 | 3,092 | 161 | 0 | 0 | 0 | 0 | 0 | 0 |
| 642 | 7331 | 3,543 | 100 | 0 | 0 | 0 | 0 | 0 | 0 |

The cyan interval of [the burst comparison](b52-sigma-colors.md)
has 26 producer ages outside its three white pairs. Across
30 corresponding displays, the selector changes
122,516 visible points. On the 6
white displays in this group, both selectors agree. Position
can still matter. For example, on 6972, (102,72) has index
90 and moving just the hull uncovers index 174. From 7211
through the final enabled display, even the joint control
gives the same RGB5 colors. At 7211 there are still 161
points where BG2 covers the last link.

### Selected instructions

Widths are in bits. File offsets refer to the headerless
LoROM image. The scroll routine uses DBR=`$06` and D=`$1E98`.
The last two stores execute from the WRAM copy.

```asm
; Bus       File    A  X   Instruction
$00:E28E  $00628E 16  8   LDA $1E5D         ; Mode $0E. Foreground X equals $0700.
$00:E291  $006291 16  8   LSR A             ; Half X is $0380.
$00:E292  $006292 16  8   CLC               ; Clear the carry before adding the word.
$00:E293  $006293 16  8   ADC $0A           ; D=$1E98. Add $FFA1, giving $0321 with C set.
$00:E295  $006295 16  8   STA $05           ; Store the horizontal target.
$00:E1AB  $0061AB 16  8   LDA $1E60         ; Read full camera Y, $0A00.
$00:E1AE  $0061AE 16  8   CLC               ; Ignore carry from the X calculation.
$00:E1AF  $0061AF 16  8   ADC $0C           ; Add $F400. Result $FE00, N set.
$00:E1B1  $0061B1 16  8   STA $08           ; Store the vertical target.
$03:8F90  $018F90  8 16   STA $6224,Y       ; Transfer the low six bits, $29 for the last link.
$08:80D4  $0400D4  8 16   STA $210F         ; At $7E:20D4. Send $21 and then $03 via $20D9.
$08:80DE  $0400DE  8 16   STA $2110         ; At $7E:20DE. Send $00 and then $FE via $20E3.
```

## Scope and regeneration

For each display the test uses the union of the two opaque
BG2 projections plus every other point where the last link
is the first opaque object. It checks the original output at
every point. Lines exceeding a conservative 32 OBJ or 34
eight-pixel slivers are excluded. This excluded 0
samples. Each of the three relevant VRAM histories must match
a complete snapshot by SHA-256.

The [compiled setup](b195-kaiser-tint.md) uses .NET 9 Release
at `ce0f310a6`. It checks 21 portable PDB documents. Against
`78be450ea` the two exceptions are the base boss and the
unused portions of the test fixture described there. The
control uses two tile rows in the lighting fixture and calls
the actual sprite methods with the builder row on the hull
and the observed row on the owner. The last link and camera
use their real getters on supplied fields. No chamber motion,
collision or rendering is simulated by this host. This is a set
of changes to the original projection. It does not establish
the position or color of a packaged XSharp pixel. The two
other games do not have this Kaiser scene.

From `tools/parity`, set `XSHARP_TEST_ROM_X3` to the pinned
USA image. Set `XSHARP_TEST_KAISER_CONTROLS` to the private
directory containing the `lift` pair and
`XSHARP_TEST_X3_KAISER_BUILD` to the trusted test output.

```sh
python -B managed_x3_kaiser_projection.py --base "$XSHARP_TEST_KAISER_CONTROLS" --directory "$XSHARP_TEST_X3_KAISER_BUILD"
python -B -m unittest test_x3_kaiser_projection
```

Add `--write` to regenerate the report. Keep the captures,
game data and local build out of Git.
