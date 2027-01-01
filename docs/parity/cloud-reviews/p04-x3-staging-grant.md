# Catfish loader and worker entry

The [worker return](p04-x3-staging-post.md) previously started each slice
at an observed grant. Its private test now starts at the preceding player
yield, $00:998C with S=$013D. The original worker counters remain assertions.

The separate [grant clock](../../../XSharpShared/Engine/Parity/X3StagingGrantClock.cs)
takes a pre-VBlank phase, low WRAM and the US object directory. It reuses
the scheduler's yield for the player and for the loading task at $40.
The latter saves word indexes at $B292 and resumes the search at $50.
The scheduler reaches $812E, clears $09CE, then examines $90. This final
descriptor restores a suspended worker without decrementing $91.

| Loader visit | Return path | CPU to $8131 | CPU to worker | Entry | S |
| --- | --- | ---: | ---: | --- | --- |
| New group | $B1FC selects the first record | 3,804 | 4,082 | $B730 | $02BF |
| Next record | $B27E branches to $B22A | 3,450 | 3,728 | $B730 | $02BF |
| Worker still active | $B239 reads $F5 and waits | 2,600 | 2,928 | $8159 | $02BA |

The [request selector](p04-x3-saved-resource-request.md) indexes the
stage table at $08:8623. A saved X must select a complete six-byte
record in that group. The final $FF cannot start another request.
A mismatched stack, unavailable worker, other runnable task or VBlank
during the grant prevents advancing the caller's clock. The original
single-task interfaces still stop or reject when another task is due.

## Evidence

The earlier return stopped after 556 CPU master cycles at $813C on
a fresh group and after 648 at $814B on both restored paths. In all
three cases the post was still pending. The [CPU probe](../../../tools/parity/test_x3_catfish_workers.py)
now counts from $998C through both yields to the first worker opcode.
It verifies the stack and post independently of elapsed display time.

| Recording | First | Next | Restored | CPU | Refresh stalls | Elapsed |
| --- | ---: | ---: | ---: | ---: | ---: | ---: |
| Heart Tank | 1 | 2 | 11 | 43,746 | 31 | 44,986 |
| Neons to Heart Tank | 2 | 2 | 15 | 59,540 | 42 | 61,220 |
| Climb to body armor | 1 | 2 | 6 | 29,106 | 21 | 29,946 |
| Total | 4 | 6 | 32 | 132,392 | 94 | 136,152 |

CPU and elapsed values are master cycles. Elapsed includes the refresh
stalls. The [private cases](../../../XSharp.Tests/X3StagingWorkerTests.Posts.cs)
use absolute $998C and $8131 counters from the independent CPU replay
of the embedded state and BK2 input. From the earlier display alone the
[fixture](../../../XSharp.Tests/X3StagingWorkerTests.Grants.cs) projects
the ordinary posted player, a previously running worker's suspension
and four group requests from the stage events. It checks all 42 clear
times, grants, requests and stacks, then runs the same worker through
32 interrupts and ten retirements. The 32 player restarts still check
their DMA lengths, transfer timing, controller words and counters.

These controls require the local X3 US image and private captures.
The [synthetic cases](../../../XSharp.Tests/X3StagingGrantClockTests.cs)
need neither. The absolute player yield and the event request remain
inputs. Work before the yield, transfers after a worker retires and
complete screen composition remain outside this result.
