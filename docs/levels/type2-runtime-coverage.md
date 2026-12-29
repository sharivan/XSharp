# Runtime coverage of native type 2 events

This review follows the [USA dispatch inventory](native-event-handlers-source.json)
through the XSharp exporter, packaged maps and engine. **44 of 60 placed
IDs have a direct runtime route** when counted separately by game.
They account for 1,576 of 1,619 type 2 records. Camera locks alone
contribute 882 rows and resource changes contribute another 476.

## Dispatch and scope

The [inventory guide](native-event-handlers.md) describes the 35 entries
per game. Calls use a JSL followed by RTS. Returns are immediate RTS entries.
Targets count distinct called addresses within a game. Several selectors
share a target. Every placed selector calls a target. An unplaced selector
can still run as a child of another event.

| Game | Directory | Entries | Calls | Returns | Targets | Streams | Placed IDs | Placed targets |
| --- | --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| X1 | `80:F5B0` | 35 | 35 | 0 | 30 | 13 | 26 | 22 |
| X2 | `80:F838` | 35 | 28 | 7 | 21 | 13 | 17 | 10 |
| X3 | `80:F6CF` | 35 | 33 | 2 | 22 | 15 | 17 | 14 |
| Total | — | 105 | 96 | 9 | 73 | 41 | 60 | 46 |

The [40 level packages](../../XSharp.LevelSandbox/Assets/Levels) provide
one primary event stream each. This review counts the alternate Doppler II
stream in `X3/11.xlevel` once as stage 14. Its 35 records extend the primary
total of 1,584. The [51 playable choices](native-stage-variants.md) reuse
these streams. Addresses, IDs and selector parameters use hexadecimal.
Stage numbers, counts and positions use decimal.

## Runtime routes

Each cell gives **distinct IDs (placement records)**. Each placed ID
appears in exactly one category per game. The totals count the same ID
in different games separately.

| Game | Placed | Direct | Shared | Partial | Open |
| --- | ---: | ---: | ---: | ---: | ---: |
| X1 | 26 (417) | 19 (400) | 0 (0) | 0 (0) | 7 (17) |
| X2 | 17 (529) | 14 (522) | 0 (0) | 0 (0) | 3 (7) |
| X3 | 17 (673) | 11 (654) | 3 (11) | 2 (6) | 1 (2) |
| Total | 60 (1619) | 44 (1576) | 3 (11) | 2 (6) | 11 (26) |

- **Direct** means that a source row produces a marker, a bound crossing
  or an explicit loader action with a corresponding runtime receiver.
  This assumes the relevant content modules, native-controller settings
  and script host are available. A controller can still miss branches.
- **Shared** means a stage-level implementation reproduces a reviewed
  effect across the region. The native placements have no individual
  admission or retirement path in that implementation.
- **Partial** means another system reproduces an isolated consequence
  of a reviewed event, such as a door delay or a layout choice.
- **Open** means this review found no event route. A stored resource,
  a nearby actor or a standalone child cannot establish one.

The [export switch](../../ROMExporter/MegaEDX/MMXCoreLoader.cs),
[animation exporter](../../ROMExporter/LevelWriter.Animations.cs) and
[level loader](../../XSharp/Engine/IO/LevelEntityLoader.cs) supply most
bindings. The [spatial review](native-spatial-triggers.md) describes the
common camera, checkpoint and resource splitters. For IDs `15` through
`1A`, orientation names describe the line. The low and high parameter
nibbles choose the forward and backward changes respectively.

Counting authored classes answers a different question. Across the same
streams, distinct `trigger_`, `logic_` and `env_` names number 6, 6 and 8
in X1, 4, 0 and 7 in X2, and 5, 3 and 8 in X3. The union has 33 names.
This includes effects from other event types and excludes helpers created
only at load time. Class counts cannot measure coverage of the dispatcher.

## X1

| ID | Target | Rows | Route | Runtime path or gap |
| --- | --- | ---: | --- | --- |
| `00` | `81:F69B` | 165 | Direct | `trigger_camera_lock` applies the bounds selected by the player position. |
| `02` | `87:F797` | 7 | Direct | `logic_clear_gate` waits for enemies to clear, then replaces gate rows. The loader converts older checkpoint aliases. |
| `03` | `81:F875` | 2 | Direct | Airport `env_background_transition` markers remember opposite initial bands and drive two visible page rises or half-X tracking. |
| `04` | `81:F91A` | 18 | Direct | `trigger_scene_transfer` handles one shaft. Two `trigger_foreground_blend` lines and 15 `trigger_player_crossing` lines handle the other parameters. |
| `05` | `81:FC47` | 12 | Direct | `logic_sine_faller_spawner` emits actors through the X1 enemy module. |
| `09` | `81:FDF9` | 1 | Open | Up to three effect allocations per update for ten updates while the initial checkpoint is active. |
| `0B` | `81:FF12` | 20 | Direct | `trigger_checkpoint` uses the native parameter for the checkpoint and crossing direction. |
| `0C` | `88:EBBA` | 1 | Open | The fortress package contains object group 10. The encounter request and the camera change at X ≥ 2688 still need a controller. |
| `0D` | `88:EBE7` | 1 | Direct | The power plant's vertical `env_background_transition` rearms on the left, retires on the right and hides BG2 during both rises. |
| `0E` | `82:FB2F` | 1 | Direct | `logic_road_attacker_carrier` controls the opening-stage carrier through the X1 enemy module. |
| `0F` | `82:FB6D` | 5 | Direct | `logic_sea_attacker_spawner` selects the emitter variant through the X1 enemy module. |
| `10` | `82:FCA9` | 2 | Open | Stage 06 has two rows. No placement route identified. |
| `13` | `82:FE07` | 1 | Open | Stage 05 has one row. No placement route identified. |
| `14` | `82:FE49` | 2 | Open | Stage 01 has two parameter variants. No placement route identified. |
| `15` | `83:FD7B` | 97 | Direct | Vertical `trigger_change_dynamic_property` line for object tiles. |
| `16` | `83:FD7B` | 3 | Direct | Vertical `trigger_change_dynamic_property` line for background tiles. |
| `17` | `83:FD7B` | 25 | Direct | Vertical `trigger_change_dynamic_property` line for palettes. |
| `18` | `83:FD7B` | 16 | Direct | Horizontal `trigger_change_dynamic_property` line for object tiles. |
| `1A` | `83:FD7B` | 6 | Direct | Horizontal `trigger_change_dynamic_property` line for palettes. |
| `1C` | `83:FEA0` | 9 | Open | Stage 04 has six rows with parameter `03` and three with `00`. No placement route identified. |
| `1D` | `87:FB40` | 1 | Open | The Body capsule hook bypasses the RT-55J room sequence in stage 02. |
| `1E` | `82:FE74` | 8 | Direct | Each `logic_slide_cannon_spawner` attempts a platform and gun separately, retries its small child and rearms on camera exit. The small child's art is pending. |
| `1F` | `87:FCE7` | 9 | Direct | `env_electric_discharge` decodes direction and interval in the power plant. |
| `20` | `87:FD4F` | 2 | Direct | `LevelEntityLoader` reads the stage 05 and 10 records and calls the X1 boss factory `logic_storm_eagle_room`. |
| `21` | `87:FDC7` | 2 | Direct | `env_power_plant_light` runs the two stage 06 lighting cycles. |
| `22` | `82:FF5C` | 1 | Direct | `env_palette_animation` runs the distance-driven fortress progression program in stage 10. |

The [X1 enemy module](../../XSharp.Enemies.X1/Module.cs) supplies three
factories. The [boss module](../../XSharp.Bosses.X1/Module.cs) supplies
[EagleRoom](../../XSharp.Bosses.X1/EagleRoom.cs). For `04`, the
[crossing hook](../../tools/levels/hooks/x1_crossings.py) connects the
airport and fortress scripts to platform routes or blend inputs.
The packaged callbacks in stages 05, 09, 10 and 11 contain those actions.

See the [review of four pending controllers](x1-event-review.md), the
[RT-55J room sequence](x1-chameleon-arena.md), the
[Slide Cannon owner boundary](../enemies/native/review/X1-SlideCannon.md),
the [power plant](x1-power-plant.md) and
[fortress progression](native-level-animation.md#x1-sigma-fortress-ii-progression).

The remaining call entries have no placements in this sample.

- `01` → `81:F762`, `06` → `81:FCDD`, `07` → `81:FD6C`, `08` → `87:F8A0`
- `0A` → `81:FE86`, `11` → `82:FD03`, `12` → `82:FDC6`, `19` → `83:FD7B`
- `1B` → `83:FE44`

## X2

| ID | Target | Rows | Route | Runtime path or gap |
| --- | --- | ---: | --- | --- |
| `00` | `02:EB1C` | 312 | Direct | `trigger_camera_lock` applies the bounds selected by the player position. |
| `05` | `01:FAE6` | 2 | Open | Opening-stage constructor for up to three `03` controllers. The child allocation sequence is pending. |
| `07` | `04:DC11` | 2 | Open | Opening-stage constructor for a `06` controller. Its five-actor group and failed-allocation cleanup are pending. |
| `0B` | `01:FC64` | 32 | Direct | `trigger_checkpoint` uses the native parameter for the checkpoint and crossing direction. |
| `0C` | `04:DC71` | 2 | Direct | Two `env_background_transition` markers share the Wire Sponge `env_background_follow` receiver. |
| `0E` | `03:F615` | 2 | Direct | Two horizontal `env_background_transition` markers control the [desert background](x2-open-event-audit.md). Both retire above the height limit. |
| `0F` | `03:F6F5` | 1 | Direct | A vertical `env_background_transition` shares the desert receiver and retains an interrupted rise flag. |
| `11` | `04:DD70` | 3 | Open | Crystal Snail needs the shared initializer for 18 ice-block states and Y positions. |
| `12` | `04:DDB0` | 5 | Direct | `env_palette_animation` runs the delayed Wheel Gator sunset program at five placements. |
| `15` | `01:FD1F` | 64 | Direct | Vertical `trigger_change_dynamic_property` line for object tiles. |
| `16` | `01:FD1F` | 1 | Direct | Vertical `trigger_change_dynamic_property` line for background tiles. |
| `17` | `01:FD1F` | 26 | Direct | Vertical `trigger_change_dynamic_property` line for palettes. |
| `18` | `01:FD1F` | 38 | Direct | Horizontal `trigger_change_dynamic_property` line for object tiles. |
| `19` | `01:FD1F` | 1 | Direct | Horizontal `trigger_change_dynamic_property` line for background tiles. |
| `1A` | `01:FD1F` | 32 | Direct | Horizontal `trigger_change_dynamic_property` line for palettes. |
| `1C` | `01:FD1F` | 5 | Direct | Vertical `trigger_player_crossing` lines call `SetMaterial` on `env_debris_material`. |
| `1D` | `01:FD1F` | 1 | Direct | A horizontal `trigger_player_crossing` calls `SetMaterial` on `env_debris_material`. |

The [X2 review](x2-event-review.md) separates the two opening-stage
constructors, the greenhouse and the shared ice-block initializer.
In commit `09a8b17a`, the [moving platform controller](../../XSharp.Enemies.X2/Enemies/Functional/GreenhousePlatform.cs)
adds a second writer to the greenhouse background. That parent is type 3
ID `1C`. Its five possible children do not add type 2 rows. Type 2
ID `1C` instead selects debris material through the
[debris hook](../../tools/levels/hooks/x2_debris.py). Wheel Gator's shake
and scroll routine runs separately from the
[sunset palette program](native-level-animation.md#gator-timed-scenery-palette).

The remaining call entries have no placements in this sample.

- `01` → `01:F49E`, `02` → `01:F5B1`, `03` → `01:F6BA`, `04` → `01:F7B9`
- `06` → `04:DB31`, `09` → `01:FB4B`, `0A` → `01:FBD8`, `0D` → `2A:FA49`
- `13` → `01:FCB2`, `14` → `01:FCF4`, `1B` → `01:FE05`

IDs `08`, `10`, `1E`, `1F`, `20`, `21` and `22` return immediately and have no placements.

## X3

| ID | Target | Rows | Route | Runtime path or gap |
| --- | --- | ---: | --- | --- |
| `00` | `03:DD76` | 405 | Direct | `trigger_camera_lock` applies the bounds selected by the player position. |
| `03` | `03:C17B` | 3 | Direct | Three `env_scrolling_overlay` snow markers share the Buffalo turbine shutdown signal. |
| `04` | `03:C473` | 39 | Direct | `trigger_background_scroll` selects mode and offsets on `env_background_follow`. |
| `05` | `03:C4CF` | 2 | Direct | `X3BeetleSky` selects both BG2 pages and advances the alternating horizontal scroll. The stage 03 overlay belongs to `1E`. |
| `08` | `39:B6C4` | 5 | Partial | One stage 04 `boss_door` models the 255-update hold linked to one marker. The window effect and other parameters remain open. |
| `09` | `03:C5A5` | 2 | Open | Buffalo needs the additional BG3 transfers, weapon-dependent scroll and re-entry delay. |
| `0B` | `3D:FF1D` | 28 | Direct | `trigger_checkpoint` uses the native parameter for the checkpoint and crossing direction. |
| `0C` | `03:C7B3` | 9 | Direct | `logic_camera_group` admits terrain receivers that send break outputs to `env_map_patch`. |
| `0D` | `39:BACE` | 1 | Direct | `env_x3_intro_pulse` controls the intro fixed color. `logic_x3_intro_signal` supplies its separate signal. |
| `0E` | `39:BB61` | 8 | Shared | The stage 04 hook builds `trigger_push` volumes and one `env_current_particles` emitter for the current field. |
| `10` | `39:BC7B` | 1 | Shared | One stage 00 `env_parallax_plane` handles the fade and background rise. Automatic boss defeat signaling remains open. |
| `15` | `39:BF8D` | 93 | Direct | Vertical `trigger_change_dynamic_property` line for object tiles. |
| `17` | `39:BF8D` | 34 | Direct | Vertical `trigger_change_dynamic_property` line for palettes. |
| `18` | `39:BF8D` | 25 | Direct | Horizontal `trigger_change_dynamic_property` line for object tiles. |
| `1A` | `39:BF8D` | 15 | Direct | Horizontal `trigger_change_dynamic_property` line for palettes. |
| `1E` | `04:E1E5` | 2 | Shared | One stage 03 `env_scrolling_overlay` handles both BG3 regions. |
| `21` | `3A:FA48` | 1 | Partial | The Doppler I variant selects patches 7 and 8 from the officer outcomes at level load. The event placement has no independent controller. |

Commit `ab4d4178` connects the [intro pulse and signal](../../XSharp/Engine/Entities/Logical/X3IntroPulse.cs).
The signal comes from **type 0** ID `08`. Only the pulse counts under
type 2 ID `0D`. The [scenery review](x3-event-review.md) separates the
other snow and background actions.

The [current hook](../../tools/levels/hooks/x3_current.py) constructs the
field independently of marker order. The [two stage planes](native-level-animation.md#x3-event-controlled-scenery)
have `SpawnOnNear` disabled. For `08`, the [door exporter](../../MegaEDXCore/MegaEDX/BossDoorMaps.cs)
and [door runtime](../../XSharp/Engine/Entities/Objects/BossDoor.cs)
reproduce a [post-close wait](../bosses/review/x3-room-doors/Timing.md).
For `21`, the [Doppler I branch](native-stage-variants.md#nightmare-police-and-doppler-i)
uses the session's two officer results. Neither effect demonstrates a
complete type 2 controller.

The remaining call entries have no placements in this sample.

- `01` → `01:FE64`, `02` → `32:F1E0`, `06` → `03:F95C`, `07` → `39:B6C4`
- `0F` → `39:BC7B`, `11` → `39:BEFD`, `12` → `39:BEFD`, `13` → `39:BF4B`
- `14` → `39:BF8D`, `16` → `39:BF8D`, `19` → `39:BF8D`, `1B` → `39:C073`
- `1C` → `39:BF8D`, `1D` → `39:BF8D`, `1F` → `3D:F800`, `20` → `39:C0CB`

IDs `0A` and `22` return immediately and have no placements.

## Verification boundary

The [deterministic check](../../tools/parity/test_type2_runtime_coverage.py)
compares every matrix ID, target and row count with the inventory and
recomputes both summary tables. Run it from the repository root.

```powershell
python -B -m unittest discover -s tools/parity -p test_type2_runtime_coverage.py -v
```

Route classifications come from static inspection. The check cannot
establish that a controller actually ran in a scene. For example, the
[X2 transition tests](../../XSharp.Tests/X2BackgroundTransitionTests.cs),
[platform tests](../../XSharp.Tests/X2GreenhousePlatformTests.cs) and
[X3 pulse tests](../../XSharp.Tests/X3IntroPulseTests.cs) exercise specific
paths. The dispatch inventory still marks semantic reviews as pending.
The [whole-movie registry](../parity/verified-movies.json) contains zero
certified references for each game. It supplies no denominator for a
percentage of scenes at parity. Certification requires independent
comparison from the initial state through every update, including the
player, camera and hidden or logical entities.
