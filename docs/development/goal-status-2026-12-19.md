# XSharp progress and handoff, 2026-12-19

See the [December 24 handoff](goal-status-2026-12-24.md) for the newer
weapon inventory, boss routes, Intro replay and remaining work.

**Implementation paused.** Runtime checkpoint [349fe82c](../../XSharp.Bosses.X3/BlastHornet.cs).
The next integration is Gravity Beetle in X3/03. The X1 Intro remains on hold.
This report updates the [December 11 audit](goal-status-2026-12-11.md).
Keep the earlier audit for the history of parallel requests and older measurements.

## How much is done?

**Approximately 60% of the development goal**, with a planning range of
50–70%. This is a judgment about delivery across workstreams. It cannot
measure how much of a ROM has been disassembled, how many frames match,
or how many hours remain. The weights are estimates for planning and
give more weight to the reusable gameplay and content work. Credit is
limited for unconnected controllers and for tests with injected state.

| Workstream | Available points | Estimate earned | Evidence and remaining work |
| --- | ---: | ---: | --- |
| Build, audio and distribution | 10 | 9 | Regression gate, music loops, aliases, MP3 distribution, X1-only Demo. Finish per-action audio review and check remaining loop transitions. |
| Entity I/O, startup and configuration | 10 | 8 | Script, console, bindings, convars and fault isolation work. Complete the compatibility review of inputs, outputs and lifecycle rules. |
| X profiles, armor, capsules and busters | 15 | 12 | Mixed equipment, X3 chips, strict X1, charge and mobility options are available. Check every combination of artwork, state and timing. |
| Levels, objects and triggers | 15 | 9 | Both export formats, camera locks, palette programs and proximity behavior exist. Complete special actions, tile transfers and placement decoding. |
| Player weapons | 15 | 7 | Twelve selectable Maverick weapons out of 24. Some are still under development. Complete the remaining twelve and test both firing modes. |
| Common enemies | 15 | 11 | 100 reviews with known limits. Two generic idle types remain. More work is needed on children, terrain and imported variants. |
| Boss encounters | 10 | 2 | The 23-controller batch has three playable integrations. The rest of the batch, other bosses and rematches still require host work. |
| Physics, movies and scene equivalence | 10 | 4 | Many bounded comparisons, including seven Intro segments. Unassisted whole-scene acceptance remains open. |
| **Total** | **100** | **62** | Rounded to about 60% given the uncertainty of the unintegrated content. |

### Counts with reproducible boundaries

- [Ordinary actor reviews](../enemies/native/review/index.md) cover 32 X1,
  34 X2 and 34 X3 actors and variants. A review can conclude that a
  placement must stay idle. The [idle policy](../enemies/generic-idle-policy.json)
  fell from 51 entries in the previous audit to 2, a net decrease of 49
  (96.1%). Scrap and Scrap Robo need corrected identities. The older
  104-entry conversion ledger and the 125-row functional inventory have
  different inclusion rules. Neither is a denominator for the 100 reviews.
- [Boss controllers](../bosses/README.md) cover 7 X1, 8 X2 and 8 X3
  Mavericks in this batch. **3/23 (13.0%)** have a registered encounter
  checked on a packaged map. The remaining 20 have controller work but
  lack a full connection to the stage. The four map checks include one
  rematch. This count excludes older encounters such as Chill Penguin
  and Bosspider, minibosses, the Intro and the rest of the fortress forms.
- [Weapon selection](../player-weapon-testing.md) covers four Maverick
  weapons per game, **12/24 (50%)**. Busters, armor functions and secret
  moves are outside this count. Availability includes unfinished weapons.
- [Verified movies](../parity/verified-movies.json) has **zero entries**.
  No percentage of matching entire movies is inferred from component tests.
  Qualification requires identical X, camera, every visible and invisible
  actor and all other state at frame zero and every input, without external
  timing from the capture or runtime corrections.

## Work since the previous audit

### Ordinary enemies and the Intro

Commits `566a01fa`, `6ba68dd0`, `66a5dbe4` and `8421a792` cover the
three actor batches, semantic placement, named snapshot migration and
map checks. X1 Mole Borer edits terrain and has a separate breakup clock.
Slide Cannon and its base use independent movement. The X1 importer
separates the initial armor from its current pilot. X2 has
[placement mappings](../enemies/native/review/X2-SemanticPlacement.md).
X3 coverage includes Trapper's alarm, Notor Banger's support test and
recovery of older records. Retain generic idle for unresolved identities.
Check slot exhaustion, projectile order, moving supports, offscreen lifetime,
drops, sounds and linked effects against each actor's own review. Preserve
named-property migrations when regenerating levels.

The [Intro handoff](../parity/x1-intro/handoff.md) includes the seven
captures, 9,341 inputs and six joins. The continuous transfer-timed run
matched the fields measured across the seven segments. It relies on
supplied timing. The work includes pose and camera joins, highway traffic,
Crusher, Bee Blader, Bomb Been, Vile, rescue shots and Zero as an NPC.
Independent starts, the unassisted clock and invisible actors remain open.
Start with checkpoint 2 and the consumed carrier marker when the Intro
resumes. Road Attacker is still incomplete. Recheck falling geometry,
NPC velocity, graphics submission and audio. Compare graphics using
normal speed or consecutive frame steps with the matching video buffer.

### Bosses, attacks and room ownership

The Sandbox and its test host share optional content modules
(`eb0a804f`). The Demo retains its X1 dependency boundary.
`b77f20cb` added the 23 controllers and snapshot checks,
`4746cb8e` revised immunity, landing and lethal cues, and `9c3c2317`
added 22 integration studies. The existing exported events supply placement.
Controllers own native timers and weapon responses. A second generic
motion pass or immunity countdown can change the outcome on a transition.

| Encounter and source | What worked on packaged maps | Remaining evidence |
| --- | --- | --- |
| [Overdrive Ostrich](../bosses/review/X2-OverdriveOstrich.md), `0b35c632` | X2/07 CP2 rocket boarding and transfer, admission, HP fill, fight and removal. X2/12 CP0 skips the rocket and releases X after the rematch. | Full fortress route, timing and presentation. |
| [Blizzard Buffalo](../bosses/encounters/X3-BlizzardBuffalo.md), `3079c6ea` | X3/02 CP2 door, health, rush, grip, ice, beam, overlapping contacts and victory. A mid-rush save reproduced 113 observations. | Rematch teleporter, exact beam artwork, effect order and original replay. |
| [Blast Hornet](../bosses/encounters/X3-BlastHornet.md), `349fe82c` | X3/01 CP2 door, entry, health, dive and 46 restored observations, five shots, Gravity Well, tracker, bees, defeat and cleanup. | Stage 12 destination, special child response `$08 → $82`, palette flashes, effect pool and sheet aliases. |

Hornet's volley consumes the same byte as the next tracker delay.
Five attempts leave zero even when slots are full. Decrementing wraps it
to 255, so dispatch takes 256 updates. Without the prior volley it takes
30. The first entry update selects the animation without drawing it.
The next wing image is 1. Composite interrupted poses already contain
wings. The defeat update locks X before the fall. Landing starts the
30-update delay. The cleared-stage test at `$39:9C7F` branches to the
same `$39:A143` exit as completion, bypassing the fight.

The charged Frost Shield reads the projectile response separately from
manual contact damage. Interception consumes one slot and reports the
tracker or bee retirement once. A saber beam latches column 05 from its
accepted contact, preserving four-point pulses after the flash row takes
effect. Gravity Well applies four ordinary pulses or a charged drop with
six damage on floor impact. The ordinary route ran in the packaged smoke.
See the [technical findings](../bosses/review/X3-BlastHornet-details.md)
for the individual source paths and bounds.

### Next encounter and backlog

1. Resume [Gravity Beetle](../bosses/review/gravity-beetle/README.md).
   The source review, isolated draft, art recipe and export checksums are
   preserved. Finish the actor, player interaction, presentation, registry
   and test wiring before enabling it. Use the ordinary stage first.
2. Continue the remaining batch, respecting the distinctions between
   original stages and rematches. X1 has Armored Armadillo, Boomer
   Kuwanger, Flame Mammoth, Launch Octopus, Spark Mandrill, Sting
   Chameleon and Storm Eagle. X2 has Bubble Crab, Crystal Snail,
   Flame Stag, Magna Centipede, Morph Moth, Wheel Gator and Wire Sponge.
   X3 also has Crush Crawfish, Neon Tiger, Toxic Seahorse, Tunnel Rhino
   and Volt Catfish. Use the [X1](../bosses/X1.md), [X2](../bosses/X2.md)
   and [X3](../bosses/X3.md) inventories for other forms, fortress
   gates, alternate routes and minibosses.
3. Continue the weapon, enemy, level and physics tasks below. Add regressions
   for the first divergent rule and adjacent states. Admit verified movies
   to the automated set in the same change as their verification.

## Other systems and open work

- [Native music](../native-music-distribution.md), [loop analysis](../native-audio-loops.md)
  and [renaming](../native-audio-renames.md) cover distribution, loop
  trimming, source names and manifests. Keep the Demo limited to Penguin
  and required common assets. Precache before gameplay. Review missing
  action cues, mixing and loop continuity. [Direct playback](../native-audio-runtime-roadmap.md)
  is a future option.
- [Profiles](../player-profiles.md), [asset assemblies](../profile-asset-assemblies.md)
  and [configuration](../convar-policies-validation.json) cover mixed armor,
  capsules, chips, busters, strict X1 boot gating and startup selection.
  The Sandbox preserves explicit choices across map switches. Continue
  native checks for armor overlays, air and wall poses, charge levels,
  buster damage, Hadouken, Shoryuken, Z-Saber and directional Neon variants.
- The registered weapons are Shotgun Ice, Boomerang Cutter, Rolling Shield,
  Chameleon Sting, Spin Wheel, Strike Chain, Speed Burner, Crystal Hunter,
  Tornado Fang, Frost Shield, Gravity Well and Triad Thunder. Recheck X1/X3
  artwork, energy, charged attacks and enemy-specific reactions. The other
  Maverick weapons are Homing Torpedo, Electric Spark, Fire Wave, Storm
  Tornado, Bubble Splash, Silk Shot, Magnet Mine, Sonic Slicer, Parasitic
  Bomb, Ray Splasher, Spinning Blade and Acid Burst. Keep armor functions
  out of this inventory.
- [Proximity](../levels/entity-proximity-activation.md), [spatial triggers](../levels/native-spatial-triggers.md),
  [doors](../levels/native-boss-doors.md) and [reversible tiles](../levels/reversible-sprite-tiles.md)
  have source-specific rules. Check every actor's direction, one-shot
  retirement, clear flags and reset on respawn. Keep native placement bytes
  in the importer and expose meaningful properties on entities.
- [Event roots](../levels/native-event-handlers.md) cover 105 type-2
  selectors and 1,619 placements across 41 packages. A root can create a
  controller or simply return. Identify outstanding side effects, generate
  output stubs where needed, fill scripts and regenerate both binary and
  editable maps via [the level pipeline](../../tools/levels/regenerate_levels.py).
  [Level animation](../levels/native-level-animation.md) covers 341 palette
  placements and 172 game/program pairs, including the separate X2 stage
  07 controller. Preserve Gator's shake and scrolling. Direct tile transfers,
  campaign-dependent variants, breakable placements and freeze rules
  remain separate work.
- [I/O](../entity-io-runtime.md), [fault isolation](../entity-io-fault-isolation.md),
  [Lua](../scripting.md), [console](../developer-console.md), [input](../input-settings.md),
  [hotplug](../controller-hotplug.md), [pause](../native-pause-menus.md)
  and [layouts](../stage-layouts.md) have implementation notes. Retain
  cheat gating, God Mode, persistent inventory and per-profile unpause
  buffering. Administrator permissions and campaign or multiplayer replay
  policies remain future work.
- [Editor](../level-editor.md), [rendering](../editor-rendering.md) and
  [workflow checks](../editor-workflow-validation.json) cover editing tools,
  inspectors, projects, preview and the Sandbox bridge. Recheck hardware
  behavior on real displays and preserve the WinForms designer structure.
  Property documentation from XML comments and a portable shader language
  remain future features.
- [Physics](../physics.md), [movies](../physics-movies.md) and
  [scene comparison](../physics-scene-parity.md) cover bounded evidence.
  Recheck independent starts, controller scheduling, moving supports,
  camera and projectile origins. Keep game-specific differences scoped
  until cross-game comparisons justify sharing. Pending references include
  Iceless, Penguin, Moth, Catfish, Frost Shield and Tornado Fang. Preserve
  the opt-in design for Crystal Storage, Phantom Grab and encounter skips.

## Validation boundary

The [machine-readable receipt](encounter-validation-2026-12-19.json)
records the failing cases before the Hornet fixes and the final passing
runs. The focused set passed 490 tests. The Release **XSharp.Tests**
run passed **11,091 of 11,091** with zero skipped. Do not add the two
counts. This run did not repeat the entire multi-project and Python gate.
Release builds of LevelSandbox and Demo passed with zero warnings and
errors. The test project had three earlier analyzer warnings. The Sandbox
dependency list includes X1, X2 and X3 boss modules. Demo includes X1 only.

The four muted [LevelSmoke routes](../../tools/Test-Regressions.ps1) used
packaged levels without a runtime ROM. The Hornet run reached its first
battle update at 631, released Gravity Well at 1,171, spawned the tracker
at 2,339 and a bee at 2,405. The lethal hit came at 3,504, landing at
3,520 and one victory notification at 4,153. Buffalo notified once at
3,432. Frame numbers are local test counters. Controlled shots, God Mode
and seeded decisions exercise the routes. These tests do not measure
native input-only parity, pixel output or audible playback.

At the pause boundary the Gravity Beetle integration draft has only a
patch applicability check. Its tests are excluded from the totals above.
The seven pre-existing local stashes were left intact. They contain older
work in progress and are outside branch publication.
