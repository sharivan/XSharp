# B51 follow-up · Jelly Seeker and Strike Chain

The reported target is the jellyfish in Bubble Crab's stage. The earlier
[wall and ceiling controls](../x2-strike-chain/README.md#mounted-guns-and-launch-requests-b51-b65)
exercise different actors. Stage 03 has ten type-three $32 placements.
The small $23 object is the linked companion, not another damage target.

## Contact order

At $2A:C52B the body selects receiver three and starts with four HP.
Its live visit runs the action at $2A:C581, then player contact and
$08:D79A at $2A:C588. That weapon check precedes both the decision to draw
the body on this visit and the late hook pass. A swimming body can therefore
take damage on adjacent visits even while the body and companion alternate
their draw requests.

The ordinary hook reads $06:F4D4 for five damage. The charged hook reads
$06:F4DD for one. A surviving numeric hit selects routine eight. The
charged hook pays 16 energy units, restores its saved phase and can hit
again on the next visit. Lethal routine six requests the charged drop.
An ordinary hit pays 128 and continues through a defeated target. With
six starting HP in the controlled receiver, one point survives and the
ordinary hook requests retirement.

The managed receiver used the hook's generic 2 and 4. The first ordinary
contact left two HP. A charged hook killed the body on the first contact
and skipped three debits. Both outcomes reproduced with original slot
limits enabled and disabled. The correction selects the two native X2
columns on Jelly Seeker. The [subsequent weapon review](x2-weapon-recontact.md)
extends that native receiver row to the other X2 columns. Custom attacks,
other games and nonpositive incoming damage retain their prior policy.

## Controlled approaches

The player starts eight pixels below each marker at a horizontal separation
of 56 pixels. The camera and initial RNG are controlled. Age zero is the
first actor scan after the falling request, after four admission and swim
visits. The table gives the incoming tip X relative to the marker.
The owner is held at the launch height. These are individual approaches,
not continuous traversal of the stage.

| Markers | X's side | Hook | Ages | Relative tip X | Remaining HP |
| --- | --- | --- | --- | --- | --- |
| 49, 62, 73, 87, 94 | Right | Ordinary | 6 | 19 | 0 |
| 49, 62, 73, 87, 94 | Right | Charged | 12–15 | 31, 25, 19, 13 | 3, 2, 1, 0 |
| 52, 65, 75, 93, 98 | Left | Ordinary | 6 | −19 | 0 |
| 52, 65, 75, 93, 98 | Left | Charged | 11–14 | −31, −31, −25, −19 | 3, 2, 1, 0 |

On the second side, the first charged overlap occurs during startup.
The tip stays at the same integer X for the following contact. Counting
only changes of the hook coordinates would miss one point of damage.
The charged debit across four contacts is 64, separate from the launch
cost.

## Checks and limits

`tools/parity/test_x2_jelly_weapons.py` uses the approved USA image and
covers placements 49 and 52, the native firing gate, repeated contacts,
the receiver and weapon vetoes, lethal and surviving variants.
`X2StrikeChainReceiverTests.cs` uses the packaged stage, the actual enemy
controller and hook, and the weapon hit callback. Its controlled input
omits general player motion and the rest of the scene. The additional
edge cases separate a missed visit, invulnerability and reflection.
These checks do not establish the companion draw order, the death
effects, exact replay of the user's input, or complete-stage parity.
