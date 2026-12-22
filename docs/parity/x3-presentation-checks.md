# X3 presentation checks

## Damage response

The US X3 image (SHA-1 B226F7EC59283B05C1E276E2F433893F45027CAC) uses
$02:DF64 to clear the OBJ bank bits in $11, restore $38 when bit 1 of
$09CC is set, decrement $37, then restore $38 on expiry. The initial
accepted hit clears those bits immediately (Blast Hornet at $39:9E3F).
The visible colors of OBJ bank zero match $0C:B102..B11F. The first color
is transparent. XSharp keeps the ordinary animation palette current while
the flash is displayed.

An ordinary hit at $39:9E3F loads 60 and immediately clears the bank.
The Gravity Well interruption is different. At $39:9BE3 the pulse loads
120 and calls $02:DF64 at $39:9BF1 in the same update. On release,
$39:9C42 loads 120 and $39:9C61 jumps to $39:9DF6, which also calls
$02:DF64. Both routes can show the regular palette at 119. Testing only
whether the timer increased would incorrectly force a flash on that tick.

The eight Maverick controllers supply their own recovery timers, including
changes during weakness reactions. Hornet and Buffalo each have 39 visible
colors in a combined sheet. To find their body slots, follow the graphics
load record into the palette table at $86:8180. The table entry is a bank
$86 pointer to a length byte followed by the low word of the bank $0C
color data. Do not round that pointer down to a 32-byte boundary. Doing so
shifted every body index by four entries.

| Stage | Load record | Graphics | Palette offset | Descriptor | Body row | Other row |
| --- | --- | --- | --- | --- | --- | --- |
| Blast Hornet | $88:89CF | $23 | $EC | $86:8579 | $0C:E9A8 | $0C:E9C8 |
| Blizzard Buffalo | $88:8A4A | $5A | $FC | $86:85A5 | $0C:EAC8 | $0C:EAE8 |

The other six sheets use a single indexed body row. Compare each visible
slot directly to its stage record before substituting OBJ bank zero.

| Stage | Load record | Graphics | Palette offset | Body row |
| --- | --- | --- | --- | --- |
| Gravity Beetle | $88:8B06 | $59 | $FA | $0C:EA88 |
| Toxic Seahorse | $88:8BA9 | $99 | $182 | $0C:EF08 |
| Volt Catfish | $88:8C63 | $CD | $1FE | $0C:F1E8 |
| Crush Crawfish | $88:8CF7 | $5F | $FE | $0C:EB48 |
| Tunnel Rhino | $88:8DAB | $1D | $3E | $0C:E628 |
| Neon Tiger | $88:8E45 | $26 | $122 | $0C:EC08 |

Hornet and Buffalo load 32 colors each. For each body slot 1 through 15, match
both RGB555 expanded by a left shift and the sheet variant with the low
red and blue bits cleared (RGB mask F0F8F0). This identifies all 24 body
shades of each sheet unambiguously, including Hornet's separate wings.
FlashIndices uses zero to retain the original sheet color for the other
15 entries. Transparent index zero remains transparent. The other six
packaged boss atlases use 16 entries each.

X3BossSnapshotTests checks the X3 ROM branch, stage records and colors
when XSHARP_TEST_ROM_X3 is present. Without an external ROM it still checks
all 256 starting phases and the color coverage of the embedded body and
wing rectangles. The eight packaged fight probes check the selected
palette during recovery, including expiration, using each controller's
timer and the player's logic clock. Hornet and Buffalo additionally
sample body and independent effect colors. These are controlled combat
tests. Full pixel comparisons of all eight fights remain open.

## Horizontal air dash and damage poses

The 809-update local Hornet recording included five air dashes. The old
presentation selected GoingUp or Falling for 68 of 85 dash updates.
Selecting dash cells first kept the simulation trace unchanged and gave
15 PreDashing and 70 Dashing samples. This checks animation selection,
not rendered pixels. The X3 movie recorded for Frost Shield supplies a
separate reference for the dash startup and hold ($04:8AB6, $3F:D03E,
$3F:D06E). The optional X3 package now provides distinct startup poses.

The original X3 USA code at $04:8AC8 calls $04:A63C, which uses sheets
00 or 18 for X and selects 4A on the separate nonzero +B6 branch.
$04:B967 resolves the script using the table at $3F:8000 + 3 * sheet.
The table shared by sheets 00 and 18 is $3F:CB64. Adding +6F ($50
normally, zero while shooting) to $16 selects rows $66 and $16 at
$3F:D03E and $3F:D06E. Recovery starts at $3F:D066 and $3F:D096.
$3F:D06C is the end marker of the ordinary recovery row. The separate
sheet 4A table at $3F:CC74 selects $3F:D04C and $3F:D07C instead.
The ordinary DMA table at $05:CE45 is selected through $06:B268.
Ground $04:8A30 and air $04:8AB6 both service fire requests before
checking for interruption. The paths through $04:8AB1 and $04:8B2B
advance the script. A stop request leaves the previous image visible
until recovery ($04:8B30 or $04:8B7A) runs. The first successful
update shows 54, the next two show 55, then 56 persists. Firing uses
57, 58, 59 respectively. Recovery returns to 54 or 57.

The X3 USA transfer records at $05:D17E/D190/D1A2 point to the
following consecutive ranges. Image numbers are decimal.

| Images | Source | Bytes |
| --- | --- | ---: |
| 54, 55, 57, 58 | $2E:B2E0 | 1248 |
| 56 | $2E:B7C0 | 1248 |
| 59 | $2E:BCA0 | 1312 |

The build retains these bytes and the original OBJ lists for sheets
00, 18, 5D, 5F, 5E from $0D:8000 in the X3 package (4474 bytes).
It never needs the ROM during play. X3 swaps white indices 1 and 13
for the shared player palette. A 64 by 64 cell with pivot (26, 16)
includes the outermost arm pixel on image 59. With both packages
present, each equipped piece uses the data from its own game.
Without a matching package the shared atlas uses one cell for both
startup poses and corrects the sustained pivot by (+5, +1)
when facing right. See [X2 dash findings](x2-strike-chain/README.md#x2-horizontal-dash-rendering).

`HorizontalDashPresentationTests.cs` checks uploaded index bytes against
independent per-image hashes, cell selection for mixed equipment and
the shared fallback through ground and air release. The shooting tests
use a registered buster factory to avoid creating audio or weapon
entities. These checks do not establish final GPU output or whole-movie
parity.

### X3 horizontal dash weapon attachment

In the US release, $01:8BA0 reads $09EF & $7F to look up the gun
for the current image. The ordinary player branch ($0A8E = 0) uses
$39:9000 and $39:9064. The held Tornado Fang uses the same image
at $01:BF62 with tables $39:90A0 and $39:9104. Both routines write
integer positions to the weapon record at +05 and +08, retaining
the fractional bytes at +04 and +07. Right-facing offsets in pixels
are relative to the integer player origin. Facing left negates X only.

| Image | Ordinary gun (X, Y) | Held drill (X, Y) | Drill pose |
| --- | --- | --- | --- |
| 57 | +30, -4 | +28, -3 | 12 |
| 58 | +30, -4 | +28, -3 | 12 |
| 59 | +33, +1 | +34, +2 | 12 |

In `Fixtures/Armor/x3-dash-buster.csv`, frame 3631 records image 59
and weapon 6. The player integer coordinates (2670, 1199) and shot
(2703, 1200) confirm the sustained offset. The firing row uses images
57–59 paired with plain images 54–56. The latter have no gun entry.

XSharp keeps the airborne dash in the falling physics state. The
weapon pass must use the horizontal animation clock, including the
outgoing pose on release and the first recovery update. Using the fall
pose (34) in place of 59 moves the shot 11 pixels inward and 10 upward.
`X3WeaponLaunchTests.cs` exercises the engine dispatch with retained
slot fractions. The other profile fallback for the held Frost Shield
remains available when X3 boots are equipped separately.

### X3 weapon attachment on ladders and walls

In the X3 USA image, $01:8B6B reads the facing and $01:8BA0 indexes
$39:9000 / $39:9064 with the player image ($09EF & 0x7F). The following
offsets are in pixels for a shot facing right. Mirror only X for left.
The launch writes integer coordinates while retaining slot fractions.

| Action | Selector and row | Update | Image (decimal) | Offset | Facing |
| --- | --- | --- | --- | --- | --- |
| Ladder | $29 at $3F:CE82 | firing | 74 | +14, -9 | left input, then right, otherwise current |
| Slide | $1F at $3F:D033 | 1–5 | 44 | +23, -7 | toward wall |
| Slide | same | 6–11 | 45 | +20, -4 | away |
| Slide | same | 12 onward | 46 | +18, -2 | away |
| Wall kick | $22 at $3F:D02B | 2–4 | 47 | +20, -6 | toward wall |
| Wall kick | same | 5–13 | 48 | +23, -9 | toward wall |

$04:9F51 calls $04:A62A for ladder facing. $04:8958 and $04:89A7
use the stored wall side and the slide marker. Count kick updates from
the request ($04:8837), which still shows the outgoing slide image.
The attached drill changes 45/46 to 40/41 at $01:BEC8 before using
$01:BF62 and its separate table. Both replacements have zero entries
in the regular gun table.

In the retained Tornado Fang memory capture, frames 855–859 use 44
facing right, 860–865 use 40 facing left, and 866–869 use 41 facing
left. The kick returns to right with 47 on 870–872 and 48 on 873–881.
Catfish Stage (heart tank) repeats the kick on 265–267 and 268–276.
These are player image and direction checks, with separate launch
regressions in X3WeaponLaunchTests. Whole-scene parity remains open.

### Damage and atlas boundaries

The damage row in X[small].png uses X2 coordinates. X.png has different
horizontal gutters in the X1 and X3 panels. DamagePosesKeepConnectedPixelsWithinEveryArmorCrop
checks the boundary of ten poses for each of four parts and three games.
The two X2 wall-shot helmet cells reach one row above the blue pose.
The DX9 readback checks that their world pivot stays fixed.

AtlasBoundsTests checks packed source rectangles with adjacent JSON manifests.
Identical rectangles may be reused. Transparent padding may overlap. The
test cannot prove pose identity, timing or layer order, or detect a wrong
selection that remains completely inside a rectangle.

## Blast Hornet station and suspended vehicle

The two geometric placeholders in the Hornet screenshots were the
station deck and the suspended vehicle. The X3 package now carries the
original 4bpp tile data, RGB555 rows, OBJ lists and animation scripts.
Repack from the US image with the following command.

```
dotnet run --project EnemyExtractor -c Release -- --rom <X3-USA.sfc> --x3-ride-armor --output XSharp.Assets.X3/Objects
```

- $02:E15C uses the descriptor at $06:E374 for event $2F. The stage 01
  load at $08:8922 selects graphics $3C with palette $96 ($0C:E848).
  The layout at $08:DAC9 uploads 12 tiles and then six starting on the
  next row. Treating the 18 tiles as contiguous loses the lower corners.
  Group $3F, assembly $0F:B4E7 contains 18 parts in a 96 by 24 rectangle
  with pivot (48, 8). The deck collision remains independent of this cut.
- $03:9428 reads the shared $25 resource slot. $03:DA0F selects transfer
  $68 plus the model at $06:F3C3. Records at $06:F6FC append the model at
  VRAM word $7400. The direct transfer size matters for Hawk and Frog.
  The station does not use their stage scatter lengths.
- $06:B517 selects groups $1E, $22, $3B and $3C. $06:B549 selects the
  corresponding palette offsets $E6, $194, $196 and $198 after doubling.
  All four point at $3F:D589. The final entry's signed displacement
  selects a loop within the action. Selector $1A shares the last entry
  of $03. The suspended Chimera uses image $12, 57 by 60, pivot (28, 21).

### Station selector and deployment

- $03:D70D calls $03:DAB2 to allocate five effect objects ($11).
  $02:F481 uses group $3E, with assemblies at $0D:9812 and scripts at
  $3F:9784. The stage 01 load at $08:8928 selects graphics $3B with
  palette $1C ($0C:B0E0). $08:DABF places eight tiles on each of two
  rows with a 16-tile stride.
- $06:D9DA places four icons at Y offsets -72, -48, -24 and 0. The
  signed window offset plus 16 places their centers 72 pixels to either
  side of the station. $02:F503 checks the inventory mask at $06:D9E8.
  The cursor alternates image $10 with $13, $11 or $12 every eight
  updates. $02:F514 advances the script even while hidden and restarts
  it on a row change. Only the drawing depends on station byte $3A.
- $03:D88C and $03:DB86 write inclusive window endpoints. The selector
  opens to 33 by 103 pixels. The three-pixel beam rises two lines per
  tick and expands to 63 pixels across. $03:DB11 configures the color
  window and masks OBJ pixels inside the beam. $03:DB75 varies the low
  three green bits with $09CC. The contraction keeps the last color
  through the final single-pixel column. The renderer draws the uniform
  band after the actors so a newly spawned vehicle cannot cover it.

X3RideArmorArtTests checks script boundaries and loops. With the supplied
image it also checks the packed data and compares all 237 decoded frames
against SpriteExtractor.Compose, including transparent pixels and pivots.
LevelSmoke --ride-armor-station samples the DX9 render target for two
selector phases eight ticks apart and checks the beam across the cockpit.
The two station probes and the hanger probe exercise vehicle selection
and gameplay. Full PPU compositing, pilot overlays, projectiles and exact
action timing against a recorded playthrough remain unverified.

### Ride Armor weapons and pickups

$01:C772, $01:C8BE and $01:C989 all set assembly group $3D and read
the chassis tile base at $0CE0. The assembly table at $0D:9788 is shared.
Each model supplies its own tiles above index $3F and its own palette.
The packet keeps the raw OBJ entries alongside the corresponding model.

- Kangaroo uses selector 1 at $3F:D74C. $01:C7E5 advances it before
  drawing, cycling images 6, 7, 8, 5. $01:C818 builds the shaft separately
  by incrementing image 9 before the first draw. Images $0A through $0F
  stay anchored at distance 108, Y+6, while the head travels at Y+5.
- Hawk selector 3 at $3F:D78F cycles $1A, $1C, $1D for two ticks each.
  The shot inherits facing from the chassis. Frog clears the mirror bit
  at $01:C9EB and selects $1E through $2D directly by absolute heading.
- $01:F13C selects group $3E for modules. The same 20 images used by the
  station include all three field animations. Selectors 5 through 7
  animate different rows from the Chimera icon.

The source test compares 29 additional weapon assemblies with the model
tiles and checks the corresponding script bytes. The module probe reads
the opaque 14 by 13 center from DX9 for all four poses over twelve updates,
in assembly order, then checks the RGB digest for the stage's model.
The same extraction command also writes `WeaponEffects.bin`. The runtime
reads it independently of the vehicle packet so the Frost Shield does
not load station graphics. The X1 demo does not require either resource.

- The common GFX $0A transfer at $06:F4A5 places 4096 bytes at VRAM
  word $6800. Group $17 uses absolute tile numbers from $80. The
  original $0C:B0E0 palette row ($1C) matches OBJ2 in the starting
  BSNES states of Frost Shield, Tornado Fang and Catfish Stage (begin).
- $01:F4DE advances selector 1 on initialization. Images 0, 1 and 2
  display for 4, 2 and 1 updates. The Hawk vapor at $02:F263 uses
  selector 0. It skips the first draw and advances before submission.
  Images 3 through 7 and $1F display for 5, 5, 5, 3, 3 and 3 updates.
  The final image spans two script rows.
- $01:F62B loads the tile and palette bindings for GFX $18. The X3/04
  water loads at $08:8B40 and $08:8B53 select palette $1C. Effect
  $0C/$42 takes group $1A selector 2 at $3F:AB50. Tiles $09 and $19
  each have three distinct horizontal pivots. The first four poses
  run once, then the final four repeat. All poses last five updates.
  Mine Tortoise also uses this sheet. $07:CF4E supplies $40 for the
  wake, and $07:CFB2 combines the caller flags with $02 before allocating
  effect $0C. $01:F62B uses the low nibble to select the animation.

The source-backed comparison covers the pixels and pivots of these
15 assemblies, the packet bytes and the script rows. Station and Frost
Shield probes check the running actors. Independent original slot order
and synchronized PPU captures across these sequences remain open.

## Blast Hornet roof support

X3 US $04:C17B checks the center before the left and right endpoints.
It adds four pixels on land or six in water, zero with +2F set. A center
hit returns before either side can substitute its own material. $04:BE95
uses one-based coordinates. The $04:C553 entries for materials 01 and 02
point at $04:C627 and $04:C63F. Both require the center flag and compare
the surface strictly below the one-based foot sample. Material 02 uses
eight minus half the one-based column, rounded down before subtraction.

On X3/01, X=3340 is column 12 of material 02 at map Y=1216. The expected
resting foot is 1216 - 1 + 8 - (13 >> 1) = 1217, including WORLD_OFFSET.
A vertical drop from Y=1140 used to leave the foot at 1216.25 indefinitely.
The stationary X3 controller now resamples grounded center support and
retains the fractional byte. This does not change falling sweep timing
or the X1 and X2 controllers.

LevelSmoke --hornet-roof checks eight vertical drops across both slope
halves, their seam and the flat roof. It requires ten consecutive stable
updates with zero velocity, standing state and the expected integer foot
height. The regression uses controlled starting positions. It does not
establish which trajectory was used in the screenshot or verify the
rendered roof silhouette against a recorded original-game approach.
