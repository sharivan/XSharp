# Internal MegaEDX API

This standalone library is the C# MegaED X reader used by level import/export
tooling and the optional `XSharp.RomCompatibility` research assembly. The engine
and production demo/sandbox no longer reference it or open original ROMs. It has
no renderer/audio dependency.
Existing ROM stage/checkpoint decoding remains separate from runtime simulation.

### Resource output and stage transfers

For X1 through X3, the graphics resource directory specifies a compressed
stream's output length. Each five-byte entry starts with the length on X1
and ends with it on X2 and X3. The stage's DMA count is a separate value.
`MMXCore.LoadGFXs` keeps that count in `tileCmpSize` and records the number
of compressed source bytes consumed in `tileCmpRealSize`.

The stage lists for X2/03 and X3/00 request 25,600 and 32,256 bytes
respectively. Their resources only produce 25,376 and 32,160. The reader
leaves the remaining destination bytes untouched. The previous contents of
the original staging buffer are unknown. The cloud review at `e6b6396b`
documents the two lengths. The same distinction limits font resource
`$0F` to 240 glyphs on X1 and 160 on X2 and X3.

`XSharp.Tests/StageGraphicsTransferTests.cs` checks 41 initial transfers,
the lengths and decoded glyphs of all three fonts, and final tokens that
would otherwise touch an extra source or destination byte.

The [X1 checkpoint spawn investigation](../docs/x1-checkpoint-spawn.md) identifies
`telDwn` as a countdown suppressing world collision during teleport descent for
the reviewed X1 USA ROM. `MMXCore.TeleportCollisionDelay` returns the selected
checkpoint byte (zero before checkpoints are loaded). The runtime importer now
passes X1's delay to the player, allowing the Mandrill/Kuwanger starting beams to
pass upper platforms. [Original byte spans and record metadata](Research/mmx1-checkpoint-spawn.json)
are reusable independently of the engine. Do not apply this interpretation or
X1 player WRAM offsets to X2/X3 without validating their native controllers.

The [X2 runtime research register](../docs/x2-runtime-research.md) links the
revision-pinned investigations, original measurements, reusable fixtures and
remaining parity work. `Research/mmx2-usa-runtime.json` is the canonical catalog
synchronized with HunterBaseStudio; `Research/mmx2-progress.json` records the
measured milestone and evidence hashes.

```csharp
var symbols = XSharp.MegaEDX.Mmx2RuntimeResearch.GetSymbols(romPayloadSha256);
```

The API returns read-only SNES bus addresses, widths, encodings and descriptions
for the documented X2 USA payload only. Strip any copier header before hashing.
It does not import native emulator save states or enable arbitrary ROM writes.
Checkpoint camera maximums become world edges after adding viewport dimensions;
effective/requested runtime top-left limits remain distinct. A later movie's
active limits, graphics set and controllers are not reconstructed by loading the
checkpoint alone.

## Optional enemy content

The [projectile investigation register](../docs/enemies/projectile-review.md) and
[revision-pinned byte spans](../docs/enemies/native/projectile-source.json) also
record shared stage graphics, projectile-pool identities and palette initialization.
An event's default sprite record is not necessarily its projectile resource:
Road Attacker (X1) and Rideroid G (X2) use global graphics 0A, with separate native
assemblies, palettes and tile-page placement. Preserve source pool and context in
editor/import metadata; do not derive shot art from the owning actor's sheet.
Native animation frame indices address an assembly table directly, while engine
sequence entries may be repeated for timing. Keep those two indexing domains
separate in previews. These records establish extraction provenance, not gameplay
equivalence; no executable enemy-art integration is added to this API.

The level-import API preserves original game, event type, object ID and subtype;
optional `XSharp.Enemies.X1/X2/X3` modules resolve hostile object events in the
engine. Keep this library independent of enemy AI, renderer and audio hosts.
The [functional roster and provenance](../docs/enemies/common-enemy-roster.md) and
[machine-readable inventory](../docs/enemies/common-enemy-inventory.json) document
available actors and their native-parity limits. `XSharp.Tools.Enemies.RuntimeArtExporter`
exports reviewed native frame/palette selections for reuse by editor hosts;
this is separate from level decoding and is not integrated into HunterBaseStudio yet.

`NativeControllerTranspiler` is a separate, bounded EnemyExtractor API for reviewed
original procedures. The [native conversion ledger](../docs/enemies/native/README.md)
tracks all 104 recent actors and distinguishes generated code, host adaptation
and unverified runtime parity. Level import preserves event/subtype metadata;
it must not infer native AI fidelity from an available factory or extracted art.

Current AI ports use direct C# adaptation of extracted assembly; the extractor
does not need to transpile them. See [the Mad Pecker/Metal Wing source notes](../docs/enemies/native/x1-direct-ai-ports.md).
Their behavioral verification is deferred and must remain distinct from level
decoding or original-data provenance in editor integrations.

`NativeAnimationExtractor` additionally exports original script pointers, frame
durations, flags and loop words for per-actor animation sidecars. The next
[X1/X2/X3 direct-control batch](../docs/enemies/native/direct-control-batches.md)
retains original pool identity (notably Planty's common object 06 versus its
enemy-projectile 05 Iworm). Keep those identities distinct during editor reuse.

Original infrastructure/vehicles are tracked separately in
[the object implementation notes](../docs/objects/README.md). Optional
`XSharp.Objects.Common` and `XSharp.Objects.X1` do not reference enemy/boss content.
The importer continues to preserve game/event/subtype identities; a matching
editor label alone does not establish native identity or completeness. Runtime art
recipes can explicitly select subtype assembly, graphics and palette resources.

Sprite-record properties are source metadata and can be overridden by native
initialization. X3 Blady, for example, has header health 9 but explicitly writes
runtime health 16 at `$07:859A..859D`. Preserve the original record in extraction/
editor APIs; associate an address-backed runtime override separately. The
[projectile/helper source register](../docs/enemies/native/projectile-source.json)
also distinguishes cosmetic pool 01 dust from enemy-projectile 01. Neither a
matching numeric ID nor an extracted frame alone establishes a gameplay role.


## Standalone level export

`XSharp.Exporter.LevelWriter` in `ROMExporter` turns a supported local ROM stage
into a self-contained `.xlevel` asset. It retains game/stage/source hash, geometry,
palettes/tiles, native event IDs/subtypes/match/flags, raw checkpoint records and
checkpoint/trigger resource selectors. Equal graphics states share snapshots.
See [the import/runtime format](../docs/level-assets.md). Engine/game-manager and
authored C# level logic remain outside this import API.

The raw checkpoint record lengths are 29 bytes for X1, 31 for X2 and 32 for X3.
Unknown control fields are preserved without assigning unverified semantics;
only the reviewed X1 telDwn counter is applied as teleport collision suppression.
Future HunterBaseStudio consumers can reuse the export API/schema independently
of production hosts, renderer/audio modules and the optional ROM runtime bridge.

Native map records list four tile words in row-major order (TL, TR, BL, BR).
Importers writing matrix cells must pass `(row, column)`, preserving each word's
palette/flip/mirror/priority with its tile. The original standalone exporter
swapped TR/BL; see the [regression and full asset audit](../docs/levels/graphics-quadrant-regression.md).
The corrected packages require no engine schema change; affected external
imports must be regenerated rather than transposing arbitrary authored levels.

Runtime room/boss transitions must not depend on a ROM decoder being active.
XSharp's normal and Sigma entry paths now use the registered boss for either
asset or legacy sources; [the lifecycle audit](../docs/levels/boss-room-entry.md)
records the Penguin/Bosspider integration checks. This behavior belongs to the
runtime/game context, not to this decoder or the neutral imported event schema.

X1 event 2F is subtype-dependent: 01 is the neutral Ride Armor, 00 is the
foot/boarding soldier (or occupied when the fixed slot already exists), and
high-bit subtypes start occupied. The importer already preserves event subtype;
keep it intact in authored level assets. The reusable source/progress record is
[Research/mmx1-ride-armor.json](Research/mmx1-ride-armor.json), synchronized with
[the runtime implementation notes](../docs/objects/x1-ride-armor.md). No ROM or
optional enemy module is required by the engine to load imported levels.

The Ride Armor research record also retains the revision/core/hash identity of
the recorded Penguin movie, player-versus-NPC fist tables, igloo map patch and
the gameplay/video clock distinction. These are reusable observations, not a
claim that the editor or import API reproduces the native scene. Imported map
IDs must remain stable for native stage scripts such as the broken-igloo base.


`Research/mmx1-flame-pillar.json` retains revision-pinned X1 stage-4 emergence,
audio and four-map floor-patch facts found during native audio integration. The
production runtime consumes imported maps through ResolveLevelMap/SetMapLocal;
it does not acquire a dependency on this ROM API. The controller's warning/debris,
RNG and campaign/combat services are not claimed complete by this research record.

## Slidame exit maps

`Mmx2SlidameExitMaps.Read(romBytes)` decodes all five X2 USA encounter exit
programs from the pinned revision. Each program returns ordered groups of
foreground coordinates and map IDs for a single encounter variant. The
original applies one whole group per logic update. The API accepts a ROM
payload or a payload preceded by a copier header.

Serialize the returned programs as JSON to regenerate the optional X2
enemy module's `Assets/Enemies/Slidame.exit.json` resource. The game uses
prepared IDs from the imported stage and leaves the reader in the toolset.
The [exit research](../docs/enemies/native/slidame-encounter-source.json)
documents the table addresses, ordered-write hashes and BizHawk captures.

`Mmx2MapRecipes.ReadForeground(romBytes, stage, selector)` exposes the same
stage-relative foreground decoder independently of an encounter. Coordinates
are relative to the caller's anchor. The importer uses the reviewed stage07
recipes09/0B for the larger X2 drilling blocks; the ROM-backed tests verify
their emitted `func_breakable.MapReplacements`. Keep this reader in the
toolset: the runtime consumes prepared maps and never needs the ROM.
See [the breakable family audit](../docs/parity/x2-spin-wheel/drillable-blocks.md).
