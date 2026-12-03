# X1 part-capsule acquisition component

`X1ArmorCapsuleAcquisitionControl` ports the ordinary part-acquisition sequence
at USA87:CCC9..CE3F. It is a device-free component. The ordinary body
controller and prepared body/Dr. Light graphics are now implemented below.
Native dialogue, player wait/celebration and scene-local palette presentation
components are implemented below, together with the beam particle adapter. The
placed world entity and scheduler integration are now connected through the
single configurable `ArmorCapsule` (`func_capsule`, `Game=X1`). Ordinary part
placements are regenerated in all four relevant maps and Penguin's demo alias.
Hadouken is a separate program and is rejected by this controller. Rising
debris/spark presentation and Chameleon's RT-55J defeat gate remain pending;
see [the configuration guide](../development/configurable-capsules-and-dialogues.md).

## Penguin eligibility and hologram facing

The exported Penguin boots capsule sets `RequireStrictX1Dash=true`. It is
eligible only while the selected player is `x1-strict` and dash is unavailable;
equipping boots prevents proximity activation. This is a configurable XSharp
player-profile policy requested for the mandatory boots scene, not a new claim
about the original game's profile system. Other imported X1 capsules and
authored/custom capsules leave the option disabled. The gate is checked both
before proximity spawning and before initializing a directly spawned X1 body.
The regeneration tool checks the property and produces both the binary map
and editable source, including the Penguin demo alias.

Native actor5C facing is established by the graphics-cache attribute, not by
the capsule body's apparent symmetry. At `80:B233..B24D` the VRAM descriptor
produces a value below16; `80:B0F1..B115` combines that with a palette slot and
`20`, leaving sprite bit40 clear. The hologram therefore starts facing left.
`88:A7CC` toggles that bit in stage4 (Arms), and `88:A7DF` writes its opposite
to the player's facing byte. X must face right for Legs/Body/Helmet/Hadouken
and left for Arms. The atlas already contains the unmirrored source art, so
its default direction is left as well. Changing the semantic direction keeps
the existing image orientation and fixes the player's dialogue-facing request.
The hologram source receipt retains both graphics-cache code spans.

Muted DX9 checks exercised both complete non-rising Arms/Legs scenes and all
ten world/portrait routes, including binary continuation and unchanged asset
cache counts. On the regenerated Penguin map, camera proximity spawned the
capsule for unequipped `x1-strict` and kept it absent for `x1` and `x3`.
These are runtime integration checks; they do not certify original rendered
frame parity or the pending rising debris/RT-55J scene gates.

The source receipt retains the pinned ROM SHA1, raw acquisition/pulse code and
all four stage-bound walkouts. Regenerate or verify with:

```powershell
python tools/parity/extract_x1_capsule_acquisition.py --rom XSharp/Assets/ROMs/ShittyDash.mmx
python tools/parity/extract_x1_capsule_acquisition.py --rom XSharp/Assets/ROMs/ShittyDash.mmx --check
```

The sequence emits warmup20, charge255, recede128, outgoing-overlay wait30,
exit-pose wait30 and release delay60. The recede is a fixed counter, unlike
X3's overlay-state wait. Particles still advance on the charge/recede expiry
updates; those updates skip the palette clock. The palette base is160, not
X3's162 or chipD6. Particle allocation failure terminates the burst before
consuming RNG for that failed allocation. Emission offsets are `-16+(word&31)`
and `-24`; each burst has at most four successful allocations.

The walkouts use duration/held-byte pairs selected from86:D36B. This differs
from X3's duration/held-word format. The native byte maps Jump80, Shot40, Up08,
Down04, Left02 and Right01; the importer exposes semantic `Keys`. Chameleon's
stage2 script is empty. Including initialization, the component completes at
updates525/821/645/663 for stages2/4/5/8. These are scheduled actor updates,
not measured original NMI/PPU frames.

X1 and X3 share only the counter arithmetic whose source branches match:
`ArmorCapsulePulseClock`. Existing X3 serialized fields and nested public state
types are retained, along with its game-specific palette bases and outer clock.
No renderer, audio device, entity or ROM is needed to advance the new component.
`X1CapsulePlayerScene.BeginAcquisition` now hosts those boundary requests. The
admitting world body still owns contacts, emergence, solids and camera control.

The scene reserves each particle before consuming its X-position RNG and
queues the prepared child for its own velocity initialization. It applies the
native palette clock, creates both upgrade overlays, requests action38 and the
forehead crystal, then supplies the stage's forced input bytes to the player
pass. The incoming overlay grants the part at its existing source marker;
capture and outgoing presentation grant nothing. End-beam releases player
palette ownership, and completion restores the prior input and temporary
invincibility flags independently of persistent GodMode. Releasing an aborted
scene kills its pending overlay so it cannot grant a late reward.

Only ordinary stages2/4/5/8 are admitted by this entry point. Unsupported
programs and repeated starts fail before changing the player or active state.
The method takes a semantic stage binding and body origin, rather than packed
native entity fields. Hadouken's distinct acquisition program remains pending.

```powershell
XSharp.LevelSmoke.exe --penguin 0 --x1-capsule-acquisition --content-root=<host-output> --asset-package=<X1-assets>
```

The muted DX9 acquisition smoke completes all four ordinary programs in their
source-controlled525/821/645/663 updates, for2654 logical updates total. It
observes beam pulses, incoming/outgoing overlays, marker-bound part ownership,
celebration/crystal and stage-specific walkouts. Full engine binary snapshots
at charge, overlay and celebration checkpoints preserve player/child state and
RNG continuation. A separate interruption after incoming-overlay creation
produces no late reward. Input and temporary immunity flags restore while
persistent GodMode stays enabled. Cache counts remain unchanged, and only the
optional X1 package is mounted; gameplay reads no ROM. These are hosted
component tests on a Penguin fixture, not original capsule-room frame parity.
The placed body, native terrain solids/emergence, camera and admission still
need integration before enabling those capsules in imported levels.

### Native beam particles

`X1ArmorCapsuleParticleControl` follows small-pool actor37 at82:FA6A, reached
through80:F3CF and trampoline80:F55E. Its motion is independent of rendering,
audio and the ROM. Growth0..7 selects signed Q8 velocities from86:E3EA. The
first update consumes one RNG word, subtracts its low11 bits, subtracts40h
from velocity and moves immediately. Native Y subtracts velocity and wraps at
24 bits. The limit compares the old unsigned integer Y with initial Y+40;
the last moving image is still drawn before removal on the following update.

The fixed particle image is12, animation3 of assembly26 atAF:B718
(`08 80 0C FD FF`). `X1ArmorCapsuleParticleEffect` reuses that cell from the
prepared fourteen-frame body atlas. It samples integer X, retains fractional
Y motion and direction, and selects the scene owner's beam OBJ4 palette.
Ending the player's palette ownership does not reset the particle palette.
Its precache includes the body and all reviewed pulse banks; no texture,
palette, sound or ROM is loaded when a particle is spawned during gameplay.

```powershell
python tools/parity/extract_x1_capsule_particle.py --rom XSharp/Assets/ROMs/ShittyDash.mmx --check
XSharp.LevelSmoke.exe --penguin 0 --x1-capsule-particle --content-root=<host-output> --asset-package=<X1-assets>
```

The test oracle executes the retained X1 and X3 particle instructions and their
actual motion helpers. Drawing, animation selection and palette-mapping lookup
are bounded service hooks; this does not emulate a PPU, native pool occupancy
or the complete scene scheduler. All135 focused particle tests pass, including
growth/RNG extremes,16-bit coordinate wrap, every-update binary/JSON
continuation and entity initialization/lifetime. Only the verified motion
arithmetic is shared with X3; existing X3 serialized types and fields are kept.

The muted DX9 host completes all eight X1 growth stages, checks eight actor RNG
words plus the engine's one frame word, and preserves particle controls,
positions, owner references and RNG continuation through a full engine binary
restore. Owner palette164 changes to160 independently of player ownership.
All particles retire with unchanged sound, sprite and palette cache counts and
no runtime ROM. The related capsule-component suite passes900 tests without
failures. These checks use the prepared X1 package and a standalone Penguin
fixture, rather than the original capsule location or an original-game video.

The existing acquisition/pulse controls retain emitter position RNG separately:
allocation succeeds before X-offset RNG, and each child later consumes its
velocity RNG during initialization. The placed body's emitter and native
small-pool scheduling still need integration; a particle test alone does not
establish acquisition-scene or original-game frame parity.

### Native palette programs and scene ownership

`--x1-capsule-art` also regenerates
`XSharp.Assets.X1/Capsules/ArmorCapsulePalettesX1.json`. The reusable extractor
reads every four-byte descriptor through the palette pointer table86:8133,
following the loader82:8011..806D. Source colors are in bank85. The prepared
packet retains raw BGR555 words, descriptor/source/destination addresses, loader
bytes/hashes and the native end-beam restoration instructions.

Scene38 and retirementA0 write OBJ0 (CGRAM80), player100 writes OBJ1 (90),
and pulses160/162/164/166 write both beam OBJ4 (C0) and player OBJ1. Program166
aliases162, including the descriptor pointer. These bindings deliberately differ
from X3's beam OBJ7 (F0), source bank0C and pulse range162..168.

At87:CD7C, the original writes160, then100 plus the current weapon byte0BDB.
Ending the beam must therefore release player palette ownership separately,
while retaining the beam's final bank. `X1CapsulePaletteControl` tracks these
three owners independently. Prepared native-effect colors use five-bit
replication; the player projection retains the authored atlas's1/13 index swap,
five-bit shift and unrelated second sixteen colors. No global palette is mutated.

`X1CapsulePlayerScene` implements `IPlayerPaletteEffect` and exposes the resource
application/restoration operations for its enclosing body. All banks are prepared
while loading the optional X1 package, before the scene starts. The complete
world body and original-game rendered scene comparison remain pending; a prepared
palette packet or component smoke alone does not establish those boundaries.

The palette milestone passes28 focused X1/X3 palette and X1 player cases.
The nine regenerated art/metadata/palette files are byte-identical. The X1
data package and production DX9 smoke host build without warnings/errors.
Muted runtime runs complete two X1-only routes and three routes with mixed
X1/X2/X3 armor. They check actual prepared player palette selection, independent
beam/player release, full engine binary/RNG continuation and unchanged sound,
sprite and palette caches, with no runtime ROM. The smoke command is
`XSharp.LevelSmoke --penguin 0 --x1-capsule-player --content-root=<host-output>`
with one or three explicit `--asset-package=<data-assembly>` arguments.

The initial acquisition milestone passed5,508 tests with34 existing skips. Six added cases
cover all four complete timelines/byte inputs, per-update JSON and binary
continuation, allocation/RNG failure order, and invalid nested-state rejection.
Existing X3 pulse/acquisition tests cover the shared-counter regression.
The source regenerator checks cleanly. This does not prove original rendered
capsule parity or complete X1 capsule gameplay integration.

The component retains no renderer, audio device or executable-host dependency.


## Ordinary body controller and prepared art

The next implementation layer is `X1ArmorCapsuleWorldControl`, ported from
`87:CA7B..CE52`. It now connects the body's entry, rising/idle, camera wait,
opening, inner admission and complete acquisition component. Its stage data,
three animations and ten contact rectangles are generated from the pinned ROM
by `tools/parity/extract_x1_capsule_world.py`; use `--check` to verify both the
[receipt](x1-capsule-world-source.json) and generated C# data.

| Original stage | Part | Initial capsule X/Y | Camera X/Y | Emerges |
|---|---|---|---|---|
| 2, Chameleon | Body | 1752 / 496 | No override | Yes |
| 4, Mammoth | Arms | 2363 / 659 | 2304 / 512 | No |
| 5, Eagle | Helmet | 4040 / 721 | 3840 / 496 | Yes |
| 8, Penguin | Legs | 2528 / 624 | 2480 / 512 | No |

The ordinary source rejects an owned reward at initialization. Hadouken's
stage3 admission/counter/full-inventory program remains separate; it must not
be admitted through these four part bindings.

### Rising and allocation/RNG order

`87:CB6A..CBBA` starts animation0, requests shake40 and moves up two pixels per
scheduled update. It checks the native material at probe `(0,+44)` **before**
moving. A material below34h changes the body to idle, but the crossing update
still moves up two pixels. The first idle update reselects animation0.
The host supplies this material result, rather than the component assuming a
fixed rising duration.

The Chameleon rise requests sound20 via `80:88A2`. This is the regular native
sound entry (also used for heavy terrain landing); it is not a new music track.
Eagle skips that request and the debris helpers.

For Chameleon, `87:CF5D..CFE0` uses the **global** frame phase: every16 updates it
attempts the four large children in descending native variant order
AD/AC/AB/AA. Every4 updates it independently attempts a spark. A failed large
allocation stops that burst, but still permits the separate spark attempt.
Each successful allocation consumes exactly one RNG word for X:
`capsuleX - 16 + (word & 31)`. Y is the original stage-bound capsule Y minus48,
not the currently rising body's Y. The public request exposes semantic child
kinds, not a `subid` entity property. The initialization emergence child is
native object10/variant1D, a separate request from these emitted children.

### Opening and graphics

The outer/inner contact records are `86:D336` and `86:D33A`. A camera wait does
not advance the body animation. Opening requests sound2A, selects animation1,
and tests the old terminal80 flag before creating the Dr. Light child. The
child allocation is a one-time request; failure must not cause a retry every
update. The open body selects animation2, admits the inner contact and advances
acquisition on the following actor update. Acquisition leaves the body animation
stationary until completion.

The standalone C# extractor now supports:

```powershell
dotnet run --project EnemyExtractor -- --rom XSharp/Assets/ROMs/ShittyDash.mmx --x1-capsule-art --output XSharp.Assets.X1/Capsules
python tools/parity/extract_x1_capsule_world.py --rom XSharp/Assets/ROMs/ShittyDash.mmx --check
```

`ArmorCapsuleBodyX1` uses assembly26, graphics25, fourteen frames.
`ArmorCapsuleHologramX1` uses assembly9A, graphics92, eleven frames.
`ArmorCapsuleHadoukenHologramX1` uses assemblyAC, graphics9E, eleven frames,
following the stage3 override at88:A7AD. All three address their resident
graphics at tile64 and use scene palette38.
The exporter validates every tile before writing the atlases and retains
source/graphics/palette hashes and frame origins. The assets are embedded by
the optional data-only X1 assembly. Shared atlas loading now validates each
caller's game/assembly/count, while X3's existing validation interface remains
available. Preparing X1 body/NPC sheets requires no X3 asset assembly.

The world-controller tests cover all four complete acquisitions, per-update
JSON and binary continuation, camera waits, the old terminal marker, owned
admission, terrain crossing, allocation failure and exact RNG order. Atlas
checks reject unresolved tiles and cross-game identities and verify all frame
rectangles fit their PNGs. These are source/component and prepared-asset checks,
not a claim of a completed rendered X1 capsule scene.

**Integration still pending:** the placed X1 entity and regenerable level/editor
binding; X1 compound-solid/contact host and complete scene audio lifecycle;
connecting the prepared player, dialogue, hologram and reward components to that
scene; beam particles/palette host and camera restoration. Native player wait,
celebration/crystal and forced-walkout adapters are now implemented below.
The existing X3 host is not used to fake these missing X1 scene systems, and
ordinary X1 placements remain disabled until that scene is complete.

### X1 player-pass wait, capture and celebration

`X1PlayerWaitControl` ports action1E at81:8B4D. Initialization selects animation22
on the floor, preserving stored speed but requesting no motion. Air initialization
selects28 and loads zero speed/gravity40h from86:B9B1+1E*3. Later airborne updates
use82:8174: unsigned horizontal drag is subtracted, gravity is applied and24-bit
position is integrated. Unlike X3's wait action, X1 neither advances its air
animation nor clamps its terminal speed here. Floor contact selects22 without
moving; support loss advances the old ground animation once and reinitializes
on the next update. The generated Ground/Air scripts retain all source durations.
An independent CPU executor compares840 phase/contact/speed/drag combinations,
including16-bit speed wrap and24-bit displacement, at the animation API boundary.

`X1CapsulePlayerScene` is the player-pass bridge for the enclosing capsule body.
It retains collision/physics, controls wait motion and replaces physical input.
`CaptureAt` mirrors87:CCD4: only the integer X word changes, retaining its fraction
and Y; it requests action1E again instead of freezing the last animation. This
lets an airborne entrant settle naturally on the capsule's floor. The body still
owns admission, contacts, camera, acquisition clocks, palette and reward.

At the acquisition exit marker, `RequestCelebration` switches to action38's
81:92E9 program, animation4E/image80. The old flag01 requests sound2D and a
single forehead-crystal allocation. The source marker occurs on update10;
old terminal80 finishes the player action on update59. The crystal is small-pool
actor10 with semantic celebration behavior (native descriptor2D at86:DDD5),
assemblyA3/animation0, not an enemy with the same numeric ID. It is hidden on
initialization, draws through its four poses and retires on update10.

The standalone art exporter now includes `ArmorCapsuleCrystalX1`. Native request16
loads raw graphics fromAD:8000/AD:8100; the parent maps runtime slot9B to tile08.
That is not compressed graphics9B. Export normalizes the uploads by eight tiles,
checks every referenced tile and retains frame origins and the request records.
The child uses OBJ0, whose resourceA0 supplies the white glint palette from85:B7E0;
it must not inherit Light's green palette38. Source palette words and the child
bank assignment have explicit regression coverage.

Prepared wait and celebration poses support mixed armor families without requiring
other games' asset packages for an X1-only scene. They use the existing player
palette, with independent source sheets per equipped part. The body can call
`BeginWalkout`/`SetWalkoutInput` to replay its native held/pressed script, then
`Release` to restore the prior player input/invincibility flags. The bridge
does not grant inventory. Sound2D shares the existing `Stage Exit Confirmation`
asset; its naming evidence now includes81:9302 without duplicating or re-encoding
the clip. All native action/script bytes are retained in the
[player source receipt](x1-capsule-player-source.json).

```powershell
python tools/parity/extract_x1_capsule_player.py --rom XSharp/Assets/ROMs/ShittyDash.mmx --check
dotnet run --project EnemyExtractor -- --rom XSharp/Assets/ROMs/ShittyDash.mmx --x1-capsule-art --output XSharp.Assets.X1/Capsules
```

The production player-scene smoke exercises floor waiting against physical input,
airborne recapture/landing, celebration, crystal allocation, forced walkout,
prior-flag restoration and full-engine binary/RNG continuation. It runs three
equipment routes with the trilogy packages and two with only X1 registered.
This validates the player bridge; the complete placed capsule body/beam/camera
scene and original PPU comparison are still separate integration work.

This milestone passes5767 core tests with34 existing skips, all79 extractor tests
and10 native sound naming tests. All eight regenerated body/Light/crystal files
are byte-identical. The three-family smoke and the X1-only smoke pass, including
air and celebration binary/RNG continuation, with muted audio, no runtime ROM and
unchanged sound/sprite cache counts. The X1-only run also verifies the corrected
white glint bank. The player/scene assets do not require X2/X3 packages unless
their parts are equipped.

The shared Sandbox output was locked by the user's open Visual Studio session.
The normal build's copy step failed on locked DLL/PDB files. A separate
`dotnet msbuild XSharp.LevelSandbox/XSharp.LevelSandbox.csproj /t:Compile /p:BuildProjectReferences=false`
completed successfully without replacing the running host's files. Production
runtime validation used the independently built DX9 smoke host.

![X1 capsule celebration and white forehead crystal](secret-techniques/x1-player-celebration-xsharp.png)

This is the standalone player bridge on the Penguin fixture, not a complete
capsule acquisition or original-game frame comparison. The parent capsule's
remaining contacts, camera, beam, scene palettes and regenerable placement still
need to be connected to the prepared components.

### Actor5C world hologram and dialogue portrait

`X1ArmorCapsuleHologramControl` ports88:A793..A983 independently of the renderer.
The world mode initializes without drawing, materializes with animation0,
requests the stage message on the terminal marker and holds animation1 until
native1F3C reports an open window. It then requests voiceAE and exactly one
portrait allocation. The body creates Light at integer capsule XY+(0,10);
the portrait allocator uses camera top-left+(192,56). Allocation failure is not
retried. The enclosing scene owns allocation and the world position; the prepared
HUD adapters now own the text surface and camera-relative portrait placement.

During speech,1F2C bit7 controls completion;0060 gates world-mouth animation.
A changed mouth uses the **previous**1F3D value to select closed/talking and
advances the newly selected script in the same update. Held updates still sample
the current mouth. The portrait instead starts animation4, ignores0060, never
blinks and retires after1F3C clears. It draws its final pose once before removal.
World visibility uses the old blink phase and then decrements the3/1 timer.
The absolute D4E1/D4E3 operands address data bank86, not code bank88. Reading
88:D4E1 would mistakenly treat executable bytes as the blink/message tables.

World dematerialization starts animation5 with audio controlF5/10; its flag40
requestsF1 and its terminal80 restores player/camera before deferred removal.
World initialization requestsF6/02. These are audio controls, not SFX clips.
Stage4 mirrors only the world hologram; the portrait does not inherit that flip.
Stage3 uses the alternate Hadouken graphics for both modes, with facing supplied
by the scene's graphics-cache flags. None of these updates grants a reward.

The prepared effect exposes scene requests and an `IX1CapsuleDialogueSignals`
source, uses only the optional X1 data package, and has no runtime ROM dependency.
It owns a dedicated AE playback channel and the existing source-derived music
fade control. The current AE clip has no extracted loop metadata: exact audio
loop boundaries and SPC music-voice arbitration still require review. Repeating
the prepared clip is not a claim of sample-exact original theme reproduction.

```powershell
python tools/parity/extract_x1_capsule_hologram.py --rom XSharp/Assets/ROMs/ShittyDash.mmx --check
dotnet run --project EnemyExtractor -- --rom XSharp/Assets/ROMs/ShittyDash.mmx --x1-capsule-art --output XSharp.Assets.X1/Capsules
```

The regenerated [source receipt](x1-capsule-hologram-source.json) retains actor,
allocator, audio-queue and script bytes plus hashes. Tests compare world speech
selection against bounded execution of the original instructions, validate both
atlases, exercise all five stage bindings in both modes and continue JSON/binary
snapshots through every phase. The production smoke uses simulated text-window
signals; it does not certify the native text renderer, complete capsule world
sequence, player alignment or frame-for-frame original-game presentation.

This milestone passes5717 core tests with34 existing skips and all79 extractor
tests. The muted production DX9 smoke exercises ten stage/mode routes and749
visible updates, including Hadouken art and binary state/callback continuation.
Asset-cache counts remain unchanged and the host has no runtime ROM. All six
regenerated capsule-art files are byte-identical; the source-script check passes.
The Sandbox builds with no warnings/errors. The captured standalone hologram is
visually inspectable, but its simulated dialogue and floating test placement are
not a comparison of the complete original capsule scene.

### X1 small-pool dialogue window

The actual text-window entry is83:F51A. Its actor2A is in the32-byte small
pool1928..1D07, dispatched by80:D35B through80:F423 ->80:F51D. Main-enemy2A
instead dispatches to87:9B70; the unrelated83:F781 entry builds a curtain.
Native actor IDs must always be qualified by their allocation/dispatch pool.

`X1CapsuleDialogueWindowControl` now ports the capsule window scheduler. The
caller supplies center(128,80), half extents(88,48) and the stage message.
It waits on1F25, requests a text-map clear via00A2 bit04, and initializes on the
following update without X3's extra palette-backup wait. Palette transfer12 is
requested except in stage5, which already has its palette. Opening increments
both extents by one, capped independently; text begins one update after the
width first reaches88. The text task80:E9EE stores the message and sets0060 to30h.

The window waits for0060 to clear, then begins closing on the next update.
Closing decrements both extents and tests whether **neither old extent changed**.
It therefore reaches width/height zero and performs an additional zero-extent
check before cleanup. This differs from X3's one-changed-extent condition and
must not be shared implicitly. A busy resource queue delays cleanup after the
mask closes; it does not delay earlier shrink updates. Cleanup clears printing
and the mask, requests resource work, then restores the stage palette transfer
at60h+stage*2 and previous scene state before removal on the following update.

The [window source receipt](x1-capsule-dialogue-source.json) and script below
retain dispatch, allocation, scheduler, mask-builder and text-start bytes. The
model emits geometry and resource operations, independent of a HUD renderer.
The text task, font canvas and HUD adapters are now implemented below. Their full
capsule world-scene wiring remains pending; the window model alone does not draw.

```powershell
python tools/parity/extract_x1_capsule_dialogue.py --rom XSharp/Assets/ROMs/ShittyDash.mmx --check
```

Window validation covers356 combinations of native opening/closing extents and
resource-queue status by executing the retained instruction bytes up to the
resource/mask API boundaries. The five stage routes additionally verify palette
selection, full closing, resource waits and per-update JSON/binary continuation.
All138 focused X1 capsule/X3 window regression cases pass. The resulting full
core suite passes5729 tests with34 existing skips and no failures. This validates
the scheduler model; it does not prove a complete original capsule scene.

### X1 text task, font and HUD presentation

`X1CapsuleDialogueTextControl` ports the capsule subset of80:E6C7..E9ED. The five
messages at84:C886's directory are0B/0C/0D/0E/19. Each program is retained with its
source address and SHA256. In addition to newline, page, scroll, delay, speed,
cursor, attributes and visibility, X1 uses opcode83 to advance the cursor by an
unsigned byte. It consumes that operand without writing space glyphs. The
Hadouken program uses palette group1; ordinary armor messages use group0.

The task waits while1F25>=40h, yields once, then resets mouth/visibility and
BG3 scroll state before reading the program. Default character delay1 still
emits sound0B when not suppressed; X3 instead suppresses its character sound
at delay1. Start changes the next character batch to eight and shortens its
wait to one. Page/delay/scroll have their own first yields, input tests and
zero-to256 wrap behavior. The independent test interpreter executes the actual
task bytes, decodes its RAM DMA writes and compares every yielded drawing
command, sound, mouth/visible counter and scroll offset for all five programs.
The capsule subset keeps1F35=0; the separate decorated-glyph/random voice path
and non-capsule84/85 commands are not enabled by these programs.

The English font is compressed graphics0F at9C:E9B4. The common graphics record
at86:F63F loads0F00h bytes at native VRAM word0080, following16 blank2bpp tiles.
The prepared256-tile page preserves that bias. MegaEDX's existing `LoadFont`
and `GetFontPointer` independently identify the compressed source and400h-byte
raw-pixel cache offset. A first render exposed that the unrelated raw resource0E
atAB:F0E0 contains Japanese glyphs; it is excluded from the English capsule
binding. The compressed bytes are retained, checked against the standalone C#
decoder and tested with a Latin A glyph reference. Palette transfer12 begins
at86:836A and copies32 colors from85:D140 to CGRAM0. Extracted binaries and
their hashes are embedded only in the optional X1 asset package. Font bitplanes,
palette expansion, flips, tilemap addressing, scrolling and window edges are
checked independently by canvas tests. No replacement operating-system font is
used. The native177x96 full mask has inclusive horizontal edges and96 rows.

The NMI consumer at80:82C8 clarified an earlier interpretation:00A2 bit04 clears
the BG3 **tilemap**, using a fixed-source1000h-byte DMA to VRAM word0800.
It does not request the font. The window API now names that operation
`RequestTextMapClear` and its initial phase `WaitForResources`. The text task
also does not enqueue another font request; the font is already resident.

`X1CapsuleDialogueHUD` hosts the prepared text/window and exposes native signals
and scene restoration requests. `X1CapsulePortraitHUD` uses the same reviewed
actor5C portrait controller/art on a HUD layer above the window. Both center
their native coordinates within the viewport. Precache prepares all program,
font, palette, texture and audio resources before gameplay. The runtime smoke
wires the real hologram, text HUD and portrait together; its enclosing test scene
is separate from the unfinished placed capsule body/acquisition sequence.

The completed text/presentation milestone passes5759 core tests with34 existing
skips and no failures. The muted production DX9 smoke completes all five stage
message bindings with1496 visible-window updates, using the real text HUD,
portrait and hologram rather than simulated dialogue signals. It preserves
the Hadouken page, glyph surface, actor clocks and callbacks through a full
engine binary save/restore. Sound/sprite cache counts remain unchanged and the
host uses no runtime ROM. The Sandbox builds with no warnings/errors. Source,
program, font and palette regeneration checks pass.

![XSharp Hadouken dialogue with extracted English font and portrait](secret-techniques/x1-dialogue-xsharp.png)

This capture is from the standalone muted presentation smoke on the Penguin
fixture. It confirms the corrected English font association and HUD composition;
it is not the Armadillo capsule location or an original-game frame comparison.
The source sprite's opaque portrait background colors are retained. Native PPU
scene palette/mask association and complete acquisition/player alignment remain
separate validation boundaries.

### Actor4E upgrade overlays and Hadouken award

The source-derived overlay controller/effect and its ownership callback are now
implemented for all four parts and Hadouken. `87:D099` advances the animation
before inspecting its reward/terminal flags. The flag40 image lasts two updates;
both request the award. Source-side ownership writes and XSharp's recorded
inventory are idempotent. Stage3 selects the arm overlay but branches atD0D2
to grant Hadouken, rather than restarting the ordinary arm animation. The outgoing
script has no award marker and does not replay the incoming44 cue. Command44 is
also used by Gun Volt; its existing sound filename remains authoritative.

The original raw upload descriptors reference7F0000, a decompressed graphics
cache. `84:8FEF` selects its base through7F8000 indexed by actor+10. Actor4E
starts with graphics7C for the generic energy/scatter effect; animation flag01
at87:D06E switches to the part's1C/7B/7A/3C cache. It is incorrect to treat that
WRAM address as ROM or to use part graphics for the initial energy effect.
The standalone extractor resolves both caches from their compressed ROM data,
retains hashes and validates all referenced tiles. Zero-upload descriptors
inherit reviewed images20,7 or9 according to the animation context. Each atlas
has31 prepared cells with distinct incoming/outgoing image0 associations.

```powershell
python tools/parity/extract_x1_capsule_overlay.py --rom XSharp/Assets/ROMs/ShittyDash.mmx --check
dotnet run --project EnemyExtractor -- --rom XSharp/Assets/ROMs/ShittyDash.mmx --x1-capsule-overlay-art --output XSharp.Assets.X1/Capsules
```

The overlay host samples integer player XY once and applies native(0,-64),
retains direction/layer, and uses the player's scene palette. Preparing it only
requires the X1 data package. Its new source/controller/atlas/session tests pass;
the complete suite passes5623 with34 skips, and the extractor suite passes79.
A muted production DX9 smoke runs ten incoming/outgoing routes, all four part
awards and the Hadouken marker, and binary/RNG continuation during the effect.
It observes397 visible updates with no late sound/sprite assets or runtime ROM.
All eight regenerated overlay files have identical hashes. This tests the child
effect and reward path, not native dialogue, acquisition player pose/alignment,
camera restoration or a full original-game rendered scene comparison.


The body/art milestone passes the full engine suite (5,564 approved,34 existing
skips) and all79 extractor tests. Host and Sandbox build without warnings or
errors. A muted production X3 capsule run with mixed armor still completes its
dialogue, wait, acquisition, particles, reward, celebration and binary/RNG
continuation through the shared atlas loader. It verifies no late asset loads;
its fixture has no background music, so that run does not certify stage-music
restoration. Repeated X1 extraction is byte-identical for all four output files.
See [validation and hashes](x1-capsule-world-validation.json) for the bounded
checks. No new live-original run was needed for this milestone.
