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
- $84:B629 samples HP every 64 updates. At least three HP lost, a
  nonzero low two-bit random draw and no live slime allow four $19
  projectiles. $83:A8BD handles bouncing, pooling, trapping and release.
  A new button press spends six hold ticks instead of one.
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
