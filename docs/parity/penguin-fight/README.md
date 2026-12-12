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

## Attack selection and recoil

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
initial VY=$07DE. The first movement occurs at 626. The test compares all 80 decisions with the source table when
`XSHARP_TEST_ROM_X1` points to a local copy. The game uses only the
decoded ranges. No emulator memory is injected into the controller.

The hit at 572 costs three HP. The first two displacements are zero.
Positive-down gravity adds 64/256 before movement at 574. Crossing
the arena floor at 590 retains the fractional Y and halves VX.
The integer X clamp at scroll + 225 preserves the low byte, even
during the grounded part of recoil. Compare relative displacement
because the slot inherits fractional coordinates at arena entry.

The second contact at 676 uses projectile slot $1228, box $86:BE2D,
and actor $0E68, box $86:C437. Right-facing X=7783 plus 6 plus 19
equals left edge 7818 minus 10. X1 accepts this common pixel.
The half-open check previously deferred the hit until the projectile
changed shape at 680. The contact interrupts the lever before snow
starts. During the slide, $86:C43B becomes active on 769, one update
before acceleration. Each movement reduces speed by 16/256. The
first bounce at 799 changes direction after clamping to scroll + 30.

## Strict X1 wall transitions

At fight 903 state $12 is entered. Releasing left on the first update
(904) stores VX=-256 and VY=-512 in the source convention, without
moving. At 945 VY crosses zero during motion, from 19 to -45. State
$06 remains active. At 946 X enters $12 with VX=-885 and VY=-64,
then stops vertically on 947. The changes apply only to strict X1.

## Verified prefix and remaining differences

The continuous replay matches X position and stored velocity for the
3783-input approach and the first 1101 fight inputs. Fight camera,
player HP and RNG also match through 1101. Boss decisions, HP, sampled
poses, relative movement and active speeds are checked through 1039.
This is not a pixel comparison or a claim of exact boss subpixel origins.

At 1047 the native boss loses 3 HP while releasing breath. XSharp
applies this hit at 1048. At 1102 X1 remains in walking state $02
at VX=256 while XSharp begins a dash at 885. Vertical divergence
starts at 1381. The breath controller returns to attack selection
early (RNG divergence at 1171). Native substates change at 1084,
1144 and 1204 and the next selection occurs at 1234. Player HP first
differs at 1761. The original clears the player slot at 3239.
The remainder of the fight does not yet replay successfully.
