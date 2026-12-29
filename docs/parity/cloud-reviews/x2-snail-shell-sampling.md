# Crystal Snail's shell, ground clearance and plume (B169)

## Why the shell looks higher than its collision box

The [original stage-six replay and CX4 measurements](https://github.com/sharivan/XSharp/blob/f7c2dad8/docs/parity/cloud-reviews/b169-snail-jet.md)
separate the actor's center, its contact shape and the final colored
row. At rest the center is Y=686. The 17-pixel radius reaches Y=703,
just before the floor at Y=704. During emergence the center rises to
681 and the radius becomes 22. The contact edge stays at 703.

The 48×48 source has a pivot at (24,24). Its straight copy has 950
opaque pixels and ends on row 38. At zero rotation the CX4 samples it
with a cosine of 4095/4096. The new picture has 1020 opaque pixels and
ends on row 39. This puts the lowermost pixel at Y=701 and leaves two
blank rows at the floor. A straight copy left three. Moving the actor
to close the whole gap would change collisions and disagree with the
measured image.

The first two packed pages come from the local build. For each output
pixel, subtract the pivot and rotate the offsets back into the source.
The signed sine and cosine are truncated at scale 4096 and bounded to
±4095. The source coordinates use the arithmetic shift of the two
products' sum or difference, followed by the pivot. Pixels outside the
48×48 page are transparent. The existing draw transform still applies
the facing after sampling. A private comparison covered all 512 signed
coefficients and all 2304 pixels of each of twelve page combinations.

## Why one angle or a single plume flag is insufficient

The controller writes three bands of sixteen rows. Each retains its own
source choice and angle. The aiming code at $07:BE4C normally submits
a complete picture before subtracting the next rotation rate. In
translation $07:B9D0 can submit the current buffer with just the top
band replaced. The separate rings use the [small-object pass](x2-snail-exhaust.md).

The controlled rush starts at the idle branch. These indices are
observation points in the test. The controller uses actor state,
animation cells and the number of completed bands.

| Visits | Upper, middle, lower source | Opaque pixels |
| --- | --- | ---: |
| 31, 80, 81 | Direct shell | 950 |
| 82–84 | Shell, plume, plume at angle 0 | 1156 |
| 85 | Shell at 511 | 951 |
| 175–176 | Shell at 188 | 950 |
| 177–232 | Shell at 164, 188, 188 | 947 |
| 233 | Shell at 164 | 950 |

[The replay](../../../XSharp.Tests/X2CrystalSnailSamplingTests.cs)
checks both headings, the direct and sampled pictures, and the
arrival-to-idle route through the shipped collision map. The indexed
texture comparison checks all pixel indices with digests, including
transparent padding within the picture. The renderer can use an atlas
staging texture or the original atlas after the immutable cuts have
been copied. With no packed source the legacy cuts and ordinary
rotation remain available. These are local actor and image checks.
Full stage pixels, other actors and an exact match to the reported
screen still need a separate comparison.
