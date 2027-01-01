# P01 · From the first return into X2 teleport

The unassisted stage entrance keeps the same master clock through the
player return and the rest of that display. Each following interrupt
uses the pad and pending port work. The normal gameplay clock decides
whether to dispatch the player. Terrain comes from the loaded foreground.
The two camera rectangles come from the start, with the default tracking
speed and targets installed by READY. The entrance ends when the camera
moves or the player leaves the reviewed teleport path.

Without an image the first sprite list used to fail at component lookup.
The descent uses the six vertical offsets of frame `$3C` on all five X and
armor sheets. The charge particles add pairs up to eight components and
then contract. The runtime accepts the particles only when their entire
vertical envelope is visible. The command timer uses the measured number
of examined, accepted and mirrored components. Tests check the result
against the image reader across the screen edges and signed word wrap.

## Controls

Both Moth entrances match all 66 CPU arrivals at `$CF49`, `$D25A` and
`$812B` over 22 displays from 189 through 210. The player and camera
agree with the packaged host on each visit. The first movement at 211
needs the stage placement stream. The Slope Jumps start bypasses READY
and paired playback continues to use its own clock. No decision at 484
or 491 is implied by this interval.
