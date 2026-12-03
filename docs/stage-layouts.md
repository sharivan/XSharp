# Stages, layouts and interface entities

A **stage** is the collection of content currently loaded into the engine. It is
not the numeric original-game stage ID (`CurrentStage`). `engine.Stage` owns the
current `GameLayout` and named `MenuLayout` instances. A layout has named layers,
visibility, an update switch, an input switch and an ordering value.

```
Stage
  GameLayout (gameplay)
    background -> existing BackgroundLayout tile grid
    foreground -> existing ForegroundLayout tile grid
    actors     -> gameplay entities
    hud        -> gameplay HUD entities
  MenuLayout (pause.native, pause.custom, or an authored name)
    background -> InterfaceTileLayout tile grid and/or background HUD entities
    hud        -> MenuHUD entities
```

The tile grids use the **same `Layout`, `Scene`, `Block`, `Map`, and `Tile` types**
for menu and gameplay content. `Scene` continues to mean a spatial subdivision,
not a whole menu. `InterfaceTileLayout` supplies its own prepared tile sheet and
palette; its coordinates do not depend on the gameplay camera. Additional layers
can be declared with `AddLayer`. Existing foreground/background renderer and
collision paths remain the gameplay implementation, exposed through `GameLayout`
for compatibility; this milestone does not replace their native priority/color
math or add multiple simultaneous gameplay physics worlds.

## Entity lifecycle and clocks

`MenuHUD : HUD : Sprite : Entity` opts into the interface update domain. Existing
HUD classes such as `PlayerHealthHUD` can also be attached to a menu directly;
they keep their original class, state and animation resources. Unbound gameplay
HUDs retain their existing gameplay domain. Both domains use
the same entity factory, states, `PreThink`, `Think`, `PostThink`, spawn, kill and
cleanup mechanisms. Menu entities are excluded from gameplay controller and HUD
passes, so they cannot receive a second update or render accidentally. Attached
HUDs also ignore gameplay camera streaming bounds, including in a menu with no
gameplay camera.

Each menu layout owns a monotonic frame clock. Its entities, animation frames,
`KillOnNextFrame` and Source-style delayed outputs continue while gameplay is
paused. No additional gameplay frame, RNG call, player motion or camera motion
is performed for a menu update. `Visible = false` hides a layout without stopping
its updates. `UpdatesEnabled = false` stops its clock; `ReceivesInput = false`
stops keyboard/controller activation without hiding it. `Active = false` disables
both presentation and updates. The native pause controller owns the active state
of `pause.native`; gameplay retains its separate native pause timing.

Menu Source I/O uses `layout.Outputs`, whose selectors and delayed queue are
scoped to that layout. Two layouts can use the same target name without sharing
outputs. Cross-domain commands should be forwarded deliberately by the owning
game/controller. The level's ordinary `engine.EntityOutputs` queue retains its
existing gameplay clock.

Snapshots retain menu entity state through the existing entity serializer and
append a stage-layout extension for clocks, input edges, layer visibility,
activity, local delayed outputs and local map replacements. Static tile grids,
custom layers and their assets must be declared again by the level's loading
callback, just like gameplay content. No fields were added to existing `Entity`,
`Sprite` or gameplay HUD serialized state.

## Reusing an existing HUD

During loading, an authored menu can create a `PlayerHealthHUD` directly
(the class is in `XSharp.Engine.Entities.HUD`):

```csharp
var menu = engine.Stage.GetMenuLayout("custom-equipment");
var health = menu.Add<PlayerHealthHUD>(new { TargetName = "menu_health" });
menu.Active = true;
```

`AddHUD<T>` is an equivalent explicit spelling. These APIs accept any `HUD`, not
just `MenuHUD`. The existing health meter still reads player health/capacity,
while its animation and lifecycle run on the menu clock. It is also available
as the editor classname `hud_player_health` in a menu JSON definition.

To move an already-created gameplay HUD, call `menu.Attach(engine.HP)`. Call
`menu.Detach(engine.HP)` to return it to gameplay ownership. No duplicate instance
or respawn is required. Membership is held by the stage, so no serialized fields
are added to the original HUD classes. A change of clock preserves the remaining
`KillOnNextFrame`/`KillOnFrame` deadline. A HUD moved between layouts or detached
by a menu callback cannot receive a second controller update in that host tick.

`menu.HUDs` lists every attached HUD; `menu.Elements` retains the convenience view
of `MenuHUD` primitives. HUDs keep their own controller behavior: reusing a health
meter does not convert its properties into a text/button primitive. Interface
sprite scaling follows the logical menu canvas rather than the gameplay render
target's scale. Layout bindings are saved in stage snapshot version 2; version 1
snapshots remain readable. Deleted entity slots cannot transfer bindings to a
new entity that later reuses the same index.

The reserved `pause.native` layout currently accepts native component HUDs only.
Its CPU tile/OAM batch is not a general GPU overlay surface. Use an authored menu
layout for existing gameplay HUDs until that native composition path is extended;
unsupported attachments are rejected before an entity is allocated.

## Native and custom pause menus

X1/X2/X3 native menus now create real `hud_native_menu_part` entities for weapon
rows, health, lives, sub-tanks, armor preview and the applicable game-specific
parts. They submit the original tilemap/OAM operations into a shared batch;
a single texture upload preserves original pixel composition, window/color math
and responsive layout. This is not a flattened image cut into rectangles.
Hiding a lives HUD entity removes that entity's digit writes from the batch.
Native controllers still coordinate selection, charge use, transitions and input
buffering. The old device-independent raster entry point uses the same component
protocol and remains covered by the original pixel fixtures.

The custom equipment menu uses `hud_panel` and `hud_text` entities. Existing
`IPauseMenuExtension` CPU-raster callbacks remain a compatibility API: third-party
extension internals are not automatically converted into entities by this change.
New authored menus should use menu layouts and HUD entities directly. Title and
stage-select game flows are not supplied by this infrastructure; developers can
build them using the same layout/HUD APIs.

## Authoring a menu

During a level's loading/precache callback:

```csharp
using var definition = File.OpenRead("Examples/MenuLayouts/example.menu.json");
var menu = engine.LoadMenuLayout(definition);
// Alternatively embed the JSON in an asset assembly:
// var menu = engine.LoadMenuLayoutAsset("Menus/Custom/example.menu.json");
```

The example uses editor classnames, typed properties and a Source-style
`OnPressed -> SetText` output. It does not require a C# subclass for each menu.
Available primitives:

- `hud_panel`: a procedural solid-color panel/background. `Color` uses the engine's `Color.ToAbgr()` / `FromAbgr()` integer representation (`0xRRGGBBAA`); opaque black is `255`.
- `hud_image`: a prepared asset image/background (`Asset`, X/Y/Width/Height).
- `hud_text`: a label with `SetText` input.
- `hud_button`: a label with `Focused`, `TriggerKey`, `Press` input and `OnPressed` output.
- `hud_sprite`: an animated HUD using a precached `SpriteSheetName`,
  `InitialAnimationName` and `Offset`, including existing gameplay HUD resources.
- `hud_native_menu_part`: one semantic native component for the selected native skin.

Prepared HUD types can also be created at runtime with `menu.Add<T>(properties)`;
the entity factory retains its normal precache guard and performs no late asset
loading. JSON definitions and image declarations are loaded during precache.

Menu primitives share `LayoutName`, `LayerName`, `Order`, `Enabled`, `Visible`,
`Enable`, `Disable`, `Show`, and `Hide`. `hud_button` activates on the configured
key's rising edge; a developer/controller can manage focus and selection.
Mouse navigation and an automatic focus-navigation policy are not implied by the
button primitive.

`sceneRows` and `sceneColumns` in a menu JSON optionally set its tile-grid extent
(default 1 by 1). Background images are loaded during precache, never on first
activation. An asset-backed tile grid can be populated with the existing
`AddScene`, `AddBlock`, `AddMap` and tile APIs and assigned to a prepared
`InterfaceTileLayout`. `ResourceSource` can bind to current gameplay foreground
or background resources, following device recreation automatically; custom
prepared resources must be rebuilt by their content owner when the device is
recreated. Menu scene geometry is retired with the device and tessellated again
on demand. Layer names default to `background` and `hud`.

Menu geometry uses a logical minimum 256x224 canvas with uniform scaling;
`menu.Canvas` exposes extra width/height for responsive positioning. Native pause
menus retain their existing per-game panel reflow. Generic authors should place
panels using the logical canvas, rather than stretching sprite proportions.

## Validation

`HUDStageLayoutTests` exercises shared spatial subdivisions, menu entity life,
paused updates, disabled updates, delayed output timing, selector isolation,
JSON/classname authoring and camera-independent coordinates. Native pause smoke
checks real entity clocks while gameplay/RNG stay frozen and verifies that
hiding/showing the lives entity changes/restores the composed pixels. Existing
native screenshot/hash, clock, audio-envelope and responsive tests remain the
regression references.

The [initial runtime receipt](parity/hud-stage-layouts-host.json), from commit
`2fe1dd22`, pins the tested sources
and the five muted host runs. The complete engine suite passed 5,520 tests with
34 existing skips. Each native X1/X2/X3 GPU readback matched all 57,344 expected
pixels; the authored layout also checks opaque background pixels, image bounds,
static tile storage, local outputs, independent timing, save/load and device
recreation. This validates the engine change against the existing native pixel
references; it is not a new live-original gameplay parity claim.

The [reusable-HUD follow-up receipt](parity/reusable-hud-layouts-host.json) records
12 new cases and a complete 5,532-pass / 34-existing-skip engine run. Its authored
host uses the actual `PlayerHealthHUD`, validates save/load and device recreation,
and checks image/sprite pixel bounds at a viewport scale different from gameplay.
All three native menu regressions still matched 57,344 GPU pixels each. These
follow-up results supersede the initial milestone's test count, while its pinned
source hashes remain historical evidence for commit `2fe1dd22`.
