# Penguin Fight (X1 USA Rev 1)

Use the recorded BSNESv115+ state. The 8192-byte low WRAM sample at
the end of the four-movie approach equals fight sample zero. See
[the approach](../penguin-stage-ending/README.md) for its reproduction.
The original fight movie has 3253 inputs and SHA256
8781ECC36886D69B4ECE8D429B836584FBBD974598BC0EBDE7D50FE94DA51772.

## Reproduction

Use empty output directories. APPROACH is the chained 3783-input reference.
Use the parity host's output-only mute and the recorded cadence. This is
a controller replay with initial alignment, not autonomous lag emulation.

```powershell
$env:XSHARP_MUTE_AUDIO='1'
python tools/parity/capture_x1_ride_armor_movie.py --movie "$MOVIES/Penguin Fight.bk2" --rom $ROM --bizhawk $BIZHAWK --output "$OUT/native"
python tools/parity/chain_x1_movies.py --segment "$APPROACH/inputs.bk2" $APPROACH --segment "$MOVIES/Penguin Fight.bk2" "$OUT/native" --output "$OUT/join"
& $PLAYER "$OUT/join/inputs.bk2" "$OUT/join" $LEVEL "$OUT/run" --initial-camera-bounds --trace-actors --native-cadence
python tools/parity/audit_x1_penguin_fight.py "$OUT/join" "$OUT/run"
```

## Arena entrance

Fight indices start at the last sample of the approach. The native
$0BAA controller changes from dash to $18 at 84. X finishes that step
at 1960051 subpixels. The wider XSharp dash collider used to push him
back two pixels on the opening door. The camera follows the previous
whole-pixel focus until it reaches the center. Counting the focus that
just crossed the center added a pixel at 189 and closed the door early.

At index 254 the camera reaches 7680. X1 $81:82A6 dispatches state $1E
to $81:8B57. Substate 0 tests previous floor bit $5E:04. With support
the first door goes directly to substate 4. Without it the second door
uses $81:9934 to initialize velocity, then $81:8B86 calls $82:8174
until the next floor contact. Updates 256..269 apply 64 subpixels/frame
of acceleration. The final Y is 110344, including fraction 8. The contact
is consumed at 270. At 338 the closing helper at $81:E811 restores VX
from door +$1C. VY remains -896 in native coordinates until control returns.

Penguin slot $0E68 starts its entrance at 402 and moves at 403. The
60-update wait is represented by a delay of 59 since the scheduler
checks the counter before incrementing it. The native descent exceeds
the player's speed cap. The audit compares movement relative to the
spawn point. Native slot fractions X=$30, Y=$62 are absent in the host.
Landing at 438 starts 6+6 updates, followed by 6+6+5+5+5 for the gesture.
Boss HP at +$27 increments every other update from 478 to 540. The high
bit is masked. Input resumes after the transition at 547.

## Remaining divergences

Both traces lose three boss HP at 572. The native hurt controller enters
+$02=$0A on 572, prepares VX=$0100 and VY=$0221 at 573 and moves at
574. XSharp moved at 572. At 594 the original chooses a jump and the RNG
diverges. XSharp takes damage at 834 and position diverges at 835. The
first native player damage is at 1975. At 3239 the original clears the
player slot. End-of-stage and death handling make later numerical matches
insufficient evidence of parity. The audit prints all differences and
enforces the observed matching prefix only.

## Next controller trace

X1 USA Rev 1 $81:B629 calls the current action through $81:B6F3 before
checking damage at $81:B662. With +$38 set, an accepted hit selects
action $0A and clears its substate. $81:BABF dispatches the reaction.
$81:BAD0 initializes a 20-update countdown. $81:BB0A moves before testing
contact and halves horizontal speed on landing. $81:BB34 continues until
the timer expires, clears the action and calls $81:C019. This selects a
row by action * 8, advances the RNG once, and adds its low nibble to the
row offset in $86:C45B. For example $68E2 at 594 selects action $02
and $6216 at 718 selects $04. At $81:B7A7 the lever jump targets camera
center +/- 10 and derives VX by multiplying the signed integer distance
by 8. For X=7905 and scroll=7680 the target is 7818, VX=-696 and
initial VY=$07DE. The first movement occurs at 626. These are observations
for the next controller revision, not yet a successful replay of that action.
