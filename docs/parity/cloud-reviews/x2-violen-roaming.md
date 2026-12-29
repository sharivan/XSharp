# Violen in a roaming Hunter room

The checkpoint event in stage nine and the body selected by $04:B793
share the flail and the room terrain sweep. Their entrance coordinates,
attack table, first conversation and retreat differ. The fortress keeps
its original event anchor and starts with a block change. The roaming
body starts at the room attachment and selects a move. The first
conversation requests $1C and holds until the text sign clears. It
restarts animation one before the gauge begins to fill.

## Ground volley

$29:A42F uses $06:DA19 for the roaming columns and $06:DA29 in the
fortress. Each table uses one draw for a living target. A defeated
target skips the draw. The roaming columns include the grounded punch.
It faces X, selects animation six and counts down 30 visits. After the
wind-up the marker consumes projectile variants four down to zero. A
full projectile pool still spends the variant. No fortress map writes
belong to this sequence.

In the controlled stage-one probe, the first volley requests land on
visits 163, 172, 181, 190 and 199. A 700-visit comparison starts at the
selected actor with the original room foreground, a fixed player and a
known random state. The 22 fields on each visit include the body and
flail actions, substeps, poses, positions, speeds, health, timers,
turning state, impact count and random state. The digest covers each
visit. It does not describe a recorded playthrough.

## Retreat

The body sets the recovery bit at the end of the lethal hold. Landing
or flail recall can defer $1D. The body waits for the reply, clears both
speeds and selects animation three. $29:A835 then uses $00:D957. That
service adds 64 to upward speed before moving. It runs even on the
visit whose previous visibility result retires the flail. The body is
removed one visit later. This exit does not complete the stage.

`test_x2_violen_roaming.py` checks both attack tables, failed allocation,
the linked trace and the rising retreat. `X2ViolenRoamingTests.cs`
covers the corresponding controller paths. The existing fortress tests
remain separate. The room owner, player collisions, the live text
window and final composition require additional integration tests.
