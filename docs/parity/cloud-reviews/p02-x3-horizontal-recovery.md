# X3 horizontal dash recovery

The visits before the [first fall cell](p02-x3-lost-muzzle.md) enter
$04:8B7A with action $56. The first dispatch clears velocity, starts
an eight-count timer and installs $3F:D096. Expiry takes precedence
over a held direction. Either exit keeps the position and the current
cell, sets bit two at +$87 and skips the arm tick.

When neither exit applies, the motion call integrates vertical speed
once. The following tick can cross from $D096 to $D099 without a
change of image. This costs 806 clocks and resets the timer to six.
No loop occurs here. The 24 isolated inputs vary both directions,
no steering, four timer positions and a live or inactive arm timer.

The immediate exit at 4116 now matches 182,802 CPU clocks, 9,142
device clocks and 13 records. All eight visits at 5377–5384 match,
including the timed exit at 89,896 CPU clocks, 3,443 device clocks
and 4 records. The nine previously lacked estimates. The 4,323
previous matches and 21 holds are unchanged. Of 5,481 ordinary
visits 4,332 match all three measures and 1,149 remain open.
