# X2 Refleczer collision and launch

The X2 USA source span at `$2F:F653..F882` matches the SHA-256 receipt in
`direct-control-source.json`. The emitter selects `$06:D54F`. Its contact box
has half-extents 9,9 centered one pixel below the origin. The horizontal
mirror in `$08:D865` does not reverse the vertical offset. The second box at
`$06:D554` has the same size and a facing-dependent horizontal offset.

`$2F:F743` adds muzzle offsets to whole coordinate words. The child clears
both fractions on initialization. When charge finishes it selects
`$06:D559` for a centered 4 by 4 contact box. The terrain routine at
`$08:CD5E` reads the following rectangle at `$06:D55E`, centered at the
same point with 4-pixel radii.

The focused regression checks all eight orientations, the two body boxes,
integer launch from a fractional origin, the release boundary, signed velocity,
charge transition, both beam boxes and first movement. Previously the body
used the 28 by 20 art envelope, fractional offsets reached the child and the
beam used its smaller contact rectangle for terrain. Terrain resolution
still uses engine sweeps. Offscreen cleanup and whole-scene timing need
a live comparison.

## Beam and trail allocation

Before the follow-up, a second moving update yielded no trail and all
eight occupied hostile-shot slots still admitted a beam. Both failures
are covered in `X2RefleczerTrailTests` alongside the orientation checks.

$2F:F719 requests one of the eight $1318 slots. Rejection still starts
recovery. $2F:F801 integrates an active shot, requests an effect every
second moving visit, then checks its terrain contacts. The effect takes
the integrated whole-pixel origin and retains the two fractions in its
own $1818 slot. A full pool skips the request without incrementing the
beam count. Six outstanding trails block further attempts.

The $18 callback at $03:EC45 checks the prior marker before advancing
selector four from the existing Refleczer sheet. The four frames start
at 16 and the last marker is consumed on visit ten. It decrements +$35
at the original beam address even after that record becomes vacant or
is reused. Regressions cover the two capacities, rejected attempts,
recycled fractions, slot reuse, underflow, invalid addresses and bounds.
Exact slot order across an entire Crystal Snail replay remains open.
