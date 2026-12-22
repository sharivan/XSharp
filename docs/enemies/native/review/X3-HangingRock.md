# X3 Tunnel Rhino hanging rocks

## USA dispatch and geometry

Event $34 at $00:FC0B enters $3C:AA18. It is a terrain receiver,
separate from event $33 and from the carrier riding above a load.
The two placements in X3/07 are (1912,1864) and (3464,888).
The content factory maps their settings to Empty and Cavern backdrops.
It consumes the existing exported placements, with no per-map binary edit.

The receiver has priority $0C. $02:D636 sets the submission flag inside
the padded camera rectangle, then the priority vector leads to the return
at $02:D68E. The intact graphic and collision are in the foreground.
$06:C59E sets the weapon half extents to (23,18). $06:E38D sets HP 5
and receiver 08. In the 38-byte row at $06:E6FF, decimal columns
8, 12, 17, 21 and 30 are zero. Only column 18 ($12) deals one point.
All remaining entries have the reflection bit set. $3C:AA7C explicitly
checks $1F2F for $12. The charged Triad Thunder ground bolts ($0F) cannot
replace the field.

## Sequence

- $3C:AA92 tests the counter before decrement. The first update after
  contact starts at 64. At 58, $3C:AAB9 requests projectile $17 once,
  copying integer coordinates and retaining the projectile slot fractions.
  An allocation failure leaves the rest of the countdown intact.
- Every eight updates $3C:AB21 calls $02:DED5 at X offsets -16, 0 and
  16, with the current row offset. Every sixteen updates $3C:AAEE then
  replaces a row and advances the step. $06:C5A8 supplies Y offsets
  16, 0, -16, -32. The final explosion samples the adjacent zero.
- $02:C411 uses the stage pointer list at $05:E797. The first support
  uses patch 1 four times (map 0). The second uses 2, 2, 2, 3 (maps
  $2D, $2D, $2D, $2C). Each row spans three cells. The local layout
  patch API preserves unrelated uses of shared scenes and blocks.
- $05:CD70 initializes projectile $17 with gravity 64/256 and half extents
  (16,20). $05:CDBC integrates and submits before dispatch. $05:CDD3
  arms the impact on a nonzero $2B from $04:C0F7. On the following update
  it integrates once more before $05:CE22 writes patch 4 or 5 at
  (X-16,Y-32). The three rows are stored at $05:ED61 and $05:ED73.
  $05:CDE0 requests selectors 8 through 11 twice without random flips.

## Art and limits

The local USA assembly $84 uses graphics $AC and palette $014C on stage
07 set 0. A direct pixel probe of the existing enemies1.png matched
the 48 by 48 crop at (2,789) to frame 1 (1,823 foreground samples).
The projectile selects frame 0, for which only 1,737 of 1,858 foreground
samples matched this crop. The fallback uses the existing rock. Obtaining
an exact existing frame 0 remains open. No graphic was generated.

The same probe matched frames 9 through 12 including transparent pixels at
(59,805,11,8), (126,801,8,8), (77,805,4,6) and (140,797,16,16).
The first two require both axes flipped. This is a manual pixel comparison.
The automated scenario checks the selected poses and vertical flip state.

## Regression boundary

X3HangingRockTests checks all weapon columns, the one-time trigger,
projectile exhaustion and release timing. The muted LevelSmoke case
--rhino-rocks runs both placements with normal and charged Triad Thunder,
checks all 12 support and 9 landing cells, motion, fragments and retirement
in both allocation modes. The second projectile inherits Y fraction $C0
with original slots. These are XSharp regressions based on static code
and the extracted map. Full-scene parity, display order on the impact
update remain open. See [rolling rocks](X3-RollingRock.md) for event $33.
