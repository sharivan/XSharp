# Tornado Fang source packet and functional controller

X3 USA, headerless SHA1 `B226F7EC59283B05C1E276E2F433893F45027CAC`.
The optional X3 asset package registers the playable `tornado_fang` controller.
Simulation, native indexed art and audio remain separate; an X1-only host does
not mount or precache this weapon. This is a functional source-based port, not
a claim of complete original-game movie or per-receiver parity.

The player-weapon directory is `80:F7A8`, reached by `00:DC03`. Its ordinary
actor `0E` calls `01:A9F6` and charged actor `17` calls `01:BE58`.
`80:F8D8` belongs to a different projectile pool and must not be used to
identify player weapons by the same index.

Selection `10` routes through `06:B38B` / `06:B396` to these actors. Base
energy is `0100`, with an additional `0200` for charge. The ordinary controller
distinguishes a first shot and a subsequent two-drill volley by another regular
player-weapon slot's status bit40. It retains a60-update admission marker,
staged five-byte motion rows, contact drilling, reflection and delayed removal.
The charged controller follows native player-image gun offsets, requires held
Shot and remaining energy, periodically debits energy and changes wall pose.
See the retained instructions and `source.json` for the surrounding services.

The held-input check at `$04:B7C5` reads the charge phase and blink level
before advancing the counter. A qualifying drill requires level one and at
least a whole energy point. An existing drill blocks a second admission.
At `$04:B807` the vertical dash is cancelled before searching the nine
weapon records. Both search outcomes reach `$04:B821` and the stock reset.
With a full pool X falls, consumes the charge and starts no new firing pose.
Holding Shot after a slot opens starts a fresh charge. Horizontal dash stays
active. Creation costs zero and only an attached drill can bill sustain.

`ChargedFangConsumesStockEvenWhenAllNineSlotsAreReserved` exercises the
full-pool branch with synthetic reservations. The original-game trace in
the cloud review at `e6b6396b` isolates the same branch. This test does
not imply that all nine records fill during the recorded Catfish route.

All42 OAM images and15 animation selectors use sprite13. Ordinary poses0..35
have a zero DMA descriptor: their tiles come from selection's raw program27,
not a per-image upload. Charged rendering additionally cycles programs29..2C.
The exporter resolves these four phases into a separate48-frame atlas, retaining
native pivots and verifying that no OAM part samples an unloaded tile. Charged
attachment writes an OAM image directly: poses16/17 are additional air poses,
not animation selectors. Release14 uses images12/36/13/37/40/39/41/38 and retains
the final attached collision-box pointer. All these images have four upload
phases. Before the first29 upload, rendering retains the resident27 graphics.
Projectile
palette50 uses destination offset30; player palette110 uses the common player
loader. The common receiver reflects ordinary0E and accepts charged17 for1
damage; this is a receiver policy, not a universal ordinary damage value.

Regenerate the complete device-free packet and art with:

```powershell
dotnet run --project EnemyExtractor -- --rom XSharp/Assets/ROMs/ZeroIsJegue.mmx --player-weapon x3-tornado-fang --output <output-directory>
```

Validation:93 EnemyExtractor tests passed with the local X2 and X3 ROMs enabled,
including dispatch/palette/script checks and byte-identical repeated exports of
all14 files. The current extraction regression checks the42-frame ordinary and
48-frame charged atlases with no missing tiles and byte-identical exports.

## Functional host adapter

The ordinary shot uses the native eight-update advance, remaining wait to60,
signed32/256 acceleration and3-pixel cap (4 in water). A second request while the
first admission marker is active creates two opposite vertical motion paths,
with at most three active Fang actors. Child allocation does not charge energy
twice. Reflection has a separate non-damaging arc. Accepted custom receiver
contacts use a bounded drilling/backoff policy and16-update contact cooldown.

The charged drill follows gun-image offsets, retains X's firing pose, cycles
raw uploads every other accepted update and retires on Shot release or empty
energy ($01:AF4A). The separate routine 04 arc ($01:BF1B) remains available
in the controller. Its gameplay trigger is unconfirmed.
The wall-contact pose uses its source collision box, including its zero extent.
All graphics/player palettes and native Common audio are prepared during level
loading. Cue44 also serves Blady; cue45 now has a regenerable semantic clip name
and matching individual manifest. The rename map retains the original hash name.

Deployment at $04:B7C5 has no additional cost. The sustain price is $0100
base plus $0200 extra, with shared X3 armor discounts. At BEBA..BEC4,
every 64 accepted updates request kind 04 through
04:A556/A55A. **04 is a request kind, not four fractional energy units.** That
helper reads the same base/extra tables, discounts them separately and clamps
remaining energy to zero. The generated data retains both costs; functional
tests cover no helmet, helmet, body alone and matching helmet+body.

In Sandbox, use:

```text
weapon_give tornado_fang
weapon_select tornado_fang
player_armor_arms x3
```

Or start with `XSHARP_WEAPONS=tornado_fang`; the X3 data package must be mounted.
An initial press fires an ordinary shot. Keep holding Shot to deploy and
sustain the charged drill once the ordinary drill clears. Release to stop it.
The ordinary shot's price is separate.

## Validation and remaining fidelity

The focused device-free tests cover launch paths, waiting/acceleration, bounded
admission, reflected arcs, attachment, hitboxes, upload clock, native periodic
cost/discounts, cached creation and binary continuation. ROM-enabled extraction
tests check dispatch, deterministic exports, all phase/pose tiles and cost data.
The muted D3D9 smoke exercises real input, energy, ordinary/split/charged shots,
receiver damage, release, depletion, 40-update save continuation and ordinary BK2
continuation. The smoke also checks that no sheets or sounds load during play.
Use `tests/XSharp.LevelSmoke --penguin 0 --tornado-fang` with the X3 asset package;
`--original-object-slots` repeats the checks with constrained weapon allocation.

Remaining work is explicit: native per-receiver damage/negative-response
handlers, victim shared cooldown semantics, exact host subframe gun projection,
wall contact edge cases, X3 destructible-map import recipes and full original movie/PPU parity.
The adapter exposes native weapon columns0E/17 for reviewed receivers; its generic
fallback damage is2/1 and must not be mistaken for every original target's row.


## Drill contact debris

$01:ABDC and $01:C046 allocate effect $10 from the shared 40-slot pool
at $1818. Both select animation $0B on sheet $13 and invert the drill's
horizontal facing. The ordinary path samples the saved contact (+33/+35)
before the next movement. The wall path places the origin four pixels
opposite the drill direction and four pixels up. The charged contact counter
requests the effect on each sixteenth contact. Sound $45 follows successful
allocation. The pool-full branch skips both the visual and the cue.

The [capture extractor](../../../tools/parity/extract_x23_movie_checks.py)
identifies the effect by sheet and script pointer $8DB0. The recorded
[360 samples](../x23-movies/drill-debris.csv) cover twelve ordinary and
twelve charged emissions. Images 20 through 26 last two ticks each. Image
27 lasts one tick before removal. The effect uses the existing precached
atlas and retains its animation clock and slot through save/load.

Movie tests feed the captured receiver responses, then check emission
timing and position. A separate entity test checks each image and lifetime.
The wall test covers suppression with all 40 slots occupied. The muted
level smoke checks live contact, cue request, visible actor and continuation
through saves and BK2 playback. This does not compare rendered pixels or
prove the receiver AI independently reproduces every contact.

## [Movie regression checks](../x23-movies/README.md)

The recorded trajectories supersede the previous symmetric speed clamp.
$01:AA56 stores a negative limit in both directions (-768 dry, -1024 wet).
$01:AB19..AB35 integrates before the sign branches. The right shot reaches
+1920 on frame 396. The left shot moves by -32 and stores -768 on 704,
then stores -800 on 705. $01:AB9B reads both words even on the zero-duration
terminator. Keep these registers even though translation stops.
$01:AC1D latches disabled=1 on 1343. Frames 1344-1346 alternate 6/8/6.
$01:AAC5 counts down only in phase 6, allowing another latch on 1373.

## Charged drill reuse of a previous weapon slot

In the X3 USA recording, the first charged drill appears at frame 784.
The previous ordinary shot at $10D8 has already moved once while invisible
and requested routine 0A. Its next dispatch frees the slot at $02:D933.
That routine leaves the speed words (+1A/+1C), script pointer (+14)
and countdown (+13) intact. The same sequence occurs before frame 1820.

| Final motion | Slot free | Charged interval | Stored VX | Stored VY | Cursor | Countdown |
| --- | --- | --- | ---: | ---: | --- | ---: |
| 752 | 753 | 784–1202 | -2304 | 0 | $8D60 | 1 |
| 1753 | 1754 | 1820–1884 | 448 | 0 | $8D69 | 2 |

`charged.asm` shows $01:BE69 initializing the gun, pose and clocks.
$01:BEB4 keeps the drill attached by projecting the player socket.
The retained velocities are in 1/256 pixel units with positive Y upward.
They do not move the attached drill. The retained cursor can belong to
an unrelated weapon. Only $01:BF1B starts the detached script and
replaces both velocities.

`TornadoFangSlot` tests exercise ordinary retirement, slot reuse and
the first three charged updates with fixed camera edges. A second-slot
case supplies a signed vertical speed and a different script. With
`XSHARP_TEST_X3_CAPTURES` set, the optional record check uses
`Tornado Fang/scene-memory.bin` from the movie manifest. It compares
1,152 ordinary samples across all nine launches, followed by 484 charged
samples across both uses. Recorded launch data, previous camera,
receiver responses, player pose, requested position and Shot input
remain external to this controller check. It does not cover full-scene
playback or other weapon families writing the same slot.

## World-space drill contact

In Tornado Fang.bk2 the ordinary shots at frames 276 and 643 reference
$06:BA32 with opposite facing bits. The local center is (-5,0), with
half extents (9,7). The native controller already reflects this for the
right shot. Returning that oriented offset directly to Entity.Hitbox
reflected it a second time, moving the right contact ten pixels back.
TornadoFangContactCenterFollowsTheDrillTip checks both world-space boxes
through the actual spawned weapon. The charged pose table at $06:BAEE
uses the same facing convention.

## Repeated contacts and retirement

The three ordinary drills at frames 1343, 1420 and 1508 latch six, four
and two contacts respectively. $01:A9FB sends responses 06 and 08 to
$01:AC1D. The live target in $0E18 gives 08 at 1508 (phase reset and
disable byte 1). At 1538 it enters routine 04 and disappears on the
next frame. That contact gives 06 with phase 4 and disable byte 0.
Both inhibit further hits until drilling starts. XSharp maps the latter
case using projected lethal damage before health is subtracted. Other
receiver classes still need independent verification.

$01:AB43 tests the previous draw flag after integrating movement, before
advancing the animation. $02:D636 uses the previous camera with 32 pixels
of margin. Frames 1516, 1600 and 1622 clear the draw flag. The following
frames keep the final motion but skip the animation tick and enter routine
0A. XSharp retires the gameplay actor there. The native bookkeeping slot
clears one frame later.

## Crablaster contact

X3 USA $07:B6A1 initializes 12 HP, resistance row 2 and body $06:BDC3
(center 0,+2, half extents 23,14). $04:CEDE selects $06:E55D from the
offset table at $06:E4A5. Columns $0E and $17 specify 2 and 6 damage.
CrablasterAcceptsTornadoFangThroughTheShell exercises both weapons against
a newly spawned actor. The charged value comes from static analysis.

In Tornado Fang.bk2, WRAM $0D58+27 masked with $7F falls to 10,8,6,4,2
on frames 1343,1373,1403,1433,1463. At 1493 the drill changes state but
the same slot still has 2 HP and +3B is set. $07:B714 skips $04:CB74
when +3B is set. Do not count that contact as killing this actor.
$0E18 reaches 10,8,6,4,2,0 on 1420,1450,1480,1508,1510,1538.
$07:B6F2 clears +30 on frame 1509 before the shell transition at 1510.
A shared unconditional 16-frame immunity would discard the second hit.
The attached discharge at $1318 takes the 1493 hit, dropping from 8 to 6 HP.
The two engine actors use separate HP and drill timers. Body $07:B817 fires
after 48 active ticks. $07:B889 selects image 1 on shell loss. $07:B839
waits 4 then 29 active ticks before launching the attached discharge.
$07:B786 probes 24 pixels ahead at heights 9 and 17 relative to the pivot.
The import boundary converts bit 7 into CeilingMounted.
$04:F19C and $04:F1E3 use a signed countdown from $30 for a destroyed ring.
The engine tests the 49th decrement in a separate synthetic encounter.
This event does not occur during the captured window.

Regenerate the animation metadata with EnemyExtractor using the X3 USA ROM,
`--animation-assembly 20 --animation-count 16` and output
`XSharp.Enemies.X3/Assets/Enemies/Crablaster.animations.json`.
The movie check extractor writes crablaster.csv for both bodies.
For regular drills, $01:AA2A calls the image-indexed muzzle routine at
$01:8B99. The X3 player pose supplies the integer coordinates. With original
slots enabled, allocation follows the first-free scan at $02:D8C6 (nine
64-byte records starting at $10D8). Bytes +4 and +7 keep their previous
subpixel values. These tests seed the initial slot state and do not model
prior occupants from other weapon families.

CrablasterReplaysDrillContactsAndShellTransition initializes the bodies and
clock, fires from three recorded player poses and checks all 12 impacts
as outputs. Each shot runs its own position, velocity, animation and drill
response. Both receivers check weapons after movement, avoiding a one-tick
loss on the initial stun. The default X3 scheduler now admits player shots in
the firing update and keeps the late Frost Shield pool after items. The 389
body samples do not cover autonomous player input or camera spawning. The
movie ends these samples at offscreen removal or death. The separate checks below cover breakup and patrol.

### X3 receiver damage

The body and attached discharge both have +28 = 2 in the captured fight
(body $0D58 on frame 1343 and discharge $1318 on 1493). The discharge
initializer $04:F094 explicitly sets this byte. The common damage dispatch
$04:CEDE adds the weapon column to the offset at $06:E4A5 + 2 * receiver.
Receiver 02 starts at $06:E55D. Its 38 bytes have no high-bit handlers.
The lateral sparks use $04:F100 and $04:F1A9 without the $04:CB74 weapon
scan. They remain eligible for the separate Frost Shield scan.

| X3 column | Attack | Common | Body and discharge |
| --- | --- | ---: | ---: |
| 03 | Charged buster | 8 | 9 |
| 0D | Frost Shield | 5 | 15 |
| 16 | Charged Frost Shield | 5 | 15 |
| 1D | Arm orb | 10 | 9 |
| 1F | Cross core | 30 | 18 |
| 20 | Cross ray | 30 | 9 |

Regenerate with `python tools/parity/extract_x3_buster_damage.py --rom <X3-USA>`
and repeat with `--check`. The optional X3 enemy assembly owns receiver 02.
Tests exercise all 38 lookup columns, including zero values, and launch
four actual buster variants against a body with extra HP to avoid damage
clamping. The table does not establish that every attack can connect.
For instance, $04:CB74 skips columns 0C and 15 before damage dispatch.
Other games and custom damage profiles retain their fallback values.

### Crablaster terrain probes (X3 USA)

$04:BE4F returns a map attribute byte. $07:B786 checks the point 24 pixels
ahead and 9 toward the supporting surface with BIT $03, then tests 17
toward the surface with AND $07. A stride requires zero on the first test
and nonzero on the second. Thus $34 allows clearance and $38 does not
provide support. Ceiling mounting reverses the vertical offsets.
$07:B766 and $07:B8C4 consume the animation flags. With no hits, starting
at the first active update, the two 48-tick volley intervals lead to rest
on tick 97, a probe on 106, two 2-pixel shifts on 126 and 131 and rest
on 146. These are synthetic controller tests derived from the code and
animation table, outside the recorded encounters.

$04:F058 zeroes both spark probe offsets. $04:F100 and $04:F1A9 each
test the low nibble after movement. Water ($0D) ends a spark even though
it is passable to the player. After 96 updates the last 48 count down
before movement, with visibility masks 1, 3 and 7 at thresholds 32 and 16.
The lifetime test isolates the controller from camera retirement.

### Crablaster shell breakup

$07:B889 calls $02:D9C0 four times with selectors 4 through 7. They
are images 13 through 16 on the body's sheet $20. The $2B effects
use the first free $1818 slots, preserve the previous +4/+7 fractions
and replace the integer coordinate words with the body's position.
$02:FD23 draws two random values per initialized effect. Each low byte
masked by $0E selects a signed word from $06:DAE6 and $06:DAF6.
$02:D6F8 subtracts 48 from the upward velocity before moving.

The shared X2 Crystal Hunter / X3 Frost Shield fragment motion implements
the same integration and slot parity. $02:D58A checks the old position
against a 64-pixel margin before moving. $02:D636 checks the new position
against a 32-pixel margin for drawing. The effect runs after camera
movement. Using the preceding camera would incorrectly hide slot 9 at
frame 1451, when the left edge moves from 1953 to 1952 and X is 1920.

| Break frame | Slots | Seed before effects | Seed after effects | Samples |
| --- | --- | --- | --- | ---: |
| 1435 | 7, 8, 9, 10 | 455A | D127 | 178 |
| 1510 | 3, 7, 8, 9 | 8D9F | 7173 | 222 |

CrablasterShellMatchesMovieUntilEachPieceRetires triggers shell loss via
a drill hit. The fixture supplies occupied slots, prior fractions,
camera positions and the previous frame's RNG with one advance before
initialization. Positions, velocities, image indices, draw flags, removal
ticks and final RNG are outputs. This is an isolated encounter test.
It does not validate the full stage's earlier RNG or rendered pixels.

### Final destruction, drops and extended patrol

The second encounter reaches zero HP at frame 1538. $07:B74F schedules
routine 04, leaving the shell flag alone. On the next actor update
$07:B7CB requests four fragments through $02:D96D. The selector table
at $06:A69F + 4 * $11 gives selectors 8..11 (images 17..20).
Each request consumes a random orientation before its allocation.
Horizontal and vertical bits XOR the parent's facing. $04:D6E0 queues
the common explosion, then $04:D5E5 selects the drop. The eight speed
draws occur at effect initialization. With the frame advance included,
the seed moves from AAB8 to 8170. The sixth draw is F01C and its low
byte selects no drop. The four slots are 4, 5, 6 and 10. The test
reserves the unrelated slots, including the drill effect in slot 2.

$06:BC26 is indexed by the finishing weapon column. The cumulative
bands below follow $06:B473 and the branch targets at $04:D5FD.
Indices and row names are hexadecimal, random bytes are decimal.

| Finishing X3 column | Row | Roll |
| --- | --- | --- |
| 0D, 16, 21 | 07 | 0..127 small HP, 128..255 big HP |
| 07, 10 | 08 | 0..127 small ammo, 128..255 big ammo |
| Other native columns | 05 | 0..177 none, 178..225 small ammo, 226..255 big ammo |

Synthetic lethal contacts check the boundary rolls and the item class and
position. Other-game and custom attacks retain the engine drop policy.
The movie test adds 257 samples covering the four body fragments,
including their orientation. The explosion uses the existing common
effect. Its pixel output and audio waveform were not compared.

On continuous support $07:B924 forces a turn at step count seven.
The initial idle animation ends one counted step without displacement.
Six animated four-pixel strides give a 24-pixel patrol. The turn timer
starts at one and the next volley fires on the following update.
CrablasterRepeatsSevenStepPatrolAndRestartsTwinShots exercises the body
alone on synthetic ground and ceiling for 1107 ticks, checking turns
at 400, 753 and 1106 and twin shots at 48, 401, 754 and 1107.
