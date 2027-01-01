# P01 · X2 return through the vertical splitter

The packed $C0 trigger selects list $0C on the negative side, then
list $00 when Y returns to the line or below it. Both directions
request slot one again. The descending list places the short $3A job
after the common $36 and before $11, $9F and $84. The timing path
reuses the four common descriptors and adds the transfer sizes and
token lengths for $3A. No image, compressed payload or palette colors
are included.

Before this change the descending crossing, independent decoder and
upload comparisons all failed on the unknown list. The two directions
now compare each decoder boundary and resume against the private
source for both validation outcomes. The upload control verifies the
four and five completed transfers respectively, including palette work
and the published pages. Unsupported selectors and video output from
timing metadata remain rejected.

On Neons the descending crossing on 506 registers $36 again, $3A starts
on 510 and $11 on 513. Disk Boy's first guard pass after the landing
also occurs on 513. Both the body and shield are back at Y 893 and the
timer is 59. The three CPU arrivals are 2411716560, 2411720028 and
2411780416. The unassisted run matches 975 CPU arrivals from 325 updates
through 515. The surviving Reploid's turn on 516 lies beyond this check.
