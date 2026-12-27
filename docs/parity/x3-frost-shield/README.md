# Frost Shield source packet

Supported source is the X3 USA headerless ROM with SHA1
B226F7EC59283B05C1E276E2F433893F45027CAC.

## Corrected identity

The first packet labeled Frost Shield in commit 9d0556f1 actually contained
Gravity Well. It used selection 0C, ordinary actor 0C, charged actor 15 and
sprite 0F. Those sources are now retained under x3-gravity-well, with the
corresponding extractor key and tests. No playable Frost Shield controller
was registered by that source-only milestone.

The reviewed X3 weapon order places Gravity Well sixth and Frost Shield
seventh, as used by the retained gameplay HUD icons and native pause menu.
Frost Shield selection 0E maps through 06:B38B/06:B396 to actors0D/16.
The player directory 80:F7A8 reaches01:A672 through 80:F835 for the ordinary
form and01:BAC8 through 80:F862 for the charged form. Their initializers
independently select sprite 10 at 01:A6DF and01:BAFC.
The preceding Gravity Well ordinary initializer selects sprite 0F at 01:A440.

## Retained data

The Frost Shield packet contains the ordinary code span 01:A672..01:A9F6
and charged span 01:BAC8..01:BE58, their shared services and collision data.
State dispatch tables 01:A677,01:A720,01:BACD,01:BB60 have reviewed counts
6,7,6,7. Recovered assembly remains exploratory where caller processor modes
or unrelated indirect dispatch extents are unresolved; raw bytes are retained.

Sprite10 has 63 OAM images. Animation table 3F:8B07 has 20 selectors, whose
reached native scripts and exact bytes are retained. The first 40 bytes
contain their selector offsets. The X3 asset build uses this same image
directory with the transfer programs described below.

The ordinary initializer checks materials 0D/0E and retains the result in
its variant byte. Its startup uploads requests 66, 64 and 62 when the resident flag 1F64
is clear. The contact gate starts at 04, and completing that upload sequence
clears it early. Existing resident graphics use the regular gate countdown.
The ordinary actor starts at 16 subpixels per update. After windup,
horizontal acceleration is 16 on land or 8 in water. The cap of 1024
or 768 is applied after movement. Vertical steering samples the pad
every eight local updates. Bubble requests follow the global clock.

The first impact rebounds with a quarter of reversed horizontal speed.
The following contact retires the ice. At 01:A899, 01:A8C1 and 01:A8FA
losing support leads to 01:A90D. Expiry follows the same path. The
01:A93A service requests four fragments and cue 2C. In contrast,
01:A869 calls 04:D757 for a single child 09/01 at the saved contact
coordinates (+33/+35). The controller emits a separate request for it.

## Charged dispatch review

01:BB6E samples the arm attachment through 01:8C24. Pose index zero
in the lookup result at 39:9000 cancels the attachment. Selector 0A
must reach its final marker with one tick remaining before 02:DF16
tests water. This service requires bit 0 at 1F53 and checks stage 04
at Y=03C0 or stage 0B at Y=0830 (camera X below 1000) or 0200.
01:BE34 checks the center and 16 pixels above it separately.

Dry selector 0C enters phase 04 with the initial 0168 countdown.
01:BC07 decrements it as a word. Expiry requests debris and child
21/80 through 01:BD43. Child initialization 01:BB25 starts the
B4 timer, followed by ground checks every update and a new effect
on every eighth global tick with ground contact. Wet selector 0D
instead enters phase 08, rising until the surface, then phase 0A
with an F0 countdown. The four velocity words at 06:BAE6 are
0, -32, 0, 32 indexed by bits 5..6 of the global clock.
These observations are static. No charged runtime parity is implied.

## Regeneration and validation

~~~powershell
dotnet run --project EnemyExtractor -- --rom <X3-USA.sfc> --player-weapon x3-frost-shield --output <new-directory>
~~~

The eight outputs include source.json, frames.json, animations.json,
ordinary.asm, ordinary-recovery.json, charged.asm, charged-recovery.json
and X3FrostShieldData.g.cs. Keep the generated C# file in
XSharp/Engine/Players and the other seven files in native.
The X3 ROM test checks two loops for each compiled animation against
the original bytes, plus the 72 ordinary and 36 charged data bytes.
The separate x3-gravity-well key regenerates the earlier six-file packet
under its corrected identity.

All 128 EnemyExtractor tests pass with X1/X2/X3 source ROMs enabled.
The Frost Shield identity test checks selection 0E, actor ids, independent
sprite instructions, all 63 images, all 20 script selectors, exact source
segments and byte-identical repeated exports. Routing the key to Gravity
Well reproduces the regression: expected selection 14, actual 12.

X3FrostShieldControl implements the ordinary controller with a terrain
callback and explicit effect requests. X3ChargedFrostShieldControl handles the held,
floating and detached phases. The host supplies the gun pose, camera,
water threshold, terrain and up to eight ordered projectile slots.
The charged controller requests child creation, debris and reflection.
It reports the intercepted slot to the caller for removal.

At 01:BC29 the held shield scans projectiles before 01:BBF4 reattaches
it to the arm. 04:CC0E checks the prior visibility flag and scans 1318
through 1517 in steps of 40 hex. Empty slots and flag 40 are skipped.
04:CC5C compares integer coordinates including touching edges. Response
0D continues the scan, zero ends it without removal and other nonzero
values clear one slot. The turn test places a projectile at the outer
corner on the previous side of the arm and checks the following tick
as well. These tests exercise the controller in isolation.

## Gameplay integration

The X3 asset package registers `frost_shield` during level precache. To try it
in LevelSandbox with X3 assets, set `XSHARP_WEAPONS=frost_shield` and
`XSHARP_WEAPON=frost_shield`. Equip X3 arms to test the charged release.
The Penguin demo does not require this package.

The actor uses the ordinary and charged controls, world collisions, arm
poses, child allocation and X3 sound requests. The common receiver at
$06:E537 gives 5 damage for both $0D and $16 before target overrides.
The inventory stores 256 units per point. Base costs are 256 and 768.
`XSharp.LevelSmoke --penguin 0 --frost-shield --asset-package=<X3 assembly>`
checks travel, charge release, a mid-shield save and restore, facing,
child expiry and debits with muted audio.

## Projectile graphics

The X3 asset build reads the existing X3 source through
`build/X3ProjectileResources.targets` and embeds `Weapons/X3/FrostShield.bin`.
A supplied `Weapons/X3/FrostShieldX3.json` still takes precedence.
Both paths use complete frames without a second ice overlay. No image
file changes are required. Rebuild XSharp.Assets.X3 to refresh the packet.

$01:A6D8 assigns sprite $10 and transfer table $05:E485. Palette $4E
at $06:8441 points to $0C:B060. The ordinary program loads $2C:DE20
on five rows from VRAM word $6300 to $6700, retaining the gap at $6680.
Image numbers below are decimal. The charged sequence at $3F:8CC0
starts at image 41. Image 43 still draws tiles from 41 while preparing
the charged debris, detached ice and trail. The dry fragment and child
selectors at $3F:8D0A and $3F:8D0F refer back to images 12 and 23.
Their OBJ lists require the charged tiles at $53/$54/$63/$64. The packet
records the image index separately so they decode after that upload.
The ordinary fragment uses image 19. The wet fragment uses image 62.

X3ProjectileArtTests checks all 63 centered assemblies against independent
decoding, including the unused selector 11. FrostShieldUsesAnchoredWeaponPixelsFromTheMovie
retains the GPU checks of opaque RGB555 samples at local coordinates for
images 0, 6, 14, 24, 41..44 and 50..53 from Frost Shield.bk2
(BSNESv115+, normal speed). The old sample for 14 only covered the body
through local x = 7. Three exhaust objects contribute 79 additional
pixels to the 162 sampled ones. New full-frame DX9 checks cover that
exhaust and the charged selectors 14 and 15. These are texture checks
before world placement, clipping or inter-actor ordering.

With XSHARP_TEST_ROM_X3 set, X3ProjectileArtMatchesTransfersInAnimationOrder
runs the original transfers in script order against fresh VRAM for each
selector group. It covers ordinary dry and wet sequences, the charged
shield with detached ice and trail, the submerged shield with fragments,
and the unused selector 11. These are independent image dependency checks,
not a claim that all selector groups run in normal gameplay.

## Projectile interception

Projectile interception uses IEnemyProjectile
on shared shots and native contacts. See the slot tests below. The muted X3 stage 04 smoke covers submerged travel, bubbles,
charged rise, bobbing and slot retirement after all fragments disappear.
Exact response groups, cosmetic effects, original underwater timing, audio
playback and full movie parity still need verification.

## [Movie regression checks](../x23-movies/README.md)

$04:A412 and $06:B380[7] allow two ordinary shots. $04:A4CA requires
an empty family for the charged shot. Compare 168 against 573 and 583.
The resident graphics flag at $1F64 changes the initial disable interval
from two to four ticks. The movie covers dry flight only.

Underwater $01:A7BC requests a bubble every eight global ticks. $01:A962
allocates via $02:D859 before sampling RNG. Effect 0C/42 starts 12 pixels
behind the projectile. Indices 7..10 (+16 right) select twice the word at
$06:E18E and the vertical word at $06:E110. $02:D7C2 integrates before
the $01:F69A high-byte test. A vertical velocity in 0200..02FF retains
its fraction and stops accelerating. Only a higher integer byte forces
0200. See the [shared water effect review](../../enemies/native/review/X3-MineTortoise.md#shared-water-effect-0c). LevelSmoke exercises stage 04 at (3040,1040). The bubble uses
group $1A selector 2 from the shared X3 weapon effect package. The test
checks the 40-tick sequence and the loop at tick 20. The alternate
$1F40 surface remains unverified.

## Ordinary shield against the Catfish Crablaster

In `Frost Shield.bk2` the first ordinary shot enters $10D8 on frame 168.
The Crablaster in $0D58 initializes at (1952 + 231/256, 1168 + 23/256)
on 242. Its 48th active update fires the first volley on 290 before
checking the weapon. The horizontal centers on 289 are 1913 and 1952,
39 pixels apart. On 290 they are 1917 and 1952. Their half-widths
are 14 and 23. The inclusive overlap of three pixels places the saved
contact at (1930, 1163) through [$04:D781](../native-code/x3/x3-service-04d757.md).

Receiver 02 takes 15 damage from column $0D at $06:E55D. The captured
12 HP are exhausted. [$04:CF5C](../native-code/x3/x3-buster-hit.md)
selects weapon routine 06 and preserves the open damage gate and phase 02
for the rest of that pass. A positive remainder at $04:CF44 instead
selects 08, clears the phase and closes the gate immediately. For actor
$0D, routines 04 and 06 dispatch to $01:A80E, while 08 requests the
single stationary impact at $01:A869. On 291 the captured lethal branch
starts the eight-tick gate, requests four fragments and reverses VX
from +848 to -212 with native VY +768. A later ordinary shot receives
its second lethal hit in flight on 2043. The latch at +3B bypasses
fragment emission and the draw call on 2044. The slot clears on 2045.

[$04:C0F7](../native-code/x3/x3-service-04c0f7.md) reads terrain offsets,
half-extents and side inset from descriptor bytes +05 through +09.
The rebound uses $06:B9EA with terrain half-height 5 and damage
half-height 7. On 342 the requested Y is 1175.75. The four-pixel
floor extension reaches material $3B at 1184. The snapped Y is 1178.75
and stored native VY stays at -864. The damage box expands on 417 but
the support box stays ten pixels wide and ten high. The draw flag
clears on 502 and the slot on 503.

`OrdinaryFrostShieldReplaysCrablasterAndCatfishFloor` supplies the launch
pose, retained slot fractions and receiver placement. It uses the exported
Catfish foreground, evaluates the receiver through its first volley and
checks the weapon against the 174 existing samples through 341. The
grounded interval supplies the recorded recovery gate and a fixed in-range
camera until the last two camera samples. It checks stationary motion,
phase, timer and visibility, plus animation transitions. Cases with
15 and 16 starting HP are synthetic boundary checks. Player movement,
camera tracking, enemy streaming, the other actors and the rest of the
movie remain outside this regression.

## Fragment motion and allocation

The ordinary shatter at $01:A93A uses selector 4. Charged $01:BD9E
reads $06:BAE2 for selectors 14 (dry) and 17 (wet). Each makes four
$02:D9A8 calls. Each successful allocation initializes effect $37 with
the integer impact position and the small slot's previous fractions.
$02:FD23 samples two random words per fragment. $06:DAE6 and $06:DAF6
match the X2 Crystal Hunter speed tables. Acceleration subtracts 48 from
native VY each tick. $02:D58A culls before motion with a 64-pixel margin.
The low bit of age and bit 5 of the relative slot offset select visibility.

Frost Shield.bk2 at frames 291 and 3166 supplies eight fragment tracks.
The controller checks six ages per fragment from observed speed indices.
The integration test checks all 544 live samples (277 regular, 267 charged)
plus retirement. It supplies prior slot fractions, parent position and
facing, and the recorded camera. $02:D636 hides pieces outside a 32-pixel
margin even while they remain active. The RNG starts from the preceding
frame with six and one intervening draws respectively. The test checks
the next eight draws via the resulting state and trajectories. The rest
of the stage's RNG schedule remains outside this check.

## Weapon launch and slot reuse

$01:A6A0 and $01:BAF6 use $01:8B99 for regular projectile placement.
$02:D8C6 searches nine 64-byte slots at $10D8. Assigning integer X/Y
leaves fractions +4/+7 intact. The detached ice at $01:BD5A likewise
takes the parent's whole pixels and the child's slot fractions.
With original slots enabled, Frost Shield and Tornado Fang share this
pool, isolated from overlapping X1 addresses in mixed profiles. Tests
seed prior occupancy and fractions. The detached-child reuse test is
synthetic. These checks do not simulate every other X3 slot owner.

## Detached ice ground effect

In Frost Shield.bk2 the child in $1118 launches at 4976, grazes the
ceiling from 4985 through 4989 and reaches the floor at 5024. Ground
contact with $09CC divisible by eight changes VX from 256 to 768 and
calls $01:BD65. Effect $10/00 at $18D8 points back to $1118. Its
$02:F36F service copies only the integer coordinates before testing
the animation marker. Selector 16 begins hidden at image 58, draws
58,59,59,60,60,61 on the following ticks and retires on 5031.

The regenerated frost-trail.csv stores frames 4976-5031. The controller
test supplies the observed terrain flags and integer contact planes,
then checks the trajectory, stored speeds, effect position, visibility,
image and countdown. It does not validate the Catfish collision map.
The integration test DetachedFrostShieldResolvesCatfishCeilingAndFloorFromTiles
loads the foreground from the exported X3/05.xlevel (Catfish) through
JsonLevelLoader.ApplyGeometry, independently of the GPU. The ceiling
ends at X=1856 and the floor starts at Y=1184. The test supplies launch
state, effect slot history and clock. The weapon resolves contacts from
the actual layout without recorded flags. The mirrored run uses synthetic
tiles. The check covers this trajectory only, without other stage actors.

$01:BCB0 calls $04:C0F7. $04:C1E5 probes the moving side at the center
and five pixels inside each corner. $04:C126 compares integer Y words
and probes the center, left and right at the new X. On frame 4990 the
left probe reaches 1856, clearing the ceiling. Sweeping at the preceding
X incorrectly kept the child two pixels lower. $04:C4F7 adds four pixels
to the floor probe and $04:C5EB places the bottom one pixel above the
tile, retaining the low byte.

X3 USA $04:C296 and $04:C3E9 dispatch materials 1..12 to $04:C716
(no side or ceiling contact). The floor table at $04:C553 dispatches
these to $04:C627..C7B0. Only the first probe has bit 7 set in $08,
cleared at $04:C1B0 before testing the corners. A center probe contacts
when its one-based local Y exceeds the surface sample. The half and
quarter gradients use (local X + 1) just like SnesSlopeSurface. Place
the bottom one pixel above that surface, retaining the Y fraction.
DetachedFrostShieldSamplesSlopeAtItsCenter checks all twelve shapes and
both corner-only cases with a synthetic arc. This is a static ROM
derivation, independent of the flat Catfish movie segment. Conveyor
drift on attributed slopes remains unverified.

The muted LevelSmoke separately requires the moving projectile to accelerate
a leftward child and an attached visible trail on the Penguin map.

## Charged attachment and retirement

See [charged-shield.csv evidence](../x23-movies/README.md#charged-frost-shield).
The first animation tick occurs on allocation. The 360-tick dry timer
starts counting down after phase 04 begins. Expiry writes B4 to +3A,
clears the pose request and creates the detached child. On break, the
parent immediately stops drawing and dealing damage. $01:BD2A waits for
$0A82 to clear before advancing the removal phase. $02:D9A8 increments
this shared count on successful allocation of effect $37. The retirement
path at $02:FDD2 decrements it. XSharp checks live ice fragments, including
those from the child, so exhausted effect slots cannot leave stale counts.
Other weapon families sharing this native counter are outside this check.

The two horizontal dash exits use image 57 on the last recovery tick
and image 27 on the following fall tick. The latter has no gun socket.
The XSharp player tests cover both a directional exit and all eight
recovery ticks without steering. Absolute OAM positions across all poses
and reproduction of the original damage freeze remain separate checks.

### Movement and the gun socket

The held weapon calls $01:8C24 on each update. It reads the current
player image from $09EF and uses the normal gun table at $39:9000.
Images 32 through 34 in the ascent script at $3F:CFD3 use right-facing
offsets (29,-7), (23,-9) and (22,-9). Falling starts with image 34 at
$3F:CFEC, then advances to 35 and 36 with (23,-8) and (23,-7).
Frost Shield.bk2 frames 2762 through 2764 show the first falling
offset before the change at 2765. Frames 5340 through 5347 show
the two ascent transitions at 5343 and 5347.

Ladder entry and top transitions ($3F:CE50, CE58 and CE63) use
images 67, 72 or 73. All three have zero entries in the socket table.
The firing image on the ladder is 74 with offset (14,-9). Wall slide
images 44, 45 and 46 have valid sockets even after the facing reverses.
Only Tornado Fang remaps 45 and 46 at $01:BEC8. Wall kicks continue
with 47 and 48. X3HeldShield tests exercise both sides through the turn
and kick, and check that a forming shield retires on ladder transitions.

### Walking and changing the firing row

X3 $04:83EC initializes selector $0C plus the row offset at +6F.
The ten phases at $3F:CEE3 and $3F:CF88 have the same durations as
their X1 and X2 equivalents. The plain and firing rows have different
durations. $04:A3D8 saves +13, selects the firing row at the current
phase (+0F masked with $0F), then restores +13 at $04:A400.
The walk advances before the weapon pass. A shot on the last tick
of a phase samples the next gun offset. On import an initialized
walk ($04/02) carries its phase, countdown, row and shot timer.
A pending walk ($04/00) still has the previous controller's image.

In Frost Shield.bk2 frame 3818 the player has image 12 with three
ticks left. Frames 3819 and 3820 retain the phase with image 22
and two then one tick left. Frame 3821 wraps to image 13.
X3HeldShieldWalking compares the ten images and relative gun positions
through frame 3850 against charged-shield.csv. The fixture faces
right. The leftward case mirrors the offsets. These tests use a
local floor and preserve the weapon slot fractions. They do not
establish whole-scene or pixel parity.

### Vertical dash

The X3 USA air-dash dispatcher at $04:A95B and $04:A9D4 admits the
upward branch with a held shield. State $68 selects $20 at $04:8C05.
The animation table at $3F:D09E resolves that row to $3F:D248.
The entry update consumes the first tick of image 22. Only two visible
updates retain the gun offset (+/-26, -5) before image 23. The gun
lookup at $01:8C24 masks $09EF with $7F. Table $39:9000 has no socket
for images 23 through 28 or 40. Losing it during formation ($01:BB6E)
retires the shield without debris. After formation ($01:BBDF/$01:BBF4)
the failure reaches $01:BD9E and requests four ice fragments. Neither
path launches the detached child used on timer expiry.

The transition request to $6A keeps the outgoing image. The first
recovery update selects $21 ($3F:D25F) at $04:8BCA. The recovery
countdown starts at eight. Steering or expiry at $04:8BED exits
before the animation advance. The unsteered gun lookup therefore
sees images 27, 26 and 40 for two, three and three updates respectively.

The Catfish scene-memory captures confirm the player image and timer
at six entries, starting at 348, 406, 504 and 562 in *neons to heart tank*
and 802 and 860 in *climbing to body armor*. These recordings establish
the dash timing alone. The combined shield interaction is covered by
X3ShieldDash integration tests against the ROM tables, including both
directions, formation, active ice and recovery exits. Full scene and
recovery artwork parity remain unverified.

## Projectile interception in Frost Shield.bk2

The held, dry shield scans before reattachment ($01:BC29, $04:CC0E).
The contact byte at +28 is independent of how the projectile responds to
incoming buster hits. XSharp uses IEnemyProjectile.ShieldResponse when
supplied, with ContactDamage as the default. Hornet's tracker uses 2 and
its bees and volley use 3. The shield notifies the owner before retiring
the first matching slot. Flag $40 maps to ExcludeFromShieldScan. Shared EnemyShot actors participate without
claiming a native ID. Native X2 dispatchers expose projectile slot order
through ControllerPriority. Ties follow entity enumeration order.

The [scan fixture](../x23-movies/shield-scan.csv) uses the previous sample's
live shots and signed center offsets from bank 06 ($D14D, $D17D, $D173,
$D1F9). Tests spawn probes in reverse creation order with recorded bounds
and compare removal against the next slot snapshot on 2969-2973 and
3134-3137. Slots $1318 (03), $1458 (04) and $1418 (09) clear on frames
2972, 2973 and 3137 respectively. The last is an exact edge contact at
25 pixels of separation (17 + 8). The clear events agree with the ROM
scan. These tests supply incoming shots and do not verify enemy AI,
slot allocation or the accuracy of individual enemy contact metadata.

## Reflection impact

Both $01:A869 and $01:BD19 call $04:D757. Its $02:D859 allocation can
fail without blocking retirement. On success it writes effect $09/01,
copies the saved integer coordinates from +33/+35 and clears VX. The
effect table at $80:F527 maps $09 via $80:F5DC to $01:F4DE. This is
the stationary branch, distinct from subtypes with the high bit set.

Sprite $17 at $3F:8045 resolves to $3F:A97E. Selector 1 at $3F:A9A5
contains 05 00 00, 02 00 01, 02 80 02. The initial call to $04:B94A
decrements the first delay immediately. The marker retires the effect
at one tick remaining, giving visible durations of 4, 2 and 1 updates.
XSharp uses group $17 selector 1 and palette $1C from the X3 weapon
effect package. The source test compares all three images and pivots.
See [X3 presentation checks](../x3-presentation-checks.md) for the
extraction command and limits of this evidence.

ReflectedFrostShieldEmitsOneImpactAtSavedContact displaces each weapon
after latching the contact and checks that a single effect uses the
saved location. The dry LevelSmoke case exercises the public Reflect
path. It injects reflection rather than testing enemy eligibility.
