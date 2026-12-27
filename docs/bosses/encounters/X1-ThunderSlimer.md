# Thunder Slimer in the Power Plant

## Admission and map changes

The X1 US 1.0 event at (3126,929) dispatches through $80:F9D6 to $84:AE3D.
Stage 06 exports one `miniboss_thunder_slimer`. The camera event scanner
admits the encounter once per load. The actor owns the temporary camera
lock and leaves the Spark Mandrill boss slot alone.

$84:B8A2 selects the stage list at $84:C169. Programs 4, 5 and 6 place
foreground map $C6 at x=2896 and y=912,928,944 in eight-update steps.
At player x >= 3104, $84:B1EA starts the hold and camera handoff to
(3072,768). Programs 0, 1 and 2 repeat the seal at x=3072. After the
last eight updates X can move again. Program 3 opens the exit at x=3312
using $84, $8A, $8A. The engine restores the previous camera constraints.

The entrance holds the second background page. Visit 25 finishes the
entrance and leaves the body at the placement. Visit 26 runs setup and
the first active dispatch. $84:B3F3 uses the body and the stage pivot
(72,1112) to position the bubble drawn in BG2. $80:D55D consumes the
camera after movement. The held page follows the body until its owner
releases it. A later page selection invalidates the old owner.

## Combat and route differences

- $84:AE84 and $84:AF55 start the body at (3200,832) with 48 HP and
  contact damage 5. The centered charge lasts 32 updates followed by 60
  of recovery. $84:B110 reads the Storm Eagle flag ($1F90 bit 6).
  The powered stage emits sparks every eight clock ticks during recovery.
  The outage suppresses those sparks and the recovery flash signal.
- During pursuit the bolt spacing mask changes from 31 to 7 at low HP
  and to 3 while X is caught. $84:B5E4 creates projectile $18 at y+35.
  $81:B49C chooses animation 2 or 5 and shifts the dissipating bolt up
  by 68 pixels on the outage route. Flags index the boxes at $86:C2D9.
- $84:B629 samples HP every 64 updates. A zero low two-bit random draw
  bypasses the damage test. Otherwise the unsigned byte difference
  between the old and new HP must be at least three. A live slime vetoes
  both routes. A successful request offers four $19 projectiles.
- $83:A8BD handles bouncing, pooling, trapping and release. The ground
  trap and X keep independent fractions when exchanging integer words.
  X may turn, fire and attempt a movement action while the trap controls
  position. Fresh button presses spend five additional hold ticks before
  the ordinary decrement and sign test.
- $84:B695, $84:B74C and $84:B777 feed a horizontal displacement back
  into the rising body. Continue resolving terrain on the way up or
  the actor escapes above the room on the first rebound.
- Damage reads the 30-column rows at $86:F08B, $86:EF9B and $86:EFD7
  on arrival, during protection and after recovery. $84:B301 delays
  opening the exit after lethal damage.

## Assets and validation

Object graphics $5C, palette program $011C at $86:B327, assemblies $61
and $65 and scripts $AF:CB8C and $AF:CEE8 are packed in the X1 asset
module. The build checks the extracted bytes. Stage regeneration uses
`python tools/levels/regenerate_levels.py --game X1 --stage 6`.

The sprite selectors require both transfers. $86:8605 selects the
body row from $85:C280 at slot $80. $86:8609 selects the bolt and goo
row from $85:C360 at $90. $82:F965 sets bit 1 of $7F:835C and $82:F96F
clears it for the body. The first 17 group $61 frames use the body row.
The remaining bolt images and group $65 use the second row. The build
checks that row separately and preserves the existing resource hash.

The X1ThunderSlimer tests compare 300 controlled dispatches against
[the independent anchor record](../../parity/native-slimer-anchor/README.md),
check release ownership, exercise both random branches and compare
selected OBJ images on their assembly pivots. X1HeldSlime tests cover
capture, steering, buster input, fixed-point ownership and escape.

`ThunderSlimerTests` checks the source slices, damage and bolt boxes,
timing, repeated rebounds and delayed exit. Run LevelSmoke on X1/06
checkpoint 0 with `--thunder-slimer` for the powered encounter and add
`--original-object-slots` for the outage case. The test moves the camera
through the admission columns, then runs the actual player and camera.
It controls damage and player placement to exercise the encounter.

These checks do not establish frame parity. The per-scanline visual
deformation and PPU color blending still need a renderer implementation.
The controller reports flash timing. The engine currently uses its
existing explosion effect for destruction. Native debris, visual timing,
audio and continuous traversal still need comparison to the original.
