# X3 charge start in a live sweep

The [patrol pass](p02-x3-crab-patrol.md) left six CPU lower bounds.
Four crossed from charge level two to four. The existing tap clock
measures $04:ABEB and the scan at $04:B691. The stage clock now
confirms the new effect at the first free slot before using that
result. A full pool or an unconfirmed allocation stays outside this
estimate. The first free slot costs 4,538 clocks including dispatch.
There is no second command countdown.

At $01:84C1 the new effect reads the selection retained at +$1F.
The same weapon avoids a 64-clock branch. At 683 and 2492 the slot
held another weapon. At 3665 and 4232 it held the current one.
The first one-tick cell expires immediately, costing 806 clocks
instead of 232. CPU checks vary three slots and three old weapons.
At 998 a fresh Up edge costs 154 clocks on top of full charge. At
3277 held fire restarts from level zero after release of the lock.

All six visits failed the exact comparison before this change.
Only those six CPU totals changed. All 3,440 priced visits agree
with the CPU, device and record counts. Of 5,481 ordinary visits,
2,041 still have no estimate. The 21 holds are unchanged.
