# Original stage objects and vehicles

The expanded implementation scope includes remaining non-hostile objects in X1,
X2 and X3: elevators, moving platforms, usable vehicles and other stage devices.
This is independent of the 104-actor recent enemy-control conversion ledger.
The [initial object inventory](implementation-progress.json) records reviewed
catalog names and known existing core placeholders. Classification of unnamed
ROM events is still pending; this initial list is not an exhaustive certification.

`XSharp.Objects.Common` owns a neutral extracted-art/physics bridge with no
enemy/boss dependency. `XSharp.Objects.X1` is an optional content module; the demo
selects it explicitly. The existing content registry accepts general `Sprite`
factories despite its historical `EnemyContentRegistry` name. The X2 objects
module uses the same boundary; X3 content should follow it. Shared vehicle/enemy event IDs use exact subtype routing before whole-event factories.

## Boomer Kuwanger elevator, X1 object 3D

`BoomerKuwangerElevator` replaces the empty `BKElevator` fallback when the optional
X1 objects module is enabled. It supplies a solid 160-pixel floor, boarding gate,
sixty-tick start delay and altitude-dependent ascent, ending at Y=0ACF. Route origin
and destination are configurable in code; original content defaults to 0580,1180.
Player transport uses the engine's solid-sprite carrying mechanism.

Original evidence is X1 USA SHA1 `449A00631208FBCC8D58209E66D0D488674B7FB1`,
routine `$87:ADD8..AF5C`, shape `$86:D19E` (half width 80, half height 19) and
velocity table `$86:D1A2`: 0100,0180,0200,0100,0000 in upward-positive 8.8.
Transitions occur at native Y=1040,F80,C80,ACF. The extraction source record is
retained in the inventory, independently of behavioral fidelity.

The art recipe uses original assembly 7B/resource 72, palette 014C and level 7,
load-set 3. Tiles 48..53 are explicitly treated as transparent unloaded padding;
this is an authoring assumption, not verified original VRAM data. The exported
metadata retains that limitation. Native stage camera limits, shaking, sounds,
offscreen activation and exact player pushout have not been reproduced/verified.
The actor is a functional implementation, not a completed native-parity port.

Validation: the demo compiled with zero warnings/errors after adding the module.
Behavioral tests, save-state continuation, real rendering and emulator comparisons
remain deferred under the current implementation-first instruction.

## Lift Platform, X2 object 62

`XSharp.Objects.X2` registers this solid platform independently of enemies. Its
five native route variants are down/up, right/left, left/right, a four-direction
loop and up/down. Vertical speed is 1.25 pixels/tick; horizontal speed is 1.5.
Boarding advances the route and applies the original eight-tick down/up response.
Original direction/rider frame selections and shapes are retained as extracted
control metadata. Cosmetic propeller/flame helper entities are still pending.

Evidence: X2 USA SHA1 `637079014421563283CDED6AEAA0604597B2E33C`,
`$29:B7F6..BA32`, shape `$06:DB98`, route directory `$06:DBA2`,
velocity table `$06:DBBD`, direction/animation table `$06:DBED`.
Unlike the Kuwanger art recipe, this actor uses fully available packet tiles
without transparent-padding assumptions. Solid support and boarding use engine
collision adapters, whose ordering is not yet certified against the original.

The arrow-facing correction translates native global OBJ flip40 as Left relative
to the extracted right-facing horizontal frame; flag0 is Right. Previously the
mapping was inverted. `$29:B9EB..BA17` copies the native flags from
`$06:DBED` directly into the actor's X/Y flip bits. Five production-actor tests
cover all initial routes, native idle frame selection and unchanged displacement;
all five fail before the correction and pass afterward. This is scoped facing
validation, not whole-object parity. Thruster/helper integration remains open:
`$29:B824..B87C` allocates three small actors10, and `$29:BA18..BA43` updates
their requests from `$06:DBCD`. The latter enables the opposite side's flame
for horizontal travel; it must be ported with its native activation/animation.

The demo compiles with both object modules. A separate metadata smoke loaded both
object types and extracted resources without initializing an engine, renderer or
audio device. It also checked that their assemblies do not reference enemy/boss
modules. This smoke does not validate movement, carrying or native frame parity.

## Mine Cart, X1 object 2B

The optional X1 object module replaces the empty core `MineCart` class for this
event. The cart starts when boarded and carries the player through engine solid
support. Original slope-category remapping/acceleration tables are embedded from
`$86:BB9A` and `$86:CE55`; speed is capped at five pixels/tick. The air path uses
the original 13/256 gravity, three-pixel downward cap, eight-position launch
history and quarter-speed landing rebound. Ordinary walls reverse movement,
breakable terrain removes the affected placed cells, and collision type 34
starts the short crash presentation/removal phase.

Original control entry is X1 USA `$88:97BA`. The pinned packet is
`x1/2b-mine-cart`, assembly 43/resource 46/palette E2; its tiles need no assumed
padding. The actual body-shape pointer is `$86:CE43`, not CE46 from the historical
disassembly. Walking body frames 0/1 use the original three-tick timing.

Mine-cart terrain/slope sweeps, rider momentum/animation flags, native crash
debris/RNG, rail helper object 1B and camera integration still need work and
behavioral verification. This is usable vehicle control implemented from the
original state flow with explicit engine adapters, not a complete native replay.
The demo build and device-free metadata smoke passed for all three object types;
movement/carrying and crash behavior were not executed in a gameplay test.

## Standard Ride Armor, X1 event 2F/01

The [Ride Armor and Armor Soldier record](x1-ride-armor.md) documents the player
vehicle, native controller separation, pilot boarding/stealing, dynamic rider
graphics, reusable source spans and focused headless/DX9 validation.
