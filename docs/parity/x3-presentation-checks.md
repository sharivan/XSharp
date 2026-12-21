# X3 presentation checks

## Damage response

The US X3 image (SHA-1 B226F7EC59283B05C1E276E2F433893F45027CAC) uses
$02:DF64 to clear the OBJ bank bits in $11, restore $38 when bit 1 of
$09CC is set, decrement $37, then restore $38 on expiry. The initial
accepted hit clears those bits immediately (Blast Hornet at $39:9E3F).
The visible colors of OBJ bank zero match $0C:B102..B11F. The first color
is transparent. XSharp keeps the ordinary animation palette current while
the flash is displayed.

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

Each descriptor loads 32 colors. For each body slot 1 through 15, match
both RGB555 expanded by a left shift and the sheet variant with the low
red and blue bits cleared (RGB mask F0F8F0). This identifies all 24 body
shades of each sheet unambiguously, including Hornet's separate wings.
FlashIndices uses zero to retain the original sheet color for the other
15 entries. Transparent index zero remains transparent. The other six
packaged boss atlases use 16 entries each.

X3BossSnapshotTests checks the X3 ROM branch, stage records and colors
when XSHARP_TEST_ROM_X3 is present. Without an external ROM it still checks
all 256 starting phases and the color coverage of the embedded body and
wing rectangles. BlastHornetSmoke and BlizzardBuffaloSmoke check the
runtime palette at nonlethal buster contacts, sample a body color and
an independent effect color on the first hit, and observe four consecutive
updates after selected hits. This verifies color-to-slot mapping on the supplied
sheets. Full pixel comparisons of all eight fights remain open.

## Horizontal air dash and damage poses

The 809-update local Hornet recording included five air dashes. The old
presentation selected GoingUp or Falling for 68 of 85 dash updates.
Selecting dash cells first kept the simulation trace unchanged and gave
15 PreDashing and 70 Dashing samples. This checks animation selection,
not rendered pixels. The X3 movie recorded for Frost Shield supplies a
separate reference for the dash startup and hold ($04:8AB6, $3F:D03E,
$3F:D06C). XSharp still shares a startup cell across the two native poses.

The damage row in X[small].png uses X2 coordinates. X.png has different
horizontal gutters in the X1 and X3 panels. DamagePosesKeepConnectedPixelsWithinEveryArmorCrop
checks the boundary of ten poses for each of four parts and three games.
The two X2 wall-shot helmet cells reach one row above the blue pose.
The DX9 readback checks that their world pivot stays fixed.

AtlasBoundsTests checks packed source rectangles with adjacent JSON manifests.
Identical rectangles may be reused. Transparent padding may overlap. The
test cannot prove pose identity, timing or layer order, or detect a wrong
selection that remains completely inside a rectangle.

## Open cases in Blast Hornet

- The station deck and suspended Chimera are still procedural stand-ins
  (DeckPixel and VehiclePixel). No verified existing replacement was found.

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
