# X1 Amenhopper projectile receivers

On the X1 USA revision pinned by [the source manifest](../amenhopper-source.json),
the hostile projectile at $82:8D97 calls the player and weapon services before
drawing. Both $84:9B03 and $84:9B43 test the previous draw flag at $0E before
checking overlap. Cleanup at $82:83A3 clears it. The draw service at $82:80B4
sets it for an object in range. A failed draw removes this projectile.

The six grounded and five water lifetimes in the existing
[ground](../captures/amenhopper-projectile-inputs.csv) and
[water](../captures/amenhopper-water-projectile-inputs.csv) inputs all enter
mode zero with draw zero. Both receiver results are zero in the corresponding
first-update services. The live bridge previously allowed an overlapping
player or weapon to explode a new projectile before its first draw.

The bridge now samples the preceding draw before advancing motion. Terrain,
random selection, fuse initialization and the first draw still run. The
capture model continues to consume recorded service results in source order.
The focused tests supply overlaps during initialization and the next update
for falling and stationary projectiles, including player priority, lethal
weapon drop row FF and silent removal on a failed first draw.

This review covers the projectile's polled receivers. It does not certify
global slot scheduling, externally delivered damage or whole-stage timing.
