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
| P01 | X2 Moth Stage, begin with neons. Investigate 484 first. Compare 479, 483 and 490, including pause, armor transfers, camera and return to scheduler. | Partial. [Interrupt and armor model](../x2-moth-interrupt-boundary.md), `851bea2d`, and extra-life ownership `29bb4eac`. Recheck entry phase and live actors against the original replay. |
| P02 | X3 Frost Shield. Find the first difference at 733–734 and check later task returns, including charge and item holds. | Partial. [Task timing](../x3-frost-shield-boundary.md), `53791ac0`. Later blanks and full movie require the private run. |
| P03 | X1 Penguin end at 286. Include live enemies, snow, camera and adjacent returns. | Partial. [Snow and task boundary](../x1-penguin-end-boundary.md), `f1a79aca`. Validate the budget and remaining actor state on Windows. |
| P04 | Work through the remaining movies by game and subsystem. Preserve earlier agreements and identify missing data. | Open. Use [metrics](../handoff-2026-12-27/metrics.csv) and [actors](../handoff-2026-12-27/actors.csv). |

## Shared systems and tooling

| ID | Reproduction and acceptance | Local evidence and remaining work |
| --- | --- | --- |
| G01 | Change stage in Sandbox with a depleted weapon selected. Refill every weapon and select the buster. Check same-stage respawn and unrelated modes. | Covered. `d41f16b2` changes ammo on a real Sandbox stage change. Tested same-stage loads, fractional ammo and deaths in all three modes. |
| G02 | Name level binaries and editable projects `NN_Stage_Name_(Boss_Name)` using the two-digit stage ID, replacing spaces in both names. Keep associated project assets resolvable. | Covered. `580e5f32`, `ROMExporter/README.md`, including the catalog entry without a boss and prior numeric paths. |
| G03 | Recheck every selected weapon palette for X. The reported example is Speed Burner, armored X in the Stag lava room. Include armor overlays, charge, selection and return to buster. | Open. Check all three games against available palette data. |
| G04 | Compare X's damage animation. Test whether holding toward an already touching wall interrupts recoil. Include the opposite direction, first contact, armor and recovery. | Testing. `PlayerRecoilContactTests` and original action transitions. |
| G05 | While mounted, collect permanent items and ordinary drops. The screenshot shows the Heart Tank at the left edge in X2 Snail with Rabbit. Verify all X2 and X3 Ride Armors and recheck the earlier X1 fix. | Testing. `MountedItemTests` checks the controlled hull and rider mask. Verify the inventory award and single grant with stage items. |
| G06 | Climb stacked crystal blocks with the fully charged buster, fire while wall-climbing and try to leave. X could stick. Repeat at boss doors. Test solid terrain, sprites and transitions between the two. | Open. A tile becoming a sprite is a hypothesis. Check both releases and retained wall state. |
| G07 | Walk through a boss door. Keep advancing the walking frames as X moves, including the X2 Snail corridor in the report. Check other actor freezes separately. | Open. Compare entrance, scrolling, exit and control return. |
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
| A11 | Octopus underwater. The report specifically identifies the flat blue background and missing scenery behind the shell-pattern slope. | Partial. `d4dd2028` [two-shell crossing](../../levels/launch-octopus-columns.md) verifies the mapped flat water and slopes at this view. Check live foreground, ship events and BG transfers. |
| A12 | Restore the Octopus minibosses, including Anglerge and Utuboros, the ship that drops bombs, whirlpools and their related stage events. | Covered. `fd03cc9a` and `bf433fae` exercise the ship, Anglerge, whirlpool, camera gates and both Utuboros placements. Inspect full underwater composition on Windows. |
| A13 | Kuwanger and Sigma I. Correct the sensor beam graphics and ensure crossing a beam triggers shots aimed at X. | Covered. `56989611`. Recheck both stages visually. |
| A14 | Eagle. The opening moving platforms use the mid-stage art. Distinguish the two sets. | Covered. `23258f6c` separates the ten opening paths from the twelve mid-stage paths and checks their art. |
| A15 | Eagle. Break the glass around the Sub Tank from the left and right to access it. | Covered. `23258f6c` tests opening the glass from either side and restores passage. |
| A16 | Eagle. All three final platforms should spawn, fall when stepped on and respawn. | Covered. `23258f6c` tests all three late platforms, support, falling and return. |
| A17 | Eagle. Start the Storm Eagle encounter both through the boss door and by the lower alternate route. | Covered. `23258f6c` handles the door and lower boarding approaches with the lift and checkpoint 2, including legacy packages. |

## X2

| ID | Reproduction and acceptance | Local evidence and remaining work |
| --- | --- | --- |
| B01 | Sea Canthller. Destroyed parts remaining on the body should reflect shots. Check intact parts and detached pieces separately. | Open. Test live hit dispatch. |
| B02 | Sea Canthller. The searchlight detects X too far away. The screen boundary is a proposed limit. Recheck the light effect and laser art. | Open. Distinguish initial acquisition from continued tracking and damage. |
| B03 | Crab. The shutters on the flooded passage should open when X gets close. | Covered. `9603049e` checks both sensors, terrain open and close, and traversing both physical gates. |
| B04 | Crab. Inside the passage, trying to move forward makes the camera push X back. | Covered. `9603049e` exercises two approaches and the handoff from the elevated lock through the exit without backward motion. |
| B05 | Stag. Black gaps behind the opening clouds and peaks, missing background in the middle, malformed lava surface and solid strip under the industrial pipes. | Covered. `14f27af5` and `3a46e30b` correct backdrop and sky scroll. `9d55cf6d` and `2f56831d` cover lava transfers and the volcanic rise. Check scene crossings in the graphical client. |
| B06 | Stag. Stand on Beetron, show its thrusters, break the designated walls on impact, self-destruct after a long charge in the middle section. The breakable walls should be safe to touch. | Partial. `499e4865` covers the top, wall material and long charge. Thruster graphics still need verification. |
| B07 | Stag. Trigger rising lava on arrival at the narrow chamber with the metal platform. | Covered. `2f56831d` checks the chamber trigger, 309 rise steps, 468-visit vent cycle, spray and shots. |
| B08 | Stag. Bar Waying renders incorrectly once extended to the floor. X should be able to damage it along the whole extension. | Open. Check the tip, body and anchor during extension, connection and retraction. |
| B09 | Stag. Restore the missing stone pillars in the middle and make them sink into the lava after X lands on top. | Covered. `9d55cf6d` activates the eight sinking platforms and the timed lava tiles in both slot policies. |
| B10 | Centipede. Restore the opening background around the green sphere. | Partial. Initial backdrop in `14f27af5`. Check the remaining layers. |
| B11 | Centipede. First spotlight corridor just beyond the green sphere. X should draw in front. Spotlights already detect X but look wrong. Detection should make portions of the floor give way. | Covered. `3a46e30b` restores X's priority. `73574862` exercises light windows, red alert and the four drops after the alarm delay. |
| B12 | Centipede. Reassess the large square blocks with a red center that X can stand on. | Partial. `1bc9e87d` checks Installer travel, landing, support and map handoff. Check the screenshot route visually. |
| B13 | Centipede. Wall-kicking up the shaft alongside the small ceiling block that turns into an enemy is unusually hard. | Open. Test the block and wall probes before changing shared physics. |
| B14 | Centipede. Chop Register fights normally but the sword draws repeated segments. Lock the camera to the room while the miniboss is active. | Covered. `aefea844` tests the sword geometry and the camera through defeat. Confirm appearance in the Windows renderer. |
| B15 | Centipede. The second miniboss, Raider Killer, does not appear in its room. | Covered. `6ff4f087` connects the scanner to Raider Killer, room admission, combat waves and camera release. Fine intro debris and visual comparisons are outstanding. |
| B16 | Snail. The large green crystal on the sloped passage should drop, as should similar blocks elsewhere in the stage. | Covered. `01a4b6f8` tests the four routes, world edits and slope contacts in stage 06. |
| B17 | During a charged airborne Speed Burner, X currently shows the dash-ending frame for the entire trip. Use the active dash or air-dash frame during motion. | Open. Check the first, middle and last moving steps and actual recovery. |
| B18 | Snail. The wall-mounted purple enemies by the crystal stacks shoot small pale projectiles with missing trails. | Covered. `62a1249c` tests Refleczer trail motion and the eight-entry pool. |
| B19 | Snail. Magna Quartz is inactive. The screenshot shows the large crystal in the arena without an active encounter. | Covered. `01a4b6f8` connects the gate, core, satellites and four-way reflections. Check a complete live playthrough. |
| B20 | Ostrich. The wheeled enemy beside the sloping metal supports in the outdoor section is drawn with the wrong colors. | Open. Verify actor identity, palette selection, ambient and hit colors. |
| B21 | Ostrich. A vertical pillar should be present there and tip diagonally after taking enough damage. | Open. Verify placement, damage threshold, fall and final support. |
| B22 | Charged Spin Wheel shots should continue traveling after destroying a target, including breakable blocks and enemies. | Open. Test lethal, surviving, reflected, scenery and multi-target contacts. |
| B23 | Ostrich. The Ride Chaser is missing at the ramp into the indoor section. | Open. Verify vehicle placement, mounting, controls, combat, dismount, destruction and reset. |
| B24 | Ostrich. Enemy Ride Chasers on the desert slopes render an empty machine while the pilot should be riding it. | Covered. `688e201e` links the Road Rider to its vehicle and tests the pilot, attack and separation. Recheck full test assembly compilation. |
| B25 | Ostrich. The green-roofed structure in the desert should reflect the buster and other weapons. Destroy it with a Ride Chaser collision while X pilots it or with Shoryuken. | Open. Compare both lethal paths with ordinary, charged and enemy hits. |
| B26 | Ostrich. The same structure should emit sand across the whole screen. | Open. Check source activation, full viewport coverage, scrolling and shutdown on destruction. |
| B27 | Charged Speed Burner. X takes contact damage when passing through a surviving enemy. The example shows a scorpion-like enemy near the door in Ostrich. | Open. Check which enemy types permit crossing, incoming shots, solid walls and the exact immunity interval instead of assuming blanket invulnerability. |
| B28 | Ostrich. The rocket in the vertical shaft is invisible even though X can ride it. Landing on it leaves the airborne pose. | Open. Check the active layer, rocket graphics and support. Use X's landing animation during the landing transition. |
| B29 | Ostrich. If X dies during the boss fight, respawn in the Ostrich arena. | Open. Check the activated checkpoint, death before entering, camera, player state and boss reset. |
| B30 | Gator. A destructible object is missing by the Ride Armor, in the recessed section next to the hangar. | Open. Verify native placement and allow destruction by the Ride Armor or Shoryuken only. Removing it must open the path to the lower section, including collision. |
| B31 | Gator. The small blue winged enemy by the vertical shaft has the wrong death sequence. | Open. Identify the actor, compare the explosions and fall trajectory separately, and check cleanup. |
| B32 | Gator. The boss room liquid appears bright magenta at the bottom of the arena. | Open. Check the original palette, surface, color math and submerged layers. |
| B33 | Gator. X should enter the landing animation on reaching the floor or liquid after crossing the boss door. | Open. Check the first grounded update, control release and prior falling frame alongside G07 and B32. |
| B34 | Gator. The liquid barely reaches X's feet. The surface should leave X partly submerged. | Open. Check the liquid profile and where it crosses X independently of the floor collision and landing state. |
| B35 | Gator. The bite from below uses the wrong sound during repeated damage. | Testing. The original posted command 0D on each surviving damage tick. `X2CapturePoseTests` reproduced 22 at three consecutive bites. |
| B36 | Gator. Reassess the full fight, including the symptoms above. | Open. Review initialization, state transitions, movement, aiming, attacks, damage, grabs, reactions, camera, presentation, sound requests, defeat and reset. Separate each verified rule from remaining Windows checks. |
| B37 | Slidame (04) in the Intro and Counter Hunter Stage I, the wall-closing enemy with white central head and telescoping arms above a shaft. Both the wall motion and actor graphics are wrong. | Testing. Verify the two stage wall transfers, textures, geometry, pressure, defeat, reversal and rendering cost. |
| B38 | Intro Stage and Counter Hunter Stage I (Violen, both wall screenshots). X gets trapped in the gap when the B37 enemy finishes closing the walls and cannot even jump. | Testing. Check the last step, first jump and clearance along both inner edges. |
| B39 | Violen. X shows the wrong animation while the Mecha Arm (05) claw on a chain holds him. Use the corrected claw image, not the preceding wall image. | Testing. `X2CapturePoseTests` reproduced a retained walk. `test_x2_held_actions.py` checks the original first cell, second cell loop and release. |
| B40 | Counter Hunter Stage I. Violen boss fight missing in the room with the mountain window. | Open. Confirmed missing. Type 3 event 5A at stage 09 index 103 lacks a boss factory. Check fortress-specific introduction, admission, platforms, attacks, defeat and retry. |
| B41 | Check whether Serges is also missing from Counter Hunter Stage II. | Open. Confirmed missing. Serges Tank is type 3 event 61 at stage 10 index 69. Check the four gun roles, platform, phases, damage and exit. |
| B42 | Check whether Agile is missing from Counter Hunter Stage III. | Open. Confirmed missing. Agile Flyer is type 3 event 59 at stage 11 index 104. Check the airborne form, hazards, arena limits, damage and exit. |
