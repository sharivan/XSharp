# X1 Intro enemy observations

[Paused investigation, results and open issues](handoff.md)

The seven user movies are consecutive BizHawk 2.11 BSNESv115+ save-state
segments from USA Rev 1. The last 8192 bytes of low WRAM sampled for each
segment match the initial observation in the next segment. No input or RAM
edits were applied. This comparison does not establish whole-machine equality.

Use tools/parity/capture_x1_ride_armor_movie.py with --movie, --rom, --bizhawk
and --output CAPTURES/N for each clip in CLIPS order (0 through 6). Run
`python tools/parity/audit_x1_intro.py CAPTURES docs/parity/x1-intro`.
The original inputs, ROM and full memory dumps are external. Each numbered
file records its own movie and capture hashes. Frame zero precedes input.
Transitions contain frame, slot, type, bytes 1 and 2, unsigned X/Y in
1/256 px and signed horizontal/upward velocity words. Slot data before
initialization can be stale. Unknown IDs remain numeric. A null boundary
means it was not observed in the segment. Only the enemy pool is covered.

| Clip | Inputs | Observations |
| --- | ---: | --- |
| 0 | 2415 | Spiky, Gun Volt, Crusher, first Bee Blader |
| 1 | 703 | Ball De Voux, second Bee Blader |
| 2 | 1108 | Spiky and Bomb Been |
| 3 | 349 | Five Jamminger allocations |
| 4 | 1170 | Two continuing Jammingers and Road Attackers |
| 5 | 489 | Cars before Vile |
| 6 | 3107 | Vile sequence, including unclassified slots |

## Single-session playback

The [Sandbox command](../../demos.md#consecutive-bizhawk-recordings)
loads the seven recordings as one input stream. At each join the parity
host checks the original 8 KiB WRAM boundary, the cumulative input index
and whether playback should still be active. The running simulation
receives only the first saved start and the 9,341 input rows. The console
does not read the reference traces. Each of the six shared boundaries
contributes one observation, giving 9,342 samples with the opening state.

The independent snapshot run still starts a separate input session at
each boundary. It saves and restores the engine during gameplay and the
password screen. The test requires identical CSV data and compares every
scene trace record between the two runs. This checks continuity through
the console, including graphics queues and invisible actors. The traces
only cover the fields recorded by the host.

## Presentation checks on the seven clips

The continuous transfer-timed run checks the following observations in
[slot-replay.json](slot-replay.json). Each count refers to a specific
controller or draw decision. Several actors can be active on one frame.

* [Standing poses](player-stand.md) compare the script cursor, countdown,
  image and atlas cell across 1,565 stationary observations.
* [Camera controllers](camera-locks.md) check 2,112 locks and 2,382
  dynamic lines including allocation, first update and retirement.
* [Checkpoint `$0B`](camera-locks.md#checkpoint-0b-in-the-shared-event-pool)
  occupies shared slot `$1D48` for 80 samples in clip 2.
* [Highway lighting](highway-lifetime.md) covers 25 pending marker
  samples and 164 event samples before the first color scan.
* [Event reservations](event-reservations.md) document the original
  shared pool. The carrier request occupies 185 samples and foreground
  edits occupy five.
* [Imported effects](explosion-import.md) check visibility at sample zero
  before the camera can affect the next submission.
* [Movement requests](player-request.md) retain the outgoing pose for
  64 controller transitions, plus one imported initial pose checked
  separately in the second movie.
* [Passing traffic](highway-cars.md) checks the submitted model,
  palette and frame geometry on 408 initialized car records.
* [Road Attacker chassis](road-chassis.md) compares 4,948 wheel and
  shell records including their independent display flags.
* [Vile's carrier](carrier-slot.md) checks 3,651 enemy records and
  the timing of 54 engine requests and two approach cues.
* [Vile's armor](vile-poses.md) covers 1,806 passenger records including
  the pending spawn, pilot, firing flash and recoil.
* [Stun and rescue shots](rescue-shot.md) cover timing and animation for
  1,010 stun records (22 hidden) and 116 rescue records (three hidden),
  with separate checks for the visible pixels of both effects.
* [Player in the air](player-air.md) covers 1,619 jump and fall poses,
  including the shared apex and firing variants. Previously 558 differed.
* [Buster](semicharged.md) checks 2,909 occupied shot records. It also
  checks the drawing of all 331 semi-charge records, including five
  hidden shots. Nine unobstructed poses have direct RGB555 comparisons.
* [Smoke, dust and armor overlays](traffic-presentation.md) checks 2,438
  records including pending allocations and invisible effects.
* [Road Attacker shots](road-attacker-shot.md) documents the two-part
  assembly and the three right-edge crossings in TAScar.

All seven segments of `transfers0` passed these checks with
`sv_x1_transfer_timing 1`. The same run with save/restore produced an
identical scene trace. Relative to the earlier 22-run report, changes to
existing metrics were confined to 54 logical entity counts (the event
pool and streamed locks) and three hidden entity counts (imported bursts).
The continuous run includes 403 offscreen wheel samples in TAScar and
42 in Cars before Vile. The separate `chain` run advances
through a held update at sample 494 in the first clip. Its smoke and
traffic diverge there and the shot records subsequently diverge too.
The separate `cars`, `local6` and `paced4` runs first differ in the new
Vile pose checks at 200, then in the tired pose at 695. The
[controller analysis](player-request.md) records the earlier divergence
in music transfer timing. These runs remain diagnostics.

The [frame advance comparison](#frame-advance-and-visual-references)
tests the original emulator capture path independently. Comparing two
BizHawk recordings cannot certify a movie as a whole-scene XSharp match.

## Continuous and segment replay

Build `dotnet build tools/XSharp.X1MovieParity -c Release`, then run
`python tools/parity/compare_x1_intro.py CAPTURES NEW_OUTPUT --check`.
Each numbered capture directory also needs the matching `source.bk2`.
Set `XSHARP_TEST_X1_INTRO_CAPTURES` to the capture root to include this
partial regression in the repository suite. Use `--analyze-only` to recheck
existing output. [Recorded measurements](replay.json) use engine 1f5118ab
and the level hash recorded there. All playback uses muted channels.

The strict X1 host runs the entire chain without further alignment, and also
starts individual segments to separate inherited drift. The first clip
now starts from its saved resource task via the production partial BK2
importer. [Stage opening](stage-opening.md) checks samples 0 to 233 separately.
[Crusher submissions](crusher-visibility.md) cover the body and head
display flags, including setup, offscreen and retirement updates.
The [overlap on update 867](crusher-visibility.md#overlap-on-update-867)
checks the body and HP draw order. The continuous replay checks the
247 health pickup observations, [walking poses](player-pose.md) on
3,214 active updates and [hurt pulses](intro-pulse.md) in 121 occupied
small slots, including nine hidden observations. These are controller
and submission checks. See the separate atlas comparisons for sampled
pixels and occlusion.

The counts above use `transfers0` in [slot-replay.json](slot-replay.json).
All 9,342 scene trace records match the corresponding save/restore run.
The other timing modes still have differences. For example, the plain
`chain` run first diverges on walking and charge presentation at 494 in
clip 0. Independent `local1`, `local2` and `local4` first differ on
walking at 613, 399 and 582 in their respective clips. The independent
untimed runs also diverge on the stationary pose at 605 in `local1`
and on camera event slots at 508 in `local2` and 626 in `local4`.
The first stationary pose difference in `cars`, `local6` and `paced4`
is at 50 in the Vile segment, following the first audio transfer.
The Vile release
pulse differs at 765 on `local6`, `cars` and `paced4` after a music
transfer difference at 49. These runs remain diagnostic. The exact
comparisons cover the specified controllers, not the complete scene.

Gameplay metrics cover frames 234 to 2415. The other local starts also
use the production partial importer. Earlier runs warmed clips 5 and 6
at point 1. The loader now resolves the original [carrier checkpoint
2](checkpoint-restart.md) even in the two-point export. Clip 6 runs
both as a continuation and as a standalone import.
[Carrier imports](#independent-carrier-imports) cover these cases.
Runs named `paced` supply the original update counter for diagnostics only. The
`paced4` run carries the TAScar world forward through clips 5 and 6.
It consumes every input in those two clips with the engine's own clock.
It never imports their starting states or corrects the world at a
boundary. The earlier external `paced4` logs ending at clip 4 must be
regenerated for this comparison.

The historical baseline below counts exact movement (X/Y and stored VX/VY with all
fractional bits), rendered camera X/Y, and identical multisets of mapped
enemy types and integer coordinates when either side contains any. No
score measures all states. The host records logical and invisible entities,
pending spawns and removals in `scene.jsonl.gz`. These observations alone
do not establish their original-game identity or equivalence.

| Clip | Motion | Camera position | Mapped actor positions |
| --- | ---: | ---: | ---: |
| First Bee Blader | 259/2182 | 261/2182 | 17/1362 |
| Second Bee Blader | 8/703 | 1/703 | 0/391 |
| Falling floor | 201/1108 | 336/1108 | 68/244 |
| Jamminger | 349/349 | 349/349 | 37/142 |
| TAScar | 21/1170 | 21/1170 | 0/1170 |
| Cars before Vile | 395/489 | 393/489 | 0/416 |
| Vile continuation | 0/3107 | 0/3107 | 0/2509 |

### Continuation checks with transfer timing

The current [measured runs](slot-replay.json) separate the ordinary
playback clock from the opt-in transfer model. To regenerate the model
comparison, use the command in [Continuous and segment replay](#continuous-and-segment-replay)
with a new output directory. The strict host sets the transfer option
for the `transfers` and `snapshots` runs. Start the independent tests
from their movie states. For the continuous run import only the initial
saved state and never reset at a clip boundary.

The table below uses the uninterrupted `transfers0` run. The first
percentage requires position, stored velocity, camera and HP together.
The controller column checks the tracked player state separately.
The last column counts exact mapped actor positions on updates where
either side has actors. An integer coordinate match does not cover
internal state, subpixels or unmapped logical entities.

| Clip | Motion, camera and HP | Agreement | Player controller | Mapped actor positions |
| --- | ---: | ---: | ---: | ---: |
| First Bee Blader after READY | 2182/2182 | 100% | 2182/2182 | 1146/1146 |
| Second Bee Blader | 703/703 | 100% | 703/703 | 391/391 |
| Falling floor | 1108/1108 | 100% | 1108/1108 | 236/236 |
| Jamminger | 349/349 | 100% | 349/349 | 142/142 |
| TAScar | 1170/1170 | 100% | 1170/1170 | 1170/1170 |
| Cars before Vile | 489/489 | 100% | 489/489 | 416/416 |
| Vile through exit | 2921/2921 | 100% | 2921/2921 | 2509/2509 |
| Total while X exists | 8922/8922 | 100% | 8922/8922 | 6010/6010 |

The denominator comes from the reference. The clear at $80:9BCC removes X
on update 2922 of Vile. All 186 remaining updates count toward the separate
[password controller check](password-screen.md). The combined run checks
camera and RNG on all 9,108 gameplay and exit samples. It also checks
[Bomb Been](bomb-been.md) on 224 carrier samples and 287 occupied child records, including
the visibility flag and both pending allocations.

In the diagnostic `chain` run without transfer timing, the last 186
samples used to count as player controller and velocity matches against
a cleared slot. The audit now excludes them from both player counters
even if the engine still has an active player. A late or premature scene
change fails the menu check.

No movie in the table qualifies for the whole-scene registry yet.

The snapshot test compares the entire serialized **trace row** on every
sample. It covers each field emitted by the host, including inactive or
hidden objects included by the trace. It does not compare every machine
register. A separate copy of the wheels' animation cursor after a load
used to leave the Road Attacker on a stale image at TAScar 583. Restore
the reference shared between `OriginalAnimation` and `motion.Wheels`.
Without that fix, 694 rows in clip 4 and 42 rows in clip 5 differed even
though every player and camera value agreed.

The Vile escape tests a second allocation-order hazard. The routine at
`$83:D80D` requests a smoke slot before the small-effect sweep at
`$80:D345`. At 1716 slot 0 reaches zero horizontal speed. It is still
occupied when the next puff requests slot 3 at 1717. Slot 0 retires
later in the same dispatch. Running smoke first just because its engine
index is smaller changes subsequent subpixel coordinates, including
the boarding clamp at 1834. Keep the smoke sweep in native slot order.

### Independent carrier imports

The original Intro movies were cut at identical 8 KiB WRAM boundaries.
The end of TAScar and the start of Cars before Vile agree byte for byte,
as do the end of Cars before Vile and the start of Vile. A continuous
run can therefore hide a missing import. The `cars` and `local6` runs
use the production partial BK2 importer independently, with the original
object slots enabled. The first observation precedes the first input.
Its counters are reported under `initial`, separately from the input frames.

* The optional X1 module restores the placed carrier from the active
  $1A slot. $88:9439 follows the two page transfers. A saved flight
  already has a hull, a direction, a bob phase, a turn countdown and
  a delivery countdown. Replaying the page loads shifts every subsequent
  delivery. $88:9459 uses the retired vehicle count to drive the encounter.
* For the $06/$00 flight the foreground at (7222,256) includes a
  three-pixel pulse. The logical left edge is 7219. The remaining ten ticks
  and alternation bit are restored before resuming following. For the
  $0A/$04 hold the foreground at (7210,256) trails the published left
  limit by two pixels. The effective pair is 7212..7286, both requests
  are 7286. $88:95A2 has already locked input. The importer requires a
  compatible owner, restores X's retained speed and skips movement.
* $81:D9A2 and $81:DDA8 update the stopped chassis and its shell
  separately. The +$33 links are reciprocal. +$0C points into a runtime
  event table, so it cannot identify the original placement. Only the
  stationary unloaded pair is imported here. Both slots are retained
  even while offscreen. The 28-tick timer and the shell's independent
  animation survive the import. Destruction still rolls the drop normally.
* $81:F36E has already initialized small effect $0F. Resume its own
  validated animation cursor, delay, image and visibility as well as the
  fixed-point position and velocity. Small explosions $02/$05 use the
  durations at $AF:A85D. Their sound belongs to the original spawn.
  The last two active bursts in Vile expire on updates 3 and 8.
* $81:DFE0 handles supported pickups. The $1628 big ammo drop has 19
  ticks left, a stored vertical velocity and an active blink phase.
  Its last update sets phase $04 without advancing the animation cursor,
  and the following update frees the slot.

Cars before Vile now agrees on all 489 input updates for X's position,
stored velocity, mapped controller, HP, rendered camera, carrier position
and RNG. The comparison also agrees on 416 occupied vehicle samples, 162
debris samples, 179 shot samples and 82 impact samples. These counts are
updates with at least one relevant object. At update zero both the shell
and chassis are active outside the view.

For the same inputs and clock, the comparison also checks each imported
update against the corresponding continuation from TAScar. It compares
all `engine.csv` columns, treating the sprite list as a multiset of types
and integer coordinates. Differences in enumeration order are irrelevant.
Duplicate actors still count. This checks 489 updates for Cars before Vile
and 3,107 for each continuation of Vile.

Vile restores an already held X directly. The independent run matches the
measured starting fields and the following 48 updates. It reaches the
first music transfer at 49. XSharp continues running during the native
upload, so the next carrier position and RNG differ on 50. In the separate
`clock6` diagnostic, supplying the recorded holds and transfer boundaries
matches the player through teardown and the camera through the password
screen. This mode cannot certify autonomous timing.

The unpaced Vile diagnostic matches motion, camera and HP together on
2,572 of 2,921 inputs with a native player. Its player disappears at
2,905. It matches HP for 2,904 and motion for 2,661, the same as the
unpaced continuation from TAScar. Shot timing differs on all 74 occupied
samples in unpaced Vile. With the recorded clock it matches all 47.
Occupancy counts include updates where only one side has a shot.

**Why the diagnostic changed.** Omitting upload holds starts the warning
21 samples early, at 967. The first glyph prints at 1060. By 1168,
28 glyphs have printed. Start is held from 1169, but the current wait
ends on 1172. Four batches of eight print through 1175. Seven glyphs
remain, so the prompt executes on 1176 with one unused slot. Counting
an extra glyph used to exhaust the batch and yield once more. The
window now reaches cleanup at 1304 and releases the rescue at 1305.

In all three unpaced continuations this moved the subsequent rescue
one tick earlier. At the original sample indices the joint motion count
fell from 2,576 to 2,572, and rescue animation matches from 1,738 to
1,370. These are actual disagreements against video time. A separate
comparison of the two builds found the same player rescue states on
1305–2702 as on 1306–2703 in the earlier build. The regression score
never shifts samples. It checks the prompt, batch and exact diagnostic
counts. With autonomous transfer timing, both replays match all 1,938
rescue animation observations and all 2,921 player motion, HP and camera
observations at their original indices.

The [highway graphics scheduler](highway-graphics.md) models groups 1 through
7. The comparison checks its state against the original and verifies the
[splitters](splitter-retirement.md) that request those transfers. The
[charge clock](../x1-charge-admission.md) also runs during the spawn beam.
With transfer timing enabled, the autonomous run matches the tracked
player controller, motion, HP, camera and random state on 2,182 samples
after the READY handoff and every update of the next five movies
(703, 1,108, 349, 1,170 and 489 samples). That gives 6,001 samples up
to the handoff to Vile. Through the encounter, motion and camera match
for another 2,921 consecutive samples. The save/restore run must match
the uninterrupted engine trace for all 9,108 samples, including the 186
from the stage clear through password display. This checks repeatability.
The original comparison still requires separate checks for each field.

The continuous run also checks ammunition,
explosions and the four terrain-related waits in the
[falling road section](highway-graphics.md#falling-road-and-jamminger-handoff).
The falling deck and hull generate stationary effects and debris, including
fragments that retire before drawing. See the scheduler notes
for the difference between this test and the externally paced diagnostics.

See [video and logic clocks](video-holds.md) for 110 repeated logic samples
over 8,720 video transitions, including the input edge at TAScar 582.
The comparator checks the preceding scheduler flag and decompression
remainder against the observed logic clock. Neither predicate drives
normal gameplay. The new checks cover selected fields. In particular,
the counts of hidden and logical entities still lack a complete mapping
to the original's internal state.

### Intro checkpoint reload and dialogue

The carrier declares its warning and farewell with `[Precache(PerLevel = true)]`.
Leaving the level discards the dialogue dictionary. It also invalidates the
carrier's declaration so it runs again if that type is needed in the next
level. Shared dependencies keep their normal lifetime. Avoid preparing
dialogues inside the HUD spawn or draw paths.

`RoadAttackerCarrierRepreparesBothDialoguesOnLevelReload` runs the real
declaration and opens both panels twice. A separate muted DX9 check reloads
the packaged Intro at checkpoints 0, 1, 2 and 0 and invokes the carrier's
dialogue helper. It checks the normal spawn queue and page counts without
requiring the player to reach Vile. This is independent of movie scoring.
Use the capture root and a fresh output directory as for the replay above.

```powershell
dotnet run -c Release --project tools/XSharp.X1MovieParity -- --intro-check-reload "$captures" XSharp.LevelSandbox/Assets/Levels/X1/00.xlevel "$output" 0 0
```

### Partial import and the first road encounter

[Slot and contact measurements](slot-replay.json) cover all seven local
segments, the uninterrupted chain and the diagnostic runs with supplied
timing. The table above is the earlier baseline. The first segment
checks the loading task from frame zero. Independent starts of clips
1–6 compare the imported state separately from the first input. Six
shared boundary states are counted once in the continuous run.
The current report includes the hidden camera records, splitter side,
checkpoint, carrier audio and both rescue-sequence projectiles. The
continuous transfer-timed run passes the recorded checks in all seven
segments. Its matched fields and timing inputs are described in the
[handoff](handoff.md). These measurements cannot establish whole-scene parity.

Addresses below refer to the USA Rev 1 movie revision. The older extraction
revision used for the source tests has different addresses.

* The scanner at $00:DCDB and $00:DD50 uses $82:82AC and $82:8321 to find a
  free 64-byte record. $00:DD61..DD93 writes the integer words at +05 and
  +08. In the Jamminger clip, the former Bomb Been at $0E68 has fractions
  $85 and $58 until the event on update 81. Reinitializing them to zero
  changed the first integer coordinate on 83. The importer now restores
  vacant bytes without displacing live owners. $82:833E and $82:8358 scan
  the separate shot pools beginning at $1228 and $1428. The player muzzle
  at $81:A578 also preserves fractions. In TAScar the third buster hit is
  on 98 with the correct inherited fraction.
* $83:DD67 dispatches the current Jamminger phase. Running $83:DDB3 again
  would overwrite pursuit and animation state. +37 holds the home X set
  at $83:DDD8. Restore unambiguous placements with their original slot,
  phase, motion, animation cursor, health and pending contact. Skip the
  duplicate initial scan for those actors. The initialized actor audit
  compares fractional position, velocity, phase, subphase, image, HP and
  visibility. It matches 142/142 occupied updates in Jamminger and 221/221
  in TAScar, including hidden sprites.
* $81:D551 dispatches once. $81:D5E1 checks the side, ground and other
  occupied cars via $84:A1D5 after allocation. The third car is pending
  on 538 and discarded on 539 without a shell. The first movement at
  $81:D6F1 belongs to a later dispatch. Carrier deliveries remain separate.
* $82:8C14 initializes type $0A, $82:8C4E moves it, and $84:9B03 calls
  $84:9C0E for inclusive integer contact. At 543, X is at integer X 6408
  and the shot at 6399. Half-widths 6 and 3 from $86:A552 and $86:C10D
  give a hit at equality. HP changes from 6 to 5 and the projectile lives.
* On 582 the video counter advances from 67 to 68 but the logic counter
  stays at 56. Autonomous playback advances. With the reference pacing,
  the next update tests a separate issue. On 583, $81:DE1C reads the
  previous shell contact at $0F28+2C and the current $0BD4 bit 2 is clear.
  The shell at $0F28 moves down from 435 to 437 before checking new contact.
  X receives that final displacement on takeoff, preserving vertical speed
  -1299/256 and ending at Y 105266/256. Other platforms without a sampled
  prior contact keep their existing upward-motion exclusion.

* $81:DE4C resolves shell contact via $84:9C0E after player motion. The
  player and shell use $86:A552 and $86:C92F. On 742 the rear shell at
  $0F28 pushes X right two pixels, then $0FA8 raises X two pixels. A
  sweep against the previous deck positions had forced an early landing.
  X ends the update falling and enters walking on 743. The managed
  adjacent-shell test checks both coordinates, velocity and state through 744.
* On 813 the rolling chassis runs $81:D815..D826 before shell contact.
  $86:C8F1 gives the front wheel a mirrored X offset of 21, Y offset of
  5 and half-extents (12,1). $84:9B03 checks contact and $84:9D07 applies
  damage. The upper edge misses X on 812 and hits on 813, reducing HP
  from four to two before pushout. The stopped chassis skips this check.
* $82:FB58 allocates type $1A on 930. Its first graphics transfer runs
  on 931. Reserving the slot separately keeps the later flight decisions
  synchronized with the captured RNG.
* In USA Rev 1, $81:84E7 tests the sign of the stored vertical speed
  before $81:84F1 checks the held Jump bit. Both descent and release
  call $81:9662, then dispatch $81:8522 immediately. On TAScar 40 the
  original still runs jump ($06) with -45/256 upward speed stored.
  On 41 it runs fall ($08) with -64/256. At 856 releasing Jump while
  ascending also dispatches fall. $81:856A consumes the previous floor
  contact on 860 and $81:8648 enters walking. Releasing Right requests
  idle at $81:8461 without clearing VX until $81:82F7 on 862. The slope
  tests cover the uphill apex with Jump held and released.
* $82:FB36 requests horizontal camera limits (6976,7424) on 929 after
  the camera has reached 6880. On 930 the view reaches 6881 before
  $80:E1B5 publishes the effective left limit of 6883. $88:93BA starts
  the 250-update shake via $84:A316. $80:E153 applies the pulse before
  advancing the limit by two pixels relative to the displayed view,
  capped at 6976. The first three-pixel offset occurs on 932. The
  regression compares 36 consecutive foreground and background samples.
* $81:DD0C..DD18 continues shell contacts in destruction phase $08
  using the lowered deck at $86:C933. Hit stun ($0A) skips this pass.
  When the deck lowers at 1120, $81:8320 consumes the lost support
  on 1121 even though X is stationary. $81:DE1C reacquires the feet
  later in that update. X enters land on 1122 and walks on 1123.
  The shell remains active through 1135 and retires on 1136.
* $81:DD19 jumps to $82:80B4 after the shell update. This writes
  +0E based on integer position relative to the previous foreground
  view ($1E4D/$1E50). The ranges are [-32,288) and [-16,240).
  The shell stays allocated and continues updating outside this window.
  On 1017 the stopped shell at 6979 is outside the view starting at
  7013. Ignoring the previous three-pixel pulse would keep it visible
  one extra update.

The playerController check compares the dispatch family at $81:82A6.
It recognizes idle, pre-walk, walk, jump, fall, land, damage and
grounded encounter holds. XSharp splits jump into launch and ascent.
Unmapped phases fail this comparison.
It does not compare subphases, the animation cursor or every player flag.
The Jamminger segment now passes this check on all 349 updates. Its
independent replay also matches buster position and stored velocity
on all 123 occupied updates.

With `sv_x1_transfer_timing 1`, both the continuous `transfers0` and
the standalone `transfers4` runs match all 1,170 tracked TAScar updates.
This includes the six repeated samples, 429 projectile checks and 118
buster checks. Both runs continue through the 489 updates before Vile.
See [car work and child slots](highway-graphics.md#car-work-and-the-preceding-child-slots)
for the differences between the two paths that required separate tests.

In the comparison with transfer timing **off** (`local4`), all 1,170
mapped enemy rosters match.
Motion, dispatch family, camera position, health, RNG, mapped enemy
positions, shell images and Road Attacker shots agree through 581.
The first difference in these metrics is at 582. HP matches on 1,166
updates and camera position matches on 612. The buster comparison matches
92/118 occupied updates in this run. Its first position and stored speed
difference occurs on 716, after the first repeated logic clock on 582.

At 582 the movie reports lag = 0. $0B9E advances from 67 to 68 while
$0B9C stays at 56, RNG stays at 40495 and $0BA8..$1E5F is unchanged.
The interrupt vector at $00:FFEA leads to $80:8168. $80:817A advances
the video counter and $80:8193 publishes the pending update flag. The
foreground loop at $80:80A1 tests this flag. The stack on 582 includes
the return to $80:D64F from $80:D6A7, which assembles screen-relative
sprite positions using $1E4D and $1E50. This is evidence of work on
the sprite list and does not establish a general cycle cost. TAScar also
repeats the clock at 594, 713, 714, 726 and 751. None of these six
updates carries the Vile music upload call chain described below.

With reference pacing, all 1,170 samples agree for player motion,
dispatch family, camera position, health, RNG, mapped enemy rosters
and integer positions. The comparison includes 429/429 occupied road
shot samples (allocation phase, fractional coordinates and initialized
horizontal speed) and 1,090/1,090 updates with shells (fractional
coordinates, image and visibility). It does not verify the internal
shell phase, every hidden entity or the independent timing of the scene.
The carrier position comparison also covers all 240 initialized samples,
including the invisible page transfers. $82:FB58 allocates type $1A on
930 with stale coordinates. $88:93BA initializes the position on 931
at (7040, 256) with zero fractions. Motion starts on 966. The comparison
only scores updates with an initialized native carrier. It does not
check its absence, dispatch phase or background composition.

At the start of cars before Vile, the original still has a moving
carrier ($0E68, type $1A, phase 2/6), a stopped chassis ($0EE8,
type $11, phase 6/2) and its shell ($0F28, type $12, phase 6/2).
Before the carrier import, all three were missing on a standalone
start. The camera alternates between 7222 and 7219 for the remainder
of the arrival shake. The importer now preserves this pulse, including
input 2. Compare the `cars` and `paced4` entries separately.

Carrying TAScar forward restores that pulse and retains the original
pair until retirement. The carrier uses the low bit of the imported
logic clock ($0B9C) just like $88:9474. On even updates it adds the signed
offset at +$37 after dispatch and reverses the offset. Using the host
counter alone shifted the clamp on the first delivery (clip 5 input 46).

At $81:834D the idle controller decrements the resume timer (+$4F).
A walk request selects preparation ($02) unless that timer still has
time left. Shooting does not bypass preparation. At $81:83A6 the
controller initializes +$4E to five. After the request at 178, X moves
one pixel per update on 179–182, retains speed without displacement on
183 and walks at 376/256 on 184. The change is limited to strict X1.

Strict X1 samples the grounded gun pose before dispatch changes. In USA
Rev 1, $81:8336 uses the idle base at +$73, selected by $81:9A70 as
$1D at or below one quarter of capacity and zero otherwise. $81:83C4
uses $1C during preparation. $81:8434 uses base 9 during walking, and
$81:93B2 adds the low nibble of +$0F before doubling. The two ten-frame
walk sequences use durations from $AF:A39E and $AF:A424. On input 186
of clip 5 the shot now starts at integer (7292,426) before X stops,
restoring the contact at 191. Both coordinates include the slot fractions.

The chassis handles weapon hits before the shell tests phase $0A at
$81:DD12. A second hit at 444 suppresses contact again. On recovery at
448, $81:DE1C pushes X seven pixels to the right. $81:DE94..DEB3 retains
the side even at zero penetration. The walk controller at $81:8453 clears
+$4F on that side stop, whereas $81:8466 sets a resume window on release.
X stops at 449 and starts preparation again at 450.

At 478, $88:95A2..95CB calls $84:9FEB to request controller $1E.
$81:8B79 holds X on the floor without integrating the stored horizontal
speed of -1. $84:A003 releases the controller without zeroing that speed.
Only a grounded encounter hold qualifies for the $1E comparison.

With the TAScar timing supplied, the continuation into clip 5 matches
motion, camera, HP, controller family, RNG and carrier position on all
489 updates. Mapped enemy rosters, integer positions and shell samples
agree on all 416 occupied updates. Clip 6 still diverges in carrier
position and RNG at 50, mapped enemy position at 200, camera at 378,
controller at 617 and player position at 783. The rescue test checks the
scripted sequence and reload independently of this input comparison.

#### Player shot timing and retained slot data

The buster comparison counts types $00, $01 and $03 in the eight slots
starting at $1228, including occupied impact slots. On each update where
either side has shots, busterPositions compares the complete multiset of
types and fractional positions. busterMotion also pairs the signed speed
words at +$1A and +$1C with each position. The counts are per update,
even when several shots coexist. Neither check certifies the animation
cursor, internal phase, visibility or physical slot identity.

With TAScar pacing supplied, both checks now pass on all 118 occupied
TAScar updates and all 179 occupied updates of the next clip. Before
the impact and pose changes only 53 and 12 updates respectively had
matching positions. The independent start of clip 5 still lacks the
incoming vehicle state.

In TAScar, $84:9ECE calls $84:A54E to compute the impact from the two
integer contact boxes. Slot $1228 enters phase $08 at 93 with X = 5828.75
and +$33 = 5853. On the following update $81:A3D9 copies the two integer
words at +$33 and +$35 to +$05 and +$08, preserving the fractions.
The slot stays at (5853.75,378) through 103 and retires at 104.
The next semi-charged shot at 165 retains the .75 fraction.
Using the moving chassis edge immediately had replaced it with .875.

$81:940C and $81:954F save the remaining animation timer (+$13) when
switching between firing and ordinary poses. At 165, flag 2 has two
ticks remaining. Reloading the full duration delays the next gun flag.
In clip 5, $81:8567 samples fall base 4 before the landing test.
$AF:A3D1 and $AF:A47A each use four ticks for flags 0 and 1 and repeat
flag 2. Inputs 155 and 436 therefore use gun pair 10, one pixel higher
than pair 12.

$81:A304 writes the semi-charged speed of six pixels per tick during
initialization. $81:A34A follows the muzzle without integrating it.
$81:A3D9 leaves the speed intact during impact. $81:A2C4 releases the
ordinary pellet without clearing its speed. $83:8C4E initially leaves the
speed words of the previous occupant untouched. In clip 5, the full
charge inherits +6 on 151 and launches at -8 on 157. The one created at
415 inherits -6 and enters impact before it can launch.

The old standalone `cars` run matched motion on 447/489 updates
and camera on 443/489. Its missing actors prevented any mapped
position matches. In that revision the uninterrupted `chain` run diverged
on input 249 of clip 0. Downstream controller counts can decrease as the path
changes (clip 3 fell from 163 to zero). These isolated state matches
were already at different positions. The independently started clip 3
still matches all 349 movement, controller, camera and HP samples.

Without transfer timing the falling-floor run matches only 10/244 mapped
position samples. Its first difference is at 399 after a native hold at
378. Both the continuous run with transfer timing and the independently
paced comparison now match 236/236. The two modes remain separate tests.

### Bee Blader baseline

Both Bee Bladers use slot 0E68. The first is allocated at (2804,320)
on frame 2030, initializes at 2031 and disappears at 2411. The second
uses (3444,320) and frames 327, 328 and 685. Both transition through
the same phase/subphase pairs with different durations.

### Restoring completed encounters

The BSNES start of `X1 Intro Stage (ultil second Bee Blade).bk2`
has record 40 at $7E:FACA set to 1 and record 48 at $7E:FAF2 set
to 0. The start of `X1 Intro Stage (falling floor area).bk2` has
record 48 set to 1. Neither start has an occupied enemy slot claiming
these completed records through +$0C. See the [placement directory and
allocator](camera-locks.md#record-contents).

The exported actors use the named class `enemy_bee_blader`. Named
placements normally opt into one-shot camera-column spawning explicitly.
The record, position, actor type and map class must match. A live owner,
duplicate position, changed class or repeatable actor prevents retirement.
The legacy placement path still checks the native ID and variant.

The built-in `enemy_gunvolt` factory supplies the three placement flags.
For this class only, missing flags can use those defaults when enemy ID
$29, the approach direction and the distance-removal setting match the
source event. Explicit overrides still take precedence. The runtime actor
must be the built-in Gun Volt. The [saved-placement tests](../../../XSharp.Tests/X1SavedGunVoltTests.cs)
use synthetic event tables with package rows from stages 00, 05, 06 and
09. This recovery requires a start with an X1 event table. Low RAM alone
cannot distinguish a consumed placement from an available one.

`X1SavedPlacementTests` checks both saved tables and then moves X to
the approach side in a controlled reentry test. The camera crosses
2527 to 2528 or 3167 to 3168 with top 259. This avoids masking an
incorrect respawn with the normal approach check. The second fight
remains available in the earlier recording. The controlled reversal
is a separate regression from uninterrupted movie playback.

### Bee Blader flight and wreck

`bee-blader.csv` starts at allocation and ends at the release of both
horizontal camera limits. It covers 382 and 359 samples. The two pending
slots at 0/2030 and 1/327 still contain the previous HP bytes (4 and 128).
Both initialize to 32 HP on the next update. The slot keeps the previous
X fraction, clears the Y fraction and starts at Y=240.
The first deck is at 368, the second at 400 and the lower surface at 592.
The approach test at $82:B95D is strictly greater than X minus 128.
$86:CC18 and $86:CC22 give bottom offsets 37 and 15. The first descent
disables the usual four-pixel downward probe ($84:9241). Floor correction
preserves fractions. During the wreck $82:BBBC integrates gravity before
clamping the stored speed, so the last part of the fall advances 5.1875
pixels per update even with a stored downward speed of 5.

`IntroBeeBladerTests` uses the recorded player X, clock, damage and
allocation state. After seeding the generator once per recording, it
checks the 739 subsequent observations including 13 held updates, both
positions, upward speed, phase, substep, image, remaining HP, recoil,
active timers, horizontal lock and the final RNG word on every update.

The extractor checks the little-endian word at $0BA6 against the trace.
The two seeds are $F221 and $AC97. The gameplay draw advances once on
each new logic tick. The controller draws again on attack selection.
The resulting words $7CE2 at 0/2063 and $DC46 at 1/369 select the burst
through the low five bits. The wreck produces 16 and 15 explosions,
each consuming three additional draws. Held updates preserve the seed.
These checks exercise the controller in isolation. They do not establish
the dispatch order of every actor in the stage.
There are 59 and 53 firing requests before the killing hits. Neither movie
exercises the other two decisions. Their timing, population cap and the
intact-deck exit are tested separately from the USA 1.0 dispatch and table
at $82:B9A5–BA8F and $86:CBF8.

The X1 boss module handles event $22. The ship requests the horizontal
camera lock, preserves vertical changes made by the level and releases
its own lock when it retires. $82:B9C1–BA90 fires rounds at (-52,28),
launches missiles at (-24,11) and deploys actor $27 at (29,27). The
optional X1 enemy module supplies that actor through the registry so
the level can precache it before play. $82:8E72–9028 handles both shot
types. Rounds use the 32-direction velocity table and change to a harmless
impact on terrain. Missiles accelerate for 12 updates before choosing
a turn relative to the player. Both share the $1428 pool in slot mode.

The first crash creates a separate 48-byte actor ($1628, kind $08).
$82:E5DA reads the two deck centers from $86:DA31/DA35, (2672,392)
and (3312,424). $82:E623 removes the old roadway at center minus
(128,40) using foreground patch 0 via $84:8011. In the Intro the stage
table $84:B8A2 of the extraction revision points to $84:C1B0, one
vertical run of four maps followed
by three horizontal runs of fifteen. The replacement contains nonzero
edge tiles. Clearing a rectangular region would lose those edges.
$82:E664 accelerates the deck by 56 units per update and clears gravity
when velocity first exceeds 5 pixels per update, unlike the wreck. Its
bottom offset is 23. The captured deck reaches Y=616 on frames 2386 and
659, before the wreck bounces.

$82:E690 requests the landing edit through $83:FE75. Patch 1 starts
112 pixels left of the deck center at Y=592. $82:BB50 applies patch 2
at the wreck position minus (68,32). The three entries point to $84:C1B0,
$84:C230 and $84:C2A9 in that revision. See the [Rev 1 address
mapping](event-reservations.md) for the recorded movies. The exporter
reads their 49, 42 and 21 writes
and connects each ship to three separate `env_map_patch` entities via
`OnDeckBreak`, `OnDeckLand` and `OnWreckSettle`. The last sends the
unspent recoil to `ApplyWithXOffset`. With 32 HP the full displacement is
96 pixels left, but a quick kill can leave the wreck farther right.

Regenerate the binary and editable Intro together with
`python tools/levels/regenerate_levels.py --game X1 --stage 0`.
The art recipe is `docs/enemies/x1-bee-blader-art-recipes.json`.
Use EnemyExtractor with `--rom <X1-USA-1.0> --ids 22 --output <packets>`,
then `--rom <X1-USA-1.0> --packets <packets> --recipe docs/enemies/x1-bee-blader-art-recipes.json --output <art>`.
The ship, deck and rotor use assemblies $2F, $27 and $36 respectively.
Copy the generated `BeeBladerRotor.json` and `BeeBladerRotor.png` into
`XSharp.Bosses.X1/Assets/Enemies` before building. These optional files
stay local. Without them the rotor draws a simple mechanical approximation,
and the pixel audit requires the local atlas.

The `--x1-bee-blader` option in XSharp.LevelSmoke uses the exported level.
It supplies attack choices and controlled hits, checks both types of
projectile, Ball De Voux deployment, camera boundaries, event order,
the old road opening and the new solid surfaces. With original slots it
uses eight hits per ship. With unrestricted slots it defeats the second
ship in one hit and checks the first wreck map at its actual landing
position. Whole-stage input replay equivalence, exact projectile paths,
debris presentation and frame-perfect rider contact remain unverified.

IntroMovieEnemyTests drives the production Jamminger controller from each
allocation, including inherited subpixels. Clip 4 continues at offset 349
without duplicating its initial state. The trace supplies player position
and the preceding camera rectangle. The test checks 632 active body updates,
including animation, phase, position and stored velocity, and retirement on
TAScar frames 202 and 222. It does not test weapon kills, event allocation,
the player's physics, or whole-stage replay.
## Crusher dispatch and destruction

The two X1 pools use separate dispatch tables. Addresses below are from
the cartridge revision pinned by `docs/enemies/native/crusher-source.json`.
The reference movie uses USA Rev 1. These are static code findings unless
a fixture is named.

| Actor | State | Entry | Work |
| --- | --- | --- | --- |
| Carrier | init / update / release | $829696 / $829709 / $829930 | Allocate and link the head, check viewport, release the slot |
| Carrier | 00 | $82976C | Patrol from anchor, reverse at walls or bounds, scan for diggable terrain |
| Carrier | 02 | $829808 | Wind up and signal the head |
| Carrier | 04 | $829847 | Dispatch the six steps below |
| Carrier | 06 | $829921 | Explosion, drop row 3 and removal |
| Head | init / update / release | $8285AD / $8285DB / $8288A9 | Initialize independent health, update before carrier, release |
| Head | 00 / 02 | $82865D / $82866A | Hold selector 11 or advance it during preparation |
| Head | 04 | $82871D | Attached drill cycle |
| Head | 06 | $82867B | Early lethal hit, explode and retire without falling |
| Head | 08 | $828686 | Carrier destroyed, release links and fall once |

The carrier's $82984C table selects 00 save launch height, 02 shake and
emit burst, 04 wait for head signal, 06 rise to launch height, 08 wait
for reattachment and 0A recover from downward motion. The attached head's
$828722 table selects 00 reset motion, 02 wait 30 updates and allocate
seven links, 04 descend, 06 resolve repeated landings, 08 wait 30 updates,
0A rise, 0C follow the carrier and 0E handle destruction while extended.
The latter explodes first, releases links in reverse order at two-update
intervals and waits before retiring.

Carrier death writes $7F to the head's $2A and selects phase 08 only
if the head still has HP. Its $82868B table contains exactly three entries.
$828691 resets velocity and selects animation 4. $8286B2 breaks existing
links in forward order every second update. $8286D5 checks visibility,
falls with gravity and exits on floor contact after the explosion and
terrain probes. It cannot allocate new links, pull the carrier or bounce.
$82862B replaces a lethal hit during this fall with $B0. The remaining
48 HP do not start another patrol. The engine samples visibility at the
current camera-relative origin in place of the previous native render flag.

### Sandbox recording regression

The user recording from 2026-12-14 starts on X1/00 with the strict X1
profile, ordinary object slots and 1,797 input rows. The movie contains
local paths and stays outside Git. Preserve the original BK2 before using
the default recording slot again.

Run the muted `tests/XSharp.LevelSmoke` host with the Sandbox X1/00.xlevel
path, checkpoint 0, `--content-root=<sandbox directory>`, one
`--asset-package=<assembly path>` for each Sandbox X1, X2 and X3 package,
`--demo-strict-x1`, `--crusher-movie=<movie path>` and, for this trusted
older recording, `--diagnostic-cross-build`. Save stdout as UTF-8 and run
`python tools/parity/check_crusher_movie.py <movie> <trace>`.
The diagnostic restores a native snapshot and consumes its inputs. It
does not change production build checks.

Zero-based retirement pairs were 612/631, 834/877 and 1208/1249.
The last head receives another lethal hit at 1209, continues falling at
X=1080 for 40 samples from Y=296.25 to 501 and exits the visible margin.
These are XSharp regression expectations, not a controller-identical
original-game trace. The separate headless cases cover floor impact
with and without an extended chain and retirement outside the viewport.

## Crusher drill cycle

The first clip records carrier 0E68 and head 1428. The fixture starts with
the first patrol dispatch at frame 1420 and ends on retirement dispatch
1671. Frame 1672 frees both slots. Repeated logic counters retain the
previous pose. No global slowdown policy is inferred.

The regression uses the actual motion and terrain resolver with a controlled
three-layer surface at 368, 384 and 400 and fixed continuation/stop random
choices. Initial body and head fractions come from independent slots. It
checks carrier position including subpixels, velocity, action, drill step,
image and integer head coordinates. It does not validate full-level RNG,
the runtime map patches, or the player's trajectory.

- $82:98A9 copies the shake position to the head via $82:9995.
- $82:875F allocates the chain before the first movement update.
- $82:8780 and $82:87B7 use the same airborne byte as terrain. The latter
  decrements it even after pulling the body. A landing clears it again.
- $82:8AA9 clears tile replacement flags before the next movement.
- The head signals the carrier before its dispatch. Frame 1598 enters
  rebound and frame 1641 begins retrieval. At 1671 the head still moves
  but $82:9710 skips the carrier update outside the 64-pixel margin.

## Road Attacker

**Status: incomplete.** Pursuit, proximity placement, carrier delivery and
vehicle retirement are implemented, with captured-frame tests for the observed
clips. A live level regression now covers the transition through both
deliveries, the encounter and the player exit. The uninterrupted replay
includes `TAScar`, `cars before Vile` and `Vile`. It checks the carrier
slot, loading progress and flight timers in 3,651 samples. The two
[rescue shots](rescue-shot.md) occupy 116 samples, including pending
births, impact and retirement. Full scene composition, including the
rendered poses of the participants, still needs verification.

RoadAttackerTransfersShellMotionThroughPlayerCollisionUntilCarsBeforeVile
warms the car controller with the recorded pursuit through clip 4 frame 580.
From frame 581 through clip 5 frame 42 it runs 626 actual entity updates,
skipping duplicate logic counters. The test installs the player world and
sprite colliders, translates the lower road and both actors by whole scenes,
and measures the player displacement through CarryRider. It verifies phase,
step, HP, chassis coordinates and suspension on every update including loss
and recovery of contact at frames 637..639. At frame 581 the test supplies the player's position after walking but
before collision. On later updates the previous recorded player position
isolates platform transfer.
This does not test continuous player input, landing resolution or rendering.

The first pair at $0EE8 and $0F28 in TAScar continues into cars before Vile.
The fixture covers 1,132 consecutive samples (81..1170 and 1..42). The last
sample precedes retirement. The test supplies recorded player coordinates,
four damage events, four random choices and the two floor heights. It compares
both images, suspension displacement, HP, timers for shooting, substate, phase,
position and velocity. It derives rider contact from the shell bounds and
player position and checks the integer shell displacement while riding.
This isolates the controller from full player physics,
weapon damage, global random ordering and level spawn timing.

- $81:D551 dispatches pursuit, coasting, stopped chassis, destruction and hit stun.
- $81:D74C integrates before limiting speed. The wait lasts 32 updates and
  the turn lasts 20. The terrain check at $81:DC05 uses probes 32 and 64 px ahead.
- $81:D815 and $81:D9A2 refresh the 255-tick timer with a rider present.
- $81:DDE0 advances compression and rebound with different intervals.
- Rebuild animation metadata with EnemyExtractor using the supported X1
  revision, --animation-assembly 1F --animation-count 21 and --output pointing
  at RoadAttacker.animations.json. The movie capture uses USA Rev 1.

### Contact on driver loss

TAScar frames 580..581 show the player walking from X 6431 + 90/256 to
6432 + 210/256. Y changes from 431 + 69/256 to 414 + 69/256. The shell
at (6445, 435) still uses $86:C92B. The former transfer test expected
zero displacement on that update and then supplied the corrected Y.

$84:9C0E compares inclusive integer boxes. $81:DE3C chooses the horizontal
axis for equal penetration depths. On a top contact the signed vertical
correction adds two to the negative inclusive depth, preserving the
player's fractional bytes. XSharp's deck already accounts for one pixel
inside the top edge. ResolveDeckContact reconstructs the native edge for the
axis comparison and uses the adjusted deck for final support. The change
is local to the transition from pursuit to a solid car. The side, tie,
underside and exact-edge cases are derived from code, not separate movies.

### Continuous rider contact in TAScar

The isolated physics pass starts from road-rider.csv frame 604 and runs
strict X1 Player.DoPhysics through frame 685 without resetting position.
It seeds velocity from frame 604 and supplies four controller changes
(638, 669, 671, 676). Frames 638, 668, 675 and 685 retain stored velocity
without integrating it. The test supplies those decisions and the AI states.
All 81 stored velocities, subpixel positions, deck contacts, chassis
positions and suspension offsets are checked. The player collider handles
floor alignment and the car applies suspension and carry.

When the player moves before actor AI, the Road Attacker samples the old
feet for suspension and carry, then tests the moved player against the new
shell. A one-pixel gap in XSharp qualifies for native contact at frame 605.
The last walking step still receives the platform displacement on frame 637.
The player comes back into contact at 639 during upward recoil. At 684 the
player leaves again.

A third pass uses the player controller. The exporter verifies the TAScar
movie hash and reads P1 Right from Input Log.txt, rejecting unexpected
additional buttons. The test seeds the fall at frame 604, advances normal
input, animation and physics, and runs the adjacent car's firing logic.
The car in $0F68 starts at (6000, 388) on 168. Its warm-up supplies the
three hits on 183, 184 and 188, and delay choices for 330, 421 and 515.
It enters the player comparison with 14 updates left on the firing timer.

At 618 the car reaches (6469 + 16/256, 435 + 240/256). The pending shot
uses the integer muzzle offset (+24, -12) and slot $1428 retains fractions
(40/256, 152/256) from its previous occupant. The fixture seeds that free
slot with the inactive coordinates at 604. Native slots share the eight
projectile entries with other actors. Ordinary mode keeps the fractional
muzzle position. The shot initializes at 619 and moves four pixels per
update from 620. Contact during protection previously removed it at 629.
The player starts with 32 ticks left in $0C13. The counter reaches zero on
636, but protection still covers that actor pass. Projectile contact reduces
HP from 5 to 4 on 637 and recovery stores 60 on 668. The test checks player
mode, HP, protection, velocity, position, deck contact, suspension and shot
position through 685. The test schedules the pending shot's activation
and disables offscreen removal. A separate test covers its retirement.
The previous test supplied the control
states and therefore missed an extra LAND frame at 606. ConsumeFloorContact
now dispatches the strict X1 landing before walking input when the support
acquired the feet after the preceding player update.

Level-wide RNG, full input replay from the movie savestate and rendered
sprites are outside this isolated comparison.

### Road Attacker projectile retirement

The X1 type 0A dispatcher at $82:8BF3 calls the state handler, contact
routine $84:9B03 and display test $82:80B4, in that order. The latter
compares unsigned integer offsets from the camera against 320 after
adding 32 horizontally and 256 after adding 16 vertically. For a 256 by
224 viewport the valid intervals are [-32, 288) and [-16, 240). XSharp
retains those margins when the viewport changes. This check is local to
the shot and honors KillOnOffscreen.

`road-shots.csv` covers all nine type 0A shots in TAScar. The reducer uses
the previous camera sample and skips repeated actor clocks. The C# replay
seeds each position on initialization, then integrates the trajectory and
checks retirement across 613 updates. The two pending shots created on
243 and 330 initialize at relative X -46 and immediately retire. The seven
remaining shots retire on 448, 535, 520, 599, 609, 699 and 780 in launch
order. The shot that hits on 637 is still active on 698 at relative X 287.
The next update moves it to 290 before removal. These tests supply the
camera trace and do not establish full camera or encounter parity.

### Strict X1 recoil entry

recoil.csv records the seven entries into mode $0E in the Intro captures.
The hit leaves the previous motion stored in step zero. The next controller
update enters step two with horizontal speed ±138/256 and upward speed
512/256, without integrating that impulse. The following update moves with
448/256 upward speed. The shell may move the player independently during
the preparation update. The isolated recoil test checks all seven velocity
sequences in free space, while the TAScar controller test includes the
vehicle displacement. Immediate recoil is retained in the regular X1, X2
and X3 profiles.

### Fractional support alignment

The chassis retains Y 435 + 240/256 at frame 606. Copying this fraction
to the rider put X at 419 + 240/256 instead of 419. The coasting car opts
into integer support alignment via PreserveRiderSubpixels. Other platforms
retain their fractional surfaces. During strict X1 recoil, the shell's
previous foot contact also informs the next gravity step even with an
upward velocity. Frame 640 stores +64/256 in engine Y coordinates after
landing, preserving the fractional movement in the following updates.

### Shell contact during hit stun

At $81:DCF0 the shell copies the chassis state. The branch at $81:DCFC
skips $81:DE0C when the copied phase is 10, leaving the previous passenger
flag ($2C) available to the suspension. The shell cannot acquire a new rider
or transfer its shake on these updates. Contact resumes when the chassis
restores phase 4 or 6. RoadAttackerShellSkipsContactDuringHitStun checks
the three suppressed updates and the fourth update with restored solidity
for both chassis states. This is a code-derived test. The TAScar fixture
contains driver hit stun but no nonlethal hit on a chassis with a rider.

### Vehicle fragments

The stage transitions 2 to 4, 4 to 6 and 6 to 8 dispatch the three lists
at $81:DB56 in reverse order from $86:C8F5 (6, 6 and 12 pieces).
The first two groups precede the final destruction sequence. Returning
from hit stun must not duplicate a group. Small effect $0F at $81:F36E
reads a nine-byte record from $86:DC76, mirrors horizontal offset and
speed for right-facing cars, and selects a script in assembly $1F. Each
subsequent update applies gravity of 64/256 px per tick before translation.
$81:F3DB alternates drawing and viewport checks by fragment parity.

Regenerate debris.csv with audit_x1_intro.py from the clip 5 scene capture.
Frame 28 covers a mirrored road car. Frames 177, 209, 221 and 426, 449,
460 cover the two delivered vehicles. RoadAttackerFragmentsMatchBothDirectionsInCarsBeforeVile
checks 1,604 active samples from 60 pieces, plus 48 observed retirements.
The final 12 pieces still in flight are checked only to the end of the movie.
Each sample uses the captured simulation clock and the post-scroll camera
relative to the car's launch coordinates. The test compares displacement,
speed, image index, animation timer, display eligibility and removal.

Initialization at $81:F36E ends by jumping to $84:8F07 without submitting
a sprite. Subsequent ticks call $82:80B4 only if ($0B9C XOR piece) is odd.
The viewport check uses $1E4D/$1E50 with half-open pixel intervals
[-32,288) and [-16,240) for the original view. An out-of-range piece
survives until its next display pass. The draw column records eligibility
derived from this dispatch rule. The slot's +$0E low bit alone is insufficient
because it remains set on 754 skipped ticks. The capture contains 26
post-initialization samples outside the viewport margins with the fragment
still active. All 26 occur on skipped display ticks.

The effect dispatcher at $80:F3B9 sends $0F through $80:F48C to
$81:F36E. The initializer replaces the pixel words at +05 and +08,
leaving +04 and +07 intact. In original-slot mode the engine imports
vacant records once at movie start and stores the retiring position
after the last movement. The fixture now checks fractional coordinates
directly. The live replay uses the imported $0B9C phase for the
alternating draw and removal test, including across clip boundaries.

At frame 177 the impact owns slot 0 and the first six fragments take
slots 1 through 6. The calls at $81:DBA0 and $81:DBD2 invoke $84:A4B5
after the first and second fragment lists. Each queues sound $23 and
attempts one centered burst ($02/$05). This accounts for slot 7 on
177 and slot 13 on 209. Missing the latter shifts the final group on
221. The third list has no such call. With 29 slots occupied the
original capacity admits two pieces, while the expanded pool admits six.
Of 60 captured fragments from seven groups, 48 retire within clip 5.
All 48 retire when the low bit of $0B9C differs from the piece index.
The audit checks this clock condition and the engine reproduces all 48
removal frames with the supplied camera and clock.

The uninterrupted runs from TAScar (`paced4` and `clock4`) compare
the full multiset of fragment slot, 16.16 X/Y, stored velocity and
animation image and visibility. $82:80B4 writes $81 on submission.
Bit 7 of +$0E distinguishes the 1410 drawn samples from 1409 with
only bit 0 set and 150 with both bits clear. This also covers the
repeated initialization sample on TAScar 582. Neither run reimports
effect records at a clip boundary.

| Clip | Frames containing fragments | Individual fragment samples |
| --- | ---: | ---: |
| TAScar | 211/211 | 1253 |
| Cars before Vile | 162/162 | 1610 |
| Vile | 20/20 | 106 |

Each run matches all 2969 fragment samples. These include pieces
carried across both boundaries. Other small effects, composited pixels
and complete scene parity remain separate questions.

### Road Attacker destruction (partial)

The X1 routine at $81:DA17 emits a centered explosion on tick 1 and
reads the signed offsets at $86:C90D backwards on ticks 5, 10 and 15
(-16, +8, -8 pixels). The last tick requests item drop row 1 via $84:A37F.
The cars before Vile capture records all four positions for the road car
(frames 29-43) and both deliveries (222-236 and 461-475) in bursts.csv.
These checks cover effect timing and coordinates. The following test
tracks drop selection separately from the explosions.

### Vehicle drops and item lifetime

`audit_x1_intro.py` reads the enemy pool for entry into vehicle phase
8, step 0. The high bit at +$0B identifies vehicles from the carrier.
The audit records the disappearance separately and samples the item
pool from $1628 in 48-byte steps. `road-drops.csv` joins 714 consecutive
updates across TAScar 966–1170, cars before Vile 1–489 and Vile 1–20.
It omits the repeated sample at each save boundary.

| Clip | Destruction entry | Removal | RNG low byte | Row 1 result |
| --- | ---: | ---: | ---: | --- |
| TAScar | 1121 | 1136 | 68 | None |
| cars before Vile | 28 | 43 | 212 | Big health |
| cars before Vile | 221 | 236 | 238 | Big ammo |
| cars before Vile | 460 | 475 | 139 | None |

`RoadAttackerDropsFollowTheItemSlotAcrossCarsAndVile` starts with the
seed from TAScar 965. The 724 generator steps consist of 714 gameplay
draws, six carrier turn decisions and four vehicle drops. The test
checks each resulting seed, the flight through the handoff, both
delivery credits, all four retirements and the item lifecycle. It
supplies the recorded player X for flight, clock parity, camera and
each chassis position at destruction entry. It uses a flat floor and
keeps the test player outside pickup range. Earlier combat and movement
remain separate tests.

* Slot $1628 retains fractions $00/$8E from the previous occupant.
  Health appears outside the live area at 43 and releases the slot at
  46. Ammo reuses it at 236. Its first movement is on 239. The launch
  update at $81:DF11 sets upward speed $02F5 and skips the draw call.
* At 268 the supported ammo stays at Y 441 + 239/256. The upward speed
  word remains -880 without moving the item. $81:DFD0 clears it when
  support disappears. A separate test removes the floor under all four
  recovery sizes and types.
* $81:DFE4 checks for less than 60 **before** decrementing. Frames 448
  and 449 still draw the item. At 450 the timer goes from 59 to 58 and
  the display starts alternating. The timer reaches zero on Vile 19,
  followed by slot release on 20. The test compares the display flag
  at +$0E bit 7 with the item's draw eligibility, without pixel capture.

### Road placement admission

$81:D5D1 compares the placement and player integer X positions. Equality
is accepted. The collision byte 16 pixels below the origin must be at least
$34. $84:A1D0 scans occupied slots with the same type, excluding the caller.
Two other type $11 actors reject the new placement. Type $12 shells do not
count. In TAScar the first two cars initialize at frames 81 and 168. The
third event at (6536,436) occupies $0E68 at frame 538 and is gone at 539.
XSharp checks admission before reserving a slot, so this transient allocation
is not simulated. Pending spawns count toward the limit.

$81:D595 retires after the movement update at integer X distance 384 or
unsigned world Y of at least 768. The latter is independent of player Y.
The source byte checks and boundary cases are in RoadAttackerSpawnTests.

### Road Attacker delivery

Clip 5 frames 46-149 and 291-394 cover two launches. The carrier occupies
$0E68 and the car occupies $0EA8. Each run starts from the recorded car
position. $81:DA96 tracks the carrier for 68 updates, lowering the car in
steps with a final five-update hold. $81:DAC8 moves it left for 34 updates.
Both routines use integer carrier coordinates and keep the car's fractional
bytes. Pursuit starts at -570/256 pixels per update.

IntroRoadAttackerTests checks 208 samples from delivery.csv, including the
first free update after each launch. RoadAttackerSpawnTests exercises the
entity with a moving Carrier reference.

$81:D541 dispatches the chassis update before the common retirement
check at $81:D595. This includes both delivery phases. The car can leave
the active area while being lowered or launched. Its shell disappears
with it, while the clamp remains attached to the ship. This path calls
$82:8398 directly and bypasses the destruction credit at $81:DA78.
$88:9511 skips allocation when two cars are present and still reloads
the drop timer with 240. The next request can refill a vacated slot.
RoadAttackerSpawnTests covers these code-derived edge cases separately
from the two successful launches in the recording.

### Delivered Road Attacker combat (partial)

Clip 5 (`delivered-combat.csv`) tracks both deliveries through removal, frames
46–236 and 291–475 inclusive. The chassis at $0EA8 retains X/Y fractions
212/6 on the first allocation and 4/182 on reuse. The shell at $0EE8 and
clamp at $0F28 follow integer coordinates with independent fractions 64/240
and 0/0. Both clamps disappear after 169 ticks.

RoadAttackerSpawnTests seeds the prior slot contents once and runs the
carrier from clip 4 frame 966 to clip 5 frame 476. It supplies the player X,
clock parity, random turn durations, a flat floor and buster launch events.
Both emissions use the computed flight path before bobbing. The engine initializes
the chassis, shell and clamp together on the delivery update, with motion
starting on the next update. Only explicitly linked companions join that
initialization pass. Ordinary road placements keep their normal scheduling.

The second allocation depends on the first release. The carrier uses actual
retirement credits to enter phase 10 on frame 476.

Clip 5 keeps the damage pointer at $0EA8+$38. It switches on frames 178 and
427 from $86:C8DF (center Y -2, half extents 24 by 12) to $86:C8E9 (center
Y +2, half extents 28 by 8). Neither the suspension nor the last change
of the physical deck at $86:C933 shifts this second damage box. On frame
191 a lemon is 31 pixels right and 9 above the chassis. Testing against the
moving support deck misses this hit. Frames 199, 208 and 211 reach the
inclusive 32-pixel horizontal limit.

`delivery-shots.csv` records the active shot slots from $1228 in 64-byte
steps through the contact update, excluding subsequent impact animation.
The comparison verifies 229 positions and collision sizes. Stored velocity
is compared once the shot is moving (the full charge retains an unused
velocity word before launch). The vehicle's own contact pass determines
damage. HP, phases and animations across both cars are checked against the
capture. The Python audit independently predicts all 18 damage events.

The test reads Y transitions from `delivery-input.csv`, reduced from the
hash-checked BK2 input log. The X1 charge controller runs through frame 475
without arm upgrades. The three-shot limit blocks presses at 225 and 228.
Releases at 151 and 415 emit full charges. The 26 admitted launches match
`delivery-launches.csv`, including the rightward lemon already in flight
during delivery. The weapon slot pool starts with
the first retained fraction for each of $1228, $1268 and $12A8. Later
fractions come from the simulated shots. Each shot uses its recorded pose
at +$3C, direction and the player's gun anchor. The test runs the production
projectile updates without writing shot positions, hitbox selectors or damage.
The test applies the pre-scroll viewport from `delivery-camera.csv` and
checks slot release frames as results. Through frame 475, 24 shots retire
and two remain in flight. Frame 476 in the last two launch rows is the
exclusive end of the sample, not evidence of retirement. At frame 459 the
left edge is 7187, keeping a shot at X=7155.25 alive until frame 460.
Full charges hit at 159 and 416, occupy their slots for eight impact
updates and retire at 168 and 425 independently of rendering.

`delivery-impacts.csv` records the 16 type $09 effects in the small pool
at $1928 (stride $20). The audit checks their stationary 4/2/1 image
sequence. The engine test uses the production sprite sequences to check
creation on the update after contact, pixel coordinates including lethal
hits, the source image X coordinate at every age and retirement at age seven. At frame 177 the effect is
at (7241,406), four pixels above the shot. Movement input, pose selection,
effect rendering and uninterrupted playback remain outside this test.

On frames 425 and 436 X is descending. Integrating the previous player Y
with the current stored downward speed gives gun anchors Y=434 and 433
(integer pixels). The floor resolves the player to Y=431 on both frames.
Poses 12 and 10 put the shots at Y=428 and 426. X1IntroBusterTests checks
both landing corrections with production strict X1 physics. For frames 448
and 459 the vehicle pushes X right during a leftward step. The launch fixture
uses the previous X plus that step's velocity before horizontal pushout.
Those horizontal corrections are inferred for this clip only.

### Intro encounter controller

The exporter maps X1 Intro event type 2, ID $0E at (6848,384) to
`logic_road_attacker_carrier` with the stable targetname `intro_road_carrier`.
The regeneration check requires exactly one such placement. The carrier
integration test loads this record from the shipped package in isolation
and addresses it by targetname through the engine's input dispatcher.
Regenerate with
`python tools/levels/regenerate_levels.py --game X1 --stage 0`.
[Event $0E](event-reservations.md) reaches $82:FB36 via $80:F626 in
USA Rev 1. Player X >= 7008 requests camera left limits
6976..7424 (right world edge 7680 at the native width). Once the camera
reaches 6880 the event allocates type $1A on frame 930. The next 35
updates cover the two page transfers and BG2 restoration on 931..965.
$88:9439 dispatches the descent, direction changes, timed flight and car
allocation. $86:CB06 supplies four flight durations. Expiration of a turn
precedes the drop timer check. The second destroyed vehicle ends delivery.

carrier.csv joins clip 4 frames 966..1170 to clip 5 frames 1..476.
Inactive timer bytes are normalized to zero until first written.
The test supplies player X, clock parity, the observed turn selections
and the previous retirement count. It checks all 681 movement samples,
including phase, timers, position, velocity and both delivery requests.
A separate engine test uses the engine RNG and checks the camera request
and creation of linked vehicles without feeding it either delivery time.

### Carrier background and sky

The ship hull is part of the Intro BG2 layout. The exported map already
includes the tile cells and the carrier event. The graphics selector at
X=4800 switches to background bank 1 and the trigger at X=6144 selects
palette 3. No additional ship sprite, level patch or texture is needed.

$88:93BA..9438 initializes the ship at (7040,256) and sets its BG2 pivot
to ($0B20,$0150). The main screen mask at $C0 changes from $13 to $11
while two pages transfer. In clip 4, frames 931..947 and 948..964 each
cover 17 rows descending from scroll Y=592 to 336 in steps of 16.
The second page adds 256 to scroll X. Frame 965 restores $13 and the
first page. Starting on frame 966, the visible source position in BG2 is
(2848,336) plus the integer camera origin minus the integer ship position.
Truncate camera and ship coordinates independently.

`carrier_background_rows` checks 3,422 original observations over clips
4..6. The 35 setup samples precede 3,368 tracking samples and 19 held
samples. Clip 6 frames 1549..1564 and 2146..2148 hold the previous
$B8/$BA scroll while the carrier slot already shows its next position.
The audit verifies these holds separately. XSharp updates the projected
position on simulation ticks and does not insert these console delays.
`carrier-background.csv` keeps the transfers, phase transitions,
hold boundaries and periodic samples for offline tests.

The carrier takes over `IBackgroundScrollSource` during the encounter.
It hides BG2 during transfer and requests high-priority BG2 above the
lower foreground and ordinary actors. This order lets the hull cover
the gradient in the low foreground and the top of the clamp. The
backdrop uses the sky color (80,56,72), matching palette 3 entry 5.
The other scroll sources keep their previous layer order and clear color.

### Carrier handoff to the Intro encounter (partial)

$88:9558 dispatches phase 10. $88:958C waits for type $11 to leave
the road before the 60-update wait. $88:95DC writes player X minus 32
to both camera left limits. With X at 7318 this gives 7286, or a right
world edge of 7542 for a 256-pixel camera. The ship is no longer
constrained by the ordinary flight limit ($88:9719). $88:9614 tests
the signed distance from X to ship X minus 180 in [-8, 7] before
moving half a pixel, including on the last alignment update.

The horizontal request and the effective limits are distinct. In
`handoff-camera.csv`, clip 5 frame 479 already has $1E5E/$1E60 at 7286.
The displayed left edge ($1E4D) is still 7190. The effective minimum
($1E56) is 7192 and maximum ($1E58) is 7286. After scrolling, the minimum
closes by two pixels per update. Clip 5 ends at 7210 and clip 6 resumes
at 7212 after the duplicate initial snapshot. The camera reaches 7286 on
clip 6 frame 38. The regression runs the engine's camera and carrier
together for 50 updates from the starting position, with a stationary
player at X=7318. The controller relinquishes the transition if a new
horizontal map constraint replaces it. Removing it mid-transition releases
the player and restores the road bounds if still owned. These cancellation
cases are engine safeguards. Later changes during the encounter are separate.

The two later requests originate outside the carrier. At clip 6 frame 813,
$83:D43B clears carry before adding -128 to player X (7331), setting both
requested limits to 7203. At frame 1674, $88:A5FB adds -96 to the X of
actor $33 (7347), requesting 7251. For these already pinned views both
effective limits step together by up to two pixels after the camera moves.
The carrier accepts two entity inputs while it owns the locked view.
`CenterOnPlayer` samples player X once and `FrameEscape` samples an entity
argument such as `!activator`. For other view widths the offsets scale to
one half and three eighths of the width. These are engine conventions
outside the captured 256-pixel view.

`encounter_camera_rows` finds actor $32 phase $1A substep 0 to 2 and
actor $33 phase 2 substep 2 to 4. The latter occurs 110 simulation
updates after the recall transition, excluding repeated clocks.
`encounter-camera.csv` checks both pans to arrival at frames 855 and
1698. The integration test dispatches both inputs through the engine I/O
system and checks the camera position and effective limits on all 68
samples. It supplies the action signals and a substitute escape anchor.
The default armor controller issues the first request on capture.
The rescue controller calls the second input with the live NPC.

The graphics wait at $88:963C depends on the transfer queue. The
[decode model](arrival-decode.md) predicts 33 updates from seven pages. $88:9773 places actor $32 at integer
ship X, Y minus 64 before the bob. On clip 6 frame 211 this is
(7490, 256). After 232 updates the ship ascends for 180 updates.
handoff.csv joins clip 5 frames 477..489 and clip 6 frames 1..623.
The carrier slot matches across the save boundary. The test checks
636 samples and skips motion on 11 repeated clock values. Ten are the
extra observations of clock 153 and the other is at clip 6 frame 199.

XSharp raises OnBossArrival once and exposes BossOrigin. The carrier
suspends player input and motion at step 4. The player state at $0BAA is
$1E from clip 5 frame 478 through clip 6 frame 636. The six bytes at
$0BAC..$0BB1 stay constant across all 648 samples. See player-hold.json,
regenerated from the two low-WRAM captures by audit_x1_intro.py.

### Audio uploads during the Vile sequence

The long holds in this section coincide with calls to $80:87A2. The
carrier, passenger and rescue actor test $1F26 before requesting music.
$80:87B0 selects the record and $80:86C6 sends blocks through the APU
ports $2140..$2143. The polling loop at $80:8736 waits for acknowledgement
on $2140. During these intervals the stack contains both a caller return
address and the return word $87AC. For example, at 50 the interrupted PC
is $80:872E inside the transfer loop, and the caller return is $88:95EF.

The audioTransfers field in slot-replay.json is derived from the original
stack, logic clock $0B9C and video clock $0B9E. Entry is the first recorded
sample in the call. Return is the first observation without the saved
call chain. Resume is the first subsequent change of the logic counter.

| Caller | Cue | Entry | Return | Resume | Repeated clock samples |
| --- | --- | ---: | ---: | ---: | ---: |
| $88:95EC | $23 | 49 | 58 | 60 | 10 |
| $83:D6D2 | $24 | 628 | 637 | 639 | 10 |
| $88:A72B | $25 | 1549 | 1565 | 1566 | 16 |
| $88:A673 | $26 | 2146 | 2149 | 2150 | 3 |

The first hold explains why the carrier and RNG initially diverge on 50.
The second caller executes $84:A003 after the transfer. X is already free
at 637 while the logic counter still reads 209. A model that suspends all
actors until the next change of that counter would release X too late.
The carrier precaches all four manifest entries during level load. It
requests $23 at the encounter hold and $24 before releasing control.
The ally requests $25 after the armor emits its first puff. At $88:A639
the standing phase starts a 128-tick wait followed by 60 ticks. This
controller continues after the passenger leaves and requests $26 at
$88:A673. The muted graphics test checks the actual OST source on each
request and the order of the four commands through the level reload.

Only the diagnostic replay uses recorded timing. At each music request
it samples the pending live update while the original call stack remains
present, then samples the completed update at return. The comparator
independently checks the cue and call interval on all 37 in-call samples.
The diagnostic does not introduce waits or recorded actor states into normal gameplay.

### Autonomous transfer timing

The `transfers6` regression uses the independent Vile import and enables
`sv_x1_transfer_timing` under strict X1 physics. Unlike `clock6`, it has
no clock or call-stack input from later reference samples. The engine
estimates work from the [music payloads](music-clock.md) and the
[graphics queue](arrival-decode.md). Both models are calibrated to this
encounter. The option defaults to off. See [Sandbox startup](../../demos.md#optional-x1-intro-transfer-timing).

Each admitted video sample consumes input. During an upload the engine
retains the caller, the pending controller order and the entities whose
motion has already been applied. On return it starts the prepared music,
resumes the caller and finishes that update exactly once. The two first
uploads also miss a dispatch after return. A graphics overrun instead
delays the next dispatch after the current one completes. Neither wait
pushes player input, advances the RNG or starts another logic update.
Host pauses and presentation-only frames consume no video samples.

* Across the first 2,719 video transitions, the update counter advances
  2,679 times. All 40 repeated samples agree with the original. The
  graphics tail accounts for one, the four audio transfers for 39.
* Mapped player state, position, stored velocity, HP, camera, RNG and
  carrier position agree through 2,921. The comparison includes 2,509
  occupied actor samples, 1,805 passenger position/HP samples, 47 shot
  samples, 37 observations inside music calls and 202 exit updates.
* Both runs clear the stage at 2,922 and dispatch the password screen.
  All 186 post-teleport samples check the remaining entities, camera,
  RNG, menu controller, choices and display slots. Many other logical
  and invisible entities still have no native semantic mapping.
* The separate `snapshots6` run stops input playback, restores a fresh
  XSharp snapshot inside each of the four calls and in phases 0, 2 and 4
  of the password controller. It continues from the next input in each case.
  It must reproduce the complete CSV and all 3,108 scene
  observations from `transfers6`, including the initial state. Only
  the uninterrupted run supplies the autonomous score.

Regenerate older run directories for the snapshot replays and the
`gameplayTick`, `bomb` and `password` fields. The original capture
directories are unchanged.

### Passenger descent and release

The phase 10 carrier creates the passenger sprite at $88:9773. Allocation
writes the integer position at ship X and ship Y minus 64. With native
slots enabled, the incoming actor keeps the fractional bytes in its slot.
In clip 6 frame 211 this is $0EA8 with fractions (244, 38) in 1/256 px.
The allocation frame still has stale image, motion and contact fields.

| Routine | Action in the captured Intro |
| --- | --- |
| $83:D064 | Descend by half a pixel for 84 updates, through frame 295 |
| $83:D090 | Read the preceding clamp image timer and apply the seven offsets from $86:CFF3, through 319 |
| $83:D64A | Start the drop at upward speed $0500 with gravity $40, on 320 |
| $83:D68E | Integrate first, then bound stored downward speed at $0580 |
| $83:D667 | Consume floor contact from 376 on 377 and select the landing pose |
| $83:D6A0 | Consume the animation end flag on 392, then wait 176 updates |
| $83:D6B1 | Start the last 60 updates on 568 |
| $83:D6C6 | Return control to X and enter phase 4 at the first combat decision |

The arrival controller models the clamp image durations (4, 4, 4, 4, 4,
2, 2) and uses the terrain descriptor at $86:CF40. It runs separately
from the ascent of the ship. On the last full falling steps the actual
displacement is 5.75 pixels per update while the stored speed is 5.5.
The foreground at Y=448 resolves the actor to Y=414 + 38/256. The ship
finishes its first ascent at clock 204. The passenger finishes at clock
209. This happens to be five updates later in the unmodified Intro.

`passenger.csv` contains 427 observations from 211 through 637. The
regression uses collision data from the shipped X1/00 package. It seeds
the allocation position and checks all 417 subsequent simulation updates
against phase, step, position, stored vertical speed, image, image time,
floor contact and control release. During the audio transfer the
original holds clock 209 from 628 through 638 and releases X on 637.
The arrival test stops at that release and compares the final observation
of each clock in the fixture. XSharp does not insert those extra video frames.

The exported carrier still raises `OnBossArrival` at allocation.
`PassengerOrigin` follows the logical actor, `OnPassengerLanded` fires
on floor contact while X is held and `OnEncounterReady` fires after
release. If the map supplies another actor via `TrackEncounter`, the
passenger relinquishes its slot. Otherwise it keeps its position, slot
and animation and becomes the encounter enemy. Cancellation releases
the passenger in both cases. A lower test road at Y=464 delays release by three
updates. Missing road geometry aborts below the Intro playfield and
releases the lock without a landing or ready event. These alternate
scenarios are engine safeguards and are not recorded movie behavior.

The passenger renders from the existing left-hand Ride Armor artwork in
`Vile.png` (QuadFactor). The carrier drives the single animation directly
so that rendering cannot advance the poses between controller updates.
The controller uses images 0, 12, 16, 0, 13, 14, 15, 14 and 13. In X1
assembly $52 (pointer table $8D:9533), the lower foot pieces end nine
pixels lower in image 12 than in the grounded poses. The upper part
moves up two pixels. The crop keeps that difference and anchors grounded
soles at actor Y + 34. The DX9 regression checks indexed pixels against
the project sheet, including the transparent background. This does not
establish pixel parity with a composited SNES frame.

### Passenger landing, facing and the encounter clock

The carrier writes $40 to $0C11 at $88:95C6 before calling $84:9FEB.
In the last road segment the player sprite still shows $22 at $0BB9 on
input 478. The first held update at 479 shows $62. X turns right even
when walking left into the event. The horizontal register stays at
−256 in 1/256 pixels per update. The carrier now requests that facing
on the first locked camera update. The other cinematic holds keep their
own direction.

On the Vile recording, floor contact is set on 376. On 377, $83:D667
reads bit 2 of $2B, selects step 4, requests sound $39 and calls
$84:A341 with A=10, X=2 and Y=1. The vertical camera routine $80:E184
decrements the duration and toggles the phase before applying the offset.
$1E7A is already 9 and $1E85 is $80 on 377. The four +2 px pulses at
378, 380, 382 and 384 move the rendered view only.

$83:CD6C uses the same logic as the playable vehicle, including two
mud probes at $83:CDEA. Each successful $82:82D3 allocation draws
once via $84:9086. The two $09/00 effects at $1968 and $1988 have
integer origins (7505,446) and (7475,446) on 377 through 400. Both
are absent on 401. Skipping the draws selected a different opening
attack. The separate $10/0B effect at $1948 allocated by $83:CD41
and the fractional bytes of the effect slots remain unverified in
XSharp. The particle check compares integer origins and lifetimes.

The additional `clock4` diagnostic supplies the $0B9C cadence in clips
4–6, including uploads. The stage clock freezes when $88:A6F5 requests
the exit ($1F9B = 4). X still updates on every video frame in phases
$1A and $18. The diagnostic therefore keeps dispatching during those
phases. It consumes all inputs and records every video sample. The $24
request keeps X held at 628–636 and releases control on 637. RNG matches
through 2925, four samples past the scene boundary. The controller check
distinguishes locomotion, capture ownership, grip, dialogue and departure.
It checks reviewed dispatch families during ordinary locomotion. It does
not imply that all player fields or every rendered pixel agree.

With this external clock, X's position, stored speed and HP, camera
and carrier coordinates match on frames 1–2921. Mapped actor integer
positions match on all 2509 occupied samples. The passenger matches
fractional position and HP in all 1805 phase-2 samples (211–2015).
The exit check compares the controller, pose and visibility over all 202
samples of the walk, teleport and offscreen hold. It checks the countdown
at the center even while the pose stays unchanged. The scene changes on 2922. The remaining 186
samples still count in the 3107-frame comparison. Neither this
diagnostic nor the unpaced encounter proves whole-scene parity.

The reviewed player dispatch matches through 2921 in `clock4`. At
2922 the original clears the player and camera coordinates. The
password audit takes over from the player comparison.

In `paced4`, the encounter runs without the reference clock. The player
controller matches 2649/2921 gameplay samples, first differing at 617. Rescue
ownership and steps match 1798/1960 samples where at least one side
is in a rescue mode. The exit controller matches 112/202 samples.
X starts the exit on 2704 instead of remaining in dialogue. Walk,
teleport and scene replacement are 16 frames early (clear on 2906).
The remaining differences include 16 fewer HP and camera matches at
the boundary and 16 fewer actor matches at departure. Combined motion,
camera and HP matches increase from 2490 to 2576. The earlier stuck
scene kept the same camera and health even when it should have ended.
Do not add a fixed delay to compensate for this drift. RNG diverges on
50 during the first upload. The 49 matching seeds are the initial
prefix. The ten incidental later matches in the previous run are gone.

The two shots travel right. $83:CFAC dispatches the armor action
before $82:80B4 and the player weapon scan at $84:9B43. $84:9C0E
tests the moved body (descriptor $86:CF3B) and $84:9E15 applies
damage. $83:D023 arms recoil for the following update. Checking
contact only during the earlier player pass delayed both impacts.
The low seven bits at $0ECF fall from 127 to 126 on 680 and 125
on 691. The impact bit is set for one update ($FE, $FD). The
$1228 and $1268 slots enter phase 8 on the hits and clear on
681 and 692. All 47 occupied buster samples in this diagnostic
match in type, fractional position and stored speed.

In `paced4` the encounter still runs one update per input. The first
pulse is therefore on 367, eleven updates ahead of the original video.
The first capture displacement is on 762 instead of 783, after another
ten repeated samples during cue $24. The old stationary position through
782 came from missing the hits and taking a different attack path.
With the first panel consuming Start, 2578 of 3107 samples match
position and stored speed, and 2490 also match camera and HP.
The regression retains the video prefixes up to the first real change
and checks both runs against the reference by logic tick for all 26
landing samples (376–401) and all 767 player position and camera
samples from attachment through the pre-rescue dialogue (782–1548).
No waits, input edits or recorded positions are injected into the game.

### Player capture and conversation

The dispatch table at $81:82A6 routes $2E to $81:8E90, $30 to
$81:8F4B and $32 to $81:9186. The player pass precedes the armor and
text controllers. The state requests at $84:A052, $84:A066 and $84:A075
reset the substate and leave the current image in place for that sample.

* The first hit on 781 still shows the preceding player image. On 782
  selector $44 starts at $AF:A44F. The first transition to image $34
  has event bit 0 for one tick. The final $33 has bit 7 set. The next
  grounded update switches to assembly $66, image 0 at $AF:CFA0.
* On 976 the armor requests $30. Each subsequent player pass selects
  $AF:CFC8, image 4. The grip renews the request until the armor stops
  writing step 0 on 988. The dialogue holds step 1. The rescue shot on
  1547 requests $2E again and retains the grip image until 1548.
* At 1957 the player leaves capture for a held conversation. The speaker
  counter at $1F3C is sampled before the text task updates. Nonzero, 2,
  3 and 5 select the steps on 2292, 2293, 2300 and 2383 with Start held.
  $AF:CFA5, $AF:CFCD and $AF:CFD5 drive the gestures. The first request
  returns immediately. The next three also advance the selected script.
  The slow-input regression keeps the first page open and checks that X
  waits for the next cue instead of completing the gesture on a timer.

In `clock4` the comparator checks phase, step, capture and hold ownership
on 1,939 consecutive samples (781–2719). It separately checks assembly,
image, remaining duration and flags on the 1,938 samples owned by these
animations. The preceding locomotion image on 781 is outside this second
check. The display uses existing TakingDamage, Tired and Stand frames
and applicable equipment layers. These are approximations of the poses,
not a pixel comparison with the original art.

### Combat and capture

`encounter-opening.csv` covers all 352 video samples of clip 6 from
release through the lift before dialogue. Positions and stored velocities
are in 1/256 pixels with positive upward velocity. `shot1` and `shot2`
are the phase bytes in slots $1428 and $1468, or -1 when absent.
Allocation retains the previous velocity until initialization. The
upper bit of the actor health byte is recorded separately as `hit`.

| Frame | Observation |
| --- | --- |
| 637–638 | Input is free, clock 209 repeats |
| 639–640 | Phase $18 begins, then launches with speeds +376 and +1363 |
| 680, 691 | Actor HP drops from 127 to 126 and then 125 |
| 692–693 | The first $16 shot spawns and initializes with speeds -501 and -99 |
| 694–738 | Phase $0E dashes left at stored speed -1024 |
| 739–740 | A second retreat starts at a horizontal separation of 30 pixels |
| 781 | First shot enters phase 2, player phase becomes $2E and $0C2F becomes 1 |
| 792–794 | Second shot spawns, then the actor approaches at speed -376 |
| 812–813 | $0C26 becomes $80 and the actor enters phase $1A, then starts camera centering |
| 933 | Walk toward player X + 32 after 120 updates |
| 946 | The second projectile slot becomes free |
| 962 | Enter the grab when the signed horizontal error is in [-8, 8) |
| 970, 976, 982 | Select images 9, 33 and 32. Player phase changes to $30 on 976 |
| 988 | Phase $1A step 8 holds image 32 at the dialogue boundary |

The controller branches at $83:D0DA..D159 and $83:D6E7 on separation
(32 and 160 pixels), remaining player HP and random draws. Below 4 HP
the retreat replaces specific attacks. The shared walk, punch, dash and
landing scripts use the Armor Soldier animation data. Fist positions and
damage windows use the existing Ride Armor punch table and animation
flags. $83:CBB2..CC45 adds recoil after movement. For a one-point hit
from the left the next four X displacements are 192, 128, 64 and 0
subpixels with an extra 64 downward, independent of stored speed.

$83:D725 allocates type $16 at integer X ± 22 according to facing and
Y − 30. Both shots here face left. The first shot already moves with X
on frame 782, well before the armor walks over. $83:D755 tests the high
bit of $0C26 for the later transition.

* $81:B3DD aims via $84:A07C, $86:C072 and $86:EEB7. The low two
  random bits select double speed when both are clear. The lifetime
  test at $82:806E has 64 pixels of margin on each side before movement.
  The display test at $82:80B4 uses 32 horizontal and 16 vertical after
  movement. A hidden projectile can still occupy its slot.
* $81:B47F calls $84:A052 to start player mode $2E. On the next
  update $81:8E90 and $81:9934 read $86:BA3B. The initial upward
  speed is 512, gravity 64 and horizontal drift 138 subpixels away
  from the attacker. $81:8EF7 clears vertical speed on prior ground
  contact before gravity. Both speed registers remain set during
  the grip ($30) and standing hold ($32), even without integration. $81:B47E samples the player's integer position
  before terrain correction, preserving the shot's fractional coordinates.
* $83:D43B starts the camera pan. $83:D4C8 and $AF:C768 time the lift.
  $83:D760 uses the offsets at $86:D016. Images 33 and 32 place X at
  (-45, +9) and (-41, +3) relative to the armor, preserving X's fractions.
  The attached projectile follows the change on the next update.

The controller test uses the exported road, the release seed at $0BA6,
the two incoming hits, prior projectile slot fractions, player HP 2 and
player coordinates through impact. It checks the armor state, image and
timer, contact, position, stored velocity, both shots, captured X and RNG
through frame 988. The separate entity test supplies the recorded camera
pan and a flat road. It fires actual lemons from the two observed launch
points, checks damage and retirement, capture ownership, immunity and
release of the eight-slot projectile pool. It also checks controller
speed separately from physical velocity during capture and rescue. Neither test runs an
uninterrupted movie from power-on or verifies all high-HP paths.

### Rescue and boarding

The carrier's default controller now opens a gameplay `hud_dialogue` at
the lift. Both dialogues wait for actual input. Their short English and
Portuguese lines are temporary XSharp text. The 360-update timeout covers
the initial approach only. The entity test uses the captured Start
inputs in one run and holds the first panel open without input for
500 updates in another. Losing the encounter anchor cancels the sequence and
restores owned road limits without replacing a newer camera lock.

`rescue.csv` comes from the same clip 6 WRAM capture. It includes every
video sample from 1303 to 2016. There are 697 gameplay updates after the
initial sample, with 16 repeated clocks after frame 1549. The test uses
the exported road and initial positions and slot fractions. It checks
armor phase, step, position, stored velocity, image and image timer,
X's position, the supporting actor's phase, step and position, the
electric effect slot, camera request and boarding. Projectile checks
cover the visible flight at integer coordinates. The live entity test
checks the signals against the carrier itself on a synthetic road.

| Frame | Observation and controller |
| --- | --- |
| 1303 | After the panel closes, $83:D78A allocates actor $33 at camera left minus 48, Y 431 |
| 1504 | The first charge emits $1C at (+22, -3) via $88:A744. It stays still for ten updates, then moves five pixels per update |
| 1547–1548 | The hit frees X from the grip. $83:D512 starts phase $1C. The attached shot retires, recoil starts and the ship acknowledges recall |
| 1594 | X stops drifting at X 7314 + 206/256, Y 431 + 122/256 |
| 1627–1674 | $88:A5AC moves the ally four pixels per update until past player X + 32, then requests the second camera pan |
| 1734–1935 | A 60-update hold ends. The next charge emits the second blast |
| 1936–1957 | The armor reacts on the next update, rises at five pixels per update and clamps at Y 310. X changes to phase $32 |
| 1958–1974 | $83:D59D synchronizes the clamp and armor. $86:CFFA supplies the offsets -5, -4, -4 and 0 |
| 1975–2016 | The last 42 updates lift the armor one pixel each before the next carrier update removes it |

The passenger starts with 127 HP at allocation, including the pending
spawn sample. $83:CF8B initializes $27 and $3B together and selects
receiver 3. The shot at $88:A744 is weapon $1C. Its damage byte at
$86:EFD7 + $1C is $10. On 1547 the observed $27 changes from $7D to
$ED, then to $6D on 1548. $83:CBBD caps the recoil at seven, independently
of the 16 HP loss. The live entity test checks the transition and the
second blast without applying any more damage.

#### Escape smoke and the exit clock

In X1 USA Rev 1, $83:D512–D63A calls $83:D80D before the armor moves
in phases $1C, $1E, $20 and $22. The gate tests the low three bits of
$0B9C. On a boundary, $82:82D3 looks for a free 32-byte effect slot in
[$1928, $1D08). A failed allocation consumes no random number. Effect
$09/$80 starts at the integer armor position plus (17, -11). One draw
from $84:9086 selects right on an even value and left on an odd value.

$81:F026–F090 integrates the old velocity (initially ±192/256, -2)
before reducing the horizontal speed by 6/256. A sign change retires
the effect, even outside the visible area. Left reaches zero on update
32 including birth. Right reaches zero on 32 and retires on 33. The
first left puff is allocated on 1549, moves on 1565 after the $25 music
upload and disappears on 1596. The right puff from 1573 reaches zero
on 1604 and disappears on 1605. The last left puff, born on 2013,
survives offscreen through 2043 and retires on 2044.

The rescue test checks 57 emissions and the generator value 3002 on
2016. In `clock4`, the count matches on all 495 occupied samples.
Slot identity, allocation state, exact positions and stored velocities
match on **495/495** samples. From 1549 through 1564 the $25 upload
interrupts the update with a pending puff in slot 3 ($1988). The speed
words +26 and +28 still contain 240 and -1856 in 8.8 units from the car
fragment in clip 5. The overlay and dust controllers do not replace
those words. On return the smoke dispatcher initializes its own speed.
The arm is still visible during the call, accounting for 16 fewer
hidden observations than when the completed update was sampled early.
Its slot, position, velocity and visibility match on **104/104** samples.
These measurements are separate from the
integer actor-position score. The earlier smoke at 420 belongs to the
highway traffic described below.

**Rescue effect dependencies.** At 988, $83:D4D4 prepares window
arguments for $83:F74A. The window ($2A) writes its parameters to +04,
+05, +07 and +08 of the first free small record. The values $80 and
$58 at +04 and +07 survive its release on 1303. On the first hit,
$83:CFE5 calls $83:D7AC (debris $2B, initial variant $14, vx -1,
up 3, gravity 48/256, one bounce at Y 444), then $83:D7ED (burst
at -19, -12). $83:CD18 adds the attached $2C/$0D. These occupy slots
0, 1 and 2 at 1547. Slot 3 therefore supplies $B0 and $8B to the first
puff at 1549. The fragment routine $83:F9B5 tests the prior integer Y
before bouncing and keeps the fractional Y when replacing the pixel
word. It bounces on 1604 and retires on 1651. During recoil, $83:CDB3
also emits up to four floor puffs on four-tick boundaries. These are
allocated in first-free order. The release pose ($81:8E90, selector
$44) sets bit 0 on its fifth update, calling $81:9C70. The resulting
$0B/00 follows X without a draw on 1568. $81:F0D7 checks the player's
state against $1E on the next update and retires the effect after the
second ground puff has taken the next free slot.

The passenger clamp uses $88:9750 and $83:FA36 on both transfers.
It starts 32 pixels above the pre-integration ship, keeps the old X
fraction and clears the Y fraction. It extends for 84 half-pixel steps,
opens, then waits up to 60 updates. The returning armor shortens that
wait by signaling closure. The last 42 updates retract one pixel each.
The slot, position, stored velocity, image and visibility match all
413 samples (211–440 and 1834–2016) in `clock4`. The car delivery
clamp has a separate controller. Both use the same ten indexed poses.

The [combat and rescue flash](vile-impact.md) inherits the integer
coordinates of the dash dust that occupied its slot at 701. Slot,
fractional position, animation and visibility agree on 69/69 samples
in `clock4`, including the hidden initialization at 1547. The pellet
impacts agree on all 14 samples. Flash pixel composition and autonomous
whole-scene parity remain open.

#### Warning input and panel timing

The first panel has its own pause gate. $80:9E68 checks $1F3B before
testing the Start edge in $0BE3. $83:D4F5 calls $83:F74A, which sets
$1F3B to $2A and bit 7 of $1F2C. The gate is zero through 987, $2A
from 988 until the rescue shot, and $2B after $83:CFF0. Both the early
pause check and the captured player update must honor the gate. Once
the capture ends, the encounter hold already owns input.

The window uses $83:F51A..F66A with half extents 88 by 40 at (128,72).
It starts the text task on 1079. The existing X1 text controller uses
message 1 ($84:CB02), with 19 + 19 + 13 + 16 glyphs at
delay 4. $80:E79B batches eight glyphs while Start is held. $80:E7FE
waits for confirmation, then $80:E89F scrolls nine rows. The English HUD
applies the BG3 writes and scroll commands. The translated HUD maps
the same clock to its local text. The task clears
$0060 on 1212. The mask starts contracting after 1213 and releases
$1F2C on 1302. The next update starts the rescue. The integration
test supplies held Start on 1169–1184 and 1194–1250 and checks that
gameplay stays unpaused.

#### Farewell input and speaker cues

On the last ascent update $88:96E3..9708 requests message 0 and
allocates the two speaker slots. The window starts on 2200, centered
at (128,80) with half extents 88 by 48. The text task begins on 2290.
$84:C8D6 has eight pages with 46, 71, 44, 78, 39, 74, 54 and 23 glyph
ticks. Between pages it scrolls 7, 9, 7, 11, 5, 11 and 7 rows and
requests a delay of 30. $80:E92C checks held input after yielding once.
Start held on 2243–2651 releases the text task on 2602 and the window
on 2692. Without input the first confirmation remains pending. Portuguese
retains the local translation and Unicode font for accented characters.

$88:A678 turns the ally on the first nonzero $1F3C sample (2292).
$87:ABAE adds the offset at $86:D17A to the camera for the right
speaker. The built-in sequence retains that horizontal anchor at
camera left + 192 from the next carrier update, even after the
speaker leaves. The HUD now reserves the [three portrait actors](dialogue-portraits.md)
through the enemy pool. Each keeps the fractions of the previous occupant.
The enemy pass sees the previous text update. The right actor is allocated
before the left actor even though X speaks first in the farewell.

#### Intro dialogue regression coverage

The warning at $84:CB02 contains 19 + 19 + 13 + 16 glyphs. The old
first line counted one extra glyph. With Start held the error changed
only the final batch in the movie. Without input the correct first
confirmation wait occurs on update 1349, four updates earlier. The
integration test checks the wait, the 67 text sound requests ($0B), the
mask and both text margins. The two translations share the same clock.

The isolated and continuous replays compare the following against clip 6.
The initial state is recorded separately on the isolated path.

| Observation | Samples | Checks |
| --- | ---: | --- |
| Window actor $2A | 808 | Phase, message, half extents and cleanup |
| Live text task $60 | 445 | Scheduler return, native program offset, waits, speed, batch, scroll and speaker signals |
| Portraits $3C | 760 | Slot, speaker, position including fractions, step and visibility |
| Visible subset | 443 | Selected sprite frame, script cursor, flags and time remaining |
| Hidden subset | 317 | Slot ownership before activation, excluding stale animation bytes |

The comparison also rejects unexpected actors or tasks on all other
samples. The snapshot replay restores each new speaker/phase combination
and must continue producing the same trace. See the [atlas and display
checks](portrait-art.md) for normal-speed video and which images occur
only in slower conversation. The SDL production probes check all nine
textures on Direct3D 11 and OpenGL. See [dialogue and rescue frames](rescue-presentation.md)
for the original English BG3 surface and the separate body assemblies.
These checks do not establish full composited scene pixels or audio
waveform equivalence.

The controller keeps reference timings for charge and clamp poses. It
does not run the original graphics queue. The electric effect uses
existing sheet frames. Some armor firing poses still use idle. The
captive uses the dedicated rescue sheet. The two blasts are scripted scene
projectiles, with no general combat damage. The association between the
supporting shot and its target is specific to this encounter.

#### NPCs and reusable art

`XSharp.Engine.Entities.NPCs.NPC` derives from `Sprite`. It defaults to
scripted movement, no solid body or contact, and survives offscreen.
It accepts `FaceLeft`, `FaceRight` and `FacePlayer`. The optional X1
module registers `XSharp.NPCs.X1.Zero` as `npc_zero_x1`. A level may
place that actor independently with `origin` and `targetname`. The
inputs `Idle`, `Charge`, `Aim`, `Dash`, `Crouch` and `Jump` select
poses. The scene controls displacement, dialogue and timing.

`ZeroX1Art` prepares the project sheet and palette separately from
the NPC and its projectile. A future playable controller can reuse this
presentation without inheriting NPC behavior. The NPC has no player
slot, player input or inventory. Sigma Stage I still needs its own
encounter logic. The pixel tests compare the crops with the project
art, not SNES composites.

### Carrier return and departure

Clip 6 frames 624..2693 cover the rest of the carrier's active flight.
$88:955D copies the linked actor's integer X when Y is below 256, before
bobbing. It keeps the carrier's own subpixel fraction. The actor updates
after the carrier, so return.csv uses the preceding sample of the linked
slot. At frame 2017 boarding removes actor $32. At frame 2200 actor $3C
takes over slot $0EA8 and at frame 2603 it leaves. The carrier therefore
sees 183 inactive samples before tracking the replacement and 90 more
before completion. The audit checks both occupancy and type, since an
empty slot keeps the last position.

Use `TrackEncounter` again when the anchor changes. The integration test
dispatches the inputs by the exported name, including an `!activator` that
is still queued for spawn. The carrier holds its last X until that actor
is live. As a map safeguard, losing an actor before boarding cancels the
return and releases owned camera bounds without firing departure or
completion outputs. This is tested during the wait, descent and boarding
wait. Confirming boarding allows the actor to disappear on that update.
The later ascent and clearance wait do not require a live actor.

$88:9678..9718 waits for bit 6 of the actor's status, then waits 180
updates before descending one pixel per update for 90 updates. Bit 1
starts the second ascent. Only 179 of the 180 ascent updates move the
ship, because the last one starts the next event. The final wait ends
when the high bit at $1F2C clears.

| Engine input | Observed change | Engine output |
| --- | --- | --- |
| RecallCarrier | Wait begins at 1548, descent ends at 1834 | OnReadyToBoard |
| ConfirmBoarding | Ascent begins at 2017 and ends at 2200 | OnDeparted |
| ClearDeparture | Active flight ends at 2693 | OnEncounterEnded |

The regression checks step, timer, both coordinates and flight completion
over 2,070 samples, skipping 29 repeated clocks. It supplies anchor X and
the encounter signals from the capture. The engine test exercises the
same inputs and outputs with a substitute anchor. The built-in sequence
also exercises these commands without injected signals. It models
the change in anchor while the reference flight test verifies the
actual slot reuse.

After the final panel closes, the built-in sequence keeps the player
held during the ally's departure. The ally enters the exit phase on
2693, crouches on 2694–2699 and takes the jump pose on 2700. From
2701 through 2719 the update subtracts 2726/256 pixels
from Y ($88:A6C5). Once the NPC is above the view by 32 pixels, the
controller hands off to X and fires `OnEncounterEnded`. The built-in
output is therefore later than flight completion. An external anchor
still receives the output at flight completion. The built-in carrier
retains its final position in phase 4 and keeps the camera pinned
($1E56 and $1E58 both read 7251) until scene replacement. Retiring it
when the NPC leaves instead let the camera drift for 45 updates.

On the last jump displacement (2719), $88:A6F5 requests the exit
($1F23 and $1F9B become 4). This suppresses the next stage RNG
advance. The seed stays at 10121 from 2719 through 2925.
On frame 2720 the player enters phase $1A. X walks to the pinned center,
stops at 2766, skips the boss victory music and pose and starts the
teleport at 2799. $81:8C55 sets step 6 and loads 32 into $0C33..34.
$81:8C95 enters step 8 without consuming a tick. Only $81:8CB4 begins
decrementing the word, so both 2766 and 2767 carry 32. The upward velocity takes effect at 2807. The test
normalizes the initial subpixel position to a local camera and checks
the walk and rise through 2808. The host decides which level to load.
The Sandbox normally reloads the level. Hosts opting into
`GameManager.ShowX1IntroPassword` first display the password and wait for
confirmation. The movie comparison enables this option.

### Intro rescue on the exported map

With Sandbox assets available, `tools/Test-Regressions.ps1` runs the
`x1-intro-rescue` phase against the checked-in X1 `00.xlevel` with original
object slots, the strict X1 player and muted DX9 output. The test starts
after normal startup, selects the background bank and palette skipped by
the shortcut, places X at (6624,430) and moves right across the
carrier trigger. It protects X during the vehicle fights, turns toward
the cars and taps the buster. At passenger allocation it removes protection
and sets HP to 2 to exercise the stun branch. Only dialogue advance inputs
follow. The smoke test taps Jump once per 30 updates, visits each of
the eight farewell pages and checks the camera through the exit and
after reload. The level supplies the actors, projectiles, collision
and camera.

On the first clamp image 4 the test reads back one rendered frame. It
checks hull colors in the top 32 rows and sky coverage and black gaps
in rows 92..107. Use `--capture=PATH.png` to keep this frame.
A separate manual check of one 768×672 DX9 capture aligned the hull
to BG2 source (2674,273). Outside the HUD rectangle (x < 23 and y >= 44),
11,194 opaque bank 6/7 samples in the first 80 logical rows matched
the exported tiles and palette at pixel centers. The automated smoke
test checks coverage, not this exact camera position or pixel count.
The test also checks that every delivered clamp occupies its render slot and
shows all ten poses. The number of deliveries can exceed two when a car
escapes before the two required retirements. The test also requires both
conversations, the ordered pose changes of the
same non-player ally, boarding, departure, X's teleport and a reload with
controls available. It tests one playable route under those conditions.
Its frame numbers are relative to the test start, not movie timestamps.
The companion capture regression checks that `PassengerOrigin` keeps
following the live actor after the descent ends and throughout the rescue.

### Carrier clamp and vehicle layering

$81:D6A5 allocates a type $1B companion for delivered vehicles after
allocating the upper shell. The encounter needs three free slots for a
delivery. $82:A0DE runs the clamp independently and $82:A171 anchors
it at the integer carrier position plus the extension minus 33 pixels.
The clamp extends 48 pixels, holds while changing pose, releases the car
and retracts. Its final active update is tick 168. It retires on tick 169.

The clamp.csv fixture covers clip 5 frames 46..215 and 291..460.
RoadAttackerClampFollowsCarrierAfterCarReleaseInBothDeliveries supplies
carrier positions and checks the companion's phase, step, extension,
image index, position and removal. RoadAttackerDeliveriesEarnCreditOnlyAfterBothShellsRetire
also checks all 340 rows against the flight computed from player X, clock
and turn choices. The captured carrier coordinates are assertions in this pass.
RoadAttackerDeliveryTracksLiveCarrierAndDetachesOnLoss runs the engine's
controller dispatcher from activation through the first 48 lowering updates.
It verifies same-update linkage and slot release if the carrier disappears
before launch. This synthetic cancellation case is separate from the movies.

The companion at $0F28 uses assembly $29 (+$16), the image in the low
seven bits of +$17 and tile base $D0 (+$18). In the extraction revision,
$8D:8000 + 3 × $29 points at $8D:8C7B. Stage 0 load set 7 provides
graphics $26 at VRAM word $1D00 and palette $0080. The ten crops share
a (40,32) pivot. The clamp renders behind the car and shell. It has no
independent physics or collision. The controller selects the image each
update, including repeated poses during the release.

Regenerate in an empty work directory using X1 USA v1.0 and the repository
root as the current directory. Copy the two RoadAttackerClamp files from
the art directory into `XSharp.Enemies.X1/Assets/Enemies`.

```powershell
dotnet run --project EnemyExtractor -- --rom "$rom" --ids 11 --output "$work/packets"
dotnet run --project EnemyExtractor -- --rom "$rom" --packets "$work/packets" --recipe docs/enemies/x1-carrier-art-recipes.json --output "$work/art"
```

`IntroCarrierClampKeepsTenIndexedPosesAtTheCarrierPivot` checks each DX9
texture against the exported pixels, including transparent areas and
opaque pixel counts. Offline comparison of clip 5 frames 95, 132 and 170
confirmed the piston and platform colors at SNES channel precision.
These captures include occlusion by the vehicle and the ship. Full scene
pixel parity and uninterrupted playback remain unverified.

Open checks include full-scene composition, facial and electrical
effects, complete dialogue presentation, the final fade and reload,
ride contacts, rendered debris and an uninterrupted player and RNG replay.

#### Highway traffic and exhaust (clip 0)

The X1 USA rev 1.1 event stream beginning at $85:82EB has four
type 1 / $21 placements. The exporter reads the lane's signed draw
group at $86:DE9E and 8.8 velocity at $86:DEA6. The graphics index
is independent ($86:DE9B). Both ROM revisions use the same tables.
The editable and runtime entries expose model, speed in subpixels
and draw order on `prop_highway_car`.

| Position | Model | X speed | Draw group | Allocated | Retired |
| --- | --- | ---: | ---: | ---: | ---: |
| 319,360 | Compact | -2 | 4 | 284 | 395 |
| 383,368 | Standard | -2 | -2 | 327 | 438 |
| 479,360 | Compact | -2 | 4 | 392 | 504 |
| 511,363 | Damaged | -3.5 | -2 | 414 | 492 |

$80:9A6A advances $0B9C once per gameplay dispatch, including the
two teleport steps after READY. Clip 0 restores the full byte from
the initial saved state and holds it through READY. No subsequent
alignment is applied. $80:D1ED calls
$80:DDDB before $80:D345 scans the small pool ($1928..$1D07).
$80:DC36 streams the next placements afterwards. A new record
retains the old 8.8 velocity until its first dispatch.

$82:F554 ($82:F54D in rev 1.0) rejects an initial integer X at or
behind the player. Later overtaking is allowed. Assembly $3C calls
$82:F5C8 before movement on every eighth tick. Successful allocation
consumes two random values, placing smoke at integer X + 17 + (r1 & 15)
and Y - 19 + (r2 & 15), retaining the slot fractions. $82:823E then
moves the car. $82:808F checks a 96 by 80 pixel margin on each side.
The car can emit on its retirement tick. At 452, slot 0 allocates slot
6 before slot 3 retires. At 460, slot 3 contributes 96/256 pixel
to the new puff's X coordinate.

The comparison checks motion, allocation and the animation script
($AF:BEDC..BEFD), including image and remaining duration. The
[three passing car models](highway-cars.md) use the dedicated stage
assemblies. The replay checks 408 initialized submissions by slot,
including the source rectangles, palette names and pivots.

With reference pacing, all 220 traffic observations match, as do the
105 exhaust samples at 420..524 (slot, position and speed). The first
RNG mismatch moves from 420 to 629, when the original GunVolt changes
state. Its removal at 633 is still missing. The original and simulated
actor rosters match on 255 samples instead of 366, despite the same
first position mismatch at 633. They encounter different later actors
once the trajectories diverge.

The independent chain agrees on all 210 traffic and 74 smoke samples
through 493. At 494 the reference repeats clock 65 even though the lag
flag is clear. The chain advances and its camera, RNG and effects diverge.
Subsequent deaths and level restarts produce additional traffic and smoke.
In clip 0 the chain's aggregate exact HP count drops from 828 to 786,
controller from 1295 to 1264 and velocity from 1264 to 1234. The first
HP and velocity mismatches remain 917 and 918. No part of this chain
qualifies as a verified movie.

#### Teleport touchdown (clip 0)

X1 USA rev 1.1 $81:89FF uses $03 to distinguish beam setup, descent
and landing. $81:8A25 decrements $64 if nonzero, samples the previous
$5E bit 2 and either selects landing sequence $48 or integrates motion
through $82:820A. Later in the same update $81:9D67 reads the new $64.
Zero enables $84:91BE on the last step of the countdown. The strict X1
controller uses the sprite's existing contact latch to delay only the
pose transition until the next dispatch.

| Sample | $03 | $64 | Y | Stored VY (up positive) | Pose |
| ---: | ---: | ---: | ---: | ---: | --- |
| 234 | 0 | 14 | 256 | 0 | Beam setup |
| 235 | 2 | 14 | 256 | -8 | Beam |
| 248 | 2 | 1 | 360 | -8 | Beam |
| 249 | 2 | 0 | 367 | -8 | Beam |
| 250 | 4 | 0 | 367 | -8 | Touchdown |
| 258 | 0 | 0 | 367 | -8 | Stand |
| 259 | 0 | 0 | 367 | 0 | Start walking |

The old comparison omitted state $22. The controller check now recognizes
steps 0 and 2 as SPAWN and requires SPAWN_END for step 4. The unchanged
motion check independently catches the old Y=368 at 249. The strict X1
fixture also checks zero delay and a lower floor. Other profiles keep
their previous collision timing.

The first simultaneous motion, camera or HP mismatch moves from 249
to 494 in the chain and to 917 with reference pacing. In the latter
the controller and HP diverge on 917 and the first position, velocity
and camera differences are at 918. Weapon and enemy checks remain
separate. On 598 the Gun Volt at $0EA8 drops from 12 to 11 HP and
the pellet at $1268 enters routine 8. At af69abf7 XSharp still showed 12 HP on
that update, then 11 on 599.

After the first death, independent chain restarts also use the corrected
teleport timing. This moves already divergent segments. Compared with
2f853190, clip 1 has one fewer controller and velocity match, and clip 4
has 429 controller and 406 velocity matches (previously 478 and 451).
These figures compare different paths. The separate anchored simulations
remain distinct from the continuous replay.

### Gun Volt contact and decision clock (USA 1.1)

At $82:D9EF the body dispatches its state before checking the player and
scanning weapon slots ($84:9B43). The slots already contain this tick's
motion. In the X1 actor pass, the body now owns that check. On death,
$82:DA07 requests the explosion and $84:A384 consumes a new draw for
drop row 1. The unrelated enemy drop routine used the current seed.

$82:DA34 initializes HP 16 and a 60-update countdown. At expiry $84:AC35
forces the first attack, then tracks runs of attacks or waits, switching
after two repeats. Attack selection and port pattern each consume a draw,
including for sparks. The $AF:BBF1 attack sequence launches at +80 and
loops to launch the second missile at +123. The eight port pairs at
$86:CDF6 are indexed in reverse order. Sparks exit on the first end
marker (+91), two missiles at +134. The 35 updates of recovery are part
of the next idle countdown. Tests cover both branches and a mid-salvo save.

In the reference-paced opening, the body at $0EA8 is pending on 568.
All 64 initialized samples (569..632) agree on position, HP, phase,
idle clock, history, image number, image timer and active salvo fields.
The first pellet hits on 598, releases its slot on 599 and allows the
next launch on 600. At 629 the body chooses missiles, pattern 2, seed
33450. On 633 it disappears with seed 52889. Buster motion and RNG first
differ at 920. The first mapped enemy position mismatch is now at 831,
where both Crushers move one tick early. X first takes unexpected damage
on 917. The later Gun Volts do not match on this divergent path.

This is a partial controller check. The first Gun Volt dies before launch,
so this replay does not verify projectile flight, rendered pixels or audio.
The uninterrupted run still diverges on 494.

After divergence, paths and the number of actors observed change. Compared
with af69abf7, clip 0 with reference pacing has 1,310 controller, 1,187
velocity and 683 HP matches (previously 1,895, 1,877 and 786). Clip 0 in
the chain has 277 roster matches instead of 352. Clip 1 in the chain
has 173 controller and velocity matches and no HP matches (previously
290, 291 and 155). These are not gains in whole-movie parity.

### Crusher allocation and dispatch (USA 1.1)

The active X1 camera event at $82:969D initializes a carrier. Its call
to $84:A1D5 scans the 15 enemy slots, counts other occupied records of
the same type in units of two and rejects a count of four or more.
Pending bodies count. The $09 heads use a separate pool. The first
pair appears as pending on 829. Initialization on 830 allocates the
heads. Patrol setup at $82:9773 on 831 writes speed -192/256 and a
32-tick timer. Only $82:97A0 on 832 integrates that speed. The third
record appears on 851 and is rejected on 852, with no head allocation.

The head checks the moved weapon slots at $82:8608 before the body
dispatches its own state and calls $84:9B43. A lethal attached-head
hit schedules phase 6 on the body. $82:9928 explodes and rolls row 3,
then $82:9937 releases the slot one dispatch later. At 866 and 867
the two heads are hit in succession. The next two carriers inherit
fractions .75 and .5 from the released slots. At 896 the second head
used a recycled engine index below its parent's iteration cursor. The
old spawn queue discarded this birth without initializing it. The
queue now drains nested births in slot order, including earlier slots,
while leaving menu entries for their layout.

Opening with reference pacing, relative to 65ef2ea6:

* First mapped actor position mismatch moves from 831 to 1188. The new
  body check includes both fractional coordinates, both velocity words
  and HP, including removal routine 4. It first differs at 1186.
* The spurious player damage at 917 is gone. First controller and HP
  mismatch is 2095. Velocity first differs on 2096 and position on 2097.
  Camera first differs on 1396, RNG on 1187 and buster motion on 1572.
* The continuous run still differs on 494. Subsequent paths change,
  including deaths. It loses controller matches in clips 0 (1805 to
  1599), 2 (690 to 431) and 5 (453 to 241). These comparisons do not
  establish whole-scene equivalence.

### First Bee Blader, the highway and the camera (USA 1.1)

Player and enemy measurements for the first movie begin at the READY
handoff at 234 and run through 2415. [Opening checks](stage-opening.md)
cover the initial load and READY separately.
The reference-paced run uses the captured logic clock. No player position,
enemy state or camera correction is injected after the handoff. The
ordinary uninterrupted run advances on video sample 494 while the original
holds its logic counter. The separate [opt-in transfer run](highway-graphics.md#engine-replay)
now observes this hold. Neither run qualifies as whole-scene parity.

* $81:A34A–A38B chooses the semi-charged hitbox from $86:BE21..BE34
  during the weapon update. Later actor passes must reuse that age. The
  first carrier hit is at 1187. $82:D9EF tests the previous $0E submission
  flag in $84:9B43 before refreshing it via $82:80B4. Gun Volt is at 16 HP
  on 1570 and the repeated sample 1571, then at 14 on 1572.
* $82:85C4 writes $60 to the head's $2F airborne byte. $82:86DC falls
  without the four-pixel grounded probe padding. At 1194 the detached head
  is still falling at Y 349.25. It hits at 1196, enters routine 4 and
  releases the slot on 1197. The next owner inherits the speed words
  until its own drill or fall initializes them. During allocation we check
  pending head position and velocity separately from initialized HP.
* $82:993C requires both drill columns. The right scan starts from the
  original height. $82:98A9 shakes the carrier on odd $0B9C updates. The
  pulse from $82:87A9 lasts 30 updates, even if the head has retired.
  $82:89B9 updates the right column first. $82:8AE0 and $82:8B62 refresh
  the four immediate broken neighbors using $86:C0EA without recursion.
* $82:8E8C initializes a round without moving it. $82:8F01 checks X
  before floor resolution, including the contact at 2095. $82:BC51
  spends recoil before checking the updated weapon slots. The wreck's
  initialization at 2299 has no burst. $82:BD42 and $84:A4D0 draw sound,
  X and Y before integration on eligible updates. The deck breaks at
  2322 and lands at 2386. The two vertical pulses last 32 and 48 updates.
* For strict X1 follow at 256 pixels, $80:E0DE applies the eight-pixel
  edge clamp to integer player X after movement. It preserves the
  fraction and velocity. The released lock affects the camera for one
  final update. $80:E1B5 then widens the effective pair using integer
  displacement. Camera X at 2411–2415 is 2564, 2566, 2570, 2573, 2577.

The automated check covers 2,182 samples of player position, stored
velocity, mapped controller, HP, camera and RNG. It also checks 628
carrier samples, 640 head samples, 225 Gun Volt samples, 656 buster
samples and 380 Bee Blader samples. The latter include image, phase,
step, initialized timer and recoil. These are per-sample counts, not
numbers of distinct actors. Logical and invisible entities are logged,
but the comparison has no complete native counterpart for each. Boss
round lifetimes, all debris, audio output and frame pixels remain
outside this equality claim.

The fresh 11-run comparison retains the previous checked prefixes for
the other clips. Relative to dd3d3b0c the unpaced chain, already on a
different path, loses ten Gun Volt position/HP matches in clip 0, 18
controller and two velocity matches in clip 2, and 17 controller and
28 velocity matches in clip 4. Clip 1 starts during a camera release.
Importing just the effective pair clips the player at the right edge,
losing one sample within two pixels in both independent runs. The
camera release state needs to be restored at partial import.

### Restoring a view during the Bee Blader impact

The two following snapshots contain screen Y 259, including the
three-pixel $80:E184 offset. The remaining times are 18 and 4 ticks.
Recover the unshaken Y before validating the view and restore the clock
without consuming a tick. The second snapshot otherwise fails the
vertical test against 256 and loses its horizontal limits as well.
For the $80:E1B5 release, the effective horizontal pair at $1E56/58
applies on the first follow. $1E5E/60 and $1E68/6E provide the requested
bounds. An effective pair alone would keep the player in a narrow box.

In the paced independent runs, motion, camera, HP and player control
now agree through frame 235 of the second Bee Blader and 201 of the
falling road. The latter camera matches all 1,108 samples. The first
earlier discrepancies in the second Bee run are a semi-charged shot at
106, an enemy at 111 and RNG at 173. The changed route takes a hit at
240 and loses 161 HP matches, 61 velocity/control matches and 48 buster
presence matches over the full clip relative to the pinned route. The
falling road has 13 fewer logical observations. These counts are retained
for diagnosis. The checks cover the stated prefixes and camera only.

### Second Bee Blader and falling highway

The extra X1 jump pose depends on the animation clock **before** motion.
The shot at sample 106 of the second clip crosses a frame boundary.
$81:84BE submits the shot before $81:8516 advances the animation. The
$AF:A3BE and $AF:A46F sequences spend four updates on each of the
first two flags. A walking launch consumes its first update immediately.
The audit checks 738 jumping updates and 12 launches over the seven
Intro captures. The calibrated pose is limited to strict X1 physics.

Ball De Voux dispatches only setup at $82:D1E5 on its first update.
The weapon pass sees the last submitted body before deciding whether
to submit it again. This changes the kill on sample 173, the drop
decision and the random stream. $82:B9E0 leaves speed words intact on
reservation. $82:8E8C sets them without integrating and $82:8F01 moves
the round. Pending births therefore include the old slot speeds.

During the falling road approach a failed floor sweep could advance
one pixel beyond the last tested point. Both floor probes now stop
at the requested limit. The speculative probe still restores the
original box on failure. X1 $84:9242 and $84:979E reject the extra
downward reach and the tangent foot sample in a fall. The strict
profile keeps the integrated fraction and velocity at the tangent.
The adjacent inputs at samples 201–205 and 221–224 cover both sides
of contact in `X1FallingRoadSlopeTests.cs`.

#### Level data and presentation

Rebuild both the editable project and the binary with
`python tools/levels/regenerate_levels.py --game X1 --stage 0`.
Type $00 event $09 exports ten named `func_collapsing_road` placements.
The six section names describe their function. Export resolves the
foreground edits from $86:DA39 and $84:B8A2. Each of the 22 connections
sends the selected variant to an `env_map_patch` on collapse. The
runtime source must already have an identifier before the project
passes through the editor.

* $82:E727–EAC3 initializes the plate, samples supports and starts a
  30-update warning. The release checks nearby material again. A
  joined section can fall when its last support is removed.
* $84:9C0E and $86:DA55 compare integer centers and include the edges.
  $82:E79A applies gravity before motion. $84:AB81 transfers only the
  change in whole pixels to an unsupported rider. $84:AB56 checks
  lateral contact again against $86:DA5A.
* $82:EA5C draws one pattern from $86:DA5F before reserving pieces.
  $82:F618 handles stationary impacts. $82:F63E integrates debris on
  hidden updates too. The alternating draw turn controls retirement.
* The detached slab draws eight cached foreground cells. Chips use
  8×8 regions of the two opaque middle rows. This is a visual
  approximation of sheet $37. The seven impact frames reuse existing
  smoke components arranged according to sheet $17. Pixel equivalence
  of the falling art has not been established.

#### Saved state and audit boundaries

The item and terrain pool starts at $1628 and holds 16 records of 48
bytes. $00:DD61 preserves the two fractional bytes when overwriting
integer coordinates. The first empty record still contains 52/256 px
in Y. The next owner of this slot inherits it.

The loaded decks also have a hidden $22/04 impact in the $1928 small
effect bank. The importer resumes its existing cursor and countdown
without charging an extra tick. The two impacts retire on samples 31
and 17 respectively. $82:8398 preserves motion and position bytes on
retirement. On sample 347 of the third movie, the first road fragment
inherits $C0 and $88 from the previous owner of $1948. The auditor
checks the old owner through retirement separately from subsequent
emissions. This adapter currently restores initialized stationary
impacts only. It cannot restore an arbitrary collapse already underway.

The independent, reference-paced runs measure 703 and 1,108 input
samples. Additional checks cover 736 samples with road sections,
490 with road effects and 267 with buster shots on the falling road.
The active road check combines position, pending state, mode, timer
and speed per plate. Uninitialized records have no new mode or speed.
The small effect check includes native slot, visibility, image,
timer and cursor. These measurements do not certify the initial
snapshot, every object, graphical equivalence or unpaced timing.

#### Buster impact records

At $81:A2C4 the call to $84:A524 writes only integer coordinates and
stores the source shot address at +$1A in the $09/01 effect. $81:F001
ticks $AF:AE57 immediately. The three images are submitted for four,
two and one updates. The scene trace records the managed cursor after
render. Its last value stays at six. The TAScar audit distinguishes
these impacts by slot, source, position and animation, including all
37 samples containing impacts in the paced run.

#### Shared effect pool and Bee Blader presentation

The first displaced buster impact occurred while Crusher parts were
occupying slots in the original. The seven links, hidden burst and six
terrain fragments now share allocation with buster impacts and the
rotor. The first paced run matches all 249 chain, 46 burst and 451
fragment observations. Both runs agree on all 304 and 146 impact
observations including allocation, position, source and animation.
The previous count of 327 in the first clip was the union of occupied
samples from both sides, including false positives.

The body is allocated at 2030 / 327 and first initialized at Y=240
at 2031 / 328. $82:B964 waits until the player passes the ship's X
minus 128. The threshold update at 2044 / 342 still returns without
drawing. The first visible descent updates are 2045 / 343, followed
by hover at 2062 / 368. The Intro applies fixed-color subtraction
(7, 7, 3) to OBJ palette 4. Damage selects palette 0 on the body and
$82:BC66 calls $80:9AA6 to lower brightness by one for that update.
The rotor retains palette 4. The original draw window uses the prior
camera origin, including shake.

$82:B8FB reserves the rotor as a separate $1F effect in the small
pool. $82:F465 uses the address of its owner, copies pixel words
while retaining slot fractions, and advances four images from $AF:BE76.
$82:806E checks the previous position for the six-update $1C sound
timer. $82:F4B7 starts the launch when the ship is destroyed. Position
integration begins on the following update. All 307 / 298 rotor
observations and 40 / 46 detached motion observations agree in the
reference-paced runs.

The [presentation comparison](bee-presentation.json) projects the body
and rotor using XSharp's poses, palette, brightness and camera. The image
following update N is compared with presentation N+1. The first opaque
body pixels appear at 2046 / 344 and the rotor at 2055 / 353.

### Right edge and overlapping sprites

* X1 USA Rev 1 `$80:D715` calls `$80:D76A` per OBJ. After mirroring,
  `$80:D7A2` accepts unsigned `x + 16 < $010F` and `$80:D7C3` accepts
  `y + 15 < $00EF`. The top left must be in -16..254 and -15..223.
  An OBJ may cover the last column if it starts earlier. The XSharp
  renderer keeps its combined texture except where an individual part
  starts in that last column. Its textures are prepared at precache time.
* The reviewed Bee Blader recipe retains the original part offsets for
  images 0 and 14. For update 344 of the second movie the body anchor is
  (243,-5). At `$8E:C8E4` and `$8E:C8C8` the two parts at X+12 start at
  255. Withholding those parts accounts for 11 + 16 pixels in image 345.
  The part at `$8E:C8A0` starts at X+11 and remains visible. The audit
  checks the admitted positions and sizes against the shadow OAM at
  `$0700` (803 and 990 entries across the two entrances). The production
  test also moves the pose one pixel inside and checks the combined draw.
* The full charge at `$83:8C4E` is initially hidden. Its first muzzle
  image follows slot allocation. `$AF:E4FA` cycles through images
  2,2,3,4,4,3. The impact holds 5,5,6,6,5,5,5,5. The X1 impact of a
  normal shot uses a separate `$09` record with 0,0,0,0,1,1,2. Select
  these images before consuming the current duration, leaving the damage,
  movement and retirement clocks independent of drawing.
* The impact at (255,125) presents a second example of the edge rule.
  The two `$26` parts are absent from the OAM shadow on updates 370, 371
  and 374..377. Parts `$25` and `$27` are present. This accounts for
  96 pixels. The impact atlas has trimmed margins, so the renderer tests
  the untrimmed offsets before submitting each cropped texture.
* The replay records submission order and the actual buster texture
  rectangles. The `$1428` rounds use the same Intro palette as the hull.
  The rounds cover the body and lie behind X's shots. The tested full
  charge covers the later pellets, and their impact sparks cover the
  charge. The report keeps the unoccluded differences and the result of
  compositing all those shots over the same actor sample area.

After composition, all 129,596 first-entrance samples and 161,973 second-entrance
samples match the native RGB values. These counts include the 9,048 and
11,621 opaque rotor samples across the two windows (51 and 59 images).

This is a partial comparison of opaque actor pixels using the reference
logic clock. It does not check every pixel of a GPU framebuffer or certify
autonomous playback, including invisible entities, of either full movie.

To recheck, add `--screenshot-window 2028 2078` and
`--screenshot-window 325 383` respectively to the normal captures
for clips 0 and 1. Run the slot comparison first to produce the two
paced traces. With local art installed, run

```powershell
python tools/parity/audit_x1_bee_presentation.py CAPTURES/0 CAPTURES/1 REPLAYS --check docs/parity/x1-intro/bee-presentation.json
```

## Frame advance and visual references

Use the normal-speed private launcher for visual references. A Lua call to
`emu.frameadvance()` yields until the next emulated frame. With the main
window paused it waited at frame zero until the watchdog fired. With
unthrottled playback the core advanced through every sampled update but
BizHawk reused some video buffers. In the two moving entrance intervals
there were only 18 and 21 distinct PNGs for 51 and 59 presentations.
Only 17 of 51 and 20 of 59 matched the same index at normal speed.
With the clock set to 100%, all 51 and 59 images were distinct. The low
WRAM dumps and CSV traces were byte-identical between the two modes over
3,120 samples including both initial states.

BizHawk 2.11 `MainForm.SyncThrottle` sets the unthrottled signal when
Unthrottled or IsTurboing is active. `Throttle.Step` can then override the
skip count even when FrameSkip is zero. `MainForm.StepRunLoop_Core` can
suppress rendering, and a screenshot only reads the available buffer.
The comparison checks each CSV for consecutive, unique frame numbers
from zero through the last input. BSNESv115+ memory traces must contain
WRAM, VRAM, CGRAM and OAM in the recorded order with the reviewed domain
sizes and a SHA-256 digest for every sample. The separate low WRAM file
must contain exactly 8,192 bytes per sample.

Our optional `--frame-advance` test leaves fast-forward and turbo off,
disables the host clock wait and releases exactly one update at a time.
The script pauses before sampling, checks the emulator's frame counter,
and refuses a turbo frame. This mode is separate from `--logic-only`,
which allows unthrottled execution and produces no screenshots.

To reproduce the [second movie check](frame-advance.json), run the following
from the repository root. Use the original user movie and matching Rev 1 ROM.
The capture directories must be new or empty. Each execution runs muted on a
private desktop with its own config and copy of the movie.

```powershell
$common = @('tools/parity/capture_x1_ride_armor_movie.py',
    '--rom', $rom, '--movie', $movie, '--bizhawk', $emuhawk,
    '--audit-frames', '--timeout', '360')
python @common --output normal
python @common --output stepped --frame-advance
python tools/parity/compare_frame_advance.py normal stepped --check docs/parity/x1-intro/frame-advance.json
```

All 704 PNGs matched byte for byte at the corresponding indices, including
the initial sample and legitimate repeats (691 distinct images). Every WRAM,
VRAM, CGRAM and OAM hash matched at the same index. The trace and the 8 KiB
low WRAM snapshots also matched. The ordered image digest in the report is
SHA-256 over the concatenated binary SHA-256 digests in frame order.
Elapsed times include starting the emulator, loading the movie, collecting
hashes and writing all images. This single run cannot establish a general
speedup. The result applies to this movie and BSNESv115+ in BizHawk 2.11.
It does not certify internal CPU, DSP or PPU state outside the sampled data,
other cores, or XSharp gameplay.

### Cross-checks on other movies

The additional runs use the recorded BSNESv115+ core and the same ROM.
Times include process startup, capture, hashing and shutdown. They vary
with host load. Single stepping is reliable on these recordings but did
not consistently save time.

| Movie | Matching samples including initial state | Distinct PNGs | Normal seconds | Stepped seconds | Old images at wrong index |
| --- | ---: | ---: | ---: | ---: | ---: |
| [First Bee Blader](frame-advance-first-bee.json) | 2,416 | 2,144 | 190.113 | 288.613 | 16 of 27 |
| [Second Bee Blader](frame-advance.json) | 704 | 691 | 86.399 | 72.535 | 7 of 13 |
| [Falling floor](frame-advance-falling-floor.json) | 1,109 | 1,105 | 129.065 | 145.687 | 13 of 19 |
| [Jamminger](frame-advance-jamminger.json) | 350 | 343 | 36.011 | 75.928 | 3 of 7 |
| [TAScar](frame-advance-tascar.json) | 1,171 | 1,165 | 139.533 | 143.710 | 13 of 19 |
| [Cars before Vile](frame-advance-cars.json) | 490 | 489 | 64.667 | 67.194 | 4 of 9 |
| [Vile](frame-advance-vile.json) | 3,108 | 1,988 | 278.306 | 380.443 | 13 of 27 |

All 9,348 PNG pairs and the four memory domain hashes matched at their
corresponding indices, including frame zero of each movie. This counts
the shared boundaries of adjacent clips twice. In both modes, the final
image and all four domain hashes also matched the next initial sample
at every one of the six joins. The regression suite checks these joins
separately with `XSHARP_TEST_X1_INTRO_VIDEO`. It compares exported
domains and screens, without claiming equality of unobserved internal
CPU, audio or coprocessor state.

Loading the movies, hashing the memory and writing every PNG took a combined 924.094 s in
normal mode and 1,174.110 s in stepped mode. Some runs shared the host
with other tests. These are sums of per-process times, not a controlled
speed benchmark. Keep normal playback as the visual timing reference.

Use the same capture commands with the corresponding movie. To audit the
earlier sampled PNGs, supply their folder as well. For example, the falling
floor check uses the following command after capturing into fresh folders.

```powershell
python -B tools/parity/compare_frame_advance.py normal stepped --legacy "$env:XSHARP_TEST_X1_INTRO_CAPTURES/2" --check docs/parity/x1-intro/frame-advance-falling-floor.json
```

The optional legacy check records every matching alternative index for
each mismatch. Of 121 sparse images from unthrottled playback, 69 differed
from their nominal index. Of these, 23 matched only the preceding image
and 44 matched only the image two frames earlier. Two in Vile matched
more than one earlier frame. All seven low WRAM streams and CSVs still
match. Use the normal captures for image timing. The falling floor
repeats on 378, 647,
742 and 829 are genuine in both modes. The video clock advances while
the logic counter and VRAM, CGRAM and OAM stay unchanged.

### Earlier evidence

* [The seven-movie check](../../../tools/parity/test_x1_intro_video.py)
  verifies the normal and stepped runs against the ordered digests and
  checks the old captures separately. Supply the two directories described
  in [regression testing](../../development/regression-testing.md).
  This validates the capture path on BizHawk 2.11 with BSNESv115+.
  It does not certify a full emulator state or whole-scene XSharp parity.
* Repeated the Penguin camera run in [the camera notes](../../physics-camera-presentation.md)
  on Snes9x at 100% with frame skipping disabled. All 27 camera PNGs and
  `camera-presentation.csv` were byte-identical to the committed files, even
  though the original manifest did not request accurate video.
* [Pause transfers](../pause-menus/native-reserve-transfers.json) and
  [Cannon Driver](../../enemies/native/cannon-driver-validation.md) already
  document corrections to stale frames. The former rechecked ten captures,
  and the latter compared 40 presentations after removing frame skipping.
* The integrity check of the seven Penguin movies and Iceless covered
  11,291 samples including initial states. The recorded low WRAM and CSV
  digests matched. Recomputing the [eleven X2/X3 movie checks](../x23-movies/README.md)
  from the existing captures reproduced 13 tables and the manifest
  across 16,177 samples. These checks preserve logic and actor image IDs.
  They do not establish which video buffer BizHawk presented.
* Rechecked the two archived frame-300 illustrations. The [Iceless
  picture](../iceless/frame-advance.json) matches sample 300 and many
  neighboring samples. The [Penguin entry picture](../penguin-stage-begin/frame-advance.json)
  matches **299 only**. The archive and its original manifest retain
  their historical filenames. Use the new ordered image digests to check
  presentation and the existing CSV and WRAM indices for simulation.
* The 40 rechecked Cannon Driver images above cover the body. The
  [earlier ambient effect](../../enemies/native/captures/cannon-driver-ambient-pixels.json)
  has only 14 distinct PNG hashes across 40 images. Keep its shape and
  color evidence separate from display timing. The [Sea Canthller
  report](../../enemies/native/sea-canthller-source.json) does not record
  capture speed. Confirm its lighting transitions with the reference
  playback method before assigning them to specific displayed frames.
* Static evidence such as the Hadouken silhouette and weapon HUD icon
  crops should only be used for appearance. Capture again at normal
  speed before using them to establish exact display timing. CPU
  observations alone cannot certify which image was displayed.

#### Frame advance beyond the highway

The two additional BK2s start from the recorded BSNESv115+ states. Both
runs used the same movie, core and ROM, a private desktop and muted
audio. The [historical video regression](../../../tools/parity/test_x1_historical_video.py)
checks the captures using the [recorded procedure](../../development/regression-testing.md).

| Movie | Paired samples | Distinct PNGs | Normal seconds | Stepped seconds | Old image labeled 300 |
| --- | ---: | ---: | ---: | ---: | --- |
| Iceless | 419 | 161 | 61.923 | 46.951 | Matches 231–310 and 312 |
| Penguin Stage (begin) | 992 | 798 | 95.228 | 95.069 | Matches only 299 |

All 1,411 pairs match by image and by the four memory domains. Both
historical input traces and low WRAM captures agree byte for byte.
With the seven Intro movies this gives 10,759 matching samples,
including each initial state. The combined process times are 1,081.245
seconds at normal speed and 1,316.130 seconds with frame advance.
Other tasks ran concurrently. This comparison supports the use of
single stepping for inspection without establishing a speed advantage.

Across the nine recordings, 1,507 of 10,750 input steps left the displayed
image identical to the preceding image. At least one observed memory domain
changed on every one of these steps. VRAM, CGRAM or OAM changed on 88 of
them. The comparator counts adjacent repeats inside each recording and
excludes the frame index from the memory comparison. Dropping such rows
based on a repeated screenshot would lose state changes.

### Checking visual timing against the fixed-color controller

A matching pair of images only shows that the two capture modes agree.
The scene's color ramp provides a separate timing check. Use the seven
numbered captures and the normal and stepped subdirectories of an
independent Jamminger recording. Set `XSHARP_TEST_X1_JAMMINGER_VIDEO` to
their parent directory to run the same image checks in the Python suite.
The controller test uses the two other environment variables below.

```powershell
python -B tools/parity/audit_x1_highway_color.py --rom $env:XSHARP_TEST_ROM_X1_REV1 --captures $env:XSHARP_TEST_X1_INTRO_CAPTURES --jamminger-video $env:XSHARP_TEST_X1_JAMMINGER_VIDEO
```

The `$19` event at `$82:F03A` tests the stage number. In the Intro the
path through `$82:F0D9` reserves a single `$11` object. The same ID in
stage 1 selects a different routine. The dispatcher at `$80:D39B` calls
`$82:FD0A` for `$11`. It compares the foreground camera left edge with
16 anchors at `$86:E4BC`. Between adjacent anchors the intensity is the
distance to the nearer edge minus 64, divided by 12, floored and clamped
to 0 through 7. It is zero after the final anchor. The auditor checks
the entire 16-byte controller record at `$1D08`, including the scratch
words, and the three shadow bytes for COLDATA. The seven movies include
9,348 samples counting initial states, 9,092 active records and 184
intensity changes. The dialogue takes precedence on 1,932 samples.

In Jamminger the changes in WRAM at 55, 64, 72, 80, 88, 96 and 104 first
appear in images 56, 65, 73, 81, 89, 97 and 105. The test checks all
51 consecutive images from 55 to 105 against the scroll and registers
of the preceding sample. It tracks 512 foreground pixels and 256
background pixels in each. The foreground uses full RGB555 subtraction
of `(n, n, n >> 1)` with saturation. BG2 retains its colors under its
own scroll. Substituting only the current color registers fails at all
seven changes. A single filter over the entire output would shade BG2
incorrectly. The existing Bee Blader palette also has its own shading.

### Runtime lighting and controller checks

The level exporter reads the 16 anchors from the source table. All three
checkpoint events share one persistent `env_highway_light`. Its `Anchors`
property holds the sorted pixel coordinates. The engine scans after
camera movement and skips the inactive player slot before spawn. A zero
HP value there would otherwise put the controller in its death phase for
the entire stage. A mid-stage import restores the scratch words as well
as the intensity and phase.

The [opening audit](highway-lifetime.md) tracks the small-effect
marker for 25 samples. It then checks the light in its own event slot
for 164 samples through the READY handoff. The continuous replay
compares the slot address and all 16 bytes of this controller in all
8,922 gameplay samples from the teleport handoff to teardown. It checks
that the controller is absent in the 186 password samples. The same
replay checks the [Spiky controller and animation](spiky.md) in 115
samples in the opening movie and seven in the falling floor movie.
The gameplay and Spiky counts exclude the initial load and READY sequence.

XSharp prepares transient palettes at level precache. During the world
pass it subtracts from both foreground priorities and the
[reviewed OBJ banks](object-palettes.md) in the range 4 to 7. Background
and HUD draws retain their colors. The Bee Blader uses its original
source colors before subtraction so the legacy Intro palette does not
receive the effect twice. The render targets are rebuilt on device reset
and discarded on teardown. Their colors are derived from the controller
and source palette revision. They are not serialized as independent assets.

The production SDL tests exercise both Direct3D 11 and OpenGL. They
check all eight levels at submission, verify the player and BG2 use
their original palettes, and check the Bee Blader body against one
subtraction from its unshaded colors. The two entrance windows still
match the expected body and rotor draw order and projected poses.

The death path has synthetic tests and still needs an original capture.
The movie checks distinguish controller state, submitted palettes and
native frame images. Full scene pixel equivalence is still unverified.
