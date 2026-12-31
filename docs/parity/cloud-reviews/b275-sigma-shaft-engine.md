# B275 · Separating the packaged shaft and the PPU display

[Original observation and reproduction](b275-sigma-shaft-video.md) ·
[Stage test](../../../XSharp.Tests/X2SigmaShaftTests.Display.cs) ·
[Mode 1 tests](../../../XSharp.Tests/X2SpriteProjectionTests.cs)

The packaged stage takes the neutral crossing after 42 visits of Right.
At release the walk counter still holds 10. The first update decrements
it to 9, the second moves 376/256 pixels. All 985 samples of X, Y and
camera agree with the trajectory digest from the two original runs.
The test advances dialogue at the package's rate and does not equate
the entire introduction's elapsed time with the capture.

## Fixed color

The projection used the ordinary actor colors. Before the change the
host did not set up color math on D796. The stage now requests OBJ
subtraction during Project and Converge. Completed pairs restore blue,
green and red by four units in rotation. The 26 projections use OBJ
palette 4. Lower OBJ banks and the scenery keep their colors. The
packaged test checks each channel through D981 separately from the
later charge attack. It also checks the backdrop, HUD and background
gates on each dispatch.

## Scanout with original memories

The software compositor receives the captured VRAM, OAM, CGRAM, scroll,
main screen and fixed color writes. It resolves opaque OBJ texels by OAM
order before applying their priorities against BG1 and BG2. The previous
budget guard stopped the run on line 167 of display index 1013. That line
has 27 eligible objects and requests 40 tile columns. The renderer now
limits evaluation to the first 32 eligible objects and fetches 34 tile
columns in reverse object order, left to right within an object.
The tests include transparent objects, partial clipping, X = −256 and
the case where only the left half of a large object fits.

All 1,016 full RGB24 frame hashes match at native 256 × 224, including
the worker interval. The reference test checks the index fingerprint
and rejects trailing memory bytes. Supply `XSHARP_TEST_X2_SHAFT_VIDEO`
as in the original observation. The harness does not require a display
device and does not compare sound.

The memory-driven comparison does not validate the final output of the
packaged draw calls. A diagnostic render with those calls revealed
unexpanded five-bit colors, an offset in the upper lights and small
differences around X during or after the alignment. These require a
separate full-frame comparison.
