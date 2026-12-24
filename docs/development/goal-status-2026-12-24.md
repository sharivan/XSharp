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

1. Check the disarmed armor at the right edge from display 1579 in clip 6.
   The [attached flash](../parity/x1-intro/vile-impact.md#impact-colors-and-retreat-layers)
   uses Vile's palette. Combined checks cover the early recoil with smoke
   and dust on displays 1569–1578.
   The [recoil checks](../parity/x1-intro/rescue-presentation.md#capture-and-release)
   cover X during the shock and the three exposed poses during release.
   Commit `21742e51` corrected the captive helmet colors on the
   grip sequence (977–1536). The [rescue contact](../parity/x1-intro/rescue-shot.md)
   checks extend through display 1548 and cover the damage flash and
   small explosion. A separate check covers the detached arm over the
   explosion on display 1549. Landing, disarmed retreat, dust and sparks still
   need a final composition check. This evidence covers selected layers only.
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
