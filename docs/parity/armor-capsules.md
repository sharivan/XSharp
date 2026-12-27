# Armor capsule acquisition and source tables

## Implemented acquisition API

`BaseEngine.InspectArmorCapsule(game, slot, enhanced)` reports eligibility without
changing equipment. `TryAcquireArmorCapsule` commits an accepted reward, using
the capsule's source game rather than the currently selected player profile.
`InspectX3ArmorCapsule` and `TryAcquireX3ArmorCapsule` are source-specific aliases.
These methods belong at the acquisition controller's reward callback. Original
controllers award on an animation flag, after entry; trigger overlap is not the
reward event.

```csharp
engine.TryAcquireArmorCapsule(OriginalGame.X1, ArmorParts.Legs);
engine.TryAcquireArmorCapsule(OriginalGame.X3, ArmorParts.Arms);
engine.TryAcquireX3ArmorCapsule(ArmorParts.Arms, enhanced: true);
```

The ordinary reward changes only its own slot. It can replace a foreign-family
part in an explicitly mixed loadout. An already equipped matching part is not
awarded twice. X3 pink capsules require the corresponding normal X3 part and
reject another installed X3 chip. Both refusal states leave the capsule present:
native refusal1 means missing base part,2 means another chip. An already acquired
reward instead removes the capsule. Acquired rewards are recorded by GameManager
in the existing session `CollectedItems`, using a stable identity for the source
game, slot and normal/chip reward. This inventory is independent of equipped
parts: unequipping or replacing a part does not make its capsule available again,
refill its resource or permit collecting a second native X3 chip. Demo, Sandbox
and campaign contexts all retain these identities through their version-one saves.

Current equipment still supplies eligibility for authored startup loadouts and
legacy saves without separate acquisition identities. Plain `EquipArmor` does not
record progression. Collecting a chip with an authored normal part also records
that underlying part. X3 capsule eligibility combines acquired ownership with the
equipped X3 parts without changing the equipment during the query. A collected
normal X3 part can receive its chip even when a foreign part currently occupies
that slot. The accepted reward then equips the enhanced X3 part.

Authoring APIs `EquipArmor` and `TryEnhanceArmor` remain unrestricted by the
single-chip capsule rule, allowing the user's requested mixed/chipped startup
configurations and console testing. Capsule rules apply to acquisitions through
the new API, not to every way a fangame can equip its player.

`GameManager.OwnsArmorUpgrade(game, slot, enhanced)` queries this collected
ownership. It does not invent past unequipped acquisitions that were absent from
older saves. Those saves remain compatible and retain their equipped-part fallback.

The native reward side effects are distinct from plain authoring equipment:

| Reward | Original side effect | Host resource |
| --- | --- | --- |
| X2 helmet | `$01:CE04` writesFF to1FCD | Item Tracer becomes available/full |
| X2 body | `$01:CE3C` writesFF to1FCB | Giga Crush fills to1C00 |
| X3 arm chip | `$05:C824` writesFF to1FCC | Hyper Charge fills to1C00 |

These addresses are HIGH resource bytes in their respective games. The native
HUD clamps the fill request; the host stores a clamped resource value without
native ownership/fill bits. Acquisition never selects the weapon or refills it
again on a rejected duplicate. Dependencies must already be registered/prepared;
the API performs no runtime ROM reads, decoding or precache work.

## Regenerable native stage bindings

[Source receipt](armor-capsule-source.json) retains exact ROM revisions, code
ranges/hashes,16 semantic part/chip bindings and native positions. Generate/check:

```text
python tools/parity/extract_armor_capsule_source.py --rom-dir XSharp/Assets/ROMs
python tools/parity/extract_armor_capsule_source.py --rom-dir XSharp/Assets/ROMs --check
```

| Game | Stage | Reward | Native X,Y |
| --- | ---: | --- | --- |
| X1 | 2 | Body | 1752,496 |
| X1 | 4 | Arms | 2363,659 |
| X1 | 5 | Helmet | 4040,721 |
| X1 | 8 | Legs | 2528,624 |
| X2 | 1 | Body | 1600,1154 |
| X2 | 6 | Helmet | 3744,1426 |
| X2 | 7 | Legs | 7112,4802 |
| X2 | 8 | Arms | 1480,658 |
| X3 | 1 | Helmet chip | 2496,626 |
| X3 | 2 | Legs | 5552,642 |
| X3 | 3 | Arms chip | 6872,1154 |
| X3 | 4 | Legs chip | 4568,610 |
| X3 | 5 | Body | 1240,642 |
| X3 | 6 | Body chip | 1344,1922 |
| X3 | 7 | Helmet | 3560,642 |
| X3 | 8 | Arms | 3016,386 |

The original actor overwrites event-record XY from its stage table during
initialization. The exporter must reproduce those coordinates when the world
controller is integrated; copying event XY alone is insufficient. Original
part masks are helmet01, arms02, body04, boots08. Engine `ArmorParts` swaps the
arms/body bit meanings, so raw mask casts would award the wrong part.

Table extents end at the next table: X1 has9 stage entries, X2 has12, X3 has15.
Reading the whole game's level count as capsule-directory data would decode
adjacent records. X1 stage3 and X2 stage0B reuse an arms index but are special
Hadouken/Shoryuken capsules. X3 stage0A is Hyper Chip with separate admission
requirements. All three are explicitly deferred, not classified as ordinary
arms/part upgrades.

## World-controller integration still open

`BaseEngine.AddCapsule` is still an unimplemented world-actor entry point at this
milestone. Imported levels do not yet run the native entry, hologram/dialogue,
beam, reward and exit sequence. The acquisition API and source extraction above
are foundations for that port, not a claim that walking into imported capsules
already grants upgrades. The level exporter/factory wiring remains part of the
active armor goal. Do not replace that sequence with immediate touch-to-grant.

Native art packets for object4D/4E were extracted with the reusable EnemyExtractor
under `%TEMP%/xsharp-armor-research/ArmorCapsule-packets-20261128`. Reviewed art
composition uses assembly26/88, graphics25/88 and tile bias40hex. Palette38 is
used for X1, E4 for X2 and blue X3, D4 for pink X3. Each capsule has14 assembly
images; X3 blue/pink sheets were visually inspected. Private recipes contain
neutral required sequence placeholders for graphics export only; they are not
controller animations or hitbox evidence. Actual native animation directory
tables are X1 `$AF:B6DB`, X2 `$2F:D75B`, X3 `$3F:DC30`, with5 selectors each.

### X3 source leads for the pending world sequence

The source receipt also retains `$13:C145..C260` and `$13:C591..C5BC`:

- State02 waits for0A8E to clear and calls04CB31 with collider pointerCCB6.
  Success sends commandF1, increments1F4F, saves camera-bound words at7FF000..6
  and applies nonzero stage-specific bounds fromDB06:CD9F.
- State04 first waits for camera X/Y to match their previous values when its
  stage-bound table is nonzero. It queues audio5C through018000 at13:C1F4 (not a
  dialogue-message request), selects
  capsule animation1, then advances to state06 when animation flag80 is observed.
- State06 selects animation2. A nonzero refusal byte7FCFFF routes to state08,
  substate10, without the normal player-entry gate. Otherwise it waits for0A8E
  and04CB31 with pointerCCBA, then writes state08/substate00 and player0A08=08.
- The helper atC591 allocates native actor5C, copies flags11 and the refusal byte,
  and places it at parent integer X,Y+10. It does not create actor4E. Its own
  controller/art must be reviewed rather than treating the extracted reward
  overlay as the hologram. A failed allocation skips this child.

The particle/palette helpers of state08 now have a device-free C# port,
`X3ArmorCapsulePulseControl`, for13:C46F..C587. It preserves old-period reload
ordering, the eight initial particle bursts, subsequent three-burst growth,
one-burst recession, four allocation attempts and emitter RNG only on successful
allocation. Each allocated scene39 child makes a separate velocity RNG call when
it is first updated; see the scene39 section below. Native palette-resource IDs
are emitted rather than guessed RGB tints.
Snapshot restoration preserves both partially elapsed clocks and rejects invalid
counters before replacing state. These helpers are not yet wired to a world
capsule; they neither admit a player nor award equipment by themselves.
Seventeen device-free cases passed, including allocation capacity0..4, exact
early growth/palette update boundaries, normal/chip palette IDs, both clamps,
mid-cycle snapshot continuation and rejection of malformed counters. The broader
capsule/armor/helmet/command-dash group passed187 cases. No native frame-trace
or rendered beam equivalence is claimed by those source-derived tests.

### X3 accepted sequence and reward overlay

`X3ArmorCapsuleAcquisitionControl` now ports the accepted state08 sequence at
`$13:C278..C45B`, independently of devices. The host must first complete the
entry/admission/dialogue states; constructing this control is not a substitute
for those checks. Its boundaries describe the operations the world adapter must
perform, including alignment/input reset, object load-set save/restore, overlays,
exit pose, forced walkout and final camera/palette/control restoration.

- The beginning update queues1B and requests player palette100. Twenty later
  updates restore the original object load-set selector and initialize the beam.
  Native1F18 is an object resource selector, not an audio-volume setting.
- The beam charges for255 updates. At remaining20 it requests incoming overlay
  actor4E. The expiry update still advances particles but skips the palette call.
- Recession follows the live child's main state02. The native assignment128 to
  the timer is unused here; it is **not** a timeout. Failed/missing child
  allocation takes the normal end-beam branch. That branch requests base beam
  palette162 for an ordinary part orD6 for a chip, not the capsule body palette.
- After30 updates it requests the outgoing overlay; another30 requests the
  player's exit pose; another60 begins the per-stage forced-input script.
  Walkout durations and fresh-press edges preserve the source's decrement,
  fetch and held-input ordering. All eight ordinary part/chip stage scripts are
  extracted, including stage8's208-update fire hold and separate second press.
  Native0200 is Left and0100 is Right; logical keys are stored in the generated
  runtime data instead of forwarding packed event subtypes.

`X3ArmorCapsuleOverlayControl` ports actor4E at `$05:C6C7..C836` for ordinary
parts/chips. It requests the part's dynamic graphics, waits four updates and
initializes the presentation on a separate update. Incoming animation starts
on update7, queues2B once, requests the reward on updates70 **and71**, displays
the terminal marker on74 and removes on75. The host must call the idempotent
`TryAcquireX3ArmorCapsule` at each reward request. The outgoing overlay skips
the graphics wait, starts on2, has no reward/sound request, displays its terminal
marker on14 and removes on15. Update numbers count the child's first controller
call as1, not its allocation frame.

The four semantic parts select animation and frame-table directories8D..90.
The draw path `$03:8FA4..8FDF` uses actor16/17, not the98 written into actor10.
The previous note calling98 the sprite assembly was incorrect: directory98 has
only two images and cannot supply this overlay's30 images. The control's
`SpriteAssembly` now reports the actual part-specific directory, with all30
source assembly records and their hashes retained in the regeneration receipt.
Their timelines share addresses in the pinned revision, while their graphics
resources differ: requestsC0/C2/C4/C6 at `$86:F483..F48A` load graphics94..97
through `$86:F6CC..F6E3`. Normal parts and matching chips use the same part timeline.
Presentation initialization samples integer player X/Y once with offset(0,-64).
The adapter must preserve this origin and supply the source art/palette resources;
the control does not synthesize images or recolor a different part's graphics.

`EnemyExtractor --x3-capsule-art` now composes the complete presentation without
using the older heuristic enemy packets. The data-only X3 asset assembly embeds
seven PNG/JSON pairs under `Capsules/X3/`: both body colors, the hologram and four
part overlays. Its source loader replays the split upload of common graphics98
through08:D7C9, alongside the individual94..97 upload. The15 common tiles occupy
96..103 and112..118; they are not contiguous. All159 frames across the seven
sheets resolve their tile coverage before writing. A missing tile fails export
instead of producing an apparently successful transparent frame. The exported
metadata retains frame origins, source revision, palette and upload provenance.
These resources prepare world integration; they do not make `AddCapsule` functional.
The extractor suite passes77 cases, including scatter destinations, source
offsets, queue-drain/zero markers and malformed-layout rejection. Two exports
produce identical bytes for all14 assets. The X3 asset package builds without
warnings/errors; inspection of that built assembly confirms14 embedded resources
and159 frames. The266 controller/equipment regressions remain green after the
frame-table correction. Body and helmet-effect atlases were visually inspected;
the remaining original-game palette/scene comparison is still a separate check.

Regenerate/check the timelines, eight walkouts and source receipt with:

```powershell
python tools/parity/extract_x3_capsule_overlay.py --rom XSharp/Assets/ROMs/ZeroIsJegue.mmx
python tools/parity/extract_x3_capsule_overlay.py --rom XSharp/Assets/ROMs/ZeroIsJegue.mmx --check
```

The receipt is [x3-capsule-overlay-source.json](x3-capsule-overlay-source.json).
Both controls support validated snapshots, including partial loading, particle,
palette, animation and walkout intervals. Tests compare each image/duration and
each walkout input against the extracted receipt, and exercise actual acquisition
API callbacks for mixed loadouts. These are source-derived controller tests,
not original frame traces or a working/rendered world capsule. Hyper Chip's
four-part overlay cycle remains deferred.

The overlay/accepted-sequence group passes63 cases. The expanded capsule,
equipment, terrain, air-dash, helmet, command-dash and startup-options group
passes266. The parent-before-child scheduler fixture acquires the arm chip
once, fills Hyper Charge once, preserves a mixed X2 boots slot and keeps the
weapon selection unchanged. That fixture's allocation/update order is explicit;
it does not establish original object-slot ordering. A world adapter must precache
all body/hologram/overlay/particle art and audio before gameplay. Native dynamic
load requests select already prepared resources in the host; they must not
introduce runtime ROM reads, image decoding or audio loading.

The generic meaning of0A8E, native dialogue presentation and the host world
controller remain to be completed. Actor5C's
entry05:C837 uses sprite89, separately from capsule88/reward4E. The earlier note
calling018000 a dialogue service was incorrect: that entry is the native audio
queue. No original-frame or hosted cutscene claim follows from these static leads.

Actor5C now has a source-derived controller and a hosted presentation component;
see the hologram validation below. The enclosing world capsule and the native
text-window service remain separate unfinished integration work.

## Validation

The focused equipment/acquisition run passed99 tests; the broader armor/buster/
profile/package run passed689 with one existing skip. Tests cover source-family
selection on all base profiles, mixed slot preservation, both native chip refusal
reasons, no duplicate refill, native resource grants, invalid source/chip requests,
and the independent free authoring path. `--check` verifies the source receipt
against all three pinned ROMs. These tests do not validate the unfinished world
controller, its cutscene timing or a complete original-game playthrough.

The actual D3D9 engine's `--armor-capsule-acquisition` smoke also passed with
an imported Sponge package, muted output and no runtime ROM. It acquired all12
ordinary parts, checked X2/X3 resource fills, rejected a second X3 chip and
restored equipment/resources from a full save. Sprite-sheet and sound-buffer
counts remained unchanged after the level precache.

The acquisition-persistence milestone adds48 focused ownership cases across
demo, Sandbox and campaign, including mixed replacements, removed chips,
startup-provided normal parts and rejection without duplicate resource refill.
The combined acquisition/equipment/GameManager run passed165 tests; the broader
armor/buster/profile/console run passed730 with one existing skip. The extended
muted D3D9 smoke restores a second full snapshot with every part unequipped,
checks all12 collected ordinary rewards, retains the X3 chip restriction and
rejects duplicate refill without changing the empty loadout or loading assets.

## Hosted X3 reward-overlay validation (2026-12-02)

`X3ArmorCapsuleOverlayEffect` adapts the source-derived actor4E controller to the
engine, using the four data-only X3 package atlases during level precache. Native
graphics requests select prepared resources instead of loading assets mid-level.
The effect samples integer player XY once, applies (0,-64), retains facing/layer,
and calls the idempotent acquisition API on each native reward marker. Outbound
effects deliver neither rewards nor the incoming upgrade cue.

The control and its nested snapshot carry the engine serialization attribute.
Binary tests cover every update across loading, animation, rewards and removal
for all 16 part/chip/direction cases; the focused group passes 80 cases. The muted
D3D9 `--capsule-overlay` smoke passes all four ordinary parts, the arm chip,
outbound presentation, duplicate-reward rejection and Hyper Charge fill. A full
engine save during a visible effect restores its pose/clock and produces the
same next nine updates. Sprite-sheet and sound-buffer counts remain stable and
no ROM is opened at runtime. This validates the child effect's host integration;
the parent world sequence and original rendered-cutscene comparison remain open.

## Hosted X3 hologram validation (2026-12-02)

`X3ArmorCapsuleHologramControl` ports actor5C at05:C837..CA26, including the six
animation scripts, old-phase blink selection, stage-specific facing, eight ordinary-stage
message pairs and both chip-refusal branches. Mouth transitions retain the source
ordering: a held speech update still samples the mouth, and a changed mouth on an
advancing update selects and then advances its animation. All state is independent
of graphics, audio devices and ROM access and supports validated binary snapshots.

`X3ArmorCapsuleHologramEffect` consumes the prepared11-frame assembly89 atlas.
It initializes once in its creation update, retains its stage-specific facing
after spawn parameters are reapplied and exposes scene requests to its parent.
The effect itself never grants armor. Command5B plays in an owned sound channel;
F1 and entity removal stop only that matching sound, avoiding the long exported
capture continuing after retirement. F1/F5/F6 remain audio-queue control requests,
not sample IDs. Both00856D and01802B enqueue through09A2..09D3; routing all high
commands as music or interpreting their complete driver side effects is unproven.

Regenerate the scripts, message tables and hashed source receipt with:

```powershell
python tools/parity/extract_x3_capsule_hologram.py --rom XSharp/Assets/ROMs/ZeroIsJegue.mmx
python tools/parity/extract_x3_capsule_hologram.py --rom XSharp/Assets/ROMs/ZeroIsJegue.mmx --check
```

The receipt is [x3-capsule-hologram-source.json](x3-capsule-hologram-source.json).
The added53 cases cover controller timing, every-update JSON/binary continuation,
stage/admission validation, hosted entity behavior and atlas identity. The full
`XSharp.Tests` run passes5070 cases, with zero failures and34 existing skips.

The muted D3D9 `--capsule-hologram` smoke exercises 17 accepted/refused lifetimes,
visible frames, stage facing, actual voice-channel playback and retirement, and
no rewards or late sprite/audio loads. A full engine save during stage6 speech
restores state, pose and callback requests across the next nine updates. It uses
no runtime ROM. Dialogue-status signals are deliberately supplied by the test:
the native text service02:FCC8, its UI, parent capsule entry/action inhibition,
camera restoration and the full original cutscene are not exercised or complete.

### X3 hologram and player direction

Actor $5C initializes its own attribute from the actor row at $05:C842.
After clearing bits 1–3 and setting bit 0 the value is $21. The prepared
atlas faces left before mirroring. A spawn argument copied from the parent
must not replace the result of this initialization. The ordinary body chip
at $06 and the Hyper Chip at $0A both face right. The equipment condition
that admits the player to a capsule is separate.

~~~asm
05:C873 LDA $1FAE   ; stage number
05:C876 CMP #$0A    ; Hyper Chip
05:C878 BEQ $C87E
05:C87A CMP #$06    ; body chip
05:C87C BNE $C884
05:C87E LDA $11     ; hologram attribute in its own actor record
05:C880 EOR #$40    ; $21 -> $61
05:C882 STA $11
05:C884 LDA $11
05:C886 AND #$40
05:C888 EOR #$40    ; player faces the opposite way
05:C88A STA $0A41   ; player +$69, one request at initialization
~~~

The extractor reads the immediate operands at $05:C877 and $05:C87B.
The parent handles the player's direction once on the initialize request,
including when an authored dialogue entity owns the text. The world check
compares both directions during the wait. This does not assert a pixel
match across the rest of the cutscene.

## Source-derived X3 world sequence (2026-12-02)

`X3ArmorCapsuleWorldControl` now ports the ordinary actor4D body dispatch at
13:C000..C277 and composes the accepted acquisition controller. It initializes
from semantic stage/reward data, removes collected rewards before presentation,
uses distinct outer and inner contact inputs and gates both on source0A8E.
Its broader meaning remains unconfirmed; the public input is an interaction
suppression flag rather than a guessed character identity or a native subid.

The outer contact requests F1, a scene lock and saving the four camera bounds.
Seven stages install an extracted camera target and wait for convergence; stage2
has a zero override and bypasses that wait. The waiting dispatch freezes the body
animation. Opening selects animation1, queues5C and advances its one-update frame
in that same update. The terminal80 marker is tested before animation advance:
hologram allocation is requested on the following update, once, not retried on
every open-body update. The child uses the parent's integer position with Y+10.

An accepted capsule waits for a separate inner contact before capturing X and
starting acquisition on the next update. A refused chip instead enters an open
wait without capturing X or awarding anything. The body animation is held through
acquisition and resumes afterward. Despawn input represents the native general
culling helper, not simple viewport invisibility. The host remains responsible
for that helper, the contacts, scene effects, camera convergence, allocating the
hologram/overlays/beam, executing forced input and the stage-specific exit hooks.
The model does not grant armor directly; the child reward markers retain ownership.

The three body scripts, eight reward/position/camera associations and hashed code
spans regenerate without an emulator:

```powershell
python tools/parity/extract_x3_capsule_world.py --rom XSharp/Assets/ROMs/ZeroIsJegue.mmx
python tools/parity/extract_x3_capsule_world.py --rom XSharp/Assets/ROMs/ZeroIsJegue.mmx --check
```

See [x3-capsule-world-source.json](x3-capsule-world-source.json). World, acquisition
and pulse state now support the engine's binary serialization. Walkout tables
are static source data, selected by stage after restoration, rather than an
instance-owned generated script array in each save.

The added59 world cases cover all eight accepted stages and both refusal reasons
on all four chip stages, the camera/animation gates, held body pose, invalid-state
rejection and every-update binary/JSON continuation through completion. Explicit
parent-before-child scheduling tests compose the hologram and reward controls and
balance the two separate scene locks. This is a model contract, not evidence of
original object-slot scheduling. The full suite passes5129 tests with34 existing
skips and zero failures. All source extractors remain reproducible with `--check`.
No hosted world capsule, real dialogue service, native contact/culling parity,
rising presentation branch or Hyper Chip sequence is claimed by this milestone;
`AddCapsule` and the corresponding level-export integration remain unfinished.

## X3 text-window source and message assets (2026-12-02)

The hologram's02:FCC8 call allocates actor2A in the separate32-byte scene pool
(1818..1D17), increments the scene lock, and passes center(128,80), half-extents
(88,48) and the message ID. Its world entry is02:F9E3. It waits for the resource
queue twice, loads font request0E, backs up the text palette and initializes the
window with palette11C. Font decoding and the renderer remain host work; no font
is substituted by this control.

`X3CapsuleDialogueWindowControl` ports that actor's ordinary-stage window lifetime:
each opening update increases each incomplete extent by one. Text starts on the
following update after width reaches88, giving89 opening updates. A continuation
reuses the already-open mask and starts text in one opening update. The printing
task finishing (0060=0) first selects closing; the subsequent dispatch either
retains the mask for a continuation or decreases the two extents. At02:FB43 the
comparison is against ONE changed extent, so ordinary closing finalizes on its
49th update with extents(39,0). Waiting for both dimensions to reach zero is not
equivalent. A busy resource queue can postpone finalization. Clearing1F3F bit7
and releasing locks happen before the separate following cleanup dispatch.

The text is a separate cooperative00:E624 task. Its message directory39:C1BC
points to ASCII glyphs interspersed with commands:80 newline,81 page/input wait,
82 end,86 scroll,87 input-skippable delay,88 character delay,89 tilemap cursor,
8A visibility notification andC0 palette selection. Arguments are consumed as
data, not reinterpreted as opcodes. The11 ordinary capsule programs now live in
the optional data-only X3 assembly as `Capsules/X3/ArmorCapsuleDialogueX3.json`.
They supplement the existing seven art pairs and do not add engine dependencies
to the asset assembly. Extract/check them and the code/hash receipt with:

```powershell
python tools/parity/extract_x3_capsule_dialogue.py --rom XSharp/Assets/ROMs/ZeroIsJegue.mmx
python tools/parity/extract_x3_capsule_dialogue.py --rom XSharp/Assets/ROMs/ZeroIsJegue.mmx --check
```

The receipt is [x3-capsule-dialogue-source.json](x3-capsule-dialogue-source.json).
Ten focused cases validate window timing, resource waits, continuation reuse,
binary/JSON saves and extracted bytecode identity/command coverage. The text
interpreter, native font/background rendering, HDMA mask output and actual world
service adapter are still unfinished; this is not a working in-game dialogue UI.

This investigation also corrected the hologram's speech-selection port.05:C943
loads OLD37 after comparing new1F51: a changed old zero selects animation1, and
a changed old nonzero selects2. Selecting from the new mouth value inverted both
ordinary pause/resume transitions. The regression now has64 independent cases
which execute05:C92D..C95E from the receipt's original bytes with bounded65C816
instruction semantics and observe the two animation-service calls. Held speech
still samples the new value, and an ended window advances dispatch without
sampling it. The complete unit suite passes5203 tests with34 existing skips and
zero failures. These tests do not establish full original-rendered cutscene parity.
The rebuilt X3 asset assembly contains15 capsule resources, including the dialogue
program JSON. The muted D3D9 hologram smoke passes its16 cases again after the
speech fix, including save/callback continuation and no late assets or runtime
ROM. Its dialogue inputs remain simulated; it does not exercise the new window
control or supply the still-missing text interpreter/renderer.

## X3 text interpreter and native glyph canvas (2026-12-02)

`X3CapsuleDialogueTextControl` now executes every command used by the11 ordinary
capsule messages. It emits ordered native BG3 word-addressed tile writes, row
clears and scroll updates, together with the original text sound1E. It has no
renderer, audio backend, implicit input polling or ROM dependency. Unsupported
commands, truncated programs and snapshots for another program fail explicitly.

The task startup, visibility notification, per-character/batch waits, page waits,
arrow blink, input-skippable delays, cursor/palette changes and scrolling preserve
their separate native yields.87 always yields once before sampling input; a zero
argument then wraps the scheduler countdown to256. Character delay0 instead
bypasses its yield. Start also satisfies E972's advance-input predicate and sets
the next post-character batch to8. Scrolling advances2 pixels per eligible update,
clears a row when the8-pixel boundary changes and preserves the final extra yield
unless1FB3 suppresses it. The new source receipt includes the scheduler/start
helpers used to establish these contracts. Text task X30's header is0060; do not
mistake scheduler task X60 (which also hosts graphics decoding) for the game task.

An independent test-only65C816 executor now runs the receipt's actual00:E624 task
bytes against every extracted message. Font, sound and cooperative yield services
are explicit boundary substitutions, and the original task's queued DMA packets
are decoded from RAM. Every yielded tile/scroll/sound command and mouth/visibility
signal matches the C# control for the exercised changing input contexts. This is
not a SNES device/scheduler emulator or a full-game frame-parity claim.

The interpreter has every-update binary/JSON continuation tests across all11
programs.32 additional cases connect it to the window and hologram, exercising
all accepted/refused dialogues under both explicit host scheduling orders. They
derive dialogue completion from the real text/window controls instead of an
invented status timeline and check message reuse, scene locks and retirement.
Original game-task/actor-pool ordering still belongs to the world adapter audit.

Font request0E resolves through86:97BB to86:9881: a raw0900-byte transfer from
3E:8000 to VRAM word0000. In mode1 this is the BG3 2bpp text layer,144 tiles.
Palette request11C resolves through86:829C to86:85F0 and loads16 colors from
0C:A6A0 at CGRAM0. Both transfers are checked against their source descriptors
before extraction. The optional X3 assembly now also carries
`ArmorCapsuleFontX3.bin` and `ArmorCapsuleTextPaletteX3.bin`; the same extraction
command above regenerates/checks them and records their hashes in the message
asset and source receipt.

`X3CapsuleDialogueCanvas` applies the ordered commands to its prepared native
tilemap and renders a transparent256x224 glyph layer through the shared
`SnesTileRenderer`. It uses the extracted font and palette, not a system font.
Rendering accepts a reusable pixel buffer; drawing performs no asset access.
Malformed batches are rejected before any canvas mutation. Its VRAM/palette and
scroll survive engine binary serialization. Tests independently decode all144
tiles and their flipped pixels, check scroll/row-clear word addressing and saved
canvas continuation, and verify both asset hashes. The first message page was
visually inspected from the interpreter/canvas output. To export that diagnostic
page during its test, set `XSHARP_CAPSULE_TEXT_PREVIEW` to a PNG output filename.

The full suite passes5279 tests with34 existing skips and zero failures. This
closes the device-free text-task and glyph-layer implementation for the capsule
subset. It does not connect `AddCapsule`: world contact/culling, camera/player
requests, scene child scheduling, mask/scene composition and native audio-control
side effects still need host integration. No live BizHawk investigation was
needed for this milestone; original rendered-cutscene parity remains unproven.

## Hosted native dialogue HUD (2026-12-02)

`X3CapsuleDialogueHUD` now connects the prepared text/window controls to the
engine's actual HUD drawing path. Its precache validates all11 programs, font and
palette hashes and creates one mutable RGBA texture before gameplay. Updates use
the prepared program bytes; drawing uploads into that same cached texture. The
uncropped frame intentionally retains it instead of creating a separate static
crop. A native dialogue HUD is a single active scene presentation per engine;
invalid message requests and duplicate HUD creation emit nonfatal warnings.

`X3CapsuleDialogueCanvas.RenderWindow` composes the black ordinary-stage window
and clips the glyph layer to its mask. Horizontal WH0/WH1 bounds are inclusive;
the middle HDMA span has2*half-height rows. The presenter centers this native
surface in camera units, retaining glyph proportions on wider logical viewports.
`StageSize` is the scaled render target and cannot be used for its world-space
HUD offset. Actual visual inspection caught and corrected that coordinate mixup.

An enclosing scene prepares it explicitly:

```csharp
// In the level's load/precache callback:
engine.PrecacheEntityAssets<XSharp.Engine.Entities.HUD.X3CapsuleDialogueHUD>();
// At the scene's message request:
var hud = engine.Entities.Create<XSharp.Engine.Entities.HUD.X3CapsuleDialogueHUD>(
    new { InitialMessageId = (byte)0x0B }).Target;
hud.Spawn();
```

For consecutive messages, set `ContinuationPending` from the hologram request
and call `OpenMessage` when `CanOpenMessage` is true. The retained canvas/window
handles the native reuse path. `InputOverride` supports deterministic host tests;
normal use reads player keys. `TextTaskRunsFirst` exposes the host scheduling
choice without claiming an audited native game-task/actor-pool order. The
enclosing world controller still owns movement/camera locks and high audio
commands. `IX3CapsuleDialogueSignals` provides the hologram's primitive signals:
assign the HUD to `X3ArmorCapsuleHologramEffect.DialogueSource`. The saved entity
reference resolves after full restoration. Headless/non-HUD providers can supply
the same interface, and the existing explicit `DialogueState` remains supported.

The muted D3D9 `--capsule-dialogue` smoke passes a normal message and a three-message
chip-refusal sequence with actual window/text/hologram signals and native cues.
It saves during a visible page, restores the engine, verifies the dialogue entity
reference and compares the next nine controller updates and rendered texture
hashes. It also requires real nonblack glyph pixels and the logical HUD offset;
a stable empty or offscreen surface is not a valid result. The screen capture
was visually inspected. Sprite-sheet and sound-buffer counts remain constant;
no runtime ROM is used. This is an isolated hosted scene in an imported test map,
not a placed world capsule or original rendered-scene equivalence proof.

The native typing cue is now identified as X3 Common1E (`Dialogue Text`), from
00:E712/714 and the non-shadow path00:E6F4..E724. Its extracted clip and individual
manifest were renamed together, references/cache metadata were updated and the
tracked [filename map](../native-audio-renames.md) retains original/new identities.
The naming test verifies aliases, hashes and resumable cache identity. The rebuilt
asset package and hosted dialogue pass again with the renamed clip. The full
`XSharp.Tests` suite passes5288 cases with34 existing skips; all8 focused sound
naming cases pass. World capsule placement/admission, camera/player ownership,
beam/overlay scheduling and original-game scene comparison remain unfinished.

## X3 scene39 beam particles and scene input (2026-12-02)

`X3ArmorCapsuleParticleControl` ports scene-pool actor39 at39:B64C..B6C3,
including the actual02:D6F8/02:D78F Q8 motion helpers. The dispatcher is
00:F527 slot39, through00:F6BD; it is independent of enemy/projectile slot39.
The emitter allocates from the32-byte scene pool using02:D859. Successful
emission consumes one RNG word for X at13:C4BA; the child's initialization
consumes another at39:B67E for velocity. These are separate scheduled calls.
Failed allocation consumes neither child's RNG call nor its motion update.

The velocity table86:DF21 supplies eight signed Q8 values. The child subtracts
`random & 0x7FF`, sets acceleration0040, and falls through into movement on the
initialization update. Subsequent updates test the old integer Y against the
saved `(initialY + 40) & 0xFFFF`, then accelerate and move. The threshold update
still moves/draws; state04 removes the child on the next update. There is no
generic lifetime, gravity clamp, terrain collision or animation advance.
Animation3 of assembly88 selects image12 throughout the particle's life.

`X3ArmorCapsuleParticleEffect` presents that controller using the prepared
fourteen-frame capsule assembly, retaining sampled integer X, source-facing
direction and Q8 Y. Both base capsule palettes are precached. The world host
still owns the palette pulse, allocation limits and scene-pool scheduling.
Runtime simulation neither opens a ROM nor loads a new image after precache.

Regenerate and verify the source table/receipt with:

```powershell
python tools/parity/extract_x3_capsule_particle.py --rom XSharp/Assets/ROMs/ZeroIsJegue.mmx
python tools/parity/extract_x3_capsule_particle.py --rom XSharp/Assets/ROMs/ZeroIsJegue.mmx --check
```

The receipt is [x3-capsule-particle-source.json](x3-capsule-particle-source.json).
Sixty-four cases execute the original actor/motion opcodes independently of the
port, covering all eight growth values, RNG mask boundaries and16-bit Y wrapping.
Every exercised update has binary and JSON continuation. Entity tests cover
spawn-update deduplication, native image selection, direction, RNG count and
retirement. The opcode executor uses actual direct page1818, separate from
absolute scratch0000; merging those spaces would corrupt the actor state.
Drawing/animation-service boundaries are intercepted, so these tests do not
prove PPU output or whole-game scheduling parity.

Scripted scenes can now request `PlayerInputOverlay.ReplaceInput`, replacing
held buttons and forced presses rather than OR-ing them with live controls.
`Player.PhysicalKeys` retains physical/demo commands; the native dialogue HUD
reads it so Start/action advance remains available during an input replacement.
Existing additive parasite controllers retain their behavior. Priority/removal
tests cover both provider orders and intentional zero-input replacement. These
contracts do not themselves acquire a player/camera lock or finish `AddCapsule`.

Validation for this milestone:79 focused cases pass; the full `XSharp.Tests`
suite passes5360 with34 existing skips. The muted D3D9 `--capsule-particle` host
passes14 cases with full-engine binary restoration of positions, controllers
and RNG continuation, no runtime ROM and no late assets. Its capture was
visually inspected. The existing two-case `--capsule-dialogue` host also passes
after the raw-input change. These remain component hosts: placement/admission,
solid capsule contacts, player/camera ownership, native player poses, palette
pulsing and complete original rendered-scene equivalence are unfinished.

## Placed ordinary X3 capsules (2026-12-02)

`ArmorCapsuleX3` now hosts the ported body/hologram/text/acquisition controllers
as the authored entity `func_capsule_x3`. The importer translates the eight
ordinary stage programs into a named `Sequence`, source-table `origin` and
nullable `CameraTarget`. No packed event ID or subtype is exposed by the entity.
The legacy X3 factory also delegates ordinary stages1..8 to this implementation.
X1/X2 capsules and X3's Hyper Chip are still separate, unfinished programs.

| Sequence | Source stage | Reward |
| --- | --- | --- |
| HelmetChip | 1 | Helmet enhancement |
| Legs | 2 | Leg armor |
| ArmsChip | 3 | Arm enhancement |
| LegsChip | 4 | Leg enhancement |
| Body | 5 | Body armor |
| BodyChip | 6 | Body enhancement |
| Helmet | 7 | Helmet armor |
| Arms | 8 | Arm armor |

The placed host checks GameManager admission, presents the opening, starts the
hologram/dialogue, aligns the entering player, allocates the source-timed beam
particles and incoming/outgoing reward overlays, then supplies the walkout input.
The overlay's native reward marker commits equipment/inventory, not proximity
or an arbitrary delay. Collected capsules remove themselves on subsequent spawn.
Camera focus/bounds and the prior player input/static/invincible flags are retained
and restored. Killing the owning capsule also releases its scene and children.
Acquisition waiting currently uses a static player adapter. The source-derived
exit celebration is now projected separately; see the player-action section below.

The two collision components use86:CC96/CC9A for closed geometry and CC9E/CCA2
for open geometry: the upper region is50x30 at offset(-25,-45), and the lower
region changes from36x64 at(-18,-18) to36x20 at(-18,28). These are functional
engine compound solids. They do not yet reproduce04:BFAE's bounded per-update
pushes or04:CA30's expanded side-contact flags. Keep this distinction from exact
collision parity. Palette pulse resources, native music-control messages,
post-acquisition stage hooks at13:C5BD, player poses, OAM priority/composition,
scene-pool capacity/lag and native actor/task scheduling remain parity work.

Named entity loading now applies properties before `Place` creates sprite
resources, and honors `SpawnOnNear`, `Respawnable` and `SpawnOnlyOnDirection`.
Using the default Legs factory before applying a pink sequence would retain a
blue prepared sheet; both base/chip named placement tests cover this ordering.
The package loader uses the typed schema rather than exposing a subtype factory
for this entity. The exporter remains independent of the engine assembly.

The muted `--capsule-world` host passes all eight accepted programs and a
missing-part refusal. It checks actual dialogue, particles, reward/inventory,
walkout, collected-capsule suppression, restoration of camera/player flags, no
late assets and no runtime ROM. Full binary continuation crosses the hologram's
instance callback into creation of the real text HUD, and also covers charge
particles/RNG. The Arms walkout exposed a restored-forward-reference bug; see
[the factory repair](../development/save-state-entity-references.md).

`--capsule-native-placement` separately passes startup of all eight production X3
packages and their named sequence/origin/palette/proximity metadata. It does
not play through the original capsule rooms or establish rendered-scene parity.
The full unit suite passes5373 cases with34 existing skips; the focused named
placement/export/I/O group passes11 cases. The regeneration helpers pass17 cases.

All eight modified X3 packages were regenerated from the supported ROM. The
automatic pipeline now also converts each final hooked package to `.xproject`,
recompiles it for validation, and publishes a protected local editable snapshot
under `XSharp.LevelSandbox/Assets/LevelSources/X3/NN/NN.xproject`. Snapshot
manifests preserve editor identities for unchanged inputs, detect converter
updates and refuse overwritten authoring edits. These regenerable duplicate
assets stay ignored; copy a directory elsewhere before editing. See
[regeneration](../../tools/levels/README.md) for commands and `--check`.

## Ordinary X3 capsule palette programs (2026-12-02)

`EnemyExtractor --x3-capsule-art` also extracts the13 palette requests used by
the ordinary acquisition. `ArmorCapsulePalettesX3.json` retains raw BGR555
colors, descriptor/source addresses, destinations, aliases and01804A..80B7
loader bytes with a SHA-256. The engine reads this prepared packet during
precache, validates all programs before allocating palettes and switches among
immutable named palettes during gameplay. It never opens a ROM or creates a
palette on a pulse update.

01805B resolves the byte-offset resource through86:8180, then reads four-byte
rows: count, source word in bank0C, destination color index. A zero count ends
the list.01804A adds X to each color destination (it doubles X for the WRAM
byte offset). The acquisition's `X=30,Y=40` therefore writes bankB0, rather than
overwriting bank80. That auxiliary bank is extracted/prepared but has no sprite
consumer in the current static player acquisition adapter; its native player
pose/effect remains pending.

| Resource | Color destinations | Use |
| --- | --- | --- |
| E4 | 80 | Hologram/reward-overlay scene colors |
| A0 | 80 | Cyan-white retirement ramp |
| 100 | 90 | Initial X colors at acquisition start |
| 162/164/166/168 | F0 and90 | Ordinary beam and X pulse |
| D6/D8/DA/DC | F0 and90 | Chip beam and X pulse |
| D4 | 80 | Retained pink body art source |
| 40 with offset30 | B0 | Auxiliary acquisition palette |

168 aliases164 and DC aliasesD8. Resolving only the first descriptor row loses
the X-bank change. Native body4D sets actor11=3F (OBJ palette7); scene39 children
copy its attributes. Hologram5C clears palette bits with TRB0E and sets bit0
at05:C84C..C852. Overlay4E clears the same bits at05:C71B..C72A. All parts of
assemblies88/89/8D..90 have zero palette bits1..3, so their geometry does not
select a different OBJ palette per part. Actor attributes are queued separately
from frame geometry at03:8F85..8F90. These source facts keep beam flashes away
from the hologram and overlay bank.

The placed capsule owns a scene-local projection of those banks and propagates
writes to existing and newly allocated children. X's temporary palette is an
`IPlayerPaletteEffect`: its last live provider wins without changing the
underlying equipment/charge palette. Release/removal returns to that underlying
palette, including equipment acquired during the scene. The player projection
preserves the previously verified native1/13-to-authored13/1 mapping and leaves
the authored atlas's other16 entries unchanged. This does not establish the
native auxiliary-pose bank or every mixed-profile armor composition.

The new manifest must be present inside the actual mounted `XSharp.Assets.X3`
assembly. The Sandbox's project reference rebuilds and copies that assembly;
regenerating files alone does not update a running process. A package build now
fails early if the manifest source is missing, rather than silently omitting it
through the resource wildcard. This addressed a test during development that
loaded the old assembly after the new palette consumer was added.

### Camera proximity regression and Sandbox testing

The placed capsule must remain `CheckTouchingEntities=true` while dormant and
alive. The partition registration is gated by that flag; disabling it during
`OnCreate` made the typed placement invisible to the camera's proximity query.
The previous direct-spawn world host bypassed that path. Named-placement unit
tests now query the dormant partition (both blue and pink), and the production
package host moves the camera to the capsule without invoking its `Spawn` method.

For Buffalo choose X3/stage2 with the X3 asset package mounted and no X3 Legs
already equipped/acquired. The capsule is authored at(5552,642). There is no
activation convar. The console's `player_armor_legs` query shows the current
boots; `player_armor_legs none` removes startup equipment, and `restart` reloads
the placement with that admission. If a capsule reward was actually collected,
the GameManager deliberately retains it across normal level restarts. Explicit
console removal now also resets that slot's acquired part/chip flags, so
`set player_armor_legs none` followed by respawn/reload allows another test.
Ordinary C# unequipping and save-state restore still preserve ownership.
`noclip` can help reach the room,
but disable it before approaching/entering the capsule: native interaction is
suppressed while NoClip is active. Chip capsules additionally require their
corresponding ordinary X3 armor part and reject another installed native chip.

Validation: the full unit suite passes5383 cases with34 existing skips. The
named blue/pink partition assertions failed before the registration fix and
pass afterward. The muted D3D9 world host passes all eight accepted programs
and the missing-part refusal, checks every prepared pulse color, all four
selectors, independent scene banks, no late palette/sheet/sound creation and
binary scene/particle palette plus RNG continuation. Production-package camera
approach passes for all eight stages without explicitly spawning the capsule.
The Sandbox builds with zero warnings/errors; its copied engine DLL hash matches
the rebuilt engine, and its X3 asset assembly contains the13-program manifest.
These checks do not prove native player poses or original rendered-scene parity.

## X3 player celebration, outer lock and dialogue theme (2026-12-02)

13:C145 invokes04:D1CA on the outer contact before waiting for the camera and
opening animation. The host now acquires the player's input/velocity lock at
that request instead of waiting until the hologram is created. This prevents
the player walking farther into the capsule while it opens. It does not yet
port every ground/air branch of native wait action1E or its exact actor-order
handoff; those remain physics parity work.

13:C3CA requests04:D217 after the outgoing-overlay delay. That writes action38;
04:A106 selects animation84 and tests its old animation flags before advancing.
The extracted3F:CE0A script holds image50hex through durations8,1,48,32 with
flags00,01,00,80. The flag01 update plays common cue1D and invokes04:B127;
flag80 returns to the ordinary player action on the following update. Counting
initialization, the cue occurs on player update10 and completion on update59,
before the body's60-update release delay begins the walkout.

The player pose is composed from the original raw DMA descriptors and independent
armor geometry, not adjacent authored-atlas crops. `IPlayerPoseEffect` provides
a prepared presentation override without advancing simulation from a draw call
or altering the physics hitbox. X3/no-armor and X3 part combinations have native
layers. The subsequent trilogy celebration extraction below also supplies X1/X2
layers in this X3 scene. This closes the mixed celebration binding gap, while
other mixed-armor poses remain part of the broader pose audit.

04:B127 requests graphics transfer16, then allocates scene32 actor10/subtype22.
Its definition at06:D966 selects spriteA3/animation0. Source transfer06:98A1
uploads256 bytes from2E:FE20 to VRAM word6300 and64 from2E:FF20 to6400.
04:B14D supplies tile offset10; the extractor removes the same16-tile offset
when composing the four glint frames. Runtime mapping9B is not graphics ID9B.
Generic handler02:F263 initializes without drawing;02:F2CE tests terminal
flags before advancing/drawing. The effect stays at the sampled player origin.

Regenerate the controller receipt and data separately from the art:

```powershell
python tools/parity/extract_x3_capsule_player.py --rom XSharp/Assets/ROMs/ZeroIsJegue.mmx
python tools/parity/extract_x3_capsule_player.py --rom XSharp/Assets/ROMs/ZeroIsJegue.mmx --check
```

The hologram's common5B cue now explicitly repeats on its dedicated channel5
until its native F1 retirement request/removal stops that matching source.
Native sound requests can opt into repetition: an authored manifest loop takes
precedence, otherwise the prepared clip repeats from zero. The subsequent5B
extraction correction now supplies its complete native sequence and intro/loop
metadata; it no longer repeats the truncated15-second preview. See
`docs/native-audio-loops.md` for the source header and timing limits.
No decoding or resource creation occurs on a repeat boundary.

## Mixed-family celebration layers (2026-12-02)

The three source scripts share the raised-arm image50hex and durations8/1/48/32:
X1 AF:A2C5, X2 2F:A41E and X3 3F:CE0A. X1's normal player upload table is
85:A597; X2's is05:9609. X1 records have five bytes with the destination high
byte last; X2 uses six-byte raw-ROM source records and a16-bit destination.
Both frame80 lists are complete: no previous gameplay/PPU upload is needed.
Each family's own00/18/5D/5E/5F assemblies provide base/helmet/arms/body/legs.
All part palette bits1..3 are zero in these reviewed layers.

The reusable EnemyExtractor mode emits two small PNG/JSON assets per family:

```powershell
dotnet run --project EnemyExtractor -- --rom XSharp/Assets/ROMs/ShittyDash.mmx --capsule-celebration-art --output XSharp.Assets.X1/Capsules
dotnet run --project EnemyExtractor -- --rom XSharp/Assets/ROMs/BestGame.mmx --capsule-celebration-art --output XSharp.Assets.X2/Capsules
```

The JSON retains the exact ROM hash, script bytes, source frame addresses, DMA
rows and native palette colors. PNG colors instead encode Player.PALETTE index
identity: native programs can duplicate colors (including X1 whites) or replace
them temporarily. Baking those colors would collapse distinct indices or lose
pixels in the renderer's color-to-index conversion. The scene's prepared player
palette supplies displayed colors; X3's existing white-index conversion remains
specific to its own native layers.

X1/X2 data-only assemblies embed their own assets. During capsule precache,
registered optional packages supply the foreign layers; an X3-only host still
loads without those packages. PlayerPoseOverlay permits independent source sheets
for arm, leg and body layers while retaining its original constructor. Selection
uses only prepared sheet names, in base/arms/legs/body order; chips share their
family's geometry. Mount optional content before capsule precache, as with other
level dependencies.

Validation covers625 loadouts (none, each family and X3 enhanced per slot), missing
optional packages and real D3D9 indexed-pixel/origin checks for all ten new layers.
The muted world host passes a mixed X1 helmet/body, X2 arms and X3 boots sequence,
including visible crystal, binary/RNG continuation and unchanged asset caches.
The full engine suite passes5406 cases with34 existing skips. These checks do
not establish native X1/X2 capsule scene behavior or every original palette clock.

## Entry centering and grounded pose (2026-12-02)

The ordinary open capsule's13:C242..C259 tests collider06:CCBA through04:CB31.
The collider bytes are `00 0A 02 14`: center offset(0,10), half-width2,
half-height20. This is an inclusive overlap with the player's hurtbox, rather
than a two-pixel point-distance test. Interaction suppression at0A8E is checked
before admission. There is no additional grounded requirement in that branch.

Acquisition initialization13:C27E..C291 copies the capsule's integer X to09DD
and clears input/command fields. It does not write player Y, its X subpixel at
09DC, its vertical speed at09F4, or the ground-contact bit. The player wait
routine04:9379..93D8 separately distinguishes air and floor contact: an airborne
wait uses selector57 and gravity until contact; a grounded wait uses selector50.
Those byte ranges and hashes are retained by the regenerable
`x3-capsule-world-source.json` receipt. The examined code supports horizontal
centering, but does not support an unconditional Y teleport or fabricated
ground contact on admission.

The same receipt retains wait motion06:B2CC (`00 00 00 00 40`):04:AF67
loads zero horizontal/vertical speed and gravity40hex when the airborne wait is
initialized. Selector50 resolves through directory3F:CB64 to3F:CEBD, an idle
blink loop using images0/1/2. Selector57 resolves to3F:CF2A (`04 82 1B FD FF`),
holding image1B in a four-update self-loop. Thus the original wait action itself
continues vertical motion until its floor bit becomes available; it does not
freeze whatever running/jumping image happened to precede the interaction.

The former adapter set `Static=true` and selected a standing state once. Player
AI could subsequently select FALL, while disabled vertical physics prevented
landing on the prepared capsule floor. Capture now clears movement commands,
centers the integer X while retaining the player's subpixel, and keeps vertical
collision/gravity active. The resulting floor contact supplies the grounded pose.
The input lock, invincibility, palette pulses and celebration remain independently
owned and are restored when the scene releases the player.

The muted world host's `--capsule-entry-vy=2` and `--capsule-entry-vy=-2` probes
exercise falling and rising entrants. They require active physics, centered X,
retained subpixels, settled ground contact during the beam, and binary/RNG
continuation while settling as well as during charge and celebration. The host
uses a prepared capsule near the Sponge startup fixture, not a recording of the
original Buffalo room. Exact bounded native solid-helper displacement, the
player wait-action scheduler and original rendered-scene parity remain separate
work; these functional checks do not establish complete capsule frame parity.

Before the repair the falling-entry host fails at the explicit frozen-physics
assertion. After it, rising/falling entries with fractional coordinates, ordinary
grounded entry and missing-part refusal pass. The full engine suite passes5406
tests with34 existing skips. Source extraction also passes its `--check` mode.

## Native capsule overlap displacement (2026-12-02)

The world extractor now retains04:BFAE..C07E,04:CA30..CA51,
04:CC5C..CD64 and the native standing collider06:B404. It generates ten
semantic rectangles: closed/open upper/lower solids, their expanded side probes,
and the outer/inner admission regions. These are prepared data; runtime still
requires no ROM, native event subtype or extraction dependency.

`X3CapsuleCollisionControl` translates inclusive integer overlap and the bounded
displacement portion of04:BFAE. The actor/player position words wrap at16 bits;
summed half-extents use bytes. The returned depth includes the touching edge.
The bounds are deliberately asymmetric:

| Native overlap | Position correction | Native contact result |
| --- | --- | --- |
| Vertical depth at least8 | Horizontal, `min(depthX,7)-1` (maximum6) | Left/right side bit |
| Vertical depth below8, player above | Upward, `min(depthY,3)-1` (maximum2) | Floor bit and actor rider flag |
| Vertical depth below8, player below | Downward, `min(depthY,3)` (maximum3) | Ceiling bit and conditional crush request |

The crush request requires the player's previous floor bit and a clear actor
suppression bit80. The pure controller returns that request without invoking a
renderer, audio backend or game damage policy. The production capsule uses the
bounded position correction before its body update and retains fractional
position bytes. Its compound solids continue supplying engine sweep/floor
queries. Upper collision is skipped while the dialogue owns the waiting player,
matching13:C0C2..C0CB's action1E branch; it resumes for acquisition/celebration.
This adds bounded initial overlap correction and replaces hardcoded rectangles.

Nine focused tests independently execute the retained original overlap and
resolution opcodes. They compare3,960 coordinate cases across all four source
solids, including16-bit wrap, edge contacts and push limits; four additional
cases cover the previous-floor/crush-suppression combinations. The terminal
damage callback is intercepted, not emulated. This evidence proves those helper
results, not a full CPU/PPU emulator or frame-identical actor scheduling.

At this milestone, expanded side flags and player contact consumption were still
pending. The next section records their integration. Replacing general engine
sweep queries where exact native contact timing requires it remains separate
from the source-verified bounded overlap correction.

The world smoke fixture raises the capsule above the map floor and explicitly
requires sprite-floor contact during acquisition. This prevents the map itself
from hiding a missing capsule base. With `--capture=<absolute PNG path>` and
`--capsule-capture-entry`, the host captures the grounded beam phase instead of
the default celebration frame. Keep `--capsule-entry-vy=-2`/`2` to exercise
airborne admission; these options do not bypass production entity controllers.

The isolated-base host passes all eight accepted sequences, chip refusal and
falling/rising entries (11 cases). The results, tested-source/binary hashes and
capture provenance are retained in [the host receipt](x3-capsule-grounded-host.json).
The rendered beam frame below shows sprite-base support after rising admission;
the original Buffalo room is not the fixture shown here.

![Grounded X during capsule acquisition in the isolated Sponge fixture](../development/images/x3-capsule-grounded-beam.png)

## Solid-contact projection into player control (2026-12-02)

13:C0BC sets actor contact bit80 (`LDA #80; TSB2C`) before either solid pass.
That is the crush-suppression bit tested by04:BFAE at04:C048..C05F. Ordinary
capsules therefore do not request crushing damage, even if the player already
has floor contact. The extractor verifies this setup and generates a semantic
`SuppressCrush` constant; it is not an editable native flag on the entity.

`ResolveBody` translates the whole13:C0BC..C0F8 collision portion: resolve the
upper solid, select its expanded rectangle through13:C588, test04:CA30, then
repeat the pair for the lower solid. Player action1E skips the upper pair.
Each side test uses the position already corrected by the preceding helper.
The player receives the union of the ordinary low contact bits; a later expanded
side test replaces the prior side decision.17 source tests now cover the helper
and complete dispatch, including7,920 additional coordinate/phase cases with
open/closed geometry, waiting/ordinary control and previous-floor combinations.

The expanded query writes player bit80 and chooses bit40 according to side:
80 means the object is to the player's right; C0 means it is to the left.
These authorize wall jump across the eight-pixel expansion without pretending
that the player is physically blocked there.04:8529..8534 and04:88E7..88F2
check this object contact before the ordinary04:C988 map-clearance helper.
04:A77D then chooses the away-from-object kick direction. All of those byte
ranges are retained in the regenerated source receipt.

The production capsule now supplies semantic blocking/support and wall-jump
contacts through [the solid-controller API](../physics-solid-controller-contacts.md).
Player AI samples once per update, so a later actor update does not change its
in-flight motion decision. The ordinary floor/rider result contributes support;
upward impulses remain independent, and the native crush suppression is kept.
Contacts and their sampled player state survive ordinary engine save states.

The muted `--capsule-solid-contacts` host uses the real capsule and real player,
with left/right probes37 pixels from its center: outside its ordinary solid but
inside the expanded side region. Both clear-space kicks retain upward and
away-from-object motion. Both roof cases still stop against actual map geometry:
object-side jump admission does not bypass subsequent ceiling collision. Each
case also repeats motion/contact/RNG after a full engine snapshot restore.
The fixture uses the imported Sponge level and its X2 physics profile; it does
not establish original X3 player calibration or original-room rendered parity.

The complete engine suite passes5439 tests with34 existing skips. Exact native
wait-action timing, general sweep replacement/actor scheduling, auxiliary player
palette-bank consumption, high audio-queue controls, X1/X2 capsule programs and
X3 Hyper Chip remain open.

All11 acquisition cases pass again with contact-state continuation included in
the snapshot observations. The four object-contact traces, all acquisition
results, fixture/profile and tested source/binary hashes are archived in
[the contact host receipt](x3-capsule-contact-host.json). The Sandbox engine
binary matches the tested host engine. Earlier grounded-host receipts/captures
remain historical evidence for the preceding milestone.

## Player-owned wait action integration (2026-12-02)

The capsule now requests `X3PlayerWaitControl` through the generic
`IPlayerControlSource` protocol. It no longer calls `StopMoving` in the dialogue
requesting actor update. The next player pass consumes the request, retaining
grounded speed without displacement or initializing airborne speed/gravity with
one stationary update. Native floor transitions, delayed support loss, movement
before terminal clamping and the deferred action00 release are separate branches.
Acquisition still cancels that wait and retains its own centering/settling path.
Upper-body collision now uses the actual wait phase, rather than the broad
scene-ownership flag. The wait state participates in full engine snapshots.

The source receipt, regenerating command, instruction comparison and known
boundaries are documented in [the player wait investigation](x3-player-wait.md).
The instruction harness covers2,100 combinations, and15 focused tests include
JSON/binary continuation and actual headless player control. The muted world host
also observes the actual pending/air/ground/release sequence and round-trips its
state alongside scene contacts, hologram, text, particles and RNG. Rendering the
exact wait images, supporting other dialogue types, replacing general sweeps and
establishing original rendered-room/scheduler equivalence remain separate work.

The follow-up presentation bridge now consumes wait images0/1/2/27 directly
from that controller. `CapsuleWaitArtExporter` regenerates independent native
base/helmet/arms/body/legs cells for X1/X2/X3 from raw DMA/OAM, with explicit
standing-tile residency for the blink's zero descriptor. All625 loadouts x4
images preserve source-family selection, and60 D3D9 crops preserve source
indices, pivots and transparent padding. This replaces the standing/falling
fallback for the built-in projection; custom player sheets keep their own art.
The source investigation and latest receipt are linked from
`docs/parity/x3-player-wait.md`. Original-game rendered-room equivalence,
general sweeps/scheduling and the remaining capsule programs stay open.

## Native capsule audio controls (2026-12-02)

The ordinary X3 scene now consumes F1/F5/F6. Source inspection establishes that
F1 stops effect voices while preserving music progression, F6 fades music out,
and F5 fades it back in. A device-independent controller preserves the original
16-bit accumulator, repeated-command and reversal branches; the hologram's
all-eight-voice theme masks the continuing stage stream until its retirement.
Scene gain composes with pause without changing user volume, source or loops,
and owner removal releases it. The same driver investigation corrects the
trilogy pause amplitude using its nonlinear curve. Details, regenerators,
instruction comparisons and explicit CPU/APU timing/mixing limits are retained
in [the audio investigation](x3-capsule-audio.md). Earlier references to pending
high audio controls describe the previous milestones; full APU scheduling and
per-voice DSP arbitration remain outside this decoded-audio implementation.

## Hyper Chip overlay and batch reward (2026-12-02)

The previously deferred four-part actor4E cycle is now implemented, with native
selector02 restarts, graphic-request boundaries, one sampled position/facing,
per-update reward markers and serialized cycle state. The effect switches among
all four prepared atlases; the engine grants the four chips together and retains
their existing GameManager ownership keys. The special hidden world capsule,
its full visibility gate, outer program and golden player palette remain open.
See [the Hyper Chip investigation](x3-hyper-chip.md) for source addresses,
24 instruction-routing comparisons, image/snapshot tests and the muted hosted
checks. This supersedes older statements that the overlay cycle itself is
deferred, without claiming complete Hyper Chip world integration.

## Hyper Chip world program and golden palette (2026-12-02)

The special stage0A program is now a semantic `HyperChip` sequence with its own
native inventory/full-health admission, position/camera, messages46/14 and
walkout. It skips the outgoing reward child as13:C3B4 does. The exporter and
automatic pipeline generate the named entity in both X3/10 runtime and editable
assets. The original palette selector04:B70A loads01B8 for four chips with the
buster/Hyper Charge; that resource and selector bytes are now retained by the
portable palette exporter. Player precache prepares optional X3 palettes, and
the scene restores the player's normal/golden palette at13:C394 while retaining
the final beam-bank color. Source checks, runtime/snapshot validation, a golden
celebration capture and remaining original-scene equivalence limits are recorded
in [the Hyper Chip investigation](x3-hyper-chip.md). This supersedes the preceding
milestone's pending world/gold items, not its historical evidence hashes.
