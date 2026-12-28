# Wheel Gator room follow-up

The [field reports](cloud-reviews/field-reports-2026-12-27.md) cover the door, oil, bite and fight in B32–B36. This review uses the original US stage 08 checkpoint 3 route. No controller in the game tests a route time or a movie name.

## Door and wave

The second door owns the player during the approach. Opening it registers the controller for event 45. In the measured route its placement enters the camera on pass 203. The wave moves from 204 onward while the boss remains dormant. An unrelated sprite freeze must keep its own participants. At 293 the original moves X onto the oil with the falling cell still selected and the floor flag asserted. The next update shows the standing cell. An extra landing script would change the observed timing.

The checkpoint trace reaches the boss on pass 349 with X at (3867,1469). The ring cursor is 92, the measured height is 65071 subpixels, the velocity is 18 and the sample is 253. A body pulse posted at 540 first reaches the room on 541. The shoulder gate decrements before it tests the new edge, so a second press exactly four updates later suppresses the wave step again. The player height correction still runs.

[The original comparison](native-gator-wave/README.md) records what was broken. Preserve its older managed rows. The new `X2GatorOilTests` and `test_x2_gator_oil.py` independently calculate matched digests for 1,018 updates across eight cases. Each visit includes the profile, height, velocity, projected support, wave flag and all 128 ring samples. These fixtures isolate a fixed sensor. The complete original pad route is in `test_x2_gator_wave.py` and `test_x2_gator_capture.py`.

## Placed door and graphics request

`X2WheelGatorDoorTests` loads the two packaged doors and events $45 and $3C.
The test supplies the panel animation boundaries. The horizontal crossing
begins after the last opening pass and covers 118 positions at 116 subpixels
per update. The camera enters the event column before X reaches the oil.
At room admission $03:B691 posts graphics list 1. The actor waits for the
transfer owner. A host with preloaded art counts the two registrations
and the eight and one upload groups in the scripts for $62 and $63.
On this route Gator rises at 361, falls at 393, lands at 415 and gives
control back at 539. Removing an owner during the load releases the
introduction lock without consuming the outstanding transfer.

## Continuous stage run

`X2GatorStageTests` starts X2/08 at checkpoint 3 and plays through
two entries under each allocation policy (ordinary and original
object slots). `PackagedStage` drives the engine's input and
logical frame passes. It uses the package, placement controllers,
collision data, animation clocks, in-memory textures and a silent
sound channel. It never assigns the door state, positions, boss actions,
camera or checkpoint during play. The test begins sampling after the
first visible teleport step. It holds right on visits 20–97.

The earlier fixture supplied the panel endpoints, which hid a difference
in the standard sheet. The original door at $1548 uses family $1B,
script zero at $2F:C87F and script one at $2F:C8B4. The two waits use
52 and 82 visits. Reversing the opening shortened the second wait,
and the contact visit had consumed an extra opening tick. At visits
107 and 108 the original selects image 4. The old atlas path repeated
image 0. The horizontal door uses the same waits and cell changes
with a nine-image offset.

The panel trace compares all 252 selectors from contact through the
last closing cell. On 349, $01:E133 closes the maps and $01:E187
admits the room before $03:B691. The first dive starts on 539.
An independent comparison records both coordinates and fractions of
X from 3 through 539, plus the tracking camera from 149. The separate
scenery comparison also covers the earlier visible camera pulses.

## Two checkpoint entries on one clock

The original and managed scenery probes start from seed $634B, set
once before READY. They compare 538 consecutive visits from the first
visible teleport step through the first dive. Each record contains seven
little-endian words. They hold the low byte of $09CC, the RNG word,
the two foreground coordinates including the horizontal pulse, the two
background coordinates and the active bit of the horizontal pulse.

| Visit | Source behavior |
| --- | --- |
| READY | The gameplay counter and ordinary RNG draw wait. Independent palette and tile effects keep their own schedules. |
| 0, 1, 2 | $03:EA61 seeds the background at 1792. The second dispatch steps it to 1793. X first moves at 1794. |
| 63 | $03:EA7B requests a pulse through $08:DF90. The camera starts consuming it immediately. |
| 97–348 | The door excludes the scenery actor. BG2 stays at 1888. The existing pulse still runs through $00:E104 on 113. |
| 349 | The actor resumes. BG2 reaches 1889. |
| 831 | The one-HP X takes the lethal hit. $09CC is 64, the RNG is 60410 and BG2 is 2371. |
| 832–861 | Both $00:998A and $00:CE8C advance the counter. No ordinary RNG draw occurs and the scroll waits. |
| 862–1022 | Both counter increments continue. The background advances again, reaching 2532. |
| Retry | READY keeps counter 190 and seed 60410. The next requests occur on 1 and 65. |

The [retry probe](../../tools/parity/test_x2_gator_retry.py) and the
package test also compare all 483 counter, RNG and BG2 samples from
540 through 1022. They then check 348 seven-word samples on the next
entry, including the first visible pulse. The comparison keeps the
foreground collision coordinate separate from the shaken event
coordinate. It does not compare rendered pixels.

## Defeat while standing on oil

The terminal-hit control replaces ordinary combat at the first vulnerable
visit. The original CPU case installs one initialized pellet and sets
boss HP to one. The managed case reserves a lethal weapon for the same
receiver scan. Both reach defeat at 540. The restricted dispatch omits
the arena from 542 through 601. The CPU probe supplies the reviewed
palette completion status. The managed test advances the screen clock.

At 1184 the room timer starts at 480. The body retires, while event $45
continues to scroll the oil and support X. Both tests check the fractions
and stored velocities and hash the integer X, integer Y and victory timer
as three little-endian words at each of 366 consecutive visits through
1549. The room owns the surface until unload. Aborted encounters still
release it immediately.

## Departure from the oil

The follow-up keeps that first digest and extends the comparison to all
388 updates from 1184 through 1571. Both the [CPU test](../../tools/parity/test_x2_gator_wave.py)
and the [placed-room test](../../XSharp.Tests/X2WheelGatorDoorTests.cs)
hash seven little-endian words per visit. They record integer X, X fraction,
integer Y, Y fraction, stored horizontal speed, stored upward speed and the
remaining timeout. The two fractions use units of 1/256 pixel.

| Visit relative to the room signal | First clear | Repeat with the weapon |
| --- | --- | --- |
| 0 | Set the timeout to 480 | Same |
| 1, 2 | Request action $1A, then check ground and face the center | Same |
| 3 | Select idle and set the wait to 296 | Wait 32 |
| 4 | Request command $24 without consuming a wait tick | No command |
| 36 | Waiting | Begin departure |
| 44 | Waiting | Set upward speed to 2726 without moving |
| 300 | Enter selector $76 | Already off screen |
| 309 | Request $1D and try to allocate the forehead glint | Already off screen |
| 358 | Enter selector $71 | Already off screen |
| 366 | Request $11 and set upward speed to 2726 without moving | Already off screen |

These offsets assume uninterrupted visits with floor contact at setup.
The stage decrements its own deadline during a fall. Ground setup,
command and expiration sample the variant independently. Variant five
skips the pose. Stages 9–11 ignore the stage weapon, and the rematch
room follows its separate exit. Zero player HP wins over the room signal
before the campaign records a clear.

The first rise step is at 1551. At 1570 the oil handler reads the low
byte of Y on the preceding page and corrects the position to 1213 + 136/256.
At 1571 the player leaves the expanded camera rectangle and the room
observes $FF with 93 ticks left. The host starts the fade on the next
player visit. The test stops short of comparing the fade and stage awards.

[The isolated CPU controls](../../tools/parity/test_x2_victory_departure.py)
and [managed regressions](../../XSharp.Tests/X2VictoryTimingTests.cs)
also check the image, clock, cue requests, viewport edges and slot
exhaustion. The capsule and victory handlers both use $08:BFD0. The cue
precedes the scan of forty small records. When full, the sound request
still occurs. On success only the integer position is replaced. The
comparison covers the request order in the original and the indexed
animation in XSharp. It does not measure the raw $16 DMA on the host,
the final display pixels or the audible mix.

## Visible surface

Graphics lists 30 and 32 load the BG3 character and map resources 80 and 81. The two outer columns on each side are below the foreground. Rows 22 through 26 are updated by Cx4 command 0C and the following transfer. Row 27 keeps the original solid tile. The section in front of the player therefore measures 224 by 48 pixels. The profile comes from the local build input at $2F:9FE0. The main screen uses the live first palette row. Entries 1 through 3 are $000B, $0429 and $042A in the observed room.

A zero sample starts the visible liquid at local Y 192. The unsigned collision threshold is 208. It compares against Y + 20 and corrects the origin to 192. The difference explains both the apparent lack of immersion and the earlier contact confusion. The raster test checks the entire indexed plane on a flat surface and on a signed ramp. It checks the draw rectangle and the actual palette passed to the renderer. A capture from a graphical host remains a separate check.

## Grab

The captured player runs action 16 with script 6D and image 33 for eight visits, then 34. The three measured surviving damage visits request sound command 0D. The fatal branch omits that command. `X2CapturePoseTests` and `test_x2_held_actions.py` check this distinction with audio output disabled.

## Graphics queue during a lure

The queue at $1F38 opens once per visit. Player image changes go through $08:C9B8 before projectile dispatch. The projectile slots run in pool order, then the room and the boss. A full projectile upload reserves the transfer for subsequent occupants. A repeated player image uses the existing cache entry.

The two checkpoint 3 branches differ by one input near the left wall. With left held on visit 1133 and released on 1134, the wall image changes from $19 to $27. The second presentation survives the action change to $08. The original writes 16, 32 and 34 to the cursor before $03:E35E. The lure at Y 1745 is then culled without snapping. Keeping the original image leaves the transfer free. The tests exercise both paths, a repeat of the same image and contention within the pool.

The managed observer uses the early player motion pass. Hosts without that phase can still arbitrate between shots. The room models ordinary player cell changes and complete shot uploads. Other producers and partial queue loads need an independent comparison.

## First submerged shot and checkpoint retry

`test_x2_gator_retry.py` uses the stage 08 checkpoint 3 prefix through
visit 539. Set only HP and spare lives to one at that boundary and give
no further input through death. The $1F/$0C shot reaches (3881,1461)
on 831. The projectile pool sets HP to zero before the room finishes
adjusting X from Y 1465.5 to 1466.5. Skipping the oil on that visit
leaves X one pixel high. On 832–861 the shot stays still while X holds
pose $33. The first hidden visit, 862, lets it advance to (3877,1463).

`X2WheelGatorDoorTests` checks the same 292 consecutive samples from
540–831, including both player fractions, body Y and player HP. The
placed door fixture also checks the shot, the hold and absence of a
victory request. It supplies the death animation duration and uses
muted cues. Its separate unload test removes the player and checks the
campaign remainder for one, two and five spares. The next selection is
the Buster. The previous code restored two after entity removal.

The original trace reaches $1F1C on 1022 with 49 visits left on the
fallback timer. It resumes at $00:99AA after the scheduler transition.
Zero spares there selects mode $0A. One spare selects mode 4 and
decrements to zero. Restarting that same instance preserves checkpoint
3, clears both actors, returns X to (3712,1280) with 16 HP and admits
the door and boss again on 97 and 349. The trace does not measure
display time through the scheduler transition.

## Restoring the combat branches

The portable test and Windows LevelSmoke use the same `WheelGatorSmoke`
routine. The portable run selects the X2 player profile, loads the authored
checkpoint and advances inputs without a renderer or audio device. It
exercises both allocation policies. Its frame counter starts at the
checkpoint landing, 16 visits after the CPU trace begins.

The routine saves during the dive, restores the same snapshot and
compares 60 updates of the surface, boss and projectiles. From the
ambush it verifies the grab, first bite at +80, alternating-direction
escape and capture immunity. Separate restored branches use selected
seeds, a repositioned player and controlled damage. They test a real
X2 Buster pellet entering the mouth, four counter shots, a wheel,
two damage rows, drilling into the wall, the lethal pose and the first
explosion. The room receives one victory signal 644 visits after the
hit. The original surface stays active until X leaves the screen 387
visits later. The routine checks sound request IDs without playing them.

## From the first dive to the second hit

`test_x2_gator_route.py` and `X2GatorCombatRouteTests` start with 16 HP
and the initial equipment at checkpoint 3. The packaged test sets the
checkpoint RNG seed once before READY. It uses both slot policies. No
actor position, HP, clock or input timing is corrected during either run.
Hold right on visits 20–97. Alternate right and left on 1226–1261, starting
with right. In the second run only, walk right on 1288–1290 and hold
the Buster on 1290–1432. The charged shot takes Gator from 32 to 30 HP
on 1445. The player loses two HP on 831 and two more on 1744 in both runs.

* On 24, $08:B9BA requests idle with the teleport speed still stored.
  The first idle pass clears it. On 291–293 the door fall moves by $05C0
  before $08:A78A limits stored descent to $0580. On 349, $01:E150
  restores the incoming horizontal speed. X waits in place with both
  registers through 539.
* The shot removes HP in the actor pass. $08:99FD prepares the recoil on
  the next visit. The first moving visit clears vertical speed at $08:9A69
  before $00:D928 applies gravity. At the wall, $00:D9B6 still subtracts
  138 subpixels on 843. $08:CF94 corrects only integer X. The result is
  3862 + 242/256. Both wall directions have separate contact tests.
* The bite holds X on 1135–1275. $03:C0A9/C0B2 and $03:BBC7 retain
  fractions (62, 192) through release. The fall onto the oil retains
  192/256 downward speed on 1280–1283 but does not apply it as motion.
  The next walk consumes the previous actor floor bit at $08:943A.
  Visits 1289 and 1290 each advance one pixel with action $02/02.

The approach digest covers both player speed words on 3–539. Each
combat digest covers 1,312 consecutive visits on 539–1850. The inputs
are transparent in both fixtures. The compared fields are the stage
counter, RNG, both positions in 1/256 pixels, both health values, body
image, capture flag, background X and both actors' stored speed words.
The tests separately check the requested player actions at contact.

## Starting Buster from READY to departure

[The input table](x2-gator-input.csv) drives the [original routines](../../tools/parity/test_x2_gator_playthrough.py)
and [packaged X2 campaign](../../XSharp.Tests/X2GatorPlaythroughTests.cs)
with the initial equipment and 16 HP. The seed is $634B before READY.
Each row holds one button between the inclusive endpoints, starting at
the first visit and again every `period` visits for `hold` visits at a
time. Overlapping rows combine buttons. Neither test adjusts position,
health, speed, RNG or in-game clocks after checkpoint setup.

| Visit | Observation |
| --- | --- |
| 831, 3002, 6686 | Each hit takes two HP. X finishes with ten. |
| 1135, 2546, 3636, 4890, 5983, 6998 | Six captures. Alternating direction edges let X escape each grip. |
| 4906 | Once the previous charged shot retires, $08:BC1F/BC23 starts a new charge in action $16. The pose retains its firing timer. |
| 4995, 4997 | Releasing the button consumes the charge at $08:BCA8 without a shot. Pressing again starts the next charge. |
| 5031, 5106, 5128 | The release from the bite leaves 34 charge ticks. Releasing fire at 108 ticks produces a full shot, taking Gator from ten HP to eight. |
| 5257–5259 | The drill starts on sheet $62. Both the player and the shot post transfers on 5258. The shot posts again on 5259. $03:BDF0 leaves the first image on screen. |
| 6348–6350 | The impact sends a repeated image from slot $10D8, then X changes image. $03:BD77 sees work on two visits. $03:BD7E starts the charge on the third. |
| 7235 | The last shot hits. $08:DCF5 locks control without erasing the idle Buster counter of 108. |
| 7236–7296 | $2A:BFF5 sets the first sixty-tick wait after the last scenery visit. While $2A:BFFC counts down, BG2 stays at 584. The gameplay clock and random draw continue. |
| 7297–7817 | The scheduler dispatches the palette task from slot $20 after gameplay. It publishes status $FF on 7817. |
| 7818–7879 | $2A:C05C starts the second sixty-tick wait. $2A:C065 counts down. The next check sees completion and $03:BFD1 publishes the room signal. |
| 7880–8266 | $00:99E8 dispatches the departure without the gameplay RNG call. The seed stays at 46610. BG2 continues and the timeout reaches 93 when the stage switches to $0A. |

The alternate control keeps the shot button and omits the jump over
the first drill. At 5276 and 5368, $08:D969 posts the body hit after
the player visit. The player loses three HP immediately. On the next
visit the charge count advances before $08:C664 accepts the hurt
action. The recovery at 5307 starts sixty protected visits. $08:95F7
clears the flag at 5367. The same continuous contact cannot hit on
that visit.

The two Buster levels use separate transfer lists. An animation entry
can repeat the same image or point to resident tiles. The source
checks in `test_x2_bank01_buster.py` compare the per-visit increments
of $1F38 across launch, impact and reflection. $01:8BA1 posts the
previous full-impact entry before the next animation step.

The combat digests cover 6,697 consecutive visits, 539 through 7235.
They compare the same fields as the short routes plus the raw Buster
counter and phase. The next 1,031 visits compare X's position, HP,
stored velocities, the stage clock, RNG and horizontal scenery scroll.
The source runner interprets game code against shared WRAM. It drains
presentation queues between visits. Its scheduler runs the requested
defeat task through its own waits. This is a controller-level check,
with no claim about PPU output or emulator frame pacing.

## Full armor from READY to departure

The second complete route changes the initial equipment to the four X2
parts ($1FD0 = $0F). It keeps the same 16 HP, checkpoint, weapon, seed
and starting waits. It adds [three button intervals](x2-gator-full-armor-input.csv)
to the [original route](x2-gator-input.csv). The first additional press
comes at 8130. The equipped route lasts longer, so X must finish
escaping the sixth grab and keep firing. Neither run injects damage, waves,
camera moves or actor timers after the start.

[The source test](../../tools/parity/test_x2_gator_playthrough.py)
executes the original X2 USA routines. [The packaged test](../../XSharp.Tests/X2GatorPlaythroughTests.cs)
uses the same controller inputs with original slots enabled and disabled.
The first 7,799 records (539–8337 inclusive) compare both positions,
velocities and health totals, Gator's displayed image and grip, X's Buster
counter and phase, the logic counter, PRNG and BG2 scroll. The last 1,031
records cover the defeat task and exit. X retains four HP. The numbers
below count gameplay visits in this fixture.

| Visit | Source observation and regression |
| --- | --- |
| 1270, 1275, 1276 | Separate branches hold fire from 1129 until the indicated release. $08:BCD8 consumes the first stock. +$8F remains one even on the release from the jaws. No shot spawns. |
| 1305–1332 | Another branch omits the escape inputs. The short recoil finishes inside the jaws. X enters fall at 1327, moves four times and returns to the grip pose. Neutral, left and right inputs leave different horizontal fractions. |
| 1744–1788 | The player loses one HP. $08:BC79 advances charge from 57 to 58 before $08:C664 takes the hurt action. The count reaches 88 on release, and the shot costs Gator two HP. |
| 6071–6100 | $08:9A70 integrates recoil before the integer pin at $03:C0A9. Flipping the sprite does not reverse that impulse. At release X retains fractions 72 and 255 and speeds +138 and +512 in screen coordinates, all in units of 1/256 pixel. The first free fall step initializes new speeds. |
| 6548–6552 | X posts two images. The Buster in $10D8 posts the next two transfers. The repeat shot rebinds the first firing cell. Only then can the wheel at $1318 load. $03:BCF1 waits for $1F55 through 6680 and the drill rises at 6681. |
| 6746–6768, 7359–7381 | Short recoil images 77, 78 and 79 change the transfer cursor before the drill. Only a change of image consumes the upload. In particular, 6750 and 6752 belong to X and 6751 belongs to Gator. |
| 7080–7082 | Reversing during walking startup turns X without replacing the signed entry speed. An independent control in both directions checks the four moving visits, the stationary transition and the first full walking step ($08:97BA), with and without armor. |
| 8337–9368 | Defeat preserves the inactive charge count of 80. The first hold leaves BG2 at 1686. Clearing the room at 8981 stops the PRNG at 25586. The stage advances to $0A at 9368. |

## Limits

The managed checkpoint test continues through the death effect, campaign
reload and second entry without resetting the host. It checks the spare
count, weapon selection, replacement boss, absence of live shots and
the second handoff on visit 539. Both Buster runs verify uninterrupted
victories. Windows LevelSmoke, audio output, final pixels
on each renderer, and whole-scene comparison including every other
actor remain unverified.
