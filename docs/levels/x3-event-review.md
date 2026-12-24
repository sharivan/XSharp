# X3 type 2 scenery events 03, 05, 09 and 0D

This static review covers the eight placements of these four selectors in the
USA X3 image, SHA-1 `B226F7EC59283B05C1E276E2F433893F45027CAC`. It follows the
[dispatch inventory](native-event-handlers-source.json) and checks the JSON
entries in the local `XSharp.LevelSandbox/Assets/Levels/X3` packages. The
SHA-256 of `events/native.json` matched `nativeEventsSha256` in the inventory
for stages 00, 02 and 03. The source review is static. The export and slot tests below run separately.

Addresses and event IDs are hexadecimal. Positions, directory numbers, package
event indices and update counts are decimal. A range `[a,b)` includes `a` and
excludes `b`. Package indices serve only to locate the rows in this export.

| Stage | Type 2 ID | Package indices | Camera admission markers (X,Y) | Trampoline and handler |
| --- | --- | --- | --- | --- |
| 02 Blizzard Buffalo | 03 | 62, 89, 90 | (3968,800), (5120,640), (5120,896) | `80:F724` → `03:C17B` |
| 03 Gravity Beetle | 05 | 34, 124 | (2560,2944), (6560,384) | `80:F72E` → `03:C4CF` |
| 02 Blizzard Buffalo | 09 | 49, 71 | (3200,1408), (3968,1472) | `80:F73D` → `03:C5A5` |
| 00 Intro | 0D | 79 | (6272,640) | `80:F74D` → `39:BACE` |

## Admission and route selection

The camera scanner at `00:DE43` and reader at `00:DED3` admit markers through
the moving camera bands. Type 2 uses `02:D832` and `02:D88D` to find a free
16-byte slot in `1D18..1E17`. The regular pass at `00:DB5D` dispatches through
`00:F6CF`. The four initializers call `04:D3E8`, which scans occupied slots
for the same event ID and excludes the caller. This explains why a second
entrance can refer to a single running effect. `02:D917` clears the source
marker before retiring the slot. Entering directly at `02:D928` skips that
rearm step.

The [foreground variants](native-stage-variants.md) are chosen at `00:BE98`.
Stage 02 uses directory 14 when `1FC0` bit 6 is set (Triad Thunder). Stage 03
uses directory 15 when `1FBE` bit 6 is set (Parasitic Bomb). Both packages
contain the corresponding `layouts/variants.json`. None of the four handlers
reviewed here selects a different stage or layout. Event 09 uses the same
Triad Thunder flag to choose a visual effect's scroll behavior.

## Buffalo camera regions

Both `03:C392` (03) and `03:C76C` (09) compare the camera top-left at
`1E5D/1E60` strictly against four words per rectangle. Source word order is
maximum X, minimum X, maximum Y, minimum Y. The table below converts the
strict lower comparisons to half-open integer ranges. Presence is checked
while waiting, activation starts the effect and sustain governs steady state.

| ID | ROM data | Phase | X | Y |
| --- | --- | --- | --- | --- |
| 03 | `06:DF70` | Activation | [3841,5088) | [513,769) |
| 03 | `06:DF78` | Sustain | [3825,5104) | [497,785) |
| 03 | `06:DF80` | Presence | [3521,5152) | [193,833) |
| 09 | `06:E013` | Activation | [2817,7936) | [1282,2048) |
| 09 | `06:E01B` | Sustain | [2801,7952) | [1266,2064) |
| 09 | `06:E023` | Presence | [2497,8000) | [962,2112) |

### 03 snow

`03:C186` initializes the effect. `03:C21D` and `03:C2E6` sample bit 0 of
`1F53` while waiting and at steady state. The turbine sets that bit at
`07:E26F`. During cleanup `03:C1F6` selects the non-rearming exit when the bit
is set. The [snow review](native-level-animation.md#x3-event-controlled-scenery)
describes the transfers, color ramps and camera deltas.

The stage 02 package has three `env_scrolling_overlay` placements named
`buffalo_snow`. The turbine at (4096,864) connects `OnKilled` to `StopSnowfall`
with zero delay. [MMXCoreLoader.cs](../../ROMExporter/MegaEDX/MMXCoreLoader.cs)
emits each marker at its original place in the event stream.
[CameraEventSpawner.cs](../../XSharp/Engine/Entities/CameraEventSpawner.cs)
reserves a type 2 controller for camera-streamed snow in the bounded
profile. The first marker precedes two locks at (3968,896). When there
is one free record, snow claims it first. With no records free, a retry
requires re-entry. [Slot tests](../../XSharp.Tests/X3SnowfallSlotTests.cs)
also check release on leaving the presence region and unlimited mode.
The regeneration check preserves this order in both formats.

### 09 additional BG3 effect

`03:C5C4` samples `1FC0` bit 6 once during initialization. At `03:C741`,
ownership gives BG3 scroll (camera X − 3072, camera Y), in 16-bit arithmetic.
Without the weapon the position stays at (0,256). The bounds apply in both
cases. `03:C637` checks presence and activation. `03:C668` and `03:C680`
request selectors 1 and 2 with transfer waits. `03:C69A` starts the color
transition. After a 30-update hold, `03:C6E1` checks sustain. On leaving,
`03:C6F4` and `03:C720` run the exit sequence and set a 60-update re-entry
delay. Leaving the presence region while waiting selects cleanup at `03:C600`.

The stage 02 transfer list for selector 2 points to `3E:E580` and covers
4096 bytes at VRAM word `0800`. The snow snapshot uses selector 3, which
overwrites the first 2048 bytes of that map from `3E:F580`. The package has
only the snow controllers and their 256×256 scenery plane. The checkpoint
and two palette actors at (3200,1408) do not implement 09. The second
marker has no corresponding authored actor. An export of 09 needs its own
map state, the two entrances and the sampled weapon-dependent scroll.

## 05 Gravity Beetle background

`03:C4DA` waits for integer player X at `09DD` to reach 2560, including
equality. The test repeats while the player is left of the threshold. The
markers have source parameters 00 and 01. The reviewed state machine uses
the same threshold for both and shows no branch on the incoming parameter.
`03:C4E7` checks duplicates, selects BG2 mode `0C` (Hold) and clears the
scroll positions. `03:C526` saves the current object selector, requests object
`13` and sets tile selector 1. `03:C548` and `03:C556` wait for transfers.
`03:C56D` then adds the horizontal camera delta (`1E5D` minus `1E7A`) to
`1E9D` and subtracts one on odd ticks of `09CC`.

Stage 03 stores `Half,Hold,Hold` in `env_background_follow` for checkpoints
0, 1 and 2. Its `resources/index.json` contains only background bank 0.
Neither 05 marker has an authored actor. The existing `env_scrolling_overlay`
models event 1E, which uses a different scroll step and regions. The
[staged tile review](native-level-animation.md) identifies the object `13`
transfer to VRAM word `5800`. The trigger, resource request and alternating
scroll step still need representation. The conditions that would force
cleanup at `03:C512` during play remain unconfirmed.

## 0D Intro fixed color and the separate type 0 event 08

`39:BAD9` initializes after duplicate suppression. The reviewed loop at
`39:BB13` has no further coordinate threshold. Every eight updates it changes
`00CC` by the signed step in the controller. The rising phase clamps to 11
and reverses when the result reaches 12. With `1F53` clear, a falling value
below 4 resets to 5 and starts rising again. With `1F53` nonzero, the falling
phase continues to zero and selects cleanup at `39:BB00`. `39:BB56` copies
the level to `00CD` and half the level to `00CB`.

Stage 00 has two distinct type 0 records at (6136,679). Index 75 is ID 08
at `3C:D0A1`. Index 76 is ID 07 at `3C:D0A8`. For 08 the dispatcher at
`00:DB04` indexes `00:F49B` and reaches `00:F4F0` then `01:E439`.
`01:E463` selects state `0E`. Its handler at `01:E5BF` checks camera X
against `1400` (5120 pixels) and `01:E5CD` writes 1 to `1F53` at or above
the threshold. This establishes a source of the byte tested at `39:BB37`.
The exact first observed pulse and the order of admissions on each approach
still require a trace.

The package contains one `boss_door` at the shared position, corresponding
to ID 07 in [MMXCoreLoader.cs](../../ROMExporter/MegaEDX/MMXCoreLoader.cs).
There is no separate 08 controller or 0D actor. The existing
`env_parallax_plane` implements event 10. Connecting the pulse to a door
output would assume timing that the shared coordinates alone cannot prove.

## Verification boundary

[LevelEntityLoader.cs](../../XSharp/Engine/IO/LevelEntityLoader.cs) retains
special handling for selected native records. Its native event pass does not
supply the missing 05, 09, 0D or type 0 ID 08 behaviors. The stored records
permit future export work. DMA timing, rendered colors, live traversal
and import of an in-progress snowfall from a native movie remain unverified.
The inventory's pending semantic review flags remain unchanged.
