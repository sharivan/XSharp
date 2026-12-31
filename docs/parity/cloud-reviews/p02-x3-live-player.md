# P02. Live Catfish environment and player dispatch

The package reconstructs four more services during active visits
13–733 of the US X3 Frost Shield recording. They use the saved player
record, restored pause effects and live engine state. Each entry and
return is checked against an isolated CPU projection before the
companion clock consumes the generated inputs.

| Service | Visits | Master clocks | Clocks at 733 |
| --- | ---: | ---: | ---: |
| $01:CBA9 platform and $02:FE6C palette programs | 2,154 | 2,451,310 | 2,914 |
| $04:8000 player entry | 721 | 2,733,656 | 3,798 |
| $04:804B shoulder buttons and guards | 721 | 649,300 | 770 |
| $04:8059 and $04:80A2 player return | 721 | 1,821,552 | 2,544 |
| Total | 4,317 | 7,655,818 | 10,026 |

## Actor order

At 104, 498 and 509 the stationary Gravity Well platform sees provisional
Y values 1168, 1152 and 1168. The two palette programs see 1167, 1154
and 1167 after the contact correction. The next player entry retains
the contact flags and gravity from that action. The ceiling contact
at 498 supplies bit 3 on 499. Each palette cursor starts from the
saved gameplay slot restored over the pause menu, then follows the
program's live frame and countdown.

The pickup holds the platform on 349–357. Both palette programs
continue to receive visits. The health bytes on the two recovery
increments are $94 and $95. The player's inhibit starts one visit
after pickup and still selects action $18 when the camera resumes at
358. The next entry sees two surviving ice slots after the previous
retirements, as in the [fragment controller](p02-x3-live-dispatch.md).

## Player order

The first guard still sees the pause return flag at 13. The entry
reads the old firing and palette levels and counts occupied weapon
and ice slots before launches and removals. At 90 and 112 the switch
already selected the incoming weapon for the cursor and drill guards.
The scan and list load remain outside their measured interval.

A turn at 308 changes the player facing before the final attribute
copy. At the return entry +11 is still $62. The copy combines its low
nibble with +A2 and +69 to produce $22. A weapon switch clears the
high nibble through a different path, so the corresponding value on
90 and 112 is $02 before the copy restores $62.

## Movement and charge preparation

A further 2,451,786 master clocks cover the 721 cleanup calls, 514
ordinary preparations, 229 walking bodies and 99 rightward dash bodies.
The 197 directional and early charge calls add 630,818 clocks. Together
these inputs contribute 5,510 clocks on the final visit. The package
uses the mapped high byte, the previous pose, the live transfer request
and the free slots before the actor sweep.

The directional window opens at 81, expires at 93 and allows ordinary
preparation at 94. The left press under the recovery lock at 358 opens
another twelve-step window. The transition at 359 skips the ordinary
tap entry but still ages the timer. Ten visits in total follow the
alternate setup on a button or recovery edge. Its remaining cost stays
in the captured residual.

The dash at 115 takes small slot 2 for dust. Its spark takes slot 3
three visits later. The dash at 332 starts on a different logic phase.
At 335 the two requests share one visit and must reserve slots 10 then
11. The charge at 663 reaches counter 19 at 682. On the next visit
the command cursor advances from 18 to 20, the latch from 8 to 9,
and the first particle controller receives the newly reserved effect
slot at $0B48.

## Ground effects

The small pool supplies all 1,248 dust visits at $01:FE20 and 136 spark
visits at $01:F5BC. Their controller costs add 400,032 and 60,132
master clocks respectively. The package rebuilds the fields used by
these clocks, including both retained fractions, the preceding marker,
the live script and the links to motion and submission. It leaves
unread slot bytes out of the comparison. A fresh spark overwrites its
old integer position before using it.

At 118 the spark adopts X = 1633, Y = 1167 and retains fractions 136
and 128. On the next visit X moves to 1637 but the spark stays put.
The marker appears on 132, followed by removal at 133. Dust follows
the same marker order at 139 and 140. Its last speed is 384 subpixels
per visit. At pickup the spark still submits on 349 and exits on 350
because of action $18. The four ordinary dust slots remain suspended
until 358. On 450 and 528 the spark exits on action $20 with no marker.

## Scope

Run `python -B -m unittest test_x3_live_dispatch test_x3_player_prepass test_x3_player_shoulders test_x3_player_tail test_x3_palette_program_work test_x3_player_taps test_x3_player_action_work test_x3_dash_dust_work test_x3_movement_spark_work`
under `tools/parity` and the Release filters `X3FrostSubmissionOrderTests`
and `X3TaskClockCaptureTests` with private inputs and muted output.
CPU probes use the preceding WRAM window. The packaged stage starts
only from the saved movie. Its companion clock still takes other
measured service inputs. The independent extra task at display 734
remains open.
