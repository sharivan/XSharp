# X2 and X3 movie checks

Eleven user-recorded BSNESv115+ savestate movies captured with BizHawk 2.11.
The manifest identifies the recordings and the reference stream. Frame 0 is
the initial state. Each following frame is sampled after one input. Keep
movies, savestates and full 8192-byte low-WRAM snapshots outside Git.

From the repository root, use a private output directory and repeat the
capture for each basename in MOVIES. For Moth use XSHARP_TEST_ROM_X2 and
omit --x3. For Catfish and both weapons use X3. The stage byte moves from
$1FAD to $1FAE. X2 instruction probes do not apply to X3.

~~~powershell
$root = "$env:TEMP/xsharp-x23-dec13"
$name = "Frost Shield"
python tools/parity/capture_bizhawk_movie.py --movie "C:/Program Files/BizHawk/Movies/$name.bk2" --rom "$env:XSHARP_TEST_ROM_X3" --bizhawk "C:/Program Files/BizHawk/EmuHawk.exe" --output "$root/$name" --scene-memory --timeout 600 --x3
python tools/parity/extract_x23_movie_checks.py $root docs/parity/x23-movies
dotnet test XSharp.Tests --filter FullyQualifiedName~X3MovieProjectileTests
~~~

Ten ordinary shot windows cover 1462 samples at $10D8, $1118 and $1158.
Positions and signed speeds use 1/256 pixel units, positive speed Y upward.
Each test aligns the initial origin once and compares position, speed,
phase, image and disable timer. A repeated $09CC holds the actor. Frost
frames 764-768 hold the projectile during an HP refill (see below).
The tests supply the observed Frost contact before 291 and twelve drill
responses across three overlapping shots. Camera coordinates are from
the preceding frame at $1E5D/$1E60. Tornado Fang checks the draw flag
and logical retirement in addition to motion. The detached ice test uses
the separate frost-trail.csv with recorded floor and ceiling contacts.
These isolate movement and presentation state from collision detection,
player firing and rendering. They do not establish whole-movie parity.

## Loading a held charge from a savestate

The partial importer restores equipment and weapon selection before applying
player state. An active X2 or X3 player at $09D8 can already be holding
shoot ($0A0E bit 14). Seed the previous input before consuming movie row 1.
Read the counter and phase at $0A2F/$0A30, palette countdown and level at
$0A32/$0A33, and blink selector at $0A5A. Arm stock lives at $0A66/$0A67.
Only an equipped X3 saber can consume $0A8F. A phase of zero does not
necessarily mean the second shot is empty.

| Recording | Initial stationary samples | Charge at 0, 1, 2 | Stand cursor and remaining ticks at 0 |
| --- | --- | --- | --- |
| Moth Stage (reaching the capsule) | 0–32 | 79, 80, 81 | $A4D1, 58 |
| Catfish Stage (heart tank) | 0–20 | 103, 104, 105 | $CEC3, 5 |
| Catfish Stage (climbing to body armor) | 0–24 | 198, 199, 200 | $CEBD, 8 |
| Catfish Stage (neons to heart tank) | 0–23 | 0, 0, 0 | $CEC9, 6 |

The neons-to-heart start has no held buttons. Its first dash starts at
24. The same check covers both a neutral start and a held charge.

For idle state 00/02, the cursor at $09EC identifies the active cell.
The same image can belong to several cells with different durations.
Subtract the remaining ticks at $09EB from that cell's end in the existing
Stand sequence. The captured X2 cursors span $A4D1..$A4DD and the X3
cursors span $CEBD..$CEDE in steps of three. Leave unrelated cursors alone.

With XSHARP_TEST_X2_CAPTURES or XSHARP_TEST_X3_CAPTURES set, the Windows
regression runner passes each capture folder to
[LevelSmoke](../../../tests/XSharp.LevelSmoke/HeldChargeMovieSmoke.cs) via
`--movie-held-charge=<folder>`. Only sample zero supplies player state.
The paired clock can hold a task on a repeated capture. Each sample checks
the input cursor, charge and palette registers, stock, selected weapon,
active shots, HP, facing, controller, presentation image, subpixel
position, velocity and camera. The check includes countdowns for idle,
walk and air cells when the presentation exposes a timer.

All three X3 routes compare RNG. The checks include the walk
resume counter at +$4F during idle, air dash recovery and the first
transition to fall. During advancing X3 jump, fall, air dash and
arm updates outside a pickup freeze, the check compares physical input,
held and newly pressed actions, and the direction and remaining time in
the double-tap window. Air dash checks distinguish a button press from
a command. The comparisons stop before drawing and exclude composited
pixels and any actors outside the checks below.

| Recording | Inclusive range | Actions covered |
| --- | --- | --- |
| Moth Stage (reaching the capsule) | 0–282 | Three task holds, three magnetic-field releases, weapon changes, charged Spin Wheel and all eight fragments |
| Catfish Stage (heart tank) | 0–481 | Pickup, HP restoration, ceiling contact, air dash and interrupted second shot, both landings and return to idle |
| Catfish Stage (climbing to body armor) | 0–1363 | Slot reuse, hits at 172 and 222, wall jumps and a slide shot, a platform jump and a stored shot from an upward dash, body armor capsule dialogue and return to idle |
| Catfish Stage (neons to heart tank) | 0–701 | Repeated wall kick, lower side contact, weapon change and ordinary shot, command dash and Neon release, stored shot and return to idle |

The three X3 checks consume 2,545 inputs in total. Each includes its
initial sample and checks playback completion. The opening uses a
[separate controller check](#catfish-controller-comparison-through-sample-1354).

Keep each BK2 paired with its own start. In the captured low WRAM, all
8,192 bytes at the end of the opening (1354) match neons-to-heart (0).
Heart Tank (481) likewise matches the climb (0). Neons-to-heart (701)
and Heart Tank (0) share player and camera positions but differ in 69
bytes, including idle timing and charge. These checks compare only the
captured reference states.

For X3, LevelSmoke uses the original ground jump rule automatically with
`--movie-held-charge`, `--catfish-opening` and `--catfish-palette-movie`.
Pass `--original-ground-jumps` explicitly with `--trace-movie` to compare
the same physics. The host clears `AllowHeldDashGroundJumps` on its
physics profile before spawning the player. This leaves the gameplay
default unchanged. In neons-to-heart at 96, X requests walking while
retaining VX −885. At 97 the fresh jump reads a held dash button.
$04:A999 checks the dash edge. The walking update sets VX to −376
before the jump. With the optional extension, the jump keeps −885.
Integer wall correction leaves the two X positions three subpixels apart.
The host prints `OriginalGroundJumps=1` for an explicit opt-out.

In neons-to-heart, the firing timer at +$50 stays at three across the
wall stop and walk request (95–96). During air dash recovery at 206–207
it stays at five. The first falling visit at 208 consumes bit 2 of +$87
and directly selects image $1B, even while the firing timer runs.
The check reads the ordinary firing timer on all 82 active updates and
the four updates when the timer expires. Stored arm shots use a
separate animation script.

### Neons enemies and the Heart Tank slot

The opening ends with Head Gunner already active in $0D18. The next
recording starts with X to the left of this right-facing gun. A new
spawn would point left and restart the 48-tick timer. The recorded
body keeps nine ticks through 120 because $07:C717 pauses the timer
when X is behind it. Submission ends at 102, retirement begins at
121 and the slot clears at 122. The optional X3 module restores only
a uniquely matched, undamaged reinforced subtype $00 in its idle
horizontal cycle. The record gives no absolute age.

The ceiling Crablaster takes $0D18 at 123. No Head Gunner shot should
reuse the vacant projectile slots. At 172 the two sparks inherit X/Y
fractions $88/$0E and $39/$C9. Their first move follows initialization
at 173. The right spark retires at 213 and frees $1358 at 214. The
left retires at 231 and frees $1318 at 232. The smoke also checks
the Crablaster action, timer, HP, image and submission through defeat.

Crablaster leaves large ammo in $1518 at 196. The drop retains Y fraction $70 and native VY $FEED
through initialization. $01:D447 sets upward speed $02F5 at 198.
The ceiling correction at 202 leaves the velocity intact. $01:D465
consumes contact bit 3 at 203, clearing velocity without drawing or
advancing the pulse. The first falling update is 204. At 207 X has
the buster selected. $01:D55C calls $01:D625 to scan owned Maverick
slots in ascending order without freezing gameplay. Frost Shield is
full. Tornado Fang rises from 24 to 28, issuing sound command $16.
The scan passes any surplus to the next incomplete weapon and retains
fractions. The pickup keeps all eight units at +$27 and its last pose
on screen. The slot clears at 208. The held-charge check compares
Tornado Fang energy throughout ownership, including buster use.

All 48 bytes of this vacant native record match from 208 through 701
and from Heart Tank 0 through 44. The smoke compares the retained
coordinates, velocities, credit and terrain contact on these 539
observations. The next item inherits Y fraction $E8 and native VY
$FF24 from the ammo pickup. These checks cover the observed handoff.
They leave the selected-weapon refill clock and other enemy drop
sources outside this comparison.

### Catfish Heart Tank

In the heart tank recording the change at 115 follows a pickup, with HP
still 20. The four X3 recordings use the same USA player layout. The
climb, heart tank and neons-to-heart starts begin in the idle script.
The opening recording starts in a different part of the stage.

| Heart tank sample | Captured state |
| --- | --- |
| 45 | Stage item $0B reserves $1518 with Y fraction $E8 and retained VY $FF24. |
| 46..48 | The first update draws the item, the next hides it and clears speed, and the apex visit adds 55 subpixels. |
| 49..50 | The floor is resolved at Y 1463 + $56/256, then Y 1463 + $C4/256. Screen VY remains 110 subpixels. |
| 114 | Contact leaves the current image visible, sets +02 to 6 and changes $1FD4 from $82 to $92. |
| 115..203 | X retains the same position, speed and image $1B. Action $18/00 holds charge phase $0A and both stocks while +5A and +82 keep blinking. |
| 198, 202 | Current HP and capacity each increase to 21 and 22, respectively. |
| 203 | The recovery gates clear after the player and weapon pass. The item changes routine and retains its slot. |
| 204 | The slot is free. X re-enters fall at image $19 with downward speed 64. Fire was released during the hold, so the first stock clears without an arm animation and the second remains. |

The [item handler](../native-code/x3/x3-shared-01e8ed.md), the
[restoration path](../native-code/x3/x3-boss-door.md) and the
[release predicate](../native-code/x3/x3-service-04ad76.md) account
for this sequence. X3HeartTankTimingTests also uses the separate
[native reward fixture](../native-x3-heart-timing/native.csv) to check
the 32 HP limit and the single remaining point at 31. The placement
and wake tests translate the coordinates to an isolated world. Neither
test drives a whole recording, and those translated samples cannot
establish camera or unrelated actor parity.

### X3 wall and ceiling contacts

- At neons-to-heart 58, a second kick replaces the first before its
  counter advances at $04:8922. The request keeps image $2B and timer $FC.
  At 80 the bottom side probe at Y+8 touches material $3B. The idle
  weapon switch on that update returns to the buster while preserving
  +$82 at $0C. $04:B0CD primes this value for an inactive special
  weapon. The return path at $04:B0D5 leaves it alone.
- At Heart Tank 73, $04:B3C4 reserves wall dust in the $1818 effect pool.
  The new record at $1858 consumes one extra RNG draw and starts hidden.
  Its first visible update is 74. The same allocation pattern occurs 54
  times in Tornado Fang. The captures do not exercise special movement
  flags +$70, +$AC or +$AF.
- At Heart Tank 222–223, the stationary return to $06/02 keeps the
  previous facing. On the next update $04:849D calls $AFA6 and $A62A
  to face left and apply VX −376. Neutral input preserves facing.
- At Heart Tank 233–235, the rising center probe hits $3B. $04:C481
  changes integer Y while keeping fraction $D9 and upward
  speed 211. The fall request retains speed, position and the last rising
  image for one update. Gravity resumes at 64 downward. This check covers
  ordinary ascent and excludes active wall kicks, air dashes and arm shots.

### Interrupted X3 arm shots

$04:9C31 and $04:9C51 consume stored charge when the wall action
interrupts a shot before emission. The pending request at +$59 survives
one action boundary. The following controller asks for a free slot.

| Recording | Request | Dispatch |
| --- | --- | --- |
| Climbing to body armor | 456, +$59 = $06 at slide entry | 457, core $1D and three satellites as X requests fall |
| Heart Tank | 264, +$59 = $08 on a wall kick | 265, shot $03 fires right at offset (+20, −6) |

The direct airborne second shot in Heart Tank starts at 263. $04:99FF
selects $5F with two ticks remaining and returns at $04:9A29. X has not
moved when the next input requests the kick. At (1643, 1402) the left
probe hits $3B and the right probe misses. During the second-shot debit,
$04:AD88 calls $04:B6D6 to restore the palette. $01:807D resets Y before
returning from the upload. $04:A77D now stores Y XOR $40 at +$4F, so the
shot fires right and X kicks left. A stored saber skips the upload. Bit 7
of +$AC also bypasses it in the original, a case absent from these
recordings.

The firing timer at +$50 waits during the kick request, impulse and exit.
The pose therefore stays on the shooting row through 282 and changes at
283.

$01:9000 masks the task counter $09CB with 3 when allocating a charged
shot trail. The Heart Tank shot reserves its slot at 265 and draws from
the RNG at 268, 272, 276 and 280. The wall dust check uses $09CC instead.

The earlier slide at 223 in the climb follows an emitted shot. It leaves
+$59 clear. The [interruption tests](../../../XSharp.Tests/X3InterruptedArmTests.cs)
also cover allocation failure after the debit, a branch absent from these
recordings.

### X3 ground transitions

- Heart Tank 395–400 shows the dash button released and pressed again.
  The new edge at 397 arrives in action $20. $04:A93F accepts grounded
  actions $00, $02, $04 and $0A. $04:A95B accepts air actions $06 and $08.
  Both reject $20 before $04:8B30 advances recovery. Left at 399
  requests walking. The next update moves at −376 while dash is held.
- X stops walking at Heart Tank 408, climb 773 and
  neons-to-heart 630. $00/00 keeps the last walk image and sets +$4F to
  ten. The first $00/02 shows the full 80 ticks of the first stand cell.
  Only the following idle visit decrements +$4F.

### X3 climb

- At 457 the slide requests fall with stored screen velocity (−256, 512).
  At 458, $04:84F0 loads zero speeds from $06:B28A and $06:B28C.
  $04:8505 selects the firing fall row before the new jump reaches the
  wall check. The request displays image $22 with four ticks remaining.
  The kick image replaces it at 459. Kicks from an active fall keep
  the previous fall cell and velocity.
- At 769 the stationary Gravity Well platform $37 at (1080, 896) sets
  +$2C bit 2. X stands over empty terrain. $04:82F8 tests the combined
  support flags at +$5E. The idle request and turn keep support, so
  walking at 776 resumes without another landing. The
  [platform test](../../../XSharp.Tests/X3StationarySupportIdleTests.cs)
  replays the controls on a translated platform through the jump at 780.
- The body capsule posts $1E at 920 via $13:C173 and $04:D1CA. The
  inactive blink selector +$82 stays at $06. At 921 X enters the
  capsule's wait animation with VX 885 still stored. X remains at
  (1200, 671) in integer coordinates through the end of the movie.
  The camera pans from Y 556 to 512. At 1313 the hologram requests
  release. At 1314 X returns to idle with zero velocity and the camera
  starts moving back. $04:82F4 selects a fresh 80-tick idle cell.
  The recording ends before X acquires the armor.

### Weapon allocation after a saved start

With original object slots enabled, X2 and X3 each own nine $40-byte
weapon records at $10D8..$1317. The allocator tests word +$00 for zero.
The two coordinate words start at +$05 and +$08. Each has a fractional
byte immediately before it. A new shot inherits the **free record's**
fractions, even when the player's position and facing have changed.

~~~asm
00:DB02  REP #$30          ; X2, 16-bit first-free search
00:DB04  LDX #$10D8
00:DB07  LDA $0000,X
00:DB0A  BEQ $DAFF         ; X is the free record
07:8978  JSL $01892B       ; charged Spin Wheel, parent only
01:8955  STA $05           ; gun X word, preserves +$04
01:895E  STA $08           ; gun Y word, preserves +$07
07:8A1F  JSL $00DB02       ; repeat for children numbered 8 down to 1
07:8A48  STA $0005,X       ; parent integer X plus child offset
07:8A51  STA $0008,X       ; parent integer Y plus child offset
02:D8C6  LDX #$10D8        ; X3, separate address space
02:D8C9  LDA $0000,X
01:8BFE  STA $0008,X       ; X3 gun Y word after looking up the player image
01:8C1C  STA $0005,X       ; X3 gun X word after applying facing
~~~

In Moth the free first record contains ($40,$10) at sample zero.
The parent at 267 appears at (1390.25,896.0625) and consumes two units.
It can hit at 268 and draws at 269. Sample 281 allocates the other eight
records. Sample 282 repeats this task. The smoke test checks addresses,
subpixel positions, speeds, contact state, visibility, image, script and
countdown for each actor. At 283 the player and weapons have advanced
but camera X is still 1250. At 284 the camera writes 1253 without a
new player update. The comparison stops before this split task.

X3's first free X fractions are $58 in Frost Shield, $68 in Tornado Fang
and $98 in both of the Catfish recordings above. The new actors still
have these values at samples 168, 276, 265 and 107 respectively. These
observations concern allocation only. Partial import skips occupied source
records and existing destination owners. It never reserves a phantom shot.

### Arm emission and return to falling

Catfish (climbing to body armor) requests the airborne first shot at
sample 100. Player images $5B..$5E override the ordinary falling row.
At 107, image $5D uses the left-facing offset (−24,−3). X has moved
from (1098,1661) to (1095,1660) in integer pixels. The shot at $10D8
therefore starts at (1071 + 152/256,1657). The three satellites are
already present at $1118/$1158/$1198 in order 3,2,1. Each inherits its
own record's fractions. The first motion step occurs at 108.

~~~asm
01:C124  JSL $018B99      ; resolve the gun using the integrated player coordinates
01:C14B  LDY #$0003       ; first satellite number
01:C14E  JSL $02D8C4      ; reserve from the same nine records
01:C152  BNE $C17F        ; no room for another satellite
01:C154  INC $0000,X
01:C157  LDA #$1D         ; same weapon, variant at +$0B
01:C15C  TYA
01:C15D  STA $000B,X
01:C16C  TDC
01:C16D  STA $000C,X      ; link back to the core
01:C170  LDA $05
01:C172  STA $0005,X
01:C175  LDA $08
01:C177  STA $0008,X
01:C17C  DEY
01:C17D  BNE $C14E
~~~

The charged arm's end flag arrives with the final image. The next
update requests fall without integrating movement. The subsequent
fall entry consumes bit 2 of player +$87 and starts the last falling
cell directly. Both arm shots take this path. Samples 245–247 of
the X2 and X3 Neon Jump fixtures show image $5E, then $5E with
action $08/00, then $1B with three ticks remaining. Catfish repeats
this sequence at samples 120–122. The falling loop takes four ticks.

~~~asm
04:99CC  LDA #$04         ; X3 first shot, also $04:9B0F for second
04:99CE  TSB $87
04:99D0  JSR $9CF7        ; clear the action lock at +$7E
04:99D3  JMP $A75B        ; request $08, leave the outgoing image
04:84EA  LDA #$04
04:84EC  BIT $87
04:84EE  BNE $84F5        ; bypass normal fall speed initialization
04:84F5  LDA #$04
04:84F7  TRB $87
04:84F9  LDA #$57
04:84FB  JSR $B8F4        ; $3F:CF2A, four ticks, image $1B
08:AED4  LDA #$04         ; X2 first shot, also $08:B014 for second
08:AED6  TSB $87
08:AED8  JSR $B0A7
08:AEDB  JMP $BA25        ; request $08
08:98BA  LDA #$04
08:98BC  TRB $87
08:98BE  LDA #$4F
08:98C0  JSR $C65A        ; $2F:A530, four ticks, image $1B
~~~

The two Catfish heart-route gestures (339-406 and 495-562) and both
climb windows (187-215 and 791-835) preserve player +$50 at $FF and
+$6F at $50. The airborne arm controllers $4E and $50 own their poses
without starting a regular weapon timer. On the second heart-route
shot, 551 still shows $62/$FF. At 552 the player selects $3F:CF2A
with image $1B and three ticks. Reusing the ordinary shooting flag
would select $24 instead when the shot starts with a fresh counter.
The interruption path that fires on wall contact has its own timer.

### X3 second shot during ascent

In Catfish (climbing to body armor), the carrier retires at 196. Three
satellites remain active. X requests the second shot at 205 ($50/00),
retaining image $56. At 206 the script enters $CDB4 with image $5F.
Slot $10D8 is reused for weapon $03 at 214. Its fractional X remains
$A0. Only after initialization should the script and hitbox be compared.
The launch animation follows the gun before independent flight starts.
The previous occupant's speed bytes are still present during this interval.

At 215, X is at integer position (847,1591). With $0A8E clear, both
$61 and $62 index $3A in the image table at $39:9000. The signed pair
at $39:9064 + $3A is ($FD,$E8). Facing right therefore puts the shot
at (871.625,1588). The ordinary falling row would give (872.625,1585).

~~~asm
01:8BD5  LDA $09EF       ; image owned by the current player script
01:8BD8  AND #$007F
01:8BDB  TAY
01:8BDC  LDA [$10],Y     ; image to offset-pair index, zero rejects
01:8BE7  LDA [$14],Y     ; signed vertical displacement
01:8BFB  ADC $09E0       ; after sign extension, unless Y is locked
01:8BFE  STA $0008,X     ; integer Y only
01:8C01  INY
01:8C02  LDA [$14],Y     ; signed horizontal displacement
01:8C0F  BIT $0010,X     ; bit 6 selects negation
01:8C19  ADC $09DD
01:8C1C  STA $0005,X     ; integer X only
~~~

The hit on enemy $16 at 222 changes the second shot to routine $06.
At 223 X switches from $50/02 to $12/00 but keeps image $62 for this
update. At 224 the slide selects $27 and requests a fall. X requests
another slide at 226, this time retaining the ordinary air image $19.
The last two satellites retire at 227. The second shot leaves the
viewport at 244. The allocated slot keeps its script and collision
metadata but loses its draw request until removal at 246.

Both airborne arm controllers check the previous wall contact before
advancing their animation. X2 jumps from $08:AEA0 and $08:AFF2 to
$08:BA57. X3 jumps from $04:9998 and $04:9AED to $04:A78D. The
corresponding transition leaves the script and image untouched.

~~~asm
08:BA5F  LDA #$12        ; X2 wall slide
08:BA61  JMP $C664
08:C664  STA $02         ; player action
08:C666  STZ $03         ; entry pending
08:C668  RTS
04:A795  LDA #$12        ; X3 wall slide
04:A797  JMP $B900
04:B900  STA $02
04:B902  STZ $03
04:B904  RTS
~~~

### X3 common impact against successive receivers

In Catfish (climbing to body armor) at sample 172, the $1D core hits
enemy $0B (receiver $05, 5 HP). The enemy enters its death routine.
Shot +$01 changes to $06 while +$30 stays zero. The common routine
distinguishes a kill from a hit on a surviving target. The former
allows further receivers in this collision pass. The latter consumes
the contact immediately. Each shot still runs its own $06 handler
on its next update.

~~~asm
04:CB90  LDA $0030,X     ; weapon slot selected in the receiver scan
04:CB93  BNE $CBB3       ; skip a consumed shot
04:CF38  LDA $27         ; receiver HP
04:CF3A  AND #$7F
04:CF3C  SEC
04:CF3D  SBC $E4A5,Y     ; damage column
04:CF40  BMI $CF5C       ; overkill
04:CF42  BEQ $CF5C       ; exact kill
04:CF44  STA $27
04:CF4C  LDA #$08        ; surviving receiver
04:CF4E  STA $0001,X
04:CF51  STZ $0002,X
04:CF54  STZ $0003,X
04:CF57  INC $0030,X     ; suppress another hit
04:CF5A  BRA $CF6A
04:CF5C  STZ $27
04:CF5E  LDA #$06
04:CF60  STA $0001,X     ; leave +$30 unchanged
~~~

### Air steering, wall requests and dash recovery

The Catfish climb at 183 clears left input while rising (VX −376 to
zero). The heart route at 107 clears right input while falling (VX
885 to zero). Both use the current +$37. Keeping the previous sample
for horizontal input incorrectly integrates one more displacement.

~~~asm
04:8497  STZ $1A         ; ascent, A8
04:8499  STZ $1B
04:849B  STZ $1F
04:849D  JSR $AFA6
04:858A  REP #$20        ; fall, A16
04:858C  STZ $1A
04:858E  JSR $AFA6
04:AFA9  JSR $A62A       ; low two bits of +$37 set facing at +$69
04:AFAC  BEQ $AFBC       ; neither direction, keep zero
04:AFB0  LDA $5C
04:AFB2  BIT $68         ; V reflects +$69 bit 6
04:AFB4  BVS $AFBA
04:AFB6  EOR #$FFFF
04:AFB9  INC A
04:AFBA  STA $1A
~~~

Catfish heart sample 64 requests wall action $12/00 with the outgoing
fall image $1A. At $3F:D020 the wall script uses three six-tick cells
($27, $28, $29). Entry consumes one tick. At sample 70 the second
cell flips the body. The shared atlas already includes that turn.
Use the wall side to mirror the base and all equipped layers together.
Sample 75 requests $08/00 with image $28, then 76 enters $19.

#### Wall jump and apex

The X2 and X3 players use the same offsets relative to $09D8. The
action and step are at +$02/+03, the remaining ticks at +$13,
the little-endian script pointer at +$14 and the image at +$17.
Elapsed steps below count player updates, skipping repeated $09CB.

~~~asm
; X2             X3              Both test the velocity before gravity
08:9868 LDA $1D  04:84A0 LDA $1D ; high byte of signed vertical speed
08:986A BPL +6   04:84A2 BPL +6  ; nonnegative can continue the ascent
08:986C JSR $BA25 04:84A4 JSR $A75B ; otherwise request fall or wall
08:986F JMP $98A2 04:84A7 JMP $84DA ; then apply motion

; Action $10 starts with the previous pose. On the next update
08:9AC4 LDA #$1B 04:8876 LDA #$22 ; wall jump row
08:9AC6 CLC      04:8878 CLC
08:9AC7 ADC $6F  04:8879 ADC $6F  ; arm state selects the variant
08:9AC9 JSR $C65A 04:887B JSR $B8F4 ; set image and advance script

08:9B70 DEC $4E  04:8922 DEC $4E ; movement lock
08:9B72 BNE +26  04:8924 BNE +26
08:9B74 LDA $37  04:8926 LDA $37
08:9B76 BIT #$80 04:8928 BIT #$80 ; still holding jump
08:9B78 BEQ +17  04:892A BEQ +17 ; release takes the fall path
08:9B7A LDA #$06 04:892C LDA #$06 ; switch to rising action
08:9B7C STA $02  04:892E STA $02
08:9B7E LDA #$02 04:8930 LDA #$02
08:9B80 STA $03  04:8932 STA $03
08:9B82 LDA #$03 04:8934 LDA #$03 ; resume at the rise row
~~~

X2 $2F:A5EE and X3 $3F:D018 select $2A then $2B. The firing
versions at $2F:A601 and $3F:D02B select $2F then $30. Both
start with three ticks remaining, count down to one, then hold
$FF across the impulse ($10/02 to $10/04) before decrementing.
The held jump returns to $06/02 with four ticks on $19 or $22.
`WallKickCaptureTests` checks 626 active image and timer pairs in
53 requests across nine movies. One request is interrupted and
another restarts. The other 51 reach the rising row.

In Catfish climbing, the wall jump request at 230 still shows $27.
The impulse retains $FF at 234 and 235 and the rise starts at 247.
At 312 vertical speed changes from -19 to +45 subpixels in the
engine's downward-positive coordinates. The player still rises on
that update. Sample 313 requests $12/00 and 314 shows $27.
Sample 319 requests another jump with $28 facing away from the wall.

All twelve observed dash recovery exits into fall in the eleven X2/X3
capture files set bit 2 of +$87. This selects the same final fall cell
as an airborne arm shot. In Catfish heart the outgoing dash is visible
at 94, then image $1B starts at 95 with three ticks left.

~~~asm
08:9E0C  LDA #$04         ; X2 horizontal
08:9E0E  TSB $87
08:9E10  JMP $BA25
04:8BB5  LDA #$04         ; X3 horizontal
04:8BB7  TSB $87
04:8BB9  JMP $A75B
04:8BF2  LDA #$04         ; X3 vertical
04:8BF4  TSB $87
04:8BF6  JMP $A75B
~~~

### X2 jump release under the magnetic field

At Moth samples 161, 231 and 278 on the way to the capsule, and 1216 in
the capsule movie, the player changes from action $06 to $08. Signed
ascending speeds in +$1C are 915, 1011, 1235 and 499 subpixels per tick.
All four releases produce −64 immediately while +$1E reads 32 at the
sample boundary. The next speed is −96. The stage field runs after
player integration. The captured gravity is the next step's value.

~~~asm
08:9872  LDA $37          ; mapped buttons, high byte
08:9874  BIT #$80         ; jump held
08:9876  BNE $987E
08:9878  JSR $BA25        ; request action $08, substate $00
08:987B  JMP $98A2        ; dispatch fall in this same update
08:98A2  LDX $03
08:98A4  JMP ($98A7,X)    ; $98AB for entry, $98CD for continuation
08:98AB  LDA #$02
08:98AD  STA $03
08:98AF  LDA #$04
08:98B1  BIT $87
08:98B3  BNE $98BA        ; exceptional pose bypasses initialization
08:98B5  JSR $BE74

08:BE74  LDA $02          ; action number
08:BE76  STA $0000
08:BE79  ASL A
08:BE7A  CLC
08:BE7B  ADC $0000
08:BE7E  TAX              ; byte index 3 * $08 = $18
08:BE7F  REP #$20
08:BE8E  LDA $AE5F,X      ; $06:AE77 initial signed vertical speed
08:BE91  STA $1C
08:BE93  SEP #$20
08:BE95  LDA $AE61,X      ; $06:AE79 initial gravity
08:BE98  STA $1E
06:AE75  .word $0000,$0000 ; base horizontal and vertical speeds
06:AE79  .byte $40,$00     ; gravity and horizontal acceleration
08:C61A  JSL $00D919       ; integrate before displacement
~~~

The regression cases include these four observed releases. The stronger
field (128), sustained jumps, existing falls and unchanged X1/X3 policies
are additional implementation tests, separate from the captured cases.

### X3 ground control while charging

The player direct page is $09D8. The primary and secondary actions are
+$02/+$03. The image at +$17 can still belong to the preceding action.
Horizontal velocity at +$1A is signed in 1/256 pixel units, +$4E counts
pre-walk ticks, +$4F selects fast resume, +$5C holds the speed magnitude
and +$5E contains the side and support bits. Selected X3 US paths follow.

~~~asm
04:8207  JSR $AB61        ; service charge before the ground action
04:8322  LDA $4F
04:8324  BEQ $8328
04:8326  DEC $4F          ; 1 becomes 0 before testing the direction
04:8328  JSR $A62A        ; left/right selects facing at +$69
04:832B  BEQ $8341
04:832D  JSL $04C9E3      ; test the previous side
04:8331  BCS $8341
04:8333  LDA #$02
04:8335  JSR $B900        ; request pre-walk
04:8338  LDA $4F
04:833A  BEQ $8341
04:833C  LDA #$04
04:833E  JMP $B900        ; resume full walk when time remains

04:83D2  DEC $4E
04:83D4  BNE $83DB
04:83D6  LDA #$04
04:83D8  JMP $B900        ; keep the previous speed and image
04:83DB  JSR $B862        ; only integrate while the timer is nonzero
04:B900  STA $02
04:B902  STZ $03
04:B904  RTS

04:842A  STZ $4F          ; walking into a wall cancels fast resume
04:842C  JMP $A6EA
04:8438  JSR $A62A        ; walking on supported ground
04:843B  BNE $8444
04:843D  LDA #$0A
04:843F  STA $4F          ; release instead renews fast resume
04:8441  JMP $A6EA

04:8A81  LDA $5E
04:8A83  BIT #$04
04:8A85  BNE $8A8D
04:8A87  JSR $B645        ; restore the standing collision descriptor
04:8A8A  JMP $A75B        ; request fall after charge already advanced
~~~

Catfish heart samples 21 and 26 request pre-walk and walk to the right.
Climb samples 25 and 30 do so to the left. The last pre-walk update keeps
speed ±$0100 with no X displacement. The next action uses $04:83EC and
$04:B905 to select $0178. The 11 capture streams include 34 pre-walk to
walk requests with the previous image retained, 28 with $51 and six
with $31. Heart samples 56–58 advance the charge counter 159, 160, 161.
The middle update has action $08/00 with the outgoing dash image.

### Held special weapons

The two bytes at player +$8E/+$8F also mark the strength of a held
special. Both become 1 at counter $8C and 2 at $C8. Weapon +$33 selects
the release route. When nonzero, consuming a charge clears both bytes
even if the current action rejects the shot. The second-shot sound
requires an empty first byte and a live second shot or saber. Holding a
special with two equal markers never meets that condition.

~~~asm
08:BCC8  LDA #$01         ; X2 phase $08, counter $8C
08:BCCA  STA $8E
08:BCCC  STA $8F
08:BD08  LDA #$0A         ; counter $C8, leave the blink selector intact
08:BD0A  STA $58
08:BD0C  LDA #$02
08:BD0E  STA $8E
08:BD10  STA $8F
08:BD5D  LDA $33          ; select the release path
08:BD5F  BEQ $BD78        ; buster
08:BD61  STZ $5B          ; stop charge effects
08:BD63  STZ $5A
08:BD65  STZ $8F
08:BD67  JSR $BD79        ; validate the outgoing action
08:BD72  STZ $8E          ; reached even on a denied shot
08:BD74  STZ $58

04:AD08  LDA #$02         ; X3 phase $0A, counter $C8
04:AD0A  STA $8E
04:AD0C  STA $8F
04:AD0E  LDA $B6
04:AD10  BNE $AD1B
04:AD12  LDA $33
04:AD14  BNE $AD27        ; special keeps $0C/$0E from phase $08
04:ADAC  LDA $33          ; release
04:ADAE  BEQ $ADC9
04:ADB0  STZ $5B
04:ADB2  STZ $5A
04:ADB4  STZ $8F
04:ADB6  STZ $B7          ; also discard the saber marker
04:ADB8  JSR $ADCA
04:ADC3  STZ $8E
04:ADC5  STZ $58

04:B06E  JSR $B0C5        ; after shoulder selection
04:B0C5  LDA $33
04:B0C7  BEQ $B0D5        ; buster, test charge counter against $C9
04:B0C9  CMP #$12
04:B0CB  BEQ $B0FB        ; Hyper Charge clears the held state
04:B0CD  STZ $B7
04:B0CF  LDA #$0C
04:B0D1  STA $82          ; the +$5A timer survives special selection

04:AB67  JSR $AF13        ; update palette first
04:AB6A  LDA $7D
04:AB6C  BNE $AB60        ; charged shot gate
04:ABAC  LDA $6E
04:ABAE  BNE $AB60        ; control lock skips the phase dispatcher
04:AF13  LDA $5B
04:AF15  BEQ $AF42
04:AF17  DEC $5A
04:AF19  BNE $AF42
04:AF1B  LDA #$02
04:AF1D  STA $5A
04:AF3C  LDA $82          ; after palette upload
04:AF3E  EOR #$02
04:AF40  STA $82
~~~

In Frost Shield, samples 881–883 go through 199, 200 and 201. The
selector at +$82 cycles $0C, $0C, $0E. Changing to another special at
996 resets $0E to $0C. Returning to the buster at 997 selects $04
and the expiring timer changes it to $06 on the same update. Samples
4364–4368 freeze counter 149 while the palette keeps advancing. The X2
counter stays at 200 until release. These observations cover special to
special transfers and the return to the buster. The customizable
buster-to-special transfer policy remains separate.

`SpecialChargeCaptureTests` uses six Frost Shield and six Moth intervals
from the two capture roots. Only the first sample supplies the controller
state. Subsequent comparisons use the gameplay clock, mapped buttons,
weapon selection and previous control gates (+$6E and +$7D).
The 1,358 intervals include three repeated gameplay clocks, five
control-locked updates and eleven releases. This checks the charge
controller in isolation. The complete
player and camera check above starts at movie sample zero.

## X2 buster launch and contact boundaries

Count allocation as visit 0. In the USA ID 01 handler at `$01:865D`,
visit 9 sees the marker at +$0F, advances to state 2/substate 0 and
still publishes `$06:B5EA` for the current collision pass. Facing right
the center is six pixels forward and the half extents are 19 by 9.
On visit 10 the load at `$01:86FE` selects `$06:B5EE`, moves six pixels
and uses +5 with half extents 22 by 12. Entity mirrors the local box
exactly once. Exercise both directions in the ordinary and equipped-arm
adapters, including the sequence selected on each side of the marker.

ID 03 enters flight without moving on visit 6. The return through
`$01:8B09` still reaches the bounds test at `$00:D859`. The accepted
integer range relative to the camera is [-32,287] by [-16,239].
With X=125.5 and camera X=157 the next update reaches 133.5. With camera
X=158 visit 6 schedules routine 8/state 4 and visit 7 removes the shot.
`X2BusterControlTests` checks the four edges and `PlayerX2ArmFiringTests`
checks the world-space contacts. These are targeted checks, independent
of whole-movie agreement.

### Charged images on the X2 adapters

The two X2 controller adapters use the image byte (+$17, low seven bits)
as a direct frame index. The 12 entries of each sheet include the firing,
flight, hit and stationary reflected burst images. Allocation returns at
`$01:86A8` or `$01:8AFD` before the first draw request. Culling disables
display on the rejection visit, before the next dispatch releases the slot.

The normal engine path shares the controller for IDs 01 and 03 with the
first equipped-arm shot, even if the optional X2 module is absent. The
ordinary shots reserve the basic projectile slot and request sounds 04
and 05. The stored shot keeps sound 06. Capture direction and pose when
requesting a shot. During preparation, update the integer X word from
the moving player and retain launch Y and the slot fractions. A mixed
physics profile without an X2 pose uses the signed muzzle displacement
at request time. That fallback is XSharp-specific.

`--buster-profile` checks both unarmored sequences in a loaded map,
then compares four further updates across a save and restore. The
heavy Cannon Driver test places the player at firing distance and lets
the semi-charge controller deliver the hit.

| Group | Frame pointer list | Tile directory | Scripts in selector order |
| --- | --- | --- | --- |
| $0E | $0D:86C0 | $05:9BFC | $2F:B9EA, B9FB, BA09, BA17 |
| $9E | $0D:B057 | $05:9CC1 | $2F:D5AE, D5B9, D5C4, D5D2 |

Read a long pointer at `$0D:8000 + 3 * group`, then one per image.
Each list starts with a count followed by four-byte records (attributes,
signed X, signed Y, tile). Bit 5 selects a 16-pixel square. Starting at
the directory plus its image-relative word, read the number of 16-byte
units, long source and destination VRAM word. Zero keeps the preceding
upload. Destination bit 15 ends the list. Use the low 15 bits relative
to VRAM word $6000. In particular, visit image 4 or 5 before 6 on $0E
to retain the second tile in the lower row of the 16-pixel square.
Apply tile flips and mirror the left-facing assembly about the gun origin.
Use color indices 1–14 from $05:B160, expanding each component by a left
shift of three. Index zero is transparent.

`X2BusterArtSmoke` hashes each loaded crop against that reference, including
the signed left and top, width and height as four bytes, followed by RGBA
in row order with transparent pixels normalized to zero. The source atlas
is unchanged. The 38 × 16 flight cell and the 14 × 20 impact cell come
from another color row and use an indexed palette at load time. The arm
fixture compares the image actually selected during the shot. This does
not cover whole-screen composition, priority or simultaneous DMA requests.

## Neon Jump launch

Run the MovieNeonLaunchMatchesMothAndCatfish tests against neons.csv.
The six windows now include the preceding dash, the complete air shot
or its interruption, and the next dash or wall kick. The player test uses
the corresponding physics profile and arm and leg equipment. It sets up
the dash axis and stored charge, aligns position and speed once, then checks
motion, action and the firing script pointer and timer. Catfish uses the
packaged foreground for collision. Moth uses an isolated free-flight probe.
This test does not measure entry into the dash or whole-scene parity.

| Movie | Release ($4E) | Press ($50) |
| --- | --- | --- |
| Moth Stage (begin with neons) | 428 | 474 |
| Catfish Stage (neons to heart tank) | 380 | 535 |
| Catfish Stage (climbing to body armor) | | 205, 832 |

From horizontal ($54) and vertical ($68) air dash, both actions set upward
speed to 1363 without moving. Release applies gravity and moves by 1299 on
the next tick. Press retains the position and speed through $50/02 for
one more tick before moving. Frame 206 keeps VX=-885 with left released,
then frame 207 applies right input at VX=376.

The Moth windows cover 427..461 and 473..509. At 484 and 491 the task
counter stays stationary. The extractor rejects a held sample if either
the input or player record changed. The isolated movement check compares
each repeated sample without a second physics tick. This also applies
at 237, 239, 242, 245 and 249 on the Catfish body route. Across all
six windows the test reads 213 samples including six initial states
and seven repeats. It executes 200 player updates. It does not modify
BK2 playback or predict interrupt timing. Continuous input playback
is still checked through 483 for the neons opening.

### Catfish arm and wall transitions

The X3 US first-shot entry at $04:9417 calls $04:A63C before selecting
the script. The stored shot at $04:948C retains the incoming sheet.
Both upward dash sheets ($33 and $34) point at $3F:D09E. Selector $36
therefore reads the first triple 03 03 05 at $3F:D162. $04:986B
saves phase 3 from the flags in +90. The air entry at $04:99FF
restores the player sheet and selects $49 + 3 at $3F:CDBD.
A horizontal dash starts with phase 0 at $3F:CDF3 and continues
at $3F:CDB4. The vertical press reaches firing phase $43 earlier.

- The heart route covers 379..406 and 534..562. Jump release at 402
  clears upward speed before the animation-end branch. The second shot
  at 535 uses the short script and returns to fall at 551 with signed
  screen VY -467. Its next upward dash begins at 562.
- The body route covers 204..257 and 831..860. On the horizontal path
  the right sweep at 222 marks +2B with material $3B. $04:9AD9 reads
  the previous side bit at +5E, checks held direction and excludes $36.
  $04:A78D enters slide at 223 with no movement, even on ascent.
  The corresponding first-shot branch is $04:9984. X2 checks the same
  conditions at $08:AE8C and $08:AFDE.
- At 224 the X3 slide reads VX 256 and screen VY 512 from $06:B2A8
  via $04:AF67. The stationary transition has cleared contact, so
  $04:89E5 requests fall. At 225 the fall controller moves again.
  X slides at 226 and kicks at 230. $04:887E prepares the impulse
  at 235 and movement begins at 236. $04:8896 sets +4E to eight.
  On the eighth active update, $04:8922 decrements it to zero and
  returns to $06.02 without integrating motion. At 247 X retains
  VX -376 and VY -915. Air control reverses VX to +376 at 248.
  Jump release at 253 transitions to fall. The next kick starts at
  257. The second vertical press at 832 returns to fall at 848,
  followed by an upward dash at 860.

## Charged Tornado Fang

The two intervals in charged-drill.csv cover 484 consecutive actor samples
across two uses in Tornado Fang.bk2. The test feeds recorded Shot, facing
and player image to the controller. It compares attachment, pose, age,
graphics and contact counters, energy, removal and the integer coordinates
of the attached drill. See the attachment sampling rules below.

* Shot starts on frame 643. Phase 8 on 783 allows deployment on 784
  ($04:8051 calls $04:B7C5 before charging). The first captured frame
  already has age 1. Initialization at $01:BE69 ends with a jump from
  $01:BEAA to $02:D636 for visibility. The intervening dispatch order
  has not been traced. Energy stays at 6144 until frame 847. Debits
  repeat every 64 updates through 1167. Release selects routine 10 on 1202.
* In all 484 captured updates the slot at $10D8 retains fractional
  coordinates (168, 0) for the first launch and (88, 0) for the second,
  in units of 1/256 pixel. $01:BF62 copies integer words. The recorded
  +20 word equals $BAEE + 4 times (pose minus 12) and +3A matches the
  uploads column throughout both clips.
* On the right wall, images 44 (855–859), 40 (860–865) and 41 (866)
  produce poses 12, 13 and 15. Facing reverses on 860. X descends two
  pixels per update on 863–866. Contact at $01:BFC4 sets player +77,
  suppressing descent on the following update ($04:8A19) and slide dust
  ($04:B3D6). The integration test starts at 852 on a translated
  solid-wall fixture. It checks contact at 853, preserves the last
  falling displacement and speed at 854, and checks the drill for
  27 slide updates with both available and exhausted effect pools.
* The second press on 1679 deploys on 1820 with 512 units. Frame 1883
  consumes the remaining energy. Frame 1884 retires the actor with Shot
  still held. Neither interval enters the separate $01:BF1B arc.

### Charged drill cancellation and slot lifetime

Two different dispatches control vertical dash interactions in X3 USA.
$04:8051 calls $04:B7C5 before the player action handler. A new drill
request during $68 or $6A calls $04:A75B to enter $08. Ordinary fall
entry $04:84DA reads zero velocities and gravity $40 from $06:B28A.
The first firing image is 34. In the opposite order, an already
attached drill checks $01:AF4A during weapon dispatch and stops if X
has entered either vertical dash state. Horizontal dash $54/$56
does not take this branch.

$01:AF5D checks energy, actions $2C and $1E, and held Shot before
$01:BEB4 increments the drill age. The ladder handler $04:9F51
belongs to $2A. Its firing image 74 has a valid drill offset
(+15, -6 for right). The ladder transition rows at $3F:CE50,
$3F:CE58 and $3F:CE63 contain images 67, 72 or 73 with zero entries
in $39:90A0. That failure path goes through $01:BF62 **after** the
64-update sustain check. The previous gun coordinates and graphics
clock survive both paths.

The original memory samples for slot $10D8 show the following sequence.
The first triplet covers release and the second covers depleted energy.

| Frames | Slot +00 | Routine +01 | Draw flags +0E | Player $0A55 |
| --- | --- | --- | --- | --- |
| 1201, 1883 | 01 | 02 | 81 | 01 |
| 1202, 1884 | 01 | 0A | 01 | 01 |
| 1203, 1885 | 00 | 00 | 00 | 00 |

$01:BEEE requests cleanup. $01:BF52 releases the slot on the next
dispatch. XSharp disables contact and drawing at the request and keeps
the entity until cleanup. X3MovieProjectileTests checks both triplets
when XSHARP_TEST_X3_CAPTURES is provided. TornadoFangIntegrationTests
and LevelSmoke check the engine separately. The dash and ladder cases
are source-based regressions. These clips do not exercise those cases
or prove parity of the full stage.

## Frost Shield launches and fragments

`frost-launches.csv` covers ten regular and five charged launches.
It records the player pose, facing, position, previous slot fractions,
weapon ID and resulting position in 1/256 pixel units. The tests use the
captured pose and prior slot state to check the first weapon update.
`frost-fragments.csv` covers all 544 live samples of the four fragments
at each of frames 291 and 3166. See the [Frost Shield notes](../x3-frost-shield/README.md)
for camera, slot and RNG inputs.

## Charged Frost Shield

charged-shield.csv covers five dry uses of actor $16 at $10D8 in Frost
Shield.bk2 (1,679 samples). The extraction checks that $0A82 agrees with
the count of live $37 effects in all forty slots on every sample. Each
actor update sees the preceding sample's fragment count because the effects
run later. The test supplies player image, facing, contact response and
update eligibility. It compares the controller routine, phase, animation
image and remaining time, visibility, timer and slot lifetime.

| Release | Shatter | Removal phase 1 | Cause |
| --- | --- | --- | --- |
| 2760 | 3166 | 3275 | Timer, child allocated |
| 3508 | 3561 | 3643 | Recoil image 51 |
| 3819 | 4117 | 4192 | Fall image 27 after steering |
| 4573 | 4976 | 5056 | Timer, child allocated |
| 5294 | 5385 | 5462 | Fall image 27 after full recovery |

The actor skips repeated $09CC ticks. The two additional holds at 3962–3970
and 4035–4043 come from HP recovery. Player +2A = F8 is incidental here.

### X3 health pickups and weapon scheduling

The Frost Shield capture has five $1F4F = 7F recovery windows starting at
349, 763, 3962, 4035 and 4363. The extractor records each through the first
free player update in `health-recovery.csv`. $01:D88B initializes item slot
$1518 offsets +26/+27 to four updates and two or eight HP. $01:D8C7 adds a
point to $09FF every fourth update up to $1FD2. The item releases $1F25 on
the following tick, after the player pass. The eight-point pickups at 763
and 4363 stop after just one point at the 22 HP cap.

$00:D957 dispatches ordinary shots ($10D8) before items, so those shots
see the prior $1F25. With $1F35 set the pool runs after items and sees
the current gate. The charged shield parent controls that ordering
($01:BAE4 / $01:BD36). In particular the ordinary shot runs on pickup
and misses the release tick, while a charged shield does the reverse.

`FrostMovieHealthPickupWindowsMatchEveryHpAndPlayerTick` drives the engine
screen clock, Player.Heal and a probe weapon through both scheduling paths.
The real Frost Shield integration checks which shot selects the late pass.
These tests inject pickup contact and check admission, not the full path
to each drop. X1/X2 retain their existing recovery timing. The player tests drive
the horizontal dash and recovery controllers independently of the trace.

### X3 enemy health drops and recovery dispatch

The X3 USA Frost Shield reference in [movies.json](movies.json) starts
with a free stage slot at $1518. At 291 the Crablaster's row-seven drop
writes the integer position (1952,1168). The slot retains Y fraction C4,
downward speed 110 and the earlier floor flag. The
[health handler](../native-code/x3/x3-shared-01d6cc.md) submits the first
pose at 292. At 293 it sets upward speed 757 and skips submission.
The apex at 307 retains the last 13 subpixels of downward travel. Contact
at 324 selects one more integration at 325. The grounded pose begins at
326, with Y 1179 + 170/256 and stored downward speed 990.

At 348 and 349, the player's integer X moves from 1939 to 1942. Distance
ten reaches the small pickup. [The recovery transaction](../native-code/x3/x3-sub-tanks.md)
keeps the slot until the first retirement pass at 359. The
[dispatcher](../native-code/x3/x3-actor-meta-capsule.md) samples the
projectile, item and enemy gates in that order, at $00:D9B1, $00:D9BE
and $00:D9CB. The [restricted passes](../native-code/x3/x3-actor-drill-waying.md)
can redraw a positive slot without running its controller.

| Frame | Left spark $1358 | Commander $0D98 | Camera X |
| --- | --- | --- | --- |
| 348 | 1856 + 10/256 | 1077 + 57/256 | 1811 |
| 349 | 1854 + 161/256 | 1077 + 57/256 | 1811 |
| 358 | 1854 + 161/256 | 1078 + 9/256 | 1814 |
| 359 | 1853 + 56/256 | 1078 + 217/256 | 1814 |

The spark column is X and the Commander column is Y. $00:DA08 reads the
new scroll gate after the item. The rotor can follow its owner on release
even while its own animation stays held.

`X3EnemyHealthDropTests.cs` checks launch, apex, landing, the first contact
and synthetic ceiling, capacity and timeout controls. It supplies the
reward size, prior slot bytes, a translated flat floor and the last two
player samples. `X3RecoveryDispatchTests.cs` isolates admission using positive
slots and the real recovery clock. These checks leave the reward roll,
negative-header exceptions, restricted redraw and whole-scene parity open.

## X3 arm shot history and slot ownership

Each non-root `$1D` shot can reserve two independent `$32` readers. The
[effect handler](../native-code/x3/x3-pool-f527-32.md) reads a shared
32-entry page at two delays. The slot keeps its own position fractions
when the handler replaces the integer coordinates. A read can be valid
without being submitted for drawing. A logical reader does not establish
which pixels appeared on screen.

`X3ArmOrbHistoryTests` checks the ring and its termination. With
`XSHARP_TEST_X3_CAPTURES` it also checks the following reference counts.

| Recording | Orbiter visits | Reader visits | Submitted | Retired |
|---|---:|---:|---:|---:|
| Catfish Stage (climbing to body armor) | 592 | 854 | 822 | 12 |
| Catfish Stage (neons to heart tank) | 263 | 361 | 344 | 6 |
| Frost Shield | 231 | 297 | 276 | 6 |

`movie_scene_arm_orb_x3.py` requires unique producer ownership, a valid
history page and a matching subtype before comparing positions, cursors,
selectors and submissions. The Catfish climb through sample 154 has 288
matched reader visits, including 273 submissions. At 155 the native
cursor stays at 120 while the autonomous replay advances to 128.
An interrupted task can retain transfer work, but a pending transfer
alone does not predict a wait. The paired-clock test checks the recorded
boundary independently of the autonomous replay.

Run `python -m unittest test_movie_scene_arm_orb_x3` in `tools/parity`.
Check the other two recordings independently. A matching selector and
cursor can accompany different position fractions or a different launch
position. Treat all of these as partial observations.

## Attachment sampling for charged X3 weapons

Both charged CSV files include requestedX/Y and actorX/Y in whole pixels.
The actor columns come directly from +05 and +08. The requested columns
are computed independently of the weapon, from the player slot at $09D8.
On fall $08/02 and slide $12, integrate the previous 24-bit position with
the current signed 8.8 velocities (+1A, +1C with positive Y pointing up)
before truncating. Other recorded poses use the current position because
entry, dash and recovery can retain velocity without applying it. This
rule is limited to these recordings.

Using the final player position everywhere would misplace the drill in
243 active samples and the shield in eight. For example, at Tornado Fang
855 the right wall resolves X to 1625 but the attachment samples 1626.
At Frost Shield 2772 the floor resolves Y to 1167 but the attachment
samples 1170. The controllers now compare integer world coordinates on
all 482 attached drill samples and all 1,679 shield samples, including
the stationary retirement interval of the latter.

The engine uses RequestedPhysicsOrigin after player integration. When the
weapon runs first, its physics pass translates the attachment by the
difference of the two floored player positions without stepping its clock.
Separate tests exercise both orders. The shared player atlas projects
walk, jump, ascent, fall, landing and ground dash frames to the native gun
tables. The trace supplies the original player image, so these checks do
not validate the entire XSharp player animation timeline or sprite pixels.

## Crablaster receivers

The same extractor writes crablaster.csv from the Tornado Fang capture.
It records expected contacts for drill slot 0 with body $0D58 and slots 1/2 with $0E18 for the
two stationary windows. The integration test uses the impact column only as an assertion.
The attached projectile at $1318 must have a live
routine and the matching parent pointer. See the [receiver checks](../x3-tornado-fang/README.md#crablaster-contact)
for the boundary between captured inputs and simulated state.

## Regular Tornado Fang launches

The movie extractor also generates `drill-launches.csv`. The nine launches
use player coordinates in 1/256 pixel units, image and facing at launch,
and fractional bytes from the preceding frame of the selected weapon slot.
The shot coordinates and variant are expected outputs. The launch tests
cover landing, standing, a split volley, walking left and ascent. The
Crablaster encounter tests cover the three pre-dash and dash launches.

The same extractor writes `crablaster-shell.csv` for the four shell
pieces at frames 1435 and 1510 of Tornado Fang and the four body
fragments at 1539. The facing columns use the native horizontal and
vertical flip bits. Positions and velocities
use 1/256 pixels, with positive vertical speed pointing up. Camera and
body positions are integer pixels. The seed column records the previous
frame's RNG and final records the breakup frame's RNG.

## Giant Dam opening, first combat and dash off the ledge

The US X3 capture for `Catfish Stage (begin).bk2` starts during decompression.
The saved player is uninitialized and its HP byte still belongs to the
previous scene. The importer requires stage 05, checkpoint 00 and either a
known decoder suspension or a valid READY cursor. Unknown transfer states
remain unsupported. Playback uses accepted input updates, independent of
video refresh rate. Frame zero is the initial WRAM snapshot.

| Updates | Evidence |
| --- | --- |
| 0–2 | Task $30 has returns $B49D, $A2BE and $9B3E on the $0136 stack. The call chain starts at $00:9B3C and enters $00:A2BC and $00:B47A. The $00:B730 decoder for resource $0A has $0337, $0104 and zero output bytes left at $FB. |
| 3–28 | $00:B1FC group 0 loads object pages $3F, $28, $11 and $C6. Their measured decode and upload budgets are 2+1, 4+3, 4+3 and 2+2 updates within the setup and completion sequence. |
| 29–37 | $00:9B44 subtracts 256 from camera Y. $00:9B5D fills 32 pixels per update from Y 2304 back to 2560. $00:E5CC installs the checkpoint position (384, 2560) and a collision delay of $18. |
| 38–74 | $00:84CA uses cue $2B at $06:8910. $06:8152 lists banks $4D, $4F, $51 and $5C. Transfers including the sequence use 6, 6, 18, 2 and 5 updates with acknowledgements. The importer models elapsed time only. |
| 75–239 | Effect $0A occupies $1CF8. Brightness starts at 1 and rises every other update to 15. $00:9C09 dispatches effects from 76 and the palette clocks run from 77. READY uses $3F:AAC4, sharing the X1 timing program. The visible flag first rises at 109. Phase 4 starts at 239. |
| 240–270 | $04:80FB dispatches state $22/00. $04:91F0 sets descent speed at 241. Movement starts at 242. X reaches Y 2719 at 261. $04:9216 reads the previous floor flags, entering $22/04 at 262 and idle at 270. |
| 271–278 | $04:AB4A skips charge while state $22 is active. Held fire first produces phase 2 at 271. The dash at 276 keeps $14/01 while the $3F:D03E image flags distinguish startup from active motion. |
| 279–301 | $04:8A7E jumps to $04:A6FE. $04:A74A retains speed $0375 at +$5C and loads the jump vector from $06:B284 via $04:AF67. State $06/00 sets VX zero and VY $0553 without moving. $06/02 starts motion and $3F:CF03 on the next update. Full walk calls $04:A6FE at $04:841C and enters $04:845C immediately instead. The jump switches to image $19 at 287. |
| 302, 362 | $04:84A0 and $04:84AA request fall on the first update that starts with downward velocity or a released jump button. $04:84E3 uses $06:B28A for gravity. The normal and firing fall scripts at $3F:CF24 and $3F:CFEC begin with the last ascent image. |
| 313–319 | $00:D98B runs player motion before the weapon pass at $00:DB9F. $01:8BD5 indexes the muzzle table with the low seven bits of $09EF. Firing image $24 adds (+23, -7) to the updated position. The first shot starts at (534, 2677). |
| 323, 376, 473 | $04:8517 consumes the latched floor bit in +$5E. $04:85C1 loads four landing ticks. A direction at $04:8602 can enter full walk immediately. Preserve subpixel Y on the preceding fall step. |
| 346–360 | The column reserves the Crablaster slot at 346. Routine 00 at $07:B6A1 initializes action 04 and timer 48 at 347 and returns at $07:B6DE. Routine 02 at $07:B714 scans weapons at $07:B72D. The hits reduce HP from 12 to 7 at 348 and to 2 at 349. The shell breaks at 350. The impact retires at 359 and $04:AB6A permits the charge counter to resume at 360. |
| 401, 502 | $04:8A99 tests continuation and $04:A7A8 requests post-dash without moving. $04:8B30..8B74 retains horizontal speed on the walk request. Walking starts on the next tick. |
| 444 | $04:A95B checks boots at $1FD1 bit $08. At speed $0375, $04:A97E requires the leg chip at $1FD7 bit $80 and an extra dash credit in +$C2. The high nibble of $1FD1 holds sub-tanks. All four Catfish starts and both weapon starts have $1FD1 = DA, $1FD6 = 2D, $1FD7 = 00. Arms and boots are installed without chips. |
| 530–532 | $04:8A6F checks jump before testing ground support. $04:8A81 restores the standing collision descriptor and requests fall without motion on loss of support. The first fall step at 531 retains horizontal speed $0375. |

During loading, $09CB advances independently of the held world. The
graphics transfer started at 27 finishes at 28. The bank and sequence
transfers started at 38 finish at 74. These account for 37 repeated task
counters during startup. The 241 accepted inputs before descent contain
204 new scans. $09CC begins advancing only on the two teleport setup
dispatches at 240 and 241. At 537 the two counters are $8D and $48.

Set `XSHARP_TEST_X3_OPENING` to the capture directory containing
`source.bk2` and `scene-memory.bin`. The unit test pins the WRAM hash and
checks the opening scheduler. The level regression compares input index,
camera, RNG, both running palette clocks and, after dispatch, player position,
velocity, movement state, charge and both camera limit sets through update 537. Updates 313–360
also compare the two projectiles and Crablaster's active controller.
The first remaining difference is at update 538. The native logic counter
at $09CC remains $48, with unchanged player, scroll, RNG and palette clocks.
Other low WRAM bytes change. The engine advances one gameplay update.
The test runs with and without original object slots. These are partial checks. The remaining
inputs, complete actor lifetimes, rendered pixels and audio still need
independent verification before this movie can enter the full parity suite.

## X3 camera limit transitions

The US X3 camera uses direct page $1E58. The mover follows X and clamps the
top-left scroll against $1E66..6C. The four routines at $00:E379, E3B9,
E3F9 and E43C then approach the requested limits at $1E6E, 70, 78 and 7E.
The positive scroll adjustment uses the current integer displacement of X
minus the previous coordinate ($09FA/$09FC) only when moving toward that
edge, plus $1E62 (two pixels). The opposite edges use the negative part.
The target comparison retains the subtraction carry just as in X2.
The camera follows within Y 96..128 and X 128 at native resolution.

| Opening update | Requested bottom | Effective bottom | Scroll Y |
| --- | ---: | ---: | ---: |
| 532 | 2560 | 2560 | 2560 |
| 533 | 2816 | 2560 | 2560 |
| 534 | 2816 | 2563 | 2560 |
| 535 | 2816 | 2566 | 2563 |
| 536 | 2816 | 2570 | 2566 |
| 537 | 2816 | 2574 | 2570 |

A room trigger writes after the camera pass. Capsule actor $4D runs earlier.
At update 920 of the climb to the body armor, $13:C179 saves the requested
words in $7F:F000..F007. $13:C1A3 pins them to (1024, 512) and the bottom
advances from 1536 to 554 with scroll Y still 556. $13:C1D4 compares the
current scroll with the previous one ($1E7A/$1E7C). The view reaches Y 512
at 942. At 1313 the hologram ($5C) restores the four saved requests at
$05:C9E6. The bottom advances to 514 immediately and the view follows at 1314.

Regenerate [camera-limits.csv](camera-limits.csv) with the same
`tools/parity/extract_x23_movie_checks.py` command used for the other
measurements. It keeps the first configured state, changed requests and
every unfinished transition in all four Catfish captures. The scene column
identifies activation (1) and restoration (2) by actor identity and state
transition. The isolated planner test checks 610 samples using measured
player and scroll coordinates. Only the separate level test generates the
player motion, requests and camera positions together from movie inputs.
No measured coordinates or capture timing enter the running level.

## Interrupt and gameplay clocks in X2

[The X2 clock report](x2-clock-summary.csv) covers all 4,717 inputs
from the five Moth captures. $08:8014 advances video ($09CF) and
$08:8032 sets the pending flag ($09CE). $00:8100 waits for that
flag before advancing the task counter ($09CB). The dispatcher
clears it at $00:8125 or $00:812B. Gameplay increments $09CC at
$00:CE8C. The counters can be sampled inside an ongoing task.

In the neons opening, 483 to 484 and 490 to 491 advance only the
video counter among those three counters. The former starts with
task 3 and return $963D on the stack at $013C, inside the action
dispatched at $00:963B. The latter already has task 2, delay 1 and
return $9640 at the yield via $00:815F. Both have zero input lag.
The burner opening has no such hold after player dispatch.

Across the five captures, 105 updates retain both task and gameplay
counters. All have zero input lag. Five start at the yield. At
114 to 115 on the way to the capsule even the preceding pending
flag is clear. During ten holds bytes within $09D8..$0A97 change.
Five holds also change the scroll range $1E5D..$1E61. Skipping an
entire engine update on each hold would lose these changes.
Set `XSHARP_TEST_X2_CAPTURES` to the capture root
and `XSHARP_TEST_ROM_X2` to the US ROM for the optional checks in
`test_x2_clock_summary.py`.

### Optional X2 timing for imported movies

LevelSandbox and LevelSmoke enable the X2 camera limit controller by default.
Existing `--native-camera-bounds` runs keep the controller. Use
`--legacy-camera-bounds` to compare immediate limits in isolation.
Run with the X2 player, physics and buster
profiles on X2/01 and `--original-object-slots` for the Moth checks.
From the console, supply a BK2 and its complete scene-memory stream.
For example, the command below selects 160 inputs and includes the
initial state in the comparison at sample zero.

~~~text
playdemo "source.bk2" partial --clock "scene-memory.bin" --inputs 160
~~~

Omitting `--inputs` requests the entire recording. Omitting `--clock`
uses the regular engine scheduler. The paired reader checks the initial
8192 bytes, recording length, per-input video/task counters and physical
pad readback across the entire file, including the unused tail of a
prefix. It retains only the timing decisions for the selected inputs.
It rejects a partial gameplay update within the selected interval
before changing the host. No prefix is selected implicitly.

| Moth recording | Accepted input range for timing | Repeated tasks after READY | First incomplete sample |
| --- | --- | --- | --- |
| begin with neons | 1–917 | 484, 491 | none |
| begin with burner | 1–797 | none | none |
| reaching the capsule | 1–283 | 105, 115, 282 | 284 |
| capsule | 1–823 | 737, 739 | 824 |
| slope jumps | 1–568 | none | none |

The capsule sequence owns the controller at samples 81–848, including
the handoff back to the player. During those 768 samples WRAM no longer
contains physical pad readback. The reader checks neutral handoffs
and the consistency of scripted held, previous and pressed words. It
reports the number of scripted samples in the selected interval. The
BK2 remains the source of physical inputs. For example, Giga Crush
demonstration inputs in WRAM include Left at 621–652, Up+Down at 685
and Shot at 702, matching the existing stage 1 walkout program.

~~~asm
08:8596  LDA $4212        ; wait for automatic controller polling
08:8599  LSR A
08:859A  BCS $8596
08:859C  REP #$30
08:859E  LDA $4218
08:85A1  LDA $1F63        ; controller ownership byte ($14 during the capsule)
08:85A4  AND #$00FF
08:85A7  BNE $85C2        ; leave player 1 to the script
08:85A9  LDA $A8
08:85AB  STA $AA          ; previous word
08:85AD  LDA $4218
08:85B0  TAX
08:85B1  AND #$000F       ; filter non-standard pad data
08:85B4  BEQ $85B9
08:85B6  LDX #$0000
08:85B9  STX $A8          ; held word
08:85BB  TXA
08:85BC  EOR $AA
08:85BE  AND $A8
08:85C0  STA $AC          ; rising edges
~~~

## Moth controller comparison after the first hold

The uninterrupted neons test still ends at 483. When scene memory is
available the test also checks the controller through sample 917.
At 484 and 491 it consumes the repeated input without simulating a tick.
It requires equal task and gameplay clocks, controls, player and actor
bytes and scroll coordinates across those boundaries. This diagnostic
uses external timing and cannot establish whole-scene or video parity.

The comparison includes the [Disk Boy decision and retirement](../../enemies/native/disk-boy-validation.md),
[Hanged Reploid and satellite hit](../../enemies/native/hanged-reploid-validation.md)
and debris lifetimes. The heart pickup at $08:DC64 saves the interrupted
action and step at $0A42 and $0A7E. These are 08/02 for falling and
5E/01 for the burner route.

At 811 the idle dash enters $08:9C70 before walking selects a new
direction. $08:BE74 sets the speed from the previous facing. Opposite
input at $08:C2ED sends X to post-dash without movement. The walk
request at 812 still retains VX=+885 subpixels. At 813 X moves with
VX=-376. $08:9602 calls $08:BBD1 before action dispatch, so at 820
the charge counter advances from 177 to 178 even though the walking
controller only requests fall after losing support.

## Interrupt and gameplay clocks in X3

Without an external clock the Catfish opening diverges at a scheduler boundary.
At update 538 the video interrupt counter ($09CF) advances from FA to FB.
The task pass counter ($09CB) stays at 8D and the gameplay counter ($09CC)
stays at 48. Low WRAM changes in 37 bytes including stack and task records.
The camera, RNG, player, actors and weapon pools remain stationary.

In the US revision, $08:8014 increments $09CF. $08:8034 writes FF to $09CE.
$00:8103 waits for a nonzero $09CE before incrementing $09CB and dispatching
tasks. $00:8128 and $00:812E clear the handshake. $00:D957 copies the
player coordinates for the scroll delta when allowed and $00:D970 advances
$09CC. The return at $013A..013B still points inside the level update
($9C5C) at sample 537. At 538 that task has yielded with the continuation
at $998E in $013C..013D. The frame log reports zero input lag in both samples.

[The clock report](clock-summary.csv) is generated from the six X3 captures
by the extraction command above. Across 11,449 inputs, 73 samples retain
$09CB while $09CF advances. The check requires unchanged $09CC, RNG and
player record, enemy and weapon pools, small actors, scroll and limit words.
36 of these samples occur after player dispatch. All 73 have a previous
$09CE of FF. The reverse implication fails at Catfish opening 833 and
Frost Shield 828. The timer flag alone cannot determine the next update.

These are observations from the capture, not a scheduler for the engine.
Predicting task completion from work performed, including transfer and
interrupt timing, remains open. Startup already models elapsed READY time.
Applying an extra hold to every repeated counter would count some loading
time twice. The runtime never reads this report or skips recorded inputs.

At startup $00:801A..8036 copies the interrupt code from $08:8000 to
$7E:2000. The call at $7E:203A reaches $7E:25DC ($08:85DC in ROM).
It waits on $4212 bit 0 and reads JOY1 at $4218. For the standard
controller with $1F63 clear, $A8 receives the new buttons, $AA the
previous buttons and $AC the rising edges. The $A8 values agree with
all 11,449 movie inputs. At Frost Shield 796 and 4012 the dash button
is released even though the gameplay task does not advance.

The optional X3 partial playback clock validates the initial low WRAM
against the BSNES state, all controller rows and the video and task
counters modulo 256. A repeated task after player dispatch requires
the pending interrupt and unchanged $09CB..09CD and $09D0..1E61.
Only hold decisions survive validation. No later position, RNG, timer
or other world state is applied to the host. Run X3MovieClockTests with
`XSHARP_TEST_X3_CAPTURES` pointing at the parent directory of the six
movie folders, each containing source.bk2 and scene-memory.bin.

### Live sprite work and the next physical contact

[Task boundaries](task-boundaries.csv) records post-dispatch samples with
a pending interrupt. The sample column identifies the earlier observation.
The nextHeld column is measured independently from the following task
counter. Address columns are hexadecimal. Empty slots mean there is no
live entity pointer to decode. The last column is the byte at slot +$0A,
whose interpretation depends on the pool.

* In 34 samples task zero is running. $00:9C5A calls $00:DD59, which calls
  $03:8DA0. The returns at $0137..013D identify this path. In 18 cases
  $03:8F70 is called from a list and in five from a fixed slot. The other
  11 have a long-call return to $03:8DEF from the WRAM path at $7E:26A0.
  All 34 are followed by a hold.
* In four samples task zero has yielded ($30/$31 = 02/01, $013C = 998E).
  Ignore stale return addresses below that continuation. Catfish opening
  832 and Frost Shield 827 advance on the following sample. Frost Shield
  2910 and 4011 hold. The earlier sample alone cannot distinguish
  these outcomes.
* At Catfish opening 537 the returns $8DE2/$8F22 identify the loop at
  $03:8F10. Index $0E is 1 of 3, so the word at $0802 selects $0D58.
  $03:8F70 builds a CX4 sprite record. Seeing event $26 here does not
  establish that one object alone exhausted the budget.

#### Interrupt context in the next sample

Run `python -B -m unittest discover -s tools/parity -p test_x3_nmi_context.py`.
The synthetic controls and [WRAM receipts](../movie-wram-receipts.json) run
without private data. Set `XSHARP_TEST_X3_CAPTURES` to the six recordings'
parent directory to check each `scene-memory.bin` against its digest.

The [NMI handler](../native-code/x3/x3-interrupts.md) saves registers
before the call at $7E:203A. The return word $203C, DB=$06 and D=$0000
locate the saved context on task zero's stack ($0100..013F). A fresh
signature appears at an address absent in the preceding sample. Across
11,210 active-player observations, all 36 holds have one new signature.
None of the 11,174 advances do. Nineteen advances retain an old signature.

* In 11 cases, including climb 154 to 155 and 160 to 161, S=$0134,
  A=$00B1, X=1, Y=0 and P=$B5 place the interrupt after the
  [CX4 command-zero wrapper](../native-code/x3/x3-service-7e26a0.md)
  restored $4200. **$03:8DF0 is inferred.** Its JSL overwrote the saved
  PC with return $03:8DF3. The [consumer](../native-code/x3/x3-shared-05a216.md)
  saw $1F69 zero, so after that call A low would be zero and Z set.
* Of 23 [sprite visits](../native-code/x3/x3-shared-00dd55.md), six retain
  a complete packing PC, 13 only its low byte and four neither byte.
* Frost Shield 2911 and 4012 preserve **PC=$00:817F** and A=S=$0138.
  The [scheduler](../native-code/x3/x3-boot-scheduler.md) had saved the
  task stack and had yet to clear $09CE at $00:812E.

This check reads the following observation. It cannot predict device
timing or supply a playback clock.

#### Scroll transfers and sprite work at the task boundary

The [offline frame checks](../../../tools/parity/test_x3_frame_work.py)
use the scroll and actor records to reconstruct work independently of the
transfer cursor and the captured list counts. With
`XSHARP_TEST_X3_CAPTURES` set as above, run
`python -B -m unittest discover -s tools/parity -p test_x3_frame_work.py`.

The two [camera passes](../native-code/x3/x3-camera-scroll.md) call
$00:B87B and $00:B889 when enabled. $00:BC9E and $00:BCD5 copy the
current and previous X and Y words for each plane. $00:B8A9 and $00:B8BA
mask the low three bits before comparing. A change in X builds a column
at $00:B91B and advances the queue cursor at $A6 by $88 bytes. A change
in Y builds a row at $00:BA32 and advances it by $A0 bytes at $00:BB68.
These counts include transfer headers. $00:DA08 skips the two passes
when $1F2B is set. The saved scroll history can then be stale.

The test checks $A6 on all 11,210 post-input X3 observations with the
player dispatched. A repeated task preserves the cursor. For the Catfish
opening, at 537 both axes of both planes cross, giving $250. The six
later interruptions each cross one row on both planes, giving $140.
The climb includes two pairs of columns ($110) and six pairs of rows
before its holds. All 15 Catfish holds follow a crossing on both planes.
The four Catfish captures contain **557 such crossings in 3,645 distinct
task passes**. At opening 554 the same $250 of transfer work is followed
by another task. Frost Shield also has holds with a zero cursor.

In the usual NMI path $08:8303 checks $09CE and $09D0 before calling
the transfer services. $08:82CC jumps to the map queue at $7E:244E
(ROM $08:844E). This service walks the headers and data at $7E:F000,
starts DMA through $420B and clears $A6 at $08:84AA. A pending handshake
can therefore defer the drain. At 537 and 538 the cursor stays at $250.
The following scan at 539 can prepare new work.

For the 34 live sprite calls the test also rebuilds the six submitted
lists from dispatch order, priority and draw flags. $02:D661 selects the
queue. $03:8DD7..8DE2 inserts fixed armor slots and X between the first
and last three lists. $04:B5BB assigns $0AE8 to arms and $0B28 to boots.
After a yield the counts have been cleared and the old pointers cannot
identify a live call.

| Opening sample | Held input | $A6 | Prior records / total | Current operation |
| --- | --- | --- | --- | --- |
| 537 | 538 | $250 | 10 / 12 | $0D58 vertical lift, after five submitted dash dust records |
| 877 | 878 | $140 | 11 / 11 | $7E:26A0 CX4 command after the lists |
| 880 | 881 | $140 | 9 / 11 | $0D18 Head Gunner |
| 883 | 884 | $140 | 10 / 12 | $0D18 Head Gunner |
| 886 | 887 | $140 | 9 / 12 | $1358 Head Gunner shot |
| 890 | 891 | $140 | 7 / 13 | $0AE8 arm layer |
| 894 | 895 | $140 | 11 / 13 | $1358 Head Gunner shot |

The record count is the number of earlier calls to $03:8F70, excluding
the current call. The command wrapper at $00:D785, copied to WRAM by
$00:D8BF, polls $7F5E and writes the CX4 command registers. The captured
return address locates that wrapper without identifying the instruction
active inside it. These observations constrain the work in progress.
Predicting whether it finishes before the next interrupt still requires
timing of the main CPU, transfers and device.

#### Lift contact after the first hold

The lift at $0D58 supplies the missing floor in the next jump. In a temporary
diagnostic copy, removing the redundant held-right sample at 538 isolates
movement from the video clock. Original samples 537 through 539 all hold
the same buttons. Before lift support, at original sample 541 XSharp reached Y 2716 + 221/256
and the lower camera limit reached 2586. The reference has Y 2715 + 221/256
and limit 2585. The consecutive comparison still ends at 537. The diagnostic
copy is excluded from parity and from the fixtures.

#### Catfish lift, event $26

The opening instance is reserved at 495 and initialized at 496. $07:E3F0
records home Y, selects the shape ($06:C1C8 outside stage 01) and uses the
direction bit to select the initial travel direction. The sample has native
parameter $84. At $07:E49F the special route checks the count of bit $40
in eight weapon entries ($07:E64E). The capture has two, with $1FD8 bits
$30 clear. The contact and delay tests still apply. Keep these native
encodings in the importer when implementing the object.

| Sample | Observed order |
| --- | --- |
| 540 | Lift at (1224, 2736), waiting in action 04. Player Y is 2714 + 93/256. |
| 541 | After 640 subpixels of fall, $04:BFAE and $04:CC5C test the player against the lift. Shapes $06:B404 and $06:C1C8 have vertical radii 14 and 8 and center offsets -1 and 0. $04:C01E corrects one integer pixel and sets player +$2C bit 2. The platform changes to action 02, selects signed speed -240 and creates effect $1E in $1858. |
| 542–545 | $07:E5A4 checks support before $02:D78E integrates the platform. $04:C07F adds its integer displacement to X. Lift Y is 2736, 2737, 2738 and 2739. X keeps fraction 221, even on the prepared jump. |
| 546 | X launches, losing the support flag. The lift continues independently. |
| 601–603 | Lift reaches 2792 + 64/256. The left culling margin at $02:D58A is exceeded, routine 04 is selected, then the slot is released. |

Run `test_x3_clock_summary.py` with `XSHARP_TEST_X3_CAPTURES` pointing to
the capture root and `XSHARP_TEST_ROM_X3` pointing to the US image. This
checks the original observations and source locations.

### Vertical lift integration

XSharp accepts all five current placements through the standard exported
type 3 event. Both the runtime factory and the editor translate this record
on import. No binary patch or special build step is needed after exporting
the editable and packaged maps. The editor exposes `func_vertical_lift` with
signed `Travel` in pixels (positive downward), `Narrow`, `RequiresProgress`
and `Locked`. The optional original slots share the ordinary X3 actor pool.

| Stage | Origin | Travel | Width | Progress gate |
| --- | --- | ---: | ---: | --- |
| 01 | 3472, 1992 | -528 | 36 | No |
| 05 | 1224, 1464 | -656 | 64 | No |
| 05 | 1224, 2736 | +280 | 64 | Yes |
| 05 | 1480, 1944 | -624 | 64 | No |
| 05 | 1736, 2745 | -640 | 64 | No |

The five signed offsets come from $06:C1DC. $07:E4F8 and $07:E57E
compare integer coordinates before moving. Rising stops on reaching the
upper limit. The opposite check waits until the lift passes the lower
limit. The controller leaves fractional overshoot intact and sets a
144-update cooldown. The restricted lift checks the departure direction
at $07:E49B. It cannot depart upward after reaching the bottom. The
weapon-count gate admits two through seven. Partial X3 imports read
the count and lock independently of installed weapon implementations.
Outside playback the engine uses unlocked X3 stage weapons and the
authored lock. Reproducing the campaign events that set $1FD8 remains open.

The unpaced `--catfish-opening` check consumes every input, including 538.
Without the capture clock the lift activates at 540,
one video sample early, so the independent descent check uses elapsed
steps since contact. X lands at Y 2715 + 221/256. The controller publishes
support for walking and for the dash jump at input 545. X leaves the
platform at 546. The level test separately moves the camera over the
inclusive -64 margin, outside it and back through the placement column.
A large camera teleport can jump over a column without scanning it.
Keep the consecutive reference comparison at 537. No timer, movie or
position correction is used in gameplay.

### Stage effect graphics in X3 and X2

X3 event $26 uses descriptor $06:E347, group $41, GFX $3F and palette
$9C ($06:84FE to $0C:E888). The compressed stream at $21:9F76 supplies
29 tiles. $07:E3F0 selects scripts at $3F:9824. The stationary deck
uses images 0 and 1 for up and down respectively. In motion it uses 2
and 3. $07:E60C shares the deck graphics with the motor. Its scripts
at $3F:9844 and $3F:984F use images 4 through 6 and 7 through 8.
Catfish sample 540 has deck image 1. Sample 541 has deck image 3 and
motor image 7. The hidden deck retains image 3 at 602 until its slot
is freed. Predicting the video hold remains open.

X3 water at $39:BBF2 uses effect $10, motion $08. The entry at
$06:D91E selects GFX $18, group $1A and script 2. The six images
are the same ones used by Frost Shield bubbles.

X2 Moth uses GFX $3A ($20:EA8C), palette $9A ($06:84F7 to $05:B740)
and group $3B. The transfer program at $2A:FD8B places six tiles in
the first row and two at tile 16. $02:D92B selects image 0 for heavy
scrap and $04:D859 selects images 1 and 2 for small effects. In the
burner recording, $18B8 at 456 and $18D8 at 461 hold images 1 and 2.
The capsule recording has image 0 at $1318 at 1194.

The optional asset projects package the original palettes, tiles and
OBJ lists at build time. StageEffectArtTests checks their digests and
each decoded pose on a common origin against independent 4bpp decoding.
This covers the source images. It does not establish full rendered
scene parity or prediction of video holds.

### Leaving an airborne X3 vehicle during recoil

An occupied vehicle can accept Up and a new Jump while an impact still
pushes the chassis. The [falling action](../native-code/x3/x3-shared-039d79.md)
tests the chord at $03:9DB9 before support, inhibition and firing. The
ascending path can take a punch first. The swimming Frog can request its
volley and still accept the chord.

The first visit to action $16 reads support again and releases the
pilot even if damage arrived after the request. The pilot starts at
the last seat position. The chassis applies [its own kick](../native-code/x3/x3-shared-03a554.md)
after the action. The following empty fall clears the remaining motion.

Run the managed filter `FullyQualifiedName~X3RideArmorRecoilExit`. The
13 cases cover all four model families, including shot priority, a held
jump without a new edge, and a hit between the request and release.
They exercise controller order derived from the reviewed routines.
An independent recording of each combined input and impact is still pending.

### X3 lift contact with a vehicle

The US ROM tests two actors. At $07:E483 the waiting lift probes X,
saves the result in +39, clears the top-contact bit and probes the
vehicle. Either top contact can start a trip. The movement paths at
$07:E520 and $07:E5A8 probe the vehicle first. The progress gate and
endpoint delay apply to both actors.

* $04:BF72 requires an active slot at $0CC8 and nonzero low seven bits
  of $0CEF (HP). $04:BFB3 skips the independent player probe with bit
  6 of $0CD3 set. $03:A39E copies integer vehicle coordinates to the
  rider. $03:9624 uses bit 2 of the combined terrain and object contacts
  to keep the empty armor from falling.
* $03:9616 installs $B50D for the empty vehicle. $03:9670 selects
  $B503 during boarding. $04:BF8A advances the pointer by five for
  $04:CC5C, then restores it. At $06:B512 the center offset is (0,9)
  with half extents (15,23). At $06:B508 the occupied box has offset
  (0,-1) and half extents (15,33). Both feet are at Y+32. A deck with
  half height 8 first supports the vehicle at deck Y-40.
* $04:BFCF supplies the same bounded separation used on foot.
  $04:C0BD adds integer displacement to the vehicle and calls the
  terrain probes again. The rising path checks support before the
  deck moves and the descending path carries after movement.

The engine exposes this interaction through optional ILiftVehicle.
X3LiftVehicleTests use the available X1 Ride Armor on a vertical lift,
including empty and piloted trips, side and underside separation,
overheating, locked support and release. The actor retains its own
terrain physics. These checks do not establish equivalence of the
post-carry terrain pass at a ceiling or a wall. Dedicated X3 armor
controllers and restoration of the $0CC8 slot remain open. The Catfish
opening capture only covers X on foot.

### Vertical lift motor

At departure $07:E60C calls $02:D859 once. The first vacant one of 40
small records at $1818..1D17 receives effect $1E. Failure leaves the lift
moving without exhaust. The lift stores the effect address at +3E. The
child keeps the owner address at +1B and, after initialization, +1E.
The driver at $00:F563 routes this effect through $00:F640 to $02:F730.

$02:F73C initializes a script on the departure tick. The following ticks
use $02:F763. The check at $02:D636 uses the previous motor position
and current camera, with a 32-pixel margin. $04:B94A advances the script
before $02:F79B copies the owner's integer coordinates. The effect retains
its own position fractions. When the owner or link disappears the motor
selects routine 04 and stops advancing. $02:F7C2 frees it on the next tick.

| Direction | Script in assembly 41 | Images in order | Ticks per image |
| --- | --- | --- | --- |
| Up | 4 at $3F:9844 | 4, 5, 6 | 3 |
| Down | 5 at $3F:984F | 7, 8 | 3 |

The part records at $0F:B595..B5CD place exhaust eight pixels below the
deck center. The upward envelope reaches 32 pixels wide and 24 pixels
high. The downward envelope is 16 by 8. No visual identity is claimed.

Catfish Stage (begin) allocates $1858 at 541. The visibility flag is set
at 542 through 590. Routine 02 continues offscreen through 602. The lift
releases $0D58 at 603, then the motor releases $1858 at 604. The optional
capture tests check all these samples, including both directions of the
link and the image timer. The partial importer matches the original owner
before assigning a host slot, so a remapped deck still owns the right
effect. The level smoke test verifies the first cycle and the first step
after importing at 542. The upward cycle has source and controller tests
but no equivalent live capture.

### Resuming a lift from X3 movie memory

For an initialized player in a supported starting pose the partial importer
reconciles camera lifts before restarting the camera scan. The 15 enemy
records ($0D18..10D7, stride 64) are shared with breakable terrain. Release
the old placement owners first so that swapping two slots does not displace
the newly restored actor. A new column crossing may admit a retired lift.

* $07:E3F0 initializes the saved home word at +37. Before initialization,
  the placement uses +08 and the previous slot occupant can still have
  nonzero contact and timer bytes. For a running lift, match X, home Y and
  signed travel. Both Catfish lifts at X=1224 share a column.
* +35 selects the next direction (0 up, 1 down) and +36 is the remaining
  cooldown. Actions 00 and 02 move. Action 04 waits. Preserve the current
  Y fraction at +07 so the next movement adds exactly 240 subpixels.
* $07:E47F stores the first contact in +39 before checking the other
  passenger. $07:E51C and $07:E5A4 reverse the order while moving. Player
  +2C bit 2 together with the lift contact identifies support. Importing
  support does not apply a second positional correction.
* $07:E3F0 initializes the lift without submitting it. $07:E450 checks
  the earlier position against the camera before integrating the deck.
  The draw window is [-32,288) by [-32,256), inside the longer-lived
  active window [-64,320) by [-64,288). In the Neons route the deck is
  hidden at 374, still occupies $0D18 when the arm activates at 380,
  retires at 382 and releases at 383. The four Catfish routes contain
  449 occupied lift samples, of which 375 have the draw flag.
* $07:E460 selects routine 04 on leaving the culling margin. The lift no
  longer supports the player but still owns the slot. $07:E474 releases
  it on the next dispatch. In Catfish the slot is still occupied at 602
  and vacant at 603.

With `XSHARP_TEST_X3_OPENING` set, the import regression independently
restores the lift at every sample from 495 through 603 with and without
bounded slots. These checks concern the lift and the support signal only.

The level smoke test also constructs a BK2 reader fixture in memory with
the captured low WRAM at sample 542 and the remaining inputs. This fixture
is for partial playback only. On the next input the lift moves from
2736 + 240/256 to 2737 + 224/256. X moves to 2716 + 221/256. The test
does not certify other machine state or enable unsupported starting poses.

## X3 inventory and the Head Gunner beyond the lift

In the US revision, $04:AFF0..B044 moves the player's +33 selector by
two on a shoulder edge. It skips slots with bit 6 clear at $1FBA + selector.
$01:AF5D reads the low six bits and the preceding fractional byte.
The X3 partial importer replaces the host weapon list with available
Maverick controllers from slots 1..8. It preserves fractional energy,
leaves armor actions to equipment and restores +33 on an in-level start.
A checkpoint load starts on the buster. The initial flags still determine
stage gates during a partial import even if a weapon has no controller.
Input-only playback retains the host equipment.

In Catfish Stage (begin), $1FC8 and $1FCA start at DC. Right shoulder
edges select Frost Shield at 446 and Tornado Fang at 458. At 553 the
first drill ($10D8, column 0E) spends one unit and hits event 18 at
$0D98. The target has 18 HP before the impact, 16 after it and 14
after the next impact at 583. X stays at 20 HP. With a missing inventory
the same shot used a buster, X took contact damage at 555, and the recoil
put X against the wall. The wall was a consequence of the wrong attack.

The consecutive comparison through 537 now checks selection and energy.
The independent jump test checks both impacts, the receiver timer,
player health, continued upward motion and the first drill's position
relative to X. See the [Head Gunner review](../../enemies/native/review/X3-HeadGunner.md).

## X3 ordinary weapon launch coordinates

In the US revision, the input pass reserves a weapon slot. The weapon
pass reads the integrated player coordinates and the current firing
image. At $01:8B99..8C23 the low seven bits of $09EF index $39:9000.
The result selects signed Y and X offsets at $39:9064. Facing right
negates the X offset. The routine writes the pixel words at +05 and
+08, retaining the previous slot's fractional bytes at +04 and +07.

Tornado Fang ($01:AA2A), Frost Shield ($01:A6A0) and Gravity Well
($01:A3FE) use this placement for ordinary shots. The lower split drill
uses the upper drill's pixel position and retains its own fractions.
Charged attachments use separate controllers. Gravity Well is covered
by code inspection and bidirectional launch tests only.

The table and retained bytes agree with all 23 ordinary allocations in
the captured traces (nine in Tornado Fang, ten in Frost Shield and
four in Catfish Stage (begin)). The Catfish smoke test checks these
four against captured player state independently of the host clock.

| Update | Image | X offset | Y offset |
| --- | --- | --- | --- |
| 553 | 34 | +22 | -9 |
| 634 | 59 | +33 | +1 |
| 1014 | 36 | -23 | -7 |
| 1095 | 59 | -33 | +1 |

At 553 the replay previously launched at (+18, -6) relative to the
player. It now checks (+22, -9) using the actual replayed shot and
player. The consecutive playback check ends at 537.

### Catfish controller comparison through sample 1354

Run the same opening with `--original-object-slots --catfish-controllers`.
It invokes `playdemo "source.bk2" partial --clock "scene-memory.bin"`
and advances one video frame per input. The task holds occur at 538,
878, 881, 884, 887, 891 and 895. The test checks the input cursor
throughout and the simulation counter after teleport setup. The clock
comes from the capture, so the comparison remains partial.

The test follows all four ordinary drills, including position fractions,
velocity, motion row, contact budget, response delay and slot release.
The first hits Head Gunner at 553 and 583. At 611, $01:AB43 has requested
routine 0A on the previous draw flag. Motion and damage end there, but
$10D8 is still occupied. The next dispatch at $01:AC79 frees the slot.
The shot at 634 inherits the X fraction $90. The same routine 0A is
requested on exhaustion of the contact budget at $01:AC1D.

The lift still occupies $0D58 at 602 and clears at 603. Crablaster
reuses the slot at 609 with a Y fraction of $40. The second drill hits
at 634, 664, 694, 724 and 754. The check includes the receiver's health,
attack timer, action, stun, retirement at 771 and absence at 772. It
also checks the retiring Head Gunner at 624 and its absence at 625.

During the wall climb X enters $10/00 at 711. The comparison checks
WallJumping and WallJumpAge because the previous sprite pose can remain
during startup. The countdown at +4E identifies the preparation and
movement ticks. The impulse is prepared at 716, the first displacement
occurs at 717 and $06/02 resumes at 724. The camera, player and weapon
checks continue through the last input at 1354. Both simultaneous
gunners at X 1664 are matched by full position, action, remaining rounds,
weapon timer, HP, damage, stun and image. A new Crablaster reservation
in $0D58 starts running only after routine 00.

The comparison also follows all three [Trapper sensors](../../enemies/native/review/X3-Trapper.md#body-and-alarm-lights-in-catfish)
and their 22 linked or independent effects. It checks the alarm and
retirement transitions, visibility, integer light positions, animation
addresses, ticks, images and remaining lifetimes. The light pool is
not fully reconstructed. This remains a partial comparison.

#### Ground dash dust

At $04:8A5D the ground dash calls $04:B42F before checking jump or loss
of support. The clock is $09CC modulo four. A dash can reserve up to six
small records. Water, mud at either probe and failed allocation leave
the count unchanged. The integer coordinates come from X before movement
with 15 added to Y. The slot retains its fractions. At $01:FE20 effect
$31/00 starts hidden with zero speed. Each later dispatch adds 16
subpixels to upward speed before moving. The terminal image appears on
the 24th movement and $01:FE54 releases on the next dispatch.

The four Catfish captures contain 97 births and 2,430 occupied samples.
The opening includes five particles carried across the hold at 538.
Neons 26 emits on jumping out of a dash and 94 emits on entering one
from walking. The level checks use integer launch coordinates, speed,
facing, visibility and animation cell. X3DashDustTests isolates retained
fractions and the allocation budget. Other users of the shared effect
pool can still change slot selection.

#### Ground dash spark

$04:8AA8 tests the $40 animation marker after movement. The fourth
ground dash visit calls $04:B497 with selector 1. The small effect
$0B/01 at $01:F5BC captures the final integer coordinates, leaving
the slot fractions intact. It starts hidden on sheet $60 at $DA26.
$01:F613 checks for action $14 before drawing and advancing. On a
sustained dash, $DA38 submits image $0B once before removal. Jump,
loss of support, dash stop or a scene request can end it earlier.

There are 20 births and 252 occupied records across the four Catfish
routes. Fourteen face right and six left. The opening's left-facing
spark at 1028 stays at (1655, 2159) while X moves away. In Neons a
jump at 26 leaves the dash before the marker. The sparks at 251 and
295 clear on the jump requests at 265 and 303. The paired checks cover
integer origin, facing, script cursor, timer, image and visibility.
X3GroundDashSparkTests also checks retained slot fractions, the
fourth-visit boundary, full capacity and the generic fallback. The
separate horizontal and upward air effects use selectors 2 and 3.

The [offline movement checks](../../../tools/parity/test_x3_movement_flashes.py)
use the preceding player action and marker or saved wall probe to
identify requests across all six X3 captures. They reconstruct the
first available slot, accounting for 12 earlier dust reservations on
the same update, and test retained fractions and stationary script
timing. They cover 66 ground sparks (25 facing left) and 35 wall kicks,
including the two held ground spark samples. These checks use the
captured task clock and slot occupancy. The managed checks above
compare integer positions because other pool owners can still differ.

#### Head Gunner exhaust and stationary wall dust

The four horizontal Head Gunner shots release 20 puffs. At 812 the shot
at X=1693 emits the first one at (1682, 2464). The integer Y and retained
slot fraction receive the first upward movement of 80 subpixels on that
visit. The 20 puffs last 24 dispatches each. Held samples 878, 881, 884,
887, 891 and 895 preserve two, two, three, four, five and six puffs
respectively. This accounts for all 502 occupied records through 990.
The post-camera draw bounds include 464 records and exclude 38. Using
the previous camera would give five different results.

The Heart Tank wall particle at 73 uses the same $A98E script with
stationary motion and a hidden birth. It occupies 25 records. The
paired checks reconstruct integer launch coordinates from the signed
velocity, script cursor and timer and compare visibility and image on
each visit. The slot fraction is outside this comparison.

#### Wall kick flash

X3 saves the supporting wall probe in +$81 at $04:CA7F. The first
$10/02 visit calls $04:B5FB through $04:8873. It allocates a small effect
and copies integer coordinates with X shifted 14 pixels toward the wall.
The saved bottom, middle and top probes select Y offsets +18, 0 and
−16 at $06:B3B1. A full pool skips the flash. The $10/0E request starts
hidden on sheet $17 at $AA1B, displays image zero on the next two
updates and expires after $AA1E. The managed jump sound keeps its
existing timing.

There are 11 births in the opening, 14 in the climb, two in Heart Tank
and seven in Neons. Neons 50 starts at (1080, 2156), displays at 51
and 52, and releases at 53. The paired checks compare the integer
position, side, visibility, image, cursor and timer for all 102 records
and reject extra active flashes. X3WallKickFlashTests covers the retained
slot fractions, all three probe heights, capacity and an X2 stage. The
display uses the existing WallKickEffect graphic.

#### Catfish placed health pickups

The two large pickups at (1608, 2488) and (1608, 2344) reserve $1518
and $1548 at samples 733 and 807. The X3 US allocator at $02:D83F scans
16 records of 48 bytes. The first pickup previously started falling at
734 and reached a bottom-anchored Y of 2495. The source measures from
the center. Its descriptors at $06:D4D5 and $06:D4CB give radii of
6 and 4 for large and small health, respectively.

- $01:D6CC draws the initial flight pose. $01:D72A clears the launch
  speed for a placed pickup and skips drawing for one update.
- $01:D748 integrates gravity ($37 subpixels) and clears speed on the
  transition to falling. Terrain probes start on the following tick.
  $01:D777 consumes the previous floor contact before integrating once
  more. The first pickup touches at 740, settles at 741 and starts
  the eight-tick pulse at 742. It holds Y = 2489 + 112/256 and stored
  downward speed 275/256. $01:D7C7 rechecks support without integrating.
- $02:D636 draws within a 32-pixel margin. $02:D58A retires at a
  64-pixel margin, excluding the right and bottom endpoints. The
  controller samples scroll before the camera advances. $02:D917
  clears the records at 908 and 994, leaving coordinate fractions and
  speed for reuse.

The Catfish controller check compares slot identity, presence, position,
velocity, visibility, pulse phase and vacant movement bytes against the
recording. X3PlacedHealthTests exercises both sizes, loss of support,
inherited speed and both viewport edges. Only the large variant occurs
in this recording. The change targets placed health. Enemy drops, ammo,
other occupants of the stage bank and live pickup import from arbitrary
savestates need separate verification.

The third drill inherits fraction $F0 in $10D8 at 1014. It hits the
ceiling Crablaster at 1014, 1044 and 1074, then requests 0A at 1094.
The next weapon allocation sees $10D8 still occupied and chooses $1118.
That drill hits Head Gunner at 1095, 1125 and 1155, retires at 1158
and is absent at 1159. The test checks the two records independently.

### X3 floor contact at a ledge

At 1064 the support under X is confined to the rightmost foot pixel.
$04:C17B tests the center and the two endpoints. The call to $04:C4F7
at $04:C1DF includes the positive half width. X is at 1546 + 115/256,
so the last sample reaches tile X 1552. The player bytes +29..+2B
are 06 10 04. At 1065 X moves left to 1544 + 251/256 and those bytes
become 06 10 00. Walking at $04:842F tests bit 04 of the latched +5E
and requests a fall via $04:A75B at 1066 without advancing X. At
1067 VX is -376 and VY is +64 in screen subpixels. The X3 profile
enables inclusive world floor probes. Sprite and wall probes are unchanged.

### Shared X3 enemy projectile records

$02:D8DE searches eight 64-byte records from $1318 up to $1518
(exclusive). Crablaster at $07:B932/$07:B98B and Head Gunner at
$07:C64D/$07:C6A7 write the integer positions. $02:D933 leaves the
position fractions for the next owner. With original slots enabled,
the engine preserves these fractions and dispatches the shots in
record order before their owners, matching $00:DC59 and $00:DCC0.

* $04:F040 and $04:F63D initialize the shots. Motion begins on the
  following dispatch. Routine 04 stops drawing and contact but retains
  the record until $04:F1E3 or $04:F75B runs on the next update.
* $04:F12D checks the ring's parent. The parent enters 04 after the
  ring update at 440. The ring retires at 441 and releases at 442.
  $04:F17A suppresses the draw on phase 3 of $09CC and $04:F184
  restarts the animation. $00:D970 advances that counter. Import
  accounts for two initial teleport dispatches when READY is pending.
* Head Gunner's shots probe the leading edge via $04:C1E5. $04:C316
  corrects only the integer coordinate. At 834 the wall begins at
  1776 and the shot stops at 1767 + 68/256 with half width 8.
* The opening contains nine Crablaster records and four Head Gunner
  records over 660 occupied slot samples. The automated test compares
  type, address, spawn phase and position, then velocity and image
  after initialization. It checks that retiring shots are inert.

### X3 air steering after a kick

At 998 the kick returns to $06/02 with +5C = $0375. On the next
update $04:849D calls $04:AFA6, which uses $04:A62A to resolve Left
or Right from +37 into +69. The routine immediately signs +5C into
+1A. The call to $04:B86C integrates the velocity via $02:D6F8.
The facing bit in +11 clears at 999 as X moves left. At 1000 the
previous XSharp profile inserted a stationary turn on releasing wall
jump control. The original moves from X 1741 + 218/256 to 1738 + 101/256
with VX -885 subpixels. The X3 profile now maintains horizontal motion
when changing facing in the air. Ground turns retain their own setting.

### Charge palette applied on each update

The cloud finding at `2c93aabe` identifies X2 $08:BE18. X1 $81:9801
and X3 $04:AF17 use the same order. The refresh copies the request
selected by +$82 and then toggles bit 1 for the next refresh. A later
change of tier can replace that next request without changing the colors
already in WRAM. X2 $08:BD44 and X3 $04:AD76 also request ordinary
colors on firing even when a second shot stays in stock.

At sample 330 of Moth (begin with neons), selector 4 is pending while
program $0136 is still visible. At 331 the request becomes $0138 and
the pending selector is 6. Frost Shield samples 822 and 823 show the
same transition with selectors 12 and 14. The runtime extension retains
the displayed program separately. A BizHawk start can identify it from
the palette at $0420. Old snapshots without this field can only infer
the other half of the blink.

`SpecialChargeCaptureTests` checks 5,516 active samples across the five
Moth, four Catfish and two weapon recordings. It seeds each continuous
charge interval and consumes the controller, clock, weapon selection
and charge gates. All 15 opaque palette entries are compared during the
2,731 highlighted samples. This measures the charge controller and
source colors. `HeldChargeMovieSmoke` independently reads the live
player palette including ordinary colors inside the shorter playback
intervals. Neither check certifies complete scene parity.
