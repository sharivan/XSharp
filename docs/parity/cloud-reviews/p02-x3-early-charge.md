# P02. Charging before the first effect

The level-two arm timer advances even when X walks. Releasing
fire at $04:ABDC clears the level and preserves the old timer.
The visit still runs $04:A8C8. The live sweep uses
`X3PlayerTapClock` for both operations and checks the resulting
timer, level and direction window before charging this work.
A second directional edge, a dash start, a carried weapon or a
first effect request remains outside this path.

The [standing ice build](p02-x3-standing-ice.md) admitted ten
visits with this missing work. The five held-fire visits at 2372 through
2376 add 3,322 master cycles each. Their release adds 3,174.
With the direction window inactive the corresponding values
are 3,242 on 2385 through 2387 and 3,094 on release. The
80-cycle difference belongs to the parser and is counted once.

The ten new checks in `X3StageClockEvidenceTests` raise the
minimum number of exact CPU budgets from 530 to 540. This
path changes no record, transfer, device cost or held post.
