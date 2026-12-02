# X3 Hyper Chip overlay and reward

The ordinary capsule's reward overlay previously rejected the separate Hyper
Chip program. `X3ArmorCapsuleOverlayControl` and its prepared world effect now
support that four-part cycle. This is the overlay/reward component; the hidden
world capsule, its admission, dialogue, outer acquisition sequence and golden
player palette are still unfinished. No exported stage enables a substitute
ordinary capsule for this special program.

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

The source also records the special visibility gate at `13:C00B..C030` for
stage0A: `(1FD1 & 1FD4) == FF`, `1FD7 == 0F` and `09FF == 1FD2`, before the
shared ownership dispatch. These raw fields are investigation evidence, not
new opaque entity properties. Their full semantic inventory/health projection
and level-export admission are the next world-integration work. They must not
be replaced with a check for four equipped parts alone.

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
preserves weapon selection. It does not perform the hidden room's complete
stage/collectible/health visibility gate and must not be used as that gate.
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
Hyper Chip room. Original rendered-scene equivalence, golden player palettes,
the special capsule's admission/outer scene and original task scheduling are not
proved by these component tests. Results and exact hashes are retained in
[the host receipt](x3-hyper-chip-overlay-host.json).
