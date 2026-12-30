# B167 · Which part can the captive hit in b278f85d?

Compare the [CPU contact controls](b167-x3-bomb.md) to the
[compiled probe](../../../tools/parity/test_x3_b167_bomb_managed.py).
Both paths first capture the same Earth Commander part. In this
build the other part gets an update on the next visit and keeps all
its HP. The first divergence precedes that visit.

| Initial X | CPU and host first capture | CPU following visit | Host following visit |
| ---: | --- | --- | --- |
| 2481 | Body t4 | t5 rotor HP 12 → 0 | t5 rotor 12, body 5 |
| 2440 | Rotor t7 | t8 body HP 5 → 0 | t8 body 5, rotor 12 |

## Check the link and then the other receiver

On t4 the native weapon at `$10D8` still has column 8, gate zero
and X 2472. The new target pointer is `$0D58`. In
`X3ParasiticBombWeapon.TryAttach` the compiled bomb immediately
moves to X 2481, reports column 30 from `Captive` and sets
`Damage` to zero. This blocks `CanHit`.

With the rotor first, the compiled bomb takes the rotor's previous
Y 1431 at t7. The body then moves and copies Y 1430 to the rotor.
On t8 the native conversion reads the new point. The compiled bomb
is still one pixel below it.

The shared condition in `BaseEngine.CanUpdateGameplayEntity` skips
the captive. The other part remains eligible for an update here.
The trial keeps that dispatch decision and sets only `Damage`
on the weapon, after its update and immediately before the receiver
passes. Setting either 1 or 15 permits contact. Both produce
a 15-point `TakeDamageEvent` on the other part. The relevant
lookup is `X3EnemyDamage.TryReceiver03` with column 30. This test
cannot justify enabling damage alone. The compiled shot also calls
`Kill` on hit and breaks the captive in `OnDeath`. For body capture
the intervention leaves both parts at zero in t5. The native body
still has 5 HP when it enters mode 4 on t8.

## Simultaneous and ordinary contacts

* In both orders of the two Earth Commander placements the compiled
  bomb holds the first body only. Both rotors remain at 12 HP. The
  CPU links both, follows the last body and debits both rotors on t5.
* With Crablaster HP (12,12) or (12,2) the first contact leaves
  (10,12) or (10,2) on both sides. With (2,12) the host marks the shot
  for removal after the first hit and leaves (0,12). The CPU reaches
  the second body on the same visit and leaves (0,10).
* A direct call to `Reflect` just after t2 changes subsequent
  relative X magnitudes from 17 to 14 then 11. On the CPU, row 7
  gives 17, 17, 20 in t2–4. Both controls start 14 pixels away
  and use both directions. The direct call isolates the response
  method. It does not measure host admission to that row.

## Reproduction limits

The private `b278f85d` X3 ordinary receiver projection retains
Crablaster and Earth Commander collision metadata and logical
sequences with placeholder images. It excludes
`X3GravityWellLightTests.cs` due to CS0103 on `StepGravityPlatform`.
The adapter supplies the `$3F:8459` timing and pointer area
(240 bytes) and `$06:E10E` movement tables (256 bytes) through
private standard input, plus an empty 49-frame sequence. No art or
input bytes are stored in the probe.

The player stays at (128,112), invincible. Positions above are
translated back to the original player point (2495,1439). Weapon,
projectile and body visits are sequenced explicitly. A reservation at
`$0D18` aligns the body to `$0D58`. Repeating without it changed only
the slot number. Recovery drops are disabled. The checks end at the
specified contacts and exclude presentation and room scheduling.

Set `XSHARP_TEST_ROM_X3` and `XSHARP_TEST_X3_DRILL_B2_MANAGED`
for that private build. In `tools/parity` run
`python -B -m unittest -v test_x3_b167_bomb_managed`.
