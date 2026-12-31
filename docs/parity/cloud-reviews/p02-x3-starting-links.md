# P02 · Saved X3 camera claims and the pre-scan slot check

The [camera study](../native-code/x3/x3-proximity.md) identifies the
257 column offsets at `$7E:F800` and the rows beginning at `$7E:FA02`.
Each row starts with its claim byte. A retained marker can block a
second scan even after its actor has left.

The optional BSNESv115+ X3 import locates the two relevant Waterbox
pages independently. The shared directory is always in the first.
Eighty complete rows fit after it. At 81 the next flag fits too, but
the rest of that row crosses into the next page. A missing or truncated
second page makes the longer directory unavailable. The reader checks
the first offset, monotonicity, five-byte alignment and the 1,024-byte
cleared span before exposing any claims. It leaves X1, X2 and low-RAM
starts unchanged.

## Independent camera inputs

The saved Frost Shield state carries seven active claims in 151
rows. The two palette markers and one already consumed item stay
claimed. The other groups follow the current packaged owners. The
CPU check at `$00:9C54` precedes the entering-band scan. A body
claimed by the scan on 241 first participates at 242. An actor that
retired during the sweep no longer participates on the same visit.

The projection checks 15 enemies, 16 stage objects, 40 small effects
and 16 type-two records on each of 721 visits. These 62,727 checks
compare the two-byte vacancy predicate at `$02:D832`. They do not
equate the entire actor header with a Boolean. The 108,871 link
checks compare each claim byte. The [display projection](p02-x3-object-uploads.md)
passes both results to the camera event walker. The control still
uses the measured actor sweep and the command port.

Run `X3InitialEventLinkTests`, `X3FrostSubmissionOrderTests` and
`X3EventClockTests`. Under `tools/parity` the CPU controls are
`test_x3_frost_camera_markers` and `test_x3_event_work`.
