# Active goal and parallel-request status, 2026-12-11

Baseline inspected: local master `bb4ab207`. This is a status audit, not a claim
that every historical request has complete original-game parity. Implemented
means working infrastructure or a functional controller with the stated tests;
partial means the full requested scope still has missing behavior or evidence.
The animation milestone and requested Penguin begin comparison are complete with the precision limits below; the full goal remains active.

For the later actor reviews, weapon roster and packaged boss tests see the
[December 19 handoff](goal-status-2026-12-19.md). Counts below are historical.

## Baseline evidence

- The complete baseline gate passed: 7,977 managed cases across nine projects,
  231 Python cases, no failures or skips. Source:
  [Missile validation](../enemies/native/missile-controller-validation.json).
- Editor self-test passed 198 catalog entries and its existing workflows.
- Debug/Release x64 Sandbox, Release Demo and Debug editor built without warnings/errors.
- Bounded Iceless replay retains Y/VX/VY/HP/RNG for 418 inputs and X through318.
  Camera and later X are explicitly outside that established contract.
- Historical coverage inventory: 90 named receipts, 509 managed test files;
  33 receipts partially mapped to inspected assertions, 54 pending review,
  three stale reviews. Green tests do not establish coverage of every old claim.
- `master`, `feature/new-enemies`, `feature/physics` and `feature/player-armors`
  were synchronized at the baseline. Work remains local; no push is authorized.

## Main goal requirements

| Requirement | Status | Evidence and work still required |
| --- | --- | --- |
| Repair failing tests and synchronize player-armors/master | Implemented at baseline | Complete gate above and matching branch heads; future changes still require regression checks. |
| Compact native audio, aliases and single musical loops | Implemented with documented precision limits | AudioExtractor sequence analysis, shared clips, FLAC/WAV/MP3, loop manifests and ignored regenerable assets. Musical grid boundaries do not certify identical DSP/echo state. See `native-audio-loops.md` and audio tests. |
| Penguin Demo contains only required source-game audio/assets | Implemented | XSharpDemo project restricts native audio to X1 and declared music; optional X2/X3 packages belong to Sandbox. Packaging checks cover the dependency boundary. |
| Source-inspired inputs/outputs | Partial | Entity inputs/outputs, context, delayed dispatch, special targets, logic entities and tolerant error isolation exist. Full equivalence with every Source entity/rule is not established. |
| Common and X1/X2/X3/custom player/buster/audio profiles | Implemented foundation; native precision partial | Shared base profiles, per-game data/assets, startup/convar selection and save state are present. Per-action graphics, damage and source timing retain individual limits. |
| Mixed armor parts and X3 normal/enhanced equipment | Implemented; exact presentation/behavior partial | Mixed loadouts, boots/arms/body/head actions, chips and source controllers exist. Every pose/equipment combination has not been certified against original PPU output. |
| Strict X1 dash unlocked by boots | Implemented/configurable | Strict player profile and host launch presets; changing a Sandbox level preserves explicit profiles. |
| X3 ordinary buster | Implemented | NativeX3Buster, native damage/art/trail sources and regressions; no blanket certification of all targets/poses. |
| Neon and Saber Neon nuances/options | Implemented with bounded comparisons | Per-game/direction convars, press/release/pre-dash handling and source traces; complete all-context parity remains broader work. |
| Armor ownership through startup/console | Implemented | Armor convars/environment bridge and Sandbox support. |
| Proximity spawn/respawn, sides and one-shot events | Partial | Native event-activation source, semantic placement mappings and existing entity properties are reused. Exact behavior of every unreviewed actor is not certified. |
| All native triggers that execute additional actions | Raw roots inventoried; semantic census/integration pending |105 revision-pinned type2 roots and1,619 placements across41 maps are retained. Dynamic-property and known special emitters are handled; a complete three-game action inventory with generated no-op outputs and filled scripts is not present. |
| Original animated map tiles and palettes | Partial; implemented source palette mechanism in this round |341 placements/172 unique palette programs across36 stages (340 common small33 plus one stage07 controller), prepared env_palette_animation, native durations/loops and binary/editable regeneration. Separate direct-VRAM effects, campaign variants and precision freeze/transfer gates remain open. |
| Environment variables linked to convars | Implemented | Shared XSHARP_CVAR bridge plus declared host/equipment/weapon startup options; archived preferences and launch overrides have separate policies. |
| Regenerable binary and editable maps | Implemented pipeline; content coverage partial | `tools/levels/regenerate_levels.py`, per-level hooks, project compilation, freshness/ownership manifests and ROMExporter. Missing native behaviors still need to be added to that pipeline. |
| Native subid translated into meaningful entity properties | Partial | Reviewed factories/capsules/emitters expose named behavior. Unreviewed extracted records still retain compatibility metadata; every native byte has not been semantically decoded. |
| All special weapons of the trilogy | Partial | Functional ordinary/charged Spin Wheel, Strike Chain, Speed Burner, Crystal Hunter and Tornado Fang. Remaining weapon gameplay cannot be inferred from menu/inventory entries. |
| All common enemies/objects adapted from original code | Partial | Original104-entry conversion ledger:26 source-derived actors (25 manual adaptations,1 generated),0 complete native certifications. Separate idle inventory:51 remaining types/variants. Scope/counts differ. Vehicles, elevators, helper effects and legacy actors retain their own gaps. |
| All remaining bosses | Pending substantial implementation | X1 has functional Penguin/Bosspider/Jedi Sigma content plus many stubs; optional X2/X3 boss modules register no bosses. Class names alone are not implementations. |
| Physics calibrated against original movies | Partial | Reviewed strict-profile clips and regressions exist. Gap Jumps, Stag Final Climb, Gator Capsule, Iceless and full-scene/RNG/camera parity are not all complete. |
| Prefer retained ROM/source research; document reusable discoveries | Implemented workflow, incomplete research | Revision-pinned source/data/extraction tools and receipts are retained. New work uses static evidence first; no new BizHawk session was needed for the last controller milestones. |

## Parallel requests

| Request/group | Status | Evidence or remaining boundary |
| --- | --- | --- |
| Ride Armor and Armor Soldier boarding, combat, sound and presentation | Functional implementation; original replay polish pending | Optional X1 object/enemy controllers and source receipts. Full user movie/PPU certification is not complete. Vile's separate armor fight remains a boss task. |
| Native enemy/object action sounds, naming and matching manifests | Partial | Reviewed actions use named native clips and regeneration catalog. All remaining actors/actions have not been reviewed. |
| Audio format/manifest playback, loop endpoints, precache and cancellation regressions | Implemented with bounded tests | Native audio regression suites; corrected capsule themes and prepared asset enforcement. Every track's subjective/experimental loop is not certified. |
| Buster charge color/volume/fade options | Implemented | Per-profile charge stages and persistent sound options; default volume reduced and longer fade retained. |
| Weapon muzzle positions, palettes, icons, cycling and charge-preserving selection | Implemented for current weapon controllers; further weapons pending | Gameplay regression/source receipts. New weapons require their own admission, pose, damage and palette review. |
| Crystal Hunter freeze/resistance/captured appearance | Functional implementation; exact native/glitch work partial | Native normal/charged controllers and source regression. CSG option remains future work; no claim of full glitch compatibility. |
| func_breakable and weapon/armor interactions | Implemented generic entity; native map coverage partial | Configurable accepted attacks, rejection behavior and X2 regeneration hook. Complete X1/X2/X3 breakable census and missing weapons remain work. |
| Hadouken, Shoryuken and Z-Saber | Implemented; source-specific precision partial | Actions, ownership/startup controls, direction/damage/recovery and Neon regressions exist; all target/pose interactions still need their own evidence. |
| Generic extracted actors remain idle until their native review | Implemented policy | Runtime inventory and lifecycle tests;51 types/variants currently held idle. |
| Document discoveries and synchronize reusable research | Partial | XSharp source receipts/tool APIs are maintained. HunterBaseStudio runtime integration is not established by those mirrors; revalidate its checkout before claiming synchronization. MegaEDXCore remains the exporter dependency. |
| ROM-independent runtime levels, embedded Lua and removal of PenguinLevel | Implemented | Packaged level loader, scripts/dialogues/assets, Penguin Lua example and runtime/editable export. |
| GameManager collection/equipment/session state | Implemented foundation | SessionContext/campaign/demo managers track ownership, sub-tanks and persistent items. A complete finished campaign or multiplayer authority model is not implemented. |
| Capsules, celebration, music and conditional visibility | X1/X3 implemented; X2 partial | One configurable func_capsule, dialogue entities and source controllers. X2 device-free components/art exist, complete scene adapter pending. |
| Localized file/plain-text dialogue entities | Implemented foundation | Configurable dialogue source, language resolution and US-English fallback. Translation content is separate. |
| Pause menus, entity layouts, responsive presentation and extension page | Implemented; detailed parity partial | Native X1/X2/X3 profiles, stage/layout entities, per-game source timings and wide/portrait fixtures. Zero gameplay remains deliberately disabled. |
| Pause cancels effects, ducks/restores stage music and buffers held commands | Implemented with bounded source/capture checks | Pause audio/input tests, Gator transition traces and restore-workload fixtures. All original contexts are not certified. |
| Side-menu cursor/arm-raise confirmation sounds | Implemented | Commit9588baab;7 focused cases and6 complete D3D11/OpenGL profile cases revalidated by the complete baseline gate. |
| Sub-tank display, charge/use and persistent collected items | Implemented foundation | SubTanks.cs, GameManager ownership and native menu reserve-transfer fixtures. Complete original item/capsule behavior is broader content work. |
| Gamepad hotplug notices in console and game | Implemented adapter/tests | Shared discovery on DX9/DX11/OpenGL; every physical controller/driver combination is not certified. |
| Keyboard/pad binds, optional automatic layouts and input settings page | Implemented | Persistent binds/configuration, input settings and shared device provider. |
| GodMode, convar synchronization, boss-door invincibility and abyss recovery | Implemented with tests | Persistent GodMode and map-supported recovery, camera anchor, NoClip separation and optional snapshot envelope. |
| Cheat gating for noclip/loadstate, Sandbox/Demo defaults | Implemented | Console policy/startup tests; future campaign/server administrator restrictions remain explicitly deferred. |
| Persistent console history, history convars and dock state | Implemented | Console preference/configuration code and regressions. |
| Frame advance and bindable extra shortcuts | Implemented | Pause/Break toggle and advance bindings through the shared input system. |
| Gator platform arrow and offscreen lifecycle | Corrections implemented; thrusters pending | Source flip mapping and lifecycle use existing properties. Opposite-side native propulsor helpers remain unported. |
| Moving-solid support/jump, ladders, slopes and left/right wall-stop regressions | Bounded corrections implemented; universal native parity pending | Source clips and automatic physics checks. Each unreviewed moving-object interaction still needs verification. |
| X1/X3 spawn/checkpoint anomalies | Bounded fixes/source mappings implemented; complete stage certification pending | Checkpoint import/source and strict-profile regressions; not all native cutscenes/spawn paths are ported. |
| VSync off default, fixed logical clock, DX9/DX11/GL settings/device selection | Implemented, runtime/performance limits retained | SDL configuration/driver fixes, backend tests and no-hidden-catch-up scheduler. All hardware/refresh-rate workloads are not certified. |
| Fade/brightness renderer slowdown | GPU path correction implemented | Commitea004e26 removes scene readbacks for native brightness/fades; D3D11/OpenGL complete-host tests pass. Sustained FPS on every user's device remains distinct from those assertions. |
| Release native-SDL build when pwsh is absent | Implemented | Commitdcdc0a28 and source/build tests. Old receipt's coverage review still needs reconciliation. |
| Editor metadata/checkpoints/camera locks/background previews/connections | Implemented | Production WinForms/Direct2D workflows and self-test; source-native extra trigger actions remain separate. |
| Editor palettes/tilesets/tilemaps/blocks/scenes/layers | Implemented editing foundation | Resource/layer dialogs, native priority planes and hardware viewports. Runtime animated-resource preview is not yet implemented. |
| Editor Pan/Move/copy-paste underlay/shortcuts/duplication/bounds resizing | Implemented | Pasted-underlay and configurable-bounds regression receipts;198-entry workflow smoke passes. |
| Editor recent files/window state/designer/property/output dropdowns | Implemented | WinForms designer compatibility, typed default/bold inspector, flags, editable choices, tolerant diagnostics/output pane. |
| Editor audio pickers/previews and run-in-Sandbox | Implemented | Music/entity selectors and actual muted Sandbox launch checks; authored project preserved. |
| Complete automatic protection of all historical manual validation | Pending |54 named receipts still lack assertion review;3 reviews are stale. Existing passing tests must not be reported as total historical coverage. |
| Full console lag/scheduler/entity-list precision option | Partial foundation | Optional object budgets and native tasks exist; not a complete cycle-accurate SNES scheduler. Accurate player physics remains independent of this optional policy. |
| env_shake and moving Gator background | Functional source-derived implementation in this round | Configurable stepped shake and independent scroll/parallax entities; Gator parameters come from03:EA4B. Full snapshot continuation passes DX9/D3D11/OpenGL. Global native RNG/task/transfer ordering remains broader work. |
| Penguin camera/player rendering tremor | Repaired and broad gate passed | Six real D3D11/OpenGL walk/dash/jump regressions first failed, then passed after coherent completed-update presentation; all166 renderer cases and the complete shared gate passed. Native Snes9x reference retained; all original camera boundaries are not certified. |
| All-game weapon inventory in a scrolling native pause list | Pending | Native menus and implemented weapon subsets exist; full mixed-game scrolling presentation is not complete. |
| Future shader language, CSG/Phantom Grab and boss/miniboss skips | Deferred requirements | Preserve as future work; request original movies when implementing the relevant glitches. |
| Sigma Fortress ExecutionEngineException | Deferred at user's request | Await a reproducible Sandbox movie if it recurs; no claim of a verified crash repair. |
| Mole Borer review started immediately before reprioritization | Pending | Read-only extraction identifies60 HP, dual receiver regions, terrain excavation and staged breakup. No active controller change was made or counted complete. |

## Work performed after this audit began

- Decoded the three small33 palette interpreters, their per-game headers,
  color banks, activation bounds and relative loops. Source byte spans, ROM/core
  provenance and reduced consecutive fixtures are retained.
- Added reusable env_palette_animation, env_background_scroll and env_shake.
  Gator's background advances one pixel/update, samples the previous camera Y
  at half scale, and requests the native randomized32..63-update tremor every64
  logic updates before X3840. Foreground-only shake leaves background/HUD intact.
- Regenerated and validated all41 runtime maps and their editable counterparts.
  Source palette placements/resources and Gator controller presence are checked
  by the repeatable extraction script. Final regeneration validated all41 maps;
  the final converter/package/editable-file manifests match. The complete shared
  gate passed.
- Repaired fractional vector/fixed serialization in the exporter. A0.5 parallax
  value previously became0. Added a failing-then-passing round-trip regression.
- Removed unnecessary exclusive/write access when MegaEDX reads the source ROM;
  shared read-only imports have their own regression.
- Reproduced Penguin's stale-camera drawing in both SDL backends, retained a
  fresh Snes9x reference, and repaired early-physics presentation without changing
  movement or collision constants. The full shared gate checks older contracts.

## Previous animation milestone

- Complete shared gate:8,002 managed tests across nine projects and232 Python
  tests; no failures or skips. Renderer166, core7,343. The bounded Iceless
  production replay retained its existing contract.
- Final focused exporter/animation rerun:15 passed after removing an unused
  test-data argument. Sandbox Debug/Release, Demo Release, editor Debug and
  LevelSmoke Debug builds passed; editor workflow self-test passed201 entries.
- Regeneration and final converter/package/editable-file hash verification
  passed for all41 maps.36 runtime maps contain new palette placements/resources.
- MegaEDX research is synchronized byte-for-byte to HunterBaseStudio's research
  branch, local commit `f04b2d1`. Its tests:71 passed,3 optional local-ROM cases
  not executed,0 failed. Runtime Studio animation integration is separate.
- Current coverage inventory:92 receipts and513 test files;35 receipts partially
  mapped,54 pending and3 stale. Historical coverage is still incomplete.
- Evidence: [palette/Gator validation](../parity/native-level-animation/validation.json)
  and [Penguin presentation validation](../parity/x1-camera-presentation/validation.json).

## Follow-up: stage07 palette and event-root inventory

The next palette port belongs to X2/07, not Stag. The retained Stag movie records
stage04; the first working name was corrected without changing historical replay
measurements. Source03:F55D uses program21 with separate active/presence ranges,
left rearm and right permanent completion. It is imported using existing entity
respawn policy and optional palette configuration, with no new snapshot fields.
The three complete DX9/D3D11/OpenGL component cases passed, including natural
column admission, all three color frames and80-update full snapshot continuation.
The complete shared gate passed8,014 managed tests and240 Python tests with no failures or skips. All169 renderer cases passed. Bounded Iceless invariants remain intact. All41 editable manifests, package hashes and final converter hashes match. Demo/Sandbox Release and the editor build passed; editor workflow self-test passed201 entries. HunterBaseStudio metadata is synchronized at75b0c7e. See `../parity/native-level-animation/x2-stage07-validation.json` for scope and evidence.

The refreshed inventory has93 receipts and514 managed test files:36 receipts
partially mapped,54 pending and3 stale. Existing uncovered history is preserved.

The standalone event-root extractor retains105 selectors and1,619 placements
across41 maps. This is a raw source inventory, with semantic review explicitly
pending; it does not complete extra Trigger outputs/scripts. The tool/data/docs
are committed locally as `c2eb66c1`.

The requested991-input `Penguin Stage (begin).bk2` comparison was performed next using the exact X1 USA Rev1 ROM and recorded BSNESv115+ core. Its complete native trace is retained. The bounded gameplay comparison found the first Y difference at271, RNG at216, camera at381, stored velocity at398 and HP at413. The127 held pre-spawn updates and teleport require a separate initial-state adapter. After one-time alignment at158,112 of833 input results have exact position and velocity; this is not a whole-movie fidelity percentage. See [Penguin begin results](../parity/penguin-stage-begin/README.md).

The comparator rejects unsupported pre-spawn state and supports explicitly declared suffix ranges. Eight audit tests and four retained-contract tests are included in the123-case passing parity suite. Exact evidence bytes are preserved across Git checkouts and checked against pinned hashes. Actual production replay repeated identically across834 states, the confirmed prefixes are now in the shared runner, and bounded Iceless invariants still pass. No gameplay physics was modified by this diagnostic. The rest of the full main goal remains active.

After this diagnostic, the inventory has94 receipts and514 managed test files:
37 partially mapped receipts,54 pending and3 stale. The historical gaps remain.

## Penguin begin: native slope contact follow-up

The first ground-contact discrepancy is repaired from X1 USA1.0/Rev1 source.
All1,026 retained source bytes and the six default collision/checkpoint/event
resources agree across those revisions. The native one-based center-foot sample,
integer Y rounding and non-blocking slope side handlers are preserved. At the
user's request this is now the shared player-physics default, inherited by common,
custom and all three game profiles; source certification is still X1-specific.

The new default initially failed six of seven new cross-profile assertions before
being enabled. The final45 focused contact/source/shape cases pass, including
walking over the same native slope clip under common/custom/X1/X2/X3 and strict
X1. Independent movement-input release delays remain profile-specific. The first
production position difference moves from271 to381;222 of833 input results now
have exact X/Y/VX/VY (26.6506602641% of the explicit159..991 suffix). This is not a
whole-movie fidelity percentage. RNG216, camera381, velocity398 and HP413 still
differ; startup and native actor/event initialization remain incomplete.

The381 contact diagnostic identifies two prematurely regenerated solid Axe Max logs, while the
original WRAM shows those movable logs retired at338 with HP80. The base survives; at381 the native replacement is only initializing at its
base height. The engine actor trace confirms rapid destruction/replacement.
The cause in damage/contact/regeneration is under investigation; the creation-time
Invincible flag is cleared by Sprite.OnSpawn and is not an established cause.

MegaEDX and HunterBaseStudio expose the same11 named research symbols for the two
USA revisions. Studio local commitd2b344b has72 passing tests,3 optional-ROM cases
not run,0 failures; runtime animation/physics integration there remains separate.
All41 regenerated editable ownership manifests and package/converter hashes have
been verified. The complete shared gate passed8,059 managed and255 Python tests, with0 failures
and0 skips, after adopting the global default. All169 renderer cases and both
production replay contracts passed. The final Penguin CSV repeats identically
across834 states. Demo/Sandbox Release builds passed with0 warnings/errors.
The earlier strict-only gate was interrupted during renderer testing and is not
recorded as a complete passing run.

After resolving `Penguin Stage (begin).bk2`, follow the exact user-requested order:
entering the cave, capsule, post capsule, ride armor, ending, then Penguin Fight.
See [the source/evidence and explicit queue](../parity/penguin-stage-begin/slope-fix/README.md).
These follow-up movies have not yet been certified.

The refreshed coverage inventory has95 receipts and517 managed test files:
38 partially mapped receipts,54 pending and3 stale. Historical gaps remain.

All three parity hosts now set output-only host mute at channel construction,
before music/level startup. The X1 host asserts all eight outputs remain muted
after initialization and every compared update; the repaired production CSV is
byte-identical across all834 states. Logical channel volume alone was inadequate
because cue playback can restore it. User audio configuration remains intact.

## Penguin begin: Ray Bit admission and drop RNG follow-up

The first RNG discrepancy moved from216 to420. Ray Bit now enters through the
existing native camera-column scanner, checks completed player shots in its
actor pass under player-first physics, and uses the reviewed X1 item-drop
selector with one RNG draw before allocation. Explicit damage APIs remain
compatible. The selector is shared with Amenhopper, whose reviewed bands and
exhaustive cases remain protected. All five Penguin placements are exported as
`enemy_raybit` with semantic admission/reentry properties, without id/subid.

The actual muted replay protects native Ray Bit admission/lifecycle, masked HP,
controller phase, facing and8.8 coordinates200..220, as well as the previous
motion159..380, stored velocity397, camera380 and HP412 bounds. Its RNG guard now
extends through419. The first position/camera difference381, velocity398 and HP413
remain. Exact motion is still222/833 input results; startup is still separately
aligned and full movie/scene parity is not established. Axe Max's prematurely
regenerated solid logs are the next known motion discrepancy.

All7,412 Core tests passed with all three supported ROM references available,
without failures/skips. Both Ray Bit complete-host slot modes passed, including
40 resumed updates. The139 parity-tool and31 regeneration-tool cases passed;
Demo/Sandbox Release builds passed with0 warnings/errors. Bounded Iceless and
Penguin production contracts passed with all audio outputs muted. This milestone
does not claim a new complete169-case renderer or complete shared-gate run.

All41 runtime/editable maps were regenerated through the shared importer. Their
generated ownership manifests, editable files, final converter identity, runtime
packages and catalog hashes were verified, including the Penguin demo alias.
Editable snapshots are under `XSharp.LevelSandbox/Assets/LevelSources`; unrelated
user-authored projects are preserved.

Eight revision-specific research symbols and160 source bytes per USA revision
are embedded in MegaEDX and synchronized byte-for-byte to HunterBaseStudio.
Studio local commite43a913 exposes metadata only;73 tests passed and3 optional
ROM cases were not run. No runtime Studio controller or replay integration is
claimed. Source/catalog and bounded results are recorded in
[the Ray Bit receipt](../parity/penguin-stage-begin/raybit-fix/validation.json).

The refreshed inventory has96 receipts and519 managed test files:39 receipts
partially mapped,54 pending and3 stale. Historical coverage gaps remain explicit.
All automated XSharp parity playback remains output-muted from channel creation;
logical cue volume changes cannot unmute it, and user audio settings are intact.

## Penguin begin: Axe Max native controller and graphics

Axe Max now uses source-derived action and regeneration clocks rather than the
old approximate delays. Its body has native8 HP/contact3, row3 weapon resistance,
and no item-drop selection on death. Rising replacement logs accept weapons and
preserve damage when reaching their sixteenth movement update. The original
14-image OAM atlas and six animation scripts replace manual crops; editor
previews use the same source selectors. Both native placements in Penguin are
semantic `enemy_axe_max` entities using the existing camera-column admission.
All41 runtime/editable maps were regenerated and ownership/package/converter
hashes verified. Runtime entities do not acquire packed native id/subid fields.

The unassisted muted production comparison moves the first position/camera
difference from381 to404 and stored velocity from398 to405. Exact motion covers
245 of833 compared input results159..991 (29.4117647059% of this suffix), with a
separately aligned initial state. This is not whole-movie or complete-scene
fidelity. Native admission292/293 and action clocks293..364 are protected;
regeneration is certified only through336 and body HP through338. Child contact
already differs at337, body HP at339, and body death is370 versus native365.
The remaining404 motion difference involves a solid log, following different
ordinary-buster placement/contact timing. No per-frame correction is applied.

Seven revision-specific source spans and1,378 bytes per USA revision are retained
in MegaEDX. HunterBaseStudio commit6a1aa2f exposes the identical research catalog
and revision-aware addresses; it does not implement a Studio controller/replay.
See [the source port and its limits](../enemies/native/axemax-controller.md) and
[its receipt](../parity/penguin-stage-begin/axemax-fix/validation.json).


The final shared validation completed in phases:8,089 managed and272 Python
cases passed, with0 failures/skips in the completed phases. The original runner
stopped on a stale hash in the new evidence receipt; the reviewed annotation
was repinned and the affected Python phases and both production replays rerun.
A parallel replay build hit an intermediate-file lock; its sequential retry
passed. These attempts remain recorded rather than being described as a single
clean runner invocation. Final Penguin motion CSV is byte-identical to the
retained comparison; the report records the final binaries. Demo/Sandbox
Release builds passed without warnings/errors. Coverage inventory:97 receipts,
524 managed test files,40 partially mapped receipts,54 pending and3 stale.

## Penguin begin: ordinary X1 normal-shot follow-up

The normal-shot adapter now initializes from integer completed player XY and the
captured native gun attachment, without moving/accelerating on that first update.
X1 profiles integrate acceleration/displacement before the stored velocity cap:
6.25 pixels of displacement with stored speed6. Other profiles and existing
dash/reflection integration policies remain unchanged. An intermediate speed-only
fix regressed the RNG guard at215; native initialization was then repaired and
the419 guard preserved, rather than weakened.

The final muted replay preserves motion159..403, camera403, HP412 and RNG419.
Velocity now matches through405, with the first difference406; position first
differs at404. Two normal projectiles match all22 pre-impact X/Y/VX/VY states
200..210. Exact X motion remains245/833 input results,29.4117647059% of that
explicit suffix, not whole-movie or scene fidelity. Full03 still damages Axe Max
early at339; native body death365 now compares with engine371. Regeneration
first differs at337. These unverified contacts remain open.

The reusable MegaEDX catalog retains1,325 source/data bytes, nine scripts and
eight named symbols restricted to the verified USA1.0 addresses. HunterBaseStudio
commitbcf1d40 embeds the identical catalog and exposes those symbols only for
USA1.0. Its75 tests passed, with3 optional-ROM cases not run; no Studio controller
or replay integration is claimed. See [the normal-shot research](../parity/x1-basic-buster.md)
and [the bounded receipt](../parity/penguin-stage-begin/basic-buster-fix/validation.json).

Final validation for this follow-up:7,434 Core and50 Physics cases passed with
no failures/skips;152 parity-tool and4 inventory cases passed. Both existing
production movie contracts passed with all outputs muted. Demo/Sandbox Release
builds passed with0 warnings/errors in isolated output directories, because the
user's running Demo blocked normal Release DLL replacement. The running process
was preserved; normal Demo output installation is still pending. This follow-up
did not repeat the earlier full renderer/shared gate. Coverage inventory:98
receipts,526 managed test files,41 partially mapped,54 pending and3 stale.

## Remaining work and historical boundaries

The main goal remains active. The requested Penguin begin comparison has identified
additional calibration work. The direct tile-pixel/stage-effect census,
native world/freeze/transfer-policy integration and the other incomplete rows
above remain open. These deliveries do not complete all native
triggers, enemies, bosses, weapons, animation effects or original-movie parity.

Earlier disk/cache cleanup and arras relocation are outside this XSharp audit;
their current filesystem result has not been re-audited here. Earlier remote
pushes/releases also are not re-certified from local commits; the active goal
explicitly requests local commits/merges without push.
