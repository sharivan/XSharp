# Morph Moth common-enemy audit

This audit follows the imported X2 stage `01.xlevel`, pinned to USA ROM SHA-1
`637079014421563283CDED6AEAA0604597B2E33C`. Its 57 common-enemy placements
cover six actor types. Counts describe placement records, not the simultaneous
native object population. Pararoid S-38, bosses, capsules and other event classes
are outside this inventory. Work on the common enemies proceeds independently of
remaining miniboss fidelity work.

| Actor | Placements | Implemented correction | Remaining native work |
| --- | ---: | --- | --- |
| [Hanged Reploid](hanged-reploid-source.json) | 15 | Sway, warning, proximity release, silent initial fall, three-hop loop, native animation and 08/09 cues | Infection/aggressive branch, support/head/body receivers, chain allocation and native collision/weapon/drop services |
| [Pararoid V-1](pararoid-v1-source.json) | 8 | Four vertical arcs, half-pixel tracking, 25-update five-pixel charge, interrupted-arc restoration, native animation; removes invented player input lock | Native encounter trace, external carry at the borderline attack gate, culling, weapon/drop/effect services |
| [Pararoid R-5](pararoid-r5-source.json) | 19 | Native fall/jumps, subtype facing, pose attachment, forced-action pulses and escape; initial HP 5 and gravity 48/256 | Full terrain/overlap, weapon/drop services, custom-player attachment poses and native multiple-parasite mask order |
| [Disk Boy 08](disk-boy-source.json) | 6 | Native decision/wait/throw/hop, separate shield return/reassembly, own disc and nine fragments, damage/reflection and cues; DX9 replay passes | Exact native firing/protection context, special weapon opcodes, drop/collision/lag and global scheduling |
| [Cannon Driver](cannon-driver-source.json) | 1 | Subtype 0 starts at 10 HP; active subtypes 1/2 at 40 HP; contact damage 2 | Intro activation, independently scheduled heavy/light weapons and their projectiles, effects and full encounter trace |
| [Garakuta Robot](garakuta-robot-source.json) | 8 | Pursuit, 6/6/10-HP layers, returning pieces, debris and shared X2 damage/death sounds translated | Native terrain/weapon/drop/pool adapters and full-stage parity remain |

## Evidence and limits

The Hanged Reploid uninfected motion model matches all 1,013 captured native
records for position, speed, state, health, animation and cues, using captured
player X, native tick cadence and the imported solid map as inputs. It does not
establish full actor, camera, RNG or stage parity.

The Pararoid V-1 translation has eight source-derived motion/save-state checks.
Both actors pass actual DX9 imported-stage smoke checks, including 180-frame
save-state replay. The V-1 smoke exercises half-pixel flight and five-pixel
charges. A native checkpoint-3 approach attempt never reached an active V-1 and
is not treated as parity evidence.

R-5 now passes 16 focused motion/input/cleanup checks and a DX9 capture/escape
smoke, including 180-frame save-state replay. Its source controller matches all
375 updates from one native encounter using recorded helper-time player/overlap
contexts, two RNG returns and imported solid terrain. This does not establish
whole-engine overlap, global RNG or multi-parasite mask equivalence. The related
Garakuta pursuit capture retains 1,548 initialized samples at 6 HP for the next
translation; its split/rebuild branches have not been captured.

Disk Boy and Cannon Driver pass 11 and 14 selected integration checks. The
complete current suite reports 2,379 passed, 24 skipped
and 31 failures; all failure names match the pre-existing baseline. The suite is
not green. The new R-5 source/data spans were rehashed against the pinned ROM and matched. These checks do not certify any complete actor as 1:1.

The machine-readable inventory, source hashes, pending order and validation
boundary are in [morph-moth-stage-audit.json](morph-moth-stage-audit.json).
Control/animation data is embedded in the optional X2 content assembly; none of
these changes adds a runtime ROM dependency. The research records are also
copied to HunterBaseStudio `docs/research` for future reuse; this is documentation
synchronization, not an implemented editor integration.

## Garakuta controller integration

The resumed complete DX9 smoke passes damage cues, layered destruction, original
part frame selection, return/rebuild, cleanup, terminal death, audio precache and
180-update state replay including the engine RNG. The seven controller/debris
checks and existing shared-debris checks pass (51 tests). Native fixtures match
1,548 unbroken body records, 312 combat body updates and 71 piece records using
supplied original contexts. These are not complete actor or stage parity claims.
See [garakuta-robot-validation.md](garakuta-robot-validation.md) for the integration
scope and the assertion/diagnostic issues resolved on resumption. Earlier suite
counts above describe the previous R-5 milestone; the latest result is retained
in the machine-readable stage audit.

## Hanged Reploid damage zones

The surviving-head branch and red diagonal projectile are now translated from
the native dispatch, damage regions and animation events. Ordinary-input BizHawk
fixtures retain 733 active body and 570 active projectile records. See
[hanged-reploid-validation.md](hanged-reploid-validation.md) for supplied contexts,
checks and the remaining native adapters. Generic actors remain idle until review.

## Disk Boy integration

The body, shield and disc controls are enabled after their native-context fixtures
and actual DX9 encounter passed. The engine check covers player-shot reflection,
shield break/return, own disc poses, hop/landing, death fragments, cleanup,
unchanged precache and 180-update state/RNG/cue replay. The current suite has
2,497 passes, 24 skips and the same 25 existing failures. See
[disk-boy-validation.md](disk-boy-validation.md) for remaining host adapters.
Cannon Driver remains idle pending its own control review and passes the imported
stage idle check for 240 updates.

## Cannon Driver conditional native fixtures

The standalone active body matches 917 native-context records and all 23 heavy
allocations/cues after a corridor-preserving no-clip approach and complete S-38
chassis/parts/head teardown. The heavy projectile matches 620 initialized
records; the explicitly selected light branch matches 2,555 initialized records
and the coupled body. Destruction matches 176 records and its RNG/effect/audio/
draw requests. A separate heavy/movement-selector experiment matches 901 active
body records and 13 successful heavy allocations/cues.

The ordinary subtypes do not enable light fire or pursuit by default. These
experiments use recorded helper contexts and explicit selector writes; they do
not establish normal-input traversal, global RNG or complete stage/runtime
parity. Cannon Driver remains idle until the introductory variant and complete
engine bridge are reviewed. See [cannon-driver-validation.md](cannon-driver-validation.md)
for the exact comparisons, hashes, control writes and remaining boundaries.

The introductory subtype now also matches 441 control records from native New
Game, and the health-drop decoder matches all 256 controlled RNG outcomes. Its
eight introductory pieces match 547 native records and pass isolated DX9,
precache, cleanup and snapshot tests in unlimited/native-slot modes. The body
remains idle pending the complete projectile/effect/terrain/receiver bridge.


Cannon Driver heavy-projectile component: native receiver class14 and its normal/
dash reflection, one-HP charged-shot death, flight/explosion contact4/2 and
colliders are now integrated. Three intro projectiles match125 conditional native
records; DX9 unlimited/native-slot runs pass lifecycle, capacity/reuse, cache and
75-update owner/audio/RNG saved-state replay. The main body remains idle pending
the remaining bridge. See cannon-driver-validation.md for source and limits.


Cannon Driver light-projectile component: the quarter-heading controller now has
an engine adapter with no player-weapon receiver, contact2, deferred impact and
20-update hidden slot retention. The existing2,555 conditional native records
also verify helper invocation order. DX9 unlimited/native-slot tests pass source
slot reuse, cache and180-update owner/audio/RNG state replay. The body remains
idle; this does not enable light firing in ordinary native subtype1/2.


Active Cannon Driver subtypes1/2 are now connected to the reviewed body, separate
projectiles,175-update death and final health-drop row. Default no-op light
selectors are preserved. DX9 unlimited/native-slot checks pass both active
subtypes, buster3/5/8, separate cull/drop, retained HP, cache and coupled active/
death owner/audio/RNG saved-state replay. Factory-referenced owners fix the
value-copy count divergence found by the coupled replay. Matching-bank common
audio profiles retain source23/26 variants. Intro0 remains explicitly idle until
its scene/floor/ambient bridge is complete. Current selected148/full2595-pass,
8-skip/25-existing-failure results and parity boundaries are detailed in
cannon-driver-validation.md.


Cannon Driver ambient component:108 native lifetimes/2,700 records, global0A
VRAM stream and OBJ palette2 identified;149 complete opaque RGB5 screenshot
matches validate selected smoke graphics/colors. DX9 unlimited/native-slot
lifecycle/cache/replay checks pass. The intro scene signal is published by the
bike's own0FE0 position test, not player proximity; the original publisher/floor
bridge remains pending and introductory subtype0 stays idle.
