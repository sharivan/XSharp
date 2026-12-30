# B61 · Gas pipe ignition by the published tail

The [movement run](README.md) identifies both vents. The
[body controls](contacts.md) show which descriptor survives a shot.
The [pipe cases](../../../tools/parity/test_x2_morgun_vents.py)
and [CPU listing](../native-code/x2/x2-shared-02cb81.md) measure
the next slots in the same pass. Times below count setup as zero.

## Two natural ignitions

In stage 04 the marker 76 actor enters slot `$0D18`. The upper pipe
at (2662,295) occupies `$0D58`, and the lower pipe at (2666,343)
occupies `$0D98`. Their initial 30-visit wait ends on 30. Only phase
zero modulo four presents gas. Visit 32 first sets the eligibility
bit, so the scan first examines candidates on 33. A nonzero display
phase can still trigger ignition.

| Visit | Published tail center | Emitting gas center | Absolute separation | Summed radii | Outcome |
| --- | --- | --- | --- | --- | --- |
| 36 | 2617,310 | 2658,295 | 41,15 | 32,25 | Upper misses X |
| 37 | 2644,311 | 2658,295 | 14,16 | 24,21 | Upper ignites |
| 42 | 2648,320 | 2670,343 | 22,23 | 24,21 | Lower misses Y |
| 43 | 2649,322 | 2670,343 | 21,21 | 24,21 | Lower ignites on equality |

The emitter retains `$CDD8` on the ignition visit. The upper pipe
installs `$CDDD` on 38 and the lower on 44, each with 90 remaining.
In the upper-pipe control the normal player takes two damage at X
from -27 through 25 and Y from -21 through 23 relative to the pipe.
Visit 37 itself has no pipe damage. The upper pipe reaches six pulse
requests on visits 44, 60, 76, 92, 108 and 124. The 90th decrement
on 128 starts closing. Contact continues through 142. On 143 the
pipe restores gas, sets the wait to 120 and reaches submission without
testing the player.

## Three independent controls

1. **Earlier fatal hit.** Insert a normal buster into the body on 37.
   The upper pipe still finds the body at `$0D18`. Its `$C805` shape
   overlaps, but `+$3B` is zero so ignition fails. With the shot absent
   the tail at `$C85A` wins and ignition succeeds.
2. **First geometric winner.** Supply a duplicate eligible actor in
   a later slot. An earlier overlapping ID zero, ID two or unpublished
   Morgun prevents the later actor from winning. Setting the earlier
   actor's reaction gate at `+$30` instead skips it and admits the later
   actor. In XSharp `999a448e642383ac27becbd99b747a622864db12`,
   `GasPipe.cs:131` searches only Morgun instances. A wrong-class
   blocker is a direct control for that difference.
3. **Equality at the second vent.** Repeating the visit 43 test with
   body Y 308 at fractions 0, 200 or 255 always ignites. At Y 307 all
   three miss. With fraction zero the tail and gas touch at Y 331.
   `Morgun.cs:301–315` calls `Box.IsOverlaping`, whose default intervals
   exclude the maximum edge (`Box.cs:882–899`, `Interval.cs:84,184–231`).
   The natural Y fraction is 200. It gives positive overlap if the
   managed path keeps the same subpixel position. The integer-only
   control isolates an edge rule without assuming that it caused a
   visible miss.

## A zero-height tail during the jump

The stage 04 marker 71 jump reaches frame 40 on visit 126 at (2748,784).
The marker's low nibble thirteen selects high value fourteen. The
published pointer `$C891` also addresses the horizontal muzzle words.
Here it acts as a segment with radius 15 horizontally and zero
vertically. Facing right places its center at (2737,784).

The real pipe 72 at (2646,743) stays out of range. Move only the
emitting pipe to X 2741 and sample Y relative to 784. The original
scanner ignites at -12, 0 and +12, then misses at -13 and +13.
The height check in `Morgun.cs:309` rejects all five. The same CPU
probe checks both axes of each of the fourteen tail descriptors.
These are controlled geometry tests separate from the unmodified
two-vent placements. They measure CPU state and request sites only.
