# X1 Crag Man controller review

Reviewed the supplied X1 revision 449A00631208FBCC8D58209E66D0D488674B7FB1 against the existing crag-man-terrain-landing-source.json receipt.

* $83:D8E6 compares the absolute difference between two integer X words with 80. A gap of 79.25 pixels can still lie outside the trigger.
* $83:D9AF, DA0D and DA2E call $84:AC9B throughout reload, reception and throw. The player at the same integer X faces the actor right. $83:DA68..DA7F writes the projectile's integer X and Y with offsets of 22 horizontally and -8 vertically.
* $83:DB67..DB9B checks floor contact separately from the attack state. Losing support clears velocity and enables acceleration on the following update. Reacquiring support ends that fall without replaying the first rebound.

X1CragManReviewTests covers both sides of the threshold, facing across catch and release, the launch position and an unsupported settled body above a flat floor. The existing arrival suite covers the initial rebound, random gate and breakup.

The host still supplies collision geometry, movement limits and player availability. The support test moves the actor above a floor and does not reproduce a moving platform or the original terrain solver. Original auxiliary effects, the complete landing animation sequence and live frame comparisons remain open.
