# XSharp handoff, 2026-12-24

Work continued after the repository sync. The earlier gameplay baseline was
`4ea726f0`. This updates the [December 19 handoff](goal-status-2026-12-19.md).
Its estimates and counts describe the earlier checkout. Use the evidence
below when resuming.

## Cross-game research

The [local coverage report](../reverse-engineering-coverage.md#all-local-sources)
tracks distinct ROM bytes separately from game behavior. The [type 2 route
matrix](../levels/type2-runtime-coverage.md) distinguishes repeated map
placements, direct bindings and controller gaps. Wire Sponge now drives
five moving supports in actor slot order. The X3 intro pulse affects
the two tile planes. Pixel comparisons for both remain open.

## X1 saved placements

The [Iceless recording](../parity/iceless/landing-fix/README.md#saved-state-playback-december-24)
now checks both cameras, full movement, life, maximum health and RNG over
419 states. It also checks the heart, platform, mobile cannon and effect
lifetimes. The one-pixel displacement at 319 comes from slot reuse.
The production run uses the console and the movie's embedded state.


The [Kuwanger wall recording](../parity/x1-collision-regression/README.md)
now runs through the console in the production regression suite. X retains
13 HP throughout. The three spent enemy placements stay absent on camera
re-entry. The elevator preserves its original slot and fractional height
at both endpoints. These checks cover specific fields. No movie was added
to the full-scene registry.

## X1 Intro and next checks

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

## Stage controller follow-up

- The [three source reviews](../levels/native-event-handlers.md) separate
  manual branch analysis from generated dispatch metadata. X1/10 now
  uses nine player-distance palette steps in both playback and preview.
  X3/02 admits snowfall ahead of the two camera locks sharing its column
  and uses the bounded event pool when enabled.
- The X1/09 export reserves six additional encounter states. The
  encounter-specific request at `$88:EBDD` still needs a state writer
  equivalent to actor `69`. Do not activate this group at level load.
- After regenerating X1/09, X1/10 and X3/02, the 40 primary packages hold
  4,045 entities and 145 output links. Preflight resolved 1,761 graphics
  states. The 41-route index covers 1,768 keys including the alternate
  Doppler II stream. The source check covers 1,036 palette frame records.
  These totals supersede the earlier inventory counts below.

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

- `3c707ea6` checks the unarmored X1 hurt poses, palettes and overlays in
  the Intro rescue. The muted Sandbox run completes the exit and reload.
  The stage test and focused renderer comparisons still cover different
  subsets of state and pixels.
- `1fa3631a` rechecks locks after synchronous trigger callbacks. The
  door, push and teleport tests exercise movement during a victory hold.
  `f282953f` adds four placement and re-entry checks to the shared runner.
- `f5d00663` distinguishes a retired policy from active coverage in the
  [historical review](regression-testing.md). The review records 284
  active links and 781 distinct source and method combinations. The
  inventory describes assertion scope. Consult the test logs for results.
- `cf288c4d` resolves historical save names before restoring fields.
  The tests include removed enum entries, colliding aliases and arrays.
  `f8bde783` and `84abeaad` route editor and legacy X1 names through
  installed object, enemy and boss modules. A same-numbered stage from
  a different game no longer changes X1 rematch selection.
- `84f2b7a1` checks palette timing, background tile banks and shared
  scenery data before applying a level. The targeted suites passed 86
  managed, 107 editor and 11 renderer checks across DX9, DX11 and OpenGL.
- `679826c7` restores configured door panel visibility and orientation
  after spawn. `71710619` respects the placed entry side for X2 proximity
  in both slot modes. The Aclanda regression checks both directions.
- The [object inventory](../objects/README.md) separates IDs with at
  least one supported placement (11 of 17) from unsupported IDs (6).
  Every placement still needs independent comparison with the original.

- `d2517030` uses the X1 Stage Select grid and supports cores without
  execution callbacks. Eight destinations have routing tests. Two muted
  Snes9x probes used the updated route for the factory.
- `452d4b3e` validates armor console values before the setter can change
  a legacy loadout. `231550df` preserves a Sandbox Custom profile across
  a subsequent profile change, map load and snapshot restore.
- `2d01cf84` handles the ten X3 Ride Armor station placements when read
  through legacy object records. The X1 soldier and X2 roster keep their
  own interpretations of the same number.
- `1cfaa8b3` transfers X from the door to [Flame Mammoth](../bosses/review/flame-mammoth/).
  The belt carries him while he waits. The factory smoke checks the camera
  and standing images across 433 updates, including a restore after the
  camera starts moving. Both packaged fights pass. The original reference
  covers the factory approach and does not establish whole-fight parity.
- `26298abc` isolates gameplay I/O from equally named menu entities,
  including after queue restore. `3cee9330` restores both automatic
  Doppler II routes from the saved stage. The test reloads checkpoint 2
  after visiting the opposite route and checks the foreground and palettes.
- `62f82558` updates the weapon socket on NoClip relocation. The packaged
  X2 Disk Boy smoke checks reflection, shield break, reattachment and
  180 updates after restoring the save.
- `ec7c5956` restricts demo WAVs to X1 effects marked for copying.
  `75375329` validates sequence timing for stage and capsule music
  before decoding. All 82 looping stage presets and three capsule themes
  passed metadata checks on source and distributed manifests.
- `9f364523` runs each shared Hornet check once. The runner test verifies
  unique phase names so one case cannot overwrite another case's log.
- `3f7ff9cb` sends both Hyper Charge shots through the shared arm
  controller, including the last air dash recovery tick. `e022f38a`
  discards a pending wall dash if a strict profile loses dash access.
  The seven wall cases and eight Hyper Charge cases exercise input timing,
  both dash axes, mixed armor and the per-axis Neon options.
- `03b19ae4` stops camera and palette actions when a callback restores
  different entities in the same factory slots. `8b9f3ec7` prevents a
  pre-restore relay from scheduling its refire on the new timeline.
  The restored queue can be saved again and fires its timer exactly once.
- `063f50e1` protects existing Sandbox build and publish directories
  before the demo prunes audio. Packaging checks nested assemblies as
  well as root files. All 28 release policy tests passed locally.
- `64eca5ab` preserves collision for all nine lava definitions in the
  packaged Flame Mammoth stage. The smoke checks both floor states with
  and without a pending inventory change before reload. Older saves
  use the restored inventory when no terrain selection is available.
- `6d68149c` counts indented inputs and rejects missing actor data even
  when both sides report the same digest. The movie tools passed 58
  tests with the retained captures. There are still no certified
  whole-scene movies.
- `2159ad74` checks all palette positions and program references in
  each Doppler II stream. The 109 level tests cover the 40 packages and
  their 41 streams, including the embedded X3/14 route.

- `04f5ea7a` drops stale background resources when a foreground-only
  stage replaces a two-layout stage. The palette survives a device reset.
  Renderer tests included DX9, Direct3D 11 and OpenGL.
- The demo policy checked fresh local build and publish directories.
  Each had four MP3s (4,547,158 bytes), 41 WAVs (12,169,668 bytes)
  and the audio notice. These local checks did not create archives or
  publish releases. Continue to verify the downloadable release separately.
- `292eeabf` preserves mixed-case origin keys on import, edit and runtime
  export. `241331b1` accepts valid 2D destination changes on teleports and
  preserves the last valid destination when a command supplies nonzero Z.
- `e5f3e50f` releases the stored charge of an unavailable optional weapon
  before selecting the fallback controller. The saved inventory retains
  the ammunition. Regression tests include all three charge families.
- `971a1449` checks the two-way X1 crossing scripts against each native
  position, including stacked airport rows and the fortress blend lock.
  It rejects a valid callback belonging to the wrong platform group.

- `61f96bc6` preserves temporary timer settings through a snapshot and
  restores authored values on proximity respawn. `da496655` keeps
  `XSHARP_CVAR_CAMERA_UNLOCKED` through engine initialization.
  `1400434f` carries the phase of a full-charge blink across X3 weapon
  changes and only restores saber stock when its resources are ready.
  Focused Release validation covered 2,130 tests across these systems.

- `3918e84d` resolves individual fixtures for both focused and full runs.
  Sixteen runner checks cover missing captures, user overrides and cleanup.
  With the default movie folder and supplied capture roots, 26 managed
  checks passed. The BK2 importer read 39 movies. The checks include
  console playback starting at input 158 of 991 and scene memory for
  selected openings. This does not certify complete playback parity.

- `085312e9` preserves shared animated banks across foreground and
  background changes. `8d1288aa` keeps a Carry Arm placed at the
  Hornet arena coordinates idle on X1 and X2 maps unless explicitly
  configured. `b86861f3` checks the [second X2 arm shot](../parity/x2-neon-dash-release.md#second-stock-at-the-end-of-ground-support)
  at the end of ground support. These groups passed 1,089 Release cases.
- `3ac1f4a9` keeps all four required fields when resetting a dynamic
  trigger in the inspector. The editor self-test used the live property
  grid, saved the project, reopened it, compiled it and checked its keys
  by editor ID. An optional field still disappears on reset.

- `8a9813be` routes the legacy camera shortcut through the cheat check
  and reports the new state. `68b4303f` restores a private menu palette
  before the first update, including a stopped animation, and protects the
  banks currently borrowed from gameplay.
- `aaf21a7e` and `38298d5b` release arm-bound weapon controllers when
  boarding a vehicle or entering an encounter. A projectile already released
  continues on its own. Tests on both sides of Gravity Well update 25 and
  Triad Thunder update 84 cover the transfer. Ray Splasher also passed
  the two slot policies in the muted LevelSmoke host.
- `5802f129` filters the common movie folder by system and game. The
  explicit BizHawk test directory remains strict. `fca42636` adds the
  [Snes9x X1 USA 1.0 reader](../parity/x1-snes9x-start/README.md).
  All eleven pairs matched across 8,192 bytes each. These are archived
  states with synthetic input wrappers. The 39 local original BK2 files
  use BSNESv115+. A Snes9x gameplay movie and a verified USA 1.0 READY
  adapter are still needed.
- The refreshed inventory has 1,013 managed test files in nine projects.
  Of the 102 historical receipts, 101 have partial coverage and one uses
  a superseded policy. The fourteen inventory tests
  passed, including review hashes and regeneration.

## Stash review

All eight XSharp entries and the HunterBaseStudio entry were checked
against the current branches, including staged and untracked files.

- The two Snowball snapshots are covered by `6789bc24` and `875e1c94`.
  The capsule, Item Tracer, Hyper Charge and Sea Canthller work is covered
  by `f55abc67`, `e9b5d751`, `34e53ece` and `349e3142`, respectively.
- The [Bee Blader](../parity/x1-intro/) controller had moved on, but the
  untracked recording preserved both allocation updates and 741 RNG samples.
  XSharp `f8ba65b5` verifies those samples against the two Intro captures.
  HunterBaseStudio `95e40c1` mirrors that evidence.
- The Bubble Splash worktree and index matched `000320de` exactly. The
  companion research is preserved in HunterBaseStudio `1b6b242`.
  Use the integrated sources and regenerated mirror for further work.
- Follow-up regressions cover early bubble bursts versus timer expiry,
  [helmet removal during a scan](../parity/x2-item-tracer/) and
  [Sea Canthller cleanup after reloading a save](../enemies/native/review/X2-SeaCanthller.md).
  The packaged tests also exercise Snowball, capsule contacts and Hyper
  Charge. Check individual phase results when the graphics host is available.

## Weapons, equipment and physics

- After the stash review, the [Sandbox inventory](../player-weapon-testing.md)
  has 17 selectable Maverick weapons, four from X1, five from X2 and eight
  from X3. [Bubble Splash](../parity/x2-bubble-splash/README.md) now uses
  the shared pose reader. The repeat timer is compatible with legacy saves,
  and the shield retires on departure before it can spend more energy.
  Selection and partial gameplay tests do not establish movie parity.
- Remaining X1 weapons are Homing Torpedo, Electric Spark, Fire Wave and
  Storm Tornado. Remaining X2 work includes Silk Shot, Magnet Mine and
  Sonic Slicer. Keep armor abilities separate.
  [Weapon follow-ups](player-weapon-follow-ups.md) include X1/X3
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
