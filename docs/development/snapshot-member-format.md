# Snapshot member metadata and recovery

Engine save states now begin with an eight-byte format marker and version1.
The marker selects named reflective members. Readers detect a missing marker
and retain the earlier positional interpretation. Old snapshots cannot acquire
metadata retroactively, so their structural compatibility is still limited.

Every automatically reflected member stores its identity, declared type
identity, field/event kind, payload length and payload. Each payload has an
independent byte boundary, while retaining the engine-specific serializer
hooks and deferred entity references. Unknown members and incompatible type
identities are skipped before resolving or decoding their former payload.
A CompatibilityWarning callback reports these cases; save-state loading routes
it to the engine console with source SaveState. Dimension/type changes are
treated as incompatible rather than coercing saved values.

Default member IDs include the declaring type and field name, distinguishing
hidden inherited fields. SnapshotMemberAttribute supplies an explicit stable
ID. Apply it to a field/event, or use a field-targeted attribute for an auto
property, and keep that ID across renames. IDs must be unique in the hierarchy.

~~~csharp
[field: SnapshotMember("player.health-capacity")]
public int HealthCapacity { get; set; }
~~~

Members absent in the file retain CLR defaults because reflection restoration
uses uninitialized objects. Property initializers and constructors are not
executed. Types needing semantic defaults or data conversion must implement
their explicit restoration/migration logic, such as ISerializableListener.
This release does not introduce automatic semantic migrations.

## Failure handling

Named members check byte boundaries, duplicate IDs and complete consumption.
Truncated/invalid payloads fail explicitly. SaveState writes a neighboring
temporary file and replaces the slot only after serialization/flush succeeds.
Failed writes retain the previous slot and clean temporary files.

LoadState captures a rollback snapshot before applying a requested state.
A failure restores that snapshot and reports the error. If restoration and
rollback both fail, both exceptions are retained. These guarantees depend
on a successfully captured/restored rollback, not on reconstructing absent
assets, classes or an invalid world.

## Compatibility boundaries

Custom ISerializable implementations and the engine's manually ordered sections
retain their existing explicit formats/version tags. The new member envelope
does not make arbitrary edits to those positional routines compatible.
Removing an entire required entity class or an event handler method, changing
gameplay semantics or renaming namespaces requires explicit migration. Unknown removed member types
can be skipped, but a required root type must still resolve.

The demo build guard remains in force. A readable snapshot does not establish
deterministic playback after a physics/controller change.

## Validation

Tests simulate old and new class layouts with a removed member whose type
resolver deliberately throws, reordered/renamed retained fields, a changed
type, an added field, truncation, legacy encoding, event handlers, failed
restore rollback and failed atomic saves. The production parity host can
exercise recording and restoration of the exported Penguin map with
--verify-recording --verify-snapshot-restore. That path checks all live
sprite identities/positions/velocities/HP, X state and game context, then
continues input playback. It is separate from certification of all game
states or cross-build deterministic movies.
