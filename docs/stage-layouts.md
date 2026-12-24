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
    hud        -> HUDs, sprites or any other Entity
```

The tile grids use the **same `Layout`, `Scene`, `Block`, `Map`, and `Tile` types**
for menu and gameplay content. `Scene` continues to mean a spatial subdivision,
not a whole menu. `InterfaceTileLayout` supplies its own prepared tile sheet and
palette; its coordinates do not depend on the gameplay camera. Any number of named layers
can be declared with `AddLayer`, limited by available resources. Existing foreground/background renderer and
collision paths remain the gameplay implementation, exposed through `GameLayout`
for compatibility; this milestone does not replace their native priority/color
math or add multiple simultaneous gameplay physics worlds.

## Entity lifecycle and clocks

A layout may own **any `Entity` subclass**: ordinary sprites, logical actors,
HUDs, enemies, effects and gameplay actors. Layout membership is independent of
inheritance. `PlayerHealthHUD` is reserved by convention for the gameplay health
meter; equipment menus have their own native HUD components. No runtime type
restriction prevents a developer from composing a different kind of scene.

`MenuHUD : HUD : Sprite : Entity` is a convenience base for screen primitives,
not a mandatory base for interface entities. All layout entities share the same
factory, states, `PreThink`, `Think`, `PostThink`, spawn, kill and cleanup APIs.
Menu-owned entities are excluded from gameplay controller, physics and render
passes. Their camera-independent streaming checks allow a menu without a gameplay
camera. Contact events are restricted to entities in that layout; actors in other
layouts cannot touch the menu through the gameplay spatial partition.

Each menu layout owns a monotonic frame clock and a separate random generator. Its entities, animation frames,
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
activity, local delayed outputs and local map replacements. The palette snapshot
also stores the current colors of each private menu palette, even after the
last animation stops. A shared bank is restored once. A grid that borrows
a gameplay palette follows its source and cannot overwrite it during restore.
Older snapshots can omit the menu banks.

Static tile grids,
custom layers and their assets must be declared again by the level's loading
callback, just like gameplay content. No fields were added to existing `Entity`,
`Sprite` or gameplay HUD serialized state.

## Composing arbitrary entities

`StageLayout` exposes `Entities`, `Add<T>`, `Attach` and `Detach` for both gameplay
and presentation layouts. During loading:

```csharp
var scene = engine.Stage.CreateLayout("weapon-demonstration", sceneRows: 2, sceneColumns: 4);
scene.AddLayer("actors", LayoutLayerKind.Actors, new InterfaceTileLayout(2, 4));
var actor = scene.Add<PropSprite>(new {
    SpriteSheetName = "PreparedActorSheet", InitialAnimationName = "Landed",
    Origin = new Vector(128, 160), Animating = false
});
scene.Attach(actor, "actors");
var timer = scene.Add<LogicalTimer>(new { TargetName = "demo_clock", Interval = 60 });
scene.Active = true;
```

The sheet and palette must already be prepared by the loading callback.
`prop_sprite` is a normal `Sprite` with no gameplay controller: `Animating = false`
keeps a selected pose, while `Animating = true` runs its existing sequences.
A developer can instead add any other concrete entity, including a custom actor
that shoots on `OnLayoutInput(Keys keys, Keys pressed)`. Sprites/projectiles created
by the factory inside a layout callback inherit that layout automatically.

`scene.Entities` includes all members; `scene.HUDs` and `scene.Elements` are
convenience views for HUDs and MenuHUD primitives. Only `IRenderable` entities
enter rendering, ordered by named layer and explicit entity order. Logical
entities remain full lifecycle/I/O participants without a render requirement.
Additional gameplay layers render after the legacy background/foreground/actor/
HUD layers. Their named membership prevents the old renderer from drawing them
again on an ordinary sprite layer.

Presentation physics defaults to disabled; animation and logic continue normally.
`PhysicsEnabled = true` invokes the sprite's existing physics controller. That
controller still uses the current gameplay `World` for map collision; this is not
yet an independent physics world per layout. Existing entity-specific code that
explicitly reads global player/world state retains that behavior. Use the entity's
`SimulationFrame`/`LifecycleFrame` for deadlines and `Random` generator for layout
logic, and the layout input callback when authoring independent controllers.

`logic_timer`, `logic_relay`, `logic_script` and other logical classes can be mixed
with sprites and HUDs in JSON or C#. Script sources are precached normally, and a
layout `logic_script` may reference its `ScriptId`. Scripts use the layout clock
for `engine.frame()` and scheduled calls, and its RNG for `engine.random_int()`.
Relays also defer their spawn output on the layout clock. Disabled logical actors
still receive their normal controller callbacks, leaving Enabled behavior to the
actor itself. Each active layout steps its own RNG once per tick, separately from
any explicit random requests. Menu logic never steps the gameplay generator.

`Attach` moves an existing entity without respawning it; `Detach` returns it to
normal gameplay ownership. Clock changes preserve remaining kill, script and relay
deadlines. An entity moved during a callback cannot receive a second update in the
same host tick. Bindings use object identity and factory membership, so a freed
slot cannot transfer ownership to a replacement. Snapshot version 3 retains all
entity bindings and layout random seeds; versions 1 and 2 remain readable.

The reserved `pause.native` layout also accepts arbitrary entities. Native
components submit their tile/OAM work to the original CPU batch; other sprites,
HUDs and tile layers render as GPU overlays after that batch. Logical actors use
the same local clock and I/O queue. This keeps native pixel/color math intact
while allowing authored additions without an entity-type restriction.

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
the entity factory retains its normal shared capacity and precache guard and performs no late asset
loading. JSON definitions and image declarations are loaded during precache.

Menu primitives share `LayoutName`, `LayerName`, `Order`, `Enabled`, `Visible`,
`Enable`, `Disable`, `Show`, and `Hide`. `hud_button` activates on the configured
key's rising edge; a developer/controller can manage focus and selection.
Mouse navigation and an automatic focus-navigation policy are not implied by the
button primitive.

`sceneRows` and `sceneColumns` in a menu JSON optionally set its tile-grid extent
(default 1 by 1), without the former 256-scene-per-axis limit. Scenes are still
256 by 256 logical pixels (`SCENE_SIZE`); configurable scene dimensions are a
future engine/map-format change. The layout does not impose a separate entity
quota: the engine factory's existing total capacity applies. A JSON `layers`
array can declare additional `{ "name": "actors", "kind": "Actors" }` layers;
each entity may specify a top-level `layer` and `order` independent of its class.
`physicsEnabled` sets the optional physics pass. Background images are loaded during precache, never on first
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

The [reusable-HUD follow-up receipt](parity/reusable-hud-layouts-host.json) is
historical evidence for commit `790f1817`. Its use of PlayerHealthHUD in a menu and
its native-layout type restriction were superseded by the subsequent user-defined
layout model. The current authored host uses a normal PropSprite with a frozen
pose, MenuHUD primitives and a timer/relay/script chain, with PlayerHealthHUD
remaining in gameplay. See [the unrestricted-entity receipt](parity/layout-entities-host.json)
for current validation and source hashes.

The unrestricted-entity milestone passes 5,550 engine tests, with 34 existing
ROM-dependent skips and zero failures (18 additional cases). It covers ordinary
actors and sprites, local contacts, input edges, child creation, logical output
chains, script scheduling/RNG, clock migration, old snapshots, extra gameplay
layers, a 300-scene grid and 257 JSON-authored entities. The muted DX9 host also
checks mixed-entity save/load and device recreation. The independent gameplay
world/physics implementation and future configurable scene size are unchanged.
