# X2 · Sea Canthller projectile initialization

The turret and bubble each spend one projectile visit on initialization.
The launcher reserves the record earlier. A held display advances neither
the setup nor the motion. The next regular dispatch reaches the range
check and the first movement.

## Original sequence

The [linked comparison](https://github.com/sharivan/XSharp/blob/f56f5e3b/docs/parity/cloud-reviews/p04-sea-linked-managed.md)
found the first difference at display 509. All three turret shots had
already moved up by 511/256 pixel in the engine. At 705 the bubble had
already moved by (115, −27) subpixels. Omitting that early movement made
all 468 initialized positions agree in the controlled replay.

The [CPU tests](../../../tools/parity/test_x2_sea_projectile_setup.py)
enter through the projectile dispatcher at $00:D1AA. On the first
visit the saved pixel coordinates are current. The routine clears the
high submission bit, installs the animation and returns. The tests stop
the next visit at the terrain query. The bubble integrates before
that query. The turret spends one of 180 visits but still has its old
speed at the query. A failed range check ends either flight before
these steps. The horizontal range includes −64 and 319.

| Record | Setup return | Initial pose | Speed after setup |
|---|---|---:|---|
| $12 bubble | $01:D0C4 | 16 | Linked body's +$1A and +$1C |
| $13 turret | $03:DE08 | 29 | Previous contents of the projectile slot |

The launcher overwrites only the integer position. In compatibility
mode both actors now adopt the allocated slot's fractions before their
spawn callbacks. On release they store horizontal speed and upward
speed as signed words. Canceling a pending projectile preserves the old
words. The unrestricted pool has no recycled native bytes. Both modes
use the same first dispatch. An existing shot loaded without the new
setup flag continues in its current phase.

## Coverage

The [managed checks](../../../XSharp.Tests/X2SeaCanthllerAdmissionTests.cs)
exercise both shots and slot modes. The previous implementation moved
the four fresh cases early. Its two recycled cases still showed the
launcher's fractions. A separate control bypassing the early dispatch
also exposed the old speed loss. The three turret offsets, the first
moving visit, bubble drag, cancellation and slot release are covered.

This isolates the two projectile dispatchers. The 468 positions above
belong to the reference experiment. The full movie still needs a new
pass with the player, complete actor pool, searchlight, priority order
and all displayed layers.
