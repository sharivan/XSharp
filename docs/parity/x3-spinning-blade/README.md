# X3 USA Spinning Blade and fortress outcome

The uncharged weapon uses attack column $0A. This is one of the finishing
hits tested at $05:A553 for the pilot in stage 09. The fortress result
then feeds the [Doppler II route](../../levels/native-stage-variants.md).
The charged weapon has its own record ($13) and is still pending.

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
  into the optional X3 asset assembly. The test compares the embedded
  payload with the supplied source and integrates both axes separately.

The controlled encounter tests the lethal hit on Vile. Remaining work
includes impact debris, reflection and retirement timing, slot residue,
other enemy interactions and a frame comparison with a recorded run.
