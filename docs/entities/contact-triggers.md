# Contact triggers and logical controllers

## Building a contact volume

Set the entity origin and Hitbox in the level editor. The five contact volumes
below use Activators flags. Player (1) is the default. Add Enemies (2) or
OtherSprites (4) to include other sprites. AllSprites (7) combines the three.
Non-sprite logic entities do not activate a volume.

The first eligible overlap counts even when it lasts a single update.
Connect OnTrigger to the desired input. TriggerEvent is the same signal for
existing projects. Use one spelling per connection. StartTriggerEvent and
StopTriggerEvent describe contact boundaries, including contacts where the
action could not run. Disabling clears contacts without synthesizing exits.
StartDisabled defers contact detection until Enable. Disable and Toggle
are available at runtime. Enabling a volume with an occupant inside begins
a new contact on the next check.

| Editor class | Behavior on contact |
| --- | --- |
| `trigger_once` | Fires once per spawn and disables itself. The caller remains available for queued outputs. Enable cannot replenish a consumed activation. |
| `trigger_multiple` | Fires on entry and while occupied. Wait in seconds defaults to 0.2 and is shared across occupants. Leaving and returning cannot shorten it. Zero allows one activation per update. A negative value allows only the first activation. |
| `trigger_hurt` | Applies Damage (default 1 HP) on entry and at DamageInterval (default 0.5 seconds) for each occupant independently. Armor and immunity apply. Negative values heal. OnTrigger requires an actual change in health. Leaving clears that occupant's timer. |
| `trigger_teleport` | Attempts once per entry. Target selects the first matching entity and takes precedence over the optional Destination vector. A missing or invalid destination logs one warning per instance and produces no successful activation. |
| `trigger_teleport_relative` | Once per entry, moves the actor to the world-space center of the trigger hitbox plus TeleportOffset. Clears motion. |

Intervals round up to whole simulation ticks with a minimum of one tick.
These rules apply to the five authored volumes above. Camera locks, splitters
and other specialized triggers retain their own activation rules. A boss door's
Toggle continues to operate the door.

## Activator filters

Set FilterName on a contact volume to the targetname of a filter in its
layout. The actor must pass both the volume's usual restrictions and the
filter. Rejected contacts do not occupy the volume, consume a one-shot or
start its refire clock. Changing the filter while an actor is inside can
cause an exit or a new entry on the next update. This also works on push
volumes and on the player-axis mode of trigger_checkpoint_once.

| Editor class | Settings |
| --- | --- |
| `filter_base` | Accepts any valid activator. Negated reverses the result. |
| `filter_activator_name` | FilterName matches the actor's targetname. The special value !player matches a Player even without a targetname. |
| `filter_activator_class` | FilterClass matches the public editor class name, including an alias supplied by an editable project. |
| `filter_multi` | Filter01 through Filter05 name other filters. FilterType is And (0, all) or Or (1, any). Empty slots can occur anywhere. |

Patterns use the engine's case-insensitive matching with * and ?.
For example, name a filter_activator_name guard and set its FilterName
to patrol_*. On a trigger_once, select Enemies under Activators and set
FilterName to guard. An unrelated enemy cannot consume the activation.

Testing a filter as part of a volume is silent. Send TestActivator to the
filter itself to emit OnPass or OnFail with the original activator and the
filter as caller. Negated applies to each filter independently. Missing
references produce one warning per binding and are skipped. An empty And
passes, an empty Or fails. A missing reference on the volume leaves its
ordinary restrictions in force. A disabled filter or a cyclic evaluation
rejects the contact even inside a negated group. To keep a malformed map
responsive, the evaluator allows 32 levels and 256 checks per query.

The reference behavior comes from [Source SDK 2013 filters](https://github.com/ValveSoftware/source-sdk-2013/blob/master/src/game/server/filters.cpp)
and [trigger checks](https://github.com/ValveSoftware/source-sdk-2013/blob/master/src/game/server/triggers.cpp).
XSharp adds layout scoping, invalid-chain protection and renewed lookup
when a named filter disappears or is renamed. Cached delegates and links
are rebuilt after restoring a snapshot. ActivatorFilterTests covers
packaged forward references, contact transitions, alias resolution, I/O
context, filter changes, invalid groups, checkpoints and save restoration.

## Placement and crossing

The common `trigger` evaluates an eligible contact on its first update and
on subsequent updates while occupied. Use Once to limit the action to one
activation or MaxTriggers to set a count. Zero means unlimited.

For placements without an explicit Hitbox, entry triggers use a centered
32 by 32 pixel box (two map tiles per axis). The two finite splitters
`trigger_splitter` and `trigger_checkpoint_splitter` use a centered 256 by
224 pixel box. An authored box overrides the default. A finite splitter
records the side on entry, emits the directional output when that side
changes during contact, and forgets it on exit. Skipping the entire
volume between observations does not count as a crossing. Streamed
camera events keep their separate player tracking rules.

Moving or duplicating an entity in the editor translates the world-space
Hitbox or camera activation box with its marker, including asymmetric
offsets. Local Bounds remain relative. Resizing a camera activation box
also updates its placement anchor. Camera and dynamic-property preview
honor the initial Enabled and StartDisabled settings.

PlacedTriggerTests exercises the runtime volumes. LevelEditing tests and
the editor self-test cover preview, dragging, inspector edits, duplication,
saving, reopening and package validation.

## Damage and healing

The Source SDK [hurt trigger](https://github.com/ValveSoftware/source-sdk-2013/blob/3e957b70b167929f120360115d359d1ecb4c1699/src/game/server/triggers.cpp#L613-L840)
informs the damage model and the two actor-specific outputs. XSharp keeps its
per-occupant timers and pulse units for existing levels.

* Set DamagePerSecond to true for a rate. A rate of 3 and a half-second
  interval apply 1.5 HP immediately and again every 30 ticks. Each pulse
  uses the rounded interval. Differences of cumulative fixed-point totals
  preserve the configured rate even with an interval of one tick.
* Normal keeps the strength constant. DoubleForgiveness doubles positive
  strength after a successful pulse up to DamageCap (default 20, never below
  the base strength). Occupants hit on the same tick get the same strength.
  More than three seconds without a successful hit resets the progression.
  The SetDamage input changes the base value and restarts progression
  without shortening an existing cooldown.
* Healing respects player health capacity and boss maximum health. Other
  sprites require an explicit positive HealingLimit. Dead actors stay dead.
* A health change fires OnHurtPlayer for the player or OnHurt for another
  sprite, followed by OnTrigger. The affected actor is the activator.
  Immunity and healing at full health produce no damage or healing output.

## Player currents

Use `trigger_push` for a player-only current. Its rectangle contains the
player's origin, including the top and left edges and excluding the bottom
and right edges. Neighboring volumes can share a border without applying
two impulses. Push is an external velocity vector in pixels per tick.
OnlyMoving requires a nonzero stored velocity on at least one axis.
A second current cannot satisfy this condition with external velocity alone.

ExcludedStates accepts a comma-separated set of flags. None is the
default. WallJump (1) covers the jump pose, WallSlide (2) the sliding
pose, GroundArmFiring (4) either grounded super shot and Ladder (8)
ladder movement and transitions. The two halves of the Toxic Seahorse
current use the first three flags.

OnTrigger and the activation count reflect each accepted nonzero push,
including the first contact. A stopped player can start moving and receive
the current without leaving it first. A blocked motion can still count as
a push because the default mode adds force before the collision solver.

Set `DisplaceAfterCamera` for a continuous current that samples the
player after motion and camera tracking. Each eligible volume records its
Push vector during contact. The late PostThink pass applies those vectors
directly to the player's position, without a second collision sweep or a
change to either velocity. Adjacent strips therefore sample the same
position regardless of their order. Use this mode only where the map
allows direct movement, such as the X3 Giant Dam current. It defaults to
false. PushOnce always takes precedence and uses the ordinary impulse phase.

Set PushOnce for a [single impulse](https://github.com/ValveSoftware/source-sdk-2013/blob/3e957b70b167929f120360115d359d1ecb4c1699/src/game/server/triggers.cpp#L2109-L2118).
The first eligible nonzero push adds to stored velocity and disables the
trigger. The entity remains available as the caller of delayed outputs.
Enable cannot grant another impulse in the same spawn. Continuous currents
remain the default.

### Current particles

Place one `env_current_particles` for a leftward current. Set
`UpperCurrent` and `LowerCurrent` to the target names of the two rows
of `trigger_push` volumes. One row can be omitted. For two rows, use
adjacent vertical intervals and matching X thresholds and speeds. Leave
the emitter enabled and toggle the corresponding push volumes when a
motor stops. The emitter continues to sample the remaining row.
Its optional `MinimumPlayerX` is inclusive and `MaximumPlayerX` is
exclusive. Enable, Disable and Toggle affect future births only.

The camera center selects the horizontal speed. A single surface can
use several different speeds along its length. The emitter uses the
rightmost enabled edge as its spawn limit. Existing particles keep their
initial velocity. The emitter has no effect on the player's motion.

## Occupancy and TouchTest

Every BaseTrigger exposes these signals through the editor and entity I/O.
They use the contacts already accepted by that trigger. A wait timer, a
failed teleport or an invulnerable target can prevent OnTrigger without
preventing a contact. For example, connect OnStartTouchAll to a light's
Enable input and OnEndTouchAll to Disable to keep it lit while any eligible
actor is inside.

| Signal | When | Activator |
| --- | --- | --- |
| OnStartTouch | Each entry | Entering actor |
| OnStartTouchAll | Immediately after the entry that changes the count from zero to one | Entering actor |
| OnEndTouch | Each departure | Departing actor |
| OnEndTouchAll | Immediately after the departure that leaves no contacts | Departing actor |
| OnTouching | TouchTest with one or more contacts | Trigger |
| OnNotTouching | TouchTest with no contacts | Trigger |

A synchronous handler may admit a replacement during OnEndTouch. The
outer call then skips its stale OnEndTouchAll. If the replacement also
leaves inside that callback, its own exit owns the final notification.
Reentry of the same actor during OnStartTouch likewise reports a single
OnStartTouchAll for the contact that survives.

The trigger is the caller. TouchTest reads the last contact pass without a
new collision query. It produces exactly one response when enabled and none
when disabled. OnTouching is an explicit query response, separate from the
per-update CLR TouchingEvent. Disabling clears contacts silently in XSharp.

A removed occupant leaves the volume before its entity slot is freed.
A later occupant reusing the slot gets a fresh entry and damage interval.
Queued outputs may still reach named targets after removal. As with other
queued I/O, a deleted activator cannot be retargeted to the new occupant.

The timing and roles come from [CBaseTrigger in the pinned Source SDK](https://github.com/ValveSoftware/source-sdk-2013/blob/3e957b70b167929f120360115d359d1ecb4c1699/src/game/server/triggers.cpp#L286-L301)
and its [contact callbacks](https://github.com/ValveSoftware/source-sdk-2013/blob/3e957b70b167929f120360115d359d1ecb4c1699/src/game/server/triggers.cpp#L480-L556).
XSharp retains its own two-dimensional collision rules and contact update order.
`XSharp.Tests/TriggerOccupancyTests.cs` exercises multiple occupants, callback
order, slot reuse, disabled queries and restored I/O identities.

## Contact inputs

These three inputs take no parameter. Use the caller of an output connection
to identify the occupant, even when another actor started the chain.

| Input | Effect |
| --- | --- |
| StartTouch | Adds the caller and emits OnStartTouch. Repeating it emits OnStartTouch again, with no second slot or first-entry signal. |
| EndTouch | Releases the caller if present. A second exit is silent. |
| DisableAndEndTouch | Releases each current occupant, emits OnEndTouchAll for the final departure, then disables the trigger. Ordinary Disable remains silent. |

For example, connect a player's OnUser4 to EndTouch on a remote
trigger_multiple that previously received StartTouch from that player.
TouchTest reports occupancy until the exit. A relay forwarding the player's
activation becomes the caller itself, so a player-only volume rejects it.
A caller must be live in the same layout. Trigger volumes check the same
actor restrictions and named filters as for spatial entry. Dedicated
splitters, camera locks and doors accept the player for simulated contacts.

A simulated entry alone has no physical effect. It cannot inflict damage,
consume trigger_once, initiate a teleport, move the camera or record a side
of a splitter. The first actual overlap takes over that contact and performs
the usual entry action once, without repeating OnStartTouch. From then on,
physical departure also ends the contact. EndTouch during a real overlap
allows a fresh spatial entry on the next check. Removing an occupant clears
its contact before another actor can reuse the same slot.

The [Source SDK input handlers](https://github.com/ValveSoftware/source-sdk-2013/blob/master/src/game/server/triggers.cpp#L432-L519)
use the caller and distinguish repeated requests from first occupancy.
[DisableAndEndTouch](https://github.com/ValveSoftware/source-sdk-2013/blob/master/src/game/server/triggers.cpp#L139-L157)
processes departures before disabling. XSharp uses factory slot order for
this batch and ignores attempts to add occupants during the release callbacks.

The saved contact bitmap retains all occupants. An optional list of simulated
slots distinguishes them from real overlaps in saves and BK2 recordings.
Older saves have only physical contacts. The muted LevelSmoke `--entity-io`
scenario records a simulated contact outside the box and a delayed exit from
the same player. Both recording and playback must release it on update nine
without applying the trigger action.

## Teleport destinations and landmarks

Place `info_teleport_destination` at the intended exit and give it the
targetname `upper_exit`. Set Target on `trigger_teleport` to `upper_exit`.
The marker has no solid geometry. Alternatively leave Target empty and
set Destination to a world position such as `{"x":210,"y":110}`.

For a seamless transfer, place an `info_landmark` at the entrance and put its
targetname in Landmark. Each entry resolves both names again and adds the
actor's displacement from the landmark to the exit. For example, entering
at (90, 90) with a landmark at (69, 98) and an exit at (210, 110) places the
actor at (231, 102). A resolved landmark preserves facing, velocity and
external velocity. A missing landmark gives a warning and uses the ordinary
exit. An unresolved Target prevents transfer even if Destination is set.

For ordinary exits PreserveVelocity defaults to false. XSharp uses the actor
origin directly and clears both velocities unless preservation is requested.
During Target and Landmark lookup, !caller and !activator both name the
touching actor. !self names the trigger. OnTrigger still uses the trigger
as caller and the actor as activator. The editor draws links to the first
matching target and landmark when it can resolve them statically.

Use `trigger_teleport_relative` for a fixed exit attached to the volume.
For a hitbox centered at (96, 96) and TeleportOffset (140, -48), every
entry lands at (236, 48), regardless of where the actor entered. Moving
the trigger moves the exit. See the [Source SDK teleport handlers](https://github.com/ValveSoftware/source-sdk-2013/blob/3e957b70b167929f120360115d359d1ecb4c1699/src/game/server/triggers.cpp#L2198-L2321).

Both volumes update the actor's current and previous origin together and
skip mounted players to keep the rider and vehicle together. The map author
is responsible for a clear exit and any camera changes. An exit within the
same volume requires leaving before another transfer.

TeleportTriggerTests covers level properties, moving markers, lookup,
momentum, fractional coordinates and binary snapshots. LevelSmoke --entity-io
records and replays a 16-frame transfer between overlapping volumes connected
by a delayed OnTrigger output. It compares positions and activation counts
on each frame.

## Initial enable state

A controller or trigger establishes its initial state before publishing its
spawn output. An authored Enabled=false keeps it disabled. Where available,
StartDisabled=true or StartEnabled=false also keeps it disabled, even if
an editor wrote Enabled=true alongside the startup flag. Use Enable after
spawn to change that state.

Logical controllers publish OnEnabled and OnDisabled only on changes made
at runtime. Loading a disabled logic_timer no longer queues both signals
before its first update. An explicit Enable in a spawn callback still emits
OnEnabled and remains effective when initialization finishes. The separate
OnSpawn signal retains its own timing, including the deferred logic_relay
output.

ControllerStartupTests covers timer, branch, relay, counter, script,
palette controller and contact volume startup. The output tests bind the
controllers to a counter before finishing the deferred spawn.

## Checkpoint destinations and outputs

The LevelEditor offers the current list of checkpoint numbers in the
Checkpoint field. The imported `trigger_checkpoint` stores the selection
as its required numeric id. The editor shows the inputs and outputs of
the trigger that records progress. The destination is a separate entity.

For `trigger_checkpoint_once` and `trigger_checkpoint_splitter`, choose a
number or enter a selector for a named Checkpoint. A decimal point number
on a Checkpoint reference indexes the map checkpoint list, independently
of entity slots. Deleting a checkpoint renumbers higher references in the
same undo step. Reassign references to the point being deleted first.
Named references are unaffected.

The once trigger records progress before emitting OnTrigger. The player
is the activator. Touch activation requires player entry. Imported axis
markers use the integer player coordinate on the configured side, even
outside the editor rectangle, and preserve the active camera limits.
Neither an unrelated occupant nor remaining inside generates repeated
notifications. A disabled marker cannot record progress. An axis marker
that is already reached or superseded retires without emitting OnTrigger.

OnTrigger is the map alias of TriggerEvent on base triggers. For a
splitter, use OnForward or OnBackward to react to side changes. OnTrigger
on a splitter is the repeated contact signal and can fire without a crossing.

StreamedCheckpointTests checks the recorded point, activation count,
activator and queued output for all four axis comparisons and ordinary
entry. ProjectTests covers deletion, undo and named references. The editor
self-test exercises the selection and the serialized value of each form.

## Controller checks

* `logic_gate` evaluates AND, OR, NOT (input A), NAND, NOR, XOR and XNOR.
  Loading properties updates the result silently, even when disabled.
  Runtime SetValueA, SetValueB and SetMode evaluate and emit the matching
  result when enabled. GetValue publishes OutValue.
* `logic_branch` and `logic_switch` retain the configured value even if
  disabled during loading. `logic_lineto` inherits the line controller.
* Disabling a splitter discards the remembered side of each occupant.
  A checkpoint splitter can restore its previous checkpoint, tile and
  palette selections and camera bounds only if it saved a checkpoint during
  the outbound crossing and its destination is still current. An initial
  return crossing or a missing checkpoint cannot clear progress.

## Controller lifetime and delayed work

A new spawn resets the one-shot latch of `logic_random`, the remaining
shuffle choices of `logic_case`, and the elapsed time, period and alternating
phase of `logic_timer` before synchronous spawn callbacks. A callback can
consume the first choice or fire the low pulse. If it schedules a new period,
post-spawn keeps that period without drawing another random number.
Disabling and enabling a random controller does not reset its one-shot latch.

The I/O queue marks internal relay rearming, delayed multi-comparison and
branch listener notifications with their receiving controller. Killing that
controller cancels its private work. Killing a branch still notifies surviving
listeners. Manual EnableRefire retires the previous private rearm before the
next trigger. CancelPending retains its broader caller-based semantics.
A full queue reports a warning and cannot strand a relay waiting for a call
that was never scheduled.

Changing layouts moves private work with the controller, preserving the
remaining delay against the destination clock. Authored actions stay on their
original clock even when the map scheduled an identical input to !self.
If OnTrigger moves a relay before its private rearm is scheduled, the
original bindings determine the delay and the destination clock runs it.
Consumed one-shot actions no longer contribute to the rearm delay.
New queue snapshots preserve this distinction. Legacy snapshots without the
marker retain their queued calls as ordinary actions because their origin
cannot be inferred reliably.

`XSharp.Tests/LogicalControllerLifetimeTests.cs` exercises respawn, synchronous
callbacks, manual rearm, queue restoration, capacity and layout transfers.

## Parent links and hierarchy inputs

To move a trigger with a platform, give the platform a unique targetname
such as `lift` and set the trigger's `Parent` to `lift`. Editable level data
also accepts `parentname`. To attach a sensor at runtime, send these inputs
to the **sensor** from an output, the console or a script.

| Input | Parameter | Effect |
| --- | --- | --- |
| `SetParent` | Targetname, entity reference or procedural name | Retain the current world position and follow subsequent movement of the selected parent. |
| `ClearParent` | None | Stop following at the current position. |
| `Kill` | None | Retire the receiver and release its children at cleanup. |
| `KillHierarchy` | None | Retire the active or spawning members of the subtree, descendants first, through each entity's usual Kill path. |

For example, a trigger's `OnTrigger` can send `SetParent` with parameter
`!activator` to a separate named marker. A subsequent `ClearParent` to the
marker leaves it at the last position. The editor and runtime use the same
input declarations. Existing XSharp direction and mirroring settings still
apply when the parent turns. An input sent during spawn takes precedence
over reapplying the placement's initial parent. A successful change also
cancels any unresolved startup link. A missing or cyclic parent leaves the
current link intact and produces a deduplicated warning. Later valid inputs
can still succeed. Use `ClearParent` for explicit detachment.

Parent links are local to one layout. A transfer releases links after exit
callbacks, including links created by those callbacks. Changing render layers
within the same layout keeps the links. Killing a hierarchy snapshots the
members before callbacks run, so a death notification that detaches a sibling
cannot accidentally spare it. Normal respawn settings still apply.

The reference for name resolution and child-first removal is Valve's
[Source SDK 2013 parent lookup](https://github.com/ValveSoftware/source-sdk-2013/blob/3e957b70b167929f120360115d359d1ecb4c1699/src/game/server/baseentity.cpp#L1051-L1069)
and [base entity inputs](https://github.com/ValveSoftware/source-sdk-2013/blob/3e957b70b167929f120360115d359d1ecb4c1699/src/game/server/baseentity.cpp#L4285-L4387).
XSharp uses its own 2D hierarchy and layout clocks. This covers translation
and detachment, without model bone attachments or 3D transforms.

`EntityHierarchyInputTests` covers schema discovery, typed handles, procedural
names, startup links, cycles, transfers and kill ordering. The muted
`--entity-io` smoke records and replays a trigger attached to a moving parent,
detached at tick 3, attached to another parent at tick 6 and removed with it
at tick 9. It checks world position, both child lists and the two death outputs.

## Physical contacts for point controllers

A timer, relay, counter or other `LogicalEntity` runs its logic and I/O
without scanning for nearby actors. This also applies to `env_global`,
item tracer hints, the camera event scanner and the object pool controller.
The default takes effect before spawn outputs. A custom sensor can opt in
through `CheckTouchingEntities` in its C# creation parameters or a spawn
listener and supply its own bounds. A new spawn restores the default.
Dormant placements using camera touch rejoin the spatial index on retirement.
Camera column activation reads the placement list independently.

Menu layouts reuse the update list for contact queries until membership
changes. Attachments and departures are visible to subsequent queries in the
same tick. An actor with physical contact disabled cannot enter a volume
by overlap and leaves a previous overlap on the next scan. Explicit
`StartTouch` and `EndTouch` inputs keep their separate occupancy rules.

In `LogicalContactTests`, 32 timer probes alongside an active sensor and two
actors previously read their contact bounds 1,088 times per menu tick
(32 x 34). They now perform zero such reads and still advance one tick each.
The active sensor reads its own bounds once. This counts bounds evaluations,
not rendering time. The muted `--entity-io` test also checks physical
registration after snapshot and BK2 restoration.

## Moving contacts between layouts

A contact belongs to one layout. Moving an occupant or the trigger itself
to another layout ends the affected contacts before the binding changes,
even if the source is paused and the destination never updates. The source
layout receives the exit events and keeps its delayed outputs. Moving between
layers of the same layout preserves contact.

- A physical departure emits the normal exit and stop events. A simulated
  departure emits the exit only. The last occupant also emits
  `OnEndTouchAll`. A departure callback cannot add the departing actor back
  through `StartTouch` during the release.
- A transferred `trigger_multiple` keeps its activation count and shared
  wait. A `trigger_hurt` removes only the departing actor's damage deadline.
  Returning to the area starts a new contact on the next overlap check.
- Splitters forget the previous side when they leave the layout. Moving the
  player also invalidates samples held by camera-resident markers outside
  a physical volume. A new sample establishes a side without inventing a
  crossing. Menu coordinates cannot activate gameplay checkpoint markers.
- A synchronous entry callback can move a participant before teleportation
  or a camera update. The old contact can no longer apply the effect.

`TriggerLayoutTransferTests` covers these transitions, including a move
during a directional output. In the muted `--entity-io` smoke, the player
occupies a remote trigger by input. Moving the trigger into an inactive
menu schedules an exit on the gameplay clock. The host records a BK2
after the transfer. It checks twelve updates in both runs, with one
increment on the sixth update and no restored contact.

## Interrupting a contact during a synchronous callback

A physical contact may end inside OnStartTouch, StartTriggerEvent,
TriggerEvent or a more specific callback. If either participant is marked
for removal, the trigger stops the pending contact action. Disable clears
the contact even when followed immediately by Enable. EndTouch followed
by StartTouch creates a simulated occupant. Only a later physical check
can turn it into a teleport or another physical action.

- Camera locks check the original contact and the door hold again after
  OnApplyLimits and before writing the camera edges.
- Removing a splitter observation during a callback cancels the remaining
  directional notification or the pending checkpoint or palette change.
  Re-entry establishes the next baseline.
- Disabling a door during StartTriggerEvent leaves it ready and keeps
  player input available. A new contact can open it after Enable.

This applies to callbacks that run before the action. The engine does
not retract already queued outputs or undo completed damage. In particular
a one-shot volume can still disable itself and report its accepted action.

TriggerInterruptionTests exercises these cases with real contact passes.
The muted --door-outputs check also interrupts the final door in X1/08,
re-enables it, then checks the normal crossing before and after a save.

## Stage effects and layout boundaries

Layouts may contain the same entity classes. The gameplay camera scans only
gameplay placements, including when it restarts after a scene transfer.
An interface checkpoint cannot consume one of the native event slots.
Mounted-player contacts respect layout ownership just like ordinary contacts.
Moving a camera lock back to gameplay allows it to see the rider again.

Camera markers, automatic player crossings and checkpoint updates cannot
drive the map from a menu. Background scroll and foreground blend crossings
affect controllers in their own layout. Menu controllers do not take over
the world's scrolling, parallax, tile bank, lighting or color blending.
Palette program deduplication is local to each layout. A menu animation
can write to the layout's own prepared tile palette. When the grid borrows
a gameplay palette, its animation clock still advances but cannot modify
the borrowed colors.

See `StageEffectsTests` and `PlayerVehiclePhysicsTests` for slot ownership,
trigger transfers, palette writes and the mounted camera lock regression.

## Regression scope

`XSharp.Tests/VolumeTriggerTests.cs` checks registration and unambiguous I/O
names for concrete entities in the engine's Logical and Triggers namespaces.
It also exercises contact behavior, level loading, output delivery and logic
gates. `XSharp.Tests/VolumeControllerTests.cs` covers checkpoint direction,
camera intro movement, blend crossings, the destination marker and binary
state restoration. Schema checks alone do not exercise every gameplay path
or establish original-game parity.
