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

## Packaged stage output

[The stage test](../../../XSharp.Tests/X2SigmaShaftTests.Scanout.cs)
uses the [same CPU rendering backend as Crab](../../../XSharp.Tests/X2StageRaster.cs).
Select the upper room before preloading objects to avoid starting palette
loops in a different room. Let X settle at (3592,447). After the initial
42 visits of Right, release until Zero finishes. Hold Right on D1–52.

Previously all 984 dispatch images failed exact RGB24. The final X2
stage now expands the high five bits of each RGB channel even at full
brightness. The normal blit keeps its filter and intermediate surfaces
keep their previous copy behavior. The software SDL fallback retains
the previous full-brightness path to avoid a new readback per frame.
The Direct3D 9 and SDL hosts cross-build on Linux. Neither GPU was
measured in this test.

During alignment, D639 starts the first walking image for two visits
and D690 binds idle immediately. Ordinary walking stops can still
retain the outgoing pose. The original walking images were checked
from the $05:9609 transfer descriptors and the sheet-zero assembly
pointers at $0D:8000. Hash the width and height bytes followed by the
tightly packed, right-facing indices per frame in image order, $03–0C
and $0D–16 separately. Only $0A substituted index 6 for 8 at 23 boot
pixels. The firing pose $14 correctly uses 6.

All 984 game dispatches D0–983 now match the corresponding full native
images. A dispatch becomes visible on the next NMI. D796 also waits
for 31 worker displays. The test compares D795 to display index 796
and D796 to 828. The first incoming picture and those 31 displays are
checked by the memory-driven test above. This leaves the independent
host's real-time pacing during the worker and the earlier dialogue
outside the dispatch comparison.
