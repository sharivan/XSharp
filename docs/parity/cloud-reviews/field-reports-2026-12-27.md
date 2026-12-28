# Trilogy follow-up and field reports, 27 December 2026

This register preserves the requested behavior, distinguishing details from the
reports and open checks. Keep the IDs when updating evidence or adding reports.
It is mirrored in HunterBaseStudio by `tools/parity/sync_studio_research.py`.
Keep screenshots, movies, ROMs, RAM and graphics captures private. The descriptions
below are enough to locate the cases without attaching any of those files.

**Open** means the requested check is outstanding. **Testing** means a reproduction,
implementation or review is in progress. **Partial** identifies a known gap.
**Covered** means an automated check covers the named rule. It does not certify a
game, a stage or even a full movie. Confirm visual changes in the Windows renderer
and play through the reported routes before closing the corresponding manual checks.

## Delivery and evidence requirements

- Start at [the checkpoint](../../development/goal-status-2026-12-27.md) and
  [Cloud guide](../../development/cloud-resume.md). Read [the movie handoff](../handoff-2026-12-27/movies.md)
  and [the research handoff](research-handoff.md). Preserve both working trees
  and the research branch. On clean copies, fetch and verify ancestry against
  `ba7f6e8dc8dee17c02ecc67988a13e85ddf23e09` (XSharp) and
  `f2c874ebe18c86601046697f67d11cd8b603a691` (HunterBaseStudio). If offline,
  check the checkout SHA and report a stale base before editing. Work from new
  branches off verified master. Check active parallel research every 30 minutes.
- Split independent investigations between available agents. Start from
  existing code, notes, source receipts, fixtures and packaged data. Consult
  the local original only for missing evidence. Reserve live BizHawk for
  remaining questions. Run the available guide checks with output muted
  throughout. Keep existing assets and tests intact.
- First reproduce a discrepancy in a failing test. Implement rules for
  equivalent states with controls. Keep movie names, recorded coordinates
  and frame numbers out of game logic. Test adjacent steps, negative cases,
  restoration and paths that already worked. Record Windows dependencies.
- Use validated local commits with the repository author and trailers,
  English in XSharp and Portuguese in HunterBaseStudio. Synchronize findings,
  report tests, hashes, risks and next steps. Push requires new permission.
- [Whole-scene certification](../verified-movies.json) requires every frame
  from the starting state, all state of X, camera and every actor, including
  invisible and logical entities. Keep mapped-field coverage separate.
  The handoff reports 39 movies, 38 captured starts, 75,425 of 83,026
  mapped frames and 18 complete six-field comparisons. Zero are certified.

## First divergences and follow-up queue

| ID | Reproduction and acceptance | Local evidence and remaining work |
| --- | --- | --- |
| P01 | X2 Moth Stage, begin with neons. Investigate 484 first. Compare 479, 483 and 490, including pause, armor transfers, camera and return to scheduler. | Partial. [Interrupt and armor model](../x2-moth-interrupt-boundary.md), `851bea2d`, extra-life ownership `29bb4eac` and second arm shot `f91287ab`. The 14 admitted player transitions match. `6ed9e361` covers new, retained and failed extra-life reservations. `94260cfd` ([weapon work](../x2-moth-interrupt-boundary.md#the-second-shot-between-the-two-player-calls)) covers the three parts, six delayed images, charge hold and transfers during flight. Verify the phase before the copy and the remaining actors without pacing from frame 484. |
| P02 | X3 Frost Shield. Find the first difference at 733–734 and check later task returns, including charge and item holds. | Partial. [Task timing](../x3-frost-shield-boundary.md), `53791ac0` and `b4e0886b`. The normal return, 300 ordinary shot records and charged counter agree under controlled interrupt conditions. `a9b1df53` tests the [sprite clock](../x3-frost-shield-boundary.md#from-the-sprite-lists-to-the-command) across all six lists, four fixed slots and three wait loops. Establish the earlier beam phase, setup and device waits in the live scene. |
| P03 | X1 Penguin end at 286. Include live enemies, snow, camera and adjacent returns. | Partial. [Snow and task boundary](../x1-penguin-end-boundary.md), `f1a79aca`. Validate the budget and remaining actor state on Windows. |
| P04 | Work through the remaining movies by game and subsystem. Preserve earlier agreements and identify missing data. | Partial. [Movie review](movie-followup.md) distinguishes first differences, missing observations, consecutive six-field matches and actor coverage for 38 starts. The reset run, remaining comparisons and fresh whole-scene replays are outstanding. |

## Shared systems and tooling

| ID | Reproduction and acceptance | Local evidence and remaining work |
| --- | --- | --- |
| G01 | Change stage in Sandbox with a depleted weapon selected. Refill every weapon and select the buster. Check same-stage respawn and unrelated modes. | Covered. `d41f16b2` changes ammo on a real Sandbox stage change. Tested same-stage loads, fractional ammo and deaths in all three modes. |
| G02 | Name level binaries and editable projects `NN_Stage_Name_(Boss_Name)` using the two-digit stage ID, replacing spaces in both names. Keep associated project assets resolvable. | Covered. `580e5f32`, `ROMExporter/README.md`, including the catalog entry without a boss and prior numeric paths. |
| G03 | Recheck every selected weapon palette for X. The reported example is Speed Burner, armored X in the Stag lava room. Include armor overlays, charge, selection and return to buster. | Covered. `7f1db522` [palette audit](../x2-weapon-player-colors.md). All 17 packaged weapons reach the armor layers and restore the Buster. The X2 standing cell had 33 missing pixels and 87 incorrect whites. Validate mixed equipment and more poses on screen. |
| G04 | Compare X's damage animation. Test whether holding toward an already touching wall interrupts recoil. Include the opposite direction, first contact, armor and recovery. | Covered. `9b32c588` verifies the held direction and the preceding side contact in all three games. A wall can interrupt recoil from the second visit while the invulnerability timer continues. See `docs/parity/player-recoil-contact.md`. |
| G05 | While mounted, collect permanent items and ordinary drops. The screenshot shows the Heart Tank at the left edge in X2 Snail with Rabbit. Verify all X2 and X3 Ride Armors and recheck the earlier X1 fix. | Covered. `9e4beb99` checks the rider and occupied hull for eight families, including the Rabbit edge case. Each X1/X2/X3 placed Heart Tank awards the upgrade through the complete pickup sequence. |
| G06 | Climb stacked crystal blocks with the fully charged buster, fire while wall-climbing and try to leave. X could stick. Repeat at boss doors. Test solid terrain, sprites and transitions between the two. | Covered. `709f4b63` keeps the pending launch inside the running wall kick. `97467fd8` transfers an interrupted air shot to the next wall request and preserves it in snapshots. The [shaft regression](../x2-wall-buster.md#stored-velocity-during-stationary-transitions) now matches position, both speeds, facing, stock, normalized action, weapon and pose on all 288 visits across twelve approaches. Six steering controls cover each of the second shot and its interruption. |
| G07 | Walk through a boss door. Keep advancing the walking frames as X moves, including the X2 Snail corridor in the report. Check other actor freezes separately. | Covered. `941bf854` holds the incoming cell during opening, then advances the walk clock as the door moves X. Five traversal cases cover all three profiles and the room-only transitions. |
| G08 | Check whether animated tiles freeze during READY in the originals. Compare XSharp with the source in each game. | Covered. `591f68b2` observed palette writes before X appears on all six original entries. READY now keeps palette cycles live. The Stag tile transfer waits for its actor visit. Exact banner duration remains unverified. |
| G09 | After X dies and respawns, select the X-Buster. | Covered. `d41f16b2` resets selection on death in Sandbox, campaign and demo and preserves remaining ammo. Windows LevelSmoke is pending. |

## X1

| ID | Reproduction and acceptance | Local evidence and remaining work |
| --- | --- | --- |
| A01 | Defeat a boss while airborne. X lands in the rising pose and keeps it through the music and victory pose. Observed at Armadillo, reported for all bosses. | Covered. `e148ec4e` restores the saved action before the X1 explosion. `X1AirborneExitTests` follows landing through victory and departure. Check the specific Armadillo room visually. |
| A02 | Correct Rolling Shield graphics for **both** the normal projectile and the charged shield. | Covered. `845a39b1`. Check both presentations on screen. |
| A03 | Fire regular Chameleon Sting shots while the charged effect provides invulnerability. Preserve ammo, quota and cloak lifetime. | Covered. `d9c4d4b5` tests a second charged release, cloak retirement and split rays. |
| A04 | Thunder Slimer should have an enclosing bubble and correctly colored lightning. Launched bubbles should hold X in place while allowing shots and attempted movements. | Covered. Capture actions, BG2 shell and bolt palettes in `b9734bfc`. Check the combined scene on screen. |
| A05 | Sky Claw should carry X without locking a single animation or blocking shooting and other actions. | Covered. `b9734bfc`. Check escape and release. |
| A06 | In Chameleon Sandbox only the **first** Axe Max remained inactive. Compare later working instances. | Covered. `39f2e337`. Check placement, stack readiness and first throw. |
| A07 | In the cave, Crag Man hangs suspended or fails to descend when X approaches. | Covered. `39f2e337`. Check activation and landing on the cave terrain. |
| A08 | In that cave, tiles should fall periodically. Suppress them after obtaining the stage's body armor until X dies. Check reacquisition, death, re-entry and pre-owned armor. | Covered. `475c3b39` exercises the cave generator, falling fragments, RT-55J exit and the per-life flag across re-entry and death. |
| A09 | Invisible Sting Chameleon should retain a glass-like silhouette. Check entry, cloak, background through the mask, reveal and damage. | Covered. `39cb61fe` verifies the glass mask against both BG2 atlases, 32 shift phases, three exits and damage eligibility. Check the final pixels on Windows. |
| A10 | Compare Boomerang Cutter on a kill with the same projectile hitting a surviving enemy. Include equality, zero damage, reflection, charged mode and ammo return. | Covered. `d9c4d4b5`. Both blades pierce on a lethal hit including equality. A normal blade loses its catch refund. Surviving and reflecting targets stop the shot. |
| A11 | Octopus underwater. The report specifically identifies the flat blue background and missing scenery behind the shell-pattern slope. | Covered. `d4dd2028` and [the ship handoff](../../levels/launch-octopus-columns.md) verify the mapped flat water, foreground and actual color selectors. Two 17-visit page transfers precede the hull. 34 C# and four CPU controls. Live uninterrupted approach and scanline composition remain unverified. |
| A12 | Restore the Octopus minibosses, including Anglerge and Utuboros, the ship that drops bombs, whirlpools and their related stage events. | Covered. `fd03cc9a` and `bf433fae` exercise the ship, Anglerge, whirlpool, camera gates and both Utuboros placements. Inspect full underwater composition on Windows. |
| A13 | Kuwanger and Sigma I. Correct the sensor beam graphics and ensure crossing a beam triggers shots aimed at X. | Covered. `56989611`. Recheck both stages visually. |
| A14 | Eagle. The opening moving platforms use the mid-stage art. Distinguish the two sets. | Covered. `23258f6c` separates the ten opening paths from the twelve mid-stage paths and checks their art. |
| A15 | Eagle. Break the glass around the Sub Tank from the left and right to access it. | Covered. `23258f6c` tests opening the glass from either side and restores passage. |
| A16 | Eagle. All three final platforms should spawn, fall when stepped on and respawn. | Covered. `23258f6c` tests all three late platforms, support, falling and return. |
| A17 | Eagle. Start the Storm Eagle encounter both through the boss door and by the lower alternate route. | Covered. `23258f6c` handles the door and lower boarding approaches with the lift and checkpoint 2, including legacy packages. |

## X2

| ID | Reproduction and acceptance | Local evidence and remaining work |
| --- | --- | --- |
| B01 | Sea Canthller. Destroyed parts remaining on the body should reflect shots. Check intact parts and detached pieces separately. | Covered. `8bdb72cd` makes the exposed hull reflect all 38 attacks. The broken parts themselves no longer intercept the shots. The tests distinguish attached, broken and detached pieces. |
| B02 | Sea Canthller. The searchlight detects X too far away. The screen boundary is a proposed limit. Recheck the light effect and laser art. | Covered. `8bdb72cd` checks 20 initial and continuing searches. Acquisition requires the center in camera coordinates 1..256 and 1..224. Tracking can persist outside. The render path uses the row masks. Backend pixels still need a capture. |
| B03 | Crab. The shutters on the flooded passage should open when X gets close. | Covered. `9603049e` checks both sensors, terrain open and close, and traversing both physical gates. |
| B04 | Crab. Inside the passage, trying to move forward makes the camera push X back. | Covered. `9603049e` exercises two approaches and the handoff from the elevated lock through the exit without backward motion. |
| B05 | Stag. Black gaps behind the opening clouds and peaks, missing background in the middle, malformed lava surface and solid strip under the industrial pipes. | Covered. `14f27af5` and `3a46e30b` correct backdrop and sky scroll. `9d55cf6d` and `2f56831d` cover lava transfers and the volcanic rise. Check scene crossings in the graphical client. |
| B06 | Stag. Stand on Beetron, show its thrusters, break the designated walls on impact, self-destruct after a long charge in the middle section. The breakable walls should be safe to touch. | Covered. `499e4865` covers the top, wall material and long charge. `0fa9242b` checks thruster frame selection, orientation and reset. |
| B07 | Stag. Trigger rising lava on arrival at the narrow chamber with the metal platform. | Covered. `2f56831d` checks the chamber trigger, 309 rise steps, 468-visit vent cycle, spray and shots. |
| B08 | Stag. Bar Waying renders incorrectly once extended to the floor. X should be able to damage it along the whole extension. | Covered. `188f9e97` checks the extended tip at four ceilings, the connected shaft and buster hits along the body. |
| B09 | Stag. Restore the missing stone pillars in the middle and make them sink into the lava after X lands on top. | Covered. `9d55cf6d` activates the eight sinking platforms and the timed lava tiles in both slot policies. |
| B10 | Centipede. Restore the opening background around the green sphere. | Covered. `14f27af5` and `7d597af5` [restore BG2 at Y 268](../x2-centipede-opening.md) and preserve the offset on READY, resume, and the legacy path. Checked the green sphere and all four Centipede checkpoints, plus Agile 11/2. Live capture comparison is pending. |
| B11 | Centipede. First spotlight corridor just beyond the green sphere. X should draw in front. Spotlights already detect X but look wrong. Detection should make portions of the floor give way. | Covered. `3a46e30b` restores X's priority. `73574862` exercises light windows, red alert and the four drops after the alarm delay. |
| B12 | Centipede. Reassess the large square blocks with a red center that X can stand on. | Covered. `1bc9e87d` and `f351da69` check Installer travel, landing, support, map handoff and duplicate sprite contact. See the [block review](../x2-centipede-blocks.md). |
| B13 | Centipede. Wall-kicking up the shaft alongside the small ceiling block that turns into an enemy is unusually hard. | Covered. `f351da69` checks the actual shaft at marker 28 with the height boundary and subpixel phases. The wall test excludes sprites ignored by the collider. See the [shaft comparison](../x2-centipede-blocks.md). |
| B14 | Centipede. Chop Register fights normally but the sword draws repeated segments. Lock the camera to the room while the miniboss is active. | Covered. `aefea844` tests the sword geometry and the camera through defeat. Confirm appearance in the Windows renderer. |
| B15 | Centipede. The second miniboss, Raider Killer, does not appear in its room. | Covered. `6ff4f087` connects the scanner to Raider Killer, room admission, combat waves and camera release. Fine intro debris and visual comparisons are outstanding. |
| B16 | Snail. The large green crystal on the sloped passage should drop, as should similar blocks elsewhere in the stage. | Covered. `01a4b6f8` tests the four routes, world edits and slope contacts in stage 06. |
| B17 | During a charged airborne Speed Burner, X currently shows the dash-ending frame for the entire trip. Use the active dash or air-dash frame during motion. | Covered. `7660ff12` replaces a retained startup pose through the final active dash step. Tests include both directions and early dash cancellation. |
| B18 | Snail. The wall-mounted purple enemies by the crystal stacks shoot small pale projectiles with missing trails. | Covered. `62a1249c` tests Refleczer trail motion and the eight-entry pool. |
| B19 | Snail. Magna Quartz is inactive. The screenshot shows the large crystal in the arena without an active encounter. | Covered. `01a4b6f8` connects the gate, core, satellites and four-way reflections. Check a complete live playthrough. |
| B20 | Ostrich. The wheeled enemy beside the sloping metal supports in the outdoor section is drawn with the wrong colors. | Covered. `db5ec037` selects Crash Roader's body and debris bank 16E instead of 13C. |
| B21 | Ostrich. A vertical pillar should be present there and tip diagonally after taking enough damage. | Covered. `c950a231` covers placement, damage and the switch to a diagonal supporting surface. |
| B22 | Charged Spin Wheel shots should continue traveling after destroying a target, including breakable blocks and enemies. | Covered. `7660ff12` tests successive lethal hits including breakable blocks, then a surviving target. Also covers the shield and zero damage. |
| B23 | Ostrich. The Ride Chaser is missing at the ramp into the indoor section. | Covered. `2322ecf3` exercises both locations, the shared vehicle slot, mounted movement and attacks, release, collision, fragments and trail. See [Ride Chaser](../../levels/x2-ride-chaser.md) for controls and remaining in-game checks. |
| B24 | Ostrich. Enemy Ride Chasers on the desert slopes render an empty machine while the pilot should be riding it. | Covered. `688e201e` links the Road Rider to its vehicle and tests pilot, attack and separation. `08348374` checks integration with the full assembly. |
| B25 | Ostrich. The green-roofed structure in the desert should reflect the buster and other weapons. Destroy it with a Ride Chaser collision while X pilots it or with Shoryuken. | Covered. `40e4fe46` and `2322ecf3` exercise the intact machine, ordinary and charged shots, Shoryuken and impact with the player vehicle on the level terrain. |
| B26 | Ostrich. The same structure should emit sand across the whole screen. | Covered. `40e4fe46` checks the full-screen sand plane, camera movement, palette and source lifetime. |
| B27 | Charged Speed Burner. X takes contact damage when passing through a surviving enemy. The example shows a scorpion-like enemy near the door in Ostrich. | Covered. `7660ff12` protects X from enemy body contact throughout the dry move, independently of flame hits. Water cancels that protection for the remainder. Stage hazards are separate. |
| B28 | Ostrich. The rocket in the vertical shaft is invisible even though X can ride it. Landing on it leaves the airborne pose. | Covered. `5c12914b` restores high-priority BG2 over low BG1 on the rocket. All 10,060 opaque rocket pixels were behind the foreground. Tests include landing, ascent, release and handoff. |
| B29 | Ostrich. If X dies during the boss fight, respawn in the Ostrich arena. | Covered. `3c8f9037` exports the fourth checkpoint and handles the earlier package. The arena intro selects the retry point and restores the arena background mode. |
| B30 | Gator. The destructible object by the Ride Armor opens the lower path. The follow-up screenshot on 28 December shows the intact object on the left is invisible even though the Rabbit can break it. | Covered. `4050e63c` binds event 42 to a four-column barrier. Rabbit attacks and Shoryuken open the lower path. Ordinary shots reflect. `5d219a38` checks [the intact draw and demolition](../../enemies/native/review/X2-WheelGatorBarrier.md) with and without the optional X2 art package. With both slot policies, `X2GatorWalkwayTests` admits the barrier through the packaged camera and checks the actors layer, draw at (480,1664) and all 4,096 pixels before compositing. Recheck the reported Windows build. |
| B31 | Gator. The small blue winged enemy by the vertical shaft has the wrong death sequence. | Covered. `263e2e04` checks direct and generated Tubamail, its damaged motion, smoke and impact. Forced falls, uncommon terrain and the shared explosion pixels remain separate checks. |
| B32 | Gator. The boss room liquid appears bright magenta at the bottom of the arena. | Covered. `c982212f` compares the [indexed oil layer](../x2-gator-room.md) for a flat surface and a signed ramp. Graphics 80 and 81 use the first foreground row and preserve the bottom tiles. |
| B33 | Gator. X should enter the landing animation on reaching the floor or liquid after crossing the boss door. | Covered. `c982212f` and `4ff08dc9` keep X supported during closing. The original shows the falling cell on contact, then switches to standing. Checkpoint 3 reaches Y 1469 at admission. |
| B34 | Gator. The liquid barely reaches X's feet. The surface should leave X partly submerged. | Covered. `c982212f` checks the 112 visible strips. The top of the oil is 16 pixels above the collision threshold. `4ff08dc9` checks 1,018 updates including the support projection. |
| B35 | Gator. The bite from below uses the wrong sound during repeated damage. | Covered. `73f7f2c9` checks command 0D on each surviving bite tick and the lethal path. Actual playback is muted. |
| B36 | Gator. Reassess the full fight, including the symptoms above. | Covered. [Room review](../x2-gator-room.md) covers both doors, load, wave, shoulder timing and grab. `58e3ebba` covers the lure and `0b728740` shares transfers. `af089e56` fixes projectile contact and slot reuse. `31e8336d` and `8059679a` follow the victory through departure. `d6be5d2e` checks the lethal shot and spare count. `1a598335` plays through the death, campaign reload and second entry, then tests restored combat branches separately. The clock comparison covers the foreground pulse, background and retry. The [two routes](../x2-gator-room.md#from-the-first-dive-to-the-second-hit) cover recoil at 843, the grab at 1135 and combat through 1850 with and without a charged shot under both slot policies. `7086db56` on the [starting Buster route](../x2-gator-room.md#starting-buster-from-ready-to-departure) covers six captures, two drills, charge, defeat and departure with controller input alone. `72472c69` checks [full armor](../x2-gator-room.md#full-armor-from-ready-to-departure) from READY to departure, including the sixth escape, against 8,830 combat and exit records. Both runs cover both slot policies. Windows presentation and audible output still need confirmation. |
| B37 | Slidame (04) in the Intro and Counter Hunter Stage I, the wall-closing enemy with white central head and telescoping arms above a shaft. Both the wall motion and actor graphics are wrong. | Covered. `053d54c2` checks both wall banks, actor poses, pressure, reversal and closure geometry in both stages. |
| B38 | Intro Stage and Counter Hunter Stage I (Violen, both wall screenshots). X gets trapped in the gap when the B37 enemy finishes closing the walls and cannot even jump. | Covered. `7089b44e` fixes the final wall and ceiling probes. `eab38fbe` covers landing and idle jump edges in [closed fields](../x2-slidame-closed-fields.md). The continuous neutral approaches end in a crush at events 56, 55 and 40. Check alternate entry routes and visual seams on Windows. |
| B39 | Violen. X shows the wrong animation while the Mecha Arm (05) claw on a chain holds him. Use the corrected claw image, not the preceding wall image. | Covered. `73f7f2c9` checks the dedicated claw capture script, held pose and release into fall against the corrected report. |
| B40 | Counter Hunter Stage I. Violen boss fight missing in the room with the mountain window. | Covered. `36ccf38c` [Stage 09](../x2-violen.md) links $5A to both doors, the arena, chain, shots, defeat and victory. 17 CPU tests and 149 shared C# tests, including release after interrupted entry for all three bosses. Live traversal remains open. |
| B41 | Check whether Serges is also missing from Counter Hunter Stage II. | Covered. `41e3f180` [Serges Tank](../x2-serges-tank.md) stage 10 event 69. Four cannons, hull and pilot, supports, damage, phases, volleys and exit. Confirm DMA and live composite. |
| B42 | Check whether Agile is missing from Counter Hunter Stage III. | Covered. `299562f0` [Agile Flyer](../x2-agile-flyer.md) stage 11 event 104. BG2, arms, floor and camera changes, satellite, volleys, damage, dialogue and exit. Confirm Cx4 and fall timing on the renderer. |
| B43 | Gator. Tiranos (3F), the red tracked shooter firing three rounds on the blue incline above the vertical shaft, floats above slopes. | Covered. `fba2421c` checks [17 patrols](../native-code/x2/tiranos-patrol.csv), both inclines, ramp bases, ledges, the ladder and the firing stop. The right actor lands on visit 8 and reverses at the ledge. |
| B44 | Gator. Tiranos on the left side of the blue bridge, near two enemy Ride Armors, falls through the sloping floor on spawn. | Covered. `fba2421c` checks [event 8 at (496,1880)](../../enemies/native/review/X2-Tiranos.md#wheel-gator-walkway). Fresh and recycled camera slots land on visit 14. The first shot copies Y before the track height changes. `X2GatorWalkwayTests` admits both shooters from the map and follows them through visit 40 with and without original slots. |
