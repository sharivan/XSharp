# P02 · Pricing the X3 player return in the task clock

The [CPU return study](p02-frost-tail.md) measured two spans outside
the pose comparison and transfer. The current task exporter supplies
the action, inhibit byte and direction at `04:8059`, then reads the
post-transfer pose and attributes at `04:80A2`. The RTL at `04:80BE`
must return to `00:D98F` with D restored. Partial visits, water, bubbles,
active drift and the forced transfer path remain measured.

[The clock](../../../XSharpShared/Engine/Parity/X3PlayerTailClock.cs)
charges 2,074 before the gate for ordinary walking and 666 if +$6E
is set. The caller costs a further 470 after display. The separate
gate and upload on 733 already account for 3,356 clocks. The saved
pose masks bit seven regardless of whether an upload took place.
The return also clears the two input words and the contact bytes.

| Input | After shoulder calls | Caller | Still measured |
|---:|---:|---:|---:|
| 350 | 39,224 | 1,136 | 38,088 |
| 732, 733, 735 | 8,054 | 2,544 | 5,510 |
| 789 | 19,282 | 2,544 | 16,738 |
| 828 | 7,576 | 2,544 | 5,032 |

In the private Frost Shield export, 5,445 ordinary visits and 37
inhibited visits account for 13,894,112 clocks. The 25 pilot visits
overlap these inputs. Removing the optional Tail object yields the
same earlier fields on every row of the two exports, including pause,
interrupts and the terminal acknowledgement.

Use the existing `linux_x3_task_clock.py` export with `--work` and
`--complete-frost`. Run `test_x3_player_tail` under `tools/parity`
with X3 USA for the 512 action and inhibit combinations, transfer
variants and exclusion controls. The Release tests in
`X3TaskClockCaptureTests` check the calculated fields and times with
the fresh export and preserve compatibility with older inputs that
lack Tail. Use the Frost-only tests if the separate Catfish inputs
are unavailable.

The current control uses the remaining measured work to check the
21 discarded posts. The [remaining action costs](p02-frost-actions.md)
on 733 are 3,242 before walking, 2,096 in the walk itself and 172
after the action. Playback without CPU assistance still diverges at
observation 734.
