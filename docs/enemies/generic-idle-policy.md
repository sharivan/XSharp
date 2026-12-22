# Idle policy for unreviewed extracted content

Extracting art, identifying a sound or correcting HP does not establish an actor's
AI. At the user's request, actors that still use the shared generic controller
remain in `Idle` until their own logic is reviewed against the original game.
The [inventory](generic-idle-policy.json) lists every actor and variant that
still uses this controller. The [conversion ledger](native/conversion-progress.json)
links each review to its source evidence, tests and remaining gaps.

Mole Borer now uses its own movement, combat and death controller. Slide
Cannon and its platform have separate motion clocks. [Scrap](native/review/X1-Scrap.md)
and [Scrap Robo](native/review/X1-ScrapRobo.md) stay idle pending identification.
The original event previously assigned to both controls a different actor.

Hotarion now uses its reviewed horizontal flight, native cosmetic small30 and
light-window controller, rather than the generic wave/drop profile. It is
excluded from the idle list; see [the source review](native/hotarion-controller.md).

Lift Cannon now uses its own coupled platform, gun and column control, with
separate horizontal/diagonal projectiles and stationary muzzle smoke. It is
excluded from the idle list; see [the source review](native/lift-cannon-controller.md).

Flamer now uses its reviewed body and independently animated four-link flame
controller. It no longer belongs to the generic idle list; source timing/combat
and focused runtime coverage are recorded in `native/flamer-source.json`.
Ground Sine Faller also uses its reviewed nonzero-subtype pursuit/terrain/settling
controller and corrected group13 ground art, documented separately in
`native/ground-sine-faller-source.json`.

The policy stops automatic movement, gravity integration, patrols, jumps, attacks,
child spawning from generic death profiles, player capture, hatching
and growth. Lifecycle age and the idle animation continue. Presentation,
placement, ordinary contact/damage and shared destruction services remain usable.
Protected projectile/art services retained for reviewed controllers and tools are
not scheduled by the idle controller.

`ContentEnemy.UsesGenericController` defaults to true. Its normal update selects
idle, clears velocity and releases any prior generic capture. Its physics path
does not integrate movement, including after restoring an older moving state.
No extra saved fields were added to the actor or brain for this policy.

After reviewing an actor's control, implement its own `UpdateController` and
override `UsesGenericController` to false. `OriginalAnimatedEnemy` already owns
this opt-in for its actor-specific controls. Explicit custom fangame controls can
also opt in; the flag identifies who owns the control and does not certify native
parity. Generic fallback branches in partially reviewed actors remain idle.
Do not opt in solely because an actor's graphics, audio, HP or projectile shape
have been reviewed.

The registered non-hostile objects use separate source-derived controls:
Ride Armor, Mine Cart, Boomer Kuwanger Elevator and X2 Lift Platform. Their
`OriginalObjectSprite` bridge supplies no generic movement/attack brain, so these
controls remain active. Legacy core actors likewise do not run `EnemyBrain`.
This is not a claim that every original object has already been implemented.

## Validation

Each listed idle actor type executes 240 complete lifecycle updates with solid
terrain, initial nonzero velocity and a player moving between its sides. Checks
require unchanged position, zero velocity, idle animation, no generic projectile
or child, no player input capture and no action sound. A separate inventory check
requires the documented type list to match the runtime policy.

Native fixture tests for Garakuta, Hanged Reploid and Pararoid R-5 remain enabled.
The DX9 `--idle-unreviewed` check explicitly spawns introductory Cannon Driver
subtype0 in the imported Morph Moth asset scene. Imported subtypes1/2 now use
their reviewed native active control. Outside the opening scene the headless
case retains the 240-update idle guarantee. The stage 00 scene uses
the bike signal and the dedicated introductory controller. Disk Boy now has its own reviewed linked control.
The complete
suite and runtime result are recorded in the machine-readable inventory.

Historical generic movement and cue-service tests that required autonomous
patrols, hopping, capture or hatching were updated to assert the new idle contract.
Native control failures are tracked separately rather than reported as resolved
by disabling a reviewed actor.

Amenhopper now uses its reviewed X1 body/projectile controller and is excluded
from the generic-idle inventory. Whole-stage native fidelity remains separate.

Ball de Voux now uses its reviewed X1 fall/bounce, unfolding and ball controller;
it is excluded from the generic-idle inventory. Detailed runtime calibration is deferred.

Compressor now runs its reviewed proximity/tremor/descent/return cycle. Impact3D
is queued only by the native descent-impact branch, not generic OnLanded.

Crusher now uses a reviewed source-derived carrier/head model and silent own-art
link/burst entities. The extracted generic drop-shot controller is disabled;
complete original-stage and native slot-budget calibration remains separate.

Death Rogumer Cannon now uses its reviewed preparation/turn/reload script and
separate hostile-pool13 projectile; detailed native cosmetics/timing remain deferred.

Sea Attacker now uses its source-derived rise/transform/swim controller and recurring native type2/0F emitter. It is excluded from the generic-idle list; see `native/sea-attacker-controller.md`.

Gulpfer is excluded after adapting its coupled source body/capture/death and own small17 effects. See [controller](native/gulpfer-controller.md) and its validation receipt; unrelated generic actors remain idle.

Ladder Yadder now uses the source ladder probe, climb timers and four retained
animation programs; the normal path stays in its native climbing phase.
See `native/ladder-yadder-controller.md` for dormant branches and precision gaps.

Sky Claw now uses its source patrol/dive/capture and independently animated
blast/fragments. See `native/sky-claw-controller.md` for semantic placement flags
and the remaining precision boundaries.

Missile is excluded after reviewing event46 as an invisible foreground damage
receiver, not a flying sprite. Its native strip replacement, paired explosions
and horizontal tremor are documented in [the source review](native/missile-controller.md).
