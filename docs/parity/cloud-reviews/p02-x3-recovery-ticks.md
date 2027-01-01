# P02. Recovery items and short player animation steps

The small and large health pickups have two-tick cells on the
ground. The managed idle strip starts after the first spent tick.
Each subsequent odd strip index starts a new cell. Index seven also
reads the relative word. Landing and airborne updates stay outside
this inference. The clock checks both the contact state and the
actual advance of the strip.

The first two one-tick startup cells of the ground dash can show
image 55 or 58 twice. $3F:D041 advances to $D044 and $D071 advances
to $D074. The script advances with a fresh timer of one, even though
the image stays unchanged. The last two-tick loop keeps its separate
price. Walking from image 11 to 12 reaches $3F:CEFE, where the
$04:B9A7 image read crosses a page.

## Controls

`test_x3_frost_animation_loops` checks 40 adjacent dash cells, 34
walking crossings and the recovery items in the independent US X3
CPU export. For those items, 180 visits keep the cursor, 134 advance
normally and 41 take the relative branch. Task 1643 combines the
walking crossing with a large item loop. The before and after cost
of that task differs by 688 master clocks.

After [the full-charge change](p02-x3-full-charge-cost.md), these
three paths raise the independent CPU cost of 42 of 398 supported
tasks. Exact CPU totals rise from 194 to 213. None exceeds the
measured budget. The 21 waits, record counts, CX4 costs and pose
uploads remain unchanged. `X3StageClockEvidenceTests` compares
individual totals only after recording the complete unassisted pass.
This leaves other CPU work and unsupported paths outside this result.
