# X2 Magna Quartz

The stage 06 event at index 80 created no controller in the first package
regression. The purple foreground crystal alone could remain on screen
without a fight. The new type 3, ID `53` handler owns the vulnerable core.
Its linked actors, projectiles and echoes have distinct lifetimes.

## Admission and exit

[The parent review](../../../parity/native-code/x2/x2-actor-53.md) gives
three separate tests. The graphics queue must clear, player X must be at
most `0B30` and a later visit must observe camera X exactly `0B00`. The
room request preserves the vertical interval. Aborting restores the
previous horizontal request if it is still owned by the fight. On victory
only the upper horizontal bound is restored. The lower bound stays at
the room entrance. The [optional skip](../../../development/optional-native-glitches.md)
remains outside the normal encounter.

The core starts at 20 HP. The 19 columns selected by `$06:D870` use the
48 by 80 receiver and row `18`. Others need the 20 by 24 inset four pixels
above the origin and use row `08`. The shorter and longer hit counters
start at 29 and 59. Row `05` applies while the counter runs. Falling
strictly below 10 HP installs the cracked foreground once. A lethal hit
starts a separate sequence. Signal 1 stops the satellites, then 120
blinking visits precede the terrain clear, signal 2, the pickup request
and release. A full effect bank cannot prevent the exit.

## Moving actors

The opening and the last pre-decrement count of the 1280-call timer make
independent [satellite](../../../parity/native-code/x2/x2-actor-4c.md)
requests. Running out of enemy slots loses a request. The initial sweep
integrates the prior vector before changing orientation. Later targets
consume two random samples and use a normalized approach. Each firing
attempt leads to a 48-call hold, including attempts against a full pool.

The [projectile](../../../parity/native-code/x2/x2-pool-fa37-24.md) keeps
the firing direction. It waits 20 visits, sets its vector on visit 21
and moves on visit 22. It requests an [echo](../../../parity/native-code/x2/x2-pool-f653-3a.md)
before moving. A vertical collision takes precedence on a corner. The
fourth contact retires the shot after that final echo. The moving body
emits its own echoes after integration on alternate counts.

The stage set 04 row at `$2A:B9F7` provides key `70`, destination `1B00`
and palette selector `011A`. The build checks the combined resource
containing 66 tiles, two palette rows and 25 poses from group `63`. The
secondary palette is for the small chips. The original files are unchanged.

`X2CrystalRoomTests` and `X2MagnaQuartzTests` check package admission,
both color rows, camera gates, two allocation limits, movement, charging,
reflections, damage, threshold, defeat, abort and release. These tests
exercise individual actor visits. Continuous Windows timing, Cx4 rounding
on all paths, concurrent weapon ordering and effect slot reuse remain to
be compared. A full effect pool skips the echo. The engine does not model
an out-of-pool memory write.
