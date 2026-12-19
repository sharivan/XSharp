# X1 Gulpfer patrol turns

The X1 USA body retained by [the controller packet](../gulpfer-controller-source.json)
makes two facing decisions in swallowed mode. At 82:A799, subtraction carry
orders the unsigned integer X words before checking the outward 128-pixel
distance. Narrowing their difference to a signed word could reverse that order
across coordinate wrap. After movement and terrain resolution, 82:A5EA..A5F9
flips facing once for either side contact or bit 15 of integer X. The stored
speed still describes the movement just completed.

The old controller checked only side contact. A second defect prevented this
branch from seeing negative coordinates. Converting the wrapped 24-bit value
as a positive subpixel count saturated the host position at 32767.99609375
instead of -0.5. Aligning the native 16.8 bits with the 16.16 host sign bit
keeps terrain motion signed while leaving the anchor comparisons unsigned.
Captured player placement also sign-extends the copied integer words and
preserves the player's own fractional bytes.

X1GulpferReviewTests covers the half-pixel crossing at X = 0 and the following wrapped anchor comparison, plus both
ordinary 128-pixel turns. The setup reaches swallowing through mouth contact
and the script 1 marker. This is static source and controller coverage only.
The boundary setup does not establish a reachable stage placement, player
task order, or whole-scene parity.
