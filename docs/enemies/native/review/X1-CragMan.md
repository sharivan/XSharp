# X1 Crag Man controller review

Reviewed the supplied X1 revision 449A00631208FBCC8D58209E66D0D488674B7FB1 against the existing crag-man-terrain-landing-source.json receipt.

* $83:D8E6 compares the absolute difference between two integer X words with 80. A gap of 79.25 pixels can still lie outside the trigger.
* $83:D9AF, DA0D and DA2E call $84:AC9B throughout reload, reception and throw. The player at the same integer X faces the actor right. $83:DA68..DA7F writes the projectile's integer X and Y with offsets of 22 horizontally and -8 vertically.
* $83:DB67..DB9B checks floor contact separately from the attack state. Losing support clears velocity and enables acceleration on the following update. Reacquiring support ends that fall without replaying the first rebound.

X1CragManReviewTests covers both sides of the threshold, facing across catch and release, the launch position and an unsupported settled body above a flat floor. The existing arrival suite covers the initial rebound, random gate and breakup.

## A07. Landing, reload and catch

The [CPU probe](../../../../tools/parity/test_x1_crag_handoff.py) starts
the body at (100, 100), X at (150, 100), and the floor at 192. The RNG
seed is `$0109`. The small effect bank is full. The original routines run
in an isolated X1 USA room with the player held outside the rock path.

| Visit | Controller observation |
| ---: | --- |
| 26 | The first contact starts the rebound and selector six at `$A984` with 34 ticks. |
| 35 | The second contact restores support. The same cell retains 25 ticks. |
| 76, 77 | `$A993` has one tick left, then the body starts selector five at `$A967`. |
| 122, 123 | `$A97C` expires. Only now does selector sixteen at `$A9DE` arm the 30-visit reload. |
| 152, 153 | The timer drops to one. The next visit draws `$030C` even if no projectile slot is free. |

`$83:A7DA` signals the catch without selecting a new image. A projectile
visited before the body leaves `$A99E` and four ticks at the end of this
pass. The throw occurs **61** parent visits later. Reversing the order in
the control leaves `$A99B` and one tick. The throw then needs **62**
visits. The previous implementation started selector eight at the catch.
It released after 36 or 37 visits in the same two orders.

[CragManArrivalTests](../../../../XSharp.Tests/CragManArrivalTests.cs)
checks both orders, the script boundaries, RNG cost, saturation and release.
[X1CragManReviewTests](../../../../XSharp.Tests/X1CragManReviewTests.cs)
also moves X during the held animation and verifies the integer launch point.

The host still supplies collision geometry, movement limits and player
availability. The support test moves the actor above a static floor. The
test does not cover a moving platform or compare all terrain cells. A full
managed object budget and a full native projectile bank test the same
failed gate through different allocation limits. Landing effects, the
complete projectile pool and a live scene comparison remain open.
