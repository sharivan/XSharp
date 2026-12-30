# B95 · The lower receiver enters the first Pararoid command on +26

**The lower attachment is a separate actor.** It exists eight
updates before the camera admits it. Once admitted, its record
reaches the command on all 400 remaining updates
through +425. XSharp's component adapter at `999a448e` rejects
that subtype.

## Observation boundary

The [Slope Jumps movie](p01-moth-slope.md) stops at input 568.
The [B94 synthetic continuation](b94-moth-approach.md) starts at
the computed state after verifying every sample. Plus signs here
refer to that same continuation, with the same two pad controls
at entry and the same jump checks. There is no later movie
observation or pixel comparison.

## Actor and scroll

The slot at `$0F18` is free on +17. On +18 the opening allocates
[ID `$15`, subtype `$0A`](../native-code/x2/x2-actor-15.md)
and stores its address at `$7F:CDAD`. Its parent at +`$33`
is the chassis `$0D58`. The center `$0E58` and the lower receiver
both occupy (3022, 444). Their distinct contact descriptors are
`$06:C3C5` and `$06:C41B`. The lower slot keeps +`$11=$29`,
priority +`$12=4`, frame +`$17=$8F` and +`$27..28=$7F,$00`
through +425. The center's +`$28` changes from 5 to 3 at +404.

The tail at `$04:8FA5` reaches `$04:914E`. An odd `$09CC`
can bypass the test when +`$37` is nonzero. Here it stays zero.
At `$00:D859` the CPU uses 16-bit A for the two unsigned tests.
It admits `(X - scrollX + 32) & $FFFF < 320` and
`(Y - scrollY + 16) & $FFFF < 256`. Both must pass. Local
screen intervals are [−32, 288) and [−16, 240).

* On +25, scroll X **entering** the update is 2734. The lower
  origin is 288 pixels to the right. This sets +`$0E` to zero.
  Using the end scroll of 2736 would advance the request by one.
* On +26, the differences are (286, 188). +`$0E` becomes
  `$81`. The seventh word in the priority-four list is
  `$07CC=$0F18`. The parasite at `$0D18` first enters on +66.
* [Isolated controls](../../../tools/parity/test_x2_moth_packet.py)
  use both room fixtures. The second allocation at (4032, 2032)
  against (3840, 1792) is exactly on the rejected Y edge.
  Each test moves one axis across each edge, keeping the actor
  fixed. Separate forks check the odd/even bypass and capacity.
  `$EB=32` already fills the priority list. +`$0E=$81` then
  coexists with no new queue word.

## CPU submissions and component counts

The [command builder](../native-code/x2/x2-service-00d25a.md)
consumes the six list lengths before clearing them. The observer
saves the entries at `$00:D291` and checks the X registers at
`$00:D42A` for all 5,992 submissions. Three
priority lists precede the fixed actors and player, then three
follow. The chassis itself has no command slot in this run.

Each row gives entering and ending camera X, all CPU submissions,
all attempted components, the one-based command ordinal for
`$0F18` and `$0D18`, then successful cursor increments for
`$0D18`. A dash means absent. The change on +404 moves the
parasite after the lower part.

| Step | Before | After | Slots | Attempts | Lower | Parasite | Parasite commits |
|---:|---:|---:|---:|---:|---:|---:|---:|
| +17 | 2719 | 2720 | 4 | 18 | — | — | — |
| +18 | 2720 | 2722 | 4 | 18 | — | — | — |
| +25 | 2734 | 2736 | 4 | 20 | — | — | — |
| +26 | 2736 | 2738 | 13 | 64 | 13 | — | — |
| +65 | 2814 | 2816 | 13 | 64 | 13 | — | — |
| +66 | 2816 | 2816 | 14 | 65 | 14 | 1 | 1 |
| +284 | 2816 | 2816 | 14 | 81 | 14 | 1 | 16 |
| +343 | 2816 | 2816 | 17 | 84 | 17 | 1 | 16 |
| +402 | 2816 | 2816 | 13 | 64 | 13 | — | — |
| +403 | 2816 | 2816 | 14 | 80 | 14 | 1 | 16 |
| +404 | 2816 | 2816 | 14 | 66 | 13 | 14 | 2 |
| +425 | 2816 | 2816 | 24 | 76 | 23 | 24 | 2 |

The [program observer](../../../tools/parity/native_x2_moth_parts.py)
counts entries at [CX4 PC `$20`](../native-cx4-programs/program.md),
attempts at `$58`, attribute destinations at `$96` and cursor
advances at `$BA`. Across the whole interval the timing model
counts 29,977 attempts and 4,117,008 command
ticks. The separate per-entry check runs on the table rows only.

Starting at +26, every checked row commits **4, 4, 2, 12, 6, 2, 11**
entries for the seven slots from `$0D98` through `$0F18` in
`$40`-byte steps. The lower eleven are distinct from the center
twelve. These counts describe the command cursor. The next
vertical service has a 544-byte transfer for each step through
+424. The check stops before the next upload after +425.
The later [paired display control](b164-pararoid-display.md)
checks OAM contents, object layering and the tile fetch limit.
The first visible point of the lower actor appears at Y=190
on the picture following +601 of the primary continuation.

## Isolated packet controls

The aligned first-room fixture submits the two extra parts
and the seven chassis pieces. It starts at cursor 64 and ends
at 240 after 44 commits. Reducing only `$EB` from 7 to 6 leaves
the lower actor flag and stale word intact, yet removes all
eleven lower commits. Clearing only center HP after queueing
preserves all 44. Moving vertical scroll from 256 to 768 after
queueing keeps 44 attempts and commits none. With a 127-entry
prefix the program reaches capacity after one commit. The
observer rejects that truncated command.

## XSharp comparison

In `XSharp.Enemies.X2/Enemies/Functional` at `999a448e`,
`PararoidS38.UpdateController` first creates the chassis in
the opening's Handoff branch. `PararoidS38Junk.Advance` creates
the component owner there. The native slot already exists
on +18 and reaches a command before Handoff. This timing gap
is independent of the receiver's subtype.

`PararoidS38Components` creates subtypes 2 and 4, admits 6 and
8 for limbs and handles the center separately. The adapter
tag for the center is `$84`. The [compiled constructor check](../../../tools/parity/test_x2_moth_parts_managed.py)
passes 0 and 10 to `PararoidS38ComponentMotion`. Both raise
`ArgumentOutOfRangeException` for `subtype` before loading a
script. The creation order comes from source inspection. The
control exercises the constructor only. It makes no claim about
what the existing art depicts.

For moving poses, direction and the one- and two-update histories
in both deployments see the [receiver controls](../../../tools/parity/test_x2_pararoid_receivers.py).
Run `python tools/parity/native_x2_moth_parts.py` to check this
receipt. With the private USA image and reference directory use
`--private ROOT` to repeat playback and the CPU continuation.
Add `--write` only to regenerate the two public reports.
