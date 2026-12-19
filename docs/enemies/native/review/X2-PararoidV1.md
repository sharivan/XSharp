# X2 Pararoid V-1 charge boundary

The supplied X2 image matched the SHA-1 and five source spans in
[`pararoid-v1-source.json`](../pararoid-v1-source.json). In the turn at
$01:BC62 and the anchor comparisons in phases 2 and 6, the branch tests the
sign of a 16-bit difference. The vertical offset at $01:BC88 adds six plus
the unsigned no-borrow carry. These flags can disagree when a coordinate
crosses zero. Using the sign test for both moved the charge window by one
pixel there.

`X2PararoidV1ReviewTests` checks both sides of the exclusive 24-pixel gate
with body X or Y just below and above zero. Before the correction, the first
turn at X = -0.5 with player Y = 132 and the descending arc at Y = -0.25
with player Y = 29 would both start a charge one pixel outside the window.
The turn test also checks the following flight or charge movement.

This is source-derived coverage. External carry during phases 0 and 4 without
a turn still depends on the caller. No native encounter trace, damage, drop
or scheduling validation is included.
