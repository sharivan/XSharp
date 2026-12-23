# Press Disposer in Doppler I

## Reaching the room

Select X3, stage 10, Bit and Byte destroyed, then checkpoint 3 in F8.
Walk right through the door. Checkpoint 2 belongs to the lower corridor
on the ordinary route. The selector preserves the native checkpoint IDs
even though each route lists only three choices. The explicit override
changes the map and encounter selection independently of player gear.
See [stage variants](../../levels/native-stage-variants.md).

## X3 USA code and data

The stage event $5A selects $13:C5FD. The room origin is (5632,1536).
The core sits at (208,64) relative to that origin. Its graphic moves with
BG2, whose resting camera position is (3840,1280). BG2 high priority
tiles appear above the lower foreground and below actors. The four
children created at $13:C643 are the nozzle, tether, roller and dispenser.
The object directory $06:CE9D contains their initial relative positions.

* $13:C6AC waits 30 ticks and increments HP every two ticks. On tick
  94 the room enables the conveyor through program 12 and starts music
  $1A. Program 13 restores the 14 cells after flooding or defeat.
* $13:C86F checks the player against (208,128) and the load against
  column 192. The warning toggles a two-pixel offset for 48 updates.
  The press descends 80 pixels over 20 updates, requests sound $49
  and a 60-tick shake, waits 120 updates and retracts over 80 updates.
  The contact records at $06:CE57 separate core, guard and crush damage.
  The vulnerability table at $06:E4A5 selects row $1B.
* $13:C97B handles four shots in two pairs with four ticks of recoil
  in each direction. The nozzle has independent HP and a 32-tick
  destruction phase. Pipe attachments use event $68 at $32:F73A.
  The hook at $13:CAF6 launches four links through $13:D094, event $67
  at $05:B159. It releases X at local column 200 and returns to 216.
* Projectile $1B uses the projectile table at $00:F8D8, entry $00:F90E
  through $00:F9C0 to $08:CEFD. The routine at $13:D2AC belongs to
  projectile $06. At $08:D264 horizontal speed is negative eight times
  the absolute integer X distance in subpixels. Gravity adds 64 subpixels
  per update. Floor contact starts a 120-tick residue timer.
* $08:D0E0 controls falling cargo. $08:D1C0 handles the flood after
  nozzle destruction. $08:D42C advances BG3 scroll from $138 to $150
  during the 96-tick pour. The final surface is at local Y 176. The belt
  stops and the press waits 50 ticks before rising.

## Packaged resources

The build reads the supplied X3 image. The OBJ sheet uses compressed
transfer $AD at $29:8A98, palette program $0152, assembly $85 and the
23 animation selectors at $3F:A765. The catalog's initialization field
$AB alone does not identify the graphics transfer. The 54 poses share
149 tiles. The two palette rows are kept separate.

$13:D1ED requests BG3 palette $54, stage 10 transfer 1 and map program
$70. $06:A15C copies six 2bpp tiles from $3E:FD80. $06:F5E9 loads the
32 by 32 tilemap from compressed block $69 at $23:9552. The first row
repeats $2802 through $2805 and the rows below use $2C01. The engine
presents the visible six rows. Both embedded resources are hash checked
by StageEffectResources.targets. The game reads no ROM at runtime.

## Validation boundaries

PressDisposerTests checks the source dispatch, code ranges, 38 damage
columns, HP cadence, motion, protected capture, nozzle destruction and
flood state. XSharp.LevelSmoke --press-disposer uses X3/10.xlevel at
checkpoint 3. It enters via the second door, observes the first projectile,
cargo and impact, then applies controlled damage to the nozzle and core.
It checks the flood, floor restoration and cleanup. The selector smoke
checks both checkpoint lists, reopening and dispatch.

These checks cover a functional encounter. Exact slot and RNG order,
the timing of individual child activations, projectile terrain probes
outside the flat chamber, the liquid's color math and particles, the
destruction presentation and frame-by-frame visual agreement still need
an original-game reference. No movie is certified by these tests.
