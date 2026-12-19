# Active armor investigation and requested follow-ups

Future graphics architecture: provide a universal shader language translated to
each supported graphics API. See [the recorded requirement and boundaries](shader-portability.md).
This does not replace the active weapon/armor work or claim a shader compiler exists.

Neon Jump configuration: [five default-enabled simulation convars](../physics/neon-jump-options.md).
Future opt-in CSG/Phantom Grab/Magna Quartz/Armadillo skip requirements are
recorded in [optional native glitches](optional-native-glitches.md); request the
user's original-game movies when each investigation begins.

Weapon implementation priorities were updated on2026-12-04: start with X2
Spin Wheel, Strike Chain, Speed Burner and Crystal Hunter, then the requested
X3/X1 weapons in [player-weapons.md](player-weapons.md). Electric Spark research
is deferred after that list. These priorities do not shrink the broader goal.

## Native weapon costs and Strike Chain (2026-12-04)

The common source routines confirm no X1 armor discount, X2/X3 helmet-only
additional charge discounts and head+body base discounts. Full armor is not
required. Commit `eced68fa` corrects Spin Wheel's total charged price and adds
opt-in definition arithmetic, source receipts and equipment/admission tests.
See [energy policy](../player-weapon-energy.md).

Strike Chain is now registered from optional X2 assets with native ordinary and
charged controllers, rope links, pulling, item attachment/collection, damage,
resource debits and sounds. Both muted hosted allocation modes pass including
full-state/BK2 continuation and no late asset loads. The full suite passes6,556
tests with34 existing skips; the final42 focused controller/energy cases pass.
See [the retained sources and validation boundary](../parity/x2-strike-chain/README.md).
Speed Burner's ordinary/charged controllers are now implemented on the weapon
branch. Both muted hosted allocation modes passed enemy/terrain contact,
charged animation,80-update full-state/BK2 continuation and no late assets.
The small06 dry trail is integrated with its resident sprite25 atlas, five RNG
draws and32-update lifetime; a recorded original reference matches154 actor
updates exactly in the portable controller. Submerged plumes and independent
large31 vapor are now integrated;60 plume updates and400 vapor records match
the original, and both muted hosted allocation modes pass wet save/movie
continuation. The large-pool failure check preserves scatter RNG. Complete
native recovery and global waterline adapters remain pending. See
[the source receipts and exact limits](../parity/x2-speed-burner/README.md).
Crystal Hunter now has its extracted16-frame/six-script atlas, ordinary capture,
solid/falling crystals, dash shatter/fragments and charged gameplay time gate.
Capture eligibility is explicit: four reviewed small receivers use row1, while
five reviewed incompatible receivers use native reflection80. Free shots never
form blocks. All6612 engine tests pass with34 existing skips, including24 focused
Crystal Hunter/receiver cases;91 extractor and60 audio tests pass. Both muted
host allocation modes pass capture/shatter and active-clock save/BK2 continuation.
The charged HDMA builder now matches both224-word native buffers for all180
transition updates. DX9 applies these rows to separate foreground priority
passes through an initialization-time compiled shader, leaving sprites/BG2/HUD
unchanged. Native Right-held evidence verifies the player/camera hold during
this transition. The full engine suite passes6620 tests with34 existing skips;
all91 extractor tests pass. Direct3D11/OpenGL now have accelerated strip
composition with no image readback; all71 renderer tests and the complete muted
weapon fixture on all three backends pass. Exact native
PPU/OAM publication, response rows, terrain, drop/fragment allocation order and
full original captures remain pending. See
[retained source and validation limits](../parity/x2-crystal-hunter/README.md).
Original-game full movie
parity, exact terrain probes/gun pose bindings and other broader goal items
remain open; this milestone does not complete or pause that goal.

## Latest validated capsule and console follow-ups (2026-12-02)

Hyper Chip world integration now uses the hidden inventory/health admission,
native stage0A position/camera, messages46/14 and walkout. The parent skips the
outgoing overlay at13:C3B4. The end of every capsule beam restores the player's
own palette at13:C394; a complete enhanced X3 set selects native gold01B8 for
buster/Hyper Charge. All optional X3 palette resources are prepared at loading.
The exporter/pipeline regenerated X3/10 as both runtime and editable assets.
See `docs/parity/x3-hyper-chip.md` and `x3-hyper-chip-world-host.json` for exact
validation and scope. Older statements that the Hyper Chip world program and
gold palette are pending refer to the preceding milestones. Original-room
emulator frame/PPU/task-scheduling equivalence remains separate; X1/X2 capsule
programs and the rest of the original armor goal are still unfinished.
Validation: 5,502 engine/105 audio/79 extractor/18 pipeline tests pass, with 34/7
existing engine/audio skips. The policy covers 73,728 native inventory cases;
four muted hosted scenes, 21 regenerated artifacts and runtime/editable X3/10
regeneration pass. The Sandbox binaries match the tested engine/shared binaries.

Hyper Chip's actor4E overlay now cycles through helmet/arms/body/legs with the
native selector02 restart, no repeated loading wait or player-position sample,
and a one-time four-chip reward/resource fill. The semantic effect switches only
among prepared atlases and refreshes its cached animation sequence. Source
routing is checked by24 bounded instruction cases, both full image timelines
and per-update snapshots. All5,492 engine tests and105 audio tests pass (34/7
existing skips); the muted host passes6 ordinary+2 Hyper Chip cases with8 full
engine snapshot continuations. See `docs/parity/x3-hyper-chip.md` and its receipt.
The special hidden capsule's admission/outer scene, stage0A placement and golden
player palette are still pending; do not classify it as an ordinary pink capsule.

Latest audio milestone: the ordinary X3 scene consumes its F1/F5/F6 controls,
and the trilogy pause envelope uses the source driver's nonlinear amplitude
curve. See `docs/parity/x3-capsule-audio.md` and its host receipt for validation
and scope; older mentions of these three pending commands below are historical.
Validation:5,483 engine tests and105 audio tests pass (34/7 existing skips),
both static regenerators check cleanly, and all8 muted capsule/pause hosts pass.
The Sandbox and host engine/shared binaries match; no audio assets changed.

Native wait artwork now follows the simulation image instead of the ordinary
standing/falling animation. The portable extractor regenerates4 poses x5 layers
for each trilogy game, retaining raw upload hashes and blink tile residency.
The renderer selects each equipped part's family, preserves custom sprite sheets
and never advances the controller clock. All625 loadouts x4 images pass selection
checks;60 actual D3D9 indexed crops match their packaged art, pivots and padding.
See `docs/parity/x3-player-wait.md` and `docs/parity/capsule-wait-art-host.json`.
Original-room PPU/scheduler equivalence remains a separate investigation.
Validation:5,476 engine cases (34 skips), 79 extractor cases, byte-identical
regeneration of all6 artifacts and4 muted world cases using X3 physics. Mixed
right/left, accepted pink chip and missing-part refusal retain all4 wait images,
binary/RNG continuation, looping music and unchanged caches. The Sandbox builds
cleanly with the same engine binary; the receipt retains both mixed captures.

The ordinary X3 capsule now requests a serializable player wait controller instead
of clearing motion immediately in the actor pass. Native air/floor initialization,
retained grounded speed with zero displacement, gravity/move-before-terminal-clamp,
support-loss reinitialization and the neutral release update are ported. A retained
opcode harness covers2,100 combinations;15 focused tests also cover animation
clocks, snapshots and device-free player/capsule ownership. The muted world host
observes deferred entry, stationary waiting, release and binary/RNG continuation.
See `docs/parity/x3-player-wait.md`. All11 ordinary message programs stay below
the visibility counter required for player-speaking idle87; that branch is
retained for other dialogue types. Exact wait-image presentation,
general sweeps/actor scheduling and the other parity items below
remain open; the older milestone test counts are historical.
The final suite passes5,466 tests with34 skips; all12 muted capsule-host cases
pass, including an explicit X3 physics run. The Sandbox builds cleanly and uses
the tested engine binary. Results and hashes: `docs/parity/x3-player-wait-host.json`.

The player now consumes semantic solid-controller contacts, introduced on
`feature/physics` and merged locally at1143f3b9. Ordinary X3 capsules project the
whole source-ordered collision pass, including expanded wall-jump sides and
floor support.13:C0BC explicitly suppresses crushing; ordinary capsules must not
gain a crushing attack.17 source tests cover the helpers and whole dispatch,
including7,920 additional coordinate/phase cases. The full suite passes5439
tests with34 skips. A muted real-capsule host passes left/right clear-space and
roof cases, including full-state/contact/RNG continuation. Native wait timing,
general sweeps/scheduling, auxiliary bank consumption, high audio controls and
the unimplemented capsule programs remain open. See the latest section of
`docs/parity/armor-capsules.md`; older milestone lists below are historical.
All11 acquisition regression cases also pass with source contact-state restore
checks. The15 hosted cases, exact fixture/profile, traces and normalized source
hashes are archived in `docs/parity/x3-capsule-contact-host.json`. The Sandbox
engine binary matches the tested one. No runtime ROM is used; acquisition cases
also retain unchanged asset caches.

The X3 exit bridge now presents the raw-ROM celebration pose, its forehead
crystal effect and the source cue1D marker. The player's input lock starts at
the outer contact, before camera/opening waits. The hologram's sustained5B cue
explicitly repeats on its owned channel until F1/removal stops that source.
The corrected5B capture now contains its full18.1373-second native sequence,
with an intro ending at frame9216 and an exclusive loop endpoint581120.
The previous15-second preview cut roughly3.15 seconds from the phrase. All32
aliased contexts were regenerated and semantically named; source-derived timing
still has the documented512-sample grid precision. See `docs/native-audio-loops.md`.

All8 accepted X3 capsule sequences and the missing-part chip refusal pass the
muted D3D9 world host. The checks include prepared celebration layers, visible
crystal, early input lock, looping theme, binary continuation across the sparkle
marker and unchanged cache counts. The full engine suite passes5394 tests with
34 existing skips; the audio suite passes104 with7 skips. These are hosted and
unit validations, not full original-room rendered-frame comparisons. Native wait
actions, exact solid-helper displacement and
remaining high audio-queue controls remain open.

The airborne-entry regression is now reproduced and repaired: capsule capture
keeps vertical physics active instead of freezing a falling animation. Reviewed
13:C27E..C291 centers only integer X and preserves its subpixel; the adapter does
the same. Falling/rising subpixel entrants settle into grounded idle, and binary
continuation covers settling, charge and celebration. Grounded entry and missing
chip-part refusal still pass; the full engine suite passes5406 cases with34 skips.
See the entry section in `docs/parity/armor-capsules.md` for the source bytes and
the distinction from exact original wait-action/solid-helper scheduling.

The initial solid overlap now uses source-derived bounded displacement and
generated closed/open/contact rectangles. Nine tests independently execute the
retained native overlap/resolution code, covering3,960 coordinate cases plus
floor/crush-suppression combinations. The full engine suite passes5415 tests
with34 skips. Expanded side flags, rider/crush projection and exact player
contact scheduling remain open; compound engine solids still supply swept
collision queries. This is a component milestone, not complete capsule parity.
All eight accepted sequences, chip refusal and falling/rising entries also pass
the elevated-base host fixture (11 cases), which requires sprite-floor support.
A rendered beam capture and source/binary hashes are archived in
`docs/parity/x3-capsule-grounded-host.json`.

Mixed celebration layers are now source-extracted for X1/X2 and embedded in their
optional asset assemblies. The X3 capsule composes every equipped family, with
625 loadouts covered and all ten new indexed layers checked through D3D9. The
mixed world sequence, crystal and binary/RNG continuation pass without late
assets. The engine suite passes5406 cases (34 skips). This closes celebration
bindings only; native wait actions and the wider ordinary/special pose audit
remain open. See the trilogy celebration section of `armor-capsules.md`.

The preceding console milestone is merged at `fddb88dc`: command recall persists
locally by default (`con_history_persist 1`, `con_history_size 100`), and the
archived `con_docked` preference is saved when changed. Explicit armor removal
through the console clears the matching collected-capsule ownership, allowing
that capsule to return on level/checkpoint reload. Ordinary equipment changes
and state restoration continue to preserve acquired ownership.

The sections below retain the history of earlier milestones; their open lists
must be read together with this newer entry.

The full armor goal was resumed by the user on2026-12-02. This is an ordering/evidence record, not a
claim that the original-game parity work has been completed. Keep each validated
milestone committed and merged locally; do not push. Preserve local launch edits.

## Capsule overlay integration: resumed and validated

The previous capsule presentation milestone was `c74d5cb2`, now `539cf061`
after the user's history rewrite. Master was merged into `feature/player-armors`
on 2026-12-02, preserving the refactored smoke host and its capsule hooks.
The walking-resume probe was repaired and the Source relay milestone integrated.

`X3ArmorCapsuleOverlayEffect` now uses optional-package atlases, semantic part
selection, native reward/audio markers and a fixed sample of player position,
facing and layer. The engine's binary serializer now explicitly supports the
control and its nested state. The former nonserializable-control host failure
has been reproduced and repaired. Eighty focused cases pass, including binary
snapshots at every update for all four parts, normal/chip and incoming/outgoing.
The source checks confirm all four overlay sheets and 16 trilogy stage bindings.

The muted D3D9 `--capsule-overlay` smoke passed with an imported Sponge level
and the X3 asset assembly: four normal parts, arm chip, outgoing effect, one-time
reward/resource fill and a full-engine snapshot during the visible animation.
Restored pose/clock and nine subsequent updates match uninterrupted execution.
It observes 344 visible updates across the cases; sprite and sound cache counts
do not change and the runtime uses no ROM. This is a hosted effect validation,
not a comparison of the entire cutscene with original gameplay.

The enclosing world capsule, entry gates, hologram/dialogue, beam and exit bridge
remain open; `BaseEngine.AddCapsule` is still unimplemented. Do not describe the
overlay alone as a working imported capsule. All four overlay atlases must be
declared during precache. The full suite exposed stale fixtures and actor-contract assumptions outside the
earlier focused groups. Those failures are now repaired: 5,017 cases pass, zero
fail and 34 existing cases are skipped. See `runtime-fixture-contracts.md`.
The D3D9 smoke and complete suite establish a consistent integration milestone;
they do not close the parent world-capsule or original-game parity work.
The milestone is merged into master at `351d40a2`; the armor branch is synchronized.

Recent runtime follow-ups are merged locally: controller hotplug, cancelled
permanent-item spawning, session-wide heart/reserve inventory, Gator platform
thrusters and X1 jump audio. See `active-runtime-regressions.md`. The X1 audio
correction establishes06 for ground/wall jump and08 for dash, independently of
boots. The whole native sound receipt can now regenerate again: catalog Evidence
contains actual queue-call PCs, DataEvidence holds checked tables, and EvidenceNotes
preserves controller context without presenting prose as an executable call.
The full pass verifies130 identities and177 unique call sites. These are source
identity checks, not a new audio/gameplay parity certification.

Research policy: consult previous notes/captures and static ROM code/tables first.
Live-original experiments need a concrete remaining question. New X1 analysis
uses Snes9x and X2/X3 use BSNES. Reuse the recording core for incompatible
movie states. Keep playback muted and reuse prepared states. Use normal speed
with frame skipping off for visual analysis. Reserve unthrottled execution for
nonvisual measurements. The capture host checks state/core compatibility
before launch.

## Current stage: armor presentation and X1 upgraded buster

- Command dash is implemented and merged: feature commit `0fc4d930`, master
  merge `17306fdf`. All three games use the native12-update double-tap parser;
  X3 boots include double Up. See `docs/parity/command-dash/README.md`.
- Common atlas packing now has a generated ownership audit:79 poses x3 families
  x4 parts =948 crops. Four arithmetic registrations missed by the first900-cell
  inventory are now included. `tools/parity/audit_common_armor_crops.py` preserves full
  owned connected components, excludes unregistered neighboring blue poses and
  refuses interleaved foreign pixels/ambiguous ties. Real GPU validation passed
  all948 crops. This is a packing correction, not proof that all authored armor
  poses/positions/colors match each ROM. Special poses and all three native armor
  comparisons remain part of the user's requested review.
- X1's charge particles previously used legacy presentation. New native66-frame
  assets are composed from ROM/OAM/CGRAM matches. The195-update native trace
  confirms the6F/70/71 sheets and palette0/2/3, with pink maximum charge.
  Source controller is `$81:A1B5..A21D`; stage changes test post-player countdown
  50/01 and retain the image clock. The hosted effect-origin correction passed:
  all195 source updates match the live effect clock/stages. Graphics validation
  passed391 tests (one existing skip) and30 real D3D9 image tests.
- The user's damage reference is **X1 Gun Volt**. Test far, near, point blank,
  airborne, and ordinary shots after the upgraded shot. Use a precharged native
  state close to the target for efficient repeated experiments, and adopt this
  reusable-state method in future native tests.
  For graphics, retain consecutive images at 100% speed. Validate any alternate
  capture mode against the [normal playback control](../parity/x1-intro/README.md#earlier-evidence).
- `tools/parity/capture_x1_gunvolt.py` prepared the encounter through Stage Select
  ->native Mandrill stage6 initialization with arms already equipped ->controller
  walking/charging. It saved `gunvolt-ready.State` and per-case charged states.
  Only player invulnerability C13 is held; no target/shot/collision/position/RNG
  state is forced. The first full capture completed successfully. Private output:
  `%TEMP%/xsharp-armor-research/X1-gunvolt-damage-20261128`.
- **Confirmed missing behavior:** besides the three projectile02 wave components,
  the original creates weapon1D (`$81:9D3D..9D58`, wrapper `$80:F772`, controller
  `$83:A59B..A604`). It follows integer player XY, retains initial facing,
  clears damage flag30 each update, advances sprite54 animation0, and selects
  its collider through `$86:C04E + (flags &7F)`. Gun Volt receiver3 gives this
  entity1 damage repeatedly; the three wave components each give4. Do not
  compensate for this missing entity with a blanket wave-damage multiplier.
- Muzzle animation table is `$AF:C93F`, script `$AF:C941`: entries
  `(1,00,0),(1,04,1),(2,08,2),(3,0C,3),(3,10,4),(1,14,5),(1,18,6),(1,98,6)`.
  Initialization advances immediately, so the first published frame has flag04.
  Terminal98 retires before collision/draw. Body frames/colliders must be adapted
  together with the weapon's repeat-contact behavior.
- Native Gun Volt has16 HP and receiver3 (damage row `$86:EFD7`). Captured far
  and near wave hits deal4+4+4; subsequent lemons deal1 each. At point blank,
  weapon1D hit once on each of updates0..5, then wave hits at6/7/8 killed it.
  Air-low hit all three wave components; air-high hit two in this capture.
  These are controlled experiments, not a full-stage parity claim.
- Weapon1D is now implemented as `X1ArmMuzzleWeapon`, with a host-independent
  controller, six extracted RGBA images and level-time precache. Its model
  matches55 native updates across the five cases and six point-blank contacts.
  Actual Gun Volt damage tests cover both facings. Standing/airborne gun origins
  now select the native gun pair instead of always using pair00; shared animation
  clocks are retained. See `docs/parity/x1-gunvolt/README.md` for the scope.

## Requested after the current stage

1. Implement GodMode: invincibility with normal physical motion; remember the
   last safe position supported by a solid **world tile**, and restore it on
   abyss entry. Enemy captures/paralysis must not affect GodMode or NoClip;
   check existing captures when either mode is enabled.
2. Investigate camera jitter reported in Sponge against the original. Review
   differences across X1/X2/X3 and separate camera profiles where justified.
3. Implement editor/script/I/O entity `env_shake`, with adjustable intensity.
   Native periodic shaking in X2 Gator is the default behavior reference.
   Separate presentation shake from normal camera-follow motion.
4. Audit additional trigger side effects across all maps of all three games.
   The exporter should automatically give each identified trigger an output
   `Trigger` invoking an identifiable empty script, retaining its standard action.
   Record source addresses and behavior. Supply a regenerable script/tool that
   fills analyzed actions with the developed native-based script code, leaving
   unreviewed actions explicit instead of inventing behavior.
5. Add reusable entity-driven tile and palette animation. Preserve/extract native
   animation data, selectors, clocks and trigger/state dependencies. Audit all
   X1/X2/X3 maps, reproduce their animations in the exported counterparts, and
   make the level extractor regenerate the animation entities and required data.
   Prefer entities over per-map scripts for this reusable system.

## Other armor goal work remains

Continue the original complete armor requirements: mixed parts, correct X1 dash
admission, native X3 basic buster and normal/enhanced chips, original-code nuances
including Neon Jump, startup profile/environment/convar wiring and runtime
console controls. Review the actual current implementation before claiming any
remaining subsystem complete. X2 Item Tracer is now implemented; see
`docs/parity/x2-item-tracer/README.md`. Reinspection proved that the earlier
5C00 experiment was a successful302-update scanner trace, not a bouncing-buster
reference. Directory00:F90D maps id02 to01:8963; the bounce controller is id06.
The4000 ownership-only experiment correctly emitted nothing. Native head-capsule
acquisition writes FF to1FCD, and the HUD clamps a filled resource to5C.
The ordinary X3 stage scanner and capsule acquisition/controller policies remain
open at the world-controller level. Native acquisition eligibility/resource side
effects now have an API and16 regenerated trilogy stage bindings; see
`docs/parity/armor-capsules.md`. `AddCapsule` still needs its native entry/dialogue/
beam/reward/exit controller and exporter wiring; API tests do not close that work.
Acquisition ownership now uses GameManager's existing collection state separately
from equipped parts. It survives unequipping, mixed-family replacements and
session/full-state restoration, and preserves X3's single native collected chip.
Console/startup equipment remains free authoring and does not implicitly collect
capsules. This fixes progression policy but does not implement the world sequence.
The X3 beam's particle/palette helpers now have a source-derived device-free port
(`X3ArmorCapsulePulseControl`,13:C46F..C587). Seventeen focused cases and 187
capsule/armor/helmet/command-dash regressions pass. This remains a component,
not an implementation of `AddCapsule`. The next world-controller work must wire
the outer entry/accepted/refused sequences and the separate hologram actor.
Reinspection corrected the old message5C claim:13:C1F4 queues audio through
018000. Actor5C enters05:C837 and uses sprite89, separately from capsule88.
Its11-frame art was recomposed from assembly89/graphics89, tile bias40hex,
paletteE4 and visually inspected under
`%TEMP%/xsharp-armor-research/ArmorCapsule-npc5C-20261128/art`.
PNG SHA256=`D5C4D4AD9EFA265F5EC95094EF6A49632A0F5F768AE4D7F27B2FE7DED590F35A`.
The packet's initial D4/unloaded-tile diagnostics are historical; the explicit
recipe resolves selected geometry. Its neutral required animation lists and
guessed hitbox are research export placeholders, not a native controller/hitbox
reference. The source controller and prepared presentation are now integrated as
described below; these early packet placeholders are not runtime behavior.
The accepted X3 sequence and ordinary part/chip overlay now also have device-free
ports (`X3ArmorCapsuleAcquisitionControl` / `X3ArmorCapsuleOverlayControl`). Their
timelines and eight stage walkouts regenerate through
`tools/parity/extract_x3_capsule_overlay.py`. Acquisition follows the child's
main-state transition, not the unused128 timer. Incoming reward requests happen
on child updates70/71, so the adapter must use the idempotent acquisition API;
outgoing overlays never request a reward. World actor integration, admission,
dialogue, source art/palettes and Hyper Chip's four-part cycle remain open.
See `docs/parity/armor-capsules.md` for boundaries and validation scope.
The render's frame-table selection was rechecked at03:8FA4..8FDF: actor16,
not actor10=98, selects the part assembly8D..90. The overlay control and receipt
now use the correct30-frame tables. `EnemyExtractor --x3-capsule-art` regenerates
the seven source presentation sheets in the data-only X3 asset package. Shared
graphics98 needs scatter uploads into96..103/112..118; it must not be padded or
treated as continuous tiles. The remaining world work must consume these assets
at precache, wire actor5C/dialogue, and apply the already ported sequence callbacks.
The combined arms/boots ladder-speed rule is now implemented for X2/X3:
`08:B33B..B361` / `04:9F96..9FBA` select signed0178, test mask0A and double VY.
Explicit mixed X2/X3 parts combine this capability; X1 parts do not provide it.

Actor5C's source controller and hosted hologram effect now cover materialization,
stage messages, speech/mouth clocks, chip refusals, blink and retirement. The
muted D3D9 host passes16 accepted/refused cases, actual cue lifetime and full-state
callback continuation without runtime ROM or late assets; the full unit suite
passes5070 cases with34 existing skips. See `docs/parity/armor-capsules.md` and
`tools/parity/extract_x3_capsule_hologram.py --check`. Dialogue status is supplied
by the smoke, not by a port of02:FCC8. The world capsule still needs the native
entry, actual text UI, player/camera locks and acquisition integration. This
milestone does not close `AddCapsule` or the all-three-games capsule requirement.

The ordinary X3 world dispatch now also has a device-free port:
`X3ArmorCapsuleWorldControl` and regenerable `x3-capsule-world-source.json`.
It distinguishes the outer opening and inner acquisition contacts, source camera
wait, pre-advance opening marker and refusal waiting. Its accepted path composes
the existing acquisition clock; all nested clocks survive binary saves. Added59
cases pass; the full suite passes5129 with34 existing skips. This still requires
a world host implementing the native contact/culling, text UI, camera/player
requests, child allocation and post-acquisition stage hooks. Do not enable an
approximate trigger-only reward or claim `AddCapsule` complete from model tests.

Actor2A's shared text-window lifetime now has a port as
`X3CapsuleDialogueWindowControl`, including resource waits,89-update opening,
continuation reuse and the49-update ordinary closing condition. Eleven original
text bytecode programs are extracted into the optional data-only X3 package;
`tools/parity/extract_x3_capsule_dialogue.py --check` reproduces them and their
source receipt. Ten focused window/asset cases pass. Reinspection of the text
task also exposed and fixed the hologram's old-mouth/new-mouth selection error;
64 bounded source-byte execution cases cover it. The full suite passes5203 with
34 existing skips. The text-task interpreter and native font/background/mask
renderer are still needed before the service can drive a world capsule.

The capsule text interpreter and native glyph canvas are now implemented:
`X3CapsuleDialogueTextControl` / `X3CapsuleDialogueCanvas`. Eleven source programs
match an independent execution of the original text-task bytes at every exercised
yield.32 composition cases drive window/hologram signals under both host orders;
all programs have every-update JSON/binary continuation. Font request0E is a raw
144-tile BG3 2bpp transfer from3E:8000, and palette11C loads0C:A6A0. The dialogue
extractor now regenerates both binary assets in the optional X3 package. Pixel
tests cover all144 tiles/flips, scroll, row clearing and binary canvas state; the
first page was visually inspected. The full suite passes5279 with34 existing
skips. Next integration must apply the prepared canvas in the real window mask,
connect world contacts/camera/player actions and audit native task/actor scheduling;
`AddCapsule` remains unfinished. Keep that distinction from model/glyph rendering.

The native dialogue now also has a hosted HUD: `X3CapsuleDialogueHUD`, with
validated level precache, a retained mutable texture, mask composition and
`IX3CapsuleDialogueSignals` for the hologram. The muted `--capsule-dialogue` host
passes a normal message and a three-message refusal, including full binary
controller/reference/surface continuation and no late assets/runtime ROM. Its
capture was visually inspected after correcting render-target versus logical
camera coordinates. The full suite passes5288 with34 existing skips. Typing cue
X3 Common1E is now named `Dialogue Text`; audio and sidecar renaming is regenerable,
tracked in the filename map, and all8 naming cases pass. The next world work must
connect placement/admission, movement/camera locks, native audio-control messages
and beam/overlay scheduling. Native task/actor ordering and original rendered
scene parity are still separate audits; `AddCapsule` is not complete.

The special-pose native-layer override now replaces73 X2 and120 X3 authored
layers using existing source/OAM captures; see `docs/parity/player-armor-poses.md`.
X2 helmet/body/boots images95..98 still need validated references. This does not
close the ordinary-pose or all-three-armors visual audit.

New static X3 helmet receipts distinguish two features: stage-entry map resources
are gated at00:A223..A25A (helmet01, nonzero stage and resource-table entry,
checkpoint0,1FE1/02 clear), while stage-select status indicators use03:84B1..86E8 and independent
actor0DD8. Do not implement the latter as an in-stage scanner. Special-weapon
costs04:A55A..A5D8 have distinct base (helmet+body) and charged-extra (helmet-only)
discounts. Only Hyper Charge's existing specialized spending currently applies
its relevant discount; generic authored weapons must retain their own cost policy.
The reviewed DB06 resource table is nonzero at indices0..7, then zero through13;
the additional stage0 rejection leaves indices1..7. Verify this association before
assuming a scanner animation is eligible on all eight Maverick stages.

The latest user LevelSandbox demo (Morph Moth,259 inputs, all X2 parts) exposed
early wall-kick preparation resets. The X2 timing path now rejects fresh Jump
through age5 and preserves re-kicks after impulse preparation at age6. This is
implemented on `feature/physics`, with497 focused motion/collision tests and
strict recorded-build / explicitly imported corrected-build replay evidence.
See `docs/physics-wall-jump-preparation.md`; no live BizHawk session was needed.

Scene-pool actor39's capsule beam particles now have a source-derived controller,
prepared effect and regenerable raw-code/velocity receipt. The child consumes
velocity RNG on its first update, separately from the emitter's X-offset RNG;
initialization also moves, and the last threshold update draws before next-update
removal.64 cases match independent execution of its original actor/motion bytes,
including Q8/16-bit wrapping and per-update JSON/binary continuation. The muted
D3D9 `--capsule-particle` host passes14 cases and full-engine state/RNG restore
without runtime ROM or late assets; the two dialogue host cases still pass.
Scripted input can now replace held/pressed commands, while PhysicalKeys remains
available to native dialogue.79 focused cases and the full5360-case suite pass
(34 existing skips). See the scene39 section in `docs/parity/armor-capsules.md`.
This is still component integration, not a placed/acquirable world capsule:
native solid contacts, player/camera ownership, player poses, scene-pool occupancy,
palette pulses and actor/task ordering remain to be connected and verified.

Ordinary X3 capsules are now functional placed entities (`func_capsule_x3`) with
semantic sequence/camera properties. All eight accepted programs and one refusal
pass the muted host, including real dialogue/beam/overlay/reward/walkout, collected
inventory suppression, ownership restoration and binary callback/RNG continuation.
The original stage-table positions and rewards are translated without an engine
dependency in the exporter. The eight X3 packages and their protected local
editable snapshots were regenerated; source conversion is now an automatic
pipeline product rather than a separate manual command.17 Python pipeline cases
and5373 unit cases pass (34 existing skips). Named loading applies properties
before creating sprite resources and preserves declared proximity/respawn flags.
The Arms walkout also exposed and verified a factory forward-reference repair.
See `docs/parity/armor-capsules.md` and `docs/development/save-state-entity-references.md`.
Remaining capsule parity: original player acquisition/exit poses and actions,
bounded solid-helper displacement/side flags, palette and native audio controls,
post-acquisition stage hooks, OAM composition, scene-pool limits and scheduling.
X1/X2 capsule programs and the X3 Hyper Chip remain unimplemented. The functional
world integration does not establish original rendered-scene equivalence.

The ordinary X3 palette-bank projection is now integrated: the data-only X3
package contains13 regenerable programs, the source loader bytes and all write
destinations/colors. Beam/body/particle bank7, hologram/overlay bank0 and X's
temporary bank1 are kept separate; immutable prepared palettes and a temporary
player presentation provider avoid late loads or overwriting equipment colors.
BankB0 is retained/prepared for the still-pending native player acquisition pose.
See the palette section in `docs/parity/armor-capsules.md` for source addresses,
aliases, authored-index conversion and remaining mixed-profile limitations.

A real Sandbox test exposed missing capsule proximity registration: disabling
touching also removed dormant capsules from the partition queried by the camera.
The capsule now retains registration. Both named-placement tests reproduce the
failure before the fix; actual camera approach in all8 native X3 packages passes
after it. All9 world admission/sequence cases and5383 unit tests pass (34 skips).
The world host includes palette values/bank isolation and full binary/RNG
continuation; this is still not a complete original-game rendered-scene comparison.

The ordinary X3 capsule now applies F1 effect-stop, F6 music fade-out and F5
fade-in, including accumulator/reversal semantics and all-voice theme masking.
The continuing stage stream retains its source, loop and user volume; scene
cleanup restores its gain. The shared pause envelope now uses the native
nonlinear amplitude curve, independently verified in all three SPC drivers.
See `docs/parity/x3-capsule-audio.md` for regenerable raw-code evidence,
bounded instruction execution, muted runtime results and timing/mixing limits.
This closes the scene's three high controls at decoded-audio integration scope;
instruction-scheduled CPU/APU phase, partial voice arbitration, original rendered
room/scheduling equivalence, X1/X2 capsule programs and X3 Hyper Chip remain open.


### X2 ordinary capsule scene milestone (2026-12-03)

The earlier component-only X2 status is superseded by the integrated ordinary
`func_capsule` backend and source-bound placements for stages1/6/7/8. Body, Light,
portrait/text, bank-specific pulse palettes, RNG particles, marker-owned overlays,
X2 player wait/celebration/glint and walkout are connected. The four maps and their
generated editable snapshots are regenerated together. See
`../parity/x2-capsule-world.md` for source receipts, reproduction commands and
validation limits. Shoryuken admission/acquisition, native finite-pool scheduling,
exact PPU/task parity and rising-shake presentation remain open. This milestone
does not close the larger armor/weapon/entity/level parity objective.


The user requested a pause after this milestone. Resume from the remaining
items in `x2-capsule-world.md`, then the full active goal: convar access/lifetime
policies, source I/O, other armor/weapon behaviors, native proximity respawn,
extra trigger actions, animated tiles and remaining actors/bosses/physics parity.
The Sigma Fortress fatal-error investigation remains deferred at the user's
request until a reproducible Sandbox movie is supplied. A past push authorization
was already fulfilled; subsequent work is local unless newly authorized.

### Hadouken regressions reported during the pause (2026-12-03)

Keep these open for the next explicit goal resumption. These are user reports;
neither issue has been reproduced or repaired as part of this documentation update.

1. The Hadouken projectile sprite is invisible when the technique is fired.
   Check the actual spawned projectile, prepared atlas/palette, animation and
   render state; declaring the technique available does not validate its rendering.
2. Pressing another gameplay command (forward, backward, Jump or Dash) during
   X's Hadouken casting animation can leave him sliding along the ground after
   that animation finishes. Reproduce each input and inspect action exit,
   movement/input ownership and velocity restoration. Compare the previous
   Z-Saber dash-recovery fix (`6704d392`) as a lead, not a confirmed shared cause.

Validation for the eventual fix must show a visible projectile in both facing
directions and a normal return to movement after casting, with no unintended
residual slide when commands are pressed during the cast. Preserve the original
game's accepted input/timing rules when defining the expected transitions.
The user subsequently reported that the sliding issue does not appear to occur
with Shoryuken. Treat this as an observation, not a completed regression test.
When fixing Hadouken, also verify Shoryuken and Z-Saber with commands pressed
during their animations and through their exits, including both facing directions
and grounded/dash entry where supported. Preserve their native movement and
accepted cancellation rules; confirm that the Hadouken fix does not regress them.
The goal remains paused; this entry does not authorize starting its implementation.


### Hadouken recovery milestone after resumption (2026-12-03)

The subsequent active-goal resumption completed the two reported Hadouken
repairs: the projectile now uses its own prepared animation/render bounds, and
the cast requests the native deferred idle velocity reset. Command dash cannot
replace any active Hadouken/Shoryuken/Saber action; the parser still advances,
and Saber jumping/cancellation rules remain in force. The historical paused
report above describes the report time, not the current active-goal status.

Both projectile facings were captured from production Direct3D9. The core suite
passes6,248 cases with34 existing skips; Shoryuken/Saber input/recovery checks,
technique save continuation and3 command-dash ownership cases pass. The muted
three-technique smoke passes without late assets or a runtime ROM, and the
Sandbox build matches the tested engine. See `../parity/secret-techniques.md`
and `../parity/hadouken-recovery-host.json` for source/validation limits. Broader
capsule, armor, convar, spawning, trigger, tile, weapon and actor work in the
original active goal remains open; this milestone does not complete that goal.


### Console access and persistence milestone (2026-12-03)

Convars now declare independent read/write access, their existing normalized
initial/default value and explicit None/AcrossMaps/AcrossSessions persistence.
Discovery and read-modify-write paths enforce read access; all console assignment
paths enforce write access. Queued alias/exec/wait commands retain authority
through saves, and scripting uses the permission-aware adapters. The legacy
Archive flag follows effective persistence. Native local-console behavior and
`sv_cheats` defaults are preserved; multiplayer authentication is still future work.

Map-scoped reset runs before LevelLoading and new entities, preserving startup
overrides on the first map and values on same-map checkpoint/death reloads.
The muted packaged-Penguin host verified real reload/change ordering and config
export without a ROM. Validation:49 console cases,6,250 core cases (34 existing
skips), and46 focused engine adapters pass. See `../developer-console.md` and
`../convar-policies-validation.json`. This closes the metadata/lifetime milestone,
not the remaining native I/O, armor, spawning, triggers/tiles, actors or physics.


### Source-style runtime output milestone (2026-12-03)

The core now provides `FireUser1`..`FireUser4`/`OnUser1`..`OnUser4` on every entity
and `AddOutput` for per-identity runtime actions or explicitly declared typed
data properties. Runtime actions prepend, preserve pending data and finite
counts, do not attach to a shared name/reused slot, and retire after their queued
work completes. Invalid requests and repeatedly recreated invalid connections
warn once without poisoning later requests. The active layout's I/O scope is
preserved, so these facilities also work on menu entities.

The Source SDK timer intentionally uses itself as activator/caller, including
manual `FireTimer`. The previous relay binary-context fixture now uses a counter
to test forwarding, while dedicated cases verify the timer's own activation
rule. New user events are explicitly excluded from binary event/field storage;
only their I/O action definitions and generated bindings are reconstructed.
See `../entity-io-runtime.md` and the pinned SDK receipt
`../source-entity-io-runtime-reference.json`. Remaining Source I/O work includes
terrain occlusion for picker, asynchronous content emitters and broader old-save
checks. The original native-content/armor/physics goal remains active.


Runtime I/O final validation:6,276 engine tests pass with34 existing skips;
26 new cases cover runtime actions, user channels, event exclusion and timer
context. The muted host passes40-frame full-save and40-frame BK2 comparisons;
Sandbox, LevelEditor and smoke build with no warnings/errors. Engine/shared
binaries match between the tested host and Sandbox. Receipt:
`../entity-io-runtime-validation.json`.


### Picker source-priority review (2026-12-03)

The earlier hard-occlusion assumption was incorrect: Source's FindPickerEntity
prefers a solid trace but deliberately falls back through walls, and its
FindEntityNearestFacing chooses the highest normalized facing dot above0.95,
not the smallest distance. XSharp now retains that two-pass priority in2D,
using exact foreground collision cross-sections, including slopes, for the
primary pass and current-layout active spatial sprites for the fallback.
The query no longer depends on renderer visibility or the current viewport.

Shared horizontal-shape queries and a world row query are independent of actor
movement and rendering. Twenty-six new cases cover both facings, endpoint/grid
boundaries, slope occupancy, live/hidden/offscreen actors, delayed dispatch,
layout isolation and unchanged frame/motion/RNG. All6,302 engine cases pass with
34 existing skips; Sandbox/Editor builds have zero warnings/errors and the
Sandbox engine/shared modules match the tested copies. See `../entity-picker.md`,
`../source-picker-reference.json` and `../entity-picker-validation.json`.

The asynchronous-emitter audit identified a concrete next fix in LogicScript:
a scheduled call runs inside its restored I/O context, but the outer OnThink
catch currently emits OnScriptError only after RunWithContext has restored the
previous scope. Error/disable outputs can consequently lose the scheduled
call's original activator. Synchronous script entry catches are already inside
the caller's input scope. This issue is pending, not covered by the picker fix.

### Scheduled script error context (2026-12-03)

The pending LogicScript issue above is now reproduced and repaired. Scheduled
failures emit OnDisabled and OnScriptError before restoring the input scope,
retaining the original caller/activator without leaking them into autonomous
Think callbacks. Faulted scopes stop processing instead of reporting repeatedly.
Two new cases failed before the fix; all five new cases now pass, including
complete binary entity-factory/I/O restoration. Ten focused cases and all6,307
engine cases pass with34 existing skips. Core and Sandbox builds have zero
warnings/errors. See `../script-error-context-validation.json` and
`../scripting.md`. This closes that concrete asynchronous error path, not the
broader audit of content emitters or the remaining original-game goal.

### Source-style branch notification milestone (2026-12-04)

LogicBranch Toggle/ToggleTest now change the boolean rather than disabling the
entity. Value changes enqueue identity-safe listener notifications in their
layout's I/O queue, with the changed branch as activator/caller. Listeners read
values without firing each branch's outputs, suppress unchanged aggregates on
automatic notifications and force an output on manual Test. An empty list is
Mixed. Removed handles/slots cannot attach old callbacks to replacement actors.
The saved aggregate and queued notification survive binary state restoration.

The eight initial regression cases failed before the fix; all14 focused cases
and6,321 core tests now pass with34 existing skips. Core/Sandbox/smoke builds
have zero warnings/errors. The muted D3D9 host compares40 frames after full save
restore and40 during BK2 replay, checking frame/RNG/branches/recipient/queue and
the expected112 aggregate contribution. The tested core, unit, Sandbox and
host binaries match. See `../branch-listener-validation.json`,
`../source-branch-listener-reference.json` and `../entity-io-runtime.md` for exact
scope and explicit adaptations. Broader Source I/O/content-emitter and native
armor/spawning/triggers/tiles/actors/physics work remains active.

### Directed line output and vector-state milestone (2026-12-04)

The shared line controller now computes destination minus source and detects
vector changes independently of distance. Source's periodic Line output uses
the sampler as caller/activator, including unchanged vectors. Native classname
logic_lineto and existing logic_line_to share that controller. Missing endpoints
default to self; removed/cross-layout handles emit zero with a ten-second retry.
Explicit reassignment resumes on the next update, and layout clock changes
preserve the remaining deadline. Source's0.01-second Think maps to one60 Hz step.
The pinned output-template header confirms that unchanged Set values fire too.

The hosted save initially failed because a receiver's accepted Vector2 I/O value
was not serializable. The shared value type now supports binary serialization;
three finite component cases preserve exact float bits. All13 focused tests and
6,334 engine cases pass with34 existing skips. Core/Sandbox/Editor/smoke builds
have zero warnings/errors. The muted D3D9 host compares40 updates after full
save restore and40 during BK2 replay, checking frame/RNG/vector/count/context/
queue and exactly one directed sample per update. Core/shared binaries match
across unit tests, host and Sandbox. See `../line-output-validation.json`,
`../source-line-reference.json` and `../entity-io-runtime.md` for the retained
source, evidence and adaptation boundaries. This does not close the remaining
content-emitter audit or the broader native-content/armor/physics goal.

### Source math_remap range and flag milestone (2026-12-04)

MathRemap now normalizes authored equal/descending input bounds after PostSpawn
reapplies configuration, and uses Source's multiply-before-divide expression.
IgnoreOutOfRange and ClampOutputToRange expose the two native flags as semantic
booleans. Boundary values and repeated accepted inputs emit; ignored/disabled
inputs do not. The pinned mathlib header confirms the unusual descending-output
clamp rule: return the second output bound rather than sorting the range.

Nonfinite/overflowing arithmetic is skipped with one warning per lifecycle,
retained through binary restore, while later valid inputs still work. Runtime
input normalization and this finite-value policy are explicit XSharp extensions.
Three regressions failed before the change. All50 focused cases (including a40
case flag matrix) and6,384 core cases pass with34 existing skips. Core/Sandbox/
Editor/smoke builds have zero warnings/errors. The muted host compares40 updates
after full save restore and40 during BK2 replay, preserving frame/RNG, five
delayed outputs totaling190, context, flags and queue state. Engine binaries
match the tested unit, host and Sandbox copies. See `../math-remap-validation.json`,
`../source-math-remap-reference.json` and `../entity-io-runtime.md`. Remaining
content emitters, original armor/content and broader physics parity stay open.

### Dialogue input domains and profileless pause (2026-12-04)

Generic Markdown dialogues now consume the owning interface layout's edges and
clock, even with paused gameplay or no gameplay player. Physical layout input
starts a self/caller/activator scope for its receiving entity; a button's Show
chain retains that button. Later dialogue actions use self in a layout or the
player in gameplay. Explicit I/O commands retain their sender's context. Opening
keys do not double-advance; ReceivesInput and held-key history remain effective.

The hosted test exposed a separate profileless-pause path which still ticked
gameplay frame/RNG. Paused interface advancement is now independent of having
a profile or player. A new Start edge still unpauses the profileless player;
native restore-frame behavior is preserved. All17 focused tests and6,401 core
cases pass with34 existing skips. Core/Sandbox/Editor/smoke builds are clean.

The muted D3D9 dialogue host compares40 updates after full restore and40 during
BK2 playback, with blank live playback input, stable gameplay frame/RNG, active
layout frame/RNG, delayed output counts/context and unchanged document/image
counts. It reacquires live layout references after restore rather than observing
disposed layouts. A separate native X2 menu host passes opening/closing,
transition/inventory save/load, unpause history and device reset on Penguin.
No native pixel/PPU equivalence is claimed. See `../dialogue-input-validation.json`
and `configurable-capsules-and-dialogues.md`. Remaining Source I/O/content,
original armor and broader physics requirements stay active.

### Original music sequence semantics and compound-loop evidence (2026-12-04)

The audio analyzer now consumes the native prefetched operand of reserved
commands1E/1F and resolves simultaneous tempo writes in native header order.
Static driver bank0 receipts cover the three supported local X1/X2/X3 revisions;
the existing finite-repeat count+1 semantics were confirmed and preserved.

All56 AudioExtractor tests pass. Static analysis of all101 music presets keeps
every intro/period/end duration unchanged; only X1 preset2F's equal-value tempo
writer attribution changes. Existing audio and PCM loop bounds are preserved.
Three muted original X1 driver probes compare two5,500-frame cursor/volume traces
each, with stable controls. They observe different GOTO phases in presets19,
27 and2D, so cutting at one melody's cycle is not justified. Short120-frame
X2/X3 probe smokes also retain stable controls, without claiming loop coverage.

The reusable `--probe-music` diagnostic, source receipts and complete X1 reports
are documented in `../native-music-driver-review.md`. Snapshot intervals can miss
events and do not establish the shortest audible or sample-exact DSP loop.
Further size reduction of those compound tracks, original content and the
remaining broad goal requirements stay open. No remote push was performed.

### X1 long-charge particle regression (2026-12-04)

Unarmored X1 no longer selects pink particles when the ordinary charge reaches
countdown01. The original particle actor's armor02 gate is passed from the real
player, while the relaxed X1 policy now advances its particle tiers at its own
readiness thresholds. The existing source trace is preserved; source instruction
checks cover512 countdown/armor combinations. Both400-update unarmored holds
and ready arm-upgrade presentation pass through the real Player/effect path.

All36 focused and6,411 full engine cases pass with34 existing skips. Two muted
Direct3D9 Penguin cases validate1,300 particle updates across strict/relaxed
clocks, shot release/admission and unchanged caches. Core/Demo/Sandbox/smoke
builds are clean and their engine hashes match the tested unit copy. No assets
or save format changed. See `../parity/x1-unarmored-charge-particles.md` and its
validation receipt. The requested weapon order above is retained; Spin Wheel
is next, while Electric Spark remains deferred. The broad goal remains active.

### Buster charge listening-comfort controls (2026-12-04)

The initial charge cue defaults to50% of its previous mix level independently of
the maximum-charge fade. Four archived convars and the Sound settings page offer
initial gain, keep/quieter/silent behavior, final relative gain and fade duration.
Defaults fade to25% of the lower charge level over1.75 seconds (lengthened
on2026-12-04 at the user's request). Readiness follows
the current buster/arms maximum, without changing gameplay charge or RNG.

A per-playback modifier is applied before the first device buffer and after
source normalization/clamping. Source/revision ownership prevents attenuation
from leaking to replacement cues. A portable envelope retains its age through
the optional `xsharp-buster-charge-audio:v1` save/demo extension; older active
charge snapshots apply current preferences with a fresh fade and no audio restart.
The legacy path now stops its owned cue on release instead of waiting for visual
particle retirement. Existing pause cancellation remains in force.

All6,420 engine and107 audio tests pass (34/7 existing skips). Eight muted D3D9
cases pass three modes, live changes,45-update full-state and45-update BK2
continuations, release/replacement and unchanged caches. The X2 pause regression
also passes. Core/Demo/Sandbox/host builds are clean and their engine/backend
hashes match tested copies. No audio assets changed. See `../buster-charge-audio.md`
and its validation receipt. The broad goal and requested weapon order remain active.

##2026-12-04 Spin Wheel source milestone

EnemyExtractor now has `--player-weapon x2-spin-wheel` and a reusable C# API.
It retains both original controller spans, dispatch/geometry/cost tables,
all27 raw-DMA frames and20 animation selectors. Zero/partial upload residency
is explicit; the indexed preview is diagnostic, not a runtime native palette.
The charged parent/eight-fragment controller is portable, including original
burst order/timing, static fragment frames, retained slot fractions, separate
removal/draw windows, contact inhibit and global weapon-count retirement.
Binary save/explicit restore continuation is covered. This is not a playable
weapon milestone. Continue with the ordinary controller and then shared charge
input/native colors/energy/damage/terrain/host integration. See
`../parity/x2-spin-wheel/README.md` for source evidence and regeneration.

##2026-12-04 Ordinary Spin Wheel controller

The portable ordinary actor now adapts848D..894D: deployment, fall,30-update
ground delay, six native slope accelerations, rolling, airborne speed loss and
wall reversal, stalled hop, contact inhibit/slowdown and retirement. Normal3A/3B
and contact02 dispatchers are distinct, so impact recovery preserves the normal
state. Gravity clamps after integration, as in8937. Small actor07 is ground dust
(018589, twelve-slot0B48 pool), with separate spawn+8/follow+10 requests and
animation pause/selector controls. It is not a damaging projectile.
Native source metadata includes that helper and allocator; its selector table
is regenerated with the animation/vector data. The terrain protocol, effects,
weapon input, native colors and engine integration remain the next milestone.

##2026-12-04 Weapon testing controls

`weapon_list` discovers registered controllers, ownership, selection and energy.
Cheat-protected `weapon_give <id|all>` grants/refills them without selecting or
bypassing equipment requirements. Existing `weapon_select`/`weapon_energy` remain
the selection/resource interface. Demo/Sandbox startup now accepts
`XSHARP_WEAPONS` and `XSHARP_WEAPON`, applied once after registration/precache;
map reloads and snapshots do not refill stock. Invalid startup requests warn
once and make no partial inventory changes. Seven focused tests and all6,458
engine tests pass (34 existing skips); core/Demo/Sandbox build with matching
engine hashes. See `../player-weapon-testing.md` for exact examples and current
weapon prerequisites. Spin Wheel remains unregistered pending engine integration.

### X1 capsule walkout regression (2026-12-04)

The user's Penguin movie reproduces a retained-speed slide when X enters the
capsule while walking. Its unchanged recording hashes to the value recorded in
`../parity/x1-capsule-walkout-validation.json`. On its exact original engine
build, the first idle walkout prelude retainedVX1.46875 and STAND while moving.
Holding Right was the user's reproduction path; entering the test capsule with
zero speed had hidden the cause in earlier fixtures.

The original celebration terminal`81:92FA` requests idle through`81:95CC`.
The next idle initializer`81:82F2` calls`81:992A`, loading the zero-speed row at
`86:B9B1`. The X1 capsule player scene now preserves the terminal update's
stored speed, then owns one idle initialization update that clears ordinary
movement before handing control back. The appended scene phase preserves older
phase numeric values and is saved with the entity. Existing Hadouken analysis
had already documented the same native idle handoff; no emulator revisit was
needed.

Validation: the new regression test failed before the repair and passes after.
The fixed diagnostic plays all1,968 movie rows with no slide failures and16
walking animation frames. Production cross-build movie restrictions remain
unchanged; this diagnostic explicitly restores the older snapshot. A separate
fresh native Penguin-level case enters with walking speed while holding Right
and completes with17 walking frames. The isolated player scene also passes
save/RNG, temporary immunity, persistent god mode, native poses and no-late-asset
checks. All runs are muted. Full suite:6,498 passes,34 existing skips.

Host commands (use the Sandbox output as `--content-root`):
`--penguin 0 --penguin-capsule-walkout --hold-right` and
`--penguin 0 --x1-capsule-player --x1-capsule-strict`.
Movie investigation adds`--capsule-movie=<path>`; use
`--diagnostic-cross-build` only in this diagnostic harness after reviewing the
snapshot schema. This is not a general migration guarantee.

### Neon Release dash transition regression (2026-12-04)

Incoming PRE_DASH/DASH/POST_DASH requests and the final air-dash recovery update
now retain their original release classification before host movement changes
the player pose. Five newly reproduced failures pass after the repair; thirteen
new cases cover both admission routes, all dash phases and expired controls.
Native impulse0553 and air speed0178 are asserted exactly. Existing original
CSV position/velocity comparisons remain green. See
`../parity/x2-neon-dash-release.md` for sources and validation limits.
Full engine suite:6,514 passes,34 existing skips. The separately requested release investigation is recorded in
`ci-release-v1.0.4.md`: the v1.0.4 job failed on the obsolete Demo native-music
manifest requirement. Its local repair preserves Sandbox/SFX/ROM/level guards;
remote publication/re-execution has not been performed.
