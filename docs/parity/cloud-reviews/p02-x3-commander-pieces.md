# P02. Earth Commander shatter pieces

The body emits four fragments and the rotor emits two.
Both use the existing $02:FD2B fragment handler. Their
scripts at $3F:864B and $3F:8650 bind sheet 9 images 25
and 26 for 255 ticks. Their geometry differs by a pixel
at the clip edge. The actor now reports the family and
sheet to the same lifetime, motion and flicker services
used for the other debris.

This admits the falling and landing visits still excluded
after [the rotation change](p02-x3-rotating-arcs.md), as
well as the two body pairs following the shield hit.

| Visit | CPU cycles | Device cycles | Records |
| --- | ---: | ---: | ---: |
| 4382 | 242,000 | 6,387 | 13 |
| 4385 | 208,114 | 7,681 | 18 |
| 4393 | 237,528 | 7,656 | 13 |

All 79 additional estimates match on all three totals.
The previous 859 estimates and 21 held posts are unchanged.
Of 5,481 visits, 936 match CPU work and 938 match device
work and record count. Two CPU deficits and 4,543 unpriced
visits remain.
