# P01 · X2 direct BG2 checkpoint projection

Morph Moth's checkpoint pages are already aligned with the half-speed
target. There is no separate follower object to observe. The scene
trace now reads the same position function that draws this layer.
It rounds down the halved camera position before adding the signed
offset, matching `$00:E07B..E08E` at odd pixels.

The direct observation requires scroll selector zero, an aligned page,
native control and no selected scroll source. A scripted owner, a
displaced checkpoint or an opted-out map cannot claim it. The comparator
keeps the separate follower measurement. Conflicting sources and old
traces without an owner remain unavailable.

| Run | Mode | Position | Offset | Differences |
| --- | ---: | ---: | ---: | ---: |
| Neons | 918 | 918 | 918 | 0 |
| Burner | 798 | 798 | 798 | 0 |
| Slope Jumps | 569 | 569 | 569 | 0 |

All 6,855 fields were previously unavailable. The actor comparisons
and order reports are unchanged. The [Crab checkpoint 1](b220-crab-arrival.md)
control still matches the 359 RGB24 frames in each sprite limit mode.
These register observations alone do not establish composed video parity.
