# X3 Doppler fortress, third section

Stage index 12 reuses the eight bosses through the short room transfer.
The two placements of enemy `$48` belong to the final room. Parameter 1
prepares the background. Parameter 0 is the combatant at placement 56.
The factory in XSharp.Bosses.X3 rejects other parameters and other stages.
Loading an earlier checkpoint or one of the eight return rooms must leave
the doctor inactive.

## Entry and combat

The opening follows `$13:D59F` and `$13:D612`. The first turn arms a wait.
The subsequent turn samples the settled camera and puts the actor at
room origin plus (208,168). The staging actor can request the darkening
before the body becomes active. The body uses OBJ 4. The opening restores
background entries 80–127 only when the staging actor ran. A component
already at its source value stays there. Palette changes run on the
eight-tick pulse, with a final pass checking equality. The lens can leave
during message `$1D`. Control returns after the bar has filled on the
even ticks.

The ordinary action controller watches the native weapon count, shoots a
directed volley and traverses the room. Guarding records the current HP.
A hit during the guard increases the recovery target by the loss, up to
32. Recovery proceeds one point per four ticks. The two shot routines
include the one linked to the owner's motion. Their attack boxes have
separate extents. The lens, the absorption field and the lift each have
their own small-effect record, animation and lifetime.

The count observed before the weapon pass includes the close-range saber
even when there is no wave. The independent wave increases it again.
With a grounded start the short blade contributes on visits 7–18 and the
wave on 15–29. An airborne start delays each by one player visit. The
managed query filters by owner and outstanding records, including a pending
spawn. It leaves the weapon-selection policy unchanged. Walk Blaster and
Tombort now use the same query.

## Defeat and exit

The lethal branch waits for a landing when needed, carries the old action
timer into the smoke request and spends both random draws before attempting
the spawn. The defeat transition goes through white, replaces the actor
bank, then restores background entries 16–127 and OBJ palettes 4 and 5
from white. The other banks keep their previous colors. The transition
keeps the input lock for the doctor's reply `$1E`. The completion signal
belongs to the end of that reply and its delay.

The build extracts the local actor, projectile, effects, escape poses and
both programs into two checked banks using the configured private X3 USA
image. The repository contains the extraction recipe and regression
checks. It does not contain the image or output banks.

## Evidence and limits

- [The original actor walker](../../tools/parity/test_x3_doppler_combat.py)
  exercises placement, both shot paths, the guard response and lens timing.
  [The defeat walker](../../tools/parity/test_x3_doppler_defeat.py) checks
  both palette ranges, the trail, object work, the reply and the exhausted
  effect pool. [The saber walker](../../tools/parity/test_x3_saber_motion.py)
  counts the two weapon lifetimes independently.
- [Controller regressions](../../XSharp.Tests/DoctorDopplerControlTests.cs)
  compare the measured fields on each of 975 combat visits and a second
  180-visit guard case, plus child records and both message sequences. The
  native CPU runs supply scheduler grants, starting conditions and input.
  The digest covers the specified fields in order, including repeated
  poses.
- [The packaged tests](../../XSharp.Tests/DoctorDopplerStageTests.cs)
  distinguish the dormant placement in a return room from an active boss
  at the supplied door endpoint. They call the defeat entry explicitly.
  [Weapon-count tests](../../XSharp.Tests/X3OutstandingWeaponTests.cs)
  check both object-slot modes and ownership.
  [Palette tests](../../XSharp.Tests/DopplerFlashTests.cs) check component
  bounds, alpha and cache invalidation on a new palette revision.

The controls use silent test hosts. They do not measure the complete route
through every return room, live DMA contention, every weapon or the final
composited scene on the Windows renderer. The actor tests cannot certify
frame-by-frame parity of a recording.
