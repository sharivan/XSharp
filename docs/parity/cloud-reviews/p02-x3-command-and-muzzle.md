# P02. Direction countdown, dash heading and shield origin

Three independent CPU branches account for small differences in
the supported player visits. Each also appears outside the first
retained task.

* The command parser at $04:A8ED takes an extra 80 master cycles
  on a countdown and 104 when the window expires at $A938. The
  sweep checks that the live counter really fell by one. A fresh
  command and a successful double tap have separate paths. The
  early charge and aerial controllers use the same countdown cost.
* In a sustained ground dash to the left, $04:8A91 and $04:B576
  each add ten cycles. This happens with both an empty hand and
  a carried shield. The extra work of the shield remains separate.
* The carried weapon uses $01:8C24. Each negative gun offset costs
  18 cycles to sign extend. The right-facing branch then spends
  32 cycles mirroring the horizontal displacement. The sweep reads
  the same unmirrored offsets as the arm control.

The synthetic visits in `test_x3_player_action_work` check the
two headings, the separate sign branches, and the jump and dash
images on either side of the vertical sign change. The private
`X3StageClockEvidenceTests` checks 13 more complete visits. They
were short by 80, 104, 20 or 18 cycles before this change.

After [the clip edge checks](p02-x3-fragment-clipping.md), 76 of
398 projected Frost Shield visits gain CPU work. Exact CPU totals
rise from 213 to 251. No projected visit exceeds its measured CPU
budget. Device times and record counts still agree in all 398,
and unassisted playback preserves the 21 waits. Other CPU paths
remain lower bounds.
