# B275. The X2 final shaft in the engine

The [CPU trace](b275-sigma-descent.md) and
[earlier host comparison](b275-sigma-descent-host.md) describe the
original discrepancy. Their historical inputs remain unchanged.
`X2SigmaShaftTests` exercises the current packaged stage separately.

## Reproduction before the correction

At `f3a1610e0`, with only the new tests installed, the all-parts
corridor still showed `BE7C2323…` at D355. The CPU selected
`48DF7D21…`. Entering the lower room directly found no
`animations/palette-3B.json` actor in either slot mode. A control
that reserved the remaining small slots just for the Darken visit
retained the first row, as expected for a failed allocation.

## Allocation and color source

The stage 5 package is unchanged. At build time the X2 asset and
boss modules extract a separate `X2ShaftColors` resource from the
local game data. Its inputs are the eight-byte player rectangle at
`$06:F033` and the five duration and color records reached through
`$05:8076`. The extraction validates the destination, length, relative
loop and SHA-256 of the 173-byte result. No runtime ROM access is needed.

On the Darken visit, `$2A:DF96` tries to claim a small slot once.
The dynamic program arms in the after-camera pass with integer origin
(3712, 3328). A dead player or a position outside
3584 ≤ X < 3839 and 2048 ≤ Y < 3200 suspends the clock.
The first eligible visit loads frame zero. Each subsequent interval
of 13 eligible visits advances one frame, with the final frame
looping. Slot exhaustion still allows the separate arena lighting.

## Checks

Run `python -B -m unittest test_x2_sigma_descent` from
`tools/parity` with the local USA image. For the packaged run, filter
the Release build of `XSharp.Tests` by
`FullyQualifiedName~X2SigmaShaftTests`.

* Start stage 5, variant `X2Final`, with the three Zero parts.
  D1 follows Zero's Done state. The test holds Right for D1–54
  and skips dialogue with Start.
* Check the integer player and camera Y and both palette copies on
  every visit D342–783. The expected hashes use the 15 visible
  little-endian BGR555 words in each CPU row at
  `$05:F094 + 32 × step`. The first transparent color remains
  transparent. The changes occur at D355, D368, D381 and D394.
* Verify the same live actor, its frame and its remaining count.
  Crossing the lower boundary at D542 leaves nine visits on its
  clock. The paired boss bands still change every 15 visits from
  D723 through D783.
* Repeat the corridor with the small pool full only on D320. The
  controller must keep both boss bands and never retry the allocation.
  Entering the lower arena directly covers the initial slot, player
  bounds and HP gate with and without original slot limits.

The tests compare simulated state, palette entries and the vertical
path. The earlier host comparison recorded X = 3705 at the crossing
and the CPU recorded X = 3703. Horizontal alignment, display pixels,
device timing and full movie parity remain open.
