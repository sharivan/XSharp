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
| G01 | Change stage in Sandbox with a depleted weapon selected. Refill every weapon and select the buster. Check same-stage respawn and unrelated modes. | Testing. `SandboxStageAmmoTests`. |
| G02 | Name level binaries and editable projects `NN_Stage_Name_(Boss_Name)` using the two-digit stage ID, replacing spaces in both names. Keep associated project assets resolvable. | Covered. `580e5f32`, `ROMExporter/README.md`, including the catalog entry without a boss and prior numeric paths. |
| G03 | Recheck every selected weapon palette for X. The reported example is Speed Burner, armored X in the Stag lava room. Include armor overlays, charge, selection and return to buster. | Open. Check all three games against available palette data. |
| G04 | Compare X's damage animation. Test whether holding toward an already touching wall interrupts recoil. Include the opposite direction, first contact, armor and recovery. | Testing. `PlayerRecoilContactTests` and original action transitions. |
| G05 | While mounted, collect permanent items and ordinary drops. The screenshot shows the Heart Tank at the left edge in X2 Snail with Rabbit. Verify all X2 and X3 Ride Armors and recheck the earlier X1 fix. | Open. Check cockpit, feet, edge, dismount, empty vehicles and one-time grants. |
| G06 | Climb stacked crystal blocks with the fully charged buster, fire while wall-climbing and try to leave. X could stick. Repeat at boss doors. Test solid terrain, sprites and transitions between the two. | Open. A tile becoming a sprite is a hypothesis. Check both releases and retained wall state. |
| G07 | Walk through a boss door. Keep advancing the walking frames as X moves, including the X2 Snail corridor in the report. Check other actor freezes separately. | Open. Compare entrance, scrolling, exit and control return. |

## X1

| ID | Reproduction and acceptance | Local evidence and remaining work |
| --- | --- | --- |
| A01 | Defeat a boss while airborne. X lands in the rising pose and keeps it through the music and victory pose. Observed at Armadillo, reported for all bosses. | Testing. `X1AirborneExitTests`. Compare grounded and airborne kills through departure. |
| A02 | Correct Rolling Shield graphics for **both** the normal projectile and the charged shield. | Covered. `845a39b1`. Check both presentations on screen. |
| A03 | Fire regular Chameleon Sting shots while the charged effect provides invulnerability. Preserve ammo, quota and cloak lifetime. | Testing. `X1StingAdmissionTests`. |
| A04 | Thunder Slimer should have an enclosing bubble and correctly colored lightning. Launched bubbles should hold X in place while allowing shots and attempted movements. | Covered. Capture actions, BG2 shell and bolt palettes in `b9734bfc`. Check the combined scene on screen. |
| A05 | Sky Claw should carry X without locking a single animation or blocking shooting and other actions. | Covered. `b9734bfc`. Check escape and release. |
| A06 | In Chameleon Sandbox only the **first** Axe Max remained inactive. Compare later working instances. | Covered. `39f2e337`. Check placement, stack readiness and first throw. |
| A07 | In the cave, Crag Man hangs suspended or fails to descend when X approaches. | Covered. `39f2e337`. Check activation and landing on the cave terrain. |
| A08 | In that cave, tiles should fall periodically. Suppress them after obtaining the stage's body armor until X dies. Check reacquisition, death, re-entry and pre-owned armor. | Open. Verify the per-life flag and both source placements. |
| A09 | Invisible Sting Chameleon should retain a glass-like silhouette. Check entry, cloak, background through the mask, reveal and damage. | Open. Establish color math and scroll from existing research first. |
| A10 | Compare Boomerang Cutter on a kill with the same projectile hitting a surviving enemy. Include equality, zero damage, reflection, charged mode and ammo return. | Testing. `X1CutterImpactTests` and `test_x1_cutter_impact.py`. |
| A11 | Octopus underwater. The report specifically identifies the flat blue background and missing scenery behind the shell-pattern slope. | Testing. Compare both map layers, scroll and underwater composition at the reported view. |
| A12 | Restore the Octopus minibosses, including Anglerge and Utuboros, the ship that drops bombs, whirlpools and their related stage events. | Testing. Check admission, attacks, water forces, destruction, re-entry and draw order separately. |
| A13 | Kuwanger and Sigma I. Correct the sensor beam graphics and ensure crossing a beam triggers shots aimed at X. | Covered. `56989611`. Recheck both stages visually. |
| A14 | Eagle. The opening moving platforms use the mid-stage art. Distinguish the two sets. | Testing. Check the correct sheet and pivot for each path. |
| A15 | Eagle. Break the glass around the Sub Tank from the left and right to access it. | Testing. Verify both walls and actual passage. |
| A16 | Eagle. All three final platforms should spawn, fall when stepped on and respawn. | Testing. Check initial approach, stepping, leaving and returning. |
| A17 | Eagle. Start the Storm Eagle encounter both through the boss door and by the lower alternate route. | Testing. Verify camera and fight activation on both routes. |

## X2

| ID | Reproduction and acceptance | Local evidence and remaining work |
| --- | --- | --- |
| B01 | Sea Canthller. Destroyed parts remaining on the body should reflect shots. Check intact parts and detached pieces separately. | Open. Test live hit dispatch. |
| B02 | Sea Canthller. The searchlight detects X too far away. The screen boundary is a proposed limit. Recheck the light effect and laser art. | Open. Distinguish initial acquisition from continued tracking and damage. |
| B03 | Crab. The shutters on the flooded passage should open when X gets close. | Testing. `X2CrabShutterTests`. Verify both sensors, tile changes and closing. |
| B04 | Crab. Inside the passage, trying to move forward makes the camera push X back. | Testing. `X2CrabDrainCameraTests`. Approach from below and along the upper route, drain and cross the far shutter. |
| B05 | Stag. Black gaps behind the opening clouds and peaks, missing background in the middle, malformed lava surface and solid strip under the industrial pipes. | Partial. `14f27af5` covers the initial backdrop. Check layer scrolling, transitions and lava separately. |
| B06 | Stag. Stand on Beetron, show its thrusters, break the designated walls on impact, self-destruct after a long charge in the middle section. The breakable walls should be safe to touch. | Testing. Check carrying, wall contact on each side, travel limit and both exhaust components. |
| B07 | Stag. Trigger rising lava on arrival at the narrow chamber with the metal platform. | Open. Check entry, ascent, collision, camera and reset. |
| B08 | Stag. Bar Waying renders incorrectly once extended to the floor. X should be able to damage it along the whole extension. | Open. Check the tip, body and anchor during extension, connection and retraction. |
| B09 | Stag. Restore the missing stone pillars in the middle and make them sink into the lava after X lands on top. | Open. Check admission, support, delay, descent and release. |
| B10 | Centipede. Restore the opening background around the green sphere. | Partial. Initial backdrop in `14f27af5`. Check the remaining layers. |
| B11 | Centipede. First spotlight corridor just beyond the green sphere. X should draw in front. Spotlights already detect X but look wrong. Detection should make portions of the floor give way. | Testing. Keep the concealment test separate from visual priority. |
| B12 | Centipede. Reassess the large square blocks with a red center that X can stand on. | Testing. Verify Installer behavior against recorded routines. The report did not isolate one action. |
| B13 | Centipede. Wall-kicking up the shaft alongside the small ceiling block that turns into an enemy is unusually hard. | Open. Test the block and wall probes before changing shared physics. |
| B14 | Centipede. Chop Register fights normally but the sword draws repeated segments. Lock the camera to the room while the miniboss is active. | Testing. Compare geometry, color and lock release while retaining combat. |
| B15 | Centipede. The second miniboss, Raider Killer, does not appear in its room. | Open. Trace scanner, entry, spawn, combat and exit. |
| B16 | Snail. The large green crystal on the sloped passage should drop, as should similar blocks elsewhere in the stage. | Open. Distinguish these from the small blocks in G06. |
| B17 | During a charged airborne Speed Burner, X currently shows the dash-ending frame for the entire trip. Use the active dash or air-dash frame during motion. | Open. Check the first, middle and last moving steps and actual recovery. |
| B18 | Snail. The wall-mounted purple enemies by the crystal stacks shoot small pale projectiles with missing trails. | Open. Identify the actor from stage placements and check the trail lifetime and cleanup. |
| B19 | Snail. Magna Quartz is inactive. The screenshot shows the large crystal in the arena without an active encounter. | Open. Check activation, components, attacks, damage, camera and exit. |
| B20 | Ostrich. The wheeled enemy beside the sloping metal supports in the outdoor section is drawn with the wrong colors. | Open. Verify actor identity, palette selection, ambient and hit colors. |
| B21 | Ostrich. A vertical pillar should be present there and tip diagonally after taking enough damage. | Open. Verify placement, damage threshold, fall and final support. |
