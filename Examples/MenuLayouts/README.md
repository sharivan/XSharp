# Entity-composed menu example

Load `example.menu.json` in a level's `OnLoaded` callback with
`engine.LoadMenuLayout(stream)`, or embed it in an asset assembly and call
`engine.LoadMenuLayoutAsset(assetPath)`. The background, labels and button are
real HUD entities. Pressing Shot sends a local Source-style output to the status
label. All resources must be declared while loading the level.

The example is a layout added to the current live stage. Use
`engine.Stage.GetMenuLayout("example").Active = false` to hide and stop it,
`Visible = false` to hide it while its entities keep updating, or
`UpdatesEnabled = false` to retain its drawing while stopping its local clock.
A game controller can stop gameplay independently through
`engine.Stage.Gameplay.UpdatesEnabled = false`.

For the full API, spatial hierarchy and current compatibility boundaries, see
[stage-layouts.md](../../docs/stage-layouts.md).

Layouts accept any `Entity` subclass, not only HUDs. This example also contains
`logic_timer` and `logic_relay`, connected through the same local output system.
`menu.Entities` lists all members; `menu.HUDs` lists just HUDs. A normal
`PropSprite` can display an idle pose with `Animating = false`, or a sequence with
`Animating = true`, using an already-prepared sprite sheet and palette.

`PlayerHealthHUD` remains the gameplay health meter. Native equipment menus use
their own components, and allow ordinary sprites, logical entities and GPU HUD
overlays alongside the native tile/OAM composition. Additional named rendering
layers and scene rows/columns can be declared in JSON or through the layout API.
