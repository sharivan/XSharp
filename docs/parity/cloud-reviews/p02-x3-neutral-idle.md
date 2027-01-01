# X3 neutral idle visits

After [the shield defeat](p02-x3-shield-defeat.md), input 1582 was still
unpriced. The player remains on the same ground while the shield, two
projectiles and the other actors continue their own work. The task spends
230,638 CPU clocks and 8,868 device clocks for 20 records, leaving 31,398
clocks before the interrupt.

The sweep shares the continuing branch of the $04:82C7 idle clock.
It reads walk recovery before the decrement. A nonzero counter adds 38
to 994 clocks, even on its last update. The player skips the horizontal
integrator and keeps the ground and direct terrain checks. The selector
requires stable position and facing, neutral images and no carried shield.

Of the three blink returns to image zero, only the wrap to the first
cell follows the relative word. Images zero and one produce three upload
packets each. Image two spends 944 clocks testing an empty list and
schedules no DMA. The directory test checks all three producers and the
row test checks clipping on both armor sheets and the player sheet.

All 521 new projections match CPU, device and record counts. The 939
earlier estimates and all 21 holds stayed unchanged. Of 5,481 reviewed
visits, 1,460 now match device time and record counts and 1,458 match
CPU time. Two earlier lower bounds and 4,021 unpriced visits remain open.
The full unassisted evidence check, four CPU checks and 49 neighbouring
tests passed along with the directory and clipping checks.
