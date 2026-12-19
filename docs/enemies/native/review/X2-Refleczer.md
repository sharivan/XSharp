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
still uses engine sweeps. Trail particles, native projectile allocation,
offscreen cleanup and whole-scene parity remain outside this review.
