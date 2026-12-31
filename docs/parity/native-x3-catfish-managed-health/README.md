# P04 and B99 • X3 health holds and the next walking cell

At Frost Shield 350 the player-state label remains `DASH` in the
`999a448e` fixture. The health dispatcher already owns this visit.
The item queues action $18 on 349 after the player moves. It releases
the gates on 358 after the player has waited. The first free visit
on 359 restores the dash, then takes the left-input branch to
post-dash. Horizontal velocity remains +885/256 with no displacement.

For the X3 comparison requested by B99, the five ordinary refills
include three two-HP drops and two eight-HP drops capped at one HP
each. The Heart Tank is an independent timing control for P04.

| Recording | Contact | Held visits inclusive | HP writes | First free action |
|---|---:|---|---|---|
| Frost Shield | 349 | 350–358 | 353, 357 | 359 post-dash |
| Frost Shield | 763 | 764–768 | 767 | 769 dash |
| Frost Shield | 3962 | 3963–3971 | 3966, 3970 | 3972 dash with shield |
| Frost Shield | 4035 | 4036–4044 | 4039, 4043 | 4045 fall with shield |
| Frost Shield | 4363 | 4364–4368 | 4367 | 4369 walk |
| Catfish Heart Tank | 114 | 115–203 | 198, 202 with capacity | 204 fresh fall |

## Last refill

Frost Shield requests walking on 4343. It selects image 3 with one
tick on 4344, advances through 19 moving visits and reaches image 10
with one tick on 4363. The interruption at 4355 has no player visit.
The five held updates preserve the outgoing cell. On 4368 $04:D130
queues $84 and follows $04:D15C. On 4369 $04:B900 writes $04/00,
$04:83EE sets step 2 and $04:B998 installs $3F:CEE3. The same first
walking cell is back, image 3 with one tick.

The [controlled player run](../../../tools/parity/test_x3_catfish_managed_health.py)
starts on 4342 from rest with seven walking-resume counts and the
measured charge. Its first 19 moving visits and all five held cells
agree. On 4369 `WalkingPresentationIndex` advances from 16 to 19 with
three ticks, which maps to image 11. The native index is zero.
`ResumeX3PickupMotion` resets an interrupted fall and leaves a walk
in its prior cycle. Removing the refill and its five waits in a
second player run gives the same walking phase on every common visit.
The image differs throughout 4369–4479 while position, velocity and
charge continue to agree. This localizes a presentation discrepancy
on an ordinary X3 refill. B99's primary X2 case remains separate.

## Player and late weapon clocks

The [CPU replay](../native-x3-catfish-complete/README.md) checks
268 comparisons of all 8,192 low-WRAM bytes. $04:AF13 runs before
$04:9364 in all 126 held player visits. Contact sets $0A7B to $98,
the first hold consumes the request, and the last uses $04:D138
to queue the saved action with bit 7 set. Only the three dashes
here take $04:D155 and restore their substate via $04:8238.
The other three actions re-enter at step zero.

In the controlled .NET runs the hold dispatchers, freeze gates,
release and resume clocks, HP and capacity, all eight charge and
stock fields, velocities and exact relative movement agree in
267 observations. During the 37 ordinary waits the movement label
stays `DASH` for 23 visits, `GOING_UP` for nine and `WALK` for five.
The Heart Tank keeps `FALL` for 89. The first resumed fall at 204
moves by (+885, +64)/256 with image 25 and three ticks.

The attached Frost Shield runs again in the late pass on 3971
and 4044 before normal player motion resumes. Its countdown in
the separate control agrees through both exits. $01:BBF1 increments
+$50 to 16 and 25 respectively on release. On the next visit
$04:A5E0 decrements it and $01:BBF1 increments it again. The
fixture's firing clock uses a maximum initial duration of 16,
so the incoming 24 on 4035 is clipped. Its readings on release
and resume are 15, 16 and 16, 16. The isolated shield also
returns from routine 6 to 2 on the first step while both native
samples retain 6 in each run. See the [air dash controls](../native-x3-catfish-managed-air/README.md)
for the same mode difference.

The current-build check uses `XSHARP_TEST_X3_WALL_MANAGED` in
addition to the separate historical control. Since `3614f0cf2`,
the dry shield stays in routine 6 on all four of these visits, as
in the recordings. Both checks retain the countdown, firing-clock
limits and walking-phase comparison. The older firing observations
above still apply to this isolated fixture.

## Reproduction and limits

```sh
PYTHONPATH=tools/parity python3 -B -m unittest test_x3_catfish_managed_health
```

Use the six private Catfish recordings and X3 USA for the CPU
test. The optional player test needs the recordings and
`XSHARP_TEST_X3_WALL_MANAGED` pointing at a trusted .NET 9 test
build of the current sources. Set `XSHARP_TEST_X3_PICKUP_999A448E`
only for the separate historical comparison. The test calls the screen clock, the player and
the two pickup APIs in the existing no-display fixture. The five
non-walking cases supply the contact state after player motion. The walk
begins earlier and receives the pickup at the observed contact.
The test uses a flat support or clear air, measured P1 input and
the selected special weapon. For the two attached cases it
advances the dry shield control separately, without contact
targets. These controls do not predict item collision, rendered
output or a continuous managed stage replay.
