# P02 · First charge and directional tap checks

The [idle projection](p02-x3-idle-clock.md) left 207 preparations
outside the timed part of the first 721 updates. Fourteen isolated
and live assertions failed on the missing `Taps` field. Two of the
live checks during damage use the [recovery scan](p02-x3-recovery-clock.md)
because their ordinary visit masks are absent.

## CPU checks

The [directional window](../native-code/x3/x3-vertical-dash.md) at
`$04:A8C8` starts with twelve updates. Up alone records bit 3.
Up with a horizontal direction keeps the horizontal bits. A window
with no matching second edge decrements before the zero test.
A control lock at +6E skips charging and still allows this countdown.

During [early charge](../native-code/x3/x3-service-04ad76.md),
releasing at level two clears the level immediately and leaves the
counter alone. Holding increments the byte before comparing it with
twenty. On the crossing, the blink bytes become four and the program
index resets. Bit zero of +87 suppresses the command and effect.
Otherwise the CPU writes the word 2 to the WRAM queue first. The
subsequent allocation scans at most twelve words in the pool at
`$0B48`. A full pool retains the queued command. Audio remained muted.

| Sample | Preparation clocks | Event |
| --- | ---: | --- |
| 81 | 3,264 | Start the horizontal window |
| 82, 220 | 3,180 | Count down |
| 93 | 3,204 | Expire the window |
| 168, 169 | 3,262 and 3,242 | New shot and first held update |
| 176 | 3,094 | Release before the threshold |
| 351, 358 | 2,870 and 3,034 | Control lock, then a direction edge while locked |
| 609 | 3,342 | New shot during a countdown |
| 683 | 4,538 | First blink and first free particle slot |

The measured interval runs from `$04:8054` through the second indexed
call at `$04:8241`. The palette service remains charged separately.
Run `test_x3_player_taps` alongside the player and task CPU tests.
The Release controls use `X3PlayerTapClockTests`,
`X3TaskClockCaptureTests` and `X3FrostSubmissionOrderTests`.

Removing only `Taps` preserves the preceding 5,541 records. The
additional 551 preparations cover six threshold crossings. Through
733, 197 of the 207 gaps now have prices. Eight dash requests and two
pending actions remain. The residual falls by 630,818 to 1,353,760
master clocks. Of 721 ordinary updates, 242 have zero residual.
Sample 683 reaches zero. At 220, 1,154 clocks belong to the separate
windup of a live Frost projectile. This replay still uses measured
actor inputs and does not move the independent difference at 734.
