# P02 · X3 display transfers from the packaged game

The [continuous display test](p02-x3-sprite-submission.md) originally
took the upload lengths and both palette request bytes from each
CPU observation. The new check derives them before entering the
task return clock and tests every active length against low WRAM.
It never reads a descriptor's pixels or sends data to a video device.

## Player and weapon requests

A pose change at `$04:8090` triggers the service at `$04:BCA2`.
Its six-byte records carry the length in 16-byte units. The budget
at `$1F38` discards bit zero, so doubling the budget loses 16 bytes
for an odd count. The first record alone can begin with zero.
The terminal flag belongs to the destination.

With just those transfers, 178 pose changes account for 421 packets
and 177,600 bytes. Five tasks still have an incomplete queue.
The [CPU control](../../../tools/parity/test_x3_frost_object_uploads.py)
checks the caller, the list offset, the insertion cursor, the packet
lengths and the resulting low-WRAM state.

| Task | Additional request at `$00:872F` | Bytes appended |
| ---: | --- | --- |
| 90 | Fang selection + `$3E` | 1024, 384, 256, 64, 64 |
| 112 | Frost selection + `$3E` | 64, 64 |
| 168 | First nonresident shot, offset `$66` | 1024 after the three player packets |
| 169 | Offset `$64` | 768 |
| 170 | Offset `$62` | 256 |

The next two shots at 573 and 583 reuse the resident graphics.
The [length queue](../../../XSharpShared/Engine/Parity/X3ObjectUploadQueue.cs)
checks the [bank boundary](../native-code/x3/x3-service-00872f.md).
An exact end at `$10000` emits a single count. A strict crossing
emits two. The prefix now accounts for 431 packets and 181,568 bytes.

## Full and partial palettes

The two imported programs generate 180 full-palette requests.
Stage crossings add three, including two that coincide with program
updates at 127 and 547. The switch service issues three partial
requests at both 90 and 112. Charge produces another 24 partial
requests. The test compares both bytes even when the NMI can clear
both in a single full transfer.

Across 721 calls, 181 have a full request and 26 have a partial
request. Twelve have both. The controlled clock still reaches the
first discarded post on 733. Run `X3ObjectUploadTests` and
`X3FrostSubmissionOrderTests` with the same private files as the
continuous test. External actor measurements and the event directory
still participate. No additional game tick is suppressed in standalone
playback by this timing check.
