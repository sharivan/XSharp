# X3 Hyper Chip overlay and reward

The ordinary capsule's reward overlay previously rejected the separate Hyper
Chip program. `X3ArmorCapsuleOverlayControl` and its prepared world effect now
support that four-part cycle. The placed stage0A capsule now also has its own
visibility policy, dialogue, outer acquisition/walkout and golden player palette.
The exporter emits a semantic `HyperChip` sequence rather than disguising the
special reward as an ordinary single-part capsule. Original scheduler/PPU parity
remains a separate investigation.

## Original source

The pinned USA X3 ROM has SHA1 `B226F7EC59283B05C1E276E2F433893F45027CAC`.
[The regenerable overlay receipt](x3-capsule-overlay-source.json) retains raw
CPU bytes, animation entries, part assembly/graphics bindings and reward masks.
The investigation uses static ROM code and previous extraction work, without a
new BizHawk session or a runtime ROM dependency.

| Native source | Ported behavior |
| --- | --- |
| `05:C6DD..C743` | Inbound graphic request, four-update loading wait, first part initialization and one integer player-position sample. Reward08 starts with the helmet (`08 & 03`). |
| `05:C74F..C765` | Start the selected animation; only the inbound start emits command2B. |
| `05:C76E..C78F` | Reward08 increments the part counter at each terminal marker. Counters1/2/3 select arms/body/legs, queue that graphics resource and immediately set selector02. The fourth terminal finishes. |
| `05:C790..C7A1` | Finish ordinary overlays directly; process flag40 every update, independently of the terminal test. A cycle-switch update skips this reward test. |
| `05:C824..C836`, table `86:BBFD` | Arm chip and Hyper Chip share the Hyper Charge fill request. Reward08 ORs F0 into chip ownership; it does not grant a single ordinary part. |
| `86:CDDB..CDE2` | Each part's animation-sheet/palette-slot pair. |

There is no second four-update loading wait, repeated position sample or repeated
start cue when changing parts. After the first inbound selector00 or outbound
selector01, all three remaining parts use selector02. Each incoming/02 program
holds flag40 for two updates. With initialization included, the isolated actor
removes itself at update231 inbound and171 outbound. These are scheduled actor
updates, not independently measured original NMI/PPU frames.

The special visibility gate at `13:C00B..C030` for stage0A requires
`(1FD1 & 1FD4) == FF`, `1FD7 == 0F` and `09FF == 1FD2`, before the shared
ownership dispatch. Semantically these require four X3 parts, four sub-tanks,
eight hearts, all four Ride Armor models, no installed chip and full current HP.
`X3HyperChipCapsulePolicy` receives an equipment inventory, collectible counts,
named Ride Armor models and a full-health predicate; no opaque ROM flag is an
entity property. GameManager's acquired-part keys remain authoritative after
unequipping, with the existing authored-loadout fallback. Its current game
inventory supplies collectible counts. Counts beyond the native eight/four
thresholds are allowed for fangames; the instruction comparison covers the
native inventory domain.

Admission runs on proximity entry/native initialization. A failed entry remains
absent while the camera is stationary; completing the inventory then leaving
and re-entering gives a new spawn attempt. The source checks this gate in the
initialization branch, not continuously during an already running scene.

Stage0A uses position `(3632,1682)`, camera top-left `(3584,1536)`, messages
46/14 and its own walkout input program. `13:C3B4` skips the outgoing overlay
for reward08, while retaining the surrounding waits and celebration. Supporting
the isolated outbound actor program does not mean the Hyper Chip parent creates
one. All these stage bindings are extracted from their original tables.

At `13:C394` the end of the beam calls `04:B6D0`, restoring the player's own
palette independently of the still-colored beam bank. `04:B70A..B719` selects
resource01B8 when the four chip bits are set and weapon0 or12 is selected
(buster/Hyper Charge). The portable palette exporter now retains that resource,
its CGRAM90 write, source colors and the selector's bytes/hash. Optional X3
player palettes are prepared during player precache when the X3 asset package is
mounted; runtime equipment changes never open an asset. The engine uses the
golden palette for an equipped full enhanced X3 set with buster/Hyper Charge,
and preserves the ordinary profile palette for other loadouts/weapons. The
capsule's final beam write no longer holds a temporary player tint through the
celebration after the native restore call.

Regenerate or verify the source and existing generated timelines:

```powershell
python tools/parity/extract_x3_capsule_overlay.py --rom XSharp/Assets/ROMs/ZeroIsJegue.mmx
python tools/parity/extract_x3_capsule_overlay.py --rom XSharp/Assets/ROMs/ZeroIsJegue.mmx --check
```

## Engine adaptation

`X3ArmorCapsuleOverlayControl(..., hyperChip: true)` begins with the helmet and
exposes the current semantic `Part`, animation sheet and graphics request. Its
snapshot contains the cycle and mode, including terminal/removal states. Older
ordinary JSON snapshots omit these optional fields and keep their old meaning.

`X3ArmorCapsuleOverlayEffect.HyperChip` selects the native program. All four
atlases are already prepared by the entity's precache callback. On a cycle
change the effect switches to the next prepared atlas and invalidates its cached
animation sequence. Merely changing the sheet name would leave animation frames
bound to the previous part. Position and facing retain their initial sample.

`BaseEngine.TryAcquireX3HyperChip()` is the **reward callback for an admitted
scene**. It verifies normal X3 part ownership (including the existing authored
equipment fallback), rejects an installed/acquired chip, records all four chips,
equips them together and fills the available Hyper Charge resource once. It
preserves weapon selection. `InspectX3HyperChipCapsule()` separately performs
the hidden room's complete inventory/health visibility gate.
Ordinary single-part capsule policy is unchanged. GameManager's existing
collection keys retain the reward through equipment changes, JSON restoration
and stage reloads; no raw native flag or additional save schema is introduced.

## Validation and remaining scope

The test suite compares both complete image timelines with the extracted
animation data, checks graphic requests and reward/sound boundaries, and
round-trips every update through JSON/binary state. A bounded executor runs the
retained `05:C76E..C7A1` routing instructions for24 reward/cycle/direction cases.
It hooks the existing graphics-request and animation-set calls; it does not
emulate DMA, the whole actor scheduler or the PPU.

Engine tests check one-time four-chip delivery, full resource fill, unchanged
selection, old ordinary snapshots, invalid-state rejection and real effect
atlas changes. The muted D3D9 host runs the previous six ordinary cases plus
inbound/outbound Hyper Chip. It checks all four actual prepared atlases, cached
frame-sequence identity, eight full-engine snapshot continuations across cycle
boundaries, RNG, resource ownership and unchanged asset-cache sizes.

Reproduce after building the Sandbox and LevelSmoke host:

```powershell
$content = (Resolve-Path XSharp.LevelSandbox/bin/Debug/net9.0-windows7.0).Path
$hostDll = (Resolve-Path tests/XSharp.LevelSmoke/bin/Debug/net9.0-windows7.0/XSharp.LevelSmoke.dll).Path
$map = (Resolve-Path XSharp.LevelSandbox/Assets/Levels/X2/02.xlevel).Path
$packages = 'X1', 'X2', 'X3' | ForEach-Object { "--asset-package=$content/XSharp.Assets.$_.dll" }
dotnet $hostDll $map 0 --capsule-overlay "--content-root=$content" @packages
```

Add `--capsule-hyper-only` to run only the two special overlays. The host mutes
its channels before initialization and disables console auto-configuration.
Its imported Sponge scene is a presentation fixture, not the original hidden
Hyper Chip room. Original rendered-scene and original task scheduling equivalence
are not proved by these component tests. Results and exact hashes are retained in
[the host receipt](x3-hyper-chip-overlay-host.json).

## World integration and regeneration

The world host also accepts `--capsule-world --capsule-audio
--capsule-world-sequence=HyperChip` on the prepared Sponge fixture. It prepares
the complete inventory explicitly and checks actual dialogue/beam/parts,
celebration, resource fill, gold colors, stage music, state/RNG continuation and
post-acquisition suppression. Ordinary blue capsules retain the same regression
scenario. `--capsule-native-placement` on the exported `X3/10.xlevel` checks
absence before the prerequisites and natural camera-entry spawn after filling
the fixture inventory and leaving/re-entering. It does not play the original
stage route in an emulator.

Regenerate the body/hologram/dialogue bindings before rebuilding the engine and
data-only X3 package:

```powershell
python tools/parity/extract_x3_capsule_world.py --rom XSharp/Assets/ROMs/ZeroIsJegue.mmx
python tools/parity/extract_x3_capsule_hologram.py --rom XSharp/Assets/ROMs/ZeroIsJegue.mmx
python tools/parity/extract_x3_capsule_dialogue.py --rom XSharp/Assets/ROMs/ZeroIsJegue.mmx
dotnet run --project EnemyExtractor -- --rom XSharp/Assets/ROMs/ZeroIsJegue.mmx --x3-capsule-art --output XSharp.Assets.X3/Capsules
python tools/levels/regenerate_levels.py --game X3 --stage 10
python tools/levels/regenerate_levels.py --game X3 --stage 10 --no-build --check
```

The last pipeline publishes both the runtime package and protected generated
editable project. Stage0A's placement validation rejects ordinary-chip aliases,
wrong origins/camera targets and packed native fields. All nine supported stage
bindings remain semantic. Each Python source extractor also supports `--check`.
The world milestone's exact tests, assets, binaries and fixture hashes are in
[its separate receipt](x3-hyper-chip-world-host.json). Earlier overlay-only
receipts remain historical evidence for the previous implementation.

The final world milestone passes 5,502 engine cases (34 existing skips), 105
audio cases (7 skips), 79 extractor cases and 18 level-pipeline cases. The policy
matches 73,728 native-domain inventory combinations. Four muted current-host
cases pass: complete Hyper Chip with a golden celebration capture, hidden/ready
natural placement in X3/10, ordinary blue acquisition and mixed-armor acquisition.
Engine/shared binaries match the Sandbox; 21 regenerated art/palette artifacts
match, all four static extraction checks pass, and runtime/editable X3/10
regeneration reports zero stale destinations. The golden capture was visually
inspected; it is a hosted Sponge fixture image, not an original-emulator match.
