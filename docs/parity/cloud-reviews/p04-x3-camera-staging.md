# From the event scan to a Catfish staging grant

The [grant service](p04-x3-staging-grant.md) can now start at the
post-scroll event scan. The [camera entry](../../../XSharpShared/Engine/Parity/X3CameraStagingClock.cs)
uses the live links for that scan, then runs the pause check, meters,
ordinary sprite lists and command zero. The same image supplies both the
CX4 component directory and the object program table. The two yields
follow on the same absolute NTSC clock. An unsupported scan, interrupt
or missing loader leaves the caller's phase unchanged.

The ordinary acknowledgement still has its original contract. In this
experiment it stopped at the intervening descriptor on every visit.
The new entry predicts the player yield, post clearance, worker start
or restoration, resource number, device work and both status read counts.

| Route | Grants | Sprite records | CPU to yield | CX4 cycles | Page reads | Command reads | Elapsed to worker |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| Heart Tank | 14 | 56 | 370,362 | 50,201 | 112 | 741 | 426,628 |
| Neons to Heart Tank | 19 | 162 | 802,702 | 72,733 | 189 | 1,143 | 888,282 |
| Climb to body armor | 9 | 27 | 331,488 | 30,684 | 87 | 452 | 371,474 |
| Total | 42 | 245 | 1,504,552 | 153,618 | 388 | 2,336 | 1,686,384 |

Each sprite record may reference multiple components. CPU and elapsed
columns are master cycles. CPU to yield includes the status polling.
Elapsed also includes the 132,392 clocks of the grant and 1,236 DRAM
refresh stalls over the whole interval.

## Private reproduction

With the accepted X3 US image and three verified capture folders, run
`python tools/parity/x3_staging_work.py "$XSHARP_TEST_X3_CAPTURES" "$XSHARP_TEST_X3_CLOCK"`.
The [exporter](../../../tools/parity/x3_staging_work.py) creates a new
private `staging.jsonl` outside Git. The clock folder may also contain
the earlier task exports. Keep the file local.

The embedded CPU state and controller log drive the replay. The worker
windows set the stopping point. All 1,483 preceding and active input
visits check the complete low-WRAM observation. Only a live loader at
$9C54 can supply the private memory and marker snapshot. The exporter
rejects missing scans, incompatible stacks and reordered events.
The [managed control](../../../XSharp.Tests/X3CameraStagingClockTests.cs)
checks both digests, starts each visit at its measured camera phase and
compares all 42 grants. The separate synthetic controls exercise the
ordinary rejection, a split at $998C and an interrupt during the scan.

The actor work before the scan still has an external starting boundary.
This experiment does not enable private replay data during gameplay or
certify the complete presentation.
