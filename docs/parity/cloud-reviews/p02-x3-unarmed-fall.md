# X3 fall poses and the firing timer

After the [rotor contact checks](p02-x3-rotor-contact.md) the next
controls cover the strip with images 25, 26 and 27. Its appearance
alone does not determine whether the arm timer at +$50 still ticks.
The movement dispatch uses the saved timer, charging 60 clocks while
it is live. The last cell loops to itself on the same visit that
consumes its final tick. At $3F:CF2A this costs 914 clocks including
the loop, versus 232 for an ordinary tick.

The isolated checks vary the timer, steering in each direction or
neither and the last tick versus a continuing one. The row checks
cover the player and armor at the top and bottom clipping edges,
including mirrored sprites. Pose 27 uses three upload packets.

The six new anchors previously lacked estimates. The 154 new visits
match the CPU, device and record count, including 4118–4128 and
5386–5397. The entry from dash recovery has separate shield work at
4117 and 5385 and remains open. The 3,716 earlier matches and 21
holds are unchanged. Of 5,481 ordinary visits 3,870 now match all
three measures and 1,611 remain unpriced.
