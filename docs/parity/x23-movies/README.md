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

## Neon Jump launch

Run the MovieNeonLaunchMatchesMothAndCatfish tests against neons.csv.
Each four-frame window includes the preceding dash, activation and two
subsequent inputs. The test sets up the dash axis and stored charge, aligns
position and velocity once, then compares both vectors after each input.
It does not test entry into the dash or the rest of the level.

| Movie | Release ($4E) | Press ($50) |
| --- | --- | --- |
| Moth Stage (begin with neons) | 428 | 474 |
| Catfish Stage (neons to heart tank) | 380 | 535 |
| Catfish Stage (climbing to body armor) | | 205, 832 |

From horizontal ($54) and vertical ($68) air dash, both actions set upward
speed to 1363 without moving. Release applies gravity and moves by 1299 on
the next tick. Press retains the position and speed through $50/02 for
one more tick before moving. $09CC advances throughout. In particular,
frame 206 keeps VX=-885 with left released, then frame 207 applies right
input at VX=376. This concerns the dash-to-air transition only.

## Charged Tornado Fang

The two intervals in charged-drill.csv cover 484 consecutive actor samples
across two uses in Tornado Fang.bk2. The test feeds recorded Shot, facing
and player image to the controller. It compares attachment, pose, age,
graphics and contact counters, energy, removal and the integer coordinates
of the attached drill. See the attachment sampling rules below.

* Shot starts on frame 643. Phase 8 on 783 allows deployment on 784
  ($04:8051 calls $04:B7C5 before charging). $01:BE69 falls through into
  the first held update. Energy stays at 6144 until frame 847. Debits
  repeat every 64 updates through 1167. Release selects routine 10 on 1202.
* On the right wall, images 44 (855–859), 40 (860–865) and 41 (866)
  produce poses 12, 13 and 15. Facing reverses on 860. X descends two
  pixels per update on 863–866. Contact at $01:BFC4 sets player +77,
  suppressing descent on the following update ($04:8A19) and slide dust
  ($04:B3D6). The integration test uses a solid wall and player input.
* The second press on 1679 deploys on 1820 with 512 units. Frame 1883
  consumes the remaining energy. Frame 1884 retires the actor with Shot
  still held. Neither interval enters the separate $01:BF1B arc.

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
