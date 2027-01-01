# X3 detached ice and receiver order

After [the late launches](p02-x3-launch-boxes.md), the closest unpriced
visit was 3175. Both receivers test the old ice position before $01:BAC8
moves it. A charged parent still reserves the late weapon pass while it
waits on the fragments. At $01:BC0F dry expiry writes 180 to the parent's
+$30 before looking for a slot. This disables that receiver candidate
even when all eight remaining slots are occupied. Cancellation at 4138
leaves the earlier zero in place.

The first trial overcounted 6,726 clocks at 3175 by testing the unlocked
parent and the moved child. Keep the lock from the previous weapon pass
and use the child's incoming position while the parent defers the pass.
The parent takes 220 clocks. The child takes 826 outside movement, ground
and window services, or 858 when vertical speed reaches the negative
limit. Its static image does not tick. During the unarmed rise the player
uses images 23 through 25 without decrementing a firing timer.

Six previously unpriced cases now agree with the independent CPU. At
3175 the cost is 237,836 CPU clocks, 6,244 device clocks and 14 records,
leaving 31,398 clocks. At 3169 those measures are 233,334, 7,680 and
15. Ten additions agree on all three measures, with the earlier 2,818
projections and 21 holds unchanged. Of 5,481 visits, 2,823 match CPU
time, five are lower bounds and 2,653 remain unpriced. The direct
tests vary free slots and vertical speed. The component checks cover
each vertical origin and mirror combination for the new images.
