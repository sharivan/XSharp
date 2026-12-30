# Wire Sponge – the two discharge contacts (B90)

The [weather controller and the trail](x2-rightod-lightning.md) establish
which object is selected and when it is submitted. They do not decide
which actor takes the hit. The coordinator checked the X2 USA routines
with both gates, the loaded object set and the normal actor preparation.

## Contact gates

At $02:C938 the owner visits the two contact paths after movement. The
head uses the previous submission bit and the current position. The
discharge starts at visit 184 of the ordered control. The submission
bit is clear on 184 and 185, set at the end of 186 and still set at
the end of the impact marker on 214. The player can first be hurt on
187. Both contact paths stop on 215. None of the seven type-zero
segments called the hurt or enemy search routines on the sampled
visits. The projected image carries the source position and defers the
hurt pose to X's next visit. It does not run an automatic touch pass.

$06:CD6A has center (+1,+5) and half extents (9,18). The standing
player descriptor $A153 has center (0,−1) and half extents (6,14).
$08:D752 accepts integer offsets from −14 to +16 horizontally and −26
to +38 vertically, including the boundaries. The request is four HP.
The X2 body rule at $08:DA15 reduces that to three. Player invincibility,
no clipping and the active charged Speed Burner gate suppress the player
hit independently of the receiver scan. Immersion clears this protection
even during the remaining dash. The existing enemy path and the logical
strike use the same player check.

$02:CA70 can still run after the player was hurt. $08:D7D5 walks the
enemy bank in increasing address order. A missing descriptor or nonzero
+$30 in the prospective receiver permits the next slot. Zero HP or a
hidden receiver alone does not. The first intersecting descriptor ends
that search even if the actor is a different type. Another type blocks
only this visit. A sender with nonzero +$30 suppresses the enemy scan
alone. For the $CA1A receiver the inclusive limits are −17 to +19 and
−22 to +34. The receiver can differ from the slot originally marked.

## Forced response and reset

In the ordered hit control at visit 204 the sender sets the receiver to
routine six and increments its own +$34. The next receiver visit calls
$02:C1AB, sends one explosion request via $08:E0F0, withdraws the body
and selects routine four. Its allocation is released on the subsequent
receiver visit. This path does not invoke ordinary weapon damage or an item
roll. +$34 prevents a second receiver hit without protecting X. +$34 and
+$36 remain set through the end of the pulse, including the return to the
idle branch. $02:C8C1 and $02:C8C3 clear both on visit 232 when the
120-visit wait restarts.

## Verification boundary

`X2RightodStrikeContactTests` covers both sets of edges and neighbors,
the previous submission, simultaneous hits, receiver order and reuse,
the final marker, the timer reset and the slot lifecycle with no image
sheet. The script `test_movie_scene_rightod_x2.py` checks the receiver
routine and both latches, independently of the visible animation. Old
traces without these fields keep their earlier scope.

These checks use translated controls. They do not verify every possible
player or enemy descriptor, a complete route, the rendered storm or device
output. The public host flag projects the existing Speed Burner check.
The tests use a silent player probe and no physical audio output.
