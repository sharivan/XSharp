# X3 Crablaster discharge during patrol

X3 USA, event 11 (hex), source packet `x3/11-crablaster`. The existing
[Tornado Fang encounter](../../../parity/x3-tornado-fang/README.md#crablaster-contact)
ends at the first post-discharge rest for the surviving body. The subsequent
turn is covered here by static source review and a synthetic regression.

The body keeps its discharge stage across strides and turns ($07:B786..B7CA).
After the first ring allocation, $07:B839..B888 enters patrol with stage 2.
The next turn arms one tick, then stage 3 lasts 144 active updates and stage
4 lasts 29 before patrol resumes. Only stage 1 requests a new ring. The
previous controller reset the stage during patrol and requested another
ring on each turn. A destroyed discharge separately clears the stage at
$04:F1F0 after its release countdown.

The attached projectile reads the parent's stage at $04:F143. On clock
phase 3, $04:F184 chooses selector 0F during stage 3 and 0E otherwise.
The supplied assembly 20 animation metadata gives 31/32 and 31/30,
respectively, with two ticks per image.

`CrablasterKeepsOneDischargeThroughPatrolTurns` checks the first turn
at an unsupported edge and after six strides, on floor and ceiling. It
checks timer boundaries, the same attached receiver, tracking, velocity,
script changes and the return to rest. The old controller would load 29
instead of 144 on the first update after the turn. No new capture,
projectile-pool exhaustion or whole-scene parity is asserted.

## Leaving the viewport during a drill response

$07:B6F2 handles drill stun separately from $07:B714. When ordinary
dispatch resumes, $02:D636 adds 32 to each integer position relative
to the previous scroll and compares unsigned against 320 and 288.
$07:B71B branches on +0E to $07:B753 outside that region. Routine
04/02 stops contact immediately and releases the slot next update.
The engine scales the range to the viewport while keeping the 32-pixel
margin. Disabling KillOnOffscreen bypasses this check.

In Catfish the stun ends at 770. At 771 the body at Y 2720 is exactly
256 pixels below the previous scroll 2464. $0D58 clears at 772.
The ordinary drill occupies $10D8 through 772 and clears at 773.
