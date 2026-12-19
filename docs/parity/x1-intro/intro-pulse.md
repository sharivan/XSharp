# X1 Intro — player recoil spark

## Original behavior

Mega Man X (USA, Rev 1) uses a separate small-effect record for the spark
on X during recoil. The effect ID is `$0B`, variant `$00`. The dash effect
shares that ID with a different variant and has a separate lifetime.

* At `$81:870D`, bit 0 of the player's animation flags requests a spark.
  Script `$AF:A44F` starts with four ticks followed by one tick with the
  request set. The fifth recoil update therefore allocates exactly once.
  The captured pose checks that same bit at `$81:8F27`.
* `$81:9C70` calls `$82:82D3` to take the first free one of 31 records
  starting at `$1928`, stride `$20`. A full pool drops the request.
* `$81:F0D7` initializes the slot, sets the assembly to `$60` and primes
  `$AF:CB64` via `$84:8F07`. It copies the player's integer X/Y words,
  preserving the slot's previous fractional bytes. The first sample is hidden.
* On subsequent dispatches `$81:F103` updates the coordinates, then checks
  player state `$0E` from `$86:DC64` and the terminal flag. Either leaving
  recoil or reaching the end frees the slot via `$82:8398`. The captured
  state `$2E` thus allocates a slot for one hidden update.
* While active, `$82:80B4` checks visibility and `$84:8EEA` advances the
  script before display. Images 0 through 4 have four ticks each, but
  image 4 sets bit 7 on entry. Its first tick is visible and the next
  dispatch frees the slot while its timer is still 4.

## Reference observations

The seven Intro traces contain 121 occupied samples, 112 with the draw
flag set. Ranges below are inclusive, zero-based, and use the WRAM sample
index for each movie.

| Clip | Samples | Small slot |
| --- | --- | --- |
| 0 — first Bee Blader | 2100–2116, 2192–2208 | 2, 2 |
| 1 — second Bee Blader | 406–422, 498–514 | 3, 1 |
| 4 — TAScar | 548–564, 642–658, 818–834 | 0, 0, 0 |
| 6 — Vile | 786, 1568 | 0, 5 |

## XSharp coverage

`X1HurtPulse` participates in the native small-effect pool, follows the
player after the camera update and uses the existing `TakingDamage` cells
in the X sprite sheet. Those cells already combine the spark with blue
and bright recoil poses. The pose provider selects a cell without drawing
a second copy of X. The capture sequence keeps its own pose. Profiles
without native slots still use the existing release-only reservation.

`tools/parity/x1_intro_pulse.py` compares occupied slot, fixed-point position,
draw flag, image, timer, script cursor and animation flags on every sample,
including unexpected allocations. Before the change the trace contained no
matching actor for the 121 observations. The first replay after the change
matched all 121 and found no extra records across all 9,342 samples. This
check does not establish pixel equality of the composite player or the
timing of other small-effect variants.
