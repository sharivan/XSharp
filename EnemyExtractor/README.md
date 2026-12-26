# EnemyExtractor

This tool scans the supported local X1/X2/X3 USA ROMs and creates an address-backed porting packet for each original type-3 object ID. A packet combines identification, compressed/decompressed graphics, palette variants, sprite assemblies, composed sheets and recovered 65C816 code for AI-assisted C# conversion.

This standalone .NET 9 console project exposes a reusable public API in `XSharp.Tools.Enemies`. It has no package or project dependencies. It needs no Python, GUI, emulator, graphics driver or audio device. The identification catalog is embedded in the assembly. Input ROMs are supplied locally and are not distributed with the program.

```powershell
dotnet run --project EnemyExtractor/EnemyExtractor.csproj -- `
    --rom 'C:\path\to\Megaman X (USA).sfc' `
    --rom 'C:\path\to\Megaman X2 (USA).sfc' `
    --rom 'C:\path\to\Megaman X3 (USA).sfc' `
    --output "$env:TEMP\xsharp-enemy-packets"
```

Repeat `--rom` to batch games. The default scans object IDs `01..6A`, matching the range used by MegaED X's property scanner. These are **object IDs**, including aliases, bosses, stage objects and unused entries. The result is not a count of distinct common enemies. All input ROMs are validated before output is created. A 512-byte copier header is removed before revision identification; unknown revisions and expanded/modified ROMs are rejected rather than assigned guessed pointers.

For a focused packet or deeper code exploration:

```powershell
dotnet run --project EnemyExtractor/EnemyExtractor.csproj -- `
    --rom 'C:\path\to\Megaman X (USA).sfc' `
    --ids 1D,34,35 `
    --instruction-limit 8192 --call-depth 2 --all-palettes `
    --output "$env:TEMP\xsharp-selected-enemies"
```

Use a dedicated output directory. All selected game subdirectories must be absent or empty; existing packets are never overwritten or mixed with a later export. For another run, choose a fresh output directory. The final manifest hashes each packet's artifacts, so the validator detects modified exports. An interrupted export must be repeated in an empty directory. ROMs and generated packets are local inputs/outputs and are not committed by the extraction tool. Only one revision of each game can appear in a batch.

Progress goes to stderr and the final JSON summary to stdout. Exit codes are `0` for completion, `1` for input/extraction failure, `2` for missing required arguments and `130` for cancellation with Ctrl+C. Completion can include per-packet diagnostics and does not imply every resource or code path is resolved.

## Publish and reuse

### Player-weapon packets

`--player-weapon x2-spin-wheel --rom <X2-USA-ROM> --output <directory>` extracts
the reviewed ordinary/charged Spin Wheel routines, dispatch/data tables,
animation scripts, raw DMA graphics and native-pivot frame metadata. It also
emits extracted C# data tables, without translating gameplay code. It emits both a diagnostic grayscale preview and `SpinWheelX2.png/json` using
the native projectile palette, plus the weapon-selection/player palette source
records. Palette and frame-pivot extraction require no renderer or emulator.
The reusable entry points are `PlayerWeaponExtractor.Read` and `.Export`.
The same mode accepts `x2-strike-chain`: it retains both native controllers,
24 validated raw-DMA frame assemblies,11 animation selectors, the two palette
programs and generated animation data. Runtime integration is documented
separately from extraction evidence.
`x2-speed-burner` and `x2-speed-burner-aura` export the ordinary/charged fire
atlases, native animation data, palette programs and the reviewed weapon/player
assembly. All17 ordinary and3 charged frames validate their raw-DMA residency,
including partial uploads inherited from earlier frames. See
[Speed Burner findings and regeneration](../docs/parity/x2-speed-burner/README.md).
`x2-water-vapor` exports the shared large31 effect used by the underwater
branches: all32 native sprite17 frames, eight scripts, compressed common bank0A
and palette1C. Its packet records `SharedGraphics` separately from per-frame raw
DMA. `tiles.4bpp` contains the decoded4096-byte bank, not compressed bytes labelled
as raw tiles. The runtime asset package remains independent of enemy modules.
See [the Spin Wheel source receipt](../docs/parity/x2-spin-wheel/README.md) for
regeneration, artifact layout, residency discoveries and validation limits.

For the reviewed Snowball body and its small-pool effects:

```powershell
dotnet run --project EnemyExtractor -- --rom 'C:\ROMs\Megaman X (USA).sfc' `
    --x1-snowball-art --output "$env:TEMP\x1-snowball-art"
```

This produces `Snowball.png` (all fourteen original OAM frames),
`X1SnowballArtData.g.cs` (native crops/origins) and `Snowball.art.json` (palette,
graphics, animation programs and hashes). It reads graphics85, assembly8B and
palette180 directly from the supported USA ROM. The mode accepts exactly one
ROM/output pair and rejects unsupported revisions before writing. The reusable
API is `X1SnowballArtExporter.Export`; it has no engine/renderer dependency.
See [the controller notes](../docs/enemies/native/snowball-controller.md) for
runtime behavior, source regeneration and validation limits.

For reviewed X1 terrain actor2B artwork, an independent export mode reads the
original compressed graphics and sprite assemblies directly:

```powershell
dotnet run --project EnemyExtractor -- --rom 'C:\ROMs\Megaman X (USA).sfc' `
    --x1-terrain-art --output "$env:TEMP\x1-terrain-art"
```

It creates a17-cell RGBA `X1TerrainDebris.png` and an accompanying
`X1TerrainDebris.art.json` provenance receipt. Stage resource bindings select
the source palettes, including distinct palettes for the shared Armadillo,
Mammoth and Octopus fragment graphics. The exporter rejects unknown revisions,
ambiguous palette bindings, missing tiles and empty/oversized assemblies. This
mode must be used alone with one ROM and its own output directory. The reusable
API is `X1TerrainArtExporter.Export(RomImage.Load(romPath), outputDirectory)`.
It neither launches an emulator nor assumes that injected terrain has caused
its graphics to be loaded into native VRAM. See
`docs/development/player-armors.md` for the runtime controller and capture scope.

Create a Windows console executable that runs from any working directory with the .NET 9 runtime installed:

```powershell
dotnet publish EnemyExtractor/EnemyExtractor.csproj -c Release -r win-x64 `
    --self-contained false -p:PublishSingleFile=true -o artifacts/EnemyExtractor
./artifacts/EnemyExtractor/EnemyExtractor.exe --help
```

Use `--self-contained true` to include the runtime, or another .NET-supported runtime identifier for a different host. The implementation uses portable managed I/O and PNG compression; only Windows execution has been verified locally.

Other C# programs can reference `EnemyExtractor.csproj` and invoke the service directly:

```csharp
using XSharp.Tools.Enemies;

using var cancellation = new CancellationTokenSource();
var result = new EnemyExtractorService().Extract(
    new ExtractionOptions(
        RomPaths: new[] { @"C:\ROMs\Megaman X (USA).sfc" },
        OutputDirectory: @"C:\Exports\xsharp-enemies",
        EventIds: new[] { 0x1D, 0x34 },
        InstructionLimit: 8192,
        CallDepth: 2,
        AllPalettes: true),
    progress: Console.Error.WriteLine,
    cancellationToken: cancellation.Token);
```

`RomImage`, `GraphicsDecoder`, `SpriteExtractor`, `Cpu65816` and `PngWriter` expose the individual stages too. ROM bus addresses and file offsets remain separate. `RomImage` accepts only the supported revisions; synthetic unit-test images cannot bypass this through the public API. Cancellation is checked between games and objects; code recovery and sheet generation have explicit budgets. Use `--source-root <repository>` to include existing C# implementation candidates in the game catalogs.

### Reading animation and upload tables

Use `NativeAnimationExtractor.SelectorCount(rom, assemblyId)` to inspect a group's
selector range before calling `Extract` with the reviewed prefix. The group
directory ends at its first selector table. Adjacent groups can share tables
or scripts, so the first script and the next distinct table both bound each
array of words. The large player groups include 133 selectors on X2 and 136 on
X3. Supplying an out-of-range group or count throws before script traversal.

The selector and dynamic pose lists use 16-bit displacements within the same
bank. An upload can precede its pointer table, as with X1 pose 6 at
`$85:A929` reaching `$85:A7B4`. Keep the table's bank on addition.

With `XSHARP_TEST_ROM_X1`, `XSHARP_TEST_ROM_X2` and `XSHARP_TEST_ROM_X3` set,
`AnimationDirectoryTests` checks the ordered group and entry addresses against
the independent native animation graph at `2c93aabe`. The 176, 182 and 215 group
IDs include aliases. These checks cover table boundaries and target addresses.
They do not establish the run-time behavior of every animation script.

## Future HunterBaseStudio reuse

Ordinary capsule wait graphics can be regenerated without an emulator:

```powershell
dotnet run --project EnemyExtractor -- --rom '<X1, X2 or X3 USA ROM>' `
    --capsule-wait-art --output '<corresponding XSharp.Assets.Xn/Capsules>'
```

This exports `CapsuleWaitXn.png` and its source manifest. The20 cells contain
images0/1/2/27 with independent base, helmet, arms, body and legs geometry.
The blink's zero descriptor explicitly inherits image0 uploads; every referenced
tile must be resident. Raw DMA rows retain their addresses, source hashes and
destination words. Distinct palette carrier colors preserve index identity,
including X3's native white1/13 conversion. Existing `--x3-capsule-art` and
`--capsule-celebration-art` modes also regenerate their game's wait atlas.
The portable API is `CapsuleWaitArtExporter.Export`; it has no engine, graphics
device, audio backend or runtime-ROM dependency in the exported assets.

Native audio-call research can run without extracting any graphics:

```powershell
dotnet run --project EnemyExtractor -c Release -- --rom '<original USA ROM>' --sound-calls --ids 2F,57 --call-depth 1 --instruction-limit 8192 --output calls.json
```

Omit `--ids` to inspect 01..6A. This mode defaults to call depth zero; increase it
explicitly when following shared helpers. `NativeSoundInspector.InspectEntry` and
`InspectObject` expose the same portable API. Output retains queue addresses,
nearby decoded instructions/widths, adjacent constant hints, ROM SHA1, recovery
coverage and diagnostics. A constant immediately before a call is not data-flow
proof; a recovered graph can overapproximate dispatch tables, and absence of a
call is not proof of silence. Child/projectile pools, indirect helpers and resource
overlays still need separate semantic review. This tool does not translate AI or
automatically wire sounds. Source ROMs remain read-only.

Use `--sound-pool enemy-projectile` for the separate hostile-projectile dispatcher:

```powershell
dotnet run --project EnemyExtractor -c Release -- --rom '<original USA ROM>' --sound-calls --sound-pool enemy-projectile --ids 0A,17,22 --output projectile-calls.json
```

`NativeSoundInspector.InspectEnemyProjectile` exposes this pool through the API.
The supported revision tables are X1 80:F793, X2 80:FA37 and X3 80:F8D8, each with
51 slots (00..32); the default CLI selection omits alias slot 00. Each result
retains its pool, pointer table and trampoline, so a numeric ID cannot silently
be mistaken for the enemy or common-effect dispatcher. For example, X3 common
effect 2D allocated by 02:D859 is a different role from enemy-projectile 2D.
Immediate returns and invalid trampolines retain diagnostics rather than a
silence claim. Queue-call context and adjacent constants still need semantic
review, including identifying which allocator the firing actor actually calls.


The extraction API and packet schema are intended to be reusable by HunterBaseStudio. Palette/tile decoding, sprite composition, revision-pinned pointers, contextual object names and code listings can support asset browsing and original-game analysis in that editor. Keep these data-processing stages independent of XSharp's game loop, content modules, rendering and audio. HunterBaseStudio can consume the service or exported packets; any future shared library should preserve the same validation and provenance boundaries. The integration itself remains to be implemented and tested. Code-recovery diagnostics must remain visible to consumers, since extracted listings do not certify complete behavior.

## Output

`batch.json` summarizes each game. Its `catalog.json` lists object IDs, names/aliases, packet paths, code/graphics coverage, diagnostics and optional source-code candidates found with `--source-root`. Candidate status distinguishes an empty class from an implementation that still needs parity review. A nonempty class is not automatically considered complete.

Each packet can contain:

| File | Meaning |
| --- | --- |
| `manifest.json` | ROM hash, object IDs/names, source addresses, resource contexts, provisional destination project, diagnostics and artifact hashes |
| `tiles.4bpp` | Exact decompressed SNES graphics bytes |
| `palette-NNNN.bgr555` | Original sixteen-color palette bytes |
| `tiles-NNNN.png` | Decoded 8x8 tile atlas for a palette |
| `assembly.json` | Sprite part positions, tile numbers, sizes and flip flags for each recovered image |
| `sprites-NNNN.png` | Composed sprite sheet with transparent palette index zero |
| `sprites-NNNN.json` | Sheet rectangles, original origins and missing-tile diagnostics |
| `logic.asm` | Recovered 65C816 listing, including bytes, file offsets and M/X-width variants |
| `logic.json` | Entry point, decoded instruction records, direct calls, indexed table candidates and unresolved assumptions |
| `PORTING.md` | A concrete conversion task for the packet and its target C# content project |

The default exports the first recovered palette binding and records all known stage/load-set bindings. `--all-palettes` emits each recovered variant. Palette selectors are word offsets, not byte IDs. Graphics ID zero is valid; load-set pointer arrays stop at their structural boundary before resource records. A diagnostic grayscale atlas is explicitly marked when no palette binding was found. Nonzero per-part palette selectors are recorded for contextual review; composites use the selected base palette. Missing tiles require contextual graphics loads. Partial final tiles remain intact in `tiles.4bpp`; only complete tiles are composed. Sprite frame-list bounds come from the next distinct assembly-table pointer and remain subject to semantic review. Frame-list order does not establish animation timing; the original logic and animation commands determine it.

## Sources and revision profiles

The graphics, palette, sprite-offset and stage resource formats follow the existing `MegaEDXCore` port and the original [MegaED X](https://github.com/Xeeynamo/MegaEdX), with the expanded tables and identification UI from [rbrummett's fork](https://github.com/rbrummett/megaedx_v1.3). The relevant upstream files are [MMXCore.cpp](https://github.com/rbrummett/megaedx_v1.3/blob/master/MegaEdX-master-v1.2/MegaED%20X/MMXCore.cpp), [RenderED.cpp](https://github.com/rbrummett/megaedx_v1.3/blob/master/MegaEdX-master-v1.2/MegaED%20X/RenderED.cpp) and [MegaED X.cpp](https://github.com/rbrummett/megaedx_v1.3/blob/master/MegaEdX-master-v1.2/MegaED%20X/MegaED%20X.cpp). `catalog.json` records the SHA-256 of the exact local reference file used to import names and IDs; it does not claim that local file is byte-identical to current upstream.

| Game | Normalized ROM SHA-1 | Sprite mapping | Graphics table | Type-3 logic dispatch |
| --- | --- | --- | --- | --- |
| X1 | `449A00631208FBCC8D58209E66D0D488674B7FB1` | `86:A5E4` | `86:F6F7` | `80:F8F3` |
| X2 | `637079014421563283CDED6AEAA0604597B2E33C` | `86:A34D` | `86:F9FF` | `80:FB8E` |
| X3 | `B226F7EC59283B05C1E276E2F433893F45027CAC` | `86:E28E` | `86:F730` | `80:FA2F` |

The X1/X2 logic table locations also appear in the commented property-pointer table in MegaED X. The X3 dispatch address was verified from the local ROM's `LDA $0A / ASL / TAX / JMP (table,X)` path and its JSL trampolines. Palette/resource pointers are retained separately from code entry points. A sprite assembly is graphical composition data; it does not identify the enemy's assembly-language behavior by itself.

Names can be contextual. For example, X3 ID `29` is labeled Ice de Voux or Iwan de Voux depending on context. The upstream-derived X2 list also contains `1D7` for Flame Bursts, which cannot be a byte-sized event ID; this is preserved as a catalog diagnostic rather than silently changed to `D7`. The airborne Sine Faller mapping is an explicit XSharp override because MegaED X labels its special-event spawner separately.

## Code recovery and AI conversion

The five-byte sprite record supplies resource/damage-table and initial health/
contact metadata, not an immutable gameplay contract. Object initialization can
overwrite it: X3 Blady's record contains health 9, but `$07:859A..859D` sets its
runtime health to 16. Keep the extracted record intact and document runtime
overrides separately with the controlling code. See the revision-pinned
[control notes](../docs/enemies/native/direct-control-batches.md) and
[projectile/helper source register](../docs/enemies/native/projectile-source.json).

The decoder covers all 256 opcodes and tracks accumulator/index widths through REP/SEP and PHP/PLP paths. Branch alternatives and direct calls are followed within explicit instruction/depth budgets. Indexed tables are followed only when a bounded extent can be inferred. Unknown status restoration, indirect jumps, call-return width assumptions and budget limits are recorded in `logic.json`.

All recovered code currently has **`coverage: requires-review`**. The analysis does not establish complete function boundaries, stack behavior, data-bank/direct-page context, callee M/X summaries, relocated RAM code or all computed control flow. Exact ROM bytes remain the authority. Do not translate a guessed instruction boundary as confirmed game logic; resolve it with the original code context or an execution trace.

The next stage uses each `PORTING.md` packet to convert the behavior into a C# state/motion model and an engine adapter. Destination projects are the six [game content modules](../docs/enemy-content.md). Boss labels route to boss projects. Unclassified IDs have a provisional common-enemy destination and must be classified before a factory is enabled. Empty C# placeholders and image extraction do not count as completed enemy implementations. No external AI API is called and no generated placeholder is automatically wired into gameplay.

For each translated enemy, preserve fixed-point arithmetic, branch signs, frame boundaries, RNG consumption, spawn limits, collision effects and damage transitions. Keep simulation code independent of rendering/audio. Add headless motion/lifecycle tests and compare controlled original-game traces before reporting 1:1 behavior. The exporter supplies the material for that work; the semantic conversion and validation remain active implementation work.

## Validation

Unit checks cover opcode decoding/widths, branches, bounded indirect dispatch, unknown modes, malformed compression, overlapping LZ references, all four bitplanes, palette scale, sprite flips/large-tile stride/origins, missing tiles, PNG checksums and contextual catalog entries:

```powershell
dotnet test EnemyExtractor.Tests/EnemyExtractor.Tests.csproj
```

Cross-check a real extracted game against the existing independent C# MegaED X decompressor and the source ROM:

```powershell
dotnet run --project tools/EnemyPort.Validation/EnemyPort.Validation.csproj -- `
    'C:\path\to\Megaman X (USA).sfc' "$env:TEMP\xsharp-enemy-packets\x1"
```

Repeat for X2/X3 and their packet subdirectories. This checks graphics bytes against `CompressionCore.GFXRLE`, palette bytes against ROM addresses, decoded instruction byte spans against the ROM and every artifact checksum. Matching byte spans establishes integrity, not the semantic correctness of every decoded control-flow path.

Test a published console with a local X1 ROM:

```powershell
pwsh -File tools/Test-EnemyExtractor.ps1 `
    -Extractor artifacts/EnemyExtractor/EnemyExtractor.exe `
    -X1Rom 'C:\path\to\Megaman X (USA).sfc'
```

This checks exit codes, revision/ID/duplicate-game rejection before output, copier-header normalization, deterministic packets across repeated/headered exports, all-palette mode and existing-output protection. It retains test artifacts in a new temporary directory for inspection and invokes no engine runtime.

The local C# trilogy run scanned 318 object IDs and emitted 318 tile/sprite-sheet sets. The independent comparison passed for 106 graphics streams per game, 301 palettes and 290,578 decoded byte spans. The 39 automated tests cover individual stages, malformed inputs and actual console error paths without ROM files or engine dependencies. Some packet diagnostics still require contextual resource or code analysis; these counts do not certify enemy implementations or complete logic extraction.

## Reviewed runtime art export

`--packets <root> --recipe <json> --output <Assets/Enemies>` exports curated
body/attack/projectile sequences without loading a ROM, renderer or audio device.
The API is `RuntimeArtExporter.Export`. Recipes preserve native assembly pivots
and palette colors, reject missing tiles and verify the packet SHA256 hashes.
Animation timing and behavior conversion remain explicit authoring work. See
[the functional content roster](../docs/enemies/common-enemy-roster.md).

For reviewed contextual composition, add one exact original `--rom`. Recipes can
specify `TileBias`, `ContextLevel` and `ContextLoadSet` (or `ContextLevel: -2` to
search existing load contexts). `TransparentTiles` explicitly documents assumed
transparent missing padding; recovered pixels are never replaced by that option.
Context selection and transparent padding are authoring decisions, not proof of
native VRAM equivalence. Alternate palette bindings require `--all-palettes`
during packet extraction. The runtime export remains independent of the host.

## Native animation metadata extraction

Runtime art recipes may explicitly select `AssemblyId`, `GraphicsId` and
`PaletteIndex` for subtype variants. These overrides require the packet's exact
ROM revision and recompose the original frame geometry from that ROM. For example,
X1 object 2D defaults to M-501 assembly 4C/resource 4B/palette EA; its Bone subtype
instead selects assembly 4B/resource 4A/palette E8 in `$87:A11C`. The shared packet
name alone does not distinguish these variants. Palette indices are word offsets.

`--rom <local.sfc> --animation-assembly <hex> --animation-count N --output <json>`
extracts reviewed selector pointers and reached duration/flags/frame scripts,
including relative loop words. `NativeAnimationExtractor.Extract` is the reusable
C# API. Its X1/X2/X3 directories are revision-pinned; the output retains ROM SHA1
and byte segments. This is data extraction, not AI translation. Selector count is
an explicit reviewed input, rather than an inferred universal table boundary.

The engine reads optional `Actor.animations.json` sidecars independently of the
graphics JSON, so art re-exports preserve control metadata. Native shape, muzzle
or vector tables can be retained as additional reviewed byte segments. See the
[direct control notes](../docs/enemies/native/direct-control-batches.md).

## Earlier bounded translation prototype

This is an optional previous prototype, used for the first Creeper milestone.
It is not required by the current workflow and is not being expanded for the
remaining roster: extraction supplies the original material, and enemy logic is
adapted directly to C#. See [the direct X1 adaptations](../docs/enemies/native/x1-direct-ai-ports.md).

`--rom <local.sfc> --transpile <reviewed-controller.json> --output <controller.cs>`
now emits bounded C# object procedures from the pinned ROM. This is an initial,
fail-closed instruction subset with explicit data-bank, width, code/data bounds
and shared-service contracts, rather than automatic whole-game conversion.
It rejects unknown instructions/services and emits source addresses, original
bytes and hashes. The C# generator itself has no engine/render/audio dependency.

See [native conversion and Creeper evidence](../docs/enemies/native/README.md)
for the reproducible command, all 104 tracked actors, controlled opcode tests
and the distinction between generated control and completed runtime parity.

X1 player rider graphics can use `X1DynamicTileTable` in a runtime art recipe.
`X1DynamicSpriteTiles` extracts the raw per-frame DMA uploads used by Ride Armor
rider assembly 6A (table 85:A8A5), including zero-upload residency. This is separate
from compressed graphics ID 00. See [the reviewed source](../docs/objects/x1-ride-armor.md).
Static frame export replays preceding descriptors in canonical forward frame
order: punch frames 4/5 retain frame 3's tiles, rather than reverting to idle.
This helper is not an arbitrary animation-history/VRAM emulator.

X2 decompressed object frame uploads can use `X2DynamicTileTable` in a runtime
art recipe. `X2DynamicSpriteTiles.ForFrame` reads the reviewed bank-05 descriptor
format used by `$08:C9B8`, applies uploads from a decompressed graphics resource,
and retains preceding uploads for zero-descriptor frames. This helper currently
models the reviewed page-zero layout, independently of the engine or emulator.
It rejects source banks other than 7F and partial-tile transfers.

Static export replays descriptors in canonical forward frame order. It does not
emulate arbitrary animation history, DMA timing or unrelated VRAM producers.
The [Pararoid center recipe](../docs/enemies/native/recipes/pararoid-s38-center-art.json)
uses resource 1F, group 23, palette 0030 and table `05:A523`. Extract packet ID 14
first, then pass its packet root, this recipe and the same pinned X2 ROM to the
runtime art export command. The center's object tile bank begins at byte C000;
the nearby decorative components use E000. The [source record](../docs/enemies/native/pararoid-s38-source.json)
retains the observed WRAM/VRAM bindings and transfer hashes.

X3 ordinary armor capsules have a standalone art extraction mode:

```powershell
dotnet run --project EnemyExtractor -- --rom XSharp/Assets/ROMs/ZeroIsJegue.mmx --x3-capsule-art --output XSharp.Assets.X3/Capsules
```

It exports nine PNG/JSON pairs: blue/pink capsule bodies, the hologram,
all four30-image part overlays, the five-layer celebration pose, and the
four-frame crystal glint. The renderer selects assembly directories8D..90
through actor16; the98 stored in actor10 is not a two-image assembly override.
Each overlay combines its dynamic part upload (graphics94..97) with shared
graphics98. `X3StageSpriteUploads` reads the source scatter layout at08:D7C9:
resource98 copies eight tiles to96..103 and seven to112..118. Treating those
fifteen tiles as a continuous range silently loses effect frames. Missing tiles
are rejected before any atlas is written. JSON records palettes, source revision,
frame origins/rectangles and upload provenance. The data-only X3 package embeds
these resources under `Capsules/X3/`; the engine needs no ROM to read them.
This command does not implement capsule dialogue, admission, collision or timing,
and its selected palette composition is not an original-game screenshot comparison.

The same command now writes `ArmorCapsulePalettesX3.json`. Unlike the legacy
single-palette reader, `X3CapsulePaletteExporter.Read` walks every descriptor row
and retains each destination and its raw BGR555 colors. The packet includes the
native loader bytes, source ROM identity, resource aliases and the01804A
destination offset used by the acquisition's40 program. It is embedded in the
data-only X3 assembly with the art. Rebuild the Sandbox after regeneration so its
copied `XSharp.Assets.X3.dll` includes the new manifest; generating source files
alone cannot change an assembly already loaded by a running application.

`X3CapsulePlayerArtExporter` reads the raw player pose80 DMA list through
06:B268 and uses the normal/helmet/arm/body/boot assemblies00/18/5D/5E/5F.
The crystal's scene32 actor10/subtype22 uses spriteA3. Its temporary sprite
mapping9B does not mean compressed graphics ID9B:04:B127 requests transfer16
through06:97AD. The exporter reads that seven-byte transfer list and normalizes
its destinations by the source's tile offset10. No retained PPU snapshot is
needed to regenerate these two atlases.

`--capsule-celebration-art` additionally extracts X1/X2's own five celebration
layers into their data-only packages. Use one supported ROM and an output folder
such as `XSharp.Assets.X1/Capsules` or `XSharp.Assets.X2/Capsules`. It reads the
raw player DMA lists, checks every referenced tile/palette bank, and retains
the ROM hash, script bytes, source assemblies, upload rows and native palette.
PNG carrier colors preserve Player.PALETTE index identity independently of native
duplicate/temporary colors. See `docs/parity/armor-capsules.md` for commands,
source addresses, mixed-layer composition and validation scope.


## X1 ordinary capsule presentation

`--x1-capsule-art` exports the ordinary capsule body (fourteen frames), ordinary
Dr. Light and the Hadouken variant (eleven frames each), plus the four-frame
forehead crystal from X1 USA. For example:

```powershell
dotnet run --project EnemyExtractor -- --rom XSharp/Assets/ROMs/ShittyDash.mmx --x1-capsule-art --output XSharp.Assets.X1/Capsules
```

The command also exports `ArmorCapsulePalettesX1.json`. The standalone
`X1CapsulePaletteExporter.Read` retains every descriptor row from82:8011,
including the simultaneous OBJ4/OBJ1 writes of160/162/164/166. X1 uses source
bank85 and beam destinationC0; importing X3's bank0C / destinationF0 is incorrect.
The packet retains scene38, retirementA0, normal player100, pulse aliases and
the source instructions that restore100 plus the current weapon after the beam.
All palettes are validated before any capsule art file is replaced.

Assembly IDs26/9A/AC and graphics IDs25/92/9E are separate source fields. The exporter
checks the native actor records, stage3 initializer override and palette38 bindings, decompresses
the graphics into the tile64 residency used by their OAM frames, and rejects
unresolved tiles before replacing output. PNGs and JSON metadata retain
geometry, origins and source hashes. Part-reward overlays and the complete
world adapter is separate work; these four sheets do not enable a
partially implemented capsule in exported levels. See the
[X1 capsule source notes](../docs/parity/x1-capsule-acquisition.md).

The companion `tools/parity/extract_x1_capsule_dialogue.py --rom <X1-USA> [--check]`
extracts the five ordinary/Hadouken text programs, native256-tile English BG3 page and
32-color text palette, and retains window/text source bytes and hashes. These
prepared resources are independent of a renderer and require no runtime ROM.

The crystal uses raw request16 and runtime tile offset08, not compressed gfx9B.
Its native OBJ0 white palette is resourceA0; Light uses a different palette bank.
`tools/parity/extract_x1_capsule_player.py --rom <X1-USA> [--check]` retains the
wait, celebration and crystal animation scripts with player/mover source bytes.

`tools/parity/extract_x1_capsule_particle.py --rom <X1-USA> [--check]` retains
the small-pool37 dispatch/trampoline, motion helpers, growth velocity table,
fixed particle animation and emitter bytes. The engine reuses image12 from the
body atlas instead of generating a duplicate texture. See the X1 capsule notes
for the source-execution tests and the remaining world/scheduler boundary.

### X2 capsule effects and player actions

`--x2-capsule-art` prepares the body, Light, four context-specific part overlays,
forehead crystal and palette packet before publishing the products. Overlays use
bank05 six-byte raw DMA descriptions, shared graphics98, part graphics94..97,
and explicit incoming/outgoing inheritance. The glint uses raw request16 and
runtime tile offset16; compressed graphics9B is not its source. All products
belong to the optional X2 data assembly.

```text
dotnet run --project EnemyExtractor -- --rom XSharp/Assets/ROMs/BestGame.mmx --x2-capsule-art --output XSharp.Assets.X2/Capsules
python tools/parity/extract_x2_capsule_effects.py --rom XSharp/Assets/ROMs/BestGame.mmx --check
python tools/parity/extract_x2_capsule_player.py --rom XSharp/Assets/ROMs/BestGame.mmx --check
```

The two Python extractors retain revision-pinned assembly/script receipts and
regenerate pure controller data. They do not synthesize C# AI. The reviewed C#
ports and independent retained-instruction tests cover initialization, animation
markers, reward requests, RNG/movement and retirement. Rendering, original task
ordering and finite native pools require their own comparisons.

## X1 Snow Shooter body and projectile

`--x1-snow-shooter-art` exports all eleven frames and three native animation
programs from the supported X1 USA revision, including the separate projectile
image10. It validates every referenced tile before writing the atlas.

```powershell
dotnet run --project EnemyExtractor -- --rom XSharp/Assets/ROMs/ShittyDash.mmx --x1-snow-shooter-art --output "$env:TEMP/x1-snow-shooter-art"
python tools/parity/extract_x1_snow_shooter_source.py --rom XSharp/Assets/ROMs/ShittyDash.mmx --check
```

Map SnowShooter.png to XSharp/Assets/Sprites/Enemies/X1/Snow Shooter.png,
X1SnowShooterArtData.g.cs to XSharpShared/Engine/Enemies/X1/, and
SnowShooter.art.json to docs/enemies/native/snow-shooter-art.json.
The Python command retains pinned assembly spans, aim/velocity tables and the
original animation bytecode; omit --check to regenerate those data products.
The extraction tools do not automatically transpile AI. See the reviewed port
and validation scope in docs/enemies/native/snow-shooter-controller.md.

### X3 assembly uploads by pose

Use [the Toxic Seahorse recipe](../docs/bosses/review/toxic-seahorse/runtime-art.json)
for an example of `X3DynamicTileTable`. The address in bank 05 is a directory
of pose-relative transfer lists. This mode combines the page-one static
layout from `X3StageSpriteUploads` with direct ROM transfers for each pose.
The [transfer notes](../docs/bosses/review/toxic-seahorse/Art.md) give the
source addresses, invocation and limitations. A pose requiring retained
tiles fails extraction. The exporter cannot infer the preceding animation
from assembly order.
