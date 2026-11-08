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
factories despite its historical `EnemyContentRegistry` name. Future X2/X3 object
modules should use the same boundary. Shared vehicle/enemy event IDs will need
explicit subtype routing rather than duplicate whole-event registrations.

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

The demo compiles with both object modules. A separate metadata smoke loaded both
object types and extracted resources without initializing an engine, renderer or
audio device. It also checked that their assemblies do not reference enemy/boss
modules. This smoke does not validate movement, carrying or native frame parity.
