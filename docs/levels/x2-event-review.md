# X2 type 2 events 05, 07, 0C and 11

Only `0C` directly selects a background action by player position. The two
opening-stage events install other controllers. Event `11` initializes shared
ice block state. A camera marker can admit any of these four handlers.
Its coordinates alone do not define a player trigger.

## Source and units

This static review used the headerless X2 USA image at
`XSharp/Assets/ROMs/BestGame.mmx`, SHA-1
`637079014421563283CDED6AEAA0604597B2E33C`. The
[dispatch inventory](native-event-handlers-source.json) records the roots and
placements. Its [scope](native-event-handlers.md) leaves semantic review
pending. The observations below do not establish runtime parity.

IDs, selectors, modes and addresses use hexadecimal. Coordinates, event
indices and update counts below use decimal. Positions are integer pixels
from the stage origin, increasing right and down. Background positions use
their own scroll coordinates. The player comparisons read
[`09DD` and `09E0`](../parity/x2-strike-chain/README.md#airborne-shot-placement-and-the-shared-x2-buster-records).
An interval `[a, b)` includes `a` and excludes `b`.

| Stage | ID | Trampoline | Entry | Native indices and marker positions in order |
| --- | --- | --- | --- | --- |
| X2/00 | `05` | `80:F897` | `01:FAE6` | 20 (4560, 640), 34 (5472, 832) |
| X2/00 | `07` | `80:F8A1` | `04:DC11` | 38 (5552, 912), 45 (6352, 912) |
| X2/02 | `0C` | `80:F8B6` | `04:DC71` | 32 (1920, 640), 33 (1920, 896) |
| X2/06 | `11` | `80:F8CB` | `04:DD70` | 4 (128, 640), 78 (2712, 880), 86 (3168, 880) |

All nine records have parameter `00`. The [X2 camera reader](native-spatial-triggers.md#x2-streamed-camera-locks-and-shared-controller-slots)
uses `00:DACB` to allocate one of 16 shared type 2 records. The dispatch
table is at `80:F838`. Helper `08:DE4A` counts other active records of
the selected ID in steps of two, excluding the caller.

## Opening stage constructors

**05.** At `01:FAF1..FB4A`, the constructor uses twice the count of
existing `03` records as its first child selector. It stops at three
records. Starting with none gives selectors `00`, `02` and `04`.
A full pool leaves the allocation pending.
The child at `01:F6BA` checks player X in `[4352, 5632)` at `01:F7A2`.
It requests a type 0 actor `08` at (4560, 728), (5216, 792) or
(5216, 888) from `06:F12E`, then attempts to link a type 1 effect `10`.
The repeat path loads a 120-update countdown. The two markers therefore
do not represent two individual child spawn points.

**07.** At `04:DC1C..DC70`, the constructor requests one `06` controller
only if none is active. The child at `04:DB31..DC10` checks player X in
`[5376, 6400)`. It attempts a group of five type 0 actors `09` with
selectors `00` through `04` at (5552, 972), releases a partial group on
allocation failure and loads a 300-update countdown after success.
The actor at `07:F22A` has a further branch at `07:F2B0`. Selector `02`
can request type 3 actor `13` when `1F61` is below three, then attempt
type 1 effect `15`. The actor dispatch at `80:FCBD` leads to `02:B5D0`.
The visual identities of these opening-stage children remain unconfirmed.

## Wire Sponge background controller 0C

`04:DC71` rejects duplicates. At `04:DC8A`, player X below 1728 retires
the controller through `00:DB4B`, which also clears the linked event's
status byte when present. When Y is below 1024 and X is at least 3008,
`00:DB5C` retires the controller without clearing that byte. Y at or above
1024 skips the upper X check.

`04:DD40` reads two X thresholds from `06:F170`. It remembers the
selected band and requests a state change only when that band changes.

| Player X while resident | Band | Additional Y condition for starting the action |
| --- | --- | --- |
| Below 2128 | `00` | None |
| `[2128, 2704)` | `02` | Y below 1024 |
| At or above 2704 | `04` | Y below 1024 |

The band is stored before the Y check. Crossing Y alone in an unchanged
band does not start a skipped transition. The initial action is `04` and
the initial previous band is `06`, so a skipped change can leave the
initial action running.

The outer actions share `04:DCC3`. They clear the BG2 bit in `00C1`,
select half-speed background tracking (mode `02`) and restore the bit
after a 20-update countdown. `08:8334` writes the mask to main-screen
register `212C`.
The middle action at `04:DCF7..DD3F` clears the same bit and requests two
scroll transitions, first at (0, 1280), then at (256, 1280). It waits for
`1F3A` to clear after each request, restores BG2 and holds the background
in place (mode `0C`). The X2 background dispatcher at `00:DEE0` uses
the mode table at `00:DF09` and transition routines at `00:DFDB..E036`.

### Reusable background transition

The X2/02 export links both entrances at (1920, 640) and (1920, 896)
to one `env_background_follow` called `greenhouse_background`. The two
`env_background_transition` placements read their bands, exit limits, wait,
page coordinates and rise from the stage and camera instructions. Camera
admission uses the shared 16-slot type 2 pool. On the first update, the
duplicate check at `08:DE4A` also sees slots awaiting initialization.
The rejected entrance is eligible for another camera scan.

The receiver runs before the marker regardless of layout declaration
order. With the request at tick 0 the first page moves down by 256 on
tick 1. It then rises 16 pixels per update. Tick 17 requests the second
page, tick 18 moves it down, and tick 34 shows it at (256, 1280).
An outer action hides the background for ticks 0–19 and shows it at 20.
Changing band can interrupt a rise. Retirement alone never changes the mask.

The separate type 3 actor `1C` at (2400, 896) also controls BG2.
`02:B8D0` retires the parent below X=2176 or when X is at least 2672
and Y is below 848. `02:B924` compares the current X with the saved
pre-motion X at `09FA`. Crossing from X ≤ 2672 to X > 2672 hides BG2.
Crossing back restores it. `00:E26D` submits the parent when `1F3A` is
clear. Before background tracking, `00:D228` adds (128, 1392) to the camera
and subtracts the parent position. The later type 2 update can overwrite
the mask. The external action at `04:DCC3` changes mode without clearing
`1F3A`. A future platform implementation must distinguish that flag from
the active tracking mode. The parent, five moving platforms, contact
handling and their effects on the background remain outside this change.

## Crystal Snail ice block initializer 11

After rejecting duplicates, `04:DD8C..DDAF` clears 18 state bytes at
`7F:CD90..CDA1` and copies 18 initial Y positions from `06:F17C` to
`7F:CDB0..CDD3`. The final state returns without repeating the writes.
The [ice block receiver](../parity/x2-spin-wheel/drillable-block-source.json)
at `03:CB2C` reads both arrays by selector. The
[block family review](../parity/x2-spin-wheel/drillable-blocks.md#family-audit)
distinguishes this falling actor from static drilling targets.

## Current export and remaining work

[LoadEventsToEngine](../../ROMExporter/MegaEDX/MMXCoreLoader.cs) records
each native event before decoding its type.
[LevelWriter](../../ROMExporter/LevelWriter.cs) preserves all nine rows in
`events/native.json`. The type 2 switch emits dedicated entities
for the two Wire Sponge markers. Four opening-stage markers still lack
corresponding entities. At each of the three Crystal Snail markers, two `env_palette_animation` entities come from
type 1 event `33` with selectors `13` and `12`. The package also retains
26 type 3 placements of `40` as `original_object`. They reference 18
distinct indices, with `0A` through `11` each appearing twice. The
[object inventory](../objects/implementation-progress.json) still lists
the ice block controller as pending.

The opening constructors and the shared block initializer remain export
gaps. [Controller tests](../../XSharp.Tests/X2BackgroundTransitionTests.cs)
exercise both camera entrances, retirement, duplicate admission, vertical
gating, interruption and the two page rises. The exporter checks both
placements in editable and compiled projects. Full visual replay including
the moving platforms remains open.
