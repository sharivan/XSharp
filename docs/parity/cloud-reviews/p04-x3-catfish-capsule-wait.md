# X3 climb, capsule wait and dialogue order

The [projectile run](p04-x3-catfish-climb-charges.md) reached the
capsule with all 1,364 positions intact. The first idle visit spent
one tick immediately. The speaker also entered the speaking phase
before the native window had published its open flag. Both failures
were reproduced on the unassisted playback.

## Entering and leaving the wait

$04:939F enters idle from movement and selects 80 ticks. The first
grounded visit retains horizontal speed 885 in Q8 without displacing
X. The capsule now requests the complete first standing cell while
switching from movement. The following visit decrements the timer.

The hologram at $05:C837 runs in the body pass. $02:F9E3 updates
the dialogue later in the small-effect pass. An earlier recycled
entity index could reverse this ordering. The capsule now reserves
a short record for its window and schedules it in slot order.
Other scene types can still supply their own dialogue sources.

| Display | Observation |
| ---: | --- |
| 965 | $02:FCCE reserves a window and sets printing |
| 1057 | The speaker waits as the text task publishes $1F50 |
| 1058 | $05:C91D accepts the open flag |
| 1274 | $02:FB52 clears $1F3F after the speaker visit |
| 1275 | $05:C934 leaves speech before $02:D92A clears the window |
| 1313 | $05:C9E6 restores the view after the final wait update |
| 1314 | $04:AF7F clears horizontal speed and selects fresh idle |

Seeding $1F50 one visit early moves the speech branch to 1057.
Clearing $1F3F early similarly takes the end branch at 1274. These
changes are confined to the independent CPU tests.

## Checks

The private `test_x3_climb_capsule_wait` suite passes 4/4 with
`XSHARP_TEST_X3_CATFISH_CLIMB_TRACE` pointing to an unassisted run.
The $2A selector, routine and command identify 310 window states.
Its 308 initialized half-width and 308 half-height observations
agree. The bytes normally used for actor coordinates are retained
storage in this controller.

Position, velocity, camera, health, RNG, image, timer, both task
counters and the three charge fields agree in every one of the
1,364 states. This removes sixteen camera, one speed, 443 timer
and 24 image differences. The saved lists still have 8,111 equal
and 2,964 unavailable pairs. Of 15,451 occupied actor records,
14,527 link uniquely. The capsule body and hologram account for
the remaining 924. The dialogue pixels and text rasterization
are outside this measurement.

The C# replay and focused scene controls passed 221/221. The
wider run passed 800/800, including the X2 wait controls, X3
capsules and dialogue, camera bounds, Catfish admission, Frost
Shield and armor followers. Rechecking the earlier actor window
on the same trace gave 14/14 across the two Python suites.
