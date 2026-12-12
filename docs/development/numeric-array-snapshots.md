# Numeric arrays in binary snapshots

The Penguin recording failure reported System.UInt16[] as nonserializable.
BinarySerializer already supported directly declared arrays, but WriteObject
and ReadObject did not dispatch runtime array types through that path.
Native door map arrays inside object-valued initialization data exposed it.

Object-valued arrays now use the same array reader/writer as typed fields.
Numeric elements include the standard signed/unsigned integer widths,
float/double/decimal/Half, Int128/UInt128, native integers, BigInteger,
Complex and the engine fixed-point numbers. Empty arrays, rectangular ranks,
jagged arrays and null elements are supported. Nonzero lower bounds use a
reserved negative first length and explicit dimension lengths/bounds.
Existing zero-based typed-array encoding is retained.

Validation includes124 focused cases, covering20 numeric element types at
ranks1..3 with empty/nonempty dimensions, boxed and typed paths, dictionary
object values, nesting and nonzero lower bounds. The original three focused
tests reproduced the reported exception before the fix. All7665 engine cases
pass. The muted parity host loaded the exported Penguin level, created an
actual demo through DemoController.StartRecording/StopRecording and wrote a
snapshot-bearing movie. This smoke tests recording admission, not a full
restored-gameplay comparison.

Use --verify-recording on XSharp.X1MovieParity to repeat that production
snapshot creation during a replay. The generated recording-smoke.bk2 is an
admission artifact, with no input frames.

## Cross-version compatibility

This array fix does not change the current reflected-field positional layout
or relax the demo build identity guard. Schema evolution is a separate active
request. Removed fields need serialized member identity/type metadata and a
reader that consumes obsolete values without shifting subsequent members.
Unknown removed types, incompatible type changes, manual ISerializable layouts,
event methods and gameplay invariants require explicit policies or migrations.
A successful read alone cannot establish deterministic cross-build replay.
