# X3 USA Spinning Blade and fortress outcome

The uncharged weapon uses attack column $0A. This is one of the finishing
hits tested at $05:A553 for the pilot in stage 09. The fortress result
then feeds the [Doppler II route](../../levels/native-stage-variants.md).
The charged weapon uses a separate record ($13) with the same finishing property.

## Normal pair

* Selection table $06:B38F points to actor $0A. $06:B35A charges one
  energy point per trigger. $80:F826 dispatches to $01:A035.
* $01:A046 sets up the first blade and $01:A0C2 attempts to allocate
  another slot, copying the integer muzzle coordinates and setting the
  vertical flip. Each uses sound command $3F, assembly $0C and the
  centered half extents 13 by 10 at $06:B9BC.
* $01:A109 integrates both velocities via $02:D7C2. In screen coordinates
  the rightward shot starts at 1024 subpixels per update and loses 32
  per update. Horizontal displacement reaches 62 pixels at updates 31
  and 32 and returns to zero at 63. Vertical speed increases in magnitude
  by 16 per update. The cap of 192 applies after integration, so vertical
  steps from update 13 onward are 208 subpixels. The second blade mirrors
  the vertical motion. $02:D636 tests a 32-pixel margin around the view.
* $3F:8806 cycles through eight poses in twelve updates. The build reads
  palette $0C:B000, tiles $2C:AFA0 and the parts referenced at $0D:86BD
  into the optional X3 asset assembly. The resource contains the transfer ranges
  and OBJ records for all 74 poses. The tests compare the embedded data
  with the supplied source and integrate the two normal arcs independently.

## Charged disc

$80:F853 dispatches to $01:B423. With X3 arms, charging uses one point
plus two additional points ($06:B35A and $06:B370) before equipment
discounts. The disc alone has a hitbox ($06:BA82). $01:B4F2 requests
two more slots independently for the hub and the cable.

* $01:8C2F reads the firing image and the attachment offsets at $39:9000
  and $39:9064. The disc extends by eight pixels on odd updates until
  it reaches 80 pixels. Update 21 enters the 120-update wait.
* $01:B5B8 samples the held directional nibble from $0A0F ($00:E4C4).
  Up or down requests one revolution. The direction of rotation depends
  on the original facing. The wait expires before the last input check.
* $01:B5FE advances the angle by two bytes on odd updates. The 32 signed
  coordinate pairs at $06:BA86 describe the orbit. Its horizontal radius
  reaches 77 pixels and its vertical radius reaches 80. The cable selects
  the absolute pose $2A plus half the byte index, without horizontal flip.
* Losing the gun socket during rotation doubles the velocity pair from
  $06:E18E. The vertical speed changes sign for screen coordinates.
  A lost socket in straight extension or retraction launches at eight
  pixels per update along the original facing. $01:B671 retracts in
  eight-pixel increments, then releases the records.

The LevelSmoke --spinning-blade case uses X3 arms, charges from input,
checks the visual and damaging parts, steers upward, saves at the top
of the arc and compares the bottom and cleanup after restoration.
Run the same case with --original-object-slots for the native pool.

The controlled encounter tests the lethal hit on Vile. Remaining work
includes impact debris, reflection and retirement timing, slot residue,
other enemy interactions and a frame comparison with a recorded run.
