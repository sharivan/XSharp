# Morph Moth contact and damage

Static analysis uses the supplied X2 USA revision `637079014421563283CDED6AEAA0604597B2E33C`. All ROM addresses and weapon columns are hexadecimal. Coordinates and damage values are decimal.

## Body records

The game stores contact and terrain descriptors consecutively, five bytes each. The contact center is relative to the integer sprite position. Facing right reverses the signed horizontal offset once. Contact includes both integer edges. The two forms use different contact damage, 4 at `$03:AAF1` and 8 at `$29:886E`.

| Body | Record | Center facing left | Radii | Transition |
|---|---|---|---|---|
| Cocoon | `$06:D300 + 10 × shape` | (0,0) | (10 + shape,10 + shape) | Starts at zero. Each spin half-turn increments the index at `$03:AFF6`. The comparison against `$D350` clamps it to seven. |
| Flying | `$06:D5FD` | (−4,7) | (11,22) | Entry, flight setup and unfolding before traversing |
| Folded | `$06:D607` | (−4,8) | (11,16) | Dive setup, recovery from a sweep and beam setup |
| Sweeping | `$06:D611` | (0,7) | (25,10) | End of the folding script at `$29:8A61`, before the dive script |
| Defeated | `$06:D61B` | (−4,2) | (14,31) | Death initialization at `$29:8CD8` |

The [terrain descriptors](Terrain.md) differ from these bounds even when the body remains stationary.

## Receiver selection

`$03:ABCD` and `$29:890C` scan weapons after the action. The transformation dispatcher at `$03:B02A` performs weapon and player checks before its substate. The game uses the receiver byte at +$28 and the weapon column at $1F2F. At `$08:DA9B` the row address is `$06:F3A4 + word($06:F3A4 + 2 × row)`. Each row covers 38 native weapon columns.

| Receiver | Row start | Behavior |
|---|---|---|
| $16 | `$06:F6DB` | Default damage 1. Columns $03 and $16 deal 2, $04 deals 16, $07 reflects, $0E and $23 deal 3, $17 deals 6, $24 deals 7 and $25 deals 127. |
| $05 | `$06:F430` | While recovering, $04 deals 8, $1D deals 1 and $07 reflects. The rest are absorbed. |
| $00 | `$06:F456` | All columns reflect. |

The cocoon closes at `$03:AD63` when alignment finishes, and reopens at `$03:AE66` on the catch update. The threshold check at `$03:ABB4` closes it at `$03:ABEE` when transformation begins. Normal hit recovery installs row $05 for a 60-update counter. The final decrement restores the receiver before the weapon scan. The cocoon checks the current roll action when restoring at `$03:B532` or `$03:B59A`. The adult restores $16 at `$29:8DA6`.

Only damaging hits by columns $0E, $17 and $23 trigger the special reaction at `$03:B623` or `$29:8924`. The cocoon sets +$35 to $FF, starts the burn on the next update, and waits for slice 5, the script end, then another slice 5. With the script end already asserted this lasts twelve updates. A real animation can extend the wait. The adult enters the stun sequence instead.

`X2MorphMothContactTests` exercises edges, shape growth, the roll transition, recovery ordering and all response columns. Set `XSHARP_TEST_ROM_X2` to verify all twelve records and three rows directly against the pinned image. These checks cover contact behavior separately from full encounter playback.
