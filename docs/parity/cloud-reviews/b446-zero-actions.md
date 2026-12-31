# B446 · Zero recoils while shooting

The active player takes a direct hit from Mac's $1C projectile nine
pixels behind the muzzle direction. The control starts in X3's Intro
at (2656,1191). It dispatches the player, foreground, weapons and actor
queues from $00:9C40. The first input is an ordinary shot. The opposite
initial direction mirrors the projectile start and its velocity.

| t, starting at zero | Without body upgrade | $1FD1 bit 2 set |
| --- | --- | --- |
| 0 | 49, fires | 49, fires |
| 1 | 49, HP drops to 26 | 49, HP drops to 26 |
| 2..5 | 51 | 77 |
| 6..17 | 52 and 53, two visits each | 78 and 79, two visits each |
| 18 onward | 52 through t30 | 78 through t21 |
| Recovery | 51 at t31..32 | 77 at t22..23 |
| Firing tail | 49 at t33 | 49 at t24 |
| Neutral | From t34 | From t25 |

The hit at $04:D062 reaches the actor after the player submission.
The pilot turns on t2 when $04:8664 selects $7A or $83. A retained
firing pose therefore belongs on the impact visit. The brief return
to 49 also belongs on the first visit after the recovery request.

In the package, normal X3 and both armored directions followed these
rows after the B445 orientation fix. Starting from X1 Strict or X2
failed at t2 with 49 instead of 51. The game keeps the incoming pilot
profile while switching to Zero's X3 controller. A test of the profile
alone disabled the X3 recoil and recovery clocks. The unbound tuple
also converted its second entry to a nonnullable byte before conversion
to the return type. Its zero selected the shooting program. Explicitly
returning the empty tuple keeps the second entry null. The initial fix
restored all but t33 in the X1 Strict run. The firing timer also uses
the temporary pilot until the handoff ends so that the t33 visit keeps
the firing tail.

[The CPU test](../../../tools/parity/test_x3_zero_actions.py) verifies
the [reference digests](b446-zero-actions.json). Each action visit
records the little-endian integer X and Y, image, bit 6 as a Boolean
and HP without the high marker. The package test checks each image and
the draw transform before invincibility flashing, then checks all 42
visits including recovery. The selected profile and its physics remain
installed for X. The two imported-pilot runs are sandbox controls using
the same X3 reference.

For B449, the CPU also selects all 136 entries through $04:B8F4 and
$04:B967. For each entry it records 320 visits of image, remaining
ticks, flags and little-endian program pointer, advancing through
$04:B8FB. `X3ZeroActionStageTests` compares those 43,520 visits with
the packaged script decoder. This independent check does not prove
which selector is used by a given movement or the complete Intro.
