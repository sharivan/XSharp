# Rangda Bangda in Sigma Fortress II

The optional X1 module resolves enemy 5D to [RangdaRoom](../../../XSharp.Bosses.X1/RangdaRoom.cs).
The base type remains available to hosts without that module. X1/10 already
contains the door at (5112,103) and controller at (5344,128). The exporter
preserves these placements. All coordinates below are relative to the final
screen at (5120,0). No live ROM lookup or level patch is required.

[Source catalog](../../../MegaEDXCore/Research/mmx1-rangda-bangda.json) ·
[Table checks](../../../XSharp.Tests/X1RangdaTests.cs) ·
[Packaged test](../../../tests/XSharp.LevelSmoke/RangdaSmoke.cs)

## Controller and parts

* X1 USA v1.0 `88:A985` dispatches the room. The introduction waits for
  X and the camera to reach the arena. Palette programs B8, BA, BC, BE
  run eight updates apart. The engine applies the foreground bank at
  `85:F880` and approximates the OBJ ramp by shading the component sprites.
* `88:ACDD` allocates right eye (184,83), left eye (72,83) and nose
  (128,136). Each has its own damage and action state. The shared gauge
  sums 10 + 10 + 12 at `88:AD66`. Only exposed parts deal six contact
  damage or accept shots. A hit temporarily replaces receiver row 7 with
  row 5 for 60 updates. Weapon column 27 remains effective during recovery.
* `88:AAC1` selects one to three eye activations. With two eyes the
  pair and side are separate random draws. A single survivor draws from
  the last two entries at `86:D524`. Commands 02, 04, 06 and 08 select
  the stationary green shot, blue chase, red split and stationary red
  volleys respectively. Stage 0A object list 08 places resource 8F in
  row 4. The single shot keeps that row. The chase selects row 5 and
  the two red attacks select row 6, including the closing poses.
  The volley counter decrements before firing. The split assigns two
  offsets to projectiles and one to the moving eye. The chase halves
  the integer distance at `80:CEB0` and fires no projectile.
  [Command tests](../../../XSharp.Tests/X1RangdaEyeTests.cs) verify
  all four choices against the [original slot and palette checks](../../../tools/parity/test_x1_fortress_victory.py).
* Projectile 26 at `88:8000` advances at two pixels per update along
  one of 32 headings, uses a radius of two, deals two damage and retires
  offscreen. Projectile slots start at $1428. The room, eyes, nose and
  moving walls share the enemy bank at $0E68.

## Geometry and exit

Wall actors 60 close at one pixel per update for 65 and 63 ticks.
Command 0 stamps vertical strips of map 0258. Command 3 sets the inner
columns to 0259 and 0257. During the 64-tick return, commands 4 through
7 restore four pairs of eleven-cell columns from the inside out. The
level keeps each change local to this scene. The scripts start at
`84:BA50` and the stage command directory at `84:B953`.

Both moving edges use group 9B image 1C, eleven copies of tile 02.
The east edge mirrors the west edge. The first column raises the edge
above the high tiles at `88:B604`. Restoration command seven lowers it
at `88:B684`. The adjacent strip on the sheet is filler.
`88:B610` clamps the integer player X at equality, keeping the existing
fraction. Airborne X overlaps the wall by one pixel. The second probe
at `88:B5A9` uses the 22 × 88 half extents and tests both axes for
wall kicks. [Wall tests](../../../XSharp.Tests/X1RangdaWallTests.cs)
check both sides, the repeated edge texture, two draw calls, the map
priority change, contact, sliding and a kick during closure.

The nose descends to (128,144), then chooses horizontal speed ±1.5 and
vertical speed -1.5. The radius-12 damage box differs from the terrain
descriptor at `86:D560` (16,16, inset 4). `84:91BE` resolves the
actual map after movement. The component reverses the contacted axes.
Only after bouncing can it return through the half-open box [-8,8) on
both axes. It rises at half a pixel per update. With no surviving eyes
it can launch again without opening the walls.

When the last component breaks, map command 2 removes six spikes.
The implementation allows 40 updates before locking control, then uses
255 explosion updates, 192 flash updates and 62 fade updates before
notifying the game manager once.

## Scope of validation

The LevelSmoke case starts at checkpoint 3, walks through the door,
checks health and control, fires an engine buster projectile at an
exposed eye, checks damage rejection and restores a save during wall
closure. It verifies the inner wall cells, the nose cycle, all 88
restored cells, removal of the spikes and a single victory notification.
God mode protects the unattended player after entry. Scripted weapon
contacts finish the encounter. This does not certify a controller-only
clear or complete parity with an original movie.

The existing project sheet supplies the visuals. Remaining work includes
exact OAM poses and palettes, debris and trails, the full
set of destruction orders and original HDMA flash geometry.
The current defeat effect applies a uniform fade to both layouts.
