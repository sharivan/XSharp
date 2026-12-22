# Cannon Driver source-derived controls

Current status: active subtypes1/2 now run the reviewed native body, heavy/light
projectile and destruction/drop adapters. Introductory subtype0 is still idle
pending its scene/floor/ambient bridge. The sections below record successive
milestones; earlier statements that the whole body was idle describe those
milestones, not the current state. Complete native actor/stage parity is not
certified. See the final active-body section for current checks and boundaries.

The original controller at `03:8CF7` dispatches three independent byte selectors
through tables `8D88`, `8D90` and `8D98`. Subtypes 1/2 start with the active heavy
control and no-op middle/movement selectors. The light weapon is the middle
selector value 4; ordinary subtype 1 uses 0 and subtype 2 uses 2. Do not enable
light fire merely because the actor has an active heavy weapon. Subtype 0 has
an introductory activation/fall/landing sequence and must not run the active
model as a substitute. The engine actor remains idle until its complete bridge
is reviewed and validated.

The active heavy control (`03:8EC6..8F70`) uses animation selector 0E. Event bit
40 requests a shot; bit 01 selects the lower muzzle at Y-9 instead of Y-21.
The stationary direction byte 1E is zero, selecting X-30 and speed -640/256.
This byte is separate from the resource-facing flag. At most six heavy shots
are live at once. Their cleanup decrements the owner counter; six is not a
lifetime shot limit. A failed allocation resets the heavy pose without emitting
command 24. The light control (`03:8F7C..8FBD`) independently allows three live
shots, initially after one update and then every ten updates, at X-8/Y-40.
Failed light allocation leaves the zero byte timer to wrap through 255; retrying
every update would differ from the native code. Successful allocation emits 01.

Heavy projectile 01 (`02:D638`) first waits for its separate small-object trail
to allocate. It then travels horizontally for 64 updates, or until the native
terrain service returns a value of at least 33. Damage/contact also enters the
deferred impact state. Its separate effect is placed at integer Y+8 and queues
23. The owner count is released only during cleanup. Light projectile 02
(`04:CC36`) begins with heading word 1000 and adjusts it by 0040 per update toward
the native Aim32 result. Its actual velocity comes from `06:F2A4`, not a floating
point homing approximation. It lives for 128 unobstructed updates. Accepted
terrain/player contact requests a separate common 23 impact effect followed by
20 updates before owner cleanup; offscreen cleanup skips the effect.

Seventeen headless model cases cover both active subtypes, weapon independence,
allocation failure, live limits and release, native muzzle offsets, fixed-point
flight, heading steering, lifetime/impact/offscreen paths and serialized replay.
An eighteenth ROM-enabled test verifies all eleven source/data span hashes and
every embedded animation/table byte. No ROM is needed during normal engine play
or the model tests.

`MMX2_CannonDriver_Capture.lua` initializes Stage Select and the stage before
loading its checkpoint. Its ordinary-input CP3 ladder/gallery route is still
experimental; CP4's reverse route also failed to reach the placed actor. Empty
actor captures are rejected. An explicit fourth argument can use the existing
debug no-clip tool for transit after native initialization. Transit must follow
the original corridors and ladder, then defeat the S-38 through its native
teardown and cross the intermediate camera/resource events in order. The native
camera remains enabled. A prior direct diagonal transit skipped these triggers
and retained a pending pose bit while remaining at the first recovery pose.
The animation service itself has no graphics-ready gate, so the cause of that
stall is not established. The capture is rejected as parity evidence. Such a
controlled capture is conditional actor evidence and must not be labeled ordinary-input route,
player-physics, global-RNG, graphics or complete-stage parity.

Remaining work includes subtype 0 and engine
body/projectile/trail/effect adapters, native receivers/drops and DX9 lifecycle
and saved-state checks. Source translation and extraction alone do not certify
the actor as 1:1 or authorize activating its old generic attacks.

## Accepted native body fixture

The corrected corridor route completes the second S-38's chassis destruction
before ending the head and waiting for arena release. Setting only the head's
death routine in an earlier probe left chassis parts active; the next Cannon
Driver allocation then changed from its placed origin to the old encounter's
coordinates. Three explicitly rejected samples retain that failure separately.
The observation is consistent with stale native owner-slot links; the exact
offending instruction has not been traced in this milestone.

The accepted capture retains 917 active Cannon Driver body records and 643
projectile records, plus allocation, cleanup, cue, player/camera and transit
logs. The body model matches every one of those 917 body records: fixed-point
position, heavy step/live count/timer, light selector/live count/timer and native
animation pointer/countdown/flags/pose. All 23 successful heavy allocations and
their `24` sound commands match their original updates, using the captured allocation
returns and earlier projectile cleanup calls. Hit and death cues remain in the
source log but are outside this firing-model comparison. The captured damage
sequence independently contains nonlethal HP reductions of 3 and 5; identification
of the complete weapon receiver table remains separate from this model test.

The engine actor remains idle. Projectile engine/trail/effect integration remains
pending; the subsequent heavy-projectile fixture is described below.
This conditional fixture does not establish global RNG, normal-input traversal,
graphics, damage/effect/drop adapters or whole-stage equivalence. The current
suite at this body milestone had 2,515 passes, 25 skips and the same 25 preceding failures. Seventeen
source-derived model cases, the ROM span/animation verification and the native
body fixture pass together (19 tests, with the local pinned ROM supplied).

## Heavy projectile helper-return fixture

An additional observational capture records the return flags/values at the
callers of the trail allocator, terrain reader, damage receiver, player-contact
service and offscreen check. Its six pre-existing capture files are byte-identical
to the accepted body run, including the player/camera, RNG and cue records. The
extra callbacks do not supply values to the game or change this reference run.

The heavy model matches 620 initialized records from all 23 allocations, through
horizontal flight, impact and cleanup. The trace contains 23 successful trail
allocations, 17 solid-terrain impacts and six accepted damage returns. It matches
the fixed-point coordinates, horizontal velocity, routine/state/step, timer and
animation pointer/countdown/flags/pose, all 23 common `23` explosion requests and
the following cleanup updates. Initial fractional coordinates and the unused
recycled timer byte are imported once; there are no per-frame position fixes.
The native initializer leaves byte 39 untouched until trail allocation succeeds,
so its recycled value must not be replaced while allocation is pending.

Helper returns are supplied inputs to this fixture. It therefore validates the
projectile control with those native contexts, not XSharp terrain/weapon/contact
service equivalence, trail/effect rendering, original slot scheduling or a complete
runtime actor. The subsequent light fixture is described below; introductory
and complete engine work remains pending.
The selected suite has 21 passes with the local pinned ROM; the complete suite
has 2,517 passes, 25 skips and the same 25 preceding failures.

## Explicit light-selector probe

The ordinary subtypes keep middle selectors 0/2 and do not fire the light weapon.
The separate `light` capture option changes only native byte 35 from 0 to 4 after
the active subtype-1 body has initialized. The exact write at frame 18748 is
retained in `cannon-driver-light-probe.csv`. The same validated corridor/arena
route is used. A saved player invulnerability byte is held at 60 during this
probe and restored afterward; this is a controlled branch experiment.

All 32 light projectiles match 2,555 initialized native records, including 1,883
Aim32 helper calls, heading accumulator, position/velocity, remaining lifetime,
deferred impact effect, twenty-update effect timer and owner cleanup. All 32
captured impacts return solid terrain and emit common 23. Player coordinates are
read at the native aiming helper, not substituted from the end of the video
frame. The native initializer preserves old velocity words until the first
steering update; these are imported once with the initial slot fractions.
Its own flight remains assembly frame 17 with the frozen three-update script
countdown, rather than using body poses or advancing an unrelated animation.

The coupled body check independently matches all 917 active records, all 23 heavy
and 32 light successful allocations/cues and their order, plus the separate live
counts and timers. It applies the single recorded selector write and uses native
allocation/cleanup results. Position/state corrections are not injected.

This does not identify the natural producer of the selector change, certify a
normal default-subtype light attack, reproduce the engine collision services or
complete the actor's runtime/graphics/drop/death adapters. Contact, offscreen and
lifetime-expiry exits absent from this trace remain source-derived test cases.
The selected suite passes 24 cases with the pinned local ROM; the full suite has
2,520 passes, 25 skips and the same 25 preceding failures. Cannon Driver remains
idle in the engine while the remaining actor work is reviewed.


## Destruction emitter and fade fixture

The original body destruction dispatch at `03:8FFB..9046` initializes a
175-update timer, zero fade accumulator and step 16. Each following update
runs the shared `08:E10B..E166` emitter before decrementing the timer. A carry
from the byte fade addition skips the draw request and increases the step by
four; animation is frozen. The final update requests drop service `08:DFF5`
with A=4. The drop result and the two subtype-dependent removal services are
not yet certified by the engine adapter.

Every sixteenth native clock tick draws RNG for sound table `06:B094` (`23`,
`26`); every eighth tick draws X then Y before requesting an effect allocation.
These schedules are independent: an allocation failure must not undo the RNG
or suppress the independently scheduled sound. Effect coordinates use the
original integer position minus 31 plus `(random & 31)`, including its
asymmetric range. Do not replace this with a centered random distribution.

The additional observational capture uses the same accepted native corridor
route. All six earlier ordinary capture files remain LF-byte-identical,
including player/camera, RNG and cues. Its 176 death records, 55 RNG returns,
22 effect requests (all allocated successfully in this trace), 11 sound
commands, 126 draw requests and final drop request at frame 19840 match the
independent model, in order. Initial recycled fields and RNG return words are
imported contexts; no per-update state or position correction is used.

This validates the death controller with those inputs, not global RNG parity,
effect graphics/allocation, the resulting drop or complete engine scheduling.
Cannon Driver remains idle until its remaining controls and runtime bridge are
reviewed. Five additional source-derived cases cover initialization, independent
schedules, RNG ordering, the full fade and immediate offscreen removal.

At this milestone the selected suite passes 33 tests with the pinned ROM. The
full suite has 2,526 passes, 25 skips and exactly the same 25 failure names as
the preceding light-projectile milestone.


## Explicit alternate-heavy and pursuit selector fixture

The `selectors` capture option writes movement byte 36 to 2 at frame 18748,
then heavy byte 34 to 4, 6 and back to 2 at frames 18948, 19148 and 19348.
These are controlled branch inputs, not evidence of the selectors' natural
producer. The same initialized corridor/arena route and restored player
invulnerability protection are used. The movement handler's own target and
clock are observed at `03:8FC1`.

Heavy entries 4/6 only write HP=40; their animation, middle and movement
controls still run independently. Entry 2 resumes its previous heavy substate
when selected again. Movement entry 2 retargets every 64 native ticks using
unsigned integer X (equality selects left), retains direction between samples,
and adds signed 8.8 velocity +/-256 to the 24-bit X coordinate each update.
It changes the resource facing bit and the separate direction byte. Heavy
fire runs before this retarget/movement, so its muzzle and velocity must use
the preceding direction and position. Middle entry 4's light muzzle remains
X-8 regardless of the separate heavy direction.

The fixture compares 901 active body records, 900 movement helper contexts,
13 successful heavy allocations/cues and all four selector writes. Position,
velocity, separate direction/facing, heavy state/count/timer and native
animation state are computed without frame corrections. HP at the end of a
video frame is deliberately outside this control-only comparison: the later
native damage receiver may already have reduced it and set its pending-hit
bit. Source-derived tests separately verify the HP-write request.

Removal services were also inspected: `00:DB4B` clears the byte at the native
event-record pointer (when nonzero), then falls through `00:DB5C` to clear the
slot's routine/state and animation flags. The subtype-0 destruction branch
calls `DB5C` directly; active subtypes use `DB4B`. This distinction must survive
the future engine adapter's event/respawn policy.

At this selector milestone, 38 selected cases pass with the pinned ROM. The full
suite has 2,531 passes, 25 skips and exactly the same 25 preceding failure names.


## Introductory subtype source model (native fixture pending)

The placed subtype 0 is in introductory stage 00 (event index 4, X4096/Y644),
not the Morph Moth placement used above. `03:8D9C..8EC5` is translated into a
separate model; it must not accidentally run the stationary active control.
Its state 2 waits for nonzero WRAM `1F53`. The natural producer and engine scene
context for this signal remain pending; no distance-to-player heuristic is used.

State 4 attempts eight small-object type 2B allocations with subtypes 8B..92
in the same update. Failure does not stop subsequent attempts. It then sets
horizontal/upward speed 512 and gravity 64, selects animation 1 and enters
flight. Each flight update runs ambient then burst effects before applying
`00:D98D` gravity-before-movement. Terrain floor resolution is a supplied host
service, not certified XSharp physics. Landing zeroes motion, requests the
`08:DFA9` shake (duration30, amplitude3, phase1), and starts a 120-update wait.

The firing state waits 45 updates, maintains one live heavy projectile and
uses muzzle (-32,-15), speed -640 and animation 2. Successful allocation emits
24 and reloads 45. A failed attempt leaves the byte timer zero, so it wraps
before retrying; one live projectile pauses the timer. Native cleanup reopens
the live limit. The animation advances after control, including set/reset calls.

Ambient helper `03:909E -> 03:B5C4` runs on tick&3==0 and allocates before
consuming RNG, unlike the shared burst emitter. Its two coordinates use
`integerOrigin - 26 + (random & 28)`. The effect is small type10/subtype14,
state10, flags34, horizontal0/upward384. Do not replace its mask with a range
or reorder RNG across the ambient/burst calls. The shared burst code is reused
by the death model, whose native fixtures remain unchanged and passing.

Six source-derived cases exercise activation, failed piece allocations,
fractional flight, landing/wait/shake, live-shot limits and failed-shot timer
wrap, plus both effect allocation/RNG orders. All 44 selected tests pass with
the pinned ROM, including the added source spans. The full suite has 2,537
passes, 25 skips and exactly the same preceding 25 failure names.

These are source-derived checks. The introductory native-context capture,
actual sprite pieces/terrain/effects, receivers/drops and DX9 lifecycle remain
pending; Cannon Driver is still idle in the engine. The stage-00 capture must
use native New Game initialization because that introduction is not selectable
on the ordinary Maverick Stage Select screen.


## Introductory native fixture and fresh-boot reproduction

`MMX2_CannonDriver_IntroCapture.lua` now supports a fresh ROM boot with no state
argument. It drives native Start taps into New Game and lets the original bike
sequence approach the actor. Stage 00 cannot be selected on the Maverick menu.
An optional state argument accepts a snapshot already taken during that native
bike sequence. Neither route writes stage, checkpoint, position, camera or
palette state and neither uses no clip. The only controlled memory write is X's
saved invulnerability timer, held at 60 during the observation and restored.
Native Y button pulses start after 700 observation updates to exercise defeat.

The original scene byte becomes 4 before the intro leaves its waiting state;
its producer and game-manager mapping remain unreviewed. The fixture compares
440 active body records plus the lethal update's control fields (441 total).
Intro control still runs on that final update before the separate damage
receiver changes the routine. Its 440 helper-time scene/clock contexts, 24
terrain returns, eight piece attempts, 108 ambient allocations, three burst
allocations, 224 RNG returns, three heavy allocations/cues and one landing
shake all match the model. Every observed allocation succeeds in this trace;
allocation-failure paths remain the separate source-derived test cases.

All seven recorded CSVs are LF-byte-identical on a second run beginning from
fresh boot, compared with the initial native-bike-state run. This checks the
capture procedure's reproducibility. RNG returns, terrain floor resolution,
allocation outcomes and owner-cleanup calls remain supplied contexts. It does
not certify engine collision, global RNG parity, actual piece/effect pixels,
receiver/drop semantics or complete stage scheduling. The actor remains idle
until its complete engine bridge is ready.

At this fixture milestone 45 selected cases pass with the pinned ROM. The full
suite has 2,538 passes, 25 skips and exactly the same preceding 25 failure names.


## Drop decoder, concrete item type and collection audio

The final death update calls `08:DFF5` with A=4. Its eight weights at
`06:B0B6` are [128,88,40,0,0,0,0,0]. The dispatch table at `08:E00D`
orders its first three branches as no item, type02/subtype02 and
type02/subtype00. These are **small health (2 HP)** and **big health (8 HP)**,
respectively. They are not weapon-energy drops and the numerical subtypes are
not a small=0/big=1 size enum. The native type02 trampoline is `00:F5D6 ->
01:D42A`; `01:D619..D65E` selects the amount and increments HP every four
updates with fast-queue command 15. The existing X2 common collection profile
already resolves HealthFill to 15.

`MMX2_CannonDriver_DropProbe.lua` restores the same original state just before
the final death update, supplies a seed at the drop service entry, and lets
the original generator and probability decoder run untouched. All 256 byte
outcomes match the independent selector: 128 no-item, 88 small-health and 40
big-health branches. Both health branches allocate successfully in this
restored pool context; no-item branches do not call the allocator. The separate
natural run returns 102 and selects no item. No RNG register is overwritten.

A capture hazard found during this work is recorded explicitly: `08:DFFE` is
both the RNG return site and the subtraction loop head. The RNG result must
be recorded only on its first visit. An earlier attempt that substituted A on
every visit prevented normal subtraction/selection and is rejected; it is not
evidence against the original decoder or the emulator.

`MMX2_CannonDriver_DropPickupProbe.lua` loads the two resulting native drop
states, initializes X to 1 HP, protects him and uses ordinary rightward input
within the already initialized encounter room. Native collection ends at 3
and 9 HP. The small/large cases emit exactly two/eight command15 requests at
four-update intervals. The second pickup observer reproduces the earlier HP/
position/item-count trace byte-for-byte while adding the fast sound queue.
This confirms the item classification and native audio events. It does not
certify XSharp's item physics, refill cadence, allocation or complete drop adapter.

The code, tables and captures remain independent of visual/audio devices.
Cannon Driver still remains idle until its complete runtime bridge is reviewed.

At this drop milestone 55 selected tests pass with the pinned ROM. The full
suite has 2,548 passes, 25 skips and exactly the same preceding 25 failure names.


## Retained slot fields for the runtime bridge

`SnesObjectSlotPool` now exposes owned-slot byte/word reads and writes for
retained controller data. The first four lifecycle bytes remain allocator-owned,
field accesses cannot cross slot boundaries, and released/unknown owners cannot
access an allocation. Existing release behavior still clears animation flags and
lifecycle fields while preserving velocities and unused timers. This carries
only retained data, not a complete live CPU-object mirror.

This is necessary for the heavy timer at byte39 and the light velocity words
at 1A/1C, which the original projectile initializers leave untouched. The native
fixture models already import those values once. The runtime bridge can now do
the same from the optional original slot pool and write final retained values
before release. Ordinary unlimited content has fresh identities and explicitly
rejects this native-memory API. No serialized fields were added; the existing
memory/ownership arrays carry these values through save restoration.

Three added cases verify reused velocity/timer fields, cleared lifecycle/flags,
slot bounds/ownership, saved-state retention and the unlimited-content boundary.
The actor's runtime adapter itself remains pending.

At the retained-slot API milestone, the combined focused suite has 63 passes and
one ROM-dependent skip. The full suite has 2,551 passes, 25 skips and the same
preceding 25 failure names.


## Eight introductory pieces: shared motion and engine component

The native factory creates type2B/subtypes8B..92. `01:F068` masks the subtype
with 7F to index four-byte records at `06:EB64`; their group is 0B and selectors
are [6,7,8,10,11,12,13,13], using frames [18,19,20,22,23,24,25,25]. The high
subtype bit enables the original two velocity RNG draws and gravity48. The
factory itself does not consume a flip RNG draw; initialization belongs to the
later small-object phase. The introductory factory clears the optional floor
bounce word, so these pieces follow the shared unbounded free-flight branch.

The new observational fixture retains 547 initialized records across all eight
pieces, their initial RNG seeds, helper-time cameras and eight offscreen cleanup
updates. The shared motion matches every position/velocity, byte counter, script
pointer/countdown/flags/frame and cached slot-parity phase request, consuming
exactly two generator steps at initialization per piece. F134 requests D859
before its tighter OAM draw window; this trace distinguishes a phase request
from final visible pixels. Camera/initialization seeds are supplied contexts,
not per-frame motion corrections or proof of global RNG scheduling.

`CannonDriverFragment` uses its own original assembly frames from the parent's
prepared sheet. Its factory reserves the small slot immediately and defers its
initializer until the after-camera phase. It applies retained fractions, uses
simulation-owned motion, releases its slot and records final retained velocity
words. The source body's controller is still idle; adding its Original frame
sequence and this callable fragment factory does not enable generic attacks.

The ordinary unlimited-content mode draws every in-window piece; optional
original object slots also apply the native alternating draw phase. This keeps
the hardware-related slot nuance out of the ordinary configuration. The
`--cannon-driver-fragments` DX9 component check runs with and without
`--original-object-slots`: all eight own frames, visible output, native cleanup,
unchanged sound cache and a 120-update saved-state replay of motion/frame/draw/RNG
pass. In native mode it additionally checks the saved pool hash and final
retained velocity words for every released piece via an independent pool copy.
The component screenshot suppresses unrelated placed idle bodies behind the
pieces. This is an isolated engine rendering/lifecycle check, not a whole-stage
native gameplay comparison.

The combined focused suite passes 116 cases with the pinned ROM. The full suite
has 2,560 passes, 25 skips and exactly the same preceding 25 failure names; the
nine new passes are eight piece fixtures and the Original frame-index art case.
The DX9 smoke build reports no warnings or errors. Introductory scene activation,
ambient effects, heavy/light runtime projectiles/trails, terrain/receivers/drop
adapters and complete Cannon Driver replay remain pending.


## Heavy projectile's stationary firing smoke

The heavy initializer allocates small type0D (`02:D6AA..D6E7`) before allowing
flight. It copies integer coordinates, display flags and graphics context;
there is no owner link. Small table `00:F653` routes type0D through `00:F71C`
to `01:EC32..EC60`. That effect sets animation group0B/selector3, using small
8..17px smoke frames3..7 from the prepared Cannon Driver sheet. It stays at its
own initial origin, retaining the small slot's fractions. It neither follows
the projectile nor emits a sound.

The end flag is checked before advancing the script. Consequently, update21
reaches frame7 and still requests a draw; update22 enters routine4 without
drawing; update23 releases the slot. Leaving D859's tighter draw window only
suppresses visible output and does not shorten this lifetime. Three observed
instances match all 69 initialized records, 63 draw requests and three cleanup
updates. The initial origin is a supplied context; positions are not corrected
per update.

`CannonDriverTrail` and its factory now implement that standalone behavior.
The DX9 check emits during an ordinary actor update so the after-camera small
phase initializes without also advancing the newborn effect. Unlimited and
original-slot runs both pass fixed position, own frame selection, initial draw
suppression, cleanup, no audio request, unchanged sound cache and saved-state
reproduction. This still does not activate the body's generic attacks or
certify the heavy projectile's terrain/damage/owner adapter.

Three model cases plus the native fixture pass alongside the prior work: the
combined selected suite has 120 passes with the pinned ROM; the full suite has
2,564 passes, 25 skips and the same preceding 25 failure names. The DX9 smoke
build has no warnings or errors. The smoke scene preparation is shared with
the introductory-piece check without changing that check's behavior.


## Heavy projectile runtime receiver and removal

`CannonDriverHeavyProjectile` connects projectile01 to its own Original frame17,
retained slot fractions/timer/terrain offsets and simulation-owned motion. The
source initializer sets one HP and four contact damage. Its flight collider at
06:DDEC has center(0,1), half extents(6,5), while CB5C samples integer origin plus
retained bytes29/2A, not that collider center. Both offsets were zero in all 113
observed terrain queries. Terrain is sampled after horizontal movement; animation
then precedes ordered weapon, player and camera checks. Accepted weapon/contact
returns skip drawing and the remaining receivers for that update.

Class14 selects the row at 06:F68F through 06:F3CC. Normal and dash buster reflect
(response80); semi/full charge each deal one damage. A lethal hit zeroes HP without
requesting nonlethal feedback20 or performing generic enemy death/drop handling.
The following explosion initializer changes contact damage to two, uses the
30x30 collider at 06:DDF6, disables weapon damage, allocates the visual through
E0BE, then queues23. The adapter preserves this allocation-before-cue ordering.
It reuses the existing shared explosion art; its exact original pixels remain a
separate graphics audit. Projectile removal decrements the shared owner count
once and releases its projectile slot, retaining its timer and horizontal velocity.

`MMX2_CannonDriver_HeavyReceiverCapture.lua` follows the native bike-intro entry,
without stage/position/camera/palette writes. Three naturally fired projectiles
provide 125 initialized records and 962 helper observations. The fixture verifies
all position/state/timer/animation fields, contact damage, explosion collider,
helper invocation order and draw requests using recorded receiver/allocation
returns as explicit contexts. This is conditional replay, not independent proof
of the engine's world collision or complete original-game scheduling.

The isolated DX9 check passes in unlimited and original-slot modes: own art and
flight, allocation-gated firing smoke, normal-shot reflection, semi-charge death,
four-to-two contact/hitbox change, cleanup, native eight-projectile cap, retained
slot reuse, unchanged sound cache and 75-update owner-count/effect/audio/RNG
snapshot replay. The default engine permits nine allocations in the same cap
check. Controlled placement is used only in this isolated engine component test.

The selected suite passes126 cases with the pinned X2 ROM. The full suite has
2,587 passes, eight skips and the exact preceding25 failure names. Enabling the
ROM also runs17 source checks previously skipped in the earlier baseline, in
addition to six new cases. The DX9 build has zero warnings/errors. The body
remains idle; light-projectile/ambient/scene/terrain/death/drop bridges and a
complete coupled Cannon Driver replay still require integration and validation.


## Light projectile runtime pursuit and delayed release

`CannonDriverLightProjectile` now uses the original quarter-heading steering and
velocity table with its own frozen frame17. The initializer at04:CC41 sets HP255,
contact2, heading1000, lifetime128 and the descriptor06:DE00: center(0,1), half
extents(6,5). It deliberately leaves velocity words1A/1C until steering writes
them. The native slot adapter imports those retained words/fractions and terrain
offsets; ordinary unlimited content starts fresh. Cleanup retains velocity,
heading39/3A and the final3D counter before returning the slot.

The source has no weapon receiver. Player shots pass through without damage,
reflection or a hit cue. The active controller culls before sampling the player,
then steers/moves before querying terrain, contact and lifetime. Any nonzero
terrain response, accepted player contact or exhausted lifetime enters the
hidden impact phase. It emits one common23 explosion on the next update, waits
20 updates while still owning the slot/count, then decrements the owner's light
count once. Early camera removal skips the explosion. No default subtype1/2
light attack is invented; their middle selectors remain native no-ops.

The existing32-projectile/2,555-record native fixture now also checks precisely
which aim/terrain/player/cull callbacks execute, preserving the short circuits
and draw requests. Its explicit selector4 injection is a controlled source probe,
not evidence that the default actor naturally fires that weapon. Two additional
headless cases check early-cull isolation and movement-before-terrain timing.

DX9 unlimited/native-slot checks pass frame17/steering, deliberately seeded
retained fractions/velocity, ignored player buster shots, contact2, one explosion,
the full hidden20-update wait, silent early cull, owner cleanup, unchanged cache
and180-update owner/audio/RNG saved-state replay. These are isolated component
checks, not full stage/actor parity. The selected suite has128 passes; the full
suite has2,589 passes, eight skips and exactly the preceding25 failure names.
The DX9 build has no warnings/errors. Main-body/ambient/intro/terrain/death/drop
integration and complete coupled replay remain pending.


## Active-body integration, native death and profile variants

Active subtypes1/2 now drive Original animation0/0E and the separate native
projectile factories, replacing the old generic spread volley. Ordinary light
selectors0/2 remain no-ops; enabling a homing attack is not inferred from proximity.
Facing remains fixed from the resource initializer unless the reviewed movement
selector explicitly updates it. The body uses class03 (DA22) and row06:F4C8,
including unarmored buster3/5/8 and dash5, with the mirrored center(-5,-7), half
extents(14,33) descriptor at06:C2A6. Body draw uses the larger00:D834 window.

The standard engine starts active bodies at40 HP. In optional original-slot mode,
DA22's untouched HP27 is retained for the initializer frame, then the first heavy
control writes40. A protected spawn-health initializer permits a retained zero
without treating it as lethal damage. The headless zero-health case and the
actual DX9 retained-four-HP case exercise both sides of that boundary.

Lethal damage starts the source175-update destruction/fade instead of immediate
generic explosion/drop removal. Shared E10B sound RNG precedes positional RNG and
visual allocation; the final row4 selection consumes one random byte and chooses
none/small health/big health. Enemy.DropItems is now a protected virtual hook:
standard break events remain intact and other actors keep their prior algorithm.
The separate offscreen state4 drops/releases on the following update without the
lethal wait, retaining its pre-cull HP rather than the engine's final break zero.
The death transition also guards against reentering Break through Health=0.

The first coupled saved-state check caught a real ownership error before this
milestone was integrated: restoring value-model owners created separate copies,
so projectile removal left the body's live count at2 instead of1 at update26,
while projectile coordinates and RNG still matched. Runtime owners now point to
the CannonDriverControl entity, which the serializer restores through its factory
reference. Both active and destruction replays pass with the shared counters.
Models remain independent of rendering/audio and can still run standalone.

Common audio profiles now preserve a reviewed source command when the selected
bank equals the source bank. This retains destruction23/26 for the X2 profile;
cross-game profiles choose their own common cue, and explicit per-action overrides
still take precedence. Three profile cases cover these routes. The existing
semantic names Enemy Explosion/Heavy Blast B are retained because those sounds
are shared by other actors. Their naming rules now include queue08:E11F and table
06:B094 evidence. Applying the naming tool renamed zero clips, updated manifest
evidence and retained the110 original/new filename records. Its idempotent naming
check passes; associated clip-manifest filenames remain aligned.

DX9 checks pass both active subtypes in unlimited/native-slot modes: native cannon
animation/own projectiles, no generic volley, default-selector isolation, buster
3/5/8 damage,175-update death, deferred cull/drop, retained slot HP, cache stability,
180-update active and190-update destruction owner/audio/RNG saved-state replay.
The native run selects the X2 common-audio profile; the unlimited run selects
custom. A separate explicit intro0 DX9 case stays idle for240 updates in the
imported asset scene. The type inventory now has65 wholly idle types, plus the
explicit Cannon Driver intro0 subtype restriction; the subtype0 headless case
continues to enforce the idle guarantee.

The selected actor/profile/inventory suite passes148 cases. The full suite has
2,595 passes, eight skips and exactly the preceding25 failure names; source ROM
checks are enabled. The final DX9 build has no warnings/errors. Existing shared
explosion pixels, standard item movement/lifetimes and general placement respawn
semantics are reused and still need their own parity audit. Only documented slot
fields are retained; no complete live WRAM mirror is claimed. Introductory scene
activation, ambient particles/floor handling and a complete native paired replay
remain pending, so this milestone does not certify full actor/stage equivalence.


## Upward ambient smoke and the original intro-scene publisher

The native introductory ambient particle is small type10/subtype14/state10.
03:EAC3 selects descriptor06:E83F: graphics0A, group17, selector0 and priority0.
State10 at03:EBC3 checks the existing end flag, then advances animation, moves
upward at384 subpixels/update and requests D859. It has no camera-removal branch,
owner-following, gravity, random draw or sound. The final draw update reaches the
end marker; the following update releases the slot. This differs from the
stationary type0D firing smoke's separate removal routine.

CannonDriverAmbientMotion matches108 native lifetimes and all2,700 initialized
records, including2,592 draw requests and108 removals. Every lifetime has one
initializer plus24 movement/draw updates. Poses are3/4/5/6/7/31. Fresh New Game
and the native bike-state entry produce byte-identical ambient traces. The
runtime factory separates reservation from emission so the parent's B5C4 order
remains allocation, RNG X/Y, configuration, rather than drawing RNG on failure.
DX9 unlimited/native-slot checks pass own art/palette, initial draw suppression,
upward movement, animation/end/removal, silence, retained velocity/slot reuse,
precache and saved-state RNG/frame/draw replay. Intro0 itself remains idle until
the remaining floor/scene bridge is ready.

The graphics resource is global: it has no level-load-set entry in
SpriteExtractor.ResourceContexts. Graphics0A is described at86:FA31; its stream
at1A:CE80 decompresses to4,096 bytes, all of which match captured VRAM at byteD000.
Group17's frame table is0D:8906. Composition uses tile bias128. Colors1..15 of
captured OBJ palette2 match the original bytes at05:B220; entry0 is transparent.
The original32 assemblies all compose without missing tiles, and selector0's
scripts are retained in a separate animation sidecar.

The independent screenshot diagnostic compares production PNG/JSON resources
with40 native screenshots. It finds149 complete opaque RGB matches at SNES
five-bit precision across poses3..7 (49/83/119/116/74 opaque pixels respectively).
The report stores the native image hashes and source hashes. Its nearby-frame
and vertical-offset search verifies graphic/color correspondence only: it does
not establish video cadence, position, occlusion, full alpha or whole-screen
parity. Pose31 falls below the eight-opaque-pixel cutoff. The reusable Python
reader/comparator uses only the standard library; three tests cover all five
PNG filters, indexed transparency and masked five-bit matching.

Reproduce the source composition through the existing device-independent SDK:

```csharp
var rom = RomImage.Load(romPath);
var frames = SpriteExtractor.Frames(rom, 0x17).Frames;
int descriptor = rom.Profile.Graphics + 0x0A * 5;
var decoded = GraphicsDecoder.Decompress(rom.Data.ToArray(),
    rom.Offset(rom.Number(descriptor + 2, 3)), rom.Number(descriptor + 5, 2), "x2");
var palette = rom.Read(0x05B220, 32);
var colors = Enumerable.Range(0, 16).Select(i =>
{
    int color = palette[i * 2] | palette[i * 2 + 1] << 8;
    return new Rgba((byte)((color & 31) * 8), (byte)(((color >> 5) & 31) * 8),
        (byte)(((color >> 10) & 31) * 8), (byte)(i == 0 ? 0 : 255));
}).ToArray();
var sheet = SpriteExtractor.ComposeSheet(frames,
    GraphicsDecoder.Tiles4Bpp(decoded.Bytes), colors, tileBias: 128);
PngWriter.Write(pngPath, sheet.Canvas.Width, sheet.Canvas.Height, sheet.Canvas.Pixels);
var animation = NativeAnimationExtractor.Extract(rom, 0x17, 1);
```

Use MMX2_CannonDriver_IntroContextCapture.lua(output, optionalNativeBikeState,
true) to capture source context and40 screenshots. Omitting the state follows
native New Game; a supplied state must come from that same path. Then run:

```text
python tools/Compare-NativeSpritePixels.py --capture-dir <capture> --sheet XSharp.Enemies.X2/Assets/Enemies/CannonDriverAmbient.png --metadata XSharp.Enemies.X2/Assets/Enemies/CannonDriverAmbient.json --trace docs/enemies/native/captures/cannon-driver-ambient.csv --report <report.json>
```

The producer of shared scene byte1F53 was also traced natively. It is intro-bike
small type14 (decimal20), not a map enemy. Subtypes0/1 clear the byte at2A:F5E3.
Subtype0 detaches from player-following at integer player X0EA0, writes horizontal
velocity0C00, and subsequently tests its own X against0FE0 at2A:F6AD. At native
frame1731 its own X is4072 while X is3920;2A:F6B8 publishes4. The small-object
phase follows the body controller, so Cannon Driver first observes4 at1732.
A player-distance or camera-threshold substitute would change that ordering.
The bike/game-scene producer remains unimplemented; this finding supplies its
actual source dependency for the remaining introductory bridge.

That breakup also queues29 at2A:F6C3. It is now identified as Vehicle Breakup.
The naming tool renames the native clip and its matching individual manifest;
encoded audio SHA256 is preserved, and reapplying the tool renames zero files.
The original/new mapping now has111 records. This sound identification does not
activate an unreviewed bike controller.

The machine ledger's NativeRuntimeParity field remains exactly "not verified";
component evidence belongs in separate fields. A full-suite check caught an
incorrect descriptive value in that field from the preceding milestone, and it
has been corrected without asserting complete original-game parity.


The combined actor/profile/inventory suite now passes152 cases, including the
corrected ledger status. The full suite has2,597 passes, eight skips and exactly
the preceding25 failure names. The Python comparator has three passing cases;
the naming idempotence check passes. The DX9 build has no warnings/errors and
both ambient component modes pass. These results do not certify the unimplemented
intro-bike game sequence or the remaining intro-body floor/scene bridge.


## Introductory flat-floor queries, fresh native boot

The extended IntroCapture script now logs the input to08:CD5E, the terrain
probe phase and each08:CBC9 tile lookup result. A fresh native New Game capture
produced the same617 body rows,440 control contexts,455 effect/RNG events,
24 resolved-floor rows, three shot allocation/releases and21 cue rows as the
accepted introductory fixture. No actor position, stage, camera, palette or
scene byte was written. Only the existing player protection and recorded Y
inputs were used. The first diagnostic run read the collider through System
Bus and returned zeros; that descriptor diagnostic was rejected. The accepted
script reads the pinned LoROM descriptor through CARTROM.

The movement descriptor is the second five-byte box at06:C2B5, identical to the
damage box atC2B0: F4 F0 10 10 00 (center-12,-16; half-width/height16; inset0).
There are24 entry inputs and142 ordered terrain queries:72 horizontal,21
ceiling and49 floor. The falling body samples center, left and right; a hit
short-circuits the remaining probes. At1757 the first floor probe(4132,675)
returns3B, resolving origin(4144,671). All other queried terrain is00.

08:CD8D chooses floor versus ceiling from signed integer Y displacement first,
falling back to upward velocity only when integer Y is unchanged. CDF6 uses a
four-pixel tolerance while field2F is zero. D242 subtracts tile-local Y+1 and
preserves the subpixel fraction in byte07. The headless CannonDriverIntroFloor
component ports that reviewed00/3B floor path, including facing, probe order,
early termination, tolerance, masked collision type and fractional Y. Its API
explicitly rejects unreviewed shapes rather than classifying ramps as flat
blocks. It is not called by a live actor yet and is not a complete terrain
service or a replacement for engine physics.

The existing440-update introductory control comparison now computes landing
from the recorded tile-query context using this component, then independently
checks the native returned Y/contact. It no longer supplies the native resolved
Y as the model's landing answer. Nine additional cases cover order/early exit,
mirrored center, tolerance, fractions, integer-displacement priority and
unsupported shapes. Horizontal/ceiling collision and the bike/scene publisher
remain separate pending parts of the introductory runtime bridge. Subtype0
continues to obey the idle policy until that bridge is validated.

The selected Cannon Driver/Morph Moth/common-audio/inventory checks pass161
cases with the pinned X2 ROM enabled. No new full-suite run was needed for this
headless component milestone; the preceding full-suite baseline remains the
previously recorded2,597 passes, eight skips and25 unrelated failure names.


## Introductory horizontal and ceiling branches

CannonDriverIntroTerrain extends the reviewed flat path to the native horizontal
phase (CE4C/CEB5/CF7D), followed by ceiling (D00E/D0DC) or floor. Horizontal probes
sample center height, top, then bottom at the leading edge. A hit stops the
remaining horizontal probes; subsequent vertical queries use the corrected X.
CF7D uses tile-local X+1 and preserves byte04. Contact bit1 denotes a nonnegative
horizontal offset; bit2 denotes a negative one. Ceiling probes use center,
left, right and move below the tile through D0DC, preserving fractional Y and
setting bit8. The introductory control itself reacts only to floor bit4;
ceiling contact does not zero its upward velocity.

AdvanceOnTerrain uses this resolver from the existing introductory state
machine without adding serialized fields. The440-update fixture now checks all
142 natural queries in order, including72 horizontal and21 ceiling queries,
and still compares441 native control rows,224 RNG return words,108 ambient
particles, eight fragments, three heavy shots and one landing shake.

The separate TerrainProbe script follows the native bike state to first flight
and apex. It restores each unmodified native context and replaces only selected
terrain-query accumulator returns at08:CBC9 with3B. This is deliberately a
controlled branch fixture, not a natural-stage replay. Twelve branches generate
55 queries and13 substituted returns: empty ascent; first/second/third wall,
ceiling and floor hits; wall+ceiling; wall+floor. Original returned terrain was00
in every query. The model independently reproduces query positions/order,
short-circuits, corrected subpixel coordinates and contact bits from the native
results. No actor position, speed, flags, collider, player, stage, camera,
palette or scene field is changed by this probe.

Eight additional unit cases cover mirroring, both movement directions, wall
correction before floor tests, ceiling early termination, combined contacts and
integer-X no-movement. The complete component still only covers00/3B after the
native collision mask; unsupported shapes remain explicit. The live actor and
intro-bike scene producer are not activated by these model/API changes.

Validation:170 selected checks pass. The full suite has2,615 passes, eight
skips and the exact same25 failure names as the preceding ambient milestone.
The source-span hashes are included in this ROM-enabled run.


## Resource palette restoration and visual capture configuration

The read-only BodyPaletteCapture observer runs alongside IntroCapture and
records440 active body rows, both CGRAM palettes and40 native screenshots.
Use a private BizHawk configuration with FrameSkip=0 and
AutoMinimizeSkipping=false. Earlier diagnostic runs inherited FrameSkip4 and
produced only14 distinct images in40 samples. Setting speed100 alone did not
remove those repeated images. The accepted configuration produces40 distinct
image hashes. The X2 movie and X1 Ride Armor capture launchers now explicitly
set these two options on their private configuration copies. User configuration
files are unchanged. Older opaque-pixel correspondence reports remain shape/
color evidence only and must not be interpreted as video cadence verification.

06:A363 (DBR06 for the initializer's A34D lookup) selects assembly0B/graphics07.
OBJ4 CGRAM bytes match ROM05:B300 and the existing CannonDriver asset palette.
OBJ0 matches05:B240 and Enemy.FLASHING_PALETTE, including all15 visible RGB
entries. Native transparent color0 is excluded from RGB comparisons. No asset
or shared palette colors needed changing.

038D2E saves the resource flags in33 and038D4A restores them through OR before
every active update. The scene release clears0E at038DCD for one update;
nonlethal damage does the same at038D6B. The native cleared-flag frames are
1732,2093,2143; the last two independently have damage cue20. The control test
now checks these resource flags using the model's scene-release output and
recorded damage-receiver context. Flags return to29 on the following active
update. Do not permanently switch the body's palette when the scene releases.

The short video has nine full opaque RGB5 matches for the existing green sheet
(poses0/1). Recomposition with graphics07 and05:B240 resolves every tile and
matches2,254 of2,333 opaque pixels in the flash at video1733/source1732. The79
remaining pixels occupy rectangle171..184/127..134. Their composition/occlusion
cause is not established; this is not complete flash-sprite or video parity.
The data and raw image hashes are recorded in bodyPaletteFixture. An initial
recomposition using an incorrect graphics-table bank produced missing tiles;
it was rejected and corrected using the initializer's actual DBR06 entry.

Reproduce the diagnostic observer with an explicit copy of the control script:
MMX2_CannonDriver_BodyPaletteCapture.lua(output, nativeBikeState,
introCaptureScript). The control script is also revision-hashed. For the flash
sheet, use the previously documented SpriteExtractor/GraphicsDecoder pipeline
with assembly0B, graphics07, palette05:B240 and tileBias0. Its temporary output
is a diagnostic, not a replacement native asset.

The current body and flash palette checks are separate from the still-pending
intro-bike scene publisher, live terrain adapter and landing camera-shake
bridge. Introductory subtype0 remains idle. Active subtypes1/2 remain enabled.

Validation:171 selected actor/audio/inventory cases and all three Python pixel
comparator cases pass. Both modified Python capture launchers compile. The
preceding full-suite run remains2,615 passes/eight skips/25 unchanged failures;
no additional full-suite claim is made for this fixture/config milestone.

## Opening scene integration

This updates the earlier idle and pending integration notes. The X2 stage 00
placement now runs the introductory controller. The exported actor enters the
camera scan at column $1000. The scene publisher runs independently in the
small-object pass. A standalone placement on Morph Moth still waits indefinitely.

* $2A:F637 and $2A:F688 copy integer player coordinates. After the approach
  threshold $0D40, reaching $0EA0 sets the detached speed to $0C00. The first
  independent motion is on the following update. $2A:F6A9 checks the bike
  against $0FE0 before advancing. $2A:F6B8 publishes 4 and $2A:F6C3 queues
  command $29 once. The native publisher capture records (4072, 658) with X
  already at (3920, 608) on frame 1731. The body reads the flag on 1732.
* The opening actor uses 10 HP, the $06:C2B0 damage box, a one-update palette
  flash, eight fragment requests, live foreground probes and the original
  ambient and burst call order. Slot fractions survive motion and landing.
* $03:8E57 calls $08:DFA9 with 30. Bit 1 of $1E88 enables vertical motion.
  $00:DDE0 sets direct page $1E58 and $00:DDF3 dispatches $00:E135. That
  routine decrements $1E8A before sampling, toggles $1E95 and adds $1E93
  to $1E60 only on the clear phase. The offset is (0, 3) on updates 2, 4,
  through 28. Update 30 clears the bit. The source manifest pins both the
  dispatcher and vertical routine in addition to the original initializer.
* The muted LevelSmoke case `--cannon-driver-intro` uses the exported X2/00
  level at checkpoint 0 in unlimited and original-slot modes. It sets the
  camera and player to isolate admission and detachment. It checks release,
  animation, subpixel flight, landing, RNG after a flight snapshot, shake,
  the 120 + 45 update delay and the first heavy shot. The existing 441-row
  fixture independently exercises the motion model with original contexts.

This does not implement the full bike ride or prove a paired New Game replay.
Only empty and flat terrain was observed for this flight. Edited stage geometry
uses the engine's solid-block classification. Other shapes and the complete
rendered composition have no parity claim.
