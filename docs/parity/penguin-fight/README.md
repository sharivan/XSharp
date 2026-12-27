# Penguin Fight (X1 USA Rev 1)

Use the recorded BSNESv115+ state. The 8192-byte low WRAM sample at
the end of the four-movie approach equals fight sample zero. See
[the approach](../penguin-stage-ending/README.md) for its reproduction.
The read-only native trace is retained under native. No emulator replay is needed to reuse it.
The original fight movie has 3253 inputs and SHA256
8781ECC36886D69B4ECE8D429B836584FBBD974598BC0EBDE7D50FE94DA51772.

## Reproduction

Use empty output directories. APPROACH is the chained 3783-input reference.
Regenerate the approach if its archive lacks the first movie's core
state. Each join preserves that starting state, header and sync settings.
Later movies supply input without resetting the running simulation.
Use the parity host's output-only mute and the recorded cadence. This is
a controller replay with initial alignment, not autonomous lag emulation.

```powershell
$env:XSHARP_MUTE_AUDIO='1'
python tools/parity/chain_x1_movies.py --segment "$APPROACH/inputs.bk2" $APPROACH --segment "$MOVIES/Penguin Fight.bk2" docs/parity/penguin-fight/native --output "$OUT/join"
& $PLAYER "$OUT/join/inputs.bk2" "$OUT/join" $LEVEL "$OUT/run" --initial-camera-bounds --trace-actors --native-cadence --end-frame=6930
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

At 221 the camera scan reserves enemy slot $0E68. At 338 the second
door releases X. Penguin's initial routine at $81:B537 (Rev 1) sets
+$34 to 60 and tests $1F26, which is one in this capture. $81:B542
calls $80:87A2 with cue $2E. The stack at $0128 contains
`AC 87 68 0E 30 45 B5 81` on 338 through 341. At 342 the caller
returns to $81:B546 and decrements the timer to 59. The stage clock
and RNG resume at 343. The later repeat at 361 belongs to
[group 6 graphics](../penguin-stage-cave/graphics.md#final-door-and-group-6).

The strict stage-08 transfer scheduler receives the handoff at the end
of the door's update. It starts the existing introduction delay on
return. The host checks the delay before incrementing. Native timer
expiry at 402 initializes the controller. The first motion is at 403.
With original slots and strict transfer timing, the camera admits the
placed boss while the door holds X. The 32-pixel band changes as
scroll X crosses 7616. Placement 91 has link $FBC9. It replaces the
integer coordinates and keeps $30 and $62 from the previous occupant.
The pending entity retains the same slot through the cue and timer.
On expiry, initialization leaves the body hidden. The next normal
dispatch submits and moves the body. Untimed playback still allocates
the slot on spawn. The native descent exceeds the player's speed cap.
Landing at 438 starts 6+6 updates, followed by 6+6+5+5+5 for the gesture.
Boss HP at +$27 increments every other update from 478 to 540. The high
bit is masked. Input resumes after the transition at 547.

### Owners of the held player action

The two doors, heart pickup and defeat routine share Rev 1 $84:9F8A.
It saves the previous action in +$6A and +$6E and puts $18 in +$02.
The six dispatcher bytes alone cannot distinguish those callers.
The opening $07 in the item bank has activity $FF and phase $04.
The defeated Penguin has activity $FF, phase $06 and substate $02.
The diagnostic reads these records independently of the managed owner
and compares the saved action separately.

The outer door saves fall at ending 556 and restores it on the first
crossing visit at 608. The inner door saves dash on Fight 84 and restores
it at 136. On both, $81:E798 calls $84:9FB2 before $84:9FCE takes
control. The latter writes action $1C and the previous action to +$6D.

The lethal hit at 2172 still has landing in +$02. The next visit calls
$81:BB57, then $84:A696. The low seven health bits gate the save at
$84:A6C6. The player holds the landing through 2232. The first explosion
at 2233 restores it via $84:A762 and immediately requests $1E via
$84:A76D. The managed test isolates these saves and releases. It does
not certify the outgoing firing cell, the crossing controller or the
first contact in a continuous replay.

### Charge during the two doors

USA Rev 1 $81:8295 calls $81:97D2 before dispatching the player action.
For a living player without a blocking charged projectile, $81:9803 tests
+$5B and +$0E, then $81:980B decrements +$5A. On expiration the timer
reloads to two and $81:9835 toggles bit 1 of +$82. Only then does $81:983B
return for a nonzero +$6E. The palette keeps advancing while input,
the countdown, the charge phase and the sound latch remain held.

The outer door records a level-three charge from ending 556 through
810. The inner door records level two at Fight 84 and holds it through
547. The focused player regression starts with each contact's charge
state and checks every subsequent sample, including the two music
calls and decoder repeat in Fight. It uses a stationary floor and
supplies those known dispatch gaps. The independent scheduler tests
cover their causes. This checks the charge registers, not displayed
palette colors, particle submissions or the full movie.

### Battle cue at the last HP increment

On USA Rev 1 the retained low-WRAM stack at $0126 contains
`AC 87 68 0E 31 1C B6 81` at 540 through 545. The saved direct page
is the boss ($0E68), the [music loader](../x1-intro/music-clock.md)
has saved $87AC and its caller has saved $81:B61C. At entry $0125
holds command $1E. The saved interrupt PCs are $80:872E and $80:8736
at 541 and 542, with X falling from 1160 to 561. At 544 and 545 the
PCs are $80:8739 and $80:8736, with X falling from 1046 to 447. Both
intervals account for 599 bytes each.

The interrupt spans six samples. The same actor pass returns at 546.
Slot +$27 changes from $A0 to $20 and +$0E from $01 to $81 while
$0B9C remains $39. The submission bit distinguishes an incomplete
actor pass here. These WRAM samples cannot tell which sprite pixels
were on the display during the transfer. At 547 the logic counter
advances to $3A and the player leaves state $1E.

`PenguinBattleTransfer` tests exercise the opt-in strict X1 stage 8
scheduler from the final fill increment. They check the call owner,
later actor, save cursor, one battle music start and input release.
The six-interrupt cost is specific to this caller. The joined replay
above still uses its recorded cadence.

The 544-byte [shadow OAM](../x1-intro/README.md) at $0700..091F remains
byte-identical to sample 539 through 545. The slot already selects idle
(image $00) during these six interrupts. The shadow changes at 546.
A device-free test checks two draw calls per input using distinct frame
handles. The submitted gesture persists until the return while the
idle cursor stays at zero. The capture has no PPU framebuffer for a
pixel comparison.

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

## Pre-walk, breath and the second lever jump

Rev 1 $81:9793 checks wall proximity on both sides in pre-walk ($02).
The button edge at 1102 reserves ten ticks for a wall dash even though
X faces away. Full walk ($04) takes the ground path. Firing at 1103
preserves pre-walk. On 1178 the shot takes pose $38 before the jump
transition ($81:83BA), placing it at (7719,428). This is distinct from
a shot fired once the jump has started. The neutral slide release at
1123 retains the facing reached after the pose flip ($81:8887).

The full charge at 1047 touches on the common integer pixel 7830.
The boss checks moved player shots. For the semi-charge that check
uses the projectile box from the current update, before the animation
clock advances. This keeps the earlier hit at 676 and preserves the
separate regular-enemy collision pass during the approach.

Breath ($81:BA4E..BABE) begins its active phase at 1084. Snow requests
start at 1088 and recur every eight updates ($81:BF16). Two sculptures
are requested at 1144 ($81:BF5C). Recovery starts at 1204 and the
next draw occurs at 1234. The first ice request at 1279 initializes
on 1280 ($81:BC33), moves on 1281 and breaks against the sculpture
after movement at 1283 ($81:BBB0).

Both the projectile and the sculptures call $81:BF99. The four
fragments consume eight random draws, using the full accumulator at
$84:9086. The seed changes from 26758 to 7568 at the first break.
The two lower fragments use ten bits for vertical speed and the two
upper ones use nine. The random stream determines later attack choices.

The lever jump uses box $86:C443 during ascent and returns to $86:C437
on contact at 1407. The statues first move at 1433 and break against
the wall on 1461 and 1477. Release at 1461 sets the falling substate.
The first gravity step follows at 1462. A full charge hits on 1481.

## Dash, jumping shots and frozen control

The strict X1 ground command dash starts before deferred floor contact.
The first right press at 1838 leaves two ticks in +$51 at the end of
1848. The new right edge on 1849 enters $14 and clears the retained
fall speed (-1344/256 in source coordinates). Keeping the fall speed
made the contact handler request a second landing on the same update.
The held physical dash does not extend the command after right is
released on 1853.

The gun pair at weapon +$3C still belongs to the preceding dash on
jump preparation. The first dash update supplies $26 (620 and 1801),
the next supplies $28 (923). Both place the projectile at player X+29,
Y-3. The shot from 1801 reaches the boss at 1817.

$81:BD16 moves the snow before testing the player. At 1856 the original
requests the ice block and initializes the 300-tick countdown in the
same update. $81:BECE subtracts ten extra ticks once when the high
byte of newly pressed buttons is nonzero. A release, held button or
dash edge alone does not count. The original counter reads 299 at
1856, 288 at 1857 and 20 at 1975. X retains VX=885/256 without moving
under his own power. The next wind moves him left from 1948 until he
reaches the wall. A moving sculpture hits on 1975 and the block
fragments on 1976.

## Slot reuse and continuous replay coverage

At the start of the capsule movie, enemy slot $0E68 already holds the
idle capsule with fractions $82,$7A. Restore those bytes with its idle
pose once. Allocating the next actors normally then carries the fractions
into Jamminger (approach 1732). Flammingle (1854) inherits $30,$62.
The boss reuses those bytes after its map initialization, giving the
first active position (7888.1875,264.6328125) at fight 403. No later
position corrections are injected.

The continuous replay matches X position and stored velocity for the
3783 approach inputs and the first 3238 fight inputs. Boss position
matches in both axes including fractions from 403 through the lethal hit on 2172.
The audit also checks the boss HP, both sculpture impacts in the first
blizzard, and the onset of the freeze. This is not a pixel comparison.

## Sculpture contact and recoil

At 1975 the player center is X=7703 and the sculpture moves to X=7717.
Box $86:A552 has a horizontal radius of 6, $86:C451 a radius of 8.
This common pixel is sufficient to reduce HP from 16 to 12. Testing
before movement and waiting for a sustained overlap loses three ticks.
The damage request preserves the prior speeds for the rest of 1975.

The X1 state table at $81:82A6 dispatches $0E to $81:865B. Its first
update at $81:8664 clears +$6E and calls $81:9934 to initialize motion.
The six-byte row at $86:B9DB contains FF76,0200,0040 (VX, VY, gravity).
At 1976 the frozen block detects release and consumes eight draws for
its debris. X first moves on 1977. The wall corrects the integer X
coordinate without clearing VX=-138/256 or the changing fractional
byte. At $81:86ED a grounded update zeroes downward speed before gravity.

When the sculpture reaches the wall exactly at 7704 on 1460, it
breaks on the next update. On 1982 it would move from 7705 to 7703,
past the boundary, so the break and random draws occur immediately.

## Recoil exit and second lever descent

X1 Rev 1 $81:86A3 checks the animation-end bit at +$0F before
the floor response. On 2006 (31 updates after impact), the grounded
branch calls $81:95D6 and requests idle without moving. The incoming
VX=-138/256 and VY=-64/256 (positive up) remain until 2007, even
with wind pushing X into the left wall. The airborne branch calls
$81:9662 to request falling. Only the grounded branch is exercised
by this capture.

The held charge countdown at $0BFF stays at 124 through 1976,
reaches 123 on 1977, 94 on 2006 and 75 on 2025. Blocking shots
during recoil must still allow the counter to advance. X releases
on 2026. The reference hit on 2037 takes Penguin from 6 HP to 3.

Penguin's second descent reaches 1984/256 downward on 2007.
Floor contact retains the fractional byte at Y=428+38/256. The boss
stays in controller $02 through landing (substate $08) and the
idle wait ($0A, timer 30 on 2019). The shot interrupts this wait.

## Muzzle timing in wind and final hit

On 1469 and 2026 the full charge in $1228 follows X before the
two-pixel left wind displacement. On 2026 weapon +$3C is $2A
(offset +36,+1), X ends at integer 7710 and the shot is at 7748.
The same difference occurs for the pellet on 1539. The audit checks
integer shot X only. Recycled shot fractions and some muzzle Y poses
(e.g. the pellet on 1475) still differ.

The full charge hits on 2037. Penguin enters the ice attack on 2059
and dies on 2172. The audit protects boss HP and coordinates through
that hit and checks the controller changes. The motion and RNG checks now
extend through the teleport exit check. This
comparison uses recorded cadence and does not establish pixel parity.

## Wall dust and the last ice attack

USA Rev 1 $81:88FF decrements +$77 while suppressing vertical
movement. After movement, $81:9BBF tests water (+$70 bit 0), delay
(+$77) and the low two bits of $0B9C. Only a successful effect
allocation calls $84:9086 for X jitter (0..3). The position uses the
unresolved player integer X +/-12 plus jitter and Y+12. The replay
host seeds the low-bit phase once after checkpoint warmup.

At 2065 and 2105, $0B9C is 40 and 80 respectively. Slot $1928
contains dust at (7690,393) and (7690,360). On 2105 the seed goes
30168 -> 24889 (game tick) -> 9052 (dust) -> 27334 (ice).
Reversing the last two calls leaves the final seed unchanged but
selects bouncing ice instead of straight ice at $81:BC33.
The audit checks integer coordinates in slot $1428 through the wall
impact at 2133, where the fragments consume eight draws.

## Defeat effects (USA Rev 1)

The $84:A677 dispatch first freezes sprites for 60 updates. The
last ice projectile is removed, without a burst of fragments. On
2233, $84:9FB2 advances the seed once when switching back from
the freeze. $84:9FEB requests player wait. The grounded player
retains the incoming -1472/256 stored vertical speed (positive up).

$84:AA8F emits small effect 09/80 every fourth global update.
It draws signed offsets from the low 5 and 4 bits respectively
(bit 0 supplies the sign, magnitudes are shifted right). The
capture shows +192/256 initial X velocity with 6/256 deceleration
and -2 px/update Y for a left-facing boss in screen coordinates.
$84:AA6D calls $84:A4D0 for effect 02/05. One draw selects the
sound and two draw offsets of (seed & 63) - 31 along X and Y.
Total draws including the game tick are seven on 2233, six on
every fourth tick through 2361 and four every fourth tick from
2365 through 2545. The replay checks all 79 explosion locations.

The [defeat palette routine](../native-code/x1/x1-shared-84a76d.md)
saves 256 words at effect tick zero (2233). It adds seven to red,
saturating at 31, and skips $0400..047F. On 2353, 2357 and 2361 the
entire $0300..04FF span becomes $FFFF for two samples. Each flash
restores the biased words. Starting at 2365, the 128 lower words
and 48 upper words brighten every other update while the 16 boss
words at $0480..049F darken. At 2425 these groups reach white and
black respectively. $84:A925 adds $0421 to each boss word on all 31
visits from 2516 through 2546. Restoration from 2586 through 2646
decrements each component until it reaches its original value.

`X1DefeatPalette` tests predict every working word from a single
snapshot at 2172. They cover the 60 frozen samples, all 443 effect
samples and the award at 2676. A separate controller check covers
the global flash, normalized map levels and each boss RGB step from
black to white with source alpha intact. The earlier boss fade and
map rendering still interpolate colors. The working-word comparison
does not measure palette uploads or displayed pixels. The original
sound mix remains unverified.

### Retained boss and effect slots

The [Penguin combat branch](../native-code/x1/x1-chill-penguin.md)
at $81:B69A..B6B6 (USA 1.0) selects phase $06 and script $04. It
clears the action bytes and leaves both speed words intact. In the
Rev 1 capture, $0E68 keeps VX=$0080 and VY=$FDE1 from the lethal
hit at 2172 through 2675. The body stays at (7837+16/256,428+53/256).
Image $0B and timer $10 stay fixed. Its submission bit at +$0E clears
at 2546, the final palette step. The hidden body owns the slot for
another 130 samples. The award at 2676 clears the slot in that visit.
The audit includes this wait and checks absence through 3147. It
compares the submission flag during defeat only. The timed transfer
test covers the separate shadow OAM hold at 540 through 545.

The [defeat emitter](../native-code/x1/x1-shared-84a76d.md) at
$84:AAB9 and $84:AACD (USA 1.0) writes integer coordinates.
The [smoke controller](../native-code/x1/x1-shared-81f01a.md)
then integrates its first velocity before slowing down. At 2232
vacant slot $1928 holds X/Y fractions $09/$A5. At 2233 the first
puff lands at (7822+201/256,424+165/256). At 2265 the slot retains
$69/$A5, so its next puff starts at (7840+41/256,424+165/256)
on 2269. Reusing zero instead shifts later integer coordinates too.

The focused managed test starts from the vacant records, camera,
boss origin, logic clock and RNG at 2232. It compares all 31 slots
through 2567, including all 1,056 smoke and 1,738 burst samples in
1/256 units. The continuous audit also checks births, retirement,
emitter coordinates, motion and slot reuse. It reports absolute
position matches separately because earlier small-effect owners
can leave different initial fractions. Neither check certifies the
complete scene or the screen image.

## Stage exit

Slot $0E68 clears at 2676. From 2677 the original stage counter
$0B9C remains at 139 while the video counter continues. The replay
tool therefore uses recorded lag flags after the handoff to $1A,
instead of interpreting the stationary counter as a held update.
The engine suspends the ordinary gameplay RNG during the exit.

On 2678 $81:8BB1 selects horizontal speed 376/256 toward camera
left +128. $81:8C3F stops walking when integer distance is below
two. The observed move from 7804+24/256 ends at 7807+8/256 on
2680. Stored VX persists through the wait. The victory sound
request at 2682 precedes a 16-update hold and 360 timer updates.
The victory pose starts at 3058, departure at 3116. $81:8CFB
sets upward speed 2726/256 on 3124. $82:806E detects exit above
camera top minus 64 at 3147.

The comparison ends on that exit check (3783 approach inputs plus
3147 fight inputs). The full source is still hashed. The remaining
106 inputs, including the transition to the weapon demonstration,
are outside the comparison.

The player physics profile controls the victory walk independently
of boss explosion timing. Strict X1 waits for ground contact and
walks to center. Other presets face center in place.

### Victory pose and forehead crystal

The Rev 1 $1A/$0A pose runs the four rows at $AF:A2C5, also present in
the [capsule script receipt](../x1-capsule-player-source.json) for USA
1.0. The 58 pose visits start at 3058. The one-tick flag at $AF:A2C8
appears at 3066. On the next visit $0B72 changes from $00 to $2D and
the first available small slot receives type $10, descriptor $2D.
The action previously played the legacy cue on entering the pose.

At 3067 slot $1928 inherits fractions $89/$A5 from an earlier explosion
and takes X's integer position (7807,431). Initialization at $AF:E738
is hidden. The eight submissions span 3068 through 3075. On the last
one $AF:E744 loads the terminal flag and retains image 3. The following
visit clears the slot. Unused movement fields still hold the old VY
and gravity.

`PenguinVictoryCrystal` starts with the vacant records and player
position at 3057. It compares all 31 occupancy bits, crystal coordinates,
facing, image, timer, flags, cursor, RNG and the whole released 32-byte
record. The full-pool and missing-atlas cases keep the cue. The test
uses an empty graphics sheet and observes the request and fallback
timing. It does not sample the audio device or certify rendered pixels.

## Reflected dash lemons and lifetime coverage

Fight inputs 749, 942 and 1556 put dash shot $06 into routine $04.
Contact preserves the incoming velocity. The next update sets X speed
to -6 and Y speed to +3 in source coordinates without moving the shot.
Later updates apply gravity before movement. The slot is released on
783, 978 and 1589 by the native viewport test (32 pixels horizontally,
16 vertically). A reflected shot must use that same viewport test.

The audit checks these velocity transitions and subsequent displacements.
It allows inherited slot fractions, while requiring exact integer contact
positions. Reviewed actor allocations, activations and retirements are
also compared with multiplicity and must occur on the same update.

The regression runner automatically joins the five movies from its movie
directory with the retained references. XSHARP_TEST_PENGUIN_CHAIN can
select an existing join directory instead.
The runner uses XSharpDemo/Assets/Levels/Penguin.xlevel, validates source
hashes, forces muted output and ends at input 6930. Missing movies and reference
configuration are recorded as skipped in phases.json. The source ROM/capture and movie
files remain external.

Validation recorded 7541 managed passes and 159 Python parity passes
with 15 explicit skips. The automatic reference regeneration produced
the same scene SHA256 as the reviewed chain.

## Body animation and attack dispatch review

The XSharp release movie with SHA256
9432D3FF2EA38C86BB7386DA53FD42434F8EA2D693F4C3C5B7D7E53FA0E8BC5A
starts at engine frame 6593 and contains 5610 inputs. Its original build ID is
1c89dfa1-b82b-47f1-bfdb-be523cf79d08. The following indices are relative
to its initial snapshot. They do not index the BSNES movie.

* At 565 the first slide started. The former preparation sequence exhausted
  its 29 ticks before the 50-tick windup ended.
* At 2044 the ordinary jump began. It used ten preparation ticks, sampled
  the target at takeoff and divided the fractional displacement by 68.
* At 2175 and 2370 breath was drawn twice in succession. The first statues
  were still present. At 3181 a left-facing breath started with the two
  right-facing statues from frame 2860 still alive.
* Starting at 2949 ice emission continued on the 55-tick clock after the
  non-looping 26-tick body animation had stopped. The original movie
  defeated Penguin on input 4517. With new attack timings, subsequent inputs
  no longer represent the same fight. Use the separate native reference
  for the calibrated trajectory.

The USA 1.0 and 1.1 tables at $AF:CFE0 agree for the 282 bytes of
assembly $67 including all 17 script offsets. Entries are duration,
control and image. The actor stores remaining ticks at +$13, script pointer
at +$14 and image at +$17 (mask off bit 7). All code addresses below
are USA 1.0. The corresponding USA 1.1 dispatch is at $81:B6F3
instead of $81:B6E9, with the listed action addresses shifted by ten bytes.

| Action | Entry | Reviewed timing and branching |
|---|---|---|
| 00 ice | B6F5 | Script 01 uses 11+11+11+11+5+6. Shoot on entering image 07, face the player on the high marker. After shot four, switch to idle at the marker. B77C faces X on each of the 120 recovery ticks before drawing again. |
| 02 lever | B78C | Script 05 prepares for 16+5+5+5 before moving. Script 09 reaches the held pose after 24 ticks. Fall after another 30. Landing takes 6+6 before 30 idle ticks. |
| 04 slide | B884 | Script 02 uses 11+11+11+11+6 before the sound and slide hitbox. Movement starts one update later. B925 decrements 30 and calls the selector on a nonzero result, consistent with the single recovery update in the capture. |
| 06 jump | B931 | B958 captures signed integer distance times four subpixels before script 05. Upward velocity starts at $087E. B9AA caps downward speed at seven. Script 08 lands for 6+6, then B9CF/B9E6 wait 30 ticks. |
| 08 breath | B9F2 | BA01 checks eight slots from $1428 for active $1A with nonzero subtype. Any survivor clears action and substate, restoring ice dispatch without another RNG draw. Otherwise script 01 runs for 44 ticks, then 0E alternates every four ticks over two 60-tick phases. |
| 0A recoil | BAB5 | Script 04 changes image after 16 ticks and holds the second. Grounded recoil and airborne landing remain independently timed. |

The body sequence test reads durations directly from the local USA 1.0 ROM
when XSHARP_TEST_ROM_X1 is set. It checks each frame boundary in the
registered sequences, independently of attack selection and physics.
The sheet still shares a single crop for recoil images 0B/0C and does not
resolve every transitional image of slide and jump separately. This is
timing coverage, not pixel equivalence. A native ordinary jump capture and
an uninterrupted four-shot volley remain useful for end-to-end checks.

## Controller and animation regression

The fight audit checks the live boss at fight inputs 403 through 2675
(2,273 samples). In slot $0E68 the 24-bit X/Y positions use offsets
$04/$07. Signed velocity words $1A/$1C use positive Y upward. HP comes
from $27 masked with $7F. The audit also checks the action byte $02 and
facing bit $40 of $11 throughout combat (547 through 2171). It compares
the animation name and current sequence tick to the image index in
$17 & $7F. The separate source tests read the durations from assembly
$67, including both sides of the split jump and slide sequences.

* The intro loads idle on the last health tick (540). After the hold,
  dispatch selects ice at 547. Its first image timer starts at 548.
* An action draw preserves facing until the new handler runs. This
  matters after the slide at 866, 1039 and 1664.
* The landing and recoil handlers retain velocity words even during
  stationary phases. Grounded recoil integrates only the horizontal
  component. A hit selects the reaction before loading its first image
  on the next actor update.
* An earlier run passed position and HP checks despite 14 wrong actions,
  three early turns and 481 mismatched image slots. The extended checks
  now cover those independently. The action comparison stops at 2171.
  The defeat state comparison begins on the lethal hit at 2172.

The 5,610-input XSharp recording is a separate diagnostic. In a muted
replay of its saved state, the ordinary jump selected at input 2044 holds
the preparation through 2074, takes off at 2075 and lands at 2142.
The recording uses different inputs and object scheduling from the
native movie. These timestamps are not independent native evidence.

### Player handoffs in the joined trace

The firing pose clears on capsule capture (946 to 947) and stays clear through the start of the walk (1488). The outer door returns to standing at 3672. The inner door releases into a fall at 4038 and the player stands at 4053. These are zero-based joined input indices.

On the lethal hit (fight input 2172), the X1 controller retains the landing impulse in its speed registers while the player stays still. The comparison uses `xsharp_vx` and `xsharp_vy` for those registers. Independent columns `physical_vx`, `physical_vy` and `shooting` verify that the grounded player immediately stops moving and firing during the defeat hold. The exit walk consumes the stored vertical speed.

The joined replay through input 6930 uses the captured update cadence
(27 held updates). Position, controller velocity, RNG and foreground
camera origin match on 6930/6930 inputs after alignment. The tracking
camera alone matches on 6922/6930 because it excludes the eight visible
Ride Armor pulses. The audit checks the foreground coordinates on every
input. This measures world coordinates, not rendered pixels or independent
reproduction of hardware lag.
