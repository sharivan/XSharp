# X2 Sole Solar rider transport

**A rider changes the direction of motion during charge.** The first four beam
requests still occur on visits 206, 305, 404 and 503. Their heights differ even
when the host receives the same 29 one-pixel steps during the initial rise.

The [body](../native-code/x2/x2-actor-sole-solar.md) starts at the stage 02
marker (1304,952). A stationary player starts at Y=888 + 33/256 with 16 HP.
Only the initial X changes between the two weather bands. The CPU runs the
weather marker in the small-object pass after the actor. The host receives
the [previously published light](../native-solar-light/README.md) before each
body step. Visit 0 is actor setup.

The three timing columns show the first positional difference on each axis
of interest and the first managed request to damage the receiver. Beam Y is
the integer origin in world pixels. A dash means no difference or request
within the specified interval.

| Player X | Control | Player Y | Body Y | Request | CPU beam Y | Managed beam Y |
| ---: | --- | ---: | ---: | ---: | --- | --- |
| 1312 | Touch | 53 | 143 | 49 | 925, 930, 888, 919 | 883, 883, 883, 883 |
| 1312 | Blocked | — | — | — | 883 | 883 |
| 1312 | Rise supplied | 143 | 143 | 49 | 925, 930, 888, 919 | 883, 883, 883, 883 |
| 1313 | Touch | 53 | — | 49 | none | none |
| 1313 | Rise supplied | 179 | — | 49 | none | none |

## Upper surface and movement

On visit 53 the body starts at Y=917. $08:CC7F sees the top edge of the
collision box. It sets +$2C to $81, marks player +$2C with bit 2 and leaves
the player's integer Y at 888. After the body moves to 916, $08:CD2E transfers
−1 pixel using the snapshot at +$24. The player's fraction stays $21.
At the end of the rise the pair is at 888 and 859 + 33/256.

- At X=1312 light becomes bright for the body on 22. The first charge moves
  downward on 143 through 184, then skips motion on carry. The second charge
  steps from 952 to 953 on 264, turns without moving on 265 and ascends on 266.
  At the other end the body reaches 888 on 444, turns on 445 and descends on
  446. Body Y minus player integer Y stays exactly 29.
- At X=1313 the small-object pass on 106 publishes light 3. The plant starts
  retracting on 107. It lowers through visit 242, carrying the player to
  923 + 33/256. The body becomes dormant on 243.
- A separate CPU control switches to partial light just after charge opens.
  The body takes half-pixel steps. The player, stem and charge effect all
  receive only changes in integer position.

## Contact controls

**Touch** allows the host partition to find a Player subclass and records every
body damage request. The receiver rejects it to preserve the test position and
HP. The first managed start event occurs on 48. The subsequent Enemy.OnTouching
path requests two damage on 49. This measures requests only. It leaves knockback,
actual HP loss and invulnerability untested. The CPU runs through these visits
with 16 HP. The host controller does not transfer the player's position.

**Blocked** starts the CPU from visit 52, sets $0A3C and advances only the
normal actor pool under the already published bright light through 206. The host
receiver has CheckTouchingEntities disabled. The first beam appears at Y=883.
**Rise supplied** moves the host receiver up one pixel after each body step on
53 through 81. Both controls isolate transport from the actor's charge logic.

The host advances the body, leaving any emitted projectiles reserved. The CPU
includes the projectile pass in its two full runs. Player input, full player
physics, hardware rendering and the ordinary approach are outside these controls.

## Reproduction

Run `python -B tools/parity/native_solar_rider.py` with the pinned X2 USA image,
or add `--compare-managed` to repeat the host tests. [Managed rows](managed.csv)
give the trial key followed by visit, light, phase, bodyY256, playerY256, frame, command, beamY, events, requested, touching.
Body and player Y use 1/256 pixel, beam Y uses −1 if absent, phase follows
SoleSolarPhase and command 94 indicates a beam request. Events bits 0, 1 and
2 are start, continued and end touch. The final two values give nominal damage
and post-pass touching status. The two full intervals end on 505 and 245.
