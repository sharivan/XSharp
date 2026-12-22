# X3 Hangerter body

Static review of the supplied USA revision B226F7EC59283B05C1E276E2F433893F45027CAC, packet `x3/4c-hangerter`.

- $05:C5C9 dispatches to $05:C5DC. The ordinary placement checks Chimera ownership ($1FD7 bit 0), then requests a suspended Ride Armor at the same X and Y + 32. The linked placement bypasses both actions. $03:BD51 supplies that variant and its reference.
- $02:E15C reads the sprite record at $06:E405. The body starts with 5 HP, contact damage 1 and animation set $46. $06:CC8C gives center (0,3) and radii (24,9).
- $05:C649 leaves the body anchored and has no attack or projectile allocation. Selector zero at $3F:E006 cycles through frames 0, 4, 1, 5, 2, 6, 3, 7 for two updates each via $04:B967 and $04:B94A. The implementation selects indexed frames from the supplied sheet.
- $05:C671 restores the linked form's original health only on a lethal hit while the link is live. Otherwise the following dispatch at $05:C69A requests cargo release, four debris pieces and an explosion. The body publishes the release before the engine break event and uses the shared explosion without a random item drop.

## Contact, visibility and retirement

The ordinary dispatch at `$05:C649` first calls `$02:D58A`. On the
256 by 224 viewport the integer anchor stays live for relative X in
[-64,320) and Y in [-64,288). The out-of-range branch immediately
rearms the placement through `$02:D917`. The linked form bypasses this
check because +0C refers to another actor. Disabling KillOnOffscreen
keeps the ordinary hanger alive as well.

The weapon pass at `$04:CB74` reads the previous submission flag at
+0E. Receiver 02 at `$06:E55D` supplies all 38 X3 weapon responses.
There is no call to the ordinary player damage pass in this dispatch.
The stats record still has contact byte 01. A surviving hanger calls
`$02:D636` to submit within the smaller 32-pixel margin, then advances
the script even when hidden. A lethal hit skips both operations unless
a live link restores health.

## Release and scene ownership

The ordinary placement owns one suspended Chimera at `ChimeraOrigin`.
Offscreen removal cancels the suspension. On defeat `$05:C69A` writes
04 to 0CCB before the explosion. Four direct calls to `$02:D9C0`
request selectors 01 through 04, poses 8 through 11 of the existing
sheet. There is no random orientation draw. Each successful fragment
consumes two draws on initialization. The explosion requests the next
small-effect slot. There is no item roll. The vehicle commits ownership
on its own dispatch at `$03:95FB`, preserving other modules.

The linked scene calls `$03:BD21` for actor 62, then `$03:BD51` for
the linked hanger. The latter copies the former's reference from +27.
A missing or inactive link on a lethal hit causes the original to queue
F6 and F1 with parameter 01 before selecting mode 04. XSharp exposes
`LinkedActor` and `ReleaseRequested`. Scene orchestration, including
those audio commands and contextual graphics loads, remains open.

## Verification

`X3HangerterReviewTests.cs` covers pose timing, half-open windows,
linked survival, receiver selection, previous submission, effect capacity
and release timing. The muted LevelSmoke `--chimera` probe approaches
the Blast Hornet placement, retreats past the retirement bound and
returns before releasing the vehicle. It runs with ordinary scheduling
and with original object slots. See [Chimera dispatch and remaining
vehicle work](../../../levels/native-spatial-triggers.md#x301-suspended-chimera).
No complete movie parity or rendered image comparison is claimed.
