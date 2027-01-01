# P01 control · X2 camera page on a transition map

A map marker can drive the same half-speed layer as the ordinary
checkpoint follower. In a saved game the marker may already have left
the camera. Restoring only the checkpoint page forced a second catch-up
even though the source had already reached its target.

The importer restores the saved BG2 position and signed offsets once.
For a transition it requires a verified native map, a live stage or
recognized READY task, a marker resolving to the selected visible
follower, and a tracking page without a hold or pending rise. It leaves
the ordinary checkpoint follower and the transition's own timing
separate. Subsequent camera updates still run their normal tracking code.

| Control | States | Corrected initial positions | First remaining position difference |
| --- | ---: | ---: | ---: |
| Gap Jumps | 4,187 | 17 | 2,185 |
| Basic Movements | 6,843 | 145 | 2,006 |

Gap Jumps starts at (2,644, 140). The old position (1,280, 140) caught
up at 17. Basic Movements starts during READY at (0, 384). The old
position (0, 392) persisted until the first ordinary tracking pass.
Only the follower scroll field changed in these 162 records. All other
trace bytes matched. Both remaining boundaries coincide with the first
foreground camera and logic counter differences. The later motion still
requires separate investigation.
