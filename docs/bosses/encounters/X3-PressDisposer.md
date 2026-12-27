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
* $13:C86F selects a player or cargo test by the player's column.
  The warning toggles a two-pixel offset for 48 updates.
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

### Warning threshold and shared request

The room starts at ($1600, $0600). At local column 208 and beyond,
the player must be at or below row 128. To the left, cargo at column
192 or beyond can activate the press. Cargo cannot start a warning
when the player is at (208, 127).

~~~asm
13:CEEC LDA $09DD     ; integer player X
13:CEEF CMP #$16D0
13:CEF2 BPL $CF07     ; skip cargo entirely on the right
13:CEF4 REP #$10
13:CEF6 LDA $7FCD92   ; pointer to cargo actor
13:CEFA TAX
13:CEFB LDA $0005,X   ; cargo X
13:CEFE SEP #$10
13:CF00 CMP #$16C0
13:CF03 BPL $CF11     ; request warning or recall
13:CF05 BRA $CF48     ; no change
13:CF07 LDA $09E0     ; integer player Y
13:CF0A CMP #$0680
13:CF0D BPL $CF11
13:CF0F BRA $CF48
~~~

The idle timer at actor +$39 advances only when $7F:CD90 is zero
($13:C87D). Requests 1 and 2 become 6 and 5 to recall the tether
and nozzle. Request 3 sets the broken nozzle flag at $7F:CD96
and asks the tether to return first. Once the shared byte clears,
the next decision can post 4 and start the 48-update warning.
The actor reads the player and cargo positions in room coordinates.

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
