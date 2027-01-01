# P01 · X2 magnetic field graphics task

The [field allocator](../native-code/x2/x2-shared-29d2f1.md) tries a small
$33 palette before $29:D22F looks for an enemy record. If that second
allocation fails, the palette stays alive. On success the field owns
a non-drawing $02/07 task with the field's integer coordinates and the
enemy slot's retained fractions. It releases the palette first.

The enemy pass selects the two-visit cells at $2F:D6EC and $D6EF.
The first visit queues no data. The next one consumes the pending
request. Later page changes request 512 bytes at VRAM word $2800
from $2B:F300 or $2B:F500. The optional graphics loader accepts these
direct descriptors on the shared queue without starting slot one.
An out-of-range camera requests release on the following enemy visit.
The owner can also release its child during the later effect pass.

Before this change, three tests failed when both pools had a free
slot. Three exhaustion controls already passed. The focused run passed
402 tests. The wider entry and controller run passed 397. The additional
CF-0 run passed 353. The two new
Python comparisons failed before the adapter change. All 379 scene
comparison tests passed afterward.

Burner allocates the child at 455 and frees it at 482. All 27 phases,
variants and positions match. All 26 initialized pages, countdowns and
pending bits match. Linkage in the enemy pool increases from 538 to 676
of 678 observations. The earlier Reploid slot conflict is gone.
The emitter's delay at +$11 agrees at all 28 active observations and
at the one active observation in Neons. The small and large records
retain different fractions throughout.

With READY included the same unassisted runs agree on every available
actor field in Neons and Slope Jumps. Unmeasured fields, two shield
visits, a charge particle position and additional Burner selectors
remain open. The transfer checks cover slot lifetime, page requests
and queue use. They do not certify rendered stage pixels.
