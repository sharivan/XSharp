# X2 Ride Chaser

## Admission and movement

The two markers in the shipped Ostrich stage are
[type 1, ID $35, argument $40](../parity/native-code/x2/x2-pool-f653-35.md).
The camera scanner claims one of the forty small records for the request.
An occupied vehicle slot still consumes that request. A successful $03:F5E8
visit creates selector 1 at the singleton $0CC8 and releases the marker.
The body runs on the next vehicle pass. Rabbit and Cheval both check this
slot, including queued bodies and an imported occupied record.

The first body visit settles against foreground geometry. The first idle
visit arms the sensor. On the next overlapping visit X takes control and
the vehicle supplies the 26 by 22 collision rectangle. The original
[vehicle return](../parity/native-code/x2/x2-shared-02a0b1.md) copies
integer position before clamping the hull. The two actors retain separate
subpixel bytes. During the turn X faces the new direction on the 24th
animation step, while the hull turns on the 48th.

| Input | Effect |
| --- | --- |
| No direction | Accelerate in the current direction |
| Opposite direction | Brake outside the signed interval [-512,512) in subpixels. Inside it, request a turn on the ground |
| Dash | Select the six-pixel speed column and apply the additional acceleration while eligible |
| Jump | Launch with 1386 upward subpixels |
| Shot | Request a $24 shot and restart the firing pose timer |
| Up and a jump edge | Release X and request $25. The copied jump edge still launches the vehicle |

[Ground movement](../parity/native-code/x2/x2-shared-02a4ca.md) and three-point
terrain probes are shared with Road Rider. Exact positive descent limits
accelerate for one more visit. Exact negative limits clamp immediately.
On flat ground the stored velocity clamps after displacement. The
[air and turn handlers](../parity/native-code/x2/x2-shared-02a1a4.md)
use the preceding ceiling and floor contacts. Falling integrates before
the speed cap. Turn braking integrates before stopping a reversed speed.

## Attacks and destruction

[Weapon $24](../parity/native-code/x2/x2-pool-f90d-24.md) starts at the
active pitch's muzzle. It inherits completed integer hull movement through
the visit observing the launch end marker. Independent travel begins one
visit later at eight pixels per update. [Weapon $25](../parity/native-code/x2/x2-pool-f90d-25.md)
follows the released vehicle, including its invisible destruction delay.
Both use the nine X2 player slots. A full pool prevents the weapon and
leaves release and steering available to X.

A side contact from the terrain or an [intact wall](x2-ostrich-ramp.md)
selects the terminal phase on the next vehicle pass. The following dispatch
hides the body and ejects a surviving rider without requiring Up or Jump.
At the [sand machine](x2-ostrich-sand.md), the solid edge stops the hull
within reach of the receiver. The released weapon uses column $25 for
127 damage. A normal vehicle shot uses $24 and is reflected.

The [two trails](../parity/native-code/x2/x2-shared-02a82b.md) compete
independently for small records every eight logic ticks. They start at the
integer position before movement and follow subsequent integer deltas.
The [breakup](../parity/native-code/x2/x2-shared-02a6b2.md) uses the optional
X2 enemy dispatcher and the same pool. Three fixed pieces precede up to
sixteen random pieces. Road Rider adds three pilot fragments. Each random
subtype consumes one draw after allocation. The later fragment pass chooses
both velocity components. A full pool preserves earlier pieces.

## Evidence and limits

The test fixtures use the unchanged stage package, two supplied Cheval
sheets, existing Road Rider frames and the pilot's verified transfer.
No graphics are written into the stage archive. Device-free checks cover
both placements, adjacent event families and IDs, slot exhaustion, the
two subpixel histories, the late camera clamp, the asymmetric slope
comparisons, jump and turn samples, shot handoff, trail timing, a forced
release against the actual machine terrain and individual fragment draws.
The vehicle and its invisible attacks report their own read-only movie
state. The observer never allocates a game record.

Run the muted Release filter `FullyQualifiedName~X2RideChaser|FullyQualifiedName~X2RoadRider|FullyQualifiedName~X2OstrichRamp|FullyQualifiedName~X2SandMachine`.
The reference motion probes are in `tools/parity/test_x2_bank02_vehicle.py`.
Windows comparison still needs the entire stage route, every rider armor
combination, hostile damage and blink timers, retained-slot reuse, terminal
explosion cadence, OAM priority, and all invisible actors. The synthetic
checks cover these individual transitions only.
