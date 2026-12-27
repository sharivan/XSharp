# X1 type 2 events 03, 09, 0C and 0D

This static review covers X1 USA 1.0, SHA-1
`449A00631208FBCC8D58209E66D0D488674B7FB1`. The
[event inventory](native-event-handlers-source.json) records the dispatch
table at `$80:F5B0`. Selectors, parameters and bus addresses are hexadecimal.
Coordinates, object group numbers and package event indices are decimal.

## Static findings

### 03 — Airport background

`$80:F605` leads to `$81:F875`. The controller rejects a duplicate active
selector through `$84:A205`. The parameter seeds the previous Y band.
`$81:F8FB` compares player Y with 1280 from `$86:E459`. Entering band
`00` (Y < 1280) starts two background transitions at (1024, 0) and
(1280, 0). Entering band `02` (Y ≥ 1280) selects half horizontal and
full vertical scrolling.

### 09 — Timed effects

`$80:F623` leads to `$81:FDF9`. A nonzero checkpoint at `$1F81` ends the
event immediately. Otherwise each of ten updates attempts up to three
effect allocations through `$82:82D3`. Failure ends that batch while the
timer continues. Each success consumes four random draws and creates
effect `03`, dispatched through `$80:F466` to `$81:EEB7`. The last update
requests sound command `2F`. There is no player crossing test.

### 0C — Fortress camera and object resources

`$80:F632` leads to `$88:EBBA`. At player X ≥ 2688 the controller sets the
requested maximum camera X at `$1E60` to 3840 and retires without rearming.
While X < 2688 and encounter state `$1F7D` equals 2, it requests object
group 10 once through `$1F08` and `$80:B087`. Actor `69` writes that state
at `$88:DBE4`.

### 0D — Power plant background

`$80:F637` leads to `$88:EBE7`. X < 2816 rearms the placement via
`$82:8387`. X ≥ 3104 consumes it via `$82:8398`. Inside that interval,
`$88:EC85` compares Y with 768 from `$86:E479` on every update. The first
sample and each band change select a mode. At Y < 768 both axes scroll
at half speed. At Y ≥ 768 the controller clears bit `02` of screen mask
`$00C0`, starts transitions at (0, 1024) and (256, 1024), then restores
the bit.

Both background controllers request each transition through `$80:E02E`,
wait for `$1F27` to clear and finish the pair in hold mode via `$80:E01E`.

## Package evidence

The X1 packages retain five placements in `events/native.json`.

| Stage | Index | Selector | Parameter | Position |
| --- | --- | --- | --- | --- |
| 02 | 1 | 09 | 00 | (128, 544) |
| 05 | 12 | 03 | 02 | (576, 1280) |
| 05 | 53 | 03 | 00 | (3440, 128) |
| 06 | 40 | 0D | 00 | (3008, 640) |
| 09 | 47 | 0C | 00 | (2688, 1392) |

The [exporter](../../ROMExporter/MegaEDX/MMXCoreLoader.cs) attaches
three `env_background_transition` markers to named
`env_background_follow` receivers in stages 05 and 06. The markers
enter the same bounded pool as the other type 2 camera events.
The airport preserves the checkpoint mode on a matching first sample.
The plant always acts on its first sample. A reversal to half speed
during its rise leaves the display mask unchanged, as in the
[plant handler](../parity/native-code/x1/x1-event-0d.md). The
[runtime tests](../../XSharp.Tests/X1BackgroundTransitionTests.cs)
check interruption, page coordinates, visibility and both X exits.
The palette entity at (3440, 128) handles a separate event.
The [crossing hook](../../tools/levels/hooks/x1_crossings.py)
selects only `04`. Stage 09 has an original group 10 directory entry at
`$86:ADF0`. It selects four records at `$86:AF4A` through `$86:AF61`.
The last one shares a graphics ID and palette selection with `$86:AEAD`
but writes to a different tile and palette destination. A shared map
snapshot does not establish equivalence of these object transfers.

The [exporter](../../ROMExporter/LevelWriter.cs) now reserves object
group 10 for this event. Both formats include all 66 resource states,
with the six additional keys (10, 0, 0..5) and unchanged defaults.
Requesting this group at runtime remains conditional on the encounter
state described above. That controller is still pending.

## Open checks

Live admission order, transition timing, effect presentation and the
complete fortress encounter remain unverified. The resource pointer alone
does not establish which actors need group 10.
