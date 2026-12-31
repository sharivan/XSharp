# Hotareeca, X3 event 42

Reviewed the supplied USA revision B226F7EC59283B05C1E276E2F433893F45027CAC,
packet `x3/42-hotareeca`, and the Hotareeca spans in
[projectile-source.json](../projectile-source.json).

## Entrance and movement

The USA stage 04 package has an object-set crossing at (4128,1400)
selecting set 08. Its room doors at X 4344 and 4600 bracket event 42
at (4480,1408). $3D:F8A2 waits for $1F18 = 08. $3D:F8D6 starts at
camera left + 128, top + 256. $3D:F926 submits before moving up two
pixels per update to $0570, 16 pixels above the placement. The controller
checks the original package and native controller flag to avoid putting
custom maps without that trigger into an indefinite wait. Independently
created actors still start at their configured end-of-rise anchor.

The signed 30 countdown at $3D:F957
enters combat on update 31. $3D:F9B1..FB5D moves first, then changes stored
velocity. This includes the height bands, 127 timer, hovering and turn
marker. $06:C8EA..C927 supplies shot counts, depth thresholds and bobbing.
Body scripts 01 and 02 at $3F:AF8B advance every four updates. The shared
sheet also supplies the hit and projectile poses.

$3D:FB62..FBA0 alternates three guided shots and six ballistic shots.
Each volley waits 30 updates with no live shots, then another 30 per
attempt. Only a successful allocation advances the index at $3D:FC75.
The encounter begins with guided fire for the default starting state.
The managed owner tracks its own shots in place of the room-global counter.

Projectile $30 ($3D:FCEA..FF1D) starts 56 pixels above the owner. Guided
shots use $04:D308, $06:B42C, $02:E11F and $06:E18E for aim, steering
and speed. Alignment or expiry commits the shot to its doubled-speed
course. Ballistic shots use $06:F3B7 and $02:D6F8. Horizontal braking
starts after the gravity update crosses the signed threshold at $3D:FEF8.

The focused Hotareeca regressions cover entry timing, position and stored
velocity, animation, both volleys, the live-shot gate, guided steering and
lock, owner cleanup and ballistic braking.

## Original projectile records

$3D:FC75 reserves one of eight shared projectile records. A rejected
request preserves the current index for the next 30-count attempt.
$3D:FD14 initializes the shot without a movement tick. Both variants
retain the record fractions and use receiver 02. Ballistic shots move
before $3D:FDE3 checks the 32-pixel submission margin. A failed draw
retires the projectile silently. $3D:FE0C permits a guided shot to turn
back after leaving the window.

The encounter writes state 04 to $1F54 on defeat at $3D:F9E4. The engine
signals its surviving shots before removing their owner. Both handlers
explode on defeat or lethal contact, then release the record at $3D:FE79
on the next scan. Ordinary owner removal does not trigger the blast.
Regressions cover failed attempts, transition from three to six shots,
the different visibility rules, and destruction with a lost owner reference.

## Contact, damage and defeat

Both $06:C8D6 and $06:C8E0 give the same two boxes. Player and weapon
contact use radii (18,36) centered 12 pixels above the origin. Terrain
uses (40,40) centered 8 pixels above it. The body probes after motion,
with the vertical pass still running on a side correction. The shared
$04:C0F7 probe uses zero floor lookahead for these records (+2F).
The shots have radii (5,5) at $06:F391. Guided steering ignores terrain
until committed flight. Both projectile paths submit after movement and
test weapons before player or mount contact. Rejected contact preserves
the projectile. A lethal weapon hit preempts player contact.

Event stats at $06:E3D3 select 32 HP, contact damage 2 and receiver 1A.
Regenerate the 38 responses at $06:E87B with
`tools/parity/extract_x3_buster_damage.py`. Columns 0E, 17 and 1E
reflect. $3D:FC33 holds selector 05 or 06 for ten updates on ordinary
damage. Defeat selects the directional hurt pose and signals existing
shots without waiting for the final break.

$3D:FBAC overrides the $02:E0BA delay with 30. $3F:E1C9 adds a 60-count
hold and starts the $00:96F6 palette task. The controller models the
normal room's waits as logic updates. Four ramps of 31 two-tick steps,
two groups of three eight-plus-two flashes ($00:9948), and holds of
60 and 120 give 488 updates. $06:B799 and $06:B7C1 widen the burst
area and shorten the spacing. $07:FE09 selects cue 23 or 26 before
$07:FE19 rolls both coordinates. Phase 05 hides the body and queues
cue 29. After 32 fade steps and a final 60-count hold, $3F:E28B writes
$FF. $02:E0F6 advances the selector. The next dispatch at $3D:FBC1
rolls row 01 at $06:B47B and removes the body.

Hell Crusher and Hotareeca share the periodic burst schedule. The first
two palette ramps advance the phase before the following flashes. Actor
$3F:E34A therefore sees a new radius while the screen is still flashing.

~~~asm
00:9747 INC $0058   ; publish the phase to the actor
00:974A JSR $9948   ; three flash intervals follow
3F:E34A DEC $36     ; decrement the actor's independent effect timer
3F:E352 LDX $0058   ; sample the phase again at expiry
3F:E355 LDA $B7C1,X ; DB=$06, delays 16, 14, 12, 10, 10
3F:E358 STA $36
~~~

| First visit | Requests | Spacing | Offset range |
| ---: | ---: | ---: | --- |
| 94 | 4 | 16 | -7 to 8 |
| 158 | 7 | 14 | -15 to 16 |
| 256 | 7 | 12 | -23 to 24 |
| 340 | 25 | 10 | -31 to 32 |

Counting the lethal contact as t0, the normal sequence issues 43 periodic
requests, ending at t580. The body hides at t582, the worker finishes at
t674 and Hotareeca retires at t675. `X3RoomDefeatTests` checks the shared
worker. The X3 USA probe in `tools/parity/test_x3_background_defeat.py`
at `29f8925c` distinguishes the worker marker from actor retirement.

During t94 through t339 in stage 04, $3F:E2FC also requests moving smoke
on multiples of four of $09CC. A zero clock at contact yields 61 requests
from t96 through t336. Smoke reserves a small slot before either random
draw and before the periodic burst. With one vacancy it wins the slot.
With none the burst still consumes three draws. The $39 attributes select
the positive start at $01:F516. Smoke moves right 192 subpixels and up
two pixels on entry, then loses six horizontal subpixels per update.
It survives zero speed on visit 32 and retires on visit 33.

Focused regressions in X3HotareecaReviewTests read the level placement,
simulate the resource gate and rise, check both boxes and terrain response,
sample damage columns, exercise lethal and rejected contacts, and check
the hurt pose, burst spacing, smoke timing across all clock residues,
slot contention, initial smoke motion, disappearance and delayed item.

## X2 technique during the X3 hold

This is a mixed-profile rule. In X2, $08:DC9C restores action $42
after the defeat hold. In X3, $3F:E2BA releases the pools and requests
action $1E instead. The wait selects fall or idle at $04:938F and
$04:939F. When this takes control, the displaced technique can no
longer own the flame or keep the trail alive.

`X3HotareecaFinishTests` runs the packaged stage 04 with an X2 player.
It places the actor near the initial landing, opens the object-set
gate and uses the real input sequence to deliver the final hit at one
HP. The test checks the held rise on visits 32 through 92, the
motionless wait on 93, the first downward step on 94 and the grounded
release on 675–676. The X2-only Violen test separately requires a
resumed uppercut. There is no original cartridge scene combining both.

## Remaining checks

The [Toxic Seahorse capture](../../../parity/cloud-reviews/x3-toxic-seahorse.md)
covers the ordinary wait, room admission and release, both projectile
palettes and the staged graphics delay. Stage 04 uses the measured
worker and scatter duration. The port uses precached art if the package
omits the temporary object set. There is no global worker scheduler.
Queue contention, wall and floor corners, competing slots and a full
fight still need end-to-end comparison. No full-scene parity claim
follows from these controller tests.
