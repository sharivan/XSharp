# Map activation and named global state

The map classes `logic_auto` and `env_global` use the standard entity schema.
Both work through the level package, editor, C# and existing I/O queue.
State belongs to one engine session. Maps and UI layouts share names, while
their output queues and simulation clocks stay separate.

## Example

Place an `env_global` with target name `power`, GlobalState `reactor`,
InitializeOnSpawn enabled and InitialState `On`. Place a `logic_auto` with
GlobalState `reactor` and a `math_counter` named `display`. Leave all
parameters empty except the increment.

| Source | Output | Target | Input | Parameter |
| --- | --- | --- | --- | --- |
| logic_auto | OnMapTransition | power | AddToCounter | 1 |
| logic_auto | OnMapSpawn | power | GetCounter | |
| power | Counter | display | SetValue | |

Each arrival from a different map increments the shared count before
reading it. Leave the authored Counter at zero to retain the previous count.
Changing the state to Off disables future activations with this key.
A blank GlobalState on the auto makes activation unconditional.

## Activation

At the first scheduled think 0.2 seconds after activation (12 updates at
60 Hz), the entity checks its enabled flag and optional global condition.
Only On passes. A failed check consumes the scheduled think and leaves
the entity available for later activation. It does not poll every frame.
The caller is the auto and the activator is null.

| Host event | First output |
| --- | --- |
| Initial map or same-map restart/checkpoint reload | OnNewGame |
| Map identity changes | OnMapTransition |
| Successful explicit state-slot load | OnLoadGame |
| Host calls Activate with Background | OnBackgroundMap |

OnMapSpawn follows the specific output. A host supplying a MapRound also
gets OnMultiNewMap or OnMultiNewRound last. The current single-player hosts
do not create multiplayer rounds or background-map sessions. Mapping load
reasons onto XSharp map identities is a host convention. FireOnce removes
the auto after a successful emission. Already scheduled actions survive.
The inherited OnSpawn is an independent XSharp lifecycle notification.

The saved activation carries its deadline, reason and round. Moving between
layout clocks preserves the remaining wait. A manual load rearms surviving
autos after the entire slot has been restored, replacing any pending activation.
Demo playback and failed-load rollback resume the snapshot instead.
Rearming during replay would inject a spurious OnLoadGame.

## Global state

- GlobalState is a case-sensitive key. A missing name removes the placement
  with a warning. An unknown key reads as Off for an activation check.
- InitializeOnSpawn initializes a missing record with InitialState (Off, On
  or Dead). An explicit nonzero Counter also sets an existing record's
  counter. The property describes startup configuration.
- TurnOn, TurnOff and Remove set On, Off and Dead. Remove leaves the entity
  and its integer in place. Toggle switches Off and On and ignores Dead.
- SetCounter, AddToCounter and GetCounter create a missing record as On
  even with no output subscribers. They retain an existing status. GetCounter
  emits the signed integer on Counter with the incoming activator.
- The level I/O snapshot owns up to 4,096 named entries. Reconfiguring
  map connections keeps them. Restoring an older snapshot without globals
  starts with an empty table. Invalid status values fail before replacing it.

## Evidence and checks

Valve Source SDK 2013 revision `3e957b70b167929f120360115d359d1ecb4c1699`
defines [activation order and timing](https://github.com/ValveSoftware/source-sdk-2013/blob/3e957b70b167929f120360115d359d1ecb4c1699/src/game/server/logicauto.cpp#L68-L119),
[global state and counter inputs](https://github.com/ValveSoftware/source-sdk-2013/blob/3e957b70b167929f120360115d359d1ecb4c1699/src/game/server/logicentities.cpp#L897-L1087)
and [missing-key defaults](https://github.com/ValveSoftware/source-sdk-2013/blob/3e957b70b167929f120360115d359d1ecb4c1699/src/game/server/globalstate.cpp#L59-L65).

`MapLifecycleIOTests` checks packaged placements, deadlines, gate sampling,
output order, caller and activator, delayed delivery after removal, snapshot
validation and clock changes. The LevelEditor self-test checks the public
input and output names and edits the global properties. The muted
`--entity-io` LevelSmoke test compares 40 updates of the uninterrupted run
with a full restore and another 40 with XSharp BK2 playback. Its explicit
slot-load check expects 15 + 4 from OnLoadGame instead of the pending
transition's 15 + 2. These tests cover engine I/O and replay determinism.
