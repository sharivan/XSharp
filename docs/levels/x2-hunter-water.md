# X2/03 X-Hunter water and camera ownership

The [water contact rules](water-contacts.md) cover the approach drain and
Bubble Crab. A separate event changes the same waterline before an X-Hunter
fight. `X2HunterWaterControl` in `XSharp.Tests` is a reference model. The
gameplay host still lacks the roaming encounter that releases the room.

This note follows the X2 USA image with SHA-1
`637079014421563283CDED6AEAA0604597B2E33C` and the matching stage 03
package. The addresses and exit tables below come from static inspection.
The isolated controller tests do not demonstrate a playable fight or
frame-accurate rendering.

## Admission and memory layout

[Event 126](../parity/native-code/x2/x2-pool-f653-36.md) at `$29:E1B0`
is a zero-based row in `events/native.json`. It has type 1, ID `$36`,
parameter 0, flags 4 and position (3232, 704). The camera event stream
admits a placement before its slot runs. A camera warp supplies no
Hunter assignment or destruction signal.

| Address or slot | Meaning |
| --- | --- |
| `$1818..$1D17`, stride `$20` | Small records. Activity is at `+00`, phase at `+01`, integer X/Y at `+05/+08`, ID/parameter at `+0A/+0B` and optional bank-`$7E` event link at `+0C`. |
| `$1F5B` | Sea Canthller clears this at `$07:D79A`. Destruction at `$07:D833` sets it to one at `$07:D840` unless operation `+02` is `$0A`. Cursor `$DB` alone also occurs during the final waypoint. |
| `$1FD6..$1FD8` | [Assignments](../parity/native-code/x2/x2-hunter-rotation.md) in Agile, Serges, Violen order. `$04:BE69` selects the first low nibble equal to `$1FAD`. `$29:D332` rejects bit 7 of that slot even if a later match is clear. |
| `$09E0`, `$0A7D` | Unsigned player Y must be below 688. Shoryuken sets mask `$10` at `$08:B451` and clears it at `$08:B4FB`. |
| `$1F40..$1F41` | Shared little-endian waterline. Zero delegates to the display controller's retained reference. |
| `$1E6E/$1E70`, `$1E78/$1E7E` | Requested scroll limits for the camera top left. Each pair stores minimum then maximum. Effective X and Y pairs are `$1E66/$1E68` and `$1E6A/$1E6C`. |
| `$0D18..$10D7`, stride `$40` | Large records. The type 3 selector also has ID `$36` and owns the subsequent encounter. |

## What an admitted small record does

```text
# $29:D30E dispatches by phase. Each return ends this handler visit.
phase 0
    # $00:D813 uses 16-bit differences from the camera's top left.
    if u16(x - left + 64) >= 384 or u16(y - top + 64) >= 352
        return rearm_and_retire()       # $00:DB4B clears the optional event link
    if byte[$1F5B] == 0
        return
    slot = first_matching_hunter()
    if slot is missing or bit7(slot)
        return rearm_and_retire()
    if u16(playerY) >= 688 or (byte[$0A7D] & $10) != 0
        return
    phase = 2
    request_player_hold()               # $08:DC64, followed by $2A:A800 with A=$0B
    request_scroll_limits(3072, 3072, 512, 512)
    word[$1F40] = 688                   # $29:D36C, no increment on this visit
    return
phase 2
    word[$1F40] = u16(word[$1F40] + 1)  # $29:D372, no new range or player test
    if word[$1F40] < 736 or word[$1E70] != word[$1E68] or word[$1E7E] != word[$1E6C]
        return
    phase = 4
    restore_then_request_player_action()  # $08:DC9C followed by $08:DD20
    byte[$1F41] = $10                     # $29:D3AA preserves the low byte
    return
phase 4
    if byte[$09DB] != 8
        return
    reset_player_request()                # $08:DD02
    try_allocate_large_actor($36, 0)      # $00:DAE5, one attempt
    return retire_without_rearming()      # $00:DB5C on success or failure
```

Only the maxima delay phase 2. At increments 48, 49 and 67, a first
successful comparison leaves `$10E0`, `$10E1` and `$10F3` respectively.
The small record never restores the scroll limits or clears the waterline.
Retry calls `$00:DA55` from `$00:99D6`. Its `$0ACF` word clears cover
`$09D8..$1F75`, including the line and signal. The assignments survive.

## Where the room actually opens

The [large selector](../parity/native-code/x2/x2-fortress-boss.md) at
`$04:B793` runs Agile in place or waits for child `$56` or `$5A`.
All three entry paths call `$04:BE0B` from `$04:B84A`, `$29:9B32` or
`$29:A2F0`. They request the same fixed room again. For a delegated
fight, `$04:BC15` polls the child's activity and enters phase 4, step
`$0A` after the child retires.

The large record's phase 4 dispatch at `$04:BA7E` uses `$04:BA96`.
Step `$0A` at `$04:BB60` counts down and requests the final message.
Step `$0C` at `$04:BB86` waits for bit 7 of `$1F3F` to clear, restores
the resource selector from `+37` to `$1F18` and calls `$00:AD18`.
Step `$0E` at `$04:BB99` waits for `$0040` to clear. Only then do
`$04:BBC9..$04:BBDB` publish the exit request.

The startup routine sets DBR to `$06` (`$00:8038..$00:803B`). Stage 03 indexes each
table at byte offset `$0C`. Values are camera top-left coordinates.

| Table | Stage 03 row | First word | Second word |
| --- | --- | ---: | ---: |
| `$06:CF71` entry | `$06:CF7D` | X 3072 | Y 512 |
| `$06:CF99` exit X | `$06:CFA5` | Minimum 3072 | Maximum 3328 |
| `$06:CFBD` exit Y | `$06:CFC9` | Minimum 512 | Maximum 1280 |

The ordinary lock at (3152, 800) requests only the two minima.
Restoring a saved box at water convergence or at demo completion would
skip the fight and substitute unrelated limits for the exit table.

## Integration and verification still needed

- Use one camera owner. The optional `XSharp.Gameplay.X2.CameraBoundsController`
  exposes `RequestedBounds` and `EffectiveBounds`. `TrySetSceneBounds`
  takes a world box, so add the viewport width and height to the maximum
  scroll coordinates. An X2/03 partial import must initialize both pairs
  from a complete valid scene before dispatch. `ApplyBizHawkStart` currently
  restores the native camera policy for X3 only.
- Preserve the [camera update order](../physics-camera-bound-transitions.md).
  On an ordinary update `$00:CF26` calls `$00:DDDC`, then `$00:DDFD`
  calls `$00:E166` before `$00:CF39` enters `$00:D008`. The small slots
  run in ascending address order. `NotifyCameraUpdated` currently calls
  `AdvanceX2WaterGate` before the camera observers. A future `$36` must
  see the advanced limits. Check both relative slot orders of `$20` and
  `$36` before choosing which line reaches the submitted scroll.
- For a supported X2/03 import, read all three bytes from
  `Demo.ImportedStart.LowRam.Span.Slice(0x1FD6, 3)`. `CampaignContext.ZeroParts`
  retains only the three defeat bits. The defeated Maverick set cannot
  determine the current assignments. Seed `$1F5B` once on an initialized
  import and let the live Sea Canthller operation update it. A new visit
  after demo stop needs its own valid assignment. An in-progress snapshot
  needs the phase, waterline, room owner and pending handoff. Reject an
  unsupported hold state instead of starting another encounter.
- Publish a live `$1F40` through `DynamicWaterSource` to replace the
  approach value until another writer takes over. Player gravity at
  `$08:C00B` retains its previous value at equality. Contact is dry at
  equality and `$08:C029` compares both positions to the same line.
  The [display slot](../parity/native-code/x2/x2-pool-f653-20.md) reads
  the shared word at `$02:E413`. Its `+14` is a separate retained value.
- Exercise the real route by admitting display record 121 at (3104, 1392)
  with camera (2976, 1280), then visiting record 126 with camera
  (3072, 610) and player (3182, 687). No display marker is in view at
  the second camera position. A partial import there needs evidence of a
  live `$20`. On a scroll submission that reads 688, VOFS is -78.
  Check the subsequent display transfer separately from immediate contact.
  Cover a full large pool, both child exits, retry, save/restore and demo
  stop before enabling this path in gameplay.
