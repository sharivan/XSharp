# P01 · Moving the X2 entrance camera

The first camera movement used to end the unassisted clock at display 211.
The native package already records the placement index, group terminator
and all seven event bytes. The scanner reads those rows in index order.
It checks the column boundaries and uses the same group reader as the
source-backed controls. The original index fixes the five-byte link at
`$7E:FA02 + 5i`, including for a height miss or occupied entry. The stage
selector and source revision must match before the packaged stream can
drive the clock.

`$DACB` tests both bytes of each free header. The first lock claims
`$1D18` on display 221. It first executes on 222, after the next player
and camera update. Its box and requested limits come from the loaded
camera trigger. The retained scratch words contain the source pointer
`$02:EF38` and the limits of the final tested axis. The clock consumes
the requests locally. It never applies a second lock to the host camera.

## Controls

The thirteen X2 level archives reproduce their complete placement streams
against the USA image. Moth has 159 rows. Invalid indices, malformed
terminators and stage mismatches prevent admission. The 384 combinations
of lock routine, player position and camera edge include both retirement
axes, both writes and the scratch words.

In each unassisted Moth entrance, all 108 consecutive arrivals at `$CF49`,
`$D25A` and `$812B` agree with the CPU from 189 through 224. The next
search allocates a palette task. This interval leaves the later discarded
posts and full movie parity open.
