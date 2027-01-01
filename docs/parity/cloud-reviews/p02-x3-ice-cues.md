# P02. Ice growth flags before a strip change

The ordinary shield samples animation flags during growth at
$01:A672. A terminal cell can install the next strip immediately.
The previous flags saved at the end of the visit then belong to
that new strip. The live clock now receives the transient sample
used for the sound command and tests the incoming timer for the
tick. The transient value clears each visit and is excluded from
serialization.

* At 800 the timer expires before the phase changes from 6 to 8.
  The outgoing marker costs 1,426 master cycles and the expired
  tick adds 574 over the short path.
* At 365 and 803 cue one adds 46 for the branch and 614 for
  the command. At 804 only the branch repeats.

The four costs were missing in the [walk entry build](p02-x3-walk-entry.md).
`X3FrostShieldTests` checks both facings, the pre-rebind marker,
the repeated cue and the first visit after growth. The existing
`test_x3_frost_body_work` probe covers aligned and unaligned pages.
The other 394 projections retain their prior values.

`X3StageClockEvidenceTests` now checks a minimum of 398 exact CPU
budgets as well as 398 exact CX4 budgets. The present run matches
both and the record counts on all 398 admitted visits, with 21
holds and 5,481 command observations unchanged. Another 5,083
visits lack a cost projection. This result applies only to the
supported work in this run.
