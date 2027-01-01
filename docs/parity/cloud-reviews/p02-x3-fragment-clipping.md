# P02. Fragment and spark costs at the vertical clip edges

The command-zero comparison counts a component when its top is
between −15 and 223 inclusive. Vertical mirroring subtracts the
component height as well as negating the offset. The common
fully-visible range remains valid. Outside that range, the clock
now distinguishes a chip of ice, four shell piece images and the
Crablaster spark. The two heights of a shell piece can fall on
opposite sides of the clip edge.

`X3CatfishSpriteRowsTests` compares the accepted count and device
time with a walk of the original component records. Across 352
vertical origins and all four combinations of mirror flags, the
six images have 8,448 cases. The previous lower bound missed
1,336 of them. The updated row counts agree throughout this range.

In the independent Frost Shield control after
[the pickup and dash corrections](p02-x3-recovery-ticks.md), 40
sweeps changed device work and 358 did not. All 398 supported
sweeps now match the independent record counts and device clocks.
Examples include a partly clipped pair at 774, two active rows at
835 and a spark near the upper edge at 1632.

`X3StageClockEvidenceTests` reads the private CPU exports and
original source after recording unassisted playback. Its bound for
additional tasks stays conservative. The 21 waits, intrinsic CPU
totals and uploaded pose sizes did not change. This checks device
work for the projected actors. It does not measure the pixel output
or establish complete emulation of the CPU and NMI.
