# X1 Intro foreground history and vertical limits

During normal follow, X1 USA Rev 1 (`c65216760ba99178100a10d98457cf11496c2097`)
stores the current foreground origin at `$1E4D/$1E50`. Instructions
`$80:DE42` and `$80:DE46` copy it to `$1E6A/$1E6C` before the next
movement. This copy includes any pulse already applied to that view.
A recording can begin while the current Y pulse is active and the
previous pulse is zero, or vice versa.

The importer restores the preceding scroll directly and removes the
active shared impact pulse from the tracking origin. At the next
movement, the saved scroll uses the preceding impact offset. The ride
controller supplies its own preceding landing offset. The foreground
view and the tracking origin remain available separately.

## Opening a lower limit

`$1E5A/$1E5C` are the minimum and maximum origins used for the next
movement. `$1E68/$1E6E` are requests. The engine represents both pairs
as world edges, so the bottom edge adds the 224-pixel viewport height.
An import must restore both pairs even when the request has already
opened past the effective lower edge.

After moving and applying the pulse, `$80:E278` leaves an unchanged
lower limit alone. When opening toward a larger maximum origin,
`$80:E28D` computes the integer player Y minus the visible origin Y
minus the lower focus threshold (128). The carry from subtracting the
threshold reaches the addition of two. Offsets −2, −1 and 0 produce an
unsigned result below four and immediately release the limit. Otherwise
the next maximum is the smaller of the request and the sum of

* the current foreground Y, including the pulse
* the two-pixel limit step
* positive integer player movement, computed from `$0BB0 − $0BCC` and
  clamped to zero for upward movement.

The corresponding [earlier USA routine](../native-code/x1/x1-camera-scroll.md)
starts at `$80:E28E`. The instruction sequence is identical in both images.

## Capture evidence

The [second Bee Blader clip](frame-advance.json) starts at foreground
(2577, 259) with saved scroll (2573, 256) and 18 impact ticks remaining.
The effective maximum origin is 261 and the request is 512. The first
two movements save Y values 259 and 256, and publish maximum origins
258 and 261. At sample 93 the player descends six integer pixels to
Y 378 and the limit becomes 264. At sample 94 the player reaches
Y 383 against a visible origin of 256 and releases the limit to 512.

[The native check](../../../tools/parity/test_x1_vertical_follow.py) verifies the
three capture digests before checking consecutive phase-2 updates where
the gameplay clock advances. It compares the saved scroll, previous
integer player Y and computed lower limit. The opening count uses the
request preceding the movement, because Intro
[region events](camera-locks.md) publish their request after scrolling.

| Clip | Checked pairs | Previous Y pulse | Opening lower limit |
| --- | ---: | ---: | ---: |
| [First Bee Blader](frame-advance-first-bee.json) | 2,128 | 81 | 444 |
| [Second Bee Blader](frame-advance.json) | 696 | 45 | 94 |
| [Falling floor](frame-advance-falling-floor.json) | 1,104 | 2 | 0 |

Set `XSHARP_TEST_X1_INTRO_CAPTURES` to the directory containing
`0/scene.bin`, `1/scene.bin` and `2/scene.bin`. The check skips without it.
[Engine regressions](../../../XSharp.Tests/X1VerticalFollowTests.cs)
exercise translated coordinates, the release band and both neighbors,
integer movement, request clamping and the transition out of a pulse.
These checks cover the listed fields only. They do not certify held
frames, unrelated shake providers or whole-scene parity.
