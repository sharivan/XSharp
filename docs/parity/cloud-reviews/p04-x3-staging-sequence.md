# Catfish loader continuity across four requests

Removing the intermediate descriptors and stacks left only the four
initial grants reachable. The earlier isolated measurements could not
continue the remaining 57 visits. The new [group clock](../../../XSharpShared/Engine/Parity/X3StagingSequence.cs)
owns the active resource, worker, record and script cursors, produced
bytes, transfer progress and marker wait from a single request.

At $998C the first visit installs slot one. Every later visit resumes
it. The existing [grant](p04-x3-staging-grant.md) selects a new worker
only after a complete upload. A worker that suspends preserves its
compressed input, control bits and token position. Its work after RTI
continues through the next poll before the player resumes. At that
point the remaining count can differ from the earlier display sample.
The cumulative output cursor advances only on [retirement](p04-x3-staging-retirement.md).

A retired worker gives the loader its next [transfer](p04-x3-staging-transfer.md)
visit. A marker or budget wait holds the same record. A complete row
with the final flag advances to the next record. A group stays active
through the subsequent call that consumes the terminator.

## Independent observations

The [continuity control](../../../XSharp.Tests/X3StagingTransferTests.Sequence.cs)
joins the two private exports in camera order. It takes the group from
the opening request. Before each call it clears both descriptors,
$EE through $F1, $F5 through $FF, both private stacks and $1F18.
No intermediate display snapshot supplies the worker state, list
cursor, branch choice or ending condition.

The BK2 provides the next input. The 61 following fetch times come
from the $9987 rows of `native_x3_catfish_cpu.replay`, indexed by
the following input. The direct transfer export already carries 19
of these observations. The other 42 are assertions in the test.
Each visit checks its command, task returns, output cursor and both
controller histories. Suspensions check the remaining length at the
next camera scan. Transfers check the appended queue bytes.

| Recording | Groups | Worker suspensions | Retirements | Transfer and release visits | Master cycles from $9C54 to next $9987 |
| --- | ---: | ---: | ---: | ---: | ---: |
| Heart Tank | 1 | 11 | 3 | 7 | 4,879,304 |
| Neons to Heart Tank | 2 | 15 | 4 | 8 | 5,921,384 |
| Climb to body armor | 1 | 6 | 3 | 4 | 3,173,476 |
| Total | 4 | 32 | 10 | 19 | 13,974,164 |

A rejected post leaves even a partially consumed worker unchanged.
The synthetic controls retry both initial and suspended work and
reject stale clocks, skipped visits and a second release. The caller
still supplies the camera boundary, ordinary scene, live links, and
competing uploads. The 7,836,252 elapsed master cycles before those
camera scans remain outside this comparison. This is a partial clock
test with no movie registration.
