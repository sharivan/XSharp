# X2 Morph Moth, the S-38 landing and the two arm pairs

B164 and B165 concern the first assembly and its layers. The two
rooms use the same chassis. The opening from a tube and the
underground entry activate it on different visits.

## What the player sees at the floor

$01:C374 creates a parked $14/00 on admission. Its seven lasting
parts and two covers already have their own slots when the tube
starts to crack. The parent $12 still presents the parasite. On
landing $01:C903 writes 60 to +$2C. $01:C347 reads the byte **after**
the current visit and omits the parasite on odd logic ticks while
that byte is nonzero. The zeroing visit releases X and presents one
last full-sized pose. The next visit copies the integer anchor of
the chassis, retaining the parent's fractions, and selects the smaller
attachment pose. The visible tip belongs to the parasite.

The [CPU checks](../../../tools/parity/test_x2_pararoid_presentation.py)
execute the actor scheduler and consume the lists at $00:D291 on a
separate copy. In the aligned event 62 control, landing is at (3017,
443). The first omitted request comes on the next tick. The integer
position changes to (3022, 444) as the selector changes from 0 to 6.
The small pose therefore moves behind the center on that same visit.
These coordinates describe the probe and play no role in the draw
rule.

## Which arm is in front

The allocation order at $04:83CE..84AD separates the pair of arms.
Queue 4 consumes the following components from front to back. The
engine draws them in reverse so the first original object wins an
overlap.

| Order in queue 4 | Component | Position read |
| ---: | --- | --- |
| 1 | $15/00 upper guard | Previous |
| 2 | $15/02 near side | Previous |
| 3 | $15/06 near arm | Two visits earlier |
| 4 | $14/04 center | Current |
| 5 | $15/04 far side | Previous |
| 6 | $15/08 far arm | Two visits earlier |
| 7 | $15/0A feet | Current |

Turning mirrors the art. The main parts keep the order above and
read the new direction together. The earlier parent has already run
and follows one visit later. On room-two emergence $00:D859 admits
the center and feet first, the one-visit followers and parasite next,
then both arms. A valid order in the draw list alone cannot establish
that a clipped tile contributed a visible pixel.

## Covers and controls

Two independent group animations occupy queue 2 before the player.
Counting the first attachment as age zero, $14/06 changes poses
at ages 5 and 11, with its last request at 19. $15/0C changes at
7 and 15, with its last request at 25. The first uses existing center
poses 6..8. The other uses three existing 8 × 8 regions. All 192
pixels match group $14 poses $32..34 at original palette precision.
Neither cover has a contact box.

[Managed placement and draw controls](../../../XSharp.Tests/X2PararoidPresentationTests.cs)
check the live list, both facings, the floor clock, the transition
through the smaller pose and the separate vertical anchors. The
[existing tube and release controls](../../../XSharp.Tests/X2PararoidS38SmokeTests.cs)
guard the surrounding map edits and the later breakup. No gameplay
condition reads a recording, visit number or reported screen location.

The command checks do not establish a full arm-to-background pixel
comparison or movie parity. A recycled $15/0C can inherit a nonzero
+$37 in an original slot and omit odd submissions. The fresh slot
controls leave that synthetic reuse case unverified in the engine.
