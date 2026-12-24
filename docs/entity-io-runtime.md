# Runtime entity I/O and user channels

All entity classes expose `FireUser1`..`FireUser4` inputs and matching
`OnUser1`..`OnUser4` outputs. They forward the incoming activation cause and use
the receiving entity as the new caller. Their optional input text is not an
output payload. A direct autonomous call without an incoming context has no
activator. These channels work on gameplay and menu entities through the active
layout's existing I/O scope.

## Binding cost and lifetime

The engine checks connections before and after controller updates. Each pass
resolves the current group in factory order. It checks an existing name-based
subscription against its own entity directly, including layout scope and
pending removal. Renaming a member or replacing an entity in a recycled slot
therefore changes the next binding pass. A runtime AddOutput connection still
belongs to the original instance. The selector retains up to 64 wildcard
patterns and clears the cache when another distinct pattern needs space.
It never retains the resulting entity lists across passes.

The level loader and editor share read-only property, input and output lists
per CLR type. Each descriptor keeps the caller's map class alias. A weak table
allows collectible plugin types to leave memory, and assembly discovery still
runs when the caller requests a new catalog.

A local .NET 9 Release comparison against `b962250f` used 80 timers named
`clock`, one `result` timer, and one connection from `OnTimer` to `Increment`.
Each sample ran 100 warm-up calls and 1,000 measured calls on the test thread.
The schema sample queried `Describe("logic_timer", typeof(LogicalTimer))`.
These are isolated measurements and do not predict rendered frame rates.

| Operation | Before (ms) | After (ms) | Before (allocated bytes) | After (allocated bytes) |
| --- | ---: | ---: | ---: | ---: |
| Bind without connections or retained entities | 1.55 | 0.11 | 488,000 | 64,000 |
| Bind `clock` | 271.38 | 77.21 | 14,152,000 | 3,272,000 |
| Bind `clo*k` | 745.19 | 198.20 | 289,312,000 | 1,688,000 |
| Describe timer alias | 612.49 | 0.08 | 30,574,328 | 56,000 |

`StableSourceGroupsStayWithinBindingAllocationBudget` checks allocations
without a wall-clock threshold. `BindingGroupRechecksMembershipWithoutDuplicateHandlers`
checks removal, re-entry and delivery counts for both kinds of selector.

When a source rejoins overlapping selectors, actions on the same event retain
their configured order. A rebind moves only later handlers for that source and
event. An obsolete handler becomes inert before the engine calls the event's
remove accessor. If a plugin retains that handler after an error, XSharp
reports the failure once and prevents duplicate deliveries.

## Adding a connection

`AddOutput` is a declared input on every entity:

```text
ent_fire switch AddOutput "OnUser1 gate:Enable::0:1"
ent_fire switch FireUser1
```

```lua
engine.fire_input('switch', 'AddOutput', 'OnUser2 gate:Disable::0:-1')
engine.fire_input('switch', 'FireUser2')
```

The connection format is `output target:input:parameter:delay:max-fires`.
Comma-separated and Source's ESC-delimited action fields are also accepted.
When fields are separated by ESC (character 27), commas and colons inside
a field are literal. This lets a script pass a message such as `room: west, slot: 2`
to `point_console.SetMessage` without altering its text.
A missing input means `Use` (which the recipient must expose); missing delay is
zero and missing count is unlimited. Zero count is also unlimited, matching the
SDK parser. An empty parameter inherits the output payload. Use the authored
connection API's explicit override flag when an intentional empty string is
needed. New actions run before older ones, matching the SDK action-list prepend.
Already queued actions keep their original data and order.

Dispatch selects the earliest due frame, then the lowest sequence number.
A handler that posts another zero-delay action joins the end of that frame's
queue. The ordered set avoids scanning all future actions on every delivery.
Snapshots still write pending actions in insertion order. Duplicate sequence
numbers and an exhausted next sequence counter invalidate the snapshot before
the live queue is replaced. RuntimeEntityOutputTests covers both invalid states
and nested dispatch after restoring mixed deadlines.

Each authored GUID must identify a single entry in the saved placement table.
Conflicting entries fail validation before live events or subscriptions change.
The reverse index from lifetime token to entity is rebuilt from the existing
snapshot identity table and cleared on reset. Delayed delivery still checks
the current slot occupant, removal flag and layout scope on every lookup.

When an entity moves to another layout, its private controller inputs,
scheduled script calls and pending door activator use the destination's
identity table. The caller and activator may move in either order, including
between layouts on the same frame. Delivery still requires the original
entity in the receiving layout. A recycled index or a matching targetname
cannot take its place. Authored map outputs remain on their original clock.
Restoring a gameplay snapshot from a menu also restores pending gameplay
deliveries to the gameplay queue, even if loading discards that menu.

The added action belongs to the exact entity identity, independently of its
current targetname. It does not attach to another entity sharing that name or
reusing its factory slot. Runtime action ownership and finite fire counts are
saved with the existing I/O queue; generated event bridges are rebuilt after
restoration. Exhausted actions retire after their queued deliveries complete.
Removing their owner does not discard already queued deliveries; once those
finish, unused runtime definitions retire too. Canceling an event does not
replenish its finite count. An isolated runtime action also retires once
its queue is empty, even if its count was unlimited. The diagnostic remains
associated with the original owner and route across subsequent bindings.

C# callers can use `entity.AddOutput(text)` or the owning
`EntityOutputSystem.AddOutput(entity, text)`, whose result reports acceptance.
Run a menu/layout callback in its existing I/O scope when invoking entity APIs;
independent C# callers can address that layout's I/O system explicitly.

## Shared source names

Connections loaded by source name or wildcard can include emitters of
different classes. A relay sharing a timer's name cannot suppress the
timer's `OnTimer` actions. XSharp checks each class independently, reports
incompatibility once per class and connection, and retains queued work
when group membership changes. Wildcard results are reused within one
binding pass and refreshed after startup property changes. The packaged
`--entity-io` test uses a shared timer and relay name during save restoration
and movie playback.

## Declared data properties

The same input can update a writable property marked `[Property]`, using its
editor name (or its CLR property name when no alias is declared):

```text
ent_fire timer AddOutput "Interval 30"
ent_fire switch AddOutput "targetname new_switch"
ent_fire switch AddOutput "Origin 128 96 0"
```

Positions accept `x y`, `x y 0`, or the existing `{"x":128,"y":96}` form.
XSharp is 2D and rejects a nonzero z. Structured box values use the engine JSON
representation. Scalars use the existing typed schema; entity-valued properties
use the shared selector and current context. This changes runtime state without
rewriting a proximity placement's startup defaults. It cannot expose private
fields, runtime identity fields or arbitrary CLR members. Unlike the SDK's
unconditional colon replacement, a property string keeps its colons, so paths
and names are not damaged.

Invalid requests warn once per owner/definition and return without poisoning
later `AddOutput` requests. Recreating the same invalid runtime connection also
retains a deduplicated dispatch warning through saves. Existing validation limits apply: one day of
nonnegative delay, 4,096 connections/pending calls and the bounded dispatch
budget. Invalid numeric text is rejected rather than using C's permissive
`atoi`/`atof` fallback. These limits are explicit engine policies.

## Timer activation and saves

`logic_timer` uses itself as both caller and activator, including a manual
`FireTimer` input. This matches `CTimerEntity::FireTimer`; timers do not forward
the activator that happened to enable/fire them. A relay, branch or counter can
forward an incoming activation cause instead.

The [Source timer implementation](https://github.com/ValveSoftware/source-sdk-2013/blob/3e957b70b167929f120360115d359d1ecb4c1699/src/game/server/logicentities.cpp)
defines the following controls. XSharp schedules on simulation updates at 60 Hz.

- Set `RefireTime` in seconds. A fixed 0.1 s period takes six updates.
  Positive durations round up to the next update. The input clamps values
  below 0.01 s to 0.01 s. A map with no seconds or random setting retains
  the original `Interval` threshold (zero through Interval, inclusive).
- `StartDisabled` prevents initial firing. `Enable`, `ResetTimer`, and
  `FireTimer` restart a seconds-based cycle. Repeating the same fixed
  `RefireTime` input preserves its deadline. `AddToTimer` and
  `SubtractFromTimer` adjust the current cycle in seconds. An overdue timer
  runs on its next update. Disabled timers ignore these adjustments.
- Enabling a disabled seconds-based timer through `Toggle`, C# `Enabled`
  or Lua `engine.set_enabled` also schedules a full period. Synchronous
  `OnEnabled` listeners see that period and can adjust it. Assigning true
  again leaves the running deadline alone. Use the explicit `Enable` input
  to restart it. Legacy `Interval` timers resume their frame counter.
- `UseRandomTime`, `LowerRandomBound`, and `UpperRandomBound` configure the
  next reset. The timer uses the owning layout's deterministic generator
  and retains the sampled frame count through a save. Equal bounds still
  consume one draw per reset but use the exact bound to avoid an extra
  update from interpolation rounding.
- `UpDown` selects alternating `OnTimerLow` and `OnTimerHigh` outputs,
  starting low, in place of `OnTimer`. The phase survives saves.
- `Reset`, `Increment`, and `Decrement` remain available for frame counters.

The four new CLR events are explicitly nonserializable. Their wires live in the
I/O snapshot, and subscriptions are rebuilt on restoration. The serializer now
supports excluding an event and its backing field together. This keeps these
new event declarations out of the binary entity member stream. It does not
certify every historical full save/demo; current binary continuation and legacy
JSON snapshots have separate regression coverage.

Queued actions from revisions `91a457a6` and `d5943d61` store an untyped
`Pending.Value` without a typed `Payload`. For entity-valued input arguments,
those deliveries resolve `!self` and `!caller` from the original caller, falling
back to the receiver if that caller is gone. Empty references retain the
compatible activator fallback. This applies even after saving the queue again.
The input still receives its own context, and newly queued typed actions use
the current receiver for `!self`. The regression reconstructs the old JSON
records from source and exercises both overrides and forwarded values.

## Branch changes and listeners

`logic_branch.Toggle` and `ToggleTest` change its boolean value; they do not
disable the entity. `ToggleValue` remains an explicit XSharp alias. `SetValue`
and `Toggle` notify observing `logic_branch_listener` entities only when the
value actually changes, through a zero-delay input in the current layout's I/O
queue. These notifications use the changed branch as caller and activator,
matching Source's `CLogicBranch::UpdateValue`, rather than forwarding the
initiator of the original SetValue input.

Listeners read their configured branches without invoking each branch's Test
input. Automatic notifications emit only when the aggregate changes between
AllTrue, AllFalse and Mixed; a manual Test forces an output and retains its own
incoming activator. An empty list produces Mixed. Disabled branches still have
a boolean value; the existing XSharp listener enable/disable gate remains.
The saved aggregate suppresses redundant outputs after restore.

Each property from `Branch01` through `Branch16` can select a group, following
[the SDK's activation loop](https://github.com/ValveSoftware/source-sdk-2013/blob/3e957b70b167929f120360115d359d1ecb4c1699/src/game/server/logicentities.cpp#L2524-L2545).
For example, set `Branch01` to `gate_*` to monitor switches named `gate_a`
and `gate_b`. You can also give the switches a shared targetname. The selector
accepts `?` for one character and falls back to a class name if no names
match. A mixed selection keeps only logic_branch entities in the same layout.
Overlapping groups toggle each branch once per bulk command.

Membership is fixed on the first successful bind. A later rename preserves
the link. A subsequently created branch with the same name does not join.
The C# properties still return the first bound reference. To change one
group until respawn, use `ent_fire listener AddOutput "Branch01 right_*"`.
An invalid replacement warns once and leaves the old group intact.

Changes notify the listener through the layout queue without per-frame
polling. Saves preserve the resolved members and pending notifications.
Removing an entity excludes it even if the factory reuses its slot. XSharp
directs removal notifications to the listener so it can reevaluate survivors.
The pinned SDK removal loop addresses the branch itself.
See `source-branch-listener-reference.json` for the reviewed symbols and
`branch-listener-validation.json` for the tests and continuation checks.

## Directed line sampling

`logic_lineto` exposes Source's `Line` output through the shared controller also
used by the existing `logic_line_to` classname. Set `StartEntity` and `EndEntity`
to typed entity references. An unspecified endpoint uses the line entity's own
origin. The result is **destination minus source**, in two dimensions. `Line`
is emitted every simulation update even when unchanged, using the sampler as
caller and activator; it does not inherit an unrelated input's context.

The existing `OnChangeDistance`, `OnChangeVector` and `Metric` extensions remain.
Vector changes are independent of distance changes, so turning around a circle
still emits `OnChangeVector`. A removed endpoint produces a zero vector and a
ten-second retry interval; factory slot reuse does not adopt the replacement.
Setting an endpoint explicitly resumes sampling on the next update. Disabling
the sampler suppresses outputs. Its cadence and change caches are serialized,
and changing layouts rebases the remaining retry interval to that layout's clock.
Endpoints in different layouts are rejected as incompatible coordinate spaces.

Source schedules normal samples every0.01 seconds; XSharp quantizes that to one
60 Hz update. Source's named Activate lookup is represented by XSharp's typed
reference resolver. The exact source symbols and these adaptations are retained
in `source-line-reference.json`; validation is in `line-output-validation.json`.
The shared `Vector2` value type also supports binary serialization, so receiving
entities can retain the accepted I/O value in their saved state. This support
does not depend on a graphics or audio device.

## Scalar remapping

`math_remap` keeps the semantic `MinInput`, `MaxInput`, `MinOutput` and
`MaxOutput` fields. After authored properties are applied at spawn, equal input
bounds become `[0,1]` and descending input bounds are swapped. Output bounds
retain their order. The arithmetic multiplies before dividing, as Source does;
dividing first can change the last bit of the float result.

Default inputs extrapolate beyond the output range. `IgnoreOutOfRange` suppresses
inputs strictly outside the normalized input range, while `ClampOutputToRange`
limits accepted results. These independent boolean properties represent Source's
two flags. With descending output bounds, Source's clamp returns the second
bound for every accepted input; XSharp preserves that behavior instead of
sorting the output bounds. Boundary inputs are accepted. Repeated equal inputs
still emit `OutValue`, retaining the incoming activator and using the remapper
as caller. The existing enable/disable gate remains effective.

The C# `Interpolate` helper computes without emitting and throws for invalid
nonfinite arithmetic. `InValue` skips those cases, returns a finite fallback
and warns once per lifecycle; subsequent valid inputs continue normally. The
warning suppression survives binary restore. Runtime-edited input bounds use
the same normalization locally, without modifying the stored configuration.
These fault-tolerance/helper rules extend Source's spawn-only normalization and
unchecked floating-point arithmetic. References and validation are retained in
`source-math-remap-reference.json` and `math-remap-validation.json`.

## Numeric comparisons

See [comparison inputs and outputs](entities/logic-comparisons.md) for
`logic_compare` values, integer contributions per connection and
`logic_multicompare` queue semantics.

## Case routing and random selection

See [logic_case](entities/logic-case.md) for text labels, typed default
values, live connections and shuffle state across saves and replays.

## Counter queries and bounds

See [counter inputs, limits and delayed replies](entities/math-counter.md)
for the distinction between OnGetValue and OutGetValue, dynamic limits,
disabled counters and silent assignments.

## Map activation

See [map activation and global state](entities/map-lifecycle.md) for
`logic_auto`, `env_global`, the order of load events and the distinction
between loading a state slot and resuming a recorded demo.

## Physical layout input and dialogue outputs

An entity's physical layout-input callback runs with that entity as self,
caller and activator, restoring the previous I/O scope even on exceptions.
This gives menu buttons an activation cause without changing explicit I/O
inputs, which retain their sender's caller/activator. A button-to-dialogue Show
chain therefore preserves the button through OnOpened and the opening page.

Later physical dialogue actions use the gameplay player when owned by gameplay,
or the dialogue itself in an interface layout. Interface dialogues use their
layout's clock and edges, including while gameplay is paused or has no player.
See [the dialogue contract](development/configurable-capsules-and-dialogues.md)
and `dialogue-input-validation.json`. These are XSharp interaction semantics;
they are not a claim that the custom Markdown entity exists in Source or SNES.

## Door inputs and outputs

A `boss_door` accepts `Open`, `Close`, `Toggle`, `Lock` and `Unlock`. Its
`Locked` property defaults to false. Locking blocks player entry, opening
and toggling. An explicit close still works on an open manual door. A
toggle acts only at rest. Movement inputs cannot reverse an animation or
interrupt an automatic crossing, including its final control hold.

| Output | When it fires | `!activator` |
| --- | --- | --- |
| `OnOpen` | Opening begins | Door |
| `OnFullyOpen` | Opening finishes, before automatic travel | Door |
| `OnClose` | Closing begins | Door |
| `OnFullyClosed` | Closing finishes, excluding initial placement | Player who opened by touch, otherwise empty |
| `OnLockedUse` | First eligible blocked player attempt per contact | Player |

Custom maps that used `OnOpen` or `OnClose` for completion should switch to
`OnFullyOpen` or `OnFullyClosed`. Existing C# callbacks keep their timing.
The closing output stores a touch identity for one cycle, including across
save/restore. A manual open never borrows the input sender's activator.

The [Source SDK door controller](https://github.com/ValveSoftware/source-sdk-2013/blob/3e957b70b167929f120360115d359d1ecb4c1699/src/game/server/doors.cpp#L613-L1130)
provides the movement phases and lock rules. XSharp keeps the door as
`!caller` even for locked touches, where the SDK passes the touching entity
as both arguments. Single-panel doors can retry admission on later ticks.
Standard doors check entry on a new touch. XSharp retains its own panel
animations, camera handoff and travel logic.

`XSharp.LevelSmoke --penguin 2 --door-outputs` tests a manual cycle, a
locked touch, an automatic crossing and its continuation from a save made
during opening. The regression checks the ordered output values and both
entity identities against the actual door state.

## Source and validation boundary

The review uses Valve Source SDK2013 revision
`3e957b70b167929f120360115d359d1ecb4c1699`:
[baseentity.cpp](https://github.com/ValveSoftware/source-sdk-2013/blob/3e957b70b167929f120360115d359d1ecb4c1699/src/game/server/baseentity.cpp),
[cbase.cpp](https://github.com/ValveSoftware/source-sdk-2013/blob/3e957b70b167929f120360115d359d1ecb4c1699/src/game/server/cbase.cpp), and
[logicentities.cpp](https://github.com/ValveSoftware/source-sdk-2013/blob/3e957b70b167929f120360115d359d1ecb4c1699/src/game/server/logicentities.cpp).
`source-entity-io-runtime-reference.json` retains file/blob hashes and symbols;
no runtime dependency on the SDK or original ROMs is introduced.

The subsequent [picker priority review](entity-picker.md) implements terrain
occlusion of its primary pass and preserves the SDK's wall-permitting fallback.
Remaining I/O fidelity work includes content-specific asynchronous emitters and
broader historical-save checks.
The 2D PVS/picker and frame-quantized delays remain documented adaptations;
this milestone does not claim complete equivalence to every Source subsystem.


Final validation:6,276 core cases pass with34 existing skips, including26 new
runtime I/O/event cases. The muted Direct3D9 packaged-Penguin host compares40
updates after a full-engine save and40 updates during BK2 replay, checking frame,
RNG, recipient counter and queue size, plus once-action exhaustion. The Sandbox,
Editor and smoke host build with no warnings/errors. Engine/shared hashes match
between the host, core build and Sandbox. See `entity-io-runtime-validation.json`
for the tested scope and limits.
