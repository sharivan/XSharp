# P01 · Magnetic field placement and its palette slot

A recycled small record receives the integer placement, retaining both
fractions. The field was admitted with the correct fractions, then
post-spawn property restoration overwrote them. In Neons the Reploid
debris leaves Y fraction `$D0`. The next field restored zero and later
owners inherited that reset. Burner showed the same loss with `$40`.

A field now keeps the camera's position when it owns an X2 small record.
Its priority follows the slot. The field can also create a palette during
the pass. A higher slot is still due for initialization, while a lower
one waits until the next pass. The palette uses the existing dynamic
small-effect admission and the first-write delay for a slot already
passed. The ordinary X2 placement and X3 pause branches are unchanged.

Before the change both fractional controls failed. Only the earlier
palette hole waited correctly. The controls exercise post-spawn,
release and both relative orders of owner and child.

Neons matches all 2,058 compared effect positions, up from 2,019.
Burner matches all 1,513, up from 1,504. The missing palette
initialization at 455 is now present, giving 600 matching phases.
The separate Reploid slot change also brings proximity comparisons to
209 and 37 matches in these runs, with no differences. Unlinked slots
and uncovered fields remain outside these counts.
