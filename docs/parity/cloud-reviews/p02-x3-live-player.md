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

## Scope

Run `python -B -m unittest test_x3_live_dispatch test_x3_player_prepass test_x3_player_shoulders test_x3_player_tail test_x3_palette_program_work`
under `tools/parity` and the Release filters `X3FrostSubmissionOrderTests`
and `X3TaskClockCaptureTests` with private inputs and muted output.
CPU probes use the preceding WRAM window. The packaged stage starts
only from the saved movie. Its companion clock still takes other
measured service inputs. The independent extra task at display 734
remains open.
