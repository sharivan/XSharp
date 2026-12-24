# XSharp handoff, 2026-12-24

Work continued after the repository sync. The earlier gameplay baseline was
`4ea726f0`. This updates the [December 19 handoff](goal-status-2026-12-19.md).
Its estimates and counts describe the earlier checkout. Use the evidence
below when resuming.

## Resume here â€” X1 Intro

[Dialogue and rescue](../parity/x1-intro/rescue-presentation.md) and
[projectile checks](../parity/x1-intro/rescue-shot.md) cover the US text
programs, X and Zero poses, Vile's electrical capture and Zero's two shots.
The translation retains a Unicode fallback. No replacement art was drawn.
The [replay report](../parity/x1-intro/slot-replay.json) contains the current
continuous transfer run and isolated Vile run. The other runs are historical.
The seven recordings contain 9,341 inputs. The initial state and first 233
inputs use the opening checks. The remaining 9,108 updates had no mismatches
in the measured fields, including the restored run. Clip 6 also passed in
isolation with 3,108 samples including the initial state. The last focused
runs passed 179 managed tests and 65 Python tests, plus the muted Sandbox
rescue and reload smoke. These results cover a subset of the complete goal.

1. The [right-edge check](../parity/x1-intro/vile-impact.md#impact-colors-and-retreat-layers)
   now covers the full column on displays 1579–1683 of clip 6. Commit
   `d3ed4215` keeps the 38 OBJ anchors when slicing the supplied atlas.
   The flash uses Vile's palette. Combined checks cover recoil with smoke
   and dust on displays 1569–1578.
   The [recoil checks](../parity/x1-intro/rescue-presentation.md#capture-and-release)
   cover X during the shock and the three exposed poses during release.
   Commit `21742e51` corrected the captive helmet colors on the
   grip sequence (977–1536). The [rescue contact](../parity/x1-intro/rescue-shot.md)
   checks extend through display 1548 and cover the damage flash and
   small explosion. A separate check covers the detached arm over the
   explosion on display 1549. Check the remaining landing, dust and spark
   overlaps and the retreat away from the edge. This evidence covers
   selected layers only.
2. [Vile's long dash](../parity/x1-intro/vile-poses.md) was corrected in
   `9e903824`. Phase $26 now runs the wind-up loop before the dash and
   checks fist contact before movement. Tests cover both directions and
   the pose and contact windows. The recording misses this branch.
   Verify the live attack and interruptions separately.
3. Recheck [the remaining Intro gaps](../parity/x1-intro/handoff.md),
   particularly independent starts, respawn, unsupplied timing and Road
   Attacker. Compare final renderer output, including priorities, under the
   supported backends. Keep Zero an NPC and review his Sigma I sequence
   separately. Check localized font coverage without dropping accented text.
4. Keep the [whole-scene registry](../parity/verified-movies.json) empty
   until a recording passes at the initial state and every update for X,
   all visible and invisible actors, controller and animation states, camera
   and remaining machine state without corrections or externally supplied
   pacing. Register each qualifying movie with its automated test.

## Engine and tooling milestones since the sync

- The [movie evidence check](../parity/verified-movies.md) requires a
  complete independent actor inventory at frame zero and every update.
  Commit `ae6aa753` rejects duplicate keys and missing actors.
  `1b77c813` resolves local X2 and X3 recording folders before managed
  tests and reports missing replays. Catfish runs once per configuration.
  `34a1221e` reuses the paired Intro video tree for both Bee Blader
  entrances and the 704-image normal/stepped comparison of clip 1.
  `222c7c57` checks BK2 startup consistency on read and export and handles
  unsupported F10 files without interrupting play. Import checks covered
  38 external movies with core states and one power-on recording.
  The whole-scene registry still has no qualifying recording.
- `da7a821d` and `df304f3e` preserve independent armor overrides and
  inherited equipment across profile and startup changes. The muted
  Sandbox exercise covers X3 to X1, a strict X1 restart and restoration.
  `770591b9` restores queued host commands on failed playback.
  `b1d67596` keeps legacy armor masks separate from X2 equipment and
  preserves exact ability selection and energy during console restore.
- `8291fa84`, `9c5a3444` and `09b196a1` cover the lifetime and order of
  [runtime actions](../entity-io-runtime.md), loading gameplay outputs
  from a menu, and moving scheduled scripts, door activators and controller
  inputs across layouts. The Penguin smoke restores seven pending actions
  and compares 40 ticks with a BK2 replay and an explicit user load.
  `bc82878d` covers first/last touch reentry and a relay transferred
  during its own output. `5d8a0a59` expires cached references on replacement,
  rejects stale entity operations and rebinds engine references on rewind.
- `95aa0331` releases offscreen transient entities and retains placements
  with proximity or explicit respawn rules. `cb1ac904` keeps the delayed
  release of broken terrain on the gameplay clock when its sprite moves to
  another layout. The four-update interval and slot reuse have tests.
- `9a294469`, `a13f028e`, `c63e91ea`, `b18ec544` and `fd758360`
  strengthen validation of the native event stream, scenery, editable
  round trips, resource inheritance and alternate checkpoint sets.
  Recompiling 40 local projects retained 4,044 main-route placements and
  145 output links. Package preflight covered 1,755 main resource states.
  `dadf0355` includes both Doppler II event streams in the inventory and
  checks background crossings against the indexed source dispatch.
  `7672b20f` validates camera lock metadata and both directions of dynamic
  selectors. The exporter checks the full index of each generated route.
  Metadata checks covered 41 routes and 1,762 entries, including seven
  on the alternate Doppler II route and 410 base-graphics aliases.
- [Palette and scenery](../levels/native-level-animation.md) changes in
  `69ffa2c0`, `99f724cd`, `b4e71c5d` and `71b0518f` preserve active
  colors on save or graphics rebuild, including a failed driver change
  and pending inventory selection. Tests cover DX9, Direct3D 11 and
  OpenGL. Gator checks the restored frame and 80 subsequent ticks.
  `aab68eae` defers the first X3 write on matched native placements.
  `3be11fd6` separates the Gator timed controller from ordinary effects.
  Ten X2 and X3 recording checks cover palette state at the starting
  point. Additional X2 opening checks cover Moth with both input sets
  through update 257, Basic Movements and Gator Capsule through update 211.
  These checks do not establish complete movie parity.
- `28e0199a` checks the entire demo package for extra loose music files
  and hidden caches. The package policy tests use disposable fixtures.
  Actual downloadable release behavior still requires a separate check.

## Weapons, equipment and physics

- [Sandbox inventory](../player-weapon-testing.md) has 16 selectable
  Maverick weapons on master, four each from X1 and X2 and all eight from
  X3. Keep **Bubble Splash parked**. Commit `000320de` on
  `feature/x2-bubble-splash` and the matching local stash represent the
  same XSharp work. Do not apply both. The companion Studio research is
  stashed separately. Reconcile with current master before resuming it.
- Remaining X1 weapons are Homing Torpedo, Electric Spark, Fire Wave and
  Storm Tornado. Remaining X2 work includes Silk Shot, Magnet Mine and
  Sonic Slicer in addition to the parked Bubble Splash. Keep armor abilities
  separate. [Weapon follow-ups](player-weapon-follow-ups.md) include X1/X3
  sprite checks, normal and charged shots, costs, hitboxes and reactions.
  [Ray Splasher](../parity/x3-ray-splasher/README.md) still needs recovery
  interrupts, concurrent hits, flicker and mixed-armor verification.
- Recheck [armor and buster profiles](player-armors.md), capsule grants,
  chips, per-game energy costs, Neon variants, wall and air poses, charge
  effects and specials. Keep strict X1 settings scoped to their profiles.
  Compare the outstanding Frost Shield, Tornado Fang, Moth and Catfish
  recordings. Retain the [Penguin work](../parity/penguin-fight/) and
  calibrated [physics](../physics.md) as regressions.
- Terrain, water effects, mine cart rails, jumping, contact damage and
  wreck motion have packaged-stage checks. Extend them to full input-only
  runs on slopes, ice, belts, mud, water crossings and moving supports.
  Check visual frames as well as position, velocity and collision flags.

## Levels, enemies and bosses

- The [encounter inventory](../bosses/README.md) now lists all 24 stage
  Mavericks and six integrated fortress opponents. Gravity Beetle is
  integrated. Finish remaining fortress fights and rematch routing, including
  X1 Vile, first-form Sigma, X2 fortress encounters and X3 stage 12.
  Audit each encounter's attacks, receivers, transitions, graphics and
  cleanup. A playable encounter does not certify full native behavior.
- Review [enemy controllers](../enemies/native/review/index.md) and
  [objects](../objects/implementation-progress.json) against their specific
  source handlers. Check spawn side, one-shot flags, proximity retirement,
  reset, child allocation, damage and drops. Preserve idle-only behavior
  where a controller has not been reviewed.
- [Runtime routes](../levels/native-stage-variants.md) cover 51 choices
  backed by 40 packages, including both Doppler I and II routes. Complete
  campaign history and conditional enemy, lighting, water and animation
  checks. Keep alternate construction at load time using shared sources.
- Audit outstanding [trigger effects](../levels/native-event-handlers.md),
  camera boundaries, doors, breakables and [animated tiles](../levels/native-level-animation.md).
  Preserve regeneration of editable and binary maps, generated output
  hooks and level-specific implementations. Decode placement bits into
  named properties at import time.

## Engine and tooling

- Continue the [entity I/O comparison](../entity-io-runtime.md), covering
  lifecycle, scheduling, target selection and isolated failures. Recheck
  startup environment bindings, convar persistence and map changes.
- Retest the standalone Penguin package for unnecessary dependencies,
  oversized audio, duplicate loop regions and transition continuity.
  Track [native playback](../native-audio-runtime-roadmap.md) separately.
- Keep [regression testing](regression-testing.md), the level editor,
  graphics drivers, controller hotplug, snapshots and demo playback in
  scope. Future features include administrator permissions, multiplayer
  replay policy, shader portability and [opt-in glitches](optional-native-glitches.md).
- Continue using the source and saved traces first. Keep gameplay tests
  muted and preserve local inputs and settings. Use normal speed or
  validated consecutive frame advance for visual checks. Synchronize
  research with HunterBaseStudio after validated changes.
